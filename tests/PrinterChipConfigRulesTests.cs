using System;
using System.Collections.Generic;
using NextOpeningVisitors;

internal static class PrinterChipConfigRulesTests
{
    internal static void Run(Action<bool, string> assert)
    {
        assert(PrinterChipConfigRules.DataKey == "printer_chip_config.v1" &&
            PrinterChipConfigRules.SchemaVersion == 2 &&
            PrinterChipConfigRules.SelectedChipTag == "NOI_PRINTER_SELECTED_CHIP_ID" &&
            PrinterChipConfigRules.ProxyTag == "NOI_PRINTER_CHIP_PROXY_TAG" &&
            PrinterChipConfigRules.PrinterItemId == "printer" &&
            PrinterChipConfigRules.ChipTag == "PRINTER_CHIP_TAG",
            "Printer chip config uses stable save, tag and official identifier constants");

        assert(PrinterChipConfigRules.ResolveAccessMode(false, true, 3) == PrinterChipAccessMode.VanillaPhysical,
            "Feature off stays physical");
        assert(PrinterChipConfigRules.ResolveAccessMode(true, false, 0) == PrinterChipAccessMode.VanillaPhysical,
            "No programmable chip stays physical");
        assert(PrinterChipConfigRules.ResolveAccessMode(true, true, 0) == PrinterChipAccessMode.VanillaPhysical,
            "Owned but unscanned stays physical");
        assert(PrinterChipConfigRules.ResolveAccessMode(true, true, 2) == PrinterChipAccessMode.FreeSelect,
            "Owned and scanned enables free select");
        assert(PrinterChipConfigRules.ShouldUseFeatureUi(true, true, 1) &&
            !PrinterChipConfigRules.ShouldUseFeatureUi(true, true, 0) &&
            !PrinterChipConfigRules.ShouldUseFeatureUi(false, true, 5),
            "Feature UI requires free-select mode");
        assert(PrinterChipConfigRules.ParseMemoryString(null).Count == 0 &&
            string.Join(",", PrinterChipConfigRules.ParseMemoryString("a;b;a;programmable_printer_chip")) == "a,b",
            "Memory parse splits, dedupes, and drops programmable id");

        assert(PrinterChipConfigRules.ChipKey("printer_chip_pistol") == "printer_chip_pistol" &&
            PrinterChipConfigRules.ChipKey("") == null &&
            PrinterChipConfigRules.ChipKey(null) == null &&
            PrinterChipConfigRules.IsChipKey("printer_chip_pistol") &&
            !PrinterChipConfigRules.IsChipKey(null) &&
            !PrinterChipConfigRules.IsChipKey(""),
            "Chip identity is the official item identifier");

        var unlocked = new HashSet<string>(StringComparer.Ordinal);
        assert(!PrinterChipConfigRules.CanRegister(true, "printer_chip_pistol", unlocked) &&
            !PrinterChipConfigRules.TryRegister(true, "printer_chip_pistol", unlocked),
            "Drag-register consume is retired");
        unlocked.Add("printer_chip_pistol");
        assert(!PrinterChipConfigRules.CanRegister(false, "printer_chip_rds", unlocked) &&
            !PrinterChipConfigRules.TryRegister(false, "printer_chip_rds", unlocked) &&
            !unlocked.Contains("printer_chip_rds"),
            "Registration stays ignored");
        assert(!PrinterChipConfigRules.CanRegister(true, null, unlocked) &&
            !PrinterChipConfigRules.CanRegister(true, "", unlocked) &&
            !PrinterChipConfigRules.CanRegister(true, "x", null!),
            "Non-chip or missing keys cannot be registered");

        var busy = PrinterChipConfigRules.BusySelectedKeys(new[]
        {
            (true, "printer_chip_pistol"),
            (false, "printer_chip_rds"),
            (true, (string?)null),
            (true, "printer_chip_pistol")
        });
        assert(busy.Contains("printer_chip_pistol") && !busy.Contains("printer_chip_rds") && busy.Count == 1,
            "A chip selected on a busy printer is locked for withdrawal");
        assert(!PrinterChipConfigRules.CanUnregister(true, "printer_chip_pistol", unlocked, busy) &&
            !PrinterChipConfigRules.TryUnregister(true, "printer_chip_pistol", unlocked, busy) &&
            unlocked.Contains("printer_chip_pistol"),
            "A chip in use on a busy printer cannot be withdrawn");
        assert(PrinterChipConfigRules.CanUnregister(true, "printer_chip_pistol", unlocked, new HashSet<string>(StringComparer.Ordinal)) &&
            PrinterChipConfigRules.TryUnregister(true, "printer_chip_pistol", unlocked, new HashSet<string>(StringComparer.Ordinal)) &&
            !unlocked.Contains("printer_chip_pistol"),
            "A registered chip can be withdrawn when no busy printer is using it");
        assert(!PrinterChipConfigRules.CanUnregister(true, "missing", unlocked, busy) &&
            !PrinterChipConfigRules.CanUnregister(false, "printer_chip_pistol", unlocked, busy),
            "Withdrawal requires the feature to be on and the chip to be registered");

        unlocked.Add("printer_chip_pistol");
        unlocked.Add("printer_chip_rds");
        assert(PrinterChipConfigRules.CanSelect(true, false, "printer_chip_pistol", unlocked) &&
            !PrinterChipConfigRules.CanSelect(true, true, "printer_chip_pistol", unlocked) &&
            !PrinterChipConfigRules.CanSelect(false, false, "printer_chip_pistol", unlocked) &&
            !PrinterChipConfigRules.CanSelect(true, false, "unknown", unlocked) &&
            !PrinterChipConfigRules.CanSelect(true, false, "programmable_printer_chip", unlocked),
            "Select only assigns an available recipe on an idle printer while free-select is active");
        assert(!PrinterChipConfigRules.CanSelect(true, false, "printer_chip_pistol", unlocked, key => key != "printer_chip_pistol"),
            "Select hides chips whose definitions are currently unavailable");

        List<string> rows = PrinterChipConfigRules.VisibleRows(
            new[] { "printer_chip_rds", "ammo_missing", "printer_chip_pistol", "printer_chip_rds", "" },
            key => key != "ammo_missing");
        assert(rows.Count == 2 && rows[0] == "printer_chip_pistol" && rows[1] == "printer_chip_rds",
            "The shared list is unique, sorted, and skips unavailable definitions");
        assert(PrinterChipConfigRules.VisibleRows(null, null).Count == 0 &&
            PrinterChipConfigRules.VisibleRows(Array.Empty<string>(), null).Count == 0,
            "The empty registry yields an empty list");
        var merged = PrinterChipConfigRules.VisibleRows(
            new[] { "printer_chip_pistol" },
            new[] { "printer_chip_rds", "programmable_printer_chip", "printer_chip_pistol" },
            null);
        assert(merged.Count == 2 && merged[0] == "printer_chip_pistol" && merged[1] == "printer_chip_rds",
            "VisibleRows helper can still union when both sources are passed");
        var freeSelectOnly = PrinterChipConfigRules.VisibleRows(
            null,
            new[] { "printer_chip_rds", "programmable_printer_chip", "printer_chip_handmade_pistol_frame" },
            null);
        assert(freeSelectOnly.Count == 2 &&
               freeSelectOnly[0] == "printer_chip_handmade_pistol_frame" &&
               freeSelectOnly[1] == "printer_chip_rds",
            "Free-select list uses scan memory only and drops programmable id");
        assert(PrinterChipConfigRules.VisibleRows(
                   new[] { "printer_chip_pistol" }, new[] { "printer_chip_rds" }, null)
               .Contains("printer_chip_pistol"),
            "Historical Liberator chip id remains printer_chip_pistol in the bank helper");

        assert(PrinterChipConfigRules.IsChipDropRejectedFromInput(true, true) &&
            !PrinterChipConfigRules.IsChipDropRejectedFromInput(true, false) &&
            !PrinterChipConfigRules.IsChipDropRejectedFromInput(false, true),
            "Input trays reject printer chips only while free-select UI is active");

        var empty = new HashSet<string>(StringComparer.Ordinal);
        assert(!PrinterChipConfigRules.CanAcceptRegistrationDrop(true, true, true, false, "chip_a", empty) &&
            !PrinterChipConfigRules.CanAcceptRegistrationDrop(true, true, true, false, "printer_chip_pistol", unlocked) &&
            PrinterChipConfigRules.CanAcceptRegistrationDrop(true, false, false, true, "proxy", empty) &&
            !PrinterChipConfigRules.CanAcceptRegistrationDrop(false, false, false, true, "proxy", empty),
            "Only proxy placement remains accepted; consume registration drops are refused");

        var existing = new HashSet<string>(StringComparer.Ordinal) { "already" };
        assert(!PrinterChipConfigRules.ShouldSwallowWorldChipOnReEnable("already", existing) &&
            !PrinterChipConfigRules.ShouldSwallowWorldChipOnReEnable("fresh", existing),
            "Re-enabling never swallows world chips after registration retire");

        var migrate = PrinterChipConfigRules.OnFeatureEnabledMigrate(
            new[]
            {
                new PrinterSlotSnapshot("idle-a", "chip_a", false),
                new PrinterSlotSnapshot("idle-b", "chip_a", false),
                new PrinterSlotSnapshot("idle-c", "chip_b", false),
                new PrinterSlotSnapshot("busy-a", "chip_c", true),
                new PrinterSlotSnapshot("idle-empty", null, false),
                new PrinterSlotSnapshot("idle-known", "already", false)
            },
            existing);
        assert(migrate.KeysToRegister.Count == 0 &&
            migrate.ChipsToReturn.Count == 0 &&
            migrate.DeferredPrinters.Count == 1 &&
            migrate.DeferredPrinters[0] == "busy-a",
            "Migration no longer consumes idle chips; busy printers still deferred");

        List<string> refund = PrinterChipConfigRules.OnFeatureDisabled(new[] { "chip_b", "chip_a", "chip_a", "" });
        assert(refund.Count == 2 && refund[0] == "chip_a" && refund[1] == "chip_b",
            "Turning the feature off refunds each banked chip once and keeps a stable order");
        assert(existing.Contains("already"),
            "Turning the feature off does not clear the saved unlocked set");

        assert(PrinterChipConfigRules.IsFullyAccepted(0) &&
            !PrinterChipConfigRules.IsFullyAccepted(1) &&
            !PrinterChipConfigRules.IsFullyAccepted(2),
            "Official TryAcceptAll leftover 0 means the refunded chip was fully placed");
        assert(PrinterChipConfigRules.RefundDestinations.Length == 2 &&
            PrinterChipConfigRules.RefundDestinations[0] == PrinterChipConfigRules.RefundMainInventory &&
            PrinterChipConfigRules.RefundDestinations[1] == PrinterChipConfigRules.RefundBackInventory &&
            PrinterChipConfigRules.RefundMainInventory == "invElement" &&
            PrinterChipConfigRules.RefundBackInventory == "backInvinvElement",
            "Disable refunds go to the main inventory first, then the back counter, never the printer chip slot");

        var refundPending = new HashSet<string>(refund, StringComparer.Ordinal);
        foreach (string key in refund)
        {
            bool accepted = PrinterChipConfigRules.IsFullyAccepted(1);
            if (PrinterChipConfigRules.ShouldClearPendingAfterGive(accepted))
                refundPending.Remove(key);
            assert(PrinterChipConfigRules.ShouldRetryPendingRefund(accepted),
                "A full inventory keeps the pending refund key for a later retry");
        }
        assert(refundPending.SetEquals(refund),
            "Failed refunds keep every pending chip key and do not delete the items");
        foreach (string key in new List<string>(refundPending))
        {
            if (PrinterChipConfigRules.ShouldClearPendingAfterGive(PrinterChipConfigRules.IsFullyAccepted(0)))
                refundPending.Remove(key);
        }
        assert(refundPending.Count == 0,
            "A successful inventory placement clears only that pending refund key");

        string saved = PrinterChipConfigRules.Serialize(new[] { "chip_b", "chip_a", "chip_a" }, new[] { "chip_c" });
        assert(saved == "2|chip_a,chip_b|chip_c|0",
            "Save data is a versioned, sorted, de-duplicated store-wide list plus pending refunds");
        assert(PrinterChipConfigRules.TryParse(saved, out List<string> parsed, out List<string> pending) &&
            string.Join(",", parsed) == "chip_a,chip_b" &&
            string.Join(",", pending) == "chip_c",
            "Saved registry data can be restored");
        assert(PrinterChipConfigRules.TryParse(null, out parsed, out pending) && parsed.Count == 0 && pending.Count == 0 &&
            PrinterChipConfigRules.TryParse("", out parsed, out pending) && parsed.Count == 0 &&
            PrinterChipConfigRules.TryParse("1|", out parsed, out pending) && parsed.Count == 0 && pending.Count == 0 &&
            PrinterChipConfigRules.TryParse("1||", out parsed, out pending) && parsed.Count == 0 && pending.Count == 0,
            "Missing or empty save data is a valid empty registry");
        assert(!PrinterChipConfigRules.TryParse("2|chip_a", out _, out _) &&
            !PrinterChipConfigRules.TryParse("1|chip_a,chip_a", out _, out _) &&
            !PrinterChipConfigRules.TryParse("1|chip_a|chip_a,chip_a", out _, out _) &&
            !PrinterChipConfigRules.TryParse("chip_a,chip_b", out _, out _),
            "Unknown schemas, duplicate keys and malformed payloads are rejected");
        assert(PrinterChipConfigRules.Serialize(null, null) == "2|||0",
            "An empty registry serializes to the current schema");

        var shared = new HashSet<string>(StringComparer.Ordinal);
        shared.Add("shared_chip");
        assert(PrinterChipConfigRules.CanSelect(true, false, "shared_chip", shared) &&
            PrinterChipConfigRules.CanSelect(true, false, "shared_chip", shared),
            "The same registered chip may be selected on more than one idle printer");

        string reloadedRaw = PrinterChipConfigRules.Serialize(
            new[] { "printer_chip_pistol", "printer_chip_rds" }, Array.Empty<string>());
        assert(PrinterChipConfigRules.TryParse(reloadedRaw, out List<string> reloadedKeys, out List<string> reloadedPending) &&
            reloadedPending.Count == 0,
            "Store-wide registry data can be parsed again after leaving the shop");
        var reloadedSet = new HashSet<string>(reloadedKeys, StringComparer.Ordinal);
        assert(PrinterChipConfigRules.CanSelect(true, false, "printer_chip_pistol", reloadedSet) &&
            PrinterChipConfigRules.CanSelect(true, false, "printer_chip_rds", reloadedSet) &&
            !PrinterChipConfigRules.CanSelect(true, false, "unknown_chip", reloadedSet),
            "After a registry reload, previously unlocked chips can be selected again");
        assert(PrinterChipConfigRules.ChipKey("printer_chip_pistol") == "printer_chip_pistol",
            "A per-printer NOI_PRINTER_SELECTED_CHIP_ID value is unchanged by a menu-to-save reload");

        assert(PrinterChipConfigRules.TryParse("1|chip_a,chip_b|chip_c", out List<string> v1Unlocked, out List<string> v1Pending, out bool v1Settled) &&
            string.Join(",", v1Unlocked) == "chip_a,chip_b" &&
            string.Join(",", v1Pending) == "chip_c" &&
            !v1Settled,
            "Existing v1 shop blobs still load unlocked and pending keys with no settled marker");

        var savedUnlocked = new[] { "printer_chip_pistol", "printer_chip_rds" };
        var savedPending = new[] { "printer_chip_pistol", "printer_chip_rds" };
        string persisted = PrinterChipConfigRules.Serialize(savedUnlocked, savedPending, false);
        assert(PrinterChipConfigRules.TryParse(persisted, out List<string> loadedUnlocked, out List<string> loadedPending, out bool loadedSettled) &&
            string.Join(",", loadedUnlocked) == "printer_chip_pistol,printer_chip_rds" &&
            string.Join(",", loadedPending) == "printer_chip_pistol,printer_chip_rds" &&
            !loadedSettled,
            "Pending refund keys survive a shop ModData Reload parse");

        List<string> mergedPending = PrinterChipConfigRules.MergeUnsavedPending(
            Array.Empty<string>(),
            new[] { "printer_chip_pistol", "printer_chip_rds", "other_save_chip" },
            new HashSet<string>(loadedUnlocked, StringComparer.Ordinal));
        assert(string.Join(",", mergedPending) == "printer_chip_pistol,printer_chip_rds",
            "Unsaved pending from a failed persist is restored on Reload only for chips unlocked in this shop");

        var shopUnlocked = new HashSet<string>(new[]
        {
            "printer_chip_22_mag_ext",
            "printer_chip_box_cutter"
        }, StringComparer.Ordinal);
        var emptyPending = new HashSet<string>(StringComparer.Ordinal);
        assert(!PrinterChipConfigRules.ShouldAttemptFlush(false, emptyPending.Count, false) &&
            !PrinterChipConfigRules.ShouldAttemptFlush(false, 2, false) &&
            PrinterChipConfigRules.ShouldAttemptFlush(false, 2, true) &&
            !PrinterChipConfigRules.ShouldAttemptFlush(true, 2, true),
            "A pending flush waits until the feature is off and the shop inventories are ready");

        assert(PrinterChipConfigRules.ShouldRecoverOwedRefund(false, emptyPending, shopUnlocked, false),
            "A wiped save with feature off, unlocks, empty pending and no settled marker is owed once");
        List<string> recovered = PrinterChipConfigRules.RecoverOwedKeys(shopUnlocked);
        assert(string.Join(",", recovered) == "printer_chip_22_mag_ext,printer_chip_box_cutter",
            "Owed recovery queues the saved unlock list once, not an invented second set");
        foreach (string key in recovered)
            emptyPending.Add(key);
        assert(!PrinterChipConfigRules.ShouldRecoverOwedRefund(false, emptyPending, shopUnlocked, false),
            "Recovery does not run again while pending keys already exist");
        assert(PrinterChipConfigRules.ShouldAttemptFlush(false, emptyPending.Count, true),
            "Recovered pending keys flush when the shop becomes ready");
        emptyPending.Clear();
        assert(PrinterChipConfigRules.ShouldMarkRefundSettled(false, emptyPending.Count),
            "A complete flush marks the disable period as settled");
        assert(!PrinterChipConfigRules.ShouldRecoverOwedRefund(false, emptyPending, shopUnlocked, true) &&
            !PrinterChipConfigRules.ShouldAttemptFlush(false, 0, true),
            "A later load with the feature still off and a settled marker does not refund a second time");
        assert(PrinterChipConfigRules.ShouldClearSettledOnEnable(true) &&
            !PrinterChipConfigRules.ShouldRecoverOwedRefund(true, emptyPending, shopUnlocked, false),
            "Re-enabling clears the settled marker in rules and does not treat banked unlocks as owed");

        int previousSession = PrinterChipConfigSession.Id;
        PrinterChipConfigSession.Begin();
        assert(PrinterChipConfigSession.Id == previousSession + 1 &&
            !PrinterChipConfigSession.IsCurrent(previousSession) &&
            PrinterChipConfigSession.IsCurrent(PrinterChipConfigSession.Id),
            "A main-menu re-entry starts a new UI session so stale widget bindings are dropped");

        int localeCount = 0;
        int keyCount = 0;
        foreach (string locale in PrinterChipConfigLocalization.Locales)
        {
            localeCount++;
            foreach (string key in PrinterChipConfigLocalization.AllKeys)
            {
                keyCount++;
                assert(!string.IsNullOrWhiteSpace(PrinterChipConfigLocalization.Get(key, locale)),
                    "Printer chip config localization has a non-empty " + locale + " string for " + key);
            }
        }
        assert(localeCount == 11 && keyCount == 11 * PrinterChipConfigLocalization.KeyCount,
            "Printer chip config UI strings cover the existing eleven locales");
        assert(PrinterChipConfigLocalization.WindowTitle("zh") == "3D打印机芯片配置" &&
            PrinterChipConfigLocalization.SelectButton("zh") == "选择" &&
            PrinterChipConfigLocalization.ConfigureButton("zh") == "配置" &&
            PrinterChipConfigLocalization.EmptyHint("zh").Contains("芯片"),
            "Chinese UI wording matches the player-facing contract");
        assert(PrinterChipConfigLocalization.WindowTitle("en") == "3D Printer Chip Config" &&
            PrinterChipConfigLocalization.SelectButton("en") == "Select" &&
            PrinterChipConfigLocalization.ConfigureButton("en") == "Configure",
            "English UI wording matches the suggested toggle and list actions");
        assert(PrinterChipConfigLocalization.WindowTitle("nl") == PrinterChipConfigLocalization.WindowTitle("en"),
            "Unknown UI locales fall back to English");
        assert(FeatureSettingsLocalization.Label(ModFeature.PrinterChipConfig, "zh") == "3D打印机芯片配置" &&
            FeatureSettingsLocalization.Label(ModFeature.PrinterChipConfig, "en") == "3D Printer Chip Config" &&
            FeatureCatalog.Label(ModFeature.PrinterChipConfig, "zh") == "3D打印机芯片配置",
            "The gear toggle uses the locked Chinese and English labels");
        assert((int)ModFeature.PrinterChipConfig == 20 &&
            Array.IndexOf(FeatureCatalog.All, ModFeature.PrinterChipConfig) >= 0,
            "Printer chip config is toggle 20 and appears in the official catalog");
    
        // 2026-12-19 type tabs
        {
            var decorative = new[] { "CONTRABAND", "LUXURY_ITEM", "MAKESHIFT", "LOWTECH", "MIDLINE", "HIGHEND", "RARE",
                "RESTRICTED_1", "RESTRICTED_2", "RESTRICTED_3", "MODDABLE", "NOT_FOR_RESALE" };
            bool allDecorative = true;
            foreach (string d in decorative)
                allDecorative &= PrinterChipConfigTabRules.IsDecorative(d);
            assert(allDecorative && !PrinterChipConfigTabRules.IsDecorative("WEAPON") &&
                !PrinterChipConfigTabRules.IsDecorative("ADULT_DILDO"),
                "Modifier tooltip labels are decorative and real types are not");

            List<string> conqueror = PrinterChipConfigTabRules.RetainedTypes(
                new[] { "ADULT_PRODUCT", "WEAPON", "MELEE_WEAPON", "LUXURY_ITEM" });
            assert(conqueror.Count == 3 && conqueror[0] == "ADULT_PRODUCT" && conqueror[1] == "WEAPON" &&
                conqueror[2] == "MELEE_WEAPON",
                "Conqueror keeps adult product, weapon and melee weapon, drops luxury");
            List<string> dup = PrinterChipConfigTabRules.RetainedTypes(new[] { "WEAPON", "", "WEAPON", "CONTRABAND" });
            assert(dup.Count == 1 && dup[0] == "WEAPON", "Duplicate and empty types are collapsed");
            assert(PrinterChipConfigTabRules.RetainedTypes(new[] { "CONTRABAND" }).Count == 0 &&
                PrinterChipConfigTabRules.RetainedTypes(null).Count == 0,
                "A row with only modifier labels is treated as untyped");

            var tabRows = new List<IReadOnlyList<string>>
            {
                new[] { "ACCESS_CARD" },
                new[] { "ADULT_PRODUCT", "WEAPON", "MELEE_WEAPON", "LUXURY_ITEM" },
                new[] { "ADULT_PRODUCT" },
                new[] { "ENERGY_CELL", "CONTRABAND" },
                new[] { "CONTRABAND" },
                new string[0],
            };
            List<PrinterChipTab> tabs = PrinterChipConfigTabRules.BuildTabs(tabRows);
            string ids = string.Join(",", tabs.ConvertAll(x => x.Id + "=" + x.Count));
            assert(ids == "__all__=6,ACCESS_CARD=1,ADULT_PRODUCT=2,WEAPON=1,MELEE_WEAPON=1,ENERGY_CELL=1,__other__=2",
                "Tabs are All, types in first-appearance order, Other last; got " + ids);

            int weapon = 0, adult = 0, other = 0, all = 0, luxury = 0;
            foreach (IReadOnlyList<string> row in tabRows)
            {
                if (PrinterChipConfigTabRules.RowMatches("__all__", row)) all++;
                if (PrinterChipConfigTabRules.RowMatches("WEAPON", row)) weapon++;
                if (PrinterChipConfigTabRules.RowMatches("ADULT_PRODUCT", row)) adult++;
                if (PrinterChipConfigTabRules.RowMatches("__other__", row)) other++;
                if (PrinterChipConfigTabRules.RowMatches("LUXURY_ITEM", row)) luxury++;
            }
            assert(all == 6 && weapon == 1 && adult == 2 && other == 2 && luxury == 0,
                "Multi-type rows appear in each retained type tab and decorative tabs match nothing");

            List<PrinterChipTab> typed = PrinterChipConfigTabRules.BuildTabs(
                new List<IReadOnlyList<string>> { new[] { "GUN_MOD" } });
            assert(typed.Count == 2 && typed[0].Id == "__all__" && typed[1].Id == "GUN_MOD",
                "Other is omitted when every row has a retained type");
            assert(PrinterChipConfigTabRules.BuildTabs(new List<IReadOnlyList<string>>()).Count == 1,
                "An empty list has only the All tab");
            assert(PrinterChipConfigTabRules.ResolveSelected("WEAPON", tabs) == "WEAPON" &&
                PrinterChipConfigTabRules.ResolveSelected("GUN_MOD", tabs) == "__all__" &&
                PrinterChipConfigTabRules.ResolveSelected(null, tabs) == "__all__",
                "A selected tab that disappeared falls back to All");
            assert(PrinterChipConfigLocalization.TabAll("zh") == "全部" &&
                PrinterChipConfigLocalization.TabOther("zh") == "其他" &&
                PrinterChipConfigLocalization.TabAll("en") == "All" &&
                PrinterChipConfigLocalization.TabOther("en") == "Other",
                "All and Other tab labels are localized");
        }
}
}
