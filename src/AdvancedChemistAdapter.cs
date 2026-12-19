using System;
using System.Collections.Generic;
using System.Globalization;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    /// <summary>
    /// 「进阶化学家」: registers the Wilde network slot, skips chemical-supply
    /// impurities, tops mini alcohol bottles to 250 ml pure alcohol, and finishes
    /// the 15 drug-production / purification reactions for the one solution
    /// currently shown in the chemical composition scanner panel, for as long as
    /// that panel stays open on it (t414u scan trigger, t416u held while open).
    /// </summary>
    internal static class AdvancedChemistAdapter
    {
        private static bool _registered;
        private static bool _warnedFailure;

        internal static bool IsFeatureEnabled()
        {
            return FeatureSettings.IsEnabled(ModFeature.AdvancedChemist);
        }

        internal static bool IsPurchased()
        {
            try
            {
                return ModHelper.IsNetworkUpgradeUnlocked(AdvancedChemistRules.UpgradeId);
            }
            catch (Exception ex)
            {
                WarnOnce("IsPurchased", ex);
                return false;
            }
        }

        internal static bool IsServiceActive()
        {
            try
            {
                return AdvancedChemistRules.IsEffectActive(IsFeatureEnabled(), IsPurchased());
            }
            catch (Exception ex)
            {
                WarnOnce("IsServiceActive", ex);
                return false;
            }
        }

        internal static void Apply(bool enabled)
        {
            try
            {
                if (enabled) EnsureRegistered();
                else Unregister();
                DebugLog.Log(() =>
                    "[advanced-chemist] Apply enabled=" + enabled +
                    " registered=" + _registered +
                    " purchased=" + IsPurchased() +
                    " active=" + IsServiceActive() +
                    " prerequisite=" + AdvancedChemistRules.PrerequisiteId +
                    " cost=" + AdvancedChemistRules.BaseCost);
            }
            catch (Exception ex)
            {
                WarnOnce("Apply", ex);
            }
        }

        internal static void EnsureRegistered()
        {
            var definition = new NetworkUpgrade(AdvancedChemistRules.UpgradeId)
            {
                cost = AdvancedChemistRules.BaseCost,
                state = 1,
                isRepeatable = false,
                cooldownCurrent = 0,
                cooldownDuration = 0,
                source = AdvancedChemistRules.Source,
                subtitle = AdvancedChemistRules.Subtitle,
                tab = NetworkUpgrade.DEFAULT_TAB,
                iconKey = AdvancedChemistRules.IconKey,
                titleProvider = () => AdvancedChemistLocalization.Title(LocHelper.GetCurrentLocaleCode()),
                descriptionProvider = () => AdvancedChemistLocalization.Description(LocHelper.GetCurrentLocaleCode())
            };
            definition.prerequisite.Add(AdvancedChemistRules.PrerequisiteId);
            NetworkUpgrade.RegisterModUpgrade(definition, null);
            _registered = true;
            DebugLog.Log(() =>
                "[advanced-chemist] registered id=" + AdvancedChemistRules.UpgradeId +
                " source=" + AdvancedChemistRules.Source +
                " prerequisite=" + AdvancedChemistRules.PrerequisiteId +
                " iconKey=" + AdvancedChemistRules.IconKey +
                " cost=" + AdvancedChemistRules.BaseCost);
        }

        internal static void Unregister()
        {
            int removed = NetworkUpgrade.RemoveModUpgrades(AdvancedChemistRules.Source);
            _registered = false;
            DebugLog.Log(() =>
                "[advanced-chemist] unregistered source=" + AdvancedChemistRules.Source +
                " removedDefinitions=" + removed);
        }

        internal static bool ShouldSkipImpurity()
        {
            return IsServiceActive();
        }

        internal static void AfterMiniAlcoholBottle(GameItem? bottle)
        {
            if (bottle == null || !IsServiceActive()) return;
            try
            {
                int waterBefore = WaterHelper.GetContaminantAmount(bottle, AdvancedChemistRules.WaterLiquidId);
                int alcoholBefore = WaterHelper.GetContaminantAmount(bottle, AdvancedChemistRules.AlcoholLiquidId);

                if (waterBefore > 0)
                {
                    bottle.ModifyTag(Liquid.GetCurrentPartFromId(AdvancedChemistRules.WaterLiquidId),
                        delegate (TagState state)
                        {
                            state.Enable().SetInt(0);
                        });
                }

                int alcoholNow = WaterHelper.GetContaminantAmount(bottle, AdvancedChemistRules.AlcoholLiquidId);
                int topUp = AdvancedChemistRules.AlcoholTopUpUl(alcoholNow, AdvancedChemistRules.AlcoholTargetUl);
                if (topUp > 0)
                    WaterHelper.AddLiquid(bottle, AdvancedChemistRules.AlcoholLiquidId, topUp);

                WaterFeatureHelper.UpdateWaterFeature(bottle, isExpose: false);

                int waterAfter = WaterHelper.GetContaminantAmount(bottle, AdvancedChemistRules.WaterLiquidId);
                int alcoholAfter = WaterHelper.GetContaminantAmount(bottle, AdvancedChemistRules.AlcoholLiquidId);
                DebugLog.Log(() =>
                    "[advanced-chemist] mini-alcohol purified bottle=" + ItemLabel(bottle) +
                    " water=" + waterBefore + "->" + waterAfter +
                    " alcohol=" + alcoholBefore + "->" + alcoholAfter +
                    " topUpUl=" + topUp);
            }
            catch (Exception ex)
            {
                WarnOnce("AfterMiniAlcoholBottle", ex);
            }
        }

        /// <summary>
        /// t413u: progress is judged by comparing liquid parts
        /// (<c>WaterHelper.GetLiquidParts</c>) before and after each step and each
        /// pass, not by the vanilla return value. A pass whose liquid parts did not
        /// change stops the loop, even if a reaction returned &gt; 0.
        /// </summary>
        /// <summary>
        /// Called once per scan action, from the <c>ChemScannerUIManager.Open</c> postfix.
        /// Completes reactions that are already running when the panel opens, so they
        /// do not wait for the next one-second tick. Later ticks are handled by
        /// <see cref="AfterContainerTick"/> while the panel stays open on this target.
        /// </summary>
        internal static void AfterChemScannerOpen(GameItem? target)
        {
            if (target == null) return;
            if (!IsServiceActive())
            {
                DebugLog.Log(() =>
                    "[advanced-chemist] chem-scan skip=service-inactive target=" + ItemLabel(target) +
                    " enabled=" + IsFeatureEnabled() + " purchased=" + IsPurchased());
                return;
            }
            DebugLog.Log(() =>
                "[advanced-chemist] chem-scan open target=" + ItemLabel(target) +
                " hold=while-panel-open");
            AfterVanillaTick(target);
        }

        /// <summary>
        /// t416u: true only while the chem scanner panel is open and shows exactly
        /// <paramref name="container"/>. Read live every time, so nothing is remembered:
        /// <c>Close()</c> hides the panel and clears <c>currentScannedItem</c>;
        /// <c>EmporiumEntry</c>'s sweep may hide the panel without <c>Close()</c>, so an
        /// inactive panel counts as closed even if <c>currentScannedItem</c> is still set;
        /// scanning another solution calls <c>Open</c> again and replaces <c>currentScannedItem</c>.
        /// </summary>
        internal static bool IsCurrentChemScanTarget(GameItem container)
        {
            ChemScannerUIManager? ui = ChemScannerUIManager.Instance;
            if (ui == null) return false;
            GameObject? panel = ui.panel;
            bool panelOpen = panel != null && panel.activeSelf;
            if (!panelOpen) return false;
            return ReferenceEquals(ui.currentScannedItem, container);
        }

        /// <summary>
        /// t416u: postfix of <c>ChemicalHelper.HandleTemperatureReaction</c> (the container's
        /// one-second tick, also used by the nightly simulation). Only the solution
        /// currently shown in an open chem scanner panel is completed; every other
        /// container returns after a panel check and one reference comparison.
        /// </summary>
        internal static void AfterContainerTick(GameItem? container)
        {
            if (container == null) return;
            if (!IsCurrentChemScanTarget(container)) return;
            if (!IsServiceActive()) return;
            AfterVanillaTick(container);
        }

        internal static void AfterVanillaTick(GameItem? container)
        {
            if (!IsServiceActive()) return;
            bool hasContainer = container != null;
            if (!hasContainer || WaterHelper.IsEmpty(container)) return;

            try
            {
                var hits = new List<ChemReaction>();
                bool changed = false;
                int passes = 0;
                bool hitLimit = false;
                string stopReason = "empty";

                for (int pass = 0; pass < AdvancedChemistRules.MaxInstantPasses; pass++)
                {
                    if (WaterHelper.IsEmpty(container))
                    {
                        stopReason = "empty";
                        break;
                    }
                    int[] passStart = WaterHelper.GetLiquidParts(container!);
                    int[] stepBefore = passStart;
                    foreach (ChemReaction reaction in ChemicalReactionSpeedRules.AcceleratedOrder)
                    {
                        int reported = ChemicalReactionSpeedAdapter.RunStep(reaction, container!);
                        int[] stepAfter = WaterHelper.GetLiquidParts(container!);
                        // Only a real change of the liquid parts counts as a hit.
                        if (AdvancedChemistRules.StepChangedLiquid(reported, stepBefore, stepAfter) &&
                            !hits.Contains(reaction))
                        {
                            hits.Add(reaction);
                        }
                        stepBefore = stepAfter;
                    }
                    int[] passEnd = stepBefore;
                    bool passChanged = AdvancedChemistRules.StepChangedLiquid(0, passStart, passEnd);
                    passes++;
                    if (passChanged) changed = true;
                    if (AdvancedChemistRules.ShouldStopInstantLoop(passChanged, pass, AdvancedChemistRules.MaxInstantPasses))
                    {
                        if (!passChanged)
                        {
                            stopReason = "unchanged";
                        }
                        else if (pass + 1 >= AdvancedChemistRules.MaxInstantPasses)
                        {
                            hitLimit = true;
                            stopReason = "limit";
                        }
                        break;
                    }
                }

                if (changed)
                {
                    ItemFeature? feature = WaterFeatureHelper.GetWaterFeature(container);
                    WaterFeatureHelper.OnLiquidChanged(container, feature != null && feature.IsExposed());
                }

                // Nothing is logged when the liquid never changed, so idle
                // containers with microbes or organic waste below temperature do
                // not write a line every second.
                if (changed && (hits.Count > 0 || hitLimit))
                {
                    string label = ItemLabel(container!);
                    string signature = ChemicalReactionSpeedRules.Signature(hits);
                    string reason = stopReason;
                    DebugLog.Log(() =>
                        "[advanced-chemist] instant-complete container=" + label +
                        " passes=" + passes +
                        " hitLimit=" + hitLimit +
                        " stop=" + reason +
                        " reactions=[" + signature + "]");
                }
            }
            catch (Exception ex)
            {
                WarnOnce("AfterVanillaTick", ex);
            }
        }

        internal static void WarnOnce(string where, Exception ex)
        {
            if (_warnedFailure) return;
            _warnedFailure = true;
            Debug.LogWarning("[NextOpeningVisitors] Advanced chemist " + where +
                " failed (vanilla kept): " + ex.Message);
            DebugLog.Log("[advanced-chemist] skip=exception where=" + where +
                " error=" + ex.GetType().Name + ": " + ex.Message);
        }

        private static string ItemLabel(GameItem item)
        {
            string name = item.name ?? "?";
            return name + "#" + item.uniqueId + "(" + (item.identifier ?? "?") + ")";
        }
    }

    [HarmonyPatch(typeof(PreBuildChemHelper), nameof(PreBuildChemHelper.SetImpurity))]
    internal static class AdvancedChemistSetImpurityPatch
    {
        private static bool Prefix(GameItem gameItem, int minImpurity, int maxImpurity)
        {
            try
            {
                if (!AdvancedChemistAdapter.ShouldSkipImpurity()) return true;
                DebugLog.Log(() =>
                    "[advanced-chemist] SetImpurity skipped bottle=" +
                    (gameItem != null ? (gameItem.identifier ?? gameItem.name ?? "?") : "null") +
                    " min=" + minImpurity + " max=" + maxImpurity);
                return false;
            }
            catch (Exception ex)
            {
                AdvancedChemistAdapter.WarnOnce("SetImpurity", ex);
                return true;
            }
        }
    }

    [HarmonyPatch(typeof(PreBuildChemHelper), nameof(PreBuildChemHelper.CreateMiniAlcoholBottle))]
    internal static class AdvancedChemistMiniAlcoholPatch
    {
        private static void Postfix(GameItem __result)
        {
            try
            {
                AdvancedChemistAdapter.AfterMiniAlcoholBottle(__result);
            }
            catch (Exception ex)
            {
                AdvancedChemistAdapter.WarnOnce("CreateMiniAlcoholBottle", ex);
            }
        }
    }

    /// <summary>
    /// t414u / t416u: opening the chemical composition scanner
    /// (<c>chem_scanner</c>, 成分光谱仪) on one target completes that target once.
    /// <c>ChemScannerUIManager.Open(scanner, target)</c> is called only from
    /// <c>MedsItemDirectory.ChemScanner</c>'s <c>onItemTargetItemFunc</c>.
    /// </summary>
    [HarmonyPatch(typeof(ChemScannerUIManager), nameof(ChemScannerUIManager.Open), new[] { typeof(GameItem), typeof(GameItem) })]
    internal static class AdvancedChemistChemScannerOpenPatch
    {
        private static void Postfix(GameItem scanner, GameItem water)
        {
            try
            {
                AdvancedChemistAdapter.AfterChemScannerOpen(water);
            }
            catch (Exception ex)
            {
                AdvancedChemistAdapter.WarnOnce("chem-scanner-open", ex);
            }
        }
    }

    /// <summary>
    /// t416u: while the chem scanner panel stays open, the solution it shows keeps
    /// completing its 15 drug-production / purification reactions after each
    /// one-second reaction tick, including reactions started after the panel opened.
    /// Closing the panel or scanning another solution ends it for the previous one.
    /// </summary>
    [HarmonyPatch(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleTemperatureReaction))]
    internal static class AdvancedChemistScanHoldTickPatch
    {
        private static void Postfix(GameItem container)
        {
            try
            {
                AdvancedChemistAdapter.AfterContainerTick(container);
            }
            catch (Exception ex)
            {
                AdvancedChemistAdapter.WarnOnce("scan-hold-tick", ex);
            }
        }
    }
}
