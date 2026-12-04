using System.Collections.Generic;
using NextOpeningVisitors;

internal static class SelectiveAdsorbentRulesTests
{
    internal static void Run(System.Action<bool, string> assert)
    {
        TestUseAndConservation(assert);
        TestNoTargetAndDurability(assert);
        TestObtainAndToggle(assert);
    }

    private static Dictionary<string, int> SampleParts(int heavy, int chemical, int water, int acid, int baseVol, int mush, int extract)
    {
        return new Dictionary<string, int>
        {
            ["heavy_metal"] = heavy,
            ["chemical_contaminant"] = chemical,
            ["water"] = water,
            ["acid"] = acid,
            ["base"] = baseVol,
            ["dream_cap_mush"] = mush,
            ["dream_cap_extract"] = extract
        };
    }

    private static void TestUseAndConservation(System.Action<bool, string> assert)
    {
        var parts = SampleParts(25000, 18000, 40000, 10000, 8000, 3000, 5000);
        SelectiveAdsorbentResult heavy = SelectiveAdsorbentRules.Apply(parts, "heavy_metal", 100);
        assert(heavy.Kind == SelectiveAdsorbentResultKind.Complete && heavy.RemovedUl == 25000 && heavy.DurabilitySpent == 25,
            "Heavy-metal adsorbent clears only heavy metal and spends 1 durability per mL");
        assert(SelectiveAdsorbentRules.VolumesMatchExceptTarget(parts, heavy.Parts, "heavy_metal", 25000) &&
            heavy.Parts["chemical_contaminant"] == 18000 && heavy.Parts["water"] == 40000 &&
            heavy.Parts["acid"] == 10000 && heavy.Parts["base"] == 8000 &&
            heavy.Parts["dream_cap_mush"] == 3000 && heavy.Parts["dream_cap_extract"] == 5000 &&
            !heavy.Parts.ContainsKey("extra_water"),
            "Non-target volumes including water, acids, bases, and dream-cap parts stay unchanged");
        assert(parts["heavy_metal"] == 25000, "Apply does not mutate the input dictionary");

        SelectiveAdsorbentResult chemical = SelectiveAdsorbentRules.Apply(parts, "chemical_contaminant", 100);
        assert(chemical.Kind == SelectiveAdsorbentResultKind.Complete && chemical.RemovedUl == 18000 &&
            chemical.Parts["heavy_metal"] == 25000,
            "Chemical-contaminant adsorbent does not remove heavy metal");

        assert(SelectiveAdsorbentRules.Apply(parts, "water", 100).Kind == SelectiveAdsorbentResultKind.Invalid &&
            SelectiveAdsorbentRules.Apply(parts, "acid", 100).Parts["acid"] == 10000,
            "An illegal target id is a no-op");
    }

    private static void TestNoTargetAndDurability(System.Action<bool, string> assert)
    {
        var clean = SampleParts(0, 0, 20000, 1000, 1000, 0, 0);
        SelectiveAdsorbentResult noTarget = SelectiveAdsorbentRules.Apply(clean, "heavy_metal", 80);
        assert(noTarget.Kind == SelectiveAdsorbentResultKind.NoTarget && noTarget.RemovedUl == 0 &&
            noTarget.DurabilitySpent == 0 && noTarget.Parts["water"] == 20000,
            "No target leaves volumes and durability unchanged");

        var dirty = SampleParts(40000, 0, 10000, 0, 0, 0, 0);
        SelectiveAdsorbentResult spent = SelectiveAdsorbentRules.Apply(dirty, "heavy_metal", 0);
        assert(spent.Kind == SelectiveAdsorbentResultKind.NoDurability && spent.RemovedUl == 0 &&
            spent.DurabilitySpent == 0 && spent.Parts["heavy_metal"] == 40000,
            "Zero durability does not remove anything");

        SelectiveAdsorbentResult exact = SelectiveAdsorbentRules.Apply(dirty, "heavy_metal", 40);
        assert(exact.Kind == SelectiveAdsorbentResultKind.Complete && exact.RemovedUl == 40000 &&
            exact.DurabilitySpent == 40,
            "Exact durability clears the target completely");

        SelectiveAdsorbentResult partial = SelectiveAdsorbentRules.Apply(dirty, "heavy_metal", 15);
        assert(partial.Kind == SelectiveAdsorbentResultKind.Partial && partial.RemovedUl == 15000 &&
            partial.DurabilitySpent == 15 && partial.Parts["heavy_metal"] == 25000,
            "Insufficient durability removes a partial volume and does not overspend");

        var remnant = SampleParts(400, 0, 5000, 0, 0, 0, 0);
        SelectiveAdsorbentResult remainder = SelectiveAdsorbentRules.Apply(remnant, "heavy_metal", 10);
        assert(remainder.Kind == SelectiveAdsorbentResultKind.Complete && remainder.RemovedUl == 400 &&
            remainder.DurabilitySpent == 1 && remainder.Parts["heavy_metal"] == 0,
            "A remainder under 1 mL costs 1 durability and can reach zero with no leftover");
    }

    private static void TestObtainAndToggle(System.Action<bool, string> assert)
    {
        string[] vanillaCommon = { "mini_alcohol", "mini_alcohol", "lipobond", "acid", "base" };
        string[] vanillaRestricted = { "fanta_precursor", "fanta_precursor", "reducing_agent" };

        List<string> commonOn = SelectiveAdsorbentRules.AppendUnpackProducts(true, "common_chemical", vanillaCommon);
        assert(commonOn.Count == 7 &&
            commonOn[0] == "mini_alcohol" && commonOn[4] == "base" &&
            commonOn[5] == SelectiveAdsorbentRules.HeavyMetalAdsorbentId &&
            commonOn[6] == SelectiveAdsorbentRules.ChemicalContaminantAdsorbentId,
            "Unpacking common chemical supplies appends both adsorbents after the vanilla reagents");

        List<string> commonOff = SelectiveAdsorbentRules.AppendUnpackProducts(false, "common_chemical", vanillaCommon);
        assert(commonOff.Count == 5 && commonOff[4] == "base",
            "A disabled toggle unpacks only the vanilla common-chemical reagents");

        List<string> restricted = SelectiveAdsorbentRules.AppendUnpackProducts(true, "restricted_chemical", vanillaRestricted);
        assert(restricted.Count == 3 &&
            restricted[0] == "fanta_precursor" && restricted[2] == "reducing_agent",
            "Unpacking restricted chemical supplies never adds adsorbents");

        assert(SelectiveAdsorbentRules.ExtraUnpackItemIds(true, "restricted_chemical").Count == 0 &&
            SelectiveAdsorbentRules.ExtraUnpackItemIds(false, "common_chemical").Count == 0,
            "Extras are limited to an enabled common-chemical unpack");

        assert(SelectiveAdsorbentRules.TargetIdForItem("heavy_metal_adsorbent") == "heavy_metal" &&
            SelectiveAdsorbentRules.TargetIdForItem("chemical_contaminant_adsorbent") == "chemical_contaminant" &&
            SelectiveAdsorbentRules.UnitValue == 65 &&
            SelectiveAdsorbentRules.InitialDurability == 100,
            "Item ids, price, and starting durability match the locked design");

        assert(!SelectiveAdsorbentRules.ShouldShowResultPrompt(SelectiveAdsorbentResultKind.Complete) &&
            !SelectiveAdsorbentRules.ShouldShowResultPrompt(SelectiveAdsorbentResultKind.Partial) &&
            !SelectiveAdsorbentRules.ShouldShowResultPrompt(SelectiveAdsorbentResultKind.NoTarget) &&
            !SelectiveAdsorbentRules.ShouldShowResultPrompt(SelectiveAdsorbentResultKind.NoDurability) &&
            !SelectiveAdsorbentRules.ShouldShowResultPrompt(SelectiveAdsorbentResultKind.Invalid),
            "Adsorbent cleaning never shows a player-facing info popup");
    }
}
