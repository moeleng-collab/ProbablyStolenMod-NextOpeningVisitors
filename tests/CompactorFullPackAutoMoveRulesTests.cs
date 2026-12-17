using System;

namespace NextOpeningVisitors.Tests
{
    internal static class CompactorFullPackAutoMoveRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            assert((int)ModFeature.CompactorFullPackAutoMove ==
                   CompactorFullPackAutoMoveRules.FeatureId,
                "CompactorFullPackAutoMove feature id is 34");
            assert(Array.IndexOf(FeatureCatalog.All, ModFeature.CompactorFullPackAutoMove) >= 0,
                "CompactorFullPackAutoMove is in FeatureCatalog.All");
            assert(new FeatureSettingsState().IsEnabled(ModFeature.CompactorFullPackAutoMove),
                "CompactorFullPackAutoMove defaults on");
            assert(GlobalFeatureSettings.DefaultEnabled(ModFeature.CompactorFullPackAutoMove),
                "GlobalFeatureSettings defaults CompactorFullPackAutoMove on");

            assert(CompactorFullPackAutoMoveRules.IsTargetTool("scrap_compactor"),
                "scrap_compactor is a target tool");
            assert(CompactorFullPackAutoMoveRules.IsTargetTool("parts_organizer"),
                "parts_organizer is a target tool");
            assert(CompactorFullPackAutoMoveRules.IsTargetTool("wire_spooler"),
                "wire_spooler is a target tool");
            assert(!CompactorFullPackAutoMoveRules.IsTargetTool("module_crafter"),
                "module crafter is not a target tool");
            assert(!CompactorFullPackAutoMoveRules.IsTargetTool(null),
                "null tool id is not a target");

            assert(CompactorFullPackAutoMoveRules.ShouldHandleAfterUse(true, "scrap_compactor"),
                "enabled + scrap_compactor should handle");
            assert(!CompactorFullPackAutoMoveRules.ShouldHandleAfterUse(false, "scrap_compactor"),
                "disabled feature should not handle");
            assert(!CompactorFullPackAutoMoveRules.ShouldHandleAfterUse(true, "plasma_cutter"),
                "unrelated tool should not handle");

            assert(CompactorFullPackAutoMoveRules.IsFullPackCount(20), "20 is full");
            assert(CompactorFullPackAutoMoveRules.IsFullPackCount(21), "above 20 treated as full");
            assert(!CompactorFullPackAutoMoveRules.IsFullPackCount(19), "19 is not full");
            assert(!CompactorFullPackAutoMoveRules.IsFullPackCount(1), "1 is not full");
            assert(!CompactorFullPackAutoMoveRules.IsFullPackCount(0), "0 is not full");

            assert(
                CompactorFullPackAutoMoveRules.ChooseDestination(true, true) ==
                CompactorFullPackAutoMoveRules.DestinationCounter,
                "counter wins when both can accept");
            assert(
                CompactorFullPackAutoMoveRules.ChooseDestination(false, true) ==
                CompactorFullPackAutoMoveRules.DestinationWarehouse,
                "warehouse when counter cannot");
            assert(
                CompactorFullPackAutoMoveRules.ChooseDestination(false, false) ==
                CompactorFullPackAutoMoveRules.DestinationNone,
                "none when both full");
            assert(
                CompactorFullPackAutoMoveRules.ChooseDestination(true, false) ==
                CompactorFullPackAutoMoveRules.DestinationCounter,
                "counter alone is enough");

            assert(FeatureCatalog.Label(ModFeature.CompactorFullPackAutoMove, "zh") ==
                   "打包工具满包自动上柜",
                "zh feature label");
            assert(FeatureCatalog.Label(ModFeature.CompactorFullPackAutoMove, "en") ==
                   "Auto-Move Full Compactor Packs",
                "en feature label");

            string[] locales =
            {
                "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "pt", "ko", "it"
            };
            for (int i = 0; i < locales.Length; i++)
            {
                string label = FeatureCatalog.Label(
                    ModFeature.CompactorFullPackAutoMove, locales[i]);
                assert(!string.IsNullOrWhiteSpace(label) &&
                       label != "feature.CompactorFullPackAutoMove",
                    "localized label present for " + locales[i]);
            }
        }
    }
}
