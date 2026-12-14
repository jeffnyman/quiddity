// Ported from Inform 7, knowledge module: Chapter 3/Measurements.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>measurement_definition</c>.</summary>
public sealed class MeasurementDefinition : Allocated
{
    public ParseNode? MeasurementNode;
    public Wording Headword;
    public AdjectiveMeaning? HeadwordAsAdjective;
    public Wording Superlative;
    public Property? Prop;
    public Wording NameOfPropertyToCompare;
    public int RegionShape;
    public int RegionThreshold;
    public Kind? RegionKind;
    public int RegionThresholdEvaluated;
    public Wording RegionThresholdText;
    public MeasurementCompilationData CompilationData = new();
}

public sealed partial class KnowledgeModule
{
    public const int MeasureTOrLess = -1; // MEASURE_T_OR_LESS
    public const int MeasureTExactly = 0; // MEASURE_T_EXACTLY
    public const int MeasureTOrMore = 1; // MEASURE_T_OR_MORE
}

public sealed partial class KnowledgeNonterminals
{
    private int ComparativePropertyConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class Measurements
{
    private const string Section = "Chapter 3/Measurements.w";

    public static BinaryPredicate? WeakComparisonBp(CompilerModule cm, int shape)
    {
        BinaryPredicate? op = null;
        switch (shape)
        {
            case KnowledgeModule.MeasureTOrMore: op = cm.Assertions.RNumericallyGreaterThanOrEqualTo; break;
            case KnowledgeModule.MeasureTExactly: op = cm.Calculus.REquality; break;
            case KnowledgeModule.MeasureTOrLess: op = cm.Assertions.RNumericallyLessThanOrEqualTo; break;
            default: InternalErrorException.Raise("unknown region for weak comparison", "inform7/knowledge-module/Chapter 3/Measurements.w", 46); break;
        }
        return op;
    }

    public static string? StrictComparison(CompilerModule cm, int shape)
    {
        string? op = null;
        switch (shape)
        {
            case KnowledgeModule.MeasureTOrMore: op = ">"; break;
            case KnowledgeModule.MeasureTOrLess: op = "<"; break;
            default: InternalErrorException.Raise("unknown region for strict comparison", "inform7/knowledge-module/Chapter 3/Measurements.w", 56); break;
        }
        return op;
    }

    public static MeasurementDefinition? New(CompilerModule cm, ParseNode? q, Wording AW, Wording THRESW, Property? prop, int shape, Wording PRW)
    {
        var mdef = cm.Foundation.Memory.Create<MeasurementDefinition>();
        mdef.MeasurementNode = q;
        mdef.Headword = Wordings.FirstWord(AW);
        mdef.RegionThreshold = 0;
        mdef.RegionThresholdText = THRESW;
        mdef.RegionThresholdEvaluated = 0;
        mdef.Prop = prop;
        mdef.RegionShape = shape;
        mdef.NameOfPropertyToCompare = PRW;
        mdef.Superlative = Wordings.EmptyWording;
        mdef.HeadwordAsAdjective = null;
        mdef.CompilationData = RTAdjectives.NewMeasurementCompilationData(cm, mdef)!;
        return mdef;
    }

    public static void ReadPropertyDetails(CompilerModule cm, MeasurementDefinition? mdef, ref Property? prn, ref int shape)
    {
        prn = mdef!.Prop;
        shape = mdef.RegionShape;
    }

    public static MeasurementDefinition? Retrieve(CompilerModule cm, Property? prn, int shape)
    {
        foreach (var mdef in cm.Foundation.Memory.LoopOver<MeasurementDefinition>())
        {
            Validate(cm, mdef);
            if (IsValid(cm, mdef) != 0 && mdef.Prop == prn && mdef.RegionShape == shape)
                return mdef;
        }
        return null;
    }

    public static void ValidateDefinitions(CompilerModule cm)
    {
        foreach (var mdef in cm.Foundation.Memory.LoopOver<MeasurementDefinition>())
            Validate(cm, mdef);
    }

    public static void Validate(CompilerModule cm, MeasurementDefinition? mdef)
    {
        var preform = cm.Words.Preform;
        var nts = cm.Words.Nonterminals;
        if (mdef!.Prop is null && Wordings.Nonempty(mdef.NameOfPropertyToCompare))
        {
            // Find the property being measured
            if (preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.PropertyName, mdef.NameOfPropertyToCompare) != 0)
                mdef.Prop = (Property?)nts.MostRecentResultP;
            else
            {
                mdef.Prop = null;
                cm.Foundation.Log("Validating mdef with headword %W... <%W>\n",
                    mdef.Headword, mdef.NameOfPropertyToCompare);
                StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_GradingUnknownProperty", Section, 165),
                    mdef.MeasurementNode,
                    "that definition involves an unknown property",
                    "assuming it was meant to be a definition in the form 'Definition: " +
                    "a container is large if its carrying capacity is 10 or more.'");
                return;
            }
        }
        if (mdef.RegionThresholdEvaluated == 0)
        {
            // Evaluate the threshold
            mdef.RegionKind = null;
            if (preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteral, mdef.RegionThresholdText) != 0)
                mdef.RegionKind = Rvalues.ToKind(cm, (ParseNode?)nts.MostRecentResultP);
            if (mdef.RegionKind is not null)
            {
                mdef.RegionThreshold = Rvalues.ToEncodedNotation(cm, (ParseNode?)nts.MostRecentResultP);
                if (!KindsBehaviour.IsQuasinumerical(cm.Kinds, mdef.RegionKind) &&
                    mdef.RegionShape != KnowledgeModule.MeasureTExactly)
                {
                    StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                        KnowledgeSigils.P("PM_GradingNonarithmeticKOV", Section, 185),
                        mdef.MeasurementNode,
                        "the property value given here has a kind which can't be " +
                        "subject to numerical comparisons",
                        "so it doesn't make sense to talk about it being 'more' or " +
                        "'less'.");
                    mdef.RegionThreshold = 0;
                    return;
                }
                if (KindsK.Compatible(cm.Kinds, mdef.RegionKind, ValueProperties.Kind(cm, mdef.Prop)) != KindsK.AlwaysMatch)
                {
                    StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                        KnowledgeSigils.P("PM_GradingWrongKOV", Section, 197),
                        mdef.MeasurementNode,
                        "the property value given here is the wrong kind",
                        "and does not match the property being looked at.");
                    mdef.RegionThreshold = 0;
                    return;
                }
            }
            else
            {
                cm.Foundation.Log("Can't get literal from <%W>\n", mdef.RegionThresholdText);
                StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_GradingNonLiteral", Section, 207),
                    mdef.MeasurementNode,
                    "that definition is wrongly phrased",
                    "assuming it was meant to be a grading adjective like 'Definition: a " +
                    "container is large if its carrying capacity is 10 or more.'");
                return;
            }
            mdef.RegionThresholdEvaluated = 1;
        }
    }

    public static int IsValid(CompilerModule cm, MeasurementDefinition? mdef) =>
        mdef!.Prop is null || mdef.RegionThresholdEvaluated == 0 ? 0 : 1;

    public static void CreateComparatives(CompilerModule cm)
    {
        foreach (var mdef in cm.Foundation.Memory.LoopOver<MeasurementDefinition>())
        {
            Validate(cm, mdef);
            if (IsValid(cm, mdef) != 0 && mdef.RegionShape != KnowledgeModule.MeasureTExactly)
            {
                var H = mdef.Headword;
                var comparativeForm = Grading.MakeComparative(cm.Inflections, H, Task.LanguageOfSyntax(cm));
                var quiddity = cm.Words.Lexer.Word(Wordings.FirstWn(
                    Grading.MakeQuiddity(cm.Inflections, H, Task.LanguageOfSyntax(cm))));
                I6Schema schemaToCompare;
                // Work out property comparison schema
                {
                    var identifier = RTProperties.Iname(cm, mdef.Prop);
                    var operation = StrictComparison(cm, mdef.RegionShape);
                    schemaToCompare = Schemas.New(cm.Calculus, "(*1.%n %s *2.%n)", identifier, operation, identifier);
                }
                // Construct a BP named for the -er form and the property
                {
                    var relname = Str.New();
                    cm.Foundation.WriteTo(relname, "%V", quiddity);
                    var bp = BinaryPredicates.MakePair(cm.Calculus, cm.Knowledge.PropertyComparisonBpFamily!,
                        BPTerms.New(null), BPTerms.New(null),
                        relname, null, null,
                        schemaToCompare, WordAssemblages.Lit1(quiddity));
                    ComparativeRelations.Initialise(cm, bp, mdef.RegionShape, mdef.Prop);
                    RegisterComparative(cm, comparativeForm, bp);
                }
            }
        }
    }

    public static void RegisterComparative(CompilerModule cm, Wording W, BinaryPredicate? root)
    {
        var vm = VerbMeanings.Regular(cm.Linguistics, root);
        var prep = Prepositions.Make(cm.Linguistics,
            PreformUtilities.Merge(cm.Knowledge.Nonterminals.ComparativePropertyConstruction, 0,
                WordAssemblages.Lit1(cm.Words.Lexer.Word(Wordings.FirstWn(W)))),
            false, cm.Syntax.CurrentSentence);
        Verbs.AddForm(cm.Linguistics, cm.Linguistics.CopularVerb, prep, null, vm, Verbs.SvoFsBit);
    }
}
