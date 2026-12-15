using System;
using HarfBuzzSharp;
using SkiaSharp;
using SkiaSharp.HarfBuzz;

namespace LyricOverlay.Rendering;

/// <summary>
/// Shapes complex scripts (Arabic, Hebrew, Devanagari, …) with the HarfBuzz package the project
/// already references. Latin and CJK keep the cheaper Skia path.
/// </summary>
internal static class TextShaping
{
    public static bool IsRtl(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        foreach (var ch in text)
        {
            if ((ch >= '\u0590' && ch <= '\u05FF') ||   // Hebrew
                (ch >= '\u0600' && ch <= '\u06FF') ||   // Arabic
                (ch >= '\u0750' && ch <= '\u077F') ||
                (ch >= '\uFB1D' && ch <= '\uFDFF') ||
                (ch >= '\uFE70' && ch <= '\uFEFF'))
            {
                return true;
            }
        }

        return false;
    }

    public static bool IsComplex(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        foreach (var ch in text)
        {
            if ((ch >= '\u0590' && ch <= '\u06FF') ||   // Hebrew and Arabic
                (ch >= '\u0750' && ch <= '\u097F') ||   // Arabic supplements and Devanagari
                (ch >= '\uFB1D' && ch <= '\uFDFF') ||
                (ch >= '\uFE70' && ch <= '\uFEFF'))
            {
                return true;
            }
        }

        return false;
    }

    public static float MeasureShaped(string text, SKFont font) => Shape(text, font).Width;

    public static void DrawShaped(SKCanvas canvas, string text, float x, float baseline,
        SKFont font, SKPaint paint)
    {
        using var blob = CreateBlob(text, font, 0f);
        if (blob is not null)
        {
            canvas.DrawText(blob, x, baseline, paint);
        }
    }

    public static float Measure(string text, SKFont font)
    {
        if (!IsComplex(text))
        {
            return font.MeasureText(text);
        }

        return Shape(text, font).Width;
    }

    /// <summary>Real glyph ink box, relative to the text origin: bearings and matras included.</summary>
    public static SKRect InkBounds(string text, SKFont font)
    {
        using var blob = IsComplex(text) ? CreateBlob(text, font, 0f) : SKTextBlob.Create(text, font);
        return blob?.Bounds ?? new SKRect(0, font.Metrics.Ascent, font.MeasureText(text), font.Metrics.Descent);
    }

    public static void Draw(SKCanvas canvas, string text, float x, float baseline,
        SKTextAlign align, SKFont font, SKPaint paint)
    {
        if (!IsComplex(text))
        {
            canvas.DrawText(text, x, baseline, align, font, paint);
            return;
        }

        using var blob = CreateBlob(text, font, baseline);
        if (blob is null)
        {
            return;
        }

        var offset = align switch
        {
            SKTextAlign.Center => x - (blob.Bounds.Left + blob.Bounds.Width / 2f),
            SKTextAlign.Right => x - blob.Bounds.Right,
            _ => x - blob.Bounds.Left,
        };
        canvas.DrawText(blob, offset, 0f, paint);
    }

    private static SKTextBlob? CreateBlob(string text, SKFont font, float yOffset)
    {
        var shaped = Shape(text, font);

        // The HarfBuzz result holds glyph ids, not characters: build a positioned blob from them.
        var glyphs = new byte[shaped.Codepoints.Length * 2];
        for (var i = 0; i < shaped.Codepoints.Length; i++)
        {
            BitConverter.GetBytes((ushort)shaped.Codepoints[i]).CopyTo(glyphs, i * 2);
        }

        var points = new SKPoint[shaped.Points.Length];
        for (var i = 0; i < points.Length; i++)
        {
            points[i] = new SKPoint(shaped.Points[i].X, shaped.Points[i].Y + yOffset);
        }

        return SKTextBlob.CreatePositioned(glyphs, SKTextEncoding.GlyphId, font, points);
    }

    private static SKShaper.Result Shape(string text, SKFont font)
    {
        using var shaper = new SKShaper(font.Typeface);
        using var buffer = new HarfBuzzSharp.Buffer();
        buffer.AddUtf8(text);
        buffer.Direction = IsRtl(text) ? Direction.RightToLeft : Direction.LeftToRight;
        return shaper.Shape(buffer, font);
    }

    /// <summary>Headless check used by --self-test.</summary>
    public static bool SelfCheck()
    {
        using var font = new SKFont(SKTypeface.Default, 24);
        return Measure("नमस्ते", font) > 0 && Measure("مرحبا", font) > 0;
    }
}
