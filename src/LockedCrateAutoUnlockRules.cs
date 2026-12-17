using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure rules for double-click auto-unlock of owned locked supply crates.
    /// Card/lock ids match 0.46D MiscItemDirectory + LockHelper + HackedKeycardHelper.
    /// </summary>
    internal static class LockedCrateAutoUnlockRules
    {
        internal const string CommandKeycardId = "cmd_keycard";
        internal const string HackedBlankKeycardId = "hacked_blank_keycard";
        internal const string LockIdCommand = "LOCK_ID_COMMAND";
        internal const string LockIdSec = "LOCK_ID_SEC";
        internal const string LockIdSci = "LOCK_ID_SCI";
        internal const string LockIdMed = "LOCK_ID_MED";
        internal const string LockIdEng = "LOCK_ID_ENG";
        internal const string LockIdSer = "LOCK_ID_SER";
        internal const string LockIdSup = "LOCK_ID_SUP";

        internal const string SecKeycardId = "sec_keycard";
        internal const string SciKeycardId = "sci_keycard";
        internal const string MedKeycardId = "med_keycard";
        internal const string EngKeycardId = "eng_keycard";
        internal const string SerKeycardId = "ser_keycard";
        internal const string SupKeycardId = "sup_keycard";

        internal enum UnlockPlan
        {
            None = 0,
            MatchingKeycard = 1,
            HackedBlankCharge = 2,
            CommandKeycardConfirm = 3,
            HackedCommandCharge = 4
        }

        internal static string? MatchingKeycardId(string? lockId)
        {
            if (string.IsNullOrEmpty(lockId))
                return null;
            if (lockId == LockIdSec) return SecKeycardId;
            if (lockId == LockIdSci) return SciKeycardId;
            if (lockId == LockIdMed) return MedKeycardId;
            if (lockId == LockIdEng) return EngKeycardId;
            if (lockId == LockIdSer) return SerKeycardId;
            if (lockId == LockIdSup) return SupKeycardId;
            if (lockId == LockIdCommand) return CommandKeycardId;
            return null;
        }

        internal static bool IsMatchingKeycard(string? cardId, string? lockId)
        {
            string? expected = MatchingKeycardId(lockId);
            if (expected == null || cardId == null)
                return false;
            return string.Equals(expected, cardId, StringComparison.Ordinal);
        }

        internal static bool IsCommandKeycard(string? cardId)
        {
            return string.Equals(CommandKeycardId, cardId, StringComparison.Ordinal);
        }

        internal static bool IsHackedBlankKeycard(string? cardId)
        {
            return string.Equals(HackedBlankKeycardId, cardId, StringComparison.Ordinal);
        }

        /// <summary>
        /// True when a hacked blank keycard stores at least one charge for the crate's exact lock id.
        /// Callers must pass GetCharges(card, crateLockId); command-only charges on a non-command crate
        /// must not be passed here as a positive match.
        /// </summary>
        internal static bool HasMatchingStoredCharge(int chargesForCrateLockId)
        {
            return chargesForCrateLockId > 0;
        }

        /// <summary>
        /// Stolen-goods heat for command-card priority. Untagged cards count as 0.
        /// </summary>
        internal static int CardHeat(bool hasStolenTag, int stolenValueInt)
        {
            if (!hasStolenTag)
                return 0;
            return stolenValueInt;
        }

        /// <summary>
        /// Higher heat first; equal heat keeps the lower inventory index (stable).
        /// Returns negative when A should sort before B.
        /// </summary>
        internal static int CompareCommandCandidates(int heatA, int indexA, int heatB, int indexB)
        {
            int byHeat = heatB.CompareTo(heatA);
            if (byHeat != 0)
                return byHeat;
            return indexA.CompareTo(indexB);
        }

        /// <summary>
        /// True when a hacked blank keycard may open this crate with its stored LOCK_ID_COMMAND charges:
        /// the crate is not itself a command lock (then the command charges are the matching charge)
        /// and the card stores at least one LOCK_ID_COMMAND charge.
        /// Callers only consider cards without a stored charge for the crate's own lock, so a card that
        /// can pay with the matching lock never lands here; HackedKeycardHelper.PickCharge then picks
        /// LOCK_ID_COMMAND, never another lock type.
        /// </summary>
        internal static bool CanUseStoredCommandCharge(
            string? crateLockId,
            int commandChargesOnHackedCard)
        {
            if (string.IsNullOrEmpty(crateLockId))
                return false;
            if (string.Equals(crateLockId, LockIdCommand, StringComparison.Ordinal))
                return false;
            return commandChargesOnHackedCard > 0;
        }

        /// <summary>
        /// Legacy three-way priority (no stored command charge considered).
        /// </summary>
        internal static UnlockPlan SelectUnlockPlan(
            bool hasMatchingKeycard,
            bool hasHackedMatchingCharge,
            bool hasCommandKeycard)
        {
            return SelectUnlockPlan(
                hasMatchingKeycard, hasHackedMatchingCharge, false, hasCommandKeycard);
        }

        /// <summary>
        /// Priority: physical matching keycard, then hacked blank matching charge, then hacked blank
        /// stored command charge (vanilla PickCharge fallback, no confirm), then physical command confirm.
        /// </summary>
        internal static UnlockPlan SelectUnlockPlan(
            bool hasMatchingKeycard,
            bool hasHackedMatchingCharge,
            bool hasHackedCommandCharge,
            bool hasCommandKeycard)
        {
            if (hasMatchingKeycard)
                return UnlockPlan.MatchingKeycard;
            if (hasHackedMatchingCharge)
                return UnlockPlan.HackedBlankCharge;
            if (hasHackedCommandCharge)
                return UnlockPlan.HackedCommandCharge;
            if (hasCommandKeycard)
                return UnlockPlan.CommandKeycardConfirm;
            return UnlockPlan.None;
        }

        internal static bool ShouldHandleDoubleClick(bool featureEnabled, bool isCurrentlyLocked)
        {
            return featureEnabled && isCurrentlyLocked;
        }
    }
}
