using System.Collections.Generic;

namespace NextOpeningVisitors.Tests
{
    internal static class LockedCrateAutoUnlockRulesTests
    {
        internal static void Run(System.Action<bool, string> assert)
        {
            assert(LockedCrateAutoUnlockRules.MatchingKeycardId(
                    LockedCrateAutoUnlockRules.LockIdSec) ==
                LockedCrateAutoUnlockRules.SecKeycardId, "SEC maps to sec_keycard");
            assert(LockedCrateAutoUnlockRules.MatchingKeycardId(
                    LockedCrateAutoUnlockRules.LockIdSci) ==
                LockedCrateAutoUnlockRules.SciKeycardId, "SCI maps to sci_keycard");
            assert(LockedCrateAutoUnlockRules.MatchingKeycardId(
                    LockedCrateAutoUnlockRules.LockIdMed) ==
                LockedCrateAutoUnlockRules.MedKeycardId, "MED maps to med_keycard");
            assert(LockedCrateAutoUnlockRules.MatchingKeycardId(
                    LockedCrateAutoUnlockRules.LockIdEng) ==
                LockedCrateAutoUnlockRules.EngKeycardId, "ENG maps to eng_keycard");
            assert(LockedCrateAutoUnlockRules.MatchingKeycardId(
                    LockedCrateAutoUnlockRules.LockIdSer) ==
                LockedCrateAutoUnlockRules.SerKeycardId, "SER maps to ser_keycard");
            assert(LockedCrateAutoUnlockRules.MatchingKeycardId(
                    LockedCrateAutoUnlockRules.LockIdSup) ==
                LockedCrateAutoUnlockRules.SupKeycardId, "SUP maps to sup_keycard");
            assert(LockedCrateAutoUnlockRules.MatchingKeycardId(
                    LockedCrateAutoUnlockRules.LockIdCommand) ==
                LockedCrateAutoUnlockRules.CommandKeycardId, "COMMAND maps to cmd_keycard");
            assert(LockedCrateAutoUnlockRules.MatchingKeycardId("LOCK_ID_UNKNOWN") == null,
                "Unknown lock id has no matching card");
            assert(LockedCrateAutoUnlockRules.MatchingKeycardId(null) == null,
                "Null lock id has no matching card");

            assert(LockedCrateAutoUnlockRules.IsMatchingKeycard(
                    LockedCrateAutoUnlockRules.SecKeycardId,
                    LockedCrateAutoUnlockRules.LockIdSec),
                "sec_keycard matches SEC");
            assert(!LockedCrateAutoUnlockRules.IsMatchingKeycard(
                    LockedCrateAutoUnlockRules.SecKeycardId,
                    LockedCrateAutoUnlockRules.LockIdMed),
                "sec_keycard does not match MED");
            assert(LockedCrateAutoUnlockRules.IsCommandKeycard(
                    LockedCrateAutoUnlockRules.CommandKeycardId),
                "cmd_keycard is command");
            assert(!LockedCrateAutoUnlockRules.IsCommandKeycard(
                    LockedCrateAutoUnlockRules.SecKeycardId),
                "sec_keycard is not command");
            assert(LockedCrateAutoUnlockRules.IsHackedBlankKeycard(
                    LockedCrateAutoUnlockRules.HackedBlankKeycardId),
                "hacked_blank_keycard id recognized");
            assert(!LockedCrateAutoUnlockRules.IsHackedBlankKeycard("blank_keycard"),
                "blank_keycard is not the hacked blank");

            assert(LockedCrateAutoUnlockRules.HasMatchingStoredCharge(1),
                "Positive charge counts as matching stored key");
            assert(LockedCrateAutoUnlockRules.HasMatchingStoredCharge(4),
                "Multiple charges still match");
            assert(!LockedCrateAutoUnlockRules.HasMatchingStoredCharge(0),
                "Zero charges do not match");
            assert(!LockedCrateAutoUnlockRules.HasMatchingStoredCharge(-1),
                "Negative charges do not match");

            assert(LockedCrateAutoUnlockRules.CardHeat(false, 99) == 0,
                "Untagged card heat is 0");
            assert(LockedCrateAutoUnlockRules.CardHeat(true, 42) == 42,
                "Tagged card uses stolen value");

            assert(LockedCrateAutoUnlockRules.CompareCommandCandidates(10, 0, 5, 1) < 0,
                "Higher heat sorts first");
            assert(LockedCrateAutoUnlockRules.CompareCommandCandidates(5, 0, 10, 1) > 0,
                "Lower heat sorts after higher heat");
            assert(LockedCrateAutoUnlockRules.CompareCommandCandidates(50, 2, 50, 7) < 0,
                "Equal heat keeps the earlier inventory index");

            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(true, true, true) ==
                LockedCrateAutoUnlockRules.UnlockPlan.MatchingKeycard,
                "Matching keycard wins over hacked charge and command card");
            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, true, true) ==
                LockedCrateAutoUnlockRules.UnlockPlan.HackedBlankCharge,
                "Hacked matching charge wins over command confirm");
            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, false, true) ==
                LockedCrateAutoUnlockRules.UnlockPlan.CommandKeycardConfirm,
                "Command card requires confirm when no match and no hacked charge");
            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, false, false) ==
                LockedCrateAutoUnlockRules.UnlockPlan.None,
                "No cards yields no plan");
            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, true, false) ==
                LockedCrateAutoUnlockRules.UnlockPlan.HackedBlankCharge,
                "Hacked charge alone opens without command path");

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

            // Stored LOCK_ID_COMMAND charges on a hacked blank card (2026-12-16 fix).
            assert(LockedCrateAutoUnlockRules.CanUseStoredCommandCharge(
                    LockedCrateAutoUnlockRules.LockIdSec, 9),
                "Stored command charges can open a security crate");
            assert(LockedCrateAutoUnlockRules.CanUseStoredCommandCharge(
                    LockedCrateAutoUnlockRules.LockIdMed, 1),
                "Stored command charges can open a medical crate");
            assert(!LockedCrateAutoUnlockRules.CanUseStoredCommandCharge(
                    LockedCrateAutoUnlockRules.LockIdSec, 0),
                "No stored command charges means no command fallback");
            assert(!LockedCrateAutoUnlockRules.CanUseStoredCommandCharge(
                    LockedCrateAutoUnlockRules.LockIdCommand, 9),
                "Command crate uses stored command charges as its matching charge");
            assert(!LockedCrateAutoUnlockRules.CanUseStoredCommandCharge(null, 9),
                "Null crate lock has no command fallback");
            assert(!LockedCrateAutoUnlockRules.CanUseStoredCommandCharge("", 9),
                "Empty crate lock has no command fallback");

            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(true, true, true, true) ==
                LockedCrateAutoUnlockRules.UnlockPlan.MatchingKeycard,
                "Matching keycard wins over stored command charge");
            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, true, true, true) ==
                LockedCrateAutoUnlockRules.UnlockPlan.HackedBlankCharge,
                "Hacked matching charge wins over stored command charge");
            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, false, true, true) ==
                LockedCrateAutoUnlockRules.UnlockPlan.HackedCommandCharge,
                "Stored command charge wins over physical command card");
            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, false, true, false) ==
                LockedCrateAutoUnlockRules.UnlockPlan.HackedCommandCharge,
                "Stored command charge alone opens the crate");
            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, false, false, true) ==
                LockedCrateAutoUnlockRules.UnlockPlan.CommandKeycardConfirm,
                "Physical command card still confirms when no stored charge exists");
            assert(LockedCrateAutoUnlockRules.SelectUnlockPlan(false, false, false, false) ==
                LockedCrateAutoUnlockRules.UnlockPlan.None,
                "Nothing usable yields no plan");
        }
    }
}
