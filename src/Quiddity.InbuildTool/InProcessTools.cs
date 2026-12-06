// Running the other tools of the chain within inbuild, for its port (inbuild: Chapter 1/Main.w).
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Runtime.ExceptionServices;
using System.Text;
using Quiddity.Cli;
using Quiddity.Foundation;
using Quiddity.Inform6;
using Quiddity.Supervisor;

namespace Quiddity.InbuildTool;

/// <summary>
/// Runs the commands which <c>inbuild -build</c> issues for the other tools of the chain
/// (<c>inform7</c>, <c>inter</c>, <c>inform6</c> and <c>inblorb</c>) as in-process runs of
/// Quiddity's ports of them, in place of the shell. Upstream finds the tools' executables
/// through <c>-tools</c>, or else in its own build layout; Quiddity's tools carry other
/// names, so without <c>-tools</c> they are run here instead. The commands are printed
/// exactly as upstream prints them, and each tool writes to inbuild's own streams. A
/// command for any other program goes to the shell executor this replaces.
/// </summary>
public sealed class InProcessTools
{
    /// <summary>The stack size of the thread an Inform 6 run is made on: its parsing is recursive.</summary>
    public const int Inform6StackSize = 256 * 1024 * 1024;

    private readonly FoundationModule f;
    private readonly Func<string, int> fallback;
    private readonly Dictionary<string, string> tools = new(StringComparer.Ordinal);

    /// <summary>Called on the foundation of each run of <c>inform7</c>, <c>inter</c> or <c>inblorb</c> before it starts.</summary>
    public Action<FoundationModule>? PrepareFoundation { get; set; }

    /// <summary>Called on each compilation of <c>inform7</c> before it starts.</summary>
    public Action<Quiddity.Compiler.CompilerModule>? PrepareCompiler { get; set; }

    /// <summary>Called on each Inform 6 compiler before it runs.</summary>
    public Action<Inform6Compiler>? PrepareInform6 { get; set; }

    /// <summary>
    /// Called after each run of a tool with its name (<c>inform7</c>, <c>inter</c>,
    /// <c>inform6</c> or <c>inblorb</c>) and exit code. As upstream's, inbuild itself
    /// reports success even when a tool fails.
    /// </summary>
    public Action<string, int>? Completed { get; set; }

    /// <summary>Called before each run of a tool with its name, as for <see cref="Completed"/>, and its arguments.</summary>
    public Action<string, IReadOnlyList<string>>? Starting { get; set; }

    /// <summary>
    /// Takes over <paramref name="f"/>'s shell executor for the tools at the locations in
    /// <paramref name="BM"/>.
    /// </summary>
    public InProcessTools(FoundationModule f, BuildMethodology BM)
    {
        this.f = f;
        fallback = f.Shell.Executor;
        tools[Text(BM.ToInform7)] = "inform7";
        tools[Text(BM.ToInter)] = "inter";
        tools[Text(BM.ToInform6)] = "inform6";
        tools[Text(BM.ToInblorb)] = "inblorb";
        f.Shell.Executor = Execute;
    }

    private static string Text(Filename F)
    {
        var t = Str.New();
        Filenames.WriteTo(t, F);
        return t.ToString();
    }

    /// <summary>Runs a command, returning its exit code, as the shell executor does.</summary>
    public int Execute(string command)
    {
        var words = Words(command, f.Shell.CommandQuoteCharacter);
        if (words.Count == 0 || !tools.TryGetValue(words[0], out var tool)) return fallback(command);
        var args = words.GetRange(1, words.Count - 1);
        Streams.Flush(f.StdOut);
        Streams.Flush(f.StdErr);
        Starting?.Invoke(tool, args);
        int code = tool switch
        {
            "inform7" => InformTool.Run(Foundation(InformTool.Identity), args, configure: PrepareCompiler),
            "inter" => RunClosingFiles(InterTool.InterTool.Identity, g => InterTool.InterTool.Run(g, args, InterInstallation())),
            "inblorb" => RunClosingFiles(InblorbTool.InblorbTool.Identity, g => InblorbTool.InblorbTool.Run(g, args)),
            _ => RunInform6(args),
        };
        Streams.Flush(f.StdOut);
        Streams.Flush(f.StdErr);
        Completed?.Invoke(tool, code);
        return code;
    }

    /// <summary>
    /// Where inter, run here, finds its own pipelines (for <c>-build-kit</c>): the
    /// <c>Pipelines</c> directory installed beside the program, if there is one. That is
    /// the program's own directory, which upstream's way of finding it, through the running
    /// executable, misses when the program is a library's host, or is run by <c>dotnet</c>.
    /// Otherwise null, and inter looks as upstream's does.
    /// </summary>
    private static Pathname? InterInstallation()
    {
        var directory = Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory);
        if (!Directory.Exists(Path.Combine(directory, "Pipelines"))) return null;
        return Pathnames.FromText(Str.NewFromWideString(directory.Replace('\\', '/')));
    }

    /// <summary>A run of a tool which, however it ends, leaves none of its files open.</summary>
    private int RunClosingFiles(ToolIdentity identity, Func<FoundationModule, int> run)
    {
        var g = Foundation(identity);
        try
        {
            return run(g);
        }
        finally
        {
            g.CloseOpenedFiles();
        }
    }

    /// <summary>A foundation for a run of a tool, writing to inbuild's streams.</summary>
    private FoundationModule Foundation(ToolIdentity identity)
    {
        var g = new FoundationModule(f.StdOut, f.StdErr, identity)
        {
            PlatformName = f.PlatformName,
            WorkingDirectory = f.WorkingDirectory,
            Cancellation = f.Cancellation,
        };
        g.Shell.CommandQuoteCharacter = f.Shell.CommandQuoteCharacter;
        PrepareFoundation?.Invoke(g);
        return g;
    }

    private int RunInform6(List<string> args)
    {
        // Quiddity: Inform 6's debugging information (gameinfo.dbg, written with -k) goes
        // beside the story file, in the project's Build folder, not the working directory
        // (if the path is within Inform 6's limit on paths, as it almost always is)
        if (args.Count >= 2 && Path.GetDirectoryName(args[^1]) is { Length: > 0 } build)
        {
            var debugging = build.Replace('\\', '/') + "/gameinfo.dbg";
            if (Encoding.UTF8.GetByteCount(debugging) < Inform6Compiler.PATHLEN - 1)
                args.Insert(1, "+debugging_name=" + debugging);
        }
        var code = 0;
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var stdout = new TextStreamSink(f.StdOut);
                using var stderr = new TextStreamSink(f.StdErr);
                var compiler = new Inform6Compiler(stdout, stderr);
                if (f.WorkingDirectory is not null) compiler.WorkingDirectory = f.WorkingDirectory;
                compiler.Cancellation = f.Cancellation;
                PrepareInform6?.Invoke(compiler);
                code = compiler.Run(args);
            }
            catch (Exception e)
            {
                failure = ExceptionDispatchInfo.Capture(e);
            }
        }, Inform6StackSize);
        thread.Start();
        thread.Join();
        failure?.Throw();
        return code;
    }

    /// <summary>
    /// The words of a command as the shell would split them: separated by spaces, except
    /// within quotation marks, inside which a backslash makes a quotation mark literal (the
    /// inverse of <see cref="Shell.QuoteText(TextStream?, TextStream?, uint)"/>).
    /// </summary>
    public static List<string> Words(string command, uint quote)
    {
        var words = new List<string>();
        var word = new StringBuilder();
        bool inWord = false, quoted = false;
        for (var i = 0; i < command.Length; i++)
        {
            var c = command[i];
            if (quoted)
            {
                if (c == '\\' && i + 1 < command.Length && command[i + 1] == quote) word.Append(command[++i]);
                else if (c == quote) quoted = false;
                else word.Append(c);
            }
            else if (c == quote)
            {
                quoted = true;
                inWord = true;
            }
            else if (c == ' ')
            {
                if (inWord) words.Add(word.ToString());
                word.Clear();
                inWord = false;
            }
            else
            {
                word.Append(c);
                inWord = true;
            }
        }
        if (inWord) words.Add(word.ToString());
        return words;
    }

    /// <summary>
    /// The bytes Inform 6 writes, passed on to a text stream a line at a time, decoded as
    /// UTF-8 (leniently, as text files are read).
    /// </summary>
    private sealed class TextStreamSink(TextStream stream) : Stream
    {
        private readonly MemoryStream pending = new();

        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));

        public override void Write(ReadOnlySpan<byte> buffer)
        {
            foreach (var b in buffer)
            {
                pending.WriteByte(b);
                if (b == '\n') Pass();
            }
        }

        public override void WriteByte(byte value) => Write([value]);

        public override void Flush() => Pass();

        private void Pass()
        {
            if (pending.Length == 0) return;
            Streams.WriteUtf8String(stream, pending.GetBuffer().AsSpan(0, (int)pending.Length));
            pending.SetLength(0);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) Pass();
            base.Dispose(disposing);
        }

        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
    }
}
