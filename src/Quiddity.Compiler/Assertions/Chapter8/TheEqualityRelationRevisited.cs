// Ported from Inform 7, assertions module: Chapter 8/The Equality Relation Revisited.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>
/// The parts of the behavior of the equality and empty relations which the calculus
/// module cannot supply for itself (upstream's <c>EqualityDetails::</c>).
/// </summary>
public static partial class EqualityDetails
{
    public static void Start(CompilerModule cm)
    {
        var eq = cm.Calculus.EqualityBpFamily;
        eq.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, t, k, kr, tck) => Typecheck(cm, self, bp, t, k, kr, tck)));
        eq.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, i0, s0, i1, s1) => Assert(cm, self, bp, (InferenceSubject?)i0, s0, (InferenceSubject?)i1, s1)));
        eq.Methods.Add(BinaryPredicateFamilies.SchemaBpfMtid, (BpfSchema)((self, task, bp, asch) => Schema(cm, self, task, bp, asch)));

        var empty = cm.Calculus.EmptyBpFamily;
        empty.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, t, k, kr, tck) => TypecheckEmpty(cm, self, bp, t, k, kr, tck)));
        empty.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, i0, s0, i1, s1) => AssertEmpty(cm, self, bp, (InferenceSubject?)i0, s0, (InferenceSubject?)i1, s1)));
        empty.Methods.Add(BinaryPredicateFamilies.SchemaBpfMtid,
            (BpfSchema)((self, task, bp, asch) => SchemaEmpty(cm, self, task, bp, asch)));
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms,
        Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck)
    {
        cm.Foundation.LogIf(cm.Kinds.MatchingDA, "Typecheck %u '==' %u\n", kindsOfTerms[0], kindsOfTerms[1]);
        if ((cm.Kinds.KUnderstanding is not null) && (Quiddity.Kinds.Kinds.Eq(kindsOfTerms[0], cm.Kinds.KUnderstanding)) &&
                (Quiddity.Kinds.Kinds.Eq(kindsOfTerms[1], cm.Kinds.KText)))
        {
            cm.Foundation.LogIf(cm.Kinds.MatchingDA, "No!\n");
            CoreStandardProblems.TcpProblem(cm,
                new Sigil("PM_TextIsNotTopic", "inform7/assertions-module/Chapter 8/The Equality Relation Revisited.w", 29), tck,
                "though they look the same, because both are written in double " +
                "quotes, text values can't in fact be used as topics, so it's " +
                "impossible to store this piece of text in that location.");
            return Quiddity.Kinds.Kinds.NeverMatch;
        }

        if (PluginCalls.TypecheckEquality(cm, kindsOfTerms[0], kindsOfTerms[1]) != 0)
            return Quiddity.Kinds.Kinds.AlwaysMatch;
        if ((KindsBehaviour.IsObject(cm.Kinds, kindsOfTerms[0])) &&
            (Properties.CanNameCoincideWithKind(cm, kindsOfTerms[1]) != 0))
        {
            // Apply rule (b) about property names coinciding with kind names
            var prn = Properties.PropertyWithSameNameAs(cm, kindsOfTerms[1]);
            if (prn is null)
            {
                if (tck!.LogToI6Text)
                    cm.Foundation.Log("Comparison of object with %u value\n", kindsOfTerms[1]);
                CoreProblems.QuoteKind(cm, 4, kindsOfTerms[1]);
                CoreStandardProblems.TcpProblem(cm,
                    new Sigil("PM_NonPropertyCompared", "inform7/assertions-module/Chapter 8/The Equality Relation Revisited.w", 64), tck,
                    "taken literally that says that an object is the same as a " +
                    "value. Maybe you intended to say that the object " +
                    "has a property - but right now %4 is not yet a property; if you " +
                    "want to use it as one, you'll need to say so. (You can turn a " +
                    "kind of value - say, 'colour' - into a property by writing - " +
                    "say - 'A thing has a colour.')");
                return Quiddity.Kinds.Kinds.NeverMatch;
            }
        }
        else if ((cm.Kinds.KUnderstanding is not null) && (Quiddity.Kinds.Kinds.Eq(kindsOfTerms[1], cm.Kinds.KUnderstanding)) &&
                (Quiddity.Kinds.Kinds.Eq(kindsOfTerms[0], cm.Kinds.KSnippet)))
            return Quiddity.Kinds.Kinds.AlwaysMatch;
        else if ((cm.Kinds.KUnderstanding is not null) && (Quiddity.Kinds.Kinds.Eq(kindsOfTerms[0], cm.Kinds.KUnderstanding)) &&
                (Quiddity.Kinds.Kinds.Eq(kindsOfTerms[1], cm.Kinds.KSnippet)))
            return Quiddity.Kinds.Kinds.AlwaysMatch;
        else if ((Quiddity.Kinds.Kinds.Eq(kindsOfTerms[1], cm.Kinds.KText)) &&
                (Quiddity.Kinds.Kinds.Eq(kindsOfTerms[0], cm.Kinds.KResponse)))
            return Quiddity.Kinds.Kinds.AlwaysMatch;
        else
        {
            // Allow the case of equality of values of the same construction
            if (BothTermsOfSameConstruction(cm, kindsOfTerms[0], kindsOfTerms[1], cm.Kinds.ConRule) != 0)
                return Quiddity.Kinds.Kinds.AlwaysMatch;
            if (BothTermsOfSameConstruction(cm, kindsOfTerms[0], kindsOfTerms[1], cm.Kinds.ConRulebook) != 0)
                return Quiddity.Kinds.Kinds.AlwaysMatch;
            if (BothTermsOfSameConstruction(cm, kindsOfTerms[0], kindsOfTerms[1], cm.Kinds.ConActivity) != 0)
                return Quiddity.Kinds.Kinds.AlwaysMatch;
            if ((Quiddity.Kinds.Kinds.Compatible(cm.Kinds, kindsOfTerms[0], kindsOfTerms[1]) == Quiddity.Kinds.Kinds.NeverMatch) &&
                (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, kindsOfTerms[1], kindsOfTerms[0]) == Quiddity.Kinds.Kinds.NeverMatch))
            {
                if (tck!.LogToI6Text)
                    cm.Foundation.Log("Unable to compare %u with %u\n", kindsOfTerms[0], kindsOfTerms[1]);
                return TypecheckPropositions.NeverMatchSayingWhyNot;
            }
        }
        return Quiddity.Kinds.Kinds.AlwaysMatch;
    }

    public static int BothTermsOfSameConstruction(CompilerModule cm, Kind? k0, Kind? k1, KindConstructor? cons)
    {
        if ((Quiddity.Kinds.Kinds.GetConstruct(k0) == cons) && (Quiddity.Kinds.Kinds.GetConstruct(k1) == cons))
            return 1;
        return 0;
    }

    public static int TypecheckEmpty(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms,
        Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck) => Quiddity.Kinds.Kinds.AlwaysMatch;

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0,
        ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1)
    {
        if (Lvalues.IsActualNONLOCALVARIABLE(cm, spec0) != 0)
        {
            var q = AssertionsNodeAnnotations.ConstantNonlocalVariable.Get(spec0);
            var allowed = true;
            if ((cm.Knowledge.PrevailingMood != Certainty.UnknownCe) && (cm.Knowledge.PrevailingMood != Certainty.LikelyCe))
                allowed = false;
            if ((NonlocalVariables.IsConstant(cm, q) != 0) && (cm.Knowledge.PrevailingMood == Certainty.CertainCe))
                allowed = true;
            if (!allowed)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_CantQualifyVariableValues", "inform7/assertions-module/Chapter 8/The Equality Relation Revisited.w", 125),
                    "a variable can only be given its value straightforwardly or " +
                    "qualified by 'usually'",
                    "not with 'always', 'seldom' or 'never'.");
            else PropertyInferences.Draw(cm,
                NonlocalVariables.ToSubject(cm, q), cm.Knowledge.PVariableInitialValue, spec1);
            return 1;
        }
        return 0;
    }

    public static int AssertEmpty(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0,
        ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1) => 0;

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch)
    {
        var st = new Kind?[2];
        st[0] = Cinders.KindOfTerm(cm, asch!.Pt0);
        st[1] = Cinders.KindOfTerm(cm, asch.Pt1);

        if ((KindsBehaviour.IsObject(cm.Kinds, st[0])) &&
            (Properties.CanNameCoincideWithKind(cm, st[1]) != 0) && (Properties.PropertyWithSameNameAs(cm, st[1]) is not null))
        {
            // Handle the case of setting a property of A to B
            var prn = Properties.PropertyWithSameNameAs(cm, st[1]);
            switch (task)
            {
                case BinaryPredicateFamilies.TestAtomTask:
                    Schemas.Modify(cm.Calculus, asch.Schema!, "*1.%n == *2", RTProperties.Iname(cm, prn));
                    return 1;
                case BinaryPredicateFamilies.NowAtomFalseTask:
                    break;
                case BinaryPredicateFamilies.NowAtomTrueTask:
                    Schemas.Modify(cm.Calculus, asch.Schema!, "*1.%n = *2", RTProperties.Iname(cm, prn));
                    return 1;
            }
            return 0;
        }

        if ((Quiddity.Kinds.Kinds.Eq(st[0], cm.Kinds.KResponse)) && (Quiddity.Kinds.Kinds.Eq(st[1], cm.Kinds.KText)))
        {
            // Handle the case of setting a response to a text
            switch (task)
            {
                case BinaryPredicateFamilies.TestAtomTask:
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_ResponseComparisonUnsafe", "inform7/assertions-module/Chapter 8/The Equality Relation Revisited.w", 256),
                        "for complicated internal reasons this comparison isn't safe to perform",
                        "and might give you a falsely negative result. To avoid what might " +
                        "be misleading, you aren't allowed to compare a response to text.");
                    break;
                case BinaryPredicateFamilies.NowAtomFalseTask:
                    break;
                case BinaryPredicateFamilies.NowAtomTrueTask:
                    Schemas.Modify(cm.Calculus, asch.Schema!, "CopyPV(ResponseTexts-->((*1)-1), *^2)");
                    return 1;
            }
            return 0;
        }

        switch (task)
        {
            case BinaryPredicateFamilies.TestAtomTask:
                if ((st[0] is not null) && (st[1] is not null))
                    Schemas.Modify(cm.Calculus, asch.Schema!, "%S",
                        EqualitySchemas.InterpretEquality(cm, st[0], st[1]));
                else if (cm.Foundation.Errors.ProblemCount == 0)
                {
                    cm.Foundation.Log("$0 and $0; %u and %u\n", new PcalcTermBox(asch.Pt0), new PcalcTermBox(asch.Pt1),
                        st[0], st[1]);
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 8/The Equality Relation Revisited.w", 199),
                        "that would involve comparing things which don't mean " +
                        "anything to me",
                        "so I'm lost.");
                }
                return 1;
            case BinaryPredicateFamilies.NowAtomFalseTask:
                break;
            case BinaryPredicateFamilies.NowAtomTrueTask:
                {
                    var storageClass = Lvalues.GetStorageForm(cm, asch.Pt0.Constant);
                    if ((storageClass == NodeType.UnknownNt) &&
                        (Quiddity.Kinds.Kinds.GetConstruct(st[0]) == cm.Kinds.ConProperty))
                        storageClass = (uint)CoreModule.PropertyValueNt;
                    // Check that the assignment is between compatible kinds
                    if (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, st[1], st[0]) == Quiddity.Kinds.Kinds.NeverMatch)
                    {
                        var dst = new Kind?[2];
                        dst[0] = Quiddity.Kinds.Kinds.DereferenceProperties(cm.Kinds, st[0]);
                        dst[1] = Quiddity.Kinds.Kinds.DereferenceProperties(cm.Kinds, st[1]);
                        if (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, dst[1], dst[0]) == Quiddity.Kinds.Kinds.NeverMatch)
                        {
                            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                            CoreProblems.QuoteKind(cm, 2, st[1]);
                            CoreProblems.QuoteKind(cm, 3, st[0]);
                            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                                new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 8/The Equality Relation Revisited.w", 294));
                            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                                "In the line %1, you seem to be asking me to put %2 into %3, " +
                                "which can't safely be done.");
                            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                            asch.Schema = null;
                            return 1;
                        }
                    }
                    if (storageClass == NodeType.UnknownNt)
                    {
                        // Issue a problem message for setting a constant
                        if (Rvalues.ToInstance(cm, asch.Pt0.Constant) is not null)
                        {
                            if (KindsBehaviour.IsObject(cm.Kinds, Specifications.ToKind(cm, asch.Pt0.Constant)))
                                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                                    new Sigil("PM_CantEquateValues", "inform7/assertions-module/Chapter 8/The Equality Relation Revisited.w", 310),
                                    "equality is not something I can change",
                                    "so either those are already the same or are different, and I " +
                                    "can't alter matters.");
                            else
                                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                                    new Sigil("PM_CantChangeNamedConstant", "inform7/assertions-module/Chapter 8/The Equality Relation Revisited.w", 315),
                                    "I can't change that",
                                    "because it is a name for a constant value. Some named values, " +
                                    "like 'the score', can be changed, because they were defined " +
                                    "as values that vary. But others are fixed. If we write 'The " +
                                    "oak tree can be sturdy, lightning-struck or leaning.', for " +
                                    "instance, then 'sturdy' is a name for a value which is fixed, " +
                                    "just as the number '7' is fixed.");
                        }
                        asch.Schema = null;
                    }
                    else
                    {
                        // Handle the case of setting a nonlocal variable which needs a special schema
                        var nlv = Lvalues.GetNonlocalVariableIfAny(cm, asch.Pt0.Constant);
                        if ((nlv is not null) && (NonlocalVariables.MustBeConstant(cm, nlv) != 0))
                        {
                            asch.Schema = null;
                            return 1;
                        }
                        NonlocalVariables.WarnAboutChange(cm, nlv);
                        var exotica = RTVariables.GetWriteSchema(cm, nlv);
                        if (exotica is not null)
                        {
                            Schemas.Modify(cm.Calculus, asch.Schema!, "%S", exotica);
                            return 1;
                        }
                        var prototype = Str.New();
                        CompileLvalues.InterpretStore(cm, prototype, storageClass, st[0], st[1], 0);
                        Schemas.Modify(cm.Calculus, asch.Schema!, "%S", prototype);
                        // Add a check that the value is of the right kind of object, if need be
                        if ((Quiddity.Kinds.Kinds.Compatible(cm.Kinds, st[1], st[0]) == Quiddity.Kinds.Kinds.SometimesMatch) &&
                            (KindsBehaviour.IsSubkindOfObject(cm.Kinds, st[0])))
                        {
                            var TEMP = Str.New();
                            cm.Foundation.WriteTo(TEMP,
                                "; if (~~(*1 ofclass %n)) IssueSetVariableRTP(*1, \"*?\", \"",
                                RTKindDeclarations.Iname(cm, st[0]));
                            KindsTextual.Write(cm.Kinds, TEMP, st[0]);
                            cm.Foundation.WriteTo(TEMP, "\");");
                            Schemas.Append(cm.Calculus, asch.Schema!, "%S", TEMP);
                        }
                    }
                    return 1;
                }
        }
        return 0;
    }

    public static int SchemaEmpty(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch) => 0;
}
