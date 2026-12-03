// Ported from Inform 7, values module: Chapter 4/Conditions and Phrases.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using LP = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesNonterminals
{
    private static int SConditionUncachedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SCondPureC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = Conditions.NewLOGICALAND(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 2: xp = Conditions.NewLOGICALAND(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 3: xp = Conditions.NewLOGICALOR(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 4: xp = Conditions.NewLOGICALOR(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 5: x = r[1]; xp = rp[1]; break;
            case 6: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SCondWithChronologyR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var tp = Occurrence.Parse(cm.Linguistics, w);
        if (tp is not null)
        {
            var rw = Occurrence.UnusedWording(tp);
            if (Wordings.Nonempty(rw) && cm.Words.Preform.ParseNtAgainstWordRange(SCondAtomic, rw) != 0)
            {
                var atomicCnd = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                var spec = atomicCnd;
                if (Node.Is(spec, (uint)CoreModule.ConstantNt))
                {
                    var ap = ARvalues.ToActionPattern(cm, spec);
                    spec = AConditions.NewActionTESTVALUE(cm, ap, w);
                }
                xp = Conditions.AttachHistoricRequirement(cm, spec, tp);
                return 1;
            }
        }
        return 0;
    }

    private int SCondAtomicC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = Conditions.Negate(cm, (ParseNode?)rp[1]); break;
            case 2: x = r[1]; xp = rp[1]; break;
            case 3: x = r[1]; xp = rp[1]; break;
            case 4: xp = Conditions.Negate(cm, (ParseNode?)rp[1]); break;
            case 5: x = r[1]; xp = rp[1]; break;
            case 6: xp = Conditions.Negate(cm, (ParseNode?)rp[1]); break;
            case 7: x = r[1]; xp = rp[1]; break;
            case 8: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SNonexistentialPhraseToDecideC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: return Preform.FailNonterminal;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: xp = Conditions.Negate(Module!, (ParseNode?)rp[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SExistentialPhraseToDecideC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: return Preform.FailNonterminal;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: xp = Conditions.Negate(Module!, (ParseNode?)rp[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int ExistentialVerbPhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int SPhraseToDecideR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.CondPhraseMc, w);
        if (p is not null)
        {
            var spec = Node.NewWithWords(cm.Syntax, (uint)CoreModule.PhraseToDecideValueNt, w);
            SPCond.AddIlist(cm, spec, p);
            var tval = Node.NewWithWords(cm.Syntax, (uint)CoreModule.TestValueNt, w);
            tval.Down = spec;
            xp = tval;
            return 1;
        }
        return 0;
    }

    private int SPhraseOptionInUseR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var idb = ImperativeFunctions.DefnBeingCompiled(cm);
        if (idb is not null)
        {
            var i = PhraseOptions.Parse(cm, idb, w);
            if (i >= 0)
            {
                xp = Conditions.NewTESTPHRASEOPTION(cm, i);
                return 1;
            }
        }
        return 0;
    }

    private static int SCommandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int SSayCommandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SAdaptiveTextC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: return Preform.FailNonterminal;
            case 1: xp = SPCond.SayVerb(cm, (VerbConjugation?)rp[1], r[1], null, w); break;
            case 2: xp = SPCond.SayAdjective(cm, (Adjective?)rp[1], w); break;
            case 3: xp = SPCond.SayVerb(cm, (VerbConjugation?)rp[1], r[1], null, w); break;
            case 4:
            case 5:
                {
                    var neg = 0;
                    if (r[1] != 0 || r[2] != 0) neg = 1;
                    xp = SPCond.SayVerb(cm, (VerbConjugation?)rp[2], neg, (VerbConjugation?)rp[1], w);
                    break;
                }
            case 6: xp = SPCond.SayAdjective(cm, (Adjective?)rp[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AdaptiveAdjectiveR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        if (Projects.GetLanguageOfPlay(Task.Project(cm)) == DefaultLanguage.Get(cm.Inflections, null))
            return 0;
        foreach (var adj in cm.Foundation.Memory.LoopOver<Adjective>())
        {
            var aw = Clusters.GetFormGeneral(cm.Inflections, adj.AdjectiveNames,
                Projects.GetLanguageOfPlay(Task.Project(cm)), 1, -1);
            if (cm.Words.Wordings.Match(aw, w))
            {
                x = 0;
                xp = adj;
                return 1;
            }
        }
        return 0;
    }

    private int SToPhraseR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.VoidPhraseMc, w);
        if (p is not null)
        {
            var spec = Node.NewWithWords(cm.Syntax, (uint)CoreModule.PhraseToDecideValueNt, w);
            SPCond.AddIlist(cm, spec, p);
            xp = spec;
            return 1;
        }
        return 0;
    }

    private int STextSubstitutionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.SayPhraseMc, w);
        if (p is not null)
        {
            var spec = Node.NewWithWords(cm.Syntax, (uint)CoreModule.PhraseToDecideValueNt, w);
            SPCond.AddIlist(cm, spec, p);
            xp = spec;
            return 1;
        }
        return 0;
    }
}

public static partial class SPCond
{
    public static ParseNode? SayAdjective(CompilerModule cm, Adjective? aph, Wording W)
    {
        var spec = Node.NewWithWords(cm.Syntax, (uint)CoreModule.PhraseToDecideValueNt, W);
        var inv = Invocations.New(cm, W);
        Invocations.InvokeAdaptiveAdjective(cm, inv, aph);
        spec.Down = InvocationLists.NewSingleton(cm, W, inv);
        return spec;
    }

    public static ParseNode? SayVerb(CompilerModule cm, VerbConjugation? vc, int neg, VerbConjugation? mvc, Wording W)
    {
        var spec = Node.NewWithWords(cm.Syntax, (uint)CoreModule.PhraseToDecideValueNt, W);
        var inv = Invocations.New(cm, W);
        Invocations.InvokeAdaptiveVerb(cm, inv, vc, mvc, neg);
        spec.Down = InvocationLists.NewSingleton(cm, W, inv);
        return spec;
    }

    /// <summary>
    /// Attaches to <paramref name="spec"/> an invocation list of the readings of the
    /// phrase(s) found in the lexicon (the alternatives of <paramref name="p"/>).
    /// </summary>
    public static void AddIlist(CompilerModule cm, ParseNode? spec, ParseNode? p)
    {
        for (; p is not null; p = p.NextAlternative)
        {
            var idb = (IdBody?)Quiddity.Lexicon.Lexicon.GetData(cm.Lexicon.Meaning.Get(p)!);
            var inv = ParseInvocations.ResultsAsInvocation(cm, idb, p);
            if (IDTypeData.IsThePrimordialSay(cm, idb!.TypeData) == 0 &&
                Rvalues.IsCONSTANTOfKind(cm, Invocations.GetTokenAsParsed(cm, inv, 0), cm.Kinds.KText) != 0)
                continue;
            spec!.Down ??= InvocationLists.New(cm, Node.GetText(spec));
            spec.Down!.Down = InvocationLists.AddAlternative(cm, spec.Down.Down, inv);
        }

        var len = InvocationLists.Length(cm, spec!.Down!.Down);
        if (len >= ValuesModule.MaxInvocationsPerPhrase)
        {
            // Issue overcomplicated phrase problem
            spec.Down.Down!.Next = null;
            Node.SetText(spec, Node.GetText(cm.Syntax.CurrentSentence));
            LP.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("BelievedImpossible", "inform7/values-module/Chapter 4/Conditions and Phrases.w", 312));
            LP.IssueProblemSegment(cm.Problems,
                "In %1, the phrase being constructed is just too " +
                "long and complicated, and will need to be simplified. (This " +
                "sometimes happens with a 'say', or a piece of text, containing " +
                "many text substitutions in succession: if so, it may be worth " +
                "defining some more powerful text substitutions - for instance " +
                "writing 'To say super-duper: ...', giving the gory details, " +
                "and then using the single substitution '[super-duper]' in the " +
                "original phrase.");
            LP.IssueProblemEnd(cm.Problems);
        }
        else if (len > 0)
            spec.Down.Down = InvocationLists.Sort(cm, spec.Down.Down);
    }
}
