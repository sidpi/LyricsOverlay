using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SkiaSharp;

namespace LyricOverlay.Rendering;

/// <summary>
/// Picks a typeface that can actually draw the line. A Latin mono font such as Cascadia Mono
/// covers no Hangul, kana or Han, so those lyrics would otherwise render as tofu boxes.
///
/// The decision is cached: coverage is fingerprinted per distinct set of non-Latin characters,
/// so a Japanese line is only scanned once instead of on every one of the 30 frames a second.
/// </summary>
internal static class TextFonts
{
    private const int CacheLimit = 512;

    private static readonly ConcurrentDictionary<(string Family, int Weight, int Slant, ulong Fingerprint), SKTypeface> Cache = new();

    // Code faces, in the order the code style prefers them. Windows 11 ships the Cascadia family
    // with Windows Terminal; an older machine falls back to Consolas rather than to proportional text.
    private static readonly string[] CodeFamilies = { "Cascadia Code", "Cascadia Mono", "Consolas" };

    private static SKTypeface? _mono;
    private static SKTypeface? _emoji;
    private static bool _emojiResolved;

    /// <summary>
    /// Cached emoji typeface ("Segoe UI Emoji"), or null when the system has no color
    /// emoji font — callers skip emoji then instead of drawing tofu boxes. Mirrors
    /// <see cref="Mono"/>: FromFamilyName answers with a substitute face for an unknown
    /// family, so the family name has to come back unchanged to count as installed.
    /// </summary>
    public static SKTypeface? Emoji()
    {
        if (_emojiResolved)
        {
            return _emoji;
        }

        _emojiResolved = true;
        var face = SKTypeface.FromFamilyName("Segoe UI Emoji", SKFontStyle.Normal);
        return _emoji = face is not null &&
            string.Equals(face.FamilyName, "Segoe UI Emoji", StringComparison.OrdinalIgnoreCase)
            ? face
            : null;
    }

    /// <summary>
    /// The typeface the code style draws in: a real code font when the machine has one, instead of
    /// whatever proportional font the lyrics use.
    /// </summary>
    public static SKTypeface Mono(SKTypeface? fallback = null)
    {
        if (_mono is not null)
        {
            return _mono;
        }

        foreach (var family in CodeFamilies)
        {
            // FromFamilyName answers with a substitute face for an unknown family, so the name
            // has to come back unchanged for the font to count as installed.
            var face = SKTypeface.FromFamilyName(family, SKFontStyle.Normal);
            if (face is not null && string.Equals(face.FamilyName, family, StringComparison.OrdinalIgnoreCase))
            {
                return _mono = face;
            }
        }

        return _mono = fallback ?? SKTypeface.Default;
    }

    // Ordered fallbacks per script; the first family that covers every character wins.
    private static readonly string[] Korean = { "Malgun Gothic", "Yu Gothic UI", "Microsoft JhengHei", "Noto Sans CJK KR" };
    private static readonly string[] Japanese = { "Yu Gothic UI", "Meiryo", "MS Gothic", "Noto Sans CJK JP" };
    private static readonly string[] Chinese = { "Microsoft YaHei", "Microsoft JhengHei", "SimSun", "Noto Sans CJK SC" };
    private static readonly string[] Generic = { "Segoe UI", "Arial Unicode MS", "Microsoft YaHei" };
    private static readonly string[] Arabic = { "Segoe UI", "Arial", "Noto Sans Arabic", "Microsoft Uighur" };
    private static readonly string[] Hebrew = { "Segoe UI", "Arial", "David", "Noto Sans Hebrew" };
    private static readonly string[] Cyrillic = { "Segoe UI", "Arial", "Noto Sans" };

    // The app ships Devanagari faces so Hindi lyrics render even on machines without one installed.
    private const string DevanagariRegular = "LyricOverlay.Assets.Fonts.NotoSansDevanagari-Regular.ttf";
    private const string DevanagariBold = "LyricOverlay.Assets.Fonts.NotoSansDevanagari-Bold.ttf";
    private static SKTypeface? _devanagariRegular;
    private static SKTypeface? _devanagariBold;

    public static SKTypeface ForText(SKTypeface preferred, string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return preferred;
        }

        var fingerprint = Fingerprint(text, out var mask);
        if (mask == 0)
        {
            return preferred; // ASCII/Latin: the user's chosen font is the right one.
        }

        var style = preferred.FontStyle;
        var key = (preferred.FamilyName ?? string.Empty, (int)style.Weight, (int)style.Slant, fingerprint);
        if (Cache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var resolved = Resolve(preferred, text, mask);
        if (Cache.Count >= CacheLimit)
        {
            Cache.Clear();
        }

        Cache[key] = resolved;
        return resolved;
    }

    private static SKTypeface Resolve(SKTypeface preferred, string text, int mask)
    {
        if (Covers(preferred, text))
        {
            return preferred;
        }

        if ((mask & Scripts.Devanagari) != 0 &&
            Bundled(preferred.FontStyle.Weight >= 700, text) is { } devanagari)
        {
            return devanagari;
        }

        foreach (var family in Candidates(mask))
        {
            var face = SKTypeface.FromFamilyName(family, preferred.FontStyle);
            if (face is not null && Covers(face, text))
            {
                return face;
            }
        }

        // Last resort: ask the platform font manager per unsupported character.
        foreach (var ch in text.Where(c => c > 0x7F && !char.IsWhiteSpace(c)))
        {
            using var probe = new SKFont(preferred, 24);
            if (probe.GetGlyph(ch) != 0)
            {
                continue;
            }

            if (SKFontManager.Default.MatchCharacter(preferred.FamilyName, ch) is { } match)
            {
                return match;
            }
        }

        return preferred;
    }

    private static SKTypeface? Bundled(bool bold, string text)
    {
        var cached = bold ? _devanagariBold : _devanagariRegular;
        if (cached is not null)
        {
            return cached;
        }

        var name = bold ? DevanagariBold : DevanagariRegular;
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
        if (stream is null)
        {
            return null;
        }

        var face = SKTypeface.FromStream(stream);
        if (face is null || !Covers(face, text))
        {
            face?.Dispose();
            return null;
        }

        if (bold)
        {
            _devanagariBold = face;
        }
        else
        {
            _devanagariRegular = face;
        }

        return face;
    }

    private static IEnumerable<string> Candidates(int mask)
    {
        if ((mask & Scripts.Hangul) != 0)
        {
            foreach (var family in Korean)
            {
                yield return family;
            }
        }

        if ((mask & Scripts.Kana) != 0)
        {
            foreach (var family in Japanese)
            {
                yield return family;
            }
        }

        if ((mask & Scripts.Han) != 0)
        {
            foreach (var family in Chinese)
            {
                yield return family;
            }
        }

        if ((mask & Scripts.Arabic) != 0)
        {
            foreach (var family in Arabic)
            {
                yield return family;
            }
        }

        if ((mask & Scripts.Hebrew) != 0)
        {
            foreach (var family in Hebrew)
            {
                yield return family;
            }
        }

        if ((mask & Scripts.Cyrillic) != 0)
        {
            foreach (var family in Cyrillic)
            {
                yield return family;
            }
        }

        foreach (var family in Generic)
        {
            yield return family;
        }
    }

    /// <summary>True when every visible character maps to a real glyph in <paramref name="face"/>.</summary>
    private static bool Covers(SKTypeface face, string text)
    {
        using var font = new SKFont(face, 24);
        foreach (var ch in text)
        {
            if (char.IsWhiteSpace(ch) || char.IsSurrogate(ch))
            {
                continue;
            }

            if (font.GetGlyph(ch) == 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Script bits present in the text, plus a stable fingerprint of its non-Latin characters.</summary>
    private static ulong Fingerprint(string text, out int mask)
    {
        mask = 0;
        ulong hash = 1469598103934665603UL;
        var seen = new SortedSet<char>();

        foreach (var ch in text)
        {
            if (ch <= 0x7F)
            {
                continue;
            }

            if (IsHangul(ch))
            {
                mask |= Scripts.Hangul;
            }
            else if (IsKana(ch))
            {
                mask |= Scripts.Kana;
            }
            else if (IsHan(ch))
            {
                mask |= Scripts.Han;
            }
            else if (IsDevanagari(ch))
            {
                mask |= Scripts.Devanagari;
            }
            else if (IsArabic(ch))
            {
                mask |= Scripts.Arabic;
            }
            else if (IsHebrew(ch))
            {
                mask |= Scripts.Hebrew;
            }
            else if (IsCyrillic(ch))
            {
                mask |= Scripts.Cyrillic;
            }
            else if (char.IsLetterOrDigit(ch))
            {
                mask |= Scripts.Other;
            }

            if (!seen.Add(ch))
            {
                continue;
            }

            hash = (hash ^ ch) * 1099511628211UL;
        }

        return hash;
    }

    private static bool IsHangul(char ch) => (ch >= '\u1100' && ch <= '\u11FF') ||
                                             (ch >= '\u3130' && ch <= '\u318F') ||
                                             (ch >= '\uAC00' && ch <= '\uD7AF');

    private static bool IsKana(char ch) => (ch >= '\u3040' && ch <= '\u309F') || (ch >= '\u30A0' && ch <= '\u30FF');

    private static bool IsHan(char ch) => (ch >= '\u4E00' && ch <= '\u9FFF') ||
                                          (ch >= '\u3400' && ch <= '\u4DBF') ||
                                          (ch >= '\uF900' && ch <= '\uFAFF');

    private static bool IsDevanagari(char ch) => (ch >= '\u0900' && ch <= '\u097F') ||
                                                 (ch >= '\uA8E0' && ch <= '\uA8FF');

    private static bool IsArabic(char ch) => (ch >= '\u0600' && ch <= '\u06FF') ||
                                             (ch >= '\u0750' && ch <= '\u077F') ||
                                             (ch >= '\u08A0' && ch <= '\u08FF') ||
                                             (ch >= '\uFB50' && ch <= '\uFDFF') ||
                                             (ch >= '\uFE70' && ch <= '\uFEFF');

    private static bool IsHebrew(char ch) => (ch >= '\u0590' && ch <= '\u05FF') ||
                                             (ch >= '\uFB1D' && ch <= '\uFB4F');

    private static bool IsCyrillic(char ch) => (ch >= '\u0400' && ch <= '\u052F') ||
                                               (ch >= '\u2DE0' && ch <= '\u2DFF') ||
                                               (ch >= '\uA640' && ch <= '\uA69F');

    private static class Scripts
    {
        public const int Hangul = 1;
        public const int Kana = 2;
        public const int Han = 4;
        public const int Other = 8;
        public const int Devanagari = 16;
        public const int Arabic = 32;
        public const int Hebrew = 64;
        public const int Cyrillic = 128;
    }
}
