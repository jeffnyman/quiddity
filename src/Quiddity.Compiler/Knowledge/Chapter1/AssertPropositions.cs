// Ported from Inform 7, knowledge module: Chapter 1/Assert Propositions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public int AssertRecursionDepth; // assert_recursion_depth
    public int PrevailingMood = 0 /* UNKNOWN_CE */; // prevailing_mood
    public InferenceSubject?[]? CurrentInterpretationAsInfs; // current_interpretation_as_infs
    public ParseNode?[]? CurrentInterpretationAsSpec; // current_interpretation_as_spec
    public ParseNode? LastCouldntAssertAt; // last_couldnt_assert_at
}

public static partial class Assert
{
    private const string Section = "Chapter 1/Assert Propositions.w";

    public static void True(CompilerModule cm, PcalcProp? prop, int certitude) => Inner(cm, prop, null, certitude);

    public static void TrueAbout(CompilerModule cm, PcalcProp? prop, InferenceSubject? infs, int certitude) =>
        Inner(cm, prop, infs, certitude);

    public static void Inner(CompilerModule cm, PcalcProp? prop, InferenceSubject? subject, int certainty)
    {
        var k = cm.Knowledge;
        var savedInterpretationAsInfs = k.CurrentInterpretationAsInfs;
        var savedInterpretationAsSpec = k.CurrentInterpretationAsSpec;
        var savedPrevailingMood = k.PrevailingMood;
        if (certainty != Certainty.UnknownCe) k.PrevailingMood = certainty;
        // Initialise the interpretation of the free variables
        var ciawo = new InferenceSubject?[26];
        var ciats = new ParseNode?[26];
        ciawo[0] = subject;
        ciats[0] = null;
        k.CurrentInterpretationAsInfs = ciawo;
        k.CurrentInterpretationAsSpec = ciats;

        k.AssertRecursionDepth++;
        InnerSlated(cm, prop);
        k.AssertRecursionDepth--;
        k.PrevailingMood = savedPrevailingMood;
        k.CurrentInterpretationAsInfs = savedInterpretationAsInfs;
        k.CurrentInterpretationAsSpec = savedInterpretationAsSpec;
    }

    public static void InnerSlated(CompilerModule cm, PcalcProp? prop)
    {
        if (prop is null) return;
        var f = cm.Foundation;
        var k = cm.Knowledge;
        var asInfs = k.CurrentInterpretationAsInfs!;
        var asSpec = k.CurrentInterpretationAsSpec!;
        const int aspect = AssertionsModule.AssertionsDa;
        // Record the proposition in the debugging log
        {
            f.LogIf(aspect, "::");
            switch (k.PrevailingMood)
            {
                case Certainty.ImpossibleCe: f.LogIf(aspect, " (impossible)"); break;
                case Certainty.UnlikelyCe: f.LogIf(aspect, " (unlikely)"); break;
                case Certainty.UnknownCe: f.LogIf(aspect, " (no certainty)"); break;
                case Certainty.LikelyCe: f.LogIf(aspect, " (likely)"); break;
                case Certainty.InitiallyCe: f.LogIf(aspect, " (initially)"); break;
                case Certainty.CertainCe: break;
                default: f.Log(" (unknown certainty)"); break;
            }
            for (var i = 0; i < 26; i++)
            {
                if (asInfs[i] is not null)
                    f.LogIf(aspect, " %c = $j", (int)Terms.PcalcVars[i], asInfs[i]);
                else if (asSpec[i] is not null)
                    f.LogIf(aspect, " %c = $P", (int)Terms.PcalcVars[i], asSpec[i]);
            }
            f.LogIf(aspect, " $D\n", prop);
        }
        if (Propositions.ContainsNonexistenceQuantifier(cm.Calculus, prop))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_CantAssertQuantifier", Section, 157),
                "the relationship you describe is not exact enough",
                "so that I cannot be sure of the initial situation. A specific " +
                "relationship would be something like 'the box is a container in " +
                "the Attic', rather than 'the box is a container in a room which " +
                "is dark' (fine, but which dark room? You must say).");
            return;
        }
        // Typecheck the proposition, to make sure it's sensible
        {
            var W = Wordings.EmptyWording;
            if (cm.Syntax.CurrentSentence is not null) W = Node.GetText(cm.Syntax.CurrentSentence);
            if (TypecheckPropositions.TypeCheck(cm.Calculus, prop,
                    TypecheckPropositions.TcProblemReporting(W, "be asserting something"))
                != KindsK.AlwaysMatch)
                return;
        }
        // Check that the proposition is well-formed and that every free variable is set
        {
            var varStates = new int[26];
            var valid = Binding.DetermineStatus(cm.Calculus, prop, varStates, null);
            if (!valid) InternalErrorException.Raise("tried to assert malformed proposition", "inform7/knowledge-module/Chapter 1/Assert Propositions.w", 192);
            for (var i = 0; i < 26; i++)
            {
                var set = false;
                if (asSpec[i] is not null) set = true;
                if (asInfs[i] is not null)
                {
                    if (asSpec[i] is not null) asInfs[i] = null;
                    set = true;
                }
                if (varStates[i] == Binding.UnusedVst && set)
                    InternalErrorException.Raise("tried to set an unused variable", "inform7/knowledge-module/Chapter 1/Assert Propositions.w", 201);
                if (varStates[i] == Binding.BoundVst && set)
                    InternalErrorException.Raise("tried to set a bound variable", "inform7/knowledge-module/Chapter 1/Assert Propositions.w", 203);
                if (varStates[i] == Binding.FreeVst && !set)
                    InternalErrorException.Raise("failed to set a free variable", "inform7/knowledge-module/Chapter 1/Assert Propositions.w", 205);
            }
        }
        var nowNegated = false;
        for (var pl = prop; pl is not null; pl = pl.Next)
        {
            switch (pl.Element)
            {
                case Atoms.NegationOpenAtom:
                case Atoms.NegationCloseAtom:
                    nowNegated = !nowNegated;
                    break;
                case Atoms.QuantifierAtom:
                    AssertQuantifier(cm, pl, nowNegated);
                    break;
                case Atoms.PredicateAtom:
                    switch (pl.Arity)
                    {
                        case 1:
                            {
                                var up = (UnaryPredicate)pl.Predicate!;
                                UnaryPredicateFamilies.Assert(up, nowNegated ? 1 : 0, pl);
                                break;
                            }
                        case 2:
                            if (!AssertBinaryPredicate(cm, pl, nowNegated)) return;
                            break;
                    }
                    break;
            }
        }
    }

    /// <summary>Asserting a quantifier: in practice, creating something.</summary>
    private static void AssertQuantifier(CompilerModule cm, PcalcProp pl, bool nowNegated)
    {
        var k = cm.Knowledge;
        var asInfs = k.CurrentInterpretationAsInfs!;
        var asSpec = k.CurrentInterpretationAsSpec!;
        var v = pl.Terms[0].Variable;
        if (v == -1) InternalErrorException.Raise("bad QUANTIFIER atom", "inform7/knowledge-module/Chapter 1/Assert Propositions.w", 214);
        if (nowNegated) InternalErrorException.Raise("tried to negate existence", "inform7/knowledge-module/Chapter 1/Assert Propositions.w", 215);
        var NW = Wordings.EmptyWording;
        bool isAVar = false, isAConst = false, isAKind = false;
        Kind? K = null;
        // Look ahead for the name and kind of what is to be created
        for (var lookahead = (PcalcProp?)pl; lookahead is not null; lookahead = lookahead.Next)
            if (lookahead.Arity == 1 && lookahead.Terms[0].Variable == v &&
                lookahead.Element == Atoms.PredicateAtom)
            {
                var up = (UnaryPredicate)lookahead.Predicate!;
                if (up.Family == cm.Assertions.CallingUpFamily) NW = up.CallingName;
                if (up.Family == cm.Calculus.KindUpFamily) K = up.AssertKind;
                if (up.Family == cm.Assertions.IsAKindUpFamily) { isAKind = true; K = up.AssertKind; }
                if (up.Family == cm.Assertions.IsAVarUpFamily) isAVar = true;
                if (up.Family == cm.Assertions.IsAConstUpFamily) isAConst = true;
            }
        // Create the new object, variable or kind
        if (isAKind)
        {
            K = KindsK.NewBase(cm.Kinds, NW, K);
            asInfs[v] = KindSubjects.FromKind(cm, K);
            asSpec[v] = Specifications.FromKind(cm, K);
        }
        else if (isAVar || isAConst)
        {
            if (K is null) K = cm.Kinds.KObject;
            var q = NonlocalVariables.NewGlobal(cm, NW, K);
            asInfs[v] = null;
            asSpec[v] = Lvalues.NewActualNONLOCALVARIABLE(cm, q);
            if (isAConst) NonlocalVariables.MakeConstant(cm, q, 0);
        }
        else
        {
            var nc = Instances.New(cm, NW, K);
            asInfs[v] = Instances.AsSubject(cm, nc);
            asSpec[v] = Rvalues.FromInstance(cm, nc);
        }
        // Log the new interpretation
        if (asSpec[v] is not null)
            cm.Foundation.LogIf(AssertionsModule.AssertionsDa, ":: %c <-- $P\n", (int)Terms.PcalcVars[v], asSpec[v]);
        else if (asInfs[v] is not null)
            cm.Foundation.LogIf(AssertionsModule.AssertionsDa, ":: %c <-- $j\n", (int)Terms.PcalcVars[v], asInfs[v]);
    }

    /// <summary>Asserting a binary predicate: false if the whole assertion is to be abandoned.</summary>
    private static bool AssertBinaryPredicate(CompilerModule cm, PcalcProp pl, bool nowNegated)
    {
        if (nowNegated)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_CantAssertNegatedRelations", Section, 308),
                "that seems to make a negative statement about a relationship",
                "which is too vague. You must make positive assertions.");
            return false;
        }
        BinaryPredicate? bp;
        PcalcTerm pt0, pt1;
        // Find the BP and terms to assert, diverting functional equalities
        {
            bp = (BinaryPredicate?)pl.Predicate;
            pt0 = pl.Terms[0];
            pt1 = pl.Terms[1];
            if (bp == cm.Calculus.REquality)
            {
                var theFn = pt0.Function;
                var side = 1;
                if (theFn is null) { theFn = pt1.Function; side = 0; }
                if (theFn is not null)
                {
                    if (pl.Terms[side].Function is not null || theFn.FnOf.Function is not null)
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            KnowledgeSigils.P("BelievedImpossible", Section, 378),
                            "that is too complicated an assertion",
                            "and cannot be declared as part of the initial situation. (It " +
                            "does make sense, and could be tested with 'if' - it's just " +
                            "too difficult to get right as an instruction about the starting " +
                            "situation.");
                        return false;
                    }
                    bp = theFn.Bp;
                    pt0 = pl.Terms[side];
                    pt1 = theFn.FnOf;
                }
            }
        }
        var spec0 = SpecOfTerm(cm, pt0);
        var spec1 = SpecOfTerm(cm, pt1);
        var subj0 = SubjectOfTerm(cm, pt0);
        var subj1 = SubjectOfTerm(cm, pt1);
        if (subj0 is not null && spec0 is null) spec0 = InferenceSubjects.AsConstant(cm, subj0);
        if (subj1 is not null && spec1 is null) spec1 = InferenceSubjects.AsConstant(cm, subj1);
        if (bp != cm.If.RRegionalContainment)
        {
            var K0 = BinaryPredicates.TermKind(cm.Calculus, bp, 0);
            var K1 = BinaryPredicates.TermKind(cm.Calculus, bp, 1);
            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K0)) CautiouslySetKind(cm, subj0, K0);
            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K1)) CautiouslySetKind(cm, subj1, K1);
        }
        if (BinaryPredicateFamilies.Assert(bp!, subj0, spec0, subj1, spec1) == 0)
        {
            // Issue a problem message for failure to assert
            cm.Foundation.Log("$2 on ($j, $P; $j, $P)\n", bp, subj0, spec0, subj1, spec1);
            if (Rvalues.IsNothingObjectConstant(cm, spec0) != 0 ||
                Rvalues.IsNothingObjectConstant(cm, spec1) != 0)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_RelationFailedOnNothing", Section, 347),
                    "that is an assertion which involves 'nothing'",
                    "which looks as if it might be trying to give me negative rather " +
                    "than positive information. There's no need to tell me something " +
                    "like 'Nothing is in the box.': just don't put anything in the box, " +
                    "and then nothing will be in it.");
            else
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("BelievedImpossible", Section, 355),
                    "that is an assertion I can't puzzle out",
                    "which seems to involve placing two things in some sort of " +
                    "relationship, but if so then I can't make it work. Perhaps the " +
                    "sentence is too complicatedly phrased, and could be broken up " +
                    "into two or more sentences?");
        }
        return true;
    }

    public static void CautiouslySetKind(CompilerModule cm, InferenceSubject? inst, Kind? k)
    {
        if (inst is null || k is null) return;
        if (KindsK.Eq(k, cm.If.KThing)) return;
        var instanceWo = InstanceSubjects.ToObjectInstance(cm, inst);
        if (instanceWo is null) return;
        Instances.SetKind(cm, instanceWo, k);
    }

    private static readonly ObjectAnnotation<NonlocalVariable> ConstantNonlocalVariable = new(CoreModule.ConstantNonlocalVariableAnnot);

    public static ParseNode? SpecOfTerm(CompilerModule cm, PcalcTerm pt)
    {
        if (pt.Function is not null) return null;
        if (pt.Variable >= 0) return cm.Knowledge.CurrentInterpretationAsSpec![pt.Variable];
        return pt.Constant;
    }

    public static InferenceSubject? SubjectOfTerm(CompilerModule cm, PcalcTerm pt)
    {
        if (pt.Function is not null) return null;
        if (pt.Variable >= 0) return cm.Knowledge.CurrentInterpretationAsInfs![pt.Variable];
        var spec = pt.Constant;
        if (Node.Is(spec, (uint)CoreModule.ConstantNt))
            return InferenceSubjects.FromSpecification(cm, spec);
        if (Specifications.IsDescription(cm, spec) != 0)
        {
            if (Descriptions.ToInstance(cm, spec) is not null)
                return Instances.AsSubject(cm, Descriptions.ToInstance(cm, spec));
            if (Specifications.ToKind(cm, spec) is not null)
                return KindSubjects.FromKind(cm, Specifications.ToKind(cm, spec));
        }
        if (Node.Is(spec, (uint)CoreModule.NonlocalVariableNt))
        {
            var diversion = NonlocalVariables.GetAlias(cm, ConstantNonlocalVariable.Get(spec));
            if (diversion is not null) return diversion;
        }
        return null;
    }

    public static int TestableAtCompileTime(CompilerModule cm, PcalcProp? prop)
    {
        for (var pl = prop; pl is not null; pl = pl.Next)
        {
            switch (pl.Element)
            {
                case Atoms.PredicateAtom:
                    switch (pl.Arity)
                    {
                        case 1:
                            {
                                var up = (UnaryPredicate)pl.Predicate!;
                                if (UnaryPredicateFamilies.Testable(up) == 0) return 0;
                                break;
                            }
                        case 2: return 0;
                    }
                    break;
                default: return 0;
            }
        }
        return 1;
    }

    public static int TestAtCompileTime(CompilerModule cm, PcalcProp? prop, InferenceSubject? about)
    {
        if (TestableAtCompileTime(cm, prop) == 0) return 2; // NOT_APPLICABLE
        for (var pl = prop; pl is not null; pl = pl.Next)
        {
            switch (pl.Element)
            {
                case Atoms.PredicateAtom:
                    switch (pl.Arity)
                    {
                        case 1:
                            {
                                var up = (UnaryPredicate)pl.Predicate!;
                                if (UnaryPredicateFamilies.Test(up, about) == 0) return 0;
                                break;
                            }
                    }
                    break;
            }
        }
        return 1;
    }

    public static void IssueCouldntProblem(CompilerModule cm, Adjective? aph, int parity)
    {
        var k = cm.Knowledge;
        if (k.LastCouldntAssertAt != cm.Syntax.CurrentSentence)
        {
            var W = Adjectives.GetNominativeSingular(cm.Linguistics, aph!);
            PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(cm.Problems, 2, W);
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_CantAssertAdjective", Section, 536));
            if (parity == 0) PM.IssueProblemSegment(cm.Problems,
                "In the sentence %1, you ask me to arrange for something not to be " +
                "'%2' at the start of play. This is only possible when an adjective " +
                "talks about an either/or property, like 'open'/'closed' - if there " +
                "are three or more possibilities then it's ambiguous. Even if there " +
                "are only two possibilities, I can't always fix them just on your " +
                "request - 'visible'/'invisible', for instance, is something I can " +
                "test during play at any time, but not something I can arrange at " +
                "the start.");
            else PM.IssueProblemSegment(cm.Problems,
                "In the sentence %1, you ask me to arrange for something to be '%2' " +
                "at the start of play. There are some adjectives ('open' or 'dark', " +
                "for instance) which I can fix, but others are just too vague. For " +
                "example, saying 'Peter is visible.' isn't allowed, because it " +
                "doesn't tell me where Peter is. Like 'visible', being '%2' is " +
                "something I can test during play at any time, but not something " +
                "I can arrange at the start.");
            PM.IssueProblemEnd(cm.Problems);
            k.LastCouldntAssertAt = cm.Syntax.CurrentSentence;
        }
    }
}
