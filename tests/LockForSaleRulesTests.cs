using System.Collections.Generic;
using NextOpeningVisitors;

internal static class LockForSaleRulesTests
{
    internal static void Run(System.Action<bool, string> assert)
    {
        assert(LockForSaleRules.TypeKey(null) == "", "A missing identifier is not a type key");
        assert(LockForSaleRules.TypeKey("  ") == "", "A blank identifier is not a type key");
        assert(LockForSaleRules.TypeKey("  large_bottled_water  ") == "large_bottled_water",
            "Type keys trim official identifiers");

        assert(!LockForSaleRules.MayShowMenuRow(false, "glove"),
            "The menu row stays hidden when one-click stocking is off");
        assert(!LockForSaleRules.MayShowMenuRow(true, ""),
            "The menu row stays hidden when the item has no type id");
        assert(LockForSaleRules.MayShowMenuRow(true, "glove"),
            "The menu row is offered when stocking is on and the item has a type id");

        string[] empty = System.Array.Empty<string>();
        assert(!LockForSaleRules.IsLocked("glove", empty), "A new type starts unlocked");
        HashSet<string> afterLock = LockForSaleRules.Toggle("glove", empty);
        assert(LockForSaleRules.IsLocked("glove", afterLock), "Locking a type records its official identifier");
        assert(!LockForSaleRules.IsLocked("hat", afterLock), "A different type stays unlocked");
        HashSet<string> afterUnlock = LockForSaleRules.Toggle("glove", afterLock);
        assert(!LockForSaleRules.IsLocked("glove", afterUnlock), "Toggling again unlocks the type");
        assert(LockForSaleRules.Toggle("", afterLock).SetEquals(afterLock),
            "A blank identifier does not change the lock list");

        assert(!LockForSaleRules.ShouldExcludeFromStocking(false, "glove", afterLock),
            "A saved lock does not exclude anything while stocking is off");
        assert(LockForSaleRules.ShouldExcludeFromStocking(true, "glove", afterLock),
            "One-click stocking skips a locked type when the toggle is on");
        assert(!LockForSaleRules.ShouldExcludeFromStocking(true, "hat", afterLock),
            "Unlocked types still stock");
        assert(LockForSaleRules.ShouldExcludeFromStocking(true, "large_bottled_water", new[] { "large_bottled_water" }),
            "Empty and filled bottles that share large_bottled_water lock together");

        assert(LockForSaleRules.Serialize(empty) == "", "An empty list serializes to an empty string");
        HashSet<string> parsed;
        assert(LockForSaleRules.TryParse(null, out parsed) && parsed.Count == 0,
            "A missing payload is an empty list");
        assert(LockForSaleRules.TryParse("", out parsed) && parsed.Count == 0,
            "An empty payload is an empty list");
        string serialized = LockForSaleRules.Serialize(new[] { "b_type", "a_type", "b_type", " " });
        assert(serialized == "a_type\nb_type", "Serialization drops blanks, deduplicates, and sorts");
        assert(LockForSaleRules.TryParse("b_type\r\na_type\n\nb_type", out parsed) &&
            parsed.SetEquals(new[] { "a_type", "b_type" }),
            "Parsing accepts Windows or Unix newlines and ignores duplicates");

        foreach (string locale in TradeTabletLocalization.Locales)
        {
            assert(!string.IsNullOrEmpty(TradeTabletLocalization.LockStocking(locale)),
                "Lock stocking label is present for " + locale);
            assert(!string.IsNullOrEmpty(TradeTabletLocalization.UnlockStocking(locale)),
                "Unlock stocking label is present for " + locale);
        }
        assert(TradeTabletLocalization.LockStocking("zh") == "锁定出售",
            "Chinese lock label matches the requested menu wording");
        assert(TradeTabletLocalization.UnlockStocking("zh") == "解锁出售",
            "Chinese unlock label matches the requested menu wording");
        assert(TradeTabletLocalization.LockStocking("unknown-locale") == TradeTabletLocalization.LockStocking("en"),
            "Unknown locales fall back to English for the lock label");
        assert(TradeTabletLocalization.UnlockStocking("unknown-locale") == TradeTabletLocalization.UnlockStocking("en"),
            "Unknown locales fall back to English for the unlock label");
        assert(FeatureCatalog.All.Length == 24,
            "Lock-for-sale does not add a FeatureCatalog toggle beyond the twenty-three feature toggles");

        assert(LockForSaleHookRules.MustKeepOfficialGrid,
            "The hook must not replace or destroy the official context grid");
        assert(!LockForSaleHookRules.MayReplaceOfficialGrid,
            "Replacing the official 1x7 grid is forbidden after the 16:40 hang");
        assert(LockForSaleHookRules.UsesStandaloneWindow,
            "The lock row uses its own native window instead of extending the official grid");
        assert(LockForSaleHookRules.OfficialContextRows == 7, "Vanilla context menu has 7 rows");
        bool busy = false;
        assert(LockForSaleHookRules.TryEnter(ref busy) && busy,
            "The first hook entry is allowed");
        assert(!LockForSaleHookRules.TryEnter(ref busy),
            "A re-entrant hook call must be rejected");
        LockForSaleHookRules.Exit(ref busy);
        assert(!busy && LockForSaleHookRules.TryEnter(ref busy),
            "After exit, the hook can run again");
        LockForSaleHookRules.Exit(ref busy);

        assert(LockForSaleHookRules.OfficialPinObjectName == "nodeButtonPin",
            "Official 固定 is identified by nodeButtonPin");
        assert(LockForSaleHookRules.IsOfficialPinName("nodeButtonPin"),
            "nodeButtonPin is the official pin button");
        assert(LockForSaleHookRules.IsOfficialContextButtonName("nodeButtonOpen"),
            "打开 is an official context button");
        assert(!LockForSaleHookRules.IsOfficialContextButtonName("nodeButtonLockStocking"),
            "The lock row is not an official context button");
        assert(LockForSaleHookRules.IsLockButtonName("nodeButtonLockStocking"),
            "The lock row is identified only by nodeButtonLockStocking");
        assert(!LockForSaleHookRules.MayHideOrRelabel("nodeButtonPin"),
            "Official 固定 must never be hidden or relabeled");
        assert(LockForSaleHookRules.MayHideOrRelabel("nodeButtonLockStocking"),
            "Only the lock button may be hidden or relabeled");

        assert(LockForSaleHookRules.LockWindowTranslation(10f, 20f, 140f) == (10f, -120f),
            "The standalone row is placed immediately below the measured official menu");
        assert(LockForSaleHookRules.LockWindowTranslation(-4f, 8f, 0f) == (-4f, 8f),
            "A zero-height official menu preserves the original translation");
        assert(LockForSaleHookRules.LockWindowTranslation(3f, 7f, -20f) == (3f, 7f),
            "A negative measured height is clamped instead of moving the row upward");
    }
}
