using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class LockedCrateAutoUnlockAdapter
    {
        private const string ItemBehindLockTag = LockHelper.ITEM_BEHIND_LOCK_TAG;

        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.LockedCrateAutoUnlock);
        }

        private sealed class CardCandidate
        {
            internal GameItem Item = null!;
            internal string Identifier = "";
            internal int Heat;
            internal int Index;
            internal int MatchingCharges;
        }

        internal static bool TryHandleDoubleClick(GameItem crate)
        {
            if (crate == null)
                return false;
            if (!LockedCrateAutoUnlockRules.ShouldHandleDoubleClick(
                    IsFeatureEnabled(), LockHelper.IsCurrentlyLocked(crate)))
                return false;

            string lockId = LockHelper.GetLock(crate) ?? "";
            string? matchingId = LockedCrateAutoUnlockRules.MatchingKeycardId(lockId);

            List<CardCandidate> matching = new List<CardCandidate>();
            List<CardCandidate> hacked = new List<CardCandidate>();
            List<CardCandidate> hackedCommand = new List<CardCandidate>();
            List<CardCandidate> commands = new List<CardCandidate>();
            CollectCards(crate, lockId, matchingId, matching, hacked, hackedCommand, commands);

            var plan = LockedCrateAutoUnlockRules.SelectUnlockPlan(
                matching.Count > 0, hacked.Count > 0, hackedCommand.Count > 0, commands.Count > 0);
            DebugLog.Log(() =>
                "LockedCrate double-click lock=" + lockId +
                " plan=" + plan +
                " matching=" + matching.Count +
                " hacked=" + hacked.Count +
                " hackedCommand=" + hackedCommand.Count +
                " command=" + commands.Count);

            if (plan == LockedCrateAutoUnlockRules.UnlockPlan.None)
                return false;

            if (plan == LockedCrateAutoUnlockRules.UnlockPlan.MatchingKeycard)
            {
                // Matching command lock uses cmd_keycard with no extra confirm.
                CardCandidate card = matching[0];
                string keyLockId = LockedCrateAutoUnlockRules.IsCommandKeycard(card.Identifier)
                    ? LockedCrateAutoUnlockRules.LockIdCommand
                    : lockId;
                return TryConsumeAndOpen(card.Item, crate, keyLockId);
            }

            if (plan == LockedCrateAutoUnlockRules.UnlockPlan.HackedBlankCharge)
            {
                return TryHackedConsumeAndOpen(hacked[0].Item, crate, lockId);
            }

            // Stored command charges on a hacked blank card: vanilla drag spends them without a prompt.
            if (plan == LockedCrateAutoUnlockRules.UnlockPlan.HackedCommandCharge)
            {
                return TryHackedConsumeAndOpen(
                    hackedCommand[0].Item, crate, lockId, expectCommandCharge: true);
            }

            // Command fallback: confirm first.
            commands.Sort((a, b) => LockedCrateAutoUnlockRules.CompareCommandCandidates(
                a.Heat, a.Index, b.Heat, b.Index));
            CardCandidate chosen = commands[0];
            ShowCommandConfirm(chosen.Item, crate);
            return true;
        }

        private static void CollectCards(
            GameItem crate,
            string lockId,
            string? matchingId,
            List<CardCandidate> matching,
            List<CardCandidate> hacked,
            List<CardCandidate> hackedCommand,
            List<CardCandidate> commands)
        {
            if (EmporiumEntry.Instance == null)
                return;
            List<GameItem> owned;
            try { owned = EmporiumEntry.Instance.GetAllOwnedItems(); }
            catch (Exception) { return; }
            if (owned == null)
                return;

            for (int i = 0; i < owned.Count; i++)
            {
                GameItem item = owned[i];
                if (item == null || item == crate)
                    continue;
                if (item.IsTag(ItemBehindLockTag))
                    continue;
                string id = item.identifier ?? "";

                if (matchingId != null &&
                    LockedCrateAutoUnlockRules.IsMatchingKeycard(id, lockId))
                {
                    matching.Add(new CardCandidate
                    {
                        Item = item,
                        Identifier = id,
                        Heat = ReadHeat(item),
                        Index = i
                    });
                    continue;
                }

                if (IsHackedKeycardSafe(item))
                {
                    int charges = ReadHackedCharges(item, lockId);
                    if (LockedCrateAutoUnlockRules.HasMatchingStoredCharge(charges))
                    {
                        hacked.Add(new CardCandidate
                        {
                            Item = item,
                            Identifier = id,
                            Heat = ReadHeat(item),
                            Index = i,
                            MatchingCharges = charges
                        });
                    }
                    else
                    {
                        // No charge for this crate's lock: vanilla PickCharge falls back to a
                        // stored LOCK_ID_COMMAND charge, which opens any lock.
                        int commandCharges = ReadHackedCharges(
                            item, LockedCrateAutoUnlockRules.LockIdCommand);
                        if (LockedCrateAutoUnlockRules.CanUseStoredCommandCharge(
                                lockId, commandCharges))
                        {
                            hackedCommand.Add(new CardCandidate
                            {
                                Item = item,
                                Identifier = id,
                                Heat = ReadHeat(item),
                                Index = i,
                                MatchingCharges = commandCharges
                            });
                        }
                    }
                    continue;
                }

                if (LockedCrateAutoUnlockRules.IsCommandKeycard(id))
                {
                    // When the crate lock itself is COMMAND, matching already captured cmd cards.
                    if (matchingId != null &&
                        LockedCrateAutoUnlockRules.IsCommandKeycard(matchingId))
                        continue;
                    commands.Add(new CardCandidate
                    {
                        Item = item,
                        Identifier = id,
                        Heat = ReadHeat(item),
                        Index = i
                    });
                }
            }
        }

        private static bool IsHackedKeycardSafe(GameItem item)
        {
            try { return HackedKeycardHelper.IsHackedKeycard(item); }
            catch (Exception)
            {
                return LockedCrateAutoUnlockRules.IsHackedBlankKeycard(item?.identifier);
            }
        }

        private static int ReadHackedCharges(GameItem item, string lockId)
        {
            if (string.IsNullOrEmpty(lockId))
                return 0;
            try { return HackedKeycardHelper.GetCharges(item, lockId); }
            catch (Exception exception)
            {
                DebugLog.Log(() =>
                    "LockedCrate GetCharges failed lock=" + lockId + " error=" + exception.Message);
                return 0;
            }
        }

        private static int ReadHeat(GameItem item)
        {
            try
            {
                bool stolen = StolenHelper.IsStolenItem(item);
                int value = 0;
                if (stolen)
                    value = StolenHelper.GetFoundChance(item);
                return LockedCrateAutoUnlockRules.CardHeat(stolen, value);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private static bool TryConsumeAndOpen(GameItem key, GameItem crate, string keyLockId)
        {
            try
            {
                if (key == null || crate == null)
                    return false;
                if (!LockHelper.IsCurrentlyLocked(crate))
                    return false;
                DebugLog.Log(() =>
                    "LockedCrate TryOpenLock key=" + (key.identifier ?? "") +
                    " keyLockId=" + keyLockId);
                LockHelper.TryOpenLock(key, crate, keyLockId);
                if (!LockHelper.IsCurrentlyLocked(crate))
                {
                    TryOpenContent(crate);
                    return true;
                }
                DebugLog.Log("LockedCrate TryOpenLock left crate locked");
                return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not auto-unlock a locked supply crate. " + exception.Message);
                return false;
            }
        }

        private static bool TryHackedConsumeAndOpen(
            GameItem hacked,
            GameItem crate,
            string lockId,
            bool expectCommandCharge = false)
        {
            try
            {
                if (hacked == null || crate == null)
                    return false;
                if (!LockHelper.IsCurrentlyLocked(crate))
                    return false;

                // Vanilla PickCharge decides which stored charge UseOnLock spends.
                string picked = HackedKeycardHelper.PickCharge(hacked, crate) ?? "";
                if (expectCommandCharge &&
                    !string.Equals(
                        picked,
                        LockedCrateAutoUnlockRules.LockIdCommand,
                        StringComparison.Ordinal))
                {
                    DebugLog.Log(() =>
                        "LockedCrate UseOnLock skipped: expected stored command charge, picked=" +
                        picked + " lock=" + lockId);
                    return false;
                }

                string spentLockId = expectCommandCharge
                    ? LockedCrateAutoUnlockRules.LockIdCommand
                    : lockId;
                int before = ReadHackedCharges(hacked, spentLockId);
                DebugLog.Log(() =>
                    "LockedCrate UseOnLock hacked chargesBefore=" + before +
                    " lock=" + lockId +
                    " picked=" + picked +
                    " spentLock=" + spentLockId);
                HackedKeycardHelper.UseOnLock(hacked, crate);
                int after = ReadHackedCharges(hacked, spentLockId);
                DebugLog.Log(() =>
                    "LockedCrate UseOnLock done chargesAfter=" + after +
                    " stillLocked=" + LockHelper.IsCurrentlyLocked(crate));

                if (!LockHelper.IsCurrentlyLocked(crate))
                {
                    TryOpenContent(crate);
                    return true;
                }
                return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not auto-unlock with a hacked blank keycard. " + exception.Message);
                return false;
            }
        }

        private static void TryOpenContent(GameItem crate)
        {
            try
            {
                if (ItemMouseDoubleClickHandler.current == null || crate == null)
                    return;
                // Avoid UnityEngine.Input / InputLegacyModule (scanner HardFlag).
                // Official Show still accepts a screen point; zero opens at default offset.
                ItemMouseDoubleClickHandler.current.OpenContentAction(crate, Vector2.zero);
            }
            catch (Exception)
            {
                // Unlock already succeeded; opening the window is best-effort.
            }
        }

        private static void ShowCommandConfirm(GameItem key, GameItem crate)
        {
            try
            {
                if (GenericConfirmationUIManager.Instance == null)
                {
                    // No official panel: do not silently spend a command card.
                    NextOpeningVisitorsMod.Log?.Warning(
                        "Command-keycard confirm panel is unavailable; locked crate was not opened.");
                    return;
                }

                string locale = FeatureSettingsLocalization.CurrentLocaleCode();
                string body = FeatureSettingsLocalization.Get(
                    "ui.lockedCrate.commandConfirm", locale);
                string yes = LocHelper.GetLocalizedMainMenu("yes");
                string no = LocHelper.GetLocalizedMainMenu("no");
                GameItem keyCapture = key;
                GameItem crateCapture = crate;
                DebugLog.Log("LockedCrate showing command-keycard confirm");
                GenericConfirmationUIManager.Instance.OpenPanel(
                    body,
                    yes,
                    no,
                    delegate
                    {
                        try
                        {
                            GenericConfirmationUIManager.Instance.ClosePanel();
                            TryConsumeAndOpen(
                                keyCapture,
                                crateCapture,
                                LockedCrateAutoUnlockRules.LockIdCommand);
                        }
                        catch (Exception exception)
                        {
                            NextOpeningVisitorsMod.Log?.Warning(
                                "Could not finish command-keycard unlock after confirm. " +
                                exception.Message);
                        }
                    },
                    delegate
                    {
                        try { GenericConfirmationUIManager.Instance.ClosePanel(); }
                        catch (Exception) { }
                    });
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not show the command-keycard confirm panel. " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(ItemMouseDoubleClickHandler), "DoubleClickAction")]
    internal static class LockedCrateAutoUnlockDoubleClickPatch
    {
        private static bool Prefix(GameItem newItem)
        {
            try
            {
                if (newItem != null && LockedCrateAutoUnlockAdapter.TryHandleDoubleClick(newItem))
                    return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not handle a locked-crate double-click. " + exception.Message);
            }
            return true;
        }
    }
}
