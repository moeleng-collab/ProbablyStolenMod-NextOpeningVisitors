using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal enum SelectiveAdsorbentResultKind
    {
        Invalid = 0,
        NoTarget = 1,
        NoDurability = 2,
        Complete = 3,
        Partial = 4
    }

    internal sealed class SelectiveAdsorbentResult
    {
        internal Dictionary<string, int> Parts { get; }
        internal int RemovedUl { get; }
        internal int DurabilitySpent { get; }
        internal SelectiveAdsorbentResultKind Kind { get; }

        internal SelectiveAdsorbentResult(
            Dictionary<string, int> parts,
            int removedUl,
            int durabilitySpent,
            SelectiveAdsorbentResultKind kind)
        {
            Parts = parts;
            RemovedUl = removedUl;
            DurabilitySpent = durabilitySpent;
            Kind = kind;
        }
    }

    internal static class SelectiveAdsorbentRules
    {
        internal const string HeavyMetalId = "heavy_metal";
        internal const string ChemicalContaminantId = "chemical_contaminant";
        internal const string HeavyMetalAdsorbentId = "heavy_metal_adsorbent";
        internal const string ChemicalContaminantAdsorbentId = "chemical_contaminant_adsorbent";
        internal const string CommonChemicalId = "common_chemical";
        internal const string RestrictedChemicalId = "restricted_chemical";
        internal const string ManifestId = "nextopeningvisitors";
        internal const int UnitValue = 65;
        internal const int InitialDurability = 100;
        internal const int MicrolitersPerMl = 1000;
        internal const int DefaultDurabilityPerMl = 1;

        internal static readonly string[] AdsorbentIds =
        {
            HeavyMetalAdsorbentId,
            ChemicalContaminantAdsorbentId
        };

        internal static bool IsSupportedTarget(string? targetId)
        {
            return targetId == HeavyMetalId || targetId == ChemicalContaminantId;
        }

        internal static string? TargetIdForItem(string? itemId)
        {
            if (itemId == HeavyMetalAdsorbentId) return HeavyMetalId;
            if (itemId == ChemicalContaminantAdsorbentId) return ChemicalContaminantId;
            return null;
        }

        internal static SelectiveAdsorbentResult Apply(
            IReadOnlyDictionary<string, int> parts,
            string? targetId,
            int durability,
            int durabilityPerMl = DefaultDurabilityPerMl)
        {
            Dictionary<string, int> next = CopyParts(parts);
            if (!IsSupportedTarget(targetId) || durabilityPerMl <= 0)
                return new SelectiveAdsorbentResult(next, 0, 0, SelectiveAdsorbentResultKind.Invalid);

            int targetUl = Math.Max(0, GetVolume(next, targetId!));
            if (targetUl == 0)
                return new SelectiveAdsorbentResult(next, 0, 0, SelectiveAdsorbentResultKind.NoTarget);
            if (durability <= 0)
                return new SelectiveAdsorbentResult(next, 0, 0, SelectiveAdsorbentResultKind.NoDurability);

            int capacityUl = durability * MicrolitersPerMl / durabilityPerMl;
            int removedUl = Math.Min(targetUl, capacityUl);
            if (removedUl == 0)
                removedUl = Math.Min(targetUl, MicrolitersPerMl);

            int spent = CeilDiv(removedUl, MicrolitersPerMl) * durabilityPerMl;
            if (spent > durability)
            {
                spent = durability;
                int limited = spent * MicrolitersPerMl / durabilityPerMl;
                if (limited == 0)
                    limited = Math.Min(targetUl, MicrolitersPerMl);
                removedUl = Math.Min(removedUl, limited);
                spent = Math.Min(durability, CeilDiv(removedUl, MicrolitersPerMl) * durabilityPerMl);
            }

            next[targetId!] = targetUl - removedUl;
            SelectiveAdsorbentResultKind kind = next[targetId!] <= 0
                ? SelectiveAdsorbentResultKind.Complete
                : SelectiveAdsorbentResultKind.Partial;
            return new SelectiveAdsorbentResult(next, removedUl, spent, kind);
        }

        internal static IReadOnlyList<string> ExtraUnpackItemIds(bool featureEnabled, string? packId)
        {
            if (featureEnabled && packId == CommonChemicalId)
                return AdsorbentIds;
            return Array.Empty<string>();
        }

        internal static List<string> AppendUnpackProducts(
            bool featureEnabled,
            string? packId,
            IEnumerable<string> vanillaProducts)
        {
            var list = new List<string>();
            if (vanillaProducts != null)
            {
                foreach (string id in vanillaProducts)
                    list.Add(id);
            }
            list.AddRange(ExtraUnpackItemIds(featureEnabled, packId));
            return list;
        }

        internal static bool VolumesMatchExceptTarget(
            IReadOnlyDictionary<string, int> before,
            IReadOnlyDictionary<string, int> after,
            string targetId,
            int removedUl)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            if (before != null)
            {
                foreach (string key in before.Keys) keys.Add(key);
            }
            if (after != null)
            {
                foreach (string key in after.Keys) keys.Add(key);
            }
            keys.Add(targetId);
            foreach (string key in keys)
            {
                int start = GetVolume(before, key);
                int end = GetVolume(after, key);
                if (key == targetId)
                {
                    if (end != start - removedUl) return false;
                }
                else if (end != start)
                {
                    return false;
                }
            }
            return true;
        }

        private static Dictionary<string, int> CopyParts(IReadOnlyDictionary<string, int> parts)
        {
            var copy = new Dictionary<string, int>(StringComparer.Ordinal);
            if (parts == null) return copy;
            foreach (KeyValuePair<string, int> pair in parts)
                copy[pair.Key] = pair.Value;
            return copy;
        }

        private static int GetVolume(IReadOnlyDictionary<string, int>? parts, string key)
        {
            if (parts != null && parts.TryGetValue(key, out int value))
                return Math.Max(0, value);
            return 0;
        }

        private static int CeilDiv(int value, int divisor)
        {
            if (value <= 0) return 0;
            return (value + divisor - 1) / divisor;
        }

        internal static bool ShouldShowResultPrompt(SelectiveAdsorbentResultKind kind)
        {
            return false;
        }
    }
}
