// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Security.Cryptography;
using System.Text;

namespace Quiddity;

/// <summary>
/// A story being played by Quiddity's interpreter, Ephemeris, as an IDE's play pane, a
/// Skein or a test plays it. The story runs on a thread of its own, and stops whenever it
/// waits for input: <see cref="RunAsync"/> runs it to the next such pause, which carries
/// what it did on the way (text printed, windows arranged and so on, as
/// <see cref="SessionEvent"/>s) and the input it now waits for. One of those requests is
/// answered (<see cref="SendLine(string, int?)"/>, <see cref="SendKey(int, int?)"/>,
/// <see cref="SendTimer"/> and the rest), and <see cref="RunAsync"/> is called again.
/// </summary>
/// <remarks>
/// <para>
/// Answering input the story did not ask for, answering twice, or running the story while
/// it waits for an answer, throws <see cref="InvalidOperationException"/>, so that a
/// session cannot be driven wrongly without notice. A session may be used from any
/// thread, but one call at a time is what makes sense of it.
/// </para>
/// <para>
/// Disposing of the session stops the story, wherever it is. A session holds the story's
/// whole state, so that a pause is also the place where a snapshot of it could be taken
/// and later restored.
/// </para>
/// </remarks>
public sealed class PlaySession : IDisposable
{
    private enum State
    {
        NotStarted,
        Running,
        AwaitingInput,
        Suspended,
        Ended,
    }

    private readonly Lock gate = new();
    private readonly SemaphoreSlim resume = new(0);
    private readonly long budget;
    private List<SessionEvent> events = [];
    private ISessionEngine? engine;
    private Thread? thread;
    private State state = State.NotStarted;
    private bool disposed;
    private volatile bool stopping;
    private volatile bool cancelRequested;
    private long activeRun;
    private long runs;
    private TaskCompletionSource<SessionPause>? running;
    private CancellationToken runToken;
    private IReadOnlyList<InputRequest> pending = [];
    private TimeSpan? timer;
    private SessionAnswer? answer;
    private SessionPause? lastPause;
    private long budgetUsed;
    private int? mainWindow;
    private readonly Dictionary<int, WindowKind> openWindows = [];
    private readonly HashSet<int> channels = [];
    private readonly byte[] file;

    /// <summary>The answers the story has taken so far, in order: what a snapshot replays.</summary>
    private readonly List<SessionAnswer> history = [];

    private PlaySession(byte[] bytes, StoryFile story, PlayOptions options)
    {
        file = bytes;
        Format = story.Format;
        Story = story.Executable;
        if (story.Blorb is { } blorb) Blorb = blorb;
        Options = options;
        budget = options.InstructionBudget ?? 0;
    }

    /// <summary>
    /// Opens a session for a story file, ready to <see cref="RunAsync"/>: a Glulx
    /// (<c>.ulx</c>) or Z-machine (<c>.z3</c>, <c>.z5</c>, <c>.z8</c>) story, or one wrapped in a Blorb
    /// (<c>.gblorb</c>, <c>.zblorb</c>), whose pictures and sounds the story then has.
    /// </summary>
    /// <param name="story">The story file.</param>
    /// <param name="options">How to play it, or null for the defaults.</param>
    /// <exception cref="InvalidDataException">The bytes are not a story file.</exception>
    /// <exception cref="NotSupportedException">The story is for a version of the Z-machine other than 3, 5 or 8.</exception>
    public static PlaySession Open(byte[] story, PlayOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(story);
        options ??= new PlayOptions();
        ArgumentOutOfRangeException.ThrowIfLessThan(options.Width, 1, nameof(options));
        ArgumentOutOfRangeException.ThrowIfLessThan(options.Height, 1, nameof(options));
        ArgumentOutOfRangeException.ThrowIfLessThan(options.CellWidth, 1, nameof(options));
        ArgumentOutOfRangeException.ThrowIfLessThan(options.CellHeight, 1, nameof(options));
        if (options.InstructionBudget is < 1)
            throw new ArgumentOutOfRangeException(nameof(options), "The instruction budget must be at least 1.");

        var file = StoryFile.Read(story);
        // A session is seeded even when no seed is given, so that it plays the same way when
        // a snapshot replays it; a Glulx story given a fixed time is seeded from that instead
        if (options.RandomSeed is null && !(file.Format == StoryFormat.Glulx && options.FixedTime is not null))
            options = options with { RandomSeed = RandomNumberGenerator.GetInt32(2, int.MaxValue) };
        var session = new PlaySession(story, file, options);
        session.engine = file.Format switch
        {
            StoryFormat.ZMachine => new ZMachineEngine(session, file.Executable, options),
            _ => new GlulxEngine(session, file.Blorb ?? file.Executable, options),
        };
        return session;
    }

    /// <summary>
    /// Opens a session for what a build made: its Blorb, if it was for release, and
    /// otherwise its story file.
    /// </summary>
    /// <param name="build">The build.</param>
    /// <param name="options">How to play it, or null for the defaults.</param>
    /// <exception cref="ArgumentException">The build made no story file.</exception>
    public static PlaySession Open(BuildResult build, PlayOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(build);
        var story = build.Blorb ?? build.StoryFile
            ?? throw new ArgumentException("The build made no story file.", nameof(build));
        return Open(story, options);
    }

    /// <summary>
    /// Opens a session for a story file on disk, as <see cref="Open(byte[], PlayOptions?)"/>
    /// does. A story built in a project but not released (<c>Build/output.ulx</c> in an
    /// <c>.inform</c> folder, say) is played with the pictures and sounds the project's
    /// <c>manifest.plist</c> lists from its materials folder, bound into a Blorb as a release
    /// would bind them, as the Inform apps play such a story.
    /// </summary>
    /// <param name="path">The story file.</param>
    /// <param name="options">How to play it, or null for the defaults.</param>
    /// <exception cref="InvalidDataException">The file is not a story file.</exception>
    /// <exception cref="NotSupportedException">The story is for a version of the Z-machine other than 3, 5 or 8.</exception>
    public static PlaySession OpenFile(string path, PlayOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(path);
        var bytes = File.ReadAllBytes(path);
        var build = Path.GetDirectoryName(Path.GetFullPath(path));
        var project = build is null ? null : Path.GetDirectoryName(build);
        if (project is not null && Path.GetFileName(build) == "Build"
            && project.EndsWith(".inform", StringComparison.OrdinalIgnoreCase)
            && File.Exists(Path.Combine(project, "manifest.plist")))
        {
            var file = StoryFile.Read(bytes);
            if (file.Blorb is null)
            {
                var materials = project[..^".inform".Length] + ".materials";
                var resources = StoryFile.ManifestResources(File.ReadAllText(Path.Combine(project, "manifest.plist")), materials)
                    .Where(r => File.Exists(r.Path))
                    .Select(r => (r.Kind, r.Number, File.ReadAllBytes(r.Path)))
                    .ToList();
                if (resources.Count > 0) bytes = StoryFile.Bind(file.Executable, file.Format, resources);
            }
        }
        return Open(bytes, options);
    }

    /// <summary>
    /// A picture or sound of the story's Blorb, for the host to show or play, as
    /// <see cref="ImageDrawn"/> and <see cref="SoundPlayed"/> name them; or null if the story
    /// came in no Blorb, or its Blorb has no such resource.
    /// </summary>
    /// <param name="kind">Whether it is a picture or a sound.</param>
    /// <param name="number">Its resource number.</param>
    public StoryResource? GetResource(ResourceKind kind, int number) =>
        Blorb is { } blorb ? StoryFile.Resource(blorb.Span, kind, number) : null;

    /// <summary>The virtual machine the story is for.</summary>
    public StoryFormat Format { get; }

    /// <summary>The story file itself, taken out of its Blorb if it was in one.</summary>
    public ReadOnlyMemory<byte> Story { get; }

    /// <summary>The Blorb the story came in, with its pictures and sounds, if it came in one.</summary>
    public ReadOnlyMemory<byte>? Blorb { get; }

    /// <summary>How the story is played.</summary>
    public PlayOptions Options { get; }

    /// <summary>Whether the story has ended.</summary>
    public bool HasEnded
    {
        get
        {
            lock (gate) return state == State.Ended;
        }
    }

    /// <summary>The last pause <see cref="RunAsync"/> returned, if it has returned one.</summary>
    public SessionPause? LastPause
    {
        get
        {
            lock (gate) return lastPause;
        }
    }

    /// <summary>
    /// Runs the story, from its beginning the first time, until it waits for input, ends,
    /// or exceeds <see cref="PlayOptions.InstructionBudget"/>. If the story is waiting for
    /// input, one of its requests must have been answered first.
    /// </summary>
    /// <param name="cancellationToken">
    /// Stops the story where it is, as soon as it can, and the task is then cancelled. What
    /// it did meanwhile is not lost: it comes with the next pause, and another call to
    /// <see cref="RunAsync"/> runs it on from where it stopped.
    /// </param>
    /// <exception cref="InvalidOperationException">
    /// The story is already running, has ended, or is waiting for input not yet answered.
    /// </exception>
    public Task<SessionPause> RunAsync(CancellationToken cancellationToken = default)
    {
        Task<SessionPause> task;
        long id;
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            switch (state)
            {
                case State.Running:
                    throw new InvalidOperationException("The story is already running: wait for the pause it is running to.");
                case State.Ended:
                    throw new InvalidOperationException("The story has ended.");
                case State.AwaitingInput when answer is null:
                    throw new InvalidOperationException(
                        "The story is waiting for input: answer one of the requests of the last pause before running it.");
            }
            if (cancellationToken.IsCancellationRequested) return Task.FromCanceled<SessionPause>(cancellationToken);

            var completion = new TaskCompletionSource<SessionPause>(TaskCreationOptions.RunContinuationsAsynchronously);
            running = completion;
            runToken = cancellationToken;
            id = activeRun = ++runs;
            task = completion.Task;
            state = State.Running;
            if (thread is null)
            {
                thread = new Thread(Play, 16 * 1024 * 1024) { IsBackground = true, Name = "Quiddity story" };
                thread.Start();
            }
            else
            {
                resume.Release();
            }
        }

        if (cancellationToken.CanBeCanceled)
        {
            var registration = cancellationToken.Register(() =>
            {
                lock (gate)
                    if (activeRun == id) cancelRequested = true;
            });
            task.ContinueWith(_ => registration.Dispose(), CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        }
        return task;
    }

    /// <summary>Answers a request for a line of text, which the story then echoes.</summary>
    /// <param name="text">The line, without a newline: the whole of it, including any <see cref="LineRequest.InitialText"/>.</param>
    /// <param name="window">The window it was typed into; needed only if lines are requested in more than one.</param>
    /// <exception cref="InvalidOperationException">No line is requested, or the pause has already been answered.</exception>
    public void SendLine(string text, int? window = null)
    {
        ArgumentNullException.ThrowIfNull(text);
        lock (gate)
        {
            EnsureAwaitingInput();
            answer = new LineAnswer(Find<LineRequest>(window, r => r.Window, "a line"), text, null);
        }
    }

    /// <summary>
    /// Answers a request for a line of text, ended by a key other than Return which the
    /// request allows (<see cref="LineRequest.Terminators"/>), such as a function key.
    /// </summary>
    /// <param name="text">The line, as for <see cref="SendLine(string, int?)"/>.</param>
    /// <param name="terminator">The key that ended it.</param>
    /// <param name="window">The window it was typed into; needed only if lines are requested in more than one.</param>
    /// <exception cref="InvalidOperationException">
    /// No line is requested, the request does not allow the key to end it, or the pause has
    /// already been answered.
    /// </exception>
    public void SendLine(string text, SpecialKey terminator, int? window = null)
    {
        ArgumentNullException.ThrowIfNull(text);
        lock (gate)
        {
            EnsureAwaitingInput();
            var request = Find<LineRequest>(window, r => r.Window, "a line");
            if (terminator != SpecialKey.Return && !request.Terminators.Contains(terminator))
                throw new InvalidOperationException($"The line requested cannot be ended by {terminator}.");
            answer = new LineAnswer(request, text, terminator == SpecialKey.Return ? null : terminator);
        }
    }

    /// <summary>Answers a request for a key with a character.</summary>
    /// <param name="character">The character, as a Unicode code point.</param>
    /// <param name="window">The window it was pressed in; needed only if keys are requested in more than one.</param>
    /// <exception cref="InvalidOperationException">No key is requested, or the pause has already been answered.</exception>
    public void SendKey(int character, int? window = null)
    {
        if (!System.Text.Rune.IsValid(character))
            throw new ArgumentOutOfRangeException(nameof(character), character, "Not a Unicode character.");
        lock (gate)
        {
            EnsureAwaitingInput();
            answer = new KeyAnswer(Find<KeyRequest>(window, r => r.Window, "a key"), character, null);
        }
    }

    /// <summary>Answers a request for a key with one which is not a character.</summary>
    /// <param name="key">The key.</param>
    /// <param name="window">The window it was pressed in; needed only if keys are requested in more than one.</param>
    /// <exception cref="InvalidOperationException">No key is requested, or the pause has already been answered.</exception>
    public void SendKey(SpecialKey key, int? window = null)
    {
        if (!Enum.IsDefined(key)) throw new ArgumentOutOfRangeException(nameof(key), key, "Not a key.");
        lock (gate)
        {
            EnsureAwaitingInput();
            answer = new KeyAnswer(Find<KeyRequest>(window, r => r.Window, "a key"), null, key);
        }
    }

    /// <summary>
    /// Tells the story that the interval of its timer (<see cref="SessionPause.Timer"/>) has
    /// passed. The story may go on waiting for the same input, or stop waiting for it.
    /// </summary>
    /// <param name="typedSoFar">
    /// The line the player has typed so far, if a line is requested, which the story is
    /// given if it stops waiting for it.
    /// </param>
    /// <exception cref="InvalidOperationException">No timer is running, or the pause has already been answered.</exception>
    public void SendTimer(string? typedSoFar = null)
    {
        lock (gate)
        {
            EnsureAwaitingInput();
            if (timer is null) throw new InvalidOperationException("The story has no timer running.");
            answer = new TimerAnswer(typedSoFar);
        }
    }

    /// <summary>Answers a request for a hyperlink.</summary>
    /// <param name="window">The window the hyperlink was chosen in.</param>
    /// <param name="link">The hyperlink, as <see cref="TextPrinted.Hyperlink"/> gave it.</param>
    /// <exception cref="InvalidOperationException">No hyperlink is requested in the window, or the pause has already been answered.</exception>
    public void SendHyperlink(int window, int link)
    {
        ArgumentOutOfRangeException.ThrowIfZero(link);
        lock (gate)
        {
            EnsureAwaitingInput();
            answer = new HyperlinkAnswer(Find<HyperlinkRequest>(window, r => r.Window, "a hyperlink"), link);
        }
    }

    /// <summary>Answers a request for a click.</summary>
    /// <param name="window">The window clicked in.</param>
    /// <param name="x">Where, from the window's left edge: a column in a grid, a pixel in a graphics window.</param>
    /// <param name="y">Where, from the window's top edge.</param>
    /// <exception cref="InvalidOperationException">No click is requested in the window, or the pause has already been answered.</exception>
    public void SendClick(int window, int x, int y)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(x);
        ArgumentOutOfRangeException.ThrowIfNegative(y);
        lock (gate)
        {
            EnsureAwaitingInput();
            answer = new ClickAnswer(Find<MouseRequest>(window, r => r.Window, "a click"), x, y);
        }
    }

    /// <summary>Answers a request for the name of a file.</summary>
    /// <param name="name">
    /// The name, relative to <see cref="PlayOptions.WorkingDirectory"/>; empty for the name
    /// suggested; or null if the player chose no file, which the story is told.
    /// </param>
    /// <exception cref="InvalidOperationException">No file name is requested, or the pause has already been answered.</exception>
    public void SendFileName(string? name)
    {
        lock (gate)
        {
            EnsureAwaitingInput();
            var request = Find<FileNameRequest>(null, _ => 0, "the name of a file");
            answer = new FileNameAnswer(request, name is "" ? request.DefaultName : name);
        }
    }

    /// <summary>
    /// Tells the story, while it waits, that the sound playing on a channel has played to its
    /// end. This answers the pause.
    /// </summary>
    /// <param name="channel">The channel, as <see cref="SoundChannelCreated"/> gave it.</param>
    /// <exception cref="InvalidOperationException">There is no such channel, or the pause has already been answered.</exception>
    public void SendSoundEnded(int channel)
    {
        lock (gate)
        {
            EnsureAwaitingInput();
            EnsureChannel(channel);
            answer = new SoundEndedAnswer(channel);
        }
    }

    /// <summary>
    /// Tells the story, while it waits, that a change of volume made over a time
    /// (<see cref="SoundVolumeChanged.Duration"/>) has finished. This answers the pause.
    /// </summary>
    /// <param name="channel">The channel.</param>
    /// <exception cref="InvalidOperationException">There is no such channel, or the pause has already been answered.</exception>
    public void SendVolumeChanged(int channel)
    {
        lock (gate)
        {
            EnsureAwaitingInput();
            EnsureChannel(channel);
            answer = new VolumeChangedAnswer(channel);
        }
    }

    /// <summary>
    /// Tells the story, while it waits, that what its graphics windows showed has been lost
    /// and must be drawn again. This answers the pause.
    /// </summary>
    /// <exception cref="InvalidOperationException">No graphics window is open, or the pause has already been answered.</exception>
    public void SendRedraw()
    {
        lock (gate)
        {
            EnsureAwaitingInput();
            if (!openWindows.ContainsValue(WindowKind.Graphics))
                throw new InvalidOperationException("The story has no graphics window to draw again.");
            answer = new RedrawAnswer();
        }
    }

    /// <summary>
    /// Changes the size of the screen, while the story waits for input: the story is told,
    /// arranges its windows anew, and may redraw them, after which it waits for the same
    /// input again. This answers the pause.
    /// </summary>
    /// <param name="width">The width, in characters.</param>
    /// <param name="height">The height, in lines.</param>
    /// <exception cref="InvalidOperationException">The story is not waiting for input, or the pause has already been answered.</exception>
    public void Resize(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
        lock (gate)
        {
            EnsureAwaitingInput();
            answer = new ResizeAnswer(width, height);
        }
    }

    /// <summary>
    /// Plays a list of commands, each answering the input the story waits for, and returns
    /// what the story did after each: as a Skein replays a thread of commands. A session
    /// not yet run is run first, and its opening is the first turn returned, with no
    /// command. A command answers a line request with the line, a key request with its
    /// first character (or Return, if it is empty), and a request for a file name with the
    /// name. Playing stops early if the story ends or exceeds its budget.
    /// </summary>
    /// <param name="commands">The commands.</param>
    /// <param name="cancellationToken">Cancels the play, as for <see cref="RunAsync"/>.</param>
    public async Task<IReadOnlyList<SessionTurn>> PlayCommandsAsync(IEnumerable<string> commands,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(commands);
        var turns = new List<SessionTurn>();
        SessionPause? pause;
        bool fresh;
        lock (gate)
        {
            fresh = state == State.NotStarted;
            pause = lastPause;
        }
        if (fresh)
        {
            pause = await RunAsync(cancellationToken).ConfigureAwait(false);
            turns.Add(new SessionTurn(null, pause));
        }
        if (pause is null) return turns;

        foreach (var command in commands)
        {
            if (pause.Reason != PauseReason.AwaitingInput) break;
            Answer(pause, command);
            pause = await RunAsync(cancellationToken).ConfigureAwait(false);
            turns.Add(new SessionTurn(command, pause));
        }
        return turns;
    }

    /// <summary>
    /// Plays a story from its beginning with a list of commands, as
    /// <see cref="PlayCommandsAsync"/> does, in a session of its own.
    /// </summary>
    /// <param name="story">The story file, as for <see cref="Open(byte[], PlayOptions?)"/>.</param>
    /// <param name="commands">The commands.</param>
    /// <param name="options">How to play it, or null for the defaults.</param>
    /// <param name="cancellationToken">Cancels the play.</param>
    public static async Task<IReadOnlyList<SessionTurn>> ReplayAsync(byte[] story, IEnumerable<string> commands,
        PlayOptions? options = null, CancellationToken cancellationToken = default)
    {
        using var session = Open(story, options);
        return await session.PlayCommandsAsync(commands, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Takes a snapshot of the story where it waits for input, which
    /// <see cref="RestoreAsync"/> can later open a new session at: as a Skein returns to a
    /// point in a thread of commands. The snapshot holds the story and everything the story
    /// has been given (its options, and every answer to its input, in order), and is
    /// restored by playing the story again from its beginning with the same answers, which
    /// gives the same story, since a session's random numbers are seeded (see
    /// <see cref="PlayOptions.RandomSeed"/>). A Glulx story that reads the clock plays the
    /// same way only if it is given <see cref="PlayOptions.FixedTime"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The story is not waiting for input, or the pause has already been answered.
    /// </exception>
    public SessionSnapshot Snapshot()
    {
        lock (gate)
        {
            EnsureAwaitingInput();
            return new SessionSnapshot(file, Options, [.. history], lastPause!);
        }
    }

    /// <summary>
    /// Opens a new session at a snapshot: plays its story from the beginning with the
    /// answers the snapshot holds, and returns the session waiting for input where the
    /// snapshot was taken, its <see cref="LastPause"/> the pause it waits at. The session is
    /// independent of the one the snapshot was taken from, and can be played on differently.
    /// </summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <param name="cancellationToken">Cancels the restore, and the new session is then disposed of.</param>
    /// <exception cref="InvalidOperationException">
    /// The story did not play the same way again (for example, a Glulx story read the
    /// clock and was not given <see cref="PlayOptions.FixedTime"/>).
    /// </exception>
    public static async Task<PlaySession> RestoreAsync(SessionSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var session = Open(snapshot.File, snapshot.Options);
        try
        {
            var pause = await session.RunToInputAsync(cancellationToken).ConfigureAwait(false);
            foreach (var given in snapshot.Answers)
            {
                if (pause.Reason != PauseReason.AwaitingInput) throw Diverged();
                lock (session.gate) session.answer = Rebind(given, pause.Requests) ?? throw Diverged();
                pause = await session.RunToInputAsync(cancellationToken).ConfigureAwait(false);
            }
            if (pause.Reason != PauseReason.AwaitingInput || !SameRequests(pause.Requests, snapshot.Pause.Requests))
                throw Diverged();
            return session;
        }
        catch
        {
            session.Dispose();
            throw;
        }
    }

    /// <summary>Runs the story to its next pause that is not for its instruction budget.</summary>
    private async Task<SessionPause> RunToInputAsync(CancellationToken cancellationToken)
    {
        var pause = await RunAsync(cancellationToken).ConfigureAwait(false);
        while (pause.Reason == PauseReason.BudgetExceeded)
            pause = await RunAsync(cancellationToken).ConfigureAwait(false);
        return pause;
    }

    private static InvalidOperationException Diverged() =>
        new("The story did not play the same way again, so the snapshot cannot be restored.");

    /// <summary>
    /// An answer given to a pause, made an answer to the same request of the pause of a
    /// replay; or null if the replay's pause has no such request.
    /// </summary>
    private static SessionAnswer? Rebind(SessionAnswer given, IReadOnlyList<InputRequest> requests)
    {
        T? Same<T>(T old) where T : InputRequest =>
            requests.OfType<T>().FirstOrDefault(r => r == old);
        return given switch
        {
            LineAnswer a => Same(a.Request) is { } r ? a with { Request = r } : null,
            KeyAnswer a => Same(a.Request) is { } r ? a with { Request = r } : null,
            HyperlinkAnswer a => Same(a.Request) is { } r ? a with { Request = r } : null,
            ClickAnswer a => Same(a.Request) is { } r ? a with { Request = r } : null,
            FileNameAnswer a => Same(a.Request) is { } r ? a with { Request = r } : null,
            _ => given,
        };
    }

    private static bool SameRequests(IReadOnlyList<InputRequest> a, IReadOnlyList<InputRequest> b) =>
        a.SequenceEqual(b);

    /// <summary>Stops the story, wherever it is, and frees what the session holds.</summary>
    public void Dispose()
    {
        Thread? t;
        TaskCompletionSource<SessionPause>? completion;
        lock (gate)
        {
            if (disposed) return;
            disposed = true;
            stopping = true;
            activeRun = 0;
            completion = running;
            running = null;
            t = thread;
        }
        resume.Release();
        if (t is not null && t != Thread.CurrentThread) t.Join(TimeSpan.FromSeconds(10));
        completion?.TrySetCanceled();
    }

    private void Answer(SessionPause pause, string command)
    {
        foreach (var request in pause.Requests)
        {
            switch (request)
            {
                case LineRequest line:
                    SendLine(command, line.Window);
                    return;
            }
        }
        foreach (var request in pause.Requests)
        {
            switch (request)
            {
                case KeyRequest key when command.Length == 0:
                    SendKey(SpecialKey.Return, key.Window);
                    return;
                case KeyRequest key:
                    SendKey(Rune.GetRuneAt(command, 0).Value, key.Window);
                    return;
                case FileNameRequest:
                    SendFileName(command);
                    return;
            }
        }
        throw new InvalidOperationException("The story is waiting for input which a command cannot answer.");
    }

    private void EnsureAwaitingInput()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        switch (state)
        {
            case State.NotStarted:
                throw new InvalidOperationException("The story has not been run yet.");
            case State.Running:
                throw new InvalidOperationException("The story is running: wait for it to pause before answering.");
            case State.Suspended:
                throw new InvalidOperationException("The story is not waiting for input: it stopped before asking for any.");
            case State.Ended:
                throw new InvalidOperationException("The story has ended.");
        }
        if (answer is not null)
            throw new InvalidOperationException("The pause has already been answered: run the story to give it the answer.");
    }

    private void EnsureChannel(int channel)
    {
        if (!channels.Contains(channel))
            throw new InvalidOperationException($"The story has no sound channel {channel}.");
    }

    private T Find<T>(int? window, Func<T, int> windowOf, string what) where T : InputRequest
    {
        var candidates = pending.OfType<T>().Where(r => window is null || windowOf(r) == window).ToList();
        if (candidates.Count == 0)
            throw new InvalidOperationException(window is null
                ? $"The story is not waiting for {what}."
                : $"The story is not waiting for {what} in window {window}.");
        if (candidates.Count > 1)
            throw new ArgumentException($"The story is waiting for {what} in more than one window: name the window.",
                nameof(window));
        return candidates[0];
    }

    // What follows runs on the story's thread.

    private void Play()
    {
        try
        {
            engine!.Run();
        }
        catch (SessionStoppedException)
        {
            return;
        }
        catch (Exception e)
        {
            if (stopping) return;
            engine!.Flush();
            Emit(new StoryEnded(EndReason.Error, e.Message));
        }
        if (stopping) return;
        Publish(PauseReason.Ended, [], null, State.Ended);
    }

    /// <summary>Notes something the story did, for the next pause.</summary>
    internal void Emit(SessionEvent e)
    {
        lock (gate)
        {
            events.Add(e);
            switch (e)
            {
                case WindowOpened opened:
                    openWindows[opened.Window] = opened.Kind;
                    break;
                case WindowClosed closed:
                    openWindows.Remove(closed.Window);
                    break;
                case SoundChannelCreated created:
                    channels.Add(created.Channel);
                    break;
                case SoundChannelDestroyed destroyed:
                    channels.Remove(destroyed.Channel);
                    break;
            }
        }
    }

    /// <summary>Whether the story has a sound channel open, whose sound might end while it waits.</summary>
    internal bool HasSoundChannels
    {
        get
        {
            lock (gate) return channels.Count > 0;
        }
    }

    /// <summary>Sets the story's main window, which pauses name.</summary>
    internal void SetMainWindow(int? window)
    {
        lock (gate) mainWindow = window;
    }

    /// <summary>
    /// Called by the story's thread between instructions: stops it if the session is being
    /// disposed of, and pauses it if its run is cancelled or it exceeds its budget.
    /// </summary>
    internal void Checkpoint()
    {
        if (stopping) throw new SessionStoppedException();
        if (cancelRequested)
        {
            Suspend();
            budgetUsed = 0;
        }
        if (budget > 0 && ++budgetUsed > budget)
        {
            Publish(PauseReason.BudgetExceeded, [], null, State.Suspended);
            Block();
            budgetUsed = 0;
        }
    }

    /// <summary>Pauses the story until one of <paramref name="requests"/> (or a resize, or the timer) is answered.</summary>
    internal SessionAnswer WaitForInput(IReadOnlyList<InputRequest> requests, TimeSpan? interval)
    {
        Publish(PauseReason.AwaitingInput, requests, interval, State.AwaitingInput);
        Block();
        SessionAnswer given;
        lock (gate)
        {
            given = answer!;
            answer = null;
            history.Add(given);
        }
        budgetUsed = 0;
        return given;
    }

    private void Publish(PauseReason reason, IReadOnlyList<InputRequest> requests, TimeSpan? interval, State next)
    {
        engine!.Flush();
        TaskCompletionSource<SessionPause>? completion;
        SessionPause pause;
        lock (gate)
        {
            pause = new SessionPause(reason, events.AsReadOnly(), requests, interval, mainWindow);
            events = [];
            pending = requests;
            timer = interval;
            state = next;
            lastPause = pause;
            completion = running;
            running = null;
            activeRun = 0;
            cancelRequested = false;
        }
        completion?.TrySetResult(pause);
    }

    /// <summary>Stops the story where it is, for a cancelled run, keeping what it did for the next pause.</summary>
    private void Suspend()
    {
        engine!.Flush();
        TaskCompletionSource<SessionPause>? completion;
        CancellationToken token;
        lock (gate)
        {
            state = State.Suspended;
            pending = [];
            timer = null;
            completion = running;
            token = runToken;
            running = null;
            activeRun = 0;
            cancelRequested = false;
        }
        completion?.TrySetCanceled(token);
        Block();
    }

    private void Block()
    {
        resume.Wait();
        if (stopping) throw new SessionStoppedException();
    }
}

/// <summary>A virtual machine playing a story for a <see cref="PlaySession"/>, on the session's thread.</summary>
internal interface ISessionEngine
{
    /// <summary>Plays the story to its end, reporting it with <see cref="StoryEnded"/>.</summary>
    void Run();

    /// <summary>Emits any output the engine is holding back to join to what follows.</summary>
    void Flush();
}

/// <summary>Unwinds the story's thread when its session is disposed of.</summary>
internal sealed class SessionStoppedException : Exception
{
    public SessionStoppedException()
        : base("The session was disposed of.")
    {
    }
}

/// <summary>An answer to a pause, as the host gave it.</summary>
internal abstract record SessionAnswer;

internal sealed record LineAnswer(LineRequest Request, string Text, SpecialKey? Terminator) : SessionAnswer;

internal sealed record KeyAnswer(KeyRequest Request, int? Character, SpecialKey? Key) : SessionAnswer;

internal sealed record TimerAnswer(string? TypedSoFar) : SessionAnswer;

internal sealed record HyperlinkAnswer(HyperlinkRequest Request, int Link) : SessionAnswer;

internal sealed record ClickAnswer(MouseRequest Request, int X, int Y) : SessionAnswer;

internal sealed record FileNameAnswer(FileNameRequest Request, string? Name) : SessionAnswer;

internal sealed record ResizeAnswer(int Width, int Height) : SessionAnswer;

internal sealed record SoundEndedAnswer(int Channel) : SessionAnswer;

internal sealed record VolumeChangedAnswer(int Channel) : SessionAnswer;

internal sealed record RedrawAnswer : SessionAnswer;
