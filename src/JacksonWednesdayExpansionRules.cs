using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure rules for fixed Wednesday Dr. Jackson expansion visits
    /// before unlocking Monday Special Stock (JACKSON_SPECIAL_STOCK).
    /// </summary>
    internal static class JacksonWednesdayExpansionRules
    {
        internal const string ClientId = "nov_jacksonWednesdayExpansion";
        internal const string SpecialStockUpgradeId = "JACKSON_SPECIAL_STOCK";
        internal const string StorageBayId = "storage_bay_large";
        internal const string MachineBayId = "machine_bay_ext";
        internal const string LlAvoidedPerkId = "LLAVOIDED";
        internal const int WednesdayRemainder = 3;
        internal const int MinDayCounter = 10;

        internal static bool IsWednesday(int dayCounter)
        {
            return dayCounter % 7 == WednesdayRemainder;
        }

        /// <summary>
        /// Whether this feature should schedule the Wednesday expansion visit
        /// and skip vanilla HandleInventorClient for the day.
        /// </summary>
        internal static bool ShouldOfferWednesday(
            bool featureEnabled,
            bool specialStockUnlocked,
            bool llAvoided,
            int dayCounter)
        {
            if (!featureEnabled)
                return false;
            if (specialStockUnlocked)
                return false;
            if (llAvoided)
                return false;
            if (dayCounter < MinDayCounter)
                return false;
            return IsWednesday(dayCounter);
        }

        internal static bool ShouldSkipVanillaHandleInventorClient(
            bool featureEnabled,
            bool specialStockUnlocked,
            bool llAvoided,
            int dayCounter)
        {
            return ShouldOfferWednesday(
                featureEnabled,
                specialStockUnlocked,
                llAvoided,
                dayCounter);
        }

        internal static string DescribeDecision(
            bool featureEnabled,
            bool specialStockUnlocked,
            bool llAvoided,
            int dayCounter)
        {
            bool offer = ShouldOfferWednesday(
                featureEnabled, specialStockUnlocked, llAvoided, dayCounter);
            return "jacksonWedExpansion feature=" + featureEnabled +
                " specialStock=" + specialStockUnlocked +
                " llAvoided=" + llAvoided +
                " day=" + dayCounter +
                " rem=" + (dayCounter % 7) +
                " offer=" + offer;
        }
    }
}
