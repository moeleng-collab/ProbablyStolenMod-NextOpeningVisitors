using System.Collections.Generic;
using NextOpeningVisitors;

internal static class LargeChemJarRulesTests
{
    internal static void Run(System.Action<bool, string> assert)
    {
        TestIdsAndToggle(assert);
        TestBatchCostAndVanillaOutput(assert);
        TestSplitPurityAndSpace(assert);
        TestNoRecombine(assert);
    }

    private static void TestIdsAndToggle(System.Action<bool, string> assert)
    {
        assert((int)ModFeature.LargeChemJars == 23 && LargeChemJarRules.FeatureId == 23,
            "Large chem jars use feature id 23 after pitcher filter swap");
        assert(LargeChemJarRules.DreamDustJarId == "dream_dust_jar" &&
            LargeChemJarRules.CaffeinePillJarId == "caffeine_pill_jar" &&
            LargeChemJarRules.DreamDustId == "dream_dust" &&
            LargeChemJarRules.CaffeinePillId == "caffeine_pill",
            "Official loose ids and locked jar ids are exact");
        assert(LargeChemJarRules.ShouldRegisterItems(true) &&
            LargeChemJarRules.ShouldRunBatchAndSplit(true) &&
            !LargeChemJarRules.ShouldRegisterItems(false) &&
            !LargeChemJarRules.ShouldRunBatchAndSplit(false),
            "The toggle gates item registration, batch production, and split");
        assert(LargeChemJarRules.JarIdForRecipe("dream_dust") == "dream_dust_jar" &&
            LargeChemJarRules.JarIdForRecipe("caffeine_pill") == "caffeine_pill_jar" &&
            LargeChemJarRules.JarIdForRecipe("nightmare_dust") == null &&
            LargeChemJarRules.RecipeIdForJar("dream_dust_jar") == "dream_dust" &&
            LargeChemJarRules.RecipeIdForJar("caffeine_pill_jar") == "caffeine_pill",
            "Only dream dust and caffeine pills map to large jars");
        assert(LargeChemJarRules.StreetStandardRecipeId("dream_dust_jar") == "dream_dust" &&
            LargeChemJarRules.StreetStandardRecipeId("caffeine_pill_jar") == "caffeine_pill" &&
            LargeChemJarRules.StreetStandardRecipeId("dream_dust") == "dream_dust" &&
            LargeChemJarRules.StreetStandardRecipeId("nightmare_dust") == null &&
            LargeChemJarRules.ShouldApplyStreetStandardBeforeFirstGrade(true, "dream_dust_jar") &&
            LargeChemJarRules.ShouldApplyStreetStandardBeforeFirstGrade(true, "caffeine_pill") &&
            !LargeChemJarRules.ShouldApplyStreetStandardBeforeFirstGrade(false, "dream_dust_jar"),
            "Jars apply official recipe street-standard composition before the first GradeProduct");
        assert(LargeChemJarLocalization.ItemName("dream_dust_jar", "zh") == "大罐梦尘" &&
            LargeChemJarLocalization.ItemName("dream_dust_jar", "en") == "Large Jar of Dream Dust" &&
            LargeChemJarLocalization.ItemName("caffeine_pill_jar", "zh") == "大罐咖啡因含片" &&
            LargeChemJarLocalization.ItemName("caffeine_pill_jar", "en") == "Large Jar of Caffeine Tablets" &&
            LargeChemJarLocalization.BatchButton("zh") == "批量产出" &&
            LargeChemJarLocalization.BatchButton("en") == "Batch Produce",
            "Chinese and English item names and the batch button are locked");
        assert(LargeChemJarLocalization.ItemName("dream_dust_jar", "ja") ==
            LargeChemJarLocalization.ItemName("dream_dust_jar", "en"),
            "Unsupported item-name locales fall back to English");
    }

    private static void TestBatchCostAndVanillaOutput(System.Action<bool, string> assert)
    {
        assert(LargeChemJarRules.VanillaOutputCount() == 1,
            "The official Output button still produces one loose unit when the feature is on");
        assert(LargeChemJarRules.RequiredVolumeUl("dream_dust") == 2000 &&
            LargeChemJarRules.RequiredVolumeUl("caffeine_pill") == 5000 &&
            LargeChemJarRules.BatchVolumeUl("dream_dust") == 40000 &&
            LargeChemJarRules.BatchVolumeUl("caffeine_pill") == 100000 &&
            LargeChemJarRules.UnitValue("dream_dust") == 18 &&
            LargeChemJarRules.UnitValue("caffeine_pill") == 10 &&
            LargeChemJarRules.BatchUnitValue("dream_dust") == 360 &&
            LargeChemJarRules.BatchUnitValue("caffeine_pill") == 200 &&
            LargeChemJarRules.UnitValue("dream_dust_jar") == 360 &&
            LargeChemJarRules.UnitValue("caffeine_pill_jar") == 200,
            "Batch reagents and price are 20 times one loose unit");
        assert(LargeChemJarRules.CanBatchOutput(true, "dream_dust", 40000, false, true, true) &&
            LargeChemJarRules.CanBatchOutput(true, "caffeine_pill", 100000, false, true, true) &&
            !LargeChemJarRules.CanBatchOutput(true, "dream_dust", 39999, false, true, true) &&
            !LargeChemJarRules.CanBatchOutput(true, "dream_dust", 40000, true, true, true) &&
            !LargeChemJarRules.CanBatchOutput(true, "dream_dust", 40000, false, true, false) &&
            !LargeChemJarRules.CanBatchOutput(true, "nightmare_dust", 80000, false, true, true) &&
            !LargeChemJarRules.CanBatchOutput(false, "dream_dust", 40000, false, true, true),
            "Batch output needs the feature, a matching recipe, 20x volume, a dry reagent when required, and room for the jar");
        assert(LargeChemJarRules.ShouldShowAddedBatchButton(true, "dream_dust") &&
            LargeChemJarRules.ShouldShowAddedBatchButton(true, "caffeine_pill") &&
            !LargeChemJarRules.ShouldShowAddedBatchButton(true, "nightmare_dust") &&
            !LargeChemJarRules.ShouldShowAddedBatchButton(false, "dream_dust") &&
            LargeChemJarRules.ShouldHandleOfficialBatchClick(true, "dream_dust") &&
            !LargeChemJarRules.ShouldHandleOfficialBatchClick(true, "fanta_pill") &&
            !LargeChemJarRules.ShouldHandleOfficialBatchClick(false, "caffeine_pill"),
            "An added batch button is only shown for the two recipes while the feature is on");
    }

    private static void TestSplitPurityAndSpace(System.Action<bool, string> assert)
    {
        var jar = new Dictionary<string, int>
        {
            ["dream_cap_extract"] = 36000,
            ["physical_contaminant"] = 4000
        };
        List<Dictionary<string, int>> shares = LargeChemJarRules.SplitComposition(jar, 20);
        assert(shares.Count == 20, "A jar splits into 20 loose units");
        int extract = 0, contaminant = 0;
        foreach (Dictionary<string, int> share in shares)
        {
            extract += share.GetValueOrDefault("dream_cap_extract", 0);
            contaminant += share.GetValueOrDefault("physical_contaminant", 0);
            assert(share.GetValueOrDefault("dream_cap_extract", 0) == 1800 &&
                share.GetValueOrDefault("physical_contaminant", 0) == 200,
                "Each loose unit inherits this batch's 90% purity composition");
        }
        assert(extract == 36000 && contaminant == 4000,
            "Split composition is conserved across the 20 loose units");

        var remainder = new Dictionary<string, int> { ["caffeine"] = 100003 };
        List<Dictionary<string, int>> leftover = LargeChemJarRules.SplitComposition(remainder, 20);
        assert(leftover[0]["caffeine"] == 5001 && leftover[2]["caffeine"] == 5001 &&
            leftover[3]["caffeine"] == 5000 && leftover[19]["caffeine"] == 5000 &&
            LargeChemJarRules.CompositionTotal(remainder) == 100003,
            "A composition remainder is given to the first leftover units and nothing is lost");

        assert(LargeChemJarRules.CanSplit(true, "dream_dust_jar", 16, 4) &&
            LargeChemJarRules.CanSplit(true, "caffeine_pill_jar", 20, 4) &&
            !LargeChemJarRules.CanSplit(true, "dream_dust_jar", 15, 4) &&
            !LargeChemJarRules.CanSplit(false, "dream_dust_jar", 16, 4) &&
            !LargeChemJarRules.CanSplit(true, "dream_dust", 16, 4),
            "A jar is not split when free cells plus its own 2x2 are fewer than 20, or when the feature is off");
    }

    private static void TestNoRecombine(System.Action<bool, string> assert)
    {
        assert(!LargeChemJarRules.CanRecombine(true, 20) &&
            !LargeChemJarRules.CanRecombine(true, 0) &&
            !LargeChemJarRules.CanRecombine(false, 20),
            "Loose units cannot be recombined into a large jar");
        assert(!LargeChemJarRules.ShouldShowAddedBatchButton(false, "caffeine_pill") &&
            !LargeChemJarRules.CanBatchOutput(false, "caffeine_pill", 100000, false, true, true) &&
            LargeChemJarRules.VanillaOutputCount() == 1,
            "Turning the feature off restores vanilla single output and hides added batch production");
    }
}
