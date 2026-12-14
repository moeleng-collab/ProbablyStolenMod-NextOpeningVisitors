using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace NextOpeningVisitors
{
    internal readonly struct PrinterSlotSnapshot
    {
        internal PrinterSlotSnapshot(string printerToken, string? chipKey, bool busy)
        {
            PrinterToken = printerToken ?? "";
            ChipKey = chipKey;
            Busy = busy;
        }

        internal string PrinterToken { get; }
        internal string? ChipKey { get; }
        internal bool Busy { get; }
    }

    internal sealed class PrinterChipMigrationResult
    {
        internal PrinterChipMigrationResult()
        {
            KeysToRegister = new List<string>();
            ChipsToReturn = new List<PrinterSlotSnapshot>();
            DeferredPrinters = new List<string>();
        }

        internal List<string> KeysToRegister { get; }
        internal List<PrinterSlotSnapshot> ChipsToReturn { get; }
        internal List<string> DeferredPrinters { get; }
    }

    internal static class PrinterChipConfigSession
    {
        internal static int Id { get; private set; }

        internal static void Begin()
        {
            Id++;
        }

        internal static bool IsCurrent(int boundSession)
        {
            return boundSession == Id;
        }
    }

    /// <summary>
    /// FreeSelect = mod config UI without placing chips (needs owned programmable chip with scanned memory).
    /// VanillaPhysical = chip must sit in the printer slot (vanilla).
    /// </summary>
    internal enum PrinterChipAccessMode
    {
        VanillaPhysical = 0,
        FreeSelect = 1
    }

    internal static class PrinterChipConfigRules
    {
        internal const string DataKey = "printer_chip_config.v1";
        internal const int SchemaVersion = 2;
        internal const string SelectedChipTag = "NOI_PRINTER_SELECTED_CHIP_ID";
        internal const string ProxyTag = "NOI_PRINTER_CHIP_PROXY_TAG";
        internal const string PrinterTag = "PRINTER_TAG";
        internal const string ChipTag = "PRINTER_CHIP_TAG";
        internal const string ProgrammableChipId = "programmable_printer_chip";
        internal const string ProgrammableChipTag = "PROGRAMMABLE_CHIP_TAG";
        internal const string ProgrammableMemoryTag = "PROGRAMMABLE_CHIP_MEMORY_STRING";
        internal const string PrinterItemId = "printer";
        internal const string ReadyState = "STATE_READY";
        internal const string WorkingState = "STATE_WORKING";
        internal const char MemorySeparator = ';';

        internal static PrinterChipAccessMode ResolveAccessMode(
            bool featureEnabled,
            bool ownsProgrammableChip,
            int scannedRecipeCount)
        {
            if (!featureEnabled)
                return PrinterChipAccessMode.VanillaPhysical;
            if (ownsProgrammableChip && scannedRecipeCount > 0)
                return PrinterChipAccessMode.FreeSelect;
            return PrinterChipAccessMode.VanillaPhysical;
        }

        internal static bool ShouldUseFeatureUi(
            bool featureEnabled,
            bool ownsProgrammableChip,
            int scannedRecipeCount)
        {
            return ResolveAccessMode(featureEnabled, ownsProgrammableChip, scannedRecipeCount) ==
                PrinterChipAccessMode.FreeSelect;
        }

        internal static string? ChipKey(string? identifier)
        {
            return string.IsNullOrEmpty(identifier) ? null : identifier;
        }

        internal static bool IsChipKey(string? key)
        {
            return !string.IsNullOrEmpty(key);
        }

        internal static bool IsProgrammableChipKey(string? key)
        {
            return string.Equals(key, ProgrammableChipId, StringComparison.Ordinal);
        }

        internal static List<string> ParseMemoryString(string? raw)
        {
            var list = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(raw))
                return list;
            string[] parts = raw!.Split(MemorySeparator);
            foreach (string part in parts)
            {
                if (!IsChipKey(part) || IsProgrammableChipKey(part) || !seen.Add(part))
                    continue;
                list.Add(part);
            }
            return list;
        }

        // Drag-to-register consume is retired; keep helpers returning false so old call sites stay safe.
        internal static bool CanRegister(bool featureEnabled, string? key, ISet<string> unlockedKeys)
        {
            return false;
        }

        internal static bool TryRegister(bool featureEnabled, string? key, ISet<string> unlockedKeys)
        {
            return false;
        }

        internal static ISet<string> BusySelectedKeys(IEnumerable<(bool Busy, string? SelectedKey)> printers)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            if (printers == null)
                return keys;
            foreach ((bool busy, string? selectedKey) in printers)
            {
                if (busy && IsChipKey(selectedKey))
                    keys.Add(selectedKey!);
            }
            return keys;
        }

        internal static bool CanUnregister(
            bool featureEnabled,
            string? key,
            ISet<string> unlockedKeys,
            ISet<string> busySelectedKeys)
        {
            if (!featureEnabled || !IsChipKey(key) || unlockedKeys == null || !unlockedKeys.Contains(key!))
                return false;
            if (busySelectedKeys != null && busySelectedKeys.Contains(key!))
                return false;
            return true;
        }

        internal static bool TryUnregister(
            bool featureEnabled,
            string? key,
            ISet<string> unlockedKeys,
            ISet<string> busySelectedKeys)
        {
            if (!CanUnregister(featureEnabled, key, unlockedKeys, busySelectedKeys))
                return false;
            unlockedKeys.Remove(key!);
            return true;
        }

        internal static bool CanSelect(
            bool freeSelectActive,
            bool machineBusy,
            string? key,
            ISet<string> availableKeys,
            Func<string, bool>? isDefinitionAvailable = null)
        {
            if (!freeSelectActive || machineBusy || !IsChipKey(key) || IsProgrammableChipKey(key))
                return false;
            if (availableKeys == null || !availableKeys.Contains(key!))
                return false;
            if (isDefinitionAvailable != null && !isDefinitionAvailable(key!))
                return false;
            return true;
        }

        /// <summary>
        /// Build a unique, sorted recipe-key list. Free-select UI passes unlockedKeys=null and
        /// only scannedMemoryKeys (t308u). The unlockedKeys parameter remains for helpers/tests
        /// that intentionally inspect the historical bank.
        /// </summary>
        internal static List<string> VisibleRows(
            IEnumerable<string>? unlockedKeys,
            IEnumerable<string>? scannedMemoryKeys,
            Func<string, bool>? isDefinitionAvailable)
        {
            var rows = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            void Consider(IEnumerable<string>? source)
            {
                if (source == null)
                    return;
                foreach (string key in source)
                {
                    if (!IsChipKey(key) || IsProgrammableChipKey(key) || !seen.Add(key))
                        continue;
                    if (isDefinitionAvailable != null && !isDefinitionAvailable(key))
                        continue;
                    rows.Add(key);
                }
            }
            Consider(unlockedKeys);
            Consider(scannedMemoryKeys);
            rows.Sort(StringComparer.Ordinal);
            return rows;
        }

        // Backward-compatible overload used by older tests/call sites: unlocked only.
        internal static List<string> VisibleRows(
            IEnumerable<string>? unlockedKeys,
            Func<string, bool>? isDefinitionAvailable)
        {
            return VisibleRows(unlockedKeys, null, isDefinitionAvailable);
        }

        internal static bool IsChipDropRejectedFromInput(bool freeSelectActive, bool isChip)
        {
            return freeSelectActive && isChip;
        }

        internal static bool CanAcceptRegistrationDrop(
            bool freeSelectActive,
            bool isChip,
            bool isOwned,
            bool isProxy,
            string? key,
            ISet<string> unlockedKeys)
        {
            if (isProxy)
                return freeSelectActive;
            // Consume-on-drop registration retired; physical chips belong in the vanilla slot outside FreeSelect.
            return false;
        }

        internal static bool ShouldSwallowWorldChipOnReEnable(string? key, ISet<string> unlockedKeys)
        {
            return false;
        }

        internal static PrinterChipMigrationResult OnFeatureEnabledMigrate(
            IReadOnlyList<PrinterSlotSnapshot> slots,
            ISet<string> alreadyUnlocked)
        {
            // Idle chips in slots are no longer auto-consumed into the unlock table.
            var result = new PrinterChipMigrationResult();
            if (slots == null)
                return result;
            foreach (PrinterSlotSnapshot slot in slots)
            {
                if (slot.Busy)
                    result.DeferredPrinters.Add(slot.PrinterToken);
            }
            return result;
        }

        internal const string RefundMainInventory = "invElement";
        internal const string RefundBackInventory = "backInvinvElement";

        internal static readonly string[] RefundDestinations =
        {
            RefundMainInventory,
            RefundBackInventory
        };

        internal static bool IsFullyAccepted(int leftover)
        {
            return leftover == 0;
        }

        internal static bool ShouldClearPendingAfterGive(bool fullyAccepted)
        {
            return fullyAccepted;
        }

        internal static bool ShouldRetryPendingRefund(bool fullyAccepted)
        {
            return !fullyAccepted;
        }

        internal static bool ShouldAttemptFlush(bool featureEnabled, int pendingCount, bool shopReady)
        {
            return !featureEnabled && pendingCount > 0 && shopReady;
        }

        internal static bool ShouldClearSettledOnEnable(bool featureEnabled)
        {
            return featureEnabled;
        }

        internal static bool ShouldMarkRefundSettled(bool featureEnabled, int pendingCountAfterFlush)
        {
            return !featureEnabled && pendingCountAfterFlush == 0;
        }

        internal static bool ShouldRecoverOwedRefund(
            bool featureEnabled,
            IEnumerable<string>? pendingKeys,
            IEnumerable<string>? unlockedKeys,
            bool refundSettled)
        {
            if (featureEnabled || refundSettled)
                return false;
            if (HasAnyKey(pendingKeys))
                return false;
            return HasAnyKey(unlockedKeys);
        }

        internal static List<string> RecoverOwedKeys(IEnumerable<string>? unlockedKeys)
        {
            return OnFeatureDisabled(unlockedKeys);
        }

        internal static List<string> MergeUnsavedPending(
            IEnumerable<string>? loadedPending,
            IEnumerable<string>? unsavedPending,
            ISet<string>? unlockedKeys)
        {
            var merged = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            if (loadedPending != null)
            {
                foreach (string key in loadedPending)
                {
                    if (IsChipKey(key) && seen.Add(key))
                        merged.Add(key);
                }
            }
            if (unsavedPending != null)
            {
                foreach (string key in unsavedPending)
                {
                    if (!IsChipKey(key) || !seen.Add(key))
                        continue;
                    if (unlockedKeys != null && !unlockedKeys.Contains(key))
                        continue;
                    merged.Add(key);
                }
            }
            merged.Sort(StringComparer.Ordinal);
            return merged;
        }

        private static bool HasAnyKey(IEnumerable<string>? keys)
        {
            if (keys == null)
                return false;
            foreach (string key in keys)
            {
                if (IsChipKey(key))
                    return true;
            }
            return false;
        }

        internal static List<string> OnFeatureDisabled(IEnumerable<string>? bankedKeys)
        {
            var refund = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            if (bankedKeys == null)
                return refund;
            foreach (string key in bankedKeys)
            {
                if (IsChipKey(key) && seen.Add(key))
                    refund.Add(key);
            }
            refund.Sort(StringComparer.Ordinal);
            return refund;
        }

        internal static string Serialize(
            IEnumerable<string>? unlockedKeys,
            IEnumerable<string>? pendingRefund = null,
            bool refundSettled = false)
        {
            return SchemaVersion.ToString(CultureInfo.InvariantCulture)
                + "|" + JoinKeys(unlockedKeys)
                + "|" + JoinKeys(pendingRefund)
                + "|" + (refundSettled ? "1" : "0");
        }

        internal static bool TryParse(string? raw, out List<string> unlockedKeys, out List<string> pendingRefund)
        {
            return TryParse(raw, out unlockedKeys, out pendingRefund, out _);
        }

        internal static bool TryParse(
            string? raw,
            out List<string> unlockedKeys,
            out List<string> pendingRefund,
            out bool refundSettled)
        {
            unlockedKeys = new List<string>();
            pendingRefund = new List<string>();
            refundSettled = false;
            if (string.IsNullOrEmpty(raw))
                return true;

            string[] parts = raw!.Split('|');
            if (parts.Length < 2)
                return false;
            if (parts[0] == "1")
            {
                if (parts.Length > 3)
                    return false;
                if (!TryParseKeyList(parts[1], unlockedKeys))
                    return false;
                if (parts.Length == 3 && !TryParseKeyList(parts[2], pendingRefund))
                    return false;
                refundSettled = false;
                return true;
            }
            if (parts[0] == "2")
            {
                if (parts.Length != 4)
                    return false;
                if (!TryParseKeyList(parts[1], unlockedKeys))
                    return false;
                if (!TryParseKeyList(parts[2], pendingRefund))
                    return false;
                if (parts[3] == "1")
                    refundSettled = true;
                else if (parts[3] == "0")
                    refundSettled = false;
                else
                    return false;
                return true;
            }
            return false;
        }

        private static string JoinKeys(IEnumerable<string>? keys)
        {
            var unique = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            if (keys != null)
            {
                foreach (string key in keys)
                {
                    if (IsChipKey(key) && seen.Add(key))
                        unique.Add(key);
                }
            }
            unique.Sort(StringComparer.Ordinal);
            var builder = new StringBuilder();
            for (int i = 0; i < unique.Count; i++)
            {
                if (i > 0)
                    builder.Append(',');
                builder.Append(unique[i]);
            }
            return builder.ToString();
        }

        private static bool TryParseKeyList(string text, List<string> output)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(text))
                return true;
            string[] entries = text.Split(',');
            foreach (string entry in entries)
            {
                if (!IsChipKey(entry) || !seen.Add(entry))
                    return false;
                output.Add(entry);
            }
            return true;
        }
    }
}
