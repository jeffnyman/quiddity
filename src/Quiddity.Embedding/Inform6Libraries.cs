// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;

namespace Quiddity;

/// <summary>An Inform 6 library which Quiddity includes, for Inform 6 programs to use.</summary>
public enum Inform6Library
{
    /// <summary>The Inform 6 Library (<c>Parser</c>, <c>VerbLib</c> and <c>Grammar</c>), maintained by David Griffith.</summary>
    Standard,

    /// <summary>PunyInform (<c>globals.h</c> and <c>puny.h</c>), by Johan Berntsson and Fredrik Ramsberg.</summary>
    PunyInform,
}

/// <summary>
/// The Inform 6 libraries Quiddity includes, unmodified, each from a release of its own
/// (recorded in their folder's <c>libraries.json</c>): which a program uses, and where they are.
/// </summary>
public static partial class Inform6Libraries
{
    /// <summary>
    /// Where the libraries are by default: <c>Inform6Libraries</c> in the directory of the
    /// running program, where building Quiddity's tools, or using its NuGet package, puts them.
    /// </summary>
    public static string DefaultDirectory => Path.Combine(AppContext.BaseDirectory, "Inform6Libraries");

    /// <summary>The folder of a library within the libraries' directory.</summary>
    public static string FolderName(Inform6Library library) => library switch
    {
        Inform6Library.PunyInform => "punyinform",
        _ => "standard",
    };

    /// <summary>
    /// The library a program uses, from the files its text includes: PunyInform if it includes
    /// <c>puny</c>; otherwise the Inform 6 Library if it includes <c>Parser</c>, <c>VerbLib</c>
    /// or <c>Grammar</c> (in any case, with or without <c>.h</c>); otherwise none.
    /// </summary>
    public static Inform6Library? Used(string programText)
    {
        ArgumentNullException.ThrowIfNull(programText);
        var included = Includes().Matches(programText)
            .Select(m => Path.GetFileNameWithoutExtension(m.Groups["name"].Value).ToLowerInvariant())
            .ToHashSet();
        if (included.Contains("puny")) return Inform6Library.PunyInform;
        if (included.Overlaps(["parser", "verblib", "grammar"])) return Inform6Library.Standard;
        return null;
    }

    /// <summary>
    /// The text of a new program: with no library, a <c>Main</c> routine that prints its title;
    /// with one, a story with one room, the way the library's own examples begin. Inform 6
    /// strings have no escape for a double quotation mark (they print <c>~</c> as one), so any
    /// in the title or author become that.
    /// </summary>
    public static string NewProgram(string title, string author, Inform6Library? library)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(author);
        (title, author) = (title.Trim(), author.Trim());
        static string Quoted(string s) => s.Replace('"', '~');
        var by = author.Length > 0 ? $" by {author}" : "";
        var heading = $"! {title}{by}\n\n";
        var story = $"Constant Story \"{Quoted(title)}\";\n" +
            $"Constant Headline \"^An Interactive Fiction{Quoted(by)}^\";\n\n";
        return library switch
        {
            Inform6Library.Standard => heading + story +
                "Include \"parser\";\n" +
                "Include \"verblib\";\n\n" +
                "Object Starting_Room \"Starting Room\"\n" +
                "  with description \"An empty room.\",\n" +
                "  has light;\n\n" +
                "[ Initialise;\n" +
                "    location = Starting_Room;\n" +
                "];\n\n" +
                "Include \"grammar\";\n",
            Inform6Library.PunyInform =>
                "!% -~S\n" +
                "!% $OMIT_UNUSED_ROUTINES=1\n" +
                "!% $ZCODE_LESS_DICT_DATA=1\n\n" +
                heading + story +
                "Constant STATUSLINE_SCORE; Statusline score;\n" +
                "Constant NO_SCORE = 0;\n" +
                "Constant OPTIONAL_NO_DARKNESS;\n" +
                "Constant INITIAL_LOCATION_VALUE = Starting_Room;\n\n" +
                "Include \"globals.h\";\n\n" +
                "Include \"puny.h\";\n\n" +
                "Object Starting_Room \"Starting Room\"\n" +
                "  with description \"An empty room.\";\n\n" +
                "[ Initialise;\n" +
                "];\n",
            _ => heading +
                "[ Main;\n" +
                $"    print \"{Quoted(title)}^\";\n" +
                "];\n",
        };
    }

    /// <summary>
    /// Whether a program gives a setting (such as <c>include_path</c>, where to find the files
    /// it includes) on one of the <c>!%</c> lines it begins with.
    /// </summary>
    internal static bool SetsIcl(string programText, string setting) =>
        programText.Split('\n').TakeWhile(line => line.StartsWith("!%", StringComparison.Ordinal))
            .Any(line => line.Contains(setting, StringComparison.Ordinal));

    [GeneratedRegex("^[ \\t]*Include[ \\t]+\"(?<name>[^\"]+)\"", RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Includes();
}
