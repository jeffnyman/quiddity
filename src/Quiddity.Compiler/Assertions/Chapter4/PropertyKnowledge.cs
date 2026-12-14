// Ported from Inform 7, assertions module: Chapter 4/Property Knowledge.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>
/// Assertions about the properties of things (upstream's <c>Assertions::PropertyKnowledge::</c>).
/// </summary>
public static partial class AssertionsPropertyKnowledge
{
    public static void InitialiseGlobalVariable(CompilerModule cm, NonlocalVariable? q, ParseNode? val)
    {
        if (q is null) InternalErrorException.Raise("tried to initialise null variable", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 10);
        VariableSubjects.TypecheckInitialValue(cm, q, val, 0);

        var var = Lvalues.NewActualNONLOCALVARIABLE(cm, q);
        var prop = PropositionsAbstract.ToSetRelation(cm, cm.Calculus.REquality, null, var, null, val);
        Assert.True(cm, prop, cm.Knowledge.PrevailingMood);
    }

    public static void AssertPropertyValueFromPropertySubtreeInfs(CompilerModule cm, Property? prn, InferenceSubject? owner,
        ParseNode? valSubtree)
    {
        var prop = PropositionsAbstract.FromPropertySubtree(cm, prn, valSubtree);
        if (owner is null)
        {
            IssuePropForBadKov(cm);
            return;
        }
        if (cm.Knowledge.PrevailingMood < Certainty.UnknownCe)
        {
            // Issue a problem message for a negative certainty in a property assertion
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_PropWithNegativeCertainty", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 107));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "The sentence %1 looked to me as if it might be trying to say what a " +
                "property value is not, rather than what it is, by using 'never', or " +
                "'seldom'. You can only say what it is, or for properties of kinds, what " +
                "it 'usually' is.");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            return;
        }
        Assert.TrueAbout(cm, prop, owner, cm.Knowledge.PrevailingMood);
    }

    /// <summary>Upstream's paragraph "Issue a problem message for a property assigned to a non-owner".</summary>
    private static void IssuePropForBadKov(CompilerModule cm)
    {
        Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
        StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
            new Sigil("PM_PropForBadKOV", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 98));
        Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
            "The sentence %1 looked to me as if it might be trying to assign certain properties " +
            "to something which is not allowed to have them.");
        Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
    }

    public static void AssertPropertyList(CompilerModule cm, ParseNode? ownerSubtree, ParseNode? listSubtree)
    {
        {
            // Check that the owner is not described with a relative clause
            var ownerSpec = AssertionsNodeAnnotations.Evaluation.Get(ownerSubtree);
            if (Specifications.IsDescription(cm, ownerSpec) != 0)
            {
                if ((Propositions.ContainsBinaryPredicate(Specifications.ToProposition(cm, ownerSpec))) ||
                    (Descriptions.NumberOfAdjectivesAppliedTo(cm, ownerSpec) > 0) ||
                    (Propositions.ContainsAdjective(cm.Calculus, Specifications.ToProposition(cm, ownerSpec))))
                {
                    Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteSpec(cm, 2, ownerSpec);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_RelationAPL", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 85));
                    Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                        "The sentence %1 looked to me as if it might be trying to assign certain " +
                        "properties to something described in a way (%2) which involved a clause " +
                        "which can't be properly determined until the game is running, so that at " +
                        "this point it's impossible to act upon.");
                    Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                    return;
                }
            }
        }
        var owner = AssertionsNodeAnnotations.Subject.Get(ownerSubtree);
        if (owner is null)
        {
            ParseNode? ownerSpec = null;
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, Node.GetText(ownerSubtree)) != 0)
                ownerSpec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            if ((Specifications.IsDescription(cm, ownerSpec) != 0) &&
                (Descriptions.IsQualified(cm, ownerSpec) == 0))
            {
                var K = Specifications.ToKind(cm, ownerSpec);
                if (K is not null) owner = KindSubjects.FromKind(cm, K);
            }
        }
        if (owner is null)
        {
            cm.Foundation.Log("OS is: $T\n", ownerSubtree);
            IssuePropForBadKov(cm);
            return;
        }
        Kind? kindClue;
        {
            // Find the kind clue
            kindClue = KindSubjects.ToKind(cm, owner);
            if (kindClue is null)
                kindClue = KindSubjects.ToKind(cm, InferenceSubjects.NarrowestBroaderSubject(cm, owner));
            if ((InferenceSubjects.IsAnObject(cm, owner) != 0) ||
                (InferenceSubjects.IsAKindOfObject(cm, owner) != 0))
                kindClue = cm.Kinds.KObject;
        }
        var prop = PropositionsAbstract.FromPropertyList(cm, listSubtree, kindClue);
        Assert.TrueAbout(cm, prop, owner, cm.Knowledge.PrevailingMood);
    }

    public static ParseNode? PropertyValueFromPropertySubtree(CompilerModule cm, Property? prn, ParseNode? py)
    {
        if (Properties.IsEitherOr(cm, prn) != 0)
        {
            if (py is null)
            {
                // Issue a problem for an either-or property with no value
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteProperty(cm, 3, prn);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_HasBareAdjective", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 160));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "In %1 you write about the %3 property as if it were some kind of value " +
                    "or possession, but %3 is an either/or property - something is either " +
                    "%3 or not. (For example, it's incorrect to say 'The glass box has " +
                    "transparent'; the right way is just 'The glass box is transparent.')");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                return null;
            }
            // Issue a problem for an either-or property with a value
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(py));
            CoreProblems.QuoteProperty(cm, 3, prn);
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 173));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "In %1 you give a value of the %3 property as '%2', but %3 is an either/or " +
                "property - something is either %3 or not, so there is no value involved.");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            return null;
        }
        {
            // Make sure the property value is a proper noun with a sensible evaluation
            Refiner.NominaliseAdjective(cm, py);
            switch (Node.GetType(py))
            {
                case Diagrams.ProperNounNt:
                    if ((AssertionsNodeAnnotations.Evaluation.Get(py) is null) ||
                        (Node.Is(AssertionsNodeAnnotations.Evaluation.Get(py), NodeType.UnknownNt)))
                    {
                        Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                        Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(py));
                        CoreProblems.QuoteProperty(cm, 3, prn);
                        StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                            new Sigil("PM_PropertyValueUnknown", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 189));
                        Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                            "You wrote %1, but that seems to set a property %3 to the " +
                            "value '%2', which I don't recognise as meaning anything.");
                        Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                        return null;
                    }
                    break;
                case Diagrams.CommonNounNt:
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_PropertyInstance", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 198),
                        "this property value makes no sense to me",
                        "since it looks as if it contains a relative clause. Sometimes this " +
                        "happens if a clause follows directly on, and I have misunderstood to " +
                        "what it belongs. For instance: 'The widget is a door with matching " +
                        "key a thing in the Ballroom' is read with 'a thing in the Ballroom' as " +
                        "the value of the 'matching key' property, not with 'in the Ballroom' " +
                        "applying to the door.");
                    return null;
                case Diagrams.XOfYNt:
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 208),
                        "something grammatically odd has happened here",
                        "possibly to do with the unexpected 'of' in what seems to be a list of " +
                        "property values?");
                    return null;
                case Diagrams.WithNt:
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_MisplacedFrom", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 214),
                        "something grammatically odd has happened here",
                        "possibly to do with the unexpected 'with' in what seems " +
                        "to be a list of property values? Maybe there is some punctuation missing.");
                    return null;
                default:
                    Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(py));
                    CoreProblems.QuoteProperty(cm, 3, prn);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_PeculiarPropertyValue", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 223));
                    Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                        "You wrote %1, but that seems to set a property %3 to the " +
                        "value '%2', which really doesn't make sense.");
                    Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                    return null;
            }
        }

        var val = NonlocalVariables.SubstituteConstants(cm,
            AssertionsNodeAnnotations.Evaluation.Get(py));
        var propertyKind = ValueProperties.Kind(cm, prn);

        {
            // Fill in the kind of an empty list from the kind of the property
            var constantKind = Specifications.ToKind(cm, val);
            if ((Quiddity.Kinds.Kinds.GetConstruct(constantKind) == cm.Kinds.ConListOf) &&
                (Quiddity.Kinds.Kinds.Eq(Quiddity.Kinds.Kinds.UnaryConstructionMaterial(constantKind), cm.Kinds.KNil)) &&
                (Lists.LengthOfLl(cm, Node.GetText(val)) == 0) &&
                (Quiddity.Kinds.Kinds.GetConstruct(propertyKind) == cm.Kinds.ConListOf))
            {
                Lists.SetKindOfListAt(cm, Node.GetText(val), propertyKind);
                AssertionsNodeAnnotations.KindOfValue.Set(val!, propertyKind);
            }
        }

        if ((Specifications.IsValue(cm, val) != 0) && (!Node.Is(val, (uint)CoreModule.ConstantNt)))
        {
            // Issue a problem for a property value which isn't a constant
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(py));
            CoreProblems.QuoteKind(cm, 3, propertyKind);
            CoreProblems.QuoteProperty(cm, 4, prn);
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_PropertyNonConstant", "inform7/assertions-module/Chapter 4/Property Knowledge.w", 236));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "In %1 you give a value of the %4 property as '%2', " +
                "and while this does make sense as %3, it is a value which " +
                "exists and changes during play, and which doesn't make sense to " +
                "use when setting up the initial state of things.");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            return null;
        }

        return val;
    }
}
