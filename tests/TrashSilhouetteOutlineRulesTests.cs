using System;

namespace NextOpeningVisitors.Tests
{
    internal static class TrashSilhouetteOutlineRulesTests
    {
        private static byte[] AlphaFromRows(string[] rows, char opaque)
        {
            int height = rows.Length;
            int width = rows[0].Length;
            var alpha = new byte[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                    alpha[y * width + x] = rows[y][x] == opaque ? (byte)255 : (byte)3; // 3 = atlas padding alpha
            }
            return alpha;
        }

        private static int A(byte[] rgba, int width, int x, int y)
        {
            return rgba[(y * width + x) * 4 + 3];
        }

        internal static void Run(Action<bool, string> assert)
        {
            // Solid 3x3 block in the middle of 9x9 (padding alpha 3 around it).
            string[] block =
            {
                ".........",
                ".........",
                ".........",
                "...###...",
                "...###...",
                "...###...",
                ".........",
                ".........",
                ".........",
            };
            int w = 9;
            int h = 9;
            byte[] alpha = AlphaFromRows(block, '#');
            var output = new byte[w * h * 4];
            var stats = TrashSilhouetteOutlineRules.BuildOutlineMask(w, h, alpha, output);

            assert(stats.OpaquePixels == 9, "opaque pixels counted");
            assert(A(output, w, 4, 4) == 0, "inside silhouette stays clear");
            assert(A(output, w, 3, 3) == 0, "silhouette corner stays clear");
            assert(A(output, w, 4, 2) == 255, "outline directly above silhouette");
            assert(A(output, w, 2, 4) == 255, "outline directly left of silhouette");
            assert(A(output, w, 6, 4) == 255, "outline directly right of silhouette");
            assert(A(output, w, 4, 6) == 255, "outline directly below silhouette");
            assert(A(output, w, 2, 2) == 255, "outline on diagonal corner (8-connected)");
            assert(stats.LinePixels == 16, "3x3 block outline is the 5x5 ring = 16 pixels");

            int glow1 = A(output, w, 4, 1);
            int glow2 = A(output, w, 4, 0);
            assert(glow1 > 0 && glow1 < 255, "glow one pixel outside the line is partial");
            assert(glow2 > 0 && glow2 < glow1, "glow fades further out");
            assert(output[(1 * w + 4) * 4] == 255 && output[(1 * w + 4) * 4 + 1] == 255 &&
                output[(1 * w + 4) * 4 + 2] == 255, "mask rgb is white so Image tint sets the hue");

            // Diagonal silhouette edge (like the slanted lid / angled right side): the outline
            // must follow the staircase with no gaps.
            string[] diagonal =
            {
                "..........",
                "......####",
                ".....#####",
                "....######",
                "...#######",
                "..########",
                "..########",
                "..........",
                "..........",
                "..........",
            };
            int dw = 10;
            byte[] dAlpha = AlphaFromRows(diagonal, '#');
            var dOut = new byte[dw * dw * 4];
            TrashSilhouetteOutlineRules.BuildOutlineMask(dw, dw, dAlpha, dOut);
            assert(A(dOut, dw, 5, 1) == 255, "diagonal: outline above step");
            assert(A(dOut, dw, 4, 2) == 255, "diagonal: outline left of step");
            assert(A(dOut, dw, 4, 1) == 255, "diagonal: outline at outer corner of step");
            assert(A(dOut, dw, 5, 2) == 0, "diagonal: step pixel itself is silhouette");

            // Fully transparent input: nothing drawn.
            var empty = new byte[4 * 4];
            var emptyOut = new byte[4 * 4 * 4];
            var emptyStats = TrashSilhouetteOutlineRules.BuildOutlineMask(4, 4, empty, emptyOut);
            bool any = false;
            for (int i = 3; i < emptyOut.Length; i += 4) any |= emptyOut[i] != 0;
            assert(!any && emptyStats.LinePixels == 0, "transparent sprite produces no outline");

            // Low alpha padding (3) is not silhouette; threshold 16.
            var low = new byte[5 * 5];
            for (int i = 0; i < low.Length; i++) low[i] = 3;
            low[2 * 5 + 2] = 255;
            var lowOut = new byte[5 * 5 * 4];
            var lowStats = TrashSilhouetteOutlineRules.BuildOutlineMask(5, 5, low, lowOut);
            assert(lowStats.OpaquePixels == 1, "alpha 3 padding is transparent");
            assert(A(lowOut, 5, 1, 2) == 255 && A(lowOut, 5, 3, 2) == 255, "single pixel gets outline around it");

            // Rainbow hue: one full cycle per RainbowCycleSeconds, continuous and wrapping.
            float period = TrashSilhouetteOutlineRules.RainbowCycleSeconds;
            assert(period >= 6f && period <= 10f, "rainbow cycle within 6-10 seconds");
            assert(Math.Abs(TrashSilhouetteOutlineRules.RainbowHue(0d)) < 1e-5f, "hue starts at 0");
            assert(Math.Abs(TrashSilhouetteOutlineRules.RainbowHue(period / 2d) - 0.5f) < 1e-5f, "half cycle = half hue");
            assert(Math.Abs(TrashSilhouetteOutlineRules.RainbowHue(period)) < 1e-5f, "full cycle wraps to 0");
            assert(Math.Abs(TrashSilhouetteOutlineRules.RainbowHue(period * 3.25d) - 0.25f) < 1e-4f, "later cycles wrap");
            float previous = -1f;
            bool monotonic = true;
            for (int i = 0; i < 80; i++)
            {
                float hue = TrashSilhouetteOutlineRules.RainbowHue(period * i / 80d);
                if (hue < previous) monotonic = false;
                previous = hue;
            }
            assert(monotonic, "hue increases steadily within a cycle (no flashing)");
        }
    }
}
