// Ported from Inform 7, linguistics module: Chapter 4/Noun Phrases.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>Noun phrases (upstream's <c>NounPhrases::</c>).</summary>
public static class NounPhrases
{
    public static ParseNode? AddArt(LinguisticsModule m, ParseNode? p, ArticleUsage? au)
    {
        m.Annot.Article.Set(p!, au);
        return p;
    }

    public static ParseNode AnnotateByArticles(LinguisticsModule m, ParseNode rawNp)
    {
        m.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NpArticled, Node.GetText(rawNp));
        var model = (ParseNode)m.Words.Nonterminals.MostRecentResultP!;
        Node.SetText(rawNp, Node.GetText(model));
        m.Annot.Article.Set(rawNp, m.Annot.Article.Get(model));
        return rawNp;
    }
}

public sealed partial class LinguisticsNonterminals
{
    private int NpUnparsedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = Diagrams.NewUnparsedNoun(M, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NpExistentialC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = Diagrams.NewDefective(M, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NpArticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return M.PreformLookaheadMode ? 1 : 0;
            case 1: x = 0; xp = NounPhrases.AddArt(M, (ParseNode?)rp[3], (ArticleUsage?)rp[2]); break;
            case 2: x = 0; xp = NounPhrases.AddArt(M, (ParseNode?)rp[3], (ArticleUsage?)rp[2]); break;
            case 3: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NpPronounOrArticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return M.PreformLookaheadMode ? 1 : 0;
            case 1: x = 0; xp = Diagrams.NewPronoun(M, w, (PronounUsage?)rp[1]); break;
            case 2: x = 0; xp = NounPhrases.AddArt(M, (ParseNode?)rp[3], (ArticleUsage?)rp[2]); break;
            case 3: x = 0; xp = NounPhrases.AddArt(M, (ParseNode?)rp[3], (ArticleUsage?)rp[2]); break;
            case 4: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int NpAsSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[2]; xp = rp[2]; break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int NpAsObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int NpRelativePhraseLimitedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: return Preform.FailNonterminal;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int NpRelativePhraseUnlimitedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ProbableParticipleR(Wording w, ref int x, ref object? xp)
    {
        if (M.Words.Vocabulary.TestFlags(Wordings.FirstWn(w), Vocabulary.IngMC) != 0)
        {
            if (M.Words.Preform.ParseNtAgainstWordRange(NonParticiples, w) != 0) return 0;
            return 1;
        }
        return 0;
    }

    private int NpRelativePhraseImplicitC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
                if (!M.IfModulePresent) return 0;
                x = 0;
                xp = Diagrams.NewImpliedRelationship(M, w, M.RWearing);
                break;
            case 1:
                if (!M.IfModulePresent) return 0;
                x = 0;
                xp = Diagrams.NewImpliedRelationship(M, w, M.RCarrying);
                break;
            case 2:
                if (!M.IfModulePresent) return 0;
                x = 0;
                xp = Diagrams.NewImpliedRelationship(M, w, M.RCarrying);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NpRelativePhraseExplicitC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: return Preform.FailNonterminal;
            case 1: return Preform.FailNonterminal;
            case 2:
                {
                    var rel = VerbMeanings.GetRegularMeaningOfForm(M,
                        Verbs.FindForm(M.PermittedVerb, (Preposition?)rp[1], null));
                    if (rel is null) return 0;
                    xp = Diagrams.NewRelationship(M, w, VerbMeanings.ReverseVMT(M, rel), (ParseNode?)rp[2]);
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NpNonrelativeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return M.PreformLookaheadMode ? 1 : 0;
            case 1: x = 0; xp = Diagrams.NewCalled(M, NpNonrelative.RangeResult[1], (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 2: x = 0; xp = Diagrams.NewWith(M, r[2], (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 3: x = 0; xp = Diagrams.NewAnd(M, r[2], (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 4: x = r[1]; xp = rp[1]; break;
            case 5: x = 0; xp = Diagrams.NewPronoun(M, w, (PronounUsage?)rp[1]); break;
            case 6: x = 0; xp = Diagrams.NewPronoun(M, w, (PronounUsage?)rp[1]); break;
            case 7: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int NpOperandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: return Preform.FailNonterminal;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NpWithOrHavingTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
            case 1:
            case 2:
                x = 0;
                xp = null;
                return Preform.FailNonterminal + Wordings.Delta(NpWithOrHavingTail.RangeResult[1], w);
            case 3: x = Wordings.FirstWn(NpWithOrHavingTail.RangeResult[1]); xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NpNewPropertyC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = Diagrams.NewPropertyList(M, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int NpKindPhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NpKindPhraseUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = Diagrams.NewKind(M, w, null); break;
            case 1: x = 0; xp = Diagrams.NewKind(M, w, (ParseNode?)rp[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }
}
