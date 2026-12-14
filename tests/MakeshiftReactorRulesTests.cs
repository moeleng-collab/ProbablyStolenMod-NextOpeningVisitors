using System;

namespace NextOpeningVisitors.Tests
{
    internal static class MakeshiftReactorRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            assert(MakeshiftReactorRules.ResolvePerkCost(false) == 1, "perk cost off");
            assert(MakeshiftReactorRules.ResolvePerkCost(true) == 2, "perk cost on");
            assert(!MakeshiftReactorRules.ShouldAllowUpgrade(false, true, 18), "vanilla blocks at 18");
            assert(MakeshiftReactorRules.ShouldAllowUpgrade(false, true, 17), "vanilla allows 17");
            assert(MakeshiftReactorRules.ShouldAllowUpgrade(true, true, 18), "enhanced allows 18");
            assert(MakeshiftReactorRules.ShouldAllowUpgrade(true, true, 99), "enhanced allows 99");
            assert(!MakeshiftReactorRules.ShouldAllowUpgrade(true, false, 0), "non-reactor denied");
            assert(MakeshiftReactorRules.WouldVanillaRejectUpgrade(true, 18), "vanilla reject at 18");
            assert(!MakeshiftReactorRules.WouldVanillaRejectUpgrade(true, 17), "vanilla accept 17");
            assert(MakeshiftReactorRules.ResolveChargePerNight(false, 0) == 1, "vanilla charge 0");
            assert(MakeshiftReactorRules.ResolveChargePerNight(false, 5) == 2, "vanilla charge 5");
            assert(MakeshiftReactorRules.ResolveChargePerNight(false, 15) == 4, "vanilla charge 15");
            assert(MakeshiftReactorRules.ResolveChargePerNight(false, 18) == 4, "vanilla charge 18");
            assert(MakeshiftReactorRules.ResolveChargePerNight(true, 18) == 4, "enhanced at cap still 4");
            assert(MakeshiftReactorRules.ResolveChargePerNight(true, 19) == 5, "enhanced 19 -> 5");
            assert(MakeshiftReactorRules.ResolveChargePerNight(true, 20) == 6, "enhanced 20 -> 6");
            assert(MakeshiftReactorRules.ResolveChargePerNight(true, 28) == 14, "enhanced 28 -> 14");
            assert(MakeshiftReactorRules.ConvertedLegacyChargeLevels(68) == 3, "legacy 68 fills 3 charge");
            assert(MakeshiftReactorRules.ConvertedLegacyChargeLevels(18) == 3, "legacy 18 fills 3 charge");
            assert(MakeshiftReactorRules.ConvertedLegacyChargeLevels(4) == 0, "legacy 4 fills 0 charge");
            assert(MakeshiftReactorRules.ResolveEffectiveUpgrades(true, 68, 18, 63, 3, 0) == 81, "legacy 68 plus 13 points");
            assert(MakeshiftReactorRules.ResolveEffectiveUpgrades(true, 68, 18, 50, 3, 0) == 68, "legacy 68 converted leftover");
            assert(MakeshiftReactorRules.ResolveEffectiveUpgrades(true, 68, 19, 62, 3, 0) == 81, "spending a point on decay keeps count");
            assert(MakeshiftReactorRules.ResolveEffectiveUpgrades(true, 68, 18, 62, 3, 1) == 81, "spending a point on generation keeps count");
            assert(MakeshiftReactorRules.ResolveEffectiveUpgrades(false, 0, 2, 1, 1, 0) == 4, "new reactor counts spent charge");
            assert(MakeshiftReactorRules.ResolveChargePerNight(true, 81) == 67, "effective 81 charge 67");
            assert(MakeshiftReactorRules.ShouldChargeGlobally(true), "global on");
            assert(!MakeshiftReactorRules.ShouldChargeGlobally(false), "global off");
            assert(MakeshiftReactorRules.ShouldDeferGlobalChargeUntilAfterMachineDraw(true), "defer on");
            assert(!MakeshiftReactorRules.ShouldDeferGlobalChargeUntilAfterMachineDraw(false), "defer off");
            assert(MakeshiftReactorRules.ChargeModeLabel(true) == "global", "mode global");
            assert(MakeshiftReactorRules.ChargeModeLabel(false) == "adjacent", "mode adjacent");
            assert(MakeshiftReactorRules.ChargePhaseLabel(true) == MakeshiftReactorRules.ChargePhaseAfterDraw, "phase after draw");
            assert(MakeshiftReactorRules.ChargePhaseLabel(false) == MakeshiftReactorRules.ChargePhaseEarly, "phase early");
            assert(MakeshiftReactorRules.ShouldReplaceTooltip(true, true), "tooltip replace");
            assert(!MakeshiftReactorRules.ShouldReplaceTooltip(false, true), "tooltip keep vanilla when off");
            assert(MakeshiftReactorRules.PerkId == "makeshift_reactor", "perk id");
            assert(MakeshiftReactorRules.VanillaPerkCost == 1 && MakeshiftReactorRules.EnhancedPerkCost == 2, "cost constants");
            assert(MakeshiftReactorRules.VanillaMaxUpgrades == 18 && MakeshiftReactorRules.VanillaMaxCharge == 4, "upgrade/charge constants");
            assert((int)ModFeature.MakeshiftReactorEnhancements == 28 &&
                Array.IndexOf(FeatureCatalog.All, ModFeature.MakeshiftReactorEnhancements) >= 0,
                "Makeshift reactor enhancements uses feature id 28 and has an independent toggle");
            assert(FeatureCatalog.Label(ModFeature.MakeshiftReactorEnhancements, "zh") == "简易反应堆增强",
                "Chinese makeshift reactor label");
            assert(FeatureCatalog.Label(ModFeature.MakeshiftReactorEnhancements, "en") == "Makeshift Reactor Enhancements",
                "English makeshift reactor label");
            assert(MakeshiftReactorLocalization.UpgradesLine(0, "zh").Contains("可无限升级"),
                "Chinese upgrades line mentions uncapped");
            assert(MakeshiftReactorLocalization.UpgradesLine(28, "zh").Contains("28"),
                "Chinese upgrades line shows current level");
            assert(!MakeshiftReactorLocalization.UpgradesLine(28, "zh").Contains("/"),
                "Chinese upgrades line has no slash cap");
            assert(MakeshiftReactorLocalization.ChargeLine(1, "zh").Contains("不要求相邻"),
                "Chinese charge line says no adjacency");
            assert(MakeshiftReactorLocalization.ChargeLine(14, "en").Contains("no adjacency"),
                "English charge line says no adjacency");
            assert(MakeshiftReactorLocalization.UpgradesLine(18, "en").Contains("uncapped"),
                "English upgrades line mentions uncapped");
        }
    }
}
