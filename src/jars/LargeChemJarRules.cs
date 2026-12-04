using System;
using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal static class LargeChemJarRules
    {
        internal const string ManifestId = "nextopeningvisitors";
        internal const int FeatureId = 23;
        internal const int BatchMultiplier = 20;
        internal const int SplitCount = 20;
        internal const int JarOccupiedCells = 4;

        internal const string DreamDustId = "dream_dust";
        internal const string CaffeinePillId = "caffeine_pill";
        internal const string DreamDustJarId = "dream_dust_jar";
        internal const string CaffeinePillJarId = "caffeine_pill_jar";
        internal const string ChemFinisherId = "chem_finisher";

        internal const int DreamDustVolumeUl = 2000;
        internal const int CaffeinePillVolumeUl = 5000;
        internal const long DreamDustUnitValue = 18L;
        internal const long CaffeinePillUnitValue = 10L;

        internal static readonly string[] JarIds = { DreamDustJarId, CaffeinePillJarId };
        internal static readonly string[] BatchRecipeIds = { DreamDustId, CaffeinePillId };

        internal static bool ShouldRegisterItems(bool featureEnabled)
        {
            return featureEnabled;
        }

        internal static bool ShouldRunBatchAndSplit(bool featureEnabled)
        {
            return featureEnabled;
        }

        internal static int VanillaOutputCount()
        {
            return 1;
        }

        internal static bool IsBatchRecipe(string? recipeId)
        {
            return recipeId == DreamDustId || recipeId == CaffeinePillId;
        }

        internal static bool IsJarId(string? itemId)
        {
            return itemId == DreamDustJarId || itemId == CaffeinePillJarId;
        }

        internal static string? JarIdForRecipe(string? recipeId)
        {
            if (recipeId == DreamDustId) return DreamDustJarId;
            if (recipeId == CaffeinePillId) return CaffeinePillJarId;
            return null;
        }

        internal static string? RecipeIdForJar(string? jarId)
        {
            if (jarId == DreamDustJarId) return DreamDustId;
            if (jarId == CaffeinePillJarId) return CaffeinePillId;
            return null;
        }

        // Official loose items call SetCompositionStreetStandard with the recipe
        // identifier before the first GradeProduct. An empty chem product grades
        // as starch_grade (淀粉级). Other mods may copy or stack on that first
        // grade, so jars must use the official recipe id, not the jar id.
        internal static string? StreetStandardRecipeId(string? jarOrRecipeId)
        {
            if (IsBatchRecipe(jarOrRecipeId))
                return jarOrRecipeId;
            return RecipeIdForJar(jarOrRecipeId);
        }

        internal static bool ShouldApplyStreetStandardBeforeFirstGrade(bool featureEnabled, string? jarOrRecipeId)
        {
            return featureEnabled && StreetStandardRecipeId(jarOrRecipeId) != null;
        }

        internal static int RequiredVolumeUl(string? recipeId)
        {
            if (recipeId == DreamDustId) return DreamDustVolumeUl;
            if (recipeId == CaffeinePillId) return CaffeinePillVolumeUl;
            return 0;
        }

        internal static int BatchVolumeUl(string? recipeId)
        {
            int single = RequiredVolumeUl(recipeId);
            return single <= 0 ? 0 : single * BatchMultiplier;
        }

        internal static long UnitValue(string? recipeOrJarId)
        {
            if (recipeOrJarId == DreamDustId || recipeOrJarId == DreamDustJarId)
                return recipeOrJarId == DreamDustJarId ? DreamDustUnitValue * BatchMultiplier : DreamDustUnitValue;
            if (recipeOrJarId == CaffeinePillId || recipeOrJarId == CaffeinePillJarId)
                return recipeOrJarId == CaffeinePillJarId ? CaffeinePillUnitValue * BatchMultiplier : CaffeinePillUnitValue;
            return 0L;
        }

        internal static long BatchUnitValue(string? recipeId)
        {
            if (recipeId == DreamDustId) return DreamDustUnitValue * BatchMultiplier;
            if (recipeId == CaffeinePillId) return CaffeinePillUnitValue * BatchMultiplier;
            return 0L;
        }

        internal static bool CanBatchOutput(
            bool featureEnabled,
            string? recipeId,
            int containerVolumeUl,
            bool containerIsWet,
            bool recipeRequiresDry,
            bool outputCanAcceptJar)
        {
            if (!featureEnabled || !IsBatchRecipe(recipeId))
                return false;
            if (containerVolumeUl < BatchVolumeUl(recipeId))
                return false;
            if (recipeRequiresDry && containerIsWet)
                return false;
            return outputCanAcceptJar;
        }

        internal static bool ShouldShowAddedBatchButton(bool featureEnabled, string? recipeId)
        {
            return featureEnabled && IsBatchRecipe(recipeId);
        }

        internal static bool ShouldHandleOfficialBatchClick(bool featureEnabled, string? recipeId)
        {
            return featureEnabled && IsBatchRecipe(recipeId);
        }

        internal static bool CanSplit(
            bool featureEnabled,
            string? itemId,
            int freeCellsExcludingJar,
            int jarOccupiedCells = JarOccupiedCells)
        {
            if (!featureEnabled || !IsJarId(itemId))
                return false;
            if (jarOccupiedCells < 0 || freeCellsExcludingJar < 0)
                return false;
            return freeCellsExcludingJar + jarOccupiedCells >= SplitCount;
        }

        internal static bool CanRecombine(bool featureEnabled, int looseCount)
        {
            return false;
        }

        internal static Dictionary<string, int> ScaleComposition(
            IReadOnlyDictionary<string, int>? parts,
            int multiplier)
        {
            var scaled = new Dictionary<string, int>(StringComparer.Ordinal);
            if (parts == null || multiplier <= 0)
                return scaled;
            foreach (KeyValuePair<string, int> pair in parts)
            {
                if (string.IsNullOrEmpty(pair.Key) || pair.Value <= 0)
                    continue;
                scaled[pair.Key] = pair.Value * multiplier;
            }
            return scaled;
        }

        internal static List<Dictionary<string, int>> SplitComposition(
            IReadOnlyDictionary<string, int>? jarParts,
            int count = SplitCount)
        {
            var shares = new List<Dictionary<string, int>>(Math.Max(0, count));
            if (count <= 0)
                return shares;
            for (int i = 0; i < count; i++)
                shares.Add(new Dictionary<string, int>(StringComparer.Ordinal));
            if (jarParts == null)
                return shares;
            foreach (KeyValuePair<string, int> pair in jarParts)
            {
                if (string.IsNullOrEmpty(pair.Key) || pair.Value < 0)
                    continue;
                int baseShare = pair.Value / count;
                int remainder = pair.Value % count;
                for (int i = 0; i < count; i++)
                {
                    int volume = baseShare + (i < remainder ? 1 : 0);
                    if (volume > 0)
                        shares[i][pair.Key] = volume;
                }
            }
            return shares;
        }

        internal static int CompositionTotal(IReadOnlyDictionary<string, int>? parts)
        {
            if (parts == null)
                return 0;
            int total = 0;
            foreach (KeyValuePair<string, int> pair in parts)
            {
                if (pair.Value > 0)
                    total += pair.Value;
            }
            return total;
        }
    }
}
