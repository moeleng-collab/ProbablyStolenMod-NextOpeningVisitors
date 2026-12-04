using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class PrinterChipConfigStore
    {
        private static readonly HashSet<string> Unlocked = new HashSet<string>(StringComparer.Ordinal);
        private static readonly HashSet<string> PendingRefund = new HashSet<string>(StringComparer.Ordinal);
        private static bool RefundSettled;
        private static bool PendingDirty;

        internal static ISet<string> UnlockedKeys => Unlocked;

        internal static ISet<string> PendingRefundKeys => PendingRefund;

        internal static bool IsRefundSettled => RefundSettled;

        internal static bool IsPendingDirty => PendingDirty;

        internal static void Reload()
        {
            var unsaved = PendingDirty
                ? new List<string>(PendingRefund)
                : new List<string>();
            if (!PlayerStore.HasInstance || PlayerStore.Instance == null)
            {
                // Keep in-memory pending/unlocks; there is no shop blob to load.
                if (PendingRefund.Count > 0)
                    PendingDirty = true;
                return;
            }

            Unlocked.Clear();
            PendingRefund.Clear();
            RefundSettled = false;
            string raw = ModHelper.GetModData(FeatureSettings.ModId, PrinterChipConfigRules.DataKey, "") ?? "";
            if (!PrinterChipConfigRules.TryParse(raw, out List<string> unlocked, out List<string> pending, out bool settled))
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Ignored unreadable 3D printer chip registry data so the save can still load.");
                MergeUnsaved(unsaved);
                return;
            }
            foreach (string key in unlocked)
                Unlocked.Add(key);
            foreach (string key in pending)
                PendingRefund.Add(key);
            RefundSettled = settled;
            MergeUnsaved(unsaved);
        }

        private static void MergeUnsaved(List<string> unsaved)
        {
            if (unsaved == null || unsaved.Count == 0)
                return;
            List<string> merged = PrinterChipConfigRules.MergeUnsavedPending(
                PendingRefund, unsaved, Unlocked);
            bool changed = false;
            foreach (string key in merged)
            {
                if (PendingRefund.Add(key))
                    changed = true;
            }
            if (changed)
                PendingDirty = true;
            Persist();
        }

        internal static void Persist()
        {
            if (!PlayerStore.HasInstance || PlayerStore.Instance == null)
            {
                PendingDirty = true;
                return;
            }
            try
            {
                ModHelper.SetModData(
                    FeatureSettings.ModId,
                    PrinterChipConfigRules.DataKey,
                    PrinterChipConfigRules.Serialize(Unlocked, PendingRefund, RefundSettled));
                PendingDirty = false;
            }
            catch (Exception exception)
            {
                PendingDirty = true;
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not save the 3D printer chip registry; the current run will keep the in-memory list. " +
                    exception.Message);
            }
        }

        internal static bool TryRegister(string? key)
        {
            if (!PrinterChipConfigRules.TryRegister(
                    FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig), key, Unlocked))
                return false;
            Persist();
            return true;
        }

        internal static bool TryUnregister(string? key, ISet<string> busySelectedKeys)
        {
            if (!PrinterChipConfigRules.TryUnregister(
                    FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig), key, Unlocked, busySelectedKeys))
                return false;
            Persist();
            return true;
        }

        internal static void AddUnlocked(IEnumerable<string> keys)
        {
            bool changed = false;
            foreach (string key in keys)
            {
                if (PrinterChipConfigRules.IsChipKey(key) && Unlocked.Add(key))
                    changed = true;
            }
            if (changed)
                Persist();
        }

        internal static void QueueRefund(IEnumerable<string> keys)
        {
            bool changed = false;
            bool any = false;
            foreach (string key in keys)
            {
                if (!PrinterChipConfigRules.IsChipKey(key))
                    continue;
                any = true;
                if (PendingRefund.Add(key))
                    changed = true;
            }
            if (any && RefundSettled)
            {
                RefundSettled = false;
                changed = true;
            }
            if (changed)
                Persist();
        }

        internal static void ClearRefund(string key)
        {
            if (PendingRefund.Remove(key))
                Persist();
        }

        internal static void SetRefundSettled(bool settled)
        {
            if (RefundSettled == settled)
                return;
            RefundSettled = settled;
            Persist();
        }

        internal static List<string> RecoverOwedIfNeeded(bool featureEnabled)
        {
            if (!PrinterChipConfigRules.ShouldRecoverOwedRefund(
                    featureEnabled, PendingRefund, Unlocked, RefundSettled))
                return new List<string>();
            List<string> owed = PrinterChipConfigRules.RecoverOwedKeys(Unlocked);
            QueueRefund(owed);
            return owed;
        }
    }
}
