// Ported from Inform 7, assertions module: Chapter 4/Implications.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>implication</c>.</summary>
public sealed class Implication : Allocated
{
    public PcalcProp? IfProposition;
    public ParseNode? ThenPn;
    public ParseNode? WhereDeclared;
    public int ImpliedLikelihood;
}

/// <summary>Upstream's <c>possession_marker</c>.</summary>
public sealed class PossessionMarker
{
    public int Possessed;
    public int PossessionCertainty;
}

/// <summary>
/// Implications are assertions such as "An open door is usually openable": rules of
/// thumb about either/or properties, applied when the model world is completed
/// (upstream's <c>Assertions::Implications::</c>).
/// </summary>
public static partial class AssertionsImplications
{
    public static void New(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        if (cm.Knowledge.PrevailingMood == Certainty.CertainCe)
        {
            // Reject implications given with certainty
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_ImplicationCertain", "inform7/assertions-module/Chapter 4/Implications.w", 46),
                "that's an implication which is too certain for me",
                "since a sentence like this talks about a generality of things in terms of " +
                "one either/or property implying another, and I can only handle those as " +
                "likelihoods. You should probably add 'usually' somewhere: e.g., 'An open " +
                "door is usually openable'. (But implications can have unpredictable " +
                "consequences: best to avoid them altogether where possible.)");
            return;
        }
        if (Node.GetType(py) == Diagrams.AndNt)
        {
            New(cm, px, py!.Down);
            New(cm, px, py.Down!.Next);
            return;
        }

        // Make a new implication
        InferenceSubject? premissKind;
        PcalcProp? premiss;
        {
            // Find the premiss kind and specification
            var loc = px;
            if (Node.GetType(loc) == Diagrams.WithNt) loc = loc!.Down;
            premissKind = AssertionsNodeAnnotations.Subject.Get(loc);
            premiss = AssertionsNodeAnnotations.CreationProposition.Get(loc);
            if (premissKind is null) premissKind = KindSubjects.FromKind(cm, cm.If.KThing);
        }
        // Check that the premiss involves only either/or properties and kinds
        if (Assert.TestableAtCompileTime(cm, premiss) == 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_BadImplicationDomain", "inform7/assertions-module/Chapter 4/Implications.w", 86),
                "that's an implication where the condition to qualify is not " +
                "one that I can determine in advance of the start of play",
                "since it involves more than simple either/or properties " +
                "plus a kind. (For example, adjectives like 'adjacent' or " +
                "'visible' here are too difficult to determine.)");
            return;
        }
        {
            // Check that the conclusion is a simple either/or property
            var pred = AssertionsNodeAnnotations.Predicate.Get(py);
            var prn = AdjectiveAmbiguity.HasEitherOrPropertyMeaning(cm, AdjectivalPredicates.ToAdjective(cm, pred), null);
            if (prn is null)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_ImplicationValueProperty", "inform7/assertions-module/Chapter 4/Implications.w", 99),
                    "that's an implication where the outcome is an adjective other than " +
                    "a simple either/or property",
                    "which is the only form of implication I can handle.");
                return;
            }
        }

        var imp = cm.Foundation.Memory.Create<Implication>();
        imp.IfProposition = premiss;
        imp.ThenPn = py;
        imp.ImpliedLikelihood = cm.Knowledge.PrevailingMood;
        imp.WhereDeclared = cm.Syntax.CurrentSentence;
        InferenceSubjects.GetImplications(cm, premissKind)!.Add(imp);

        cm.Foundation.LogIf(AssertionsModule.ImplicationsDa, "Forming implication for $j: $D implies\n  $T",
            premissKind, imp.IfProposition, imp.ThenPn);
    }

    public static void ConsiderAll(CompilerModule cm, InferenceSubject? infs)
    {
        if (KindSubjects.ToKind(cm, infs) is not null) return;
        var ongoing = 1;
        while (ongoing != 0)
        {
            // Clear the possession marks on all properties
            foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            {
                var pom = Properties.GetPossessionMarker(cm, prn)!;
                pom.Possessed = 0;
                pom.PossessionCertainty = Certainty.UnknownCe;
            }
            SetPossessedFlags(cm, infs);
            ongoing = CheckImplicationsOf(cm, infs, infs);
        }
    }

    public static void SetPossessedFlags(CompilerModule cm, InferenceSubject? infs)
    {
        var k = InferenceSubjects.NarrowestBroaderSubject(cm, infs);
        if (k is not null) SetPossessedFlags(cm, k);

        foreach (var inf in Inferences.KnowledgeLoop(cm, infs, cm.Knowledge.PropertyInf))
        {
            var prn = PropertyInferences.GetProperty(cm, inf);
            if ((Properties.IsEitherOr(cm, prn) != 0) && (Inferences.GetCertainty(cm, inf) != Certainty.UnknownCe))
            {
                // Mark as possessed or not possessed
                int truthState = 1, certainty = Inferences.GetCertainty(cm, inf);
                if (certainty < 0) { certainty = -certainty; truthState = 0; }

                var pom = Properties.GetPossessionMarker(cm, prn)!;
                UpdatePossessionMarker(pom, truthState, certainty);

                if (EitherOrProperties.GetNegation(cm, prn) is not null)
                {
                    prn = EitherOrProperties.GetNegation(cm, prn);
                    pom = Properties.GetPossessionMarker(cm, prn)!;
                    truthState = (truthState != 0) ? 0 : 1;
                    UpdatePossessionMarker(pom, truthState, certainty);
                }
            }
        }
    }

    /// <summary>Upstream's paragraph "Update the possession marker".</summary>
    private static void UpdatePossessionMarker(PossessionMarker pom, int truthState, int certainty)
    {
        if (pom.PossessionCertainty < certainty)
        {
            pom.Possessed = truthState;
            pom.PossessionCertainty = certainty;
        }
    }

    public static int CheckImplicationsOf(CompilerModule cm, InferenceSubject? domain, InferenceSubject? candidate)
    {
        var k = InferenceSubjects.NarrowestBroaderSubject(cm, domain);
        if ((k is not null) && (CheckImplicationsOf(cm, k, candidate) != 0)) return 1;

        if (InferenceSubjects.GetImplications(cm, domain)!.Count > 0)
            cm.Foundation.LogIf(AssertionsModule.ImplicationsDa, "Considering implications about $j as they apply to $j:\n",
                domain, candidate);

        foreach (var imp in InferenceSubjects.GetImplications(cm, domain)!)
        {
            // Consider the implication
            var pred = AssertionsNodeAnnotations.Predicate.Get(imp.ThenPn);
            var conclusionState = 1;
            if (AdjectivalPredicates.Parity(cm, pred) == 0) conclusionState = 0;
            if (imp.ImpliedLikelihood < 0) conclusionState = (conclusionState != 0) ? 0 : 1;

            cm.Foundation.LogIf(AssertionsModule.ImplicationsDa, "$D => $T (certainty %d; changed state %d)\n",
                imp.IfProposition, imp.ThenPn, imp.ImpliedLikelihood, conclusionState);

            var conclusionProp = AdjectiveAmbiguity.HasEitherOrPropertyMeaning(cm,
                AdjectivalPredicates.ToAdjective(cm, pred), null);
            // Check that the conclusion is not impossible
            if ((conclusionProp is null) ||
                (PropertyPermissions.Find(cm, candidate, conclusionProp, 1) is null))
            {
                cm.Foundation.LogIf(AssertionsModule.ImplicationsDa, "IMPOSSIBLE: property not provided\n");
                continue;
            }

            var pom = Properties.GetPossessionMarker(cm, conclusionProp)!;
            // Check that the conclusion is not redundant or irrelevant
            cm.Foundation.LogIf(AssertionsModule.ImplicationsDa, "Possession marker has (certainty %d; possessed state %d)\n",
                pom.PossessionCertainty, pom.Possessed);
            if (pom.Possessed == conclusionState)
            {
                cm.Foundation.LogIf(AssertionsModule.ImplicationsDa, "REDUNDANT: property already correct\n");
                continue;
            }
            if (pom.PossessionCertainty == Certainty.CertainCe)
            {
                cm.Foundation.LogIf(AssertionsModule.ImplicationsDa, "IRRELEVANT: property already settled\n");
                continue;
            }

            var candidateQualifies = Assert.TestAtCompileTime(cm, imp.IfProposition, candidate);

            if (candidateQualifies != 0)
            {
                cm.Foundation.LogIf(AssertionsModule.ImplicationsDa, "PASS: changing property $Y of $j\n", conclusionProp, candidate);
                // Apply the implication to the candidate
                var aph = EitherOrProperties.AsAdjective(cm, conclusionProp);
                var prop = KindPredicates.NewAtom(cm.Calculus,
                    KindSubjects.ToKind(cm, domain), Terms.NewVariable(cm.Calculus, 0));
                if (conclusionState == 0)
                {
                    prop = Propositions.Concatenate(cm.Calculus, prop, Atoms.New(Atoms.NegationOpenAtom));
                    prop = Propositions.Concatenate(cm.Calculus, prop, AdjectivalPredicates.NewAtomOnX(cm, aph, 0));
                    prop = Propositions.Concatenate(cm.Calculus, prop, Atoms.New(Atoms.NegationCloseAtom));
                }
                else
                {
                    prop = Propositions.Concatenate(cm.Calculus, prop, AdjectivalPredicates.NewAtomOnX(cm, aph, 0));
                }
                cm.Syntax.CurrentSentence = imp.WhereDeclared;
                Assert.TrueAbout(cm, prop, candidate, Certainty.CertainCe);
                return 1;
            }
            else
            {
                cm.Foundation.LogIf(AssertionsModule.ImplicationsDa, "FAIL: take no action\n");
            }
        }

        return 0;
    }
}
