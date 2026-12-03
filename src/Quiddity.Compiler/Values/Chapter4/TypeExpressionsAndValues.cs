// Ported from Inform 7, values module: Chapter 4/Type Expressions and Values.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using LP = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public int LetEquationMode; // let_equation_mode
    public Kind? ProbableNounPhraseContext; // probable_noun_phrase_context
    public VocabularyEntry? PropertyWordToSuppress; // property_word_to_suppress
}

public sealed partial class ValuesNonterminals
{
    private const string TypeExpressionsW = "inform7/values-module/Chapter 4/Type Expressions and Values.w";

    private static int STypeExpressionUncachedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int STypeExpressionUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: xp = Specifications.FromKind(Module!, (Kind?)rp[1]); break;
            case 3:
            case 4:
            case 5:
            case 6:
            case 7:
            case 8:
                x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int SDescriptiveTypeExpressionUncachedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int SDescriptiveTypeExpressionUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SVariableScopeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: xp = Specifications.NewNewVariableLike(Module!, null); break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SVariableContentsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = Specifications.NewNewVariableLike(cm, (Kind?)rp[1]); break;
            case 1:
            case 2:
                // Issue PM_TypeCantVary problem
                LP.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                LP.QuoteWording(cm.Problems, 2, w);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_TypeCantVary", TypeExpressionsW, 126));
                LP.IssueProblemSegment(cm.Problems,
                    "In %1, '%2' is not a kind of value which a variable can safely have, " +
                    "as it cannot ever vary.");
                LP.IssueProblemEnd(cm.Problems);
                xp = Specifications.NewNewVariableLike(cm, cm.Kinds.KObject);
                break;
            case 3:
            case 4:
                // Issue PM_TypeUnmaintainable problem
                LP.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                LP.QuoteWording(cm.Problems, 2, w);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_TypeUnmaintainable", TypeExpressionsW, 136));
                LP.IssueProblemSegment(cm.Problems,
                    "In %1, '%2' is not a kind of value which a variable can safely have, " +
                    "as it cannot be guaranteed that the contents will always meet " +
                    "this criterion.");
                LP.IssueProblemEnd(cm.Problems);
                xp = Specifications.NewNewVariableLike(cm, cm.Kinds.KObject);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int IfLetEquationModeR(Wording w, ref int x, ref object? xp) =>
        Module!.Values.LetEquationMode != 0 ? 1 : 0;

    private int IfPronounPresentR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        if (Frames.IsItsEnabled(cm, Frames.CurrentStackFrame(cm)) != 0) return 1;
        return 0;
    }

    private int IfTableColumnExpectedR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        if (Quiddity.Kinds.Kinds.GetConstruct(cm.Values.ProbableNounPhraseContext) == cm.Kinds.ConTableColumn)
            return 1;
        return 0;
    }

    private int IfPropertyNameExpectedR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        if (Quiddity.Kinds.Kinds.GetConstruct(cm.Values.ProbableNounPhraseContext) == cm.Kinds.ConProperty)
            return 1;
        return 0;
    }

    private int SValueUncachedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = SPType.Val(cm, (ParseNode?)rp[1], w); break;
            case 2: xp = SPType.Val(cm, (ParseNode?)rp[2], w); break;
            case 3: xp = SPType.Val(cm, (ParseNode?)rp[2], w); break;
            case 4: xp = SPType.Val(cm, (ParseNode?)rp[1], w); break;
            case 5: x = r[1]; xp = rp[1]; break;
            case 6:
            case 7:
            case 8:
            case 9:
            case 10:
            case 11:
            case 12:
            case 13:
                xp = SPType.Val(cm, (ParseNode?)rp[1], w); break;
            case 14:
                xp = SPType.Val(cm, SPType.POVal(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]), w);
                break;
            case 15:
                {
                    var lvspec = Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, LocalVariables.ItVariable(cm));
                    var val = SPType.Val(cm, lvspec, Wordings.EmptyWording);
                    xp = SPType.Val(cm, SPType.POVal(cm, (ParseNode?)rp[3], val), w);
                    break;
                }
            case 16:
                {
                    var val = Lvalues.NewLISTENTRY(cm, (ParseNode?)rp[2], (ParseNode?)rp[1]);
                    xp = SPType.Val(cm, val, w);
                    break;
                }
            case 17: xp = SPType.Val(cm, (ParseNode?)rp[1], w); break;
            case 18: xp = SPType.Val(cm, (ParseNode?)rp[1], w); break;
            case 19: xp = SPType.Val(cm, (ParseNode?)rp[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SEquationUsageC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var eqn = Equations.New(cm, Node.GetText((ParseNode?)rp[2]), 1);
                    var eq = Rvalues.FromEquation(cm, eqn);
                    Equations.SetWherewithal(cm, eqn, Node.GetText((ParseNode?)rp[3]));
                    Equations.DeclareLocalVariables(cm, eqn);
                    Equations.Examine(cm, eqn);
                    xp = SPType.Val(cm, eq, w);
                    break;
                }
            case 1:
                {
                    var p = (ParseNode?)rp[1];
                    if (Rvalues.IsCONSTANTOfKind(cm, p, cm.Kinds.KEquation) == 0) return 0;
                    var eq = p;
                    var eqn = Rvalues.ToEquation(cm, eq);
                    EquationSolver.SetUsageNotes(cm, eqn, Node.GetText((ParseNode?)rp[2]));
                    Equations.DeclareLocalVariables(cm, eqn);
                    Equations.Examine(cm, eqn);
                    xp = SPType.Val(cm, eq, w);
                    break;
                }
            case 2:
                {
                    var eqn = Equations.New(cm, Node.GetText((ParseNode?)rp[2]), 1);
                    var eq = Rvalues.FromEquation(cm, eqn);
                    Equations.DeclareLocalVariables(cm, eqn);
                    Equations.Examine(cm, eqn);
                    xp = SPType.Val(cm, eq, w);
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int SVariableC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: x = r[1]; xp = rp[1]; break;
            case 3: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SNonglobalVariableC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = SPType.Val(Module!, (ParseNode?)rp[1], w); break;
            case 2: xp = SPType.Val(Module!, (ParseNode?)rp[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SVariableAsValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: xp = SPType.Val(Module!, (ParseNode?)rp[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SLocalVariableR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var lvar = LocalVariables.Parse(cm, Frames.CurrentStackFrame(cm), w);
        if (lvar is not null)
        {
            var spec = Lvalues.NewLOCALVARIABLE(cm, w, lvar);
            xp = spec;
            return 1;
        }
        return 0;
    }

    private int SStackedVariableR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var phsf = Frames.CurrentStackFrame(cm);
        if (phsf is null) return 0;
        var stv = SharedVariables.ParseFromAccessList(cm, Frames.GetSharedVariableAccessList(cm), w);
        if (stv is not null)
        {
            var spec = Lvalues.NewActualNONLOCALVARIABLE(cm, SharedVariables.GetVariable(cm, stv));
            xp = spec;
            return 1;
        }
        return 0;
    }

    private int SGlobalVariableR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.VariableMc, w);
        if (p is not null)
        {
            xp = p;
            return 1;
        }
        return 0;
    }

    private static int PropertyOfShapeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int SValuePhraseNonOfR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        w = Articles.RemoveThe(cm.Linguistics, w);
        var suppression = cm.Lexicon.WordToSuppressInPhrases;
        if (cm.Words.Preform.ParseNtAgainstWordRange(PropertyOfShape, w) != 0)
        {
            cm.Values.PropertyWordToSuppress ??= PreformUtilities.Word(PropertyOfShape, 0);
            cm.Lexicon.WordToSuppressInPhrases = cm.Values.PropertyWordToSuppress;
        }
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.ValuePhraseMc, w);
        cm.Lexicon.WordToSuppressInPhrases = suppression;
        if (p is not null)
        {
            var spec = Node.NewWithWords(cm.Syntax, (uint)CoreModule.PhraseToDecideValueNt, w);
            SPCond.AddIlist(cm, spec, p);
            xp = spec;
            return 1;
        }
        return 0;
    }

    private int SValuePhraseR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        w = Articles.RemoveThe(cm.Linguistics, w);
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.ValuePhraseMc, w);
        if (p is not null)
        {
            var spec = Node.NewWithWords(cm.Syntax, (uint)CoreModule.PhraseToDecideValueNt, w);
            SPCond.AddIlist(cm, spec, p);
            xp = spec;
            return 1;
        }
        return 0;
    }

    private int STableReferenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var spec = Lvalues.NewTABLEENTRY(cm, w)!;
                    spec.Down = (ParseNode?)rp[1];
                    if (LocalVariables.AreWeUsingTableLookup(cm) == 0 && cm.Problems.ProblemCount == 0)
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            new Sigil("PM_NoRowSelected", TypeExpressionsW, 464),
                            "no row seems to have been chosen at this point",
                            "so it doesn't make sense to talk about the entries " +
                            "within it. (By 'at this point', I mean the point " +
                            "when the table will have to be looked at. This " +
                            "might be at another time altogether if we are " +
                            "storing away instructions for later in a text " +
                            "substitution, e.g., writing 'now the description " +
                            "of the player is \"Thoroughly [vanity entry].\";' " +
                            "- remember that the substitution is acted on " +
                            "when the text is printed, which could be at any " +
                            "time, and no row will be chosen then.)");
                    }
                    xp = spec;
                    break;
                }
            case 1:
                {
                    var spec = Lvalues.NewTABLEENTRY(cm, w)!;
                    spec.Down = SPType.Arg(cm, (ParseNode?)rp[1]);
                    spec.Down!.Next = SPType.Arg(cm, (ParseNode?)rp[2]);
                    spec.Down.Next!.Next = SPType.Arg(cm, (ParseNode?)rp[3]);
                    xp = spec;
                    break;
                }
            case 2:
                {
                    var spec = Lvalues.NewTABLEENTRY(cm, w)!;
                    spec.Down = SPType.Arg(cm, (ParseNode?)rp[1]);
                    spec.Down!.Next = SPType.Arg(cm, (ParseNode?)rp[2]);
                    xp = spec;
                    break;
                }
            case 3:
                {
                    var spec = Lvalues.NewTABLEENTRY(cm, w)!;
                    spec.Down = SPType.Arg(cm, (ParseNode?)rp[1]);
                    spec.Down!.Next = SPType.Arg(cm, (ParseNode?)rp[2]);
                    spec.Down.Next!.Next = SPType.Arg(cm, (ParseNode?)rp[3]);
                    spec.Down.Next.Next!.Next = SPType.Arg(cm, (ParseNode?)rp[4]);
                    xp = spec;
                    break;
                }
            case 4:
                {
                    var spec = Lvalues.NewTABLEENTRY(cm, w)!;
                    spec.Down = SPType.Arg(cm, (ParseNode?)rp[1]);
                    spec.Down!.Next = SPType.Arg(cm, (ParseNode?)rp[1]);
                    spec.Down.Next!.Next = SPType.Arg(cm, (ParseNode?)rp[2]);
                    spec.Down.Next.Next!.Next = SPType.Arg(cm, (ParseNode?)rp[3]);
                    xp = spec;
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class SPType
{
    public static ParseNode? Val(CompilerModule cm, ParseNode? v, Wording W)
    {
        Node.SetText(v, W);
        return v;
    }

    /// <summary>A property-of construction: the property <paramref name="A"/> of the value <paramref name="B"/>.</summary>
    public static ParseNode? POVal(CompilerModule cm, ParseNode? A, ParseNode? B)
    {
        var pts = Node.GetType(A) == NodeType.UnknownNt ? Specifications.NewUNKNOWN(cm, Node.GetText(A)) : A;
        var vts = B;
        var spec = Lvalues.NewPROPERTYVALUE(cm, pts, vts);
        var PW = Node.GetText(A);
        var VW = Node.GetText(B);
        if (Wordings.Nonempty(PW) && Wordings.Nonempty(VW))
        {
            var MW = PW;
            if (Wordings.FirstWn(MW) > Wordings.FirstWn(VW))
                MW = Wordings.From(MW, Wordings.FirstWn(VW));
            if (Wordings.LastWn(MW) < Wordings.LastWn(VW))
                MW = Wordings.UpTo(MW, Wordings.LastWn(VW));
            Node.SetText(spec, MW);
        }
        return spec;
    }

    public static ParseNode? Arg(CompilerModule cm, ParseNode? val)
    {
        if (val is null) return Specifications.NewUNKNOWN(cm, Wordings.EmptyWording);
        return Node.Duplicate(val);
    }
}
