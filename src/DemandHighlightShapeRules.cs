using System.Collections.Generic;

namespace NextOpeningVisitors
{
    internal enum HighlightEdgeSide
    {
        Top = 0,
        Bottom = 1,
        Left = 2,
        Right = 3
    }

    internal readonly struct HighlightEdge
    {
        internal readonly int X;
        internal readonly int Y;
        internal readonly HighlightEdgeSide Side;

        internal HighlightEdge(int x, int y, HighlightEdgeSide side)
        {
            X = x;
            Y = y;
            Side = side;
        }

        internal bool SameAs(HighlightEdge other)
        {
            return X == other.X && Y == other.Y && Side == other.Side;
        }
    }

    /// <summary>
    /// Pure occupancy and outline rules for item highlights. Occupied cells
    /// follow official GridShape.Get != 0; shared edges between two occupied
    /// cells are omitted so the outline follows the real footprint.
    /// </summary>
    internal static class DemandHighlightShapeRules
    {
        internal static bool IsOccupied(byte value) => value != 0;

        internal static byte[] SolidRect(int width, int height, byte value = 1)
        {
            if (width <= 0 || height <= 0) return System.Array.Empty<byte>();
            byte[] data = new byte[width * height];
            for (int i = 0; i < data.Length; i++) data[i] = value;
            return data;
        }

        internal static int OccupiedCount(int width, int height, byte[]? data)
        {
            if (!IsValidGrid(width, height, data)) return 0;
            int count = 0;
            for (int i = 0; i < width * height; i++)
            {
                if (IsOccupied(data![i])) count++;
            }
            return count;
        }

        internal static List<HighlightEdge> ExternalEdges(int width, int height, byte[]? data)
        {
            var edges = new List<HighlightEdge>();
            if (!IsValidGrid(width, height, data)) return edges;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (!OccupiedAt(width, height, data!, x, y)) continue;
                    if (!OccupiedAt(width, height, data!, x, y - 1))
                        edges.Add(new HighlightEdge(x, y, HighlightEdgeSide.Top));
                    if (!OccupiedAt(width, height, data!, x, y + 1))
                        edges.Add(new HighlightEdge(x, y, HighlightEdgeSide.Bottom));
                    if (!OccupiedAt(width, height, data!, x - 1, y))
                        edges.Add(new HighlightEdge(x, y, HighlightEdgeSide.Left));
                    if (!OccupiedAt(width, height, data!, x + 1, y))
                        edges.Add(new HighlightEdge(x, y, HighlightEdgeSide.Right));
                }
            }
            return edges;
        }

        internal static List<HighlightEdge> BoundingRectEdges(int width, int height)
        {
            return ExternalEdges(width, height, SolidRect(width, height));
        }

        internal static bool SameEdgeSet(IReadOnlyList<HighlightEdge> first, IReadOnlyList<HighlightEdge> second)
        {
            if (first.Count != second.Count) return false;
            for (int i = 0; i < first.Count; i++)
            {
                bool found = false;
                for (int j = 0; j < second.Count; j++)
                {
                    if (first[i].SameAs(second[j]))
                    {
                        found = true;
                        break;
                    }
                }
                if (!found) return false;
            }
            return true;
        }

        internal static bool ContainsEdge(IReadOnlyList<HighlightEdge> edges, int x, int y, HighlightEdgeSide side)
        {
            for (int i = 0; i < edges.Count; i++)
            {
                if (edges[i].X == x && edges[i].Y == y && edges[i].Side == side)
                    return true;
            }
            return false;
        }

        private static bool IsValidGrid(int width, int height, byte[]? data)
        {
            return width > 0 && height > 0 && data != null && data.Length >= width * height;
        }

        private static bool OccupiedAt(int width, int height, byte[] data, int x, int y)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return false;
            return IsOccupied(data[y * width + x]);
        }
    }
}
