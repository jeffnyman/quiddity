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
        Func<string, string?>? sourceText = null, CancellationToken cancellationToken = default)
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
            string[] args = [.. arguments ?? [], source, Path.Combine(scratch.FullName, "story")];
            var code = IntestPrograms.OnThread(IntestPrograms.InProcessToolsStack, () => compiler.Run(args));
            return new CompilationResult
            {
                Succeeded = code == 0 && !problems.Any(p => p.Severity == ProblemSeverity.Problem),
                ExitCode = code,
                Output = Encoding.UTF8.GetString(output.ToArray()),
                Problems = problems,
                Inform6Definitions = definitions,
#pragma warning restore QUIDDITY001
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
