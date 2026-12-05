// Ported from Inform 7, inblorb: Chapter 3/Solution Deviser.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>
/// Making a solution file, a walkthrough of the commands leading to the knots of the
/// Skein marked <c>***</c> (upstream's <c>Solution::</c>).
/// </summary>
public sealed partial class InblorbTool
{
    private sealed class SkeinNode
    {
        public TextStream Id = null!;
        public TextStream Command = null!;
        public TextStream Annotation = null!;
        public bool Relevant;
        public SkeinNode? BranchParent;
        public int BranchCount;
        public SkeinNode? Parent;
        public SkeinNode? Child;
        public SkeinNode? Sibling;
    }

    private const int NormalCommand = 1;
    private const int BranchToEndCommand = 2;
    private const int BranchToLineCommand = 3;

    private readonly List<SkeinNode> skeinNodes = [];
    private SkeinNode? rootSkn;
    private SkeinNode? currentSkeinNode;

    private void Walkthrough(Filename skeinFilename, Filename walkthroughFilename)
    {
        BuildSkeinTree(skeinFilename);
        if (rootSkn is null)
        {
            BlorbError("there appear to be no threads in the Skein");
            return;
        }
        IdentifyRelevantLines();
        if (!rootSkn.Relevant)
        {
            BlorbError("no threads in the Skein have been marked '***'");
            return;
        }
        PruneIrrelevantLines();
        WriteSolutionFile(walkthroughFilename);
    }

    // Step 1: building the Skein tree

    private void BuildSkeinTree(Filename skeinFilename)
    {
        rootSkn = null;
        currentSkeinNode = null;
        TextFiles.Read(f, skeinFilename, false, "can't open skein file", false,
            (line, tfp, _) => ReadSkeinLine(line, 1), null, 0);
        currentSkeinNode = null;
        TextFiles.Read(f, skeinFilename, false, "can't open skein file", false,
            (line, tfp, _) => ReadSkeinLine(line, 2), null, 0);
    }

    private void ReadSkeinLine(TextStream line, int pass)
    {
        var nodeId = Str.New();
        FindNodeIdInTag(nodeId, line, "item");
        if (pass == 1)
        {
            if (Str.Len(nodeId) > 0)
            {
                // Create a new skein tree node with this node ID
                currentSkeinNode = new SkeinNode();
                skeinNodes.Add(currentSkeinNode);
                rootSkn ??= currentSkeinNode;
                currentSkeinNode.Id = Str.Duplicate(nodeId);
                currentSkeinNode.Command = Str.New();
                currentSkeinNode.Annotation = Str.New();
                currentSkeinNode.BranchCount = -1;
                currentSkeinNode.Relevant = false;
                if (verboseMode) f.Print("Creating knot with ID '%S'\n", nodeId);
            }
            if (currentSkeinNode is not null)
            {
                // Look for a "command" tag and set the command text from it
                var p = currentSkeinNode.Command;
                if (Str.Len(p) == 0 && FindTextOfTag(p, line, "command"))
                {
                    if (verboseMode) f.Print("Raw command '%S'\n", p);
                    UndoXmlEscapesInString(p);
                    for (var i = 0; i < Str.Len(p); i++)
                        Str.PutAt(p, i, Characters.ToUpper(Str.GetAt(p, i)));
                    if (verboseMode) f.Print("Processed command '%S'\n", p);
                }
                // Look for an "annotation" tag and set the annotation text from it
                p = currentSkeinNode.Annotation;
                if (Str.Len(p) == 0 && FindTextOfTag(p, line, "annotation"))
                {
                    if (verboseMode) f.Print("Raw annotation '%S'\n", p);
                    UndoXmlEscapesInString(p);
                    if (verboseMode) f.Print("Processed annotation of %S = '%S'\n",
                        currentSkeinNode.Id, p);
                }
            }
        }
        else
        {
            if (Str.Len(nodeId) > 0)
                currentSkeinNode = FindNodeWithId(nodeId);
            if (currentSkeinNode is not null)
            {
                var childNodeId = Str.New();
                FindNodeIdInTag(childNodeId, line, "child");
                if (Str.Len(childNodeId) > 0)
                {
                    var newChild = FindNodeWithId(childNodeId);
                    if (newChild is null)
                    {
                        BlorbError("the skein file is malformed (B)");
                        return;
                    }
                    // Make new_child the youngest child of the current node
                    newChild.Parent = currentSkeinNode;
                    newChild.Sibling = null;
                    if (currentSkeinNode.Child is null)
                    {
                        currentSkeinNode.Child = newChild;
                    }
                    else
                    {
                        var familial = currentSkeinNode.Child;
                        while (familial.Sibling is not null) familial = familial.Sibling;
                        familial.Sibling = newChild;
                    }
                }
            }
        }
    }

    /// <summary>
    /// A regular expression made at run time is held in a buffer of 128 characters, as
    /// upstream's, and is cut short at 127 if longer.
    /// </summary>
    private static uint[] PrototypeFrom(TextStream prototype)
    {
        var n = Math.Min(Str.Len(prototype), 127);
        var p = new uint[n + 1];
        for (var i = 0; i < n; i++) p[i] = Str.GetAt(prototype, i);
        return p;
    }

    private void FindNodeIdInTag(TextStream OUT, TextStream line, string tag)
    {
        var prototype = Str.New();
        f.WriteTo(prototype, "%%c*?<%s nodeId=\"(%%c*?)\"%%c*", tag);
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, PrototypeFrom(prototype))) Str.Copy(OUT, mr.Exp[0]);
        else Str.Clear(OUT);
    }

    private bool FindTextOfTag(TextStream OUT, TextStream line, string tag)
    {
        var prototype = Str.New();
        f.WriteTo(prototype, "%%c*?>(%%c*?)</%s%%c*", tag);
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, PrototypeFrom(prototype)))
        {
            Str.Copy(OUT, mr.Exp[0]);
            return true;
        }
        Str.Clear(OUT);
        return false;
    }

    private SkeinNode? FindNodeWithId(TextStream id)
    {
        foreach (var skn in skeinNodes)
            if (Str.Eq(id, skn.Id))
                return skn;
        return null;
    }

    /// <summary>Replaces the XML escapes for <c>&lt; &gt; &amp; &apos; &quot;</c>; others are kept.</summary>
    private static void UndoXmlEscapesInString(TextStream p)
    {
        int i = 0, j = 0;
        while (Str.GetAt(p, i) != 0)
        {
            if (Str.GetAt(p, i) == '&')
            {
                var xmlEscape = Str.New();
                var k = 0;
                while (Str.GetAt(p, i + k) != 0 && Str.GetAt(p, i + k) != ';')
                    Streams.PutC(Characters.ToLower(Str.GetAt(p, i + k++)), xmlEscape);
                Streams.PutC(Str.GetAt(p, i + k), xmlEscape);
                uint c = 0;
                if (Str.EqWideString(xmlEscape, "&lt;")) c = '<';
                if (Str.EqWideString(xmlEscape, "&gt;")) c = '>';
                if (Str.EqWideString(xmlEscape, "&amp;")) c = '&';
                if (Str.EqWideString(xmlEscape, "&apos;")) c = '\'';
                if (Str.EqWideString(xmlEscape, "&quot;")) c = '"';
                if (c != 0)
                {
                    Str.PutAt(p, j++, c);
                    i += Str.Len(xmlEscape);
                    continue;
                }
            }
            Str.PutAt(p, j++, Str.GetAt(p, i++));
        }
        Str.PutAt(p, j++, 0);
    }

    // Step 2: identify the relevant lines

    private void IdentifyRelevantLines()
    {
        foreach (var skn in skeinNodes)
        {
            var p = skn.Annotation;
            if (verboseMode && Str.Len(p) > 0)
                f.Print("Knot %S is annotated '%S'\n", skn.Id, p);
            if (Str.GetAt(p, 0) == '*' && Str.GetAt(p, 1) == '*' && Str.GetAt(p, 2) == '*')
            {
                var i = 3;
                while (Str.GetAt(p, i) == ' ') i++;
                var j = 0;
                for (; Str.GetAt(p, i) != 0; i++) Str.PutAt(p, j++, Str.GetAt(p, i));
                Str.PutAt(p, j, 0);
                for (var knot = skn; knot is not null; knot = knot.Parent)
                {
                    knot.Relevant = true;
                    if (verboseMode) f.Print("Knot %S is relevant\n", knot.Id);
                }
            }
        }
    }

    // Step 3: pruning irrelevant lines out of the tree

    private void PruneIrrelevantLines()
    {
        foreach (var skn in skeinNodes)
            if (!skn.Relevant && skn.Parent is not null)
            {
                if (skn.Parent.Child == skn)
                {
                    skn.Parent.Child = skn.Sibling;
                }
                else
                {
                    var skn2 = skn.Parent.Child;
                    while (skn2 is not null && skn2.Sibling != skn) skn2 = skn2.Sibling;
                    if (skn2 is not null && skn2.Sibling == skn) skn2.Sibling = skn.Sibling;
                }
                skn.Parent = null;
                skn.Sibling = null;
            }
    }

    // Step 4: writing the solution file

    private void WriteSolutionFile(Filename walkthroughFilename)
    {
        var SOL = Streams.OpenToFile(f, walkthroughFilename, TextEncoding.Utf8);
        if (SOL is null)
        {
            BlorbFatalFs("can't open solution text file for output", walkthroughFilename);
            return;
        }
        f.WriteTo(SOL, "Solution to \""); PlaceholdersWrite(SOL, Str.Literal("TITLE"));
        f.WriteTo(SOL, "\" by "); PlaceholdersWrite(SOL, Str.Literal("AUTHOR")); f.WriteTo(SOL, "\n\n");
        RecursivelySolve(SOL, rootSkn!, null);
        Streams.Close(SOL);
    }

    /// <summary>
    /// Prints commands from the position after <paramref name="skn"/>'s command, reaching
    /// all the relevant endings from there; it runs down single threads rather than
    /// recursing, as upstream does, to keep the stack shallow.
    /// </summary>
    private void RecursivelySolve(TextStream OUT, SkeinNode skn, SkeinNode? lastBranch)
    {
        if (verboseMode) f.Print("recursively_solve at node %S, last branch %S\n",
            skn.Id, lastBranch is not null ? lastBranch.Id : Str.Literal("NONE"));
        // Follow the skein down until we reach a divergence, if we do
        while (skn.Child is not null && skn.Child.Sibling is null)
        {
            skn = skn.Child;
            WriteCommand(OUT, skn, NormalCommand);
        }
        if (skn.Child is null) return;

        // Print the various alternatives from this knot where the threads diverge
        f.WriteTo(OUT, "Choice:\n");
        var branchCounter = 1;
        for (var option = skn.Child; option is not null; option = option.Sibling)
            if (option.Child is null)
            {
                WriteCommand(OUT, option, BranchToEndCommand);
            }
            else
            {
                option.BranchCount = branchCounter++;
                option.BranchParent = lastBranch;
                WriteCommand(OUT, option, BranchToLineCommand);
            }

        // Show the solutions down each of these alternative lines in turn
        for (var option = skn.Child; option is not null; option = option.Sibling)
            if (option.Child is not null)
            {
                f.WriteTo(OUT, "\nBranch (");
                WriteBranchName(OUT, option);
                f.WriteTo(OUT, ")\n");
                RecursivelySolve(OUT, option, option);
            }
    }

    private void WriteCommand(TextStream OUT, SkeinNode cmdSkn, int form)
    {
        if (verboseMode)
        {
            switch (form)
            {
                case NormalCommand: f.Print("NORMAL_COMMAND: "); break;
                case BranchToEndCommand: f.Print("BRANCH_TO_END_COMMAND: "); break;
                case BranchToLineCommand: f.Print("BRANCH_TO_LINE_COMMAND: "); break;
            }
            f.Print("%S\n", cmdSkn.Command);
        }
        if (form != NormalCommand) f.WriteTo(OUT, "  ");
        f.WriteTo(OUT, "%S", cmdSkn.Command);
        if (form != NormalCommand)
        {
            f.WriteTo(OUT, " -> ");
            if (form == BranchToLineCommand)
            {
                f.WriteTo(OUT, "go to branch (");
                WriteBranchName(OUT, cmdSkn);
                f.WriteTo(OUT, ")");
            }
            else f.WriteTo(OUT, "end");
        }
        if (Str.Len(cmdSkn.Annotation) > 0) f.WriteTo(OUT, " ... %S", cmdSkn.Annotation);
        f.WriteTo(OUT, "\n");
    }

    /// <summary>The name of a branch, such as "7.2.3".</summary>
    private void WriteBranchName(TextStream OUT, SkeinNode skn)
    {
        if (skn.BranchParent is not null)
        {
            WriteBranchName(OUT, skn.BranchParent);
            f.WriteTo(OUT, ".");
        }
        f.WriteTo(OUT, "%d", skn.BranchCount);
    }
}
