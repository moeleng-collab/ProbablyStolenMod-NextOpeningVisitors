using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure rules for double-click auto-unlock of owned locked supply crates.
    /// Card/lock ids match 0.46D MiscItemDirectory + LockHelper.
    /// </summary>
    internal static class LockedCrateAutoUnlockRules
    {
        internal const string CommandKeycardId = "cmd_keycard";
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
            CommandKeycardConfirm = 2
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

        internal static UnlockPlan SelectUnlockPlan(bool hasMatchingKeycard, bool hasCommandKeycard)
        {
            if (hasMatchingKeycard)
                return UnlockPlan.MatchingKeycard;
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
