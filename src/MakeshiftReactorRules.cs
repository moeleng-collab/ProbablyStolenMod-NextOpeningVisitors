using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure rules for makeshift reactor enhancements: perk cost, uncapped upgrades, charge formula, global charge.
    /// </summary>
    internal static class MakeshiftReactorRules
    {
        internal const string PerkId = "makeshift_reactor";
        internal const int VanillaPerkCost = 1;
        internal const int EnhancedPerkCost = 2;
        internal const int VanillaMaxUpgrades = 18;
        internal const int VanillaBaseCharge = 1;
        internal const int VanillaMaxCharge = 4;
        internal const int UpgradesPerChargeStep = 5;
        internal const string ChargeModeGlobal = "global";
        internal const string ChargeModeAdjacent = "adjacent";
        internal const string ChargePhaseEarly = "early-before-machine-draw";
        internal const string ChargePhaseAfterDraw = "endnight-after-machine-draw";

        internal static int ResolvePerkCost(bool featureEnabled)
        {
            return featureEnabled ? EnhancedPerkCost : VanillaPerkCost;
        }

        internal static bool ShouldAllowUpgrade(bool featureEnabled, bool isReactor, int upgrades)
        {
            if (!isReactor) return false;
            if (featureEnabled) return true;
            return upgrades < VanillaMaxUpgrades;
        }

        /// <summary>
        /// True when vanilla CanUpgrade would return false for this reactor level.
        /// </summary>
        internal static bool WouldVanillaRejectUpgrade(bool isReactor, int upgrades)
        {
            if (!isReactor) return true;
            return upgrades >= VanillaMaxUpgrades;
        }

        /// <summary>
        /// Charge levels that legacy conversion fills from the old linear upgrade count.
        /// Mirrors ReactorUpgradeGraph.ConvertLegacy: Min(4, 1 + upgrades / 5) - 1.
        /// </summary>
        internal static int ConvertedLegacyChargeLevels(int legacyUpgrades)
        {
            if (legacyUpgrades <= 0) return 0;
            return Math.Min(VanillaMaxCharge, VanillaBaseCharge + legacyUpgrades / UpgradesPerChargeStep) - 1;
        }

        /// <summary>
        /// Old linear upgrade count, reconstructed from the 2026-12-13 upgrade graph.
        /// Unspent points and levels spent on decay, generation, junk repair and power output
        /// each count as one upgrade. Charge levels filled by legacy conversion do not, because
        /// those came from the same linear upgrades that filled decay. Charge levels the player
        /// later spends points on do count.
        /// </summary>
        internal static int ResolveEffectiveUpgrades(
            bool legacyConverted,
            int legacyUpgrades,
            int decayLevels,
            int points,
            int chargeLevels,
            int otherAssignedLevels)
        {
            int decay = decayLevels < 0 ? 0 : decayLevels;
            int pts = points < 0 ? 0 : points;
            int charge = chargeLevels < 0 ? 0 : chargeLevels;
            int other = otherAssignedLevels < 0 ? 0 : otherAssignedLevels;
            if (!legacyConverted)
                return decay + pts + charge + other;
            int extraCharge = charge - ConvertedLegacyChargeLevels(legacyUpgrades);
            if (extraCharge < 0) extraCharge = 0;
            return decay + pts + other + extraCharge;
        }

        internal static int ResolveChargePerNight(bool featureEnabled, int upgrades)
        {
            int level = upgrades < 0 ? 0 : upgrades;
            int vanilla = Math.Min(VanillaMaxCharge, VanillaBaseCharge + level / UpgradesPerChargeStep);
            if (!featureEnabled || level <= VanillaMaxUpgrades)
                return vanilla;
            return VanillaMaxCharge + (level - VanillaMaxUpgrades);
        }

        internal static bool ShouldChargeGlobally(bool featureEnabled)
        {
            return featureEnabled;
        }

        /// <summary>
        /// Enhanced mode charges after machine nightly draws so a full battery still nets demand-charge.
        /// </summary>
        internal static bool ShouldDeferGlobalChargeUntilAfterMachineDraw(bool featureEnabled)
        {
            return featureEnabled;
        }

        internal static string ChargeModeLabel(bool featureEnabled)
        {
            return featureEnabled ? ChargeModeGlobal : ChargeModeAdjacent;
        }

        internal static string ChargePhaseLabel(bool featureEnabled)
        {
            return featureEnabled ? ChargePhaseAfterDraw : ChargePhaseEarly;
        }

        internal static bool ShouldReplaceTooltip(bool featureEnabled, bool isReactor)
        {
            return featureEnabled && isReactor;
        }
    }
}
