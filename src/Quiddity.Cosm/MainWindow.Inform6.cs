// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics;
using System.Net;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using AvaloniaEdit;
using AvaloniaEdit.CodeCompletion;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;
using AvaloniaEdit.Rendering;

namespace Quiddity.Cosm;

/// <summary>
/// Inform 6 programs, opened in place of an Inform project: a program's main source file
/// and the files it includes, checked by Inform 6 as they are typed, their errors and
/// warnings marked where they lie; hover, go to definition and completion from the names
/// the program defines; compiled to a story file beside the program, as <c>inform6</c>
/// writes it, and played in the Story tab. The pages and panels only an Inform project
/// has (the Index, the Skein, the Transcript, the Tests and the Extensions) are put away
/// while a program is open.
/// </summary>
public sealed partial class MainWindow
{
    private Inform6Program? program;
    private Inform6Definitions? inform6Definitions;
    private IReadOnlyList<Problem> inform6Problems = [];
    private IReadOnlyList<string>? inform6Files;
    private readonly DispatcherTimer checkSoon = new() { Interval = TimeSpan.FromMilliseconds(600) };
    private CancellationTokenSource? checking;
    private CompletionWindow? completingInform6;

    /// <summary>Opens an Inform 6 program the author chooses.</summary>
    private async Task ChooseProgramAsync()
    {
        var chosen = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open an Inform 6 program (its main .inf file)",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Inform 6 program") { Patterns = ["*.inf", "*.i6"] },
                new FilePickerFileType("All files") { Patterns = ["*"] },
            ],
        });
        if (chosen is [var file] && file.TryGetLocalPath() is { } path) LoadProgram(path);
    }

    /// <summary>Opens an Inform 6 program in place of whatever was open, and checks it.</summary>
    private void LoadProgram(string path)
    {
        if (!File.Exists(path))
        {
            stage.Text = $"No Inform 6 program at {path}";
            return;
        }
        Remember(path);
        SaveAll();
        checkSoon.Stop();
        checking?.Cancel();
        program = new Inform6Program(path);
        project = null;
        definitions = null;
        inform6Definitions = null;
        inform6Problems = [];
        inform6Files = null;
        Title = $"{program.Name} - Cosm";
        open.Clear();
        editors.Items.Clear();
        ShowMode();
        RefreshFiles();
        FocusSoon(Open(program.FileFor(program.Path)));
        _ = CheckProgramAsync();
    }

    /// <summary>
    /// Shows what the kind of thing open has: an Inform project all the pages and panels, an
    /// Inform 6 program those it can use.
    /// </summary>
    private void ShowMode()
    {
        var inform7 = program is null;
        foreach (var tab in new[] { (TabStripItem)pages.Items[1]!, skeinTab, transcriptTab, testsTab, extensionsTab })
            tab.IsVisible = inform7;
        if (pages.SelectedItem is TabStripItem { IsVisible: false }) pages.SelectedIndex = 0;
        release.IsVisible = inform7;
        allDocumentation.IsVisible = !inform7 && pages.SelectedIndex == 2;
        projectSettings.IsVisible = inform7;
        extensionsHeading.IsVisible = inform7;
        extensionTree.IsVisible = inform7;
    }

    /// <summary>The program's files in the list: its main file, and those it included when last checked.</summary>
    private void RefreshProgramFiles()
    {
        if (program is null) return;
        files.Items.Clear();
        foreach (var file in program.Files(inform6Files))
        {
            var item = new ListBoxItem { Content = new TextBlock { Text = file.Name }, Tag = file };
            ToolTip.SetTip(item, file.Path);
            files.Items.Add(item);
        }
    }

    /// <summary>Checks the program again once typing pauses.</summary>
    private void CheckSoon()
    {
        if (program is null) return;
        checkSoon.Stop();
        checkSoon.Start();
    }

    /// <summary>The switches and paths <c>inform6</c> is given, from the IDE's settings.</summary>
    /// <summary>For an Inform 6 program: the libraries Quiddity includes, installed with Cosm.</summary>
    private static CompilationOptions Inform6Options() => new() { Inform6LibrariesDirectory = Installed.PathOf("Inform6Libraries") };

    private IReadOnlyList<string> Inform6Arguments() => Inform6Program.Arguments(settings.Inform6Arguments);

    /// <summary>
    /// Checks the program as the editors have it, saved or not, for its errors and warnings
    /// and the names it defines, writing nothing; a check begun before is abandoned.
    /// </summary>
    private async Task CheckProgramAsync()
    {
        if (program is null || building is not null) return;
        checking?.Cancel();
        var mine = checking = new CancellationTokenSource();
        var texts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var o in open) texts[Path.GetFullPath(o.File.Path)] = o.Editor.Text;
        var (main, arguments, token) = (program.Path, Inform6Arguments(), mine.Token);
        try
        {
            var result = await Task.Run(() => new CompilationContext(Inform6Options()).CheckInform6(main, arguments,
                file => texts.GetValueOrDefault(Path.GetFullPath(file)), token), token);
            if (checking == mine && program?.Path == main) Learn(result, quietly: true);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            if (checking == mine) stage.Text = "The program could not be checked: " + e.Message;
        }
        finally
        {
            if (checking == mine) checking = null;
            mine.Dispose();
        }
    }

    /// <summary>Takes in what a run of Inform 6 found: its errors and warnings, to mark, and the names defined and files read.</summary>
    private void Learn(CompilationResult result, bool quietly)
    {
        inform6Problems = result.Problems;
#pragma warning disable QUIDDITY001 // The library's experimental records
        if (result.Inform6Definitions is { } known)
        {
            inform6Definitions = known;
            if (!(inform6Files ?? []).SequenceEqual(known.Files, StringComparer.OrdinalIgnoreCase))
            {
                inform6Files = known.Files;
                RefreshProgramFiles();
            }
        }
#pragma warning restore QUIDDITY001
        foreach (var o in open) o.Editor.TextArea.TextView.InvalidateLayer(KnownLayer.Selection);
        if (quietly) stage.Text = Counted(result.Problems);
    }

    /// <summary>How many errors and warnings there are, in words.</summary>
    private static string Counted(IReadOnlyList<Problem> problems)
    {
        var errors = problems.Count(p => p.Severity == ProblemSeverity.Problem);
        var warnings = problems.Count - errors;
        if (errors == 0 && warnings == 0) return "No errors";
        var said = new List<string>();
        if (errors > 0) said.Add(errors == 1 ? "1 error" : $"{errors} errors");
        if (warnings > 0) said.Add(warnings == 1 ? "1 warning" : $"{warnings} warnings");
        return string.Join(", ", said);
    }

    /// <summary>The lines of a file which have errors or warnings, to mark: true for an error.</summary>
    private IEnumerable<(int Line, bool Error)> MarksIn(string file) =>
        program is null ? [] : inform6Problems
            .Where(p => p.Location is { } at && string.Equals(Path.GetFullPath(at.File), file, StringComparison.OrdinalIgnoreCase))
            .Select(p => (p.Location!.Line, p.Severity == ProblemSeverity.Problem));

    /// <summary>
    /// Compiles the program to a story file, written beside it as <c>inform6</c> writes it,
    /// and shows in the Results what Inform 6 said, its errors and warnings linked to their
    /// lines; the story file's path, or null if it did not compile.
    /// </summary>
    private async Task<string?> BuildProgramAsync()
    {
        if (program is null || building is not null) return null;
        SaveAll();
        checkSoon.Stop();
        checking?.Cancel();
        var token = StartBuilding();
        stage.Text = "Compiling " + program.Name;
        var (main, arguments) = (program.Path, Inform6Arguments());
        var clock = Stopwatch.StartNew();
        try
        {
            var result = await Task.Run(() => new CompilationContext(Inform6Options()).BuildInform6(main, arguments, cancellationToken: token), token);
            if (program?.Path != main) return null;
            Learn(result, quietly: false);
            stage.Text = result.Succeeded
                ? $"Compiled {Path.GetFileName(result.StoryFilePath)} in {clock.Elapsed.TotalSeconds:0.0} s" + (result.Problems.Count > 0 ? $" ({Counted(result.Problems)})" : "")
                : result.Problems.Count > 0 ? Counted(result.Problems) : "The program did not compile";
            ShowProgramResults(result);
            return result.StoryFilePath;
        }
        catch (OperationCanceledException)
        {
            stage.Text = "Compiling cancelled";
        }
        catch (Exception e) when (e is IOException or InvalidOperationException or UnauthorizedAccessException)
        {
            stage.Text = "The program could not be compiled: " + e.Message;
        }
        finally
        {
            StopBuilding();
        }
        return null;
    }

    /// <summary>Compiles the program and, if it compiles, plays the story from its start in the Story tab.</summary>
    private async Task PlayProgramAsync()
    {
        if (await BuildProgramAsync() is not { } storyFile) return;
        if (showPages.IsChecked != true) showPages.IsChecked = true;
        pages.SelectedItem = storyTab;
        var starting = player.StartAsync(storyFile, IdeSettings.DefaultFontSize * settings.PagesZoom / 100.0, IsDark);
        storyView.Focus();
        await starting;
    }

    /// <summary>
    /// Shows a page in the Results of what compiling the program made: the story file, or
    /// not; its errors and warnings, each linked to its line; and all that Inform 6 printed.
    /// </summary>
    private void ShowProgramResults(BuildResult result)
    {
        var html = new StringBuilder();
        html.Append("<!DOCTYPE html>\n<html><head><meta charset=\"utf-8\"><meta name=\"color-scheme\" content=\"light dark\">\n")
            .Append("<title>Inform 6</title>\n<style>\n")
            .Append("body { font-family: sans-serif; margin: 1.5em; line-height: 1.4 }\n")
            .Append("li { margin: 0.4em 0 } .error { color: #d13438 } .warning { color: #b8860b }\n")
            .Append("pre { white-space: pre-wrap; font-size: 0.9em }\n</style></head>\n<body>\n");
        var name = WebUtility.HtmlEncode(program?.Name ?? "");
        if (result.Succeeded)
            html.Append("<h2>").Append(name).Append(" compiled</h2>\n<p>The story file is ")
                .Append(WebUtility.HtmlEncode(Path.GetFileName(result.StoryFilePath ?? ""))).Append(", ")
                .Append(result.StoryFile!.Length.ToString("N0", System.Globalization.CultureInfo.InvariantCulture))
                .Append(" bytes, beside the program.</p>\n");
        else html.Append("<h2>").Append(name).Append(" did not compile</h2>\n");
        if (result.Problems.Count > 0)
        {
            html.Append("<ul>\n");
            foreach (var p in result.Problems)
            {
                var error = p.Severity == ProblemSeverity.Problem;
                html.Append("<li><span class=\"").Append(error ? "error\">Error" : "warning\">Warning").Append("</span>");
                if (p.Location is { } at)
                    html.Append(" in <a href=\"source:").Append(Uri.EscapeDataString(at.File)).Append("#line").Append(at.Line).Append("\">")
                        .Append(WebUtility.HtmlEncode(Path.GetFileName(at.File))).Append(", line ").Append(at.Line).Append("</a>");
                html.Append(": ").Append(WebUtility.HtmlEncode(p.Message)).Append("</li>\n");
            }
            html.Append("</ul>\n");
        }
        html.Append("<details><summary>What Inform 6 said</summary>\n<pre>").Append(WebUtility.HtmlEncode(result.Output.Trim()))
            .Append("</pre></details>\n</body></html>\n");
        try
        {
            Directory.CreateDirectory(notes);
            File.WriteAllText(Path.Combine(notes, "Inform6.html"), html.ToString());
            server.Mount("notes", notes);
            results.Navigate(server.Address("notes", "Inform6.html"));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return;
        }
        if (!result.Succeeded || result.Problems.Count > 0)
        {
            if (showPages.IsChecked != true) showPages.IsChecked = true;
            pages.SelectedIndex = 0;
        }
    }

    // Hover, go to definition and completion

    /// <summary>The errors and warnings on a line of a file, if the pointer is on the text marked.</summary>
    private IReadOnlyList<Problem> ProblemsAt(TextEditor editor, string file, int line, int character)
    {
        if (line < 1 || line > editor.Document.LineCount) return [];
        var text = editor.Document.GetText(editor.Document.GetLineByNumber(line));
        if (character < text.Length - text.TrimStart().Length) return [];
        return [.. inform6Problems.Where(p => p.Location is { } at && at.Line == line &&
            string.Equals(Path.GetFullPath(at.File), file, StringComparison.OrdinalIgnoreCase))];
    }

    /// <summary>Shows the errors and warnings marked under the pointer, and what is named there, as the language server's hover does.</summary>
    private bool ShowInform6Hover(TextEditor editor, int line, int character)
    {
        var file = open.Find(o => o.Editor == editor)?.File.Path;
        if (file is null) return false;
        var problems = ProblemsAt(editor, file, line, character);
        var named = inform6Definitions is { } known && line >= 1 && line <= editor.Document.LineCount
            ? known.At(editor.Document.GetText(editor.Document.GetLineByNumber(line)), character)
            : [];
        if (problems.Count == 0 && named.Count == 0) return false;
        var tip = new StackPanel { Spacing = 10, MaxWidth = 520 };
        foreach (var p in problems)
        {
            var said = new TextBlock { TextWrapping = TextWrapping.Wrap };
            var error = p.Severity == ProblemSeverity.Problem;
            said.Inlines!.Add(new Avalonia.Controls.Documents.Run(error ? "Error: " : "Warning: ")
            {
                FontWeight = FontWeight.Bold,
                Foreground = error ? ErrorBrush : WarningBrush,
            });
            said.Inlines.Add(new Avalonia.Controls.Documents.Run(p.Message));
            tip.Children.Add(said);
        }
        foreach (var n in named.Take(4))
        {
            var said = new TextBlock { TextWrapping = TextWrapping.Wrap };
            said.Inlines!.Add(new Avalonia.Controls.Documents.Run(n.Definition.Name) { FontWeight = FontWeight.Bold });
            said.Inlines.Add(new Avalonia.Controls.Documents.Run(": " + Inform6Definitions.Describe(n.Definition)));
            said.Inlines.Add(new Avalonia.Controls.Documents.LineBreak());
            said.Inlines.Add(new Avalonia.Controls.Documents.Run($"Defined in {Path.GetFileName(n.Definition.Place.File)}, line {n.Definition.Place.Line}.")
            {
                FontStyle = FontStyle.Italic,
            });
            tip.Children.Add(said);
            if (DefiningLine(n.Definition) is { Length: > 0 } defining)
                tip.Children.Add(new TextBlock { Text = defining, FontFamily = new FontFamily(IdeSettings.MonospacedFonts), TextWrapping = TextWrapping.Wrap });
        }
        ToolTip.SetTip(editor, tip);
        ToolTip.SetIsOpen(editor, true);
        return true;
    }

    /// <summary>The line a name was defined on, trimmed, as an editor has its file or else from the disk.</summary>
    private string? DefiningLine(Inform6Definition symbol)
    {
        var editing = open.Find(o => string.Equals(Path.GetFullPath(o.File.Path), symbol.Place.File, StringComparison.OrdinalIgnoreCase));
        try
        {
            var text = editing?.Editor.Text ?? (File.Exists(symbol.Place.File) ? File.ReadAllText(symbol.Place.File) : null);
            if (text is null) return null;
            var lines = text.Split('\n');
            return symbol.Place.Line >= 1 && symbol.Place.Line <= lines.Length ? lines[symbol.Place.Line - 1].Trim() : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Goes to where the name at a character of a line was defined, offering a choice if several are named there.</summary>
    private bool GoToInform6Definition(TextEditor editor, int line, int character)
    {
        if (inform6Definitions is not { } known)
        {
            stage.Text = "The program hasn't been checked yet, so its names aren't known.";
            return false;
        }
        if (line < 1 || line > editor.Document.LineCount) return false;
        var found = known.At(editor.Document.GetText(editor.Document.GetLineByNumber(line)), character);
        if (found.Count == 0) return false;
        ToolTip.SetIsOpen(editor, false);
        var places = found.DistinctBy(n => (n.Definition.Place.File, n.Definition.Place.Line)).ToList();
        if (places.Count == 1)
        {
            GoTo(places[0].Definition.Place.File, places[0].Definition.Place.Line);
            return true;
        }
        var menu = new ContextMenu();
        foreach (var n in places)
        {
            var place = n.Definition.Place;
            var item = new MenuItem { Header = $"{n.Definition.Name}: {Inform6Definitions.Describe(n.Definition)} ({Path.GetFileName(place.File)}, line {place.Line})" };
            item.Click += (_, _) => GoTo(place.File, place.Line);
            menu.Items.Add(item);
        }
        menu.Open(editor);
        return true;
    }

    /// <summary>Offers the names the program defines which begin with what is typed before the caret.</summary>
    private void CompleteInform6(TextEditor editor)
    {
        if (inform6Definitions is not { } known)
        {
            stage.Text = "The program hasn't been checked yet, so its names aren't known.";
            return;
        }
        var caret = editor.TextArea.Caret;
        var line = editor.Document.GetLineByNumber(caret.Line);
        var offered = known.Complete(editor.Document.GetText(line), caret.Column - 1);
        if (offered.Count == 0)
        {
            stage.Text = "Nothing to complete here.";
            return;
        }
        completingInform6?.Close();
        completingInform6 = new CompletionWindow(editor.TextArea)
        {
            StartOffset = line.Offset + offered[0].Start,
            EndOffset = caret.Offset,
            CloseWhenCaretAtBeginning = true,
        };
        foreach (var c in offered) completingInform6.CompletionList.CompletionData.Add(new OfferedName(c.Definition));
        completingInform6.CompletionList.SelectedItem = completingInform6.CompletionList.CompletionData[0];
        completingInform6.Closed += (_, _) => completingInform6 = null;
        completingInform6.Show();
    }

    /// <summary>A name offered for completion.</summary>
    private sealed class OfferedName(Inform6Definition definition) : ICompletionData
    {
        public IImage? Image => null;
        public string Text => definition.Name;
        public object Content => definition.Name;
        public object Description => Inform6Definitions.Describe(definition);
        public double Priority => 0;

        public void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs) =>
            textArea.Document.Replace(completionSegment, definition.Name);
    }

    private static readonly IBrush ErrorBrush = new SolidColorBrush(Color.FromRgb(0xE5, 0x14, 0x00));
    private static readonly IBrush WarningBrush = new SolidColorBrush(Color.FromRgb(0xD8, 0x9B, 0x00));

    /// <summary>Wavy lines under the text of each line with an error (red) or a warning (amber).</summary>
    private sealed class ProblemMarkers(Func<IEnumerable<(int Line, bool Error)>> marks) : IBackgroundRenderer
    {
        private static readonly IPen ErrorPen = new Pen(ErrorBrush, 1);
        private static readonly IPen WarningPen = new Pen(WarningBrush, 1);

        public KnownLayer Layer => KnownLayer.Selection;

        public void Draw(TextView textView, DrawingContext drawingContext)
        {
            if (!textView.VisualLinesValid || textView.Document is not { } document) return;
            // An error drawn over a warning on the same line
            foreach (var (number, error) in marks().Distinct().OrderBy(m => m.Error))
            {
                if (number < 1 || number > document.LineCount) continue;
                var line = document.GetLineByNumber(number);
                var text = document.GetText(line);
                var start = text.Length - text.TrimStart().Length;
                var end = text.TrimEnd().Length;
                var segment = end > start
                    ? new TextSegment { StartOffset = line.Offset + start, EndOffset = line.Offset + end }
                    : null;
                var rects = segment is null ? [] : BackgroundGeometryBuilder.GetRectsForSegment(textView, segment).ToList();
                // A blank line has nothing to underline: a short mark where it begins
                if (rects.Count == 0 && textView.GetVisualLine(number) is { } visual)
                {
                    var top = visual.VisualTop - textView.ScrollOffset.Y;
                    rects.Add(new Rect(0, top, 12, visual.Height));
                }
                foreach (var rect in rects) drawingContext.DrawGeometry(null, error ? ErrorPen : WarningPen, Wave(rect.BottomLeft, rect.Right));
            }
        }

        private static StreamGeometry Wave(Point from, double right)
        {
            var geometry = new StreamGeometry();
            using var context = geometry.Open();
            var y = from.Y - 1;
            context.BeginFigure(new Point(from.X, y), false);
            var up = true;
            for (var x = from.X + 2; x <= right + 1; x += 2)
            {
                context.LineTo(new Point(x, up ? y - 2 : y));
                up = !up;
            }
            context.EndFigure(false);
            return geometry;
        }
    }
}
