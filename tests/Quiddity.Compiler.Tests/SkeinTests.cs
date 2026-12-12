using Quiddity;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// <see cref="Skein"/>, in Quiddity's public API: the same tests as the VS Code extension's
/// own Skein (editors/vscode/src/test/skein.test.ts), with the same Skein files, so that
/// the two read and write them alike.
/// </summary>
public sealed class SkeinTests
{
    private static readonly string Skeins =
        Path.Combine(Staging.RepositoryRoot, "editors", "vscode", "src", "test", "data", "skeins");

    private static string Fixture(string name) => File.ReadAllText(Path.Combine(Skeins, name + ".skein"));

    // As the Inform apps write it: items in any order, elements the Windows app does not
    // write (played, temporary), a namespace, and escaped text
    private static readonly string AppsSkein = Fixture("apps");

    // A test played, its expected reply for fewer steps than were played
    private static readonly string TestSkein = Fixture("test");

    // As the Mac app writes a Skein (its own tests' example), and Zoom before it
    private static readonly string MacSkein = Fixture("mac");
    private static readonly string ZoomSkein = Fixture("zoom");

    // A test's reply, as Inform prints it: each step numbered
    private const string TestReply = "(Testing.)\n\n>[1] north\nCave\nDark here.\n\n>[2] take ball\nTaken.\n\n>";

    /// <summary>The commands of a Skein, as an outline, each child in brackets.</summary>
    private static string Outline(SkeinNode node) =>
        node.Command + (node.Children.Count > 0 ? "(" + string.Join(", ", node.Children.Select(Outline)) + ")" : "");

    private static string[] Commands(IEnumerable<SkeinNode> nodes) => [.. nodes.Select(n => n.Command)];

    [Theory]
    [InlineData("apps")]
    [InlineData("test")]
    [InlineData("mac")]
    [InlineData("zoom")]
    public void WritesEachSkeinAsRecorded(string name) =>
        Assert.Equal(Fixture(name + ".written"), Skein.Parse(Fixture(name)).Serialize());

    [Fact]
    public void ReadsASkeinAsTheInformAppsWriteIt()
    {
        var skein = Skein.Parse(AppsSkein);
        Assert.Equal(Skein.RootCommand, skein.Root.Command);
        Assert.Equal("Lab\nA room.", skein.Root.Result);
        var take = skein.Root.Children[0];
        Assert.Equal("take ball", take.Command);
        Assert.Equal("Got it", take.Label);
        Assert.True(take.Changed);
        Assert.Equal("Taken.\n\n>", take.Expected);
        // The root again, and a node not there, are not children
        Assert.Equal(["i"], Commands(take.Children));
        var inventory = take.Children[0];
        Assert.Equal("You are carrying:\n  a ball & a <key>\n\n>", inventory.Result);
        Assert.Equal(["take ball", "i"], inventory.Thread);
        Assert.Equal([inventory], skein.Leaves);
    }

    [Fact]
    public void WritesWhatItReads()
    {
        var skein = Skein.Parse(AppsSkein);
        var again = Skein.Parse(skein.Serialize());
        static object Fields(SkeinNode n) => (n.Id, n.Command, n.Result, n.Expected, n.Label, n.Changed);
        Assert.Equal(skein.Nodes().Select(Fields), again.Nodes().Select(Fields));
        Assert.StartsWith("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<Skein rootNode=\"node-0\">", skein.Serialize(),
            StringComparison.Ordinal);
    }

    [Fact]
    public void IsEmptyWhenItCannotBeRead()
    {
        var skein = Skein.Parse("not a skein");
        Assert.Equal(Skein.RootCommand, skein.Root.Command);
        Assert.Empty(skein.Root.Children);
        var folder = Directory.CreateTempSubdirectory("quiddity-skein-").FullName;
        try
        {
            Assert.Empty(Skein.Load(folder).Root.Children);
            var saved = Skein.Parse(AppsSkein);
            saved.Save(folder);
            Assert.Equal(saved.Serialize(), File.ReadAllText(Skein.FileOf(folder)));
            Assert.Equal(Outline(saved.Root), Outline(Skein.Load(folder).Root));
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [Fact]
    public void GrowsByTheCommandsPlayedWithNewNodeIds()
    {
        var skein = Skein.Parse(AppsSkein);
        var take = skein.Root.Children[0];
        var look = skein.Child(take, "look");
        Assert.Equal("node-3", look.Id);
        Assert.Same(look, skein.Child(take, "look"));
        Assert.Same(take.Children[0], skein.Child(take, "i"));
        skein.Remove(look);
        Assert.Null(skein.Find("node-3"));
        Assert.Equal("node-0", Skein.Empty().Root.Id);
    }

    [Fact]
    public void TakesTheEchoedCommandOffAReply()
    {
        Assert.Equal("Taken.\n\n>", SkeinText.ReplyTo("take ball", "take ball\r\nTaken.\r\n\r\n>"));
        Assert.Equal("Lab\n", SkeinText.ReplyTo(null, "Lab\n"));
        Assert.Equal("Something else\n", SkeinText.ReplyTo("i", "Something else\n"));
    }

    [Fact]
    public void ComparesRepliesAsTheWindowsAppDoes()
    {
        Assert.Equal(("Taken.", "Taken."), SkeinText.Comparable("Taken.\n\n>", "Taken.\n\n>"));
        // White space which differs at either end is kept, and so compared
        Assert.Equal(("Taken.\n\n", "  Taken.\n"), SkeinText.Comparable("Taken.\n\n>", "  Taken.\n>"));
        Assert.Equal(("", "Taken."), SkeinText.Comparable("", "Taken.\n>"));
        var skein = Skein.Parse(AppsSkein);
        var take = skein.Root.Children[0];
        Assert.Equal(SkeinNodeStatus.Matches, take.Status);
        take.Result = "You can't.\n\n>";
        Assert.Equal(SkeinNodeStatus.Differs, take.Status);
        Assert.Equal(SkeinNodeStatus.Unblessed, take.Children[0].Status);
        Assert.Equal(SkeinNodeStatus.Unplayed, skein.Child(take, "look").Status);
    }

    [Fact]
    public void TellsATestCommand()
    {
        Assert.True(SkeinText.IsTestCommand("test me"));
        Assert.True(SkeinText.IsTestCommand("TEST ball"));
        Assert.False(SkeinText.IsTestCommand("test"));
        Assert.False(SkeinText.IsTestCommand("testing"));
    }

    [Fact]
    public void SplitsATestsReplyAtEachNumberedStep()
    {
        Assert.Equal(["(Testing.)\n\n>", " north\nCave\nDark here.\n\n>", " take ball\nTaken.\n\n>"],
            SkeinText.SplitSteps(TestReply));
        Assert.Empty(SkeinText.SplitSteps(""));
        Assert.Equal(["No such test."], SkeinText.SplitSteps("No such test."));
    }

    [Fact]
    public void ReadsATestAsAChainOfStepsWithWhatFollowsUnderTheLast()
    {
        var skein = Skein.Parse(TestSkein);
        var test = skein.Root.Children[0];
        Assert.Equal("(Testing.)\n\n>", test.Result);
        var north = test.Children[0];
        Assert.Equal(("north", true), (north.Command, north.IsStep));
        Assert.Equal("Cave\nDark here.\n\n>", north.Result);
        Assert.Equal("Cave\nDark.\n\n>", north.Expected);
        Assert.Equal(SkeinNodeStatus.Differs, north.Status);
        var take = north.Children[0];
        Assert.Equal(("take ball", true), (take.Command, take.IsStep));
        // Expected for fewer steps than were played: the rest are not blessed
        Assert.Equal(SkeinNodeStatus.Unblessed, take.Status);
        Assert.Same(take, test.LastStep);
        var inventory = take.Children[0];
        Assert.Equal(("i", false), (inventory.Command, inventory.IsStep));
        Assert.Equal(["test me", "i"], inventory.Thread);
        Assert.Equal(["test me"], take.Thread);
        Assert.Equal([inventory], skein.Leaves);
    }

    [Fact]
    public void WritesATestAsOneNodeAsItWasRead()
    {
        // As the Windows app writes it, with a step's command even where nothing is
        // expected of it; so a file written with each step blessed comes back as it was
        var blessed = TestSkein.Replace("Dark.\n\n&gt;</commentary>", "Dark.\n\n&gt;[2] take ball\nTaken.\n\n&gt;</commentary>",
            StringComparison.Ordinal);
        Assert.Equal(blessed, Skein.Parse(blessed).Serialize());
        static object Fields(SkeinNode n) => (n.Command, n.IsStep, n.Result, n.Expected);
        Assert.Equal(Skein.Parse(TestSkein).Nodes().Select(Fields),
            Skein.Parse(Skein.Parse(TestSkein).Serialize()).Nodes().Select(Fields));
    }

    [Fact]
    public void RecordsATestsStepsAsItIsPlayed()
    {
        var skein = Skein.Empty();
        var test = skein.Child(skein.Root, "test me");
        var last = skein.Played(test, TestReply);
        Assert.Equal(["test me", "north", "take ball"], Commands(skein.Nodes(test)));
        Assert.Equal("take ball", last.Command);
        var inventory = skein.Child(last, "i");
        skein.Played(inventory, "You are carrying a ball.\n\n>");

        // Played again the same, the steps are the same nodes
        Assert.Same(last, skein.Played(test, TestReply));

        // With a step more, what followed the test follows the new last step
        var wave = skein.Played(test, TestReply + "[3] wave\nYou wave.\n\n>");
        Assert.Equal("wave", wave.Command);
        Assert.Same(last, wave.Parent);
        Assert.Equal(["wave"], Commands(last.Children));
        Assert.Equal([inventory], wave.Children);
        Assert.Same(wave, inventory.Parent);

        // A test that plays nothing has no steps, and what followed follows it
        Assert.Same(test, skein.Played(test, "No such test.\n\n>"));
        Assert.Equal([inventory], test.Children);
        Assert.Equal(["test me", "i"], inventory.Thread);
        Assert.Equal(["- start -", "test me", "i"], Commands(Skein.Parse(skein.Serialize()).Nodes()));
    }

    [Fact]
    public void ChangesACommandForgettingWhatItsThreadSaidSince()
    {
        var skein = Skein.Parse(AppsSkein);
        var take = skein.Root.Children[0];
        var inventory = take.Children[0];
        skein.Edit(take, "get ball");
        Assert.Equal(["get ball", "i"], inventory.Thread);
        Assert.Equal(("", ""), (take.Result, inventory.Result));
        Assert.Equal(SkeinNodeStatus.Unplayed, take.Status);
        Assert.Equal("Taken.\n\n>", take.Expected);
        // The root is not a command to change
        skein.Edit(skein.Root, "look");
        Assert.Equal(Skein.RootCommand, skein.Root.Command);
    }

    [Fact]
    public void PutsCommandsBeforeAndAfterOthersAndBeginsThreads()
    {
        var skein = Skein.Parse(AppsSkein);
        var take = skein.Root.Children[0];
        var inventory = take.Children[0];
        var look = skein.InsertBefore(take, "look")!;
        Assert.Same(skein.Root, look.Parent);
        Assert.Equal(["look", "take ball", "i"], inventory.Thread);
        Assert.Equal("", inventory.Result);
        skein.InsertAfter(take, "wait");
        Assert.Equal(["look", "take ball", "wait", "i"], inventory.Thread);
        var jump = skein.InsertAfter(inventory, "jump")!;
        Assert.Equal(["look", "take ball", "wait", "i", "jump"], jump.Thread);
        var drop = skein.Branch(take, "drop ball")!;
        Assert.Equal("- start -(look(take ball(wait(i(jump)), drop ball)))", Outline(skein.Root));
        // After a node with more than one thread after it, nothing can be inserted
        Assert.Null(skein.InsertAfter(take, "sing"));
        Assert.NotEqual(jump.Id, drop.Id);
        Assert.Null(skein.InsertBefore(skein.Root, "sing"));
        Assert.Equal(Outline(skein.Root), Outline(Skein.Parse(skein.Serialize()).Root));
    }

    [Fact]
    public void DeletesANodeAloneWhatFollowedItTakingItsPlace()
    {
        var skein = Skein.Parse(AppsSkein);
        var take = skein.Root.Children[0];
        var inventory = take.Children[0];
        skein.Branch(take, "drop ball");
        skein.InsertBefore(take, "look");
        var look = skein.Root.Children[0];
        skein.Branch(skein.Root, "wait");
        skein.RemoveSingle(look);
        Assert.Equal("- start -(take ball(i, drop ball), wait)", Outline(skein.Root));
        skein.RemoveSingle(take);
        Assert.Equal("- start -(i, drop ball, wait)", Outline(skein.Root));
        Assert.Same(skein.Root, inventory.Parent);
        skein.RemoveSingle(skein.Root);
        Assert.Equal(3, skein.Root.Children.Count);
    }

    [Fact]
    public void EditsATestAsOneNodeWithItsSteps()
    {
        var skein = Skein.Parse(TestSkein);
        var test = skein.Root.Children[0];
        var inventory = test.LastStep.Children[0];
        // A thread begun after a test begins after its last step
        var wave = skein.Branch(test, "wave")!;
        Assert.Same(test.LastStep, wave.Parent);
        Assert.Equal(["test me", "wave"], wave.Thread);
        // Steps are not edited
        Assert.Null(skein.InsertAfter(test.Children[0], "sing"));
        // A test's command changed, its steps go, until it is played again
        skein.Edit(test, "test ball");
        Assert.Equal([inventory, wave], test.Children);
        Assert.Same(test, inventory.Parent);
        Assert.Equal("- start -(test ball(i, wave))", Outline(skein.Root));
        // A test deleted alone goes with its steps
        var played = Skein.Parse(TestSkein);
        played.RemoveSingle(played.Root.Children[0]);
        Assert.Equal("- start -(i)", Outline(played.Root));
    }

    [Fact]
    public void ReadsASkeinAsTheMacAppWritesIt()
    {
        var skein = Skein.Parse(MacSkein);
        Assert.Equal("Library\n\n>", skein.Root.Result);
        var look = skein.Root.Children[0];
        var test = skein.Root.Children[1];
        Assert.Equal(("look", "A library\n\n>", "***"), (look.Command, look.Expected, look.Label));
        Assert.Equal(SkeinNodeStatus.Differs, look.Status);
        // A test, with nothing blessed, split into its steps
        Assert.Equal("(Testing.)\n\n>", test.Result);
        var jump = test.Children[0];
        Assert.Equal(("jump", true, "You jump.\n\n>", ""), (jump.Command, jump.IsStep, jump.Result, jump.Expected));
        // Written as the Windows app writes it, and read back the same
        static object Fields(SkeinNode n) => (n.Command, n.Result, n.Expected, n.Label);
        Assert.Equal(skein.Nodes().Select(Fields), Skein.Parse(skein.Serialize()).Nodes().Select(Fields));
    }

    [Fact]
    public void ReadsASkeinAsZoomWroteItForOlderProjects()
    {
        var skein = Skein.Parse(ZoomSkein);
        Assert.Equal([("x me", "As handsome as ever.", ""), ("north", "", "*** You have won ***")],
            skein.Root.Children.Select(n => (n.Command, n.Expected, n.Label)));
        Assert.Equal(SkeinNodeStatus.Differs, skein.Root.Children[0].Status);
        Assert.Equal(SkeinNodeStatus.Unplayed, skein.Root.Children[1].Status);
        // New nodes are not given the IDs of nodes read
        var wait = skein.Child(skein.Root, "wait");
        Assert.Single(skein.Nodes(), n => n.Id == wait.Id);
    }

    [Fact]
    public void MakesNoNodeItsOwnDescendantAsADamagedFileMay()
    {
        var skein = Skein.Parse("""
            <?xml version="1.0"?>
            <Skein rootNode="node-1">
              <item nodeId="node-1"><command>- start -</command><children><child nodeId="node-1" /><child nodeId="node-2" /></children></item>
              <item nodeId="node-2"><command>north</command><children><child nodeId="node-2" /><child nodeId="node-3" /></children></item>
              <item nodeId="node-3"><command>south</command><children><child nodeId="node-1" /><child nodeId="node-2" /></children></item>
            </Skein>
            """);
        var north = skein.Root.Children[0];
        Assert.Equal(["north"], Commands(skein.Root.Children));
        Assert.Equal(["south"], Commands(north.Children));
        Assert.Empty(north.Children[0].Children);
    }

    [Fact]
    public void LeavesOutWhatXmlCannotHoldAsTheMacAppDoes()
    {
        var skein = Skein.Empty();
        var look = skein.Child(skein.Root, "look");
        look.Result = "Bold\u001b[1m text\u000c\u0000\tand a tab\n>";
        look.Expected = "Bell\u0007￾￿ \U0001F600\n>";
        skein.Child(look, "north").Result = "Hall\n>";
        var written = skein.Serialize();
        Assert.DoesNotMatch("[\u0000-\u0008\u000b\u000c\u000e-\u001f￾￿]", written);
        var read = Skein.Parse(written).Root.Children[0];
        Assert.Equal("Bold[1m text\tand a tab\n>", read.Result);
        Assert.Equal("Bell \U0001F600\n>", read.Expected);
        Assert.Equal("Hall\n>", read.Children[0].Result);
    }

    [Fact]
    public void KeepsAReplyOfOnlyWhiteSpace()
    {
        var skein = Skein.Empty();
        var look = skein.Child(skein.Root, "look");
        look.Result = "   \n  ";
        look.Expected = "\n";
        var read = Skein.Parse(skein.Serialize()).Root.Children[0];
        Assert.Equal(("   \n  ", "\n"), (read.Result, read.Expected));
    }

    [Fact]
    public void MovesAndCopiesANodeWithWhatFollowsIt()
    {
        var skein = Skein.Parse(AppsSkein);
        var take = skein.Root.Children[0];
        var inventory = take.Children[0];
        var look = skein.Branch(skein.Root, "look")!;
        look.Result = "Lab\n\n>";
        Assert.Same(take, skein.Move(take, look));
        Assert.Equal("- start -(look(take ball(i)))", Outline(skein.Root));
        Assert.Equal(["look", "take ball", "i"], inventory.Thread);
        // In a new thread, what it said is forgotten; what is expected is kept
        Assert.Equal(("", "Taken.\n\n>"), (take.Result, take.Expected));
        Assert.Equal("Lab\n\n>", look.Result);

        var copied = skein.Copy(take, skein.Root)!;
        Assert.Equal("- start -(look(take ball(i)), take ball(i))", Outline(skein.Root));
        Assert.NotEqual(take.Id, copied.Id);
        Assert.NotEqual(inventory.Id, copied.Children[0].Id);
        Assert.Same(copied, copied.Children[0].Parent);

        // Not onto itself, what follows it, or what it already follows
        Assert.Null(skein.Move(take, inventory));
        Assert.Null(skein.Move(take, take));
        Assert.Null(skein.Move(take, look));
        Assert.Null(skein.Move(skein.Root, look));
        Assert.Equal(Outline(skein.Root), Outline(Skein.Parse(skein.Serialize()).Root));
    }

    [Fact]
    public void MovesATestWithItsStepsAndPutsWhatFollowsATestAfterItsLastStep()
    {
        var skein = Skein.Parse(TestSkein);
        var test = skein.Root.Children[0];
        var step = test.Children[0];
        var wave = skein.Branch(skein.Root, "wave")!;
        // A step is moved with its test
        Assert.Same(test, skein.Move(step, wave));
        Assert.Same(wave, test.Parent);
        Assert.Same(step, test.Children[0]);
        // Onto a test, after its last step; never onto a step
        var jump = skein.Branch(skein.Root, "jump")!;
        skein.Move(jump, test);
        Assert.Same(test.LastStep, jump.Parent);
        Assert.False(skein.CanMove(wave, step));
    }

    [Fact]
    public void LocksThreadsAndTrimsEveryNodeNotLocked()
    {
        var skein = Skein.Parse(AppsSkein);
        var take = skein.Root.Children[0];
        var inventory = take.Children[0];
        var look = skein.Branch(skein.Root, "look")!;
        var wait = skein.Branch(look, "wait")!;
        skein.Branch(take, "drop ball");
        Skein.Lock(inventory);
        Assert.True(skein.Root.Locked && take.Locked && inventory.Locked);
        Assert.False(look.Locked);

        // Locks are kept in the file, as Zoom kept them
        var written = skein.Serialize();
        Assert.Contains("<temporary>NO</temporary>", written, StringComparison.Ordinal);
        Assert.Equal(["- start -", "take ball", "i"], Commands(Skein.Parse(written).Nodes().Where(n => n.Locked)));

        // The thread being played is kept too
        Assert.Equal(1, skein.Trim(wait));
        Assert.Equal("- start -(take ball(i), look(wait))", Outline(skein.Root));
        Assert.Equal(2, skein.Trim());
        Assert.Equal("- start -(take ball(i))", Outline(skein.Root));

        skein.Unlock(take);
        Assert.True(skein.Root.Locked && !take.Locked && !inventory.Locked);
        Assert.Equal(2, skein.Trim());
        Assert.Equal("- start -", Outline(skein.Root));
    }

    [Fact]
    public void ReadsANodeZoomKeptAsLocked()
    {
        var skein = Skein.Parse(ZoomSkein);
        Assert.True(skein.Root.Locked);
        Assert.False(skein.Root.Children[0].Locked);
    }

    [Fact]
    public void MarksOneNodeAsWinningWithTheLabelTheAppsGiveIt()
    {
        var skein = Skein.Parse(AppsSkein);
        var take = skein.Root.Children[0];
        var inventory = take.Children[0];
        Assert.Null(skein.Winning);
        skein.ToggleWinning(inventory);
        Assert.Same(inventory, skein.Winning);
        Assert.Contains("<annotation xml:space=\"preserve\">***</annotation>", skein.Serialize(), StringComparison.Ordinal);
        // Only one node wins: marking another unmarks the first, replacing its label
        skein.ToggleWinning(take);
        Assert.Same(take, skein.Winning);
        Assert.Equal("", inventory.Label);
        Assert.Equal("***", take.Label);
        Assert.Equal("take ball", Skein.Parse(skein.Serialize()).Winning?.Command);
        // And marking it again unmarks it
        skein.ToggleWinning(take);
        Assert.Null(skein.Winning);
        Assert.Equal("", take.Label);
    }

    [Fact]
    public void TakesALabelBeginningWithThreeAsterisksAsWinning()
    {
        var skein = Skein.Parse(AppsSkein);
        var take = skein.Root.Children[0];
        take.Label = "*** the end";
        Assert.True(take.IsWinning);
        Assert.Equal("take ball", Skein.Parse(skein.Serialize()).Winning?.Command);
    }

    [Fact]
    public void KeepsTheMarkOnTheNodeCopiedNotOnItsCopy()
    {
        var skein = Skein.Parse(AppsSkein);
        var take = skein.Root.Children[0];
        skein.ToggleWinning(take.Children[0]);
        var look = skein.Branch(skein.Root, "look")!;
        var copied = skein.Copy(take, look)!;
        Assert.False(copied.Children[0].IsWinning);
        Assert.Same(take.Children[0], skein.Winning);
    }

    [Fact]
    public void MarksATestNotOneOfItsSteps()
    {
        var skein = Skein.Parse(TestSkein);
        var test = skein.Root.Children[0];
        skein.ToggleWinning(test.Children[0]);
        Assert.Same(test, skein.Winning);
    }
}
