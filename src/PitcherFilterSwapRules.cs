using System;

namespace NextOpeningVisitors
{
    internal enum PitcherFilterSwapAction
    {
        Reject = 0,
        InstallEmpty = 1,
        Swap = 2
    }

    internal static class PitcherFilterSwapRules
    {
        internal const string PitcherId = "water_pitcher";
        internal const string UvFilterId = "uv_filter";
        internal const string WaterFilterTag = "WATER_FILTER";
        internal const string WaterFilterId = "water_filter";
        internal const string WaterFilterAdvId = "water_filter_adv";
        internal const string HydroreedFilterId = "hydroreed_filter";
        internal const string KottonFabricId = "kotton_fabric";

        internal static bool IsLegalPitcherFilter(bool owned, bool isWaterFilter, string? identifier)
        {
            if (!owned || !isWaterFilter || string.IsNullOrEmpty(identifier))
                return false;
            return identifier != UvFilterId;
        }

        internal static PitcherFilterSwapAction Resolve(
            bool featureEnabled,
            bool sourceOwned,
            bool sourceIsWaterFilter,
            string? sourceId,
            bool targetOwned,
            bool targetIsPitcher,
            bool slotOccupied,
            bool occupiedFilterLegal)
        {
            if (!featureEnabled || !targetOwned || !targetIsPitcher)
                return PitcherFilterSwapAction.Reject;
            if (!IsLegalPitcherFilter(sourceOwned, sourceIsWaterFilter, sourceId))
                return PitcherFilterSwapAction.Reject;
            if (!slotOccupied)
                return PitcherFilterSwapAction.InstallEmpty;
            if (!occupiedFilterLegal)
                return PitcherFilterSwapAction.Reject;
            return PitcherFilterSwapAction.Swap;
        }
    }
}
