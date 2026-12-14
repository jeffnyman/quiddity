// Ported from Inform 7, if module: Chapter 3/Backdrops.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>backdrops_data</c>.</summary>
public sealed class BackdropsData : Allocated
{
    public InterName? FoundInFnIname;
    public int ManyPlaces;
}

/// <summary>Upstream's <c>found_in_inference_data</c>.</summary>
public sealed class FoundInInferenceData : Allocated
{
    public InferenceSubject? Location;
}

public sealed partial class IFModule
{
    public Kind? KBackdrop; // K_backdrop
    public InferenceFamily? FoundInInf; // found_in_inf
    public InferenceFamily? FoundEverywhereInf; // found_everywhere_inf
    public Property? PScenery; // P_scenery
    public Property? PAbsent; // P_absent
}

public sealed partial class IFNonterminals
{
    private int NotableBackdropsKindsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotableBackdropsPropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotableBackdropsNounPhrasesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class Backdrops
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/Backdrops.w", line);

    /// <summary>Upstream's <c>BACKDROPS_DATA(I)</c>.</summary>
    public static BackdropsData Data(CompilerModule cm, Instance? I) =>
        (BackdropsData)Instances.AsSubject(cm, I)!.AdditionalDataForFeatures[cm.If.BackdropsFeature!.AllocationId]!;

    public static void Start(CompilerModule cm)
    {
        CreateInferenceFamilies(cm);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)NewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.NewSubjectNotifyPlug, (Func<CompilerModule, InferenceSubject?, int>)NewSubjectNotify);
        PluginCalls.Plug(cm, CoreModule.NewPropertyNotifyPlug, (Func<CompilerModule, Property?, int>)NewPropertyNotify);
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug, (Func<CompilerModule, int, int>)CompleteModel);
        PluginCalls.Plug(cm, CoreModule.InterveneInAssertionPlug,
            (Func<CompilerModule, ParseNode?, ParseNode?, int>)InterveneInAssertion);
    }

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj)
    {
        var bd = cm.Foundation.Memory.Create<BackdropsData>();
        bd.FoundInFnIname = null;
        bd.ManyPlaces = 0;
        subj!.AdditionalDataForFeatures[cm.If.BackdropsFeature!.AllocationId] = bd;
        return 0;
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableBackdropsKinds, W) != 0)
        {
            cm.If.KBackdrop = newBase;
            return 1;
        }
        return 0;
    }

    public static int ObjectIsABackdrop(CompilerModule cm, Instance? I)
    {
        if ((cm.If.KBackdrop is not null) && (I is not null) && (Instances.OfKind(cm, I, cm.If.KBackdrop) != 0)) return 1;
        return 0;
    }

    public static int NewPropertyNotify(CompilerModule cm, Property? prn)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableBackdropsProperties, prn!.Name) != 0)
            cm.If.PScenery = prn;
        return 0;
    }

    public static int ObjectIsScenery(CompilerModule cm, Instance? I)
    {
        if (PropertyInferences.EitherOrState(cm, Instances.AsSubject(cm, I), cm.If.PScenery) > 0)
            return 1;
        return 0;
    }

    public static int AssertRelations(CompilerModule cm, BinaryPredicate? relation, Instance? I0, Instance? I1)
    {
        var m = cm.If;
        if ((Instances.OfKind(cm, I1, m.KBackdrop) != 0) &&
            ((relation == m.RIncorporation) ||
                (relation == m.RContainment) ||
                (relation == m.RRegionalContainment)))
        {
            var bd = Instances.AsSubject(cm, I1);
            var loc = Instances.AsSubject(cm, I0);
            SpatialInferences.InferPartOf(cm, bd, Certainty.ImpossibleCe, loc);
            SpatialInferences.InferIsRoom(cm, bd, Certainty.ImpossibleCe);
            var i = NewFoundInInference(cm, loc, Certainty.CertainCe);
            Inferences.JoinInference(cm, i, bd);
            return 1;
        }
        return 0;
    }

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        if ((Node.GetType(py) == (uint)CoreModule.EveryNt) &&
            (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableBackdropsNounPhrases, Node.GetText(py)) != 0))
        {
            var leftSubject = Anaphora.NodeSubject(px);
            if (leftSubject is null)
                UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm), P("PM_ValueEverywhere", 135),
                    "'everywhere' can only be used to place individual backdrops",
                    "so although 'The mist is a backdrop. The mist is everywhere.' " +
                    "would be fine, 'Corruption is everywhere.' would not.");
            else if (KindSubjects.ToKind(cm, leftSubject) is not null)
                CoreStandardProblems.SubjectProblemAtSentence(cm, P("PM_KindOfBackdropEverywhere", 140),
                    leftSubject,
                    "seems to be said to be 'everywhere' in some way",
                    "which doesn't make sense. An individual backdrop can be 'everywhere', " +
                    "but here we're talking about a whole kind, and it's not allowed " +
                    "to talk about general locations of a whole kind of things at once.");
            else Assert.TrueAbout(cm,
                PropositionsAbstract.ToPutEverywhere(cm), leftSubject, cm.Knowledge.PrevailingMood);
            return 1;
        }
        return 0;
    }

    public static int CompleteModel(CompilerModule cm, int stage)
    {
        var m = cm.If;
        if (stage == KnowledgeModule.WorldStageIi)
        {
            m.PAbsent = EitherOrProperties.NewNameless(cm, Str.Literal("absent"));

            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
            {
                ParseNode? valOfFoundIn = null;
                foreach (var _ in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.FoundEverywhereInf))
                {
                    valOfFoundIn = Rvalues.FromIname(cm, Hierarchy.Find(cm, KitHierarchy.FoundEverywhereHl));
                    break;
                }
                int roomCount = 0, regionCount = 0;
                foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.FoundInInf))
                {
                    var loc = GetInferredLocation(cm, inf);
                    if ((m.KRegion is not null) && (Instances.OfKind(cm, loc, m.KRegion) != 0)) regionCount++;
                    else roomCount++;
                }
                if ((valOfFoundIn is null) && (roomCount > 0) &&
                    (roomCount < 16) && (regionCount == 0))
                {
                    var PR = Hierarchy.PackageWithin(cm, RuntimeModule.InlinePropertiesHap, RTInstances.Package(cm, I));
                    var iname = Hierarchy.MakeInameIn(cm, RuntimeModule.InlinePropertyHl, PR);
                    var save = EmitArrays.BeginInline(cm, iname, cm.Kinds.KValue);
                    foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.FoundInInf))
                        EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, GetInferredLocation(cm, inf)));
                    EmitArrays.End(cm, save);
                    valOfFoundIn = Rvalues.FromIname(cm, iname);
                }
                if ((valOfFoundIn is null) && (roomCount + regionCount > 0))
                {
                    valOfFoundIn = Rvalues.FromIname(cm, RTBackdropInstances.FoundInVal(cm, I, 1));
                }
                if ((valOfFoundIn is null) && (Instances.OfKind(cm, I, m.KBackdrop) != 0))
                {
                    valOfFoundIn = Rvalues.FromIname(cm, RTBackdropInstances.FoundInVal(cm, I, 0));
                    EitherOrProperties.Assert(cm,
                        m.PAbsent, Instances.AsSubject(cm, I), 1, Certainty.CertainCe);
                }
                if (valOfFoundIn is not null) Map.SetFoundIn(cm, I, valOfFoundIn);
            }
        }
        return 0;
    }

    public static void CreateInferenceFamilies(CompilerModule cm)
    {
        var f = Inferences.NewFamily(cm, Str.Literal("found_in_inf"))!;
        cm.If.FoundInInf = f;
        f.Methods!.Add(KnowledgeModule.LogDetailsInfMtid, (InfLogDetailsMethod)Log);
        f.Methods.Add(KnowledgeModule.CompareInfMtid, (InfCompareMethod)Cmp);

        cm.If.FoundEverywhereInf = Inferences.NewFamily(cm, Str.Literal("found_everywhere_inf"));
    }

    public static Inference? NewFoundInInference(CompilerModule cm, InferenceSubject? loc, int certitude)
    {
        Inferences.ProtectedModelProcedure(cm);
        var data = cm.Foundation.Memory.Create<FoundInInferenceData>();
        data.Location = InferenceSubjects.Divert(cm, loc);
        return Inferences.CreateInference(cm, cm.If.FoundInInf, data, certitude);
    }

    public static void Log(CompilerModule cm, InferenceFamily? f, Inference? inf)
    {
        var data = (FoundInInferenceData)inf!.Data!;
        if (data.Location is not null) cm.Foundation.Log(" in:$j", data.Location);
    }

    public static int Cmp(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2)
    {
        var data1 = (FoundInInferenceData)i1!.Data!;
        var data2 = (FoundInInferenceData)i2!.Data!;

        var c = Inferences.MeasureInfs(cm, data1.Location) - Inferences.MeasureInfs(cm, data2.Location);
        if (c > 0) return KnowledgeModule.CiDifferInTopic;
        if (c < 0) return -KnowledgeModule.CiDifferInTopic;

        c = Inferences.MeasureInf(cm, i1) - Inferences.MeasureInf(cm, i2);
        if (c > 0) return KnowledgeModule.CiDifferInCopyOnly;
        if (c < 0) return -KnowledgeModule.CiDifferInCopyOnly;
        return KnowledgeModule.CiIdentical;
    }

    public static Instance? GetInferredLocation(CompilerModule cm, Inference? i)
    {
        if ((i is null) || (i.Family != cm.If.FoundInInf))
            InternalErrorException.Raise("not a found_in_inf inf", "inform7/if-module/Chapter 3/Backdrops.w", 272);
        var data = (FoundInInferenceData)i!.Data!;
        return InstanceSubjects.ToInstance(cm, data.Location);
    }

    public static void InferPresenceEverywhere(CompilerModule cm, Instance? I)
    {
        if ((I is null) || (Instances.OfKind(cm, I, cm.If.KBackdrop) == 0))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_EverywhereNonBackdrop", 283),
                "only a backdrop can be everywhere",
                "and no other kind of object will do. For instance, 'The sky is " +
                "a backdrop which is everywhere.' is allowed, but 'The travelator " +
                "is a vehicle which is everywhere.' is not.");
            return;
        }
        Inferences.JoinInference(cm, Inferences.CreateInference(cm, cm.If.FoundEverywhereInf,
            null, cm.Knowledge.PrevailingMood), Instances.AsSubject(cm, I));
    }
}
