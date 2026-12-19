// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaEdit;
using AvaloniaEdit.Rendering;

namespace Quiddity.Cosm;

/// <summary>
/// An editor's text cursor, drawn 2 pixels wide in the color of the text. AvaloniaEdit draws
/// its own half a pixel wide, a width it doesn't let be changed, which is hard to see on a
/// high-resolution screen; so its own is made transparent and this is drawn in its place,
/// blinking as it does, and only while the editor has the focus.
/// </summary>
public sealed class WideCaret : IBackgroundRenderer
{
    private const double Width = 2;
    private readonly TextEditor editor;
    private readonly DispatcherTimer blink = new() { Interval = TimeSpan.FromMilliseconds(530) };
    private bool shown = true;

    private WideCaret(TextEditor editor)
    {
        this.editor = editor;
        blink.Tick += (_, _) =>
        {
            shown = !shown;
            Redraw();
        };
    }

    /// <summary>Gives an editor this cursor in place of its own.</summary>
    public static void Attach(TextEditor editor)
    {
        var caret = new WideCaret(editor);
        var area = editor.TextArea;
        area.CaretBrush = Brushes.Transparent;
        area.TextView.BackgroundRenderers.Add(caret);
        // Moving the cursor shows it at once, as a text cursor does, and starts its blinking again
        area.Caret.PositionChanged += (_, _) => caret.Restart();
        area.GotFocus += (_, _) => caret.Restart();
        area.LostFocus += (_, _) =>
        {
            caret.blink.Stop();
            caret.Redraw();
        };
        editor.DetachedFromVisualTree += (_, _) => caret.blink.Stop();
    }

    public KnownLayer Layer => KnownLayer.Background;

    public void Draw(TextView textView, DrawingContext drawingContext)
    {
        var area = editor.TextArea;
        if (!shown || !area.IsFocused || area.Document is null) return;
        var position = area.Caret.Position;
        var top = textView.GetVisualPosition(position, VisualYPosition.LineTop);
        var bottom = textView.GetVisualPosition(position, VisualYPosition.LineBottom);
        var offset = textView.ScrollOffset;
        var brush = editor.Foreground ?? Brushes.Gray;
        drawingContext.FillRectangle(brush, new Rect(top.X - offset.X - Width / 2, top.Y - offset.Y, Width, bottom.Y - top.Y));
    }

    private void Restart()
    {
        shown = true;
        blink.Stop();
        if (editor.TextArea.IsFocused) blink.Start();
        Redraw();
    }

    private void Redraw() => editor.TextArea.TextView.InvalidateLayer(KnownLayer.Background);
}
