using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using SkiaSharp;

namespace LyricOverlay.Rendering;

/// <summary>
/// Visual settings for the overlay: font, text scale and the three lyric tones
/// (base text, active highlight, secondary lines), plus glow and placement.
/// </summary>
public sealed class OverlayStyle
{
    public string Font { get; set; } = "Segoe UI";
    public double TextScale { get; set; } = 1.0;

    /// <summary>Interface language, or "auto" for system locale detection with an English fallback.</summary>
    public string Language { get; set; } = Localization.Strings.Auto;

    /// <summary>Upcoming / unsung words.</summary>
    public string TextColor { get; set; } = "#A6FFFFFF";

    /// <summary>Words already sung, and the active word's karaoke fill.</summary>
    public string HighlightColor { get; set; } = "#FFFFFFFF";

    /// <summary>Next line, header and hint text.</summary>
    public string SecondaryColor { get; set; } = "#73FFFFFF";

    public bool Glow { get; set; } = true;
    public int BottomMargin { get; set; } = 96;

    /// <summary>Animation style name; see <see cref="StyleCatalog"/>.</summary>
    public string Style { get; set; } = "Kinetic";

    /// <summary>Keep the display awake while a track plays.</summary>
    public bool KeepAwake { get; set; } = true;

    /// <summary>Cover the work area with the overlay and centre the lyric band.</summary>
    public bool FullScreen { get; set; } = false;

    /// <summary>Take the highlight (and secondary) tones from the album cover.</summary>
    public bool MatchArtwork { get; set; } = true;

    /// <summary>Preferred lyrics provider: "lrc.red" (default) or "lrclib". The other is the fallback.</summary>
    public string LyricsProvider { get; set; } = "lrc.red";

    /// <summary>Where the overlay lives in the window stack; see <see cref="DisplayModes"/>.</summary>
    public string DisplayMode { get; set; } = DisplayModes.DesktopOnly;

    /// <summary>Hide the lyrics while a game or fullscreen video covers this monitor.</summary>
    public bool HideInFullscreen { get; set; } = true;

    /// <summary>Draw subtle semantic emojis above matching words.</summary>
    public bool SemanticEmojis { get; set; } = true;

    /// <summary>How frequently semantic emojis appear; see <see cref="EmojiDensities"/>.</summary>
    public string EmojiDensity { get; set; } = EmojiDensities.Medium;

    /// <summary>Runtime colour from the current artwork; not persisted, so manual colours survive.</summary>
    [JsonIgnore]
    public SKColor? ArtworkHighlight { get; set; }

    [JsonIgnore]
    public SKColor? ArtworkSecondary { get; set; }

    /// <summary>Deeper, saturated tone from the artwork, used for the glow halo.</summary>
    [JsonIgnore]
    public SKColor? ArtworkGlow { get; set; }

    public static string ConfigPath => Path.Combine(AppContext.BaseDirectory, "overlay.json");

    public static OverlayStyle Load()
    {
        try
        {
            if (File.Exists(ConfigPath))
            {
                var loaded = JsonSerializer.Deserialize<OverlayStyle>(File.ReadAllText(ConfigPath));
                if (loaded is not null)
                {
                    loaded.DisplayMode = DisplayModes.Normalize(loaded.DisplayMode);
                    loaded.EmojiDensity = EmojiDensities.Normalize(loaded.EmojiDensity);
                    return loaded;
                }
            }
        }
        catch
        {
            // A malformed config must not stop the overlay; fall back to defaults.
        }

        var defaults = new OverlayStyle();
        defaults.Save();
        return defaults;
    }

    public void Save()
    {
        try
        {
            File.WriteAllText(ConfigPath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch
        {
        }
    }

    [JsonIgnore] public SKColor Text => Parse(TextColor, new SKColor(255, 255, 255, 0xA6));
    [JsonIgnore] public SKColor Highlight => ArtworkHighlight ?? Parse(HighlightColor, SKColors.White);
    [JsonIgnore] public SKColor Secondary => ArtworkSecondary ?? Parse(SecondaryColor, new SKColor(255, 255, 255, 0x73));

    /// <summary>Colour the glow halo is drawn in: the saturated artwork tone, else the highlight.</summary>
    [JsonIgnore] public SKColor GlowTint => ArtworkGlow ?? Parse(HighlightColor, SKColors.White);

    private static SKColor Parse(string value, SKColor fallback) =>
        SKColor.TryParse(value, out var color) ? color : fallback;
}

/// <summary>The persisted display modes: desktop-only lyrics, or floating over every app.</summary>
public static class DisplayModes
{
    /// <summary>Visible only while the desktop itself is in use; apps always stay above.</summary>
    public const string DesktopOnly = "desktopOnly";

    /// <summary>Floats above all applications, still click-through and non-activating.</summary>
    public const string AlwaysOnTop = "alwaysOnTop";

    public static string Normalize(string? value) =>
        string.Equals(value, AlwaysOnTop, StringComparison.OrdinalIgnoreCase) ? AlwaysOnTop : DesktopOnly;
}

/// <summary>Semantic emoji density levels.</summary>
public static class EmojiDensities
{
    public const string Low = "low";
    public const string Medium = "medium";
    public const string High = "high";

    public static string Normalize(string? value)
    {
        if (string.Equals(value, Low, StringComparison.OrdinalIgnoreCase)) return Low;
        if (string.Equals(value, High, StringComparison.OrdinalIgnoreCase)) return High;
        return Medium;
    }
}
