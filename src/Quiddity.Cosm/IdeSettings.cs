// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Quiddity.Cosm;

/// <summary>
/// The IDE's settings, kept between runs in a small JSON file in the user's local application
/// data: the font the source text is shown in, its size, the size of the pages, and where the
/// window's panels go.
/// </summary>
public sealed class IdeSettings
{
    /// <summary>The fonts tried, in order, when no installed font has been chosen: a serif, as the Inform apps show source text as prose.</summary>
    public const string SerifFonts = "Georgia, Cambria, Noto Serif, DejaVu Serif, serif";

    /// <summary>The fonts tried for a monospaced editor.</summary>
    public const string MonospacedFonts = "Cascadia Mono, Consolas, Menlo, SF Mono, DejaVu Sans Mono, Liberation Mono, monospace";

    public const double DefaultFontSize = 14;
    public const double SmallestFontSize = 8;
    public const double LargestFontSize = 48;
    public const double SmallestLetterSpacing = -1;
    public const double LargestLetterSpacing = 5;
    public const int DefaultPagesZoom = 100;
    public const int SmallestPagesZoom = 50;
    public const int LargestPagesZoom = 300;

    /// <summary>A font family's name, or a list of them separated by commas, the first installed of which is used.</summary>
    public string EditorFont { get; set; } = SerifFonts;

    public double EditorFontSize { get; set; } = DefaultFontSize;

    /// <summary>Space added between the letters of the source text, in the window's units: 0 for the font's own spacing.</summary>
    public double EditorLetterSpacing { get; set; }

    /// <summary>The widths the text cursor can be, in the window's units: thin, normal and wide.</summary>
    public static readonly double[] CaretWidths = [1, 2, 3];

    /// <summary>The text cursor's width, one of <see cref="CaretWidths"/>.</summary>
    public double CaretWidth { get; set; } = 2;

    /// <summary>Whether the editor shows line numbers.</summary>
    public bool LineNumbers { get; set; } = true;

    /// <summary>Whether long lines wrap to the editor's width, rather than scrolling sideways.</summary>
    public bool WrapLines { get; set; } = true;

    /// <summary>Whether the lines a long line wraps onto are indented one tab more than the line itself.</summary>
    public bool IndentWrappedLines { get; set; } = true;

    /// <summary>Whether Inform 7 text folds, by heading and by indented block.</summary>
    public bool Folding { get; set; } = true;

    /// <summary>Whether the columns of Inform 7 tables are shown lined up, each as wide as its widest cell.</summary>
    public bool AlignTables { get; set; } = true;

    /// <summary>The size the Results, the Index and the manuals are shown at, in percent.</summary>
    public int PagesZoom { get; set; } = DefaultPagesZoom;

    /// <summary>Whether the list of source files is on the right of the window, rather than the left.</summary>
    public bool SourceOnRight { get; set; }

    /// <summary>Whether the editors and the pages are one above the other, rather than side by side.</summary>
    public bool Stacked { get; set; }

    /// <summary>Whether the pages come before the editors (to their left, or above them), rather than after.</summary>
    public bool PagesFirst { get; set; }

    /// <summary>
    /// Whether builds also use extensions from the legacy extensions area (<see cref="LegacyExtensionsFolder"/>),
    /// the shared folder Inform apps before 10.1 installed extensions into. The IDE never installs there.
    /// </summary>
    public bool UseLegacyExtensions { get; set; }

    /// <summary>
    /// The legacy extensions area, where the Inform apps kept it: <c>Documents\Inform</c> on
    /// Windows, <c>~/Library/Inform</c> on macOS, <c>~/Inform</c> on Linux. Its extensions are in
    /// its <c>Extensions</c> folder, by author.
    /// </summary>
    public static string LegacyExtensionsFolder
    {
        get
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (OperatingSystem.IsWindows()) return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Inform");
            if (OperatingSystem.IsMacOS()) return Path.Combine(home, "Library", "Inform");
            return Path.Combine(home, "Inform");
        }
    }

    /// <summary>
    /// Switches and path settings given to <c>inform6</c> for an Inform 6 program, as on its
    /// command line: <c>-v8 +include_path=C:/Inform/lib</c>, say. A program's own <c>!%</c>
    /// lines are followed as well.
    /// </summary>
    public string Inform6Arguments { get; set; } = "";

    /// <summary>The author last given for a new project or program, offered for the next.</summary>
    public string Author { get; set; } = "";

    /// <summary>The folder a new project or program was last made in, offered for the next; null until one has been.</summary>
    public string? NewFolder { get; set; }

    /// <summary>Whether Cosm, started with nothing to open, opens what was opened last.</summary>
    public bool ReopenLast { get; set; } = true;

    /// <summary>The projects and programs opened most recently, the latest first, by their paths.</summary>
    public List<string> Recent { get; set; } = [];

    /// <summary>How many <see cref="Recent"/> keeps.</summary>
    public const int RecentKept = 8;

    /// <summary>Puts a project or program first among <see cref="Recent"/>, once.</summary>
    public void Opened(string path)
    {
        path = Path.GetFullPath(path);
        Recent.RemoveAll(p => string.Equals(p, path, OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase));
        Recent.Insert(0, path);
        if (Recent.Count > RecentKept) Recent.RemoveRange(RecentKept, Recent.Count - RecentKept);
    }

    /// <summary>Where the window was, and its size, when it was last closed; null until it has been.</summary>
    public WindowPlace? Window { get; set; }

    /// <summary>Where the panels go, to tell when it changes.</summary>
    [JsonIgnore]
    public (bool SourceOnRight, bool Stacked, bool PagesFirst) Layout => (SourceOnRight, Stacked, PagesFirst);

    private static string FilePath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Quiddity", "ide-settings.json");

    /// <summary>The settings saved last, or the defaults if none were, or if the file cannot be read.</summary>
    public static IdeSettings Load()
    {
        try
        {
            if (File.Exists(FilePath) &&
                JsonSerializer.Deserialize(File.ReadAllText(FilePath), IdeSettingsJson.Default.IdeSettings) is { } saved)
            {
                saved.Tidy();
                return saved;
            }
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
        }
        return new IdeSettings();
    }

    /// <summary>Saves the settings; a failure to is not worth interrupting the author for.</summary>
    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, IdeSettingsJson.Default.IdeSettings));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    /// <summary>Keeps a size within reason and a font named, whatever the file said.</summary>
    public void Tidy()
    {
        if (string.IsNullOrWhiteSpace(EditorFont)) EditorFont = SerifFonts;
        Inform6Arguments ??= "";
        Author ??= "";
        Recent = Recent?.Where(p => !string.IsNullOrWhiteSpace(p)).Take(RecentKept).ToList() ?? [];
        EditorFontSize = double.IsFinite(EditorFontSize)
            ? Math.Clamp(EditorFontSize, SmallestFontSize, LargestFontSize)
            : DefaultFontSize;
        EditorLetterSpacing = double.IsFinite(EditorLetterSpacing)
            ? Math.Clamp(EditorLetterSpacing, SmallestLetterSpacing, LargestLetterSpacing)
            : 0;
        if (!CaretWidths.Contains(CaretWidth)) CaretWidth = 2;
        PagesZoom = Math.Clamp(PagesZoom, SmallestPagesZoom, LargestPagesZoom);
    }
}

/// <summary>
/// Where a window is on the desktop and its size, when it is neither maximized nor minimized:
/// its position in the desktop's pixels, its size in the window's own units; and whether it was
/// maximized, in which case it opens maximized, and at this place when restored.
/// </summary>
public sealed class WindowPlace
{
    public int X { get; set; }
    public int Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public bool Maximized { get; set; }
}

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(IdeSettings))]
internal sealed partial class IdeSettingsJson : JsonSerializerContext;
