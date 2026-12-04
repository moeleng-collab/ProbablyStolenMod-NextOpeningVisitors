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

    internal static class PrinterChipConfigRules
    {
        internal const string DataKey = "printer_chip_config.v1";
        internal const int SchemaVersion = 2;
        internal const string SelectedChipTag = "NOI_PRINTER_SELECTED_CHIP_ID";
        internal const string ProxyTag = "NOI_PRINTER_CHIP_PROXY_TAG";
        internal const string PrinterTag = "PRINTER_TAG";
        internal const string ChipTag = "PRINTER_CHIP_TAG";
        internal const string PrinterItemId = "printer";
        internal const string ReadyState = "STATE_READY";
        internal const string WorkingState = "STATE_WORKING";

        internal static bool ShouldUseFeatureUi(bool featureEnabled)
        {
            return featureEnabled;
        }

        internal static string? ChipKey(string? identifier)
        {
            return string.IsNullOrEmpty(identifier) ? null : identifier;
        }

        internal static bool IsChipKey(string? key)
        {
            return !string.IsNullOrEmpty(key);
        }

        internal static bool CanRegister(bool featureEnabled, string? key, ISet<string> unlockedKeys)
        {
            if (!featureEnabled || !IsChipKey(key) || unlockedKeys == null)
                return false;
            return !unlockedKeys.Contains(key!);
        }

        internal static bool TryRegister(bool featureEnabled, string? key, ISet<string> unlockedKeys)
        {
            if (!CanRegister(featureEnabled, key, unlockedKeys))
                return false;
            unlockedKeys.Add(key!);
            return true;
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
            bool featureEnabled,
            bool machineBusy,
            string? key,
            ISet<string> unlockedKeys,
            Func<string, bool>? isDefinitionAvailable = null)
        {
            if (!featureEnabled || machineBusy || !IsChipKey(key) || unlockedKeys == null || !unlockedKeys.Contains(key!))
                return false;
            if (isDefinitionAvailable != null && !isDefinitionAvailable(key!))
                return false;
            return true;
        }

        internal static List<string> VisibleRows(
            IEnumerable<string>? unlockedKeys,
            Func<string, bool>? isDefinitionAvailable)
        {
            var rows = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            if (unlockedKeys == null)
                return rows;
            foreach (string key in unlockedKeys)
            {
                if (!IsChipKey(key) || !seen.Add(key))
                    continue;
                if (isDefinitionAvailable != null && !isDefinitionAvailable(key))
                    continue;
                rows.Add(key);
            }
            rows.Sort(StringComparer.Ordinal);
            return rows;
        }

        internal static bool IsChipDropRejectedFromInput(bool featureEnabled, bool isChip)
        {
            return featureEnabled && isChip;
        }

        internal static bool CanAcceptRegistrationDrop(
            bool featureEnabled,
            bool isChip,
            bool isOwned,
            bool isProxy,
            string? key,
            ISet<string> unlockedKeys)
        {
            if (isProxy)
                return featureEnabled;
            return isChip && isOwned && CanRegister(featureEnabled, key, unlockedKeys);
        }

        internal static bool ShouldSwallowWorldChipOnReEnable(string? key, ISet<string> unlockedKeys)
        {
            return CanRegister(true, key, unlockedKeys);
        }

        internal static PrinterChipMigrationResult OnFeatureEnabledMigrate(
            IReadOnlyList<PrinterSlotSnapshot> slots,
            ISet<string> alreadyUnlocked)
        {
            var result = new PrinterChipMigrationResult();
            var registering = new HashSet<string>(StringComparer.Ordinal);
            if (alreadyUnlocked != null)
            {
                foreach (string key in alreadyUnlocked)
                {
                    if (IsChipKey(key))
                        registering.Add(key);
                }
            }

            if (slots == null)
                return result;

            foreach (PrinterSlotSnapshot slot in slots)
            {
                if (slot.Busy)
                {
                    result.DeferredPrinters.Add(slot.PrinterToken);
                    continue;
                }

                if (!IsChipKey(slot.ChipKey))
                    continue;

                if (registering.Add(slot.ChipKey!))
                    result.KeysToRegister.Add(slot.ChipKey!);
                else
                    result.ChipsToReturn.Add(slot);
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

        // Official GraphUtils.TryAcceptAll returns leftover unplaced units, not the accepted count.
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
