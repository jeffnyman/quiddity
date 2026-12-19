// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using Quiddity.Inform6;

namespace Quiddity;

public sealed partial class CompilationContext
{
    /// <summary>
    /// Compiles an Inform 6 program for its errors and warnings, as <c>inform6</c> would from
    /// the program's own folder, and throws away the story file it makes: for an editor,
    /// which shows them where they lie. The program's <c>!%</c> lines are followed, as
    /// <c>inform6</c> follows them, so it can choose its own virtual machine and library.
    /// A program using one of the Inform 6 libraries Quiddity includes (see
    /// <see cref="Inform6Libraries.Used"/>) finds its files after its own folder's, unless
    /// <paramref name="arguments"/> or the program's <c>!%</c> lines give an <c>include_path</c>.
    /// </summary>
    /// <param name="sourceFile">The program's main source file, such as <c>story.inf</c>.</param>
    /// <param name="arguments">
    /// Switches and path settings for <c>inform6</c>, before the source file, as on its command
    /// line: <c>-G</c>, say, or <c>+include_path=/path/to/library</c>. Relative paths are
    /// taken from the program's folder.
    /// </param>
    /// <param name="sourceText">
    /// The text of a source file, given its full path, to compile in place of the file, as an
    /// editor has it, unsaved; null to read the file. It is used for the main file and for
    /// every file it includes.
    /// </param>
    /// <param name="cancellationToken">Stops the compiler, which then throws <see cref="OperationCanceledException"/>.</param>
    /// <returns>
    /// What <c>inform6</c> printed, and its errors and warnings as <see cref="Problem"/>s, each
    /// with its file (as a full path) and line. They have no <see cref="Problem.Code"/>. Its
    /// <see cref="CompilationResult.Inform6Definitions"/> are the names the program defines.
    /// </returns>
    public CompilationResult CheckInform6(string sourceFile, IReadOnlyList<string>? arguments = null,
        Func<string, string?>? sourceText = null, CancellationToken cancellationToken = default) =>
        RunInform6(sourceFile, arguments, sourceText, null, cancellationToken);

    /// <summary>
    /// Compiles an Inform 6 program to a story file, as <c>inform6</c> would from the
    /// program's own folder, following its <c>!%</c> lines as <see cref="CheckInform6"/> does.
    /// The story file is written only if the program compiles without errors, and then
    /// where <c>inform6</c> writes it: unless <paramref name="storyFile"/> says otherwise,
    /// beside the program, named after it, with the extension of its virtual machine
    /// (<c>story.z5</c>, <c>story.z8</c> or <c>story.ulx</c>, say).
    /// </summary>
    /// <param name="sourceFile">The program's main source file, such as <c>story.inf</c>.</param>
    /// <param name="arguments">Switches and path settings for <c>inform6</c>, as for <see cref="CheckInform6"/>.</param>
    /// <param name="storyFile">Where to write the story file; null for where <c>inform6</c> would.</param>
    /// <param name="sourceText">The text of a source file to compile in place of the file, as for <see cref="CheckInform6"/>.</param>
    /// <param name="cancellationToken">Stops the compiler, which then throws <see cref="OperationCanceledException"/>.</param>
    /// <returns>
    /// As for <see cref="CheckInform6"/>, with the story file's contents in
    /// <see cref="BuildResult.StoryFile"/> and where it was written in
    /// <see cref="BuildResult.StoryFilePath"/>, if it was.
    /// </returns>
    public BuildResult BuildInform6(string sourceFile, IReadOnlyList<string>? arguments = null, string? storyFile = null,
        Func<string, string?>? sourceText = null, CancellationToken cancellationToken = default) =>
        (BuildResult)RunInform6(sourceFile, arguments, sourceText, storyFile ?? "", cancellationToken);

    /// <summary>
    /// The extension <c>inform6</c> gives the story files it names: <c>.z</c> and the
    /// Z-machine's version, or <c>.ulx</c> for Glulx.
    /// </summary>
    private static string? StoryExtension(byte[] story) =>
        story.Length >= 4 && story.AsSpan(0, 4).SequenceEqual("Glul"u8) ? ".ulx"
        : story.Length >= 64 && story[0] is >= 3 and <= 8 ? ".z" + story[0]
        : null;

    /// <summary>Runs Inform 6 on a program, keeping the story file it makes if <paramref name="keep"/> is given: "" for where inform6 would put it.</summary>
    private CompilationResult RunInform6(string sourceFile, IReadOnlyList<string>? arguments,
        Func<string, string?>? sourceText, string? keep, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrEmpty(sourceFile);
        var source = Path.GetFullPath(sourceFile);
        var scratch = Directory.CreateTempSubdirectory("quiddity-inform6-");
        try
        {
            using var output = new MemoryStream();
            var problems = new List<Problem>();
            Inform6Definitions? definitions = null;
            var compiler = new Inform6Compiler(output, output)
            {
                WorkingDirectory = Path.GetDirectoryName(source)!,
                Cancellation = cancellationToken,
                SourceText = sourceText,
                MessageIssued = message => problems.Add(ProblemOf(message)),
#pragma warning disable QUIDDITY001 // The library's own experimental records
                SymbolsDefined = (symbols, files) => definitions = new Inform6Definitions([.. symbols.Select(Inform6Definitions.Of)], files),
            };
            string[] args = [.. LibraryArguments(source, arguments, sourceText), .. arguments ?? [], source, Path.Combine(scratch.FullName, "story")];
            var code = IntestPrograms.OnThread(IntestPrograms.InProcessToolsStack, () => compiler.Run(args));
            // The Inform 6 Library can't be compiled for versions 3 and 4, but what Inform 6
            // says of it is a long list of errors in the library's files; so say why first
            if (problems.Any(p => p.Severity == ProblemSeverity.Problem) && compiler.ZMachineVersion is 3 or 4 &&
                LibraryUsed(source, sourceText) == Inform6Library.Standard)
                problems.Insert(0, new Problem(ProblemSeverity.Problem, null, StandardLibraryVersionProblem(compiler.ZMachineVersion.Value), []));
            var succeeded = code == 0 && !problems.Any(p => p.Severity == ProblemSeverity.Problem);
            if (keep is null)
            {
                return new CompilationResult
                {
                    Succeeded = succeeded,
                    ExitCode = code,
                    Output = Encoding.UTF8.GetString(output.ToArray()),
                    Problems = problems,
                    Inform6Definitions = definitions,
                };
            }
            var made = Path.Combine(scratch.FullName, "story");
            byte[]? story = succeeded && File.Exists(made) ? File.ReadAllBytes(made) : null;
            string? writtenTo = null;
            if (story is not null)
            {
                writtenTo = keep.Length > 0
                    ? Path.GetFullPath(keep)
                    : Path.Combine(Path.GetDirectoryName(source)!, Path.GetFileNameWithoutExtension(source) + StoryExtension(story));
                File.WriteAllBytes(writtenTo, story);
            }
            return new BuildResult
            {
                Succeeded = story is not null,
                ExitCode = code,
                Output = Encoding.UTF8.GetString(output.ToArray()),
                Problems = problems,
                Inform6Definitions = definitions,
#pragma warning restore QUIDDITY001
                StoryFile = story,
                StoryFilePath = writtenTo,
            };
        }
        finally
        {
            try
            {
                scratch.Delete(recursive: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // The story file is only thrown away
            }
        }
    }

    /// <summary>
    /// The include path that gives a program the library it uses, after its own folder: none
    /// if it uses none, or says where to find what it includes, or is given an include path.
    /// </summary>
    private IEnumerable<string> LibraryArguments(string source, IReadOnlyList<string>? arguments, Func<string, string?>? sourceText)
    {
        if (arguments?.Any(a => a.Contains("include_path", StringComparison.Ordinal)) == true) yield break;
        string text;
        try
        {
            text = sourceText?.Invoke(source) ?? File.ReadAllText(source);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            yield break; // Inform 6 reports it
        }
        if (Inform6Libraries.SetsIcl(text, "include_path") || Inform6Libraries.Used(text) is not { } library) yield break;
        var folder = Path.Combine(Options.Inform6LibrariesDirectory ?? Inform6Libraries.DefaultDirectory, Inform6Libraries.FolderName(library));
        // The program's own folder in full: Inform 6 puts a separator only after a path ending
        // in a letter or digit, so "." would not do
        static string Slashed(string path) => Path.GetFullPath(path).TrimEnd('/', '\\').Replace('\\', '/');
        if (!Directory.Exists(folder)) yield break;
        yield return $"+include_path={Slashed(Path.GetDirectoryName(source)!)},{Slashed(folder)}";

        // The Inform 6 Library's files are all lower case, but its language file is named by
        // language_name, which is English by default: lower case too, for systems that tell
        // the difference, unless the caller or program names a language
        if (library == Inform6Library.Standard &&
            arguments?.Any(a => a.Contains("language_name", StringComparison.Ordinal)) != true &&
            !Inform6Libraries.SetsIcl(text, "language_name"))
            yield return "+language_name=english";
    }

    /// <summary>The library Quiddity includes that a program uses, if any (see <see cref="Inform6Libraries.Used"/>).</summary>
    private static Inform6Library? LibraryUsed(string source, Func<string, string?>? sourceText)
    {
        try
        {
            return Inform6Libraries.Used(sourceText?.Invoke(source) ?? File.ReadAllText(source));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Why a program using the Inform 6 Library can't be compiled for an early Z-machine.</summary>
    internal static string StandardLibraryVersionProblem(int version) =>
        $"The Inform 6 Library needs version 5 or later of the Z-machine (or Glulx), but this program is compiled for version {version}. " +
        "Compile it for version 5 (-v5) or later, or for version 3, use PunyInform, which Quiddity also includes.";

    private static Problem ProblemOf(Inform6Message message)
    {
        var text = message.Kind switch
        {
            Inform6MessageKind.FatalError => "Fatal error: " + message.Text,
            Inform6MessageKind.CompilerError => "Compiler error: " + message.Text,
            _ => message.Text,
        };
        IReadOnlyList<ProblemLocation> at = message.File is { } file
            ? [new ProblemLocation(Path.GetFileName(file), file, message.Line)]
            : [];
        return new Problem(message.Kind == Inform6MessageKind.Warning ? ProblemSeverity.Warning : ProblemSeverity.Problem, null, text.Trim(), at);
    }
}
