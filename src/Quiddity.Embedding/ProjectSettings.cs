// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;

namespace Quiddity;

/// <summary>
/// The settings the Inform apps keep in a project's <c>Settings.plist</c>, which the tools
/// themselves do not read: the apps pass them on the command line, as a program building a
/// project should (see <see cref="Options"/>).
/// </summary>
/// <param name="Format">The story format (<c>IFSettingZCodeVersion</c>: 256 for Glulx, otherwise the Z-machine), if the project says.</param>
/// <param name="CreateBlorb">Whether a release is bound into a Blorb (<c>IFSettingCreateBlorb</c>).</param>
/// <param name="PredictableRandom">Whether the story's random numbers are made predictable, for testing (<c>IFSettingNobbleRng</c>).</param>
public sealed partial record ProjectSettings(StoryFormat? Format, bool CreateBlorb, bool PredictableRandom)
{
    /// <summary>The settings of a project: those of its <c>Settings.plist</c>, or the apps' defaults where it has none.</summary>
    /// <param name="project">The project's <c>.inform</c> folder.</param>
    public static ProjectSettings Of(string project)
    {
        string xml;
        try
        {
            xml = File.ReadAllText(Path.Combine(project, "Settings.plist"));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return new ProjectSettings(null, true, false);
        }
        var version = Integer(xml, "IFSettingZCodeVersion");
        return new ProjectSettings(
            version is null ? null : version == 256 ? StoryFormat.Glulx : StoryFormat.ZMachine,
            Boolean(xml, "IFSettingCreateBlorb") ?? true,
            Boolean(xml, "IFSettingNobbleRng") ?? false);
    }

    /// <summary>
    /// Options for building the project as the Inform apps build it with these settings: in
    /// its format, if it gives one, and with <c>-rng</c> if its random numbers are to be
    /// predictable, or if they are for testing.
    /// </summary>
    /// <param name="options">The options to begin from.</param>
    /// <param name="forTesting">Whether the build is for testing, which always makes random numbers predictable.</param>
    public CompilationOptions Options(CompilationOptions options, bool forTesting = false)
    {
        ArgumentNullException.ThrowIfNull(options);
        return options with
        {
            Format = Format ?? options.Format,
            AdditionalArguments = (PredictableRandom || forTesting) && !options.AdditionalArguments.Contains("-rng")
                ? [.. options.AdditionalArguments, "-rng"]
                : options.AdditionalArguments,
        };
    }

    // A property list is XML, but only these keys matter, each followed by its value
    [GeneratedRegex(@"<key>(\w+)</key>\s*<(?:integer>(\d+)</integer|(true|false)\s*/)>", RegexOptions.CultureInvariant)]
    private static partial Regex Entry();

    private static int? Integer(string xml, string key) =>
        Entry().Matches(xml).FirstOrDefault(m => m.Groups[1].Value == key && m.Groups[2].Success) is { } m
            ? int.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture) : null;

    private static bool? Boolean(string xml, string key) =>
        Entry().Matches(xml).FirstOrDefault(m => m.Groups[1].Value == key && m.Groups[3].Success) is { } m
            ? m.Groups[3].Value == "true" : null;
}
