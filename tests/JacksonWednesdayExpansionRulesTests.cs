using System;

namespace NextOpeningVisitors.Tests
{
    internal static class JacksonWednesdayExpansionRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            assert(
                JacksonWednesdayExpansionRules.ClientId == "nov_jacksonWednesdayExpansion",
                "client id");
            assert(
                JacksonWednesdayExpansionRules.SpecialStockUpgradeId == "JACKSON_SPECIAL_STOCK",
                "special stock upgrade id");
            assert(
                JacksonWednesdayExpansionRules.StorageBayId == "storage_bay_large",
                "storage bay id");
            assert(
                JacksonWednesdayExpansionRules.MachineBayId == "machine_bay_ext",
                "machine bay id");
            assert(
                JacksonWednesdayExpansionRules.WednesdayRemainder == 3,
                "wednesday remainder");
            assert(
                JacksonWednesdayExpansionRules.MinDayCounter == 10,
                "min day");

            assert(
                JacksonWednesdayExpansionRules.IsWednesday(3),
                "day 3 is wednesday");
            assert(
                JacksonWednesdayExpansionRules.IsWednesday(17),
                "day 17 is wednesday");
            assert(
                !JacksonWednesdayExpansionRules.IsWednesday(5),
                "day 5 is friday not wednesday");
            assert(
                !JacksonWednesdayExpansionRules.IsWednesday(12),
                "day 12 rem 5 not wednesday");

            assert(
                !JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    false, false, false, 17),
                "feature off");
            assert(
                !JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    true, true, false, 17),
                "special stock unlocked");
            assert(
                !JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    true, false, true, 17),
                "llavoided");
            assert(
                JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    true, false, false, 10),
                "day 10 wednesday of week 2 offer");
            assert(
                !JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    true, false, false, 3),
                    "day 3 wednesday but before min day");
            assert(
                !JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    true, false, false, 12),
                "day 12 friday not wednesday");
            assert(
                !JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    true, false, false, 14),
                "day 14 not wednesday");
            assert(
                JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    true, false, false, 17),
                "day 17 wednesday offer");
            assert(
                JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    true, false, false, 24),
                "day 24 wednesday offer");

            assert(
                JacksonWednesdayExpansionRules.ShouldSkipVanillaHandleInventorClient(
                    true, false, false, 17) ==
                JacksonWednesdayExpansionRules.ShouldOfferWednesday(
                    true, false, false, 17),
                "skip mirrors offer");

            string desc = JacksonWednesdayExpansionRules.DescribeDecision(
                true, false, false, 17);
            assert(
                desc.Contains("offer=True") || desc.Contains("offer=true"),
                "describe decision mentions offer");
        }
    }
}
