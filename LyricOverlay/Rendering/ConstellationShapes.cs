using System;
using System.Text;
using SkiaSharp;

namespace LyricOverlay.Rendering;

/// <summary>
/// Classic 2D constellation shapes in normalized [0..1] y-down coordinates,
/// with deterministic seeded selection and arc-length polyline resampling.
/// </summary>
internal static class ConstellationShapes
{
    public static readonly string[] Names =
    [
        "BigDipper",
        "Cassiopeia",
        "Orion",
        "Leo",
        "Lyra",
        "Pegasus",
        "Triangle",
    ];

    public static readonly SKPoint[][] Pool =
    [
        // 0 BigDipper
        [
            new(0.12f, 0.55f), new(0.34f, 0.38f), new(0.52f, 0.30f), new(0.70f, 0.22f),
            new(0.72f, 0.48f), new(0.90f, 0.42f), new(0.88f, 0.18f),
        ],
        // 1 Cassiopeia
        [
            new(0.05f, 0.30f), new(0.28f, 0.58f), new(0.50f, 0.28f), new(0.72f, 0.58f),
            new(0.95f, 0.30f),
        ],
        // 2 Orion
        [
            new(0.18f, 0.14f), new(0.82f, 0.16f), new(0.58f, 0.54f), new(0.50f, 0.50f),
            new(0.42f, 0.46f), new(0.30f, 0.88f), new(0.74f, 0.90f), new(0.50f, 0.70f),
        ],
        // 3 Leo
        [
            new(0.15f, 0.65f), new(0.27f, 0.50f), new(0.37f, 0.35f), new(0.52f, 0.30f),
            new(0.70f, 0.38f), new(0.88f, 0.50f),
        ],
        // 4 Lyra
        [
            new(0.50f, 0.12f), new(0.72f, 0.45f), new(0.68f, 0.78f), new(0.32f, 0.82f),
            new(0.48f, 0.48f),
        ],
        // 5 Pegasus
        [
            new(0.12f, 0.28f), new(0.42f, 0.14f), new(0.74f, 0.24f), new(0.66f, 0.62f),
            new(0.88f, 0.82f),
        ],
        // 6 Triangle
        [
            new(0.50f, 0.15f), new(0.18f, 0.82f), new(0.82f, 0.82f),
        ],
    ];

    /// <summary>
    /// Deterministically selects a constellation index for the current line,
    /// advancing by one if it would repeat the previous line's selection.
    /// </summary>
    public static int ShapeIndexFor(
        string? songSeed,
        int lineIndex,
        string? lineText,
        string? prevSongSeed,
        int prevLineIndex,
        string? prevLineText)
    {
        var idx = (int)(Fnv1a32($"{songSeed ?? string.Empty}|{lineIndex}|{lineText ?? string.Empty}") % (uint)Pool.Length);

        if (prevLineIndex >= 0 || prevLineText is not null || prevSongSeed is not null)
        {
            var prevIdx = (int)(Fnv1a32($"{prevSongSeed ?? string.Empty}|{prevLineIndex}|{prevLineText ?? string.Empty}") % (uint)Pool.Length);
            if (idx == prevIdx)
            {
                idx = (idx + 1) % Pool.Length;
            }
        }

        return idx;
    }

    /// <summary>
    /// Resamples a normalized polyline to <paramref name="n"/> points:
    /// returns the first <paramref name="n"/> points when <paramref name="n"/> &lt;= <paramref name="points"/>.Length,
    /// otherwise interpolates evenly by arc length including both endpoints.
    /// </summary>
    public static SKPoint[] ResamplePath(SKPoint[] points, int n)
    {
        if (n <= 0 || points.Length == 0)
        {
            return Array.Empty<SKPoint>();
        }

        if (n <= points.Length)
        {
            var sliced = new SKPoint[n];
            Array.Copy(points, sliced, n);
            return sliced;
        }

        var result = new SKPoint[n];
        if (points.Length == 1)
        {
            Array.Fill(result, points[0]);
            return result;
        }

        var cumLen = new float[points.Length];
        for (var i = 1; i < points.Length; i++)
        {
            var dx = points[i].X - points[i - 1].X;
            var dy = points[i].Y - points[i - 1].Y;
            cumLen[i] = cumLen[i - 1] + MathF.Sqrt(dx * dx + dy * dy);
        }

        var totalLen = cumLen[^1];
        if (totalLen <= 0f)
        {
            Array.Fill(result, points[0]);
            return result;
        }

        result[0] = points[0];
        result[n - 1] = points[^1];

        var seg = 0;
        for (var i = 1; i < n - 1; i++)
        {
            var target = totalLen * ((float)i / (n - 1));
            while (seg < cumLen.Length - 2 && cumLen[seg + 1] < target)
            {
                seg++;
            }

            var segLen = cumLen[seg + 1] - cumLen[seg];
            var t = segLen > 0f ? (target - cumLen[seg]) / segLen : 0f;
            var a = points[seg];
            var b = points[seg + 1];
            result[i] = new SKPoint(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
        }

        return result;
    }

    private static uint Fnv1a32(string input)
    {
        uint hash = 2166136261u;
        foreach (var b in Encoding.UTF8.GetBytes(input))
        {
            hash ^= b;
            hash *= 16777619u;
        }

        return hash;
    }
}
