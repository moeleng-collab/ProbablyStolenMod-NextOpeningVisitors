using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class LockForSaleRules
    {
        internal static string TypeKey(string? identifier)
        {
            if (identifier == null) return "";
            string key = identifier.Trim();
            return key;
        }

        internal static bool MayShowMenuRow(bool stockingEnabled, string? identifier)
        {
            return stockingEnabled && TypeKey(identifier).Length > 0;
        }

        internal static bool IsLocked(string? identifier, IEnumerable<string>? lockedKeys)
        {
            string key = TypeKey(identifier);
            if (key.Length == 0 || lockedKeys == null) return false;
            foreach (string entry in lockedKeys)
            {
                if (TypeKey(entry) == key) return true;
            }
            return false;
        }

        internal static bool ShouldExcludeFromStocking(
            bool stockingEnabled, string? identifier, IEnumerable<string>? lockedKeys)
        {
            return MayShowMenuRow(stockingEnabled, identifier) && IsLocked(identifier, lockedKeys);
        }

        internal static HashSet<string> Toggle(string? identifier, IEnumerable<string>? lockedKeys)
        {
            HashSet<string> set = ParseToSet(lockedKeys);
            string key = TypeKey(identifier);
            if (key.Length == 0) return set;
            if (!set.Add(key)) set.Remove(key);
            return set;
        }

        internal static string Serialize(IEnumerable<string>? lockedKeys)
        {
            List<string> unique = new List<string>(ParseToSet(lockedKeys));
            unique.Sort(StringComparer.Ordinal);
            return unique.Count == 0 ? "" : string.Join("\n", unique);
        }

        internal static bool TryParse(string? text, out HashSet<string> lockedKeys)
        {
            lockedKeys = new HashSet<string>(StringComparer.Ordinal);
            if (text == null || text.Length == 0) return true;
            string normalized = text.Replace("\r\n", "\n").Replace("\r", "\n");
            string[] parts = normalized.Split('\n');
            foreach (string part in parts)
            {
                string key = TypeKey(part);
                if (key.Length > 0) lockedKeys.Add(key);
            }
            return true;
        }

        private static HashSet<string> ParseToSet(IEnumerable<string>? lockedKeys)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            if (lockedKeys == null) return set;
            foreach (string entry in lockedKeys)
            {
                string key = TypeKey(entry);
                if (key.Length > 0) set.Add(key);
            }
            return set;
        }
    }
}
