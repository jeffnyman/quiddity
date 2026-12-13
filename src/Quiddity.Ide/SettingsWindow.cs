// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Quiddity.Ide;

/// <summary>
/// Chooses the font the source text is shown in, from those installed, and its size; the
/// size of the pages (the Results, the Index and the manuals); and where the window's panels
/// go. Each change is shown at once, in the window as well as in the sample here.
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
        CanResize = false;

        fonts.Items.Add(Choice("Serif (default)", IdeSettings.SerifFonts));
        fonts.Items.Add(Choice("Monospaced", IdeSettings.MonospacedFonts));
        foreach (var name in FontManager.Current.SystemFonts.Select(f => f.Name).Distinct().Order(StringComparer.CurrentCultureIgnoreCase))
            fonts.Items.Add(Choice(name, name));
        fonts.SelectedItem = fonts.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag! == settings.EditorFont)
                             ?? fonts.Items[0];
        size.Value = (decimal)settings.EditorFontSize;
        pagesZoom.Value = settings.PagesZoom;
        sourceSide.SelectedIndex = settings.SourceOnRight ? 1 : 0;
        arrangement.SelectedIndex = settings.Stacked ? 1 : 0;
        pagesPlace.SelectedIndex = settings.PagesFirst ? 1 : 0;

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

        var done = new Button { Content = "Done", HorizontalAlignment = HorizontalAlignment.Right, IsDefault = true, IsCancel = true };
        done.Click += (_, _) => Close();
        var form = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,*"),
            RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto,Auto,Auto,Auto"),
            ColumnSpacing = 12,
            RowSpacing = 10,
        };
        Put(form, new TextBlock { Text = "Source text font", VerticalAlignment = VerticalAlignment.Center }, 0, 0);
        Put(form, fonts, 0, 1);
        Put(form, new TextBlock { Text = "Size", VerticalAlignment = VerticalAlignment.Center }, 1, 0);
        Put(form, size, 1, 1);
        Put(form, new TextBlock { Text = "Page size", VerticalAlignment = VerticalAlignment.Center }, 2, 0);
        Put(form, pagesZoom, 2, 1);
        var layout = new TextBlock { Text = "Layout", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) };
        Grid.SetColumnSpan(layout, 2);
        Put(form, layout, 3, 0);
        Put(form, new TextBlock { Text = "Source files", VerticalAlignment = VerticalAlignment.Center }, 4, 0);
        Put(form, sourceSide, 4, 1);
        Put(form, new TextBlock { Text = "Editor and pages", VerticalAlignment = VerticalAlignment.Center }, 5, 0);
        Put(form, arrangement, 5, 1);
        Put(form, new TextBlock { Text = "Pages", VerticalAlignment = VerticalAlignment.Center }, 6, 0);
        Put(form, pagesPlace, 6, 1);
        Content = new StackPanel
        {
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
                done,
            },
        };
        ShowSample();
    }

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
    }
}
