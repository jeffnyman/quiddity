// Ported from Inform 7, assertions module: Chapter 6/Focus and Outcome.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>focus</c>.</summary>
public sealed class Focus
{
    public Kind? FocusKind;
}

/// <summary>Upstream's <c>outcomes</c>.</summary>
public sealed class Outcomes
{
    public Kind? OutcomeKind;
    public int DefaultOutcomeDeclared;
    public int DefaultRuleOutcome;
    public RulebookOutcome? DefaultNamedOutcome;
    public List<RulebookOutcome>? NamedOutcomes;
}

/// <summary>Upstream's <c>rulebook_outcome</c>.</summary>
public sealed class RulebookOutcome : Allocated
{
    public NamedRulebookOutcome? OutcomeName;
    public int KindOfOutcome;
}

/// <summary>Upstream's <c>named_rulebook_outcome</c>.</summary>
public sealed class NamedRulebookOutcome : Allocated
{
    public Noun? Name;
    public NroCompilationData CompilationData = new();
}

public sealed partial class AssertionsModule
{
    public const int NoOutcome = 0; // NO_OUTCOME
    public const int SuccessOutcome = 1; // SUCCESS_OUTCOME
    public const int FailureOutcome = 2; // FAILURE_OUTCOME

    public Outcomes? OutcomesBeingParsed; // outcomes_being_parsed
}

public sealed partial class AssertionsNonterminals
{
    private int NamedRulebookOutcomeR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, LexiconModule.MiscellaneousMC, w);
        if (Rvalues.IsCONSTANTOfKind(cm, p, cm.Kinds.KRulebookOutcome) != 0)
        {
            xp = Rvalues.ToNamedRulebookOutcome(cm, p);
            return 1;
        }
        return 0;
    }

    private int RulebookPropertyC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: break;
            case 1: break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), FocusAndOutcome.P("PM_NonOutcomeProperty", 304),
                    "the only properties of a rulebook are its outcomes",
                    "for the time being at least.");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RulebookDefaultOutcomeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                var outs = cm.Assertions.OutcomesBeingParsed!;
                if (outs.DefaultOutcomeDeclared != 0)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), FocusAndOutcome.P("PM_DefaultOutcomeTwice", 295),
                        "the default outcome for this rulebook has already been declared",
                        "and this is something which can only be done once.");
                }
                else
                {
                    outs.DefaultOutcomeDeclared = 1;
                    outs.DefaultRuleOutcome = r[1];
                }
                break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), FocusAndOutcome.P("PM_BadDefaultOutcome", 309),
                    "the default outcome given for the rulebook isn't what I expected",
                    "which would be one of 'default success', 'default failure' or " +
                    "'default no outcome'.");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RulebookOutcomeListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return Module!.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1: x = 0; break;
            case 2: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RulebookOutcomeTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; break;
            case 1: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RulebookOutcomeSettingEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; xp = null; return cm.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1:
                {
                    var OW = FormOfNamedRuleOutcome.GetRW(1);
                    var koo = r[1];
                    var def = 0;
                    if (koo >= 100) { koo -= 100; def = 1; }
                    FocusAndOutcome.FreshOutcome(cm, cm.Assertions.OutcomesBeingParsed, OW, koo, def);
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int FormOfNamedRuleOutcomeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1] + 100; break;
            case 1: x = r[1] + 100; break;
            case 2: x = r[1]; break;
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    FocusAndOutcome.P("PM_BadOutcomeClarification", 316),
                    "the bracketed clarification isn't what I expected",
                    "which would be one of '(success)', '(failure)' or '(no outcome)'.");
                x = AssertionsModule.FailureOutcome;
                break;
            case 4: x = AssertionsModule.SuccessOutcome; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RuleOutcomeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.SuccessOutcome; break;
            case 1: x = AssertionsModule.FailureOutcome; break;
            case 2: x = AssertionsModule.NoOutcome; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class FocusAndOutcome
{
    private const string SourceFile = "inform7/assertions-module/Chapter 6/Focus and Outcome.w";

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static int ActionFocus(CompilerModule cm, Focus? foc)
    {
        var KActionName = cm.If.KActionName;
        if ((foc is not null) && (KActionName is not null) && KindsOps.Eq(foc.FocusKind, KActionName))
            return 1;
        return 0;
    }

    public static Kind? GetFocusParameterKind(CompilerModule cm, Focus? foc) => foc!.FocusKind;

    public static void InitialiseFocus(CompilerModule cm, Focus? foc, Kind? K) => foc!.FocusKind = K;

    public static void FocusOnNothing(CompilerModule cm, Focus? foc) => foc!.FocusKind = cm.Kinds.KNil;

    public static RulebookOutcome? RboFromContext(CompilerModule cm, NamedRulebookOutcome? nro, IdBody? idb)
    {
        if (idb is not null)
        {
            foreach (var B in cm.Foundation.Memory.LoopOver<Rulebook>())
            {
                var outs = Rulebooks.GetOutcomes(cm, B)!;
                if (BookingLists.ContainsPh(cm, B.Contents, idb) != 0)
                {
                    foreach (var ro in outs.NamedOutcomes!)
                        if (ro.OutcomeName == nro)
                            return ro;
                }
            }
        }
        return null;
    }

    public static Rulebook? RulebookNotSupporting(CompilerModule cm, NamedRulebookOutcome? nro, IdBody? idb)
    {
        if (idb is not null)
        {
            foreach (var B in cm.Foundation.Memory.LoopOver<Rulebook>())
            {
                var outs = Rulebooks.GetOutcomes(cm, B)!;
                if (BookingLists.ContainsPh(cm, B.Contents, idb) != 0)
                {
                    var okay = false;
                    foreach (var ro in outs.NamedOutcomes!)
                        if (ro.OutcomeName == nro)
                            okay = true;
                    if (!okay) return B;
                }
            }
        }
        return null;
    }

    public static void InitialiseOutcomes(CompilerModule cm, Outcomes? outs, Kind? K, int def)
    {
        outs!.OutcomeKind = K;
        outs.DefaultOutcomeDeclared = 0;
        outs.DefaultRuleOutcome = def;
        outs.DefaultNamedOutcome = null;
        outs.NamedOutcomes = [];
    }

    public static void SetDefaultOutcome(CompilerModule cm, Outcomes? outs, int def) => outs!.DefaultRuleOutcome = def;

    public static Kind? GetOutcomeKind(CompilerModule cm, Outcomes? outs) => outs!.OutcomeKind;

    public static NamedRulebookOutcome? RbnoByName(CompilerModule cm, Wording W)
    {
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, LexiconModule.MiscellaneousMC, W);
        if (Rvalues.IsCONSTANTOfKind(cm, p, cm.Kinds.KRulebookOutcome) != 0)
            return Rvalues.ToNamedRulebookOutcome(cm, p);

        var nro = cm.Foundation.Memory.Create<NamedRulebookOutcome>();
        nro.Name = Nouns.NewProperNoun(cm.Linguistics, W, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
            LexiconModule.MiscellaneousMC, Rvalues.FromNamedRulebookOutcome(cm, nro), Task.LanguageOfSyntax(cm));
        nro.CompilationData = RTRulebooks.NewNroCompilationData(cm, nro)!;
        return nro;
    }

    public static void FreshOutcome(CompilerModule cm, Outcomes? outs, Wording OW, int koo, int def)
    {
        if (AssertionsCreator.VetNameForNoun(cm, OW) == 0) return;
        if (def != 0)
        {
            if (outs!.DefaultNamedOutcome is not null)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_DefaultNamedOutcomeTwice", 205),
                    "at most one of the named outcomes from a rulebook can be the default",
                    "and here we seem to have two.");
                return;
            }
            if (outs.DefaultOutcomeDeclared != 0)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_DefaultOutcomeAlready", 212),
                    "the default outcome for this rulebook has already been declared",
                    "and this is something which can only be done once.");
                return;
            }
        }
        var nro = RbnoByName(cm, OW);
        if (nro is not null)
        {
            foreach (var existing in outs!.NamedOutcomes!)
                if (existing.OutcomeName == nro)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_DuplicateOutcome", 224),
                        "this duplicates a previous assignment of the same outcome",
                        "and to the same rulebook.");
                    return;
                }
        }
        var ro = cm.Foundation.Memory.Create<RulebookOutcome>();
        ro.OutcomeName = nro;
        ro.KindOfOutcome = koo;
        if (def != 0)
        {
            outs!.DefaultNamedOutcome = ro;
            outs.DefaultOutcomeDeclared = 1;
        }
        outs!.NamedOutcomes!.Add(ro);
    }

    public static void ParseProperties(CompilerModule cm, Rulebook? B, Wording W)
    {
        cm.Assertions.OutcomesBeingParsed = B!.MyOutcomes;
        cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.RulebookProperty, W);
    }
}
