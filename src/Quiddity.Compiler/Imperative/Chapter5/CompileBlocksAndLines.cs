// Ported from Inform 7, imperative module: Chapter 5/Compile Blocks and Lines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;
using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int MaxComplexSayDepth = 32; // MAX_COMPLEX_SAY_DEPTH

    public int CompilingSingleLineBlock; // compiling_single_line_block
}

public static partial class CompileBlocksAndLines
{
    private const string W_ = "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w";

    public static void FullDefinitionBody(CompilerModule cm, int statementCount, ParseNode? body, int allowImpliedNewlines)
    {
        var lastLoc = Provenance.Nowhere();
        CodeBlock(cm, statementCount, body, 1, allowImpliedNewlines, ref lastLoc);
        if (Provenance.IsSomewhere(lastLoc))
        {
            lastLoc = Provenance.Nowhere();
            EmitCode.Provenance(cm, lastLoc);
        }
    }

    public static int CodeBlock(CompilerModule cm, int statementCount, ParseNode? block, int topLevel,
        int allowImpliedNewlines, ref TextProvenance lastLoc)
    {
        if (block is not null)
        {
            if (Node.GetType(block) != (uint)CoreModule.CodeBlockNt) InternalErrorException.Raise("not a code block", "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w", 71);
            var svu = cm.Values.Nonterminals.SValueUncached;
            var savedMult = svu.Multiplicitous;
            svu.Multiplicitous = true;
            var blockSize = 0;
            var singleton = 0;
            for (var p = block.Down; p is not null; p = p.Next) blockSize++;
            if (topLevel == 0 && blockSize == 1) singleton = 1;
            for (var p = block.Down; p is not null; p = p.Next)
                statementCount =
                    CodeLine(cm, statementCount, p, singleton, allowImpliedNewlines, ref lastLoc);
            svu.Multiplicitous = savedMult;
        }
        return statementCount;
    }

    public static int CompilingSingleLineBlock(CompilerModule cm) => cm.Imperative.CompilingSingleLineBlock;

    public static int CodeLine(CompilerModule cm, int statementCount, ParseNode? p, int asSingleton,
        int allowImpliedNewlines, ref TextProvenance lastLoc)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var sv = cm.Supervisor;
        var pm = cm.Problems;
        cm.Imperative.CompilingSingleLineBlock = asSingleton;
        var csp = AssertionsNodeAnnotations.ControlStructureUsed.Get(p);
        var toCompile = p!;
        if (ControlStructures.OpensBlock(sv, csp))
        {
            CodeBlocks.BeginningBlockPhrase(cm, csp);
            toCompile = p!.Down!;
        }
        statementCount++;
        // Compile a comment about this line
        if (Wordings.Nonempty(Node.GetText(toCompile)))
        {
            var C = Str.New();
            f.WriteTo(C, "[%d: ", statementCount);
            TranscodeText.Comment(cm, C, Node.GetText(toCompile));
            f.WriteTo(C, "]");
            EmitCode.Comment(cm, C);
        }
        // Compile a location reference for this line
        {
            var sl = cm.Words.Wordings.Location(Node.GetText(toCompile));
            if (sl.FileOfOrigin is not null)
            {
                var fname = Str.New();
                f.WriteTo(fname, "%f", sl.FileOfOrigin.Name);
                var loc = Provenance.AtFileAndLine(fname, sl.LineNumber);
                if (Str.Ne(loc.TextualFilename, lastLoc.TextualFilename) || loc.LineNumber != lastLoc.LineNumber)
                {
                    lastLoc = loc;
                    EmitCode.Provenance(cm, loc);
                }
            }
        }
        var L = EmitCode.Level(cm);
        // Note that any say phrases here run on
        if (csp == sv.SayCsp)
        {
            cm.Syntax.CurrentSentence = toCompile;
            // Compile a say-phrase
            for (ParseNode? sayNode = p!.Down, prevSn = null;
                sayNode is not null;
                prevSn = sayNode, sayNode = sayNode.Next)
            {
                SParser.ParseSayTerm(cm, sayNode);
                var inv = InvocationLists.FirstReading(cm, sayNode.Down);
                if (inv is not null)
                {
                    if (prevSn is not null)
                    {
                        if (AssertionsNodeAnnotations.SayVerb.Get(inv) is not null ||
                            AssertionsNodeAnnotations.SayAdjective.Get(inv) is not null ||
                            (IDTypeData.IsASayPhrase(cm, AssertionsNodeAnnotations.PhraseInvoked.Get(inv)) != 0 &&
                                AssertionsNodeAnnotations.PhraseInvoked.Get(inv)!.TypeData.AsSay.SayPhraseRunningOn != 0))
                            Annotations.WriteInt(prevSn, CoreModule.SuppressNewlinesAnnot, 1);
                    }
                }
            }
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, km.KNumber, Hierarchy.Find(cm, KitHierarchy.Say_PHl));
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
            VerifySayNodeList(cm, p.Down);
        }
        // Compile the head
        if (Node.GetType(toCompile) == (uint)CoreModule.InvocationListSayNt)
        {
            // Compile a say term midway through the say phrase
            var s = allowImpliedNewlines;
            if (Annotations.ReadInt(toCompile, CoreModule.SuppressNewlinesAnnot) != 0)
                allowImpliedNewlines = 0;
            EvaluateInvocation(cm, toCompile, 1, Holsters.InterVoidVhmode, allowImpliedNewlines);
            allowImpliedNewlines = s;
        }
        else if (csp == sv.IfCsp)
        {
            // Compile an if statement
            if (p!.Down!.Next!.Next is not null) EmitCode.Inv(cm, Primitives.IfelseBip);
            else EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            cm.Syntax.CurrentSentence = toCompile;
            EvaluateInvocation(cm, toCompile, 0, Holsters.InterValVhmode, allowImpliedNewlines);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            CodeBlocks.OpenCodeBlock(cm);
            statementCount = CodeBlock(cm, statementCount,
                p.Down.Next, 0, allowImpliedNewlines, ref lastLoc);
            if (p.Down.Next.Next is not null)
            {
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                CodeBlocks.DivideCodeBlock(cm);
                statementCount = CodeBlock(cm, statementCount,
                    p.Down.Next.Next, 0, allowImpliedNewlines, ref lastLoc);
            }
            CodeBlocks.CloseCodeBlock(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else if (csp == sv.SwitchCsp)
        {
            statementCount = CompileSwitch(cm, statementCount, p!, toCompile, allowImpliedNewlines, ref lastLoc);
        }
        else if (csp != sv.SayCsp && csp != sv.InsteadCsp)
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.NamedRulebookOutcome,
                Node.GetText(toCompile)) != 0)
            {
                // Compile a named rulebook outcome
                cm.Syntax.CurrentSentence = toCompile;
                var nrbo = (NamedRulebookOutcome?)cm.Words.Nonterminals.MostRecentResultP;
                var beingCompiled = ImperativeFunctions.DefnBeingCompiled(cm);
                if (beingCompiled is not null)
                {
                    if (ImperativeDefinitionFamilies.GoesInRulebooks(cm, beingCompiled.HeadOfDefn) == 0)
                    {
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        PM.QuoteWording(pm, 2, Node.GetText(toCompile));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_MisplacedRulebookOutcome2", W_, 226));
                        PM.IssueProblemSegment(pm,
                            "You wrote %1, but this is a rulebook outcome which can only be used within " +
                            "rulebooks which recognise it. You've used it in a definition which isn't " +
                            "for use in rulebooks at all, so it must be wrong here.");
                        PM.IssueProblemEnd(pm);
                    }
                }
                Rulebook? rb = null;
                if (RuleFamily.OutcomeRestrictionsWaived(cm) == 0)
                    rb = FocusAndOutcome.RulebookNotSupporting(cm, nrbo, ImperativeFunctions.DefnBeingCompiled(cm));
                if (rb is not null)
                {
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    PM.QuoteWording(pm, 2, Node.GetText(toCompile));
                    PM.QuoteWording(pm, 3, rb.PrimaryName);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_MisplacedRulebookOutcome", W_, 242));
                    PM.IssueProblemSegment(pm,
                        "You wrote %1, but this is a rulebook outcome which can only be used within " +
                        "rulebooks which recognise it. You've used it in a rule which has to be listed " +
                        "in the '%3' rulebook, where '%2' doesn't have a meaning.");
                    PM.IssueProblemEnd(pm);
                }
                RTRulebooks.CompileOutcome(cm, nrbo);
            }
            else
            {
                // Compile a phrase
                cm.Syntax.CurrentSentence = toCompile;
                EvaluateInvocation(cm, toCompile, 0, Holsters.InterVoidVhmode, allowImpliedNewlines);
            }
        }
        // Compile the midriff
        if (csp == sv.IfCsp)
        {
        }
        else if (csp == sv.SwitchCsp)
        {
        }
        else if (csp == sv.SayCsp)
        {
            // Compile a say construction
            statementCount = CodeBlock(cm, statementCount, p,
                0, allowImpliedNewlines, ref lastLoc);
            var SAYL = Str.New();
            f.WriteTo(SAYL, ".");
            JumpLabels.Write(cm, SAYL, Str.Literal("Say"));
            EmitCode.PlaceLabel(cm, EmitCode.ReserveLabel(cm, SAYL));
            JumpLabels.ReadCounter(cm, Str.Literal("Say"), 1);
            var SAYXL = Str.New();
            f.WriteTo(SAYXL, ".");
            JumpLabels.Write(cm, SAYXL, Str.Literal("SayX"));
            EmitCode.PlaceLabel(cm, EmitCode.ReserveLabel(cm, SAYXL));
            JumpLabels.ReadCounter(cm, Str.Literal("SayX"), 1);
        }
        else if (csp == sv.InsteadCsp)
        {
            EmitCode.Rtrue(cm);
        }
        else if (ControlStructures.OpensBlock(sv, csp))
        {
            // Compile a loop
            CodeBlocks.OpenCodeBlock(cm);
            statementCount = CodeBlock(cm, statementCount, p!.Down!.Next,
                0, allowImpliedNewlines, ref lastLoc);
            while (EmitCode.Level(cm) > L) EmitCode.Up(cm);
            CodeBlocks.CloseCodeBlock(cm);
        }
        cm.Imperative.CompilingSingleLineBlock = 0;
        return statementCount;
    }

    // Compile a switch statement
    private static int CompileSwitch(CompilerModule cm, int statementCount, ParseNode p, ParseNode toCompile,
        int allowImpliedNewlines, ref TextProvenance lastLoc)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var pm = cm.Problems;
        cm.Syntax.CurrentSentence = toCompile;
        EvaluateInvocation(cm, toCompile, 0, Holsters.InterVoidVhmode, allowImpliedNewlines);
        CodeBlocks.OpenCodeBlock(cm);
        var switchVal = CodeBlocks.SwitchValue(cm);
        var switchKind = Specifications.ToKind(cm, switchVal);
        if (switchVal is null) InternalErrorException.Raise("no switch value", "inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w", 324);
        var downs = 0;
        LocalVariable? swLv = null;
        InterSymbol? swV = null;
        var pointery = false;
        if (KindsBehaviour.UsesBlockValues(km, switchKind)) pointery = true;
        if (pointery)
        {
            // Begin a pointery switch
            swLv = LocalVariables.AddSwitchValue(cm, km.KValue);
            swV = LocalVariables.Declare(cm, swLv);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, km.KValue, swV);
            CompileValues.ToCodeValOfKind(cm, switchVal, switchKind);
            EmitCode.Up(cm);
        }
        else
        {
            // Begin a non-pointery switch
            EmitCode.Inv(cm, Primitives.SwitchBip);
            EmitCode.Down(cm);
            CompileValues.ToCodeValOfKind(cm, switchVal, switchKind);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
        }
        var c = 0;
        for (var owNode = p.Down!.Next!.Next; owNode is not null; owNode = owNode.Next, c++)
        {
            cm.Syntax.CurrentSentence = owNode;
            CodeBlocks.DivideCodeBlock(cm);
            if (AssertionsNodeAnnotations.ControlStructureUsed.Get(owNode) == cm.Supervisor.DefaultCaseCsp)
            {
                if (pointery)
                {
                    // Handle a pointery default
                    statementCount = CodeBlock(cm, statementCount, owNode,
                        0, allowImpliedNewlines, ref lastLoc);
                }
                else
                {
                    // Handle a non-pointery default
                    EmitCode.Inv(cm, Primitives.DefaultBip);
                    EmitCode.Down(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    statementCount = CodeBlock(cm, statementCount,
                        owNode, 0, allowImpliedNewlines, ref lastLoc);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
            }
            else
            {
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpressionOrValue,
                    Node.GetText(owNode)) != 0)
                {
                    var caseSpec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    caseSpec = NonlocalVariables.SubstituteConstants(cm, caseSpec);
                    AssertionsNodeAnnotations.Evaluation.Set(owNode, caseSpec);
                    if (Dash.CheckValue(cm, caseSpec, null) != QKinds.NeverMatch)
                    {
                        // Handle a case value
                        var caseKind = Specifications.ToKind(cm, caseSpec);
                        var I = Rvalues.ToObjectInstance(cm, caseSpec);
                        if (I is not null) caseKind = Instances.ToKind(cm, I);
                        f.LogIf(km.MatchingDA, "(h.3) switch kind is %u, case kind is %u\n", switchKind, caseKind);
                        if (AssertionsNodeAnnotations.KindOfValue.Get(caseSpec) is null && I is null)
                        {
                            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            CoreProblems.QuoteKind(cm, 2, switchKind);
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                                new Sigil("PM_CaseValueNonConstant", W_, 371));
                            PM.IssueProblemSegment(pm,
                                "The case %1 is required to be a constant value, rather than " +
                                "something which has different values at different times: " +
                                "specifically, it has to be %2.");
                            PM.IssueProblemEnd(pm);
                            caseSpec = Rvalues.NewNothingObjectConstant(cm);
                        }
                        else if (QKinds.Compatible(km, caseKind, switchKind) != QKinds.AlwaysMatch)
                        {
                            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            CoreProblems.QuoteKind(cm, 2, caseKind);
                            CoreProblems.QuoteKind(cm, 3, switchKind);
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                                new Sigil("PM_CaseValueMismatch", W_, 382));
                            PM.IssueProblemSegment(pm,
                                "The case %1 has the wrong kind of value for the possibilities " +
                                "being chosen from: %2 instead of %3.");
                            PM.IssueProblemEnd(pm);
                            caseSpec = Rvalues.NewNothingObjectConstant(cm);
                        }
                        else
                        {
                            if (pointery)
                            {
                                // Handle a pointery case
                                var finalFlag = owNode.Next is null;
                                if (finalFlag) EmitCode.Inv(cm, Primitives.IfBip);
                                else EmitCode.Inv(cm, Primitives.IfelseBip);
                                EmitCode.Down(cm);
                                LocalVariables.SetKind(cm, swLv, switchKind);
                                var swVSpec = Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, swLv);
                                var prop = PropositionsAbstract.ToSetRelation(cm,
                                    cm.Calculus.REquality, null, swVSpec, null, caseSpec);
                                TypecheckPropositions.TypeCheck(cm.Calculus, prop,
                                    TypecheckPropositions.TcNoProblemReporting());
                                CompilePropositions.ToTestAsCondition(cm, null, prop);
                                EmitCode.Code(cm);
                                EmitCode.Down(cm);
                                statementCount = CodeBlock(cm, statementCount,
                                    owNode, 0, allowImpliedNewlines, ref lastLoc);
                                if (!finalFlag)
                                {
                                    EmitCode.Up(cm);
                                    EmitCode.Code(cm);
                                    EmitCode.Down(cm);
                                }
                                downs += 2;
                            }
                            else
                            {
                                // Handle a non-pointery case
                                EmitCode.Inv(cm, Primitives.CaseBip);
                                EmitCode.Down(cm);
                                CompileValues.ToCodeValOfKind(cm, caseSpec, switchKind);
                                EmitCode.Code(cm);
                                EmitCode.Down(cm);
                                statementCount = CodeBlock(cm, statementCount,
                                    owNode, 0, allowImpliedNewlines, ref lastLoc);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);
                            }
                        }
                    }
                    else
                    {
                        CaseValueUnknown();
                    }
                }
                else
                {
                    CaseValueUnknown();
                }
            }
        }
        if (pointery)
        {
            // End a pointery switch
            while (downs-- > 0) EmitCode.Up(cm);
            CodeBlocks.CloseCodeBlock(cm);
        }
        else
        {
            // End a non-pointery switch
            EmitCode.Up(cm);
            CodeBlocks.CloseCodeBlock(cm);
            EmitCode.Up(cm);
        }
        if (f.Errors.ProblemCount == 0)
        {
            // Check for duplicate cases in a switch statement
            for (var A = p.Down!.Next!.Next; A is not null; A = A.Next)
            {
                var dup = false;
                for (var B = A.Next; B is not null; B = B.Next)
                    if (Rvalues.CompareCONSTANT(cm,
                        AssertionsNodeAnnotations.Evaluation.Get(A), AssertionsNodeAnnotations.Evaluation.Get(B)) != 0)
                        dup = true;
                if (dup)
                {
                    cm.Syntax.CurrentSentence = A;
                    PM.QuoteSource(pm, 1, A);
                    CoreProblems.QuoteSpec(cm, 2, AssertionsNodeAnnotations.Evaluation.Get(A));
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_CaseValueDuplicated", W_, 510));
                    PM.IssueProblemSegment(pm,
                        "The case %1 occurs more than once in this 'if' switch.");
                    PM.IssueProblemEnd(pm);
                }
            }
        }
        return statementCount;

        // Issue problem message for unknown case value
        void CaseValueUnknown()
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_CaseValueUnknown", W_, 538),
                "I don't recognise this case value",
                "that is, the value written after the '--'.");
        }
    }

    public static void CompileANow(CompilerModule cm, Wording XW)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var pm = cm.Problems;
        ParseNode? cs;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SCondition, XW) != 0)
            cs = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        else cs = Specifications.NewUNKNOWN(cm, XW);
        f.LogIf(km.MatchingDA, "Now cond is $T\n", cs);
        var rv = Dash.CheckCondition(cm, cs);
        f.LogIf(km.MatchingDA, "After Dash, it's $T\n", cs);
        if (Node.Is(cs, (uint)CoreModule.TestPropositionNt))
        {
            if (rv != QKinds.NeverMatch)
            {
                var prop = Specifications.ToProposition(cm, cs);
                if (prop is not null) CompilePropositions.ToMakeTrue(cm, prop);
            }
        }
        else if (Specifications.IsCondition(cm, cs) != 0)
        {
            // Issue a problem message for the wrong sort of condition in a "now"
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(pm, 2, Node.GetText(cs));
            if (Node.Is(cs, (uint)CoreModule.TestValueNt))
            {
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_BadNow1", W_, 599));
                PM.IssueProblemSegment(pm,
                    "You wrote %1, but although '%2' is a condition which it is legal to test " +
                    "with 'if', 'when', and so forth, it is not something I can arrange to happen " +
                    "on request. Whether it is true or not depends on current circumstances: so " +
                    "to make it true, you will need to adjust those circumstances.");
                PM.IssueProblemEnd(pm);
            }
            else if (Node.Is(cs, (uint)CoreModule.LogicalAndNt))
            {
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_BadNow2", W_, 607));
                PM.IssueProblemSegment(pm,
                    "You wrote %1, but 'now' does not work with the condition '%2' because it can " +
                    "only make one wish come true at a time: so it doesn't like the 'and'. Try " +
                    "rewriting as two 'now's in a row?");
                PM.IssueProblemEnd(pm);
            }
            else
            {
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_BadNow3", W_, 614));
                PM.IssueProblemSegment(pm,
                    "You wrote %1, but '%2'\tisn't the sort of condition which can be made to be " +
                    "true, in the way that 'the ball is on the table' can be made true with a " +
                    "straightforward movement of one object (the ball).");
                PM.IssueProblemEnd(pm);
            }
        }
        else if (rv != QKinds.NeverMatch)
        {
            // Issue a problem message for an unrecognised condition
            f.Log("$T\n", cm.Syntax.CurrentSentence);
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(pm, 2, Node.GetText(cs));
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("BelievedImpossible", W_, 626));
            PM.IssueProblemSegment(pm,
                "You wrote %1, but '%2'\tisn't a condition, so I can't see how to make it true " +
                "from here on.");
            PM.IssueProblemEnd(pm);
        }
    }

    public static void EvaluateInvocation(CompilerModule cm, ParseNode? p, int alreadyParsed, int vhm,
        int allowImpliedNewlines)
    {
        var f = cm.Foundation;
        var initialProblemCount = f.Errors.ProblemCount;
        const int E = ImperativeModule.ExpressionsDa;
        f.LogIf(E, "\n-- -- Evaluating <%W> -- --\n", Node.GetText(p));
        f.LogIf(E, "(a) Parsing:\n");
        if (alreadyParsed != 0)
        {
            var inv = InvocationLists.FirstReading(cm, p!.Down);
            if (inv is not null &&
                AssertionsNodeAnnotations.PhraseInvoked.Get(inv) is not null &&
                IDTypeData.IsASayPhrase(cm, AssertionsNodeAnnotations.PhraseInvoked.Get(inv)) != 0 &&
                AssertionsNodeAnnotations.PhraseInvoked.Get(inv)!.TypeData.AsSay.SayControlStructure ==
                    AssertionsModule.NoSayCs)
            {
                EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ParacontentHl));
            }
        }
        else
        {
            SParser.ParseVoidPhrase(cm, p);
        }
        if (initialProblemCount == f.Errors.ProblemCount)
        {
            f.LogIf(E, "(b) Type checking:\n$E", p!.Down);
            Dash.CheckInvl(cm, p);
        }
        if (initialProblemCount == f.Errors.ProblemCount)
        {
            f.LogIf(E, "(c) Compilation:\n$E", p!.Down);
            var VH = Holsters.New(vhm);
            CompileInvocations.List(cm, VH, p.Down, Node.GetText(p), allowImpliedNewlines);
        }
        if (initialProblemCount == f.Errors.ProblemCount)
        {
            f.LogIf(E, "-- -- Completed -- --\n");
        }
        else
        {
            f.LogIf(E, "-- -- Failed -- --\n");
        }
    }

    public static void VerifySayNodeList(CompilerModule cm, ParseNode? sayNodeList)
    {
        var pm = cm.Problems;
        var problemIssued = false;
        var itWasNotWorthAdding = TextSubstitutions.IsItWorthAdding(cm);
        TextSubstitutions.ItIsNotWorthAdding(cm);
        var SSPSp = 0;
        var SSPStack = new int[ImperativeModule.MaxComplexSayDepth];
        var SSPStackOtherwised = new int[ImperativeModule.MaxComplexSayDepth];
        var SSPInvocations = new ParseNode?[ImperativeModule.MaxComplexSayDepth];
        var sayIfNesting = 0;
        for (var sayNode = sayNodeList; sayNode is not null; sayNode = sayNode.Next)
        {
            var invl = sayNode.Down;
            if (invl is not null)
            {
                for (var inv = invl; inv is not null; inv = inv.NextAlternative)
                {
                    var idb = AssertionsNodeAnnotations.PhraseInvoked.Get(inv);
                    if (AssertionsNodeAnnotations.PhraseInvoked.Get(inv) is not null &&
                        IDTypeData.IsASayPhrase(cm, idb) != 0)
                        VerifySayPhrase(inv, idb!);
                }
            }
        }
        if (SSPSp > 0)
        {
            if (SSPSp == 1 && SSPStack[0] == -1)
            {
            }
            else
            {
                // Issue a problem message for an unterminated say construction
                if (!problemIssued)
                {
                    ParseNode? stinv = null;
                    var sspTok = -1;
                    for (var i = 0; i < SSPSp; i++)
                        if (SSPInvocations[i] is not null)
                        {
                            stinv = SSPInvocations[i];
                            sspTok = SSPStack[i];
                        }
                    if (stinv is not null)
                    {
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        PM.QuoteWording(pm, 2, Node.GetText(stinv));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_ComplicatedSayStructure3", W_, 928));
                        PM.IssueProblemSegment(pm,
                            "In the text at %1, the text substitution '[%2]' seems to start a " +
                            "complicated say construction, but it doesn't have a matching end.");
                        if (sspTok >= 0) AddSayConstructionToError(cm, sspTok);
                        PM.IssueProblemEnd(pm);
                        problemIssued = true;
                    }
                }
            }
        }
        if (itWasNotWorthAdding != 0) TextSubstitutions.ItIsNotWorthAdding(cm);
        else TextSubstitutions.ItIsWorthAdding(cm);
        return;

        // Track this as a say phrase, perhaps one in a complicated construction
        void VerifySayPhrase(ParseNode inv, IdBody idb)
        {
            int sayCs = 0, sspTok = 0, sspCtok = 0, sspPos = 0;
            IDTypeData.GetSayData(cm, idb.TypeData.AsSay, ref sayCs, ref sspTok, ref sspCtok, ref sspPos);
            var lexer = cm.Words.Lexer;
            if (sspPos == AssertionsModule.SspStart)
            {
                // This starts a complex say construction
                if (SSPSp >= ImperativeModule.MaxComplexSayDepth)
                {
                    // Issue a problem message for an overcomplex say construction
                    if (!problemIssued)
                    {
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_SayOverComplex", W_, 849),
                            "this is too complex a text substitution",
                            "and needs to be simplified. You might find it helpful to define a new text " +
                            "substitution of your own ('To say fiddly details: ...') and then use it " +
                            "in this text by including the '[fiddly details]'.");
                        problemIssued = true;
                    }
                }
                else
                {
                    SSPInvocations[SSPSp] = inv;
                    SSPStackOtherwised[SSPSp] = 0;
                    SSPStack[SSPSp++] = sspTok;
                }
            }
            if (sspPos == AssertionsModule.SspMiddle)
            {
                // This is a middle term in a complex say construction
                if (SSPSp > 0 && SSPStack[SSPSp - 1] != -1 &&
                    lexer.CompareWords(SSPStack[SSPSp - 1], sspTok))
                {
                    Annotations.WriteInt(SSPInvocations[SSPSp - 1], CoreModule.SspSegmentCountAnnot,
                        Annotations.ReadInt(SSPInvocations[SSPSp - 1], CoreModule.SspSegmentCountAnnot) + 1);
                    Annotations.WriteInt(inv, CoreModule.SspSegmentCountAnnot,
                        Annotations.ReadInt(SSPInvocations[SSPSp - 1], CoreModule.SspSegmentCountAnnot));
                }
                else
                {
                    // Issue a problem message for middle without start
                    if (!problemIssued)
                    {
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        PM.QuoteWording(pm, 2, Node.GetText(inv));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_ComplicatedSayStructure", W_, 809));
                        PM.IssueProblemSegment(pm,
                            "In the text at %1, the text substitution '[%2]' ought to occur as the " +
                            "middle part of its construction, but it appears to be on its own.");
                        AddSayConstructionToError(cm, sspTok);
                        PM.IssueProblemEnd(pm);
                        problemIssued = true;
                    }
                }
            }
            if (sspPos == AssertionsModule.SspEnd)
            {
                // This ends a complex say construction
                if (SSPSp > 0 && SSPStack[SSPSp - 1] != -1 &&
                    lexer.CompareWords(SSPStack[SSPSp - 1], sspTok))
                {
                    Annotations.WriteInt(SSPInvocations[SSPSp - 1], CoreModule.SspSegmentCountAnnot,
                        Annotations.ReadInt(SSPInvocations[SSPSp - 1], CoreModule.SspSegmentCountAnnot) + 1);
                    Annotations.WriteInt(SSPInvocations[SSPSp - 1], CoreModule.SspClosingSegmentWnAnnot, sspCtok);
                    Annotations.WriteInt(inv, CoreModule.SspSegmentCountAnnot,
                        Annotations.ReadInt(SSPInvocations[SSPSp - 1], CoreModule.SspSegmentCountAnnot));
                    SSPSp--;
                }
                else
                {
                    // Issue a problem message for end without start
                    if (!problemIssued)
                    {
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        PM.QuoteWording(pm, 2, Node.GetText(inv));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_ComplicatedSayStructure2", W_, 823));
                        PM.IssueProblemSegment(pm,
                            "In the text at %1, the text substitution '[%2]' ought to occur as the " +
                            "ending part of its construction, but it appears to be on its own.");
                        AddSayConstructionToError(cm, sspTok);
                        PM.IssueProblemEnd(pm);
                        problemIssued = true;
                    }
                }
            }
            if (sayCs == AssertionsModule.IfSayCs)
            {
                // Vet a say if
                if (sayIfNesting == 0)
                {
                    sayIfNesting++;
                    SSPInvocations[SSPSp] = null;
                    SSPStackOtherwised[SSPSp] = 0;
                    SSPStack[SSPSp++] = -1;
                }
                else
                {
                    // Issue a problem message for nested say if
                    if (!problemIssued)
                    {
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_SayIfNested", W_, 835),
                            "a second '[if ...]' text substitution occurs inside an existing one",
                            "which makes this text too complicated. While a single text can contain " +
                            "more than one '[if ...]', this can only happen if the old if is finished " +
                            "with an '[end if]' or the new one is written '[otherwise if]'. If you " +
                            "need more complicated variety than this allows, the best approach is " +
                            "to define a new text substitution of your own ('To say fiddly details: " +
                            "...') and then use it in this text by including the '[fiddly details]'.");
                        problemIssued = true;
                    }
                }
            }
            if (sayCs == AssertionsModule.OtherwiseSayCs || sayCs == AssertionsModule.OtherwiseIfSayCs)
            {
                // Vet a say otherwise
                if (sayIfNesting == 0)
                {
                    // Issue a problem message for say otherwise without say if
                    if (!problemIssued)
                    {
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_SayOtherwiseWithoutIf", W_, 860),
                            "an '[otherwise]' text substitution occurs where there appears to be no " +
                            "[if ...]",
                            "which doesn't make sense - there is nothing for it to be otherwise to.");
                        problemIssued = true;
                    }
                }
                else if (SSPSp > 0)
                {
                    if (SSPStack[SSPSp - 1] != -1)
                    {
                        // Issue a problem message for say otherwise interleaved with another construction
                        if (!problemIssued)
                        {
                            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            PM.QuoteWording(pm, 2, Node.GetText(inv));
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                                new Sigil("PM_ComplicatedSayStructure5", W_, 872));
                            PM.IssueProblemSegment(pm,
                                "In the text at %1, the '[%2]' ought to occur inside an [if ...], but is cut " +
                                "off because it has been interleaved with a complicated say construction.");
                            AddSayConstructionToError(cm, SSPStack[SSPSp - 1]);
                            PM.IssueProblemEnd(pm);
                            problemIssued = true;
                        }
                    }
                    if (SSPStackOtherwised[SSPSp - 1] != 0)
                    {
                        // Issue a problem message for two unconditional otherwises
                        if (!problemIssued)
                        {
                            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                                new Sigil("PM_TwoSayOtherwises", W_, 884),
                                "there's already an (unconditional) \"[otherwise]\" or \"[else]\" in this " +
                                "text substitution",
                                "so it doesn't make sense to follow that with a further one.");
                            problemIssued = true;
                        }
                    }
                    if (sayCs == AssertionsModule.OtherwiseSayCs) SSPStackOtherwised[SSPSp - 1] = 1;
                }
            }
            if (sayCs == AssertionsModule.EndIfSayCs)
            {
                // Vet a say end if
                if (sayIfNesting == 0)
                {
                    // Issue a problem message for say end if without say if
                    if (!problemIssued)
                    {
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_SayEndIfWithoutSayIf", W_, 894),
                            "an '[end if]' text substitution occurs where there appears to be no " +
                            "[if ...]",
                            "which doesn't make sense - there is nothing for it to end.");
                        problemIssued = true;
                    }
                }
                else if (SSPSp > 0 && SSPStack[SSPSp - 1] != -1)
                {
                    // Issue a problem message for say end if interleaved with another construction
                    if (!problemIssued)
                    {
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        PM.QuoteWording(pm, 2, Node.GetText(inv));
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_ComplicatedSayStructure4", W_, 906));
                        PM.IssueProblemSegment(pm,
                            "In the text at %1, the '[%2]' is cut off from its [if ...], because it " +
                            "has been interleaved with a complicated say construction.");
                        AddSayConstructionToError(cm, SSPStack[SSPSp - 1]);
                        PM.IssueProblemEnd(pm);
                        problemIssued = true;
                    }
                }
                else
                {
                    sayIfNesting--;
                    SSPSp--;
                }
            }
        }
    }

    public static void AddSayConstructionToError(CompilerModule cm, int sspTok)
    {
        var pm = cm.Problems;
        PM.IssueProblemSegment(pm, " %P(The construction I'm thinking of is '");
        AddScteList(cm, sspTok, AssertionsModule.SspStart);
        PM.IssueProblemSegment(pm, " ... ");
        AddScteList(cm, sspTok, AssertionsModule.SspMiddle);
        PM.IssueProblemSegment(pm, " ... ");
        AddScteList(cm, sspTok, AssertionsModule.SspEnd);
        PM.IssueProblemSegment(pm, "'.)");
    }

    public static void AddScteList(CompilerModule cm, int sspTok, int listPos)
    {
        var pm = cm.Problems;
        var ct = 0;
        foreach (var idb in cm.Foundation.Memory.LoopOver<IdBody>())
        {
            var W = Wordings.EmptyWording;
            if (IDTypeData.SspMatches(cm, idb.TypeData, sspTok, listPos, ref W) != 0)
            {
                PM.QuoteWording(pm, 3, W);
                if (ct++ == 0) PM.IssueProblemSegment(pm, "[%3]");
                else PM.IssueProblemSegment(pm, "/[%3]");
            }
        }
    }
}
