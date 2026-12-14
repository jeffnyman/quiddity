// Ported from Inform 7, assertions module: Chapter 5/Adjectival Definition Family.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>definition</c>.</summary>
public sealed class Definition : Allocated
{
    public ParseNode? DefinitionNode;
    public ParseNode? Node;
    public int Format;
    public Wording ConditionToMatch;
    public Wording DomainCalling;
    public AdjectiveMeaning? AmOfDef;
}

public sealed partial class AssertionsModule
{
    public const int DefinedPositively = 1; // DEFINED_POSITIVELY
    public const int DefinedNegatively = -1; // DEFINED_NEGATIVELY
    public const int DefinedPhrasally = 0; // DEFINED_PHRASALLY
    public const int DefinedInSomeWayNotYetKnown = -2; // DEFINED_IN_SOME_WAY_NOT_YET_KNOWN

    public ImperativeDefnFamily? AdjectivalIdf; // adjectival_idf
}

public sealed partial class AssertionsNonterminals
{
    // Upstream's Preform variables for adjective definitions.
    public int CallingVal; // calling_NTMV
    public int AntonymVal; // antonym_NTMV

    private int DefinitionPreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int DefinitionHeaderC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int AdjectiveDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.DefinedPositively; break;
            case 1: x = AssertionsModule.DefinedNegatively; break;
            case 2: x = AssertionsModule.DefinedPhrasally; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AdjectiveDomainC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; CallingVal = 1; break;
            case 1: x = 0; CallingVal = 1; break;
            case 2: x = 0; CallingVal = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AdjectiveWordingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; AntonymVal = 1; break;
            case 1: x = 0; AntonymVal = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class AdjectivalDefinitionFamily
{
    private const string SourceFile = "inform7/assertions-module/Chapter 5/Adjectival Definition Family.w";

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static void CreateFamily(CompilerModule cm)
    {
        var f = ImperativeDefinitionFamilies.New(cm, Str.Literal("adjectival-idf"), 0)!;
        cm.Assertions.AdjectivalIdf = f;
        f.Methods!.Add(AssertionsModule.IdentifyImpDefnMtid, (ImpDefnMethod)Identify);
        f.Methods.Add(AssertionsModule.GivenBodyImpDefnMtid, (ImpDefnMethod)GivenBody);
        f.Methods.Add(AssertionsModule.AllowsEmptyImpDefnMtid, (ImpDefnIntMethod)AllowsEmpty);
        f.Methods.Add(AssertionsModule.CompileImpDefnMtid, (ImpCompileMethod)Compile);
    }

    public static void Identify(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id)
    {
        var W = Node.GetText(id!.At);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.DefinitionPreamble, W) != 0)
        {
            id.Family = cm.Assertions.AdjectivalIdf;
            var at = id.At!;
            if ((at.Next is not null) && (at.Down is null) &&
                (Node.GetType(at.Next) == Startup.ImperativeNt))
            {
                ImperativeSubtrees.AcceptBody(cm, at.Next);
                Node.SetType(at.Next, (uint)CoreModule.DefnContNt);
            }
            LookForHeaders(cm, at);
        }
    }

    public static int AllowsEmpty(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) => 1;

    public static void GivenBody(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id)
    {
        var body = id!.BodyOfDefn!;

        IDTypeData.SetMor(cm, body.TypeData, AssertionsModule.DecidesConditionMor, null);

        var CALLW = Wordings.EmptyWording;
        Kind? K = null;
        AdjectivesByPhrase.DefineAdjectiveByPhrase(cm, id.At, body, ref CALLW, ref K);
        Frames.EnableIt(cm, body.CompilationData.IdStackFrame, CALLW, K);
    }

    public static void Compile(CompilerModule cm, ImperativeDefnFamily? self, ref int totalPhrasesCompiled, int totalPhrasesToCompile)
    {
        foreach (var id in cm.Foundation.Memory.LoopOver<ImperativeDefn>())
            if (id.Family == cm.Assertions.AdjectivalIdf)
            {
                RTAdjectives.MakeAdjectivePhrasePackage(cm, id.BodyOfDefn);
                CompileImperativeDefn.NotFromPhrase(cm, id.BodyOfDefn, ref totalPhrasesCompiled,
                    totalPhrasesToCompile, null, null);
            }
        RTAdjectives.Compile(cm);
    }

    public static void LookForHeaders(CompilerModule cm, ParseNode? p)
    {
        var nts = cm.Assertions.Nonterminals;
        if (Node.GetType(p) == Startup.ImperativeNt)
            if (cm.Words.Preform.ParseNtAgainstWordRange(nts.DefinitionHeader, Node.GetText(p)) != 0)
            {
                ParseNode? q;
                if (Node.GetType(p!.Next) == (uint)CoreModule.DefnContNt) q = p.Next;
                else q = (p.Down is not null) ? p.Down.Down : null;

                var DNW = Wordings.EmptyWording;
                var CALLW = Wordings.EmptyWording;
                var AW = Wordings.EmptyWording;
                var NW = Wordings.EmptyWording;
                var CONW = Wordings.EmptyWording;
                var theFormat = AssertionsModule.DefinedInSomeWayNotYetKnown;

                if (cm.Words.Preform.ParseNtAgainstWordRange(nts.AdjectiveDefinition, Node.GetText(q)) != 0)
                {
                    theFormat = cm.Words.Nonterminals.MostRecentResult;
                    DNW = nts.AdjectiveDomain.GetRW(1);
                    if (nts.CallingVal != 0) CALLW = nts.AdjectiveDomain.GetRW(2);
                    AW = nts.AdjectiveWording.GetRW(1);
                    if (nts.AntonymVal != 0) NW = nts.AdjectiveWording.GetRW(2);
                    if (theFormat != AssertionsModule.DefinedPhrasally)
                        CONW = nts.AdjectiveDefinition.GetRW(1);
                }

                if ((theFormat == AssertionsModule.DefinedInSomeWayNotYetKnown) ||
                    ((theFormat == AssertionsModule.DefinedPhrasally) && (q!.Down is null)))
                {
                    cm.Foundation.Log("Definition tree (%d):\n$T\n", theFormat, q);
                    StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_DefinitionWithoutCondition", 175),
                        q, "a definition must take the form 'Definition: a ... is ... if/unless " +
                        "...' or else 'Definition: a ... is ...: ...'",
                        "but I can't make this fit either shape.");
                    return;
                }
                if (cm.Words.Wordings.MismatchedBrackets(AW) ||
                    (Wordings.Nonempty(NW) && cm.Words.Wordings.MismatchedBrackets(NW)))
                {
                    cm.Foundation.Log("Definition tree:\n$T\n", p);
                    StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_BracketedAdjective", 185),
                        q, "this definition seems to involve unexpected brackets in the name of " +
                        "the adjective being defined",
                        "so I think I must be misreading it.");
                    return;
                }

                cm.Syntax.CurrentSentence = q;
                var am = AdjectiveMeanings.ClaimDefinition(cm, q, theFormat, AW, DNW, CONW, CALLW);
                if (am is null) InternalErrorException.Raise("unclaimed adjective definition", "inform7/assertions-module/Chapter 5/Adjectival Definition Family.w", 196);
                if (Wordings.Nonempty(NW))
                {
                    cm.Syntax.CurrentSentence = q;
                    var adj = Adjectives.Declare(cm.Linguistics, NW, null);
                    var neg = AdjectiveMeanings.Negate(cm, am);
                    AdjectiveAmbiguity.AddMeaningToAdjective(cm, neg, adj);
                }

                if (theFormat != AssertionsModule.DefinedPhrasally) p.Down = null;
            }
    }

    public static int VetName(CompilerModule cm, Wording W)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.Article, W) != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_ArticleAsAdjective", 212),
                "a defined adjective cannot consist only of an article such as 'a' or 'the'",
                "since this will lead to parsing ambiguities.");
            return 0;
        }
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.UnsuitableName, W) != 0)
        {
            if (cm.Foundation.Errors.ProblemCount == 0)
            {
                Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteWording(cm.Problems, 2, W);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_AdjectivePunctuated", 222));
                Pb.IssueProblemSegment(cm.Problems,
                    "The sentence %1 seems to create an adjective with the name '%2', but " +
                    "adjectives have to be contain only unpunctuated words.");
                Pb.IssueProblemEnd(cm.Problems);
            }
            return 0;
        }
        if (Wordings.Nonempty(W))
            for (var n = Wordings.FirstWn(W); n <= Wordings.LastWn(W); n++)
                cm.Words.Nti.MarkWord(n, cm.Values.Nonterminals.SAdjective);
        return 1;
    }

    public static Definition? NewDefinition(CompilerModule cm, ParseNode? q)
    {
        var def = cm.Foundation.Memory.Create<Definition>();
        def.Node = q;
        def.Format = 0;
        def.ConditionToMatch = Wordings.EmptyWording;
        def.DomainCalling = Wordings.EmptyWording;
        def.DefinitionNode = cm.Syntax.CurrentSentence;
        return def;
    }
}
