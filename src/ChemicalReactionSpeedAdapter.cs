using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    /// <summary>
    /// 「化学反应加速」: after vanilla <c>ChemicalHelper.HandleTemperatureReaction</c> runs its one
    /// step for a liquid container, run the drug production / purification steps
    /// <c>multiplier - 1</c> more times in vanilla order. Degradation, boiling and chlorine keep
    /// vanilla speed. Nothing is saved: turning the toggle off restores vanilla speed on the next tick.
    /// </summary>
    internal static class ChemicalReactionSpeedAdapter
    {
        private sealed class Track
        {
            internal string Signature = string.Empty;
            internal int Ticks;
        }

        private static readonly ConditionalWeakTable<GameItem, Track> Tracks =
            new ConditionalWeakTable<GameItem, Track>();

        private static bool _inNightly;
        private static int _nightlyExtraPasses;
        private static int _nightlyContainersHit;
        private static bool _warnedFailure;

        internal static int Multiplier => ChemicalReactionSpeedRules.DefaultMultiplier;

        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.ChemicalReactionSpeed);
        }

        internal static void Apply(bool enabled)
        {
            int extra = ChemicalReactionSpeedRules.ExtraPasses(enabled, Multiplier);
            DebugLog.Log(() =>
                "Chemical reaction speed feature enabled=" + enabled +
                " multiplier=" + Multiplier +
                " extraPassesPerTick=" + extra +
                (enabled ? string.Empty : " skip=" + ChemicalReactionSpeedRules.SkipFeatureOff + " (vanilla speed)") +
                " " + ChemicalReactionSpeedRules.DescribeLists());
        }

        internal static void OnNightlyStart()
        {
            _inNightly = true;
            _nightlyExtraPasses = 0;
            _nightlyContainersHit = 0;
            bool enabled = IsFeatureEnabled();
            DebugLog.Log(() =>
                "Chemical reaction speed nightly simulation start: vanillaTicks=360 enabled=" + enabled +
                " multiplier=" + Multiplier +
                (enabled ? string.Empty : " skip=" + ChemicalReactionSpeedRules.SkipFeatureOff));
        }

        internal static void OnNightlyEnd()
        {
            _inNightly = false;
            int passes = _nightlyExtraPasses;
            int hits = _nightlyContainersHit;
            DebugLog.Log(() =>
                "Chemical reaction speed nightly simulation end: extraPassesWithReaction=" + passes +
                " containerTicksAccelerated=" + hits);
        }

        internal static void AfterVanillaTick(GameItem? container)
        {
            // t414u: advanced chemist now completes reactions only for the solution
            // scanned with the chem scanner, so the 10x speed keeps working on ticks.
            bool enabled = IsFeatureEnabled();
            if (!enabled) return;

            bool hasContainer = container != null;
            bool empty = !hasContainer || WaterHelper.IsEmpty(container);
            string? skip = ChemicalReactionSpeedRules.SkipReason(enabled, Multiplier, hasContainer, empty);
            if (skip != null)
            {
                if (hasContainer) EndTrack(container!, skip);
                return;
            }

            int extra = ChemicalReactionSpeedRules.ExtraPasses(enabled, Multiplier);
            var hits = new List<ChemReaction>();
            bool changed = false;
            for (int pass = 0; pass < extra; pass++)
            {
                if (WaterHelper.IsEmpty(container)) break;
                bool passChanged = false;
                foreach (ChemReaction reaction in ChemicalReactionSpeedRules.AcceleratedOrder)
                {
                    if (RunStep(reaction, container!) > 0)
                    {
                        passChanged = true;
                        if (!hits.Contains(reaction)) hits.Add(reaction);
                    }
                }
                if (!passChanged) break;
                changed = true;
                if (_inNightly) _nightlyExtraPasses++;
            }

            if (changed)
            {
                if (_inNightly) _nightlyContainersHit++;
                ItemFeature? feature = WaterFeatureHelper.GetWaterFeature(container);
                WaterFeatureHelper.OnLiquidChanged(container, feature != null && feature.IsExposed());
            }

            UpdateTrack(container!, ChemicalReactionSpeedRules.Signature(hits));
        }

        internal static int RunStep(ChemReaction reaction, GameItem container)
        {
            switch (reaction)
            {
                case ChemReaction.MicrobeHeat: return ChemicalHelper.HandleMicrobeHeat(container);
                case ChemReaction.MicrobeAlcohol: return ChemicalHelper.HandleMicrobeAlcohol(container);
                case ChemReaction.OrganicWasteHeat: return ChemicalHelper.HandleOrganicWasteHeat(container);
                case ChemReaction.DreamCapMushExtraction: return ChemicalHelper.HandleDreamCapMushReaction(container);
                case ChemReaction.NightmareCapMushExtraction: return ChemicalHelper.HandleNightmareCapMushReaction(container);
                case ChemReaction.CoffeeExtractionSolvent: return ChemicalHelper.HandleCoffeeBeanExtractionSolvent(container);
                case ChemReaction.CoffeeExtractionWater: return ChemicalHelper.HandleCoffeeBeanExtractionWater(container);
                case ChemReaction.NomoreSynthesis: return ChemicalHelper.HandleNomoreReaction(container);
                case ChemReaction.OrganicWasteMineralization: return ChemicalHelper.HandleOrganicWasteMineralization(container);
                case ChemReaction.AcidBaseMicrobeKill: return ChemicalHelper.HandleAcidBaseMicrobeKill(container);
                case ChemReaction.StabilizingAgentSedimentation: return ChemicalHelper.HandleStabilizingAgentSedimentation(container);
                case ChemReaction.ProteinPrecipitation: return ChemicalHelper.HandleProteinPrecipitation(container);
                case ChemReaction.LipobondAgentSedimentation: return ChemicalHelper.HandleLipobondAgentSedimentation(container);
                case ChemReaction.AcidBaseNeutralization: return ChemicalHelper.HandleAcidBaseNeutralization(container);
                case ChemReaction.MethylolFantaSynthesis: return ChemicalHelper.HandleMethylolHeatReaction(container);
                default: return 0; // Degradation, boiling and chlorine are never re-run.
            }
        }

        private static void UpdateTrack(GameItem container, string signature)
        {
            Track track = Tracks.GetOrCreateValue(container);
            if (signature.Length == 0)
            {
                EndTrack(container, "no-reaction-left");
                return;
            }
            if (!string.Equals(track.Signature, signature, StringComparison.Ordinal))
            {
                if (track.Signature.Length > 0) LogSegmentEnd(container, track, "reaction-set-changed");
                track.Signature = signature;
                track.Ticks = 0;
                string label = ItemLabel(container);
                string temp = Temperature(container);
                bool nightly = _inNightly;
                DebugLog.Log(() =>
                    "Chemical reaction speed hit: container=" + label +
                    " temp=" + temp +
                    " reactions=[" + signature + "]" +
                    " multiplier=" + Multiplier +
                    " stepsPerTick vanilla=1 accelerated=" + Multiplier +
                    " requiredTimeFactor=" + (1.0 / Multiplier).ToString("0.###", CultureInfo.InvariantCulture) +
                    " nightly=" + nightly);
            }
            track.Ticks++;
        }

        private static void EndTrack(GameItem container, string reason)
        {
            if (!Tracks.TryGetValue(container, out Track track) || track.Signature.Length == 0) return;
            LogSegmentEnd(container, track, reason);
            track.Signature = string.Empty;
            track.Ticks = 0;
        }

        private static void LogSegmentEnd(GameItem container, Track track, string reason)
        {
            string label = ItemLabel(container);
            string signature = track.Signature;
            int ticks = track.Ticks;
            bool nightly = _inNightly;
            DebugLog.Log(() =>
                "Chemical reaction speed segment end: container=" + label +
                " reactions=[" + signature + "]" +
                " reason=" + reason +
                " acceleratedSeconds=" + ticks +
                " estVanillaSeconds=" + ChemicalReactionSpeedRules.EstimatedVanillaSeconds(ticks, Multiplier)
                    .ToString("0.#", CultureInfo.InvariantCulture) +
                " nightly=" + nightly);
        }

        internal static void WarnOnce(string where, Exception ex)
        {
            if (_warnedFailure) return;
            _warnedFailure = true;
            Debug.LogWarning("[NextOpeningVisitors] Chemical reaction speed " + where + " failed (vanilla tick kept): " + ex.Message);
            DebugLog.Log("Chemical reaction speed skip=exception where=" + where + " error=" + ex.GetType().Name + ": " + ex.Message);
        }

        private static string Temperature(GameItem container)
        {
            try
            {
                return container.GetTagReadonly("CONTAINER_TEMP_TAG").GetDouble()
                    .ToString("0.#", CultureInfo.InvariantCulture) + "C";
            }
            catch
            {
                return "?";
            }
        }

        private static string ItemLabel(GameItem item)
        {
            string name = item.name ?? "?";
            return name + "#" + item.uniqueId + "(" + (item.identifier ?? "?") + ")";
        }
    }

    [HarmonyPatch(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleTemperatureReaction))]
    internal static class ChemicalReactionSpeedTickPatch
    {
        private static void Postfix(GameItem container)
        {
            try
            {
                ChemicalReactionSpeedAdapter.AfterVanillaTick(container);
            }
            catch (Exception ex)
            {
                ChemicalReactionSpeedAdapter.WarnOnce("tick", ex);
            }
        }
    }

    [HarmonyPatch(typeof(ChemicalHelper), nameof(ChemicalHelper.RunNightlyChemicalSimulation))]
    internal static class ChemicalReactionSpeedNightlyPatch
    {
        private static void Prefix()
        {
            try { ChemicalReactionSpeedAdapter.OnNightlyStart(); }
            catch (Exception ex) { ChemicalReactionSpeedAdapter.WarnOnce("nightly-start", ex); }
        }

        // Finalizer (not Postfix) so the nightly flag is cleared even if vanilla throws.
        private static void Finalizer()
        {
            try { ChemicalReactionSpeedAdapter.OnNightlyEnd(); }
            catch (Exception ex) { ChemicalReactionSpeedAdapter.WarnOnce("nightly-end", ex); }
        }
    }
}
