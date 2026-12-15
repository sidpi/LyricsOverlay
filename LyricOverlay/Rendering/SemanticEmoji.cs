using System;
using System.Collections.Generic;
using System.Text;
using SkiaSharp;

namespace LyricOverlay.Rendering;

/// <summary>
/// Maps lyric words to subtle semantic emojis and deterministically gates their density.
/// Mirrors the frontend SemanticEmoji helper so preview and overlay match.
/// </summary>
internal static class SemanticEmoji
{
    private static readonly Dictionary<string, string> Map = new(StringComparer.Ordinal)
    {
        ["fire"] = "🔥",
        ["flame"] = "🔥",
        ["burn"] = "🔥",
        ["blaze"] = "🔥",
        ["hell"] = "🔥",
        ["love"] = "❤️",
        ["heart"] = "❤️",
        ["crush"] = "💘",
        ["kiss"] = "💋",
        ["hug"] = "🤗",
        ["broken"] = "💔",
        ["night"] = "🌙",
        ["moon"] = "🌙",
        ["star"] = "⭐",
        ["sparkle"] = "✨",
        ["shine"] = "✨",
        ["glow"] = "🌟",
        ["dawn"] = "🌅",
        ["sunrise"] = "🌅",
        ["sunset"] = "🌇",
        ["evening"] = "🌆",
        ["midnight"] = "🌌",
        ["sky"] = "🌤️",
        ["cloud"] = "☁️",
        ["rain"] = "🌧️",
        ["storm"] = "⛈️",
        ["thunder"] = "⛈️",
        ["lightning"] = "⚡",
        ["snow"] = "❄️",
        ["winter"] = "❄️",
        ["ice"] = "🧊",
        ["freeze"] = "🥶",
        ["cold"] = "🥶",
        ["hot"] = "🥵",
        ["summer"] = "☀️",
        ["sun"] = "☀️",
        ["sunny"] = "☀️",
        ["sunshine"] = "☀️",
        ["ocean"] = "🌊",
        ["sea"] = "🌊",
        ["wave"] = "🌊",
        ["beach"] = "🏖️",
        ["island"] = "🏝️",
        ["mountain"] = "⛰️",
        ["forest"] = "🌲",
        ["tree"] = "🌳",
        ["flower"] = "🌸",
        ["rose"] = "🌹",
        ["bloom"] = "🌸",
        ["spring"] = "🌷",
        ["leaf"] = "🍃",
        ["wind"] = "💨",
        ["dance"] = "💃",
        ["music"] = "🎵",
        ["song"] = "🎵",
        ["sing"] = "🎤",
        ["guitar"] = "🎸",
        ["piano"] = "🎹",
        ["drum"] = "🥁",
        ["party"] = "🎉",
        ["smile"] = "😊",
        ["happy"] = "😊",
        ["laugh"] = "😂",
        ["joy"] = "😂",
        ["cry"] = "😢",
        ["tears"] = "😢",
        ["sad"] = "😞",
        ["lonely"] = "🥺",
        ["dream"] = "💭",
        ["sleep"] = "😴",
        ["tired"] = "😴",
        ["eyes"] = "👀",
        ["look"] = "👀",
        ["see"] = "👀",
        ["free"] = "🕊️",
        ["fly"] = "🕊️",
        ["home"] = "🏠",
        ["house"] = "🏠",
        ["city"] = "🌆",
        ["road"] = "🛣️",
        ["travel"] = "✈️",
        ["journey"] = "🧳",
        ["car"] = "🚗",
        ["money"] = "💰",
        ["gold"] = "🪙",
        ["diamond"] = "💎",
        ["crown"] = "👑",
        ["king"] = "👑",
        ["queen"] = "👑",
        ["angel"] = "👼",
        ["devil"] = "😈",
        ["ghost"] = "👻",
        ["magic"] = "✨",
        ["battle"] = "⚔️",
        ["war"] = "⚔️",
        ["blood"] = "🩸",
        ["time"] = "⏰",
        ["clock"] = "⏰",
        ["forever"] = "♾️",
        ["always"] = "♾️",
        ["hope"] = "🌈",
        ["rainbow"] = "🌈",
        ["cat"] = "🐱",
        ["dog"] = "🐶",
        ["bird"] = "🐦",
        ["fish"] = "🐟",
        ["butterfly"] = "🦋",
        ["bee"] = "🐝",
        ["wolf"] = "🐺",
        ["lion"] = "🦁",
        ["tiger"] = "🐯",
        ["dragon"] = "🐉",
        ["apple"] = "🍎",
        ["cherry"] = "🍒",
        ["strawberry"] = "🍓",
        ["grape"] = "🍇",
        ["coffee"] = "☕",
        ["tea"] = "🍵",
        ["wine"] = "🍷",
        ["beer"] = "🍺",
        ["pizza"] = "🍕",
        ["cake"] = "🍰",
        ["candy"] = "🍬",
        ["sweet"] = "🍬",
        ["honey"] = "🍯",
        ["run"] = "🏃",
        ["walk"] = "🚶",
        ["swim"] = "🏊",
        ["win"] = "🏆",
        ["trophy"] = "🏆",
        ["goal"] = "🎯",
        ["book"] = "📖",
        ["read"] = "📚",
        ["write"] = "✍️",
        ["letter"] = "💌",
        ["dark"] = "🌑",
        ["black"] = "🖤",
        ["white"] = "🤍",
        ["blue"] = "💙",
        ["green"] = "💚",
        ["yellow"] = "💛",
        ["purple"] = "💜",
        ["pink"] = "💗",
        ["red"] = "❤️",
        ["beautiful"] = "✨",
        ["pretty"] = "🌸",
        ["young"] = "🌱",
        ["life"] = "🌱",
        ["death"] = "💀",
        ["dead"] = "💀",
        ["strong"] = "💪",
        ["power"] = "💪",
        ["water"] = "💧",
        ["drink"] = "🥤",
        ["baby"] = "👶",
    };

    public static string? ForWord(string? word)
    {
        var norm = Normalize(word);
        if (norm.Length == 0)
        {
            return null;
        }

        if (Map.TryGetValue(norm, out var exact))
        {
            return exact;
        }

        if (norm.Length > 3 && norm.EndsWith("ies", StringComparison.Ordinal) &&
            Map.TryGetValue(norm[..^3] + "y", out var ies))
        {
            return ies;
        }

        if (norm.Length > 3 && norm.EndsWith("es", StringComparison.Ordinal))
        {
            var stem = norm[..^2];
            if ((stem.EndsWith("s", StringComparison.Ordinal) ||
                 stem.EndsWith("x", StringComparison.Ordinal) ||
                 stem.EndsWith("z", StringComparison.Ordinal) ||
                 stem.EndsWith("ch", StringComparison.Ordinal) ||
                 stem.EndsWith("sh", StringComparison.Ordinal)) &&
                Map.TryGetValue(stem, out var es))
            {
                return es;
            }
        }

        if (norm.Length > 2 && norm.EndsWith("s", StringComparison.Ordinal) &&
            !norm.EndsWith("ss", StringComparison.Ordinal) &&
            Map.TryGetValue(norm[..^1], out var s))
        {
            return s;
        }

        if (norm.Length > 4 && norm.EndsWith("ing", StringComparison.Ordinal))
        {
            var stem = norm[..^3];
            if (Map.TryGetValue(stem, out var ing))
            {
                return ing;
            }
            if (Map.TryGetValue(stem + "e", out var ingE))
            {
                return ingE;
            }
        }

        if (norm.Length > 3 && norm.EndsWith("ed", StringComparison.Ordinal))
        {
            var stem = norm[..^2];
            if (Map.TryGetValue(stem, out var ed))
            {
                return ed;
            }
            if (Map.TryGetValue(stem + "e", out var edE))
            {
                return edE;
            }
            if (stem.Length >= 2 && stem[^1] == stem[^2] &&
                Map.TryGetValue(stem[..^1], out var edUndoubled))
            {
                return edUndoubled;
            }
        }

        return null;
    }

    public static bool Allows(string? word, string emoji, int lineIndex, int wordIndex, string? density)
    {
        var normalized = Normalize(word);
        var input = $"{lineIndex}:{wordIndex}:{normalized}:{emoji}";

        uint hash = 2166136261u;
        foreach (var b in Encoding.UTF8.GetBytes(input))
        {
            hash ^= b;
            hash *= 16777619u;
        }

        var u = hash / 4294967296.0;
        var threshold = density?.ToLowerInvariant() switch
        {
            EmojiDensities.Low => 0.25,
            EmojiDensities.High => 1.0,
            _ => 0.5,
        };

        return u < threshold;
    }

    public static string? Resolve(OverlayStyle style, string? word, int lineIndex, int wordIndex)
    {
        if (!style.SemanticEmojis || string.IsNullOrWhiteSpace(word))
        {
            return null;
        }

        var emoji = ForWord(word);
        return emoji is not null && Allows(word, emoji, lineIndex, wordIndex, style.EmojiDensity)
            ? emoji
            : null;
    }

    public static float EmojiGap(float wordSize) => Math.Max(2f, wordSize * 0.08f);

    public static float EmojiWidth(string? emoji, float wordSize)
    {
        if (string.IsNullOrEmpty(emoji))
        {
            return 0f;
        }

        var emojiTypeface = TextFonts.Emoji();
        if (emojiTypeface is null)
        {
            return 0f;
        }

        var emojiSize = Math.Max(12f, wordSize * 0.72f);
        return RenderCache.Font(emojiTypeface, emojiSize).MeasureText(emoji);
    }

    public static float EmojiExtra(string? emoji, float wordSize)
    {
        if (string.IsNullOrEmpty(emoji))
        {
            return 0f;
        }

        var width = EmojiWidth(emoji, wordSize);
        return width > 0f ? width + EmojiGap(wordSize) : 0f;
    }

    public static void DrawEmoji(SKCanvas canvas, string? emoji, float x, float baseline,
        float wordSize, float alpha, float raise = 0f, float sizeFactor = 0.72f)
    {
        if (string.IsNullOrEmpty(emoji))
        {
            return;
        }

        var byteAlpha = (byte)Math.Clamp((int)Math.Round(alpha * 255f), 0, 255);
        if (byteAlpha == 0)
        {
            return;
        }

        var emojiTypeface = TextFonts.Emoji();
        if (emojiTypeface is null)
        {
            return; // no color emoji font on this system: skip instead of drawing tofu
        }

        var emojiSize = Math.Max(12f, wordSize * sizeFactor);
        var emojiFont = RenderCache.Font(emojiTypeface, emojiSize);
        using var paint = new SKPaint
        {
            IsAntialias = true,
            Color = new SKColor(255, 255, 255, byteAlpha),
        };

        var y = baseline - wordSize * raise;
        canvas.DrawText(emoji, x, y, SKTextAlign.Left, emojiFont, paint);
    }

    public static void DrawInline(SKCanvas canvas, string? emoji, float x, float baseline, float wordSize, float alpha) =>
        DrawEmoji(canvas, emoji, x, baseline, wordSize, alpha, raise: 0f, sizeFactor: 0.72f);

    /// <summary>
    /// Draws a superscribed semantic emoji right after a word without advancing layout cursors.
    /// </summary>
    public static void DrawSuperscribed(SKCanvas canvas, OverlayStyle style, string? wordText,
        int lineIndex, int wordIndex, float wordRightX, float baseline, float wordSize, float alpha)
    {
        var emoji = Resolve(style, wordText, lineIndex, wordIndex);
        if (emoji is null)
        {
            return;
        }

        DrawEmoji(canvas, emoji, wordRightX + EmojiGap(wordSize), baseline, wordSize, alpha, raise: 0.30f, sizeFactor: 0.62f);
    }

    private static string Normalize(string? word)
    {
        if (string.IsNullOrWhiteSpace(word))
        {
            return string.Empty;
        }

        var start = 0;
        var end = word.Length - 1;
        while (start <= end && IsTrimChar(word[start]))
        {
            start++;
        }
        while (end >= start && IsTrimChar(word[end]))
        {
            end--;
        }

        return start > end ? string.Empty : word.Substring(start, end - start + 1).ToLowerInvariant();
    }

    private static bool IsTrimChar(char c) =>
        char.IsPunctuation(c) || char.IsSymbol(c) || char.IsWhiteSpace(c);
}
