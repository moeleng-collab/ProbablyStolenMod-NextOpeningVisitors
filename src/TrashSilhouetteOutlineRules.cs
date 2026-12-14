using System;

namespace NextOpeningVisitors
{
    /// <summary>
    /// Pure pixel logic for the trash exchange highlight: builds a silhouette outline
    /// (crisp line just outside the opaque sprite pixels) plus a soft outer glow from the
    /// sprite's alpha channel, and the slow rainbow hue cycle. No Unity types, so it is testable.
    /// Pixel arrays are row-major; the row order only has to be the same for input and output.
    /// </summary>
    internal static class TrashSilhouetteOutlineRules
    {
        /// <summary>Seconds for one full rainbow cycle (slow, continuous, no flashing).</summary>
        public const float RainbowCycleSeconds = 8f;

        /// <summary>Alpha above this counts as part of the sprite silhouette (atlas padding can be alpha 3).</summary>
        public const byte OpaqueAlphaThreshold = 16;

        /// <summary>Transparent pixels within this distance of an opaque pixel form the crisp outline (includes diagonal neighbours, sqrt 2).</summary>
        public const float LineOuterRadius = 1.5f;

        /// <summary>Outer reach of the soft glow, in sprite pixels.</summary>
        public const float GlowOuterRadius = 5.5f;

        /// <summary>Glow opacity right next to the outline line.</summary>
        public const float GlowPeakAlpha = 0.75f;

        /// <summary>Glow falloff exponent (&gt;1 fades faster near the outside).</summary>
        public const float GlowFalloffPower = 1.2f;

        public readonly struct OutlineStats
        {
            public OutlineStats(int opaquePixels, int linePixels, int glowPixels)
            {
                OpaquePixels = opaquePixels;
                LinePixels = linePixels;
                GlowPixels = glowPixels;
            }

            public int OpaquePixels { get; }
            public int LinePixels { get; }
            public int GlowPixels { get; }
        }

        /// <summary>
        /// Writes a white RGBA mask into <paramref name="outputRgba"/> (length width*height*4):
        /// RGB = 255 everywhere, A = 255 on the crisp outline just outside the silhouette,
        /// A = glow falloff further out, A = 0 inside the silhouette and beyond the glow.
        /// Tinting is done by the Image colour, so the same mask serves every rainbow hue.
        /// </summary>
        public static OutlineStats BuildOutlineMask(int width, int height, byte[] spriteAlpha, byte[] outputRgba)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "Mask size must be positive.");
            int count = width * height;
            if (spriteAlpha == null || spriteAlpha.Length < count)
                throw new ArgumentException("Sprite alpha buffer is too small.", nameof(spriteAlpha));
            if (outputRgba == null || outputRgba.Length < count * 4)
                throw new ArgumentException("Output buffer is too small.", nameof(outputRgba));

            var opaque = new bool[count];
            int opaqueCount = 0;
            for (int i = 0; i < count; i++)
            {
                opaque[i] = spriteAlpha[i] > OpaqueAlphaThreshold;
                if (opaque[i]) opaqueCount++;
            }

            int reach = (int)Math.Ceiling(GlowOuterRadius);
            float lineLimit = LineOuterRadius * LineOuterRadius;
            float glowLimit = GlowOuterRadius * GlowOuterRadius;
            int lineCount = 0;
            int glowCount = 0;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    int o = index * 4;
                    outputRgba[o] = 255;
                    outputRgba[o + 1] = 255;
                    outputRgba[o + 2] = 255;
                    outputRgba[o + 3] = 0;
                    if (opaque[index] || opaqueCount == 0) continue;

                    float best = float.PositiveInfinity;
                    int y0 = Math.Max(0, y - reach);
                    int y1 = Math.Min(height - 1, y + reach);
                    int x0 = Math.Max(0, x - reach);
                    int x1 = Math.Min(width - 1, x + reach);
                    for (int ny = y0; ny <= y1; ny++)
                    {
                        int dy = ny - y;
                        int rowBase = ny * width;
                        for (int nx = x0; nx <= x1; nx++)
                        {
                            if (!opaque[rowBase + nx]) continue;
                            int dx = nx - x;
                            float d = dx * dx + dy * dy;
                            if (d < best) best = d;
                        }
                    }

                    if (best <= lineLimit)
                    {
                        outputRgba[o + 3] = 255;
                        lineCount++;
                    }
                    else if (best <= glowLimit)
                    {
                        float distance = (float)Math.Sqrt(best);
                        float t = (distance - 1f) / (GlowOuterRadius - 1f);
                        if (t < 0f) t = 0f;
                        if (t > 1f) t = 1f;
                        float alpha = GlowPeakAlpha * (float)Math.Pow(1f - t, GlowFalloffPower);
                        int a = (int)Math.Round(alpha * 255f);
                        if (a <= 0) continue;
                        if (a > 254) a = 254;
                        outputRgba[o + 3] = (byte)a;
                        glowCount++;
                    }
                }
            }

            return new OutlineStats(opaqueCount, lineCount, glowCount);
        }

        /// <summary>Hue in [0,1) cycling once every <see cref="RainbowCycleSeconds"/>.</summary>
        public static float RainbowHue(double timeSeconds)
        {
            double period = RainbowCycleSeconds;
            double t = timeSeconds / period;
            t -= Math.Floor(t);
            if (t < 0d) t += 1d;
            if (t >= 1d) t = 0d;
            return (float)t;
        }
    }
}
