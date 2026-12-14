using System;

namespace NextOpeningVisitors
{
    /// <summary>Result of planning how far to move the sections below a supplemented guide paragraph.</summary>
    internal struct GuideLayoutPlan
    {
        /// <summary>How far (page units) the elements below are moved down. 0 = no change.</summary>
        internal float Shift;
        /// <summary>Downward move needed so the text clears the covering element plus the gap.</summary>
        internal float Needed;
        /// <summary>Downward move available before the lowest element reaches the page bottom margin.</summary>
        internal float Available;
        /// <summary>True when the needed move was limited by the available space.</summary>
        internal bool Limited;
    }

    /// <summary>
    /// Pure layout math for the 《化学入门指南》 overlap fix (user report t269u).
    /// The guide text boxes use TMP overflow = Overflow and no mask, so supplemented text that no longer
    /// fits its box is painted outside it and can be covered by a later-drawn sibling (for example the
    /// orange 「反应」 divider on page 4, which is drawn after the 「准备」 text).
    /// All vertical values are in the page's local coordinates (y grows upward).
    /// </summary>
    internal static class ChemistryGuideLayoutRules
    {
        /// <summary>Gap kept between the bottom of the supplemented text and the top of the covering element.</summary>
        internal const float Gap = 4f;

        /// <summary>Margin kept between the lowest moved element and the bottom edge of the page.</summary>
        internal const float BottomMargin = 4f;

        /// <summary>
        /// Computes the downward shift for the elements below a paragraph.
        /// </summary>
        /// <param name="textBottom">Bottom of the rendered paragraph text.</param>
        /// <param name="coverTop">Top of the element drawn on top of that text (divider bar or note).</param>
        /// <param name="lowestBottom">Bottom of the lowest element that will be moved (text or image).</param>
        /// <param name="pageBottom">Bottom edge of the page.</param>
        internal static GuideLayoutPlan Plan(float textBottom, float coverTop, float lowestBottom, float pageBottom)
        {
            GuideLayoutPlan plan = default;
            float needed = coverTop + Gap - textBottom;
            if (needed <= 0f)
            {
                return plan;
            }
            float available = lowestBottom - (pageBottom + BottomMargin);
            if (available < 0f) available = 0f;
            plan.Needed = needed;
            plan.Available = available;
            if (needed <= available)
            {
                plan.Shift = needed;
            }
            else
            {
                plan.Shift = available;
                plan.Limited = true;
            }
            // Round to 0.1 unit to keep positions stable across repeated applications.
            plan.Shift = (float)Math.Round(plan.Shift, 1);
            return plan;
        }
    }
}
