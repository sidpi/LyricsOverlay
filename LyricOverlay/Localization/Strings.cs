using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Windows;

namespace LyricOverlay.Localization;

/// <summary>
/// Flat JSON locale catalogs embedded in the app. <c>auto</c> follows the system UI culture and
/// falls back to English; a chosen language is persisted in <see cref="Rendering.OverlayStyle"/>.
/// </summary>
internal static class Strings
{
    public const string Auto = "auto";

    private static readonly string[] Codes = { "en", "hi", "ko", "ja", "zh" };
    private static readonly Dictionary<string, Dictionary<string, string>> Catalogs = new(StringComparer.OrdinalIgnoreCase);
    private static string _language = "en";

    public static event Action? Changed;

    public static string Language => _language;

    public static IReadOnlyList<string> Languages => Codes;

    public static IReadOnlyDictionary<string, string> All =>
        Catalogs.TryGetValue(_language, out var current) ? current : Catalogs["en"];

    public static string NameOf(string code) => T($"language.{code}");

    public static void Init(string? preferred)
    {
        foreach (var code in Codes)
        {
            using var stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream($"LyricOverlay.Locales.{code}.json");
            if (stream is not null)
            {
                Catalogs[code] = JsonSerializer.Deserialize<Dictionary<string, string>>(stream)
                    ?? new Dictionary<string, string>(StringComparer.Ordinal);
            }
        }

        Set(preferred, silent: true);
    }

    public static void Set(string? preferred, bool silent = false)
    {
        var next = Resolve(preferred);
        if (next == _language)
        {
            return;
        }

        _language = next;
        if (Application.Current is { } app)
        {
            // XAML uses DynamicResource t.<key>, so swapping these updates every label in place.
            foreach (var key in Catalogs["en"].Keys)
            {
                app.Resources[$"t.{key}"] = T(key);
            }
        }

        if (!silent)
        {
            Changed?.Invoke();
        }
    }

    public static string T(string key) =>
        All.TryGetValue(key, out var value) ? value :
        Catalogs.TryGetValue("en", out var english) && english.TryGetValue(key, out value) ? value : key;

    public static string Format(string key, params object[] args) =>
        string.Format(CultureInfo.CurrentCulture, T(key), args);

    /// <summary>Headless check used by --self-test: the catalogs and a translated key must resolve.</summary>
    public static bool SelfCheck() => Catalogs.Count == Codes.Length && T("tray.quit") != "tray.quit";

    private static string Resolve(string? preferred)
    {
        if (!string.IsNullOrWhiteSpace(preferred) &&
            !string.Equals(preferred, Auto, StringComparison.OrdinalIgnoreCase) &&
            Catalogs.ContainsKey(preferred))
        {
            return preferred;
        }

        try
        {
            var system = string.IsNullOrWhiteSpace(preferred)
                ? CultureInfo.CurrentUICulture
                : new CultureInfo(preferred).TwoLetterISOLanguageName is { Length: > 0 } code
                    ? CultureInfo.GetCultureInfo(code)
                    : CultureInfo.CurrentUICulture;

            if (Catalogs.ContainsKey(system.TwoLetterISOLanguageName))
            {
                return system.TwoLetterISOLanguageName;
            }
        }
        catch (CultureNotFoundException)
        {
            // An unknown culture is exactly the fallback case below.
        }

        return "en";
    }
}
