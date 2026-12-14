using System;
using System.Collections.Generic;
using System.Text;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Every per-second liquid reaction that vanilla 0.46D runs from
    /// <c>ChemicalHelper.HandleTemperatureReaction</c>, in vanilla call order.
    /// </summary>
    internal enum ChemReaction
    {
        MicrobeHeat,
        MicrobeAlcohol,
        OrganicWasteHeat,
        DreamCapMushExtraction,
        NightmareCapMushExtraction,
        CoffeeExtractionSolvent,
        CoffeeExtractionWater,
        NomoreSynthesis,
        DreamCapExtractDegradation,
        DreamCapMushDegradation,
        NightmareCapExtractDegradation,
        NightmareCapMushDegradation,
        OrganicWasteMineralization,
        AcidBaseMicrobeKill,
        StabilizingAgentSedimentation,
        ProteinPrecipitation,
        LipobondAgentSedimentation,
        AcidBaseNeutralization,
        FantaHeatDegradation,
        MethylolFantaSynthesis,
        Chlorine,
        Boiling
    }

    internal enum ChemReactionCategory
    {
        /// <summary>Makes a drug active ingredient (extract, caffeine, nomore, fanta).</summary>
        DrugProduction,
        /// <summary>Removes or converts impurities while purifying a batch (acid/base, protein, sediments, microbes, organic waste).</summary>
        Purification,
        /// <summary>Overheating loss of an ingredient or product. Not a required reaction.</summary>
        Degradation,
        /// <summary>Physical process, not a chemical reaction (solvent boiling).</summary>
        Physical,
        /// <summary>Chlorine water disinfection with chlorine self-decay (water business).</summary>
        WaterDisinfection
    }

    /// <summary>
    /// Pure rules for 「化学反应加速」. Vanilla advances each reaction one step per container per
    /// one-second tick (and 360 ticks in the nightly simulation). Running the step
    /// <c>multiplier</c> times per tick makes the time any accelerated reaction needs
    /// <c>1 / multiplier</c> of vanilla at the same temperature.
    /// </summary>
    internal static class ChemicalReactionSpeedRules
    {
        /// <summary>Default was 2x (t259u); user changed it to 10x (t270u): required time is 1/10 of vanilla. Change here.</summary>
        internal const int DefaultMultiplier = 10;
        internal const int MaxMultiplier = 16;

        internal const string SkipFeatureOff = "feature-off";
        internal const string SkipMultiplier = "multiplier<=1";
        internal const string SkipNoContainer = "no-container";
        internal const string SkipEmpty = "empty-container";

        /// <summary>All reactions in vanilla <c>HandleTemperatureReaction</c> order.</summary>
        internal static readonly ChemReaction[] VanillaOrder =
        {
            ChemReaction.MicrobeHeat,
            ChemReaction.MicrobeAlcohol,
            ChemReaction.OrganicWasteHeat,
            ChemReaction.DreamCapMushExtraction,
            ChemReaction.NightmareCapMushExtraction,
            ChemReaction.CoffeeExtractionSolvent,
            ChemReaction.CoffeeExtractionWater,
            ChemReaction.NomoreSynthesis,
            ChemReaction.DreamCapExtractDegradation,
            ChemReaction.DreamCapMushDegradation,
            ChemReaction.NightmareCapExtractDegradation,
            ChemReaction.NightmareCapMushDegradation,
            ChemReaction.OrganicWasteMineralization,
            ChemReaction.AcidBaseMicrobeKill,
            ChemReaction.StabilizingAgentSedimentation,
            ChemReaction.ProteinPrecipitation,
            ChemReaction.LipobondAgentSedimentation,
            ChemReaction.AcidBaseNeutralization,
            ChemReaction.FantaHeatDegradation,
            ChemReaction.MethylolFantaSynthesis,
            ChemReaction.Chlorine,
            ChemReaction.Boiling
        };

        /// <summary>Accelerated subset, kept in vanilla order.</summary>
        internal static readonly ChemReaction[] AcceleratedOrder = BuildAcceleratedOrder();

        private static ChemReaction[] BuildAcceleratedOrder()
        {
            var list = new List<ChemReaction>();
            foreach (ChemReaction reaction in VanillaOrder)
                if (ShouldAccelerate(reaction)) list.Add(reaction);
            return list.ToArray();
        }

        internal static ChemReactionCategory Classify(ChemReaction reaction)
        {
            switch (reaction)
            {
                case ChemReaction.DreamCapMushExtraction:
                case ChemReaction.NightmareCapMushExtraction:
                case ChemReaction.CoffeeExtractionSolvent:
                case ChemReaction.CoffeeExtractionWater:
                case ChemReaction.NomoreSynthesis:
                case ChemReaction.MethylolFantaSynthesis:
                    return ChemReactionCategory.DrugProduction;
                case ChemReaction.MicrobeHeat:
                case ChemReaction.MicrobeAlcohol:
                case ChemReaction.OrganicWasteHeat:
                case ChemReaction.OrganicWasteMineralization:
                case ChemReaction.AcidBaseMicrobeKill:
                case ChemReaction.StabilizingAgentSedimentation:
                case ChemReaction.ProteinPrecipitation:
                case ChemReaction.LipobondAgentSedimentation:
                case ChemReaction.AcidBaseNeutralization:
                    return ChemReactionCategory.Purification;
                case ChemReaction.DreamCapExtractDegradation:
                case ChemReaction.DreamCapMushDegradation:
                case ChemReaction.NightmareCapExtractDegradation:
                case ChemReaction.NightmareCapMushDegradation:
                case ChemReaction.FantaHeatDegradation:
                    return ChemReactionCategory.Degradation;
                case ChemReaction.Boiling:
                    return ChemReactionCategory.Physical;
                default:
                    return ChemReactionCategory.WaterDisinfection;
            }
        }

        /// <summary>True for reactions a drug batch needs (production and purification).</summary>
        internal static bool ShouldAccelerate(ChemReaction reaction)
        {
            ChemReactionCategory category = Classify(reaction);
            return category == ChemReactionCategory.DrugProduction ||
                category == ChemReactionCategory.Purification;
        }

        internal static int ClampMultiplier(int multiplier)
        {
            if (multiplier < 1) return 1;
            return multiplier > MaxMultiplier ? MaxMultiplier : multiplier;
        }

        /// <summary>Extra reaction passes per vanilla tick; 0 restores vanilla speed.</summary>
        internal static int ExtraPasses(bool featureEnabled, int multiplier)
        {
            if (!featureEnabled) return 0;
            return ClampMultiplier(multiplier) - 1;
        }

        /// <summary>Required time after acceleration for a reaction that took <paramref name="vanillaSeconds"/>.</summary>
        internal static double AcceleratedSeconds(double vanillaSeconds, int multiplier)
        {
            if (vanillaSeconds <= 0) return 0;
            return vanillaSeconds / ClampMultiplier(multiplier);
        }

        /// <summary>Vanilla estimate from a measured accelerated duration (for debug logs).</summary>
        internal static double EstimatedVanillaSeconds(double acceleratedSeconds, int multiplier)
        {
            if (acceleratedSeconds <= 0) return 0;
            return acceleratedSeconds * ClampMultiplier(multiplier);
        }

        /// <summary>Why a tick is not accelerated, or null when it should be.</summary>
        internal static string? SkipReason(bool featureEnabled, int multiplier, bool hasContainer, bool containerEmpty)
        {
            if (!featureEnabled) return SkipFeatureOff;
            if (ClampMultiplier(multiplier) <= 1) return SkipMultiplier;
            if (!hasContainer) return SkipNoContainer;
            if (containerEmpty) return SkipEmpty;
            return null;
        }

        /// <summary>Stable text key for the set of reactions that fired in one tick.</summary>
        internal static string Signature(IEnumerable<ChemReaction>? hits)
        {
            if (hits == null) return string.Empty;
            var seen = new HashSet<ChemReaction>(hits);
            var builder = new StringBuilder();
            foreach (ChemReaction reaction in VanillaOrder)
            {
                if (!seen.Contains(reaction)) continue;
                if (builder.Length > 0) builder.Append(',');
                builder.Append(reaction.ToString());
            }
            return builder.ToString();
        }

        internal static string DescribeLists()
        {
            var accelerated = new List<string>();
            var skipped = new List<string>();
            foreach (ChemReaction reaction in VanillaOrder)
            {
                if (ShouldAccelerate(reaction)) accelerated.Add(reaction.ToString());
                else skipped.Add(reaction + "(" + Classify(reaction) + ")");
            }
            return "accelerated=[" + string.Join(",", accelerated) + "] vanillaSpeed=[" + string.Join(",", skipped) + "]";
        }
    }
}
