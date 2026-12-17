using System;

namespace NextOpeningVisitors.Tests
{
    internal static class SeedGeneEditorRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            assert(!SeedGeneEditorRules.ShouldShowEditor(false, true, true, true), "feature off hides editor");
            assert(!SeedGeneEditorRules.ShouldShowEditor(true, false, true, true), "scanner off hides editor");
            assert(!SeedGeneEditorRules.ShouldShowEditor(true, true, false, true), "non-seed hides editor");
            assert(!SeedGeneEditorRules.ShouldShowEditor(true, true, true, false), "no plant hides editor");
            assert(SeedGeneEditorRules.ShouldShowEditor(true, true, true, true), "all gates open shows editor");

            assert(SeedGeneEditorRules.RankAfterPlus(0, 1, false) == 1, "plus from zero becomes 1");
            assert(SeedGeneEditorRules.RankAfterPlus(1, 1, false) == 1, "plus at maxRank 1 no-ops");
            assert(SeedGeneEditorRules.RankAfterPlus(3, 5, false) == 4, "plus mid rank");
            assert(SeedGeneEditorRules.RankAfterPlus(5, 5, false) == 5, "plus at maxRank 5 no-ops");
            assert(SeedGeneEditorRules.RankAfterPlus(10, int.MaxValue, true) == 11, "plus unlimited");

            assert(SeedGeneEditorRules.RankAfterMinus(3) == 2, "minus mid rank");
            assert(SeedGeneEditorRules.RankAfterMinus(1) == 0, "minus from 1 removes");
            assert(SeedGeneEditorRules.IsRemoveRank(0), "rank 0 means remove");
            assert(!SeedGeneEditorRules.IsRemoveRank(1), "rank 1 keeps gene");

            assert(SeedGeneEditorRules.RankAfterAdd(0, 5, false) == 1, "add new gene at rank 1");
            assert(SeedGeneEditorRules.RankAfterAdd(2, 5, false) == 3, "add existing raises rank");
            assert(SeedGeneEditorRules.RankAfterAdd(5, 5, false) == 5, "add at max no-ops");
            assert(SeedGeneEditorRules.DefaultNewRank == 1, "default new rank is 1");

            assert((int)ModFeature.SeedGeneEditor == 33, "feature id 33");
            assert(Array.IndexOf(FeatureCatalog.All, ModFeature.SeedGeneEditor) >= 0, "feature in catalog");
            assert(!GlobalFeatureSettings.DefaultEnabled(ModFeature.SeedGeneEditor), "defaults off");
            assert(GlobalFeatureSettings.Key(ModFeature.SeedGeneEditor) == "feature.SeedGeneEditor", "config key");

            var store = new MemoryFeatureStore();
            assert(!GlobalFeatureSettings.Read(store, ModFeature.SeedGeneEditor), "missing key reads default off");
            GlobalFeatureSettings.Write(store, ModFeature.SeedGeneEditor, true);
            assert(GlobalFeatureSettings.Read(store, ModFeature.SeedGeneEditor), "written on reads on");
            assert(GlobalFeatureSettings.ToState(store).IsEnabled(ModFeature.SeedGeneEditor), "ToState preserves on");

            // Conflict checks: raise/add only; remove and no-op skip.
            assert(SeedGeneEditorRules.ShouldCheckConflictOnRankChange(0, 1), "add/new checks conflict");
            assert(SeedGeneEditorRules.ShouldCheckConflictOnRankChange(2, 3), "plus checks conflict");
            assert(!SeedGeneEditorRules.ShouldCheckConflictOnRankChange(3, 3), "no-op skips conflict");
            assert(!SeedGeneEditorRules.ShouldCheckConflictOnRankChange(2, 1), "minus skips conflict");
            assert(!SeedGeneEditorRules.ShouldCheckConflictOnRankChange(1, 0), "remove skips conflict");

            // Exclusive groups from PlantTraitList (potent/weak, bountiful/sparse, …).
            var empty = Array.Empty<SeedGeneEditorRules.GenePresence>();
            assert(
                SeedGeneEditorRules.FindApplyConflict("potent", "potency", null, empty, out string block0) ==
                SeedGeneEditorRules.GeneConflictKind.None && block0.Length == 0,
                "no existing genes → no conflict");

            var withWeak = new[]
            {
                new SeedGeneEditorRules.GenePresence("weak", "potency", null),
            };
            assert(
                SeedGeneEditorRules.FindApplyConflict("potent", "potency", null, withWeak, out string blockWeak) ==
                SeedGeneEditorRules.GeneConflictKind.Exclusive && blockWeak == "weak",
                "potent blocked by weak (potency group)");

            var withPotent = new[]
            {
                new SeedGeneEditorRules.GenePresence("potent", "potency", null),
            };
            assert(
                SeedGeneEditorRules.FindApplyConflict("weak", "potency", null, withPotent, out string blockPotent) ==
                SeedGeneEditorRules.GeneConflictKind.Exclusive && blockPotent == "potent",
                "weak blocked by potent");

            var withBountiful = new[]
            {
                new SeedGeneEditorRules.GenePresence("bountiful", "yield", null),
            };
            assert(
                SeedGeneEditorRules.FindApplyConflict("sparse", "yield", null, withBountiful, out string blockYield) ==
                SeedGeneEditorRules.GeneConflictKind.Exclusive && blockYield == "bountiful",
                "sparse blocked by bountiful (yield group)");

            var growthPair = new[]
            {
                new SeedGeneEditorRules.GenePresence("fast_grower", "growth", null),
            };
            assert(
                SeedGeneEditorRules.FindApplyConflict("slow_grower", "growth", null, growthPair, out string blockGrowth) ==
                SeedGeneEditorRules.GeneConflictKind.Exclusive && blockGrowth == "fast_grower",
                "slow_grower blocked by fast_grower");

            // Same id is ignored (raising an already-present gene alone is fine).
            assert(
                SeedGeneEditorRules.FindApplyConflict("potent", "potency", null, withPotent, out string blockSelf) ==
                SeedGeneEditorRules.GeneConflictKind.None && blockSelf.Length == 0,
                "same-id exclusive sibling ignored");

            // Traits with no exclusive group do not exclusive-conflict.
            var withEdible = new[]
            {
                new SeedGeneEditorRules.GenePresence("edible", "edible", null),
            };
            assert(
                SeedGeneEditorRules.FindApplyConflict("perennial", "", new[] { "infertile" }, withEdible, out _) ==
                SeedGeneEditorRules.GeneConflictKind.None,
                "empty exclusive group does not exclusive-block");

            // perennial IncompatibleWith infertile (PlantTraitList).
            var withInfertile = new[]
            {
                new SeedGeneEditorRules.GenePresence("infertile", "seeds", null),
            };
            assert(
                SeedGeneEditorRules.FindApplyConflict("perennial", "", new[] { "infertile" }, withInfertile, out string blockInf) ==
                SeedGeneEditorRules.GeneConflictKind.Incompatible && blockInf == "infertile",
                "perennial incompatible with infertile");

            // Reverse direction: carried gene lists candidate as incompatible.
            var withPerennial = new[]
            {
                new SeedGeneEditorRules.GenePresence("perennial", "", new[] { "infertile" }),
            };
            assert(
                SeedGeneEditorRules.FindApplyConflict("infertile", "seeds", null, withPerennial, out string blockPer) ==
                SeedGeneEditorRules.GeneConflictKind.Incompatible && blockPer == "perennial",
                "infertile blocked by perennial via reverse incompatible list");

            // Incompatible wins over exclusive when both would match (order mirrors CanApplyTrait).
            var both = new[]
            {
                new SeedGeneEditorRules.GenePresence("infertile", "seeds", null),
                new SeedGeneEditorRules.GenePresence("fertile", "seeds", null),
            };
            assert(
                SeedGeneEditorRules.FindApplyConflict("perennial", "", new[] { "infertile" }, both, out string blockOrder) ==
                SeedGeneEditorRules.GeneConflictKind.Incompatible && blockOrder == "infertile",
                "incompatible checked before exclusive");

            // Add-list visibility: hide present genes and exclusive/incompatible candidates.
            assert(
                !SeedGeneEditorRules.ShouldOfferInAddList("potent", "potency", null, withPotent),
                "hide gene already on seed");
            assert(
                !SeedGeneEditorRules.ShouldOfferInAddList("weak", "potency", null, withPotent),
                "hide exclusive opposite of carried gene");
            assert(
                SeedGeneEditorRules.ShouldOfferInAddList("bountiful", "yield", null, withPotent),
                "offer unrelated gene when no conflict");
            assert(
                !SeedGeneEditorRules.ShouldOfferInAddList("perennial", "", new[] { "infertile" }, withInfertile),
                "hide incompatible candidate");
            assert(
                !SeedGeneEditorRules.ShouldOfferInAddList("", "potency", null, empty),
                "empty id not offered");
        }
    }
}
