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
            List<CardCandidate> commands = new List<CardCandidate>();
            CollectCards(crate, matchingId, matching, commands);

            var plan = LockedCrateAutoUnlockRules.SelectUnlockPlan(
                matching.Count > 0, commands.Count > 0);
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

            // Command fallback: confirm first.
            commands.Sort((a, b) => LockedCrateAutoUnlockRules.CompareCommandCandidates(
                a.Heat, a.Index, b.Heat, b.Index));
            CardCandidate chosen = commands[0];
            ShowCommandConfirm(chosen.Item, crate);
            return true;
        }

        private static void CollectCards(
            GameItem crate,
            string? matchingId,
            List<CardCandidate> matching,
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
                    LockedCrateAutoUnlockRules.IsMatchingKeycard(id, LockHelper.GetLock(crate)))
                {
                    matching.Add(new CardCandidate
                    {
                        Item = item,
                        Identifier = id,
                        Heat = ReadHeat(item),
                        Index = i
                    });
                }
                else if (LockedCrateAutoUnlockRules.IsCommandKeycard(id))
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
                LockHelper.TryOpenLock(key, crate, keyLockId);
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
                    "Could not auto-unlock a locked supply crate. " + exception.Message);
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
