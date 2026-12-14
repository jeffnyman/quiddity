// Ported from Inform 7, if module: Chapter 4/Action Name Names.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>action_naming_data</c>.</summary>
public sealed class ActionNamingData
{
    public Noun? AsNoun;
    public Wording PresentName;
    public Wording PastName;
    public int ItOptional;
    public int Abbreviable;
}

public sealed partial class IFNonterminals
{
    private int ActionNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ActionRulebookConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ActionNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        foreach (var an in cm.Foundation.Memory.LoopOver<ActionName>())
            if (cm.Words.Wordings.Match(w, ActionNameNames.Tensed(cm, an, Lcon.IsTense)))
            {
                xp = an;
                return 1;
            }
        foreach (var an in cm.Foundation.Memory.LoopOver<ActionName>())
            if (cm.Words.Preform.ParseNtAgainstWordRange(ActionOptionalTrailingPrepositions, ActionNameNames.Tensed(cm, an, Lcon.IsTense)) != 0)
            {
                var SHW = ActionOptionalTrailingPrepositions.GetRW(1);
                if (cm.Words.Wordings.Match(w, SHW))
                {
                    xp = an;
                    return 1;
                }
            }
        return 0;
    }

    private int ActionOptionalTrailingPrepositionsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class ActionNameNames
{
    public static void Baptise(CompilerModule cm, ActionName? an, Wording W)
    {
        an!.NamingData.PresentName = W;
        an.NamingData.PastName = PastParticiples.PasturiseWording(cm.Inflections, an.NamingData.PresentName);
        an.NamingData.ItOptional = 1;
        an.NamingData.Abbreviable = 0;
        var wa = PreformUtilities.Merge(cm.If.Nonterminals.ActionNameConstruction, 0,
            cm.Words.WordAssemblages.FromWording(W));
        var AW = cm.Words.WordAssemblages.ToWording(wa);
        an.NamingData.AsNoun = Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
            LexiconModule.MiscellaneousMC, ARvalues.FromActionName(cm, an), Task.LanguageOfSyntax(cm));
        Vocabulary.SetFlags(cm.Words.Lexer.Word(Wordings.FirstWn(W))!, (uint)ValuesModule.ActionParticipleMc);
        foreach (var an2 in cm.Foundation.Memory.LoopOver<ActionName>())
            if (an != an2)
                if (ActionNamesOverlap(cm, an, an2) != 0)
                {
                    an.NamingData.ItOptional = 0;
                    an2.NamingData.ItOptional = 0;
                }
        ActionsPlugin.NoticeNewActionName(cm, an);
    }

    public static void SetIrregularPast(CompilerModule cm, ActionName? an, Wording C)
    {
        if (Wordings.Length(C) != 1)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                ActionsSigils.P("PM_MultiwordPastParticiple", "Action Name Names.w", 57),
                "a past participle must be given as a single word",
                "even if the action name itself is longer than that. (For instance, " +
                "the action name 'hanging around until' should have past participle " +
                "given just as 'hung'; I can already deduce the rest.)");
        // Upstream acts on the action being parsed, not on an.
        var being = cm.If.AnBeingParsed!;
        var W = being.NamingData.PastName;
        var feeds = cm.Words.Feeds;
        var id = feeds.Begin();
        feeds.FeedWording(C);
        if (Wordings.Length(W) > 1) feeds.FeedWording(Wordings.TrimFirstWord(W));
        being.NamingData.PastName = feeds.End(id);
    }

    public static Wording Tensed(CompilerModule cm, ActionName? an, int tense)
    {
        if (tense == Lcon.IsTense) return an!.NamingData.PresentName;
        if (tense == Lcon.HasbeenTense) return an!.NamingData.PastName;
        InternalErrorException.Raise("action tense unsupported", "inform7/if-module/Chapter 4/Action Name Names.w", 75);
        return an!.NamingData.PresentName;
    }

    public static void Log(CompilerModule cm, ActionName? an)
    {
        if (an is null) cm.Foundation.Log("<null-action-name>");
        else cm.Foundation.Log("%W", Tensed(cm, an, Lcon.IsTense));
    }

    public static int ActionNamesOverlap(CompilerModule cm, ActionName? an1, ActionName? an2)
    {
        var W = an1!.NamingData.PresentName;
        var XW = an2!.NamingData.PresentName;
        var lexer = cm.Words.Lexer;
        var pronoun = cm.Linguistics.Nonterminals.ObjectPronoun;
        for (int i = Wordings.FirstWn(W), j = Wordings.FirstWn(XW);
            i <= Wordings.LastWn(W) && j <= Wordings.LastWn(XW);
            i++, j++)
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(pronoun, Wordings.OneWord(i)) != 0 && lexer.CompareWords(i + 1, j)) return 1;
            if (cm.Words.Preform.ParseNtAgainstWordRange(pronoun, Wordings.OneWord(j)) != 0 && lexer.CompareWords(j + 1, i)) return 1;
            if (!lexer.CompareWords(i, j)) return 0;
        }
        return 0;
    }

    public static int NonItLength(CompilerModule cm, ActionName? an)
    {
        var s = 0;
        var W = an!.NamingData.PresentName;
        for (var k = Wordings.FirstWn(W); k <= Wordings.LastWn(W); k++)
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.ObjectPronoun, Wordings.OneWord(k)) == 0)
                s++;
        return s;
    }

    public static int ItOptional(CompilerModule cm, ActionName? an) => an!.NamingData.ItOptional;

    public static void MakeAbbreviable(CompilerModule cm, ActionName? an) => an!.NamingData.Abbreviable = 1;

    public static int Abbreviable(CompilerModule cm, ActionName? an) => an!.NamingData.Abbreviable;

    public static Wording RulebookName(CompilerModule cm, ActionName? an, int RB)
    {
        var N = 0;
        switch (RB)
        {
            case RuntimeModule.CheckRbHl: N = 0; break;
            case RuntimeModule.CarryOutRbHl: N = 1; break;
            case RuntimeModule.ReportRbHl: N = 2; break;
            default: InternalErrorException.Raise("unimplemented action rulebook", "inform7/if-module/Chapter 4/Action Name Names.w", 159); break;
        }
        var wa = PreformUtilities.Merge(cm.If.Nonterminals.ActionRulebookConstruction, N,
            cm.Words.WordAssemblages.FromWording(Tensed(cm, an, Lcon.IsTense)));
        return cm.Words.WordAssemblages.ToWording(wa);
    }

    public static ActionName? LongestNounless(CompilerModule cm, Wording W, int tense, ref int posn)
    {
        foreach (var an in cm.Foundation.Memory.LoopOver<ActionName>())
            if (IfActionSemantics.CanHaveNoun(cm, an) == 0)
            {
                var AW = Tensed(cm, an, tense);
                if (cm.Words.Wordings.StartsWith(W, AW))
                {
                    posn = Wordings.FirstWn(W) + Wordings.Length(AW);
                    return an;
                }
            }
        return null;
    }
}
