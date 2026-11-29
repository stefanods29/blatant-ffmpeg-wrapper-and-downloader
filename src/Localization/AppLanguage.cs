using System.Globalization;
using System.Windows.Markup;

namespace FFmpegStudio.Localization;

public sealed record LanguageOption(string Code, string DisplayName);

public static partial class AppLanguage
{
    public static IReadOnlyList<LanguageOption> Languages { get; } = Array.AsReadOnly(
        new LanguageOption[]
        {
            new("en", "English"),
            new("es", "Español"),
            new("fr", "Français"),
            new("de", "Deutsch"),
            new("it", "Italiano"),
            new("pt", "Português")
        });

    private static CultureInfo culture = CultureInfo.GetCultureInfo(Languages[0].Code);

    public static string Code => culture.Name;

    public static void Configure(string? languageCode)
    {
        string? code = languageCode?.Trim().Split('-', '_')[0];
        var language = Languages.FirstOrDefault(option =>
            option.Code.Equals(code, StringComparison.OrdinalIgnoreCase)) ?? Languages[0];
        culture = CultureInfo.GetCultureInfo(language.Code);
    }

    public static string T(string english) => Translate(english, Code);

    public static string Format(string english, params object?[] args)
    {
        var selectedCulture = culture;
        return string.Format(selectedCulture, Translate(english, selectedCulture.Name), args);
    }

    private static string Translate(string english, string languageCode) =>
        languageCode != "en" && Translations.TryGetValue(english, out var entry)
            ? entry.For(languageCode) ?? english
            : english;

    private sealed record Translation(string Spanish, string French, string German, string Italian, string Portuguese)
    {
        public string? For(string languageCode) => languageCode switch
        {
            "es" => Spanish,
            "fr" => French,
            "de" => German,
            "it" => Italian,
            "pt" => Portuguese,
            _ => null
        };
    }
}

[MarkupExtensionReturnType(typeof(string))]
public sealed class LocExtension(string english) : MarkupExtension
{
    [ConstructorArgument("english")]
    public string English { get; } = english;

    public override object ProvideValue(IServiceProvider serviceProvider) => AppLanguage.T(English);
}
