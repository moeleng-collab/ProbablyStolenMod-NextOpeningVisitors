using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure rules for the seed gene editor cheat feature. No Unity / game types.
    /// Exclusive / incompatible conflict mirrors PlantGeneticsHelper.GetExclusiveTrait
    /// and GetIncompatibleTrait (vanilla DNA apply refuses; it does not replace).
    /// </summary>
    internal static class SeedGeneEditorRules
    {
        internal const int DefaultNewRank = 1;

        internal enum GeneConflictKind
        {
            None = 0,
            Exclusive = 1,
            Incompatible = 2,
        }

        /// <summary>
        /// One gene already present on the seed, for conflict checks without game types.
        /// </summary>
        internal readonly struct GenePresence
        {
            internal readonly string Id;
            internal readonly string ExclusiveGroup;
            internal readonly IReadOnlyList<string> IncompatibleWith;

            internal GenePresence(string id, string exclusiveGroup, IReadOnlyList<string>? incompatibleWith)
            {
                Id = id ?? string.Empty;
                ExclusiveGroup = exclusiveGroup ?? string.Empty;
                IncompatibleWith = incompatibleWith ?? Array.Empty<string>();
            }
        }

        internal static bool ShouldShowEditor(bool featureOn, bool scannerOn, bool isSeed, bool hasPlant)
        {
            return featureOn && scannerOn && isSeed && hasPlant;
        }

        internal static bool IsUnlimitedMaxRank(int maxRank)
        {
            return maxRank == int.MaxValue || maxRank <= 0;
        }

        internal static int ClampRank(int rank, int maxRank, bool unlimited)
        {
            if (rank <= 0) return 0;
            if (unlimited) return rank;
            int cap = Math.Max(1, maxRank);
            return Math.Min(rank, cap);
        }

        /// <summary>Returns the new rank after +, or the unchanged rank when already at cap.</summary>
        internal static int RankAfterPlus(int currentRank, int maxRank, bool unlimited)
        {
            int current = Math.Max(0, currentRank);
            if (current <= 0) return ClampRank(DefaultNewRank, maxRank, unlimited);
            return ClampRank(current + 1, maxRank, unlimited);
        }

        /// <summary>Returns the new rank after −. 0 means the gene should be removed.</summary>
        internal static int RankAfterMinus(int currentRank)
        {
            return Math.Max(0, currentRank - 1);
        }

        /// <summary>
        /// Add-gene resolution: absent → rank 1; already present → +1 (clamped). Never duplicates rows.
        /// </summary>
        internal static int RankAfterAdd(int existingRank, int maxRank, bool unlimited)
        {
            if (existingRank <= 0) return ClampRank(DefaultNewRank, maxRank, unlimited);
            return ClampRank(existingRank + 1, maxRank, unlimited);
        }

        internal static bool IsRemoveRank(int rank) => rank <= 0;

        /// <summary>
        /// Whether raising/adding this gene should run exclusive/incompatible checks.
        /// Minus / remove never conflicts. No-op same-rank changes skip checks.
        /// </summary>
        internal static bool ShouldCheckConflictOnRankChange(int currentRank, int nextRank)
        {
            if (nextRank <= 0) return false;
            if (nextRank <= currentRank) return false;
            return true;
        }

        /// <summary>
        /// Mirrors vanilla GetIncompatibleTrait then GetExclusiveTrait order used by CanApplyTrait.
        /// Incompatible is checked first; exclusive group second. Same-id rows are ignored.
        /// Opening the editor does not call this — existing opposite pairs are left alone until add/+.
        /// </summary>
        internal static GeneConflictKind FindApplyConflict(
            string candidateId,
            string candidateExclusiveGroup,
            IReadOnlyList<string>? candidateIncompatibleWith,
            IReadOnlyList<GenePresence> existing,
            out string blockingTraitId)
        {
            blockingTraitId = string.Empty;
            if (string.IsNullOrEmpty(candidateId) || existing == null)
                return GeneConflictKind.None;

            IReadOnlyList<string> candidateIncompat =
                candidateIncompatibleWith ?? Array.Empty<string>();

            for (int i = 0; i < existing.Count; i++)
            {
                GenePresence carried = existing[i];
                if (string.IsNullOrEmpty(carried.Id) || carried.Id.Equals(candidateId))
                    continue;
                if (ListContains(candidateIncompat, carried.Id) ||
                    ListContains(carried.IncompatibleWith, candidateId))
                {
                    blockingTraitId = carried.Id;
                    return GeneConflictKind.Incompatible;
                }
            }

            if (!string.IsNullOrEmpty(candidateExclusiveGroup))
            {
                for (int i = 0; i < existing.Count; i++)
                {
                    GenePresence carried = existing[i];
                    if (string.IsNullOrEmpty(carried.Id) || carried.Id.Equals(candidateId))
                        continue;
                    if (!string.IsNullOrEmpty(carried.ExclusiveGroup) &&
                        candidateExclusiveGroup.Equals(carried.ExclusiveGroup))
                    {
                        blockingTraitId = carried.Id;
                        return GeneConflictKind.Exclusive;
                    }
                }
            }

            return GeneConflictKind.None;
        }

        /// <summary>
        /// Whether a gene should appear in the Add Gene picker: hide if already on the seed
        /// or if FindApplyConflict would refuse adding it (exclusive / incompatible).
        /// </summary>
        internal static bool ShouldOfferInAddList(
            string candidateId,
            string candidateExclusiveGroup,
            IReadOnlyList<string>? candidateIncompatibleWith,
            IReadOnlyList<GenePresence> existing)
        {
            if (string.IsNullOrEmpty(candidateId) || existing == null)
                return false;
            for (int i = 0; i < existing.Count; i++)
            {
                if (candidateId.Equals(existing[i].Id))
                    return false;
            }
            return FindApplyConflict(
                    candidateId,
                    candidateExclusiveGroup,
                    candidateIncompatibleWith,
                    existing,
                    out _) == GeneConflictKind.None;
        }

        private static bool ListContains(IReadOnlyList<string> list, string value)
        {
            if (list == null || string.IsNullOrEmpty(value)) return false;
            for (int i = 0; i < list.Count; i++)
            {
                if (value.Equals(list[i])) return true;
            }
            return false;
        }
    }
}
