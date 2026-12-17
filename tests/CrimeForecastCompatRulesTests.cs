using System;
using NextOpeningVisitors;

namespace NextOpeningVisitors.Tests
{
    internal static class CrimeForecastCompatRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            // Percent reduction / caps
            assert(CrimeForecastCompatRules.ApplyPercentReduction(100, 30) == 70, "100-30%");
            assert(CrimeForecastCompatRules.ApplyPercentReduction(5, 50) == 3, "5-50% AwayFromZero");
            assert(CrimeForecastCompatRules.ApplyPercentReduction(0, 30) == 0, "zero amount");
            assert(CrimeForecastCompatRules.ApplyPercentReduction(100, 0) == 100, "zero percent");
            assert(CrimeForecastCompatRules.LinePercentFromRank(0) == 0, "rank0");
            assert(CrimeForecastCompatRules.LinePercentFromRank(5) == 20, "rank5");
            assert(CrimeForecastCompatRules.LinePercentFromRank(30) == 95, "rank cap 95");
            assert(CrimeForecastCompatRules.ClampWhitewashPercent(100) == 90, "wash cap 90");

            // Crime scopes
            assert(CrimeForecastCompatRules.IsProficiencyContrabandCrime("FENCING"), "fencing washable");
            assert(!CrimeForecastCompatRules.IsProficiencyContrabandCrime("WEAPON_TRAFFICKING"), "weapon not washable");
            assert(CrimeForecastCompatRules.IsWeaponLineCrimeId("WEAPON_TRAFFICKING"), "weapon line id");
            assert(!CrimeForecastCompatRules.IsWeaponLineCrimeId("FENCING"), "fencing not weapon-line id");

            // Order: wash → smuggle → weapon
            int fencing = CrimeForecastCompatRules.ApplyProficiencyTradeReductions(
                100, "FENCING", 30, 20, 20, matchesWeaponCategory: true);
            assert(fencing == 56, "wash then smuggle on fencing");

            int weapon = CrimeForecastCompatRules.ApplyProficiencyTradeReductions(
                100, "WEAPON_TRAFFICKING", 30, 20, 20, matchesWeaponCategory: true);
            assert(weapon == 64, "smuggle then weapon on weapon trafficking");

            int noCat = CrimeForecastCompatRules.ApplyProficiencyTradeReductions(
                100, "WEAPON_TRAFFICKING", 30, 20, 20, matchesWeaponCategory: false);
            assert(noCat == 80, "weapon line skipped without weapon category");

            assert(CrimeForecastCompatRules.ApplyProficiencyTradeReductions(
                100, "DRUG_TRAFFICKING", 0, 0, 0, true) == 100, "all zero leaves amount");

            // Wilde fixer IV
            assert(CrimeForecastCompatRules.ApplyWildFixer4(1000) == 0, "1000 fixer IV to 0");
            assert(CrimeForecastCompatRules.ApplyWildFixer4(4000) == 1600, "4000 fixer IV");
            assert(CrimeForecastCompatRules.ApplyWildFixer4(0) == 0, "zero stays non-negative");
            assert(CrimeForecastCompatRules.ApplyWildFixer4(10) == 0, "small amount floors at 0");

            // Wilde price helpers
            assert(CrimeForecastCompatRules.ApplySalePriceBonus(100, 25) == 125, "+25%");
            assert(CrimeForecastCompatRules.ApplySalePriceBonus(100, 40) == 140, "stacked 40%");
            assert(CrimeForecastCompatRules.IsAlcoholOrTobacco(true, false, null), "alcohol type");
            assert(CrimeForecastCompatRules.IsAlcoholOrTobacco(false, false, "cheap_cigarette_pack"), "id cigarette");
            assert(CrimeForecastCompatRules.IsWaterItem(false, false, "bottle_water"), "id water");
            assert(CrimeForecastCompatRules.IsHandmadeWine(true, false, 1), "wine state 1");
            assert(!CrimeForecastCompatRules.IsHandmadeWine(true, true, 1), "counterfeit excluded");

            assert(CrimeForecastCompatRules.ParsePercentConfig("30%", 30) == 30, "parse 30%");
            assert(CrimeForecastCompatRules.ParsePercentConfig("50%", 30) == 50, "parse 50%");
            assert(CrimeForecastCompatRules.ParsePercentConfig("", 30) == 30, "empty fallback");
            assert(CrimeForecastCompatRules.MatchesWeaponCategory(
                true, false, false, false, false, false, false, false, false, false), "weapon type");
            assert(!CrimeForecastCompatRules.MatchesWeaponCategory(
                false, false, false, false, false, false, false, false, false, false), "no match");

            // ForecastTrade with compat fields
            var input = new TradeForecastInput
            {
                ProficiencyWhitewashPercent = 30,
                ProficiencySmuggleLinePercent = 20
            };
            input.Items.Add(new TradeItemForecastInput
            {
                NegotiatedValue = 100,
                ContrabandKind = TradeContrabandKind.Other
            });
            TradeForecastResult result = CrimeForecastRules.ForecastTrade(input);
            assert(result.AddedCrimeTotal == 56, "forecast trade wash+smuggle");
            assert(result.CrimeIncreases[SecData.CONTRABAND_TRAFFICKING] == 56, "other contraband id");

            var weaponInput = new TradeForecastInput { ProficiencyWeaponLinePercent = 20 };
            weaponInput.Items.Add(new TradeItemForecastInput
            {
                NegotiatedValue = 100,
                ContrabandKind = TradeContrabandKind.Weapon,
                MatchesWeaponCategory = true
            });
            assert(CrimeForecastRules.ForecastTrade(weaponInput).AddedCrimeTotal == 80, "weapon line only");

            // Night IV vs tier 3
            var nightIv = new NightForecastInput
            {
                EvidenceLevel = 90,
                UseFixer = true,
                FixerTier = 3,
                UseWildFixer4 = true
            };
            nightIv.CurrentCrimeAmounts.Add(4000);
            assert(CrimeForecastRules.ForecastNight(nightIv).AfterFixerCrimeTotal == 1600, "night uses IV not tier 3");

            var tier3 = new NightForecastInput
            {
                EvidenceLevel = 90,
                UseFixer = true,
                FixerTier = 3,
                UseWildFixer4 = false
            };
            tier3.CurrentCrimeAmounts.Add(1000);
            assert(CrimeForecastRules.ForecastNight(tier3).AfterFixerCrimeTotal == 350, "tier3 unchanged when IV off");

            // Vanilla path when compat zeros
            var vanilla = new TradeForecastInput();
            vanilla.Items.Add(new TradeItemForecastInput
            {
                NegotiatedValue = 200,
                IsStolen = true,
                StolenHeat = 50,
                ContrabandKind = TradeContrabandKind.Substance
            });
            TradeForecastResult dual = CrimeForecastRules.ForecastTrade(vanilla);
            assert(dual.CrimeIncreases[SecData.FENCING] == 100, "vanilla stolen");
            assert(dual.CrimeIncreases[SecData.DRUG_TRAFFICKING] == 200, "vanilla drug");
            assert(dual.AddedCrimeTotal == 300, "vanilla total");
        }
    }
}
