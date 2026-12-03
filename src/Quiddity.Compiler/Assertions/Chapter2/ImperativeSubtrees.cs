// Ported from Inform 7, assertions module: Chapter 2/Imperative Subtrees.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int VerifyExpandedTextSubstitutionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                ImperativeSubtrees.TSWithPunctuationProblem(cm);
                return Preform.FailNonterminal;
            case 1:
            case 2:
            case 3:
                TextSubstitutions.ItIsNotWorthAdding(cm);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_EmptySubstitution", ImperativeSubtrees.SourceFile, 1233),
                    "the text here contains an empty substitution '[]'",
                    "which is not allowed. To say nothing - well, say nothing.");
                TextSubstitutions.ItIsWorthAdding(cm);
                return Preform.FailNonterminal;
            case 4:
                break;
            default:
                x = r[0];
                break;
        }
        return 1;
    }
}

public static partial class ImperativeSubtrees
{
    internal const string SourceFile = "inform7/assertions-module/Chapter 2/Imperative Subtrees.w";

    /// <summary>Upstream's <c>GROSS_AMOUNT_OF_INDENTATION</c>.</summary>
    private const int GrossAmountOfIndentation = 26;

    /// <summary>Upstream's <c>MAX_BLOCK_NESTING</c>.</summary>
    private const int MaxBlockNesting = 50;

    private const int NotApplicable = 2;

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    // The annotations of control structures (upstream's Node::get_X and Node::set_X)

    private static ControlStructurePhrase? GetCsp(ParseNode? p) =>
        Annotations.ReadObject(p, CoreModule.ControlStructureUsedAnnot) as ControlStructurePhrase;

    private static void SetCsp(ParseNode p, ControlStructurePhrase? csp) =>
        Annotations.WriteObject(p, CoreModule.ControlStructureUsedAnnot, csp);

    private static ControlStructurePhrase? GetEndCsp(ParseNode? p) =>
        Annotations.ReadObject(p, CoreModule.EndControlStructureUsedAnnot) as ControlStructurePhrase;

    private static void SetEndCsp(ParseNode p, ControlStructurePhrase? csp) =>
        Annotations.WriteObject(p, CoreModule.EndControlStructureUsedAnnot, csp);

    private static ParseNode NewCodeBlock(CompilerModule cm) => Node.New(cm.Syntax, (uint)CoreModule.CodeBlockNt);

    private static int ProblemCount(CompilerModule cm) => cm.Foundation.Errors.ProblemCount;

    public static void AcceptAll(CompilerModule cm)
    {
        if (ProblemCount(cm) > 0) return; // for then the tree is perhaps broken anyway
        Quiddity.Syntax.SyntaxTree.Traverse(Task.SyntaxTree(cm)!, p => Accept(cm, p));
    }

    public static void Accept(CompilerModule cm, ParseNode? p) => AcceptInner(cm, p, 1);

    public static void AcceptBody(CompilerModule cm, ParseNode? p) => AcceptInner(cm, p, 0);

    public static void AcceptInner(CompilerModule cm, ParseNode? p, int acceptHeader)
    {
        if (Node.GetType(p) == cm.Supervisor.ImperativeNt && p!.Down is null)
        {
            if (Annotations.ReadObject(p, CoreModule.ImpdefAnnot) is not null) return;
            var header = p;
            var endDef = p;
            while (endDef.Next is not null && Node.GetType(endDef.Next) == NodeType.UnknownNt)
                endDef = endDef.Next;
            if (header != endDef)
            {
                // splice so that p->next to end_def become the children of p
                p.Down = p.Next;
                p.Next = endDef.Next;
                endDef.Next = null;
                for (var invP = p.Down; invP is not null; invP = invP.Next)
                    InvocationLists.MakeIntoListNode(cm, invP);
                if (!ParseStructure(cm, p)) return;
            }
            // worry about the preamble in the node p
            if (acceptHeader != 0)
                Annotations.WriteObject(header, CoreModule.ImpdefAnnot, ImperativeDefinitions.New(cm, header));
        }
    }

    /// <summary>
    /// Parse the structure of the code block: returns false where upstream returns
    /// from <c>ImperativeSubtrees::accept_inner</c>.
    /// </summary>
    private static bool ParseStructure(CompilerModule cm, ParseNode imperativeNode)
    {
        var s = cm.Supervisor;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        var initialProblemCount = ProblemCount(cm);
        ParseNode? usesColonSyntax = null;
        ParseNode? usesBeginEndSyntax = null;
        ParseNode? mispunctuatesBeginEndSyntax = null;
        ParseNode? requiresColonSyntax = null;

        // (a.1) See which block syntax is used by conditionals and loops
        for (var p = imperativeNode.Down; p is not null; p = p.Next)
        {
            var csp = ControlStructures.Detect(s, Node.GetText(p));
            if (csp is not null)
            {
                var syntaxUsed = Annotations.ReadInt(p, CoreModule.ColonBlockCommandAnnot);
                if (syntaxUsed == 0)
                {
                    // i.e., doesn't end with a colon: don't count "if x is 1, let y be 2"
                    // (with no block) as deciding it
                    if (csp.SubordinateTo is null &&
                        cm.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.PhraseBeginningBlock, Node.GetText(p)) == 0)
                        syntaxUsed = NotApplicable;
                }
                if (syntaxUsed != NotApplicable)
                {
                    if (syntaxUsed != 0)
                    {
                        usesColonSyntax ??= p;
                    }
                    else
                    {
                        // Note what looks like a begin-end piece of syntax
                        if (usesBeginEndSyntax is null && mispunctuatesBeginEndSyntax is null)
                        {
                            if (cm.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.PhraseBeginningBlock, Node.GetText(p)) != 0)
                                usesBeginEndSyntax = p;
                            else
                                mispunctuatesBeginEndSyntax = p;
                        }
                    }
                }
                if (csp.RequiresNewSyntax && requiresColonSyntax is null)
                    requiresColonSyntax = p;
            }
            if (ControlStructures.DetectEnd(s, Node.GetText(p)) is not null)
            {
                usesBeginEndSyntax ??= p;
            }
        }

        // (a.2) Report problems if the two syntaxes are mixed up with each other
        if (usesColonSyntax is not null && mispunctuatesBeginEndSyntax is not null)
        {
            cm.Syntax.CurrentSentence = imperativeNode;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteSource(pm, 2, mispunctuatesBeginEndSyntax);
            StandardProblems.HandmadeProblem(pm, tree, P("PM_BadOldSyntax", 170));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The rule or phrase definition %1 seems to use indentation and colons to group " +
                "phrases together into 'if', 'repeat' or 'while' blocks. That's fine, but then " +
                "this phrase seems to be missing some punctuation - %2. Perhaps a colon is missing?");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return false;
        }
        if (usesColonSyntax is not null && usesBeginEndSyntax is not null)
        {
            cm.Syntax.CurrentSentence = imperativeNode;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteSource(pm, 2, usesColonSyntax);
            Quiddity.Problems.Problems.QuoteSource(pm, 3, usesBeginEndSyntax);
            StandardProblems.HandmadeProblem(pm, tree, P("PM_BothBlockSyntaxes", 184));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The rule or phrase definition %1 seems to use both ways of grouping phrases " +
                "together into 'if', 'repeat' and 'while' blocks at once. Inform allows two " +
                "alternative forms, but they cannot be mixed in the same definition. %P" +
                "One way is to end the 'if', 'repeat' or 'while' phrases with a 'begin', and " +
                "then to match that with an 'end if' or similar. ('Otherwise' or 'otherwise if' " +
                "clauses are phrases like any other, and end with semicolons in this case.) " +
                "You use this begin/end form here, for instance - %3. %P" +
                "The other way is to end with a colon ':' and then indent the subsequent phrases " +
                "underneath, using tabs. (Note that any 'otherwise' or 'otherwise if' clauses " +
                "also have to end with colons in this case.) You use this indented form here - %2.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return false;
        }
        if (requiresColonSyntax is not null && usesBeginEndSyntax is not null)
        {
            cm.Syntax.CurrentSentence = imperativeNode;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteSource(pm, 2, requiresColonSyntax);
            StandardProblems.HandmadeProblem(pm, tree, P("PM_NotInOldSyntax", 204));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The construction %2, in the rule or phrase definition %1, is only allowed if the " +
                "rule is written in the 'new' format, that is, with the phrases written one to a " +
                "line with indentation showing how they are grouped together, and with colons " +
                "indicating the start of such a group.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return false;
        }

        if (ProblemCount(cm) > initialProblemCount) return false;
        if (usesColonSyntax is not null)
        {
            // (b.1) Annotate the parse tree with indentation levels
            Annotations.WriteInt(imperativeNode, CoreModule.IndentationLevelAnnot,
                cm.Words.Lexer.IndentationLevel(Wordings.FirstWn(Node.GetText(imperativeNode))));
            for (var p = imperativeNode.Down; p is not null; p = p.Next)
            {
                var I = cm.Words.Lexer.IndentationLevel(Wordings.FirstWn(Node.GetText(p)));
                Annotations.WriteInt(p, CoreModule.IndentationLevelAnnot, I);
            }
        }

        // (b.2) Annotate the parse tree with control structure usage
        for (var p = imperativeNode.Down; p is not null; p = p.Next)
        {
            var csp = ControlStructures.Detect(s, Node.GetText(p));
            if (csp is not null)
            {
                if (Annotations.ReadInt(p, CoreModule.ColonBlockCommandAnnot) != 0 ||
                    cm.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.PhraseBeginningBlock, Node.GetText(p)) != 0 ||
                    csp.SubordinateTo is not null)
                {
                    SetCsp(p, csp);
                    if (csp == s.CaseCsp)
                    {
                        // Trim a switch case to just the case value
                        Node.SetText(p, s.Nonterminals.ControlStructurePhrase.GetRW(1));
                    }
                }
            }
            csp = ControlStructures.DetectEnd(s, Node.GetText(p));
            if (csp is not null) SetEndCsp(p, csp);
        }

        // (c) Expand comma notation for blocks
        for (var p = imperativeNode.Down; p is not null; p = p.Next)
            if (GetCsp(p) is null)
            {
                var csp = ControlStructures.Detect(s, Node.GetText(p));
                if (csp == s.IfCsp &&
                    cm.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.PhraseWithCommaNotation, Node.GetText(p)) != 0)
                    EffectCommaExpansion(cm, imperativeNode, p, csp!, usesColonSyntax);
            }

        if (ProblemCount(cm) > initialProblemCount) return false;
        if (usesColonSyntax is not null) InsertEndNodes(cm, imperativeNode);
        if (ProblemCount(cm) > initialProblemCount) return false;
        StructureTree(cm, imperativeNode);
        if (ProblemCount(cm) > initialProblemCount) return false;

        // (f) Police the structure of the parse tree
        {
            var n = ProblemCount(cm);
            PoliceCodeBlock(cm, imperativeNode.Down, null);
            if (ProblemCount(cm) > n) cm.Foundation.Log("Local parse tree: $T\n", imperativeNode);
        }
        if (ProblemCount(cm) > initialProblemCount) return false;

        // (g) Optimise out the otherwise if nodes
        {
            var n = ProblemCount(cm);
            PurgeOtherwiseIf(cm, imperativeNode.Down);
            if (ProblemCount(cm) > n) cm.Foundation.Log("Local parse tree: $T\n", imperativeNode);
        }
        if (ProblemCount(cm) > initialProblemCount) return false;

        // (h) Remove any end markers as no longer necessary
        PurgeEndMarkers(cm, imperativeNode.Down);
        if (ProblemCount(cm) > initialProblemCount) return false;

        // (i) Remove any begin markers as no longer necessary
        if (usesColonSyntax is null)
            PurgeBeginMarkers(cm, imperativeNode.Down);
        // (j) Insert code block nodes so that nodes needing to be parsed are childless
        InsertCbNodes(cm, imperativeNode.Down);
        // (k) Insert instead marker nodes
        ReadInsteadMarkers(cm, imperativeNode.Down);
        // (l) Break up say phrases
        BreakUpSays(cm, imperativeNode.Down);
        return true;
    }

    private static void EffectCommaExpansion(CompilerModule cm, ParseNode imperativeNode, ParseNode p,
        ControlStructurePhrase csp, ParseNode? usesColonSyntax)
    {
        var s = cm.Supervisor;
        var pm = cm.Problems;
        var BCW = s.Nonterminals.PhraseWithCommaNotation.GetRW(1); // text before the comma
        var ACW = s.Nonterminals.PhraseWithCommaNotation.GetRW(2); // text after the comma
        // First trim and annotate the "if ..." part
        Annotations.WriteInt(p, CoreModule.ColonBlockCommandAnnot, 1); // it previously had no colon...
        SetCsp(p, csp); // ...and therefore didn't have its CSP set
        Node.SetText(p, BCW);
        // Now make a new node for the "then" part, indenting it one step inward
        var thenNode = InvocationLists.New(cm, ACW)!;
        Annotations.WriteInt(thenNode, CoreModule.ResultsFromSplittingAnnot, 1);
        Annotations.WriteInt(thenNode, CoreModule.IndentationLevelAnnot,
            Annotations.ReadInt(p, CoreModule.IndentationLevelAnnot) + 1);
        ParseNode lastNodeOfIfConstruction = thenNode;
        var restOfDefn = p.Next;
        // Attach the "then" node after the "if" node
        p.Next = thenNode;
        // Deal with an immediately following otherwise node, if there is one
        if (restOfDefn is not null)
            if (usesColonSyntax is null ||
                Annotations.ReadInt(p, CoreModule.IndentationLevelAnnot) ==
                    Annotations.ReadInt(restOfDefn, CoreModule.IndentationLevelAnnot))
            {
                if (GetCsp(restOfDefn) == s.OtherwiseCsp)
                {
                    // Deal with an immediately following otherwise
                    if (Annotations.ReadInt(thenNode, CoreModule.ResultsFromSplittingAnnot) != 0)
                    {
                        cm.Syntax.CurrentSentence = imperativeNode;
                        Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 1, cm.Syntax.CurrentSentence);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_PlainOtherwiseAfterIfComma", 318));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "You wrote %1, but 'otherwise' cannot be used on its own immediately after an 'if ..., ...' " +
                            "which combines condition and outcome in a single instruction. 'otherwise ...', " +
                            "where an alternative course of action is given, is okay, so that we then have " +
                            "two consecutive lines giving what to do in each case. But 'otherwise' on its " +
                            "own should only be part of a larger, multi-instruction 'if'.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    }
                    thenNode.Next = restOfDefn;
                    lastNodeOfIfConstruction = lastNodeOfIfConstruction.Next!;
                    restOfDefn = restOfDefn.Next;
                }
                else if (ControlStructures.AbbreviatedOtherwise(s, Node.GetText(restOfDefn)))
                {
                    // Deal with an abbreviated otherwise node
                    var otherwiseNode = NewCodeBlock(cm);
                    Annotations.WriteInt(otherwiseNode, CoreModule.ResultsFromSplittingAnnot, 1);
                    Annotations.WriteInt(otherwiseNode, CoreModule.IndentationLevelAnnot,
                        Annotations.ReadInt(p, CoreModule.IndentationLevelAnnot));
                    Node.SetText(otherwiseNode,
                        Wordings.OneWord(Wordings.FirstWn(Node.GetText(restOfDefn)))); // extract just the word "otherwise"
                    SetCsp(otherwiseNode, s.OtherwiseCsp);
                    thenNode.Next = otherwiseNode;
                    otherwiseNode.Next = restOfDefn;
                    Node.SetText(restOfDefn,
                        Wordings.TrimFirstWord(Node.GetText(restOfDefn))); // to remove the "otherwise"
                    Annotations.WriteInt(restOfDefn, CoreModule.IndentationLevelAnnot,
                        Annotations.ReadInt(restOfDefn, CoreModule.IndentationLevelAnnot) + 1);
                    lastNodeOfIfConstruction = restOfDefn;
                    restOfDefn = restOfDefn.Next;
                }
            }
        if (usesColonSyntax is null)
        {
            lastNodeOfIfConstruction.Next = EndNode(cm, p);
            lastNodeOfIfConstruction.Next!.Next = restOfDefn;
        }
        else
        {
            lastNodeOfIfConstruction.Next = restOfDefn;
        }
    }

    /// <summary>(d) Insert end nodes and check the indentation.</summary>
    private static void InsertEndNodes(CompilerModule cm, ParseNode imperativeNode)
    {
        var s = cm.Supervisor;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        ParseNode? p, prev, runOnAt = null;
        ParseNode? firstMisalignedPhrase = null, firstOverindentedPhrase = null;
        int k, indent, expectedIndent = 1;
        bool indentMisalign = false, indentOvermuch = false, justOpenedBlock = false;
        // the blocks open stack holds blocks currently open
        var blstackOpeningPhrase = new ParseNode?[GrossAmountOfIndentation + 1];
        var blstackConstruct = new ControlStructurePhrase?[GrossAmountOfIndentation + 1];
        var blstackStage = new int[GrossAmountOfIndentation + 1];
        int bloSp = 0;
        bool suppressFurtherProblems = false;
        ControlStructurePhrase? csp = null;

        if (Annotations.ReadInt(imperativeNode, CoreModule.IndentationLevelAnnot) != 0)
        {
            // Issue problem message for failing to start flush on the left margin
            cm.Syntax.CurrentSentence = imperativeNode;
            Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 1, cm.Syntax.CurrentSentence);
            StandardProblems.HandmadeProblem(pm, tree, P("PM_NonflushRule", 399));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The phrase or rule definition %1 is written using tab indentations " +
                "to show how its phrases are to be grouped together. But in that " +
                "case the opening line needs to be on the left margin, not indented.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            suppressFurtherProblems = true;
        }

        void RecordMisalignment()
        {
            indentMisalign = true;
            firstMisalignedPhrase ??= p;
        }

        void IssueEmptyBlockProblem()
        {
            if (!suppressFurtherProblems)
            {
                cm.Foundation.Log("$T\n", imperativeNode);
                cm.Syntax.CurrentSentence = imperativeNode;
                Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 2, prev);
                Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 3, p);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_EmptyIndentedBlock", 627));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The phrase or rule definition %1 is written using the 'colon and indentation' " +
                    "syntax for its 'if's, 'repeat's and 'while's, where blocks of phrases grouped " +
                    "together are indented one tab step inward from the 'if ...:' or similar phrase " +
                    "to which they belong. But the phrase %2, which ought to begin a block, is " +
                    "immediately followed by %3 at the same or a lower indentation, so the block " +
                    "seems to be empty - this must mean there has been a mistake in indenting the " +
                    "phrases.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
        }

        void TryClosingBlocks()
        {
            if (justOpenedBlock &&
                bloSp > 0 &&
                !blstackConstruct[bloSp - 1]!.BodyEmptyExceptForSubordinates && p is not null)
                IssueEmptyBlockProblem();
            while (indent < expectedIndent)
            {
                if (bloSp == 0)
                {
                    RecordMisalignment();
                    indent = expectedIndent;
                    break;
                }
                if (blstackConstruct[bloSp - 1]!.BodyEmptyExceptForSubordinates &&
                    expectedIndent - indent == 1)
                {
                    indent = expectedIndent;
                    break;
                }
                expectedIndent--;
                if (blstackConstruct[bloSp - 1]!.IndentSubblocks) expectedIndent--;
                var opening = blstackOpeningPhrase[--bloSp];
                // Insert end marker to match the opening of the block phrase
                var implicitEnd = EndNode(cm, opening)!;
                implicitEnd.Next = prev!.Next;
                prev.Next = implicitEnd;
                prev = implicitEnd;
            }
        }

        void RecordPhraseWithinCurrentBlock()
        {
            if (bloSp > 0 &&
                blstackStage[bloSp - 1] == 0 &&
                blstackConstruct[bloSp - 1]!.BodyEmptyExceptForSubordinates)
            {
                // Issue problem for non-case in a switch
                if (!suppressFurtherProblems)
                {
                    cm.Syntax.CurrentSentence = imperativeNode;
                    Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 2, p);
                    StandardProblems.HandmadeProblem(pm, tree, P("PM_NonCaseInIf", 644));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "In the phrase or rule definition %1, the phrase %2 came as a surprise since " +
                        "it was not a case in an 'if X is...' but was instead some other miscellaneous " +
                        "instruction.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
            }
            justOpenedBlock = false;
        }

        void IssueIntermediateNotMatching()
        {
            if (!indentMisalign && !suppressFurtherProblems)
            {
                cm.Syntax.CurrentSentence = p;
                if (csp!.SubordinateTo == s.IfCsp)
                {
                    cm.Foundation.Log("$T\n", imperativeNode);
                    StandardProblems.SentenceProblem(pm, tree, P("PM_MisalignedOtherwise", 657),
                        "this doesn't match a corresponding 'if'",
                        "as it must. An 'otherwise' must be vertically underneath the 'if' to which " +
                        "it corresponds, at the same indentation, and if the 'otherwise' uses a colon " +
                        "to begin a block then the 'if' must do the same.");
                }
                if (csp.SubordinateTo == s.SwitchCsp)
                    StandardProblems.SentenceProblem(pm, tree, P("PM_MisalignedCase", 664),
                        "this seems to be misplaced since it is not a case within an 'if X is...'",
                        "as it must be. Each case must be placed one tab stop in from the 'if X " +
                        "is...' to which it belongs, and the instructions for what to do in that " +
                        "case should be one tab stop further in still.");
            }
        }

        void IssueIntermediateOutOfSequence()
        {
            if (!indentMisalign && !suppressFurtherProblems)
            {
                cm.Syntax.CurrentSentence = p;
                if (csp == s.DefaultCaseCsp || csp == s.CaseCsp)
                    StandardProblems.SentenceProblem(pm, tree, P("PM_DefaultCaseNotLast", 675),
                        "'otherwise' must be the last clause if an 'if ... is:'",
                        "and in particular it has to come after all the '-- V:' case values supplied.");
                else
                    StandardProblems.SentenceProblem(pm, tree, P("PM_MisarrangedOtherwise", 679),
                        "this seems to be misplaced since it is out of sequence within its 'if'",
                        "with an 'otherwise if...' coming after the more general 'otherwise' rather " +
                        "than before. (Note that an 'otherwise' or 'otherwise if' must be vertically " +
                        "underneath the 'if' to which it corresponds, at the same indentation.");
            }
        }

        for (prev = null, p = imperativeNode.Down, k = 1; p is not null; prev = p, p = p.Next, k++)
        {
            csp = GetCsp(p);
            // Determine actual indentation of this phrase
            indent = expectedIndent;
            if (Annotations.ReadInt(p, CoreModule.IndentationLevelAnnot) > 0)
                indent = Annotations.ReadInt(p, CoreModule.IndentationLevelAnnot);
            else if (Wordings.Nonempty(Node.GetText(p)))
            {
                switch (cm.Words.Lexer.BreakBefore(Wordings.FirstWn(Node.GetText(p))))
                {
                    case '\n': indent = 0; break;
                    case '\t': indent = 1; break;
                    default:
                        if (prev is not null && csp is null)
                        {
                            var pcsp = GetCsp(prev);
                            if (pcsp is not null && pcsp.AllowRunOn) break;
                        }
                        if (Annotations.ReadInt(p, CoreModule.ResultsFromSplittingAnnot) == 0 &&
                            runOnAt is null) runOnAt = p;
                        break;
                }
            }
            if (indent >= GrossAmountOfIndentation)
            {
                // Record an excess of indentation
                indentOvermuch = true;
                firstOverindentedPhrase ??= p;
            }

            // Compare actual indentation to what we expect from structure so far
            if (indent == 0)
            {
                RecordMisalignment();
                RecordPhraseWithinCurrentBlock();
            }
            else
            {
                if (csp is not null && csp.SubordinateTo is not null)
                {
                    // Compare actual indentation to what we expect for an intermediate phrase
                    expectedIndent--;
                    if (expectedIndent < indent)
                    {
                        IssueIntermediateNotMatching();
                    }
                    else
                    {
                        TryClosingBlocks();
                        if (bloSp == 0 ||
                            csp.SubordinateTo != blstackConstruct[bloSp - 1])
                        {
                            IssueIntermediateNotMatching();
                        }
                        else
                        {
                            if (blstackStage[bloSp - 1] > csp.UsedAtStage)
                                IssueIntermediateOutOfSequence();
                            blstackStage[bloSp - 1] = csp.UsedAtStage;
                        }
                    }
                    expectedIndent++;
                    justOpenedBlock = true;
                }
                else
                {
                    if (expectedIndent < indent) RecordMisalignment();
                    if (expectedIndent > indent)
                        TryClosingBlocks();
                    expectedIndent = indent;
                    RecordPhraseWithinCurrentBlock();
                }
            }
            if (expectedIndent < 1) expectedIndent = 1;

            // Insert begin marker and increase expected indentation if a block begins here
            if (csp is not null && csp.SubordinateTo is null &&
                Annotations.ReadInt(p, CoreModule.ColonBlockCommandAnnot) != 0)
            {
                expectedIndent++;
                if (csp.IndentSubblocks) expectedIndent++;
                blstackConstruct[bloSp] = csp;
                blstackStage[bloSp] = 0;
                blstackOpeningPhrase[bloSp++] = p;
                justOpenedBlock = true;
            }
        }
        indent = 1;
        TryClosingBlocks();
        if (indentOvermuch)
        {
            // Issue problem message for an excess of indentation
            if (!suppressFurtherProblems)
            {
                cm.Syntax.CurrentSentence = imperativeNode;
                Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 2, firstOverindentedPhrase);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_TooMuchIndentation", 593));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The phrase or rule definition %1 is written using tab indentations to show how " +
                    "its phrases are to be grouped together. But the level of indentation goes far " +
                    "too deep, reaching more than 25 tab stops from the left margin.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
        }
        else if (runOnAt is not null)
        {
            // Issue problem message for run-ons within phrase definition
            if (!suppressFurtherProblems)
            {
                cm.Syntax.CurrentSentence = imperativeNode;
                Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 2, runOnAt);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_RunOnsInTabbedRoutine", 607));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The phrase or rule definition %1 is written using the 'colon and indentation' " +
                    "syntax for its 'if's, 'repeat's and 'while's, but that's only allowed if each " +
                    "phrase in the definition occurs on its own line. So phrases like %2, which follow " +
                    "directly on from the previous phrase, aren't allowed.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
        }
        else if (indentMisalign)
        {
            // Issue problem message for misaligned indentation
            if (!suppressFurtherProblems)
            {
                cm.Foundation.Log("$T\n", imperativeNode);
                cm.Syntax.CurrentSentence = imperativeNode;
                Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSourceElidingBegin(pm, 2, firstMisalignedPhrase);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_MisalignedIndentation", 566));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The phrase or rule definition %1 is written using the 'colon and indentation' " +
                    "syntax for its 'if's, 'repeat's and 'while's, where blocks of phrases grouped " +
                    "together are indented one tab step inward from the 'if ...:' or similar phrase " +
                    "to which they belong. But the tabs here seem to be misaligned, and I can't " +
                    "determine the structure. The first phrase going awry in the definition seems " +
                    "to be %2, in case that helps. %P" +
                    "This sometimes happens even when the code looks about right, to the eye, if rows " +
                    "of spaces have been used to indent phrases instead of tabs.");
                UsingProblems.DiagnoseFurther(cm);
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
        }
    }

    /// <summary>(e) Structure the parse tree to match the use of control structures.</summary>
    private static void StructureTree(CompilerModule cm, ParseNode imperativeNode)
    {
        var s = cm.Supervisor;
        var routineList = imperativeNode.Down;
        var topLevel = NewCodeBlock(cm);
        imperativeNode.Down = topLevel;

        var attachOwners = new ParseNode?[MaxBlockNesting + 1];
        var attachPoints = new ParseNode?[MaxBlockNesting + 1];
        var attachCsps = new ControlStructurePhrase?[MaxBlockNesting + 1];
        var attachPointSp = 0;

        // push the top level code block onto the stack
        attachOwners[attachPointSp] = null;
        attachCsps[attachPointSp] = null;
        attachPoints[attachPointSp++] = topLevel;

        ParseNode? overflowPoint = null; // if any overflow is found
        for (ParseNode? pn = routineList, pnPrev = null; pn is not null; pnPrev = pn, pn = pn.Next)
        {
            // unstring this node from the old list
            if (pnPrev is not null) pnPrev.Next = null;
            // Attach the node to the routine's growing parse tree
            bool goUp = false, goDown = false;
            var csp = GetEndCsp(pn);
            if (csp is not null) goUp = true;
            else
            {
                csp = GetCsp(pn);
                if (csp is not null)
                {
                    goDown = true;
                    if (!ControlStructures.OpensBlock(s, csp))
                    {
                        goUp = true;
                        Node.SetType(pn, (uint)CoreModule.CodeBlockNt);
                    }
                }
            }
            if (goUp)
            {
                // Move the attachment point up in the tree
                var superiorCsp = attachCsps[attachPointSp - 1];
                if (superiorCsp is not null && superiorCsp.SubordinateTo is not null)
                {
                    if (attachPointSp != 1) attachPointSp--;
                }
                if (!goDown)
                {
                    if (attachPointSp != 1) attachPointSp--;
                }
            }
            // Attach this latest node
            var to = attachPoints[attachPointSp - 1];
            if (goUp && goDown && attachOwners[attachPointSp - 1] is not null)
                to = attachOwners[attachPointSp - 1];
            Quiddity.Syntax.SyntaxTree.Graft(Task.SyntaxTree(cm)!, pn, to);
            if (goDown)
            {
                // Move the attachment point down in the tree
                var nextAttachPoint = pn;
                if (!goUp)
                {
                    pn.Down = NewCodeBlock(cm);
                    nextAttachPoint = pn.Down;
                }
                // Push the CSP stack
                if (attachPointSp <= MaxBlockNesting)
                {
                    attachOwners[attachPointSp] = pn;
                    attachCsps[attachPointSp] = csp;
                    attachPoints[attachPointSp++] = nextAttachPoint;
                }
                else
                {
                    overflowPoint ??= pn;
                }
            }
        }

        if (overflowPoint is not null)
        {
            cm.Syntax.CurrentSentence = overflowPoint;
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_BlockNestingTooDeep", 714),
                "compound phrases have gone too deep",
                "perhaps because many have begun but not been properly ended?");
        }
    }

    public static void PoliceCodeBlock(CompilerModule cm, ParseNode? block, ControlStructurePhrase? context)
    {
        var s = cm.Supervisor;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        for (ParseNode? p = block!.Down, prevP = null; p is not null; prevP = p, p = p.Next)
        {
            cm.Syntax.CurrentSentence = p;
            var prior = prevP is not null ? GetCsp(prevP) : null;
            var csp = GetEndCsp(p);
            if (csp is not null && csp != prior)
            {
                if (prior is null)
                {
                    // Issue problem for end without begin
                    StandardProblems.SentenceProblemWithNote(pm, tree, P("PM_EndWithoutBegin", 828),
                        "this is an 'end' with no matching 'begin'",
                        "which should not happen: every phrase like 'if ... begin;' should eventually be " +
                        "followed by its bookend 'end if'. It makes no sense to have an 'end ...' on its " +
                        "own.",
                        "Perhaps the problem is actually that you opened several such begin... end " +
                        "'blocks' and accidentally closed them once too many? This is very easily done.");
                }
                else
                {
                    // Issue problem for wrong sort of end
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWideText(pm, 2, prior.Keyword);
                    Quiddity.Problems.Problems.QuoteSource(pm, 3, prevP);
                    StandardProblems.HandmadeProblem(pm, tree, P("PM_WrongEnd", 840));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "You wrote %1, but the end I was expecting next was 'end %2', " +
                        "finishing the block you began with %3.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
            }
            csp = GetCsp(p);
            if (csp is not null)
            {
                if (ControlStructures.OpensBlock(s, csp))
                {
                    if (p.Next is null || GetEndCsp(p.Next) is null)
                    {
                        // Issue problem for begin without end
                        StandardProblems.SentenceProblem(pm, tree, P("PM_BeginWithoutEnd", 847),
                            "the definition of the phrase ended with no matching 'end' for this 'begin'",
                            "bearing in mind that every begin must have a matching end, and that the one " +
                            "most recently begun must be the one first to end. For instance, 'if ... begin' " +
                            "must have a matching 'end if'.");
                    }
                }
                else
                {
                    if (context is null)
                    {
                        // Choose a problem for a loose clause
                        if (csp == s.OtherwiseCsp)
                            StandardProblems.SentenceProblem(pm, tree, P("PM_OtherwiseWithoutIf", 855),
                                "this is an 'else' or 'otherwise' with no matching 'if' (or 'unless')",
                                "which must be wrong.");
                        else if (csp == s.OtherwiseIfCsp)
                            StandardProblems.SentenceProblem(pm, tree, P("PM_OtherwiseIfMisplaced", 859),
                                "the 'otherwise if' clause here seems not to be occurring inside a large 'if'",
                                "and seems to be freestanding instead. (Though 'otherwise ...' can usually " +
                                "be used after simple one-line 'if's to provide an alternative course of action, " +
                                "'otherwise if...' is a different matter, and is used to divide up larger-scale " +
                                "instructions.)");
                        else
                            StandardProblems.SentenceProblem(pm, tree, P("BelievedImpossible", 866),
                                "this clause can't occur outside of a control phrase",
                                "which suggests that the structure of this routine is wrong.");
                    }
                    else if (context != csp.SubordinateTo)
                    {
                        // Choose a problem for the wrong clause
                        if (csp == s.OtherwiseCsp || csp == s.OtherwiseIfCsp)
                        {
                            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            Quiddity.Problems.Problems.QuoteWideText(pm, 2, context.Keyword);
                            StandardProblems.HandmadeProblem(pm, tree, P("PM_OtherwiseInNonIf", 874));
                            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                                "The %1 here did not make sense inside a '%2' structure: it's provided for 'if' " +
                                "(or 'unless').");
                            Quiddity.Problems.Problems.IssueProblemEnd(pm);
                        }
                        else
                            StandardProblems.SentenceProblem(pm, tree, P("BelievedImpossible", 880),
                                "this clause is wrong for the phrase containing it",
                                "which suggests that the structure of this routine is wrong.");
                    }
                    else if (csp == s.OtherwiseCsp && p.Next is not null)
                    {
                        // Choose a problem for otherwise not occurring last
                        bool doubled = false, oi = false;
                        for (var p2 = p.Next; p2 is not null; p2 = p2.Next)
                        {
                            if (GetCsp(p2) == s.OtherwiseCsp)
                            {
                                cm.Syntax.CurrentSentence = p2;
                                doubled = true;
                            }
                            if (GetCsp(p2) == s.OtherwiseIfCsp)
                                oi = true;
                        }
                        if (doubled)
                            StandardProblems.SentenceProblem(pm, tree, P("PM_DoubleOtherwise", 895),
                                "that makes two unconditional 'otherwise' or 'else' clauses for this 'if'",
                                "which is forbidden since 'otherwise' is meant to be a single (optional) " +
                                "catch-all clause at the end.");
                        else if (oi)
                            StandardProblems.SentenceProblem(pm, tree, P("PM_OtherwiseIfAfterOtherwise", 900),
                                "this seems to be misplaced since it is out of sequence within its 'if'",
                                "with an 'otherwise if...' coming after the more general 'otherwise' rather " +
                                "than before. (If there's an 'otherwise' clause, it has to be the last clause " +
                                "of the 'if'.)");
                        else
                            StandardProblems.SentenceProblem(pm, tree, P("BelievedImpossible", 906),
                                "'otherwise' must be the last clause",
                                "but it seems not to be.");
                    }
                    else if (csp == s.DefaultCaseCsp && p.Next is not null)
                    {
                        // Issue a problem for the default case not occurring last
                        StandardProblems.SentenceProblem(pm, tree, P("BelievedImpossible", 914),
                            "'otherwise' must be the last clause",
                            "which must be wrong.");
                    }
                }
            }
            if (p.Down is not null) PoliceCodeBlock(cm, p, csp);
        }
    }

    public static void PurgeOtherwiseIf(CompilerModule cm, ParseNode? block)
    {
        var s = cm.Supervisor;
        for (ParseNode? p = block!.Down, prevP = null; p is not null; prevP = p, p = p.Next)
        {
            if (GetCsp(p) == s.OtherwiseIfCsp)
            {
                var formerContents = p.Down;
                var formerSuccessors = p.Next;
                // put an otherwise node in the position previously occupied by p
                var otherwiseNode = NewCodeBlock(cm);
                SetCsp(otherwiseNode, s.OtherwiseCsp);
                // extract just the word "otherwise"
                Node.SetText(otherwiseNode, Wordings.OneWord(Wordings.FirstWn(Node.GetText(p))));
                if (prevP is not null) prevP.Next = otherwiseNode; else block.Down = otherwiseNode;
                // move p to below the otherwise node
                otherwiseNode.Down = p;
                InvocationLists.MakeIntoListNode(cm, p);
                SetCsp(p, s.IfCsp);
                p.Next = null;
                Node.SetText(p, Wordings.TrimFirstWord(Node.GetText(p)));
                // put the code previously under p under a new code block node under p
                p.Down = NewCodeBlock(cm);
                p.Down.Down = formerContents;
                // any further "otherwise if" or "otherwise" nodes after p follow
                p.Down.Next = formerSuccessors;
            }
            if (p.Down is not null) PurgeOtherwiseIf(cm, p);
        }
    }

    public static void PurgeEndMarkers(CompilerModule cm, ParseNode? block)
    {
        for (ParseNode? p = block!.Down, prevP = null; p is not null; prevP = p, p = p.Next)
        {
            if (GetEndCsp(p) is not null)
            {
                if (prevP is not null) prevP.Next = p.Next; else block.Down = p.Next;
            }
            if (p.Down is not null) PurgeEndMarkers(cm, p);
        }
    }

    public static void PurgeBeginMarkers(CompilerModule cm, ParseNode? block)
    {
        var nt = cm.Supervisor.Nonterminals.PhraseBeginningBlock;
        for (ParseNode? p = block!.Down, prevP = null; p is not null; prevP = p, p = p.Next)
        {
            if (GetCsp(p) is not null)
                if (cm.Words.Preform.ParseNtAgainstWordRange(nt, Node.GetText(p)) != 0)
                    Node.SetText(p, nt.GetRW(1));
            if (p.Down is not null) PurgeBeginMarkers(cm, p);
        }
    }

    public static void InsertCbNodes(CompilerModule cm, ParseNode? block)
    {
        var s = cm.Supervisor;
        for (ParseNode? p = block!.Down, prevP = null; p is not null; prevP = p, p = p.Next)
        {
            if (ControlStructures.OpensBlock(s, GetCsp(p)))
            {
                var blankCbNode = NewCodeBlock(cm);
                SetCsp(blankCbNode, GetCsp(p));
                SetCsp(p, null);
                blankCbNode.Down = p;
                blankCbNode.Next = p.Next;
                p.Next = p.Down;
                p.Down = null;
                if (prevP is not null) prevP.Next = blankCbNode; else block.Down = blankCbNode;
                p = blankCbNode;
            }
            if (p.Down is not null) InsertCbNodes(cm, p);
        }
    }

    public static void ReadInsteadMarkers(CompilerModule cm, ParseNode? block)
    {
        var s = cm.Supervisor;
        var nt = s.Nonterminals.InsteadKeyword;
        for (ParseNode? p = block!.Down, prevP = null; p is not null; prevP = p, p = p.Next)
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(nt, Node.GetText(p)) != 0)
            {
                Node.SetText(p, nt.GetRW(1));
                var insteadNode = NewCodeBlock(cm);
                SetCsp(insteadNode, s.InsteadCsp);
                insteadNode.Next = p.Next;
                p.Next = insteadNode;
            }
            if (p.Down is not null) ReadInsteadMarkers(cm, p);
        }
    }

    public static void BreakUpSays(CompilerModule cm, ParseNode? block)
    {
        var s = cm.Supervisor;
        var nt = s.Nonterminals.OtherSignificantPhrase;
        for (ParseNode? p = block!.Down, prevP = null; p is not null; prevP = p, p = p.Next)
        {
            var sf = ControlStructures.NoSigf;
            var W = Node.GetText(p);
            if (Annotations.ReadInt(p, CoreModule.FromTextSubstitutionAnnot) != 0) sf = ControlStructures.SaySigf;
            else if (cm.Words.Preform.ParseNtAgainstWordRange(nt, W) != 0)
            {
                sf = cm.Words.Nonterminals.MostRecentResult;
                W = nt.GetRW(1);
            }
            switch (sf)
            {
                case ControlStructures.SaySigf:
                    {
                        var blankCbNode = NewCodeBlock(cm);
                        SetCsp(blankCbNode, s.SayCsp);
                        blankCbNode.Next = p.Next;
                        Node.SetText(blankCbNode, Node.GetText(p));
                        p.Next = null;
                        if (prevP is not null) prevP.Next = blankCbNode; else block.Down = blankCbNode;
                        cm.Syntax.CurrentSentence = p;
                        UnrollSays(cm, blankCbNode, W, 0);
                        p = blankCbNode;
                        break;
                    }
            }
            if (p.Down is not null) BreakUpSays(cm, p);
        }
    }

    public static void UnrollSays(CompilerModule cm, ParseNode? cbNode, Wording W, int depth)
    {
        var nt = cm.Supervisor.Nonterminals.PhraseWithCommaNotation;
        while (cm.Words.Preform.ParseNtAgainstWordRange(nt, W) != 0)
        {
            var AW = nt.GetRW(1);
            var BW = nt.GetRW(2);
            W = AW;
            if (!BiteOffASayTerm(cm, cbNode, W, depth)) return;
            W = BW;
        }
        BiteOffASayTerm(cm, cbNode, W, depth);
    }

    /// <summary>
    /// Bite off a say term: returns false where upstream returns from
    /// <c>ImperativeSubtrees::unroll_says</c>.
    /// </summary>
    private static bool BiteOffASayTerm(CompilerModule cm, ParseNode? cbNode, Wording W, int depth)
    {
        var lexer = cm.Words.Lexer;
        if (Wordings.Length(W) > 1 ||
            Wide.Cmp(lexer.WordText(Wordings.FirstWn(W)).AsSpan(), WideText.FromString("\"\"").AsSpan()) != 0)
        {
            if (Wordings.Length(W) == 1 &&
                cm.Words.Vocabulary.TestFlags(Wordings.FirstWn(W), Vocabulary.TextWithSubsMC) != 0 && depth == 0)
            {
                var p = lexer.WordRawText(Wordings.FirstWn(W));
                if (!CheckSubstitutionPunctuation(cm, p)) return false;
                var sub = Str.New();
                // Write a form of the text bracketing substitutions with commas
                for (int k = 0, inTsWithCommas = 0; p[k] != 0; k++)
                {
                    if (p[k] == '[')
                        for (var j = k + 1; p[j] != 0 && p[j] != ']'; j++)
                            if (p[j] == ',')
                                inTsWithCommas = 1;
                    if (p[k] == ']' && inTsWithCommas != 0) Streams.PutC(')', sub);
                    Streams.PutC(p[k], sub);
                    if (p[k] == '[' && inTsWithCommas != 0) Streams.PutC('(', sub);
                    if (p[k] == ']') inTsWithCommas = 0;
                }
                var A = cm.Words.Feeds.FeedTextExpandingStrings(sub);
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.VerifyExpandedTextSubstitution, A) != 0)
                    UnrollSays(cm, cbNode, A, depth + 1);
            }
            else
            {
                var sayTermNode = Node.New(cm.Syntax, (uint)CoreModule.InvocationListSayNt);
                Node.SetText(sayTermNode, W);
                Quiddity.Syntax.SyntaxTree.Graft(Task.SyntaxTree(cm)!, sayTermNode, cbNode);
            }
        }
        return true;
    }

    /// <summary>
    /// Check that substitution does not contain suspicious punctuation: returns false
    /// where upstream returns from <c>ImperativeSubtrees::unroll_says</c>.
    /// </summary>
    private static bool CheckSubstitutionPunctuation(CompilerModule cm, WideText p)
    {
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        int sqb = 0;
        var backticked = false;
        for (var k = 0; p[k] != 0; k++)
        {
            switch (p[k])
            {
                case '`':
                    if (sqb == 1) backticked = !backticked;
                    break;
                case '[':
                    sqb++;
                    if (sqb > 1 && !backticked)
                    {
                        // Issue problem message for nested substitution
                        TextSubstitutions.ItIsNotWorthAdding(cm);
                        if (p[k + 1] == 'u' && p[k + 2] == 'n' && p[k + 3] == 'i' && p[k + 4] == 'c' &&
                            p[k + 5] == 'o' && p[k + 6] == 'd' && p[k + 7] == 'e' && p[k + 8] == ' ')
                        {
                            StandardProblems.SentenceProblem(pm, tree, P("PM_NestedUSubstitution", 1163),
                                "the text here contains one substitution '[...]' inside another",
                                "which is not allowed. Actually, it looks as if you might have got into this " +
                                "by typing an exotic character as part of the name of a text substitution - " +
                                "those get rewritten automatically as '[unicode N]' for the appropriate Unicode " +
                                "character code number N. Either way - this isn't allowed.");
                        }
                        else
                        {
                            StandardProblems.SentenceProblem(pm, tree, P("PM_NestedSubstitution", 1170),
                                "the text here contains one substitution '[...]' inside another",
                                "which is not allowed. (If you just wanted a literal open and closed square " +
                                "bracket, use '[bracket]' and '[close bracket]'.)");
                        }
                        TextSubstitutions.ItIsWorthAdding(cm);
                        return false;
                    }
                    break;
                case ']':
                    sqb--;
                    if (sqb < 0)
                    {
                        // Issue problem message for unopened substitution
                        TextSubstitutions.ItIsNotWorthAdding(cm);
                        StandardProblems.SentenceProblem(pm, tree, P("PM_UnopenedSubstitution", 1190),
                            "the text here uses a close square bracket ']', which closes a substitution in the " +
                            "text, but never actually opened it",
                            "with a matching '['. (If you just wanted a literal close square bracket, use " +
                            "'[close bracket]'.)");
                        TextSubstitutions.ItIsWorthAdding(cm);
                        return false;
                    }
                    break;
                case ':':
                    if (k > 0 &&
                        Characters.IsDigit(p[k - 1]) && Characters.IsDigit(p[k + 1])) break;
                    if (sqb > 0) TSWithPunctuationProblem(cm);
                    break;
                case ';':
                    if (sqb > 0) TSWithPunctuationProblem(cm);
                    break;
            }
        }
        if (sqb != 0)
        {
            // Issue problem message for unclosed substitution
            TextSubstitutions.ItIsNotWorthAdding(cm);
            StandardProblems.SentenceProblem(pm, tree, P("PM_UnclosedSubstitution", 1180),
                "the text here uses an open square bracket '[', which opens a substitution " +
                "in the text, but doesn't close it again",
                "so that the result is malformed. (If you just wanted a literal open square " +
                "bracket, use '[bracket]'.)");
            TextSubstitutions.ItIsWorthAdding(cm);
            return false;
        }
        return true;
    }

    internal static void TSWithPunctuationProblem(CompilerModule cm)
    {
        TextSubstitutions.ItIsNotWorthAdding(cm);
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TSWithPunctuation", 1224),
            "a substitution contains a '.', ':' or ';'",
            "which suggests that a close square bracket ']' may have gone astray.");
        TextSubstitutions.ItIsWorthAdding(cm);
    }

    public static ParseNode? EndNode(CompilerModule cm, ParseNode? opening)
    {
        var implicitEnd = InvocationLists.New(cm, Wordings.EmptyWording)!;
        SetEndCsp(implicitEnd, GetCsp(opening));
        Annotations.WriteInt(implicitEnd, CoreModule.IndentationLevelAnnot,
            Annotations.ReadInt(opening, CoreModule.IndentationLevelAnnot));
        return implicitEnd;
    }
}
