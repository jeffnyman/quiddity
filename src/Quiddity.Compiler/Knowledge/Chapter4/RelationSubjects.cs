// Ported from Inform 7, knowledge module: Chapter 4/Relation Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public InferenceSubjectFamily? RelationsFamily; // relations_family
}

public static partial class RelationSubjects
{
    private const string Section = "Chapter 4/Relation Subjects.w";

    public static InferenceSubjectFamily? Family(CompilerModule cm)
    {
        if (cm.Knowledge.RelationsFamily is null)
        {
            var f = InferenceSubjects.NewFamily(cm)!;
            cm.Knowledge.RelationsFamily = f;
            f.Methods!.Add(KnowledgeModule.GetDefaultCertaintyInfsMtid, (InfsGetDefaultCertaintyMethod)Certainty);
            f.Methods.Add(KnowledgeModule.CheckModelInfsMtid, (InfsCheckModelMethod)CheckModel);
            f.Methods.Add(KnowledgeModule.CompleteModelInfsMtid, (InfsCompleteModelMethod)CompleteModel);
            f.Methods.Add(KnowledgeModule.GetNameTextInfsMtid, (InfsGetNameTextMethod)GetName);
        }
        return cm.Knowledge.RelationsFamily;
    }

    public static InferenceSubject? FromBp(CompilerModule cm, BinaryPredicate? bp) =>
        (InferenceSubject?)bp!.KnowledgeAboutBp;

    public static InferenceSubject? New(CompilerModule cm, BinaryPredicate? bp) =>
        InferenceSubjects.New(cm, cm.Knowledge.Relations, Family(cm), bp, null);

    public static BinaryPredicate? ToBp(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is not null && infs.InfsFamily == cm.Knowledge.RelationsFamily)
            return (BinaryPredicate?)infs.Represents;
        return null;
    }

    public static int Certainty(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs) =>
        Linguistics.Certainty.CertainCe;

    public static void GetName(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? from, ref Wording W) =>
        W = Wordings.EmptyWording;

    public static void CompleteModel(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? infs)
    {
        var domainSize = cm.Foundation.Memory.NumberCreated<InferenceSubject>();
        var bp = ToBp(cm, infs);
        if (ExplicitRelations.StoredDynamically(cm, bp) != 0) return;
        if (ExplicitRelations.GetFormOfRelation(cm, bp) == AssertionsModule.RelationEquiv && bp!.RightWayRound)
        {
            RTRelations.EquivalenceRelationMakeSingletonPartitions(cm, bp, domainSize);
            foreach (var i in Inferences.PositiveKnowledgeLoop(cm, FromBp(cm, bp), cm.Knowledge.RelationInf))
            {
                InferenceSubject? infs0 = null, infs1 = null;
                RelationInferences.GetTermSubjects(cm, i, ref infs0, ref infs1);
                RTRelations.EquivalenceRelationMergeClasses(cm, bp, domainSize,
                    infs0!.AllocationId, infs1!.AllocationId);
            }
            RTRelations.EquivalenceRelationAddProperties(cm, bp);
        }
    }

    public static void CheckModel(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? infs)
    {
        var bp = ToBp(cm, infs);
        var f = ExplicitRelations.GetFormOfRelation(cm, bp);
        if (bp!.RightWayRound && (f == AssertionsModule.RelationOtoO || f == AssertionsModule.RelationSymOtoO))
            CheckOtoORelation(cm, bp);
        if (bp.RightWayRound && (f == AssertionsModule.RelationOtoV || f == AssertionsModule.RelationVtoO))
            CheckOtoVRelation(cm, bp);
    }

    public static void CheckOtoORelation(CompilerModule cm, BinaryPredicate? bp)
    {
        var mem = cm.Foundation.Memory;
        var nc = mem.NumberCreated<InferenceSubject>();
        var rightCounts = new int[nc];
        var rightFirst = new Inference?[nc];
        var rightSecond = new Inference?[nc];
        var prn = ExplicitRelations.GetI6StorageProperty(cm, bp);
        foreach (var infs in mem.LoopOver<InferenceSubject>()) rightCounts[infs.AllocationId] = 0;
        foreach (var infs in mem.LoopOver<InferenceSubject>())
        {
            Inference? inf1 = null;
            var leftc = 0;
            foreach (var inf in Inferences.KnowledgeLoop(cm, infs, cm.Knowledge.PropertyInf))
            {
                if (PropertyInferences.GetProperty(cm, inf) == prn &&
                    Inferences.GetCertainty(cm, inf) == Linguistics.Certainty.CertainCe)
                {
                    var val = PropertyInferences.GetValue(cm, inf);
                    var infs2 = InferenceSubjects.FromSpecification(cm, val);
                    leftc++;
                    if (infs2 is not null)
                    {
                        var m = rightCounts[infs2.AllocationId]++;
                        if (m == 0) rightFirst[infs2.AllocationId] = inf;
                        if (m == 1) rightSecond[infs2.AllocationId] = inf;
                    }
                    if (leftc == 1) inf1 = inf;
                    if (leftc == 2)
                    {
                        CoreStandardProblems.InfsContradictionProblem(cm,
                            KnowledgeSigils.P("BelievedImpossible", Section, 119),
                            Inferences.WhereInferred(cm, inf1),
                            Inferences.WhereInferred(cm, inf),
                            infs, "can only relate to one other thing in this way",
                            "since the relation in question is one-to-one.");
                    }
                }
            }
        }
        foreach (var infs in mem.LoopOver<InferenceSubject>())
        {
            if (rightCounts[infs.AllocationId] >= 2)
            {
                CoreStandardProblems.InfsContradictionProblem(cm,
                    KnowledgeSigils.P("PM_Relation1to1Right", Section, 130),
                    Inferences.WhereInferred(cm, rightFirst[infs.AllocationId]),
                    Inferences.WhereInferred(cm, rightSecond[infs.AllocationId]),
                    infs, "can only relate to one other thing in this way",
                    "since the relation in question is one-to-one.");
            }
        }
    }

    public static void CheckOtoVRelation(CompilerModule cm, BinaryPredicate? bp)
    {
        var mem = cm.Foundation.Memory;
        var nc = mem.NumberCreated<InferenceSubject>();
        var rightCounts = new int[nc];
        var rightFirst = new Inference?[nc];
        var rightSecond = new Inference?[nc];
        var leftCounts = new int[nc];
        var leftFirst = new Inference?[nc];
        var leftSecond = new Inference?[nc];
        foreach (var infs in mem.LoopOver<InferenceSubject>()) rightCounts[infs.AllocationId] = 0;
        foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, FromBp(cm, bp), cm.Knowledge.RelationInf))
        {
            ParseNode? leftVal = null;
            ParseNode? rightVal = null;
            RelationInferences.GetTermSpecs(cm, inf, ref leftVal, ref rightVal);
            var leftInfs = InferenceSubjects.FromSpecification(cm, leftVal);
            var rightInfs = InferenceSubjects.FromSpecification(cm, rightVal);
            var leftId = leftInfs is not null ? leftInfs.AllocationId : -1;
            var rightId = rightInfs is not null ? rightInfs.AllocationId : -1;
            if (leftId >= 0)
            {
                var m = leftCounts[leftId]++;
                if (m == 0) leftFirst[leftId] = inf;
                if (m == 1) leftSecond[leftId] = inf;
            }
            if (rightId >= 0)
            {
                var m = rightCounts[rightId]++;
                if (m == 0) rightFirst[rightId] = inf;
                if (m == 1) rightSecond[rightId] = inf;
            }
        }
        if (ExplicitRelations.GetFormOfRelation(cm, bp) == AssertionsModule.RelationVtoO)
        {
            foreach (var infs in mem.LoopOver<InferenceSubject>())
            {
                if (leftCounts[infs.AllocationId] >= 2)
                {
                    CoreStandardProblems.InfsContradictionProblem(cm,
                        KnowledgeSigils.P("PM_RelationVtoOContradiction", Section, 188),
                        Inferences.WhereInferred(cm, leftFirst[infs.AllocationId]),
                        Inferences.WhereInferred(cm, leftSecond[infs.AllocationId]),
                        infs, "can only relate to one other thing in this way",
                        "since the relation in question is various-to-one.");
                }
            }
        }
        else
        {
            foreach (var infs in mem.LoopOver<InferenceSubject>())
            {
                if (rightCounts[infs.AllocationId] >= 2)
                {
                    CoreStandardProblems.InfsContradictionProblem(cm,
                        KnowledgeSigils.P("PM_RelationOtoVContradiction", Section, 199),
                        Inferences.WhereInferred(cm, rightFirst[infs.AllocationId]),
                        Inferences.WhereInferred(cm, rightSecond[infs.AllocationId]),
                        infs, "can only be related to by one other thing in this way",
                        "since the relation in question is one-to-various.");
                }
            }
        }
    }
}
