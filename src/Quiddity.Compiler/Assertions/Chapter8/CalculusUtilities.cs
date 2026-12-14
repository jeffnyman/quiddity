// Ported from Inform 7, assertions module: Chapter 8/Calculus Utilities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>
/// Utility functions which make propositions for commonly needed purposes
/// (upstream's <c>Propositions::Abstract::</c>).
/// </summary>
public static partial class PropositionsAbstract
{
    public static PcalcProp? ToMakeAKind(CompilerModule cm, Kind? K) =>
        CreationPredicates.IsAKindUp(cm, Terms.NewVariable(cm.Calculus, 0), K);

    public static PcalcProp? ToMakeAVar(CompilerModule cm) =>
        CreationPredicates.IsAVarUp(cm, Terms.NewVariable(cm.Calculus, 0));

    public static PcalcProp? ToMakeAConst(CompilerModule cm) =>
        CreationPredicates.IsAConstUp(cm, Terms.NewVariable(cm.Calculus, 0));

    public static PcalcProp? ToCreateSomething(CompilerModule cm, Kind? K, Wording W)
    {
        var prop = Atoms.QuantifierNew(cm.Calculus, cm.Linguistics.ExistsQuantifier, 0, 0);
        if ((K is not null) && (!Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KObject)))
            prop = Propositions.Concatenate(cm.Calculus, prop,
                KindPredicates.NewAtom(cm.Calculus, K, Terms.NewVariable(cm.Calculus, 0)));
        if (Wordings.Nonempty(W))
            prop = Propositions.Concatenate(cm.Calculus, prop,
                CreationPredicates.CallingUp(cm, W, Terms.NewVariable(cm.Calculus, 0), K));
        return prop;
    }

    public static PcalcProp? PropToSetKind(CompilerModule cm, Kind? k) =>
        KindPredicates.NewAtom(cm.Calculus, k, Terms.NewVariable(cm.Calculus, 0));

    public static void AssertKindOfInstance(CompilerModule cm, Instance? I, Kind? k) =>
        Assert.TrueAbout(cm,
            PropToSetKind(cm, k),
            Instances.AsSubject(cm, I), cm.Knowledge.PrevailingMood);

    public static void AssertKindOfSubject(CompilerModule cm, InferenceSubject? inst, InferenceSubject? @new,
        PcalcProp? subjectTo)
    {
        var K = KindSubjects.ToKind(cm, @new);
        var prop = KindPredicates.NewAtom(cm.Calculus, K, Terms.NewVariable(cm.Calculus, 0));
        if (subjectTo is not null) prop = Propositions.Concatenate(cm.Calculus, prop, subjectTo);
        Assert.TrueAbout(cm, prop, inst, cm.Knowledge.PrevailingMood);
    }

    public static PcalcProp? ToSetSimpleRelation(CompilerModule cm, BinaryPredicate? bp, Instance? I)
    {
        ParseNode? spec;
        if (I is not null) spec = Rvalues.FromInstance(cm, I);
        else spec = Rvalues.NewNothingObjectConstant(cm);
        return Atoms.BinaryPredicateNew(bp,
            Terms.NewVariable(cm.Calculus, 0), Terms.NewConstant(spec));
    }

    public static PcalcProp? ToSetSimpleRelationTransposed(CompilerModule cm, BinaryPredicate? bp, Instance? I)
    {
        ParseNode? spec;
        if (I is not null) spec = Rvalues.FromInstance(cm, I);
        else spec = Rvalues.NewNothingObjectConstant(cm);
        return Atoms.BinaryPredicateNew(bp,
            Terms.NewConstant(spec), Terms.NewVariable(cm.Calculus, 0));
    }

    public static PcalcProp? ToSetRelation(CompilerModule cm, BinaryPredicate? bp, InferenceSubject? infs0,
        ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1)
    {
        PcalcTerm pt0, pt1;
        if (infs0 is not null) pt0 = Terms.NewConstant(InferenceSubjects.AsConstant(cm, infs0));
        else pt0 = Terms.NewConstant(spec0);
        if (infs1 is not null) pt1 = Terms.NewConstant(InferenceSubjects.AsConstant(cm, infs1));
        else pt1 = Terms.NewConstant(spec1);
        var prop = Atoms.BinaryPredicateNew(bp, pt0, pt1);
        var dummy = false;
        prop = Simplifications.MakeKindsOfValueExplicit(cm.Calculus, prop, ref dummy);
        return prop;
    }

    public static PcalcProp? ToProvideProperty(CompilerModule cm, Property? prn) =>
        Atoms.BinaryPredicateNew(cm.Knowledge.RProvision,
            Terms.NewVariable(cm.Calculus, 0), Terms.NewConstant(Rvalues.FromProperty(cm, prn)));

    public static PcalcProp? ToSetProperty(CompilerModule cm, Property? prn, ParseNode? val)
    {
        if (val is null) return null;
        if (ValueProperties.GetSettingBp(cm, prn) is null) InternalErrorException.Raise("no BP for this property", "inform7/assertions-module/Chapter 8/Calculus Utilities.w", 100);
        return Atoms.BinaryPredicateNew(ValueProperties.GetSettingBp(cm, prn),
            Terms.NewVariable(cm.Calculus, 0), Terms.NewConstant(val));
    }

    public static PcalcProp? ToPutEverywhere(CompilerModule cm) =>
        WherePredicates.EverywhereUp(cm, Terms.NewVariable(cm.Calculus, 0));

    public static PcalcProp? ToPutNowhere(CompilerModule cm) =>
        WherePredicates.NowhereUp(cm, Terms.NewVariable(cm.Calculus, 0));

    public static PcalcProp? ToPutHere(CompilerModule cm) =>
        WherePredicates.HereUp(cm, Terms.NewVariable(cm.Calculus, 0));

    public static PcalcProp? FromPropertySubtree(CompilerModule cm, Property? prn, ParseNode? py) =>
        ToSetProperty(cm, prn,
            AssertionsPropertyKnowledge.PropertyValueFromPropertySubtree(cm, prn, py));

    /// <summary>
    /// A proposition from a list of properties and adjectives, as in "with carrying
    /// capacity 10 and open".
    /// </summary>
    public static PcalcProp? FromPropertyList(CompilerModule cm, ParseNode? p, Kind? K)
    {
        PcalcProp? prop = null;
        if (p is not null)
        {
            switch (Node.GetType(p))
            {
                case Diagrams.AndNt:
                    for (p = p.Down; p is not null; p = p.Next)
                        prop = Propositions.Conjoin(cm.Calculus, prop,
                            FromPropertyList(cm, p, null));
                    break;
                case Diagrams.PropertyListNt:
                    {
                        // Conjoin atoms to assert from a property list
                        Property? prn = null;
                        Wording PW, VW;
                        {
                            // Divide the property list entry into property name and value text
                            var W = Articles.RemoveThe(cm.Linguistics, Node.GetText(p));
                            if (Wordings.Empty(W))
                            {
                                UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                                    new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 8/Calculus Utilities.w", 227),
                                    "this looked to me as if it might be trying to create something " +
                                    "which has certain properties",
                                    "and that made no sense on investigation. This sometimes happens " +
                                    "if a sentence uses 'to have' oddly?");
                                return null;
                            }
                            var nameLength = Properties.MatchLongest(cm, W);
                            if (nameLength < 0)
                            {
                                nameLength = 1;
                                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteral, W) != 0)
                                    nameLength = Wordings.Length(W) - 1;
                            }
                            PW = Wordings.UpTo(W, Wordings.FirstWn(W) + nameLength - 1);
                            VW = Wordings.From(W, Wordings.FirstWn(W) + nameLength);
                        }

                        if ((Wordings.Nonempty(PW)) &&
                            (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.PropertyName, PW) != 0))
                            prn = (Property?)cm.Words.Nonterminals.MostRecentResultP;
                        if (prn is null)
                        {
                            // Issue a problem message for a bad property name
                            cm.Foundation.Log("Failed property list: pname = <%W>; pval = <%W>\n", PW, VW);
                            UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                                new Sigil("PM_BadPropertyList", "inform7/assertions-module/Chapter 8/Calculus Utilities.w", 244),
                                "this looked to me as if it might be trying to create something " +
                                "which has certain properties",
                                "and that made no sense on investigation. This sometimes happens " +
                                "if a sentence uses 'with' a little too liberally, or to specify " +
                                "a never-declared property. For instance, 'An antique is a kind of " +
                                "thing with an age.' would not be the right way to declare the " +
                                "property 'age' (because it does not tell Inform what kind of " +
                                "value this would be). Instead, try 'An antique is a kind of " +
                                "thing. An antique has a number called age.' It would then be all " +
                                "right to say 'The Louis Quinze chair is an antique with age 241.'");
                            return null;
                        }

                        if (Wordings.Nonempty(VW))
                        {
                            // a value is supplied...
                            if (Properties.IsEitherOr(cm, prn) != 0)
                            {
                                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(p));
                                CoreProblems.QuoteProperty(cm, 3, prn);
                                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 4, VW);
                                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                                    new Sigil("PM_WithEitherOrValue", "inform7/assertions-module/Chapter 8/Calculus Utilities.w", 179));
                                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                                    "The sentence '%1' seems to be trying to create something which " +
                                    "has '%2', where the %3 property is being set equal to %4. But " +
                                    "this made no sense to me, because %3 is an either/or property " +
                                    "and cannot have a value.");
                                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                                return null;
                            }
                            cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpAsObject, VW);
                            var pn = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                            Refiner.Refine(cm, pn, AssertionsModule.ForbidCreation);
                            var P = FromPropertySubtree(cm, prn, pn);
                            prop = Propositions.Conjoin(cm.Calculus, prop, P);
                        }
                        else
                        {
                            // no value is supplied...
                            if (Properties.IsEitherOr(cm, prn) == 0)
                            {
                                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(p));
                                CoreProblems.QuoteProperty(cm, 3, prn);
                                CoreProblems.QuoteKind(cm, 4, ValueProperties.Kind(cm, prn));
                                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                                    new Sigil("PM_WithValuelessValue", "inform7/assertions-module/Chapter 8/Calculus Utilities.w", 199));
                                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                                    "The sentence '%1' seems to be trying to create something which " +
                                    "has '%2', where the %3 property is being set in some way. But " +
                                    "this made no sense to me, because %3 is a value property (it " +
                                    "needs to be %4) and no value for it was given here.");
                                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                                return null;
                            }
                            prop = Propositions.Conjoin(cm.Calculus, prop,
                                FromPropertySubtree(cm, prn, null));
                        }
                    }
                    break;
                case (uint)CoreModule.AdjectiveNt:
                    {
                        // Conjoin atoms to assert from an adjective
                        var negateMe = false;
                        var pred = AssertionsNodeAnnotations.Predicate.Get(p);
                        if (pred is null) InternalErrorException.Raise("adjective without predicate", "inform7/assertions-module/Chapter 8/Calculus Utilities.w", 267);
                        if (AdjectivalPredicates.Parity(cm, pred) == 0) negateMe = true;
                        if (AssertionsNodeAnnotations.CreationProposition.Get(p) is not null)
                            prop = Propositions.Conjoin(cm.Calculus, prop, AssertionsNodeAnnotations.CreationProposition.Get(p));
                        var adjProp = AdjectivalPredicates.NewAtomOnX(cm,
                            AdjectivalPredicates.ToAdjective(cm, pred), 0);
                        if (negateMe) adjProp = Propositions.Negate(cm.Calculus, adjProp);
                        prop = Propositions.Conjoin(cm.Calculus, prop, adjProp);
                    }
                    break;
                default:
                    StandardProblems.InternalErrorOnNodeTypeFn(cm.Problems, null, p,
                        "inform7/assertions-module/Chapter 8/Calculus Utilities.w", 151);
                    break;
            }
        }

        if ((prop is not null) && (K is not null))
            prop = Propositions.Conjoin(cm.Calculus,
                KindPredicates.NewAtom(cm.Calculus, K, Terms.NewVariable(cm.Calculus, 0)), prop);
        return prop;
    }
}
