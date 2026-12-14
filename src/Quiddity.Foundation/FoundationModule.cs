// Ported from inweb, foundation module: Chapter 1/Foundation Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// What a tool says about itself: upstream's <c>PROGRAM_NAME</c>, used in error
/// messages and help, and the bibliographic data which inweb writes into each
/// tool's <c>-version</c> text.
/// </summary>
public sealed record ToolIdentity(string ProgramName, string Title, string SemanticVersion, string VersionName, string BuildDate)
{
    /// <summary>An identity for code which is not a tool, such as tests.</summary>
    public static ToolIdentity Unnamed { get; } = new("quiddity", "quiddity", "", "", "");
}

/// <summary>
/// The foundation module's state for one run: what upstream keeps in global
/// variables. A <c>CompilationContext</c> owns one of these.
/// </summary>
public sealed class FoundationModule
{
    /// <summary>Starts the foundation, writing standard output and errors to the given streams.</summary>
    public FoundationModule(TextStream stdOut, TextStream stdErr, ToolIdentity? tool = null)
    {
        StdOut = stdOut;
        StdErr = stdErr;
        Writers.ErrorStream = stdErr;
        Tool = tool ?? ToolIdentity.Unnamed;
        Errors = new Errors(this);
        DebuggingLog = new DebuggingLog(this);

        Writers.RegisterWriter('f', Filenames.Writer);
        Writers.RegisterWriter('p', Pathnames.Writer);
        Writers.RegisterWriter('v', VersionNumbers.Writer);
        Writers.RegisterWriter('S', Streams.Writer);
        Writers.RegisterLogger('a', (stream, data) => Tries.LogAvinue(this, stream, (MatchAvinue?)data));

        var home = Platform.GetEnv("HOME");
        if (home is not null)
        {
            HomePath = Pathnames.FromText(Str.NewFromWideString(home));
            if (HomePath is not null) HomePath.KnownToExist = true;
        }

        DebuggingLog.DeclareAspect(DebuggingLog.DebuggingLogInclusionsDA, "debugging log inclusions", false, false);
        DebuggingLog.DeclareAspect(DebuggingLog.ShellUsageDA, "shell usage", false, false);
        DebuggingLog.DeclareAspect(DebuggingLog.MemoryUsageDA, "memory usage", false, false);
        DebuggingLog.DeclareAspect(DebuggingLog.TextFilesDA, "text files", false, false);

        CommandLine = new CommandLine(this);
    }

    /// <summary>
    /// Starts the foundation for a tool run from the console. Any <c>-locale</c>
    /// switch in <paramref name="args"/> is applied first, since it decides the
    /// encoding of the console streams.
    /// </summary>
    public static FoundationModule ForConsole(ToolIdentity tool, IReadOnlyList<string> args)
    {
        var locales = new Locales();
        for (var i = 0; i < args.Count - 1; i++)
            if (args[i] == "-locale") locales.SetLocales(args[i + 1]);
        var encoding = locales.Get(Locales.ConsoleLocale);
        var f = new FoundationModule(
            Streams.OverStream(Console.OpenStandardOutput(), encoding, ownsStream: false),
            Streams.OverStream(Console.OpenStandardError(), encoding, ownsStream: false),
            tool);
        CommandLine.SetLocale(f, args);
        return f;
    }

    public ToolIdentity Tool { get; }

    /// <summary>The program's name, as used in error messages (upstream's <c>PROGRAM_NAME</c>).</summary>
    public string ProgramName => Tool.ProgramName;

    /// <summary>
    /// The platform name used to choose platform-specific resources (upstream's
    /// <c>PLATFORM_STRING</c>). This is the host by default; parity tests set it to
    /// <c>linux</c>, the platform of the reference build.
    /// </summary>
    public string PlatformName { get; set; } = Platform.HostName;

    /// <summary>The table of format escapes, used by all formatted output.</summary>
    public Writers Writers { get; } = new();

    /// <summary>The registry of objects in creation order.</summary>
    public Memory Memory { get; } = new();

    public Errors Errors { get; }

    public DebuggingLog DebuggingLog { get; }

    public Locales Locales { get; } = new();

    public CommandLine CommandLine { get; }

    public Time Time { get; } = new();

    private Markdown? markdown;

    /// <summary>The Markdown parser and renderer, with its variations; created when first used.</summary>
    public Markdown Markdown => markdown ??= new Markdown(this);

    private Html? html;

    /// <summary>Utilities for writing HTML; created when first used.</summary>
    public Html Html => html ??= new Html(this);

    private Shell? shell;

    /// <summary>Building and running shell commands; created when first used.</summary>
    public Shell Shell => shell ??= new Shell(this);

    private Epub? epub;

    /// <summary>Construction of ePub ebooks; created when first used.</summary>
    public Epub Epub => epub ??= new Epub(this);

    private LicenceData? licenceData;

    /// <summary>The standard SPDX licences, by identifier; created when first used.</summary>
    public LicenceData LicenceData => licenceData ??= new LicenceData();

    /// <summary>Standard output (upstream's <c>STDOUT</c>).</summary>
    public TextStream StdOut { get; }

    /// <summary>Standard error (upstream's <c>STDERR</c>).</summary>
    public TextStream StdErr { get; }

    /// <summary>The debugging log (upstream's <c>DL</c>), or null while no log is open.</summary>
    public TextStream? DebugLog { get; set; }

    // ------------------------------------------------------------------------
    // Locations

    /// <summary>
    /// The directory a relative path is taken from when the file system is used, or null
    /// (the default) for the process's current directory. Paths keep the form they were
    /// given in, since that can reach the output, and are resolved against this only when
    /// a file or directory is used: so runs sharing a process can each have their own.
    /// </summary>
    public string? WorkingDirectory { get; set; }

    // Cancellation

    /// <summary>
    /// Quiddity's own: the token which cancels this run, for a program that compiles
    /// within itself (upstream's tools always run to the end). The tools check it at points
    /// where stopping leaves nothing half-made in memory that anything else will use, and
    /// pass it to the tools they run.
    /// </summary>
    public CancellationToken Cancellation { get; set; }

    /// <summary>Throws <see cref="OperationCanceledException"/> if this run has been cancelled.</summary>
    public void ThrowIfCancelled() => Cancellation.ThrowIfCancellationRequested();

    /// <summary>
    /// The path to give the host's file system for <paramref name="path"/>: resolved
    /// against <see cref="WorkingDirectory"/> if it is relative. An empty path stays empty,
    /// naming nothing, as for C's <c>fopen</c>.
    /// </summary>
    public string HostPath(string path)
    {
        if (WorkingDirectory is null || path.Length == 0 || Path.IsPathFullyQualified(path)) return path;
        return Path.IsPathRooted(path) ? Path.GetFullPath(path, WorkingDirectory) : Path.Combine(WorkingDirectory, path);
    }

    /// <summary>The path to give the host's file system for a file.</summary>
    public string HostPath(Filename file) => HostPath(file.ToString());

    /// <summary>The path to give the host's file system for a directory.</summary>
    public string HostPath(Pathname? p) => HostPath(Pathnames.ToText(p).ToString());

    /// <summary>The user's home directory, from the <c>HOME</c> environment variable.</summary>
    public Pathname? HomePath { get; }

    /// <summary>Set by the <c>-at</c> switch, or by the tool, to say where it is installed.</summary>
    public Pathname? InstallationPathOverride { get; set; }

    /// <summary>
    /// Where the tool is installed: as set by <c>-at</c>; else the directory holding the
    /// executable (or its parent, if that directory is called <c>Tangled</c>); else the
    /// directory in the environment variable <paramref name="variable"/>; else
    /// <paramref name="defaultPath"/>. The answer is remembered.
    /// </summary>
    public Pathname? InstallationPath(string? variable, TextStream? defaultPath)
    {
        if (InstallationPathOverride is not null) return InstallationPathOverride;
        var where = Platform.WhereAmI();
        if (!string.IsNullOrEmpty(where))
        {
            var p = Filenames.Up(Filenames.FromText(Str.NewFromWideString(where)));
            if (p is not null && Str.EqWideString(p.Intermediate, "Tangled")) p = p.PathnameOfParent;
            InstallationPathOverride = p;
            return p;
        }
        InstallationPathOverride = InstallationPathOf(variable, defaultPath);
        return InstallationPathOverride;
    }

    /// <summary>Set by the tool to say where the literate programming resources are (upstream's <c>path_to_LP_resources</c>).</summary>
    public Pathname? PathToLPResourcesOverride { get; private set; }

    private bool pathToLPResourcesSet;

    public void SetPathToLPResources(Pathname? p)
    {
        PathToLPResourcesOverride = p;
        pathToLPResourcesSet = true;
    }

    /// <summary>
    /// Where the literate programming resources are: the directory in the environment
    /// variable <c>LITERATE_PROGRAMMING_RESOURCES_PATH</c>; else as set by the tool; else
    /// the installation path. Not knowing is an internal error.
    /// </summary>
    public Pathname? PathToLPResources()
    {
        var value = Platform.GetEnv("LITERATE_PROGRAMMING_RESOURCES_PATH");
        if (!string.IsNullOrEmpty(value)) return Pathnames.FromText(Str.NewFromWideString(value));
        if (pathToLPResourcesSet) return PathToLPResourcesOverride;
        if (InstallationPathOverride is not null) return InstallationPathOverride;
        return InternalErrorException.Raise<Pathname?>("unable to locate literate programming resources", "inweb/foundation-module/Chapter 3/Pathnames.w", 118);
    }

    /// <summary>
    /// Where inweb is installed: the directory in the environment variable
    /// <c>INWEB_PATH</c>, or else <c>../../inweb</c> from the installation path. (Upstream's
    /// inweb itself knows its own location instead; Quiddity is never inweb.)
    /// </summary>
    public Pathname PathToInweb()
    {
        var p = InstallationPathOf("INWEB_PATH", null);
        if (p is not null) return p;
        p = Pathnames.Down(InstallationPathOverride, Str.Literal(".."));
        p = Pathnames.Down(p, Str.Literal(".."));
        return Pathnames.Down(p, Str.Literal("inweb"));
    }

    public Pathname PathToInwebPatterns() => Pathnames.Down(PathToInweb(), Str.Literal("Patterns"));

    public Pathname PathToInwebMaterials() => Pathnames.Down(PathToInweb(), Str.Literal("Materials"));

    public static Pathname? InstallationPathOf(string? variable, TextStream? defaultPath)
    {
        if (variable is not null)
        {
            var value = Platform.GetEnv(variable);
            if (!string.IsNullOrEmpty(value)) return Pathnames.FromText(Str.NewFromWideString(value));
        }
        return defaultPath is null ? null : Pathnames.FromText(defaultPath);
    }

    // ------------------------------------------------------------------------
    // Formatted output

    /// <summary>Formatted output to a stream (upstream's <c>WRITE_TO</c>).</summary>
    public void WriteTo(TextStream? stream, string format, params ReadOnlySpan<object?> args) =>
        Writers.Printf(stream, format, args);

    /// <summary>Formatted output to standard output (upstream's <c>PRINT</c>).</summary>
    public void Print(string format, params ReadOnlySpan<object?> args) => Writers.Printf(StdOut, format, args);

    /// <summary>Formatted output to the debugging log, if one is open (upstream's <c>LOG</c>).</summary>
    public void Log(string format, params ReadOnlySpan<object?> args) => Writers.Printf(DebugLog, format, args);

    /// <summary>Formatted output to the debugging log if the aspect is switched on (upstream's <c>LOGIF</c>).</summary>
    public void LogIf(int aspect, string format, params ReadOnlySpan<object?> args)
    {
        if (DebuggingLog.AspectSwitchedOn(aspect)) Writers.Printf(DebugLog, format, args);
    }

    /// <summary>Ends the run normally: closes the debugging log and flushes the console streams.</summary>
    public void End()
    {
        DebuggingLog.Close();
        Streams.Flush(StdOut);
        Streams.Flush(StdErr);
        CloseOpenedFiles();
    }

    // Open files

    /// <summary>
    /// The files this run has opened which may still be open. A C program's are closed when
    /// it exits; here a run's are closed at its <see cref="End"/>, so that one which stops
    /// early, with an error or by being cancelled, leaves no file open (which on Windows
    /// would stop the file, or its directory, from being deleted).
    /// </summary>
    private readonly List<WeakReference<FileStream>> openedFiles = [];

    private int openedFilesLimit = 256;

    /// <summary>Notes a file this run has opened, returning it.</summary>
    [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(stream))]
    internal FileStream? Opened(FileStream? stream)
    {
        if (stream is null) return null;
        lock (openedFiles)
        {
            if (openedFiles.Count >= openedFilesLimit)
            {
                openedFiles.RemoveAll(w => !w.TryGetTarget(out var s) || !(s.CanRead || s.CanWrite));
                openedFilesLimit = Math.Max(256, 2 * openedFiles.Count);
            }
            openedFiles.Add(new WeakReference<FileStream>(stream));
        }
        return stream;
    }

    /// <summary>
    /// Quiddity's own: closes every file this run opened which is still open, as a C
    /// program's exit does. <see cref="End"/> does this; a tool which never calls it, or a
    /// program running one within itself, can call this when the run is over.
    /// </summary>
    public void CloseOpenedFiles()
    {
        lock (openedFiles)
        {
            foreach (var w in openedFiles)
                if (w.TryGetTarget(out var s)) s.Dispose();
            openedFiles.Clear();
        }
    }

    /// <summary>
    /// The exit code for an exception which ended a run: a fatal error's own code, or
    /// for an internal error, the code after reporting it as upstream does.
    /// </summary>
    public int ExitCodeFor(Exception e)
    {
        switch (e)
        {
            case FatalErrorException fatal:
                return fatal.ExitCode;
            case InternalErrorException internalError:
                try
                {
                    Errors.InternalError(internalError.Message, internalError.File, internalError.Line);
                }
                catch (FatalErrorException fatal)
                {
                    return fatal.ExitCode;
                }
                return 1;
            default:
                throw e;
        }
    }
}
