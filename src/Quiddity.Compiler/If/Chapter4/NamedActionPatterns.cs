// Ported from Inform 7, if module: Chapter 4/Named Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>named_action_pattern</c>.</summary>
public sealed class NamedActionPattern : Allocated
{
    public Noun? AsNoun;
    public List<NamedActionPatternEntry>? Patterns; // upstream: of named_action_pattern_entry
    public Wording TextOfDeclaration;
    public NapCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>named_action_pattern_entry</c>.</summary>
public sealed class NamedActionPatternEntry : Allocated
{
    public ActionPattern? Behaviour;
    public ParseNode? WhereDecided;
}

public sealed partial class IFNonterminals
{
    private int NamedActionPatternR(Wording w, ref int x, ref object? xp)
    {
        var nap = NamedActionPatterns.ByName(Module!, w);
        if (nap is not null)
        {
            xp = nap;
            return 1;
        }
        return 0;
    }
}

public static partial class NamedActionPatterns
{
    public static void Characterise(CompilerModule cm, ActionPattern? ap, Wording W)
    {
        cm.Foundation.LogIf(IFModule.ActionPatternParsingDa, "Characterising the action:\n$A...as %W\n", ap, W);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.Article, W) != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                ActionsSigils.P("PM_NamedAPIsArticle", "Named Action Patterns.w", 30),
                "there's only an article here",
                "not a name, so I'm not sure what this action is supposed to be.");
            return;
        }
        if (APClauses.Spec(cm, ap, IFModule.ActorApClause) is not null)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                ActionsSigils.P("PM_NamedAPWithActor", "Named Action Patterns.w", 37),
                "behaviour characterised by named action patterns can only specify the action",
                "not the actor: as a result, it cannot include requests to other people to " +
                "do things.");
            return;
        }
        Add(cm, ap, W);
    }

    public static NamedActionPattern? Add(CompilerModule cm, ActionPattern? ap, Wording W)
    {
        var nap = ByName(cm, W) ?? New(cm, W)!;
        var nape = cm.Foundation.Memory.Create<NamedActionPatternEntry>();
        nape.Behaviour = ap;
        nape.WhereDecided = cm.Syntax.CurrentSentence;
        nap.Patterns!.Add(nape);
        return nap;
    }

    public static NamedActionPattern? ByName(CompilerModule cm, Wording W)
    {
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, (uint)ValuesModule.NamedApMc, W);
        if (p is not null) return ARvalues.ToNamedActionPattern(cm, p);
        return null;
    }

    public static NamedActionPattern? New(CompilerModule cm, Wording W)
    {
        var nap = cm.Foundation.Memory.Create<NamedActionPattern>();
        nap.Patterns = [];
        nap.TextOfDeclaration = W;
        nap.CompilationData = RTNamedActionPatterns.New(cm, nap)!;
        nap.AsNoun = Nouns.NewProperNoun(cm.Linguistics, W, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
            (uint)ValuesModule.NamedApMc, ARvalues.FromNamedActionPattern(cm, nap), Task.LanguageOfSyntax(cm));
        return nap;
    }

    public static int CoversAction(CompilerModule cm, NamedActionPattern? nap, ActionName? an)
    {
        if (nap is not null)
            foreach (var nape in nap.Patterns!)
                if (ActionPatterns.CoversAction(cm, nape.Behaviour, an) != 0)
                    return 1;
        return 0;
    }
}
