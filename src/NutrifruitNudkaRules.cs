using System;

namespace NextOpeningVisitors
{
    internal static class NutrifruitNudkaRules
    {
        internal const string NutrifruitId = "nutrifruit";
        internal const string NudkaId = "nudka";
        internal const string WineBottleId = "wine_bottle";
        // The returned bottle is the vanilla wine_bottle (vanilla has no separate empty wine bottle item).
        internal const string EmptyBottleId = "wine_bottle";
        // t311u: marks a nudka produced by this feature, so using it returns one wine bottle.
        internal const string BrewedNudkaTag = "NEXTOPENING_BREWED_NUDKA_TAG";
        internal const string NudkaBrewTag = "NEXTOPENING_NUDKA_BREW_TAG";
        internal const string WineIngredientTag = "WINE_INGREDIENT_TAG";
        internal const int BaseFermentationPeriod = 4;

        internal static bool ShouldTagNutrifruit(bool featureEnabled)
        {
            return featureEnabled;
        }

        internal static bool ShouldMarkNudkaBrew(bool featureEnabled, bool hasNutrifruitChild)
        {
            return featureEnabled && hasNutrifruitChild;
        }

        internal static bool ShouldFinishAsNudka(bool hasNudkaBrewTag)
        {
            return hasNudkaBrewTag;
        }

        /// <summary>
        /// t311u: a successful nudka finish removes the original wine bottle (no empty bottle is left).
        /// Only after the nudka was actually placed, so a placement failure never loses both.
        /// </summary>
        internal static bool ShouldRemoveBottleAfterNudkaFinish(bool hasNudkaBrewTag, bool nudkaPlaced)
        {
            return ShouldFinishAsNudka(hasNudkaBrewTag) && nudkaPlaced;
        }

        /// <summary>
        /// t315u: using (drinking or pouring) a nudka returns one wine bottle.
        /// Brewed nudka returns even if the feature switch is later off, because its bottle was removed at brew time.
        /// Vanilla nudka returns only while the feature is on. The same nudka returns at most once.
        /// </summary>
        internal static bool ShouldReturnBottleAfterNudkaUse(
            bool isNudka,
            bool featureEnabled,
            bool brewedByFeature,
            bool nudkaDestroyedByUse,
            bool alreadyReturned)
        {
            if (!isNudka || !nudkaDestroyedByUse || alreadyReturned) return false;
            if (brewedByFeature) return true;
            return featureEnabled;
        }

        internal static int ResolveDaysRemaining(int fermentationRemaining, int yeastPower)
        {
            int power = yeastPower < 1 ? 1 : yeastPower;
            int remaining = fermentationRemaining < 0 ? 0 : fermentationRemaining;
            if (remaining == 0) return 0;
            return (remaining + power - 1) / power;
        }

        internal static bool IsNutrifruitIdentifier(string? identifier)
        {
            return string.Equals(identifier, NutrifruitId, StringComparison.Ordinal);
        }
    }
}
