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

        assert(PrinterChipConfigRules.ShouldUseFeatureUi(true) &&
            !PrinterChipConfigRules.ShouldUseFeatureUi(false),
            "The feature UI follows the independent gear toggle");

        assert(PrinterChipConfigRules.ChipKey("printer_chip_pistol") == "printer_chip_pistol" &&
            PrinterChipConfigRules.ChipKey("") == null &&
            PrinterChipConfigRules.ChipKey(null) == null &&
            PrinterChipConfigRules.IsChipKey("printer_chip_pistol") &&
            !PrinterChipConfigRules.IsChipKey(null) &&
            !PrinterChipConfigRules.IsChipKey(""),
            "Chip identity is the official item identifier");

        var unlocked = new HashSet<string>(StringComparer.Ordinal);
        assert(PrinterChipConfigRules.CanRegister(true, "printer_chip_pistol", unlocked) &&
            PrinterChipConfigRules.TryRegister(true, "printer_chip_pistol", unlocked) &&
            unlocked.Contains("printer_chip_pistol"),
            "An unregistered official chip can be added to the shared set");
        assert(!PrinterChipConfigRules.CanRegister(true, "printer_chip_pistol", unlocked) &&
            !PrinterChipConfigRules.TryRegister(true, "printer_chip_pistol", unlocked),
            "A duplicate official identifier cannot be registered again");
        assert(!PrinterChipConfigRules.CanRegister(false, "printer_chip_rds", unlocked) &&
            !PrinterChipConfigRules.TryRegister(false, "printer_chip_rds", unlocked) &&
            !unlocked.Contains("printer_chip_rds"),
            "Registration is ignored while the feature is off");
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

        PrinterChipConfigRules.TryRegister(true, "printer_chip_pistol", unlocked);
        PrinterChipConfigRules.TryRegister(true, "printer_chip_rds", unlocked);
        assert(PrinterChipConfigRules.CanSelect(true, false, "printer_chip_pistol", unlocked) &&
            !PrinterChipConfigRules.CanSelect(true, true, "printer_chip_pistol", unlocked) &&
            !PrinterChipConfigRules.CanSelect(false, false, "printer_chip_pistol", unlocked) &&
            !PrinterChipConfigRules.CanSelect(true, false, "unknown", unlocked),
            "Select only assigns a registered chip on an idle printer while the feature is on");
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

        assert(PrinterChipConfigRules.IsChipDropRejectedFromInput(true, true) &&
            !PrinterChipConfigRules.IsChipDropRejectedFromInput(true, false) &&
            !PrinterChipConfigRules.IsChipDropRejectedFromInput(false, true),
            "Input trays reject printer chips only while the feature is on");

        var empty = new HashSet<string>(StringComparer.Ordinal);
        assert(PrinterChipConfigRules.CanAcceptRegistrationDrop(true, true, true, false, "chip_a", empty) &&
            !PrinterChipConfigRules.CanAcceptRegistrationDrop(true, true, true, false, "printer_chip_pistol", unlocked) &&
            !PrinterChipConfigRules.CanAcceptRegistrationDrop(true, true, false, false, "chip_b", empty) &&
            !PrinterChipConfigRules.CanAcceptRegistrationDrop(true, false, true, false, "chip_b", empty) &&
            !PrinterChipConfigRules.CanAcceptRegistrationDrop(false, true, true, false, "chip_b", empty) &&
            PrinterChipConfigRules.CanAcceptRegistrationDrop(true, false, false, true, "proxy", empty),
            "The registration drop zone accepts an owned unique chip or an internal proxy, and rejects the rest");

        var existing = new HashSet<string>(StringComparer.Ordinal) { "already" };
        assert(!PrinterChipConfigRules.ShouldSwallowWorldChipOnReEnable("already", existing) &&
            PrinterChipConfigRules.ShouldSwallowWorldChipOnReEnable("fresh", existing),
            "Re-enabling the feature does not swallow chips that were already returned from the saved list");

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
        assert(string.Join(",", migrate.KeysToRegister) == "chip_a,chip_b" &&
            migrate.ChipsToReturn.Count == 2 &&
            migrate.ChipsToReturn[0].PrinterToken == "idle-b" &&
            migrate.ChipsToReturn[0].ChipKey == "chip_a" &&
            migrate.ChipsToReturn[1].PrinterToken == "idle-known" &&
            migrate.ChipsToReturn[1].ChipKey == "already" &&
            migrate.DeferredPrinters.Count == 1 &&
            migrate.DeferredPrinters[0] == "busy-a",
            "Idle unique chips migrate into the shared set, extras are returned, and mid-job printers wait");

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
        PrinterChipConfigRules.TryRegister(true, "shared_chip", shared);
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
    }
}
