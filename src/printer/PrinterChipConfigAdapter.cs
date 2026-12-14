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
        }

        private static readonly ConditionalWeakTable<GameItem, Attachment> Attached =
            new ConditionalWeakTable<GameItem, Attachment>();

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
            SetSelectedKey(printer, key);
            RefreshPrinterStatus(printer);
            DebugLog.Log(() => "[printer-chip] selected " + key + " on printer");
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

        internal static List<PrinterChipRowInfo> VisibleRowInfo(string locale)
        {
            CollectProgrammableScanState(out _, out _, out List<string> memory);
            var rows = new List<PrinterChipRowInfo>();
            // Free-select UI: scanned programmable memory only. Do not union historical
            // UnlockedKeys (old drag-register bank), or the list can show chips the
            // programmable window does not (t308u: extra printer_chip_pistol / Liberator).
            foreach (string key in PrinterChipConfigRules.VisibleRows(
                         null, memory, IsDefinitionAvailable))
            {
                if (TryDescribe(key, locale, out PrinterChipRowInfo info))
                    rows.Add(info);
            }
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
                TryDescribe(key!, locale, out PrinterChipRowInfo info))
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

            attachment.OriginalCycle = machine.onCycleEndSlotItemFunc;
            machine.onCycleEndSlotItemFunc = OnWrappedCycle;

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
            printer.contentWindow?.Validate();
        }

        private static void OnWrappedCycle(GameItem machine, GameInventory inventory, SlotMarker slot)
        {
            if (!TryGetAttachment(machine, out Attachment? attachment) || attachment == null)
            {
                return;
            }
            try
            {
                EnsureUiModeSynced();
                bool freeSelect = IsFreeSelectActive();
                if (!freeSelect || HasRealChip(attachment.ChipInv))
                {
                    attachment.OriginalCycle?.Invoke(machine, inventory, slot);
                    if (freeSelect && !IsBusy(machine))
                        MigrateIdlePrinters();
                    return;
                }

                RunFeatureCycle(machine, attachment);
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "3D printer chip configuration could not process a machine cycle; vanilla handling will continue. " +
                    exception.GetType().Name + ": " + exception.Message);
                try
                {
                    attachment.OriginalCycle?.Invoke(machine, inventory, slot);
                }
                catch
                {
                }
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

        private static bool TryDescribe(string key, string locale, out PrinterChipRowInfo info)
        {
            info = default;
            GameItem? item = CreateBlueprint(key);
            if (item == null)
                return false;
            try
            {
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
                    modules);
                return true;
            }
            finally
            {
                item.EnableTag(PrinterChipConfigRules.ProxyTag);
                item.Destroy();
            }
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
