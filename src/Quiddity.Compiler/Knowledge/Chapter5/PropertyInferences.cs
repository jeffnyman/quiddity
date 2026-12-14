// Ported from Inform 7, knowledge module: Chapter 5/Property Inferences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>property_inference_data</c>.</summary>
public sealed class PropertyInferenceData : Allocated
{
    public Property? InferredProperty;
    public ParseNode? InferredPropertyValue;
}

public sealed partial class KnowledgeModule
{
    public InferenceFamily? PropertyInf; // property_inf
}

public static partial class PropertyInferences
{
    private const string Section = "Chapter 5/Property Inferences.w";
    private static readonly ObjectAnnotation<Kind> KindOfValue = new(CoreModule.KindOfValueAnnot);

    public static void Start(CompilerModule cm)
    {
        var f = Inferences.NewFamily(cm, Str.Literal("property_inf"))!;
        cm.Knowledge.PropertyInf = f;
        f.Methods!.Add(KnowledgeModule.LogDetailsInfMtid, (InfLogDetailsMethod)LogDetails);
        f.Methods.Add(KnowledgeModule.CompareInfMtid, (InfCompareMethod)Cmp);
        f.Methods.Add(KnowledgeModule.ExplainContradictionInfMtid, (InfExplainContradictionMethod)ExplainContradiction);
    }

    public static Inference? New(CompilerModule cm, InferenceSubject? subj, Property? prn, ParseNode? val)
    {
        Inferences.ProtectedModelProcedure(cm);
        if (prn is null) InternalErrorException.Raise("null property inference", "inform7/knowledge-module/Chapter 5/Property Inferences.w", 31);
        var data = cm.Foundation.Memory.Create<PropertyInferenceData>();
        data.InferredProperty = prn;
        data.InferredPropertyValue = val;
        var c = cm.Knowledge.PrevailingMood;
        if (c == Certainty.UnknownCe) c = InferenceSubjects.GetDefaultCertainty(cm, subj);
        return Inferences.CreateInference(cm, cm.Knowledge.PropertyInf, data, c);
    }

    public static void Draw(CompilerModule cm, InferenceSubject? subj, Property? prn, ParseNode? val)
    {
        var i = New(cm, subj, prn, val);
        Inferences.JoinInference(cm, i, subj);
    }

    public static void DrawFromMetadata(CompilerModule cm, InferenceSubject? subj, Property? prn, ParseNode? val, int source)
    {
        cm.Knowledge.AssertRecursionDepth++;
        var i = New(cm, subj, prn, val);
        i!.DrawnFromElsewhere = source;
        Inferences.JoinInference(cm, i, subj);
        cm.Knowledge.AssertRecursionDepth--;
    }

    public static void DrawNegated(CompilerModule cm, InferenceSubject? subj, Property? prn, ParseNode? val)
    {
        var i = New(cm, subj, prn, val);
        i!.Certainty = -i.Certainty;
        Inferences.JoinInference(cm, i, subj);
    }

    public static void LogDetails(CompilerModule cm, InferenceFamily? f, Inference? inf)
    {
        var data = (PropertyInferenceData)inf!.Data!;
        cm.Foundation.Log("(%W)", data.InferredProperty!.Name);
        if (data.InferredPropertyValue is not null) cm.Foundation.Log(":=$P", data.InferredPropertyValue);
    }

    public static int Cmp(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2)
    {
        var data1 = (PropertyInferenceData)i1!.Data!;
        var data2 = (PropertyInferenceData)i2!.Data!;
        var pr1 = data1.InferredProperty;
        var pr2 = data2.InferredProperty;
        if (pr1 is not null && Properties.IsEitherOr(cm, pr1) != 0 &&
            pr2 is not null && Properties.IsEitherOr(cm, pr2) != 0 &&
            (pr1 == EitherOrProperties.GetNegation(cm, pr2) ||
             pr2 == EitherOrProperties.GetNegation(cm, pr1))) pr2 = pr1;
        var c = Inferences.MeasureProperty(cm, pr1) - Inferences.MeasureProperty(cm, pr2);
        if (c > 0) return KnowledgeModule.CiDifferInTopic;
        if (c < 0) return -KnowledgeModule.CiDifferInTopic;
        c = Inferences.MeasureInf(cm, i1) - Inferences.MeasureInf(cm, i2);
        var val1 = data1.InferredPropertyValue;
        var val2 = data2.InferredPropertyValue;
        if (data1.InferredProperty != data2.InferredProperty ||
            (val1 is not null && val2 is not null && Rvalues.CompareCONSTANT(cm, val1, val2) == 0))
        {
            var M = KnowledgeModule.CiDifferInContent;
            if (Properties.IsEitherOr(cm, pr1) != 0) M = KnowledgeModule.CiDifferInBooleanContent;
            if (c > 0) return M;
            if (c < 0) return -M;
        }
        if (c > 0) return KnowledgeModule.CiDifferInCopyOnly;
        if (c < 0) return -KnowledgeModule.CiDifferInCopyOnly;
        return KnowledgeModule.CiIdentical;
    }

    private static void MetadataProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            KnowledgeSigils.P("Untestable", Section, 199),
            "this looks like a contradiction",
            "because it contradicts a value set by the metadata file in the " +
            "materials folder for the project.");

    private static void DateProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            KnowledgeSigils.P("Untestable", Section, 205),
            "this looks like a contradiction",
            "because it contradicts a value set according to today's date.");

    private static void IfidProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            KnowledgeSigils.P("Untestable", Section, 210),
            "this looks like a contradiction",
            "because it contradicts a value set from the project's IFID, which " +
            "can be set either with a 'uuid.txt' file in the project bundle, or " +
            "else by using the 'Use project IFID of \"...\"' option.");

    private static void CompilerProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            KnowledgeSigils.P("Untestable", Section, 217),
            "this looks like a contradiction",
            "because it contradicts a value set by the compiler itself. I am " +
            "what I am.");

    public static int ExplainContradiction(CompilerModule cm, InferenceFamily? f, Inference? A, Inference? B, int similarity, InferenceSubject? subj)
    {
        var AData = (PropertyInferenceData)A!.Data!;
        var BData = (PropertyInferenceData)B!.Data!;
        cm.Foundation.Log("A = $I\nB = $I\n", A, B);
        var syn = cm.Syntax;
        syn.CurrentSentence = B.InferredFrom;
        if (BData.InferredProperty == cm.Knowledge.PVariableInitialValue)
        {
            if (A.DrawnFromElsewhere == KnowledgeModule.InferenceDrawnFromMetadata)
            {
                syn.CurrentSentence = B.InferredFrom;
                MetadataProblem(cm);
            }
            else if (B.DrawnFromElsewhere == KnowledgeModule.InferenceDrawnFromMetadata)
            {
                syn.CurrentSentence = A.InferredFrom;
                MetadataProblem(cm);
            }
            else if (A.DrawnFromElsewhere == KnowledgeModule.InferenceDrawnFromDate)
            {
                syn.CurrentSentence = B.InferredFrom;
                DateProblem(cm);
            }
            else if (B.DrawnFromElsewhere == KnowledgeModule.InferenceDrawnFromDate)
            {
                syn.CurrentSentence = A.InferredFrom;
                DateProblem(cm);
            }
            else if (A.DrawnFromElsewhere == KnowledgeModule.InferenceDrawnFromIfid)
            {
                syn.CurrentSentence = B.InferredFrom;
                IfidProblem(cm);
            }
            else if (B.DrawnFromElsewhere == KnowledgeModule.InferenceDrawnFromIfid)
            {
                syn.CurrentSentence = A.InferredFrom;
                IfidProblem(cm);
            }
            else if (A.DrawnFromElsewhere == KnowledgeModule.InferenceDrawnFromCompiler)
            {
                syn.CurrentSentence = B.InferredFrom;
                CompilerProblem(cm);
            }
            else if (B.DrawnFromElsewhere == KnowledgeModule.InferenceDrawnFromCompiler)
            {
                syn.CurrentSentence = A.InferredFrom;
                CompilerProblem(cm);
            }
            else
            {
                CoreStandardProblems.TwoSentencesProblem(cm,
                    KnowledgeSigils.P("PM_VariableContradiction", Section, 142),
                    A.InferredFrom,
                    "this looks like a contradiction",
                    "because the initial value of this variable seems to be being set " +
                    "in each of these sentences, but with a different outcome.");
            }
        }
        else
        {
            if (Properties.IsValueProperty(cm, BData.InferredProperty) != 0)
            {
                var bp = ValueProperties.GetStoredRelation(cm, BData.InferredProperty);
                if (bp is not null)
                {
                    if (cm.Words.Wordings.Match(Node.GetText(syn.CurrentSentence), Node.GetText(A.InferredFrom)))
                    {
                        PM.QuoteSource(cm.Problems, 1, syn.CurrentSentence);
                        CoreProblems.QuoteRelation(cm, 3, bp);
                        CoreProblems.QuoteSubject(cm, 4, subj);
                        CoreProblems.QuoteSpec(cm, 5, BData.InferredPropertyValue);
                        CoreProblems.QuoteSpec(cm, 6, AData.InferredPropertyValue);
                        StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                            KnowledgeSigils.P("PM_RelationContradiction2", Section, 161));
                        PM.IssueProblemSegment(cm.Problems,
                            "I'm finding a contradiction at the sentence %1, " +
                            "because it means I can't set up %3. " +
                            "On the one hand, %4 should relate to %5, but on the other " +
                            "hand to %6, and this is a relation which doesn't allow " +
                            "such clashes.");
                        PM.IssueProblemEnd(cm.Problems);
                    }
                    else
                    {
                        PM.QuoteSource(cm.Problems, 1, syn.CurrentSentence);
                        PM.QuoteSource(cm.Problems, 2, A.InferredFrom);
                        CoreProblems.QuoteRelation(cm, 3, bp);
                        CoreProblems.QuoteSubject(cm, 4, subj);
                        CoreProblems.QuoteSpec(cm, 5, BData.InferredPropertyValue);
                        CoreProblems.QuoteSpec(cm, 6, AData.InferredPropertyValue);
                        StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                            KnowledgeSigils.P("PM_RelationContradiction", Section, 177));
                        PM.IssueProblemSegment(cm.Problems,
                            "I'm finding a contradiction at the sentences %1 and %2, " +
                            "because between them they set up rival versions of %3. " +
                            "On the one hand, %4 should relate to %5, but on the other " +
                            "hand to %6, and this is a relation which doesn't allow " +
                            "such clashes.");
                        PM.IssueProblemEnd(cm.Problems);
                    }
                    return 1;
                }
            }
            CoreStandardProblems.TwoSentencesProblem(cm,
                KnowledgeSigils.P("PM_PropertyContradiction", Section, 189),
                A.InferredFrom,
                "this looks like a contradiction",
                "because the same property seems to be being set in each of these sentences, " +
                "but with a different outcome.");
        }
        return 1;
    }

    public static Property? GetProperty(CompilerModule cm, Inference? i)
    {
        if (i!.Family != cm.Knowledge.PropertyInf) return null;
        return ((PropertyInferenceData)i.Data!).InferredProperty;
    }

    public static ParseNode? GetValue(CompilerModule cm, Inference? i)
    {
        if (i!.Family != cm.Knowledge.PropertyInf) return null;
        return ((PropertyInferenceData)i.Data!).InferredPropertyValue;
    }

    public static ParseNode? SetValueKind(CompilerModule cm, Inference? i, Kind? K)
    {
        var data = (PropertyInferenceData)i!.Data!;
        KindOfValue.Set(data.InferredPropertyValue!, K);
        return data.InferredPropertyValue;
    }

    public static int EitherOrState(CompilerModule cm, InferenceSubject? subj, Property? prn)
    {
        if (prn is null || subj is null) return Certainty.UnknownCe;
        Property? prnbar = null;
        if (Properties.IsEitherOr(cm, prn) != 0) prnbar = EitherOrProperties.GetNegation(cm, prn);
        for (var k = subj; k is not null; k = InferenceSubjects.NarrowestBroaderSubject(cm, k))
        {
            foreach (var inf in Inferences.KnowledgeLoop(cm, k, cm.Knowledge.PropertyInf))
            {
                var known = GetProperty(cm, inf);
                var c = Inferences.GetCertainty(cm, inf);
                if (known is not null)
                {
                    if (prn == known && c != Certainty.UnknownCe) return c;
                    if (prnbar == known && c != Certainty.UnknownCe) return -c;
                }
            }
        }
        return Certainty.UnknownCe;
    }

    public static int EitherOrStateWithoutInheritance(CompilerModule cm, InferenceSubject? subj, Property? prn, ref ParseNode? where)
    {
        if (prn is null || subj is null) return Certainty.UnknownCe;
        Property? prnbar = null;
        if (Properties.IsEitherOr(cm, prn) != 0) prnbar = EitherOrProperties.GetNegation(cm, prn);
        foreach (var inf in Inferences.KnowledgeLoop(cm, subj, cm.Knowledge.PropertyInf))
        {
            var known = GetProperty(cm, inf);
            var c = Inferences.GetCertainty(cm, inf);
            if (known is not null)
            {
                if (prn == known && c != Certainty.UnknownCe)
                {
                    where = Inferences.WhereInferred(cm, inf);
                    return c;
                }
                if (prnbar == known && c != Certainty.UnknownCe)
                {
                    where = Inferences.WhereInferred(cm, inf);
                    return -c;
                }
            }
        }
        return Certainty.UnknownCe;
    }

    public static int HasOrCanHave(CompilerModule cm, InferenceSubject? subj, Property? prn)
    {
        if (Properties.IsEitherOr(cm, prn) != 0)
        {
            var has = EitherOrState(cm, subj, prn);
            if (has == Certainty.UnknownCe && PropertyPermissions.Find(cm, subj, prn, 1) is not null)
            {
                if (RTProperties.StoredInNegation(cm, prn) != 0)
                    return Certainty.LikelyCe;
                else
                    return Certainty.UnlikelyCe;
            }
            return has;
        }
        if (PropertyPermissions.Find(cm, subj, prn, 1) is not null) return Certainty.LikelyCe;
        return Certainty.UnknownCe;
    }

    public static void VerifyPropStates(CompilerModule cm, InferenceSubject? subj)
    {
        foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, subj, cm.Knowledge.PropertyInf))
        {
            var prn = GetProperty(cm, inf);
            var val = GetValue(cm, inf);
            var PK = ValueProperties.Kind(cm, prn);
            var VK = Specifications.ToKind(cm, val);
            if (KindsK.Compatible(cm.Kinds, VK, PK) != KindsK.AlwaysMatch)
            {
                cm.Foundation.Log("Property value given as %u not %u\n", VK, PK);
                cm.Syntax.CurrentSentence = inf.InferredFrom;
                PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteProperty(cm, 2, prn);
                CoreProblems.QuoteKind(cm, 3, VK);
                CoreProblems.QuoteKind(cm, 4, PK);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_LateInferenceProblem", Section, 345));
                PM.IssueProblemSegment(cm.Problems,
                    "You wrote %1, but that tries to set the value of the '%2' " +
                    "property to %3 - which must be wrong because this property " +
                    "has to be %4.");
                PM.IssueProblemEnd(cm.Problems);
            }
        }
    }

    public static ParseNode? ValueOf(CompilerModule cm, InferenceSubject? subj, Property? prn)
    {
        ParseNode? where = null;
        return PvalReader(cm, subj, prn, ref where, 1);
    }

    public static ParseNode? ValueAndWhere(CompilerModule cm, InferenceSubject? subj, Property? prn, ref ParseNode? where) =>
        PvalReader(cm, subj, prn, ref where, 1);

    public static ParseNode? ValueAndWhereWithoutInheritance(CompilerModule cm, InferenceSubject? subj, Property? prn, ref ParseNode? where) =>
        PvalReader(cm, subj, prn, ref where, 0);

    public static ParseNode? PvalReader(CompilerModule cm, InferenceSubject? subj, Property? prn, ref ParseNode? where, int inherit)
    {
        if (prn is null || subj is null) return null;
        for (var k = subj; k is not null; k = inherit != 0 ? InferenceSubjects.NarrowestBroaderSubject(cm, k) : null)
        {
            foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, k, cm.Knowledge.PropertyInf))
            {
                var known = GetProperty(cm, inf);
                if (known == prn)
                {
                    where = Inferences.WhereInferred(cm, inf);
                    return GetValue(cm, inf);
                }
            }
        }
        return null;
    }
}
