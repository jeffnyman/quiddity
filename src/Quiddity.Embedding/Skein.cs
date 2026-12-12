// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Quiddity;

/// <summary>
/// A node of a <see cref="Skein"/>: a command, and what the story said in reply.
/// </summary>
public sealed class SkeinNode
{
    internal SkeinNode(string id, string command)
    {
        Id = id;
        Command = command;
    }

    /// <summary>The node's ID in the file, <c>node-N</c> for nodes made here.</summary>
    public string Id { get; internal set; }

    /// <summary>The command; for the root, <see cref="Skein.RootCommand"/>.</summary>
    public string Command { get; internal set; }

    /// <summary>What the story said in reply when this node was last played; empty if it has not been.</summary>
    public string Result { get; set; } = "";

    /// <summary>What it is expected to say: what was blessed; empty if nothing is expected.</summary>
    public string Expected { get; set; } = "";

    /// <summary>The node's label, if it has one; <see cref="Skein.WinningLabel"/> marks the winning node.</summary>
    public string Label { get; set; } = "";

    /// <summary>Whether the apps marked its reply as changed since it was last looked at.</summary>
    public bool Changed { get; set; }

    /// <summary>Whether this is a step of the test command above it, not a command played.</summary>
    public bool IsStep { get; internal set; }

    /// <summary>Whether it is kept when the Skein is trimmed (see <see cref="Skein.Lock"/>).</summary>
    public bool Locked { get; internal set; }

    /// <summary>The node it follows; null for the root, and for a node taken out of its Skein.</summary>
    public SkeinNode? Parent { get; internal set; }

    internal List<SkeinNode> ChildList { get; set; } = [];

    /// <summary>The nodes that follow it, in order.</summary>
    public IReadOnlyList<SkeinNode> Children => ChildList;

    /// <summary>Whether it is marked as the winning node: its label begins <see cref="Skein.WinningLabel"/>.</summary>
    public bool IsWinning => Label.StartsWith(Skein.WinningLabel, StringComparison.Ordinal);

    /// <summary>The last step of a test, following its steps down; the node itself if it has none.</summary>
    public SkeinNode LastStep
    {
        get
        {
            var at = this;
            for (; ; )
            {
                SkeinNode? only = null;
                var count = 0;
                foreach (var c in at.ChildList)
                {
                    if (!c.IsStep) continue;
                    only = c;
                    count++;
                }
                if (count != 1) return at;
                at = only!;
            }
        }
    }

    /// <summary>The command a node belongs to: itself, or for a step, the test above it.</summary>
    public SkeinNode CommandNode
    {
        get
        {
            var at = this;
            while (at.IsStep && at.Parent is not null) at = at.Parent;
            return at;
        }
    }

    /// <summary>
    /// The commands from the root to this node, not counting the root's own; a test's
    /// steps are not commands, as the test plays them.
    /// </summary>
    public IReadOnlyList<string> Thread
    {
        get
        {
            var commands = new List<string>();
            for (var n = this; n.Parent is not null; n = n.Parent)
                if (!n.IsStep) commands.Insert(0, n.Command);
            return commands;
        }
    }

    /// <summary>How the node stands: never played, played with nothing expected, as expected, or not.</summary>
    public SkeinNodeStatus Status
    {
        get
        {
            if (Result.Length == 0) return SkeinNodeStatus.Unplayed;
            if (Expected.Length == 0) return SkeinNodeStatus.Unblessed;
            var (ideal, real) = SkeinText.Comparable(Expected, Result);
            return ideal == real ? SkeinNodeStatus.Matches : SkeinNodeStatus.Differs;
        }
    }

    /// <inheritdoc/>
    public override string ToString() => $"{Id}: {Command}";
}

/// <summary>How a node of a Skein stands, against what is expected of it.</summary>
public enum SkeinNodeStatus
{
    /// <summary>It has not been played.</summary>
    Unplayed,

    /// <summary>It has been played, and nothing is expected of it.</summary>
    Unblessed,

    /// <summary>It said what it is expected to.</summary>
    Matches,

    /// <summary>It said something else.</summary>
    Differs,
}

/// <summary>
/// A project's Skein, as the Inform apps keep it in the project's <c>Skein.skein</c>: the
/// tree of everything played, each node a command and what the story said in reply, under
/// a root for the story's opening. Each node also keeps the reply it is expected to give,
/// which the apps call blessing it, and an optional label.
/// <para>
/// The file is XML: a Skein element naming its root node, holding an item for each node,
/// in any order, each with its command, its result (the latest reply), its commentary (the
/// expected reply), whether it has changed, its annotation (the label), and its children,
/// by their node IDs. The apps write a few more elements, which are not needed and are
/// ignored here, and this writes the elements the Windows app writes. The Mac app reads
/// and writes the same file (without "changed", and keeping only the label "***", which
/// marks the winning node), as Zoom did before it.
/// </para>
/// <para>
/// A test command ("test me") plays several commands in one turn, numbering each as it
/// goes: "[1] north". As the Windows app does, its reply is split there into steps, each a
/// node of its own under the one before, with what was played after the test under the
/// last step. The file keeps a test as one node, its reply and expected reply whole, its
/// children those of the last step; steps are never played as commands, but by playing
/// the test.
/// </para>
/// <para>
/// The VS Code extension's Skein (<c>editors/vscode/src/skein/skein.ts</c>) is the same
/// model, and the two read and write the same files the same way.
/// </para>
/// </summary>
public sealed partial class Skein
{
    /// <summary>The label which marks the winning node.</summary>
    public const string WinningLabel = "***";

    /// <summary>The root's command, as the apps write it.</summary>
    public const string RootCommand = "- start -";

    /// <summary>The name of a project's Skein file, in the project's folder.</summary>
    public const string FileName = "Skein.skein";

    private long next;

    private Skein(SkeinNode root)
    {
        Root = root;
        foreach (var node in Nodes())
        {
            var n = NodeNumber().Match(node.Id);
            if (n.Success && long.TryParse(n.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var number))
                next = Math.Max(next, number + 1);
        }
    }

    /// <summary>The root, for the story's opening, before any command.</summary>
    public SkeinNode Root { get; }

    /// <summary>A Skein with nothing played: only its root.</summary>
    public static Skein Empty() => new(new SkeinNode("node-0", RootCommand));

    /// <summary>Every node from a node down (the root, unless another is given), each before its children.</summary>
    public IEnumerable<SkeinNode> Nodes(SkeinNode? from = null)
    {
        var stack = new Stack<SkeinNode>();
        stack.Push(from ?? Root);
        while (stack.Count > 0)
        {
            var node = stack.Pop();
            yield return node;
            for (var i = node.ChildList.Count - 1; i >= 0; i--) stack.Push(node.ChildList[i]);
        }
    }

    /// <summary>The nodes with no children: the ends of the threads.</summary>
    public IReadOnlyList<SkeinNode> Leaves => [.. Nodes().Where(n => n.ChildList.Count == 0)];

    /// <summary>The node with an ID, if there is one.</summary>
    public SkeinNode? Find(string id) => Nodes().FirstOrDefault(n => n.Id == id);

    /// <summary>The child of a node with a command, made if it has none.</summary>
    /// <param name="parent">The node.</param>
    /// <param name="command">The command.</param>
    /// <param name="step">Whether the child is a step of a test, rather than a command played.</param>
    public SkeinNode Child(SkeinNode parent, string command, bool step = false)
    {
        var found = parent.ChildList.Find(c => c.Command == command && c.IsStep == step);
        if (found is not null) return found;
        var node = new SkeinNode(NewId(), command) { IsStep = step, Parent = parent };
        parent.ChildList.Add(node);
        return node;
    }

    /// <summary>
    /// Records what a node said when played, splitting a test's reply into its steps; with
    /// the node that play goes on from: the node, or the last step. Steps the test no longer
    /// plays go, and what was played after the test moves to its new last step.
    /// </summary>
    public SkeinNode Played(SkeinNode node, string reply)
    {
        if (!SkeinText.IsTestCommand(node.Command))
        {
            node.Result = reply;
            return node;
        }
        var before = node.LastStep;
        var parts = SkeinText.SplitSteps(reply);
        node.Result = parts.Count > 0 ? parts[0] : reply;
        var at = node;
        foreach (var part in parts.Skip(1))
        {
            var step = Child(at, StepCommand(part), true);
            at.ChildList = [.. at.ChildList.Where(c => !c.IsStep || c == step)];
            step.Result = StepReply(part);
            at = step;
        }
        at.ChildList = [.. at.ChildList.Where(c => !c.IsStep)];
        if (before != at)
        {
            foreach (var child in before.ChildList.Where(c => !c.IsStep).ToList())
            {
                child.Parent = at;
                at.ChildList.Add(child);
            }
            before.ChildList = [.. before.ChildList.Where(c => c.IsStep)];
        }
        return at;
    }

    /// <summary>Takes a node, with what follows it, out of the Skein.</summary>
    public void Remove(SkeinNode node)
    {
        if (node.Parent is null) return;
        node.Parent.ChildList = [.. node.Parent.ChildList.Where(c => c != node)];
        node.Parent = null;
    }

    // Editing
    //
    // As the Windows app edits a Skein: a command can be changed, a command put before or
    // after another, a new thread begun from a node, and a node deleted alone, what followed
    // it taking its place. The root and a test's steps are not edited, but a test's command
    // is, as one node with its steps. What a thread said no longer stands once a command in
    // it changes, so the latest replies below an edit are forgotten, as if never played,
    // until the thread is played again; what is expected of each node is kept.

    /// <summary>Changes a node's command; a test's steps go with its old command.</summary>
    public void Edit(SkeinNode node, string command)
    {
        if (node.Parent is null || node.IsStep) return;
        var followers = Followers(node);
        node.ChildList = followers;
        foreach (var child in followers) child.Parent = node;
        node.Command = command;
        Forget(node);
    }

    /// <summary>Puts a new command before a node, between it and its parent; null if it cannot go there.</summary>
    public SkeinNode? InsertBefore(SkeinNode node, string command)
    {
        var parent = node.Parent;
        if (parent is null || node.IsStep) return null;
        var inserted = new SkeinNode(NewId(), command) { Parent = parent };
        parent.ChildList[parent.ChildList.IndexOf(node)] = inserted;
        node.Parent = inserted;
        inserted.ChildList.Add(node);
        Forget(inserted);
        return inserted;
    }

    /// <summary>
    /// Puts a new command after a node, before what follows it, if one command does; after
    /// a test, after its last step. Null if it cannot go there.
    /// </summary>
    public SkeinNode? InsertAfter(SkeinNode node, string command)
    {
        if (node.IsStep) return null;
        var followers = Followers(node);
        if (followers.Count > 1) return null;
        return followers.Count == 1 ? InsertBefore(followers[0], command) : Branch(node, command);
    }

    /// <summary>Begins a new thread after a node, with a command; after a test, after its last step.</summary>
    public SkeinNode? Branch(SkeinNode node, string command)
    {
        if (node.IsStep) return null;
        var at = node.LastStep;
        var added = new SkeinNode(NewId(), command) { Parent = at };
        at.ChildList.Add(added);
        return added;
    }

    /// <summary>Deletes a node alone, or a test with its steps, what followed it taking its place.</summary>
    public void RemoveSingle(SkeinNode node)
    {
        var parent = node.Parent;
        if (parent is null || node.IsStep) return;
        var followers = Followers(node);
        foreach (var child in followers) child.Parent = parent;
        var at = parent.ChildList.IndexOf(node);
        parent.ChildList.RemoveAt(at);
        parent.ChildList.InsertRange(at, followers);
        node.ChildList = [];
        node.Parent = null;
    }

    // Moving, copying, locking and trimming
    //
    // As in the Windows app: a node can be moved, or copied, with what follows it, to follow
    // another node (not one after it), and a thread can be locked, so that trimming the
    // Skein, which deletes every node not locked, keeps it. Moved or copied nodes are in a
    // new thread, so their latest replies are forgotten, as after an edit. A step goes with
    // its test, and what is put after a test goes after its last step. Locks are kept in the
    // file as Zoom kept them, as nodes not temporary, which the Inform apps read past.

    /// <summary>Whether a node can be moved or copied to follow another.</summary>
    public bool CanMove(SkeinNode node, SkeinNode to)
    {
        var moving = node.CommandNode;
        if (moving.Parent is null || to.IsStep) return false;
        for (var at = to; at is not null; at = at.Parent)
            if (at == moving) return false;
        return to.LastStep != moving.Parent;
    }

    /// <summary>Moves a node, with what follows it, to follow another; null if it cannot.</summary>
    public SkeinNode? Move(SkeinNode node, SkeinNode to)
    {
        if (!CanMove(node, to)) return null;
        var moving = node.CommandNode;
        Remove(moving);
        return Attach(moving, to);
    }

    /// <summary>Copies a node, with what follows it, to follow another; null if it cannot.</summary>
    public SkeinNode? Copy(SkeinNode node, SkeinNode to) =>
        CanMove(node, to) ? Attach(Clone(node.CommandNode), to) : null;

    private static SkeinNode Attach(SkeinNode node, SkeinNode to)
    {
        var at = to.LastStep;
        node.Parent = at;
        at.ChildList.Add(node);
        Forget(node);
        return node;
    }

    private SkeinNode Clone(SkeinNode node)
    {
        var copy = new SkeinNode(NewId(), node.Command)
        {
            Result = node.Result,
            Expected = node.Expected,
            // One node wins: the one copied, not its copy
            Label = node.IsWinning ? "" : node.Label,
            Changed = node.Changed,
            IsStep = node.IsStep,
            Locked = node.Locked,
        };
        foreach (var child in node.ChildList)
        {
            var c = Clone(child);
            c.Parent = copy;
            copy.ChildList.Add(c);
        }
        return copy;
    }

    /// <summary>
    /// The winning node, if one is marked: the end of the thread that wins the story, from
    /// which a release's walkthrough (a solution file) is made. The apps mark it with the
    /// label <see cref="WinningLabel"/>; inblorb, like the Mac app, takes any label
    /// beginning so as marking one.
    /// </summary>
    public SkeinNode? Winning => Nodes().FirstOrDefault(n => n.IsWinning);

    /// <summary>Makes a node the winning one, as the only one; or, if it is, no longer.</summary>
    public void ToggleWinning(SkeinNode node)
    {
        var command = node.CommandNode;
        if (command.IsWinning)
        {
            command.Label = "";
            return;
        }
        foreach (var n in Nodes())
            if (n.IsWinning) n.Label = "";
        command.Label = WinningLabel;
    }

    /// <summary>Locks a node's thread, from the root to it, so that trimming keeps it.</summary>
    public static void Lock(SkeinNode node)
    {
        for (var at = node.CommandNode; at is not null; at = at.Parent) at.Locked = true;
    }

    /// <summary>Unlocks a node and every node after it.</summary>
    public void Unlock(SkeinNode node)
    {
        foreach (var at in Nodes(node.CommandNode)) at.Locked = false;
    }

    /// <summary>Whether a node is locked: a step, as its test is.</summary>
    public static bool IsLocked(SkeinNode node) => node.CommandNode.Locked;

    /// <summary>
    /// Deletes every node that is not locked, with what follows it, except those of the
    /// thread to a node to be kept; with how many commands were deleted.
    /// </summary>
    public int Trim(SkeinNode? keep = null)
    {
        var kept = new HashSet<SkeinNode>();
        for (var at = keep; at is not null; at = at.Parent) kept.Add(at.CommandNode);
        var deleted = 0;
        void Visit(SkeinNode node)
        {
            foreach (var child in node.ChildList.ToList())
            {
                if (child.IsStep || child.Locked || kept.Contains(child))
                {
                    Visit(child);
                }
                else
                {
                    deleted += Nodes(child).Count(n => !n.IsStep);
                    Remove(child);
                }
            }
        }
        Visit(Root);
        return deleted;
    }

    /// <summary>What was played after a node: its children, or a test's, under its last step.</summary>
    private static List<SkeinNode> Followers(SkeinNode node) => [.. node.LastStep.ChildList.Where(c => !c.IsStep)];

    private string NewId()
    {
        string id;
        do
        {
            id = "node-" + (next++).ToString(CultureInfo.InvariantCulture);
        }
        while (Find(id) is not null);
        return id;
    }

    /// <summary>Forgets the latest replies of a node and every node after it.</summary>
    private static void Forget(SkeinNode node)
    {
        node.Result = "";
        foreach (var child in node.ChildList) Forget(child);
    }

    /// <summary>A step's command: its first line, trimmed.</summary>
    private static string StepCommand(string part)
    {
        var trimmed = SkeinText.TrimSpace(part);
        var end = trimmed.IndexOf('\n', StringComparison.Ordinal);
        return end < 0 ? trimmed : trimmed[..end];
    }

    /// <summary>A step's reply: what follows its first line.</summary>
    private static string StepReply(string part)
    {
        var end = part.IndexOf('\n', StringComparison.Ordinal);
        return end < 0 ? part : part[(end + 1)..];
    }

    // Reading and writing

    /// <summary>Reads a Skein from the text of a <c>Skein.skein</c> file; an empty Skein if it holds none.</summary>
    public static Skein Parse(string xml)
    {
        var rootMatch = RootNode().Match(xml);
        var items = new Dictionary<string, (SkeinNode Node, List<string> Children)>(StringComparer.Ordinal);
        foreach (Match m in Item().Matches(xml))
        {
            var body = m.Groups[2].Value;
            var node = new SkeinNode(Unescape(m.Groups[1].Value), Element(body, "command"))
            {
                Result = SkeinText.Normalize(Element(body, "result")),
                Expected = SkeinText.Normalize(Element(body, "commentary")),
                Label = Element(body, "annotation"),
                Changed = YesValue().IsMatch(Element(body, "changed")),
                // Locked, as Zoom marked a node to be kept: not temporary
                Locked = NoValue().IsMatch(Element(body, "temporary")),
            };
            if (SkeinText.IsTestCommand(node.Command)) SplitTest(node);
            var children = ChildId().Matches(body).Select(c => Unescape(c.Groups[1].Value)).ToList();
            items[node.Id] = (node, children);
        }
        if (!rootMatch.Success || !items.TryGetValue(Unescape(rootMatch.Groups[1].Value), out var root)) return Empty();
        // Link each node to its children, once, so that a malformed file cannot loop
        var placed = new HashSet<string>(StringComparer.Ordinal) { root.Node.Id };
        void Link((SkeinNode Node, List<string> Children) entry)
        {
            var parent = entry.Node.LastStep;
            foreach (var id in entry.Children)
            {
                if (items.TryGetValue(id, out var child) && placed.Add(id))
                {
                    child.Node.Parent = parent;
                    parent.ChildList.Add(child.Node);
                    Link(child);
                }
            }
        }
        Link(root);
        return new Skein(root.Node);
    }

    /// <summary>
    /// Splits a test read from a file into its steps, by its reply, each step expected to
    /// say what the same step of its expected reply says, as the Windows app reads it.
    /// </summary>
    private static void SplitTest(SkeinNode node)
    {
        var results = SkeinText.SplitSteps(node.Result);
        var expecteds = SkeinText.SplitSteps(node.Expected);
        node.Result = results.Count > 0 ? results[0] : "";
        node.Expected = results.Count > 0 && expecteds.Count > 0 ? expecteds[0] : "";
        var at = node;
        for (var i = 0; i + 1 < results.Count; i++)
        {
            var part = results[i + 1];
            var step = new SkeinNode($"{node.Id}-step-{(i + 1).ToString(CultureInfo.InvariantCulture)}", StepCommand(part))
            {
                IsStep = true,
                Result = StepReply(part),
                Expected = i + 1 < expecteds.Count ? StepReply(expecteds[i + 1]) : "",
                Parent = at,
            };
            at.ChildList.Add(step);
            at = step;
        }
    }

    /// <summary>A test's reply, or expected reply, whole again, with its steps.</summary>
    private static string JoinSteps(SkeinNode node, Func<SkeinNode, string> text)
    {
        var joined = new StringBuilder(text(node));
        var n = 1;
        for (var at = node; ; n++)
        {
            var steps = at.ChildList.Where(c => c.IsStep).ToList();
            if (steps.Count != 1) break;
            at = steps[0];
            joined.Append('[').Append(n.ToString(CultureInfo.InvariantCulture)).Append("] ").Append(at.Command).Append('\n').Append(text(at));
        }
        return joined.ToString();
    }

    /// <summary>The text of a <c>Skein.skein</c> file for this Skein, as the Windows app writes it, with lines ending in <c>\n</c>.</summary>
    public string Serialize()
    {
        var lines = new List<string>
        {
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?>",
            $"<Skein rootNode=\"{Escape(Root.Id)}\">",
            "  <generator>Quiddity</generator>",
        };
        foreach (var node in Nodes())
        {
            if (node.IsStep) continue;
            var children = node.LastStep.ChildList.Where(c => !c.IsStep).ToList();
            lines.Add($"  <item nodeId=\"{Escape(node.Id)}\">");
            lines.Add($"    <command xml:space=\"preserve\">{Escape(node.Command)}</command>");
            lines.Add($"    <result xml:space=\"preserve\">{Escape(JoinSteps(node, n => n.Result))}</result>");
            lines.Add($"    <commentary xml:space=\"preserve\">{Escape(JoinSteps(node, n => n.Expected))}</commentary>");
            lines.Add($"    <changed>{(node.Changed ? "YES" : "NO")}</changed>");
            if (node.Locked) lines.Add("    <temporary>NO</temporary>");
            if (node.Label.Length > 0) lines.Add($"    <annotation xml:space=\"preserve\">{Escape(node.Label)}</annotation>");
            if (children.Count > 0)
            {
                lines.Add("    <children>");
                foreach (var child in children) lines.Add($"      <child nodeId=\"{Escape(child.Id)}\"/>");
                lines.Add("    </children>");
            }
            lines.Add("  </item>");
        }
        lines.Add("</Skein>");
        lines.Add("");
        return string.Join('\n', lines);
    }

    /// <summary>A project's Skein file.</summary>
    /// <param name="projectFolder">The project's <c>.inform</c> folder.</param>
    public static string FileOf(string projectFolder) => Path.Combine(projectFolder, FileName);

    /// <summary>Reads a project's Skein; an empty one if it has none, or it cannot be read.</summary>
    /// <param name="projectFolder">The project's <c>.inform</c> folder.</param>
    public static Skein Load(string projectFolder)
    {
        try
        {
            return Parse(File.ReadAllText(FileOf(projectFolder), Encoding.UTF8));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or FormatException)
        {
            return Empty();
        }
    }

    /// <summary>Writes a project's Skein, replacing the file whole, so that it is never left half written.</summary>
    /// <param name="projectFolder">The project's <c>.inform</c> folder.</param>
    public void Save(string projectFolder)
    {
        var file = FileOf(projectFolder);
        var fresh = file + ".new";
        File.WriteAllText(fresh, Serialize(), new UTF8Encoding(false));
        File.Move(fresh, file, overwrite: true);
    }

    private static string Unescape(string text) => Entity().Replace(text, m =>
    {
        var e = m.Groups[1].Value;
        switch (e.ToLowerInvariant())
        {
            case "lt": return "<";
            case "gt": return ">";
            case "amp": return "&";
            case "quot": return "\"";
            case "apos": return "'";
        }
        var hex = e[1] is 'x' or 'X';
        if (!int.TryParse(hex ? e[2..] : e[1..], hex ? NumberStyles.AllowHexSpecifier : NumberStyles.None,
                CultureInfo.InvariantCulture, out var code) || code > 0x10FFFF)
            throw new FormatException($"No such character: &{e};");
        // A lone surrogate, as JavaScript's String.fromCodePoint gives one
        return code is >= 0xD800 and <= 0xDFFF ? ((char)code).ToString() : char.ConvertFromUtf32(code);
    });

    /// <summary>
    /// Text as XML holds it: without the characters XML 1.0 cannot hold at all, such as the
    /// control characters a story may print, which would stop the file being read, and which
    /// the Mac app leaves out as it writes too.
    /// </summary>
    private static string Escape(string text)
    {
        var kept = new StringBuilder(text.Length);
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                kept.Append(c).Append(text[++i]);
                continue;
            }
            if (c is '\t' or '\n' or '\r' || (c >= '\u0020' && c <= '\uD7FF') || (c >= '\uE000' && c <= '\uFFFD'))
            {
                switch (c)
                {
                    case '&': kept.Append("&amp;"); break;
                    case '<': kept.Append("&lt;"); break;
                    case '>': kept.Append("&gt;"); break;
                    default: kept.Append(c); break;
                }
            }
        }
        return kept.ToString();
    }

    /// <summary>The text of an element in an item, without the element: empty if it has none.</summary>
    private static string Element(string item, string name)
    {
        var m = Regex.Match(item, $"<{name}(?:\\s[^>]*)?(?:/>|>([\\s\\S]*?)</{name}>)", RegexOptions.ECMAScript);
        return m.Success && m.Groups[1].Success ? Unescape(m.Groups[1].Value) : "";
    }

    [GeneratedRegex(@"^node-(\d+)$", RegexOptions.ECMAScript)]
    private static partial Regex NodeNumber();

    [GeneratedRegex("<Skein\\b[^>]*\\brootNode\\s*=\\s*\"([^\"]*)\"", RegexOptions.ECMAScript)]
    private static partial Regex RootNode();

    [GeneratedRegex("<item\\b[^>]*\\bnodeId\\s*=\\s*\"([^\"]*)\"[^>]*>([\\s\\S]*?)</item>", RegexOptions.ECMAScript)]
    private static partial Regex Item();

    [GeneratedRegex("<child\\b[^>]*\\bnodeId\\s*=\\s*\"([^\"]*)\"", RegexOptions.ECMAScript)]
    private static partial Regex ChildId();

    [GeneratedRegex("&(#x[0-9a-f]+|#\\d+|lt|gt|amp|quot|apos);", RegexOptions.ECMAScript | RegexOptions.IgnoreCase)]
    private static partial Regex Entity();

    [GeneratedRegex(@"^\s*YES\s*$", RegexOptions.ECMAScript | RegexOptions.IgnoreCase)]
    private static partial Regex YesValue();

    [GeneratedRegex(@"^\s*NO\s*$", RegexOptions.ECMAScript | RegexOptions.IgnoreCase)]
    private static partial Regex NoValue();
}

/// <summary>The text of a Skein's replies: tests split into steps, echoes taken off, and replies compared.</summary>
public static class SkeinText
{
    /// <summary>Whether a command runs a test, as the Windows app tells: it begins <c>test </c>, in any case.</summary>
    public static bool IsTestCommand(string command) =>
        command.Length >= 5 && command[..5].Equals("test ", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// A test's reply, split where each step begins, at "[1]", "[2]" and so on in turn:
    /// first what came before the first step, then each step, its command on its first
    /// line. Empty for an empty reply.
    /// </summary>
    public static IReadOnlyList<string> SplitSteps(string reply)
    {
        var parts = new List<string>();
        if (reply.Length == 0) return parts;
        var from = 0;
        for (var n = 1; from < reply.Length; n++)
        {
            var marker = "[" + n.ToString(CultureInfo.InvariantCulture) + "]";
            var found = reply.IndexOf(marker, from, StringComparison.Ordinal);
            if (found < 0) break;
            parts.Add(reply[from..found]);
            from = found + marker.Length;
        }
        if (from < reply.Length) parts.Add(reply[from..]);
        return parts;
    }

    /// <summary>Line endings as <c>\n</c>, as the Windows app keeps them.</summary>
    public static string Normalize(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');

    /// <summary>
    /// The reply to a command, from what the story printed in its main window during the
    /// turn, which starts with the command, echoed as it was typed.
    /// </summary>
    /// <param name="command">The command, or null for the story's opening.</param>
    /// <param name="printed">What it printed.</param>
    public static string ReplyTo(string? command, string printed)
    {
        var text = Normalize(printed);
        return command is not null && text.StartsWith(command + "\n", StringComparison.Ordinal)
            ? text[(command.Length + 1)..]
            : text;
    }

    /// <summary>
    /// The two texts to compare, a node's expected reply and its latest one, as the Windows
    /// app compares them: without a final prompt line which both have (or one has, the other
    /// being empty), and without leading and trailing white space which both have (or which
    /// one has, the other being empty).
    /// </summary>
    public static (string Expected, string Actual) Comparable(string expected, string actual)
    {
        var ideal = Normalize(expected);
        var real = Normalize(actual);
        static string? Prompt(string s)
        {
            var i = s.LastIndexOf('\n');
            return i < 0 ? null : s[(i + 1)..];
        }
        var pi = Prompt(ideal);
        var pr = Prompt(real);
        if ((pi is not null && pi == pr) || (ideal.Length == 0 && pr == ">") || (real.Length == 0 && pi == ">"))
        {
            if (pi is not null) ideal = ideal[..(ideal.LastIndexOf('\n') + 1)];
            if (pr is not null) real = real[..(real.LastIndexOf('\n') + 1)];
        }
        var ti = Trailing(ideal);
        var tr = Trailing(real);
        if (ideal[(ideal.Length - ti)..] == real[(real.Length - tr)..] || ideal.Length == 0 || real.Length == 0)
        {
            ideal = ideal[..(ideal.Length - ti)];
            real = real[..(real.Length - tr)];
        }
        var li = Leading(ideal);
        var lr = Leading(real);
        if (ideal[..li] == real[..lr] || ideal.Length == 0 || real.Length == 0)
        {
            ideal = ideal[li..];
            real = real[lr..];
        }
        return (ideal, real);
    }

    /// <summary>Text without white space at either end, as JavaScript's <c>trim</c> counts it.</summary>
    internal static string TrimSpace(string text)
    {
        var start = Leading(text);
        return start == text.Length ? "" : text[start..(text.Length - Trailing(text))];
    }

    /// <summary>How many characters of white space a text begins with.</summary>
    private static int Leading(string s)
    {
        var n = 0;
        while (n < s.Length && IsSpace(s[n])) n++;
        return n;
    }

    /// <summary>How many characters of white space a text ends with.</summary>
    private static int Trailing(string s)
    {
        var n = 0;
        while (n < s.Length && IsSpace(s[s.Length - 1 - n])) n++;
        return n;
    }

    /// <summary>White space as JavaScript's <c>\s</c> and <c>trim</c> count it.</summary>
    private static bool IsSpace(char c) => c switch
    {
        '\t' or '\n' or '\v' or '\f' or '\r' or ' ' or '\u00A0' or '\u1680' or '\u2028' or '\u2029' or '\u202F' or '\u205F'
            or '\u3000' or '\uFEFF' => true,
        >= '\u2000' and <= '\u200A' => true,
        _ => false,
    };
}
