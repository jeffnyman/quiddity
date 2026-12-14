// Ported from Inform 7, assertions module: Chapter 7/Equations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>equation</c>.</summary>
public sealed class Equation : Allocated
{
    public Wording EquationText;
    public Wording EquationNoText;
    public Wording EquationNameText;
    public Wording WhereText;
    public Wording UsageText;
    public ParseNode? EquationCreatedAt;
    public int ExaminedAlready;
    public EquationNode? ParsedEquation;
    public EquationSymbol? SymbolList;
    public EquationCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>equation_symbol</c>.</summary>
public sealed class EquationSymbol : Allocated
{
    public Wording Name;
    public Kind? VarKind;
    public IdBody? FunctionNotated;
    public ParseNode? VarConst;
    public int TempConstant;
    public EquationSymbol? Next;
    public LocalVariable? LocalMap;
    public int PromoteLocalToReal;
}

/// <summary>Upstream's <c>equation_node</c>.</summary>
public sealed class EquationNode : Allocated
{
    public int EqnType;
    public int EqnOperation;
    public int EnodeArity;
    public EquationNode?[] EnodeOperands = new EquationNode?[2];
    public ParseNode? LeafConstant;
    public EquationSymbol? LeafSymbol;
    public GeneralisedKind GKBefore;
    public GeneralisedKind GKAfter;
    public int EnodePromotion;
    public int RationalN;
    public int RationalM;
}

public sealed partial class AssertionsModule
{
    public const int ConstantEqn = 1; // CONSTANT_EQN
    public const int SymbolEqn = 2; // SYMBOL_EQN
    public const int OperationEqn = 3; // OPERATION_EQN
    public const int OpenBracketEqn = 4; // OPEN_BRACKET_EQN
    public const int CloseBracketEqn = 5; // CLOSE_BRACKET_EQN
    public const int EndEqn = 6; // END_EQN
    public const int ImplicitTimesOperation = 100; // IMPLICIT_TIMES_OPERATION
    public const int ImplicitApplicationOperation = 101; // IMPLICIT_APPLICATION_OPERATION
    public const int MaxEqnArity = 2; // MAX_EQN_ARITY
    public const int EqwIdentifiesKind = 1; // EQW_IDENTIFIES_KIND
    public const int EqwIdentifiesValue = 2; // EQW_IDENTIFIES_VALUE
    public const int EqwIdentifiesNothing = 3; // EQW_IDENTIFIES_NOTHING
    public const int EqwIdentifiesProblem = 4; // EQW_IDENTIFIES_PROBLEM
    public const int MaxEnodesInExpression = 100; // MAX_ENODES_IN_EXPRESSION

    public EquationSymbol? StandardEquationSymbols; // standard_equation_symbols
    public Equation? EquationBeingDeclared; // equation_being_declared
    public int EquationDeclaredTemporarily; // equation_declared_temporarily
    public int EqSymbolWn = -1; // eq_symbol_wn
    public int SrSp; // SR_sp
    public EquationNode?[] SrStack = new EquationNode?[102]; // SR_stack
    public int EmitterSp; // emitter_sp
    public EquationNode?[] EmitterStack = new EquationNode?[102]; // emitter_stack
    public int FloatTerminalNodes; // float_terminal_nodes
}

public sealed partial class AssertionsNonterminals
{
    private const string EquationsW = "inform7/assertions-module/Chapter 7/Equations.w";

    private int EquationNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 3; break;
            case 1: x = 1; break;
            case 2: x = 2; break;
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_EquationMisnumbered", EquationsW, 181),
                    "the top line of this equation declaration seems not to be a " +
                    "legal equation number or name",
                    "and should read something like 'Equation 6', or 'Equation - " +
                    "Newton's Second Law', or 'Equation 41 - Coulomb's Law'.");
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TextEndingInCommaC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int EquationNamesConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int EquationWhereC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int EquationWhereListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                cm.Assertions.EqSymbolWn = Wordings.FirstWn(w);
                x = 0;
                return cm.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1: x = 0; break;
            case 2: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int EquationWhereTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; break;
            case 1: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int EquationWhereSettingEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                x = 0;
                xp = null;
                return cm.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1:
                Equations.EqnDecVar(cm, cm.Assertions.EquationBeingDeclared,
                    Wordings.OneWord(cm.Assertions.EqSymbolWn), r[1], rp[1]);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int EquationWhereSettingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var lookahead = cm.Words.Preform.PreformLookaheadMode;
        switch (r[0])
        {
            case 0: x = AssertionsModule.EqwIdentifiesKind; xp = rp[2]; cm.Assertions.EqSymbolWn = r[1]; break;
            case 1: x = AssertionsModule.EqwIdentifiesValue; xp = rp[2]; cm.Assertions.EqSymbolWn = r[1]; break;
            case 2:
            case 5:
                if (!lookahead)
                    CoreStandardProblems.EquationSymbolProblem(cm, new Sigil("PM_EquationSymbolNonValue", EquationsW, 398),
                        cm.Assertions.EquationBeingDeclared, Wordings.OneWord(r[1]),
                        "this has neither a kind of value nor an actual value.");
                x = AssertionsModule.EqwIdentifiesProblem;
                break;
            case 3:
                if (!lookahead)
                    CoreStandardProblems.EquationSymbolProblem(cm, new Sigil("PM_EquationSymbolEqualsKOV", EquationsW, 405),
                        cm.Assertions.EquationBeingDeclared, Wordings.OneWord(r[1]),
                        "'is' should be used, not '=', for a kind of value rather " +
                        "than an actual value.");
                x = AssertionsModule.EqwIdentifiesProblem;
                break;
            case 4: x = AssertionsModule.EqwIdentifiesValue; xp = rp[2]; cm.Assertions.EqSymbolWn = r[1]; break;
            case 6: x = AssertionsModule.EqwIdentifiesNothing; xp = null; cm.Assertions.EqSymbolWn = r[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int EquationSymbolC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var lookahead = cm.Words.Preform.PreformLookaheadMode;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1:
                if (!lookahead)
                    CoreStandardProblems.EquationSymbolProblem(cm, new Sigil("PM_EquationSymbolMalformed", EquationsW, 413),
                        cm.Assertions.EquationBeingDeclared, w,
                        "a symbol in a equation has to be a sequence of one to ten " +
                        "letters optionally followed by a number from 0 to 99, so " +
                        "'G', 'm', 'pi' and 'KE1' are all legal symbol names. But " +
                        "this one is not.");
                x = -1;
                break;
            case 2:
                if (!lookahead)
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_EquationSymbolMisdeclared", EquationsW, 424),
                        "the symbols here are not declared properly",
                        "and should each be declared with a kind of value or else an " +
                        "actual value.");
                x = -1;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ValidEquationSymbolR(Wording w, ref int x, ref object? xp)
    {
        if (Equations.EquationSymbolLegal(Module!, w) != 0)
        {
            x = Wordings.FirstWn(w);
            return 1;
        }
        return 0;
    }
}

public static partial class Equations
{
    private const string EquationsW = "inform7/assertions-module/Chapter 7/Equations.w";

    public static Equation? NewAt(CompilerModule cm, ParseNode? p, int anonymous)
    {
        var W = Node.GetText(p);
        return New(cm, W, anonymous);
    }

    public static Equation? New(CompilerModule cm, Wording W, int anonymous)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        var nts = cm.Assertions.Nonterminals;
        var preform = cm.Words.Preform;
        foreach (var existing in f.Memory.LoopOver<Equation>())
            if (existing.EquationCreatedAt == cm.Syntax.CurrentSentence)
                return existing;

        var eqn = f.Memory.Create<Equation>();
        eqn.EquationCreatedAt = cm.Syntax.CurrentSentence;
        eqn.WhereText = Wordings.EmptyWording;
        eqn.UsageText = Wordings.EmptyWording;
        eqn.ParsedEquation = null;
        eqn.SymbolList = null;
        eqn.ExaminedAlready = 0;

        Wording NO = Wordings.EmptyWording, NA = Wordings.EmptyWording;
        if (anonymous == 0)
        {
            // Parse the equation's number and/or name
            var i = cm.Words.Wordings.LastWordOfFormattedText(W, false);
            var TW = Wordings.UpTo(W, i);
            W = Wordings.From(W, i + 1);
            if (preform.ParseNtAgainstWordRange(nts.EquationName, TW) != 0)
            {
                switch (cm.Words.Nonterminals.MostRecentResult)
                {
                    case 0: return null;
                    case 1: NO = nts.EquationName.GetRW(1); break;
                    case 2: NA = nts.EquationName.GetRW(1); break;
                    case 3:
                        NO = nts.EquationName.GetRW(1);
                        NA = nts.EquationName.GetRW(2);
                        break;
                }
            }
            else InternalErrorException.Raise("malformed equation sentence", "inform7/assertions-module/Chapter 7/Equations.w", 200);

            // Register any names for this equation
            if (Wordings.Nonempty(NO))
            {
                var wa = PreformUtilities.Merge(nts.EquationNamesConstruction, 0,
                    cm.Words.WordAssemblages.FromWording(NO));
                var AW = cm.Words.WordAssemblages.ToWording(wa);
                Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                    ValuesModule.EquationMc, Rvalues.FromEquation(cm, eqn), Task.LanguageOfSyntax(cm));
            }
            if (Wordings.Nonempty(NA))
            {
                if (preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpressionOrValue, NA) != 0)
                {
                    Quiddity.Problems.Problems.QuoteWordingAsSource(pm, 1, NA);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_EquationMisnamed", EquationsW, 227));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "The equation name %1 will have to be disallowed as it is text " +
                        "which already has a meaning to Inform. For instance, creating " +
                        "an equation called 'Equation - 2 + 2' would be disallowed " +
                        "because Inform would read '2 + 2' as arithmetic, not a name.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
                else
                {
                    Nouns.NewProperNoun(cm.Linguistics, NA, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                        ValuesModule.EquationMc, Rvalues.FromEquation(cm, eqn), Task.LanguageOfSyntax(cm));
                    var wa = PreformUtilities.Merge(nts.EquationNamesConstruction, 0,
                        cm.Words.WordAssemblages.FromWording(NA));
                    var AW = cm.Words.WordAssemblages.ToWording(wa);
                    Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                        ValuesModule.EquationMc, Rvalues.FromEquation(cm, eqn), Task.LanguageOfSyntax(cm));
                }
            }
            if (preform.ParseNtAgainstWordRange(nts.EquationWhere, W) != 0)
            {
                W = nts.EquationWhere.GetRW(1);
                SetWherewithal(cm, eqn, nts.EquationWhere.GetRW(2));
            }
        }
        eqn.EquationNoText = NO;
        eqn.EquationNameText = NA;

        if (preform.ParseNtAgainstWordRange(nts.TextEndingInComma, W) != 0) W = nts.TextEndingInComma.GetRW(1);
        eqn.EquationText = W;

        eqn.CompilationData = RTEquations.NewCompilationData(cm, eqn)!;
        return eqn;
    }

    public static void SetWherewithal(CompilerModule cm, Equation? eqn, Wording W) => eqn!.WhereText = W;

    public static void TraverseToStock(CompilerModule cm)
    {
        foreach (var eqn in cm.Foundation.Memory.LoopOver<Equation>())
        {
            cm.Syntax.CurrentSentence = eqn.EquationCreatedAt;
            Examine(cm, eqn);
        }
    }

    public static void Examine(CompilerModule cm, Equation? eqn)
    {
        if (eqn!.ExaminedAlready != 0) return;
        eqn.ExaminedAlready = 1;
        if (EqnDeclareSymbols(cm, eqn) == 0) return;
        EqnDeclareStandardSymbols(cm);
        eqn.ParsedEquation = EqnParse(cm, eqn);
        if (eqn.ParsedEquation is null) return;
        if (EqnTypecheck(cm, eqn) == 0)
            LogEquationNode(cm, eqn.ParsedEquation);
    }

    public static int EqnDeclareSymbols(CompilerModule cm, Equation? eqn)
    {
        if (Wordings.Empty(eqn!.WhereText)) return 1;
        var result = EqnDeclareVariablesInner(cm, eqn, eqn.WhereText, 0);
        var changed = true;
        while (changed)
        {
            changed = false;
            for (var ev = eqn.SymbolList; ev is not null; ev = ev.Next)
                if (ev.VarKind is null)
                {
                    if (ev.Next is null)
                    {
                        CoreStandardProblems.EquationSymbolProblem(cm, new Sigil("BelievedImpossible", EquationsW, 313),
                            eqn, eqn.WhereText,
                            "each symbol in a equation has to be declared with a kind of " +
                            "value or else an actual value. So '...where N = 1701.' or " +
                            "'...where N, M are numbers.' would be fine.");
                        result = 0;
                    }
                    else
                    {
                        ev.VarKind = ev.Next.VarKind;
                        ev.VarConst = ev.Next.VarConst;
                        changed = true;
                    }
                }
        }
        return result;
    }

    public static int EqnDeclareVariablesInner(CompilerModule cm, Equation? eqn, Wording W, int temp)
    {
        var a = cm.Assertions;
        a.EquationBeingDeclared = eqn;
        a.EquationDeclaredTemporarily = temp;
        var pc = cm.Foundation.Errors.ProblemCount;
        cm.Words.Preform.ParseNtAgainstWordRange(a.Nonterminals.EquationWhereList, W);
        if (cm.Foundation.Errors.ProblemCount > pc) return 0;
        return 1;
    }

    public static int EqnDecVar(CompilerModule cm, Equation? eqn, Wording W, int X, object? XP)
    {
        ParseNode? spec = null;
        Kind? K = null;
        var temp = cm.Assertions.EquationDeclaredTemporarily;
        if ((X == AssertionsModule.EqwIdentifiesProblem) || Wordings.Empty(W)) return 0;
        if (X != AssertionsModule.EqwIdentifiesNothing)
        {
            // Find the kind and any value for this symbol
            spec = null;
            if (X == AssertionsModule.EqwIdentifiesKind)
            {
                K = (Kind?)XP;
                if (temp != 0)
                {
                    CoreStandardProblems.EquationSymbolProblem(cm, new Sigil("PM_EquationSymbolVague", EquationsW, 478),
                        eqn, W,
                        "when an equation is named for use in a 'let' " +
                        "phrase, any variables listed under 'where...' have " +
                        "to be given definite values, not just vaguely said " +
                        "to have particular kinds. Otherwise, I can't do any " +
                        "calculation with them.");
                    return 0;
                }
            }
            if (X == AssertionsModule.EqwIdentifiesValue)
            {
                spec = (ParseNode?)XP;
                K = Specifications.ToKind(cm, spec);
            }
            if ((K is not null) && !KindsBehaviour.IsQuasinumerical(cm.Kinds, K))
            {
                CoreStandardProblems.EquationSymbolProblem(cm, new Sigil("PM_EquationSymbolNonNumeric", EquationsW, 492),
                    eqn, W,
                    "this has a kind of value on which arithmetic cannot be done, " +
                    "so it can have no place in an equation.");
                return 0;
            }
        }

        if (temp != 0)
        {
            // Substitute a value into a symbol of a named equation
            for (var ev = eqn!.SymbolList; ev is not null; ev = ev.Next)
                if (cm.Words.Wordings.MatchCs(W, ev.Name))
                {
                    if (!Quiddity.Kinds.Kinds.Eq(K, ev.VarKind))
                    {
                        CoreStandardProblems.EquationSymbolProblem(cm, new Sigil("PM_EquationSymbolBadSub", EquationsW, 506),
                            eqn, W,
                            "you're using 'where' to substitute something into this " +
                            "symbol which has the wrong kind of value.");
                    }
                    ev.TempConstant = 1;
                    ev.VarConst = spec;
                    return 1;
                }
            CoreStandardProblems.EquationSymbolProblem(cm, new Sigil("PM_EquationSymbolSpurious", EquationsW, 514),
                eqn, W,
                "when 'where' is used to supply values to plug into a " +
                "named equation as part of a 'let' phrase, you can only " +
                "supply values for symbols actually used in that equation. " +
                "This one doesn't seem to occur there.");
            return 0;
        }
        else EqnAddSymbol(cm, eqn, W, K, spec);

        return 1;
    }

    public static void EqnRemoveTempVariables(CompilerModule cm, Equation? eqn)
    {
        for (var ev = eqn!.SymbolList; ev is not null; ev = ev.Next)
            if (ev.TempConstant != 0)
            {
                ev.VarConst = null;
                ev.TempConstant = 0;
            }
    }

    public static void DeclareLocalVariables(CompilerModule cm, Equation? eqn)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is not null)
        {
            var locals = frame.LocalVariables.LocalVariableAllocation;
            if (locals is not null)
                foreach (var lvar in locals)
                    if (lvar.Allocated != 0)
                        DeclareLocal(cm, eqn, lvar.CurrentUsage.Varname, lvar.CurrentUsage.KindAsDeclared);
        }
    }

    public static void DeclareLocal(CompilerModule cm, Equation? eqn, Wording W, Kind? K)
    {
        if ((EquationSymbolLegal(cm, W) != 0) && KindsBehaviour.IsQuasinumerical(cm.Kinds, K))
            EqnAddSymbol(cm, eqn, W, K, null);
    }

    public static void EqnDeclareStandardSymbols(CompilerModule cm)
    {
        var a = cm.Assertions;
        if (a.StandardEquationSymbols is not null) return;

        var TCW = cm.Words.Feeds.FeedText(Str.Literal("e pi"));
        foreach (var i in TCW.WordNumbers())
        {
            var V = Wordings.OneWord(i);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, V) != 0)
            {
                var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                EqnAddSymbol(cm, null, V, cm.Kinds.KRealNumber, spec);
            }
        }
        foreach (var idb in cm.Foundation.Memory.LoopOver<IdBody>())
        {
            var W = ToPhraseFamily.GetEquationForm(cm, idb.HeadOfDefn);
            if (Wordings.Nonempty(W))
            {
                var ev = EqnAddSymbol(cm, null, W, cm.Kinds.KRealNumber, null)!;
                ev.FunctionNotated = idb;
            }
        }
    }

    public static EquationSymbol? EqnAddSymbol(CompilerModule cm, Equation? eqn, Wording W, Kind? K, ParseNode? spec)
    {
        var a = cm.Assertions;
        W = Wordings.FirstWord(W);
        var head = (eqn is not null) ? eqn.SymbolList : a.StandardEquationSymbols;
        for (var e = head; e is not null; e = e.Next)
            if (cm.Words.Wordings.MatchCs(W, e.Name))
                return e;
        var ev = cm.Foundation.Memory.Create<EquationSymbol>();
        ev.VarKind = K;
        ev.FunctionNotated = null;
        ev.VarConst = spec;
        ev.Next = null;
        if (head is null)
        {
            if (eqn is not null) eqn.SymbolList = ev; else a.StandardEquationSymbols = ev;
        }
        else
        {
            var f = head;
            while ((f is not null) && (f.Next is not null)) f = f.Next;
            f!.Next = ev;
        }
        ev.Name = W;
        ev.TempConstant = 0;
        return ev;
    }

    public static int EquationSymbolLegal(CompilerModule cm, Wording W)
    {
        if (Wordings.Length(W) == 1)
        {
            var p = cm.Words.Lexer.WordRawText(Wordings.FirstWn(W));
            int letters = 0, digits = 0;
            var nameLegal = true;
            for (var j = 0; p[j] != 0; j++)
            {
                var c = p[j];
                if (Characters.IsDigit(c)) digits++;
                else if (Characters.IsAlpha(c)) { letters++; if (digits > 0) nameLegal = false; }
                else nameLegal = false;
                if (j >= 13) break;
            }
            if ((letters > 10) || (digits > 2)) nameLegal = false;
            return nameLegal ? 1 : 0;
        }
        return 0;
    }

    public static EquationNode? EnodeNew(CompilerModule cm, int t)
    {
        var enode = cm.Foundation.Memory.Create<EquationNode>();
        enode.EqnType = t;
        enode.EqnOperation = -1;
        enode.EnodeArity = 0;
        enode.LeafConstant = null;
        enode.LeafSymbol = null;
        enode.EnodeOperands[0] = null;
        enode.GKBefore = KindsFloatingPoint.NewGk(cm.Kinds.KValue);
        enode.GKAfter = KindsFloatingPoint.NewGk(cm.Kinds.KValue);
        enode.EnodePromotion = 0;
        enode.RationalN = 0;
        enode.RationalM = 0;
        return enode;
    }

    public static EquationNode? EnodeNewOp(CompilerModule cm, int op)
    {
        var enode = EnodeNew(cm, AssertionsModule.OperationEqn)!;
        enode.EqnOperation = op;
        return enode;
    }

    public static EquationNode? EnodeNewSymbol(CompilerModule cm, EquationSymbol? ev)
    {
        var enode = EnodeNew(cm, AssertionsModule.SymbolEqn)!;
        enode.LeafSymbol = ev;
        return enode;
    }

    public static EquationNode? EnodeNewConstant(CompilerModule cm, ParseNode? spec)
    {
        var enode = EnodeNew(cm, AssertionsModule.ConstantEqn)!;
        enode.LeafConstant = spec;
        return enode;
    }

    public static void LogEquationNode(CompilerModule cm, EquationNode? tok) => LogEquationNodeInner(cm, tok, 0);

    public static void LogEquationNodeInner(CompilerModule cm, EquationNode? tok, int d)
    {
        var f = cm.Foundation;
        for (var i = 0; i < d; i++) if (i + 1 < d) f.Log("    "); else f.Log("+---");
        if (tok is null) { f.Log("<NULL>\n"); return; }
        if (tok.EqnType == AssertionsModule.OperationEqn)
        {
            switch (tok.EqnOperation)
            {
                case KindsDimensions.PlusOperation: f.Log("<add>"); break;
                case KindsDimensions.MinusOperation: f.Log("<subtract>"); break;
                case KindsDimensions.DivideOperation: f.Log("<divide>"); break;
                case KindsDimensions.TimesOperation: f.Log("<multiply>"); break;
                case AssertionsModule.ImplicitTimesOperation: f.Log("<implicitly multiply>"); break;
                case AssertionsModule.ImplicitApplicationOperation: f.Log("<apply function>"); break;
                case KindsDimensions.EqualsOperation: f.Log("<set equal>"); break;
                case KindsDimensions.RootOperation: f.Log("<square root>"); break;
                case KindsDimensions.RealRootOperation: f.Log("<real square root>"); break;
                case KindsDimensions.CubeRootOperation: f.Log("<cube root>"); break;
                case KindsDimensions.PowerOperation: f.Log("<to the power>"); break;
                case KindsDimensions.NegateOperation: f.Log("<unary subtraction>"); break;
                default: f.Log("<op-%d>", tok.EqnOperation); break;
            }
        }
        else if (tok.EqnType == AssertionsModule.SymbolEqn) f.Log("<symbol-%W>", tok.LeafSymbol!.Name);
        else if (tok.EqnType == AssertionsModule.ConstantEqn) f.Log("<constant-$P>", tok.LeafConstant);
        else if (tok.EqnType == AssertionsModule.OpenBracketEqn) f.Log("<open-bracket>");
        else if (tok.EqnType == AssertionsModule.CloseBracketEqn) f.Log("<close-bracket>");
        else if (tok.EqnType == AssertionsModule.EndEqn) f.Log("<end>");
        else { f.Log("<bad-eqn>\n"); return; }
        f.Log(" : ");
        KindsFloatingPoint.LogGk(cm.Kinds, tok.GKBefore);
        f.Log(", ");
        KindsFloatingPoint.LogGk(cm.Kinds, tok.GKAfter);
        f.Log("\n");
        if (tok.EqnType == AssertionsModule.OperationEqn)
            for (var i = 0; i < tok.EnodeArity; i++)
                LogEquationNodeInner(cm, tok.EnodeOperands[i], d + 1);
    }

    /// <summary>Upstream's <c>Str::eq_wide_string</c>, comparing a stream with the wide text of a word.</summary>
    private static bool EqWideText(TextStream? s1, WideText s2)
    {
        if (s2.IsNull) return Str.Len(s1) == 0;
        var n = s2.Length;
        if (Str.Len(s1) != n) return false;
        for (var i = 0; i < n; i++)
            if (Str.GetAt(s1, i) != s2[i]) return false;
        return true;
    }

    /// <summary>Upstream's paragraph "Issue a problem message for a mispunctuated equation".</summary>
    private static EquationNode? Mispunctuated(CompilerModule cm, Equation? eqn)
    {
        CoreStandardProblems.EquationProblem(cm, new Sigil("PM_EquationMispunctuated", EquationsW, 934), eqn, "",
            "this seems to be wrongly punctuated, and doesn't make sense as a " +
            "mathematical formula.");
        return null;
    }

    public static EquationNode? EqnParse(CompilerModule cm, Equation? eqn)
    {
        var a = cm.Assertions;
        var W = eqn!.EquationText;
        EnodeSrStart(cm);

        EquationNode? previousToken = null;
        var enodeCount = 0;
        var bl = 0;

        int wn = Wordings.FirstWn(W), i = 0;
        WideText p = default;
        while ((wn <= Wordings.LastWn(W)) || !p.IsNull)
        {
            if (p.IsNull) { i = 0; p = cm.Words.Lexer.WordRawText(wn++); }

            EquationNode? token = null;
            // Parse the next token from the equation
            var c = p[i];
            if (Characters.IsAlpha(c))
            {
                // Parse a symbol name
                var textOfSymbol = Str.New();
                int j;
                for (j = 0; (j < 14) && Characters.IsAlnum(p[i + j]) && (token is null); j++)
                    Streams.PutC(p[i + j], textOfSymbol);
                for (var ev = a.StandardEquationSymbols; ev is not null; ev = ev.Next)
                    if (EqWideText(textOfSymbol, cm.Words.Lexer.WordRawText(Wordings.FirstWn(ev.Name))))
                    {
                        token = EnodeNewSymbol(cm, ev);
                        i += j;
                        break;
                    }
                if (token is null)
                    for (j = 1; (j < 15) && Characters.IsAlnum(p[i + j - 1]) && (token is null); j++)
                    {
                        Str.Clear(textOfSymbol);
                        for (var k = 0; k < j; k++) Streams.PutC(p[i + k], textOfSymbol);
                        for (var ev = eqn.SymbolList; ev is not null; ev = ev.Next)
                            if (EqWideText(textOfSymbol, cm.Words.Lexer.WordRawText(Wordings.FirstWn(ev.Name))))
                            {
                                token = EnodeNewSymbol(cm, ev);
                                i += j;
                                break;
                            }
                    }
                if (token is null)
                {
                    CoreStandardProblems.EquationProblemS(cm, new Sigil("PM_EquationTokenUnrecognised", EquationsW, 812),
                        eqn, textOfSymbol,
                        "the symbol '%3' is one that I don't recognise. It doesn't " +
                        "seem to be declared after the equation - for instance, " +
                        "by adding 'where %3 is a number'.");
                    return null;
                }
            }
            else if (Characters.IsDigit(c))
            {
                // Parse a number
                if ((p[i] == '0') && Characters.IsDigit(p[i + 1]))
                {
                    CoreStandardProblems.EquationProblem(cm, new Sigil("PM_EquationLeadingZero", EquationsW, 833), eqn, "",
                        "a number in an equation isn't allowed to begin with a " +
                        "'0' digit, so an equation like 'M = 007+Q' is against the rules.");
                    return null;
                }

                var textOfNumber = Str.New();
                while (Characters.IsDigit(p[i])) Streams.PutC(p[i++], textOfNumber);
                if (p[i] == '.')
                {
                    Streams.PutC(p[i++], textOfNumber);
                    while (Characters.IsDigit(p[i])) Streams.PutC(p[i++], textOfNumber);
                }
                if ((LiteralReals.Ismultiplicationsign(cm, p[i]) != 0) && (p[i + 1] == '1') &&
                    (p[i + 2] == '0') && (p[i + 3] == '^'))
                {
                    Streams.PutC(p[i++], textOfNumber);
                    Streams.PutC(p[i++], textOfNumber);
                    Streams.PutC(p[i++], textOfNumber);
                    Streams.PutC(p[i++], textOfNumber);
                    while (Characters.IsDigit(p[i])) Streams.PutC(p[i++], textOfNumber);
                }
                Streams.PutC(' ', textOfNumber);

                var NW = cm.Words.Feeds.FeedText(textOfNumber);

                ParseNode? spec;
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, NW) != 0)
                    spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                else
                {
                    CoreStandardProblems.EquationProblem(cm, new Sigil("BelievedImpossible", EquationsW, 848), eqn, "",
                        "there's a literal number in that equation which doesn't make " +
                        "sense to me.");
                    return null;
                }

                if (!Node.Is(spec, (uint)CoreModule.ConstantNt)) return null;
                token = EnodeNewConstant(cm, spec);
            }
            else
            {
                // Parse an operator or punctuation
                switch (c)
                {
                    case '=': token = EnodeNewOp(cm, KindsDimensions.EqualsOperation); break;
                    case '+': token = EnodeNewOp(cm, KindsDimensions.PlusOperation); break;
                    case '-':
                        if ((previousToken is null) ||
                            (previousToken.EqnType == AssertionsModule.OperationEqn) ||
                            (previousToken.EqnType == AssertionsModule.OpenBracketEqn))
                            token = EnodeNewOp(cm, KindsDimensions.NegateOperation);
                        else
                            token = EnodeNewOp(cm, KindsDimensions.MinusOperation);
                        break;
                    case '/': token = EnodeNewOp(cm, KindsDimensions.DivideOperation); break;
                    case '*': token = EnodeNewOp(cm, KindsDimensions.TimesOperation); break;
                    case '^': token = EnodeNewOp(cm, KindsDimensions.PowerOperation); break;
                    case '(': token = EnodeNew(cm, AssertionsModule.OpenBracketEqn); bl++; break;
                    case ')': token = EnodeNew(cm, AssertionsModule.CloseBracketEqn); bl--; break;
                    default:
                        {
                            var symbol = Str.New();
                            Streams.PutC(c, symbol);
                            CoreStandardProblems.EquationProblemS(cm,
                                new Sigil("PM_EquationOperatorUnrecognised", EquationsW, 894), eqn, symbol,
                                "the symbol '%3' is one that I don't recognise. I was " +
                                "expecting an arithmetic sign, '+', '-', '*','/', or '^', " +
                                "or else '=' or a bracket '(' or ')'.");
                            cm.Foundation.Log("Bad operator '%S'\n", symbol);
                            return null;
                        }
                }
                i++;
            }

            // Shift the new token onto the stack, perhaps with an implied operator first
            if (ApplicationIsImplied(cm, previousToken, token) != 0)
            {
                if (EnodeSrToken(cm, eqn, EnodeNewOp(cm, AssertionsModule.ImplicitApplicationOperation)) == 0)
                    return Mispunctuated(cm, eqn);
                enodeCount++;
            }
            else if (MultiplicationIsImplied(cm, previousToken, token) != 0)
            {
                if (EnodeSrToken(cm, eqn, EnodeNewOp(cm, AssertionsModule.ImplicitTimesOperation)) == 0)
                    return Mispunctuated(cm, eqn);
                enodeCount++;
            }

            if (EnodeSrToken(cm, eqn, token) == 0)
                return Mispunctuated(cm, eqn);
            enodeCount++;
            if (enodeCount >= AssertionsModule.MaxEnodesInExpression - 2)
            {
                CoreStandardProblems.EquationProblem(cm, new Sigil("PM_EquationTooComplex", EquationsW, 924), eqn, "",
                    "this is too long and complex an equation.");
                return null;
            }

            previousToken = token;
            if (p[i] == 0) p = default;
        }
        if (EnodeSrToken(cm, eqn, EnodeNew(cm, AssertionsModule.EndEqn)) == 0)
            return Mispunctuated(cm, eqn);
        var result = EnodeSrResult(cm);
        if (bl != 0)
        {
            CoreStandardProblems.EquationProblem(cm, new Sigil("BelievedImpossible", EquationsW, 772), eqn, "",
                "this seems to use brackets in a mismatched way, since there " +
                "are different numbers of left and right brackets '(' and ')'.");
            return null;
        }
        return result;
    }

    public static int MultiplicationIsImplied(CompilerModule cm, EquationNode? previousToken, EquationNode? token)
    {
        if ((token is null) || (previousToken is null)) return 0;
        var lt = previousToken.EqnType;
        var rt = token.EqnType;
        if (((lt == AssertionsModule.SymbolEqn) || (lt == AssertionsModule.ConstantEqn) ||
             (lt == AssertionsModule.CloseBracketEqn)) &&
            ((rt == AssertionsModule.SymbolEqn) || (rt == AssertionsModule.ConstantEqn) ||
             (rt == AssertionsModule.OpenBracketEqn)))
            return 1;
        return 0;
    }

    public static int ApplicationIsImplied(CompilerModule cm, EquationNode? previousToken, EquationNode? token)
    {
        if ((token is null) || (previousToken is null)) return 0;
        var lt = previousToken.EqnType;
        if ((lt == AssertionsModule.SymbolEqn) && (previousToken.LeafSymbol!.FunctionNotated is not null)) return 1;
        return 0;
    }

    public static void LogSrStacks(CompilerModule cm)
    {
        var a = cm.Assertions;
        var f = cm.Foundation;
        f.Log("SR: ");
        for (var i = 0; i < a.SrSp; i++) { f.Log(" %d: ", i); LogEquationNode(cm, a.SrStack[i]); }
        f.Log("EMITTER: ");
        for (var i = 0; i < a.EmitterSp; i++) { f.Log(" %d: ", i); LogEquationNode(cm, a.EmitterStack[i]); }
    }

    public static void EnodeSrStart(CompilerModule cm)
    {
        var a = cm.Assertions;
        a.SrStack[0] = EnodeNew(cm, AssertionsModule.EndEqn);
        a.SrSp = 1;
        a.EmitterSp = 0;
    }

    public static EquationNode? EnodeSrResult(CompilerModule cm) => cm.Assertions.EmitterStack[0];

    public static int EnodeSrToken(CompilerModule cm, Equation? eqn, EquationNode? tok)
    {
        var a = cm.Assertions;
        var safetyCutout = 3 * AssertionsModule.MaxEnodesInExpression;

        while (true)
        {
            if (a.SrSp <= 0) InternalErrorException.Raise("SR stack empty", "inform7/assertions-module/Chapter 7/Equations.w", 1041);

            if ((a.SrStack[a.SrSp - 1]!.EqnType == AssertionsModule.EndEqn) &&
                (tok!.EqnType == AssertionsModule.EndEqn)) break;

            if ((EnodeLt(cm, a.SrStack[a.SrSp - 1], tok) != 0) || (EnodeEq(cm, a.SrStack[a.SrSp - 1], tok) != 0))
            {
                // Shift the token
                a.SrStack[a.SrSp++] = tok;
                return 1;
            }
            else if (EnodeGt(cm, a.SrStack[a.SrSp - 1], tok) != 0)
            {
                // Reduce
                do
                {
                    if (a.SrSp <= 1) return 0;
                    if (EnodeEmit(cm, a.SrStack[--a.SrSp]) == 0) return 0;
                } while ((a.SrSp >= 1) && (EnodeLt(cm, a.SrStack[a.SrSp - 1], a.SrStack[a.SrSp]) == 0));
            }
            else return 0;

            if (safetyCutout-- < 0) InternalErrorException.Raise("SR parser deadlocked", "inform7/assertions-module/Chapter 7/Equations.w", 1051);
        }

        if ((a.EmitterSp != 1) || (a.SrSp != 1)) return 0;
        return 1;
    }

    public static int EnodeEmit(CompilerModule cm, EquationNode? tok)
    {
        var a = cm.Assertions;
        switch (tok!.EqnType)
        {
            case AssertionsModule.SymbolEqn:
            case AssertionsModule.ConstantEqn:
                a.EmitterStack[a.EmitterSp++] = tok;
                break;
            case AssertionsModule.OperationEqn:
                if (tok.EqnOperation == AssertionsModule.ImplicitTimesOperation)
                    tok.EqnOperation = KindsDimensions.TimesOperation;
                if (tok.EqnOperation == AssertionsModule.ImplicitApplicationOperation)
                    tok.EnodeArity = 2;
                else if (KindsDimensions.ArithmeticOpIsUnary(tok.EqnOperation))
                    tok.EnodeArity = 1;
                else
                    tok.EnodeArity = 2;
                for (var i = tok.EnodeArity - 1; i >= 0; i--)
                {
                    a.EmitterSp--;
                    if (a.EmitterSp < 0) return 0;
                    tok.EnodeOperands[i] = a.EmitterStack[a.EmitterSp];
                }
                a.EmitterStack[a.EmitterSp++] = tok;
                break;
        }
        return 1;
    }

    public static int EnodeLt(CompilerModule cm, EquationNode? tok1, EquationNode? tok2)
    {
        int fLeft = FFunction(cm, tok1), gRight = GFunction(cm, tok2);
        return (fLeft < gRight) ? 1 : 0;
    }

    public static int EnodeEq(CompilerModule cm, EquationNode? tok1, EquationNode? tok2)
    {
        int fLeft = FFunction(cm, tok1), gRight = GFunction(cm, tok2);
        return (fLeft == gRight) ? 1 : 0;
    }

    public static int EnodeGt(CompilerModule cm, EquationNode? tok1, EquationNode? tok2)
    {
        int fLeft = FFunction(cm, tok1), gRight = GFunction(cm, tok2);
        return (fLeft > gRight) ? 1 : 0;
    }

    public static int FFunction(CompilerModule cm, EquationNode? tok)
    {
        switch (tok!.EqnType)
        {
            case AssertionsModule.SymbolEqn:
            case AssertionsModule.ConstantEqn: return 16;
            case AssertionsModule.OperationEqn:
                switch (tok.EqnOperation)
                {
                    case KindsDimensions.EqualsOperation: return 2;
                    case KindsDimensions.PlusOperation:
                    case KindsDimensions.MinusOperation: return 4;
                    case KindsDimensions.TimesOperation:
                    case KindsDimensions.DivideOperation: return 6;
                    case AssertionsModule.ImplicitTimesOperation: return 8;
                    case KindsDimensions.PowerOperation: return 9;
                    case AssertionsModule.ImplicitApplicationOperation: return 5;
                    case KindsDimensions.NegateOperation: return 1;
                }
                InternalErrorException.Raise("unknown operator precedence", "inform7/assertions-module/Chapter 7/Equations.w", 1169);
                return 0;
            case AssertionsModule.OpenBracketEqn: return 0;
            case AssertionsModule.CloseBracketEqn: return 16;
            case AssertionsModule.EndEqn: return 0;
        }
        InternalErrorException.Raise("unknown f-value", "inform7/assertions-module/Chapter 7/Equations.w", 1174);
        return 0;
    }

    public static int GFunction(CompilerModule cm, EquationNode? tok)
    {
        switch (tok!.EqnType)
        {
            case AssertionsModule.SymbolEqn:
            case AssertionsModule.ConstantEqn: return 15;
            case AssertionsModule.OperationEqn:
                switch (tok.EqnOperation)
                {
                    case KindsDimensions.EqualsOperation: return 1;
                    case KindsDimensions.PlusOperation:
                    case KindsDimensions.MinusOperation: return 3;
                    case KindsDimensions.TimesOperation:
                    case KindsDimensions.DivideOperation: return 5;
                    case AssertionsModule.ImplicitTimesOperation: return 7;
                    case KindsDimensions.PowerOperation: return 10;
                    case AssertionsModule.ImplicitApplicationOperation: return 14;
                    case KindsDimensions.NegateOperation: return 12;
                }
                InternalErrorException.Raise("unknown operator precedence", "inform7/assertions-module/Chapter 7/Equations.w", 1193);
                return 0;
            case AssertionsModule.OpenBracketEqn: return 15;
            case AssertionsModule.CloseBracketEqn: return 0;
            case AssertionsModule.EndEqn: return 0;
        }
        InternalErrorException.Raise("unknown g-value", "inform7/assertions-module/Chapter 7/Equations.w", 1198);
        return 0;
    }

    public static int EqnTypecheck(CompilerModule cm, Equation? eqn)
    {
        switch (EnodeCountEquals(cm, eqn!.ParsedEquation))
        {
            case 0:
                CoreStandardProblems.EquationProblem(cm, new Sigil("PM_EquationDoesntEquate", EquationsW, 1210), eqn, "",
                    "this equation doesn't seem to contain an equals sign, and " +
                    "without '=' there is no equating anything with anything.");
                return 0;
            case 1:
                if (EnodeIsEquals(cm, eqn.ParsedEquation) == 0)
                {
                    CoreStandardProblems.EquationProblem(cm, new Sigil("PM_EquationEquatesBadly", EquationsW, 1216), eqn, "",
                        "the equals sign '=' here seems to be buried inside the " +
                        "formula, not at the surface. For instance, 'F = ma' is " +
                        "fine, but 'F(m=a)' would not make sense - the '=' would " +
                        "be inside brackets.");
                    return 0;
                }
                break;
            default:
                CoreStandardProblems.EquationProblem(cm, new Sigil("PM_EquationEquatesMultiply", EquationsW, 1225), eqn, "",
                    "this equation seems to contain more than one equals " +
                    "sign '='.");
                return 0;
        }

        return EnodeTypecheck(cm, eqn, eqn.ParsedEquation);
    }

    public static int EnodeCountEquals(CompilerModule cm, EquationNode? tok)
    {
        var c = 0;
        if (tok is not null)
        {
            if (EnodeIsEquals(cm, tok) != 0) c++;
            for (var i = 0; i < tok.EnodeArity; i++)
                c += EnodeCountEquals(cm, tok.EnodeOperands[i]);
        }
        return c;
    }

    public static int EnodeIsEquals(CompilerModule cm, EquationNode? tok)
    {
        if (tok is null) return 0;
        if ((tok.EqnType == AssertionsModule.OperationEqn) && (tok.EqnOperation == KindsDimensions.EqualsOperation))
            return 1;
        return 0;
    }

    public static int EnodeTypecheck(CompilerModule cm, Equation? eqn, EquationNode? tok)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var result = 1;
        if (tok is null) return result;
        Streams.Indent(f.DebugLog);
        for (var i = 0; i < tok.EnodeArity; i++)
            if (EnodeTypecheck(cm, eqn, tok.EnodeOperands[i]) == 0)
                result = 0;
        if (result != 0)
        {
            switch (tok.EqnType)
            {
                case AssertionsModule.SymbolEqn:
                    tok.GKBefore = KindsFloatingPoint.NewGk(tok.LeafSymbol!.VarKind);
                    break;
                case AssertionsModule.ConstantEqn:
                    tok.GKBefore = KindsFloatingPoint.NewGk(AssertionsNodeAnnotations.KindOfValue.Get(tok.LeafConstant));
                    if ((tok.EnodePromotion != 0) && (CompileValues.TargetVMSupportsKind(cm, km.KRealNumber) != 0))
                        tok.GKBefore = KindsFloatingPoint.ToReal(km, tok.GKBefore);
                    break;
                case AssertionsModule.OperationEqn:
                    if (tok.EqnOperation == KindsDimensions.EqualsOperation)
                        TypecheckEquals(cm, eqn, tok, ref result);
                    else if (tok.EqnOperation == KindsDimensions.PowerOperation)
                    {
                        if (TypecheckPower(cm, eqn, tok, ref result) == 0) return 0;
                    }
                    else if (tok.EqnOperation == AssertionsModule.ImplicitApplicationOperation)
                    {
                        if (TypecheckApplication(cm, eqn, tok) == 0) return 0;
                    }
                    else
                        TypecheckArithmetic(cm, eqn, tok, ref result);
                    break;
                default: InternalErrorException.Raise("forbidden enode found in parsed equation", "inform7/assertions-module/Chapter 7/Equations.w", 1294); break;
            }
        }
        tok.GKAfter = tok.GKBefore;
        if ((cm.Assertions.FloatTerminalNodes != 0) && (tok.EnodeArity == 0))
            PromoteSubequation(cm, eqn, tok, 0);
        Streams.Outdent(f.DebugLog, f.Errors.HaveOccurred);
        return result;
    }

    /// <summary>Upstream's paragraph "Typecheck the set-equals node".</summary>
    private static void TypecheckEquals(CompilerModule cm, Equation? eqn, EquationNode tok, ref int result)
    {
        var km = cm.Kinds;
        var L = KindsFloatingPoint.Underlying(tok.EnodeOperands[0]!.GKAfter);
        var R = KindsFloatingPoint.Underlying(tok.EnodeOperands[1]!.GKAfter);
        L = KindsFloatingPoint.IntegerEquivalent(km, L);
        R = KindsFloatingPoint.IntegerEquivalent(km, R);
        if (!Quiddity.Kinds.Kinds.Eq(L, R))
        {
            result = 0;
            cm.Foundation.Log("Tried to equate %u and %u\n", L, R);
            CoreStandardProblems.EquationProblem(cm, new Sigil("PM_EquationIncomparable", EquationsW, 1316), eqn, "",
                "this equation tries to set two values equal which have " +
                "different kinds from each other.");
        }
        var lf = KindsFloatingPoint.IsReal(km, tok.EnodeOperands[0]!.GKAfter);
        var rf = KindsFloatingPoint.IsReal(km, tok.EnodeOperands[1]!.GKAfter);
        if (lf && !rf)
            PromoteSubequation(cm, eqn, tok.EnodeOperands[1], 1);
        if (!lf && rf)
            DemoteSubequation(cm, eqn, tok.EnodeOperands[1]);
        tok.GKBefore = tok.EnodeOperands[0]!.GKAfter;
    }

    /// <summary>Upstream's paragraph "Typecheck the raise-to-power node"; returns 0 where upstream returns from the typecheck.</summary>
    private static int TypecheckPower(CompilerModule cm, Equation? eqn, EquationNode tok, ref int result)
    {
        var km = cm.Kinds;
        var baseNode = tok.EnodeOperands[0]!;
        var power = tok.EnodeOperands[1]!;

        if (KindsDimensions.Dimensionless(km, KindsFloatingPoint.Underlying(baseNode.GKAfter)))
        {
            tok.GKBefore = baseNode.GKAfter;
            tok.GKAfter = baseNode.GKAfter;
        }
        else
        {
            // Work out the kind of a power of a dimensioned value
            var F = KindsFloatingPoint.IntegerEquivalent(km, KindsFloatingPoint.Underlying(baseNode.GKAfter));
            var real = KindsFloatingPoint.IsReal(km, baseNode.GKAfter);

            int n = -1, m = 1;
            if (power.RationalM != 0)
            {
                n = power.RationalN; m = power.RationalM;
                if ((m > 1) && !real)
                {
                    result = 0;
                    CoreStandardProblems.EquationProblem(cm, new Sigil("PM_EquationCantPower2-G", EquationsW, 1392), eqn, "",
                        "except for the special cases of squaring and cubing, the '^' " +
                        "raise-to-power symbol can only be used to power a value using " +
                        "real rather than integer arithmetic.");
                }
            }
            else if (!Quiddity.Kinds.Kinds.Eq(KindsFloatingPoint.Underlying(power.GKAfter), km.KNumber) ||
                (power.EqnType != AssertionsModule.ConstantEqn))
            {
                result = 0;
                CoreStandardProblems.EquationProblem(cm, new Sigil("PM_EquationDimensionPower", EquationsW, 1400), eqn, "",
                    "the '^' raise-to-power symbol can only be used to raise a value " +
                    "with dimensions to a specific number. So 'mv^2' is fine, but not " +
                    "'mv^n' or 'mv^(1+n)'. (This is because I would need to work out what " +
                    "kind of value 'v^n' would be, and the answer would depend on 'n', " +
                    "but I wouldn't know what 'n' is.)");
            }
            else
            {
                n = Rvalues.ToInt(cm, power.LeafConstant);
            }
            if (n >= 1)
            {
                var K = KindsDimensions.ToRationalPower(km, F, n, m);
                if (K is null)
                {
                    CoreStandardProblems.EquationProblem(cm, new Sigil("BelievedImpossible", EquationsW, 1412), eqn, "",
                        "this would involve taking a fractional power of an amount whose " +
                        "dimensions are not of that power form - for example, the square " +
                        "root of the area 100 sq m makes sense (it's 10m), but the square " +
                        "root of 4m doesn't make sense, because what's a square root of " +
                        "a meter?");
                    return 0;
                }
                if (real)
                    tok.GKBefore = KindsFloatingPoint.ToReal(km, KindsFloatingPoint.NewGk(K));
                else
                    tok.GKBefore = KindsFloatingPoint.NewGk(K);
            }
        }
        var lf = KindsFloatingPoint.IsReal(km, tok.EnodeOperands[0]!.GKAfter);
        var rf = KindsFloatingPoint.IsReal(km, tok.EnodeOperands[1]!.GKAfter);
        if (lf && !rf)
            PromoteSubequation(cm, eqn, tok.EnodeOperands[1], 0);
        if (!lf && rf)
            PromoteSubequation(cm, eqn, tok.EnodeOperands[0], 0);
        if (!KindsFloatingPoint.IsReal(km, tok.GKAfter) && (lf || rf))
        {
            tok.GKBefore = KindsFloatingPoint.ToReal(km, tok.GKBefore);
        }
        return 1;
    }

    /// <summary>Upstream's paragraph "Typecheck the function-application node"; returns 0 where upstream returns from the typecheck.</summary>
    private static int TypecheckApplication(CompilerModule cm, Equation? eqn, EquationNode tok)
    {
        var km = cm.Kinds;
        var fn = tok.EnodeOperands[0]!;
        if ((fn.EqnType == AssertionsModule.SymbolEqn) && (fn.LeafSymbol!.FunctionNotated is not null))
        {
            var idb = fn.LeafSymbol.FunctionNotated;
            Kind? RK;
            if (IDTypeData.ArithmeticOperation(cm, idb) == KindsDimensions.RealRootOperation)
            {
                var OPK = KindsFloatingPoint.Underlying(tok.EnodeOperands[1]!.GKAfter);
                RK = KindsDimensions.ArithmeticOnKinds(km, OPK, null, KindsDimensions.RealRootOperation);
                if (RK is null)
                {
                    CoreStandardProblems.EquationProblem(cm, new Sigil("PM_EquationCantRoot-G", EquationsW, 1360), eqn, "",
                        "the square root function 'root' can only be used on quantities " +
                        "whose dimensions are themselves a square - for example, the " +
                        "root of the area 100 sq m makes sense (it's 10m), but the root " +
                        "of 4m doesn't make sense, because what's a square root of a meter?");
                    return 0;
                }
            }
            else
            {
                RK = IDTypeData.GetReturnKind(cm, idb.TypeData);
            }
            tok.GKBefore = KindsFloatingPoint.ToReal(km, KindsFloatingPoint.NewGk(RK));
        }
        var rf = KindsFloatingPoint.IsReal(km, tok.EnodeOperands[1]!.GKAfter);
        if (!rf) PromoteSubequation(cm, eqn, tok.EnodeOperands[1], 0);
        return 1;
    }

    /// <summary>Upstream's paragraph "Typecheck a general arithmetic operation node".</summary>
    private static void TypecheckArithmetic(CompilerModule cm, Equation? eqn, EquationNode tok, ref int result)
    {
        var km = cm.Kinds;
        var pm = cm.Problems;
        Kind? K;
        var O1 = KindsFloatingPoint.IntegerEquivalent(km, KindsFloatingPoint.Underlying(tok.EnodeOperands[0]!.GKAfter));
        var real = KindsFloatingPoint.IsReal(km, tok.EnodeOperands[0]!.GKAfter);
        if (KindsDimensions.ArithmeticOpIsUnary(tok.EqnOperation))
            K = KindsDimensions.ArithmeticOnKinds(km, O1, null, tok.EqnOperation);
        else
        {
            var O2 = KindsFloatingPoint.IntegerEquivalent(km, KindsFloatingPoint.Underlying(tok.EnodeOperands[1]!.GKAfter));
            if (KindsFloatingPoint.IsReal(km, tok.EnodeOperands[1]!.GKAfter))
                real = true;
            K = KindsDimensions.ArithmeticOnKinds(km, O1, O2, tok.EqnOperation);
            var lf = KindsFloatingPoint.IsReal(km, tok.EnodeOperands[0]!.GKAfter);
            var rf = KindsFloatingPoint.IsReal(km, tok.EnodeOperands[1]!.GKAfter);
            if (lf && !rf)
                PromoteSubequation(cm, eqn, tok.EnodeOperands[1], 0);
            if (!lf && rf)
                PromoteSubequation(cm, eqn, tok.EnodeOperands[0], 0);
        }
        if (K is null)
        {
            result = 0;
            tok.GKBefore = KindsFloatingPoint.NewGk(km.KValue);
            cm.Foundation.Log("Failed at operation:\n"); LogEquationNode(cm, tok);
            if (KindsDimensions.ArithmeticOpIsUnary(tok.EqnOperation))
            {
                // Issue a problem for a bad unary operation
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteKind(cm, 4, KindsFloatingPoint.Underlying(tok.EnodeOperands[0]!.GKAfter));
                switch (tok.EqnOperation)
                {
                    case KindsDimensions.NegateOperation:
                        Quiddity.Problems.Problems.QuoteText(pm, 6, "negating");
                        break;
                    case KindsDimensions.RootOperation:
                        Quiddity.Problems.Problems.QuoteText(pm, 6, "taking the square root of");
                        break;
                    case KindsDimensions.RealRootOperation:
                        Quiddity.Problems.Problems.QuoteText(pm, 6, "taking the (real-valued) square root of");
                        break;
                    case KindsDimensions.CubeRootOperation:
                        Quiddity.Problems.Problems.QuoteText(pm, 6, "taking the cube root of");
                        break;
                }
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("BelievedImpossible", EquationsW, 1492));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "You wrote %1, but that equation seems to involve %6 %4, which is not " +
                    "good arithmetic.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            else
            {
                // Issue a problem for a bad binary operation
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteKind(cm, 4, KindsFloatingPoint.Underlying(tok.EnodeOperands[0]!.GKAfter));
                CoreProblems.QuoteKind(cm, 5, KindsFloatingPoint.Underlying(tok.EnodeOperands[1]!.GKAfter));
                switch (tok.EqnOperation)
                {
                    case KindsDimensions.PlusOperation:
                        Quiddity.Problems.Problems.QuoteText(pm, 6, "adding"); Quiddity.Problems.Problems.QuoteText(pm, 7, "to");
                        break;
                    case KindsDimensions.MinusOperation:
                        Quiddity.Problems.Problems.QuoteText(pm, 6, "subtracting"); Quiddity.Problems.Problems.QuoteText(pm, 7, "from");
                        break;
                    case KindsDimensions.TimesOperation:
                        Quiddity.Problems.Problems.QuoteText(pm, 6, "multiplying"); Quiddity.Problems.Problems.QuoteText(pm, 7, "by");
                        break;
                    case KindsDimensions.DivideOperation:
                    case KindsDimensions.RemainderOperation:
                        Quiddity.Problems.Problems.QuoteText(pm, 6, "dividing"); Quiddity.Problems.Problems.QuoteText(pm, 7, "by");
                        break;
                    case KindsDimensions.PowerOperation:
                        Quiddity.Problems.Problems.QuoteText(pm, 6, "raising"); Quiddity.Problems.Problems.QuoteText(pm, 7, "to the power of");
                        break;
                    default:
                        Quiddity.Problems.Problems.QuoteText(pm, 6, "combining"); Quiddity.Problems.Problems.QuoteText(pm, 7, "with");
                        break;
                }
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_EquationBadArithmetic", EquationsW, 1523));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "You wrote %1, but that equation seems to involve " +
                    "%6 %4 %7 %5, which is not good arithmetic.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
        }
        else if (real)
            tok.GKBefore = KindsFloatingPoint.ToReal(km, KindsFloatingPoint.NewGk(K));
        else
            tok.GKBefore = KindsFloatingPoint.NewGk(K);
    }

    public static void PromoteSubequation(CompilerModule cm, Equation? eqn, EquationNode? tok, int deeply)
    {
        if (tok is null) return;
        if (deeply != 0)
        {
            cm.Assertions.FloatTerminalNodes = 1;
            EnodeTypecheck(cm, eqn, tok);
            cm.Assertions.FloatTerminalNodes = 0;
        }
        tok.GKAfter = KindsFloatingPoint.ToReal(cm.Kinds, tok.GKAfter);
    }

    public static void DemoteSubequation(CompilerModule cm, Equation? eqn, EquationNode? tok)
    {
        if (tok is null) return;
        tok.GKAfter = KindsFloatingPoint.ToInteger(cm.Kinds, tok.GKAfter);
    }

    public static int EqnRearrange(CompilerModule cm, Equation? eqn, EquationSymbol? toSolve)
    {
        var top = eqn!.ParsedEquation!;
        while (true)
        {
            // Swap the two sides if necessary so that the unknown is on the left
            var lc = EnodeCountVar(cm, top.EnodeOperands[0], toSolve);
            var rc = EnodeCountVar(cm, top.EnodeOperands[1], toSolve);
            if (lc + rc != 1) return 0;
            if (lc == 0)
            {
                var swap = top.EnodeOperands[0];
                top.EnodeOperands[0] = top.EnodeOperands[1];
                top.EnodeOperands[1] = swap;
            }

            var oldLHS = top.EnodeOperands[0]!;
            var oldRHS = top.EnodeOperands[1];

            if (oldLHS.EqnType != AssertionsModule.OperationEqn) break;

            if (oldLHS.EnodeArity == 2)
            {
                // Rearrange a binary operation
                var op = oldLHS.EqnOperation;
                if (op == KindsDimensions.PowerOperation)
                {
                    // Rearrange to take a root
                    var p = Rvalues.ToInt(cm, oldLHS.EnodeOperands[1]!.LeafConstant);
                    if (p == 2)
                    {
                        top.EnodeOperands[0] = oldLHS.EnodeOperands[0];
                        top.EnodeOperands[1] = oldLHS;
                        oldLHS.EqnOperation = KindsDimensions.RootOperation;
                        oldLHS.EnodeArity = 1;
                        oldLHS.EnodeOperands[0] = oldRHS;
                    }
                    else if (p == 3)
                    {
                        top.EnodeOperands[0] = oldLHS.EnodeOperands[0];
                        top.EnodeOperands[1] = oldLHS;
                        oldLHS.EqnOperation = KindsDimensions.CubeRootOperation;
                        oldLHS.EnodeArity = 1;
                        oldLHS.EnodeOperands[0] = oldRHS;
                    }
                    else
                    {
                        top.EnodeOperands[0] = oldLHS.EnodeOperands[0];
                        top.EnodeOperands[1] = oldLHS;
                        oldLHS.EqnOperation = KindsDimensions.PowerOperation;
                        oldLHS.EnodeArity = 2;
                        oldLHS.EnodeOperands[0] = oldRHS;
                        var thePower = oldLHS.EnodeOperands[1]!;
                        var div = EnodeNewOp(cm, KindsDimensions.DivideOperation)!;
                        oldLHS.EnodeOperands[1] = div;
                        div.EnodeArity = 2;
                        div.EnodeOperands[0] = EnodeNewConstant(cm, Rvalues.FromInt(cm, 1, Wordings.EmptyWording));
                        div.EnodeOperands[0]!.GKBefore = KindsFloatingPoint.NewGk(cm.Kinds.KNumber);
                        div.EnodeOperands[0]!.EnodePromotion = 1;
                        div.EnodeOperands[1] = thePower;
                        div.EnodeOperands[1]!.GKBefore = KindsFloatingPoint.NewGk(cm.Kinds.KNumber);
                        div.EnodeOperands[1]!.EnodePromotion = 1;
                        div.GKBefore = KindsFloatingPoint.NewGk(cm.Kinds.KRealNumber);
                        div.GKAfter = KindsFloatingPoint.NewGk(cm.Kinds.KRealNumber);
                        div.RationalN = 1;
                        div.RationalM = p;
                        CompileValues.NoteThatKindIsUsed(cm, cm.Kinds.KRealNumber);
                    }
                }
                else if (op == AssertionsModule.ImplicitApplicationOperation)
                {
                    // Rearrange to apply the inverse function
                    var fnode = oldLHS.EnodeOperands[0]!;
                    if ((fnode.LeafSymbol is null) || (fnode.LeafSymbol.FunctionNotated is null))
                    {
                        LogEquationNode(cm, fnode);
                        InternalErrorException.Raise("not a function being applied", "inform7/assertions-module/Chapter 7/Equations.w", 1787);
                    }
                    var fbody = fnode.LeafSymbol!.FunctionNotated!;
                    var finv = ToPhraseFamily.Inverse(cm, fbody.HeadOfDefn);
                    if (finv is null) return 0;

                    EquationSymbol? evInverse = null;
                    for (var ev = cm.Assertions.StandardEquationSymbols; ev is not null; ev = ev.Next)
                        if (ev.FunctionNotated == finv)
                            evInverse = ev;

                    if (evInverse is null) return 0;

                    fnode.LeafSymbol = evInverse;

                    top.EnodeOperands[0] = oldLHS.EnodeOperands[1];
                    top.EnodeOperands[1] = oldLHS;
                    oldLHS.EnodeOperands[1] = oldRHS;
                }
                else
                {
                    // Rearrange a binary arithmetic operation
                    int promote = 0, newOp = KindsDimensions.PlusOperation;
                    if (EnodeCountVar(cm, oldLHS.EnodeOperands[1], toSolve) > 0) promote = 1;
                    switch (op)
                    {
                        case KindsDimensions.PlusOperation: newOp = KindsDimensions.MinusOperation; break;
                        case KindsDimensions.MinusOperation: newOp = KindsDimensions.PlusOperation; promote = 0; break;
                        case KindsDimensions.TimesOperation: newOp = KindsDimensions.DivideOperation; break;
                        case KindsDimensions.DivideOperation: newOp = KindsDimensions.TimesOperation; promote = 0; break;
                        default:
                            cm.Foundation.Log("%d\n", op);
                            InternalErrorException.Raise("strange operator in rearrangement", "inform7/assertions-module/Chapter 7/Equations.w", 1672);
                            break;
                    }
                    var E = oldLHS.EnodeOperands[1 - promote];
                    top.EnodeOperands[0] = oldLHS.EnodeOperands[promote];
                    top.EnodeOperands[1] = oldLHS;
                    oldLHS.EnodeOperands[0] = oldRHS;
                    oldLHS.EnodeOperands[1] = E;
                    oldLHS.EqnOperation = newOp;
                }
            }
            else
            {
                // Rearrange a unary operation
                var op = oldLHS.EqnOperation;
                switch (op)
                {
                    case KindsDimensions.NegateOperation:
                        top.EnodeOperands[0] = oldLHS.EnodeOperands[0];
                        top.EnodeOperands[1] = oldLHS;
                        oldLHS.EnodeOperands[0] = oldRHS;
                        break;
                    case KindsDimensions.RootOperation:
                    case KindsDimensions.RealRootOperation:
                        top.EnodeOperands[0] = oldLHS.EnodeOperands[0];
                        top.EnodeOperands[1] = oldLHS;
                        oldLHS.EqnOperation = KindsDimensions.TimesOperation;
                        oldLHS.EnodeArity = 2;
                        oldLHS.EnodeOperands[0] = oldRHS;
                        oldLHS.EnodeOperands[1] = oldRHS;
                        break;
                    case KindsDimensions.CubeRootOperation:
                        {
                            top.EnodeOperands[0] = oldLHS.EnodeOperands[0];
                            top.EnodeOperands[1] = oldLHS;
                            oldLHS.EqnOperation = KindsDimensions.TimesOperation;
                            oldLHS.EnodeArity = 2;
                            oldLHS.EnodeOperands[0] = oldRHS;
                            var sq = EnodeNewOp(cm, KindsDimensions.TimesOperation)!;
                            oldLHS.EnodeOperands[1] = sq;
                            sq.EnodeOperands[0] = oldRHS;
                            sq.EnodeOperands[1] = oldRHS;
                            break;
                        }
                    default: InternalErrorException.Raise("unanticipated operator in rearrangement", "inform7/assertions-module/Chapter 7/Equations.w", 1840); break;
                }
            }
        }

        return 1;
    }

    public static int EnodeCountVar(CompilerModule cm, EquationNode? tok, EquationSymbol? toSolve)
    {
        var c = 0;
        if (tok is null) return c;
        if ((tok.EqnType == AssertionsModule.SymbolEqn) && (tok.LeafSymbol == toSolve))
            return 1;
        for (var i = 0; i < tok.EnodeArity; i++)
            c += EnodeCountVar(cm, tok.EnodeOperands[i], toSolve);
        return c;
    }

    public static void PerformEquationInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc)
    {
        var nts = cm.Assertions.Nonterminals;
        var E = itc!.TextSupplyingTheCase;
        var WH = Wordings.EmptyWording;
        if (cm.Words.Preform.ParseNtAgainstWordRange(nts.EquationWhere, E) != 0)
        {
            E = nts.EquationWhere.GetRW(1);
            WH = nts.EquationWhere.GetRW(2);
        }
        var eqn = New(cm, E, 1);
        SetWherewithal(cm, eqn, WH);
        Examine(cm, eqn);
        LogEquationParsed(cm, eqn);
        for (var ev = eqn!.SymbolList; ev is not null; ev = ev.Next)
        {
            if (EqnRearrange(cm, eqn, ev) == 0)
                cm.Foundation.Log("Too hard to rearrange to solve for %W\n", ev.Name);
            else
            {
                cm.Foundation.Log("Rearranged to solve for %W:\n", ev.Name);
                LogEquationParsed(cm, eqn);
            }
        }
    }

    public static void Log(CompilerModule cm, Equation? eqn) => cm.Foundation.Log("{%W}", eqn!.EquationText);

    public static void LogEquationParsed(CompilerModule cm, Equation? eqn)
    {
        if (eqn is null) cm.Foundation.Log("<null>\n");
        else LogEquationNode(cm, eqn.ParsedEquation);
    }
}
