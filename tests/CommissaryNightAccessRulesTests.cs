using System;

namespace NextOpeningVisitors.Tests
{
    internal static class CommissaryNightAccessRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            assert(
                CommissaryNightAccessRules.OfficialLocationId == "commissary",
                "official location id");
            assert(
                CommissaryNightAccessRules.BannedCommissaryPerkId == "banned_commissary",
                "banned perk id");

            assert(
                !CommissaryNightAccessRules.ShouldExposeCommissary(
                    false, false, false, true, true),
                "feature off keeps hidden");
            assert(
                CommissaryNightAccessRules.ShouldExposeCommissary(
                    false, true, false, false, false),
                "feature off keeps already discovered");

            assert(
                CommissaryNightAccessRules.ShouldExposeCommissary(
                    true, true, true, false, false),
                "already discovered stays true even with ban perk");

            assert(
                !CommissaryNightAccessRules.ShouldExposeCommissary(
                    true, false, true, true, true),
                "real banned_commissary perk stays hidden");

            assert(
                CommissaryNightAccessRules.ShouldExposeCommissary(
                    true, false, false, true, false),
                "restore when stamp introduced");
            assert(
                CommissaryNightAccessRules.ShouldExposeCommissary(
                    true, false, false, false, true),
                "restore when afterhours introduced");
            assert(
                CommissaryNightAccessRules.ShouldExposeCommissary(
                    true, false, false, true, true),
                "restore when both introduced");
            assert(
                !CommissaryNightAccessRules.ShouldExposeCommissary(
                    true, false, false, false, false),
                "no restore before stamp and afterhours");

            // Idempotent: exposing twice is still true (no duplicate concept at rule layer).
            bool once = CommissaryNightAccessRules.ShouldExposeCommissary(
                true, false, false, true, true);
            bool twice = CommissaryNightAccessRules.ShouldExposeCommissary(
                true, once, false, true, true);
            assert(once && twice, "idempotent expose");
        }
    }
}
