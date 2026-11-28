using System;
using NextOpeningVisitors;

internal static class DemandHighlightShapeTests
{
    internal static void Run(Action<bool, string> assert)
    {
        byte[] solid = DemandHighlightShapeRules.SolidRect(3, 2);
        assert(DemandHighlightShapeRules.OccupiedCount(3, 2, solid) == 6,
            "A solid 3x2 footprint occupies all six cells");
        var solidEdges = DemandHighlightShapeRules.ExternalEdges(3, 2, solid);
        assert(DemandHighlightShapeRules.SameEdgeSet(solidEdges, DemandHighlightShapeRules.BoundingRectEdges(3, 2)),
            "A solid rectangle outline matches the bounding-rect outline");
        assert(solidEdges.Count == 10, "A solid 3x2 has ten outer cell edges and no internal edges");
        assert(!DemandHighlightShapeRules.ContainsEdge(solidEdges, 0, 0, HighlightEdgeSide.Right),
            "Shared edges inside a solid rectangle are omitted");
        assert(DemandHighlightShapeRules.ContainsEdge(solidEdges, 0, 0, HighlightEdgeSide.Left),
            "The outer left edge of a solid rectangle is drawn");

        // Crowbar-like thin tool in a 5x3 bounding box: only the middle row is occupied.
        byte[] thin = new byte[5 * 3];
        for (int x = 0; x < 5; x++) thin[1 * 5 + x] = 1;
        assert(DemandHighlightShapeRules.OccupiedCount(5, 3, thin) == 5,
            "A thin 1x5 bar in a 5x3 box occupies five cells, not fifteen");
        var thinEdges = DemandHighlightShapeRules.ExternalEdges(5, 3, thin);
        assert(!DemandHighlightShapeRules.SameEdgeSet(thinEdges, DemandHighlightShapeRules.BoundingRectEdges(5, 3)),
            "A thin tool outline is not the loose 5x3 bounding rectangle");
        assert(!DemandHighlightShapeRules.ContainsEdge(thinEdges, 0, 0, HighlightEdgeSide.Top),
            "Empty cells above a thin bar are not outlined as part of the item");
        assert(DemandHighlightShapeRules.ContainsEdge(thinEdges, 0, 1, HighlightEdgeSide.Top),
            "The occupied bar itself is outlined");
        assert(thinEdges.Count == 12, "A 1x5 bar has ten long-side edges plus two ends");

        // L shape in a 3x2 box, missing the top-right cell.
        byte[] ell = DemandHighlightShapeRules.SolidRect(3, 2);
        ell[0 * 3 + 2] = 0;
        assert(DemandHighlightShapeRules.OccupiedCount(3, 2, ell) == 5,
            "An L in a 3x2 box occupies five cells");
        var ellEdges = DemandHighlightShapeRules.ExternalEdges(3, 2, ell);
        assert(!DemandHighlightShapeRules.SameEdgeSet(ellEdges, DemandHighlightShapeRules.BoundingRectEdges(3, 2)),
            "An L-shape outline is not the bounding rectangle");
        assert(DemandHighlightShapeRules.ContainsEdge(ellEdges, 1, 0, HighlightEdgeSide.Right),
            "The inner corner of the L is outlined");
        assert(DemandHighlightShapeRules.ContainsEdge(ellEdges, 2, 1, HighlightEdgeSide.Top),
            "The step of the L is outlined");
        assert(!DemandHighlightShapeRules.ContainsEdge(ellEdges, 2, 0, HighlightEdgeSide.Top),
            "The missing corner of the L is not treated as occupied");

        // Hollow 3x3: centre empty.
        byte[] hollow = DemandHighlightShapeRules.SolidRect(3, 3);
        hollow[1 * 3 + 1] = 0;
        var hollowEdges = DemandHighlightShapeRules.ExternalEdges(3, 3, hollow);
        assert(!DemandHighlightShapeRules.SameEdgeSet(hollowEdges, DemandHighlightShapeRules.BoundingRectEdges(3, 3)),
            "A hollow shape keeps the inner hole outline");
        assert(DemandHighlightShapeRules.ContainsEdge(hollowEdges, 1, 0, HighlightEdgeSide.Bottom),
            "The hole's top inner edge is drawn");
        assert(DemandHighlightShapeRules.ContainsEdge(hollowEdges, 1, 2, HighlightEdgeSide.Top),
            "The hole's bottom inner edge is drawn");

        assert(DemandHighlightShapeRules.ExternalEdges(2, 2, Array.Empty<byte>()).Count == 0,
            "An invalid grid has no edges");
        assert(DemandHighlightShapeRules.OccupiedCount(3, 3, new byte[9]) == 0,
            "A fully empty grid has no occupied cells");
        assert(DemandHighlightShapeRules.ExternalEdges(3, 3, new byte[9]).Count == 0,
            "A fully empty grid has no outline");
    }
}
