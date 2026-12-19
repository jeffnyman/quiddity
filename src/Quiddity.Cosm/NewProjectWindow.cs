// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

namespace Quiddity.Cosm;

/// <summary>What a <see cref="NewProjectWindow"/> makes.</summary>
public enum NewKind
{
    /// <summary>An Inform 7 project, <c>Title.inform</c>.</summary>
    Inform7Project,

    /// <summary>An Inform 6 program, <c>Title.inf</c>.</summary>
    Inform6Program,
}

/// <summary>
/// Begins a new Inform 7 project or Inform 6 program: asks for its title, its author and the
/// folder it goes in (offering those given last time), and closes with the path of the
/// project or program made, or null if cancelled. Given an example's source (from a
/// manual's link), the project's story is that, and no author is asked for.
/// </summary>
public sealed class NewProjectWindow : Window
{
    private readonly TextBox title = new() { MinWidth = 360, PlaceholderText = "The Example Story" };
    private readonly TextBox author = new() { MinWidth = 360 };
    private readonly TextBox folder = new() { MinWidth = 360 };
    private readonly ComboBox library = new()
    {
        ItemsSource = new[] { "The Inform 6 Library", "PunyInform", "None" },
        SelectedIndex = 0,
        MinWidth = 360,
    };
    private readonly TextBlock makes = new() { TextWrapping = TextWrapping.Wrap, MaxWidth = 520, Opacity = 0.75, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly TextBlock failed = new() { Foreground = Brushes.IndianRed, TextWrapping = TextWrapping.Wrap, MaxWidth = 520, IsVisible = false, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly NewKind kind;

    /// <param name="kind">Whether to make an Inform 7 project or an Inform 6 program.</param>
    /// <param name="settings">The IDE's settings, which offer the author and folder given last, and keep those given now.</param>
    /// <param name="example">A documentation example to start a project from: its title and its source.</param>
    public NewProjectWindow(NewKind kind, IdeSettings settings, (string Title, string Source)? example = null)
    {
        this.kind = kind;
        Title = kind == NewKind.Inform7Project ? "New Inform 7 Project" : "New Inform 6 Program";
        SizeToContent = SizeToContent.WidthAndHeight;
        // Over the window it belongs to, not wherever the system puts a new window
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        CanResize = false;
        author.Text = settings.Author;
        folder.Text = settings.NewFolder is { } last && Directory.Exists(last) ? last : DefaultFolder();
        if (example is { } e) title.Text = e.Title;
        title.TextChanged += (_, _) => ShowMakes();
        folder.TextChanged += (_, _) => ShowMakes();
        ShowMakes();

        var browse = new Button { Content = "Browse..." };
        browse.Click += async (_, _) =>
        {
            var start = Directory.Exists(folder.Text) ? await StorageProvider.TryGetFolderFromPathAsync(folder.Text!) : null;
            var chosen = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = kind == NewKind.Inform7Project ? "Where should the project go?" : "Where should the program go?",
                AllowMultiple = false,
                SuggestedStartLocation = start,
            });
            if (chosen is [var f] && f.TryGetLocalPath() is { } path) folder.Text = path;
        };

        var create = new Button { Content = "Create", IsDefault = true };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        create.Click += (_, _) =>
        {
            var (t, a, f) = ((title.Text ?? "").Trim(), (author.Text ?? "").Trim(), (folder.Text ?? "").Trim());
            try
            {
                if (t.Length == 0) throw new ArgumentException("The title is needed.");
                if (f.Length == 0 || !Path.IsPathRooted(f)) throw new ArgumentException("The folder is needed, as a full path.");
                var made = kind == NewKind.Inform7Project
                    ? Story.CreateProject(f, t, a, example?.Source).ProjectPath!
                    : Inform6Program.Create(f, t, a, Library());
                if (example is null) settings.Author = a;
                settings.NewFolder = f;
                settings.Save();
                Close(made);
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
            {
                failed.Text = ex.Message;
                failed.IsVisible = true;
            }
        };
        cancel.Click += (_, _) => Close(null);

        var form = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"),
            RowDefinitions = new RowDefinitions(example is null ? "Auto,Auto,Auto,Auto" : "Auto,Auto"),
            ColumnSpacing = 12,
            RowSpacing = 10,
        };
        Put(form, Label("Title"), 0, 0);
        Put(form, title, 0, 1);
        if (example is null)
        {
            Put(form, Label("Author"), 1, 0);
            Put(form, author, 1, 1);
        }
        var folderRow = example is null ? 2 : 1;
        Put(form, Label("Folder"), folderRow, 0);
        Put(form, folder, folderRow, 1);
        Put(form, browse, folderRow, 2);
        if (kind == NewKind.Inform6Program)
        {
            Put(form, Label("Library"), 3, 0);
            Put(form, library, 3, 1);
        }

        var about = kind == NewKind.Inform7Project
            ? example is null
                ? "The project begins with its title, its author and one room, so it compiles at once."
                : "The project's source is the example's."
            : "The program is a single .inf file. With a library, it begins as a story with one room. Quiddity includes both libraries, and gives a program the one it includes, unless an include path is set in IDE Settings.";
        var panel = new StackPanel
        {
            Margin = new Thickness(16),
            Spacing = 12,
            Children =
            {
                new TextBlock { Text = about, TextWrapping = TextWrapping.Wrap, MaxWidth = 520, Opacity = 0.75, HorizontalAlignment = HorizontalAlignment.Left },
                form,
            },
        };
        panel.Children.Add(makes);
        panel.Children.Add(failed);
        panel.Children.Add(new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Right,
            Children = { create, cancel },
        });
        Content = panel;
        Opened += (_, _) =>
        {
            title.Focus();
            title.SelectAll();
        };
    }

    /// <summary>The library chosen for a new Inform 6 program, if any.</summary>
    private Inform6Library? Library() => library.SelectedIndex switch
    {
        0 => Inform6Library.Standard,
        1 => Inform6Library.PunyInform,
        _ => null,
    };

    /// <summary>Says what will be made, and where.</summary>
    private void ShowMakes()
    {
        var name = Story.ProjectName(title.Text ?? "");
        var where = (folder.Text ?? "").Trim();
        makes.Text = name.Length == 0 || where.Length == 0
            ? ""
            : $"Makes {Path.Combine(where, name + (kind == NewKind.Inform7Project ? ".inform" : ".inf"))}";
    }

    /// <summary>Where new work goes until some has been made: the Documents folder, or home.</summary>
    private static string DefaultFolder()
    {
        var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        return Directory.Exists(documents) ? documents : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    }

    private static TextBlock Label(string text) => new() { Text = text, VerticalAlignment = VerticalAlignment.Center };

    private static void Put(Grid grid, Control control, int row, int column)
    {
        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        grid.Children.Add(control);
    }
}
