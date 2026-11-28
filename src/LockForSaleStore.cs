using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class LockForSaleStore
    {
        internal const string DataKey = "lock_for_sale.types";

        private static readonly HashSet<string> Locked = new HashSet<string>(StringComparer.Ordinal);

        internal static void Reload()
        {
            Locked.Clear();
            if (!PlayerStore.HasInstance || PlayerStore.Instance == null) return;
            string raw = ModHelper.GetModData(FeatureSettings.ModId, DataKey, "") ?? "";
            if (LockForSaleRules.TryParse(raw, out HashSet<string> parsed) && parsed != null)
            {
                foreach (string key in parsed) Locked.Add(key);
            }
        }

        internal static bool ShouldExclude(GameItem? item)
        {
            if (item == null) return false;
            return LockForSaleRules.ShouldExcludeFromStocking(
                FeatureSettings.IsEnabled(ModFeature.OneClickStocking),
                item.identifier,
                Locked);
        }

        internal static bool IsTypeLocked(string? identifier)
        {
            return LockForSaleRules.IsLocked(identifier, Locked);
        }

        internal static void Toggle(string? identifier)
        {
            HashSet<string> next = LockForSaleRules.Toggle(identifier, Locked);
            Locked.Clear();
            foreach (string key in next) Locked.Add(key);
            Persist();
        }

        private static void Persist()
        {
            if (!PlayerStore.HasInstance || PlayerStore.Instance == null) return;
            try
            {
                ModHelper.SetModData(FeatureSettings.ModId, DataKey, LockForSaleRules.Serialize(Locked));
            }
            catch (Exception exception)
            {
                NextOpeningVisitorsMod.Log?.Warning(
                    "Could not save lock-for-sale types; the current run will keep the in-memory list. " +
                    exception.Message);
            }
        }
    }
}
