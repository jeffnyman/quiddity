// Ported from Inform 7, knowledge module: Chapter 3/Measurement Adjectives.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public AdjectiveMeaningFamily? MeasurementAmf; // measurement_amf
}

public sealed partial class KnowledgeNonterminals
{
    private int MeasurementAdjectiveDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_GradingMisphrased", "Chapter 3/Measurement Adjectives.w", 44),
                    Diagrams.NewUnparsedNoun(cm.Linguistics, w),
                    "that definition is wrongly phrased",
                    "assuming it was meant to be a grading adjective like 'Definition: a " +
                    "container is large if its carrying capacity is 10 or more.'");
                return 0;
            case 1: x = r[3]; xp = rp[2]; break;
            case 2: x = r[2]; xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int MeasurementRangeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = KnowledgeModule.MeasureTOrMore; break;
            case 1: x = KnowledgeModule.MeasureTOrLess; break;
            case 2: x = KnowledgeModule.MeasureTExactly; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class MeasurementAdjectives
{
    private const string Section = "Chapter 3/Measurement Adjectives.w";

    public static void Start(CompilerModule cm)
    {
        var f = AdjectiveMeanings.NewFamily(cm, 3)!;
        cm.Knowledge.MeasurementAmf = f;
        f.Methods!.Add(AssertionsModule.AssertAdjmMtid, (AdjmAssert)Assert);
        f.Methods.Add(AssertionsModule.PrepareSchemasAdjmMtid, (AdjmPrepareSchemas)PrepareSchemas);
        f.Methods.Add(AssertionsModule.ClaimDefinitionSentenceAdjmMtid, (AdjmClaimDefinition)ClaimDefinition);
    }

    public static int ClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result, ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW)
    {
        if (sense == 0) return 0;
        var preform = cm.Words.Preform;
        var nts = cm.Words.Nonterminals;
        var kn = cm.Knowledge.Nonterminals;
        if (preform.ParseNtAgainstWordRange(kn.MeasurementAdjectiveDefinition, CONW) == 0) return 0;
        var shape = nts.MostRecentResult;
        var PRW = kn.MeasurementAdjectiveDefinition.GetRW(1);
        var THRESW = kn.MeasurementRange.GetRW(1);
        var prop = (Property?)nts.MostRecentResultP;
        // Reject some overly elaborate attempts to define grading adjectives
        {
            if (Wordings.Length(AW) > 1)
            {
                if (shape != KnowledgeModule.MeasureTExactly)
                    StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                        KnowledgeSigils.P("PM_MultiwordGrading", Section, 81),
                        q, "a grading adjective must be a single word",
                        "as in 'Definition: a container is large if its carrying capacity is " +
                        "10 or more.': 'fairly large' would not be allowed because it would " +
                        "make no sense to talk about 'fairly larger' or 'fairly largest'.");
                return 0;
            }
            if (Wordings.Nonempty(CALLW))
            {
                if (shape != KnowledgeModule.MeasureTExactly)
                    StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                        KnowledgeSigils.P("PM_GradingCalled", Section, 92),
                        q, "callings are not allowed when defining grading adjectives",
                        "so 'Definition: a container is large if its carrying capacity is 10 " +
                        "or more.' is fine, but so 'Definition: a container (called the bag) " +
                        "is large if its carrying capacity is 10 or more.' is not - then again, " +
                        "there's very little call for it.");
                return 0;
            }
            if (sense != 1)
            {
                if (shape != KnowledgeModule.MeasureTExactly)
                    StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                        KnowledgeSigils.P("PM_GradingUnless", Section, 104),
                        q, "'unless' is not allowed when defining grading adjectives",
                        "so 'Definition: a container is large if its carrying capacity is 10 " +
                        "or more.' is fine, but so 'Definition: a container is modest unless " +
                        "its carrying capacity is 10 or more.' is not - of course a similar " +
                        "effect could be achieved by 'Definition: a container is modest if its " +
                        "carrying capacity is 9 or less.'");
                return 0;
            }
        }
        // Reject if the threshold is not a literal
        if (shape == KnowledgeModule.MeasureTExactly)
        {
            if (preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteral, THRESW) == 0) return 0;
        }
        var mdef = Measurements.New(cm, q, AW, THRESW, prop, shape, PRW)!;
        if (shape != KnowledgeModule.MeasureTExactly)
        {
            // Create the superlative form
            mdef.Superlative = Grading.MakeSuperlative(cm.Inflections, mdef.Headword, Task.LanguageOfSyntax(cm));
            // Feed the preamble for the superlative phrase into the lexer
            {
                var TEMP = Str.New();
                cm.Foundation.WriteTo(TEMP, " To decide which %W is %N ( S - description of %W ) ",
                    DNW, Wordings.FirstWn(mdef.Superlative), DNW);
                Sentences.MakeNode(Task.SyntaxTree(cm)!, cm.Words.Feeds.FeedText(TEMP), ':');
            }
            // Feed the body of the superlative phrase into the lexer
            {
                var TEMP = Str.New();
                cm.Foundation.WriteTo(TEMP, " (- {-primitive-definition:extremal%s%W}  -) ",
                    Measurements.StrictComparison(cm, mdef.RegionShape),
                    mdef.NameOfPropertyToCompare);
                Sentences.MakeNode(Task.SyntaxTree(cm)!, cm.Words.Feeds.FeedText(TEMP), '.');
            }
            ImperativeSubtrees.AcceptAll(cm);
        }
        // Create the adjective meaning for this measurement
        {
            var am = AdjectiveMeanings.New(cm, cm.Knowledge.MeasurementAmf, mdef, Node.GetText(q));
            mdef.HeadwordAsAdjective = am;
            var adj = Adjectives.Declare(cm.Linguistics, AW, null);
            AdjectiveAmbiguity.AddMeaningToAdjective(cm, am, adj);
            AdjectiveMeanings.PerformTaskViaFunction(cm, am, BinaryPredicateFamilies.TestAtomTask);
            AdjectiveMeaningDomains.SetFromText(cm, am, DNW);
        }
        result = mdef.HeadwordAsAdjective;
        return 1;
    }

    public static int Assert(CompilerModule cm, AdjectiveMeaningFamily? f, AdjectiveMeaning? am, InferenceSubject? infsToAssertOn, int parity)
    {
        var mdef = (MeasurementDefinition?)am!.FamilySpecificData;
        Measurements.Validate(cm, mdef);
        if (Measurements.IsValid(cm, mdef) != 0 && mdef!.Prop is not null && parity == 1)
        {
            ParseNode? val = null;
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteral, mdef.RegionThresholdText) != 0)
                val = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            else InternalErrorException.Raise("literal unreadable", "inform7/knowledge-module/Chapter 3/Measurement Adjectives.w", 180);
            PropertyInferences.Draw(cm, infsToAssertOn, mdef.Prop, val);
            return 1;
        }
        return 0;
    }

    public static void PrepareSchemas(CompilerModule cm, AdjectiveMeaningFamily? family, AdjectiveMeaning? am, int T)
    {
        var mdef = (MeasurementDefinition?)am!.FamilySpecificData;
        if (mdef!.Prop is not null && mdef.RegionThresholdEvaluated != 0)
            RTAdjectives.MakeMdefTestSchema(cm, mdef, T);
    }
}
