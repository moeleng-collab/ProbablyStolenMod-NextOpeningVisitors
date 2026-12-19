using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace NextOpeningVisitors
{
    internal static class PrinterChipConfigAdapter
    {
        private sealed class Attachment
        {
            internal Action<GameItem, GameInventory, SlotMarker>? OriginalCycle;
            internal Func<GameItem, GameInventory, bool>? OriginalChipMayAdd;
            internal Func<GameItem, GameInventory, bool>? OriginalInputMayAdd;
            internal MachineryPanel? ChipPanel;
            internal PixelElement? OriginalChipContent;
            internal string? OriginalChipLabel;
            internal GameSlotInventory? ChipInv;
            internal GameGridInventory? InputInv;
            internal GameGridInventory? OutputInv;
            internal GameGridInventory? ModuleInv;
            internal GameSlotInventory? BatteryInv;
            internal MachineryButton? ConfigureButton;
            internal MachineryText? SelectedNameText;
            internal MachineryText? MaterialsText;
            internal MachineryText? ModulesText;
            internal MachineryStack? ControlStack;
            internal int ControlColumnWidth;
            internal int BoundSession;
            internal bool FeatureUiApplied;
            internal bool PlacingBlueprint;
            internal GameItem? JobBlueprint;
            internal Action<GameItem, GameInventory, SlotMarker>? EarlyFeatureCycle;
            internal readonly List<ExtraChipPanel> ExtraChipPanels = new List<ExtraChipPanel>();
            internal int ConfiguringLine;
            internal Action? WindowOpened;
        }

        private sealed class ExtraChipPanel
        {
            internal MachineryPanel? Panel;
            internal PixelElement? OriginalContent;
            internal string? OriginalLabel;
            internal MachineryButton? Button;
            internal MachineryText? Name;
            internal MachineryText? Materials;
            internal MachineryText? Modules;
            internal MachineryStack? Stack;
            internal bool Applied;
            internal int LineIndex;
            internal GameSlotInventory? ChipSlot;
        }

        private static readonly ConditionalWeakTable<GameItem, Attachment> Attached =
            new ConditionalWeakTable<GameItem, Attachment>();

        // Set when the early cycle already ran the free-select feature cycle for this printer.
        // The vanilla cycle prefix then skips vanilla and does not run the feature cycle again.
        private static readonly HashSet<GameItem> EarlyFeatureHandled = new HashSet<GameItem>();


        private static readonly MethodInfo? CaptureIngotQualityMethod = AccessTools.Method(
            typeof(MachinePrinter), "CaptureIngotQuality",
            new[] { typeof(GameItem), typeof(GameItem), typeof(List<GameItem>) });

        private static bool _storeReady;
        private static bool _lastEnabled;

        internal static void Register()
        {
            ModHook.OnReturningStoreLate += FlushPendingRefundsIfDisabled;
            ModHook.OnWakingUpLate += FlushPendingRefundsIfDisabled;
        }

        internal static void Unregister()
        {
            ModHook.OnReturningStoreLate -= FlushPendingRefundsIfDisabled;
            ModHook.OnWakingUpLate -= FlushPendingRefundsIfDisabled;
            ResetSessionCaches();
        }

        internal static void ResetSessionCaches()
        {
            PrinterChipConfigSession.Begin();
            _storeReady = false;
            _lastFreeSelect = false;
            _lastEnabled = false;
            _lastLoggedScanState = null;
            _openChipField = null;
            _applyingMode = false;
            DiscardWrapProbe();
            PrinterChipConfigUI.ResetSession();
        }

        internal static void OnStoreLoaded()
        {
                        try
            {
                                PrinterChipConfigStore.Reload();
                _storeReady = true;
                AttachAll();
                ApplyCurrent();
            }
            catch (Exception exception)
            {
                                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not apply 3D printer chip configuration after loading the shop. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }

        internal static void SetEnabled(bool enabled)
        {
                        try
            {
                                if (!_storeReady && PlayerStore.HasInstance && PlayerStore.Instance != null)
                {
                    PrinterChipConfigStore.Reload();
                    _storeReady = true;
                }
                AttachAll();
                ApplyCurrent();
                PrinterChipConfigUI.SetEnabled(IsFreeSelectActive());
            }
            catch (Exception exception)
            {
                                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not apply the 3D printer chip configuration toggle. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }


        /* NOI_FREESELECT_HELPERS */
        private static bool _lastFreeSelect;
        private static bool _applyingMode;
        private static string? _lastLoggedScanState;
        private static FieldInfo? _openChipField;

        internal static bool IsFreeSelectActive()
        {
            if (!FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig))
                return false;
            CollectProgrammableScanState(out bool owns, out int scannedCount, out _);
            return PrinterChipConfigRules.ShouldUseFeatureUi(true, owns, scannedCount);
        }

        /// <summary>
        /// Re-apply printer chrome when FreeSelect flips. MayAdd*/Validate call IsFreeSelectActive
        /// often; without this, scan-state can become True while the chip slot UI stays vanilla
        /// because only OnWrappedCycle used to call ApplyCurrent on transition.
        /// </summary>
        internal static void EnsureUiModeSynced()
        {
            if (_applyingMode || !_storeReady)
                return;
            bool enabled = FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig);
            CollectProgrammableScanState(out bool owns, out int scanned, out _);
            bool wantFree = enabled &&
                PrinterChipConfigRules.ShouldUseFeatureUi(true, owns, scanned);
            if (wantFree == _lastFreeSelect && enabled == _lastEnabled)
                return;
            _applyingMode = true;
            try
            {
                ApplyCurrent();
            }
            finally
            {
                _applyingMode = false;
            }
        }

        /// <summary>Called after vanilla scan/delete so FreeSelect chrome can appear without a machine cycle.</summary>
        internal static void NotifyProgrammableMemoryMaybeChanged(GameItem? chip)
        {
            if (chip != null && ProgrammableChipHelper.IsProgrammableChip(chip))
            {
                int n = 0;
                try { n = ProgrammableChipHelper.GetMemory(chip)?.Count ?? 0; }
                catch { n = -1; }
                DebugLog.Log(() => "[printer-chip] memory-changed chip=" + chip.identifier + " recipes=" + n);
            }
            // 2026-12-19 perf: scan/delete can change the recipe memory while the list cache is held.
            InvalidateRowCache("programmable-memory-changed");
            EnsureUiModeSynced();
        }

        private static GameItem? TryGetOpenProgrammableChip()
        {
            try
            {
                if (_openChipField == null)
                    _openChipField = AccessTools.Field(typeof(ProgrammableChipHelper), "openChip");
                if (_openChipField == null)
                    return null;
                return _openChipField.GetValue(null) as GameItem;
            }
            catch
            {
                return null;
            }
        }

        private static void ConsiderProgrammableChip(
            GameItem? item,
            ref bool ownsProgrammable,
            List<string> memoryKeys,
            HashSet<string> seen)
        {
            if (item == null || !ProgrammableChipHelper.IsProgrammableChip(item))
                return;
            ownsProgrammable = true;
            List<string> memory = ProgrammableChipHelper.GetMemory(item);
            if (memory == null)
                return;
            foreach (string id in memory)
            {
                if (!PrinterChipConfigRules.IsChipKey(id) ||
                    PrinterChipConfigRules.IsProgrammableChipKey(id) ||
                    !seen.Add(id))
                    continue;
                memoryKeys.Add(id);
            }
        }

        private static void CollectProgrammableScanState(
            out bool ownsProgrammable,
            out int scannedRecipeCount,
            out List<string> memoryKeys)
        {
            ownsProgrammable = false;
            scannedRecipeCount = 0;
            memoryKeys = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            try
            {
                if (EmporiumEntry.Instance == null)
                {
                    LogScanStateOnce("no-emporium", false, 0);
                    return;
                }

                // Same enumeration ScanAllOwned / GunOrder use, then include the chip whose
                // programmable window is open (it can be missing from owned roots briefly).
                List<GameItem> owned = EmporiumEntry.Instance.GetAllOwnedItems();
                if (owned != null)
                {
                    foreach (GameItem item in owned)
                        ConsiderProgrammableChip(item, ref ownsProgrammable, memoryKeys, seen);
                }
                ConsiderProgrammableChip(
                    TryGetOpenProgrammableChip(), ref ownsProgrammable, memoryKeys, seen);

                scannedRecipeCount = memoryKeys.Count;
                LogScanStateOnce(null, ownsProgrammable, scannedRecipeCount);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not inspect programmable printer chips. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }

        private static void LogScanStateOnce(string? special, bool owns, int scanned)
        {
            bool freeSelect = special == null &&
                PrinterChipConfigRules.ShouldUseFeatureUi(
                    FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig),
                    owns,
                    scanned);
            string line = special != null
                ? "[printer-chip] scan-state: " + special
                : "[printer-chip] scan-state owns=" + owns +
                  " scanned=" + scanned +
                  " freeSelect=" + freeSelect;
            if (string.Equals(_lastLoggedScanState, line, StringComparison.Ordinal))
                return;
            _lastLoggedScanState = line;
            DebugLog.Log(line);
        }

        private static ISet<string> GetAvailableChipKeys()
        {
            // Free-select list must match programmable scan memory only (t308u).
            // Historical UnlockedKeys stay in the store for disable/refund, but are not selectable.
            CollectProgrammableScanState(out _, out _, out List<string> memory);
            return new HashSet<string>(memory, StringComparer.Ordinal);
        }

        internal static bool IsPrinter(GameItem? item)
        {
            if (item == null)
                return false;
            if (string.Equals(item.identifier, "bottle_printer", StringComparison.Ordinal))
                return false;
            return string.Equals(item.identifier, PrinterChipConfigRules.PrinterItemId, StringComparison.Ordinal) ||
                item.IsTag(PrinterChipConfigRules.PrinterTag);
        }

        internal static bool TrySelect(GameItem printer, string key)
        {
            if (!TryGetAttachment(printer, out Attachment? attachment) || attachment == null)
                Attach(printer);
            bool freeSelect = IsFreeSelectActive();
            if (!PrinterChipConfigRules.CanSelect(
                    freeSelect,
                    IsBusy(printer),
                    key,
                    GetAvailableChipKeys(),
                    IsDefinitionAvailable))
                return false;
            int line = 0;
            if (TryGetAttachment(printer, out Attachment? selectedAttachment) && selectedAttachment != null)
                line = selectedAttachment.ConfiguringLine;
            SetSelectedKeyForLine(printer, line, key);
            if (TryGetAttachment(printer, out Attachment? syncAttachment) && syncAttachment != null)
                SyncExtraLineChipPanels(printer, syncAttachment);
            RefreshPrinterStatus(printer);
            DebugLog.Log(() => "[printer-chip] selected " + key + " on printer line=" + (line + 1));
            return true;
        }

        internal static bool TryWithdraw(string key)
        {
            ISet<string> busy = BusySelectedKeys();
            if (!PrinterChipConfigStore.TryUnregister(key, busy))
                return false;
            ClearSelection(key);
            if (!TryGiveChip(key, null))
                PrinterChipConfigStore.QueueRefund(new[] { key });
            foreach (GameItem printer in EnumeratePrinters())
                RefreshPrinterStatus(printer);
            PrinterChipConfigUI.RefreshIfOpen();
            return true;
        }

        // 2026-12-19 perf: row info (including output types) cached while the config panel is open,
        // so switching tabs does not spawn temporary items again.
        private static List<PrinterChipRowInfo>? _rowCache;
        private static string? _rowCacheLocale;
        private static string? _rowCacheMemory;
        private static bool _rowCacheValid;

        internal static void InvalidateRowCache(string reason)
        {
            bool had = _rowCacheValid;
            _rowCacheValid = false;
            _rowCache = null;
            _rowCacheLocale = null;
            _rowCacheMemory = null;
            if (had)
                DebugLog.Log(() => "[printer-chip] row-cache invalidated reason=" + reason);
        }

        private static string MemorySignature(List<string> memory)
        {
            return memory == null ? "" : string.Join("\u001f", memory);
        }

        /// <summary>Locale and scan-memory signature the cached rows were built from.</summary>
        internal static string RowCacheState(string locale)
        {
            CollectProgrammableScanState(out _, out _, out List<string> memory);
            return (locale ?? "") + "\u001e" + MemorySignature(memory) + "\u001e" + (_rowCacheValid ? "valid" : "invalid");
        }

        internal static List<PrinterChipRowInfo> VisibleRowInfo(string locale)
        {
            CollectProgrammableScanState(out _, out _, out List<string> memory);
            string signature = MemorySignature(memory);
            if (_rowCacheValid && _rowCache != null &&
                string.Equals(_rowCacheLocale, locale, StringComparison.Ordinal) &&
                string.Equals(_rowCacheMemory, signature, StringComparison.Ordinal))
            {
                var cached = new List<PrinterChipRowInfo>(_rowCache);
                DebugLog.Log(() => "[printer-chip] row-cache hit rows=" + cached.Count);
                return cached;
            }

            var rows = new List<PrinterChipRowInfo>();
            // Free-select UI: scanned programmable memory only. Do not union historical
            // UnlockedKeys (old drag-register bank), or the list can show chips the
            // programmable window does not (t308u: extra printer_chip_pistol / Liberator).
            // 2026-12-19 perf: availability is checked on the same temporary chip that
            // TryDescribe reads (requireAvailable), instead of spawning the chip twice.
            foreach (string key in PrinterChipConfigRules.VisibleRows(
                         null, memory, null))
            {
                if (TryDescribe(key, locale, out PrinterChipRowInfo info, includeTypes: true, requireAvailable: true))
                    rows.Add(info);
            }
            _rowCache = new List<PrinterChipRowInfo>(rows);
            _rowCacheLocale = locale;
            _rowCacheMemory = signature;
            _rowCacheValid = true;
            DebugLog.Log(() => "[printer-chip] row-cache rebuild rows=" + rows.Count);
            DebugLog.Log(() =>
                "[printer-chip] config-rows scanned=" + memory.Count +
                " visible=" + rows.Count +
                " historicalUnlocked=" + PrinterChipConfigStore.UnlockedKeys.Count);
            return rows;
        }

        internal static void RefreshPrinterStatus(GameItem printer)
        {
            if (printer == null ||
                !TryGetAttachment(printer, out Attachment? attachment) ||
                attachment?.SelectedNameText == null)
                return;
            string locale = PrinterChipConfigLocalization.CurrentLocale();
            int wrapWidth = ControlTextWidth(attachment);
            string? key = GetSelectedKey(printer);
            if (PrinterChipConfigRules.IsChipKey(key) &&
                TryDescribe(key!, locale, out PrinterChipRowInfo info, includeTypes: false))
            {
                SetControlText(attachment.SelectedNameText, info.Title, wrapWidth, hideWhenEmpty: false);
                SetControlDetail(attachment.MaterialsText, info.MaterialsLine, wrapWidth);
                SetControlDetail(attachment.ModulesText, info.ModulesLine, wrapWidth);
            }
            else
            {
                SetControlText(
                    attachment.SelectedNameText,
                    PrinterChipConfigLocalization.StatusNone(locale),
                    wrapWidth,
                    hideWhenEmpty: false);
                SetControlDetail(attachment.MaterialsText, null, wrapWidth);
                SetControlDetail(attachment.ModulesText, null, wrapWidth);
            }
            foreach (ExtraChipPanel extra in attachment.ExtraChipPanels)
                CopyStatusToExtra(printer, extra);
            printer.contentWindow?.Validate();
        }

        internal static void Attach(GameItem? machine)
        {
            if (!IsPrinter(machine) || machine == null)
                return;
            if (Attached.TryGetValue(machine, out _))
                return;
            if (!TryResolveInventories(machine, out Attachment attachment))
                return;

            // Do not replace onCycleEndSlotItemFunc. The vanilla MachinePrinter cycle (or any
            // third-party wrapper already on the list) stays discoverable. Feature vs vanilla
            // printing is decided by MachinePrinterNativeCycleSuppressPatch on the vanilla
            // closure method. Uninstalling third-party mods leaves vanilla + this prefix path.
            attachment.OriginalCycle = machine.onCycleEndSlotItemFunc;
            DebugLog.Log(() => "[printer-chip] attach without replacing printer cycle delegate");
            AttachEarlyFeatureCycle(machine, attachment);
            AttachWindowOpenSync(machine, attachment);

            if (attachment.ChipInv != null)
            {
                attachment.OriginalChipMayAdd = attachment.ChipInv.mayInventoryAddItemFunc;
                attachment.ChipInv.mayInventoryAddItemFunc = (item, inv) => MayAddChip(machine, item, inv);
                attachment.ChipInv.onSlotAddItemEndFunc += (item, inv, slot) => OnChipAdded(machine, item);
            }

            if (attachment.InputInv != null)
            {
                attachment.OriginalInputMayAdd = attachment.InputInv.mayInventoryAddItemFunc;
                attachment.InputInv.mayInventoryAddItemFunc = (item, inv) => MayAddInput(machine, item, inv);
            }

            machine.mayThisTargetItemFunc = (Func<GameItem, GameItem, bool>)Delegate.Combine(
                machine.mayThisTargetItemFunc,
                new Func<GameItem, GameItem, bool>(MayTargetPrinter));
            machine.canThisTargetItemFunc = (Func<GameItem, GameItem, bool>)Delegate.Combine(
                machine.canThisTargetItemFunc,
                new Func<GameItem, GameItem, bool>(MayTargetPrinter));
            machine.onThisTargetItemFunc = (Action<GameItem, GameItem>)Delegate.Combine(
                machine.onThisTargetItemFunc,
                new Action<GameItem, GameItem>(OnTargetPrinter));

            Attached.Add(machine, attachment);
        }

        private static void AttachAll()
        {
            foreach (GameItem printer in EnumeratePrinters())
                Attach(printer);
        }

        private static void ApplyCurrent()
        {
            bool enabled = FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig);
            bool lastEnabled = _lastEnabled;
            bool shouldQueue = _storeReady && lastEnabled && !enabled;
            List<string> disableRefunds = shouldQueue
                ? PrinterChipConfigRules.OnFeatureDisabled(PrinterChipConfigStore.UnlockedKeys)
                : new List<string>();
            if (shouldQueue)
            {
                PrinterChipConfigStore.QueueRefund(disableRefunds);
            }
            _lastEnabled = enabled;

            bool freeSelect = enabled && IsFreeSelectActive();
            if (_lastFreeSelect && !freeSelect)
            {
                DebugLog.Log("[printer-chip] mode downgrade FreeSelect -> VanillaPhysical");
                PrinterChipConfigUI.Close();
            }
            else if (!_lastFreeSelect && freeSelect)
            {
                DebugLog.Log("[printer-chip] mode upgrade VanillaPhysical -> FreeSelect");
            }
            _lastFreeSelect = freeSelect;

            if (!enabled)
            {
                PrinterChipConfigUI.Close();
                foreach (GameItem printer in EnumeratePrinters())
                    ApplyVanillaUi(printer);
                RecoverAndFlushPendingRefunds();
                return;
            }

            foreach (string key in new List<string>(PrinterChipConfigStore.PendingRefundKeys))
                PrinterChipConfigStore.ClearRefund(key);
            if (PrinterChipConfigRules.ShouldClearSettledOnEnable(true))
                PrinterChipConfigStore.SetRefundSettled(false);
            MigrateIdlePrinters();
            foreach (GameItem printer in EnumeratePrinters())
            {
                if (freeSelect)
                    ApplyFeatureUi(printer);
                else
                    ApplyVanillaUi(printer);
            }
            PrinterChipConfigUI.SetEnabled(freeSelect);
        }

        private static void MigrateIdlePrinters()
        {
            var slots = new List<PrinterSlotSnapshot>();
            var map = new Dictionary<string, GameItem>(StringComparer.Ordinal);
            int index = 0;
            foreach (GameItem printer in EnumeratePrinters())
            {
                if (!TryGetAttachment(printer, out Attachment? attachment) || attachment?.ChipInv == null)
                    Attach(printer);
                if (!TryGetAttachment(printer, out attachment) || attachment?.ChipInv == null)
                    continue;
                string token = "p" + index;
                index++;
                map[token] = printer;
                slots.Add(new PrinterSlotSnapshot(token, RealChipKey(attachment.ChipInv), IsBusy(printer)));
            }

            PrinterChipMigrationResult result = PrinterChipConfigRules.OnFeatureEnabledMigrate(
                slots, PrinterChipConfigStore.UnlockedKeys);
            PrinterChipConfigStore.AddUnlocked(result.KeysToRegister);

            var consumed = new HashSet<string>(result.KeysToRegister, StringComparer.Ordinal);
            foreach (PrinterSlotSnapshot slot in slots)
            {
                if (slot.Busy || !PrinterChipConfigRules.IsChipKey(slot.ChipKey))
                    continue;
                if (!map.TryGetValue(slot.PrinterToken, out GameItem? printer) ||
                    !TryGetAttachment(printer, out Attachment? attachment) ||
                    attachment?.ChipInv?.childItem == null)
                    continue;
                GameItem chip = attachment.ChipInv.childItem;
                if (IsProxy(chip) || !IsChip(chip))
                    continue;
                if (consumed.Contains(slot.ChipKey!))
                {
                    consumed.Remove(slot.ChipKey!);
                    chip.Destroy();
                }
            }

            foreach (PrinterSlotSnapshot extra in result.ChipsToReturn)
            {
                if (!map.TryGetValue(extra.PrinterToken, out GameItem? printer) ||
                    !TryGetAttachment(printer, out Attachment? attachment) ||
                    attachment?.ChipInv?.childItem == null)
                    continue;
                GameItem chip = attachment.ChipInv.childItem;
                if (IsProxy(chip))
                    continue;
                if (!TryMoveItem(chip, printer, attachment))
                    NextOpeningVisitorsMod.Log?.Warning(
                        "Could not return a duplicate printer chip from " + extra.PrinterToken + ".");
            }
        }

        private static void FlushPendingRefundsIfDisabled()
        {
            if (FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig))
                return;
                        try
            {
                RecoverAndFlushPendingRefunds();
            }
            catch (Exception)
            {
            }
        }

        private static void RecoverAndFlushPendingRefunds()
        {
            bool featureEnabled = FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig);
            PrinterChipConfigStore.RecoverOwedIfNeeded(featureEnabled);
            FlushPendingRefunds();
        }

        private static void FlushPendingRefunds()
        {
            bool shopReady = IsRefundShopReady();
            int pendingCount = PrinterChipConfigStore.PendingRefundKeys.Count;
            bool featureEnabled = FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig);
            if (!PrinterChipConfigRules.ShouldAttemptFlush(featureEnabled, pendingCount, shopReady))
                return;
            var pending = new List<string>(PrinterChipConfigStore.PendingRefundKeys);
            foreach (string key in pending)
            {
                bool accepted = TryGiveChip(key, null);
                bool clear = PrinterChipConfigRules.ShouldClearPendingAfterGive(accepted);
                if (clear)
                    PrinterChipConfigStore.ClearRefund(key);
            }
            if (PrinterChipConfigRules.ShouldMarkRefundSettled(
                    featureEnabled, PrinterChipConfigStore.PendingRefundKeys.Count))
                PrinterChipConfigStore.SetRefundSettled(true);
        }

        private static bool IsRefundShopReady()
        {
            EmporiumEntry? emporium = EmporiumEntry.Instance;
            if (emporium == null)
                return false;
            return emporium.invElement != null || emporium.backInvinvElement != null;
        }


        private static void ApplyFeatureUi(GameItem printer)
        {
            if (!TryGetAttachment(printer, out Attachment? attachment) || attachment?.ChipPanel == null)
                return;
            DiscardStaleFeatureWidgets(attachment);
            if (IsBusy(printer) && HasRealChip(attachment.ChipInv))
            {
                ApplyVanillaUi(printer);
                return;
            }

            string locale = PrinterChipConfigLocalization.CurrentLocale();
            string configure = ConfigureLabel(locale);
            if (attachment.ConfigureButton == null)
            {
                var button = new MachineryButton(configure);
                button.SetSize(75);
                button.SetCallback(() =>
                {
                    try
                    {
                        attachment.ConfiguringLine = 0;
                        PrinterChipConfigUI.Open(printer);
                    }
                    catch (Exception exception)
                    {
                        NextOpeningVisitorsMod.Log?.Warning(
                            "Could not open the 3D printer chip configuration list. " +
                            exception.GetType().Name + ": " + exception.Message);
                    }
                });
                attachment.ConfigureButton = button;
            }
            else
            {
                attachment.ConfigureButton.SetText(configure);
            }

            // Official machine rows stretch every visible panel to the input/output height,
            // and take each panel's widthPixels in a single row. Pin this column to the
            // empty-state width and wrap long official texts so they cannot stretch it.
            // Keep the original chip slot in the tree but hidden so it takes no visible space.
            if (attachment.FeatureUiApplied && attachment.ConfigureButton != null)
                printer.contentWindow?.RemoveHeaderButton(attachment.ConfigureButton);

            if (attachment.SelectedNameText == null)
                attachment.SelectedNameText = CreateControlText();
            if (attachment.MaterialsText == null)
                attachment.MaterialsText = CreateControlText();
            if (attachment.ModulesText == null)
                attachment.ModulesText = CreateControlText();

            if (attachment.ControlStack == null)
            {
                DetachChipFromIntake(attachment);
                attachment.ControlStack = MachineryStack.Vertical(
                    attachment.ConfigureButton,
                    attachment.SelectedNameText,
                    attachment.MaterialsText,
                    attachment.ModulesText);
                attachment.ControlStack.SetAlign(MachineryStack.Align.Center);
                attachment.ControlStack.SetMainAlign(MachineryStack.Align.Start);
                if (attachment.ChipInv != null)
                    attachment.ControlStack.Add(attachment.ChipInv);
            }

            if (attachment.ChipInv != null && !attachment.ChipInv.isHidden)
                attachment.ChipInv.Hide();
            if (attachment.ChipPanel.isHidden)
                attachment.ChipPanel.SetHidden(false);

            if (!attachment.FeatureUiApplied || attachment.ChipPanel.content != attachment.ControlStack)
            {
                attachment.ChipPanel.SetContent(attachment.ControlStack);
                attachment.FeatureUiApplied = true;
            }
            attachment.BoundSession = PrinterChipConfigSession.Id;

            attachment.ChipPanel.SetLabel(ControlPanelLabel(locale));
            LockControlColumnWidth(printer, attachment);
            RefreshPrinterStatus(printer);
            SyncExtraLineChipPanels(printer, attachment);
            printer.contentWindow?.Validate();
        }

        private static void ApplyVanillaUi(GameItem printer)
        {
            if (!TryGetAttachment(printer, out Attachment? attachment) || attachment?.ChipPanel == null)
                return;
            if (attachment.ConfigureButton != null)
                printer.contentWindow?.RemoveHeaderButton(attachment.ConfigureButton);
            if (attachment.ChipInv != null && attachment.ChipInv.isHidden)
                attachment.ChipInv.Show();
            RestoreChipToIntake(attachment);
            if (attachment.OriginalChipContent != null)
                attachment.ChipPanel.SetContent(attachment.OriginalChipContent);
            attachment.ChipPanel.SetLabel(attachment.OriginalChipLabel ?? ChipPanelFallbackLabel());
            attachment.ChipPanel.SetMinWidth(0);
            attachment.ChipPanel.ResizePixels(0, 0);
            attachment.ControlColumnWidth = 0;
            attachment.FeatureUiApplied = false;
            if (attachment.ChipPanel.isHidden)
                attachment.ChipPanel.SetHidden(false);
            DestroyProxyIfPresent(attachment);
            SyncExtraLineChipPanels(printer, attachment);
            printer.contentWindow?.Validate();
        }

        /// <summary>
        /// Harmony prefix gate on the vanilla MachinePrinter cycle method.
        /// Returns true to let vanilla (or a wrapper that calls into it) run; false when this
        /// mod free-select feature cycle already handled the tick.
        /// </summary>

        /// <summary>
        /// Night cycles and the turbo booster invoke onCycleEndEarlySlotItemFunc before
        /// onCycleEndSlotItemFunc. After a production-line upgrade the later delegate may be a
        /// wrapper that returns without calling the vanilla printer cycle when the chip slot is
        /// empty. The early callback still runs, so free-select printing can start there.
        /// The vanilla cycle delegate itself is left in place so it stays discoverable.
        /// </summary>

        private static void AttachWindowOpenSync(GameItem machine, Attachment attachment)
        {
            if (attachment.WindowOpened != null || machine.contentWindow == null)
                return;
            attachment.WindowOpened = () =>
            {
                try
                {
                    if (TryGetAttachment(machine, out Attachment? current) && current != null)
                        SyncExtraLineChipPanels(machine, current);
                }
                catch (Exception exception)
                {
                    NextOpeningVisitorsMod.Log?.Warning(
                        "Could not refresh extra printer line chip panels when the window opened. " +
                        exception.GetType().Name + ": " + exception.Message);
                }
            };
            machine.contentWindow.openCallback = (Action)Delegate.Combine(machine.contentWindow.openCallback, attachment.WindowOpened);
        }

        internal static void SyncAllExtraLineChipPanels()
        {
            foreach (GameItem printer in EnumeratePrinters())
            {
                if (!TryGetAttachment(printer, out Attachment? attachment) || attachment == null)
                    Attach(printer);
                if (TryGetAttachment(printer, out attachment) && attachment != null)
                    SyncExtraLineChipPanels(printer, attachment);
            }
        }

        private static bool HasExtraProductionLines(GameItem printer)
        {
            var row = printer.contentWindow?.childElement as MachineryPanelRow;
            if (row == null)
                return false;
            foreach (MachineryPanel panel in row.Panels)
            {
                if (panel != null && IsExtraLineChipRole(panel.role))
                    return true;
            }
            return false;
        }

        private static GameSlotInventory? SlotInPanel(MachineryPanel panel)
        {
            var storages = new List<GraphNodeStorage>();
            panel.CollectStorage(storages);
            foreach (GraphNodeStorage storage in storages)
            {
                if (storage is GameSlotInventory slot)
                    return slot;
            }
            return null;
        }

        private static string LineSelectedTag(int line)
        {
            if (line == 1)
                return "NOI_PRINTER_SELECTED_CHIP_ID_LINE2";
            if (line == 2)
                return "NOI_PRINTER_SELECTED_CHIP_ID_LINE3";
            return PrinterChipConfigRules.SelectedChipTag;
        }

        private static string? GetSelectedKeyForLine(GameItem printer, int line)
        {
            if (line <= 0)
                return GetSelectedKey(printer);
            string tag = LineSelectedTag(line);
            if (!printer.IsTag(tag))
                return null;
            return PrinterChipConfigRules.ChipKey(printer.GetTagReadonly(tag).GetString());
        }

        private static void SetSelectedKeyForLine(GameItem printer, int line, string key)
        {
            if (line <= 0)
            {
                SetSelectedKey(printer, key);
                return;
            }
            string tag = LineSelectedTag(line);
            printer.ModifyTag(tag, delegate(TagState state)
            {
                state.Enable().SetString(key);
            });
        }

        private static void SyncLineProxyChips(GameItem printer, Attachment attachment, bool freeSelect)
        {
            if (!HasExtraProductionLines(printer))
            {
                RemoveProxyFromSlot(attachment.ChipInv);
                return;
            }
            SyncOneProxy(printer, attachment, attachment.ChipInv, 0, freeSelect);
            foreach (ExtraChipPanel extra in attachment.ExtraChipPanels)
            {
                if (extra.ChipSlot == null && extra.Panel != null)
                    extra.ChipSlot = SlotInPanel(extra.Panel);
                SyncOneProxy(printer, attachment, extra.ChipSlot, extra.LineIndex, freeSelect);
            }
        }

        private static void SyncOneProxy(GameItem printer, Attachment attachment, GameSlotInventory? slot, int line, bool freeSelect)
        {
            if (slot == null)
                return;
            if (!freeSelect)
            {
                RemoveProxyFromSlot(slot);
                return;
            }
            string? key = GetSelectedKeyForLine(printer, line);
            GameItem? child = slot.childItem;
            if (child != null && !IsProxy(child))
                return;
            if (string.IsNullOrEmpty(key))
            {
                RemoveProxyFromSlot(slot);
                return;
            }
            if (child != null && IsProxy(child) && string.Equals(child.identifier, key, StringComparison.Ordinal))
                return;
            RemoveProxyFromSlot(slot);
            GameItem? blueprint = CreateBlueprint(key);
            if (blueprint == null)
                return;
            blueprint.EnableTag(PrinterChipConfigRules.ProxyTag);
            attachment.PlacingBlueprint = true;
            try
            {
                GraphUtils.TryAcceptAll(slot, blueprint);
            }
            finally
            {
                attachment.PlacingBlueprint = false;
            }
            DebugLog.Log(() => "[printer-chip] line proxy line=" + (line + 1) + " chip=" + key + " placed=" + (slot.childItem == blueprint));
        }

        private static void RemoveProxyFromSlot(GameSlotInventory? slot)
        {
            GameItem? child = slot?.childItem;
            if (child != null && IsProxy(child))
                child.Destroy();
        }

        private static void AttachEarlyFeatureCycle(GameItem machine, Attachment attachment)
        {
            if (attachment.EarlyFeatureCycle != null)
                return;
            attachment.EarlyFeatureCycle = (item, inventory, slot) => OnEarlyFeatureCycle(item);
            machine.onCycleEndEarlySlotItemFunc = (Action<GameItem, GameInventory, SlotMarker>)Delegate.Combine(
                machine.onCycleEndEarlySlotItemFunc,
                attachment.EarlyFeatureCycle);
            DebugLog.Log(() => "[printer-chip] early feature cycle attached");
        }

        private static void OnEarlyFeatureCycle(GameItem? machine)
        {
            if (machine == null)
                return;
            EarlyFeatureHandled.Remove(machine);
            if (!TryGetAttachment(machine, out Attachment? attachment) || attachment == null)
                return;
            try
            {
                EnsureUiModeSynced();
                SyncExtraLineChipPanels(machine, attachment);
                bool freeSelect = IsFreeSelectActive();
                if (!freeSelect || HasRealChip(attachment.ChipInv))
                    return;
                if (HasExtraProductionLines(machine))
                {
                    DebugLog.Log(() => "[printer-chip] early cycle leaves extra production lines to their own chips");
                    return;
                }
                RunFeatureCycle(machine, attachment);
                EarlyFeatureHandled.Add(machine);
                DebugLog.Log(() => "[printer-chip] early feature cycle ran selected=" + (GetSelectedKey(machine) ?? ""));
                if (!IsBusy(machine))
                    MigrateIdlePrinters();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "3D printer chip configuration could not process an early machine cycle. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }

        private static bool IsExtraLineChipRole(string? role)
        {
            return role == "line2_chip" || role == "line3_chip";
        }

        private static void SyncExtraLineChipPanels(GameItem printer, Attachment attachment)
        {
            var row = printer.contentWindow?.childElement as MachineryPanelRow;
            if (row == null)
                return;
            foreach (MachineryPanel panel in row.Panels)
            {
                if (panel == null || !IsExtraLineChipRole(panel.role))
                    continue;
                bool known = false;
                foreach (ExtraChipPanel extra in attachment.ExtraChipPanels)
                {
                    if (extra.Panel == panel)
                    {
                        known = true;
                        break;
                    }
                }
                if (known)
                    continue;
                var extraPanel = new ExtraChipPanel
                {
                    Panel = panel,
                    OriginalContent = panel.content,
                    OriginalLabel = panel.label != null ? panel.label.GetText() : null,
                    LineIndex = panel.role == "line3_chip" ? 2 : 1,
                    ChipSlot = SlotInPanel(panel)
                };
                attachment.ExtraChipPanels.Add(extraPanel);
                DebugLog.Log(() => "[printer-chip] extra line chip panel found role=" + panel.role);
            }

            bool freeSelect = IsFreeSelectActive() && FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig);
            foreach (ExtraChipPanel extra in attachment.ExtraChipPanels)
            {
                if (extra.Panel == null)
                    continue;
                if (freeSelect)
                    ApplyExtraFeatureUi(printer, extra);
                else
                    ApplyExtraVanillaUi(extra);
            }
            SyncLineProxyChips(printer, attachment, freeSelect);
        }

        private static void ApplyExtraFeatureUi(GameItem printer, ExtraChipPanel extra)
        {
            if (extra.Panel == null)
                return;
            string locale = PrinterChipConfigLocalization.CurrentLocale();
            if (extra.Button == null)
            {
                extra.Button = new MachineryButton(ConfigureLabel(locale));
                extra.Button.SetSize(75);
                extra.Button.SetCallback(() =>
                {
                    try
                    {
                        if (TryGetAttachment(printer, out Attachment? opened) && opened != null)
                            opened.ConfiguringLine = extra.LineIndex;
                        PrinterChipConfigUI.Open(printer);
                    }
                    catch (Exception exception)
                    {
                        NextOpeningVisitorsMod.Log?.Warning(
                            "Could not open the 3D printer chip configuration list. " +
                            exception.GetType().Name + ": " + exception.Message);
                    }
                });
            }
            else
            {
                extra.Button.SetText(ConfigureLabel(locale));
            }
            if (extra.Name == null)
                extra.Name = CreateControlText();
            if (extra.Materials == null)
                extra.Materials = CreateControlText();
            if (extra.Modules == null)
                extra.Modules = CreateControlText();
            if (extra.Stack == null)
            {
                extra.Stack = MachineryStack.Vertical(extra.Button, extra.Name, extra.Materials, extra.Modules);
                extra.Stack.SetAlign(MachineryStack.Align.Center);
                extra.Stack.SetMainAlign(MachineryStack.Align.Start);
            }
            if (!extra.Applied || extra.Panel.content != extra.Stack)
            {
                extra.Panel.SetContent(extra.Stack);
                extra.Applied = true;
            }
            extra.Panel.SetLabel(ControlPanelLabel(locale));
            // Do not unhide this panel. Gabrielle hides chip panels of lines that are not selected.
            CopyStatusToExtra(printer, extra);
        }

        private static void ApplyExtraVanillaUi(ExtraChipPanel extra)
        {
            if (extra.Panel == null || !extra.Applied)
                return;
            if (extra.OriginalContent != null)
                extra.Panel.SetContent(extra.OriginalContent);
            extra.Panel.SetLabel(extra.OriginalLabel ?? ChipPanelFallbackLabel());
            extra.Applied = false;
        }

        private static void CopyStatusToExtra(GameItem printer, ExtraChipPanel extra)
        {
            if (extra.Name == null)
                return;
            if (!TryGetAttachment(printer, out Attachment? attachment) || attachment?.SelectedNameText == null)
                return;
            string locale = PrinterChipConfigLocalization.CurrentLocale();
            int wrapWidth = ControlTextWidth(attachment);
            string? key = GetSelectedKeyForLine(printer, extra.LineIndex);
            if (PrinterChipConfigRules.IsChipKey(key) && TryDescribe(key!, locale, out PrinterChipRowInfo info, includeTypes: false))
            {
                SetControlText(extra.Name, info.Title, wrapWidth, hideWhenEmpty: false);
                SetControlDetail(extra.Materials, info.MaterialsLine, wrapWidth);
                SetControlDetail(extra.Modules, info.ModulesLine, wrapWidth);
            }
            else
            {
                SetControlText(extra.Name, PrinterChipConfigLocalization.StatusNone(locale), wrapWidth, hideWhenEmpty: false);
                SetControlDetail(extra.Materials, null, wrapWidth);
                SetControlDetail(extra.Modules, null, wrapWidth);
            }
        }

        internal static bool TryHandlePrinterCyclePrefix(GameItem? machine, GameInventory? inventory, SlotMarker slot)
        {
            if (machine == null || !TryGetAttachment(machine, out Attachment? attachment) || attachment == null)
                return true;

            try
            {
                if (EarlyFeatureHandled.Remove(machine))
                {
                    DebugLog.Log(() => "[printer-chip] native cycle skipped; early cycle already ran feature printing");
                    return false;
                }

                EnsureUiModeSynced();
                SyncExtraLineChipPanels(machine, attachment);
                bool freeSelect = IsFreeSelectActive();
                if (!freeSelect || HasRealChip(attachment.ChipInv))
                    return true;
                if (HasExtraProductionLines(machine))
                    return true;

                RunFeatureCycle(machine, attachment);
                return false;
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "3D printer chip configuration could not process a machine cycle; vanilla handling will continue. " +
                    exception.GetType().Name + ": " + exception.Message);
                return true;
            }
        }

        internal static void AfterPrinterCyclePrefix(GameItem? machine)
        {
            if (machine == null || !TryGetAttachment(machine, out _))
                return;
            try
            {
                if (IsFreeSelectActive() && !IsBusy(machine))
                    MigrateIdlePrinters();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "3D printer chip configuration could not migrate idle printers after a cycle. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }

        private static void RunFeatureCycle(GameItem machine, Attachment attachment)
        {
            if (attachment.BatteryInv == null || attachment.InputInv == null ||
                attachment.OutputInv == null || attachment.ModuleInv == null)
                return;

            machine.ModifyTag("MACHINE_QUALITY_RATIO_INT", delegate(TagState state)
            {
                state.Enable().SetInt(4);
            });
            if (!MachineHelper.CanPower(machine, attachment.BatteryInv))
                return;

            string stateName = MachineProgressHelper.GetMachineState(machine);
            int usage = MachineryHelper.GetMachinePowerUsage(machine);
            if (stateName.Equals(PrinterChipConfigRules.ReadyState, StringComparison.Ordinal))
            {
                GameItem? blueprint = CreateBlueprint(GetSelectedKey(machine));
                if (blueprint == null)
                    return;
                if (!MachineProgressHelper.HasRequiredAdditionalItems(blueprint, attachment.InputInv.childItems) ||
                    !MachineProgressHelper.CanStart(blueprint, machine))
                {
                    blueprint.Destroy();
                    return;
                }

                CaptureIngotQuality(machine, blueprint, attachment.InputInv.childItems);
                MachineProgressHelper.ConsumeRequiredAdditionalItems(blueprint, attachment.InputInv.childItems);
                if (attachment.BatteryInv.childItem != null)
                    PowerHelper.DrawPowerSource(attachment.BatteryInv.childItem, usage);
                MachineProgressHelper.StartProgressTypeMachine(machine, blueprint);
                MachineHelper.LockModuleInv(machine);
                MachineProgressHelper.ContinueProgressTypeMachine(machine);
                machine.SetSpriteAndShape("Items/items_tool2", "printer_on");
                attachment.JobBlueprint = blueprint;
                if (MachineProgressHelper.IsProgressTypeMachineFinished(machine))
                    FinishJob(machine, attachment);
                MachineHelper.OnMachineActioned(machine, attachment.ModuleInv);
            }
            else if (stateName.Equals(PrinterChipConfigRules.WorkingState, StringComparison.Ordinal))
            {
                if (attachment.BatteryInv.childItem != null)
                    PowerHelper.DrawPowerSource(attachment.BatteryInv.childItem, usage);
                machine.SetSpriteAndShape("Items/items_tool2", "printer_on");
                MachineProgressHelper.ContinueProgressTypeMachine(machine);
                if (MachineProgressHelper.IsProgressTypeMachineFinished(machine))
                    FinishJob(machine, attachment);
                MachineHelper.OnMachineActioned(machine, attachment.ModuleInv);
            }
        }

        private static void FinishJob(GameItem machine, Attachment attachment)
        {
            if (attachment.ChipInv == null || attachment.OutputInv == null || attachment.ModuleInv == null)
                return;
            GameItem? blueprint = attachment.JobBlueprint ?? CreateBlueprint(GetSelectedKey(machine));
            if (blueprint == null)
                return;
            if (!IsProxy(blueprint))
                blueprint.EnableTag(PrinterChipConfigRules.ProxyTag);
            attachment.PlacingBlueprint = true;
            try
            {
                if (attachment.ChipInv.childItem != null && IsProxy(attachment.ChipInv.childItem))
                    attachment.ChipInv.childItem.Destroy();
                GraphUtils.TryAcceptAll(attachment.ChipInv, blueprint);
                MachinePrinter.FinishPrinting(machine, attachment.ChipInv, attachment.OutputInv, attachment.ModuleInv);
            }
            finally
            {
                attachment.PlacingBlueprint = false;
                attachment.JobBlueprint = null;
                DestroyProxyIfPresent(attachment);
                MigrateIdlePrinters();
                RefreshPrinterStatus(machine);
            }
        }

        private static void CaptureIngotQuality(GameItem printer, GameItem chip, List<GameItem> tray)
        {
            if (CaptureIngotQualityMethod == null)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not reuse official ingot-quality capture for the 3D printer; print quality bonuses may be skipped.");
                return;
            }
            CaptureIngotQualityMethod.Invoke(null, new object[] { printer, chip, tray });
        }

        private static bool MayAddChip(GameItem printer, GameItem item, GameInventory inventory)
        {
            EnsureUiModeSynced();
            if (!TryGetAttachment(printer, out Attachment? attachment) || attachment == null)
                return attachment?.OriginalChipMayAdd?.Invoke(item, inventory) ?? false;
            if (attachment.PlacingBlueprint && IsProxy(item))
                return true;
            if (!IsFreeSelectActive())
                return attachment.OriginalChipMayAdd?.Invoke(item, inventory) ?? false;
            return PrinterChipConfigRules.CanAcceptRegistrationDrop(
                true,
                IsChip(item),
                item != null && GeneralHelper.IsItemOwned(item),
                IsProxy(item),
                item?.identifier,
                PrinterChipConfigStore.UnlockedKeys);
        }

        private static void OnChipAdded(GameItem printer, GameItem item)
        {
            if (!TryGetAttachment(printer, out Attachment? attachment) || attachment == null)
                return;
            if (attachment.PlacingBlueprint || IsProxy(item))
                return;
            if (!IsFreeSelectActive())
                return;
            DebugLog.Log("[printer-chip] ignored chip drop registration; use programmable scan");
        }

        private static bool MayAddInput(GameItem printer, GameItem item, GameInventory inventory)
        {
            EnsureUiModeSynced();
            bool isChip = IsChip(item);
            if (PrinterChipConfigRules.IsChipDropRejectedFromInput(IsFreeSelectActive(), isChip))
                return false;
            if (!TryGetAttachment(printer, out Attachment? attachment) || attachment == null)
                return true;
            return attachment.OriginalInputMayAdd?.Invoke(item, inventory) ?? true;
        }

        private static bool MayTargetPrinter(GameItem source, GameItem target)
        {
            if (!IsPrinter(target) || !IsChip(source))
                return false;
            return false;
        }

        private static void OnTargetPrinter(GameItem source, GameItem target)
        {
            // Consume-on-target registration retired (t306u).
        }

        private static bool TryResolveInventories(GameItem machine, out Attachment attachment)
        {
            attachment = new Attachment
            {
                BatteryInv = MachineHelper.GetBatterySlot(machine),
                ModuleInv = MachineHelper.GetModuleInv(machine)
            };
            var row = machine.contentWindow?.childElement as MachineryPanelRow;
            if (row == null)
                return false;
            MachineryPanel? chipPanel = row.GetPanel("chip");
            if (chipPanel == null)
                return false;
            attachment.ChipPanel = chipPanel;
            attachment.OriginalChipContent = chipPanel.content;
            attachment.OriginalChipLabel = chipPanel.label != null ? chipPanel.label.GetText() : null;
            var storages = new List<GraphNodeStorage>();
            chipPanel.CollectStorage(storages);
            foreach (GraphNodeStorage storage in storages)
            {
                if (storage is GameSlotInventory slot)
                {
                    attachment.ChipInv = slot;
                    break;
                }
            }

            attachment.InputInv = StorageInPanel(row, "input") as GameGridInventory;
            attachment.OutputInv = StorageInPanel(row, "output") as GameGridInventory;
            return attachment.ChipInv != null && attachment.InputInv != null && attachment.OutputInv != null;
        }

        private static GraphNodeStorage? StorageInPanel(MachineryPanelRow row, string role)
        {
            MachineryPanel? panel = row.GetPanel(role);
            if (panel == null)
                return null;
            var storages = new List<GraphNodeStorage>();
            panel.CollectStorage(storages);
            return storages.Count > 0 ? storages[0] : null;
        }

        private static IEnumerable<GameItem> EnumeratePrinters()
        {
            var seen = new HashSet<GameItem>();
            if (EmporiumEntry.Instance == null)
                yield break;
            List<GameItem>? items = null;
            try
            {
                items = EmporiumEntry.Instance.GetAllOwnedItemsByTag(PrinterChipConfigRules.PrinterTag);
            }
            catch
            {
                items = null;
            }
            if (items != null)
            {
                foreach (GameItem item in items)
                {
                    if (IsPrinter(item) && seen.Add(item))
                        yield return item;
                }
            }
        }

        private static ISet<string> BusySelectedKeys()
        {
            var printers = new List<(bool Busy, string? SelectedKey)>();
            foreach (GameItem printer in EnumeratePrinters())
                printers.Add((IsBusy(printer), GetSelectedKey(printer)));
            return PrinterChipConfigRules.BusySelectedKeys(printers);
        }

        private static bool IsBusy(GameItem printer)
        {
            try
            {
                if (printer.IsTag("LOCKED_WORKING_TAG"))
                    return true;
                return string.Equals(
                    MachineProgressHelper.GetMachineState(printer),
                    PrinterChipConfigRules.WorkingState,
                    StringComparison.Ordinal);
            }
            catch
            {
                return false;
            }
        }

        private static bool IsChip(GameItem? item)
        {
            return item != null &&
                item.IsTag(PrinterChipConfigRules.ChipTag) &&
                !IsProxy(item) &&
                !ProgrammableChipHelper.IsProgrammableChip(item);
        }

        private static bool IsProxy(GameItem? item)
        {
            return item != null && item.IsTag(PrinterChipConfigRules.ProxyTag);
        }

        private static bool HasRealChip(GameSlotInventory? slot)
        {
            return slot?.childItem != null && IsChip(slot.childItem);
        }

        private static string? RealChipKey(GameSlotInventory? slot)
        {
            return HasRealChip(slot) ? slot!.childItem.identifier : null;
        }

        private static string? GetSelectedKey(GameItem printer)
        {
            if (!printer.IsTag(PrinterChipConfigRules.SelectedChipTag))
                return null;
            return PrinterChipConfigRules.ChipKey(
                printer.GetTagReadonly(PrinterChipConfigRules.SelectedChipTag).GetString());
        }

        private static void SetSelectedKey(GameItem printer, string key)
        {
            printer.ModifyTag(PrinterChipConfigRules.SelectedChipTag, delegate(TagState state)
            {
                state.Enable().SetString(key);
            });
        }

        private static void ClearSelection(string key)
        {
            foreach (GameItem printer in EnumeratePrinters())
            {
                if (IsBusy(printer))
                    continue;
                if (string.Equals(GetSelectedKey(printer), key, StringComparison.Ordinal))
                {
                    printer.DisableTag(PrinterChipConfigRules.SelectedChipTag);
                    RefreshPrinterStatus(printer);
                }
            }
        }

        private static bool IsDefinitionAvailable(string key)
        {
            GameItem? item = CreateBlueprint(key);
            if (item == null)
                return false;
            bool available = IsChip(item) || item.IsTag(PrinterChipConfigRules.ChipTag);
            item.EnableTag(PrinterChipConfigRules.ProxyTag);
            item.Destroy();
            return available;
        }

        private static bool TryDescribe(
            string key,
            string locale,
            out PrinterChipRowInfo info,
            bool includeTypes = true,
            bool requireAvailable = false)
        {
            info = default;
            GameItem? item = CreateBlueprint(key);
            if (item == null)
                return false;
            try
            {
                if (requireAvailable)
                {
                    // Same check as IsDefinitionAvailable, on this single temporary chip.
                    bool available = IsChip(item) || item.IsTag(PrinterChipConfigRules.ChipTag);
                    if (!available)
                        return false;
                }

                string targetId = item.IsTag("PROGRESS_ITEM_TARGET_ITEM_ID_TAG")
                    ? item.GetTagReadonly("PROGRESS_ITEM_TARGET_ITEM_ID_TAG").GetString()
                    : "";
                string targetName = !string.IsNullOrEmpty(targetId)
                    ? GeneralHelper.GetDisplayNameFromID(targetId)
                    : "";
                string? ammoName = null;
                string resolvedAmmoId = AmmoItemIds.PrinterRecipeAmmoId(key) ?? string.Empty;
                if (resolvedAmmoId.Length > 0)
                {
                    ammoName = GeneralHelper.GetDisplayNameFromID(resolvedAmmoId);
                    if (string.IsNullOrEmpty(ammoName) || ammoName == resolvedAmmoId)
                        ammoName = AmmoItemLocalization.AmmoName(resolvedAmmoId, locale);
                }
                string title = AmmoItemLocalization.PrinterRecipeTitle(
                    key, targetId, targetName, ammoName, item.name, locale);
                if (string.IsNullOrEmpty(title))
                    title = key;
                int count = item.IsTag("PROGRESS_ITEM_TARGET_ITEM_COUNT_TAG")
                    ? item.GetTagReadonly("PROGRESS_ITEM_TARGET_ITEM_COUNT_TAG").GetInt()
                    : 1;
                string? materials = FormatMaterials(item, locale);
                string? modules = FormatModules(item, locale);
                info = new PrinterChipRowInfo(
                    key,
                    title,
                    PrinterChipConfigLocalization.OutputCount(locale, Math.Max(1, count)),
                    materials,
                    modules,
                    includeTypes ? ReadOutputTypes(key, targetId) : NoTypes);
                return true;
            }
            finally
            {
                item.EnableTag(PrinterChipConfigRules.ProxyTag);
                item.Destroy();
            }
        }

        // 2026-12-19 tabs: the output item's tooltip types (GameItem.GetGameItemType).
        // A temporary output instance is created and destroyed like the blueprint above.
        private static readonly string[] NoTypes = new string[0];

        private static string[] ReadOutputTypes(string key, string targetId)
        {
            if (string.IsNullOrEmpty(targetId))
            {
                DebugLog.Log(() => "[printer-chip] tab-types key=" + key + " target=<none> types=[]");
                return NoTypes;
            }
            GameItem? output = null;
            try
            {
                output = DirectoryMaster.Item(targetId);
                if (output == null)
                {
                    DebugLog.Log(() => "[printer-chip] tab-types key=" + key + " target=" + targetId + " missing");
                    return NoTypes;
                }
                List<string>? types = output.GetGameItemType();
                string[] result = types == null ? NoTypes : types.ToArray();
                DebugLog.Log(() => "[printer-chip] tab-types key=" + key + " target=" + targetId +
                    " types=[" + string.Join(",", result) + "]");
                return result;
            }
            catch (Exception exception)
            {
                DebugLog.Log(() => "[printer-chip] tab-types key=" + key + " target=" + targetId +
                    " error=" + exception.GetType().Name + ": " + exception.Message);
                return NoTypes;
            }
            finally
            {
                if (output != null)
                {
                    try
                    {
                        output.EnableTag(PrinterChipConfigRules.ProxyTag);
                        output.Destroy();
                    }
                    catch
                    {
                    }
                }
            }
        }

        internal static string TabLabel(string tabId, string locale)
        {
            if (string.Equals(tabId, PrinterChipConfigTabRules.AllTabId, StringComparison.Ordinal))
                return PrinterChipConfigLocalization.TabAll(locale);
            if (string.Equals(tabId, PrinterChipConfigTabRules.OtherTabId, StringComparison.Ordinal))
                return PrinterChipConfigLocalization.TabOther(locale);
            try
            {
                string name = TypeHelper.GetTypeDisplayName(tabId);
                if (!string.IsNullOrWhiteSpace(name) &&
                    name.IndexOf("No translation", StringComparison.OrdinalIgnoreCase) < 0)
                    return name;
            }
            catch
            {
            }
            return tabId;
        }

        private static string? FormatMaterials(GameItem item, string locale)
        {
            if (!item.IsTag("PROGRESS_ITEM_USE_ADDITIONAL_ITEMS"))
                return null;
            int types = item.IsTag("REQUIRED_ITEM_TYPE_COUNT_TAG")
                ? item.GetTagReadonly("REQUIRED_ITEM_TYPE_COUNT_TAG").GetInt()
                : 0;
            var parts = new List<string>();
            for (int i = 0; i < types; i++)
            {
                string idTag = "REQUIRED_ITEM_ID_" + i;
                string countTag = "REQUIRED_ITEM_COUNT_" + i;
                if (!item.IsTag(idTag) || !item.IsTag(countTag))
                    break;
                string id = item.GetTagReadonly(idTag).GetString();
                int count = item.GetTagReadonly(countTag).GetInt();
                string name = GeneralHelper.GetDisplayNameFromID(id);
                parts.Add(name + " x" + count);
            }
            if (parts.Count == 0)
                return null;
            return PrinterChipConfigLocalization.Materials(locale, string.Join(", ", parts));
        }

        private static string? FormatModules(GameItem item, string locale)
        {
            List<string> tags = MachineProgressHelper.GetRequiredMachineTags(item);
            if (tags == null || tags.Count == 0)
                return null;
            var names = new List<string>();
            foreach (string tag in tags)
                names.Add(MachineProgressHelper.GetMachineTagDisplayName(tag));
            return PrinterChipConfigLocalization.Modules(locale, string.Join(", ", names));
        }

        private static GameItem? CreateBlueprint(string? key)
        {
            return CreateBlueprint(key, out _);
        }

        private static GameItem? CreateBlueprint(string? key, out string resolveDetail)
        {
            resolveDetail = "invalid-key";
            if (!PrinterChipConfigRules.IsChipKey(key))
                return null;
            try
            {
                GameItem item = DirectoryMaster.Item(key);
                if (item == null)
                {
                    resolveDetail = "DirectoryMaster.Item returned null";
                    return null;
                }
                if (string.IsNullOrEmpty(item.identifier))
                {
                    resolveDetail = "DirectoryMaster.Item returned an item with an empty identifier";
                    return null;
                }
                resolveDetail = "ok";
                return item;
            }
            catch (Exception exception)
            {
                resolveDetail = "DirectoryMaster.Item threw " + exception.GetType().Name + ": " + exception.Message;
                return null;
            }
        }

        private static void DestroyProxyIfPresent(Attachment attachment)
        {
            GameItem? child = attachment.ChipInv?.childItem;
            if (child != null && IsProxy(child))
                child.Destroy();
            if (attachment.JobBlueprint != null && IsProxy(attachment.JobBlueprint))
            {
                try
                {
                    attachment.JobBlueprint.Destroy();
                }
                catch
                {
                }
                attachment.JobBlueprint = null;
            }
        }

        private static bool TryGiveChip(string key, GameItem? preferredPrinter)
        {
                        GameItem? item = null;
            string resolveDetail = "";
            try
            {
                item = CreateBlueprint(key, out resolveDetail);
            }
            catch (Exception)
            {
                return false;
            }
            if (item == null)
            {
                                return false;
            }
                        try
            {
                GeneralHelper.SetItemOwned(item, true);
                if (item.unitCount <= 0)
                    item.unitCount = 1;
            }
            catch (Exception)
            {
            }
            bool owned = false;
            int unitCount = -1;
            string identifier = "";
            try
            {
                owned = GeneralHelper.IsItemOwned(item);
                unitCount = item.unitCount;
                identifier = item.identifier ?? "";
            }
            catch (Exception)
            {
            }
            
            if (TryRefundChipToInventories(item))
            {
                                return true;
            }
            try
            {
                item.Destroy();
                            }
            catch (Exception)
            {
            }
            return false;
        }

        private static bool TryRefundChipToInventories(GameItem item)
        {
            EmporiumEntry? emporium = EmporiumEntry.Instance;
            if (emporium == null)
            {
                                return false;
            }
            if (TryAcceptFully(emporium.invElement, item, "invElement/storage"))
                return true;
            if (TryAcceptFully(emporium.backInvinvElement, item, "backInvinvElement/back-counter"))
                return true;
                        return false;
        }

        // GraphUtils.TryAcceptAll returns leftover unplaced units; 0 means the item was fully placed.
        // unitCount 0 would also return leftover 0 without placing, so a positive amount is always passed.
        private static bool TryAcceptFully(GraphNodeStorage? storage, GameItem item)
        {
            return TryAcceptFully(storage, item, "unspecified");
        }

        private static bool TryAcceptFully(GraphNodeStorage? storage, GameItem item, string destination)
        {
            if (storage == null || item == null)
            {
                                return false;
            }
            try
            {
                int amount = item.unitCount;
                if (amount <= 0)
                    amount = 1;
                int leftover = GraphUtils.TryAcceptAll(storage, item, amount);
                bool success = PrinterChipConfigRules.IsFullyAccepted(leftover);
                                return success;
            }
            catch (Exception)
            {
                return false;
            }
        }


        private static bool TryMoveItem(GameItem item, GameItem? printer, Attachment? attachment)
        {
            if (attachment == null && printer != null)
                TryGetAttachment(printer, out attachment);
            if (TryAcceptFully(attachment?.OutputInv, item))
                return true;
            return TryRefundChipToInventories(item);
        }

        private static bool TryGetAttachment(GameItem machine, out Attachment? attachment)
        {
            return Attached.TryGetValue(machine, out attachment);
        }

        private static MachineryText? wrapProbe;

        private static bool IsLive(PixelElement? element)
        {
            try
            {
                return element != null &&
                    element.handler != null &&
                    element.handler.gameObject != null;
            }
            catch
            {
                return false;
            }
        }

        private static void DiscardWrapProbe()
        {
            MachineryText? probe = wrapProbe;
            wrapProbe = null;
            if (!IsLive(probe))
                return;
            try
            {
                UnityEngine.Object.Destroy(probe!.handler.gameObject);
            }
            catch
            {
            }
        }

        private static void DiscardStaleFeatureWidgets(Attachment attachment)
        {
            if (PrinterChipConfigSession.IsCurrent(attachment.BoundSession) &&
                IsLive(attachment.ConfigureButton) &&
                IsLive(attachment.SelectedNameText) &&
                IsLive(attachment.MaterialsText) &&
                IsLive(attachment.ModulesText) &&
                IsLive(attachment.ControlStack) &&
                IsLive(attachment.ChipPanel))
                return;
            attachment.ConfigureButton = null;
            attachment.SelectedNameText = null;
            attachment.MaterialsText = null;
            attachment.ModulesText = null;
            attachment.ControlStack = null;
            attachment.FeatureUiApplied = false;
            attachment.ControlColumnWidth = 0;
        }

        private static MachineryText CreateControlText()
        {
            MachineryText text = MachineryText.Status("", "");
            text.SetUppercase(false);
            text.SetFillWidth(true);
            return text;
        }

        private static void LockControlColumnWidth(GameItem printer, Attachment attachment)
        {
            if (attachment.ChipPanel == null)
                return;
            if (attachment.ControlColumnWidth <= 0)
            {
                string locale = PrinterChipConfigLocalization.CurrentLocale();
                SetControlText(
                    attachment.SelectedNameText,
                    PrinterChipConfigLocalization.StatusNone(locale),
                    0,
                    hideWhenEmpty: false);
                SetControlDetail(attachment.MaterialsText, null, 0);
                SetControlDetail(attachment.ModulesText, null, 0);
                attachment.ChipPanel.Validate();
                printer.contentWindow?.Validate();
                attachment.ControlColumnWidth = Math.Max(1, attachment.ChipPanel.widthPixels);
            }
            attachment.ChipPanel.SetMinWidth(attachment.ControlColumnWidth);
        }

        private static int ControlTextWidth(Attachment attachment)
        {
            int panelWidth = attachment.ControlColumnWidth > 0
                ? attachment.ControlColumnWidth
                : attachment.ChipPanel?.widthPixels ?? 0;
            return Math.Max(16, panelWidth - 2 * MachineryStyle.PANEL_PAD);
        }

        private static void SetControlDetail(MachineryText? line, string? value, int maxWidth)
        {
            SetControlText(line, value, maxWidth, hideWhenEmpty: true);
        }

        private static void SetControlText(MachineryText? line, string? value, int maxWidth, bool hideWhenEmpty)
        {
            if (line == null)
                return;
            bool visible = !hideWhenEmpty || !string.IsNullOrEmpty(value);
            string text = visible ? WrapToWidth(value ?? "", maxWidth) : "";
            line.SetText(text);
            line.SetMinHeight(visible ? 10 : 0);
            if (line.handler != null && line.handler.gameObject != null)
                line.handler.gameObject.SetActive(visible);
        }

        private static MachineryText WrapProbe()
        {
            if (!IsLive(wrapProbe))
            {
                wrapProbe = CreateControlText();
                if (wrapProbe.handler != null && wrapProbe.handler.gameObject != null)
                    wrapProbe.handler.gameObject.SetActive(false);
            }
            return wrapProbe!;
        }

        internal static string WrapConfigLabel(string text, int maxWidth)
        {
            return WrapToWidth(text ?? "", maxWidth);
        }

        private static string WrapToWidth(string text, int maxWidth)
        {
            if (string.IsNullOrEmpty(text) || maxWidth <= 0)
                return text;
            MachineryText probe = WrapProbe();
            probe.SetText(text);
            if (probe.widthPixels <= maxWidth)
                return text;
            var result = new StringBuilder();
            int index = 0;
            while (index < text.Length)
            {
                int low = 1;
                int high = text.Length - index;
                int best = 1;
                while (low <= high)
                {
                    int mid = (low + high) / 2;
                    probe.SetText(text.Substring(index, mid));
                    if (probe.widthPixels <= maxWidth || mid == 1)
                    {
                        best = mid;
                        low = mid + 1;
                    }
                    else
                    {
                        high = mid - 1;
                    }
                }
                if (index + best < text.Length && best > 1)
                {
                    for (int k = best; k >= 1; k--)
                    {
                        if (IsWrapBreak(text[index + k - 1]))
                        {
                            best = k;
                            break;
                        }
                    }
                }
                result.Append(text, index, best);
                index += best;
                if (index < text.Length)
                {
                    result.Append('\n');
                    if (text[index] == ' ')
                        index++;
                }
            }
            return result.ToString();
        }

        private static bool IsWrapBreak(char c)
        {
            return c == ' ' || c == ',' || c == '\u3001' || c == '\uff0c' || c == ':' || c == '\uff1a';
        }

        private static void DetachChipFromIntake(Attachment attachment)
        {
            if (attachment.ChipInv == null || attachment.OriginalChipContent == null)
                return;
            if (attachment.OriginalChipContent is MachineryIntake intake &&
                intake.content == attachment.ChipInv)
            {
                intake.Detach(attachment.ChipInv);
            }
        }

        private static void RestoreChipToIntake(Attachment attachment)
        {
            if (attachment.ChipInv == null || attachment.OriginalChipContent == null)
                return;
            if (attachment.OriginalChipContent is MachineryIntake intake &&
                intake.content != attachment.ChipInv)
            {
                intake.SetContent(attachment.ChipInv);
            }
        }

        private static string ConfigureLabel(string locale)
        {
            try
            {
                string text = LocHelper.GetLocalizedMechanic("mech_chem_finisher_btn_configure");
                if (!string.IsNullOrEmpty(text))
                    return text;
            }
            catch
            {
            }
            return PrinterChipConfigLocalization.ConfigureButton(locale);
        }

        private static string ControlPanelLabel(string locale)
        {
            try
            {
                string text = LocHelper.GetLocalizedMechanic("mech_chem_finisher_label_control");
                if (!string.IsNullOrEmpty(text))
                    return text;
            }
            catch
            {
            }
            return PrinterChipConfigLocalization.PanelLabel(locale);
        }

        private static string ChipPanelFallbackLabel()
        {
            try
            {
                string text = LocHelper.GetLocalizedMechanic("mech_printer_label_chip");
                if (!string.IsNullOrEmpty(text))
                    return text;
            }
            catch
            {
            }
            return "Chip";
        }
    }

    [HarmonyPatch(typeof(MachinePrinter), nameof(MachinePrinter.Printer))]
    internal static class MachinePrinterChipConfigPatch
    {
        private static void Postfix(GameItem __result)
        {
            try
            {
                PrinterChipConfigAdapter.Attach(__result);
                if (FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig))
                    PrinterChipConfigAdapter.SetEnabled(true);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not attach 3D printer chip configuration to a new printer. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }
    }

    /// <summary>
    /// Gates the vanilla MachinePrinter cycle closure so free-select feature printing can
    /// replace vanilla for that tick without removing the callback from the invocation list.
    /// 0.46D: nested DisplayClass27_0 Printer b__4 is the cycle body.
    /// </summary>
    [HarmonyPatch("MachinePrinter+<>c__DisplayClass27_0", "<Printer>b__4", MethodType.Normal)]

    [HarmonyPatch(typeof(MachineryTabs), nameof(MachineryTabs.Select))]
    internal static class PrinterLineTabSelectPatch
    {
        private static void Postfix()
        {
            try
            {
                PrinterChipConfigAdapter.SyncAllExtraLineChipPanels();
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not refresh extra printer line chip panels after a tab change. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }
    }

    internal static class MachinePrinterNativeCycleSuppressPatch
    {
        private static bool Prefix(GameItem item, GameInventory parentInventory, SlotMarker slot, ref bool __state)
        {
            __state = PrinterChipConfigAdapter.TryHandlePrinterCyclePrefix(item, parentInventory, slot);
            return __state;
        }

        private static void Postfix(GameItem item, bool __state)
        {
            if (__state)
                PrinterChipConfigAdapter.AfterPrinterCyclePrefix(item);
        }
    }

    [HarmonyPatch(typeof(ProgrammableChipHelper), nameof(ProgrammableChipHelper.ScanAllOwned))]
    internal static class ProgrammableChipScanAllOwnedPatch
    {
        private static void Postfix(GameItem chip, int __result)
        {
            try
            {
                PrinterChipConfigAdapter.NotifyProgrammableMemoryMaybeChanged(chip);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not refresh printer chip config after ScanAllOwned. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(ProgrammableChipHelper), nameof(ProgrammableChipHelper.Scan))]
    internal static class ProgrammableChipScanPatch
    {
        private static void Postfix(GameItem chip, bool __result)
        {
            if (!__result)
                return;
            try
            {
                PrinterChipConfigAdapter.NotifyProgrammableMemoryMaybeChanged(chip);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not refresh printer chip config after Scan. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }
    }

    [HarmonyPatch(typeof(ProgrammableChipHelper), nameof(ProgrammableChipHelper.Delete))]
    internal static class ProgrammableChipDeletePatch
    {
        private static void Postfix(GameItem chip, bool __result)
        {
            if (!__result)
                return;
            try
            {
                PrinterChipConfigAdapter.NotifyProgrammableMemoryMaybeChanged(chip);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not refresh printer chip config after Delete. " +
                    exception.GetType().Name + ": " + exception.Message);
            }
        }
    }
}
