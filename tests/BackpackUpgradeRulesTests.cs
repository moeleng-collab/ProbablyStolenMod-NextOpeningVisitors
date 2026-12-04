using System;
using System.Collections.Generic;
using NextOpeningVisitors;

internal static class BackpackUpgradeRulesTests
{
    internal static void Run(Action<bool, string> assert)
    {
        var expected = new Dictionary<string, int[]>
        {
            ["fanny_pack"] = new[] { 9, 36, 64, 100 },
            ["satchel"] = new[] { 18, 40, 64, 96 },
            ["kids_backpack"] = new[] { 25, 49, 64, 99 },
            ["kids_backpack_large"] = new[] { 30, 49, 72, 99 },
            ["backpack_small"] = new[] { 36, 56, 72, 100 },
            ["backpack_medium"] = new[] { 54, 63, 81, 110 },
            ["backpack_medium_military"] = new[] { 54, 72, 80, 110 },
            ["backpack_large"] = new[] { 72, 90, 110, 121 },
            ["backpack_large_military"] = new[] { 77, 84, 96, 120 },
        };
        var expectedTotals = new Dictionary<string, int>
        {
            ["fanny_pack"] = 500, ["satchel"] = 480,
            ["kids_backpack"] = 495, ["kids_backpack_large"] = 495,
            ["backpack_small"] = 500, ["backpack_medium"] = 550,
            ["backpack_medium_military"] = 550, ["backpack_large"] = 605,
            ["backpack_large_military"] = 600,
        };

        BackpackUpgradePath[] paths = BackpackUpgradeRules.AllPaths();
        assert(paths.Length == 9, "Exactly nine ordinary backpacks are upgradeable");
        var totals = new List<int>();
        foreach (BackpackUpgradePath path in paths)
        {
            int[] areas = expected[path.Identifier];
            assert(BackpackUpgradeRules.IsSupported(path.Identifier), "Supported backpack: " + path.Identifier);
            assert(path.Sizes.Length == 4, "Base size plus three upgrades: " + path.Identifier);
            var increments = new HashSet<int>();
            for (int level = 0; level < 4; level++)
            {
                BackpackSize size = BackpackUpgradeRules.GetSize(path.Identifier, level);
                assert(size.Area == areas[level], $"Size table {path.Identifier} level {level}");
                if (level > 0)
                {
                    BackpackSize previous = path.Sizes[level - 1];
                    assert(size.Width >= previous.Width && size.Height >= previous.Height,
                        "Width and height never shrink: " + path.Identifier);
                    increments.Add(size.Area - previous.Area);
                }
            }
            assert(increments.Count == 3, "Each backpack has three distinct upgrade increments: " + path.Identifier);
            totals.Add(areas[3] - areas[0]);
            assert(BackpackUpgradeRules.GetTotalCapacity(path.Identifier, 3, 5) == expectedTotals[path.Identifier],
                "Fully upgraded five-page capacity: " + path.Identifier);
            assert(BackpackUpgradeRules.GetKitTabs(path.Identifier) == 1,
                "Each expansion kit adds one page: " + path.Identifier);

            for (int level = 0; level < 3; level++)
            {
                bool can = BackpackUpgradeRules.TryGetNextSize(path.Identifier, level,
                    out int nextLevel, out BackpackSize next, out int added);
                assert(can && nextLevel == level + 1 && next.Area == areas[level + 1] && added == areas[level + 1] - areas[level],
                    $"Next-size preview {path.Identifier} level {level}");
            }
            assert(!BackpackUpgradeRules.TryGetNextSize(path.Identifier, 3, out _, out _, out _),
                "No fourth size upgrade: " + path.Identifier);
        }

        for (int i = 1; i < totals.Count; i++)
            assert(totals[i] <= totals[i - 1], "Smaller backpacks receive at least as much total expansion");

        assert(BackpackUpgradeRules.GetTotalCapacity("fanny_pack", 0, 1) == 9,
            "A new fanny pack starts with nine cells on one page");
        assert(BackpackUpgradeRules.GetTotalCapacity("fanny_pack", 3, 1) == 100 &&
            BackpackUpgradeRules.GetTotalCapacity("fanny_pack", 0, 5) == 45,
            "Size and page upgrades compose in either order");
        assert(BackpackUpgradeRules.ClampLevel(-5) == 0 && BackpackUpgradeRules.ClampLevel(9) == 3,
            "Invalid size levels are clamped");
        assert(BackpackUpgradeRules.ClampExtraTabs(-1) == 0 && BackpackUpgradeRules.ClampExtraTabs(8) == 4,
            "Invalid extra tab counts are clamped");
        assert(BackpackUpgradeRules.ClampPages(0) == 1 && BackpackUpgradeRules.ClampPages(8) == 5,
            "Page counts are clamped to one through five");
        assert(!BackpackUpgradeRules.IsSupported("backpack_small_modular") &&
            !BackpackUpgradeRules.IsSupported("technician_backpack") &&
            !BackpackUpgradeRules.IsSupported("storage_bay") &&
            !BackpackUpgradeRules.IsSupported(null),
            "Modular, technician, storage and unknown items are excluded");
        assert(BackpackUpgradeRules.GetKitTabs("storage_bay") == 0,
            "The mod does not replace the official storage kit rule");
        assert(BackpackUpgradeRules.ShouldShowUpgradeInfo(true, true),
            "Upgrade info text shows when the feature is on for a supported backpack");
        assert(!BackpackUpgradeRules.ShouldShowUpgradeInfo(false, true) &&
            !BackpackUpgradeRules.ShouldShowUpgradeInfo(true, false) &&
            !BackpackUpgradeRules.ShouldShowUpgradeInfo(false, false),
            "Upgrade info text and upgrade UI stay hidden when the feature is off or the item is unsupported");
        assert(BackpackUpgradeRules.CanUpgradeSize(true, true, true, true, 0),
            "An owned base backpack can be upgraded");
        assert(!BackpackUpgradeRules.CanUpgradeSize(false, true, true, true, 0) &&
            !BackpackUpgradeRules.CanUpgradeSize(true, false, true, true, 0) &&
            !BackpackUpgradeRules.CanUpgradeSize(true, true, false, true, 0) &&
            !BackpackUpgradeRules.CanUpgradeSize(true, true, true, false, 0) &&
            !BackpackUpgradeRules.CanUpgradeSize(true, true, true, true, 3),
            "Size upgrade rejects disabled, unowned, unsupported, invalid and maxed targets");
        assert(BackpackUpgradeRules.CanUpgradePages(true, true, true, true, 1),
            "An owned one-page backpack can receive a page");
        assert(!BackpackUpgradeRules.CanUpgradePages(false, true, true, true, 1) &&
            !BackpackUpgradeRules.CanUpgradePages(true, false, true, true, 1) &&
            !BackpackUpgradeRules.CanUpgradePages(true, true, false, true, 1) &&
            !BackpackUpgradeRules.CanUpgradePages(true, true, true, false, 1) &&
            !BackpackUpgradeRules.CanUpgradePages(true, true, true, true, 5),
            "Page upgrade rejects disabled, unowned, unsupported, invalid and maxed targets");

        foreach (string locale in BackpackUpgradeLocalization.Locales)
        {
            foreach (string key in BackpackUpgradeLocalization.AllKeys)
                assert(!string.IsNullOrWhiteSpace(BackpackUpgradeLocalization.Get(key, locale, 0, 1)),
                    $"Backpack upgrade text {key} localized for {locale}");
            assert(BackpackUpgradeLocalization.SizeCurrent(locale, 0, new BackpackSize(3, 3)).Contains("3×3"),
                "Current size keeps dimensions for " + locale);
            assert(BackpackUpgradeLocalization.SizeNext(locale, new BackpackSize(6, 6), 27).Contains("27"),
                "Next size keeps added cells for " + locale);
            assert(BackpackUpgradeLocalization.PagesCurrent(locale, 5).Contains("5"),
                "Page count keeps amount for " + locale);
        }
        assert(BackpackUpgradeLocalization.SizeMax("nl") == BackpackUpgradeLocalization.SizeMax("en"),
            "Unknown backpack upgrade locale uses English");
        assert(BackpackUpgradeLocalization.SizeCurrent("zh", 0, new BackpackSize(3, 3)) == "尺寸：3×3（等级 0/3）",
            "Chinese current size text is exact");
        assert(BackpackUpgradeLocalization.SizeIngotHint("zh") == "使用金属锭进行背包扩容",
            "Chinese metal-ingot hint uses the requested wording");
        assert(BackpackUpgradeLocalization.SizeIngotHint("en") == "Use Metal Ingots to expand backpack size",
            "English metal-ingot hint is the natural equivalent");
        assert(BackpackUpgradeLocalization.SizeIngotHint("nl") == BackpackUpgradeLocalization.SizeIngotHint("en"),
            "Unknown locale uses the English metal-ingot hint");
        assert(BackpackUpgradeRules.ShouldShowUpgradeInfo(true, true),
            "The metal-ingot hint is shown with the upgrade info when the feature is on");
        assert(!BackpackUpgradeRules.ShouldShowUpgradeInfo(false, true) &&
            !BackpackUpgradeRules.ShouldShowUpgradeInfo(true, false),
            "The metal-ingot hint stays hidden when the feature is off or the item is unsupported");
    }
}
