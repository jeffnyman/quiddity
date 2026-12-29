// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Threading;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.TextMate;
using TextMateSharp.Grammars;

namespace Quiddity.Cosm;

/// <summary>
/// The IDE's one window: a project's source files on the left, open in tabs in the middle,
/// its pages (the Results of the last build, its Index, the manuals) on the right. The
/// Results show a build's problems, each linked to its line. Every panel but the editors can be
/// closed, and each is sized by dragging its edge: nothing here is bound to the Inform
/// apps' two facing pages (see docs/cosm/design.md).
/// </summary>
public sealed partial class MainWindow : Window
{
    private readonly PageServer server = new();
    private readonly Grid body = new();
    private readonly ListBox files = new() { MaxHeight = 280 };
    private readonly TreeView extensionTree = new();
    private readonly TabControl editors = new();
    /// <summary>Whether the window may close with files not saved, once asked about them.</summary>
    private bool closeUnsaved;
    /// <summary>The tabs of the pages; each page's view is in <see cref="pageViews"/>.</summary>
    private readonly TabStrip pages = new();
    /// <summary>
    /// The views of the pages, one above another, only the one chosen visible: never taken out
    /// of the window, since a browser view taken out loses its page, and with it a story being
    /// played or a Skein being edited.
    /// </summary>
    private readonly Grid pageViews = new();
    private readonly DockPanel pagesPanel = new();
    private readonly NativeWebView results = new();
    private readonly NativeWebView index = new();
    private readonly NativeWebView manuals = new();
    private readonly NativeWebView storyView = new();
    private readonly TabStripItem storyTab = new() { Content = "Story" };
    private readonly NativeWebView skeinView = new();
    private readonly TabStripItem skeinTab = new() { Content = "Skein" };
    private readonly SkeinPane skein;
    private readonly TabStripItem transcriptTab = new() { Content = "Transcript" };
    private readonly TranscriptPane transcript;
    private readonly TabStripItem testsTab = new() { Content = "Tests" };
    private readonly TestsPane tests;
    private readonly TabStripItem extensionsTab = new() { Content = "Extensions" };
    private readonly ExtensionsPane extensions;
    private readonly Player player;
    private readonly TextBlock stage = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0) };
    private readonly ProgressBar progress = new() { Minimum = 0, Maximum = 100, Width = 160, IsVisible = false };
    private readonly ToggleButton showFiles = Toggle("Files");
    private readonly ToggleButton showPages = Toggle("Pages");
    // A page of the IDE's own, for a build which fails with no problem in the source
    private readonly string notes = Path.Combine(Path.GetTempPath(), "cosm-notes-" + Guid.NewGuid().ToString("N"));
    private readonly Button build = new() { Content = "Build" };
    private readonly Button play = new() { Content = "Play" };
    private readonly Button release = new() { Content = "Release" };
    private readonly Button cancel = new() { Content = "Cancel", IsEnabled = false };
    private readonly Button projectSettings = new() { Content = "Project Settings..." };
    private DockPanel extensionsHeading = new();
    private readonly List<OpenFile> open = [];
    private readonly IdeSettings settings = IdeSettings.Load();
    private SettingsWindow? settingsWindow;
    private (bool, bool, bool) arranged;
    private bool usingLegacy;
    private string checkedWith = "";
    private InformGrammars grammars;
    private InformProject? project;
    private string lastOutput = "";
    private CancellationTokenSource? building;
    private string? manualsFolder;
    // Which documentation the Documentation tab last showed: Inform 7's manuals or Inform 6's
    private string? manualsShown;
    private readonly Button allDocumentation;

    public MainWindow(string? projectPath, bool buildAtOnce = false, string? page = null, bool playAtOnce = false)
    {
        Title = "Cosm";
        PlaceWindow();
        Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://cosm/Assets/quiddity-icon.png")));
        grammars = new InformGrammars(IsDark ? ThemeName.DarkPlus : ThemeName.LightPlus);
        // The images every page shares: the Results' and the Index's as much as the manuals'
        server.Zoom = settings.PagesZoom;
        server.Mount("imagery", Installed.PathOf("Resources", "Imagery"));
        // The VS Code extension's play pane, which stories are played in
        server.Mount("play", Installed.PathOf("Play"));
        player = new Player(storyView, server, AskForFileNameAsync);
        player.RunningChanged += ShowRunning;
        // The VS Code extension's Skein pane, which shows the project's Skein
        server.Mount("skein", Installed.PathOf("Skein"));
        // The Documentation tab's page for Inform 6 programs, and the documentation it links to
        server.Mount("i6", Installed.PathOf("Inform6Docs"));
        server.Mount("i6docs", Installed.PathOf("Inform6Documentation"));
        skein = new SkeinPane(skeinView, server, this, commands => PlayAsync(commands), () => BuildForStoryAsync(), say => stage.Text = say);
        skein.RunningChanged += ShowRunning;
        transcript = new TranscriptPane(skein);
        skein.ShowInTranscript += node =>
        {
            transcript.Show(node);
            pages.SelectedItem = transcriptTab;
        };
        tests = new TestsPane(CurrentSource, () => BuildForStoryAsync(true), commands => PlayAsync(commands),
            line => { if (project is not null) GoTo(project.Story, line); },
            file => Open(new SourceFile(file, Path.GetFileName(file), null)), say => stage.Text = say);
        tests.RunningChanged += ShowRunning;
        extensions = new ExtensionsPane(server, this, () => building is not null, () => BuildAsync(),
            (file, line) => GoTo(file, line), say => stage.Text = say, BaseOptions);
        extensions.ExtensionsChanged += RefreshExtensions;

        var newInform7 = new MenuItem { Header = "Inform 7 Project..." };
        newInform7.Click += async (_, _) => await CreateAsync(NewKind.Inform7Project);
        var newInform6 = new MenuItem { Header = "Inform 6 Program..." };
        newInform6.Click += async (_, _) => await CreateAsync(NewKind.Inform6Program);
        var newProject = new Button { Content = "New...", Flyout = new MenuFlyout { Items = { newInform7, newInform6 } } };
        ToolTip.SetTip(newProject, "Begin a new Inform project, or a new Inform 6 program");
        var openInform7 = new MenuItem { Header = "Inform 7 Project..." };
        openInform7.Click += async (_, _) => await ChooseProjectAsync();
        var openInform6 = new MenuItem { Header = "Inform 6 Program..." };
        openInform6.Click += async (_, _) => await ChooseProgramAsync();
        var openRecent = new MenuItem { Header = "Recent" };
        var openMenu = new MenuFlyout { Items = { openInform7, openInform6, new Separator(), openRecent } };
        openMenu.Opening += (_, _) => ListRecent(openRecent);
        var openProject = new Button { Content = "Open...", Flyout = openMenu };
        ToolTip.SetTip(openProject, "Open an Inform project (a .inform folder), or an Inform 6 program (an .inf file)");
        checkSoon.Tick += async (_, _) =>
        {
            checkSoon.Stop();
            await CheckProgramAsync();
        };
        build.Click += async (_, _) => await BuildAsync();
        play.Click += async (_, _) => await PlayAsync();
        ToolTip.SetTip(release, "Build the story for release, as its Settings.plist and release instructions ask");
        release.Click += async (_, _) => await ReleaseAsync();
        cancel.Click += (_, _) =>
        {
            if (building is not null) building.Cancel();
            else if (skein.IsPlayingAll) skein.CancelPlayAll();
            else if (tests.IsRunning) tests.Cancel();
            else player.Interrupt();
        };
        foreach (var toggle in new[] { showFiles, showPages }) toggle.IsCheckedChanged += (_, _) => Arrange();
        var toolbar = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Margin = new Thickness(6),
            Children = { newProject, openProject, build, play, release, cancel, progress, stage },
        };
        var showSettings = new Button { Content = "IDE Settings..." };
        ToolTip.SetTip(showSettings, "The editor's font and size, the size of the pages, and where the panels go");
        showSettings.Click += (_, _) => ShowSettings();
        ToolTip.SetTip(projectSettings, "The project's story format, its release as a Blorb, and whether its random numbers are predictable");
        projectSettings.Click += async (_, _) => await ChangeProjectSettingsAsync();
        var panels = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(6) };
        panels.Children.AddRange([showFiles, showPages, projectSettings, showSettings]);
        var top = new DockPanel();
        DockPanel.SetDock(panels, Dock.Right);
        top.Children.Add(panels);
        top.Children.Add(toolbar);

        files.SelectionChanged += (_, _) =>
        {
            if (files.SelectedItem is ListBoxItem { Tag: SourceFile file }) Open(file);
        };
        extensionTree.SelectionChanged += (_, _) =>
        {
            if (extensionTree.SelectedItem is TreeViewItem { Tag: SourceFile file }) Open(file);
        };
        pages.Items.Add(new TabStripItem { Content = "Results" });
        pages.Items.Add(new TabStripItem { Content = "Index" });
        pages.Items.Add(new TabStripItem { Content = "Documentation" });
        pages.Items.Add(storyTab);
        pages.Items.Add(skeinTab);
        pages.Items.Add(transcriptTab);
        pages.Items.Add(testsTab);
        pages.Items.Add(extensionsTab);
        // Small enough that every tab fits on one line beside the editors
        foreach (var tab in pages.Items.OfType<TabStripItem>())
        {
            tab.FontSize = 14;
            tab.Padding = new Thickness(10, 6);
        }
        Control[] views = [results, index, manuals, storyView, skeinView, transcript, tests, extensions];
        foreach (var view in views) pageViews.Children.Add(view);
        // The Index can also be opened in the web browser, as a copy whose images and links work there
        var inBrowser = new Button
        {
            Content = "Open in Browser",
            FontSize = 13,
            Padding = new Thickness(8, 3),
            Margin = new Thickness(6, 4),
            VerticalAlignment = VerticalAlignment.Center,
            IsVisible = false,
        };
        ToolTip.SetTip(inBrowser, "Open a copy of the Index in your web browser");
        inBrowser.Click += async (_, _) => await OpenIndexInBrowserAsync();
        // Inform 6's documentation is several books: this goes back to the page listing them
        allDocumentation = new Button
        {
            Content = "All Documentation",
            FontSize = 13,
            Padding = new Thickness(8, 3),
            Margin = new Thickness(6, 4),
            VerticalAlignment = VerticalAlignment.Center,
            IsVisible = false,
        };
        ToolTip.SetTip(allDocumentation, "Back to the list of Inform 6 documentation");
        allDocumentation.Click += (_, _) => manuals.Navigate(server.Address("i6", "index.html"));
        var pagesTop = new DockPanel();
        DockPanel.SetDock(inBrowser, Dock.Right);
        DockPanel.SetDock(allDocumentation, Dock.Right);
        pagesTop.Children.Add(inBrowser);
        pagesTop.Children.Add(allDocumentation);
        pagesTop.Children.Add(pages);
        DockPanel.SetDock(pagesTop, Dock.Top);
        pagesPanel.Children.Add(pagesTop);
        pagesPanel.Children.Add(pageViews);
        pages.SelectedIndex = 0;
        ShowPage(views);
        pages.SelectionChanged += async (_, _) =>
        {
            ShowPage(views);
            inBrowser.IsVisible = pages.SelectedIndex == 1;
            allDocumentation.IsVisible = pages.SelectedIndex == 2 && program is not null;
            if (pages.SelectedIndex == 2) await ShowManualsAsync(null);
            if (pages.SelectedItem == skeinTab) OpenSkein();
            if (pages.SelectedItem == testsTab) tests.Refresh();
        };
        foreach (var view in new[] { results, index, manuals, storyView, skeinView, extensions.View })
        {
            view.NavigationStarted += OnNavigationStarted;
            view.WebMessageReceived += OnWebMessage;
        }

        var root = new DockPanel();
        DockPanel.SetDock(top, Dock.Top);
        root.Children.Add(top);
        root.Children.Add(body);
        Content = root;
        arranged = settings.Layout;
        usingLegacy = settings.UseLegacyExtensions;
        checkedWith = settings.Inform6Arguments;
        Arrange();

        ActualThemeVariantChanged += (_, _) => Recolor();
        PositionChanged += (_, _) => KeepPlace();
        // A window opened maximized has no place of its own to be restored to: give it the one kept
        PropertyChanged += (_, e) =>
        {
            if (e.Property == WindowStateProperty && e.GetOldValue<WindowState>() == WindowState.Maximized &&
                e.GetNewValue<WindowState>() == WindowState.Normal)
            {
                var (position, size) = (normalPosition, normalSize);
                Dispatcher.UIThread.Post(() =>
                {
                    Position = position;
                    Width = size.Width;
                    Height = size.Height;
                }, DispatcherPriority.Background);
            }
        };
        SizeChanged += (_, _) => KeepPlace();
        AddHandler(KeyDownEvent, SwitchFiles, RoutingStrategies.Tunnel);
        Closing += async (_, e) =>
        {
            if (!closeUnsaved && open.Any(o => o.Dirty))
            {
                // Asked first, and the window closed again once answered
                e.Cancel = true;
                if (await KeepUnsavedAsync()) return;
                closeUnsaved = true;
                Close();
                return;
            }
            settings.Window = new WindowPlace
            {
                X = normalPosition.X,
                Y = normalPosition.Y,
                Width = normalSize.Width,
                Height = normalSize.Height,
                Maximized = WindowState == WindowState.Maximized,
            };
            settings.Save();
        };
        Closed += (_, _) =>
        {
            building?.Cancel();
            checking?.Cancel();
            checkSoon.Stop();
            player.Dispose();
            skein.Dispose();
            extensions.Dispose();
            server.Dispose();
            try
            {
                if (Directory.Exists(notes)) Directory.Delete(notes, true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
        };
        // Started with nothing to open, Cosm opens what was open last, if it still can
        if (projectPath is null && settings.ReopenLast && settings.Recent is [var last, ..] && (File.Exists(last) || Directory.Exists(last)))
            projectPath = last;
        if (projectPath is not null) OpenPath(projectPath);
        Opened += async (_, _) =>
        {
            if (playAtOnce) await PlayAsync();
            else if (buildAtOnce) await BuildAsync();
            switch (page)
            {
                case "results": pages.SelectedIndex = 0; break;
                case "index": pages.SelectedIndex = 1; break;
                case "documentation": await ShowManualsAsync(null); break;
                case "skein": pages.SelectedItem = skeinTab; break;
                case "transcript": pages.SelectedItem = transcriptTab; break;
                case "tests": pages.SelectedItem = testsTab; break;
                case "extensions": pages.SelectedItem = extensionsTab; break;
            }
        };
    }

    private bool IsDark => ActualThemeVariant == ThemeVariant.Dark;

    // Where the window is, while it is neither maximized nor minimized, to be kept when it closes
    private PixelPoint normalPosition;
    private Size normalSize = new(1400, 900);

    /// <summary>
    /// Opens the window where it was last closed, at the size it was, if that place is still on
    /// a screen; otherwise in the middle of the screen, at a size that fits it.
    /// </summary>
    private void PlaceWindow()
    {
        if (settings.Window is { Width: >= 400, Height: >= 300 } kept && OnAScreen(kept))
        {
            WindowStartupLocation = WindowStartupLocation.Manual;
            Position = new PixelPoint(kept.X, kept.Y);
            Width = kept.Width;
            Height = kept.Height;
            normalPosition = Position;
            normalSize = new Size(kept.Width, kept.Height);
            if (kept.Maximized) WindowState = WindowState.Maximized;
            return;
        }
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Width = 1400;
        Height = 900;
        // A screen smaller than that is filled to nine tenths of it
        if (Screens.Primary is { } screen)
        {
            var area = screen.WorkingArea.Size.ToSize(screen.Scaling);
            Width = Math.Min(Width, area.Width * 0.9);
            Height = Math.Min(Height, area.Height * 0.9);
        }
        normalSize = new Size(Width, Height);
    }

    /// <summary>Whether enough of a window's title bar, at a place kept, would be on one of the screens to move it by.</summary>
    private bool OnAScreen(WindowPlace place)
    {
        var grip = new PixelRect(place.X + 40, place.Y, 120, 30);
        return Screens.All.Any(s => s.WorkingArea.Intersects(grip));
    }

    /// <summary>
    /// Keeps where the window is, once it has settled: a window being maximized moves and
    /// grows before it says it is maximized, and that place is not kept.
    /// </summary>
    private void KeepPlace() => Dispatcher.UIThread.Post(() =>
    {
        if (WindowState != WindowState.Normal || !IsVisible) return;
        normalPosition = Position;
        normalSize = ClientSize;
    }, DispatcherPriority.Background);

    /// <summary>Shows the view of the page chosen, hiding the rest.</summary>
    private void ShowPage(Control[] views)
    {
        for (var i = 0; i < views.Length; i++) views[i].IsVisible = i == pages.SelectedIndex;
    }

    private static ToggleButton Toggle(string text) => new() { Content = text, IsChecked = true };

    // The layout

    /// <summary>
    /// Lays out the panels shown, as the settings place them: the list of files on the left or
    /// the right, and the editors and pages side by side or one above the other, in either
    /// order. Each panel has a splitter to size it, and a closed panel takes no room at all.
    /// Every panel stays a child of the one grid, however they are placed.
    /// </summary>
    private void Arrange()
    {
        body.Children.Clear();
        body.ColumnDefinitions.Clear();
        body.RowDefinitions.Clear();
        var main = new List<Control> { editors };
        if (showPages.IsChecked == true)
        {
            if (settings.PagesFirst) main.Insert(0, pagesPanel);
            else main.Add(pagesPanel);
        }
        var stacked = settings.Stacked && main.Count == 2;
        var rows = stacked ? 3 : 1;
        if (stacked)
        {
            body.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            body.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            body.RowDefinitions.Add(new RowDefinition(GridLength.Star));
        }
        else body.RowDefinitions.Add(new RowDefinition(GridLength.Star));
        // Each column holds one panel, or, stacked, the editors and pages together
        var columns = new List<(Control[] Panels, GridLength Width)>();
        if (stacked) columns.Add(([.. main], new GridLength(1, GridUnitType.Star)));
        else columns.AddRange(main.Select(panel => (new[] { panel }, new GridLength(1, GridUnitType.Star))));
        if (showFiles.IsChecked == true)
        {
            var source = (new[] { SourcePanel() }, new GridLength(240));
            if (settings.SourceOnRight) columns.Add(source);
            else columns.Insert(0, source);
        }
        var column = 0;
        for (var i = 0; i < columns.Count; i++)
        {
            if (i > 0)
            {
                body.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                Place(new GridSplitter { ResizeDirection = GridResizeDirection.Columns, Width = 4 }, 0, column++, rows);
            }
            body.ColumnDefinitions.Add(new ColumnDefinition(columns[i].Width));
            if (columns[i].Panels is [var first, var second])
            {
                Place(first, 0, column);
                Place(new GridSplitter { ResizeDirection = GridResizeDirection.Rows, Height = 4 }, 1, column);
                Place(second, 2, column);
            }
            else Place(columns[i].Panels[0], 0, column, rows);
            column++;
        }
    }

    private void Place(Control control, int row, int column, int rowSpan = 1)
    {
        if (control.Parent is Panel parent) parent.Children.Remove(control);
        else if (control.Parent is Decorator decorator) decorator.Child = null;
        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        Grid.SetRowSpan(control, rowSpan);
        body.Children.Add(control);
    }

    private Border? sourcePanel;

    /// <summary>The project's source files, and below them the extensions its builds can find.</summary>
    private Control SourcePanel()
    {
        if (sourcePanel is not null) return sourcePanel;
        var panel = new Grid { RowDefinitions = new RowDefinitions("Auto,Auto,Auto,*") };
        Control[] rows =
        [
            new DockPanel { Margin = new Thickness(8, 6), Children = { Collapser("Source", files) } },
            files,
            ExtensionsHeading(),
            extensionTree,
        ];
        for (var i = 0; i < rows.Length; i++)
        {
            Grid.SetRow(rows[i], i);
            panel.Children.Add(rows[i]);
        }
        return sourcePanel = new Border { Child = panel };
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

    /// <summary>
    /// Begins a new Inform 7 project or Inform 6 program, from a documentation example if one
    /// is given, and opens it in place of whatever was open.
    /// </summary>
    private async Task CreateAsync(NewKind kind, (string Title, string Source)? example = null)
    {
        if (await new NewProjectWindow(kind, settings, example) { Icon = Icon }.ShowDialog<string?>(this) is not { } made) return;
        if (kind == NewKind.Inform7Project) Load(new InformProject(made));
        else LoadProgram(made);
        stage.Text = $"Created {Path.GetFileName(made)}";
    }

    /// <summary>Opens an Inform project or an Inform 6 program, by its path.</summary>
    private void OpenPath(string path)
    {
        if (Inform6Program.IsProgram(path)) LoadProgram(path);
        else Load(new InformProject(path));
    }

    /// <summary>The Open menu's Recent: what was opened most recently, which still exists, the latest first.</summary>
    private void ListRecent(MenuItem recent)
    {
        recent.Items.Clear();
        foreach (var path in settings.Recent.Where(p => File.Exists(p) || Directory.Exists(p)))
        {
            // Its header is a TextBlock, so that an underscore in a name is not taken for an access key
            var text = $"{Path.GetFileName(path)}  ({Path.GetDirectoryName(path)})";
            var item = new MenuItem { Header = new TextBlock { Text = text } };
            AutomationProperties.SetName(item, text);
            item.Click += (_, _) => OpenPath(path);
            recent.Items.Add(item);
        }
        recent.IsEnabled = recent.Items.Count > 0;
    }

    /// <summary>Records a project or program as opened, for the Open menu's Recent and for reopening.</summary>
    private void Remember(string path)
    {
        settings.Opened(path);
        settings.Save();
    }

    private void Load(InformProject loaded)
    {
        if (!File.Exists(loaded.Story))
        {
            stage.Text = $"No source text in {loaded.Path}";
            return;
        }
        Remember(loaded.Path);
        SaveAll();
        checkSoon.Stop();
        checking?.Cancel();
        program = null;
        inform6Definitions = null;
        inform6Problems = [];
        inform6Files = null;
        project = loaded;
        ShowMode();
        LearnDefinitions(loaded);
        Title = $"{loaded.Name} - Cosm";
        open.Clear();
        editors.Items.Clear();
        server.Mount("index", loaded.IndexFolder);
        server.Mount("build", Path.Combine(loaded.Path, "Build"));
        RefreshFiles();
        RefreshExtensions();
        skein.Load(loaded.Path);
        tests.Refresh();
        extensions.Load(loaded.Path);
        FocusSoon(Open(loaded.SourceFiles()[0]));
        if (File.Exists(Path.Combine(loaded.IndexFolder, "Welcome.html"))) index.Navigate(server.Address("index", "Welcome.html"));
    }

    private void RefreshFiles()
    {
        if (program is not null)
        {
            RefreshProgramFiles();
            return;
        }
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

    /// <summary>The heading of the list of extensions, with a button to begin a new one.</summary>
    private DockPanel ExtensionsHeading()
    {
        var create = new Button { Content = "New...", Padding = new Thickness(8, 2), FontSize = 12 };
        ToolTip.SetTip(create, "Begin a new extension in this project's materials folder");
        create.Click += async (_, _) => await NewExtensionAsync();
        DockPanel.SetDock(create, Dock.Right);
        return extensionsHeading = new DockPanel { Margin = new Thickness(8, 12, 8, 6), Children = { create, Collapser("Extensions", extensionTree) } };
    }

    /// <summary>A section's heading, which hides the section's list and shows it again when clicked.</summary>
    private static Button Collapser(string title, Control content)
    {
        var heading = new Button
        {
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(0),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
        };
        void Show() => heading.Content = new TextBlock
        {
            Text = (content.IsVisible ? "\u25BE " : "\u25B8 ") + title,
            FontWeight = FontWeight.SemiBold,
        };
        Show();
        ToolTip.SetTip(heading, $"Hide or show the {title.ToLowerInvariant()} list");
        heading.Click += (_, _) =>
        {
            content.IsVisible = !content.IsVisible;
            Show();
        };
        return heading;
    }

    /// <summary>
    /// Begins a new extension in the project's materials folder, lists it, and opens it where
    /// its rules go, saying how the story includes it.
    /// </summary>
    private async Task NewExtensionAsync()
    {
        if (project is null)
        {
            stage.Text = "Open a project first: a new extension is made in its materials folder.";
            return;
        }
        var made = await new NewExtensionWindow(project.Materials, CurrentSource()?.Source) { Icon = Icon }.ShowDialog<string?>(this);
        if (made is null) return;
        RefreshExtensions();
        var o = Open(new SourceFile(made, Path.GetFileName(made), null));
        o.Editor.TextArea.Caret.Line = ExtensionFiles.TemplateBodyLine;
        o.Editor.TextArea.Caret.Column = 1;
        o.Editor.Focus();
        var name = Path.GetFileNameWithoutExtension(made);
        var author = Path.GetFileName(Path.GetDirectoryName(made));
        stage.Text = $"Made {name} by {author}: the story uses it with \"Include {name} by {author}.\"";
    }

    /// <summary>
    /// Lists the extensions a build of the project can find, where it finds them: the project's
    /// own (in its materials), those of the legacy extensions area if the settings use it, and
    /// Inform's built-in ones, which are shown but not edited. An extension written as a folder
    /// lists the files of its source.
    /// </summary>
    private void RefreshExtensions()
    {
        if (project is null) return;
        var places = new List<(string Heading, IReadOnlyList<Extension> Found, bool Expanded)>
        {
            ("In this project", ExtensionFiles.In(project.Materials, ExtensionPlace.Project), true),
        };
        if (settings.UseLegacyExtensions)
            places.Add(("Legacy extensions area", ExtensionFiles.In(IdeSettings.LegacyExtensionsFolder, ExtensionPlace.Legacy), false));
        places.Add(("Built in (read only)", ExtensionFiles.In(ExtensionFiles.BuiltInNest, ExtensionPlace.BuiltIn), false));
        var expanded = extensionTree.Items.OfType<TreeViewItem>().Where(i => i.IsExpanded).Select(i => i.Header as string).ToHashSet();
        extensionTree.Items.Clear();
        foreach (var (heading, found, open) in places)
        {
            var place = new TreeViewItem { Header = heading, IsExpanded = expanded.Count > 0 ? expanded.Contains(heading) : open };
            if (found.Count == 0) place.Items.Add(new TreeViewItem { Header = new TextBlock { Text = "None", FontStyle = FontStyle.Italic, Opacity = 0.7 } });
            foreach (var extension in found)
            {
                var label = new StackPanel { Spacing = 0 };
                label.Children.Add(new TextBlock { Text = extension.Title, TextTrimming = TextTrimming.CharacterEllipsis });
                label.Children.Add(new TextBlock { Text = "by " + extension.Author, FontSize = 11, Opacity = 0.7, TextTrimming = TextTrimming.CharacterEllipsis });
                var item = new TreeViewItem { Header = label };
                ToolTip.SetTip(item, extension.Path);
                // An extension of one file opens as it is; one written as a folder, file by file
                if (extension.Path.EndsWith(".i7x", StringComparison.OrdinalIgnoreCase)) item.Tag = extension.Files[0];
                else
                {
                    foreach (var file in extension.Files)
                        item.Items.Add(new TreeViewItem { Header = Path.GetFileName(file.Path), Tag = file });
                }
                place.Items.Add(item);
            }
            extensionTree.Items.Add(place);
        }
    }

    /// <summary>The options every run of the toolchain starts from: the legacy extensions area, if the settings use it.</summary>
    private CompilationOptions BaseOptions()
    {
        var legacy = IdeSettings.LegacyExtensionsFolder;
        return new CompilationOptions
        {
            InternalDirectory = Installed.PathOf("Internal"),
            LegacyExtensionsDirectory = settings.UseLegacyExtensions && Directory.Exists(legacy) ? legacy : null,
        };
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
            Padding = new Thickness(4),
            IsReadOnly = file.ReadOnly,
        };
        editor.Options.IndentationSize = 4;
        editor.Options.ConvertTabsToSpaces = false;
        IndentWrappedLines(editor);
        AttachDefinitions(editor);
        var path = Path.GetFullPath(file.Path);
        editor.TextArea.TextView.BackgroundRenderers.Add(new ProblemMarkers(() => MarksIn(path)));
        var o = new OpenFile(file, editor, new TabItem());
        o.Install(grammars);
        ApplySettings(o);
        o.Tab.Content = editor;
        o.Saved(file.Exists);
        editor.TextChanged += (_, _) =>
        {
            o.Saved(false);
            if (program is not null && Inform6Program.IsSource(path)) CheckSoon();
        };
        open.Add(o);
        editors.Items.Add(o.Tab);
        editors.SelectedItem = o.Tab;
        return o;
    }

    /// <summary>
    /// Indents the lines a long line wraps onto by one tab more than the line itself, as the
    /// VS Code extension does. AvaloniaEdit draws a tab at the start of a line as spaces, so
    /// one tab is as wide as that many spaces, which depends on the font, its size and its
    /// spacing; it's measured again whenever the editor lays out its lines.
    /// </summary>
    private void IndentWrappedLines(TextEditor editor)
    {
        editor.TextArea.TextView.VisualLinesChanged += (_, _) =>
        {
            if (!settings.IndentWrappedLines) return;
            var typeface = new Typeface(editor.FontFamily, editor.FontStyle, editor.FontWeight, editor.FontStretch);
            using var spaces = new TextLayout(new string(' ', editor.Options.IndentationSize), typeface, editor.FontSize, null,
                letterSpacing: editor.LetterSpacing);
            var tab = spaces.WidthIncludingTrailingWhitespace;
            if (Math.Abs(editor.Options.WordWrapIndentation - tab) > 0.01) editor.Options.WordWrapIndentation = tab;
        };
    }

    /// <summary>Puts the keyboard's focus in a file's editor, once it has been laid out, ready to type in.</summary>
    private static void FocusSoon(OpenFile o) =>
        Dispatcher.UIThread.Post(() => o.Editor.TextArea.Focus(), DispatcherPriority.Loaded);

    /// <summary>
    /// Asks what to do with files changed but not saved, as the window closes: true to keep the
    /// window open; false to close it, the files saved or not as asked.
    /// </summary>
    private async Task<bool> KeepUnsavedAsync()
    {
        var unsaved = open.Where(o => o.Dirty).Select(o => o.File.Name).ToList();
        var question = unsaved.Count == 1
            ? $"Save the changes to {unsaved[0]} before closing?"
            : $"Save the changes to {unsaved.Count} files before closing?";
        var detail = (unsaved.Count == 1 ? "" : string.Join(", ", unsaved) + ". ") + "Changes not saved are lost.";
        switch (await AskWindow.ChooseAsync(this, "Unsaved Changes", question, "Save", "Don't Save", detail))
        {
            case true:
                SaveAll();
                return false;
            case false:
                return false;
            default:
                return true;
        }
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
        if (pages.SelectedItem == testsTab) tests.Refresh();
    }

    /// <summary>The project being edited and its story.ni as it now stands, edited or not; null if there is none.</summary>
    private (string Project, string Source)? CurrentSource()
    {
        if (project is null) return null;
        var editing = open.Find(o => string.Equals(o.File.Path, project.Story, StringComparison.OrdinalIgnoreCase));
        if (editing is not null) return (project.Path, editing.Editor.Text);
        try
        {
            return (project.Path, File.ReadAllText(project.Story));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Shows a line of a source file, from a problem or a link: a path, or <c>story.ni</c> and the like.</summary>
    private void GoTo(string file, int line)
    {
        SourceFile source;
        if (program is not null) source = program.FileFor(file);
        else if (project is null) return;
        else
        {
            var path = project.Resolve(file);
            source = project.SourceFiles().FirstOrDefault(f => string.Equals(f.Path, path, StringComparison.OrdinalIgnoreCase))
                     ?? new SourceFile(path, Path.GetFileName(path), null, ExtensionFiles.IsBuiltIn(path));
        }
        var o = Open(source);
        var at = Math.Clamp(line, 1, o.Editor.Document.LineCount);
        o.Editor.TextArea.Caret.Line = at;
        o.Editor.TextArea.Caret.Column = 1;
        o.Editor.ScrollTo(at, 1);
        o.Editor.Focus();
    }

    // Settings

    /// <summary>Changes the project's own settings, in its Settings.plist, which the next build follows.</summary>
    private async Task ChangeProjectSettingsAsync()
    {
        if (project is null)
        {
            stage.Text = "Open a project to change its settings.";
            return;
        }
        if (await new ProjectSettingsWindow(project.Path) { Icon = Icon }.ShowDialog<ProjectSettings?>(this) is { } saved)
            stage.Text = $"Saved: the next build makes a {(saved.Format == StoryFormat.ZMachine ? "Z-machine" : "Glulx")} story" +
                         (saved.PredictableRandom ? ", with predictable random numbers." : ".");
    }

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
        if (settings.UseLegacyExtensions != usingLegacy)
        {
            usingLegacy = settings.UseLegacyExtensions;
            RefreshExtensions();
        }
        if (settings.Layout != arranged)
        {
            arranged = settings.Layout;
            Arrange();
        }
        foreach (var o in open) ApplySettings(o);
        if (settings.Inform6Arguments != checkedWith)
        {
            checkedWith = settings.Inform6Arguments;
            CheckSoon();
        }
        if (server.Zoom != settings.PagesZoom)
        {
            server.Zoom = settings.PagesZoom;
            foreach (var view in new[] { results, index, manuals }) _ = ZoomAsync(view, settings.PagesZoom);
            if (pages.SelectedItem == skeinTab) OpenSkein();
        }
        settings.Save();
    }

    /// <summary>Gives a file's editor the IDE's settings for editors.</summary>
    private void ApplySettings(OpenFile o)
    {
        var editor = o.Editor;
        editor.FontFamily = new FontFamily(settings.EditorFont);
        editor.FontSize = settings.EditorFontSize;
        editor.LetterSpacing = settings.EditorLetterSpacing;
        editor.ShowLineNumbers = settings.LineNumbers;
        editor.WordWrap = settings.WrapLines;
        // AvaloniaEdit's own cursor is half a pixel wide, faint on a high-resolution screen
        // (an editor without the focus draws it at its new width when it next has it)
        if (editor.TextArea.Caret.CaretWidth != settings.CaretWidth)
        {
            editor.TextArea.Caret.CaretWidth = settings.CaretWidth;
            if (editor.TextArea.IsFocused) editor.TextArea.Caret.Show();
        }
        // Turned on, the indent is measured as the lines are next laid out
        editor.Options.InheritWordWrapIndentation = settings.IndentWrappedLines;
        if (!settings.IndentWrappedLines) editor.Options.WordWrapIndentation = 0;
        if (o.Folds is { } folds) folds.On = settings.Folding;
        if (o.Tables is { } tables) tables.On = settings.AlignTables;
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
        if (pages.SelectedItem == skeinTab) OpenSkein();
    }

    // Building

    /// <summary>
    /// Builds the project, as its Settings.plist asks (in its format, and with predictable
    /// random numbers if it asks for them), showing its progress and its problems; true if
    /// the build succeeded.
    /// </summary>
    /// <param name="forTesting">Whether the build is for testing, with predictable random numbers whatever the project asks.</param>
    /// <param name="forRelease">
    /// Whether the build is a release, which binds the story into a Blorb with the project's
    /// release materials and never has predictable random numbers, as the apps release.
    /// </param>
    private async Task<bool> BuildAsync(bool forTesting = false, bool forRelease = false)
    {
        if (program is not null) return await BuildProgramAsync() is not null;
        if (project is null || building is not null) return false;
        SaveAll();
        var token = StartBuilding();
        var story = Story.FromProject(project.Path);
        var options = ProjectSettings.Of(project.Path).Options(BaseOptions(), forTesting);
        if (forRelease) options = options with { Release = true, AdditionalArguments = [.. options.AdditionalArguments.Where(a => a != "-rng")] };
        var reporter = new Progress<CompilationProgress>(p =>
        {
            stage.Text = p.Stage;
            if (p.Percent is { } percent) progress.Value = percent;
        });
        var clock = Stopwatch.StartNew();
        try
        {
            var result = await Task.Run(() => new CompilationContext(options).Build(story, reporter, token), token);
            lastOutput = result.Output;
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
            StopBuilding();
        }
        return false;
    }

    /// <summary>Shows that a build has begun, which only Cancel can be pressed during; the token it is cancelled by.</summary>
    private CancellationToken StartBuilding()
    {
        building = new CancellationTokenSource();
        build.IsEnabled = false;
        play.IsEnabled = false;
        release.IsEnabled = false;
        cancel.IsEnabled = true;
        progress.IsVisible = true;
        progress.Value = 0;
        return building.Token;
    }

    /// <summary>Shows that the build has ended.</summary>
    private void StopBuilding()
    {
        building?.Dispose();
        building = null;
        build.IsEnabled = true;
        play.IsEnabled = true;
        release.IsEnabled = true;
        cancel.IsEnabled = player.IsRunning || skein.IsPlayingAll || tests.IsRunning;
        progress.IsVisible = false;
    }

    // Releasing

    /// <summary>
    /// Releases the project as the Inform apps do. Bound into a Blorb (as its Settings.plist
    /// asks unless it says otherwise), the release is copied where inblorb says, into the
    /// project's <c>.materials/Release</c> folder with any website or other materials its
    /// release instructions ask for, or else saved where the author chooses; and inblorb's
    /// report of it is shown. Not bound into a Blorb, the story file alone is saved where the
    /// author chooses (the build binds a Blorb all the same, as Quiddity's builds do).
    /// </summary>
    private async Task ReleaseAsync()
    {
        if (project is null || building is not null) return;
        var settings = ProjectSettings.Of(project.Path);
        if (!await BuildAsync(forRelease: true)) return;
        var z = (settings.Format ?? new CompilationOptions().Format) == StoryFormat.ZMachine;
        var built = Path.Combine(project.Path, "Build");
        if (File.Exists(Path.Combine(built, "StatusCblorb.html")))
        {
            results.Navigate(server.Address("build", "StatusCblorb.html"));
            if (showPages.IsChecked != true) showPages.IsChecked = true;
            pages.SelectedIndex = 0;
        }
        if (settings.CreateBlorb && CopiedTo(lastOutput, Path.GetDirectoryName(project.Path)!) is { } copied && File.Exists(copied))
        {
            stage.Text = "Released as " + Path.GetRelativePath(Path.GetDirectoryName(project.Path)!, copied).Replace('\\', '/');
            return;
        }
        var made = Path.Combine(built, "output." + (settings.CreateBlorb ? (z ? "zblorb" : "gblorb") : (z ? "z8" : "ulx")));
        var extension = Path.GetExtension(made)[1..];
        var saveAt = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save the story for release",
            SuggestedStartLocation = await StorageProvider.TryGetFolderFromPathAsync(
                Directory.Exists(Path.ChangeExtension(project.Path, ".materials")) ? Path.ChangeExtension(project.Path, ".materials") : Path.GetDirectoryName(project.Path)!),
            SuggestedFileName = project.Name + "." + extension,
            DefaultExtension = extension,
            FileTypeChoices = [new FilePickerFileType((settings.CreateBlorb ? "Blorb" : z ? "Z-machine" : "Glulx") + " story") { Patterns = ["*." + extension] }],
        });
        if (saveAt?.TryGetLocalPath() is not { } path)
        {
            stage.Text = "Released, but not saved";
            return;
        }
        try
        {
            File.Copy(made, path, overwrite: true);
            stage.Text = "Released as " + path;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            stage.Text = "The release could not be saved: " + e.Message;
        }
    }

    /// <summary>Where inblorb copied the Blorb, as it says in its output (<c>Copy blorb to: [[PATH]]</c>), from the folder the build ran in.</summary>
    private static string? CopiedTo(string output, string from) =>
        CopiedLine().Match(output) is { Success: true } m ? Path.GetFullPath(m.Groups[1].Value, from) : null;

    [GeneratedRegex(@"Copy blorb to: \[\[(.+?)\]\]")]
    private static partial Regex CopiedLine();

    // Playing

    /// <summary>
    /// Builds the project and, if it builds, plays the story from its start in the Story tab,
    /// recording the play in the project's Skein: first playing a thread of commands, if
    /// given, as the Skein's Play to Here does.
    /// </summary>
    private async Task PlayAsync(IReadOnlyList<string>? commands = null)
    {
        if (program is not null)
        {
            await PlayProgramAsync();
            return;
        }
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
        var starting = player.StartAsync(storyFile, IdeSettings.DefaultFontSize * settings.PagesZoom / 100.0, IsDark, commands, skein);
        // The player types into the story, not the source
        storyView.Focus();
        await starting;
    }

    /// <summary>Builds the project, for the story file it makes: null if it did not build.</summary>
    /// <param name="forTesting">Whether the build is for testing (see <see cref="BuildAsync"/>).</param>
    private async Task<string?> BuildForStoryAsync(bool forTesting = false)
    {
        // The build shows its Results; what asked for it stays in front if it builds
        var shown = pages.SelectedItem;
        if (project is null || !await BuildAsync(forTesting)) return null;
        pages.SelectedItem = shown;
        var storyFile = StoryFile(project);
        if (storyFile is null) stage.Text = "The build made no story file to play.";
        return storyFile;
    }

    /// <summary>Shows the Skein pane, in the colors and size of the moment.</summary>
    private void OpenSkein() => skein.Open(13 * settings.PagesZoom / 100.0, IsDark);

    /// <summary>The story file the last build made: the newest in the project's Build folder.</summary>
    private static string? StoryFile(InformProject project) =>
        new[] { "output.ulx", "output.z8", "output.z5" }
            .Select(name => Path.Combine(project.Path, "Build", name))
            .Where(File.Exists)
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .FirstOrDefault();

    private void ShowRunning()
    {
        cancel.IsEnabled = building is not null || player.IsRunning || skein.IsPlayingAll || tests.IsRunning;
    }

    private async Task<string?> AskForFileNameAsync(FileNameRequest request)
    {
        var folder = program is not null ? program.Folder : project is null ? "" : Path.Combine(project.Path, "Build");
        return await new FileNameWindow(request, folder).ShowDialog<string?>(this);
    }

    private void ShowResult(BuildResult result, TimeSpan elapsed)
    {
        stage.Text = result.Succeeded
            ? $"Built in {elapsed.TotalSeconds:0.0} s"
            : result.Problems.Count > 0 ? $"{result.Problems.Count} problem(s)" : "The build failed";
        // A build can fail with no problem in the source, as when a tool cannot run: the Results say what it said
        if (!result.Succeeded && result.Problems.Count == 0) ShowFailure(result.Output);
        else if (File.Exists(Path.Combine(project!.Path, "Build", "Problems.html")))
        {
            results.Navigate(server.Address("build", "Problems.html"));
            if (showPages.IsChecked == true) pages.SelectedIndex = 0;
        }
        LearnDefinitions(result);
        if (result.Succeeded) index.Navigate(server.Address("index", "Welcome.html"));
        // A build writes the extension pages anew
        extensions.Reload();
        RefreshExtensions();
    }

    /// <summary>Shows in the Results the last lines a failed build wrote, opening the pages if they are closed.</summary>
    private void ShowFailure(string output)
    {
        var said = string.Join('\n', output.Split('\n').TakeLast(12)).Trim();
        if (said.Length == 0) said = "The build stopped without saying why.";
        var html = "<!DOCTYPE html>\n<html><head><meta charset=\"utf-8\"><title>The build failed</title></head>\n" +
                   "<body style=\"font-family: sans-serif; margin: 1.5em\">\n<h2>The build failed</h2>\n" +
                   "<p>No problem was found in the source text, but a step of the build could not finish. It said:</p>\n" +
                   $"<pre style=\"white-space: pre-wrap\">{System.Net.WebUtility.HtmlEncode(said)}</pre>\n</body></html>\n";
        try
        {
            Directory.CreateDirectory(notes);
            File.WriteAllText(Path.Combine(notes, "Failure.html"), html);
            server.Mount("notes", notes);
            results.Navigate(server.Address("notes", "Failure.html"));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            stage.Text = "The build failed: " + said.Split('\n')[^1];
            return;
        }
        if (showPages.IsChecked != true) showPages.IsChecked = true;
        pages.SelectedIndex = 0;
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
        // An example's page of its own which was not written: the page that holds it
        if (e.Request is not null && extensions.ExampleAddress(e.Request) is { } example)
        {
            e.Cancel = true;
            Dispatcher.UIThread.Post(() => extensions.View.Navigate(example));
            return;
        }
        if (e.Request is null || server.Find(e.Request) is not null || target.StartsWith("about:", StringComparison.Ordinal)) return;
        e.Cancel = true;
        var source = SourceLink().Match(target);
        if (source.Success)
        {
            var file = Uri.UnescapeDataString(source.Groups["file"].Value);
            // The extension pages name the project's own extensions as the build was given them
            if (sender == extensions.View) file = extensions.SourceFile(file);
            Dispatcher.UIThread.Post(() => GoTo(file, int.Parse(source.Groups["line"].Value, System.Globalization.CultureInfo.InvariantCulture)));
            return;
        }
        if (extensions.Follow(target))
        {
            Dispatcher.UIThread.Post(() => pages.SelectedItem = extensionsTab);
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
            if (root.TryGetProperty("type", out var kind) && kind.GetString() == "skein" &&
                root.TryGetProperty("message", out var shown))
            {
                var forSkein = shown.Clone();
                Dispatcher.UIThread.Post(() => skein.Receive(forSkein));
                return;
            }
            var call = root.GetProperty("call").GetString();
            var args = root.GetProperty("args").EnumerateArray().Select(a => a.GetString() ?? "").ToArray();
            Dispatcher.UIThread.Post(() =>
            {
                if (call is not null && extensions.Call(call, args))
                {
                    pages.SelectedItem = extensionsTab;
                }
                else if (call == "createNewProject" && args.Length > 1)
                {
                    var title = System.Text.RegularExpressions.Regex.Replace(DecodePasteCode(args[0]), @"^Example\s*-\s*", "",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();
                    _ = CreateAsync(NewKind.Inform7Project, (title, DecodePasteCode(args[1])));
                }
                else if (call == "pasteCode" && args.Length > 0 && editors.SelectedItem is TabItem tab &&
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
        // An Inform 6 program has Inform 6's documentation instead
        if (program is not null && page is null)
        {
            if (showPages.IsChecked != true) showPages.IsChecked = true;
            pages.SelectedIndex = 2;
            if (manualsShown == "inform6") return;
            manualsShown = "inform6";
            manuals.Navigate(server.Address("i6", "index.html"));
            return;
        }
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
        if (page is null && manualsShown == "inform7") return;
        manualsShown = "inform7";
        manuals.Navigate(server.Address("docs", page ?? "index.html"));
    }

    /// <summary>
    /// Opens a copy of the project's Index in the web browser, written into its materials
    /// folder, with images and links that work there; building the project first if it has
    /// no Index yet.
    /// </summary>
    private async Task OpenIndexInBrowserAsync()
    {
        if (project is null) return;
        if (!File.Exists(Path.Combine(project.Path, "Index", "Welcome.html")) && !await BuildAsync()) return;
        stage.Text = "Writing the Index for a browser...";
        try
        {
            var options = ProjectSettings.Of(project.Path).Options(BaseOptions(), false);
            var path = project.Path;
            var page = await Task.Run(() => new CompilationContext(options).WriteBrowserIndex(path, Installed.PathOf("Resources")));
            stage.Text = "";
            await Launcher.LaunchUriAsync(new Uri(page));
        }
        catch (Exception e) when (e is IOException or InvalidOperationException or UnauthorizedAccessException)
        {
            stage.Text = "The Index could not be written for a browser: " + e.Message;
        }
    }

    private static string MakeManuals()
    {
        var resources = Installed.PathOf("Resources");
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
        var result = new CompilationContext(new CompilationOptions { InternalDirectory = Installed.PathOf("Internal") }).MakeDocumentation(set, fresh);
        if (!result.Succeeded) throw new InvalidOperationException("The manuals could not be made.");
        File.WriteAllText(Path.Combine(fresh, "quiddity-documentation.txt"), stamp);
        if (Directory.Exists(destination)) Directory.Delete(destination, true);
        Directory.Move(fresh, destination);
        return destination;
    }

    /// <summary>
    /// Moves between the open files as other editors and browsers do: Ctrl (Cmd on a Mac) with
    /// 1 to 8 for that file, 9 for the last; Ctrl+Tab and Ctrl+Shift+Tab, or Ctrl (Cmd) with
    /// Page Down and Page Up, for the next and the one before. Seen before the editor sees
    /// them, as it would take Tab for itself.
    /// </summary>
    private void SwitchFiles(object? sender, KeyEventArgs e)
    {
        var count = editors.Items.Count;
        if (count == 0) return;
        var command = e.KeyModifiers.HasFlag(OperatingSystem.IsMacOS() ? KeyModifiers.Meta : KeyModifiers.Control);
        var others = e.KeyModifiers & ~(KeyModifiers.Control | KeyModifiers.Meta | KeyModifiers.Shift);
        if (!command && !e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;
        if (others != KeyModifiers.None) return;
        var shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
        int? to = null;
        if (command && !shift && e.Key is >= Key.D1 and <= Key.D9)
            to = e.Key == Key.D9 ? count - 1 : Math.Min(e.Key - Key.D1, count - 1);
        else if (command && !shift && e.Key is >= Key.NumPad1 and <= Key.NumPad9)
            to = e.Key == Key.NumPad9 ? count - 1 : Math.Min(e.Key - Key.NumPad1, count - 1);
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.Tab)
            to = editors.SelectedIndex + (shift ? -1 : 1);
        else if (command && !shift && e.Key is Key.PageDown or Key.PageUp)
            to = editors.SelectedIndex + (e.Key == Key.PageUp ? -1 : 1);
        if (to is not { } index) return;
        editors.SelectedIndex = (index % count + count) % count;
        if (editors.SelectedItem is TabItem { Content: TextEditor editor }) editor.TextArea.Focus();
        e.Handled = true;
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

        /// <summary>The file's folding, for Inform 7 text; null for any other.</summary>
        public Inform7Folds? Folds { get; private set; }

        /// <summary>The file's tables lined up, for Inform 7 text; null for any other.</summary>
        public TableColumnsShown? Tables { get; private set; }

        public SourceFile File { get; } = file;
        public TextEditor Editor { get; } = editor;
        public TabItem Tab { get; } = tab;
        public bool Dirty { get; private set; }

        public void Saved(bool saved)
        {
            Dirty = !saved;
            Tab.Header = File.Name + (File.ReadOnly ? " (read only)" : "") + (Dirty ? " •" : "");
        }

        public void Install(InformGrammars grammars)
        {
            coloring?.Dispose();
            coloring = Editor.InstallTextMate(grammars);
            coloring.SetTheme(grammars.LoadTheme(grammars.Theme));
            if (InformGrammars.ScopeFor(File.Path) is { } scope)
            {
                coloring.SetGrammar(scope);
                if (scope.StartsWith("source.inform7", StringComparison.Ordinal))
                {
                    Editor.TextArea.IndentationStrategy = new Inform7Indentation(() => Editor.Options.IndentationString);
                    Folds ??= new Inform7Folds(Editor);
                    Tables ??= TableColumns.For(Editor);
                }
            }
        }
    }
}
