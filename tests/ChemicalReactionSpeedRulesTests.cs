using System;
using NextOpeningVisitors;

namespace NextOpeningVisitors.Tests
{
    internal static class ChemicalReactionSpeedRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            // Default factor and toggle registration.
            assert(ChemicalReactionSpeedRules.DefaultMultiplier == 10, "default multiplier is 10x (t270u)");
            assert(ChemicalReactionSpeedRules.ExtraPasses(true, ChemicalReactionSpeedRules.DefaultMultiplier) == 9, "default 10x -> nine extra passes");
            assert((int)ModFeature.ChemicalReactionSpeed == 31, "feature id 31 (30 was removed DialogueSkip)");
            assert(!Enum.IsDefined(typeof(ModFeature), 30), "id 30 stays unused");
            assert(Array.IndexOf(FeatureCatalog.All, ModFeature.ChemicalReactionSpeed) >= 0, "feature registered in catalog");
            assert(new FeatureSettingsState().IsEnabled(ModFeature.ChemicalReactionSpeed), "feature defaults on");

            // Extra passes: off = vanilla, 2x = one extra pass, clamped.
            assert(ChemicalReactionSpeedRules.ExtraPasses(false, 2) == 0, "off -> no extra pass");
            assert(ChemicalReactionSpeedRules.ExtraPasses(true, 2) == 1, "2x -> one extra pass");
            assert(ChemicalReactionSpeedRules.ExtraPasses(true, 1) == 0, "1x -> vanilla");
            assert(ChemicalReactionSpeedRules.ExtraPasses(true, 0) == 0, "0 clamps to vanilla");
            assert(ChemicalReactionSpeedRules.ExtraPasses(true, -5) == 0, "negative clamps to vanilla");
            assert(ChemicalReactionSpeedRules.ExtraPasses(true, 100) == ChemicalReactionSpeedRules.MaxMultiplier - 1, "clamped to max");

            // Time math.
            assert(Math.Abs(ChemicalReactionSpeedRules.AcceleratedSeconds(60, 2) - 30) < 1e-9, "60s -> 30s at 2x");
            assert(Math.Abs(ChemicalReactionSpeedRules.AcceleratedSeconds(60, 1) - 60) < 1e-9, "1x unchanged");
            assert(ChemicalReactionSpeedRules.AcceleratedSeconds(0, 2) == 0, "zero stays zero");
            assert(Math.Abs(ChemicalReactionSpeedRules.EstimatedVanillaSeconds(15, 2) - 30) < 1e-9, "estimate vanilla from measured");

            // Skip reasons.
            assert(ChemicalReactionSpeedRules.SkipReason(false, 2, true, false) == ChemicalReactionSpeedRules.SkipFeatureOff, "skip off");
            assert(ChemicalReactionSpeedRules.SkipReason(true, 1, true, false) == ChemicalReactionSpeedRules.SkipMultiplier, "skip 1x");
            assert(ChemicalReactionSpeedRules.SkipReason(true, 2, false, true) == ChemicalReactionSpeedRules.SkipNoContainer, "skip null");
            assert(ChemicalReactionSpeedRules.SkipReason(true, 2, true, true) == ChemicalReactionSpeedRules.SkipEmpty, "skip empty");
            assert(ChemicalReactionSpeedRules.SkipReason(true, 2, true, false) == null, "no skip");

            // Classification: user-named reactions are accelerated.
            assert(ChemicalReactionSpeedRules.ShouldAccelerate(ChemReaction.AcidBaseNeutralization), "acid/base neutralization accelerated");
            assert(ChemicalReactionSpeedRules.ShouldAccelerate(ChemReaction.ProteinPrecipitation), "protein precipitation accelerated");
            foreach (ChemReaction heated in new[]
            {
                ChemReaction.DreamCapMushExtraction, ChemReaction.NightmareCapMushExtraction,
                ChemReaction.CoffeeExtractionSolvent, ChemReaction.CoffeeExtractionWater,
                ChemReaction.NomoreSynthesis, ChemReaction.MethylolFantaSynthesis
            })
            {
                assert(ChemicalReactionSpeedRules.Classify(heated) == ChemReactionCategory.DrugProduction, "drug production: " + heated);
                assert(ChemicalReactionSpeedRules.ShouldAccelerate(heated), "heating-plate reaction accelerated: " + heated);
            }
            foreach (ChemReaction purification in new[]
            {
                ChemReaction.MicrobeHeat, ChemReaction.MicrobeAlcohol, ChemReaction.OrganicWasteHeat,
                ChemReaction.OrganicWasteMineralization, ChemReaction.AcidBaseMicrobeKill,
                ChemReaction.StabilizingAgentSedimentation, ChemReaction.LipobondAgentSedimentation
            })
                assert(ChemicalReactionSpeedRules.ShouldAccelerate(purification), "purification accelerated: " + purification);

            // Not accelerated.
            foreach (ChemReaction loss in new[]
            {
                ChemReaction.DreamCapExtractDegradation, ChemReaction.DreamCapMushDegradation,
                ChemReaction.NightmareCapExtractDegradation, ChemReaction.NightmareCapMushDegradation,
                ChemReaction.FantaHeatDegradation
            })
            {
                assert(ChemicalReactionSpeedRules.Classify(loss) == ChemReactionCategory.Degradation, "degradation: " + loss);
                assert(!ChemicalReactionSpeedRules.ShouldAccelerate(loss), "degradation keeps vanilla speed: " + loss);
            }
            assert(!ChemicalReactionSpeedRules.ShouldAccelerate(ChemReaction.Boiling), "boiling is physical, vanilla speed");
            assert(!ChemicalReactionSpeedRules.ShouldAccelerate(ChemReaction.Chlorine), "chlorine water disinfection, vanilla speed");

            // Order and coverage.
            assert(ChemicalReactionSpeedRules.VanillaOrder.Length == 22, "all 22 vanilla reactions listed");
            assert(ChemicalReactionSpeedRules.VanillaOrder.Length == Enum.GetValues(typeof(ChemReaction)).Length, "every enum value in vanilla order");
            assert(ChemicalReactionSpeedRules.AcceleratedOrder.Length == 15, "15 accelerated reactions");
            int last = -1;
            bool ordered = true;
            foreach (ChemReaction reaction in ChemicalReactionSpeedRules.AcceleratedOrder)
            {
                int index = Array.IndexOf(ChemicalReactionSpeedRules.VanillaOrder, reaction);
                if (index <= last) ordered = false;
                last = index;
            }
            assert(ordered, "accelerated subset keeps vanilla order");

            // Signature.
            assert(ChemicalReactionSpeedRules.Signature(null) == string.Empty, "null signature");
            assert(ChemicalReactionSpeedRules.Signature(new ChemReaction[0]) == string.Empty, "empty signature");
            assert(ChemicalReactionSpeedRules.Signature(new[] { ChemReaction.AcidBaseNeutralization, ChemReaction.ProteinPrecipitation, ChemReaction.AcidBaseNeutralization })
                == "ProteinPrecipitation,AcidBaseNeutralization", "signature dedups and uses vanilla order");
            string lists = ChemicalReactionSpeedRules.DescribeLists();
            assert(lists.Contains("Boiling(Physical)") && lists.Contains("accelerated=[MicrobeHeat"), "describe lists");
        }
    }
}
