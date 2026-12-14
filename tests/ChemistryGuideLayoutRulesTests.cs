using System;

namespace NextOpeningVisitors.Tests
{
    internal static class ChemistryGuideLayoutRulesTests
    {
        internal static void Run(Action<bool, string> assert)
        {
            // Page 4 Chinese estimate: prep text bottom 21.2, reaction divider top 29.2,
            // lowest moved element (packaging icon) -246.5, page bottom -290.
            GuideLayoutPlan zh = ChemistryGuideLayoutRules.Plan(21.2f, 29.2f, -246.5f, -290f);
            assert(Math.Abs(zh.Needed - 12.0f) < 0.01f, "page4 zh needed shift is overlap 8 + gap 4 = 12");
            assert(Math.Abs(zh.Shift - 12.0f) < 0.01f, "page4 zh shift applied = 12");
            assert(!zh.Limited, "page4 zh shift not limited");
            assert(29.2f - zh.Shift <= 21.2f - ChemistryGuideLayoutRules.Gap + 0.01f, "page4 zh divider top ends at or below text bottom - gap");

            // No overlap: text bottom well above the cover.
            GuideLayoutPlan none = ChemistryGuideLayoutRules.Plan(38.9f, 29.3f, -250f, -290f);
            assert(none.Shift == 0f && none.Needed == 0f && !none.Limited, "no shift when text clears the cover with gap");

            // Exactly touching the gap: no shift.
            GuideLayoutPlan exact = ChemistryGuideLayoutRules.Plan(33.2f, 29.2f, -250f, -290f);
            assert(exact.Shift == 0f, "no shift when gap is exactly kept");

            // Limited by page bottom: needed larger than available.
            GuideLayoutPlan limited = ChemistryGuideLayoutRules.Plan(-3.3f, 29.2f, -280f, -290f);
            assert(Math.Abs(limited.Needed - 36.5f) < 0.01f, "limited case needed 36.5");
            assert(Math.Abs(limited.Available - 6.0f) < 0.01f, "limited case available 6");
            assert(Math.Abs(limited.Shift - 6.0f) < 0.01f && limited.Limited, "shift limited to available space");

            // Lowest element already below the page bottom margin: nothing available.
            GuideLayoutPlan none2 = ChemistryGuideLayoutRules.Plan(0f, 20f, -295f, -290f);
            assert(none2.Shift == 0f && none2.Limited, "no room below: shift 0 and limited");
        }
    }
}
