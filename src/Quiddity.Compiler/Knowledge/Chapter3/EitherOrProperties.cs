// Ported from Inform 7, knowledge module: Chapter 3/Either-Or Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>either_or_property_data</c>.</summary>
public sealed class EitherOrPropertyData : Allocated
{
    public Property? Negation;
    public int IsDefault;
    public ParseNode? WhereNegated;
    public Adjective? AsAdjective;
    public CommandGrammar? EoParsingGrammar; // conditional upstream
}

public static partial class EitherOrProperties
{
    private const string Section = "Chapter 3/Either-Or Properties.w";

    public static EitherOrPropertyData? NewEoData(CompilerModule cm, Property? prn)
    {
        var eod = cm.Foundation.Memory.Create<EitherOrPropertyData>();
        eod.Negation = null;
        eod.IsDefault = 0;
        eod.WhereNegated = null;
        eod.AsAdjective = null;
        eod.EoParsingGrammar = null;
        return eod;
    }

    public static Property? Obtain(CompilerModule cm, Wording W, InferenceSubject? subj)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, W) != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_KindAdjectiveClash", Section, 58),
                "this tries to create a new either/or adjective with the same name " +
                "as an existing kind",
                "which isn't allowed. For example, 'A hopper can be a container.' is " +
                "not allowed because something either is, or is not, a 'container', " +
                "and that can never change during play. 'Container' is a kind, and " +
                "those are fixed. 'A hopper is a container' would be allowed, because " +
                "that makes a definite statement.");
            return null;
        }
        var prn = Properties.Obtain(cm, W, 0);
        var K = KindSubjects.ToKind(cm, subj);
        EitherOrPropertyAdjectives.CreateForProperty(cm, prn, W, K);
        return prn;
    }

    public static Property? NewNameless(CompilerModule cm, TextStream? identifierText)
    {
        var R = Hierarchy.CompletionPackage(cm, RuntimeModule.PropertiesHap);
        var prn = Properties.Create(cm, Wordings.EmptyWording, R, null, 1, identifierText);
        RTProperties.DontShowInIndex(cm, prn);
        EitherOrPropertyAdjectives.CreateForProperty(cm, prn, Wordings.EmptyWording, cm.Kinds.KObject);
        prn!.InterLevelOnly = 1;
        return prn;
    }

    public static void MakePair(CompilerModule cm, Property? prn, Property? neg)
    {
        if (prn is null || prn.EitherOrData is null) InternalErrorException.Raise("non-EO property", "inform7/knowledge-module/Chapter 3/Either-Or Properties.w", 101);
        if (neg is null || neg.EitherOrData is null) InternalErrorException.Raise("non-EO property", "inform7/knowledge-module/Chapter 3/Either-Or Properties.w", 102);
        if (GetNegation(cm, prn) is not null || GetNegation(cm, neg) is not null)
        {
            if (GetNegation(cm, prn) != neg || GetNegation(cm, neg) != prn)
            {
                PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteProperty(cm, 2, prn);
                CoreProblems.QuoteProperty(cm, 3, neg);
                if (GetNegation(cm, prn) is not null)
                {
                    CoreProblems.QuoteProperty(cm, 4, prn);
                    CoreProblems.QuoteProperty(cm, 5, GetNegation(cm, prn));
                }
                else
                {
                    CoreProblems.QuoteProperty(cm, 4, neg);
                    CoreProblems.QuoteProperty(cm, 5, GetNegation(cm, neg));
                }
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_BrokenNegationPair", Section, 118));
                PM.IssueProblemSegment(cm.Problems,
                    "In %1, you proposed to set up the properties '%2' and '%3' as " +
                    "opposites of each other. But I can't allow that, because '%4' " +
                    "already has an opposite in another context ('%5').");
                PM.IssueProblemEnd(cm.Problems);
                return;
            }
            if (prn!.EitherOrData!.IsDefault != 0)
            {
                PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteProperty(cm, 2, prn);
                CoreProblems.QuoteProperty(cm, 3, neg);
                PM.QuoteSource(cm.Problems, 4, prn.EitherOrData.WhereNegated);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_TransposedNegationPair", Section, 132));
                PM.IssueProblemSegment(cm.Problems,
                    "In %1, you proposed to set up the properties '%2' and '%3' as " +
                    "opposites of each other. But I can't allow that, because they " +
                    "are already set up as opposites, but the other way around. " +
                    "(This matters because it affects whether things not explicitly " +
                    "said to be either should be %2 or %3. Here you imply %3 is the " +
                    "default, but in the previous declaration %4, %2 was.) Putting these " +
                    "two property names the other way around should fix it.");
                PM.IssueProblemEnd(cm.Problems);
                return;
            }
            return;
        }
        prn!.EitherOrData!.Negation = neg;
        neg!.EitherOrData!.Negation = prn;
        prn.EitherOrData.IsDefault = 0;
        neg.EitherOrData.IsDefault = 1;
        prn.EitherOrData.WhereNegated = cm.Syntax.CurrentSentence;
        neg.EitherOrData.WhereNegated = cm.Syntax.CurrentSentence;
        RTProperties.StoreInNegation(cm, neg);
    }

    public static void VetUseAsNonDefaultProperty(CompilerModule cm, Property? prn)
    {
        if (prn is null || prn.EitherOrData is null) return;
        if (prn.EitherOrData.IsDefault != 0)
        {
            PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            CoreProblems.QuoteProperty(cm, 2, prn);
            CoreProblems.QuoteProperty(cm, 3, GetNegation(cm, prn));
            PM.QuoteSource(cm.Problems, 4, prn.EitherOrData.WhereNegated);
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_TransposedNegationPair2", Section, 164));
            PM.IssueProblemSegment(cm.Problems,
                "In %1, you proposed to set up the property '%2' as something which " +
                "is sometimes held and sometimes not, but by default is not. However, " +
                "that clashes with the existing declaration %4, which establishes " +
                "that %2 is the opposite of %3, and is held by default. (The " +
                "simplest way to fix this is just to change '%2' to '%3' in your " +
                "sentence here.)");
            PM.IssueProblemEnd(cm.Problems);
        }
    }

    public static Property? GetNegation(CompilerModule cm, Property? prn)
    {
        if (prn is null || prn.EitherOrData is null) return null;
        return prn.EitherOrData.Negation;
    }

    public static CommandGrammar? GetParsingGrammar(CompilerModule cm, Property? prn)
    {
        if (prn is null || prn.EitherOrData is null) return null;
        return prn.EitherOrData.EoParsingGrammar;
    }

    public static void SetParsingGrammar(CompilerModule cm, Property? prn, CommandGrammar? cg)
    {
        if (prn is null || prn.EitherOrData is null) InternalErrorException.Raise("non-EO property", "inform7/knowledge-module/Chapter 3/Either-Or Properties.w", 193);
        prn!.EitherOrData!.EoParsingGrammar = cg;
    }

    public static Adjective? AsAdjective(CompilerModule cm, Property? prn)
    {
        if (prn is null || prn.EitherOrData is null) InternalErrorException.Raise("non-EO property", "inform7/knowledge-module/Chapter 3/Either-Or Properties.w", 199);
        return prn!.EitherOrData!.AsAdjective;
    }

    public static void Assert(CompilerModule cm, Property? prn, InferenceSubject? owner, int parity, int certainty)
    {
        var prop = AdjectivalPredicates.NewAtomOnX(cm, AsAdjective(cm, prn), parity != 0 ? 0 : 1);
        Knowledge.Assert.TrueAbout(cm, prop, owner, certainty);
    }
}
