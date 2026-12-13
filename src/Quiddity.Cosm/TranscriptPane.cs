// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;

namespace Quiddity.Cosm;

/// <summary>
/// Shows one thread of a project's Skein as the Inform apps' Transcript does: each turn from
/// the story's opening to the end of the thread, its command, what it said when last played,
/// and what it is expected to say, side by side. A turn which says something else is marked,
/// with what changed marked a word at a time as intest marks it, and can be blessed, making
/// what it said what is expected of it; so can every turn at once. The thread shown is the one
/// being played, unless another is chosen from the Skein (Show in Transcript); it follows play
/// as play goes on past its end.
/// </summary>
public sealed class TranscriptPane : DockPanel
{
    private static readonly IBrush AddedBrush = new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Color.FromArgb(0x66, 0x9C, 0xCC, 0x2C));
    private static readonly IBrush RemovedBrush = new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Color.FromArgb(0x55, 0xFF, 0x00, 0x00));
    private static readonly FontFamily Monospaced = new(IdeSettings.MonospacedFonts);
    private readonly SkeinPane skein;
    private readonly StackPanel rows = new() { Spacing = 10, Margin = new Thickness(8) };
    private readonly ScrollViewer scroller;
    private readonly TextBlock summary = new() { VerticalAlignment = VerticalAlignment.Center, Opacity = 0.75 };
    private readonly Button previous = new() { Content = "Previous Difference" };
    private readonly Button next = new() { Content = "Next Difference" };
    private readonly Button blessAll = new() { Content = "Bless All" };
    private readonly List<Control> differing = [];
    private SkeinNode? end;
    private int at = -1;

    /// <param name="skein">The Skein pane, whose Skein is shown.</param>
    public TranscriptPane(SkeinPane skein)
    {
        this.skein = skein;
        previous.Click += (_, _) => Step(-1);
        next.Click += (_, _) => Step(1);
        blessAll.Click += (_, _) => BlessAll();
        ToolTip.SetTip(blessAll, "Expect what every turn of this thread said last");
        var bar = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Margin = new Thickness(8, 6),
            Children = { previous, next, blessAll, summary },
        };
        SetDock(bar, Dock.Top);
        Children.Add(bar);
        scroller = new ScrollViewer { Content = rows };
        Children.Add(scroller);
        skein.SkeinChanged += () =>
        {
            if (IsVisible) Refresh();
        };
        PropertyChanged += (_, e) =>
        {
            if (e.Property == IsVisibleProperty && IsVisible) Refresh();
        };
    }

    /// <summary>Shows the thread to a node, as Show in Transcript asks.</summary>
    public void Show(SkeinNode node)
    {
        end = node;
        Refresh();
    }

    /// <summary>The nodes of the thread shown, from the root: to the node chosen, or to the node being played.</summary>
    private List<SkeinNode> Thread()
    {
        var shown = skein.Skein;
        // A node gone from the Skein, or one play has gone on past, gives way to the node being played
        if (end is not null && (shown.Find(end.Id) != end || Follows(skein.Current, end))) end = null;
        var nodes = new List<SkeinNode>();
        for (var n = end ?? skein.Current; n is not null; n = n.Parent) nodes.Insert(0, n);
        return nodes;
    }

    /// <summary>Whether a node comes after another in its thread.</summary>
    private static bool Follows(SkeinNode node, SkeinNode before)
    {
        for (var n = node.Parent; n is not null; n = n.Parent)
            if (n == before) return true;
        return false;
    }

    /// <summary>Shows the thread again, as the Skein now stands.</summary>
    public void Refresh()
    {
        rows.Children.Clear();
        differing.Clear();
        at = -1;
        var thread = Thread();
        foreach (var node in thread)
        {
            var row = Row(node);
            rows.Children.Add(row);
            if (node.Status == SkeinNodeStatus.Differs) differing.Add(row);
        }
        var played = thread.Count(n => n.Status != SkeinNodeStatus.Unplayed);
        summary.Text = thread.Count <= 1 && played == 0
            ? "Nothing has been played yet: play the story, and its turns are shown here."
            : differing.Count == 0
                ? $"{thread.Count} turns"
                : $"{thread.Count} turns, {differing.Count} saying something else";
        previous.IsEnabled = next.IsEnabled = differing.Count > 0;
        blessAll.IsEnabled = thread.Any(n => n.Result.Length > 0 && n.Expected != n.Result);
    }

    private Control Row(SkeinNode node)
    {
        var status = node.Status;
        var head = new DockPanel { LastChildFill = true };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
        var bless = new Button { Content = "Bless", Padding = new Thickness(8, 2), IsEnabled = node.Result.Length > 0 && node.Expected != node.Result };
        ToolTip.SetTip(bless, "Expect what this turn said last");
        bless.Click += (_, _) =>
        {
            node.Expected = node.Result;
            skein.Save();
        };
        var play = new Button { Content = "Play to Here", Padding = new Thickness(8, 2) };
        ToolTip.SetTip(play, "Play this thread from the start, then play on");
        play.Click += async (_, _) => await skein.PlayToAsync(node);
        buttons.Children.AddRange([bless, play]);
        SetDock(buttons, Dock.Right);
        head.Children.Add(buttons);
        var title = new TextBlock { VerticalAlignment = VerticalAlignment.Center, FontWeight = FontWeight.SemiBold };
        title.Inlines!.Add(new Run(node.Parent is null ? "The opening" : node.Command));
        if (node.IsStep) title.Inlines.Add(new Run("  a step of “" + node.CommandNode.Command + "”") { FontWeight = FontWeight.Normal, FontStyle = FontStyle.Italic });
        if (node == skein.Current) title.Inlines.Add(new Run("  (being played)") { FontWeight = FontWeight.Normal });
        title.Inlines.Add(new Run("  " + Describe(status)) { FontWeight = FontWeight.Normal, Foreground = StatusBrush(status) });
        head.Children.Add(title);

        var latest = Text(node.Result.Length > 0 ? null : "(not played)");
        if (status == SkeinNodeStatus.Differs) Mark(latest, node);
        else if (node.Result.Length > 0) latest.Inlines!.Add(new Run(node.Result));
        var expected = Text(node.Expected.Length > 0 ? node.Expected : "(not blessed)");
        var columns = new Grid { ColumnDefinitions = new ColumnDefinitions("*,12,*") };
        var left = Column("Latest", latest);
        var right = Column("Expected", expected);
        Grid.SetColumn(right, 2);
        columns.Children.AddRange([left, right]);

        var body = new StackPanel { Spacing = 4, Children = { head, columns } };
        return new Border
        {
            Child = body,
            Padding = new Thickness(8, 6),
            BorderThickness = new Thickness(4, 0, 0, 0),
            BorderBrush = StatusBrush(status) ?? Brushes.Gray,
            Background = new SolidColorBrush(Color.FromArgb(0x10, 0x80, 0x80, 0x80)),
        };
    }

    private static SelectableTextBlock Text(string? text)
    {
        var block = new SelectableTextBlock { FontFamily = Monospaced, TextWrapping = TextWrapping.Wrap };
        if (text is not null) block.Inlines!.Add(new Run(text) { FontStyle = text.StartsWith('(') ? FontStyle.Italic : FontStyle.Normal });
        return block;
    }

    private static Control Column(string heading, Control text) => new StackPanel
    {
        Spacing = 2,
        Children = { new TextBlock { Text = heading, Opacity = 0.7, FontSize = 12 }, text },
    };

    /// <summary>
    /// A turn's latest reply, marked with what was added to and removed from what was expected,
    /// as intest marks it; unmarked if intest sees no difference where the Skein does (as in a
    /// story's serial number, which intest passes over), as the Skein pane shows it.
    /// </summary>
    private static void Mark(SelectableTextBlock block, SkeinNode node)
    {
        var (expected, actual) = SkeinText.Comparable(node.Expected, node.Result);
        var pieces = TranscriptMatcher.Differences(expected, actual);
        if (pieces.Count == 0)
        {
            block.Inlines!.Add(new Run(node.Result));
            return;
        }
        foreach (var piece in pieces)
        {
            var run = new Run(piece.Text);
            if (piece.Kind == DifferenceKind.Added) run.Background = AddedBrush;
            else if (piece.Kind == DifferenceKind.Removed)
            {
                run.Background = RemovedBrush;
                run.TextDecorations = [new TextDecoration { Location = TextDecorationLocation.Strikethrough }];
            }
            block.Inlines!.Add(run);
        }
    }

    private static string Describe(SkeinNodeStatus status) => status switch
    {
        SkeinNodeStatus.Unplayed => "not played",
        SkeinNodeStatus.Unblessed => "not blessed",
        SkeinNodeStatus.Matches => "as expected",
        _ => "says something else",
    };

    private static IBrush? StatusBrush(SkeinNodeStatus status) => status switch
    {
        SkeinNodeStatus.Matches => Brushes.MediumSeaGreen,
        SkeinNodeStatus.Differs => Brushes.IndianRed,
        SkeinNodeStatus.Unblessed => Brushes.Goldenrod,
        _ => null,
    };

    /// <summary>Brings the next or previous turn which says something else into view.</summary>
    private void Step(int by)
    {
        if (differing.Count == 0) return;
        at = at < 0 ? (by > 0 ? 0 : differing.Count - 1) : (at + by + differing.Count) % differing.Count;
        differing[at].BringIntoView();
        summary.Text = $"Difference {at + 1} of {differing.Count}";
    }

    /// <summary>Blesses every turn of the thread that has been played.</summary>
    private void BlessAll()
    {
        foreach (var node in Thread())
            if (node.Result.Length > 0) node.Expected = node.Result;
        skein.Save();
    }
}
