// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Quiddity.Cosm;

/// <summary>
/// A small dialog: asks for a line of text, such as a command or a label, closing with the
/// text or null; asks whether to go ahead with something, closing with true or false; or asks
/// which of two things to do, or neither.
/// </summary>
public sealed class AskWindow : Window
{
    private AskWindow(string title, string prompt, string? detail, Control? field, string yes, Func<object?> answer, object? no,
        (string Label, object Value)? other = null)
    {
        Title = title;
        SizeToContent = SizeToContent.WidthAndHeight;
        // Over the window it belongs to, not wherever the system puts a new window
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        CanResize = false;
        var ok = new Button { Content = yes, IsDefault = true };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        ok.Click += (_, _) =>
        {
            if (answer() is { } given) Close(given);
        };
        cancel.Click += (_, _) => Close(no);
        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Right,
            Children = { ok },
        };
        if (other is var (label, value))
        {
            var second = new Button { Content = label };
            second.Click += (_, _) => Close(value);
            buttons.Children.Add(second);
        }
        buttons.Children.Add(cancel);
        var panel = new StackPanel { Margin = new Thickness(16), Spacing = 10 };
        panel.Children.Add(new TextBlock { Text = prompt, TextWrapping = TextWrapping.Wrap, MaxWidth = 480 });
        if (detail is not null)
            panel.Children.Add(new TextBlock { Text = detail, TextWrapping = TextWrapping.Wrap, MaxWidth = 480, Opacity = 0.75 });
        if (field is not null) panel.Children.Add(field);
        panel.Children.Add(buttons);
        Content = panel;
        Opened += (_, _) =>
        {
            if (field is TextBox box)
            {
                box.Focus();
                box.SelectAll();
            }
            else
            {
                ok.Focus();
            }
        };
    }

    /// <summary>Asks for a line of text: trimmed, or null if none is given and none is allowed, or the dialog is cancelled.</summary>
    /// <param name="owner">The window it belongs to.</param>
    /// <param name="title">Its title.</param>
    /// <param name="prompt">What is asked.</param>
    /// <param name="value">The text to begin with.</param>
    /// <param name="allowEmpty">Whether no text at all is an answer, as for a label taken away.</param>
    public static async Task<string?> TextAsync(Window owner, string title, string prompt, string value, bool allowEmpty)
    {
        var box = new TextBox { Text = value, MinWidth = 360 };
        var warning = allowEmpty ? null : "A command cannot be empty.";
        var dialog = new AskWindow(title, prompt, null, box, "OK", () =>
        {
            var text = (box.Text ?? "").Trim();
            if (text.Length > 0 || allowEmpty) return text;
            box.PlaceholderText = warning;
            return null;
        }, null);
        return await dialog.ShowDialog<string?>(owner);
    }

    /// <summary>Asks whether to go ahead: true if the answer is yes.</summary>
    /// <param name="owner">The window it belongs to.</param>
    /// <param name="title">Its title.</param>
    /// <param name="question">What is asked.</param>
    /// <param name="yes">The text of the button that goes ahead.</param>
    /// <param name="detail">More about it, if there is more to say.</param>
    public static async Task<bool> ConfirmAsync(Window owner, string title, string question, string yes, string? detail = null)
    {
        var dialog = new AskWindow(title, question, detail, null, yes, () => true, false);
        return await dialog.ShowDialog<bool>(owner);
    }

    /// <summary>
    /// Asks which of two things to do: true for the first, false for the second, null if the
    /// dialog is cancelled, as for "Save" and "Don't Save" when closing.
    /// </summary>
    /// <param name="owner">The window it belongs to.</param>
    /// <param name="title">Its title.</param>
    /// <param name="question">What is asked.</param>
    /// <param name="first">The text of the first button, the default.</param>
    /// <param name="second">The text of the second.</param>
    /// <param name="detail">More about it, if there is more to say.</param>
    public static async Task<bool?> ChooseAsync(Window owner, string title, string question, string first, string second, string? detail = null)
    {
        var dialog = new AskWindow(title, question, detail, null, first, () => true, null, (second, false));
        return await dialog.ShowDialog<bool?>(owner);
    }
}
