using System;
using System.Collections.Generic;

namespace NextOpeningVisitors.Tests
{
    internal static class UndergroundExchangeRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            assert(UndergroundExchangeRules.MaxAcceptsPerBarter == 256, "accept guard");

            assert(!UndergroundExchangeRules.ShouldBypassDailyBarterLimit(false), "limit on when feature off");
            assert(UndergroundExchangeRules.ShouldBypassDailyBarterLimit(true), "bypass when feature on");

            assert(!UndergroundExchangeRules.ShouldEvaluateTrashHighlight(true, false), "no highlight before unlock");
            assert(!UndergroundExchangeRules.ShouldEvaluateTrashHighlight(false, true), "no highlight when feature off");
            assert(UndergroundExchangeRules.ShouldEvaluateTrashHighlight(true, true), "highlight gate open");

            assert(!UndergroundExchangeRules.ShouldShowTradeListOnTrash(true, false), "no list before unlock");
            assert(!UndergroundExchangeRules.ShouldShowTradeListOnTrash(false, true), "no list when feature off");
            assert(UndergroundExchangeRules.ShouldShowTradeListOnTrash(true, true), "list gate open");

            assert(!UndergroundExchangeRules.ShouldClearHighlightOnTrashOpen(true, false), "keep highlight while closed");
            assert(UndergroundExchangeRules.ShouldClearHighlightOnTrashOpen(true, true), "clear when opened");
            assert(!UndergroundExchangeRules.ShouldClearHighlightOnTrashOpen(false, true), "nothing to clear");

            var items = new List<string> { "scrap", "dream_dust", "filter" };
            var matchers = new List<Func<string, bool>>
            {
                id => id == "water_filter",
                id => id == "dream_dust"
            };
            assert(
                UndergroundExchangeRules.TrashContainsTradable(items, matchers),
                "detects tradable dream_dust");
            assert(
                !UndergroundExchangeRules.TrashContainsTradable(new List<string> { "scrap" }, matchers),
                "non-list items are not tradable");
            assert(
                !UndergroundExchangeRules.TrashContainsTradable(new List<string>(), matchers),
                "empty trash");
            assert(
                !UndergroundExchangeRules.TrashContainsTradable(items, new List<Func<string, bool>>()),
                "no conditions");

            int once = UndergroundExchangeRules.CountAcceptsWhilePresent(
                bypassDailyLimit: false,
                canAcceptOnce: true,
                stillPresent: () => true);
            assert(once == 1, "vanilla single accept");

            int setsLeft = 3;
            int multi = UndergroundExchangeRules.CountAcceptsWhilePresent(
                bypassDailyLimit: true,
                canAcceptOnce: true,
                stillPresent: () => setsLeft-- > 0);
            assert(multi == 3, "bypassed limit accepts every present set");

            // Item 3: exchange deliveries placed by TransferBuffer.
            var before = new Dictionary<int, int> { { 10, 1 }, { 11, 2 } }; // kept junk
            var after = new Dictionary<int, int> { { 10, 1 }, { 11, 5 }, { 20, 1 }, { 21, 3 } };
            HashSet<int> delivered = UndergroundExchangeRules.DetectDeliveredUniqueIds(before, after);
            assert(!delivered.Contains(10), "unchanged kept junk is not a delivery");
            assert(delivered.Contains(11), "kept item that grew by stacking counts as delivery");
            assert(delivered.Contains(20) && delivered.Contains(21), "new items in trash are deliveries");
            assert(delivered.Count == 3, "delivered count");
            assert(
                UndergroundExchangeRules.DetectDeliveredUniqueIds(before, new Dictionary<int, int>(before)).Count == 0,
                "nothing delivered when trash unchanged (trash full / empty buffer)");
            assert(
                UndergroundExchangeRules.DetectDeliveredUniqueIds(null!, null!).Count == 0,
                "null snapshots");

            HashSet<int> merged = UndergroundExchangeRules.MergeDeliveredRecords(
                new[] { 11, 99 }, new[] { 10, 11, 20 }, new[] { 20 });
            assert(merged.Contains(11), "earlier delivered kept item stays tracked");
            assert(merged.Contains(20), "new delivery tracked");
            assert(!merged.Contains(99), "earlier delivery removed from trash is dropped");

            var tracked = new HashSet<int> { 20, 21 };
            assert(UndergroundExchangeRules.TrashStillHasDelivered(new[] { 10, 21 }, tracked), "delivered still in trash");
            assert(!UndergroundExchangeRules.TrashStillHasDelivered(new[] { 10, 11 }, tracked), "delivered moved/destroyed");
            assert(!UndergroundExchangeRules.TrashStillHasDelivered(new[] { 0 }, new HashSet<int>()), "no tracked deliveries");

            assert(UndergroundExchangeRules.ShouldHighlightTrashContents(false, true), "highlight for delivery only");
            assert(UndergroundExchangeRules.ShouldHighlightTrashContents(true, false), "highlight for leftover inputs");
            assert(!UndergroundExchangeRules.ShouldHighlightTrashContents(false, false), "no highlight for kept junk only");

            string serialized = UndergroundExchangeRules.SerializeUniqueIds(new[] { 21, 3, 21, 0 });
            assert(serialized == "3,21", "serialize sorted unique nonzero ids");
            HashSet<int> parsed = UndergroundExchangeRules.ParseUniqueIds(serialized);
            assert(parsed.SetEquals(new[] { 3, 21 }), "parse round trip");
            assert(UndergroundExchangeRules.ParseUniqueIds("").Count == 0, "parse empty");
            assert(UndergroundExchangeRules.ParseUniqueIds("7,junk,-4").SetEquals(new[] { 7 }), "parse ignores junk");

            // Item 3 (t244u): morning evaluation and acknowledgement.
            assert(UndergroundExchangeRules.ShouldEvaluateTrashHighlightOnLoad(true), "morning save load evaluates");
            assert(!UndergroundExchangeRules.ShouldEvaluateTrashHighlightOnLoad(false), "open/closed save load does not evaluate");
            assert(UndergroundExchangeRules.ShouldActivateTrashHighlight(true, false), "condition lights when not acknowledged");
            assert(!UndergroundExchangeRules.ShouldActivateTrashHighlight(true, true), "acknowledged this morning stays off at shutter");
            assert(!UndergroundExchangeRules.ShouldActivateTrashHighlight(false, false), "no condition, no light");
            assert(UndergroundExchangeRules.TrashJustOpened(false, true), "closed to open is an opening");
            assert(!UndergroundExchangeRules.TrashJustOpened(true, true), "already open is not a new opening");
            assert(!UndergroundExchangeRules.TrashJustOpened(false, false), "closed stays closed");
            assert(!UndergroundExchangeRules.TrashJustOpened(true, false), "closing is not an opening");

            int guardHits = UndergroundExchangeRules.CountAcceptsWhilePresent(
                bypassDailyLimit: true,
                canAcceptOnce: true,
                stillPresent: () => true);
            assert(guardHits == UndergroundExchangeRules.MaxAcceptsPerBarter, "guard caps infinite present");

            // Item 3 (t245u): silhouette outline + rainbow glow mask.
            TrashSilhouetteOutlineRulesTests.Run(assert);
        }
    }
}