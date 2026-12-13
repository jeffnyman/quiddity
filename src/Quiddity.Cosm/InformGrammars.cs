// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using TextMateSharp.Grammars;
using TextMateSharp.Internal.Grammars.Reader;
using TextMateSharp.Internal.Types;
using TextMateSharp.Registry;
using TextMateSharp.Themes;

namespace Quiddity.Cosm;

/// <summary>
/// The TextMate grammars of Inform's languages, the VS Code extension's own (copied beside
/// the IDE as Syntaxes), for the editor's coloring, with the color themes TextMateSharp
/// comes with: Inform 6 within Inform 7 (between <c>(-</c> and <c>-)</c>) is colored as
/// Inform 6 by the extension's injection grammar, as in VS Code.
/// </summary>
public sealed class InformGrammars : IRegistryOptions
{
    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Syntaxes");

    /// <summary>Each grammar's file, by its scope name.</summary>
    private static readonly Dictionary<string, string> Files = new(StringComparer.Ordinal)
    {
        ["source.inform7"] = "inform7.tmLanguage.json",
        ["source.inform7.extension"] = "inform7extension.tmLanguage.json",
        ["source.inform6"] = "inform6.tmLanguage.json",
        ["source.inform6.template"] = "inform6template.tmLanguage.json",
        ["source.preform"] = "preform.tmLanguage.json",
        ["quiddity.inform7.inform6inclusion.injection"] = "inform7.inform6inclusion.injection.json",
        ["quiddity.inform6template.injection"] = "inform6template.injection.json",
    };

    /// <summary>The injection grammars into each grammar, as the extension's manifest injects them.</summary>
    private static readonly Dictionary<string, string[]> Injections = new(StringComparer.Ordinal)
    {
        ["source.inform7"] = ["quiddity.inform7.inform6inclusion.injection"],
        ["source.inform7.extension"] = ["quiddity.inform7.inform6inclusion.injection"],
        ["source.inform6.template"] = ["quiddity.inform6template.injection"],
    };

    private readonly RegistryOptions themes;
    private readonly Dictionary<string, IRawGrammar> grammars = new(StringComparer.Ordinal);

    public InformGrammars(ThemeName theme)
    {
        themes = new RegistryOptions(theme);
        Theme = theme;
    }

    public ThemeName Theme { get; }

    /// <summary>The scope of the grammar for a file, by its extension; null if none.</summary>
    public static string? ScopeFor(string file) => Path.GetExtension(file).ToLowerInvariant() switch
    {
        ".ni" or ".i7" => "source.inform7",
        ".i7x" => "source.inform7.extension",
        // The sections of an extension written as a folder are Inform source, in literate form
        ".w" when file.Replace('\\', '/').Contains(".i7xd/", StringComparison.OrdinalIgnoreCase) => "source.inform7.extension",
        ".i6" or ".inf" or ".h" => "source.inform6",
        ".i6t" => "source.inform6.template",
        ".preform" => "source.preform",
        _ => null,
    };

    public IRawGrammar GetGrammar(string scopeName)
    {
        lock (grammars)
        {
            if (grammars.TryGetValue(scopeName, out var grammar)) return grammar;
            if (!Files.TryGetValue(scopeName, out var file)) return themes.GetGrammar(scopeName);
            using var reader = new StreamReader(Path.Combine(Folder, file));
            grammar = GrammarReader.ReadGrammarSync(reader);
            grammars[scopeName] = grammar;
            return grammar;
        }
    }

    public ICollection<string> GetInjections(string scopeName) =>
        Injections.TryGetValue(scopeName, out var injections) ? injections : [];

    public IRawTheme GetTheme(string scopeName) => themes.GetTheme(scopeName);

    public IRawTheme GetDefaultTheme() => themes.GetDefaultTheme();

    public IRawTheme LoadTheme(ThemeName name) => themes.LoadTheme(name);
}
