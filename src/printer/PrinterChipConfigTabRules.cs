using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    /// <summary>One tab of the 3D printer chip configuration list.</summary>
    internal readonly struct PrinterChipTab
    {
        internal PrinterChipTab(string id, int count)
        {
            Id = id;
            Count = count;
        }

        internal string Id { get; }
        internal int Count { get; }
    }

    /// <summary>
    /// Pure rules for grouping printer chip configuration rows by the output item's
    /// tooltip types (GameItem.GetGameItemType). 2026-12-19 tab feature.
    /// </summary>
    internal static class PrinterChipConfigTabRules
    {
        internal const string AllTabId = "__all__";
        internal const string OtherTabId = "__other__";

        // Modifier labels shown in tooltips that must not become their own tab.
        private static readonly HashSet<string> DecorativeTypes = new HashSet<string>(StringComparer.Ordinal)
        {
            "CONTRABAND",
            "LUXURY_ITEM",
            "MAKESHIFT",
            "LOWTECH",
            "MIDLINE",
            "HIGHEND",
            "RARE",
            "RESTRICTED_1",
            "RESTRICTED_2",
            "RESTRICTED_3",
            "MODDABLE",
            "NOT_FOR_RESALE",
        };

        internal static bool IsDecorative(string? type)
        {
            return !string.IsNullOrEmpty(type) && DecorativeTypes.Contains(type!);
        }

        /// <summary>Types kept as tabs: non-empty, not decorative, de-duplicated, original order.</summary>
        internal static List<string> RetainedTypes(IEnumerable<string>? types)
        {
            var kept = new List<string>();
            if (types == null)
                return kept;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (string type in types)
            {
                if (string.IsNullOrWhiteSpace(type))
                    continue;
                string trimmed = type.Trim();
                if (DecorativeTypes.Contains(trimmed) ||
                    string.Equals(trimmed, AllTabId, StringComparison.Ordinal) ||
                    string.Equals(trimmed, OtherTabId, StringComparison.Ordinal))
                    continue;
                if (seen.Add(trimmed))
                    kept.Add(trimmed);
            }
            return kept;
        }

        /// <summary>
        /// Tabs for the current list: All first, then each retained type in order of first
        /// appearance, then Other when at least one row has no retained type.
        /// </summary>
        internal static List<PrinterChipTab> BuildTabs(IReadOnlyList<IReadOnlyList<string>>? rowTypes)
        {
            var tabs = new List<PrinterChipTab>();
            int rows = rowTypes?.Count ?? 0;
            tabs.Add(new PrinterChipTab(AllTabId, rows));
            var order = new List<string>();
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            int other = 0;
            for (int i = 0; i < rows; i++)
            {
                List<string> kept = RetainedTypes(rowTypes![i]);
                if (kept.Count == 0)
                {
                    other++;
                    continue;
                }
                foreach (string type in kept)
                {
                    if (counts.TryGetValue(type, out int n))
                    {
                        counts[type] = n + 1;
                    }
                    else
                    {
                        counts[type] = 1;
                        order.Add(type);
                    }
                }
            }
            foreach (string type in order)
                tabs.Add(new PrinterChipTab(type, counts[type]));
            if (other > 0)
                tabs.Add(new PrinterChipTab(OtherTabId, other));
            return tabs;
        }

        internal static bool RowMatches(string? tabId, IEnumerable<string>? rowTypes)
        {
            if (string.IsNullOrEmpty(tabId) || string.Equals(tabId, AllTabId, StringComparison.Ordinal))
                return true;
            List<string> kept = RetainedTypes(rowTypes);
            if (string.Equals(tabId, OtherTabId, StringComparison.Ordinal))
                return kept.Count == 0;
            return kept.Contains(tabId!);
        }

        /// <summary>Keeps the selected tab while it still exists; otherwise falls back to All.</summary>
        internal static string ResolveSelected(string? selected, IReadOnlyList<PrinterChipTab>? tabs)
        {
            if (string.IsNullOrEmpty(selected) || tabs == null)
                return AllTabId;
            for (int i = 0; i < tabs.Count; i++)
            {
                if (string.Equals(tabs[i].Id, selected, StringComparison.Ordinal))
                    return selected!;
            }
            return AllTabId;
        }
    }
}
