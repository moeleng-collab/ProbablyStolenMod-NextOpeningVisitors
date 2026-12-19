using System;

namespace NextOpeningVisitors.Tests
{
    internal static class AdvancedChemistRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            assert((int)ModFeature.AdvancedChemist == AdvancedChemistRules.FeatureId,
                "AdvancedChemist feature id is 35");
            assert(Array.IndexOf(FeatureCatalog.All, ModFeature.AdvancedChemist) >= 0,
                "AdvancedChemist is in FeatureCatalog.All");
            assert(new FeatureSettingsState().IsEnabled(ModFeature.AdvancedChemist),
                "AdvancedChemist defaults on in FeatureSettingsState");
            assert(GlobalFeatureSettings.DefaultEnabled(ModFeature.AdvancedChemist),
                "GlobalFeatureSettings defaults AdvancedChemist on");

            assert(AdvancedChemistRules.UpgradeId == "NEXTOPENING_ADVANCED_CHEMIST",
                "stable upgrade id");
            assert(AdvancedChemistRules.Source == "nextopeningvisitors.advanced_chemist",
                "unique source so auto-evidence is not removed");
            assert(AdvancedChemistRules.PrerequisiteId == "RETIRED_CHEMIST",
                "prerequisite is retired chemist");
            assert(AdvancedChemistRules.IconKey == "RETIRED_CHEMIST",
                "icon reuses retired chemist");
            assert(AdvancedChemistRules.Subtitle == "Referral",
                "subtitle is Referral card");
            assert(AdvancedChemistRules.BaseCost == 3000, "base cost is 3000");
            assert(AdvancedChemistRules.AlcoholTargetUl == 250000, "alcohol target 250 ml");
            assert(AdvancedChemistRules.MaxInstantPasses == 10000, "instant loop cap");

            assert(AdvancedChemistRules.IsEffectActive(true, true), "on when toggle and purchased");
            assert(!AdvancedChemistRules.IsEffectActive(false, true), "off when toggle off");
            assert(!AdvancedChemistRules.IsEffectActive(true, false), "off when not purchased");
            assert(!AdvancedChemistRules.IsEffectActive(false, false), "off when both false");

            assert(AdvancedChemistRules.AlcoholTopUpUl(175000, 250000) == 75000,
                "top-up from vanilla 175 ml");
            assert(AdvancedChemistRules.AlcoholTopUpUl(250000, 250000) == 0,
                "no top-up when already full");
            assert(AdvancedChemistRules.AlcoholTopUpUl(300000, 250000) == 0,
                "no top-up when above target");

            assert(AdvancedChemistRules.ShouldStopInstantLoop(false, 0, 10000),
                "stop when a pass makes no change");
            assert(AdvancedChemistRules.ShouldStopInstantLoop(true, 9999, 10000),
                "stop when the last allowed pass still changed");
            assert(!AdvancedChemistRules.ShouldStopInstantLoop(true, 0, 10000),
                "continue while changing and under the cap");

            // t413u lag fix: progress is decided by liquid parts, not the return value.
            int[] microbeCold = { 5000, 200000, 0 };
            int[] microbeColdAfter = { 5000, 200000, 0 };
            assert(!AdvancedChemistRules.StepChangedLiquid(1, microbeCold, microbeColdAfter),
                "MicrobeHeat returns 1 below 70C but parts unchanged => not progress");
            assert(AdvancedChemistRules.ShouldStopInstantLoop(
                    AdvancedChemistRules.StepChangedLiquid(1, microbeCold, microbeColdAfter), 0, 10000),
                "stop when return value > 0 but liquid parts unchanged");

            int[] wasteCold = { 0, 300000, 12000 };
            int[] wasteColdAfter = { 0, 300000, 12000 };
            assert(!AdvancedChemistRules.StepChangedLiquid(1, wasteCold, wasteColdAfter),
                "OrganicWasteHeat returns 1 below 80C but parts unchanged => not progress");
            assert(AdvancedChemistRules.ShouldStopInstantLoop(
                    AdvancedChemistRules.StepChangedLiquid(1, wasteCold, wasteColdAfter), 0, 10000),
                "stop when OrganicWasteHeat returns > 0 but parts unchanged");

            int[] microbeHotBefore = { 5000, 200000, 0 };
            int[] microbeHotAfter = { 0, 200000, 0 };
            assert(AdvancedChemistRules.StepChangedLiquid(1, microbeHotBefore, microbeHotAfter),
                "parts differ => progress");
            assert(!AdvancedChemistRules.ShouldStopInstantLoop(
                    AdvancedChemistRules.StepChangedLiquid(1, microbeHotBefore, microbeHotAfter), 0, 10000),
                "continue when liquid parts really changed");
            assert(AdvancedChemistRules.ShouldStopInstantLoop(
                    AdvancedChemistRules.StepChangedLiquid(1, microbeHotBefore, microbeHotAfter), 9999, 10000),
                "cap still stops a pass that changed");

            assert(!AdvancedChemistRules.LiquidPartsChanged(null, null), "null snapshots are equal");
            assert(AdvancedChemistRules.LiquidPartsChanged(new[] { 1 }, new[] { 1, 0 }),
                "different lengths count as changed");
            assert(AdvancedChemistRules.LiquidPartsChanged(new[] { 1, 2 }, new[] { 1, 3 }),
                "one differing part counts as changed");

            // Simulated loop: idle container, every step returns 1, parts never change.
            int idlePasses = SimulateInstantLoop(true, false);
            assert(idlePasses == 1, "idle container stops after the first unchanged pass, got " + idlePasses);
            // Simulated loop: real reaction finishing after a few changing passes, then unchanged.
            int realPasses = SimulateInstantLoop(true, true);
            assert(realPasses == 4, "real reaction runs until parts stop changing, got " + realPasses);

            // t414u: instant completion only on a chem_scanner scan action, and only when active.
            assert(AdvancedChemistRules.ShouldInstantCompleteOnTrigger(true, true),
                "chem scanner scan completes instantly when service active");
            assert(!AdvancedChemistRules.ShouldInstantCompleteOnTrigger(false, true),
                "chem scanner scan stays vanilla when service inactive");
            assert(!AdvancedChemistRules.ShouldInstantCompleteOnTrigger(true, false),
                "per-second tick, nightly simulation, panel refresh and other scanners do not trigger");
            assert(!AdvancedChemistRules.ShouldInstantCompleteOnTrigger(false, false),
                "no trigger and inactive");

            // t416u: while the scan panel stays open, only the currently shown solution completes.
            assert(AdvancedChemistRules.ShouldInstantCompleteWhileScanned(true, true, true),
                "current scanned solution completes while panel open and service active");
            assert(!AdvancedChemistRules.ShouldInstantCompleteWhileScanned(true, false, true),
                "panel closed (Close or hidden without Close) ends instant completion");
            assert(!AdvancedChemistRules.ShouldInstantCompleteWhileScanned(true, true, false),
                "previous solution loses instant completion when another solution is scanned");
            assert(!AdvancedChemistRules.ShouldInstantCompleteWhileScanned(false, true, true),
                "service inactive keeps vanilla scan behaviour");
            assert(!AdvancedChemistRules.ShouldInstantCompleteWhileScanned(false, false, false),
                "nothing active");

            assert(ChemicalReactionSpeedRules.AcceleratedOrder.Length == 15,
                "instant-complete uses the same 15 accelerated reactions");

            assert(AdvancedChemistLocalization.Title("zh") == "进阶化学家",
                "Chinese network title");
            assert(AdvancedChemistLocalization.Description("zh") ==
                "解锁后，拆开化学用品得到的物品不再含杂质。制药生产和提纯反应直接完成。",
                "Chinese network description omits alcohol top-up wording");
            assert(AdvancedChemistLocalization.Title("en") == "Advanced Chemist",
                "English network title");
            assert(FeatureCatalog.Label(ModFeature.AdvancedChemist, "zh") == "进阶化学家",
                "Chinese feature toggle label");
            assert(FeatureCatalog.Label(ModFeature.AdvancedChemist, "en") == "Advanced Chemist",
                "English feature toggle label");

            string[] locales = { "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "ptBR", "ko", "it" };
            foreach (string locale in locales)
            {
                assert(!string.IsNullOrWhiteSpace(AdvancedChemistLocalization.Title(locale)),
                    "network title localized for " + locale);
                assert(!string.IsNullOrWhiteSpace(AdvancedChemistLocalization.Description(locale)),
                    "network description localized for " + locale);
                assert(!string.IsNullOrWhiteSpace(FeatureCatalog.Label(ModFeature.AdvancedChemist, locale)),
                    "feature label localized for " + locale);
            }
        }

        /// <summary>
        /// Mirrors AdvancedChemistAdapter.AfterVanillaTick's stop decision.
        /// With partsChangePerStep, the liquid changes on passes 0..2 and then stays constant.
        /// </summary>
        private static int SimulateInstantLoop(bool stepReturnsOne, bool partsChangePerStep)
        {
            int[] parts = { 5000, 100000 };
            int passes = 0;
            for (int pass = 0; pass < AdvancedChemistRules.MaxInstantPasses; pass++)
            {
                int[] passStart = (int[])parts.Clone();
                for (int step = 0; step < 15; step++)
                {
                    int reported = stepReturnsOne ? 1 : 0;
                    int[] before = (int[])parts.Clone();
                    if (partsChangePerStep && pass < 3 && step == 0) parts[0] -= 1000;
                    int[] after = (int[])parts.Clone();
                    AdvancedChemistRules.StepChangedLiquid(reported, before, after);
                }
                bool passChanged = AdvancedChemistRules.StepChangedLiquid(0, passStart, parts);
                passes++;
                if (AdvancedChemistRules.ShouldStopInstantLoop(passChanged, pass, AdvancedChemistRules.MaxInstantPasses))
                    break;
            }
            return passes;
        }
    }
}
