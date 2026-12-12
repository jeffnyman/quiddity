// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Threading;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.TextMate;
using TextMateSharp.Grammars;

namespace Quiddity.Ide;

/// <summary>
/// The IDE's one window: a project's source files on the left, open in tabs in the middle,
/// its pages (the Results of the last build, its Index, the manuals) on the right, and the
/// progress and problems of a build along the bottom. Every panel but the editors can be
/// closed, and each is sized by dragging its edge: nothing here is bound to the Inform
/// apps' two facing pages (see docs/ide/design.md).
/// </summary>
public sealed partial class MainWindow : Window
{
    private readonly PageServer server = new();
    private readonly Grid body = new();
    private readonly ListBox files = new();
    private readonly TabControl editors = new();
    private readonly TabControl pages = new();
    private readonly NativeWebView results = new();
    private readonly NativeWebView index = new();
    private readonly NativeWebView manuals = new();
    private readonly NativeWebView storyView = new();
    private readonly TabItem storyTab = new() { Header = "Story" };
    private readonly Player player;
    private readonly TextBlock stage = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0) };
    private readonly ProgressBar progress = new() { Minimum = 0, Maximum = 100, Width = 160, IsVisible = false };
    private readonly ListBox problems = new();
    private readonly ToggleButton showFiles = Toggle("Files");
    private readonly ToggleButton showPages = Toggle("Pages");
    private readonly ToggleButton showOutput = Toggle("Output");
    private readonly Button build = new() { Content = "Build" };
    private readonly Button play = new() { Content = "Play" };
    private readonly Button cancel = new() { Content = "Cancel", IsEnabled = false };
    private readonly List<OpenFile> open = [];
    private readonly IdeSettings settings = IdeSettings.Load();
    private SettingsWindow? settingsWindow;
    private InformGrammars grammars;
    private InformProject? project;
    private CancellationTokenSource? building;
    private string? manualsFolder;
    private bool manualsShown;

    public MainWindow(string? projectPath, bool buildAtOnce = false, string? page = null, bool playAtOnce = false)
    {
        Title = "Quiddity";
        Width = 1400;
        Height = 900;
        Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://quiddity-ide/Assets/quiddity-icon.png")));
        grammars = new InformGrammars(IsDark ? ThemeName.DarkPlus : ThemeName.LightPlus);
        // The images every page shares: the Results' and the Index's as much as the manuals'
        server.Zoom = settings.PagesZoom;
        server.Mount("imagery", Path.Combine(AppContext.BaseDirectory, "Resources", "Imagery"));
        // The VS Code extension's play pane, which stories are played in
        server.Mount("play", Path.Combine(AppContext.BaseDirectory, "Play"));
        player = new Player(storyView, server, AskForFileNameAsync);
        player.RunningChanged += ShowRunning;

        var openProject = new Button { Content = "Open Project..." };
        openProject.Click += async (_, _) => await ChooseProjectAsync();
        build.Click += async (_, _) => await BuildAsync();
        play.Click += async (_, _) => await PlayAsync();
        cancel.Click += (_, _) =>
        {
            if (building is not null) building.Cancel();
            else player.Interrupt();
        };
        foreach (var toggle in new[] { showFiles, showPages, showOutput }) toggle.IsCheckedChanged += (_, _) => Arrange();
        var toolbar = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Margin = new Thickness(6),
            Children = { openProject, build, play, cancel, progress, stage },
        };
        var showSettings = new Button { Content = "Settings..." };
        showSettings.Click += (_, _) => ShowSettings();
        var panels = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(6) };
        panels.Children.AddRange([showFiles, showPages, showOutput, showSettings]);
        var top = new DockPanel();
        DockPanel.SetDock(panels, Dock.Right);
        top.Children.Add(panels);
        top.Children.Add(toolbar);

        files.SelectionChanged += (_, _) =>
        {
            if (files.SelectedItem is ListBoxItem { Tag: SourceFile file }) Open(file);
        };
        problems.DoubleTapped += (_, _) =>
        {
            if (problems.SelectedItem is ListBoxItem { Tag: ProblemLocation at }) GoTo(at.File, at.Line);
        };
        pages.Items.Add(new TabItem { Header = "Results", Content = results });
        pages.Items.Add(new TabItem { Header = "Index", Content = index });
        pages.Items.Add(new TabItem { Header = "Documentation", Content = manuals });
        storyTab.Content = storyView;
        pages.Items.Add(storyTab);
        pages.SelectionChanged += async (_, _) =>
        {
            if (pages.SelectedIndex == 2) await ShowManualsAsync(null);
        };
        foreach (var view in new[] { results, index, manuals, storyView })
        {
            view.NavigationStarted += OnNavigationStarted;
            view.WebMessageReceived += OnWebMessage;
        }

        var root = new DockPanel();
        DockPanel.SetDock(top, Dock.Top);
        root.Children.Add(top);
        root.Children.Add(body);
        Content = root;
        Arrange();

        ActualThemeVariantChanged += (_, _) => Recolor();
        Closed += (_, _) =>
        {
            building?.Cancel();
            player.Dispose();
            server.Dispose();
        };
        if (projectPath is not null) Load(new InformProject(projectPath));
        Opened += async (_, _) =>
        {
            if (playAtOnce) await PlayAsync();
            else if (buildAtOnce) await BuildAsync();
            switch (page)
            {
                case "results": pages.SelectedIndex = 0; break;
                case "index": pages.SelectedIndex = 1; break;
                case "documentation": await ShowManualsAsync(null); break;
            }
        };
    }

    private bool IsDark => ActualThemeVariant == ThemeVariant.Dark;

    private static ToggleButton Toggle(string text) => new() { Content = text, IsChecked = true };

    // The layout

    /// <summary>
    /// Lays out the panels shown: the files, editors and pages side by side, each with a
    /// splitter to size it, above the output. A closed panel takes no room at all.
    /// </summary>
    private void Arrange()
    {
        body.Children.Clear();
        body.ColumnDefinitions.Clear();
        body.RowDefinitions.Clear();
        body.RowDefinitions.Add(new RowDefinition(GridLength.Star));
        var output = OutputPanel();
        if (showOutput.IsChecked == true)
        {
            body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            body.RowDefinitions.Add(new RowDefinition(new GridLength(180)));
            Place(new GridSplitter { ResizeDirection = GridResizeDirection.Rows, Height = 4 }, 1, 0);
            Place(output, 2, 0);
        }
        var columns = new List<(Control Panel, GridLength Width)>();
        if (showFiles.IsChecked == true) columns.Add((Framed("Source", files), new GridLength(220)));
        columns.Add((editors, new GridLength(1, GridUnitType.Star)));
        if (showPages.IsChecked == true) columns.Add((pages, new GridLength(1, GridUnitType.Star)));
        var column = 0;
        for (var i = 0; i < columns.Count; i++)
        {
            if (i > 0)
            {
                body.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                Place(new GridSplitter { ResizeDirection = GridResizeDirection.Columns, Width = 4 }, 0, column++);
            }
            body.ColumnDefinitions.Add(new ColumnDefinition(columns[i].Width));
            Place(columns[i].Panel, 0, column++);
        }
        if (showOutput.IsChecked == true)
        {
            foreach (var child in body.Children.Where(c => Grid.GetRow(c) > 0)) Grid.SetColumnSpan(child, column);
        }
    }

    private void Place(Control control, int row, int column)
    {
        if (control.Parent is Panel parent) parent.Children.Remove(control);
        else if (control.Parent is Decorator decorator) decorator.Child = null;
        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        body.Children.Add(control);
    }

    private Border? framedFiles;

    private Control Framed(string title, Control content)
    {
        if (framedFiles is not null) return framedFiles;
        var panel = new DockPanel();
        var heading = new TextBlock { Text = title, FontWeight = FontWeight.SemiBold, Margin = new Thickness(8, 6) };
        DockPanel.SetDock(heading, Dock.Top);
        panel.Children.Add(heading);
        panel.Children.Add(content);
        return framedFiles = new Border { Child = panel };
    }

    private DockPanel? outputPanel;

    private DockPanel OutputPanel()
    {
        if (outputPanel is not null) return outputPanel;
        outputPanel = new DockPanel();
        var heading = new TextBlock { Text = "Problems", FontWeight = FontWeight.SemiBold, Margin = new Thickness(8, 6) };
        DockPanel.SetDock(heading, Dock.Top);
        outputPanel.Children.Add(heading);
        outputPanel.Children.Add(problems);
        return outputPanel;
    }

    // Projects and files

    private async Task ChooseProjectAsync()
    {
        var chosen = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Open an Inform project (a .inform folder)",
            AllowMultiple = false,
        });
        if (chosen is [var folder] && folder.TryGetLocalPath() is { } path) Load(new InformProject(path));
    }

    private void Load(InformProject loaded)
    {
        if (!File.Exists(loaded.Story))
        {
            stage.Text = $"No source text in {loaded.Path}";
            return;
        }
        project = loaded;
        Title = $"{loaded.Name} - Quiddity";
        open.Clear();
        editors.Items.Clear();
        server.Mount("index", loaded.IndexFolder);
        server.Mount("build", Path.Combine(loaded.Path, "Build"));
        RefreshFiles();
        Open(loaded.SourceFiles()[0]);
        if (File.Exists(Path.Combine(loaded.IndexFolder, "Welcome.html"))) index.Navigate(server.Address("index", "Welcome.html"));
    }

    private void RefreshFiles()
    {
        if (project is null) return;
        files.Items.Clear();
        foreach (var file in project.SourceFiles())
        {
            var label = new StackPanel { Spacing = 0 };
            label.Children.Add(new TextBlock { Text = file.Name, FontStyle = file.Exists ? FontStyle.Normal : FontStyle.Italic });
            if (file.Heading is not null)
                label.Children.Add(new TextBlock { Text = file.Heading, FontSize = 11, Opacity = 0.7, TextTrimming = TextTrimming.CharacterEllipsis });
            files.Items.Add(new ListBoxItem { Content = label, Tag = file });
        }
    }

    /// <summary>
    /// Opens a source file in a tab of its own, or brings its tab forward. A file a heading
    /// names but which does not yet exist is begun as upstream requires: with that heading.
    /// </summary>
    private OpenFile Open(SourceFile file)
    {
        var already = open.Find(o => string.Equals(o.File.Path, file.Path, StringComparison.OrdinalIgnoreCase));
        if (already is not null)
        {
            editors.SelectedItem = already.Tab;
            return already;
        }
        var text = file.Exists ? File.ReadAllText(file.Path) : file.Heading is { } heading ? heading + "\n\n" : "";
        var editor = new TextEditor
        {
            Document = new TextDocument(text),
            ShowLineNumbers = true,
            WordWrap = true,
            FontSize = settings.EditorFontSize,
            FontFamily = new FontFamily(settings.EditorFont),
            Padding = new Thickness(4),
        };
        editor.Options.IndentationSize = 4;
        editor.Options.ConvertTabsToSpaces = false;
        var o = new OpenFile(file, editor, new TabItem());
        o.Install(grammars);
        o.Tab.Content = editor;
        o.Saved(file.Exists);
        editor.TextChanged += (_, _) => o.Saved(false);
        open.Add(o);
        editors.Items.Add(o.Tab);
        editors.SelectedItem = o.Tab;
        return o;
    }

    private void SaveAll()
    {
        var mainSaved = false;
        foreach (var o in open.Where(o => o.Dirty))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(o.File.Path)!);
            File.WriteAllText(o.File.Path, o.Editor.Text);
            o.Saved(true);
            mainSaved |= project is not null && o.File.Path == project.Story;
        }
        if (mainSaved || open.Count > 0) RefreshFiles();
    }

    /// <summary>Shows a line of a source file, from a problem or a link: a path, or <c>story.ni</c> and the like.</summary>
    private void GoTo(string file, int line)
    {
        if (project is null) return;
        var path = project.Resolve(file);
        var source = project.SourceFiles().FirstOrDefault(f => string.Equals(f.Path, path, StringComparison.OrdinalIgnoreCase))
                     ?? new SourceFile(path, Path.GetFileName(path), null);
        var o = Open(source);
        var at = Math.Clamp(line, 1, o.Editor.Document.LineCount);
        o.Editor.TextArea.Caret.Line = at;
        o.Editor.TextArea.Caret.Column = 1;
        o.Editor.ScrollTo(at, 1);
        o.Editor.Focus();
    }

    // Settings

    private void ShowSettings()
    {
        if (settingsWindow is not null)
        {
            settingsWindow.Activate();
            return;
        }
        settingsWindow = new SettingsWindow(settings, ApplySettings) { Icon = Icon };
        settingsWindow.Closed += (_, _) => settingsWindow = null;
        settingsWindow.Show(this);
    }

    /// <summary>Shows the settings as they now are in every editor, and keeps them for the next run.</summary>
    private void ApplySettings()
    {
        settings.Tidy();
        foreach (var o in open)
        {
            o.Editor.FontFamily = new FontFamily(settings.EditorFont);
            o.Editor.FontSize = settings.EditorFontSize;
        }
        if (server.Zoom != settings.PagesZoom)
        {
            server.Zoom = settings.PagesZoom;
            foreach (var view in new[] { results, index, manuals }) _ = ZoomAsync(view, settings.PagesZoom);
        }
        settings.Save();
    }

    /// <summary>Resizes the page a view shows now; the pages it shows next are served at the new size.</summary>
    private static async Task ZoomAsync(NativeWebView view, int percent)
    {
        try
        {
            await view.InvokeScript(PageServer.ZoomScript(percent));
        }
        catch (Exception e) when (e is InvalidOperationException or NotSupportedException)
        {
            // A view which has shown nothing yet has nothing to resize
        }
    }

    private void Resize(double by)
    {
        settings.EditorFontSize = by == 0 ? IdeSettings.DefaultFontSize : settings.EditorFontSize + by;
        ApplySettings();
    }

    private void Recolor()
    {
        grammars = new InformGrammars(IsDark ? ThemeName.DarkPlus : ThemeName.LightPlus);
        foreach (var o in open) o.Install(grammars);
    }

    // Building

    /// <summary>Builds the project, showing its progress and its problems; true if the build succeeded.</summary>
    private async Task<bool> BuildAsync()
    {
        if (project is null || building is not null) return false;
        SaveAll();
        building = new CancellationTokenSource();
        build.IsEnabled = false;
        play.IsEnabled = false;
        cancel.IsEnabled = true;
        progress.IsVisible = true;
        progress.Value = 0;
        problems.Items.Clear();
        var token = building.Token;
        var story = Story.FromProject(project.Path);
        var reporter = new Progress<CompilationProgress>(p =>
        {
            stage.Text = p.Stage;
            if (p.Percent is { } percent) progress.Value = percent;
        });
        var clock = Stopwatch.StartNew();
        try
        {
            var result = await Task.Run(() => new CompilationContext().Build(story, reporter, token), token);
            ShowResult(result, clock.Elapsed);
            return result.Succeeded;
        }
        catch (OperationCanceledException)
        {
            stage.Text = "Build cancelled";
        }
        catch (Exception e) when (e is IOException or InvalidOperationException or UnauthorizedAccessException)
        {
            stage.Text = "The build failed: " + e.Message;
        }
        finally
        {
            building.Dispose();
            building = null;
            build.IsEnabled = true;
            play.IsEnabled = true;
            cancel.IsEnabled = player.IsRunning;
            progress.IsVisible = false;
        }
        return false;
    }

    // Playing

    /// <summary>Builds the project and, if it builds, plays the story from its start in the Story tab.</summary>
    private async Task PlayAsync()
    {
        if (project is null || building is not null) return;
        if (!await BuildAsync()) return;
        var storyFile = StoryFile(project);
        if (storyFile is null)
        {
            stage.Text = "The build made no story file to play.";
            return;
        }
        if (showPages.IsChecked != true) showPages.IsChecked = true;
        pages.SelectedItem = storyTab;
        var starting = player.StartAsync(storyFile, IdeSettings.DefaultFontSize * settings.PagesZoom / 100.0, IsDark);
        // The player types into the story, not the source
        storyView.Focus();
        await starting;
    }

    /// <summary>The story file the last build made: the newest in the project's Build folder.</summary>
    private static string? StoryFile(InformProject project) =>
        new[] { "output.ulx", "output.z8", "output.z5" }
            .Select(name => Path.Combine(project.Path, "Build", name))
            .Where(File.Exists)
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .FirstOrDefault();

    private void ShowRunning()
    {
        cancel.IsEnabled = building is not null || player.IsRunning;
    }

    private async Task<string?> AskForFileNameAsync(FileNameRequest request)
    {
        var folder = project is null ? "" : Path.Combine(project.Path, "Build");
        return await new FileNameWindow(request, folder).ShowDialog<string?>(this);
    }

    private void ShowResult(BuildResult result, TimeSpan elapsed)
    {
        foreach (var problem in result.Problems)
        {
            var at = problem.Location;
            var where = at is null ? "" : $"{Path.GetFileName(at.File)}, line {at.Line}: ";
            problems.Items.Add(new ListBoxItem
            {
                Content = new TextBlock { Text = where + problem.Message, TextWrapping = TextWrapping.Wrap },
                Tag = at,
            });
        }
        // A build can fail with no problem in the source, as when a tool cannot run: say what it said
        if (!result.Succeeded && result.Problems.Count == 0)
        {
            var said = string.Join('\n', result.Output.Split('\n').TakeLast(12)).Trim();
            problems.Items.Add(new ListBoxItem { Content = new TextBlock { Text = said, TextWrapping = TextWrapping.Wrap } });
            showOutput.IsChecked = true;
        }
        stage.Text = result.Succeeded
            ? $"Built in {elapsed.TotalSeconds:0.0} s"
            : result.Problems.Count > 0 ? $"{result.Problems.Count} problem(s)" : "The build failed";
        if (File.Exists(Path.Combine(project!.Path, "Build", "Problems.html")))
        {
            results.Navigate(server.Address("build", "Problems.html"));
            if (showPages.IsChecked == true) pages.SelectedIndex = 0;
        }
        if (result.Succeeded) index.Navigate(server.Address("index", "Welcome.html"));
        if (result.Problems.Count > 0) showOutput.IsChecked = true;
    }

    // Pages

    /// <summary>
    /// Follows the Inform apps' own kinds of link, which no browser can: <c>source:</c> to a
    /// line of the source, <c>inform:</c> into the manuals; and opens links to the web in the
    /// system's browser. Links between the pages served go ahead as in any browser.
    /// </summary>
    private void OnNavigationStarted(object? sender, WebViewNavigationStartingEventArgs e)
    {
        var target = e.Request?.OriginalString ?? "";
        if (e.Request is null || server.Find(e.Request) is not null || target.StartsWith("about:", StringComparison.Ordinal)) return;
        e.Cancel = true;
        var source = SourceLink().Match(target);
        if (source.Success)
        {
            var file = Uri.UnescapeDataString(source.Groups["file"].Value);
            Dispatcher.UIThread.Post(() => GoTo(file, int.Parse(source.Groups["line"].Value, System.Globalization.CultureInfo.InvariantCulture)));
            return;
        }
        var manual = ManualLink().Match(target);
        if (manual.Success)
        {
            Dispatcher.UIThread.Post(async () => await ShowManualsAsync(manual.Groups["page"].Value + manual.Groups["hash"].Value));
            return;
        }
        if (e.Request.Scheme is "http" or "https") _ = Launcher.LaunchUriAsync(e.Request);
        else stage.Text = "Not yet followed: " + target;
    }

    /// <summary>
    /// A message from a page: from the play pane, for the player; or a call of the pages'
    /// <c>window.Project</c>, for now only pasting an example's code into the source.
    /// </summary>
    private void OnWebMessage(object? sender, WebMessageReceivedEventArgs e)
    {
        try
        {
            using var message = JsonDocument.Parse(e.Body ?? "");
            var root = message.RootElement;
            if (root.TryGetProperty("type", out var type) && type.GetString() == "play" &&
                root.TryGetProperty("message", out var played))
            {
                var forPlayer = played.Clone();
                Dispatcher.UIThread.Post(() => player.Receive(forPlayer));
                return;
            }
            var call = root.GetProperty("call").GetString();
            var args = root.GetProperty("args").EnumerateArray().Select(a => a.GetString() ?? "").ToArray();
            Dispatcher.UIThread.Post(() =>
            {
                if (call == "pasteCode" && args.Length > 0 && editors.SelectedItem is TabItem tab &&
                    open.Find(o => o.Tab == tab) is { } o)
                {
                    o.Editor.Document.Insert(o.Editor.CaretOffset, DecodePasteCode(args[0]));
                    o.Editor.Focus();
                }
                else
                {
                    stage.Text = $"Not yet done: {call}";
                }
            });
        }
        catch (JsonException)
        {
        }
        catch (KeyNotFoundException)
        {
        }
    }

    /// <summary>Paste code escapes characters as [=0xNNNN=]; turns them back.</summary>
    private static string DecodePasteCode(string code) =>
        PasteEscape().Replace(code, m => ((char)Convert.ToInt32(m.Groups[1].Value, 16)).ToString());

    /// <summary>
    /// Shows the manuals, at a page if one is given, making them first if they have not been
    /// made: from the documentation set beside the IDE, once for each version of it.
    /// </summary>
    private async Task ShowManualsAsync(string? page)
    {
        if (manualsFolder is null)
        {
            stage.Text = "Making the manuals...";
            try
            {
                manualsFolder = await Task.Run(MakeManuals);
            }
            catch (InvalidOperationException e)
            {
                stage.Text = e.Message;
                return;
            }
            stage.Text = "";
            server.Mount("docs", manualsFolder);
        }
        if (showPages.IsChecked != true) showPages.IsChecked = true;
        pages.SelectedIndex = 2;
        // Choosing the tab again keeps the page it shows
        if (page is null && manualsShown) return;
        manualsShown = true;
        manuals.Navigate(server.Address("docs", page ?? "index.html"));
    }

    private static string MakeManuals()
    {
        var resources = Path.Combine(AppContext.BaseDirectory, "Resources");
        var set = Path.Combine(resources, "Documentation");
        var manual = Path.Combine(set, "Writing with Inform.md");
        if (!File.Exists(manual)) throw new InvalidOperationException($"The sources of the manuals were not found, in {set}.");
        var destination = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Quiddity", "Documentation");
        var stamp = typeof(MainWindow).Assembly.GetName().Version + " " +
                    File.GetLastWriteTimeUtc(manual).Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var stampFile = Path.Combine(destination, "quiddity-documentation.txt");
        if (File.Exists(stampFile) && File.ReadAllText(stampFile) == stamp) return destination;
        var fresh = destination + ".new";
        if (Directory.Exists(fresh)) Directory.Delete(fresh, true);
        Directory.CreateDirectory(fresh);
        var result = new CompilationContext().MakeDocumentation(set, fresh);
        if (!result.Succeeded) throw new InvalidOperationException("The manuals could not be made.");
        File.WriteAllText(Path.Combine(fresh, "quiddity-documentation.txt"), stamp);
        if (Directory.Exists(destination)) Directory.Delete(destination, true);
        Directory.Move(fresh, destination);
        return destination;
    }

    protected override async void OnKeyDown(KeyEventArgs e)
    {
        var command = e.KeyModifiers.HasFlag(KeyModifiers.Control) || e.KeyModifiers.HasFlag(KeyModifiers.Meta);
        if (command && e.Key == Key.S)
        {
            SaveAll();
            e.Handled = true;
        }
        else if (command && e.Key is Key.OemPlus or Key.Add)
        {
            Resize(1);
            e.Handled = true;
        }
        else if (command && e.Key is Key.OemMinus or Key.Subtract)
        {
            Resize(-1);
            e.Handled = true;
        }
        else if (command && e.Key is Key.D0 or Key.NumPad0)
        {
            Resize(0);
            e.Handled = true;
        }
        else if (command && e.Key == Key.R)
        {
            e.Handled = true;
            await PlayAsync();
        }
        else if (e.Key == Key.F5 || (command && e.Key == Key.B))
        {
            e.Handled = true;
            await BuildAsync();
        }
        base.OnKeyDown(e);
    }

    [GeneratedRegex(@"^source:(?<file>[^#]*)#line(?<line>\d+)", RegexOptions.CultureInvariant)]
    private static partial Regex SourceLink();

    [GeneratedRegex(@"^inform:/(?<page>[^/#?]+\.html)(?<hash>#.*)?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ManualLink();

    [GeneratedRegex(@"\[=0x([0-9A-Fa-f]{4})=\]", RegexOptions.CultureInvariant)]
    private static partial Regex PasteEscape();

    /// <summary>A source file open in a tab.</summary>
    private sealed class OpenFile(SourceFile file, TextEditor editor, TabItem tab)
    {
        private TextMate.Installation? coloring;

        public SourceFile File { get; } = file;
        public TextEditor Editor { get; } = editor;
        public TabItem Tab { get; } = tab;
        public bool Dirty { get; private set; }

        public void Saved(bool saved)
        {
            Dirty = !saved;
            Tab.Header = File.Name + (Dirty ? " •" : "");
        }

        public void Install(InformGrammars grammars)
        {
            coloring?.Dispose();
            coloring = Editor.InstallTextMate(grammars);
            coloring.SetTheme(grammars.LoadTheme(grammars.Theme));
            if (InformGrammars.ScopeFor(File.Path) is { } scope) coloring.SetGrammar(scope);
        }
    }
}
