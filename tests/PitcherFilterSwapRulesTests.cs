using NextOpeningVisitors;

internal static class PitcherFilterSwapRulesTests
{
    internal static void Run(System.Action<bool, string> assert)
    {
        assert(PitcherFilterSwapRules.IsLegalPitcherFilter(true, true, "water_filter") &&
            PitcherFilterSwapRules.IsLegalPitcherFilter(true, true, "water_filter_adv") &&
            PitcherFilterSwapRules.IsLegalPitcherFilter(true, true, "hydroreed_filter") &&
            PitcherFilterSwapRules.IsLegalPitcherFilter(true, true, "kotton_fabric"),
            "Official water-filter materials are legal pitcher filters");

        assert(!PitcherFilterSwapRules.IsLegalPitcherFilter(true, true, "uv_filter") &&
            !PitcherFilterSwapRules.IsLegalPitcherFilter(false, true, "water_filter") &&
            !PitcherFilterSwapRules.IsLegalPitcherFilter(true, false, "heavy_metal_adsorbent") &&
            !PitcherFilterSwapRules.IsLegalPitcherFilter(true, false, "chemical_contaminant_adsorbent"),
            "UV filters, unowned items, and first-version adsorbents are rejected");

        assert(PitcherFilterSwapRules.Resolve(true, true, true, "water_filter_adv", true, true, true, true) ==
            PitcherFilterSwapAction.Swap,
            "An occupied legal slot swaps when a new legal filter is dropped");

        assert(PitcherFilterSwapRules.Resolve(true, true, true, "kotton_fabric", true, true, false, false) ==
            PitcherFilterSwapAction.InstallEmpty,
            "An empty pitcher slot can be filled by dropping a legal filter onto the pitcher");

        assert(PitcherFilterSwapRules.Resolve(true, true, true, "uv_filter", true, true, true, true) ==
            PitcherFilterSwapAction.Reject &&
            PitcherFilterSwapRules.Resolve(true, true, false, "heavy_metal_adsorbent", true, true, false, false) ==
            PitcherFilterSwapAction.Reject &&
            PitcherFilterSwapRules.Resolve(true, true, true, "water_filter", true, true, true, false) ==
            PitcherFilterSwapAction.Reject,
            "UV filters, adsorbents, and illegal occupied filters cannot be installed or swapped");

        assert(PitcherFilterSwapRules.Resolve(false, true, true, "water_filter", true, true, true, true) ==
            PitcherFilterSwapAction.Reject &&
            PitcherFilterSwapRules.Resolve(false, true, true, "hydroreed_filter", true, true, false, false) ==
            PitcherFilterSwapAction.Reject &&
            PitcherFilterSwapRules.Resolve(true, true, true, "water_filter", true, false, false, false) ==
            PitcherFilterSwapAction.Reject,
            "A disabled toggle or a non-pitcher target leaves vanilla reject behavior");
    }
}
