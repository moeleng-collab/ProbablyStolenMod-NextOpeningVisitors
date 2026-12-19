using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure rules for 「进阶化学家」. Purchase state lives in vanilla
    /// <c>PlayerStore.networkUpgrade</c>; this class only holds ids, prices and
    /// the enablement gate used by adapters.
    /// </summary>
    internal static class AdvancedChemistRules
    {
        internal const int FeatureId = 35;
        internal const string UpgradeId = "NEXTOPENING_ADVANCED_CHEMIST";
        /// <summary>
        /// Distinct from AutoEvidence's <c>nextopeningvisitors</c> source so
        /// <see cref="NetworkUpgrade.RemoveModUpgrades"/> can drop only this slot.
        /// </summary>
        internal const string Source = "nextopeningvisitors.advanced_chemist";
        internal const string PrerequisiteId = "RETIRED_CHEMIST";
        internal const string IconKey = "RETIRED_CHEMIST";
        internal const string Subtitle = "Referral";
        internal const int BaseCost = 3000;
        internal const int AlcoholTargetUl = 250000;
        internal const int MaxInstantPasses = 10000;
        internal const string WaterLiquidId = "water";
        internal const string AlcoholLiquidId = "alcohol";

        /// <summary>
        /// t414u: instant completion is triggered only by the scan action of the
        /// chemical composition scanner (<c>chem_scanner</c>), once per
        /// <c>ChemScannerUIManager.Open</c>. The per-second temperature tick,
        /// nightly simulation, the scanner panel's per-second refresh, and other
        /// scanners (for example the water scanner <c>aquascan</c>) never trigger it.
        /// </summary>
        internal static bool ShouldInstantCompleteOnTrigger(bool serviceActive, bool chemScannerScanAction)
        {
            return serviceActive && chemScannerScanAction;
        }

        /// <summary>
        /// t416u: while the chem scanner panel is open, the solution it currently
        /// shows keeps completing instantly on each one-second tick. The panel
        /// counts as open only while <c>panel.activeSelf</c> is true, and a
        /// container is current only when it is <c>currentScannedItem</c>.
        /// </summary>
        internal static bool ShouldInstantCompleteWhileScanned(bool serviceActive, bool panelOpen, bool isCurrentTarget)
        {
            return serviceActive && panelOpen && isCurrentTarget;
        }

        internal static bool IsEffectActive(bool featureEnabled, bool purchased)
        {
            return featureEnabled && purchased;
        }

        internal static int AlcoholTopUpUl(int currentAlcoholUl, int targetUl)
        {
            if (currentAlcoholUl >= targetUl) return 0;
            return targetUl - currentAlcoholUl;
        }

        internal static bool ShouldStopInstantLoop(bool passChanged, int passIndex, int maxPasses)
        {
            if (!passChanged) return true;
            if (passIndex + 1 >= maxPasses) return true;
            return false;
        }

        /// <summary>
        /// t413u lag fix: a step or pass counts as progress only when the liquid
        /// parts actually differ. The vanilla return value is not reliable:
        /// <c>HandleMicrobeHeat</c> and <c>HandleOrganicWasteHeat</c> return 1
        /// whenever the ingredient is present, even below the reaction temperature
        /// where nothing changes. <paramref name="reportedResult"/> is accepted so
        /// the rule is explicit that the return value is ignored.
        /// Snapshots come from <c>WaterHelper.GetLiquidParts</c>, which allocates a
        /// fresh array each call.
        /// </summary>
        internal static bool StepChangedLiquid(int reportedResult, int[]? before, int[]? after)
        {
            return LiquidPartsChanged(before, after);
        }

        internal static bool LiquidPartsChanged(int[]? before, int[]? after)
        {
            if (before == null || after == null) return !ReferenceEquals(before, after);
            if (before.Length != after.Length) return true;
            for (int i = 0; i < before.Length; i++)
            {
                if (before[i] != after[i]) return true;
            }
            return false;
        }
    }
}
