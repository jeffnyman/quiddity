// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace Quiddity.Cosm;

/// <summary>
/// Chooses the font the source text is shown in, from those installed, its size and its
/// letter spacing; how the editor shows it (the cursor, line numbers, wrapping, folding); the
/// size of the pages (the Results, the Index and the manuals); where the window's panels
/// go; whether builds use the legacy extensions area; what Inform 6 programs are compiled with; and whether Cosm reopens what was open last. Each change is shown at once, in the window as well as in the sample here.
/// </summary>
public sealed class SettingsWindow : Window
{
    private const string Sample = "The Clearing is a room. \"Pines stand all around.\"\n" +
                                  "Instead of taking the pinecone: say \"It's sticky.\"";

    private readonly IdeSettings settings;
    private readonly Action changed;
    private readonly ComboBox fonts = new() { MinWidth = 320, MaxDropDownHeight = 420, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly NumericUpDown size = new()
    {
        Minimum = (decimal)IdeSettings.SmallestFontSize,
        Maximum = (decimal)IdeSettings.LargestFontSize,
        Increment = 1,
        FormatString = "0",
        Width = 140,
        HorizontalAlignment = HorizontalAlignment.Left,
    };
    private readonly NumericUpDown letterSpacing = new()
    {
        Minimum = (decimal)IdeSettings.SmallestLetterSpacing,
        Maximum = (decimal)IdeSettings.LargestLetterSpacing,
        Increment = 0.25m,
        FormatString = "0.##",
        Width = 140,
        HorizontalAlignment = HorizontalAlignment.Left,
    };
    private readonly NumericUpDown pagesZoom = new()
    {
        Minimum = IdeSettings.SmallestPagesZoom,
        Maximum = IdeSettings.LargestPagesZoom,
        Increment = 10,
        FormatString = "0'%'",
        Width = 140,
        HorizontalAlignment = HorizontalAlignment.Left,
    };
    private readonly TextBlock sample = new() { Text = Sample, TextWrapping = TextWrapping.Wrap };
    private readonly ComboBox sourceSide = Choices("On the left", "On the right");
    private readonly ComboBox arrangement = Choices("Side by side", "One above the other");
    private readonly CheckBox legacy = new()
    {
        Content = new TextBlock
        {
            Text = "Also use extensions from the legacy extensions area:\n" + IdeSettings.LegacyExtensionsFolder,
            TextWrapping = TextWrapping.Wrap,
        },
    };
    private readonly ComboBox caret = Choices("Thin", "Normal", "Wide");
    private readonly CheckBox lineNumbers = new() { Content = "Show line numbers" };
    private readonly CheckBox wrapLines = new() { Content = "Wrap long lines to the editor's width" };
    private readonly CheckBox indentWrapped = new() { Content = "Indent wrapped lines one tab more than the line" };
    private readonly CheckBox folding = new() { Content = "Fold Inform 7 by heading and by indented block" };
    private readonly CheckBox alignTables = new() { Content = "Line up the columns of Inform 7 tables" };
    private readonly CheckBox reopen = new() { Content = "Reopen the last project or program when Cosm starts" };
    private readonly TextBox inform6Arguments = new()
    {
        PlaceholderText = "-v8",
        FontFamily = new FontFamily(IdeSettings.MonospacedFonts),
        MinWidth = 320,
    };
    private readonly ComboBox pagesPlace = Choices("After the editor (right or below)", "Before the editor (left or above)");

    /// <param name="settings">The settings to change, in place.</param>
    /// <param name="changed">Called after each change, to show it and save it.</param>
    public SettingsWindow(IdeSettings settings, Action changed)
    {
        this.settings = settings;
        this.changed = changed;
        Title = "IDE Settings";
        Width = 560;
        SizeToContent = SizeToContent.Height;
        // Over the window it belongs to, not wherever the system puts a new window
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        CanResize = false;

        fonts.Items.Add(Choice("Serif (default)", IdeSettings.SerifFonts));
        fonts.Items.Add(Choice("Monospaced", IdeSettings.MonospacedFonts));
        foreach (var name in FontManager.Current.SystemFonts.Select(f => f.Name).Distinct().Order(StringComparer.CurrentCultureIgnoreCase))
            fonts.Items.Add(Choice(name, name));
        fonts.SelectedItem = fonts.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag! == settings.EditorFont)
                             ?? fonts.Items[0];
        size.Value = (decimal)settings.EditorFontSize;
        letterSpacing.Value = (decimal)settings.EditorLetterSpacing;
        pagesZoom.Value = settings.PagesZoom;
        sourceSide.SelectedIndex = settings.SourceOnRight ? 1 : 0;
        arrangement.SelectedIndex = settings.Stacked ? 1 : 0;
        pagesPlace.SelectedIndex = settings.PagesFirst ? 1 : 0;
        legacy.IsChecked = settings.UseLegacyExtensions;
        reopen.IsChecked = settings.ReopenLast;
        caret.SelectedIndex = Array.IndexOf(IdeSettings.CaretWidths, settings.CaretWidth);
        lineNumbers.IsChecked = settings.LineNumbers;
        wrapLines.IsChecked = settings.WrapLines;
        indentWrapped.IsChecked = settings.IndentWrappedLines;
        indentWrapped.IsEnabled = settings.WrapLines;
        folding.IsChecked = settings.Folding;
        alignTables.IsChecked = settings.AlignTables;
        inform6Arguments.Text = settings.Inform6Arguments;

        fonts.SelectionChanged += (_, _) =>
        {
            if (fonts.SelectedItem is ComboBoxItem { Tag: string font }) settings.EditorFont = font;
            Changed();
        };
        size.ValueChanged += (_, _) =>
        {
            if (size.Value is { } value) settings.EditorFontSize = (double)value;
            Changed();
        };
        letterSpacing.ValueChanged += (_, _) =>
        {
            settings.EditorLetterSpacing = letterSpacing.Value is { } value ? (double)value : 0;
            Changed();
        };

        pagesZoom.ValueChanged += (_, _) =>
        {
            if (pagesZoom.Value is { } value) settings.PagesZoom = (int)value;
            Changed();
        };

        sourceSide.SelectionChanged += (_, _) =>
        {
            settings.SourceOnRight = sourceSide.SelectedIndex == 1;
            Changed();
        };
        arrangement.SelectionChanged += (_, _) =>
        {
            settings.Stacked = arrangement.SelectedIndex == 1;
            Changed();
        };
        pagesPlace.SelectionChanged += (_, _) =>
        {
            settings.PagesFirst = pagesPlace.SelectedIndex == 1;
            Changed();
        };
        legacy.IsCheckedChanged += (_, _) =>
        {
            settings.UseLegacyExtensions = legacy.IsChecked == true;
            Changed();
        };

        caret.SelectionChanged += (_, _) =>
        {
            if (caret.SelectedIndex >= 0) settings.CaretWidth = IdeSettings.CaretWidths[caret.SelectedIndex];
            Changed();
        };
        lineNumbers.IsCheckedChanged += (_, _) =>
        {
            settings.LineNumbers = lineNumbers.IsChecked == true;
            Changed();
        };
        wrapLines.IsCheckedChanged += (_, _) =>
        {
            settings.WrapLines = wrapLines.IsChecked == true;
            // Only wrapped lines are indented
            indentWrapped.IsEnabled = settings.WrapLines;
            Changed();
        };
        indentWrapped.IsCheckedChanged += (_, _) =>
        {
            settings.IndentWrappedLines = indentWrapped.IsChecked == true;
            Changed();
        };
        folding.IsCheckedChanged += (_, _) =>
        {
            settings.Folding = folding.IsChecked == true;
            Changed();
        };
        alignTables.IsCheckedChanged += (_, _) =>
        {
            settings.AlignTables = alignTables.IsChecked == true;
            Changed();
        };

        reopen.IsCheckedChanged += (_, _) =>
        {
            settings.ReopenLast = reopen.IsChecked == true;
            Changed();
        };

        inform6Arguments.TextChanged += (_, _) =>
        {
            settings.Inform6Arguments = inform6Arguments.Text ?? "";
            Changed();
        };

        var done = new Button { Content = "Done", HorizontalAlignment = HorizontalAlignment.Right, IsDefault = true, IsCancel = true };
        done.Click += (_, _) => Close();
        // The font's settings above its sample, the rest below; their labels line up
        var form = Form(3);
        var more = Form(20);
        Put(form, new TextBlock { Text = "Source text font", VerticalAlignment = VerticalAlignment.Center }, 0, 0);
        Put(form, fonts, 0, 1);
        Put(form, new TextBlock { Text = "Size", VerticalAlignment = VerticalAlignment.Center }, 1, 0);
        Put(form, size, 1, 1);
        Put(form, new TextBlock { Text = "Letter spacing", VerticalAlignment = VerticalAlignment.Center }, 2, 0);
        Put(form, letterSpacing, 2, 1);
        Put(more, new TextBlock { Text = "Page size", VerticalAlignment = VerticalAlignment.Center }, 8, 0);
        Put(more, pagesZoom, 8, 1);
        var editorHeading = new TextBlock { Text = "Editor", FontWeight = FontWeight.SemiBold };
        Grid.SetColumnSpan(editorHeading, 2);
        Put(more, editorHeading, 0, 0);
        Put(more, new TextBlock { Text = "Text cursor", VerticalAlignment = VerticalAlignment.Center }, 1, 0);
        Put(more, caret, 1, 1);
        foreach (var (box, row) in new[] { (lineNumbers, 2), (wrapLines, 3), (indentWrapped, 4), (folding, 5), (alignTables, 6) })
        {
            Grid.SetColumnSpan(box, 2);
            Put(more, box, row, 0);
        }
        var layout = new TextBlock { Text = "Layout", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) };
        Grid.SetColumnSpan(layout, 2);
        Put(more, layout, 7, 0);
        Put(more, new TextBlock { Text = "Source files", VerticalAlignment = VerticalAlignment.Center }, 9, 0);
        Put(more, sourceSide, 9, 1);
        Put(more, new TextBlock { Text = "Editor and pages", VerticalAlignment = VerticalAlignment.Center }, 10, 0);
        Put(more, arrangement, 10, 1);
        Put(more, new TextBlock { Text = "Pages", VerticalAlignment = VerticalAlignment.Center }, 11, 0);
        Put(more, pagesPlace, 11, 1);
        var extensionsHeading = new TextBlock { Text = "Extensions", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) };
        Grid.SetColumnSpan(extensionsHeading, 2);
        Put(more, extensionsHeading, 12, 0);
        Grid.SetColumnSpan(legacy, 2);
        Put(more, legacy, 13, 0);
        var legacyNote = new TextBlock
        {
            Text = "The shared folder Inform apps before 10.1 installed extensions into. Builds warn when they use one from there; " +
                   "Quiddity installs extensions only into the project's materials folder.",
            Opacity = 0.7,
            FontSize = 12,
            TextWrapping = TextWrapping.Wrap,
        };
        Grid.SetColumnSpan(legacyNote, 2);
        Put(more, legacyNote, 14, 0);
        var inform6Heading = new TextBlock { Text = "Inform 6 programs", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) };
        Grid.SetColumnSpan(inform6Heading, 2);
        Put(more, inform6Heading, 15, 0);
        Put(more, new TextBlock { Text = "Switches and paths", VerticalAlignment = VerticalAlignment.Center }, 16, 0);
        Put(more, inform6Arguments, 16, 1);
        var inform6Note = new TextBlock
        {
            Text = "Given to Inform 6 before the program, as on its command line, such as -v8. " +
                   "A program that includes the Inform 6 Library or PunyInform is given the copy Quiddity includes, " +
                   "unless an +include_path is set here (or on its !% lines). A program's own !% lines are followed too.",
            Opacity = 0.7,
            FontSize = 12,
            TextWrapping = TextWrapping.Wrap,
        };
        Grid.SetColumnSpan(inform6Note, 2);
        Put(more, inform6Note, 17, 0);
        var startingHeading = new TextBlock { Text = "Starting", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) };
        Grid.SetColumnSpan(startingHeading, 2);
        Put(more, startingHeading, 18, 0);
        Grid.SetColumnSpan(reopen, 2);
        Put(more, reopen, 19, 0);
        var all = new StackPanel
        {
            [Grid.IsSharedSizeScopeProperty] = true,
            Margin = new Thickness(16),
            Spacing = 14,
            Children =
            {
                form,
                new Border
                {
                    BorderThickness = new Thickness(1),
                    BorderBrush = Brushes.Gray,
                    Padding = new Thickness(10),
                    Child = sample,
                },
                new TextBlock
                {
                    Text = "In the editor, Ctrl (Cmd on a Mac) with + or - also changes the size, and with 0 restores it.",
                    Opacity = 0.7,
                    FontSize = 12,
                    TextWrapping = TextWrapping.Wrap,
                },
                more,
                done,
            },
        };
        // Scrolls on a screen too short for it all
        Content = new ScrollViewer { Content = all, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        Opened += (_, _) =>
        {
            if (Screens.ScreenFromWindow(this) is { } screen)
                MaxHeight = screen.WorkingArea.Height / screen.Scaling * 0.9;
        };
        ShowSample();
    }

    private static Grid Form(int rows) => new()
    {
        ColumnDefinitions = [new ColumnDefinition(GridLength.Auto) { SharedSizeGroup = "label" }, new ColumnDefinition(GridLength.Star)],
        RowDefinitions = new RowDefinitions(string.Join(',', Enumerable.Repeat("Auto", rows))),
        ColumnSpacing = 12,
        RowSpacing = 10,
    };

    private static ComboBox Choices(params string[] labels)
    {
        var box = new ComboBox { MinWidth = 320, HorizontalAlignment = HorizontalAlignment.Left };
        foreach (var label in labels) box.Items.Add(new ComboBoxItem { Content = label });
        return box;
    }

    private static ComboBoxItem Choice(string label, string font) =>
        new() { Content = new TextBlock { Text = label, FontFamily = new FontFamily(font) }, Tag = font };

    private static void Put(Grid grid, Control control, int row, int column)
    {
        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        grid.Children.Add(control);
    }

    private void Changed()
    {
        ShowSample();
        changed();
    }

    private void ShowSample()
    {
        sample.FontFamily = new FontFamily(settings.EditorFont);
        sample.FontSize = settings.EditorFontSize;
        sample.LetterSpacing = settings.EditorLetterSpacing;
    }
}
