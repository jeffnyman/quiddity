// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Quiddity.Cosm;

/// <summary>
/// Asks the player for the name of a file a story is to save or open: a saved game, a
/// transcript, a record of commands or a file of the story's own. The file is kept beside
/// the story file, as the story's interpreter keeps it there.
/// </summary>
public sealed class FileNameWindow : Window
{
    private readonly TextBox name = new() { MinWidth = 360 };

    public FileNameWindow(FileNameRequest request, string folder)
    {
        var what = request.Usage switch
        {
            FileUsage.SavedGame => "saved game",
            FileUsage.Transcript => "transcript",
            FileUsage.InputRecord => "record of commands",
            _ => "file",
        };
        Title = (request.ForWriting ? "Save a " : "Open a ") + what;
        SizeToContent = SizeToContent.WidthAndHeight;
        // Over the window it belongs to, not wherever the system puts a new window
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        CanResize = false;
        name.Text = request.DefaultName;
        var ok = new Button { Content = request.ForWriting ? "Save" : "Open", IsDefault = true };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        ok.Click += (_, _) => Close(name.Text ?? "");
        cancel.Click += (_, _) => Close(null);
        Content = new StackPanel
        {
            Margin = new Thickness(16),
            Spacing = 10,
            Children =
            {
                new TextBlock { Text = $"The name of the {what}, in {folder}", TextWrapping = Avalonia.Media.TextWrapping.Wrap, MaxWidth = 480 },
                name,
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Children = { ok, cancel },
                },
            },
        };
        Opened += (_, _) =>
        {
            name.Focus();
            name.SelectAll();
        };
    }
}
