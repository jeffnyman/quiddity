// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace Quiddity.Cosm;

/// <summary>
/// Runs a project's tests, as the VS Code extension's Testing view and the actions above each
/// test in its source do. Each "Test NAME with ..." sentence in the project's story.ni is a
/// test. To run them, the project is built with predictable random numbers, and each is played
/// from the story's start, by sending <c>test NAME</c>, so that Inform plays the script itself,
/// as in the Inform apps, with the clock and the interpreter's random numbers fixed. What the
/// story prints is compared with the output expected of it, kept in the project's
/// <c>.materials/Tests/NAME.txt</c>, as the extension keeps it.
/// <para>
/// A test's first run records its expected output. Later output is judged against it as
/// Inform's intest judges a test, turn by turn: a difference fails the test, with intest's
/// report of each turn which differs; Accept makes the latest output the expected output
/// when the change is intended. A test can also be played, recording it in the Skein.
/// </para>
/// </summary>
public sealed partial class TestsPane : DockPanel
{
    private readonly Func<(string Project, string Source)?> source;
    private readonly Func<Task<string?>> buildForTesting;
    private readonly Func<IReadOnlyList<string>, Task> play;
    private readonly Action<int> goToLine;
    private readonly Action<string> openFile;
    private readonly Action<string> say;
    private readonly ListBox list = new();
    private readonly TextBox details = new()
    {
        IsReadOnly = true,
        AcceptsReturn = true,
        TextWrapping = TextWrapping.Wrap,
        FontFamily = new FontFamily(IdeSettings.MonospacedFonts),
    };
    private readonly Button runAll = new() { Content = "Run All" };
    private readonly TextBlock summary = new() { VerticalAlignment = VerticalAlignment.Center, Opacity = 0.75 };
    private readonly Dictionary<string, TestRun> runs = new(StringComparer.Ordinal);
    private string? project;
    private CancellationTokenSource? running;

    /// <param name="source">The project being edited and its story.ni as it now stands, edited or not; null if there is none.</param>
    /// <param name="buildForTesting">Builds the project for testing, for its story file: null if it did not build.</param>
    /// <param name="play">Builds the project and plays its story, first playing these commands, recording the play in the Skein.</param>
    /// <param name="goToLine">Shows a line of the project's story.ni.</param>
    /// <param name="openFile">Opens a file in an editor.</param>
    /// <param name="say">Says how something went, in a line of the IDE's status.</param>
    public TestsPane(Func<(string Project, string Source)?> source, Func<Task<string?>> buildForTesting,
        Func<IReadOnlyList<string>, Task> play, Action<int> goToLine, Action<string> openFile, Action<string> say)
    {
        this.source = source;
        this.buildForTesting = buildForTesting;
        this.play = play;
        this.goToLine = goToLine;
        this.openFile = openFile;
        this.say = say;
        runAll.Click += async (_, _) => await RunAsync(Tests().Select(t => t.Name).ToList());
        var bar = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 10,
            Margin = new Thickness(8, 6),
            Children = { runAll, summary },
        };
        SetDock(bar, Dock.Top);
        Children.Add(bar);
        var splitter = new GridSplitter { ResizeDirection = GridResizeDirection.Rows, Height = 4 };
        var body = new Grid { RowDefinitions = new RowDefinitions("*,Auto,*") };
        Grid.SetRow(list, 0);
        Grid.SetRow(splitter, 1);
        var scroller = new ScrollViewer { Content = details, Margin = new Thickness(8, 4) };
        Grid.SetRow(scroller, 2);
        body.Children.AddRange([list, splitter, scroller]);
        Children.Add(body);
        list.SelectionChanged += (_, _) => ShowDetails();
        list.DoubleTapped += (_, _) =>
        {
            if (list.SelectedItem is ListBoxItem { Tag: ProjectTest test }) goToLine(test.Line + 1);
        };
    }

    /// <summary>Raised when tests start or stop running: <see cref="IsRunning"/> changes.</summary>
    public event Action? RunningChanged;

    /// <summary>Whether tests are running, which <see cref="Cancel"/> can stop.</summary>
    public bool IsRunning => running is not null;

    /// <summary>Stops the tests running.</summary>
    public void Cancel() => running?.Cancel();

    /// <summary>Lists the tests of the project as its source now stands.</summary>
    /// <param name="choose">The test to choose, if not the one chosen now.</param>
    public void Refresh(string? choose = null)
    {
        if (source() is not { } now)
        {
            project = null;
            runs.Clear();
            list.Items.Clear();
            Summarize();
            return;
        }
        if (now.Project != project)
        {
            project = now.Project;
            runs.Clear();
        }
        var chosen = choose ?? ((list.SelectedItem as ListBoxItem)?.Tag is ProjectTest c ? c.Name : null);
        list.Items.Clear();
        foreach (var test in FindTests(now.Source))
        {
            var item = new ListBoxItem { Tag = test, Content = Row(test) };
            list.Items.Add(item);
            if (test.Name == chosen) list.SelectedItem = item;
        }
        Summarize();
        ShowDetails();
    }

    private List<ProjectTest> Tests() => source() is { } now ? FindTests(now.Source) : [];

    private Control Row(ProjectTest test)
    {
        runs.TryGetValue(test.Name, out var run);
        var name = new TextBlock { Text = "test " + test.Name, VerticalAlignment = VerticalAlignment.Center, MinWidth = 140 };
        var state = new TextBlock
        {
            Text = run is null ? "not run" : Describe(run.State),
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = run?.State switch
            {
                TestState.Failed => Brushes.IndianRed,
                TestState.Errored => Brushes.DarkOrange,
                TestState.Passed or TestState.Recorded or TestState.Accepted => Brushes.MediumSeaGreen,
                _ => null,
            },
            Opacity = run is null ? 0.6 : 1,
        };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
        buttons.Children.Add(Action("Run", $"Run \u201ctest {test.Name}\u201d and compare what it prints with what is expected",
            async () => await RunAsync([test.Name]), !IsRunning));
        buttons.Children.Add(Action("Play", $"Play the story, then \u201ctest {test.Name}\u201d, recording it in the Skein",
            async () => await play(["test " + test.Name]), !IsRunning));
        if (run is { State: TestState.Failed })
            buttons.Children.Add(Action("Accept", "Expect what the test printed last", () => Accept(test.Name), true));
        if (project is not null && File.Exists(ExpectedFile(project, test.Name)))
            buttons.Children.Add(Action("Expected", $"Open what \u201ctest {test.Name}\u201d is expected to print",
                () => openFile(ExpectedFile(project, test.Name)), true));
        var row = new DockPanel { LastChildFill = false };
        SetDock(name, Dock.Left);
        SetDock(buttons, Dock.Right);
        row.Children.AddRange([name, buttons, state]);
        SetDock(state, Dock.Left);
        return row;
    }

    private static Button Action(string text, string tip, Action action, bool enabled)
    {
        var button = new Button { Content = text, IsEnabled = enabled, Padding = new Thickness(8, 2) };
        ToolTip.SetTip(button, tip);
        button.Click += (_, _) => action();
        return button;
    }

    private static string Describe(TestState state) => state switch
    {
        TestState.Passed => "passed",
        TestState.Failed => "differs from what is expected",
        TestState.Recorded => "recorded as what is expected",
        TestState.Accepted => "output accepted",
        _ => "could not run",
    };

    private void Summarize()
    {
        var tests = list.Items.Count;
        var failed = runs.Values.Count(r => r.State == TestState.Failed);
        summary.Text = tests == 0
            ? "No tests: a sentence such as \u201cTest me with \"north / take ball\".\u201d in the source makes one."
            : failed > 0 ? $"{tests} test(s), {failed} differing" : $"{tests} test(s)";
        runAll.IsEnabled = tests > 0 && !IsRunning;
    }

    private void ShowDetails()
    {
        if (list.SelectedItem is not ListBoxItem { Tag: ProjectTest test })
        {
            details.Text = list.Items.Count > 0 ? "Choose a test to see how it last ran. Double-click it to see it in the source." : "";
            return;
        }
        if (!runs.TryGetValue(test.Name, out var run))
        {
            details.Text = $"\u201ctest {test.Name}\u201d has not been run.";
            return;
        }
        var text = new StringBuilder();
        switch (run.State)
        {
            case TestState.Failed:
                text.Append("What \u201ctest ").Append(test.Name)
                    .Append("\u201d printed differs from what was expected. If the change is intended, use Accept.\n\n")
                    .Append(run.Report).Append("\n\nWhat it printed:\n\n");
                break;
            case TestState.Recorded:
                text.Append("The first run: this is now the expected output, in ").Append(run.File).Append(".\n\n");
                break;
            case TestState.Errored:
                text.Append(run.Report);
                break;
        }
        text.Append(run.Output);
        details.Text = text.ToString();
    }

    /// <summary>Runs tests by name, after building the project for testing.</summary>
    private async Task RunAsync(IReadOnlyList<string> names)
    {
        if (IsRunning || names.Count == 0 || project is null) return;
        var folder = project;
        string? choose = null;
        var cancellation = new CancellationTokenSource();
        running = cancellation;
        RunningChanged?.Invoke();
        Refresh();
        try
        {
            var storyFile = await buildForTesting();
            if (storyFile is null)
            {
                foreach (var name in names) runs[name] = new TestRun(TestState.Errored, "", "The project did not build: see its problems.", null);
                return;
            }
            var story = await File.ReadAllBytesAsync(storyFile, cancellation.Token);
            var options = Player.FixedOptions(storyFile);
            for (var i = 0; i < names.Count; i++)
            {
                var name = names[i];
                say(names.Count == 1 ? $"Running test {name}" : $"Running test {name} ({i + 1} of {names.Count})");
                var turns = await Task.Run(() => PlaySession.ReplayAsync(story, ["test " + name], options, cancellation.Token),
                    cancellation.Token);
                var output = SkeinText.Normalize(turns.Count > 1 ? turns[1].Pause.MainWindowText() : "");
                runs[name] = await Task.Run(() => Judge(folder, name, output), cancellation.Token);
                Refresh();
            }
            var failed = names.Count(n => runs.TryGetValue(n, out var r) && r.State == TestState.Failed);
            // What is worth reading first: a test that differs, or else the test run
            choose = names.FirstOrDefault(n => runs.TryGetValue(n, out var r) && r.State == TestState.Failed) ?? names[0];
            say(failed == 0
                ? names.Count == 1 ? $"test {names[0]}: {Describe(runs[names[0]].State)}" : $"{names.Count} tests run: none differs"
                : $"{names.Count} test(s) run: {failed} differ(s) from what is expected");
        }
        catch (OperationCanceledException)
        {
            say("The tests were stopped.");
        }
        catch (Exception e) when (e is IOException or InvalidDataException or InvalidOperationException or UnauthorizedAccessException)
        {
            foreach (var name in names.Where(n => !runs.ContainsKey(n)))
                runs[name] = new TestRun(TestState.Errored, "", "The test could not be run: " + e.Message, null);
            say("The tests could not be run: " + e.Message);
        }
        finally
        {
            cancellation.Dispose();
            if (running == cancellation) running = null;
            RunningChanged?.Invoke();
            Refresh(choose);
        }
    }

    /// <summary>Compares a test's output with what is expected of it, recording it if nothing is yet.</summary>
    internal static TestRun Judge(string project, string name, string output)
    {
        var file = ExpectedFile(project, name);
        if (!File.Exists(file))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, output);
            return new TestRun(TestState.Recorded, output, "", file);
        }
        var expected = SkeinText.Normalize(File.ReadAllText(file));
        if (expected == output) return new TestRun(TestState.Passed, output, "", file);
        // Turn by turn, as intest judges it, which forgives a banner of another day
        var match = TranscriptMatcher.Match(output, expected);
        return new TestRun(match.Matches ? TestState.Passed : TestState.Failed, output, match.Report.TrimEnd(), file);
    }

    /// <summary>Makes a test's latest output its expected output.</summary>
    private void Accept(string name)
    {
        if (project is null || !runs.TryGetValue(name, out var run)) return;
        var file = ExpectedFile(project, name);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, run.Output);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            say("The output could not be accepted: " + e.Message);
            return;
        }
        runs[name] = run with { State = TestState.Accepted, Report = "" };
        say($"The latest output of \u201ctest {name}\u201d is now what is expected.");
        Refresh();
    }

    /// <summary>The file of a test's expected output: the project's <c>.materials/Tests/NAME.txt</c>, as the extension keeps it.</summary>
    internal static string ExpectedFile(string project, string test)
    {
        var materials = Path.ChangeExtension(Path.TrimEndingDirectorySeparator(project), ".materials");
        return Path.Combine(materials, "Tests", UnsafeInName().Replace(test, "_") + ".txt");
    }

    /// <summary>The tests a source text defines, in order: their names, and the line of each, from 0.</summary>
    internal static List<ProjectTest> FindTests(string text)
    {
        var tests = new List<ProjectTest>();
        foreach (Match m in TestSentence().Matches(text))
        {
            var line = 0;
            for (var i = 0; i < m.Index; i++)
                if (text[i] == '\n') line++;
            tests.Add(new ProjectTest(m.Groups[1].Value.Trim(), line));
        }
        return tests;
    }

    /// <summary>A "Test me with ..." sentence, at the start of a line, as the extension finds one.</summary>
    [GeneratedRegex("^[ \\t]*Test[ \\t]+(.+?)[ \\t]+with[ \\t]+\"", RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.ECMAScript)]
    private static partial Regex TestSentence();

    [GeneratedRegex(@"[^\w -]", RegexOptions.ECMAScript)]
    private static partial Regex UnsafeInName();
}

/// <summary>A test in a project's source: its name, and its sentence's line, from 0.</summary>
internal sealed record ProjectTest(string Name, int Line);

/// <summary>How a test last ran.</summary>
internal enum TestState
{
    Passed,
    Failed,
    Recorded,
    Errored,
    Accepted,
}

/// <summary>A test's last run: how it went, what it printed, intest's report if it differed, and its expected-output file.</summary>
internal sealed record TestRun(TestState State, string Output, string Report, string? File);
