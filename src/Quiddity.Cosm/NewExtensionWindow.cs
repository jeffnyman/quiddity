// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Quiddity.Cosm;

/// <summary>
/// Begins a new extension in a project's materials folder: asks for its title and its
/// author (at first, the author of the story), and closes with the path of the file made,
/// or null if cancelled.
/// </summary>
public sealed partial class NewExtensionWindow : Window
{
    private readonly TextBox title = new() { MinWidth = 320, PlaceholderText = "Locksmith" };
    private readonly TextBox author = new() { MinWidth = 320 };
    private readonly TextBlock failed = new() { Foreground = Brushes.IndianRed, TextWrapping = TextWrapping.Wrap, MaxWidth = 480, IsVisible = false };

    /// <param name="materials">The project's materials folder, where the extension is made.</param>
    /// <param name="storySource">The project's source text, whose author is offered as the extension's.</param>
    public NewExtensionWindow(string materials, string? storySource)
    {
        Title = "New Extension";
        SizeToContent = SizeToContent.WidthAndHeight;
        // Over the window it belongs to, not wherever the system puts a new window
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        CanResize = false;
        if (storySource is not null && StoryAuthor().Match(storySource) is { Success: true } m) author.Text = m.Groups["author"].Value.Trim();

        var create = new Button { Content = "Create", IsDefault = true };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        create.Click += (_, _) =>
        {
            var (t, a) = ((title.Text ?? "").Trim(), (author.Text ?? "").Trim());
            try
            {
                Close(ExtensionFiles.Create(materials, t, a));
            }
            catch (Exception e) when (e is ArgumentException or IOException or UnauthorizedAccessException)
            {
                failed.Text = e.Message;
                failed.IsVisible = true;
            }
        };
        cancel.Click += (_, _) => Close(null);

        var form = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,*"),
            RowDefinitions = new RowDefinitions("Auto,Auto"),
            ColumnSpacing = 12,
            RowSpacing = 10,
        };
        Put(form, new TextBlock { Text = "Title", VerticalAlignment = VerticalAlignment.Center }, 0, 0);
        Put(form, title, 0, 1);
        Put(form, new TextBlock { Text = "Author", VerticalAlignment = VerticalAlignment.Center }, 1, 0);
        Put(form, author, 1, 1);
        Content = new StackPanel
        {
            Margin = new Thickness(16),
            Spacing = 12,
            Children =
            {
                new TextBlock
                {
                    Text = "The extension is made in this project's materials folder, where Inform finds it, as Extensions/Author/Title.i7x.",
                    TextWrapping = TextWrapping.Wrap,
                    MaxWidth = 480,
                    Opacity = 0.75,
                },
                form,
                failed,
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Children = { create, cancel },
                },
            },
        };
        Opened += (_, _) => title.Focus();
    }

    private static void Put(Grid grid, Control control, int row, int column)
    {
        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        grid.Children.Add(control);
    }

    /// <summary>A story's opening line, with its title and its author: <c>"Lab" by A Tester</c>, or <c>by "A Tester"</c>.</summary>
    [GeneratedRegex("""\A\s*"[^"\r\n]*"\s+by\s+"?(?<author>[^"\r\n]+?)"?\s*$""", RegexOptions.Multiline | RegexOptions.CultureInvariant)]
    private static partial Regex StoryAuthor();
}
