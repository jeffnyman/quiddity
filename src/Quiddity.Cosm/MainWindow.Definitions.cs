// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.CodeCompletion;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;
using AvaloniaEdit.Snippets;

namespace Quiddity.Cosm;

/// <summary>
/// Go to definition, hover and completion in the source, from the Index as data of the
/// project's last build, through the library's <see cref="StoryDefinitions"/>: the same
/// lookup the language server gives editors. Until the project is built here, what its
/// last build wrote to <c>Index/index.json</c> is used.
/// </summary>
public sealed partial class MainWindow
{
    private StoryDefinitions? definitions;
    private CompletionWindow? completing;

    /// <summary>Learns what the project's last build found defined where, from its <c>index.json</c>; nothing if it has none.</summary>
    private void LearnDefinitions(InformProject loaded)
    {
        definitions = null;
        var file = Path.Combine(loaded.IndexFolder, "index.json");
        try
        {
            if (File.Exists(file) && StoryIndex.Parse(File.ReadAllText(file)) is { } data) definitions = new StoryDefinitions(data);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Without it, nothing is found until the project is built
        }
    }

    /// <summary>Learns what a build found defined where, if it made an index.</summary>
    private void LearnDefinitions(CompilationResult result)
    {
        if (result.IndexData is { } data) definitions = new StoryDefinitions(data);
    }

    /// <summary>
    /// Gives an editor hover, go to definition (F12, or Ctrl-click: Cmd-click on a Mac) and
    /// completion (Ctrl+Space).
    /// </summary>
    private void AttachDefinitions(TextEditor editor)
    {
        editor.PointerHover += (_, e) => ShowHover(editor, e);
        editor.PointerHoverStopped += (_, _) =>
        {
            ToolTip.SetIsOpen(editor, false);
            // Else the tip would show again wherever the pointer next rests in the editor
            ToolTip.SetTip(editor, null);
        };
        // Before the text area takes the click to place the caret or select
        editor.TextArea.AddHandler(PointerPressedEvent, (_, e) =>
        {
            if (!IsCommand(e.KeyModifiers) || !e.GetCurrentPoint(editor).Properties.IsLeftButtonPressed) return;
            if (editor.GetPositionFromPoint(e.GetPosition(editor)) is not { } position) return;
            if (FollowHeading(editor, position.Line, position.Column - 1) || GoToDefinition(editor, position.Line, position.Column - 1))
                e.Handled = true;
        }, RoutingStrategies.Tunnel);
        editor.TextArea.AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.F12 && e.KeyModifiers == KeyModifiers.None)
            {
                e.Handled = true;
                var caret = editor.TextArea.Caret;
                if (!FollowHeading(editor, caret.Line, caret.Column - 1) && !GoToDefinition(editor, caret.Line, caret.Column - 1)
                    && (definitions is not null || inform6Definitions is not null))
                    stage.Text = "Nothing defined is named there.";
            }
            else if (e.Key == Key.Space && e.KeyModifiers == KeyModifiers.Control)
            {
                e.Handled = true;
                Complete(editor);
            }
        }, RoutingStrategies.Tunnel);
    }

    private static bool IsCommand(KeyModifiers modifiers) =>
        modifiers.HasFlag(OperatingSystem.IsMacOS() ? KeyModifiers.Meta : KeyModifiers.Control);

    /// <summary>What is named at a character of a line of an editor, counting lines from 1 and characters from 0.</summary>
    private IReadOnlyList<SourceName> NamedAt(TextEditor editor, int line, int character)
    {
        if (definitions is null || line < 1 || line > editor.Document.LineCount) return [];
        var text = editor.Document.GetText(editor.Document.GetLineByNumber(line));
        return definitions.At(text, character);
    }

    /// <summary>Shows what is named under the pointer, and where it was made, as the language server's hover does.</summary>
    private void ShowHover(TextEditor editor, PointerEventArgs e)
    {
        if (editor.GetPositionFromPoint(e.GetPosition(editor)) is { } position && ShowHover(editor, position.Line, position.Column - 1))
            e.Handled = true;
    }

    /// <summary>Shows what is named at a character of a line, and where it was made; false if nothing is named there.</summary>
    private bool ShowHover(TextEditor editor, int line, int character)
    {
        if (program is not null) return ShowInform6Hover(editor, line, character);
        var found = NamedAt(editor, line, character);
        if (found.Count == 0) return false;
        var tip = new StackPanel { Spacing = 10, MaxWidth = 480 };
        foreach (var f in found.DistinctBy(f => (f.Item.Name, StoryDefinitions.Describe(f.Item), f.Item.Place)).Take(4))
        {
            var said = new TextBlock { TextWrapping = TextWrapping.Wrap };
            said.Inlines!.Add(new Avalonia.Controls.Documents.Run(f.Item.Name ?? "") { FontWeight = FontWeight.Bold });
            said.Inlines.Add(new Avalonia.Controls.Documents.Run(": " + StoryDefinitions.Describe(f.Item)));
            var where = f.Item.Place is { } place ? $"Made in {Path.GetFileName(place.File)}, line {place.Line}."
                : f.Item is IndexedProperty ? null : "Made by Inform's own extensions.";
            if (where is not null)
            {
                said.Inlines.Add(new Avalonia.Controls.Documents.LineBreak());
                said.Inlines.Add(new Avalonia.Controls.Documents.Run(where) { FontStyle = FontStyle.Italic });
            }
            tip.Children.Add(said);
        }
        ToolTip.SetTip(editor, tip);
        ToolTip.SetIsOpen(editor, true);
        return true;
    }

    /// <summary>
    /// Opens the file a heading of the story's source names, if a character of a line is in its
    /// name (<c>(see "woods.i7")</c>): begun with the heading if it does not yet exist. False if
    /// no such name is there.
    /// </summary>
    private bool FollowHeading(TextEditor editor, int line, int character)
    {
        if (project is null || program is not null || editor != open.Find(o => string.Equals(o.File.Path, project.Story, StringComparison.OrdinalIgnoreCase))?.Editor) return false;
        var heading = HeadingFiles.In(editor.Text).FirstOrDefault(h => h.Line == line - 1 && character >= h.Start && character <= h.Start + h.Length);
        if (heading is null) return false;
        ToolTip.SetIsOpen(editor, false);
        var file = project.FileOf(heading);
        FocusSoon(Open(file));
        if (!file.Exists) stage.Text = $"{heading.File} doesn't exist yet: it begins with its heading, and is made when you save.";
        return true;
    }

    /// <summary>
    /// Goes to where what is named at a character of a line was made: there, if it was made
    /// in one place; offering a choice, if in several. False if nothing is named there.
    /// </summary>
    private bool GoToDefinition(TextEditor editor, int line, int character)
    {
        if (program is not null) return GoToInform6Definition(editor, line, character);
        if (definitions is null)
        {
            stage.Text = "Build the project to find where things are defined.";
            return false;
        }
        var found = NamedAt(editor, line, character);
        if (found.Count == 0) return false;
        var places = found.Where(f => f.Item.Place is not null).DistinctBy(f => (f.Item.Place!.File, f.Item.Place.Line)).ToList();
        if (places.Count == 0)
        {
            stage.Text = $"{found[0].Item.Name} was made by Inform's own extensions, so there's nowhere to go.";
            return true;
        }
        ToolTip.SetIsOpen(editor, false);
        if (places.Count == 1)
        {
            GoTo(places[0].Item.Place!.File, places[0].Item.Place!.Line);
            return true;
        }
        var menu = new ContextMenu();
        foreach (var f in places)
        {
            var place = f.Item.Place!;
            var item = new MenuItem { Header = $"{f.Item.Name}: {StoryDefinitions.Describe(f.Item)} ({Path.GetFileName(place.File)}, line {place.Line})" };
            item.Click += (_, _) => GoTo(place.File, place.Line);
            menu.Items.Add(item);
        }
        menu.Open(editor);
        return true;
    }

    /// <summary>
    /// Offers the names and phrases which begin with the words typed before the caret, as the
    /// language server's completion does: a phrase put in with its values as blanks, which
    /// Tab moves between.
    /// </summary>
    private void Complete(TextEditor editor)
    {
        if (program is not null)
        {
            CompleteInform6(editor);
            return;
        }
        if (definitions is null)
        {
            stage.Text = "Build the project to complete the names it defines.";
            return;
        }
        var caret = editor.TextArea.Caret;
        var line = editor.Document.GetLineByNumber(caret.Line);
        var offered = definitions.Complete(editor.Document.GetText(line), caret.Column - 1);
        if (offered.Count == 0)
        {
            stage.Text = "Nothing to complete here.";
            return;
        }
        completing?.Close();
        completing = new CompletionWindow(editor.TextArea)
        {
            StartOffset = line.Offset + offered[0].Start,
            EndOffset = caret.Offset,
            CloseWhenCaretAtBeginning = true,
        };
        foreach (var c in offered.OrderBy(c => c.Label, StringComparer.OrdinalIgnoreCase))
            completing.CompletionList.CompletionData.Add(new Offered(c));
        completing.CompletionList.SelectedItem = completing.CompletionList.CompletionData[0];
        completing.Closed += (_, _) => completing = null;
        completing.Show();
    }

    /// <summary>A name or phrase offered for completion.</summary>
    private sealed class Offered(SourceCompletion completion) : ICompletionData
    {
        public IImage? Image => null;
        public string Text => completion.Label;
        public object Content => completion.Label;
        public object Description => StoryDefinitions.Describe(completion.Item);
        public double Priority => 0;

        public void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs)
        {
            if (!completion.HasBlanks)
            {
                textArea.Document.Replace(completionSegment, completion.Text);
                return;
            }
            textArea.Document.Remove(completionSegment);
            textArea.Caret.Offset = completionSegment.Offset;
            var snippet = new Snippet();
            foreach (var part in completion.Parts)
                snippet.Elements.Add(part.IsBlank ? new SnippetReplaceableTextElement { Text = part.Text } : new SnippetTextElement { Text = part.Text });
            snippet.Insert(textArea);
        }
    }
}
