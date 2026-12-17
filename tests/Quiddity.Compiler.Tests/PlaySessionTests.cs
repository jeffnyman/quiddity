using System.Text.Json;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Playing stories through Quiddity's public API, <see cref="PlaySession"/>, with stories
/// built from source text in-process. Its text is checked against the reference
/// interpreter's recordings in <see cref="PlayCases"/> (see <see cref="SessionTranscripts"/>) for the
/// Z-machine, and in <see cref="GlkLibraryPlayCases"/> for Glulx.
/// </summary>
public sealed class PlaySessionTests
{
    private const string Lab = "\"Lab\" by \"Tester\"\n\nThe Lab is a room. \"A bright room.\" A beaker is in the Lab.\n";

    private const string Spinning = "\"Spin\" by \"Tester\"\n\nThe Lab is a room.\n\nTo spin: (- while (1) {} -).\n\n" +
                                    "When play begins: spin.\n";

    private const string Dice = "\"Dice\" by \"Tester\"\n\nThe Lab is a room.\n\n" +
                                "Every turn: say \"Rolled [a random number between 1 and 1000].\".\n";

    private static readonly Lazy<BuildResult> LabBuild = new(() => Build(Lab));

    private static readonly Lazy<BuildResult> SpinningBuild = new(() => Build(Spinning));

    private static readonly Lazy<BuildResult> LabGlulxBuild = new(() => Build(Lab, format: StoryFormat.Glulx));

    private static readonly Lazy<BuildResult> SpinningGlulxBuild = new(() => Build(Spinning, format: StoryFormat.Glulx));

    private static readonly Lazy<BuildResult> DiceBuild = new(() => Build(Dice));

    private static readonly Lazy<BuildResult> DiceGlulxBuild = new(() => Build(Dice, format: StoryFormat.Glulx));

    private static BuildResult LabFor(StoryFormat format) => format == StoryFormat.Glulx ? LabGlulxBuild.Value : LabBuild.Value;

    private static BuildResult SpinningFor(StoryFormat format) =>
        format == StoryFormat.Glulx ? SpinningGlulxBuild.Value : SpinningBuild.Value;

    private static BuildResult Build(string source, bool release = false, StoryFormat format = StoryFormat.ZMachine)
    {
        Staging.TestKitsLock.EnterReadLock();
        try
        {
            var context = new CompilationContext(new CompilationOptions
            {
                InternalDirectory = Staging.Slashed(Path.Combine(Staging.Root, "inform7", "Internal")),
                Format = format,
                Release = release,
            });
            var built = context.Build(Story.FromSource(source));
            Assert.True(built.Succeeded, built.Output);
            return built;
        }
        finally
        {
            Staging.TestKitsLock.ExitReadLock();
        }
    }

    private static PlaySession Open(BuildResult build, PlayOptions? options = null) =>
        PlaySession.Open(build, options ?? new PlayOptions { WorkingDirectory = Path.GetTempPath() });

    [Fact]
    public async Task PlaysCommands()
    {
        using var session = Open(LabBuild.Value);
        Assert.Equal(StoryFormat.ZMachine, session.Format);
        Assert.Null(session.Blorb);
        var turns = await session.PlayCommandsAsync(["take beaker", "inventory", "quit", "y"]);
        Assert.Equal([null, "take beaker", "inventory", "quit", "y"], turns.Select(t => t.Command));

        var opening = turns[0].Pause;
        Assert.Equal(PauseReason.AwaitingInput, opening.Reason);
        Assert.Equal(1, opening.MainWindow);
        var request = Assert.IsType<LineRequest>(Assert.Single(opening.Requests));
        Assert.Equal(1, request.Window);
        Assert.Equal("", request.InitialText);
        var text = opening.MainWindowText();
        Assert.StartsWith("\n\n\n\nLab\nAn Interactive Fiction by Tester\nRelease 1 / Serial number ", text, StringComparison.Ordinal);
        Assert.EndsWith("\n\nLab\nA bright room.\n\nYou can see a beaker here.\n\n>", text, StringComparison.Ordinal);

        // The window arrangement, and the status line drawn in the upper window
        Assert.IsType<WindowOpened>(opening.Events[0]);
        var arranged = opening.Events.OfType<WindowsArranged>().Last().Root!;
        Assert.Equal(new WindowLayout(2, WindowKind.Grid, 0, 0, 80, 1), arranged.First);
        Assert.Equal(new WindowLayout(1, WindowKind.Buffer, 0, 1, 80, 23), arranged.Second);
        var status = opening.Events.OfType<GridTextWritten>().Where(g => g.Y == 0).ToList();
        Assert.Contains(status, g => g.Text.Contains("Lab", StringComparison.Ordinal) && g.Style.Reverse);

        // Each command is echoed in the input style, then answered
        Assert.Equal("take beaker\nTaken.\n\n>", turns[1].Pause.MainWindowText());
        var echo = turns[1].Pause.Events.OfType<TextPrinted>().First();
        Assert.Equal(new TextPrinted(1, "take beaker\n", TextStyle.Input), echo);
        Assert.Equal("inventory\nYou are carrying:\n  a beaker\n\n>", turns[2].Pause.MainWindowText());
        Assert.Equal("quit\nAre you sure you want to quit? ", turns[3].Pause.MainWindowText());

        var end = turns[4].Pause;
        Assert.Equal(PauseReason.Ended, end.Reason);
        Assert.Equal(new StoryEnded(EndReason.Quit), end.Ending);
        Assert.Empty(end.Requests);
        Assert.True(session.HasEnded);
        Assert.Equal(end, session.LastPause);
    }

    [Fact]
    public async Task ReplaysFromTheStart()
    {
        var story = LabBuild.Value.StoryFile!;
        var first = await PlaySession.ReplayAsync(story, ["look", "x beaker"]);
        var second = await PlaySession.ReplayAsync(story, ["look", "x beaker"]);
        Assert.Equal(3, first.Count);
        Assert.Equal(first.Select(t => t.Pause.MainWindowText()), second.Select(t => t.Pause.MainWindowText()));
        Assert.StartsWith("x beaker\nYou see nothing special about the beaker.", first[2].Pause.MainWindowText(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task SeedsRandomNumbers()
    {
        var story = Build(Dice).StoryFile!;
        var commands = Enumerable.Repeat("wait", 6).ToList();
        async Task<string> Rolls(int seed) =>
            string.Concat((await PlaySession.ReplayAsync(story, commands, new PlayOptions { RandomSeed = seed }))
                .Select(t => t.Pause.MainWindowText()));
        var seven = await Rolls(7);
        Assert.Contains("Rolled ", seven, StringComparison.Ordinal);
        Assert.Equal(seven, await Rolls(7));
        Assert.NotEqual(seven, await Rolls(8));
    }

    [Theory]
    [InlineData(StoryFormat.ZMachine)]
    [InlineData(StoryFormat.Glulx)]
    public async Task RestoresSnapshots(StoryFormat format)
    {
        // No seed is given: the session chooses one, so that its dice roll the same way again
        var build = format == StoryFormat.Glulx ? DiceGlulxBuild.Value : DiceBuild.Value;
        using var session = Open(build);
        Assert.NotNull(session.Options.RandomSeed);
        await session.PlayCommandsAsync(["wait", "wait"]);
        var snapshot = session.Snapshot();
        Assert.Equal(2, snapshot.AnswerCount);
        Assert.Same(session.LastPause, snapshot.Pause);

        static string Text(IEnumerable<SessionTurn> turns) => string.Concat(turns.Select(t => t.Pause.MainWindowText()));
        var onward = Text(await session.PlayCommandsAsync(["wait", "wait", "wait"]));
        Assert.Contains("Rolled ", onward, StringComparison.Ordinal);

        // A restored session waits where the snapshot was taken, and plays on as the original did
        using var restored = await PlaySession.RestoreAsync(snapshot);
        Assert.Equal(snapshot.Pause.MainWindowText(), restored.LastPause!.MainWindowText());
        Assert.Equal(snapshot.Pause.Requests, restored.LastPause.Requests);
        Assert.Equal(onward, Text(await restored.PlayCommandsAsync(["wait", "wait", "wait"])));

        // Each restore is independent of the others and of the original
        using var other = await PlaySession.RestoreAsync(snapshot);
        var jumped = Text(await other.PlayCommandsAsync(["jump"]));
        Assert.StartsWith("jump\n", jumped, StringComparison.Ordinal);
        Assert.Equal(3, other.Snapshot().AnswerCount);
        Assert.Equal(5, restored.Snapshot().AnswerCount);
    }

    [Fact]
    public async Task SnapshotsOnlyWhileWaiting()
    {
        using var session = Open(LabBuild.Value);
        Assert.Throws<InvalidOperationException>(() => session.Snapshot());
        await session.RunAsync();
        session.SendLine("look");
        Assert.Throws<InvalidOperationException>(() => session.Snapshot());
        await session.RunAsync();
        await session.PlayCommandsAsync(["quit", "y"]);
        Assert.True(session.HasEnded);
        Assert.Throws<InvalidOperationException>(() => session.Snapshot());
    }

    [Fact]
    public async Task RejectsMisuse()
    {
        var session = Open(LabBuild.Value);
        Assert.Throws<InvalidOperationException>(() => session.SendLine("look"));

        var pause = await session.RunAsync();
        Assert.Equal(PauseReason.AwaitingInput, pause.Reason);
        await Assert.ThrowsAsync<InvalidOperationException>(() => session.RunAsync());
        Assert.Throws<InvalidOperationException>(() => session.SendKey('x'));
        Assert.Throws<InvalidOperationException>(() => session.SendKey(SpecialKey.Return));
        Assert.Throws<InvalidOperationException>(() => session.SendTimer());
        Assert.Throws<InvalidOperationException>(() => session.SendHyperlink(1, 3));
        Assert.Throws<InvalidOperationException>(() => session.SendClick(2, 0, 0));
        Assert.Throws<InvalidOperationException>(() => session.SendFileName("x"));
        Assert.Throws<InvalidOperationException>(() => session.SendLine("look", window: 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.SendKey(0xD800));
        Assert.Throws<ArgumentOutOfRangeException>(() => session.Resize(0, 10));

        session.SendLine("look");
        Assert.Throws<InvalidOperationException>(() => session.SendLine("look"));
        Assert.Throws<InvalidOperationException>(() => session.Resize(100, 30));
        var running = session.RunAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() => session.RunAsync());
        Assert.Contains("A bright room.", (await running).MainWindowText(), StringComparison.Ordinal);

        session.SendLine("quit");
        await session.RunAsync();
        session.SendLine("yes");
        Assert.Equal(PauseReason.Ended, (await session.RunAsync()).Reason);
        await Assert.ThrowsAsync<InvalidOperationException>(() => session.RunAsync());
        Assert.Throws<InvalidOperationException>(() => session.SendLine("look"));

        session.Dispose();
        session.Dispose();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => session.RunAsync());
        Assert.Throws<ObjectDisposedException>(() => session.SendLine("look"));
    }

    [Fact]
    public async Task ResizesTheScreen()
    {
        using var session = Open(LabBuild.Value);
        await session.RunAsync();
        session.Resize(100, 30);
        var pause = await session.RunAsync();
        Assert.Equal(PauseReason.AwaitingInput, pause.Reason);
        Assert.IsType<LineRequest>(Assert.Single(pause.Requests));
        var root = pause.Events.OfType<WindowsArranged>().Last().Root!;
        Assert.Equal(new WindowLayout(3, WindowKind.Pair, 0, 0, 100, 30), root with { Split = null, First = null, Second = null });
        Assert.Equal(new WindowLayout(1, WindowKind.Buffer, 0, 1, 100, 29), root.Second);

        // The status line is drawn across the new width next turn
        session.SendLine("wait");
        var next = await session.RunAsync();
        Assert.Contains(next.Events.OfType<GridTextWritten>(), g => g.X + g.Text.Length > 80);
    }

    [Theory]
    [InlineData(StoryFormat.ZMachine)]
    [InlineData(StoryFormat.Glulx)]
    public async Task CancelsARun(StoryFormat format)
    {
        using var session = Open(SpinningFor(format));
        using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => session.RunAsync(cancel.Token));
        Assert.False(session.HasEnded);
        Assert.Throws<InvalidOperationException>(() => session.SendLine("look"));

        // It runs on from where it stopped, and can be cancelled again
        using var again = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => session.RunAsync(again.Token));
        using var already = new CancellationTokenSource();
        await already.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => session.RunAsync(already.Token));
    }

    [Theory]
    [InlineData(StoryFormat.ZMachine)]
    [InlineData(StoryFormat.Glulx)]
    public async Task StopsAtTheBudget(StoryFormat format)
    {
        using var session = Open(SpinningFor(format), new PlayOptions { InstructionBudget = 200_000 });
        var pause = await session.RunAsync();
        Assert.Equal(PauseReason.BudgetExceeded, pause.Reason);
        Assert.Empty(pause.Requests);
        Assert.Throws<InvalidOperationException>(() => session.SendLine("look"));
        Assert.Equal(PauseReason.BudgetExceeded, (await session.RunAsync()).Reason);

        // A story which asks for input in time never meets its budget
        var turns = await PlaySession.ReplayAsync(LabFor(format).StoryFile!, ["look", "take beaker", "drop it"],
            new PlayOptions { InstructionBudget = 2_000_000 });
        Assert.All(turns, t => Assert.Equal(PauseReason.AwaitingInput, t.Pause.Reason));
    }

    [Theory]
    [InlineData(StoryFormat.ZMachine)]
    [InlineData(StoryFormat.Glulx)]
    public async Task DisposingStopsTheStory(StoryFormat format)
    {
        var session = Open(SpinningFor(format));
        var running = session.RunAsync();
        await Task.Delay(100);
        session.Dispose();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => running);

        // And one waiting for input
        var waiting = Open(LabFor(format));
        await waiting.RunAsync();
        waiting.Dispose();
        Assert.Throws<ObjectDisposedException>(() => waiting.SendLine("look"));
    }

    [Fact]
    public async Task PlaysABlorb()
    {
        var build = Build(Lab, release: true);
        Assert.NotNull(build.Blorb);
        using var session = PlaySession.Open(build);
        Assert.Equal(StoryFormat.ZMachine, session.Format);
        Assert.NotNull(session.Blorb);
        Assert.Equal(8, session.Story.Span[0]);
        var pause = await session.RunAsync();
        Assert.Contains("You can see a beaker here.", pause.MainWindowText(), StringComparison.Ordinal);
    }

    [Fact]
    public void RecognizesStoryFiles()
    {
        Assert.Throws<InvalidDataException>(() => PlaySession.Open(new byte[100]));
        Assert.Throws<InvalidDataException>(() => PlaySession.Open("FORM\0\0\0\u0004IFRS"u8.ToArray()));
        // Versions 3, 5 and 8 play; others are refused
        var z4 = (byte[])LabBuild.Value.StoryFile!.Clone();
        z4[0] = 4;
        Assert.Throws<NotSupportedException>(() => PlaySession.Open(z4));
    }

    [Fact]
    public async Task ReportsAStoryThatCannotRun()
    {
        // Glulxe finds the story file damaged, and says so
        var glulx = new byte[256];
        "Glul"u8.CopyTo(glulx);
        using var session = PlaySession.Open(glulx, new PlayOptions { WorkingDirectory = Path.GetTempPath() });
        Assert.Equal(StoryFormat.Glulx, session.Format);
        var pause = await session.RunAsync();
        Assert.Equal(PauseReason.Ended, pause.Reason);
        var ending = pause.Ending!;
        Assert.Equal(EndReason.Error, ending.Reason);
        Assert.False(string.IsNullOrEmpty(ending.Message));
        Assert.Contains(ending.Message!, pause.MainWindowText() ?? string.Concat(pause.Events.OfType<TextPrinted>().Select(t => t.Text)),
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task PlaysGlulxCommands()
    {
        using var session = Open(LabGlulxBuild.Value);
        Assert.Equal(StoryFormat.Glulx, session.Format);
        Assert.Null(session.Blorb);
        var turns = await session.PlayCommandsAsync(["take beaker", "inventory", "quit", "y"]);

        var opening = turns[0].Pause;
        Assert.Equal(PauseReason.AwaitingInput, opening.Reason);
        var main = opening.MainWindow!.Value;
        Assert.Contains(new WindowOpened(main, WindowKind.Buffer), opening.Events);
        var request = Assert.Single(opening.Requests.OfType<LineRequest>());
        Assert.Equal(main, request.Window);
        Assert.Empty(request.Terminators);
        var text = opening.MainWindowText();
        Assert.Contains("Lab\nAn Interactive Fiction by Tester\nRelease 1 / Serial number ", text, StringComparison.Ordinal);
        Assert.EndsWith("\nLab\nA bright room.\n\nYou can see a beaker here.\n\n>", text, StringComparison.Ordinal);

        // The status line is a grid window above the main window
        var grid = opening.Events.OfType<WindowOpened>().Single(w => w.Kind == WindowKind.Grid).Window;
        Assert.Equal([main, grid], opening.Requests.OfType<HyperlinkRequest>().Select(r => r.Window));

        // Inform opens its sound channels at once, when sounds can be played
        Assert.NotEmpty(opening.Events.OfType<SoundChannelCreated>());
        var root = opening.Events.OfType<WindowsArranged>().Last().Root!;
        Assert.Equal(WindowKind.Pair, root.Kind);
        Assert.Equal(new WindowSplit(SplitDirection.Above, false, 1, grid, true), root.Split);
        Assert.Equal(new WindowLayout(grid, WindowKind.Grid, 0, 0, 80, 1), root.First);
        Assert.Equal(new WindowLayout(main, WindowKind.Buffer, 0, 1, 80, 23), root.Second);
        Assert.Contains(opening.Events.OfType<GridTextWritten>(), g => g.Window == grid && g.Text.Contains("Lab", StringComparison.Ordinal));

        // Each command is echoed in the input style, then answered
        Assert.Equal(new TextPrinted(main, "take beaker\n", TextStyle.Input),
            turns[1].Pause.Events.OfType<TextPrinted>().First());
        Assert.Equal("take beaker\nTaken.\n\n>", turns[1].Pause.MainWindowText());
        Assert.Equal("inventory\nYou are carrying:\n  a beaker\n\n>", turns[2].Pause.MainWindowText());

        var end = turns[4].Pause;
        Assert.Equal(PauseReason.Ended, end.Reason);
        Assert.Equal(new StoryEnded(EndReason.Quit), end.Ending);
        Assert.True(session.HasEnded);
    }

    [Fact]
    public async Task ReplaysGlulxTheSameWay()
    {
        var story = Build(Dice, format: StoryFormat.Glulx).StoryFile!;
        var commands = Enumerable.Repeat("wait", 6).ToList();
        async Task<string> Rolls(PlayOptions options) =>
            string.Concat((await PlaySession.ReplayAsync(story, commands, options with { WorkingDirectory = Path.GetTempPath() }))
                .Select(t => t.Pause.MainWindowText()));

        // Seeded, or with the clock fixed (which Glulxe seeds from), a story plays the same way every time
        var seven = await Rolls(new PlayOptions { RandomSeed = 7 });
        Assert.Contains("Rolled ", seven, StringComparison.Ordinal);
        Assert.Equal(seven, await Rolls(new PlayOptions { RandomSeed = 7 }));
        Assert.NotEqual(seven, await Rolls(new PlayOptions { RandomSeed = 8 }));
        var clocked = await Rolls(new PlayOptions { FixedTime = 1735689600 });
        Assert.Equal(clocked, await Rolls(new PlayOptions { FixedTime = 1735689600 }));
        Assert.NotEqual(clocked, await Rolls(new PlayOptions { FixedTime = 1735689601 }));
    }

    [Fact]
    public async Task PlaysAGlulxBlorb()
    {
        var build = Build(Lab, release: true, format: StoryFormat.Glulx);
        Assert.NotNull(build.Blorb);
        using var session = PlaySession.Open(build);
        Assert.Equal(StoryFormat.Glulx, session.Format);
        Assert.NotNull(session.Blorb);
        Assert.True(session.Story.Span[..4].SequenceEqual("Glul"u8));
        var pause = await session.RunAsync();
        Assert.Contains("You can see a beaker here.", pause.MainWindowText(), StringComparison.Ordinal);
        session.SendLine("quit");
        await session.RunAsync();
        session.SendLine("y");
        Assert.Equal(PauseReason.Ended, (await session.RunAsync()).Reason);
    }

    [Fact]
    public async Task PlaysPicturesOfAProjectNotReleased()
    {
        var root = Path.Combine(Path.GetTempPath(), "quiddity-pictures-" + Guid.NewGuid().ToString("N"));
        var project = Path.Combine(root, "Pics.inform");
        try
        {
            Directory.CreateDirectory(Path.Combine(project, "Source"));
            Directory.CreateDirectory(Path.Combine(root, "Pics.materials", "Figures"));
            var picture = File.ReadAllBytes(Path.Combine(Staging.RepositoryRoot, "assets", "quiddity-icon.png"));
            File.WriteAllBytes(Path.Combine(root, "Pics.materials", "Figures", "logo.png"), picture);
            File.WriteAllText(Path.Combine(project, "Source", "story.ni"),
                "\"Pics\" by Tester\n\nFigure of Logo is the file \"logo.png\".\n\nThe Lab is a room.\n\n" +
                "When play begins: display the Figure of Logo.\n");

            foreach (var release in new[] { false, true })
            {
                BuildResult built;
                Staging.TestKitsLock.EnterReadLock();
                try
                {
                    built = new CompilationContext(new CompilationOptions
                    {
                        InternalDirectory = Staging.Slashed(Path.Combine(Staging.Root, "inform7", "Internal")),
                        Format = StoryFormat.Glulx,
                        Release = release,
                    }).Build(Story.FromProject(project));
                }
                finally
                {
                    Staging.TestKitsLock.ExitReadLock();
                }
                Assert.True(built.Succeeded, built.Output);

                // Built only, the story is output.ulx, whose pictures the manifest lists; released,
                // it is a Blorb holding them
                var storyFile = release
                    ? Directory.GetFiles(Path.Combine(project, "Build"), "*.gblorb").Concat(
                        Directory.GetFiles(Path.Combine(root, "Pics.materials", "Release"), "*.gblorb")).First()
                    : Path.Combine(project, "Build", "output.ulx");
                using var session = PlaySession.OpenFile(storyFile, new PlayOptions { WorkingDirectory = root });
                Assert.NotNull(session.Blorb);
                var pause = await session.RunAsync();
                var drawn = Assert.Single(pause.Events.OfType<ImageDrawn>());
                var resource = session.GetResource(ResourceKind.Picture, drawn.Image);
                Assert.NotNull(resource);
                Assert.Equal("image/png", resource.MediaType);
                Assert.Equal(picture, resource.Data.ToArray());
                Assert.Null(session.GetResource(ResourceKind.Picture, 999));
                Assert.Null(session.GetResource(ResourceKind.Sound, drawn.Image));
            }
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    [Fact]
    public async Task PlaysSoundsAndSaysWhichEndsTheStoryWants()
    {
        var root = Path.Combine(Path.GetTempPath(), "quiddity-sounds-" + Guid.NewGuid().ToString("N"));
        var project = Path.Combine(root, "Noises.inform");
        try
        {
            Directory.CreateDirectory(Path.Combine(project, "Source"));
            var sounds = Path.Combine(root, "Noises.materials", "Sounds");
            Directory.CreateDirectory(sounds);
            var ogg = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Data", "media", "tone.ogg"));
            var aiff = Aiff(22050, [0, 1000, -1000, 0]);
            File.WriteAllBytes(Path.Combine(sounds, "tone.ogg"), ogg);
            File.WriteAllBytes(Path.Combine(sounds, "tick.aiff"), aiff);
            // Inform's own phrase never asks to hear of a sound's end; this one does
            File.WriteAllText(Path.Combine(project, "Source", "story.ni"),
                "\"Noises\" by Tester\n\nSound of Tone is the file \"tone.ogg\".\nSound of Tick is the file \"tick.aiff\".\n\n" +
                "To play (SFX - sound name) and hear of its end: (- glk_schannel_play_ext(gg_foregroundchan, " +
                "ResourceIDsOfSounds-->{SFX}, 1, 7); -).\n\nThe Lab is a room.\n\n" +
                "When play begins:\n\tplay Sound of Tone;\n\tplay Sound of Tick and hear of its end.\n");

            BuildResult built;
            Staging.TestKitsLock.EnterReadLock();
            try
            {
                built = new CompilationContext(new CompilationOptions
                {
                    InternalDirectory = Staging.Slashed(Path.Combine(Staging.Root, "inform7", "Internal")),
                    Format = StoryFormat.Glulx,
                }).Build(Story.FromProject(project));
            }
            finally
            {
                Staging.TestKitsLock.ExitReadLock();
            }
            Assert.True(built.Succeeded, built.Output);

            using var session = PlaySession.OpenFile(Path.Combine(project, "Build", "output.ulx"),
                new PlayOptions { WorkingDirectory = root });
            var pause = await session.RunAsync();
            var played = pause.Events.OfType<SoundPlayed>().ToList();
            Assert.Equal(2, played.Count);
            Assert.False(played[0].Notify);
            Assert.True(played[1].Notify);
            Assert.Equal(played[0].Channel, played[1].Channel);

            var tone = session.GetResource(ResourceKind.Sound, played[0].Sound);
            Assert.NotNull(tone);
            Assert.Equal(("OGGV", "audio/ogg"), (tone.ChunkType, tone.MediaType));
            Assert.Equal(ogg, tone.Data.ToArray());
            var tick = session.GetResource(ResourceKind.Sound, played[1].Sound);
            Assert.NotNull(tick);
            Assert.Equal(("FORM", "audio/aiff"), (tick.ChunkType, tick.MediaType));
            Assert.Equal(aiff, tick.Data.ToArray());

            // Told that the sound has ended, the story takes the event and waits as before
            Assert.Equal(PauseReason.AwaitingInput, pause.Reason);
            session.SendSoundEnded(played[1].Channel);
            pause = await session.RunAsync();
            Assert.Equal(PauseReason.AwaitingInput, pause.Reason);
            Assert.Contains(pause.Requests, r => r is LineRequest);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    /// <summary>A mono 16-bit AIFF file of some samples.</summary>
    private static byte[] Aiff(int rate, short[] samples)
    {
        var bytes = new List<byte>();
        void Word(int n) => bytes.AddRange([(byte)(n >> 24), (byte)(n >> 16), (byte)(n >> 8), (byte)n]);
        void Half(int n) => bytes.AddRange([(byte)(n >> 8), (byte)n]);
        bytes.AddRange("FORM"u8.ToArray());
        Word(4 + 26 + 16 + 2 * samples.Length);
        bytes.AddRange("AIFFCOMM"u8.ToArray());
        Word(18);
        Half(1);
        Word(samples.Length);
        Half(16);
        // The rate as an 80-bit extended float: an exponent, then a mantissa with its top bit set
        var shift = 63 - (31 - System.Numerics.BitOperations.LeadingZeroCount((uint)rate));
        Half(16383 + 63 - shift);
        var mantissa = (ulong)rate << shift;
        Word((int)(mantissa >> 32));
        Word((int)mantissa);
        bytes.AddRange("SSND"u8.ToArray());
        Word(8 + 2 * samples.Length);
        Word(0);
        Word(0);
        foreach (var sample in samples) Half(sample);
        return [.. bytes];
    }

    [Fact]
    public async Task RejectsGlulxMisuse()
    {
        using var session = Open(LabGlulxBuild.Value);
        var pause = await session.RunAsync();
        Assert.Equal(PauseReason.AwaitingInput, pause.Reason);
        Assert.Throws<InvalidOperationException>(() => session.SendKey('x'));
        Assert.Throws<InvalidOperationException>(() => session.SendTimer());
        Assert.Throws<InvalidOperationException>(() => session.SendClick(pause.MainWindow!.Value, 0, 0));
        Assert.Throws<InvalidOperationException>(() => session.SendFileName("x"));
        Assert.Throws<InvalidOperationException>(() => session.SendSoundEnded(99));
        Assert.Throws<InvalidOperationException>(() => session.SendVolumeChanged(99));
        Assert.Throws<InvalidOperationException>(() => session.SendRedraw());
        Assert.Throws<InvalidOperationException>(() => session.SendLine("look", SpecialKey.F1));

        // A line ended by Return is as one sent without a key
        session.SendLine("look", SpecialKey.Return);
        Assert.Contains("A bright room.", (await session.RunAsync()).MainWindowText(), StringComparison.Ordinal);

        // Resizing arranges the windows again, and the story waits on
        session.Resize(100, 30);
        var resized = await session.RunAsync();
        Assert.Equal(PauseReason.AwaitingInput, resized.Reason);
        Assert.Equal(new WindowLayout(resized.MainWindow!.Value, WindowKind.Buffer, 0, 1, 100, 29),
            resized.Events.OfType<WindowsArranged>().Last().Root!.Second);
    }

    [Fact]
    public async Task SerializesAsJson()
    {
        using var session = Open(LabBuild.Value);
        var pause = await session.RunAsync();
        var json = JsonSerializer.Serialize(pause);
        Assert.Contains("\"event\":\"textPrinted\"", json, StringComparison.Ordinal);
        Assert.Contains("\"request\":\"line\"", json, StringComparison.Ordinal);
        var back = JsonSerializer.Deserialize<SessionPause>(json)!;
        Assert.Equal(pause.MainWindowText(), back.MainWindowText());
        Assert.Equal(pause.Events.Count, back.Events.Count);
    }
}
