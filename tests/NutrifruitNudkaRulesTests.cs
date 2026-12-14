using System;
using NextOpeningVisitors;

namespace NextOpeningVisitors.Tests
{
    internal static class NutrifruitNudkaRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            assert(!NutrifruitNudkaRules.ShouldTagNutrifruit(false), "tag off");
            assert(NutrifruitNudkaRules.ShouldTagNutrifruit(true), "tag on");
            assert(!NutrifruitNudkaRules.ShouldMarkNudkaBrew(false, true), "mark requires feature");
            assert(!NutrifruitNudkaRules.ShouldMarkNudkaBrew(true, false), "mark requires nutrifruit");
            assert(NutrifruitNudkaRules.ShouldMarkNudkaBrew(true, true), "mark on");
            assert(NutrifruitNudkaRules.ShouldFinishAsNudka(true), "finish tagged");
            assert(!NutrifruitNudkaRules.ShouldFinishAsNudka(false), "finish untagged");
            assert(NutrifruitNudkaRules.ResolveDaysRemaining(4, 2) == 2, "yeast2 days");
            assert(NutrifruitNudkaRules.ResolveDaysRemaining(4, 4) == 1, "superyeast days");
            assert(NutrifruitNudkaRules.ResolveDaysRemaining(4, 0) == 4, "default power1");
            assert(NutrifruitNudkaRules.IsNutrifruitIdentifier("nutrifruit"), "id match");
            assert(!NutrifruitNudkaRules.IsNutrifruitIdentifier("wine_berry"), "id reject berry");
            assert((int)ModFeature.NutrifruitNudkaBrewing == 29 &&
                Array.IndexOf(FeatureCatalog.All, ModFeature.NutrifruitNudkaBrewing) >= 0,
                "feature id 29 registered");
            assert(NutrifruitNudkaRules.NudkaId == "nudka" && NutrifruitNudkaRules.WineBottleId == "wine_bottle",
                "vanilla ids");
            assert(NutrifruitNudkaRules.EmptyBottleId == "wine_bottle", "empty bottle is vanilla wine_bottle");
            // t311u: brew completion removes the bottle; the bottle comes back when the brewed nudka is used.
            assert(NutrifruitNudkaRules.ShouldRemoveBottleAfterNudkaFinish(true, true), "remove bottle on nudka finish");
            assert(!NutrifruitNudkaRules.ShouldRemoveBottleAfterNudkaFinish(true, false), "keep bottle if nudka not placed");
            assert(!NutrifruitNudkaRules.ShouldRemoveBottleAfterNudkaFinish(false, true), "no bottle change for vanilla finish");
            assert(NutrifruitNudkaRules.BrewedNudkaTag == "NEXTOPENING_BREWED_NUDKA_TAG", "brewed nudka source tag");
            assert(NutrifruitNudkaRules.ShouldReturnBottleAfterNudkaUse(true, true, true, true, false), "return bottle after brewed nudka used");
            assert(NutrifruitNudkaRules.ShouldReturnBottleAfterNudkaUse(true, true, false, true, false), "vanilla nudka returns one bottle while feature on");
            assert(!NutrifruitNudkaRules.ShouldReturnBottleAfterNudkaUse(true, false, false, true, false), "vanilla nudka returns no bottle while feature off");
            assert(NutrifruitNudkaRules.ShouldReturnBottleAfterNudkaUse(true, false, true, true, false), "brewed nudka still returns if feature later off");
            assert(!NutrifruitNudkaRules.ShouldReturnBottleAfterNudkaUse(true, true, true, false, false), "no bottle if nudka not consumed");
            assert(!NutrifruitNudkaRules.ShouldReturnBottleAfterNudkaUse(false, true, true, true, false), "only nudka returns bottle");
            assert(!NutrifruitNudkaRules.ShouldReturnBottleAfterNudkaUse(true, true, true, true, true), "already returned: second trigger returns nothing");
        }
    }
}
