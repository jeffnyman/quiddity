// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Quiddity.Cosm;

/// <summary>
/// Chooses the font the source text is shown in, from those installed, its size and its
/// letter spacing; the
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
        var more = Form(13);
        Put(form, new TextBlock { Text = "Source text font", VerticalAlignment = VerticalAlignment.Center }, 0, 0);
        Put(form, fonts, 0, 1);
        Put(form, new TextBlock { Text = "Size", VerticalAlignment = VerticalAlignment.Center }, 1, 0);
        Put(form, size, 1, 1);
        Put(form, new TextBlock { Text = "Letter spacing", VerticalAlignment = VerticalAlignment.Center }, 2, 0);
        Put(form, letterSpacing, 2, 1);
        Put(more, new TextBlock { Text = "Page size", VerticalAlignment = VerticalAlignment.Center }, 0, 0);
        Put(more, pagesZoom, 0, 1);
        var layout = new TextBlock { Text = "Layout", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) };
        Grid.SetColumnSpan(layout, 2);
        Put(more, layout, 1, 0);
        Put(more, new TextBlock { Text = "Source files", VerticalAlignment = VerticalAlignment.Center }, 2, 0);
        Put(more, sourceSide, 2, 1);
        Put(more, new TextBlock { Text = "Editor and pages", VerticalAlignment = VerticalAlignment.Center }, 3, 0);
        Put(more, arrangement, 3, 1);
        Put(more, new TextBlock { Text = "Pages", VerticalAlignment = VerticalAlignment.Center }, 4, 0);
        Put(more, pagesPlace, 4, 1);
        var extensionsHeading = new TextBlock { Text = "Extensions", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) };
        Grid.SetColumnSpan(extensionsHeading, 2);
        Put(more, extensionsHeading, 5, 0);
        Grid.SetColumnSpan(legacy, 2);
        Put(more, legacy, 6, 0);
        var legacyNote = new TextBlock
        {
            Text = "The shared folder Inform apps before 10.1 installed extensions into. Builds warn when they use one from there; " +
                   "Quiddity installs extensions only into the project's materials folder.",
            Opacity = 0.7,
            FontSize = 12,
            TextWrapping = TextWrapping.Wrap,
        };
        Grid.SetColumnSpan(legacyNote, 2);
        Put(more, legacyNote, 7, 0);
        var inform6Heading = new TextBlock { Text = "Inform 6 programs", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) };
        Grid.SetColumnSpan(inform6Heading, 2);
        Put(more, inform6Heading, 8, 0);
        Put(more, new TextBlock { Text = "Switches and paths", VerticalAlignment = VerticalAlignment.Center }, 9, 0);
        Put(more, inform6Arguments, 9, 1);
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
        Put(more, inform6Note, 10, 0);
        var startingHeading = new TextBlock { Text = "Starting", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) };
        Grid.SetColumnSpan(startingHeading, 2);
        Put(more, startingHeading, 11, 0);
        Grid.SetColumnSpan(reopen, 2);
        Put(more, reopen, 12, 0);
        Content = new StackPanel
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
