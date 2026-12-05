// Ported from Inform 7, imperative module: Chapter 5/Compile Invocations Inline.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;
using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>csi_state</c>.</summary>
public sealed class CsiState
{
    public SourceLocation? WhereFrom;
    public ValueHolster? VH;
    public IdBody? Idb;
    public ParseNode? Inv;
    public TokensPacket? Tokens;
    public LocalVariable?[] MyVars = new LocalVariable?[10];
}

public sealed partial class ImperativeModule
{
    public const int OptsInsub = -1; // OPTS_INSUB
    public const int LocalInsub = -2; // LOCAL_INSUB
}

public sealed partial class ImperativeNonterminals
{
    private int InlineBracingSourceTextC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = ImperativeModule.OptsInsub; break;
            case 1: x = r[1]; break;
            case 2: x = ImperativeModule.LocalInsub; xp = rp[1]; break;
            case 3:
                {
                    // Issue PM_BadInlineExpansion problem
                    var pm = cm.Problems;
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    PM.QuoteWording(pm, 2, w);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_BadInlineExpansion", CSIInline.W_, 281));
                    PM.IssueProblemSegment(pm,
                        "You wrote %1, but when I looked that phrase up I found that its inline " +
                        "definition included the bracing {%2}. Text written in braces like this, " +
                        "in an inline phrase definition, should be one of the following: a name " +
                        "of one of the tokens in the phrase, or a phrase option, or the text " +
                        "'phrase options' itself. %PThe ability to write inline phrases is really " +
                        "intended only for the Standard Rules and a few other low-level system " +
                        "extensions. A good rule of thumb is: if you can define a phrase without " +
                        "using I6 insertions, do.");
                    PM.IssueProblemEnd(pm);
                    return 0;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NameLocalToInlineStackFrameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var lvar = LocalVariables.Parse(cm, cm.Assertions.IdbBeingParsed!.CompilationData.IdStackFrame, w);
        if (lvar is not null)
        {
            xp = lvar;
            return 1;
        }
        return 0;
    }
}

public static partial class CSIInline
{
    internal const string W_ = "inform7/imperative-module/Chapter 5/Compile Invocations Inline.w";

    // Upstream copies a value holster by value in several places.
    private static ValueHolster CopyHolster(ValueHolster VH) => new()
    {
        VhmodeWanted = VH.VhmodeWanted,
        VhmodeProvided = VH.VhmodeProvided,
        Val = VH.Val,
    };

    public static int CsiInline(CompilerModule cm, ValueHolster? VH, ParseNode? inv, ref SourceLocation whereFrom,
        TokensPacket? tokens)
    {
        var km = cm.Kinds;
        if (VH!.VhmodeWanted == Holsters.InterValVhmode) VH.VhmodeProvided = Holsters.InterValVhmode;
        else VH.VhmodeProvided = Holsters.InterVoidVhmode;
        var idb = AssertionsNodeAnnotations.PhraseInvoked.Get(inv)!;
        // Initialise the CSI state
        var CSIS = new CsiState
        {
            WhereFrom = whereFrom,
            VH = CopyHolster(VH), // copied because it might be on the C call stack
            Idb = idb,
            Inv = inv,
            Tokens = tokens,
        };
        for (var i = 0; i < 10; i++) CSIS.MyVars[i] = null;
        // Create any new local variables explicitly called for
        for (var i = 0; i < Invocations.GetNoTokens(cm, inv); i++)
        {
            var val = tokens!.TokenVals[i];
            var K = Invocations.GetTokenVariableKind(cm, inv, i);
            if (K is not null)
            {
                if (K.Construct == km.ConIntermediate)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_DimensionallyImpossibleLetVariable", W_, 146),
                        "this variable does not have a kind I can use",
                        "since it results from performing arithmetic on other values " +
                        "in a way which doesn't result in a kind that I recognise.");
                    K = km.KNumber;
                }
                var lvar = LocalVariables.NewLetValue(cm, Node.GetText(val), K);
                if (IDTypeData.BlockFollows(cm, idb) == AssertionsModule.LoopBodyBlockFollows)
                    CodeBlocks.SetScopeToBlockAboutToOpen(cm, lvar);
                else
                    CodeBlocks.SetScopeToCurrentBlock(cm, lvar);
                tokens.TokenVals[i] =
                    Lvalues.NewLOCALVARIABLE(cm, Node.GetText(val), lvar);
                if (KindsBehaviour.UsesBlockValues(km, K))
                {
                    var lvarS = LocalVariables.Declare(cm, lvar);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, km.KValue, lvarS);
                    Frames.EmitNewLocalValue(cm, K);
                    EmitCode.Up(cm);
                }
            }
        }
        FromSchema(cm, idb.HeadOfDefn!.At,
            CompileImperativeDefn.GetFrontSchema(cm, idb), CSIS);
        if (IDTypeData.BlockFollows(cm, idb) != 0)
        {
            // upstream passes the state by value, so the code block keeps its own copy
            var copy = new CsiState
            {
                WhereFrom = CSIS.WhereFrom,
                VH = CopyHolster(CSIS.VH!),
                Idb = CSIS.Idb,
                Inv = CSIS.Inv,
                Tokens = CSIS.Tokens,
            };
            Array.Copy(CSIS.MyVars, copy.MyVars, 10);
            if (CodeBlocks.AttachBackSchema(cm,
                CompileImperativeDefn.GetBackSchema(cm, idb), copy) == 0)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_LoopWithoutBody", W_, 84),
                    "there doesn't seem to be any body to this phrase",
                    "in the way that a 'repeat', 'if' or 'while' is expected to have.");
            }
        }
        else
        {
            // Release any my-variables created inline
            for (var i = 0; i < 10; i++)
                if (CSIS.MyVars[i] is not null)
                    LocalVariableSlates.DeallocateI7Local(cm, CSIS.MyVars[i]);
        }
        return idb.CompilationData.InlineMor;
    }

    public static void CsiInlineBack(CompilerModule cm, InterSchema? back, CsiState? CSIS)
    {
        if (back is not null) FromSchema(cm, cm.Syntax.CurrentSentence, back, CSIS);
    }

    public static void FromSchema(CompilerModule cm, ParseNode? from, InterSchema? sch, CsiState? CSIS)
    {
        if ((sch!.ParsingErrors?.Count ?? 0) == 0)
        {
            EmitInterSchemas.Emit(Emit.Tree(cm), CSIS!.VH!, sch,
                IdentifierFinders.CommonNamesOnly(),
                (vh, t, s, primCat, argL) => FromSchemaToken(cm, vh, t, s, primCat, argL),
                (vh, p, s, primCat) => FromSourceText(cm, vh, p, s, primCat), CSIS);
            CompileImperativeDefn.IssueSchemaErrors(cm, from, sch, null);
        }
    }

    public static void FromSchemaToken(CompilerModule cm, ValueHolster? VH, InterSchemaToken? ist, object? csisS, int primCat,
        TextStream? argL)
    {
        var CSIS = (CsiState)csisS!; // recover the "opaque state"
        var km = cm.Kinds;
        var pm = cm.Problems;
        var f = cm.Foundation;
        var KValue = km.KValue;

        var idb = CSIS.Idb!;
        var inv = CSIS.Inv;
        var tokens = CSIS.Tokens!;
        var myVars = CSIS.MyVars;

        var C = ist!.InlineCommand;
        if (C != InterSchemas.NoIsinc)
        {
            if (C == InterSchemas.PrimitiveDefinitionIsinc)
            {
                ExpandPrimitiveDefinition();
                return;
            }
            // Expand a bracing containing a kind command
            PM.QuoteStream(pm, 4, ist.Operand);
            if (C == InterSchemas.NewIsinc)
            {
                var K = ParseBracingOperandAsKind(cm, ist.Operand,
                    AssertionsNodeAnnotations.KindVariableDeclarations.Get(inv));
                if (KindsBehaviour.UsesBlockValues(km, K)) Frames.EmitNewLocalValue(cm, K);
                else if (K is null) InlineNewProblem();
                else if (DefaultValues.Val(cm, K, Wordings.EmptyWording, null) == 0)
                {
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteKind(cm, 2, K);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_NoNaturalDefault2", W_, 816));
                    PM.IssueProblemSegment(pm,
                        "To achieve %1, we'd need to be able to store a default value of the kind '%2', " +
                        "but there's no natural choice for this.");
                    PM.IssueProblemEnd(pm);
                }
                return;
            }
            if (C == InterSchemas.NewListOfIsinc)
            {
                var K = ParseBracingOperandAsKind(cm, ist.Operand,
                    AssertionsNodeAnnotations.KindVariableDeclarations.Get(inv));
                CompilePropositions.ToListOfMatches(cm, tokens.TokenVals[0], K);
                return;
            }
            if (C == InterSchemas.PrintingRoutineIsinc)
            {
                var K = OperandKind();
                if (K is not null) EmitCode.ValIname(cm, KValue, RTKindConstructors.PrintingFnIname(cm, K));
                else InlineNewProblem();
                return;
            }
            if (C == InterSchemas.RangerRoutineIsinc)
            {
                var K = OperandKind();
                if (KindsBehaviour.IsBuiltIn(K) && KindsBehaviour.IsQuasinumerical(km, K))
                    EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.GeneraterandomnumberHl));
                else if (K is not null) EmitCode.ValIname(cm, KValue, RTKindConstructors.RandomValueFnIname(cm, K));
                else InlineNewProblem();
                return;
            }
            if (C == InterSchemas.IndexingRoutineIsinc)
            {
                var K = OperandKind();
                if (K is not null) EmitCode.ValIname(cm, KValue, RTKindConstructors.IndexingFnIname(cm, K));
                else InlineNewProblem();
                return;
            }
            if (C == InterSchemas.NextRoutineIsinc)
            {
                var K = OperandKind();
                if (K is not null) EmitCode.ValIname(cm, KValue, RTKindConstructors.IncrementFnIname(cm, K));
                else InlineNewProblem();
                return;
            }
            if (C == InterSchemas.PreviousRoutineIsinc)
            {
                var K = OperandKind();
                if (K is not null) EmitCode.ValIname(cm, KValue, RTKindConstructors.DecrementFnIname(cm, K));
                else InlineNewProblem();
                return;
            }
            if (C == InterSchemas.StrongKindIsinc)
            {
                var K = OperandKind();
                if (K is not null) RTKindIDs.EmitStrongIDAsVal(cm, K);
                else InlineNewProblem();
                return;
            }
            if (C == InterSchemas.WeakKindIsinc)
            {
                var K = OperandKind();
                if (K is not null) RTKindIDs.EmitWeakIDAsVal(cm, K);
                else InlineNewProblem();
                return;
            }
            if (C == InterSchemas.ObjectKindIsinc)
            {
                var K = OperandKind();
                if (K is not null)
                {
                    if (KindsBehaviour.IsObject(km, K))
                        EmitCode.ValIname(cm, KValue, RTKindDeclarations.Iname(cm, K));
                    else
                        EmitCode.ValNumber(cm, 0);
                }
                else InlineNewProblem();
                return;
            }
            // Expand a bracing containing a typographic command
            if (C == InterSchemas.BackspaceIsinc)
            {
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_BackspaceWithdrawn", W_, 920));
                PM.IssueProblemSegment(pm,
                    "I attempted to compile %1 using its inline definition, but this contained the " +
                    "invalid annotation '{backspace}', which has been withdrawn. (Inline annotations " +
                    "are no longer allowed to amend the compilation stream to their left.)");
                PM.IssueProblemEnd(pm);
                return;
            }
            if (C == InterSchemas.EraseIsinc)
            {
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_EraseWithdrawn", W_, 930));
                PM.IssueProblemSegment(pm,
                    "I attempted to compile %1 using its inline definition, but this contained the " +
                    "invalid annotation '{erase}', which has been withdrawn. (Inline annotations " +
                    "are no longer allowed to blank out the compilation stream.)");
                PM.IssueProblemEnd(pm);
                return;
            }
            if (C == InterSchemas.OpenBraceIsinc) return;
            if (C == InterSchemas.CloseBraceIsinc) return;
            // Expand a bracing containing a label or counter command
            if (C == InterSchemas.LabelIsinc)
            {
                if (argL is not null)
                {
                    JumpLabels.Write(cm, argL, ist.Operand);
                }
                else
                {
                    var L = Str.New();
                    f.WriteTo(L, ".");
                    JumpLabels.Write(cm, L, ist.Operand);
                    EmitCode.Lab(cm, EmitCode.ReserveLabel(cm, L));
                }
                return;
            }
            if (C == InterSchemas.CounterIsinc)
            {
                EmitCode.ValNumber(cm, unchecked((uint)JumpLabels.ReadCounter(cm, ist.Operand, 0)));
                return;
            }
            if (C == InterSchemas.CounterStorageIsinc)
            {
                EmitCode.ValIname(cm, KValue, JumpLabels.StorageIname(cm, ist.Operand));
                return;
            }
            if (C == InterSchemas.CounterUpIsinc)
            {
                JumpLabels.ReadCounter(cm, ist.Operand, 1);
                return;
            }
            if (C == InterSchemas.CounterDownIsinc)
            {
                JumpLabels.ReadCounter(cm, ist.Operand, -1);
                return;
            }
            if (C == InterSchemas.CounterMakesArrayIsinc)
            {
                var wordsPerCount = 1;
                if (Str.Len(ist.Operand2) > 0) wordsPerCount = Str.Atoi(ist.Operand2, 0);
                JumpLabels.AllocateStorage(cm, ist.Operand, wordsPerCount);
                return;
            }
            // Expand a bracing containing a high-level command
            if (C == InterSchemas.MyIsinc)
            {
                LocalVariable? lvar;
                var n = (int)(Str.GetAt(ist.Operand, 0) - '0');
                if (Str.GetAt(ist.Operand, 1) == 0 && n >= 0 && n < 10)
                {
                    // A single digit as the name
                    lvar = myVars[n];
                    if (lvar is null)
                    {
                        myVars[n] = LocalVariables.NewLetValue(cm, Wordings.EmptyWording, km.KNumber);
                        lvar = myVars[n];
                        SetMyKind(lvar);
                        if (IDTypeData.BlockFollows(cm, idb) != 0)
                            CodeBlocks.SetScopeToBlockAboutToOpen(cm, lvar);
                    }
                }
                else
                {
                    // An internal identifier as the name
                    lvar = LocalVariables.NewInternal(cm, ist.Operand);
                    SetMyKind(lvar);
                }
                var lvarS = LocalVariables.Declare(cm, lvar);
                if (primCat == Primitives.RefPrimCat) EmitCode.RefSymbol(cm, KValue, lvarS);
                else EmitCode.ValSymbol(cm, KValue, lvarS);
                return;

                // Set the kind of the my-variable
                void SetMyKind(LocalVariable? lv)
                {
                    Kind? K = null;
                    if (Str.Len(ist.Operand2) > 0)
                        K = ParseBracingOperandAsKind(cm, ist.Operand2,
                            AssertionsNodeAnnotations.KindVariableDeclarations.Get(inv));
                    K ??= km.KObject;
                    LocalVariables.SetKind(cm, lv, K);
                }
            }
            if (C == InterSchemas.UnprotectIsinc)
            {
                var v = ParseBracingOperandAsIdentifier(cm, ist.Operand, idb, tokens, myVars);
                var lvar = Lvalues.GetLocalVariableIfAny(cm, v);
                if (lvar is not null) LocalVariables.Unprotect(cm, lvar);
                else InlineNoSuchProblem();
                return;
            }
            if (C == InterSchemas.CopyIsinc)
            {
                ExpandCopy();
                return;
            }
            if (C == InterSchemas.InitialiseIsinc)
            {
                var V = ParseBracingOperandAsIdentifier(cm, ist.Operand, idb, tokens, myVars);
                var lvar = Lvalues.GetLocalVariableIfAny(cm, V);
                Kind? K;
                if (Str.Len(ist.Operand2) > 0)
                    K = ParseBracingOperandAsKind(cm, ist.Operand2,
                        AssertionsNodeAnnotations.KindVariableDeclarations.Get(inv));
                else
                    K = Specifications.ToKind(cm, V);
                if (KindsBehaviour.UsesBlockValues(km, K))
                {
                    if (CodeBlocks.InsideALoopBody(cm) != 0)
                    {
                        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.CopypvHl));
                        EmitCode.Down(cm);
                        var lvarS = LocalVariables.Declare(cm, lvar);
                        EmitCode.ValSymbol(cm, KValue, lvarS);
                        DefaultValues.Val(cm, K, Node.GetText(V), "value");
                        EmitCode.Up(cm);
                    }
                }
                else
                {
                    int rv;
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    var lvarS = LocalVariables.Declare(cm, lvar);
                    EmitCode.RefSymbol(cm, KValue, lvarS);
                    rv = DefaultValues.ValAllowingNothing(cm, K, Node.GetText(V), "value");
                    EmitCode.Up(cm);
                    if (rv == 0)
                    {
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        CoreProblems.QuoteKind(cm, 2, K);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_NoNaturalDefault", W_, 1248));
                        PM.IssueProblemSegment(pm,
                            "To achieve %1, we'd need to be able to store a default value of " +
                            "the kind '%2', but there's no natural choice for this.");
                        PM.IssueProblemEnd(pm);
                    }
                }
                return;
            }
            if (C == InterSchemas.MatchRightRelationDomainIsinc)
            {
                var X = ParseBracingOperandAsKind(cm, ist.Operand, AssertionsNodeAnnotations.KindVariableDeclarations.Get(inv));
                var R = ParseBracingOperandAsIdentifier(cm, ist.Operand2, idb, tokens, myVars);
                var KR = Specifications.ToKind(cm, R);
                if (QKinds.GetConstruct(KR) == km.ConRelation)
                {
                    QKinds.BinaryConstructionMaterial(KR, out _, out var K);
                    MatchRelationDomain(X, KR, K);
                }
                return;
            }
            if (C == InterSchemas.MatchLeftRelationDomainIsinc)
            {
                var X = ParseBracingOperandAsKind(cm, ist.Operand, AssertionsNodeAnnotations.KindVariableDeclarations.Get(inv));
                var R = ParseBracingOperandAsIdentifier(cm, ist.Operand2, idb, tokens, myVars);
                var KR = Specifications.ToKind(cm, R);
                if (QKinds.GetConstruct(KR) == km.ConRelation)
                {
                    QKinds.BinaryConstructionMaterial(KR, out var K, out _);
                    MatchRelationDomain(X, KR, K);
                }
                return;
            }
            if (C == InterSchemas.MatchesDescriptionIsinc)
            {
                var toMatch = ParseBracingOperandAsIdentifier(cm, ist.Operand2, idb, tokens, myVars);
                var toTest = ParseBracingOperandAsIdentifier(cm, ist.Operand, idb, tokens, myVars);
                if (toTest is null || toMatch is null)
                {
                    PM.QuoteStream(pm, 4, ist.Operand);
                    PM.QuoteStream(pm, 5, ist.Operand2);
                    CoreStandardProblems.InlineProblem(cm, new Sigil("PM_InlineMatchesDescription", W_, 1419), idb,
                        ist.Owner!.ParentSchema!.ConvertedFrom,
                        "The command {-matches-description:...}, which asks to test whether " +
                        "'%5' is a valid description for '%4', has gone wrong: I couldn't " +
                        "work those out.");
                }
                else
                {
                    CompilePropositions.ToTestIfMatches(cm, toTest, toMatch);
                }
                return;
            }
            if (C == InterSchemas.NowMatchesDescriptionIsinc)
            {
                var toTest = ParseBracingOperandAsIdentifier(cm, ist.Operand, idb, tokens, myVars);
                var toMatch = ParseBracingOperandAsIdentifier(cm, ist.Operand2, idb, tokens, myVars);
                if (toTest is null || toMatch is null)
                {
                    PM.QuoteStream(pm, 4, ist.Operand);
                    PM.QuoteStream(pm, 5, ist.Operand2);
                    CoreStandardProblems.InlineProblem(cm, new Sigil("PM_InlineNowMatchesDescription", W_, 1440),
                        idb, ist.Owner!.ParentSchema!.ConvertedFrom,
                        "The command {-now-matches-description:...}, which asks to change '%4' so " +
                        "that '%5' becomes a valid description of it, has gone wrong: I couldn't " +
                        "work those out.");
                }
                else
                {
                    var prop = SentencePropositions.FromSpec(cm.Calculus, toMatch);
                    CompilePropositions.ToMakeTrueAbout(cm, prop, toTest);
                }
                return;
            }
            if (C == InterSchemas.ArithmeticOperationIsinc)
            {
                var op = IDTypeData.ArithmeticOperation(cm, idb);
                var binary = !KindsDimensions.ArithmeticOpIsUnary(op);
                ParseNode? X, Y = null;
                Kind? KX, KY = null;
                X = ParseBracingOperandAsIdentifier(cm, ist.Operand, idb, tokens, myVars);
                KX = Specifications.ToKind(cm, X);
                if (binary)
                {
                    Y = ParseBracingOperandAsIdentifier(cm, ist.Operand2, idb, tokens, myVars);
                    KY = Specifications.ToKind(cm, Y);
                }
                CompileArithmetic.PerformArithmeticEmit(cm, op, null, X, null, KX, Y, null, KY);
                return;
            }
            if (C == InterSchemas.SayIsinc)
            {
                ExpandSay();
                return;
            }
            if (C == InterSchemas.ShowMeIsinc)
            {
                var toShow = ParseBracingOperandAsIdentifier(cm, ist.Operand, idb, tokens, myVars);
                if (toShow is null)
                {
                    InlineNoSuchProblem();
                    return;
                }
                EmitCode.Inv(cm, Primitives.IfdebugBip);
                EmitCode.Down(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitShowme(cm, toShow);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                return;
            }
            // Expand a bracing containing a miscellaneous command
            if (C == InterSchemas.SegmentCountIsinc)
            {
                EmitCode.ValNumber(cm, unchecked((uint)Annotations.ReadInt(inv, CoreModule.SspSegmentCountAnnot)));
                return;
            }
            if (C == InterSchemas.FinalSegmentMarkerIsinc)
            {
                if (Annotations.ReadInt(inv, CoreModule.SspClosingSegmentWnAnnot) == 0)
                {
                    EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, RuntimeModule.NullHl));
                }
                else
                {
                    var T = Str.New();
                    f.WriteTo(T, "%~W", Wordings.OneWord(
                        Annotations.ReadInt(inv, CoreModule.SspClosingSegmentWnAnnot)));
                    var TS = IdentifierFinders.Find(Emit.Tree(cm), T,
                        IdentifierFinders.CommonNamesOnly());
                    EmitCode.ValSymbol(cm, KValue, TS);
                }
                return;
            }
            if (C == InterSchemas.ListTogetherIsinc)
            {
                if (ist.InlineSubcommand == InterSchemas.UnarticledIsinsc)
                {
                    var iname = GroupTogether.New(cm, 0);
                    EmitCode.ValIname(cm, KValue, iname);
                }
                else if (ist.InlineSubcommand == InterSchemas.ArticledIsinsc)
                {
                    var iname = GroupTogether.New(cm, 1);
                    EmitCode.ValIname(cm, KValue, iname);
                }
                else CoreStandardProblems.InlineProblem(cm, new Sigil("PM_InlineListTogether", W_, 1619),
                    idb, ist.Owner!.ParentSchema!.ConvertedFrom,
                    "The only legal forms here are {-list-together:articled} and " +
                    "{-list-together:unarticled}.");
                return;
            }
            if (C == InterSchemas.RescaleIsinc)
            {
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_RescaleWithdrawn", W_, 1630));
                PM.IssueProblemSegment(pm,
                    "I attempted to compile %1 using its inline definition, " +
                    "but this contained the invalid annotation '{-rescale:...}', " +
                    "which has been withdrawn.");
                PM.IssueProblemEnd(pm);
                return;
            }
        }

        var BRW = cm.Words.Feeds.FeedText(ist.Bracing);
        // Expand a bracing for a token or phrase option
        cm.Assertions.PhodBeingParsed = idb.TypeData.OptionsData;
        cm.Assertions.IdbBeingParsed = idb;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Imperative.Nonterminals.InlineBracingSourceText, BRW) != 0)
        {
            var result = cm.Words.Nonterminals.MostRecentResult;
            switch (result)
            {
                case ImperativeModule.OptsInsub:
                    {
                        var currentOpts = Invocations.GetPhraseOptionsBitmap(cm, inv);
                        EmitCode.ValNumber(cm, unchecked((uint)currentOpts));
                        break;
                    }
                case ImperativeModule.LocalInsub:
                    {
                        var lvar = (LocalVariable?)cm.Words.Nonterminals.MostRecentResultP;
                        var tok = LocalVariables.GetParameterNumber(cm, lvar);
                        if (tok >= 0)
                        {
                            if (!ExpandTokenName(tok)) return;
                        }
                        break;
                    }
                default:
                    {
                        var thisOpt = -result;
                        var currentOpts = Invocations.GetPhraseOptionsBitmap(cm, inv);
                        if ((currentOpts & thisOpt) != 0)
                            EmitCode.ValNumber(cm, 1);
                        else
                            EmitCode.ValNumber(cm, 0);
                        break;
                    }
            }
        }
        return;

        Kind? OperandKind() =>
            ParseBracingOperandAsKind(cm, ist.Operand, AssertionsNodeAnnotations.KindVariableDeclarations.Get(inv));

        // Issue an inline no-such-kind problem
        void InlineNewProblem()
        {
            CoreStandardProblems.InlineProblem(cm, new Sigil("PM_InlineNew", W_, 903), idb,
                ist.Owner!.ParentSchema!.ConvertedFrom,
                "I don't know any kind called '%4'.");
        }

        // Issue a no-such-local problem message
        void InlineNoSuchProblem()
        {
            PM.QuoteStream(pm, 4, ist.Operand);
            CoreStandardProblems.InlineProblem(cm, new Sigil("PM_InlineNoSuch", W_, 1757), idb,
                ist.Owner!.ParentSchema!.ConvertedFrom,
                "I don't know any local variable called '%4'.");
        }

        // Check that the relation domains match
        void MatchRelationDomain(Kind? X, Kind? KR, Kind? K)
        {
            if (!QKinds.ConformsTo(km, K, X))
            {
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteKind(cm, 2, X);
                CoreProblems.QuoteKind(cm, 3, KR);
                CoreProblems.QuoteKind(cm, 4, K);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_RelationDomainWrongKind", W_, 1398));
                PM.IssueProblemSegment(pm,
                    "You wrote %1, but the kinds here do not quite match: what we " +
                    "have is %3, and %4 is not necessarily %2.");
                PM.IssueProblemEnd(pm);
            }
        }

        // Expand an entirely internal-made definition
        void ExpandPrimitiveDefinition()
        {
            switch (ist.InlineSubcommand)
            {
                case InterSchemas.RepeatThroughIsinsc:
                    CompileLoops.ThroughMatches(cm, tokens.TokenVals[1],
                        Lvalues.GetLocalVariableIfAny(cm, tokens.TokenVals[0]));
                    break;
                case InterSchemas.RepeatThroughListIsinsc:
                    CompileLoops.ThroughList(cm, tokens.TokenVals[1],
                        Lvalues.GetLocalVariableIfAny(cm, tokens.TokenVals[0]));
                    break;
                case InterSchemas.NumberOfIsinsc:
                    CompilePropositions.ToNumberOfMatches(cm, tokens.TokenVals[0]);
                    break;
                case InterSchemas.RandomOfIsinsc:
                    CompilePropositions.ToRandomMatch(cm, tokens.TokenVals[0]);
                    break;
                case InterSchemas.TotalOfIsinsc:
                    CompilePropositions.ToTotalOfMatches(cm,
                        Rvalues.ToProperty(cm, tokens.TokenVals[0]), tokens.TokenVals[1]);
                    break;
                case InterSchemas.ExtremalIsinsc:
                    if (ist.ExtremalPropertySign != ParsingSchemas.MeasureTExactly && ist.ExtremalProperty is not null)
                    {
                        CompilePropositions.ToExtremalMatch(cm, tokens.TokenVals[0],
                            (Property)ist.ExtremalProperty, ist.ExtremalPropertySign);
                    }
                    else
                    {
                        CoreStandardProblems.InlineProblem(cm, new Sigil("PM_InlineExtremal", W_, 1667),
                            idb, ist.Owner!.ParentSchema!.ConvertedFrom,
                            "In the '{-primitive-definition:extremal...}' command, there should " +
                            "be a '<' or '>' sign then the name of a property.");
                    }
                    break;
                case InterSchemas.FunctionApplicationIsinsc:
                    {
                        // Primitive function application
                        var fn = tokens.TokenVals[0];
                        var fnKind = Specifications.ToKind(cm, fn);
                        if (QKinds.GetConstruct(fnKind) != km.ConPhrase)
                        {
                            CoreProblems.QuoteSpec(cm, 4, fn);
                            CoreStandardProblems.InlineProblem(cm, new Sigil("PM_InlineFunctionApplication", W_, 1715),
                                idb, ist.Owner!.ParentSchema!.ConvertedFrom,
                                "A function application only makes sense if the first token, " +
                                "'%4', is a phrase: here it isn't.");
                            return;
                        }
                        QKinds.BinaryConstructionMaterial(fnKind, out var X, out _);
                        for (var i = 1; i < tokens.TokensCount; i++)
                        {
                            tokens.TokenVals[i - 1] = tokens.TokenVals[i];
                            QKinds.BinaryConstructionMaterial(X, out var head, out var tail);
                            X = tail;
                            tokens.TokenKinds[i - 1] = null;
                            if (KindsBehaviour.UsesBlockValues(km, head) &&
                                KindsBehaviour.Definite(km, head))
                                tokens.TokenKinds[i - 1] = head;
                        }
                        tokens.TokensCount--;
                        CallingFunctions.IndirectFunctionCall(cm, tokens, fn, 1);
                        break;
                    }
                case InterSchemas.DescriptionApplicationIsinsc:
                    {
                        // Primitive description application
                        var fn = tokens.TokenVals[1];
                        tokens.TokenVals[1] = tokens.TokenVals[0];
                        tokens.TokenVals[0] = Rvalues.FromInt(cm, -1, Wordings.EmptyWording);
                        tokens.TokensCount = 2;
                        CallingFunctions.IndirectFunctionCall(cm, tokens, fn, 0);
                        break;
                    }
                case InterSchemas.SolveEquationIsinsc:
                    // Primitive solve equation
                    if (Rvalues.IsCONSTANTOfKind(cm, tokens.TokenVals[1], km.KEquation) != 0)
                    {
                        EquationSolver.CompileSolution(cm, Node.GetText(tokens.TokenVals[0]),
                            Rvalues.ToEquation(cm, tokens.TokenVals[1]));
                    }
                    else
                    {
                        StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_SolvedNameless", W_, 1748),
                            "only specific named equations can be solved",
                            "not equations arrived at by further calculations or choices. (Sorry: " +
                            "but there would be no safe way to determine when an equation could " +
                            "be used, because all equations have differing natures and variables.)");
                    }
                    break;
                case InterSchemas.SwitchIsinsc:
                    break;
                case InterSchemas.BreakIsinsc:
                    CodeBlocks.EmitBreak(cm);
                    break;
                case InterSchemas.VerboseCheckingIsinsc:
                    {
                        var what = WideText.FromString("");
                        if (tokens.TokensCount > 0)
                        {
                            var aspect = tokens.TokenVals[0];
                            if (Wordings.Nonempty(Node.GetText(aspect)))
                            {
                                var aw1 = Wordings.FirstWn(Node.GetText(aspect));
                                cm.Words.Word.Dequote(aw1);
                                what = cm.Words.Lexer.WordText(aw1);
                            }
                        }
                        Dash.TracingPhrases(cm, what);
                        break;
                    }
                default:
                    PM.QuoteStream(pm, 4, ist.Operand);
                    CoreStandardProblems.InlineProblem(cm, new Sigil("PM_InlinePrimitive", W_, 1702), idb,
                        ist.Owner!.ParentSchema!.ConvertedFrom,
                        "I don't know any primitive definition called '%4'.");
                    break;
            }
        }

        // Inline command "copy"
        void ExpandCopy()
        {
            var copyForm = 0;
            ParseNode? from = null, to;
            {
                // Find what we are copying from, to and how
                var fromP = Str.New();
                var c = Str.GetFirstChar(ist.Operand2);
                if (c == '+') { copyForm = 1; Str.CopyTail(fromP, ist.Operand2, 1); }
                else if (c == '-') { copyForm = -1; Str.CopyTail(fromP, ist.Operand2, 1); }
                else Str.Copy(fromP, ist.Operand2);
                if (Str.Len(fromP) == 0 && copyForm != 0)
                    from = Rvalues.FromInt(cm, 1, Wordings.EmptyWording);
                else if (Str.Len(fromP) > 0)
                    from = ParseBracingOperandAsIdentifier(cm, fromP, idb, tokens, myVars);
                to = ParseBracingOperandAsIdentifier(cm, ist.Operand, idb, tokens, myVars);
                if (to is null || from is null)
                {
                    PM.QuoteStream(pm, 4, ist.Operand);
                    PM.QuoteStream(pm, 5, ist.Operand2);
                    CoreStandardProblems.InlineProblem(cm, new Sigil("PM_InlineCopy", W_, 1329), idb,
                        ist.Owner!.ParentSchema!.ConvertedFrom,
                        "The command to {-copy:...}, which asks to copy '%5' into '%4', has " +
                        "gone wrong: I couldn't work those out.");
                    return;
                }
            }
            {
                // Check that we're not copying to something the user isn't allowed to change
                var nlv = Lvalues.GetNonlocalVariableIfAny(cm, to);
                if (nlv is not null && NonlocalVariables.MustBeConstant(cm, nlv) != 0) return;
                if (nlv is not null) NonlocalVariables.WarnAboutChange(cm, nlv);
                var lvar = Lvalues.GetLocalVariableIfAny(cm, to);
                if (lvar is not null && LocalVariables.Protected(cm, lvar) != 0) return;
            }
            var pt1 = Terms.NewConstant(to);
            var pt2 = Terms.NewConstant(from);
            var K1 = Specifications.ToKind(cm, to);
            var K2 = Specifications.ToKind(cm, from);
            var storageClass = Lvalues.GetStorageForm(cm, to);
            if (copyForm != 0)
            {
                // Check that increments and decrements make sense
                if (!KindsBehaviour.IsQuasinumerical(km, K1))
                {
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteKind(cm, 2, K1);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_CantIncrementKind", W_, 1355));
                    PM.IssueProblemSegment(pm,
                        "To achieve %1, we'd need to be able to add or subtract 1 from a value of " +
                        "the kind '%2', but there's no good way to do this.");
                    PM.IssueProblemEnd(pm);
                    return;
                }
            }
            var prototype = Str.New();
            CompileLvalues.InterpretStore(cm, prototype, storageClass, K1, K2, copyForm);
            var sch = Quiddity.Calculus.Schemas.New(cm.Calculus, "%S;", prototype);
            f.LogIf(km.KindCheckingDA, "Inline copy: %S\n", prototype);
            CompileSchemas.FromTermsInValContext(cm, sch, ref pt1, ref pt2);
        }

        // Inline command "say"
        void ExpandSay()
        {
            var toSay = ParseBracingOperandAsIdentifier(cm, ist.Operand, idb, tokens, myVars);
            if (toSay is null)
            {
                InlineNoSuchProblem();
                return;
            }
            var K = ParseBracingOperandAsKind(cm, ist.Operand2,
                AssertionsNodeAnnotations.KindVariableDeclarations.Get(inv));
            if (QKinds.Eq(K, km.KText))
            {
                // Inline say text
                var SW = Node.GetText(toSay);
                if (Rvalues.IsCONSTANTOfKind(cm, toSay, km.KText) != 0 &&
                    Wordings.Length(SW) == 1 &&
                    cm.Words.Vocabulary.TestFlags(Wordings.FirstWn(SW), Vocabulary.TextWithSubsMC) == 0)
                {
                    EmitCode.Inv(cm, Primitives.PrintBip);
                    EmitCode.Down(cm);
                    var T = Str.New();
                    TranscodeText.FromWideStringForEmission(cm, T,
                        cm.Words.Lexer.WordText(Wordings.FirstWn(SW)));
                    EmitCode.ValText(cm, T);
                    EmitCode.Up(cm);
                }
                else
                {
                    var K2 = Specifications.ToKind(cm, toSay);
                    EmitCode.Call(cm, RTKindConstructors.PrintingFnIname(cm, K2));
                    EmitCode.Down(cm);
                    CompileValues.ToCodeValOfKind(cm, toSay, K2);
                    EmitCode.Up(cm);
                }
                return;
            }
            if (QKinds.Eq(K, km.KNumber))
            {
                // Inline say number
                EmitCode.Inv(cm, Primitives.PrintnumberBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefIname(cm, km.KNumber, Hierarchy.Find(cm, KitHierarchy.Say_NHl));
                CompileValues.ToCodeValOfKind(cm, toSay, null);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                return;
            }
            if (QKinds.Eq(K, km.KUnicodeCharacter))
            {
                // Inline say unicode character
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefIname(cm, km.KNumber, Hierarchy.Find(cm, KitHierarchy.UnicodeTempHl));
                CompileValues.ToCodeValOfKind(cm, toSay, null);
                EmitCode.Up(cm);
                if (TargetVMs.Is16Bit(Task.Vm(cm)))
                {
                    Produce.InvAssembly(Emit.Tree(cm), Str.Literal("@print_unicode"));
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, km.KNumber, Hierarchy.Find(cm, KitHierarchy.UnicodeTempHl));
                    EmitCode.Up(cm);
                }
                else
                {
                    Produce.InvAssembly(Emit.Tree(cm), Str.Literal("@streamunichar"));
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, km.KNumber, Hierarchy.Find(cm, KitHierarchy.UnicodeTempHl));
                    EmitCode.Up(cm);
                }
                return;
            }
            if (K is not null)
            {
                EmitCode.Call(cm, RTKindConstructors.PrintingFnIname(cm, K));
                EmitCode.Down(cm);
                CompileValues.ToCodeValOfKind(cm, toSay, K);
                EmitCode.Up(cm);
            }
            else InlineNewProblem();
        }

        // Expand a bracing containing a token name; false if upstream returns at once
        bool ExpandTokenName(int tok)
        {
            var supplied = tokens.TokenVals[tok];
            var byValueNotReference = true;
            var requireToBeLvalue = false;

            // Take account of any annotation to the inline token
            var validAnnotation = false;
            var C2 = ist.InlineCommand;
            if (C2 == InterSchemas.ByReferenceIsinc)
            {
                byValueNotReference = false;
                validAnnotation = true;
            }
            if (C2 == InterSchemas.ByReferenceBlankOutIsinc)
            {
                CompileLvalues.CompileTableReference(cm, VH, supplied, 0, 1, 0);
                return false;
            }
            if (C2 == InterSchemas.ReferenceExistsIsinc)
            {
                CompileLvalues.CompileTableReference(cm, VH, supplied, 1, 0, 0);
                return false;
            }
            if (C2 == InterSchemas.LvalueByReferenceIsinc)
            {
                byValueNotReference = false;
                validAnnotation = true;
                requireToBeLvalue = true;
            }
            if (C2 == InterSchemas.ByValueIsinc)
            {
                byValueNotReference = true;
                validAnnotation = true;
            }
            if (C2 == InterSchemas.MakeTrueIsinc)
            {
                var XW = Node.GetText(supplied);
                CompileBlocksAndLines.CompileANow(cm, XW);
                return false;
            }
            if (C2 == InterSchemas.BoxQuotationTextIsinc)
            {
                if (Rvalues.IsCONSTANTOfKind(cm, supplied, km.KText) == 0)
                {
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteSpec(cm, 2, supplied);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_Misboxed", W_, 470));
                    PM.IssueProblemSegment(pm,
                        "I attempted to compile %1, but the text '%2' supplied to be a boxed " +
                        "quotation wasn't a constant piece of text in double-quotes. I'm afraid " +
                        "that's the only sort of text allowed here.");
                    PM.IssueProblemEnd(pm);
                    return false;
                }
                else
                {
                    var bqVH = Holsters.New(Holsters.InterValVhmode);
                    BoxQuotations.New(cm, bqVH, Node.GetText(supplied));
                    Holsters.UnholsterToCodeVal(Emit.Tree(cm), bqVH);
                    return false;
                }
            }
            if (C2 == InterSchemas.TryActionIsinc)
            {
                if (Rvalues.IsCONSTANTOfKind(cm, supplied, cm.If.KStoredAction) != 0)
                {
                    var ea = AssertionsNodeAnnotations.ConstantExplicitAction.Get(supplied);
                    CompileTryAction(cm, ea, 0);
                }
                else
                {
                    EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.StoredActionTyTryHl));
                    EmitCode.Down(cm);
                    CompileValues.ToCodeValOfKind(cm, supplied, cm.If.KStoredAction);
                    EmitCode.Up(cm);
                }
                return false;
            }
            if (C2 == InterSchemas.TryActionSilentlyIsinc)
            {
                if (Rvalues.IsCONSTANTOfKind(cm, supplied, cm.If.KStoredAction) != 0)
                {
                    var ea = AssertionsNodeAnnotations.ConstantExplicitAction.Get(supplied);
                    CompileTryAction(cm, ea, 1);
                }
                else
                {
                    EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.StoredActionTyTryHl));
                    EmitCode.Down(cm);
                    CompileValues.ToCodeValOfKind(cm, supplied, cm.If.KStoredAction);
                    EmitCode.ValTrue(cm);
                    EmitCode.Up(cm);
                }
                return false;
            }
            if (C2 == InterSchemas.ReturnValueIsinc)
            {
                ReturnValue(false);
                return false;
            }
            if (C2 == InterSchemas.ReturnValueFromRuleIsinc)
            {
                ReturnValue(true);
                return false;
            }
            if (C2 == InterSchemas.PropertyHoldsBlockValueIsinc)
            {
                var prn = Rvalues.ToProperty(cm, supplied);
                if (prn is null || Properties.IsEitherOr(cm, prn) != 0)
                {
                    EmitCode.ValFalse(cm);
                }
                else
                {
                    var K = ValueProperties.Kind(cm, prn);
                    if (KindsBehaviour.UsesBlockValues(km, K))
                        EmitCode.ValTrue(cm);
                    else
                        EmitCode.ValFalse(cm);
                }
                return false;
            }
            if (C2 == InterSchemas.MarkEventUsedIsinc)
            {
                PluginCalls.NonstandardInlineAnnotation(cm, ist.InlineCommand, supplied);
                validAnnotation = true;
            }
            if (C2 == InterSchemas.RtpCodeIsinc)
            {
                ExpandRtp(true);
                return false;
            }
            if (C2 == InterSchemas.RtpLocationIsinc)
            {
                ExpandRtp(false);
                return false;
            }
            if (C2 != InterSchemas.NoIsinc && !validAnnotation)
            {
                // Throw a problem message for an invalid inline annotation
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                PM.QuoteStream(pm, 2, ist.Command);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_BadInlineTag", W_, 721));
                PM.IssueProblemSegment(pm,
                    "I attempted to compile %1 using its inline definition, but this contained the " +
                    "invalid annotation '%2'.");
                PM.IssueProblemEnd(pm);
                return false;
            }

            // Work out values for the kind variables in this context
            var kindVarsInline = new Kind?[27];
            kindVarsInline[0] = null;
            for (var i = 1; i <= 26; i++) kindVarsInline[i] = Frames.GetKindVariable(cm, i);
            var kvd = AssertionsNodeAnnotations.KindVariableDeclarations.Get(inv);
            for (; kvd is not null; kvd = kvd.Next) kindVarsInline[kvd.KvNumber] = kvd.KvValue;
            var saved = Frames.TemporarilySetKvs(cm, kindVarsInline);
            var changed = false;
            var kindRequired =
                QKinds.Substitute(km, IDTypeData.TokenKind(cm, idb.TypeData, tok),
                    kindVarsInline, ref changed, false);
            // If the token has to be an lvalue, reject it if it isn't
            if (requireToBeLvalue)
            {
                var nlv = Lvalues.GetNonlocalVariableIfAny(cm, supplied);
                if ((nlv is not null && NonlocalVariables.IsConstant(cm, nlv) != 0) ||
                    Lvalues.IsLvalue(cm, supplied) == 0)
                {
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    if (nlv is not null) PM.QuoteWording(pm, 2, nlv.Name);
                    else CoreProblems.QuoteSpec(cm, 2, supplied);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_NotAnLvalue", W_, 360));
                    PM.IssueProblemSegment(pm,
                        "You wrote %1, but that seems to mean changing '%2', which is a constant " +
                        "and can't be altered.");
                    PM.IssueProblemEnd(pm);
                }
            }
            // Compile the token value
            f.LogIf(km.MatchingDA, "Expanding $P into '%W' with %d, %u%s%s\n",
                supplied, BRW, tok, kindRequired,
                changed ? " (after kind substitution)" : "",
                byValueNotReference ? " (by value)" : " (by reference)");
            if (byValueNotReference)
                CompileValues.ToFreshCodeValOfKind(cm, supplied, kindRequired);
            else
                CompileValues.ToCodeValOfKind(cm, supplied, kindRequired);
            Frames.TemporarilySetKvs(cm, saved);
            return true;

            // Inline annotations "return-value" and "return-value-from-rule"
            void ReturnValue(bool returningFromRule)
            {
                Kind? kindNeeded;
                if (returningFromRule) kindNeeded = Rulebooks.KindFromContext(cm);
                else kindNeeded = Frames.GetKindReturned(cm);
                var kindSupplied = Specifications.ToKind(cm, supplied);
                var currentIdb = ImperativeFunctions.DefnBeingCompiled(cm);
                var mor = IDTypeData.GetMor(cm, currentIdb!.TypeData);
                var allowMe = QKinds.AlwaysMatch;
                if (kindNeeded is not null && !QKinds.Eq(kindNeeded, km.KNil) &&
                    !QKinds.Eq(kindNeeded, km.KVoid))
                    allowMe = QKinds.Compatible(km, kindSupplied, kindNeeded);
                else if (mor == AssertionsModule.DecidesConditionMor && QKinds.Eq(kindSupplied, km.KTruthState))
                    allowMe = QKinds.AlwaysMatch;
                else
                {
                    // Issue a problem for returning a value when none was asked
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteKindOf(cm, 2, supplied);
                    if (returningFromRule)
                    {
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_RuleNotAllowedOutcome", W_, 545));
                        PM.IssueProblemSegment(pm,
                            "You wrote %1 as something to be a successful outcome of a rule, which " +
                            "has the kind %2; but this is not a rule which is allowed to have a value " +
                            "as its outcome.");
                        PM.IssueProblemEnd(pm);
                    }
                    else
                    {
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_RedundantReturnKOV", W_, 552));
                        PM.IssueProblemSegment(pm,
                            "You wrote %1 as the outcome of a phrase, %2, but in the definition of " +
                            "something which was not a phrase to decide a value.");
                        PM.IssueProblemEnd(pm);
                    }
                }
                if (allowMe == QKinds.AlwaysMatch)
                {
                    CompileValues.ToFreshCodeValOfKind(cm, supplied, kindNeeded);
                }
                else if (allowMe == QKinds.SometimesMatch && KindsBehaviour.IsObject(km, kindNeeded))
                {
                    EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.CheckkindreturnedHl));
                    EmitCode.Down(cm);
                    CompileValues.ToFreshCodeValOfKind(cm, supplied, kindNeeded);
                    EmitCode.ValIname(cm, KValue, RTKindDeclarations.Iname(cm, kindNeeded));
                    EmitCode.Up(cm);
                }
                else
                {
                    // Issue a problem for returning a value of the wrong kind
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteKind(cm, 2, kindSupplied);
                    CoreProblems.QuoteKind(cm, 3, kindNeeded);
                    if (returningFromRule)
                    {
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_RuleOutcomeWrongKind", W_, 564));
                        PM.IssueProblemSegment(pm,
                            "You wrote %1 as the outcome of a rule which produces a value, but this " +
                            "was the wrong kind of value: %2 rather than %3.");
                        PM.IssueProblemEnd(pm);
                    }
                    else
                    {
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_ReturnWrongKind", W_, 570));
                        PM.IssueProblemSegment(pm,
                            "You wrote %1 as the outcome of a phrase to decide a value, but this was " +
                            "the wrong kind of value: %2 rather than %3.");
                        PM.IssueProblemEnd(pm);
                    }
                }
            }

            // Inline annotations "rtp-code" and "rtp-location"
            void ExpandRtp(bool code)
            {
                if (Rvalues.IsCONSTANTOfKind(cm, supplied, km.KText) == 0)
                {
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteSpec(cm, 2, supplied);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_NonConstantRTPCode", W_, 690));
                    PM.IssueProblemSegment(pm,
                        "In %1, a run-time problem must be identified by a literal code in double-quotation " +
                        "marks: other forms of text, such as '%2', do not count.");
                    PM.IssueProblemEnd(pm);
                    return;
                }
                var SW = Node.GetText(supplied);
                if (Wordings.Length(SW) == 1)
                {
                    var w1 = Wordings.FirstWn(SW);
                    var E = Quiddity.Supervisor.Extensions.CorrespondingTo(cm.Words.Lexer.FileOfOrigin(w1));
                    if (E is null || E.AsCopy.LocationIfPath is null)
                    {
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        CoreProblems.QuoteSpec(cm, 2, supplied);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_RTPOnlyInExtensions", W_, 710));
                        PM.IssueProblemSegment(pm,
                            "You wrote %1, but run-time problems can only be issued from extensions which " +
                            "are stored in directory form, not from the main source text of a project or " +
                            "from an extension stored in a single .i7x file.");
                        PM.IssueProblemEnd(pm);
                        return;
                    }
                    var pcode = Str.New();
                    foreach (var ch in cm.Words.Lexer.WordText(w1).AsSpan())
                    {
                        if (ch == 0) break;
                        if (ch != '"') Streams.PutC(ch, pcode);
                    }
                    if (code) EmitCode.ValText(cm, pcode);
                    var P = Pathnames.Down(E.AsCopy.LocationIfPath, Str.Literal("RTPs"));
                    f.WriteTo(pcode, ".md");
                    var F = Filenames.In(P, pcode);
                    if (!TextFiles.Exists(cm.Foundation, F))
                    {
                        f.Log("Looked for RTP text at: %f\n", F);
                        UnrecognisedRTPCode();
                        return;
                    }
                    if (!code)
                    {
                        Str.Clear(pcode);
                        CompletionModule.WriteRTPPath(cm, pcode, P);
                        EmitCode.ValText(cm, pcode);
                    }
                }
                else
                {
                    UnrecognisedRTPCode();
                }
            }

            void UnrecognisedRTPCode()
            {
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteSpec(cm, 2, supplied);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_UnrecognisedRTPCode", W_, 700));
                PM.IssueProblemSegment(pm,
                    "In %1, a run-time problem must be identified by a literal code in double-quotation " +
                    "marks: but '%2' does not seem to be one of the RTPs for the current extension.");
                PM.IssueProblemEnd(pm);
            }
        }
    }

    public static void CompileTryAction(CompilerModule cm, ExplicitAction? ea, int silently)
    {
        var KValue = cm.Kinds.KValue;
        if (silently != 0)
        {
            EmitCode.Inv(cm, Primitives.PushBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.KeepSilentHl));
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.KeepSilentHl));
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.PushBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.Say_PHl));
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.PushBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.Say_PcHl));
            EmitCode.Up(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ClearparagraphingHl));
            EmitCode.Down(cm);
            EmitCode.ValTrue(cm);
            EmitCode.Up(cm);
        }
        CompileRvalues.CompileExplicitAction(cm, ea, 0);
        if (silently != 0)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.DivideparagraphpointHl));
            EmitCode.Inv(cm, Primitives.PullBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.Say_PcHl));
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.PullBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.Say_PHl));
            EmitCode.Up(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.AdjustparagraphpointHl));
            EmitCode.Inv(cm, Primitives.PullBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.KeepSilentHl));
            EmitCode.Up(cm);
        }
    }

    /// <summary>
    /// <paramref name="myVars"/> is the array of the ten "my" variables, upstream's
    /// <c>local_variable **my_vars</c>.
    /// </summary>
    public static ParseNode? ParseBracingOperandAsIdentifier(CompilerModule cm, TextStream? operand, IdBody? idb,
        TokensPacket? tokens, LocalVariable?[] myVars)
    {
        LocalVariable? lvar;
        if (Str.GetAt(operand, 1) == 0 &&
            Str.GetAt(operand, 0) >= '0' && Str.GetAt(operand, 0) <= '9')
            lvar = myVars[Str.GetAt(operand, 0) - '0'];
        else
        {
            var LW = cm.Words.Feeds.FeedText(operand);
            lvar = LocalVariables.Parse(cm, idb!.CompilationData.IdStackFrame, LW);
            if (lvar is not null)
            {
                var tok = LocalVariables.GetParameterNumber(cm, lvar);
                if (tok >= 0) return tokens!.TokenVals[tok];
            }
            lvar = LocalVariables.FindInternal(cm, operand);
        }
        if (lvar is not null) return Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, lvar);
        return null;
    }

    public static Kind? ParseBracingOperandAsKind(CompilerModule cm, TextStream? operand, KindVariableDeclaration? kvd)
    {
        if (Str.EqWideString(operand, "return-kind"))
            return Frames.GetKindReturned(cm);
        if (Str.EqWideString(operand, "rule-return-kind"))
            return Rulebooks.KindFromContext(cm);
        var kindVarsInline = new Kind?[27];
        for (var i = 0; i < 27; i++) kindVarsInline[i] = null;
        for (; kvd is not null; kvd = kvd.Next) kindVarsInline[kvd.KvNumber] = kvd.KvValue;
        var saved = Frames.TemporarilySetKvs(cm, kindVarsInline);
        var KW = cm.Words.Feeds.FeedText(operand);
        ParseNode? spec = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, KW) != 0)
            spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        Frames.TemporarilySetKvs(cm, saved);
        var K = Specifications.ToKind(cm, spec);
        return K;
    }

    public static void FromSourceText(CompilerModule cm, ValueHolster? VH, TextStream? p, object? opaqueState, int primCat) =>
        EvalBracketPlus(cm, VH, cm.Words.Feeds.FeedText(p), primCat);

    // Issue a warning that the bracket-plus notation is being phased out
    private static void WarnBracketPlus(CompilerModule cm, Wording LW)
    {
        var pm = cm.Problems;
        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        PM.QuoteWording(pm, 2, LW);
        StandardProblems.HandmadeWarning(pm, Task.SyntaxTree(cm), new Sigil("WM_BracketPlus", W_, 2003));
        PM.IssueProblemSegment(pm,
            "This project uses the '(+', ..., '+)' notation to write Inform source " +
            "text inside of Inform 6 material itself in '(-', ..., '-)' markers. " +
            "(Specifically, '(+ %2 +)' is needed when compiling %1.) " +
            "This feature is being phased out, and will not work in future releases.");
        PM.IssueWarningEnd(pm);
    }

    public static void EvalBracketPlus(CompilerModule cm, ValueHolster? VH, Wording LW, int primCat)
    {
        var f = cm.Foundation;
        var preform = cm.Words.Preform;
        var nts = cm.Words.Nonterminals;
        WarnBracketPlus(cm, LW);
        if (preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.PropertyName, LW) != 0)
        {
            EvalToIname(cm, RTProperties.Iname(cm, (Property?)nts.MostRecentResultP), primCat);
            return;
        }
        if (preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, LW) != 0)
        {
            var K = (Kind?)nts.MostRecentResultP;
            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
            {
                EvalToIname(cm, RTKindDeclarations.Iname(cm, K), primCat);
                return;
            }
        }
        if (preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.InstanceOfObject, LW) != 0)
        {
            var I = (Instance?)nts.MostRecentResultP;
            EvalToIname(cm, RTInstances.ValueIname(cm, I), primCat);
            return;
        }
        var adj = Adjectives.Parse(cm.Linguistics, LW);
        if (adj is not null)
        {
            var iname = RTAdjectives.GuessATestFunction(cm, adj);
            if (iname is not null)
                EvalToIname(cm, iname, primCat);
            else
                StandardProblems.UnlocatedProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("BelievedImpossible", W_, 1892),
                    "You tried to use '(+' and '+)' to expand to the Inter function " +
                    "defining an adjective, but it was an adjective with no definition.");
            return;
        }
        var nlv = NonlocalVariables.ParseGlobal(cm, LW);
        if (nlv is not null)
        {
            EvalToIname(cm, RTVariables.Iname(cm, nlv), primCat);
            return;
        }
        if (primCat == Primitives.RefPrimCat)
        {
            StandardProblems.UnlocatedProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("BelievedImpossible", W_, 1904),
                "You tried to use '(+' and '+)' to store or modify something which " +
                "I'm unable to alter using code written this way.");
            return;
        }
        ParseNode? spec;
        {
            // Parse the bracket-plus text as a value
            var initialProblemCount = f.Errors.ProblemCount;
            if (preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, LW) != 0)
                spec = (ParseNode?)nts.MostRecentResultP;
            else spec = Specifications.NewUNKNOWN(cm, LW);
            if (initialProblemCount < f.Errors.ProblemCount) return;
            Dash.CheckValue(cm, spec, null);
            if (initialProblemCount < f.Errors.ProblemCount) return;
        }
        CompileValues.ToCodeVal(cm, spec);
    }

    public static void EvalToIname(CompilerModule cm, InterName? iname, int primCat)
    {
        if (primCat == Primitives.RefPrimCat)
            EmitCode.RefIname(cm, cm.Kinds.KValue, iname);
        else
            EmitCode.ValIname(cm, cm.Kinds.KValue, iname);
    }

    public static void EvalBracketPlusToText(CompilerModule cm, TextStream? OUT, Wording LW)
    {
        var f = cm.Foundation;
        var preform = cm.Words.Preform;
        var nts = cm.Words.Nonterminals;
        WarnBracketPlus(cm, LW);
        if (preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.PropertyName, LW) != 0)
        {
            f.WriteTo(OUT, "%n", RTProperties.Iname(cm, (Property?)nts.MostRecentResultP));
            return;
        }
        if (preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.InstanceOfObject, LW) != 0)
        {
            var I = (Instance?)nts.MostRecentResultP;
            f.WriteTo(OUT, "%~I", I);
            return;
        }
        var adj = Adjectives.Parse(cm.Linguistics, LW);
        if (adj is not null)
        {
            var iname = RTAdjectives.GuessATestFunction(cm, adj);
            if (iname is not null)
            {
                f.WriteTo(OUT, "%n", iname);
            }
            else
            {
                StandardProblems.UnlocatedProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("BelievedImpossible", W_, 1944),
                    "You tried to use '(+' and '+)' to expand to the Inter function " +
                    "defining an adjective, but it was an adjective with no definition.");
            }
            return;
        }
        if (preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, LW) != 0)
        {
            var K = (Kind?)nts.MostRecentResultP;
            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
            {
                f.WriteTo(OUT, "%n", RTKindDeclarations.Iname(cm, K));
                return;
            }
        }
        var nlv = NonlocalVariables.ParseGlobal(cm, LW);
        if (nlv is not null)
        {
            Streams.PutC(UrlSymbolChar, OUT);
            InterSymbolsTable.WriteSymbolUrl(OUT,
                InterNames.ToSymbol(RTVariables.Iname(cm, nlv)!));
            Streams.PutC(UrlSymbolChar, OUT);
            return;
        }
        ParseNode? spec;
        {
            // Parse the bracket-plus text as a value
            var initialProblemCount = f.Errors.ProblemCount;
            if (preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, LW) != 0)
                spec = (ParseNode?)nts.MostRecentResultP;
            else spec = Specifications.NewUNKNOWN(cm, LW);
            if (initialProblemCount < f.Errors.ProblemCount) return;
            Dash.CheckValue(cm, spec, null);
            if (initialProblemCount < f.Errors.ProblemCount) return;
        }
        if (Specifications.IsPhrasal(cm, spec) != 0)
        {
            var pm = cm.Problems;
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(pm, 2, LW);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                new Sigil("PM_PhraseInBracketsPlus", W_, 1971));
            PM.IssueProblemSegment(pm,
                "In %1, you tried to use '(+' and '+)' to expand to a value computed by a " +
                "phrase, '%2', but these brackets can only be used with constant values.");
            PM.IssueProblemEnd(pm);
            f.WriteTo(OUT, "0");
            return;
        }
        var val = CompileValues.ToPair(cm, spec);
        if (InterValuePairs.IsSymbolic(val))
        {
            Streams.PutC(UrlSymbolChar, OUT);
            var S = InterValuePairs.ToSymbolIn(val,
                Emit.CurrentEnclosure(cm)!.ActualPackage);
            InterSymbolsTable.WriteSymbolUrl(OUT, S!);
            Streams.PutC(UrlSymbolChar, OUT);
        }
        else
        {
            CodeGen.ValToText(cm.Final, OUT, Emit.At(cm), val, Task.Vm(cm));
        }
    }

    // Upstream's URL_SYMBOL_CHAR, which marks a symbol URL in text.
    private const uint UrlSymbolChar = 0x00A7;

    public static void EmitShowme(CompilerModule cm, ParseNode? spec)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var OUT = Str.New();
        if (Node.Is(spec, (uint)CoreModule.PropertyValueNt))
            spec = Lvalues.UnderlyingProperty(cm, spec);
        var K = Specifications.ToKind(cm, spec);
        if (!Node.Is(spec, (uint)CoreModule.ConstantNt))
            f.WriteTo(OUT, "\"%+W\" = ", Node.GetText(spec));
        f.WriteTo(OUT, "%u: ", K);
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, OUT);
        EmitCode.Up(cm);
        if (QKinds.GetConstruct(K) == km.ConListOf)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ListOfTySayHl));
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, spec);
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.Call(cm, RTKindConstructors.PrintingFnIname(cm, K));
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, spec);
            EmitCode.Up(cm);
        }
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, Str.Literal("\n"));
        EmitCode.Up(cm);
    }
}
