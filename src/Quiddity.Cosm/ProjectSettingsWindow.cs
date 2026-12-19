// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Quiddity.Cosm;

/// <summary>
/// Changes a project's settings, those the Inform apps keep in its <c>Settings.plist</c> and
/// builds follow: the story format, whether a release is bound into a Blorb, and whether the
/// story's random numbers are predictable. Closes with the settings saved, or with null if
/// cancelled or they could not be saved. The file's other settings, which the apps keep, are
/// left as they are.
/// </summary>
public sealed class ProjectSettingsWindow : Window
{
    private readonly RadioButton glulx = new() { Content = "Glulx (.ulx): the default, for larger stories", GroupName = "format" };
    private readonly RadioButton zMachine = new() { Content = "Z-machine version 8 (.z8): smaller stories, for older interpreters", GroupName = "format" };
    private readonly CheckBox blorb = new() { Content = "Bind up into a Blorb file on release" };
    private readonly CheckBox predictable = new() { Content = "Make random numbers predictable, as for testing" };
    private readonly TextBlock failed = new() { Foreground = Brushes.IndianRed, TextWrapping = TextWrapping.Wrap, MaxWidth = 480, IsVisible = false };

    /// <param name="project">The project's <c>.inform</c> folder.</param>
    public ProjectSettingsWindow(string project)
    {
        Title = "Project Settings";
        SizeToContent = SizeToContent.WidthAndHeight;
        // Over the window it belongs to, not wherever the system puts a new window
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        CanResize = false;
        var settings = ProjectSettings.Of(project);
        (settings.Format == StoryFormat.ZMachine ? zMachine : glulx).IsChecked = true;
        blorb.IsChecked = settings.CreateBlorb;
        predictable.IsChecked = settings.PredictableRandom;

        var save = new Button { Content = "Save", IsDefault = true };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        save.Click += (_, _) =>
        {
            var changed = settings with
            {
                Format = zMachine.IsChecked == true ? StoryFormat.ZMachine : StoryFormat.Glulx,
                CreateBlorb = blorb.IsChecked == true,
                PredictableRandom = predictable.IsChecked == true,
            };
            try
            {
                changed.Save(project);
                Close(changed);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                failed.Text = "The settings could not be saved: " + e.Message;
                failed.IsVisible = true;
            }
        };
        cancel.Click += (_, _) => Close(null);

        Content = new StackPanel
        {
            Margin = new Thickness(16),
            Spacing = 8,
            Children =
            {
                new TextBlock { Text = "Story format", FontWeight = FontWeight.SemiBold },
                glulx,
                zMachine,
                new TextBlock { Text = "Release", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) },
                blorb,
                new TextBlock { Text = "Testing", FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 8, 0, 0) },
                predictable,
                new TextBlock
                {
                    Text = "Kept in the project's Settings.plist, as the Inform apps keep them; the next build follows them. " +
                           "Tests are always built with predictable random numbers, and releases never are.",
                    TextWrapping = TextWrapping.Wrap,
                    MaxWidth = 480,
                    Opacity = 0.75,
                },
                failed,
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 8, 0, 0),
                    Children = { save, cancel },
                },
            },
        };
    }
}
