// Ported from Inform 7, if module: Chapter 3/Regions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>regions_data</c>.</summary>
public sealed class RegionsData : Allocated
{
    public Instance? InRegion;
    public ParseNode? InRegionSetAt;
    public InterName? InRegionIname;
}

public sealed partial class IFModule
{
    public Kind? KRegion; // K_region
    public InferenceSubject? InfsRegion; // infs_region
    public BinaryPredicate? RRegionalContainment; // R_regional_containment
    public Property? PMapRegion; // P_map_region
}

public sealed partial class IFNonterminals
{
    private int NotableRegionsKindsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotableRegionsPropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class Regions
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/Regions.w", line);

    /// <summary>Upstream's <c>REGIONS_DATA(I)</c>.</summary>
    public static RegionsData Data(CompilerModule cm, Instance? I) =>
        (RegionsData)Instances.AsSubject(cm, I)!.AdditionalDataForFeatures[cm.If.RegionsFeature!.AllocationId]!;

    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.CreateInferenceSubjectsPlug, (Func<CompilerModule, int>)CreateInferenceSubjects);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)NewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.SetSubkindNotifyPlug, (Func<CompilerModule, Kind?, Kind?, int>)SetSubkindNotify);
        PluginCalls.Plug(cm, CoreModule.NewSubjectNotifyPlug, (Func<CompilerModule, InferenceSubject?, int>)NewSubjectNotify);
        PluginCalls.Plug(cm, CoreModule.NewPropertyNotifyPlug, (Func<CompilerModule, Property?, int>)NewPropertyNotify);
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug, (Func<CompilerModule, int, int>)CompleteModel);
        PluginCalls.Plug(cm, CoreModule.MoreSpecificPlug, (Func<CompilerModule, Instance?, Instance?, int>)MoreSpecific);
        PluginCalls.Plug(cm, CoreModule.InterveneInAssertionPlug,
            (Func<CompilerModule, ParseNode?, ParseNode?, int>)InterveneInAssertion);
        PluginCalls.Plug(cm, CoreModule.NameToEarlyInfsPlug, (NameToEarlyInfsFn)NameToEarlyInfs);
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? textStream, Wording W)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableRegionsKinds, W) != 0)
        {
            cm.If.KRegion = newBase;
            return 1;
        }
        return 0;
    }

    public static int CreateInferenceSubjects(CompilerModule cm)
    {
        cm.If.InfsRegion = InferenceSubjects.NewFundamental(cm, cm.Knowledge.GlobalConstants, "region(early)");
        return 0;
    }

    public static int NameToEarlyInfs(CompilerModule cm, Wording W, ref InferenceSubject? infs)
    {
        if ((cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableRegionsKinds, W) != 0) &&
            (cm.If.KRegion is null)) infs = cm.If.InfsRegion;
        return 0;
    }

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super)
    {
        if ((sub == cm.If.KRegion) && (super != cm.Kinds.KObject))
        {
            if (cm.Foundation.Errors.ProblemCount == 0)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_RegionAdrift", 66),
                    "'region' is not allowed to be a kind of anything (other than " +
                    "'object')",
                    "because it's too fundamental to the way Inform maps out the " +
                    "geography of the physical world.");
            return 1;
        }
        return 0;
    }

    public static Instance? Enclosing(CompilerModule cm, Instance? reg)
    {
        Instance? P = null;
        if (Spatial.ObjectIsARoom(cm, reg) != 0) P = Data(cm, reg).InRegion;
        if (ObjectIsARegion(cm, reg) != 0) P = Spatial.Progenitor(cm, reg);
        if (ObjectIsARegion(cm, P) == 0) return null;
        return P;
    }

    public static int MoreSpecific(CompilerModule cm, Instance? I1, Instance? I2)
    {
        var m = cm.If;
        var r1 = Instances.OfKind(cm, I1, m.KRoom);
        var r2 = Instances.OfKind(cm, I2, m.KRoom);
        var reg1 = Instances.OfKind(cm, I1, m.KRegion);
        var reg2 = Instances.OfKind(cm, I2, m.KRegion);
        if ((r1 != 0) && (reg2 != 0)) return 1;
        if ((reg1 != 0) && (r2 != 0)) return -1;
        if ((reg1 != 0) && (reg2 != 0))
        {
            if (Spatial.Encloses(cm, I1, I2) != 0) return 1;
            if (Spatial.Encloses(cm, I2, I1) != 0) return -1;
        }
        return 0;
    }

    public static int ObjectIsARegion(CompilerModule cm, Instance? I)
    {
        if ((cm.If.KRegion is not null) && (I is not null) && (Instances.OfKind(cm, I, cm.If.KRegion) != 0)) return 1;
        return 0;
    }

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj)
    {
        var rd = cm.Foundation.Memory.Create<RegionsData>();
        rd.InRegion = null;
        rd.InRegionSetAt = null;
        rd.InRegionIname = null;
        subj!.AdditionalDataForFeatures[cm.If.RegionsFeature!.AllocationId] = rd;
        return 0;
    }

    public static ParseNode? InRegionSetAt(CompilerModule cm, Instance? I)
    {
        if (I is null) return null;
        if (!Features.IsActive(cm.If.RegionsFeature!)) return null;
        return Data(cm, I).InRegionSetAt;
    }

    public static int NewPropertyNotify(CompilerModule cm, Property? prn)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableRegionsProperties, prn!.Name) != 0)
            cm.If.PMapRegion = prn;
        return 0;
    }

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        var m = cm.If;
        if ((Node.GetType(px) == Diagrams.ProperNounNt) &&
            (Node.GetType(py) == Diagrams.CommonNounNt))
        {
            var leftSubject = Anaphora.NodeSubject(px);
            var rightKind = Anaphora.NodeSubject(py);
            if ((InferenceSubjects.IsAnObject(cm, leftSubject) != 0) &&
                (rightKind == KindSubjects.FromKind(cm, m.KRegion)))
            {
                var leftObject = InstanceSubjects.ToObjectInstance(cm, leftSubject);
                if ((leftObject is not null) &&
                    (cm.Syntax.CurrentSentence != Instances.GetCreatingSentence(cm, leftObject)) &&
                    (Instances.OfKind(cm, leftObject, m.KRegion) == 0))
                {
                    CoreStandardProblems.SubjectProblemAtSentence(cm, P("PM_ExistingRegion", 178),
                        leftSubject,
                        "(which I notice in another sentence) seems now to " +
                        "be declared as a new region",
                        "which is suspect. Perhaps I have misinterpreted what was " +
                        "meant to be a new name for an old one?");
                    return 1;
                }
            }
        }
        if ((Node.GetType(px) == Diagrams.RelationshipNt) &&
            (Anaphora.NodeSubject(py) == KindSubjects.FromKind(cm, m.KRegion)))
        {
            UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm), P("PM_RegionRelated", 190),
                "a region cannot be given a specific location",
                "since it contains what may be many rooms, which may not be " +
                "contiguous and could be scattered about all over. (Sometimes " +
                "this problem arises because an ambiguous sentence like 'East " +
                "of Eden is a region.' has been used: Inform reads that as " +
                "saying that a nameless region lies to the east of the room " +
                "'Eden'. The desired effect can be got using 'called' to stop " +
                "Inform taking 'East of' literally: for instance, 'The Land of " +
                "Nod is in a region called East of Eden.'");
            return 1;
        }
        return 0;
    }

    public static int CompleteModel(CompilerModule cm, int stage)
    {
        var m = cm.If;
        if (stage == KnowledgeModule.WorldStageIi)
        {
            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
                if ((Instances.OfKind(cm, I, m.KRoom) != 0) ||
                    (Instances.OfKind(cm, I, m.KRegion) != 0))
                {
                    ParseNode? where = null;
                    var val = PropertyInferences.ValueAndWhere(cm,
                        Instances.AsSubject(cm, I), m.PMapRegion, ref where);
                    if (val is not null)
                    {
                        var reg = Rvalues.ToObjectInstance(cm, val);
                        Data(cm, I).InRegion = reg;
                        Data(cm, I).InRegionSetAt = where;
                    }
                }
        }
        if (stage == KnowledgeModule.WorldStageIii)
        {
            var pRegionalFoundIn = ValueProperties.NewNameless(cm,
                Str.Literal("regional_found_in"), cm.Kinds.KText);
            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
                if (Instances.OfKind(cm, I, m.KRegion) != 0)
                {
                    var iname = RTRegionInstances.FoundInIname(cm, I);
                    ValueProperties.Assert(cm, pRegionalFoundIn, Instances.AsSubject(cm, I),
                        Rvalues.FromIname(cm, iname), Certainty.CertainCe);
                }
        }
        return 0;
    }

    public static void CreateRelations(CompilerModule cm)
    {
        var bp = BinaryPredicates.MakePair(cm.Calculus, cm.Calculus.SpatialBpFamily,
            BPTerms.New(cm.If.InfsRegion),
            BPTerms.New(KindSubjects.FromKind(cm, cm.Kinds.KObject)),
            Str.Literal("region-contains"), Str.Literal("in-region"),
            Quiddity.Calculus.Schemas.New(cm.Calculus, "SetRegionalContainment(*2,*1)"),
            Quiddity.Calculus.Schemas.New(cm.Calculus, "TestRegionalContainment(*2,*1)"),
            PreformUtilities.WordingOf(cm.Assertions.Nonterminals.RelationNames,
                AssertionsModule.RegionalContainmentRelationName));
        cm.If.RRegionalContainment = bp;
        BinaryPredicates.SetIndexDetails(bp, null, "room/region");
    }

    public static int AssertRelations(CompilerModule cm, BinaryPredicate? relation, Instance? I0, Instance? I1)
    {
        var m = cm.If;
        var I0IsRegion = Instances.OfKind(cm, I0, m.KRegion) != 0;
        var I1IsRegion = Instances.OfKind(cm, I1, m.KRegion) != 0;

        if (I0IsRegion)
        {
            if ((relation == m.RIncorporation) ||
                (relation == m.RContainment) ||
                (relation == m.RRegionalContainment))
            {
                if ((Data(cm, I1).InRegion is not null) &&
                    (Data(cm, I1).InRegion != I0))
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_RegionInTwoRegions", 310),
                        "each region can only be declared to be inside a single " +
                        "other region",
                        "since although regions can be placed inside each other, " +
                        "they are not permitted to overlap.");
                    return 1;
                }
                Data(cm, I1).InRegion = I0;
                Data(cm, I1).InRegionSetAt = cm.Syntax.CurrentSentence;
                if (I1IsRegion)
                {
                    var inner = Instances.AsSubject(cm, I1);
                    var outer = Instances.AsSubject(cm, I0);
                    SpatialInferences.InferParentage(cm, inner, Certainty.CertainCe, outer);
                }
                else
                {
                    var rm = Instances.AsSubject(cm, I1);
                    var spec = Rvalues.FromInstance(cm, I0);
                    PropositionsAbstract.AssertKindOfInstance(cm, I1, m.KRoom);
                    PropertyInferences.Draw(cm, rm, m.PMapRegion, spec);
                }
            }
            else
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_RegionRelation", 287),
                    "regions can only contain rooms",
                    "and have no other relationships.");
            }
            return 1;
        }
        else if (I1IsRegion)
        {
            if ((relation == m.RIncorporation) ||
                (relation == m.RContainment) ||
                (relation == m.RRegionalContainment))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_RegionRelation2", 297),
                    "regions can only be contained in other regions",
                    "and not for example in rooms.");
            }
        }

        return 0;
    }
}
