using System.Collections.Generic;
using NextOpeningVisitors;

internal static class LockedCrateAutoUnlockRulesTests
{
    internal static void Run(System.Action<bool, string> assert)
    {
        assert(LockedCrateAutoUnlockRules.MatchingKeycardId(LockedCrateAutoUnlockRules.LockIdSec) ==
            LockedCrateAutoUnlockRules.SecKeycardId, "SEC lock maps to sec_keycard");
        assert(LockedCrateAutoUnlockRules.MatchingKeycardId(LockedCrateAutoUnlockRules.LockIdEng) ==
            LockedCrateAutoUnlockRules.EngKeycardId, "ENG lock maps to eng_keycard");
        assert(LockedCrateAutoUnlockRules.MatchingKeycardId(LockedCrateAutoUnlockRules.LockIdMed) ==
            LockedCrateAutoUnlockRules.MedKeycardId, "MED lock maps to med_keycard");
        assert(LockedCrateAutoUnlockRules.MatchingKeycardId(LockedCrateAutoUnlockRules.LockIdSer) ==
            LockedCrateAutoUnlockRules.SerKeycardId, "SER lock maps to ser_keycard");
        assert(LockedCrateAutoUnlockRules.MatchingKeycardId(LockedCrateAutoUnlockRules.LockIdSup) ==
            LockedCrateAutoUnlockRules.SupKeycardId, "SUP lock maps to sup_keycard");
        assert(LockedCrateAutoUnlockRules.MatchingKeycardId(LockedCrateAutoUnlockRules.LockIdSci) ==
            LockedCrateAutoUnlockRules.SciKeycardId, "SCI lock maps to sci_keycard");
        assert(LockedCrateAutoUnlockRules.MatchingKeycardId(LockedCrateAutoUnlockRules.LockIdCommand) ==
            LockedCrateAutoUnlockRules.CommandKeycardId, "COMMAND lock maps to cmd_keycard");
        assert(LockedCrateAutoUnlockRules.MatchingKeycardId("LOCK_ID_UNKNOWN") == null,
            "Unknown lock ids have no matching keycard");

        assert(LockedCrateAutoUnlockRules.IsMatchingKeycard("sec_keycard", "LOCK_ID_SEC"),
            "sec_keycard matches SEC");
        assert(!LockedCrateAutoUnlockRules.IsMatchingKeycard("eng_keycard", "LOCK_ID_SEC"),
            "eng_keycard does not match SEC");
        assert(LockedCrateAutoUnlockRules.IsCommandKeycard("cmd_keycard"),
            "cmd_keycard is the command card");
        assert(!LockedCrateAutoUnlockRules.IsCommandKeycard("sec_keycard"),
            "department cards are not command cards");

        assert(LockedCrateAutoUnlockRules.CardHeat(false, 99) == 0,
            "Cards without stolen tag have zero heat");
        assert(LockedCrateAutoUnlockRules.CardHeat(true, 75) == 75,
            "Stolen heat uses STOLEN_VALUE_INT");

        assert(LockedCrateAutoUnlockRules.CompareCommandCandidates(10, 5, 20, 1) > 0,
            "Higher heat sorts before lower heat");
        assert(LockedCrateAutoUnlockRules.CompareCommandCandidates(20, 5, 10, 1) < 0,
            "Lower heat sorts after higher heat");
        assert(LockedCrateAutoUnlockRules.CompareCommandCandidates(50, 2, 50, 7) < 0,
            "Equal heat keeps the earlier inventory index");

        assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(true, true) ==
            LockedCrateAutoUnlockRules.UnlockPlan.MatchingKeycard,
            "Matching keycard wins over command card");
        assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, true) ==
            LockedCrateAutoUnlockRules.UnlockPlan.CommandKeycardConfirm,
            "Command card requires confirm when no match");
        assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, false) ==
            LockedCrateAutoUnlockRules.UnlockPlan.None,
            "No cards yields no plan");

        assert(LockedCrateAutoUnlockRules.ShouldHandleDoubleClick(true, true),
            "Enabled feature handles currently locked crates");
        assert(!LockedCrateAutoUnlockRules.ShouldHandleDoubleClick(false, true),
            "Disabled feature never handles double-click");
        assert(!LockedCrateAutoUnlockRules.ShouldHandleDoubleClick(true, false),
            "Unlocked crates are not handled");

        // Sort list of command candidates like the adapter.
        var heats = new List<(int heat, int index, string id)>
        {
            (10, 0, "low-early"),
            (80, 3, "high-late"),
            (80, 1, "high-early"),
            (0, 2, "zero"),
        };
        heats.Sort((a, b) => LockedCrateAutoUnlockRules.CompareCommandCandidates(
            a.heat, a.index, b.heat, b.index));
        assert(heats[0].id == "high-early", "Equal top heat prefers earlier index");
        assert(heats[1].id == "high-late", "Second is the other high-heat card");
        assert(heats[2].id == "low-early", "Lower heat follows");
        assert(heats[3].id == "zero", "Zero heat last among these");
    }
}
