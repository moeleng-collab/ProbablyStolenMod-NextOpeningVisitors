using System.Collections.Generic;
using NextOpeningVisitors;

internal static class OneClickStockingRulesTests
{
    internal static void Run(System.Action<bool, string> assert)
    {
        TestIntentExclusions(assert);
        TestBudgetCap(assert);
        TestAllowanceCaps(assert);
        TestExactBudgetAndLargeFirst(assert);
        TestSearchLimitSettings(assert);
        TestSelectionDeterminism(assert);
        TestPackingAndValueInvariants(assert);
        TestProfitFormula(assert);
        TestToggleOffRules(assert);
        TestTabletLocalization(assert);
        TestMachineExclusions(assert);
        TestEdibleFoodTagStocking(assert);
        TestOfficialPostPlacementKeepFitting(assert);
    }

    private static void TestEdibleFoodTagStocking(System.Action<bool, string> assert)
    {
        string[] foodKotton = { "MATERIAL", "FILTER", "FOOD" };
        string[] plainKotton = { "MATERIAL", "FILTER" };
        string[] materialBuyer = { "MATERIAL" };
        string[] empty = { };

        assert(OneClickStockingRules.OfficialBuyerAcceptsItemTypes(
                foodKotton, materialBuyer, empty),
            "A MATERIAL buyer still accepts MATERIAL+FILTER+FOOD; the edible gene adds FOOD and does not replace MATERIAL");
        assert(OneClickStockingRules.OfficialBuyerAcceptsItemTypes(
                plainKotton, materialBuyer, empty),
            "The same fabric without FOOD remains accepted by a MATERIAL buyer");
        assert(!OneClickStockingRules.OfficialBuyerAcceptsItemTypes(
                foodKotton, materialBuyer, new[] { "FOOD" }),
            "Food must not be stocked to a customer who officially blacklists FOOD");
        assert(!OneClickStockingRules.OfficialBuyerAcceptsItemTypes(
                foodKotton, new[] { "WATER" }, empty),
            "A customer who does not buy MATERIAL still refuses the fabric, even when it also has FOOD");

        assert(OneClickStockingRules.UnitSaleForPlanning(65, 178, 65) == 65,
            "A genuine official unit sale of 65 on a 178-stack is not unwrapped");
        assert(OneClickStockingRules.UnitSaleForPlanning(11570, 178, 65) == 65,
            "A tooltip stack total of 178x65=11570 is planned as the unit sale 65");
        assert(OneClickStockingRules.UnitSaleForPlanning(12816, 178, 65) == 72,
            "A marked-up stack total (72x178) is planned as the per-unit 72, not 12816");
        assert(OneClickStockingRules.UnitSaleForPlanning(80, 10, 65) == 80,
            "A genuine unit sale that happens to be a multiple of a small stack is not divided");
        assert(OneClickStockingRules.PlannedTakeCount(178, 11570, 1, 171, 72) == 0,
            "Planning with the stack total 11570 against a remainder of 171 would skip the stack (the pre-fix failure)");
        assert(OneClickStockingRules.PlannedTakeCount(
                178, OneClickStockingRules.UnitSaleForPlanning(11570, 178, 65), 1, 171, 72) >= 1,
            "After unwrapping 11570, a 178 MATERIAL+FILTER+FOOD kotton-like stack is stockable when 171 remains");
        assert(OneClickStockingRules.IsEdibleProduceStockableForMaterialBuyer(
                foodKotton, 178, 11570, 65, 171, 1, 72),
            "Edible kotton fabric must be stockable for a MATERIAL buyer when remaining budget covers the official unit sale");
        assert(OneClickStockingRules.IsEdibleProduceStockableForMaterialBuyer(
                foodKotton, 178, 65, 65, 171, 1, 72),
            "The same stack is stockable when GetNegociatedValue already returns the genuine unit 65");
        assert(!OneClickStockingRules.IsEdibleProduceStockableForMaterialBuyer(
                foodKotton, 178, 65, 65, 64, 1, 72),
            "If remaining budget cannot cover even one unit, the food-tagged stack is correctly skipped");
    }

    private static void TestIntentExclusions(System.Action<bool, string> assert)
    {
        assert(OneClickStockingRules.MayShowStockButton(OfficialClientIntent.Buy, true, true),
            "BUY customers in buying mode can see one-click stocking");
        assert(OneClickStockingRules.MayShowStockButton(OfficialClientIntent.SellAndBuy, true, true),
            "SELLNBUY customers already in buying mode can see one-click stocking");
        assert(!OneClickStockingRules.MayShowStockButton(OfficialClientIntent.SellAndBuy, false, true),
            "SELLNBUY customers on the selling page do not see one-click stocking");
        assert(!OneClickStockingRules.MayShowStockButton(OfficialClientIntent.AppraisalService, true, true),
            "Appraisal customers never see one-click stocking");
        assert(!OneClickStockingRules.MayShowStockButton(OfficialClientIntent.Gunsmith, true, true),
            "Gunsmith customers never see one-click stocking");
        assert(OneClickStockingRules.IsExplicitlyExcludedIntent(OfficialClientIntent.AppraisalService) &&
            OneClickStockingRules.IsExplicitlyExcludedIntent(OfficialClientIntent.Gunsmith),
            "Appraisal and gunsmith intents are explicitly excluded");
        assert(!OneClickStockingRules.IsExplicitlyExcludedIntent(OfficialClientIntent.Buy),
            "BUY is not an excluded intent");
    }

    private static void TestBudgetCap(System.Action<bool, string> assert)
    {
        assert(OneClickStockingRules.RemainingBudget(false, 100, 40) == null,
            "No remaining-budget cap when the official client does not use a budget");
        assert(OneClickStockingRules.RemainingBudget(true, 2494, 0) == 2494,
            "Remaining budget equals the official budget when the counter is empty");
        assert(OneClickStockingRules.RemainingBudget(true, 2494, 2000) == 494,
            "Remaining budget subtracts the official sale total");
        assert(OneClickStockingRules.RemainingBudget(true, 2494, 3000) == 0,
            "Remaining budget is zero when the counter already exceeds the budget");
        assert(!OneClickStockingRules.WouldExceedBudget(false, 10, 9999),
            "Sale totals never exceed a budget the official client is not using");
        assert(!OneClickStockingRules.WouldExceedBudget(true, 2494, 2494),
            "A sale equal to the official budget is allowed");
        assert(OneClickStockingRules.WouldExceedBudget(true, 2494, 2495),
            "A sale one credit over the official budget is rejected");
        assert(!OneClickStockingRules.WouldExceedBudget(true, 1947, 1881) &&
            OneClickStockingRules.WouldExceedBudget(true, 1947, 1959),
            "The screenshot case rejects 1959 against the 1947 customer budget");
        assert(OneClickStockingRules.IsPlacementAccepted(0, false, true),
            "A fully merged stack is a successful placement and must still receive a budget check");
        assert(!OneClickStockingRules.IsPlacementAccepted(0, false, false) &&
            !OneClickStockingRules.IsPlacementAccepted(1, true, false),
            "Missing placement and partial leftovers are not treated as successful");
        assert(OneClickStockingRules.IsPlacementAccepted(0, false, false, true),
            "A split clone placed on a free counter slot is a successful placement");
        assert(OneClickStockingRules.StackTransferAmount(20, 35) == 15 &&
            OneClickStockingRules.StackTransferAmount(20, 20) == 0 &&
            OneClickStockingRules.StackTransferAmount(20, 10) == 0,
            "Only newly added stack units are included in a rollback");

        var candidates = new List<StockCandidate>
        {
            new StockCandidate("water", 1, 2000, 2),
            new StockCandidate("ration", 2, 600, 1),
            new StockCandidate("cup", 3, 100, 1),
        };
        OneClickStockingRules.SortCandidates(candidates);
        List<StockCandidate> chosen = OneClickStockingRules.SelectGreedy(candidates, 2494, 72);
        long sale = 0;
        foreach (StockCandidate item in chosen) sale += item.EstimatedSale;
        assert(sale <= 2494, "Greedy selection stays at or under the budget cap");
        assert(chosen.Count == 2 && sale == 2100,
            "Greedy selection skips a mid item that would exceed the budget and keeps a later item that still fits");

        List<StockCandidate> alreadyOver = OneClickStockingRules.SelectGreedy(candidates, 0, 72);
        assert(alreadyOver.Count == 0, "No further items are selected when remaining budget is zero");

        List<StockCandidate> unlimited = OneClickStockingRules.SelectGreedy(candidates, null, 72);
        assert(unlimited.Count == 3, "Without a budget cap, capacity is the only greedy limit");
    }

    private static void TestAllowanceCaps(System.Action<bool, string> assert)
    {
        assert(OneClickStockingRules.AllowedSaleCap(false, 100, StockingBudgetAllowance.Above10Percent) == null,
            "No value cap applies when the official client does not use a budget");
        assert(OneClickStockingRules.AllowedSaleCap(true, 2494, StockingBudgetAllowance.AtOrBelowBudget) == 2494,
            "The default cap is the official budget");
        assert(OneClickStockingRules.AllowedSaleCap(true, 2494, StockingBudgetAllowance.Above1Percent) == 2518,
            "1% of 2494 floors to 2518");
        assert(OneClickStockingRules.AllowedSaleCap(true, 2494, StockingBudgetAllowance.Above5Percent) == 2618,
            "5% of 2494 floors to 2618");
        assert(OneClickStockingRules.AllowedSaleCap(true, 2494, StockingBudgetAllowance.Above10Percent) == 2743,
            "10% of 2494 floors to 2743");
        assert(OneClickStockingRules.AllowedSaleCap(true, 99, StockingBudgetAllowance.Above1Percent) == 99,
            "1% of 99 floors back to 99");
        assert(OneClickStockingRules.AllowedSaleCap(true, 100, StockingBudgetAllowance.Above1Percent) == 101,
            "1% of 100 is 101");
        assert(OneClickStockingRules.AllowedSaleCap(true, 19, StockingBudgetAllowance.Above5Percent) == 19,
            "5% of 19 floors back to 19");
        assert(OneClickStockingRules.AllowedSaleCap(true, 20, StockingBudgetAllowance.Above5Percent) == 21,
            "5% of 20 is 21");
        assert(OneClickStockingRules.AllowedSaleCap(true, 9, StockingBudgetAllowance.Above10Percent) == 9,
            "10% of 9 floors back to 9");
        assert(OneClickStockingRules.AllowedSaleCap(true, 10, StockingBudgetAllowance.Above10Percent) == 11,
            "10% of 10 is 11");
        assert(OneClickStockingRules.AllowedSaleCap(true, 0, StockingBudgetAllowance.Above10Percent) == 0,
            "A zero budget stays a zero cap");
        assert(OneClickStockingRules.AllowedSaleCap(true, -5, StockingBudgetAllowance.Above10Percent) == 0,
            "A negative budget is clamped before the cap is computed");

        assert(!OneClickStockingRules.WouldExceedBudget(true, 100, 101, StockingBudgetAllowance.Above1Percent),
            "A sale equal to the 1% cap is allowed");
        assert(OneClickStockingRules.WouldExceedBudget(true, 100, 102, StockingBudgetAllowance.Above1Percent),
            "A sale one credit over the 1% cap is rejected");
        assert(OneClickStockingRules.WouldExceedBudget(true, 99, 100, StockingBudgetAllowance.Above1Percent),
            "When 1% floors to the original budget, one extra credit is rejected");
        assert(!OneClickStockingRules.WouldExceedBudget(true, 2494, 2618, StockingBudgetAllowance.Above5Percent),
            "A sale equal to the 5% cap is allowed");
        assert(OneClickStockingRules.WouldExceedBudget(true, 2494, 2619, StockingBudgetAllowance.Above5Percent),
            "A sale one credit over the 5% cap is rejected");
        assert(!OneClickStockingRules.WouldExceedBudget(false, 10, 9999, StockingBudgetAllowance.Above10Percent),
            "Raised caps still do not apply when the official client has no budget");
        assert(OneClickStockingRules.RemainingBudget(true, 100, 50, StockingBudgetAllowance.Above1Percent) == 51,
            "Remaining allowance subtracts the official sale total from the chosen cap");
        assert(OneClickStockingRules.RemainingBudget(true, 100, 200, StockingBudgetAllowance.Above10Percent) == 0,
            "Remaining allowance is zero when the counter already exceeds the raised cap");

        var candidates = new List<StockCandidate>
        {
            new StockCandidate("water", 1, 2000, 2),
            new StockCandidate("ration", 2, 150, 1),
            new StockCandidate("cup", 3, 100, 1),
        };
        OneClickStockingRules.SortCandidates(candidates);
        long? remaining = OneClickStockingRules.RemainingBudget(
            true, 2000, 0, StockingBudgetAllowance.Above5Percent);
        assert(remaining == 2100, "5% of 2000 leaves a 2100 remaining cap on an empty counter");
        List<StockCandidate> chosen = OneClickStockingRules.SelectGreedy(candidates, remaining, 72);
        long sale = 0;
        foreach (StockCandidate item in chosen) sale += item.EstimatedSale;
        assert(sale <= 2100 && sale == 2100 && chosen.Count == 2,
            "Greedy selection under a 5% cap skips a mid item that would exceed the floored cap");

        assert(OneClickStockingRules.ParseAllowanceOrDefault(null) == StockingBudgetAllowance.AtOrBelowBudget &&
            OneClickStockingRules.ParseAllowanceOrDefault("") == StockingBudgetAllowance.AtOrBelowBudget &&
            OneClickStockingRules.ParseAllowanceOrDefault("not-a-cap") == StockingBudgetAllowance.AtOrBelowBudget,
            "Missing or unknown cap values fall back to the original at-or-below-budget rule");
        assert(OneClickStockingRules.TryParseAllowance("atOrBelowBudget", out StockingBudgetAllowance parsed) &&
            parsed == StockingBudgetAllowance.AtOrBelowBudget,
            "Stable id atOrBelowBudget is recognized");
        assert(OneClickStockingRules.TryParseAllowance("above1Percent", out parsed) &&
            parsed == StockingBudgetAllowance.Above1Percent,
            "Stable id above1Percent is recognized");
        assert(OneClickStockingRules.TryParseAllowance("Above5Percent", out parsed) &&
            parsed == StockingBudgetAllowance.Above5Percent,
            "Enum names are recognized");
        assert(OneClickStockingRules.TryParseAllowance("10", out parsed) &&
            parsed == StockingBudgetAllowance.Above10Percent,
            "Numeric percent tokens are recognized");
        assert(OneClickStockingRules.TryParseAllowance("不高于顾客预算", out parsed) &&
            parsed == StockingBudgetAllowance.AtOrBelowBudget,
            "Chinese default cap label is recognized");
        assert(OneClickStockingRules.TryParseAllowance("高于 5%", out parsed) &&
            parsed == StockingBudgetAllowance.Above5Percent,
            "Chinese 5% cap label is recognized");
        assert(OneClickStockingRules.TryParseAllowance("Up to 1% above", out parsed) &&
            parsed == StockingBudgetAllowance.Above1Percent,
            "English 1% cap label is recognized");

        string[] locales = { "en", "zh", "ja", "de", "ru", "fr", "es", "pl", "ptBR", "ko", "it" };
        foreach (string locale in locales)
        {
            for (int i = 0; i < FeatureSettingsLocalization.StockingCapChoiceOrder.Length; i++)
            {
                StockingBudgetAllowance allowance = FeatureSettingsLocalization.StockingCapChoiceOrder[i];
                string label = FeatureSettingsLocalization.StockingCapChoice(allowance, locale);
                assert(OneClickStockingRules.TryParseAllowance(label, out parsed) && parsed == allowance,
                    $"Localized cap label for {allowance} in {locale} round-trips");
            }
        }

        assert(FeatureSettingsLocalization.Get("ui.stockingBudgetAllowance", "zh") == "一键上货总价值上限",
            "Chinese cap option label is 一键上货总价值上限");
        assert(FeatureSettingsLocalization.Get("ui.stockingCap.atOrBelowBudget", "en") ==
            "At or below customer budget",
            "English default cap choice is At or below customer budget");
        assert(!OneClickStockingRules.TryParseAllowance("2", out _),
            "Undefined numeric enum values are not treated as a cap");
    }

    private static void TestExactBudgetAndLargeFirst(System.Action<bool, string> assert)
    {
        var candidates = new List<StockCandidate>
        {
            new StockCandidate("big", 1, 100, 9),
            new StockCandidate("mid", 2, 80, 5),
            new StockCandidate("small", 3, 70, 1),
            new StockCandidate("other", 4, 60, 2),
        };
        OneClickStockingRules.SortCandidates(candidates);
        List<StockCandidate> exact = OneClickStockingRules.SelectGreedy(candidates, 150, 72);
        long exactSale = 0;
        foreach (StockCandidate item in exact) exactSale += item.EstimatedSale;
        assert(exactSale == 150 && exact.Count == 2 &&
            exact[0].Identifier == "mid" && exact[1].Identifier == "small",
            "An exact-budget pair wins over the large-first greedy single item");

        List<StockCandidate> fallback = OneClickStockingRules.SelectGreedy(candidates, 165, 72);
        assert(fallback.Count == 2 && fallback[0].Identifier == "big" && fallback[0].Cells == 9 &&
            fallback[0].EstimatedSale + fallback[1].EstimatedSale == 160,
            "When exact matching is impossible, the largest footprint is tried first");

        List<StockCandidate> unlimited = OneClickStockingRules.SelectGreedy(candidates, null, 72);
        assert(unlimited.Count == 4 && unlimited[0].Identifier == "big",
            "Without a budget, all large-first candidates fit in deterministic order");
        List<StockCandidate> noSpace = OneClickStockingRules.SelectGreedy(candidates, 150, 0);
        assert(noSpace.Count == 0, "No exact or fallback selection is allowed with zero counter cells");
        List<StockCandidate> noBudget = OneClickStockingRules.SelectGreedy(candidates, 0, 72);
        assert(noBudget.Count == 0, "Zero remaining budget selects nothing");
        List<StockCandidate> noCandidates = OneClickStockingRules.SelectGreedy(
            new List<StockCandidate>(), 150, 72);
        assert(noCandidates.Count == 0, "An empty candidate list returns an empty selection");
        List<StockCandidate> sameInput = OneClickStockingRules.SelectGreedy(candidates, 150, 72);
        assert(Keys(exact) == Keys(sameInput), "Exact-budget selection is deterministic");
        assert(OneClickStockingRules.MaxExactStates == 5000 &&
            OneClickStockingRules.MaxExactCandidates == 96 &&
            OneClickStockingRules.MaxExactStates * OneClickStockingRules.MaxExactCandidates <= 480000,
            "Exact search is bounded to 480000 state checks before large-first fallback");
        var stress = new List<StockCandidate>();
        for (int i = 0; i < 200; i++)
            stress.Add(new StockCandidate("stress" + i, i, (i % 97) + 1, 1));
        List<StockCandidate> bounded = OneClickStockingRules.SelectGreedy(stress, 100000, 72);
        assert(bounded.Count > 0 && bounded.Count <= 72,
            "A large candidate inventory falls back within the bounded search budget");

        assert(OneClickStockingRules.ShouldEnforceVarietyUniqueness(true), "Variety buyers enforce uniqueness");
        assert(!OneClickStockingRules.ShouldEnforceVarietyUniqueness(false), "Ordinary buyers do not enforce uniqueness");

        var varietyPool = new List<StockCandidate>
        {
            new StockCandidate("water_bottle", 1, 100, 4, 2),
            new StockCandidate("water_bottle", 2, 90, 4, 3),
            new StockCandidate("snack_bar", 3, 80, 2, 1),
            new StockCandidate("water_bottle", 4, 70, 4, 1),
            new StockCandidate("candy", 5, 60, 1, 5),
        };
        var blocked = new HashSet<string> { "candy" };
        List<StockCandidate> unique = OneClickStockingRules.ApplyVarietyUniqueness(varietyPool, blocked, enforce: true);
        assert(unique.Count == 2, "Variety uniqueness keeps one water_bottle and snack_bar, drops blocked candy and duplicate water");
        assert(unique[0].Identifier == "water_bottle" && unique[0].StableId == 1, "First sorted water_bottle is kept");
        assert(unique[1].Identifier == "snack_bar", "Different identifier remains");
        assert(!unique.Exists(c => c.Identifier == "candy"), "Blocked identity is omitted");
        assert(OneClickStockingRules.ApplyVarietyUniqueness(varietyPool, blocked, enforce: false).Count == varietyPool.Count,
            "Without enforce, the candidate list is unchanged in length");

        List<StockCandidate> greedyVariety = OneClickStockingRules.SelectGreedy(
            OneClickStockingRules.ApplyVarietyUniqueness(varietyPool, new HashSet<string>(), true),
            1000, 72);
        var greedyIds = new HashSet<string>();
        foreach (StockCandidate c in greedyVariety)
            assert(greedyIds.Add(c.Identifier), "Greedy selection over uniqueness-filtered candidates never repeats an identifier");
        assert(OneClickStockingRules.MayStockVarietyCandidate(true, "candy", blocked) == false,
            "Blocked identity cannot be stocked under variety rules");
        assert(OneClickStockingRules.MayStockVarietyCandidate(true, "juice", blocked),
            "Unrelated identity remains stockable");
        var remember = new HashSet<string>();
        OneClickStockingRules.RememberVarietyIdentity(remember, "juice");
        assert(remember.Contains("juice"), "Successful placement remembers the directory identity");


        assert(OneClickStockingRules.IsInsideToolbox(new[] { false, true }),
            "An item under a toolbox slot is excluded");
        assert(!OneClickStockingRules.IsInsideToolbox(null) &&
            !OneClickStockingRules.IsInsideToolbox(System.Array.Empty<bool>()) &&
            !OneClickStockingRules.IsInsideToolbox(new[] { false, false }),
            "Items outside a toolbox remain eligible");
        assert(OneClickStockingRules.ToolboxTag == "TOOLBOX_TAG" &&
            OneClickStockingRules.ToolboxSlotTag == "TOOLBOX_SLOT_TAG",
            "Official toolbox identifiers remain stable");
    }

    private static void TestSearchLimitSettings(System.Action<bool, string> assert)
    {
        try
        {
            StockingSearchSettings.CandidateLimit = 12;
            StockingSearchSettings.StateLimit = 345;
            assert(OneClickStockingRules.MaxExactCandidates == 12 &&
                OneClickStockingRules.MaxExactStates == 345,
                "Changed candidate and state limits immediately control exact search");

            var candidates = new List<StockCandidate>
            {
                new StockCandidate("big", 1, 100, 9),
                new StockCandidate("mid", 2, 80, 5),
                new StockCandidate("small", 3, 70, 1),
            };
            OneClickStockingRules.SortCandidates(candidates);

            StockingSearchSettings.CandidateLimit = 0;
            StockingSearchSettings.StateLimit = 5000;
            List<StockCandidate> noCandidates = OneClickStockingRules.SelectGreedy(candidates, 150, 72);
            assert(noCandidates.Count == 1 && noCandidates[0].Identifier == "big",
                "A zero candidate limit disables exact search and uses large-first fallback");

            StockingSearchSettings.CandidateLimit = 96;
            StockingSearchSettings.StateLimit = 0;
            List<StockCandidate> noStates = OneClickStockingRules.SelectGreedy(candidates, 150, 72);
            assert(noStates.Count == 1 && noStates[0].Identifier == "big",
                "A zero state limit disables exact search and uses large-first fallback");

            StockingSearchSettings.CandidateLimit = -1;
            StockingSearchSettings.StateLimit = -1;
            assert(StockingSearchSettings.CandidateLimit == 0 &&
                StockingSearchSettings.StateLimit == 0,
                "Negative limits are clamped to zero");

            StockingSearchSettings.CandidateLimit = 100001;
            StockingSearchSettings.StateLimit = 10000001;
            assert(StockingSearchSettings.CandidateLimit == StockingSearchSettings.MaxCandidateLimit &&
                StockingSearchSettings.StateLimit == StockingSearchSettings.MaxStateLimit &&
                StockingSearchSettings.CandidateLimit == 100000 &&
                StockingSearchSettings.StateLimit == 10000000,
                "Numeric input preserves the documented upper bounds without using ranged sliders");
        }
        finally
        {
            StockingSearchSettings.ResetToDefaults();
        }

        int localeCount = 0;
        int keyCount = 0;
        foreach (string locale in StockingSearchLocalization.Locales)
        {
            localeCount++;
            keyCount = 0;
            foreach (string key in StockingSearchLocalization.AllKeys)
            {
                keyCount++;
                assert(!string.IsNullOrWhiteSpace(StockingSearchLocalization.Get(key, locale)),
                    $"Search-limit localization {key} is present for {locale}");
                assert(StockingSearchLocalization.Get(key, "unknown-locale") ==
                    StockingSearchLocalization.Get(key, "en"),
                    $"Unknown locale falls back to English for {key}");
            }
        }
        assert(localeCount == 11 && keyCount == 4,
            "All four search-limit labels and tooltips cover eleven locales");
    }

    private static void TestSelectionDeterminism(System.Action<bool, string> assert)
    {
        var first = new List<StockCandidate>
        {
            new StockCandidate("b", 2, 100, 2),
            new StockCandidate("a", 1, 100, 1),
            new StockCandidate("c", 3, 90, 1),
            new StockCandidate("a", 4, 100, 1),
        };
        var second = new List<StockCandidate>(first);
        OneClickStockingRules.SortCandidates(first);
        OneClickStockingRules.SortCandidates(second);
        assert(first.Count == 4 && Keys(first) == Keys(second),
            "The same candidate list always sorts in the same order");
        assert(first[0].Identifier == "b" && first[0].Cells == 2,
            "The larger footprint is selected before a smaller item of the same value");
        assert(first[1].Identifier == "a" && first[1].StableId == 1 &&
            first[2].Identifier == "a" && first[2].StableId == 4,
            "Equal footprint and value fall back to identifier then stable id");
        assert(OneClickStockingRules.CompareCandidates(first[0], first[0]) == 0,
            "A candidate compares equal to itself");
    }

    private static void TestPackingAndValueInvariants(System.Action<bool, string> assert)
    {
        var candidates = new List<StockCandidate>
        {
            new StockCandidate("dense", 1, 300, 1),
            new StockCandidate("bulky", 2, 400, 4),
            new StockCandidate("mid", 3, 250, 2),
            new StockCandidate("skip-shape", 4, 900, 0),
        };
        OneClickStockingRules.SortCandidates(candidates);
        List<StockCandidate> chosen = OneClickStockingRules.SelectGreedy(candidates, 600, 4);
        long sale = 0;
        int cells = 0;
        bool includesZero = false;
        foreach (StockCandidate item in chosen)
        {
            sale += item.EstimatedSale;
            cells += item.Cells;
            if (item.Cells <= 0) includesZero = true;
        }
        assert(sale <= 600, "Selected sale total never exceeds the remaining budget");
        assert(cells <= 4, "Selected occupancy never exceeds remaining counter cells");
        assert(!includesZero && chosen.TrueForAll(item => item.Cells > 0),
            "Items with no official footprint are not selected");
        assert(chosen.Count >= 1 && chosen[0].Identifier == "bulky",
            "Existing counter space is filled from the large-footprint-first sorted list");
        List<StockCandidate> again = OneClickStockingRules.SelectGreedy(candidates, 600, 4);
        assert(Keys(chosen) == Keys(again), "Packing the same inputs is deterministic");
    }

    private static void TestProfitFormula(System.Action<bool, string> assert)
    {
        assert(TradeDealValueRules.SafeCost(100) == 100, "Positive official base value is kept");
        assert(TradeDealValueRules.SafeCost(0) == 0 && TradeDealValueRules.SafeCost(-15) == 0,
            "Missing or negative official base value is clamped to zero");
        assert(TradeDealValueRules.SumSales(new[] { 100, 50, 7 }) == 157,
            "Sale total is the integer sum already used by the official 总计");
        assert(TradeDealValueRules.SumCosts(new[] { 80L, -4L, 0L, 20L }) == 100,
            "Cost total sums clamped official base values");
        assert(TradeDealValueRules.Profit(2494, 2000) == 494, "Profit is sale total minus cost total");
        assert(TradeDealValueRules.Profit(0, 0) == 0, "An empty counter has zero profit");
        assert(TradeDealValueRules.Profit(80, 100) == -20 && TradeDealValueRules.IsLoss(-20),
            "Negative profit is preserved and marked as a loss");
        assert(!TradeDealValueRules.IsLoss(0) && !TradeDealValueRules.IsLoss(1),
            "Zero and positive profit are not losses");
        assert(TradeDealValueRules.Profit(
                TradeDealValueRules.SumSales(new[] { 15, 10 }),
                TradeDealValueRules.SumCosts(new[] { 10L, 8L })) == 7,
            "Multi-item profit uses the same rounded official sale integers the footer would add");

        assert(TradeDealValueRules.ItemCost(true, 80, 200) == 80,
            "A purchased item uses the paid price when it is below the official base value");
        assert(TradeDealValueRules.Profit(250, TradeDealValueRules.ItemCost(true, 80, 200)) == 170,
            "Selling a cheaply bought item profits against the paid price, not the higher base");
        assert(TradeDealValueRules.ItemCost(true, 200, 200) == 200,
            "A purchased item uses the paid price when it equals the official base value");
        assert(TradeDealValueRules.ItemCost(true, 300, 200) == 300,
            "A purchased item uses the paid price when it is above the official base value");
        assert(TradeDealValueRules.Profit(250, TradeDealValueRules.ItemCost(true, 300, 200)) == -50 &&
            TradeDealValueRules.IsLoss(-50),
            "Paying more than the official sale total is a loss against the paid price");
        assert(TradeDealValueRules.ItemCost(true, 0, 200) == 0,
            "A recorded paid price of zero is kept and does not fall back to the base value");
        assert(TradeDealValueRules.ItemCost(false, 0, 200) == 200,
            "A self-produced item with no purchase price uses the official base value");
        assert(TradeDealValueRules.ItemCost(false, 999, 180) == 180,
            "A missing purchase price ignores any unused paid-price argument and uses the base value");
        assert(TradeDealValueRules.ItemCost(false, 0, 0) == 0,
            "A missing purchase price and a missing base value cost zero");
        assert(TradeDealValueRules.ItemCost(true, -15, 200) == 0,
            "A negative recorded paid price is clamped to zero");

        long mixed = TradeDealValueRules.ComposedCost(10, new[]
        {
            TradeDealValueRules.ItemCost(true, 80, 200),
            TradeDealValueRules.ItemCost(false, 0, 50)
        });
        assert(mixed == 140,
            "A container without its own paid price adds the shell base to purchased and produced child costs");
        assert(TradeDealValueRules.ComposedCost(10, System.Array.Empty<long>()) == 10,
            "A composed cost with no children is just the shell base");
        assert(TradeDealValueRules.Profit(200, mixed) == 60,
            "Mixed-container profit subtracts the composed cost from the official sale total");
        assert(TradeDealValueRules.Profit(0, 0) == 0,
            "An empty counter still has zero profit after the cost rule change");

        // Screenshot-like large bottled water: paid 9, official empty base 9,
        // filled GetBaseValue 89 (80 water + 9 bottle). Water portion is 89-9,
        // not 89. Cost = 9 + 80 = 89.
        assert(TradeDealValueRules.WaterPortionBase(89, 9) == 80,
            "Water official base is filled GetBaseValue minus empty-container base");
        assert(TradeDealValueRules.LiquidContainerItemCost(true, 9, 9, 89, false) == 89,
            "Bought-empty-then-self-filled large bottle costs 9 + 80, not 9 and not 89-as-water-only");
        assert(TradeDealValueRules.Profit(214, 89) == 125,
            "If the official 总计 were the screenshot estimate 214, profit is 214 - 89");
        assert(TradeDealValueRules.LiquidContainerItemCost(true, 5, 9, 89, false) == 85,
            "A cheaper empty bottle plus self-filled water costs paid 5 + water 80");
        assert(TradeDealValueRules.LiquidContainerItemCost(true, 12, 9, 89, false) == 92,
            "An empty bottle bought slightly above catalog still adds official water base");
        assert(TradeDealValueRules.LiquidContainerItemCost(true, 9, 9, 9, true) == 9,
            "An unfilled bought empty bottle uses only the paid price");
        assert(TradeDealValueRules.LiquidContainerItemCost(true, 150, 9, 89, false) == 150,
            "A bottle bought already filled uses only the paid price and does not add water base again");
        assert(TradeDealValueRules.LiquidContainerItemCost(true, 50, 9, 89, false) == 50,
            "A bargained filled-bottle purchase is closer to filled base and stays paid-only");
        assert(TradeDealValueRules.LiquidContainerItemCost(false, 0, 9, 89, false) == 89,
            "A self-produced or unsourced filled bottle uses official GetBaseValue()");
        assert(TradeDealValueRules.IsPurchaseOfEmptyContainer(9, 9, 89),
            "Paid equal to official empty base is an empty-container purchase");
        assert(!TradeDealValueRules.IsPurchaseOfEmptyContainer(150, 9, 89),
            "A high paid price on a filled bottle is not treated as an empty purchase");
    }

    private static void TestToggleOffRules(System.Action<bool, string> assert)
    {
        assert(!OneClickStockingRules.MayShowStockButton(OfficialClientIntent.Buy, true, false),
            "Turning one-click stocking off hides the button even for a buying customer");
        var state = new FeatureSettingsState();
        assert(state.IsEnabled(ModFeature.OneClickStocking) && state.IsEnabled(ModFeature.TradeProfitRow),
            "Both new features default to on");
        state.Set(ModFeature.OneClickStocking, false);
        assert(!state.IsEnabled(ModFeature.OneClickStocking) && state.IsEnabled(ModFeature.TradeProfitRow),
            "Turning one-click stocking off leaves the profit row enabled");
        state.Set(ModFeature.TradeProfitRow, false);
        assert(!state.IsEnabled(ModFeature.OneClickStocking) && !state.IsEnabled(ModFeature.TradeProfitRow),
            "The two new features can be disabled independently");
    }

    private static void TestTabletLocalization(System.Action<bool, string> assert)
    {
        foreach (string locale in TradeTabletLocalization.Locales)
        {
            assert(!string.IsNullOrWhiteSpace(TradeTabletLocalization.StockButton(locale)),
                $"Stock button label is present for {locale}");
            assert(!string.IsNullOrWhiteSpace(TradeTabletLocalization.ProfitRow(locale)),
                $"Profit row label is present for {locale}");
        }
        assert(TradeTabletLocalization.StockButton("zh") == "一键上货",
            "Chinese stock button label is 一键上货");
        assert(TradeTabletLocalization.ProfitRow("zh") == "利润",
            "Chinese profit row label is 利润");
        assert(TradeTabletLocalization.StockButton("en") == "Stock",
            "English stock button label is Stock");
        assert(TradeTabletLocalization.ProfitRow("en") == "Profit",
            "English profit row label is Profit");
        assert(TradeTabletLocalization.ProfitRow("nl") == TradeTabletLocalization.ProfitRow("en"),
            "Unknown locales fall back to English tablet text");
    }

    private static string Keys(List<StockCandidate> items)
    {
        var parts = new List<string>(items.Count);
        foreach (StockCandidate item in items)
            parts.Add(item.Identifier + ":" + item.StableId + ":" + item.EstimatedSale + ":" + item.Cells);
        return string.Join("|", parts);
    }

    private static void TestMachineExclusions(System.Action<bool, string> assert)
    {
        assert(OneClickStockingRules.IsMachineHost(true, false, false, false, false),
            "InitMachinery's machinery tag marks a machine host");
        assert(OneClickStockingRules.IsMachineHost(false, true, false, false, false),
            "STANDARD_MACHINE_TAG marks a machine host");
        assert(OneClickStockingRules.IsMachineHost(false, false, true, false, false),
            "Game item type MACHINE marks a machine host");
        assert(OneClickStockingRules.IsMachineHost(false, false, false, true, false),
            "A MachineryPanelRow content window marks a machine host");
        assert(!OneClickStockingRules.IsMachineHost(false, false, false, true, false, true),
            "A STORAGE item is an ordinary container even after expansion creates a MachineryPanelRow");
        assert(!OneClickStockingRules.IsMachineHost(false, false, false, true, false, false, true),
            "An expandable ordinary backpack remains searchable after expansion creates a MachineryPanelRow");
        assert(OneClickStockingRules.IsMachineHost(true, false, false, true, false, false, true),
            "A machinery tag still wins over the expandable-backpack panel exception");
        assert(OneClickStockingRules.IsMachineHost(false, false, true, true, false, false, true),
            "A real MACHINE type still wins over the expandable-backpack panel exception");
        assert(OneClickStockingRules.IsMachineHost(true, false, false, true, false, true),
            "A machinery tag still wins over the STORAGE panel exception");
        assert(OneClickStockingRules.IsMachineHost(false, false, true, true, false, true),
            "A real MACHINE type still wins over the STORAGE panel exception");
        bool expandedStorageBayIsMachine = OneClickStockingRules.IsMachineHost(
            false, false, false, true, false, true);
        assert(OneClickStockingRules.MayRecurseIntoItemContents(
                expandedStorageBayIsMachine, false, false, true),
            "Daily goods inside an expanded STORAGE bay remain stocking candidates");
        assert(OneClickStockingRules.IsMachineHost(false, false, false, false, true),
            "RAS_TAG marks the recirculating aquaculture system as a machine host");
        assert(!OneClickStockingRules.IsMachineHost(false, false, false, false, false),
            "An ordinary inventory item is not a machine host");

        assert(!OneClickStockingRules.MayRecurseIntoItemContents(true, false, false, true),
            "Stocking must not recurse into a machine's inventories");
        assert(OneClickStockingRules.MayRecurseIntoItemContents(false, false, false, true),
            "Unlocked ordinary containers in main inventory may still be searched");
        assert(!OneClickStockingRules.MayRecurseIntoItemContents(false, true, false, true),
            "Locked ordinary containers are still not searched");

        assert(!OneClickStockingRules.IsInsideMachine(null),
            "A root inventory item is not inside a machine");
        assert(!OneClickStockingRules.IsInsideMachine(System.Array.Empty<bool>()),
            "No ancestors means the item is not inside a machine");
        assert(!OneClickStockingRules.IsInsideMachine(new[] { false, false }),
            "Ordinary parent containers are not machines");
        assert(OneClickStockingRules.IsInsideMachine(new[] { false, true }),
            "An item under a machine host is inside a machine");
        assert(!OneClickStockingRules.MayStockItemFromCurrentLocation(true),
            "Items inside a machine must not be one-click stocked");
        assert(OneClickStockingRules.MayStockItemFromCurrentLocation(false),
            "Items in main inventory or ordinary containers may still be stocked");

        // Playtest regression: customer buying water must not pull ras_water_tank
        // out of the recirculating aquaculture system (12000 ml, RAS_WATER_TANK_TAG).
        assert(OneClickStockingRules.RasWaterTankIdentifier == "ras_water_tank",
            "The official RAS tank identifier is ras_water_tank");
        assert(OneClickStockingRules.RasIdentifier == "ras",
            "The official RAS machine identifier is ras");
        assert(OneClickStockingRules.RasWaterTankTag == "RAS_WATER_TANK_TAG",
            "The official RAS tank tag is RAS_WATER_TANK_TAG");
        bool tankInsideRas = OneClickStockingRules.IsInsideMachine(new[] { true });
        assert(tankInsideRas && !OneClickStockingRules.MayStockItemFromCurrentLocation(tankInsideRas),
            "The installed RAS water tank is excluded from stocking");
        assert(OneClickStockingRules.MayStockItemFromCurrentLocation(false),
            "A loose item in main inventory is not excluded by the machine rule");

        assert(OneClickStockingRules.StackSale(65, 34) == 2210,
            "A 34-stack of 65-credit units is planned at 2210, not as a single 65-credit object");
        assert(OneClickStockingRules.StackSale(65, 0) == 0 &&
            OneClickStockingRules.StackSale(0, 34) == 0,
            "Zero units or a non-positive unit sale contribute nothing");
        assert(OneClickStockingRules.MaxAffordableUnits(34, 65, 200) == 3,
            "Remaining 200 credits buys 3 units at 65, not the whole 34-stack and not zero");
        assert(OneClickStockingRules.MaxAffordableUnits(34, 65, 2210) == 34,
            "When the remainder covers the whole stack, every unit is affordable");
        assert(OneClickStockingRules.MaxAffordableUnits(34, 65, 64) == 0,
            "A remainder smaller than one unit buys nothing");
        assert(OneClickStockingRules.MaxAffordableUnits(34, 65, null) == 34,
            "Without a value cap, the whole stack is affordable");
        assert(OneClickStockingRules.PlannedTakeCount(34, 65, 1, 200, 72) == 3,
            "Needed quantity is min(stack size, floor(remainder / unit sale)) when a cell remains");
        assert(OneClickStockingRules.PlannedTakeCount(34, 65, 1, 2210, 72) == 34,
            "The whole stack is taken when both value and space allow it");
        assert(OneClickStockingRules.PlannedTakeCount(34, 65, 1, 200, 0) == 0,
            "No units are planned when the stack needs a new cell and none remain");
        assert(OneClickStockingRules.PlannedTakeCount(34, 65, 0, 200, 0) == 3,
            "Merging into an existing counter stack uses no new cells and still respects the unit cap");

        var fabric = new List<StockCandidate>
        {
            new StockCandidate("kotton_fabric", 1, 65, 1, 34),
            new StockCandidate("ration", 2, 600, 1),
        };
        OneClickStockingRules.SortCandidates(fabric);
        List<StockCandidate> split = OneClickStockingRules.SelectGreedy(fabric, 200, 72);
        assert(split.Count == 1 && split[0].Identifier == "kotton_fabric" &&
            split[0].TakeCount == 3 && OneClickStockingRules.TakenSale(split[0]) == 195,
            "Greedy selection splits kotton_fabric to 3 units at 195 instead of skipping or taking 34");
        List<StockCandidate> whole = OneClickStockingRules.SelectGreedy(
            new List<StockCandidate> { new StockCandidate("kotton_fabric", 1, 65, 1, 5) },
            400, 72);
        assert(whole.Count == 1 && whole[0].TakeCount == 5 &&
            OneClickStockingRules.TakenSale(whole[0]) == 325,
            "A stack that fully fits the remainder is taken whole, without an extra split");
        List<StockCandidate> exactStack = OneClickStockingRules.SelectGreedy(
            new List<StockCandidate> { new StockCandidate("kotton_fabric", 1, 65, 1, 34) },
            195, 72);
        assert(exactStack.Count == 1 && exactStack[0].TakeCount == 3 &&
            OneClickStockingRules.TakenSale(exactStack[0]) == 195,
            "Exact search can fill the cap by taking 3 units from a 34-stack");
        List<StockCandidate> tooSmall = OneClickStockingRules.SelectGreedy(
            new List<StockCandidate> { new StockCandidate("kotton_fabric", 1, 65, 1, 34) },
            64, 72);
        assert(tooSmall.Count == 0,
            "A remainder smaller than one unit leaves the stack in inventory");

        assert(OneClickStockingRules.OfficialUnitsPlaced(3, 2) == 1 &&
            OneClickStockingRules.OfficialUnitsPlaced(3, 0) == 3 &&
            OneClickStockingRules.OfficialUnitsPlaced(3, 3) == 0,
            "Official leftover is requested minus placed, not an all-or-nothing failure");
        assert(OneClickStockingRules.ShouldKeepStockingTransfer(1, false) &&
            !OneClickStockingRules.ShouldKeepStockingTransfer(1, true) &&
            !OneClickStockingRules.ShouldKeepStockingTransfer(0, false),
            "An under-budget partial official transfer is kept; over-budget or empty ones are not");
        assert(OneClickStockingRules.RemainingTake(3, 1) == 2 &&
            OneClickStockingRules.RemainingTake(3, 3) == 0,
            "The same click continues until the planned take is filled");
        assert(OneClickStockingRules.SimulatePlannedStockingMove(34, 65, 1, 200, 72, 1) == 3,
            "One click of 34x65 against a 200 cap must land 3 units even when official accept transfers only 1 at a time");
        assert(OneClickStockingRules.SimulatePlannedStockingMove(34, 65, 1, 200, 72, 3) == 3,
            "The same 3 units land when official accept can transfer the full planned take in one call");
        assert(OneClickStockingRules.SimulatePlannedStockingMove(34, 65, 1, 200, 72, 1) != 1,
            "The playtest regression of landing only 1 unit per click is rejected");

        assert(!OneClickStockingRules.StockButtonInteractable(false, false, false, false),
            "The stock button is disabled at the cap when nothing more can be placed");
        assert(OneClickStockingRules.StockButtonInteractable(false, false, false, true),
            "The stock button is enabled when stocking can continue");
        assert(!OneClickStockingRules.MustRebuildOfficialTabletToSyncStockButton(),
            "Counter changes must resync the shared button on official sale-UI refresh, not only after Rebuild");
        assert(OneClickStockingRules.StockButtonInteractableAfterCounterChange(70, true),
            "After the cap, removing a counter item that leaves remainder, stock, and space re-enables the button");
        assert(!OneClickStockingRules.StockButtonInteractableAfterCounterChange(0, true),
            "If the official total is still at the cap after a removal, the button stays disabled");
        assert(!OneClickStockingRules.StockButtonInteractableAfterCounterChange(70, false),
            "If no eligible goods or free space remain after a removal, the button stays disabled");
        assert(OneClickStockingRules.StockButtonInteractableAfterCounterChange(null, true),
            "Without a value cap, a counter removal still leaves the button enabled when stock and space remain");
    }

    private static void TestOfficialPostPlacementKeepFitting(System.Action<bool, string> assert)
    {
        const long budget = 316;
        const long planningUnit = 61;
        const long officialUnit = 76;

        assert(!OneClickStockingRules.WouldExceedBudget(true, budget, 304),
            "4x76=304 is at or below budget 316 and must be allowed");
        assert(OneClickStockingRules.WouldExceedBudget(true, budget, 380),
            "5x76=380 exceeds budget 316 and must not be allowed");

        assert(OneClickStockingRules.PlannedTakeCount(8, planningUnit, 4, budget, 72) == 5,
            "In-storage unit 61 plans 5 because 5x61=305 fits budget 316");
        assert(OneClickStockingRules.OfficialUnitSaleFromDelta(0, 380, 5) == 76,
            "Official unit sale learned from tablet delta 0->380 over 5 units is 76");

        int kept = OneClickStockingRules.UnitsKeptUnderOfficialCap(5, officialUnit, 0, budget);
        assert(kept == 4,
            "A 5-unit step at official 76 under budget 316 must keep 4, not 0");
        assert(OneClickStockingRules.OverflowUnitsToRevert(5, kept) == 1,
            "The overflowing 1 unit is reverted; the whole 5-stack is not");
        assert(kept != 0,
            "Must not revert all 5 when 4 still fit");

        assert(OneClickStockingRules.PreferredAcceptRequest(5) == 1,
            "Accept requests prefer 1 unit so overflow reverts at most one unit");
        assert(OneClickStockingRules.PreferredAcceptRequest(0) == 0,
            "No accept is requested when nothing remains to take");
        assert(OneClickStockingRules.TightenPlannedTake(5, 1, 7, officialUnit, 240) == 4,
            "After learning official 76, remaining take shrinks so the fifth unit is not requested");
        assert(OneClickStockingRules.EffectiveSaleForCap(76, 304) == 304,
            "Accounted official-unit sale is used when the tablet total temporarily undercounts");

        assert(OneClickStockingRules.SimulateStockingWithLearnedOfficialSale(
                8, planningUnit, officialUnit, 4, budget, 72, 5) == 4,
            "Planning 61 then official 76 on budget 316 keeps 4 even if the counter could accept 5 at once");
        assert(OneClickStockingRules.SimulateStockingWithLearnedOfficialSale(
                8, planningUnit, officialUnit, 4, budget, 72, 1) == 4,
            "The same keep-4 result holds when official accepts 1 per call");
        assert(OneClickStockingRules.UnitsKeptUnderOfficialCap(1, 400, 0, budget) == 0,
            "A single unit that alone exceeds the cap is not kept");
    }

}
