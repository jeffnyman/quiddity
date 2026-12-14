// Ported from Inform 7, if module: Chapter 3/The Map.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>direction_inference_data</c>.</summary>
public sealed class DirectionInferenceData : Allocated
{
    public InferenceSubject? To;
    public InferenceSubject? Dir;
}

/// <summary>Upstream's <c>map_data</c>.</summary>
public sealed class MapData : Allocated
{
    public Instance? MapConnectionA;
    public Instance? MapConnectionB;
    public Instance? MapDirectionA;
    public Instance? MapDirectionB;
    public int DirectionIndex;
    public InterName? DirectionIname;
    public BinaryPredicate? DirectionRelation;
    public Instance?[] Exits = new Instance?[100];
    public ParseNode?[] ExitsSetAt = new ParseNode?[100];
}

public sealed partial class IFModule
{
    public const int MaxWordsInDirection = 28; // MAX_WORDS_IN_DIRECTION

    public InferenceFamily? DirectionInf; // direction_inf
    public Kind? KDirection; // K_direction
    public Kind? KDoor; // K_door
    public Instance? IUp; // I_up
    public Instance? IDown; // I_down
    public Property? POtherSide; // P_other_side
    public Property? POpposite; // P_opposite
    public Property? PDoor; // P_door
    public Property? PDoorDir; // P_door_dir
    public Property? PDoorTo; // P_door_to
    public Property? PRoomIndex; // P_room_index
    public Property? PFoundIn; // P_found_in
    public ParseNode?[] DirectionsNoticed = new ParseNode?[100]; // directions_noticed
    public BinaryPredicate?[] DirectionRelationsNoticed = new BinaryPredicate?[100]; // direction_relations_noticed
    public int NoDirectionsNoticed; // no_directions_noticed
    public int RegisteredDirections; // registered_directions
    public int OnewayMapConnectionsOnly; // oneway_map_connections_only
}

public sealed partial class IFNonterminals
{
    private int NotableMapKindsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotableMapDirectionsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotableMapPropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotableMapNounPhrasesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class Map
{
    /// <summary>Upstream's <c>MAX_DIRECTIONS</c>.</summary>
    public const int MaxDirections = 100;

    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/The Map.w", line);

    /// <summary>Upstream's <c>MAP_DATA(I)</c>.</summary>
    public static MapData Data(CompilerModule cm, Instance? I) =>
        (MapData)Instances.AsSubject(cm, I)!.AdditionalDataForFeatures[cm.If.MapFeature!.AllocationId]!;

    public static void Start(CompilerModule cm)
    {
        CreateInference(cm);
        PluginCalls.Plug(cm, CoreModule.MakeSpecialMeaningsPlug, (Func<CompilerModule, int>)MakeSpecialMeanings);
        PluginCalls.Plug(cm, CoreModule.NewAssertionNotifyPlug, (Func<CompilerModule, ParseNode?, int>)LookForDirectionCreation);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)NewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.NewSubjectNotifyPlug, (Func<CompilerModule, InferenceSubject?, int>)NewSubjectNotify);
        PluginCalls.Plug(cm, CoreModule.SetKindNotifyPlug, (Func<CompilerModule, Instance?, Kind?, int>)SetKindNotify);
        PluginCalls.Plug(cm, CoreModule.SetSubkindNotifyPlug, (Func<CompilerModule, Kind?, Kind?, int>)SetSubkindNotify);
        PluginCalls.Plug(cm, CoreModule.ActOnSpecialNpsPlug, (Func<CompilerModule, ParseNode?, int>)ActOnSpecialNPs);
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug, (Func<CompilerModule, int, int>)CompleteModel);
        PluginCalls.Plug(cm, CoreModule.NewPropertyNotifyPlug, (Func<CompilerModule, Property?, int>)NewPropertyNotify);
        PluginCalls.Plug(cm, CoreModule.InferenceDrawnNotifyPlug,
            (Func<CompilerModule, Inference?, InferenceSubject?, int>)InferenceDrawn);
        PluginCalls.Plug(cm, CoreModule.InterveneInAssertionPlug,
            (Func<CompilerModule, ParseNode?, ParseNode?, int>)InterveneInAssertion);
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.Inter1Cseq)
            Sequence.Bench(cm, sequenceTimer, "RTMap__compile_model_tables", c => RTMap.CompileModelTables(c));
        return 0;
    }

    public static int MakeSpecialMeanings(CompilerModule cm)
    {
        BootVerbs.Declare(cm, MappingHints.IndexMapWithSMF, "index-map-with", 4);
        return 0;
    }

    public static int NoDirections(CompilerModule cm) => cm.If.NoDirectionsNoticed;

    public static int LookForDirectionCreation(CompilerModule cm, ParseNode? pn)
    {
        var m = cm.If;
        if (Node.GetType(pn) != NodeType.SentenceNt) return 0;
        if ((pn!.Down is null) || (pn.Down.Next is null) || (pn.Down.Next.Next is null))
            return 0;
        if (Node.GetType(pn.Down) != Diagrams.VerbNt) return 0;
        if (Node.GetType(pn.Down.Next) != Diagrams.UnparsedNounNt) return 0;
        if (Node.GetType(pn.Down.Next.Next) != Diagrams.UnparsedNounNt) return 0;
        cm.Syntax.CurrentSentence = pn;
        pn = pn.Down.Next;
        if (!((cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableMapKinds, Node.GetText(pn.Next)) != 0) &&
            (cm.Words.Nonterminals.MostRecentResult == 0))) return 0;
        if (m.NoDirectionsNoticed >= MaxDirections)
        {
            StandardProblems.LimitProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TooManyDirections", 76),
                "different directions", MaxDirections);
            return 0;
        }
        m.DirectionRelationsNoticed[m.NoDirectionsNoticed] =
            MapRelations.CreateSketchyMappingDirection(cm, Node.GetText(pn));
        m.DirectionsNoticed[m.NoDirectionsNoticed++] = pn;
        return 0;
    }

    public static void CreateInference(CompilerModule cm)
    {
        var f = Inferences.NewFamily(cm, Str.Literal("direction_inf"))!;
        cm.If.DirectionInf = f;
        f.Methods!.Add(KnowledgeModule.LogDetailsInfMtid, (InfLogDetailsMethod)LogDirectionInf);
        f.Methods.Add(KnowledgeModule.CompareInfMtid, (InfCompareMethod)CmpDirectionInf);
    }

    public static Inference? NewDirectionInference(CompilerModule cm, InferenceSubject? infsFrom, InferenceSubject? infsTo, Instance? oDir)
    {
        Inferences.ProtectedModelProcedure(cm);
        var data = cm.Foundation.Memory.Create<DirectionInferenceData>();
        data.To = infsTo;
        data.Dir = (oDir is not null) ? Instances.AsSubject(cm, oDir) : null;
        return Inferences.CreateInference(cm, cm.If.DirectionInf, data, cm.Knowledge.PrevailingMood);
    }

    public static void InferDirection(CompilerModule cm, InferenceSubject? infsFrom, InferenceSubject? infsTo, Instance? oDir)
    {
        var i = NewDirectionInference(cm, infsFrom, infsTo, oDir);
        Inferences.JoinInference(cm, i, infsFrom);
    }

    public static void LogDirectionInf(CompilerModule cm, InferenceFamily? f, Inference? inf)
    {
        var data = (DirectionInferenceData)inf!.Data!;
        cm.Foundation.Log("-to:$j -dir:$j", data.To, data.Dir);
    }

    public static int CmpDirectionInf(CompilerModule cm, InferenceFamily? f, Inference? i1, Inference? i2)
    {
        var data1 = (DirectionInferenceData)i1!.Data!;
        var data2 = (DirectionInferenceData)i2!.Data!;

        var c = Inferences.MeasureInfs(cm, data1.Dir) - Inferences.MeasureInfs(cm, data2.Dir);
        if (c > 0) return KnowledgeModule.CiDifferInTopic;
        if (c < 0) return -KnowledgeModule.CiDifferInTopic;
        c = Inferences.MeasureInfs(cm, data1.To) - Inferences.MeasureInfs(cm, data2.To);
        if (c > 0) return KnowledgeModule.CiDifferInContent;
        if (c < 0) return -KnowledgeModule.CiDifferInContent;

        c = Inferences.MeasureInf(cm, i1) - Inferences.MeasureInf(cm, i2);
        if (c > 0) return KnowledgeModule.CiDifferInCopyOnly;
        if (c < 0) return -KnowledgeModule.CiDifferInCopyOnly;
        return KnowledgeModule.CiIdentical;
    }

    public static void GetMapReferences(CompilerModule cm, Inference? i, ref InferenceSubject? infs1, ref InferenceSubject? infs2)
    {
        if ((i is null) || (i.Family != cm.If.DirectionInf))
            InternalErrorException.Raise("not a direction inf", "inform7/if-module/Chapter 3/The Map.w", 148);
        var data = (DirectionInferenceData)i!.Data!;
        infs1 = data.To;
        infs2 = data.Dir;
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        var m = cm.If;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableMapKinds, W) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: m.KDirection = newBase; return 1;
                case 1: m.KDoor = newBase; return 1;
            }
        }
        return 0;
    }

    public static int ObjectIsADirection(CompilerModule cm, Instance? I)
    {
        if ((cm.If.KDirection is not null) && (I is not null) && (Instances.OfKind(cm, I, cm.If.KDirection) != 0)) return 1;
        return 0;
    }

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super)
    {
        var m = cm.If;
        var pm = cm.Problems;
        if ((sub == m.KDirection) && (super != cm.Kinds.KObject))
        {
            if (cm.Foundation.Errors.ProblemCount == 0)
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                    P("PM_DirectionAdrift", 192),
                    "'direction' is not allowed to be a kind of anything (other than " +
                    "'object')",
                    "because it's too fundamental to the way Inform maps out the " +
                    "geography of the physical world.");
            return 1;
        }
        if (super == m.KDirection)
        {
            if (cm.Foundation.Errors.ProblemCount == 0)
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                    P("PM_DirectionSubkinded", 202),
                    "'direction' is not allowed to have more specific kinds",
                    "because it's too fundamental to the way Inform maps out the " +
                    "geography of the physical world.");
            return 1;
        }
        if ((m.KBackdrop is not null) && (sub == m.KDoor) &&
            KindsBehaviour.IsObjectOfKind(cm.Kinds, super, m.KBackdrop))
        {
            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                P("PM_DoorAdrift", 211),
                "'door' is not allowed to be a kind of 'backdrop'",
                "because it's too fundamental to the way Inform maps out the " +
                "geography of the physical world.");
            return 1;
        }
        if ((m.KBackdrop is not null) && (sub == m.KBackdrop) &&
            KindsBehaviour.IsObjectOfKind(cm.Kinds, super, m.KDoor))
        {
            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm),
                P("PM_BackdropAdrift", 220),
                "'backdrop' is not allowed to be a kind of 'door'",
                "because it's too fundamental to the way Inform maps out the " +
                "geography of the physical world.");
            return 1;
        }
        return 0;
    }

    public static int SubjectIsADirection(CompilerModule cm, InferenceSubject? infs)
    {
        if (cm.If.KDirection is null) return 0;
        return InferenceSubjects.IsWithin(cm, infs, KindSubjects.FromKind(cm, cm.If.KDirection));
    }

    public static int InstanceIsADirection(CompilerModule cm, Instance? I)
    {
        if (Features.IsActive(cm.If.MapFeature!) && (cm.If.KDirection is not null) && (I is not null) &&
            (Instances.OfKind(cm, I, cm.If.KDirection) != 0))
            return 1;
        return 0;
    }

    public static int SubjectIsADoor(CompilerModule cm, InferenceSubject? infs) =>
        InstanceIsADoor(cm, InstanceSubjects.ToObjectInstance(cm, infs));

    public static int InstanceIsADoor(CompilerModule cm, Instance? I)
    {
        if (Features.IsActive(cm.If.MapFeature!) && (cm.If.KDoor is not null) && (I is not null) &&
            (Instances.OfKind(cm, I, cm.If.KDoor) != 0))
            return 1;
        return 0;
    }

    public static int NumberOfDirections(CompilerModule cm) => cm.If.RegisteredDirections;

    public static int SetKindNotify(CompilerModule cm, Instance? I, Kind? k)
    {
        var m = cm.If;
        var kw = Instances.ToKind(cm, I);
        if ((!KindsBehaviour.IsObjectOfKind(cm.Kinds, kw, m.KDirection)) &&
            KindsBehaviour.IsObjectOfKind(cm.Kinds, k, m.KDirection))
        {
            var IW = Instances.GetName(cm, I, 0);
            if (Wordings.Empty(IW))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NamelessDirection", 317),
                    "nameless directions are not allowed",
                    "so writing something like 'There is a direction.' is forbidden.");
                return 1;
            }
            if (Wordings.Length(IW) > IFModule.MaxWordsInDirection)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_DirectionTooLong", 323),
                    "although direction names can be really quite long in today's Inform",
                    "they can't be as long as that.");
                return 1;
            }
            if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableMapDirections, IW) != 0)
            {
                switch (cm.Words.Nonterminals.MostRecentResult)
                {
                    case 0: m.IUp = I; break;
                    case 1: m.IDown = I; break;
                }
            }
            Naming.ObjectTakesDefiniteArticle(cm, Instances.AsSubject(cm, I));
            m.RegisteredDirections++;
            MapRelations.MakeMappedPredicate(cm, I);
        }
        return 0;
    }

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj)
    {
        var md = cm.Foundation.Memory.Create<MapData>();
        md.MapConnectionA = null; md.MapConnectionB = null;
        md.MapDirectionA = null; md.MapDirectionB = null;

        md.DirectionIndex = -1;
        md.DirectionRelation = null;
        md.DirectionIname = null;

        for (var i = 0; i < MaxDirections; i++)
        {
            md.ExitsSetAt[i] = null;
            md.Exits[i] = null;
        }

        subj!.AdditionalDataForFeatures[cm.If.MapFeature!.AllocationId] = md;
        return 0;
    }

    public static int NewPropertyNotify(CompilerModule cm, Property? prn)
    {
        var m = cm.If;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableMapProperties, prn!.Name) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: m.POpposite = prn; break;
                case 1: m.POtherSide = prn; break;
            }
        }
        return 0;
    }

    public static void SetFoundIn(CompilerModule cm, Instance? I, ParseNode? val)
    {
        var m = cm.If;
        if (m.PFoundIn is null)
            m.PFoundIn = ValueProperties.NewNameless(cm, Str.Literal("found_in"), cm.Kinds.KValue);
        if (PropertyInferences.ValueOf(cm, Instances.AsSubject(cm, I), m.PFoundIn) is not null)
            InternalErrorException.Raise("rival found_in interpretations", "inform7/if-module/Chapter 3/The Map.w", 423);
        ValueProperties.Assert(cm, m.PFoundIn, Instances.AsSubject(cm, I), val, Certainty.CertainCe);
    }

    public static Instance? GetValueOfOppositeProperty(CompilerModule cm, Instance? I)
    {
        var val = PropertyInferences.ValueOf(cm, Instances.AsSubject(cm, I), cm.If.POpposite);
        if (val is not null) return Rvalues.ToObjectInstance(cm, val);
        return null;
    }

    public static void BuildExitsArray(CompilerModule cm)
    {
        var d = 0;
        foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
        {
            if (KindsBehaviour.IsObjectOfKind(cm.Kinds, Instances.ToKind(cm, I), cm.If.KDirection))
            {
                Data(cm, I).DirectionIndex = d++;
            }
        }
        foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
        {
            foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), cm.If.DirectionInf))
            {
                InferenceSubject? infs1 = null, infs2 = null;
                GetMapReferences(cm, inf, ref infs1, ref infs2);
                Instance? to = null, dir = null;
                if (infs1 is not null) to = InstanceSubjects.ToObjectInstance(cm, infs1);
                if (infs2 is not null) dir = InstanceSubjects.ToObjectInstance(cm, infs2);
                if ((to is not null) && (dir is not null))
                {
                    var dn = Data(cm, dir).DirectionIndex;
                    if ((dn >= 0) && (dn < MaxDirections))
                    {
                        Data(cm, I).Exits[dn] = to;
                        Data(cm, I).ExitsSetAt[dn] = Inferences.WhereInferred(cm, inf);
                    }
                }
            }
        }
    }

    public static int InferenceDrawn(CompilerModule cm, Inference? I, InferenceSubject? subj)
    {
        var prn = PropertyInferences.GetProperty(cm, I);
        if ((prn is not null) && (prn == cm.If.POtherSide))
        {
            var val = PropertyInferences.GetValue(cm, I);
            var J = Rvalues.ToObjectInstance(cm, val);
            if (J is not null) SpatialInferences.InferIsRoom(cm, Instances.AsSubject(cm, J), Certainty.CertainCe);
        }
        return 0;
    }

    public static int ActOnSpecialNPs(CompilerModule cm, ParseNode? p)
    {
        var m = cm.If;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableMapNounPhrases, Node.GetText(p)) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0:
                    if (m.IDown is not null)
                    {
                        Refiner.GiveSubjectToNoun(cm, p, Instances.AsSubject(cm, m.IDown));
                        return 1;
                    }
                    break;
                case 1:
                    if (m.IUp is not null)
                    {
                        Refiner.GiveSubjectToNoun(cm, p, Instances.AsSubject(cm, m.IUp));
                        return 1;
                    }
                    break;
            }
        }
        return 0;
    }

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        if ((Node.GetType(px) == Diagrams.ProperNounNt) &&
            (Node.GetType(py) == Diagrams.CommonNounNt))
        {
            var leftObject = Anaphora.NodeSubject(px);
            var rightKind = Anaphora.NodeSubject(py);
            if ((SubjectIsADirection(cm, leftObject) != 0) &&
                (SubjectIsADirection(cm, rightKind) == 0))
            {
                AssertionsCreator.ConvertInstanceToNounphrase(cm, py, null);
                return 0;
            }
            if (Annotations.ReadInt(px, CoreModule.NowhereAnnot) != 0)
            {
                UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                    P("PM_NowhereDescribed", 561),
                    "'nowhere' cannot be made specific",
                    "and so cannot have specific properties or be of any given kind.");
                return 1;
            }
        }
        return 0;
    }

    public static void EnterOneWayMode(CompilerModule cm) => cm.If.OnewayMapConnectionsOnly = 1;

    public static void ExitOneWayMode(CompilerModule cm) => cm.If.OnewayMapConnectionsOnly = 0;

    public static void Connect(CompilerModule cm, InferenceSubject? iFrom, InferenceSubject? iTo, InferenceSubject? iDir)
    {
        var m = cm.If;
        var pm = cm.Problems;
        var goFrom = InstanceSubjects.ToObjectInstance(cm, iFrom);
        var goTo = InstanceSubjects.ToObjectInstance(cm, iTo);
        var forwardsDir = InstanceSubjects.ToObjectInstance(cm, iDir);
        if (Instances.OfKind(cm, forwardsDir, m.KDirection) == 0)
            InternalErrorException.Raise("unknown direction", "inform7/if-module/Chapter 3/The Map.w", 597);
        var reverseDir = GetValueOfOppositeProperty(cm, forwardsDir);
        if (goFrom is null)
        {
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            CoreProblems.QuoteObject(cm, 2, forwardsDir);
            CoreProblems.QuoteObject(cm, 3, goTo);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_WayFromUnclear", 603));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "On the basis of %1, I'm trying to make a map connection in the " +
                "%2 direction to %3, but I can't make sense of where it goes from.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return;
        }

        OnewayMapConnection(cm, goFrom, goTo, forwardsDir, Certainty.CertainCe);
        if ((reverseDir is not null) && (goTo is not null) && (m.OnewayMapConnectionsOnly == 0))
        {
            if (Instances.OfKind(cm, reverseDir, m.KDirection) == 0)
            {
                CoreProblems.QuoteObject(cm, 1, forwardsDir);
                CoreProblems.QuoteObject(cm, 2, reverseDir);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    P("PM_OppositeNotDirection", 617));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "I'm trying to make a map connection in the %1 direction, " +
                    "which means there ought to be map connection back in the " +
                    "opposite direction. But the opposite of %1 seems to be %2, " +
                    "which doesn't make sense since %2 isn't a direction. (Maybe " +
                    "you forgot to say that it was?)");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            else OnewayMapConnection(cm, goTo, goFrom, reverseDir, Certainty.LikelyCe);
        }
    }

    public static void OnewayMapConnection(CompilerModule cm, Instance? goFrom, Instance? goTo, Instance? forwardsDir, int certaintyLevel)
    {
        var bp = MapRelations.GetMappingRelation(cm, forwardsDir);
        if (bp is null) InternalErrorException.Raise("map connection in non-direction", "inform7/if-module/Chapter 3/The Map.w", 632);
        var x = cm.Knowledge.PrevailingMood;
        cm.Knowledge.PrevailingMood = certaintyLevel;
        if (goTo is not null)
            Assert.TrueAbout(cm,
                PropositionsAbstract.ToSetSimpleRelation(cm, bp, goFrom),
                Instances.AsSubject(cm, goTo), certaintyLevel);
        else
            Assert.TrueAbout(cm,
                PropositionsAbstract.ToSetSimpleRelationTransposed(cm, bp, null),
                Instances.AsSubject(cm, goFrom), certaintyLevel);
        cm.Knowledge.PrevailingMood = x;
    }

    public static int CompleteModel(CompilerModule cm, int stage)
    {
        switch (stage)
        {
            case 2:
                CompleteStageII(cm);
                break;
            case 4: BuildExitsArray(cm); break;
        }
        return 0;
    }

    private static int ProblemCount(CompilerModule cm) => cm.Foundation.Errors.ProblemCount;

    private static void CompleteStageII(CompilerModule cm)
    {
        var m = cm.If;
        var k = cm.Kinds;
        var pm = cm.Problems;
        {
            m.PRoomIndex = ValueProperties.NewNameless(cm, Str.Literal("room_index"), k.KNumber);
            var minusOne = Rvalues.FromInt(cm, -1, Wordings.EmptyWording);

            foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
                if (Spatial.ObjectIsARoom(cm, I) != 0)
                    ValueProperties.Assert(cm, m.PRoomIndex,
                        Instances.AsSubject(cm, I), minusOne, Certainty.CertainCe);
        }
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
        {
            foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.DirectionInf))
            {
                InferenceSubject? infs1 = null, unused = null;
                GetMapReferences(cm, inf, ref infs1, ref unused);
                var to = InstanceSubjects.ToObjectInstance(cm, infs1);
                if ((Spatial.ObjectIsARoom(cm, I) != 0) && (to is not null) &&
                    (InstanceIsADoor(cm, to) == 0) &&
                    (Spatial.ObjectIsARoom(cm, to) == 0))
                    CoreStandardProblems.ContradictionProblem(cm, P("PM_BadMapCell", 703),
                        Instances.GetCreatingSentence(cm, to),
                        Inferences.WhereInferred(cm, inf), to,
                        "appears to be something which can be reached via a map " +
                        "connection, but it seems to be neither a room nor a door",
                        "and these are the only possibilities allowed by Inform.");
                if ((InstanceIsADoor(cm, I) != 0) &&
                    (Spatial.ObjectIsARoom(cm, to) == 0))
                    CoreStandardProblems.ObjectProblem(cm, P("PM_DoorToNonRoom", 711),
                        I,
                        "seems to be a door opening on something not a room",
                        "but a door must connect one or two rooms (and in particular is " +
                        "not allowed to connect to another door).");
            }
        }
        if (ProblemCount(cm) > 0) return;
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            if (InstanceIsADoor(cm, I) != 0)
            {
                var connectionsIn = 0;
                var where = new ParseNode?[3];
                Inference? frontSideInf = null, backSideInf = null;
                foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.DirectionInf))
                {
                    InferenceSubject? infs1 = null, infs2 = null;
                    GetMapReferences(cm, inf, ref infs1, ref infs2);
                    var to = InstanceSubjects.ToObjectInstance(cm, infs1);
                    var dir = InstanceSubjects.ToObjectInstance(cm, infs2);
                    if (to is not null)
                    {
                        if (connectionsIn == 0)
                        {
                            Data(cm, I).MapConnectionA = to;
                            Data(cm, I).MapDirectionA = dir;
                            where[0] = Inferences.WhereInferred(cm, inf);
                            frontSideInf = inf;
                        }
                        if (connectionsIn == 1)
                        {
                            Data(cm, I).MapConnectionB = to;
                            Data(cm, I).MapDirectionB = dir;
                            where[1] = Inferences.WhereInferred(cm, inf);
                            backSideInf = inf;
                        }
                        if (connectionsIn == 2)
                        {
                            where[2] = Inferences.WhereInferred(cm, inf);
                        }
                        connectionsIn++;
                    }
                }
                if ((frontSideInf is not null) && (backSideInf is not null))
                {
                    if (frontSideInf.AllocationId > backSideInf.AllocationId)
                    {
                        var md = Data(cm, I);
                        (md.MapConnectionA, md.MapConnectionB) = (md.MapConnectionB, md.MapConnectionA);
                        (md.MapDirectionA, md.MapDirectionB) = (md.MapDirectionB, md.MapDirectionA);
                        (where[0], where[1]) = (where[1], where[0]);
                    }
                }
                if (connectionsIn == 0)
                    CoreStandardProblems.ObjectProblem(cm, P("PM_DoorUnconnected", 768),
                        I,
                        "seems to be a door with no way in or out",
                        "so either you didn't mean it to be a door or you haven't specified what's " +
                        "on each side. You could do this by writing something like 'The blue door is " +
                        "east of the Library and west of the Conservatory'.");
                if (connectionsIn > 2)
                {
                    CoreProblems.QuoteObject(cm, 1, I);
                    Quiddity.Problems.Problems.QuoteSource(pm, 2, where[0]);
                    Quiddity.Problems.Problems.QuoteSource(pm, 3, where[1]);
                    Quiddity.Problems.Problems.QuoteSource(pm, 4, where[2]);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_DoorOverconnected", 780));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "%1 seems to be a door with three ways out (specified %2, %3 and %4), but " +
                        "you can only have one or two sides to a door in Inform: a one-sided " +
                        "door means a door which is only touchable and usable from one side, and an " +
                        "example might be a window through which one falls to the ground below. If " +
                        "you really need a three-sided cavity, best to make it a room in its own right.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
            }
        if (ProblemCount(cm) > 0) return;
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            if (Spatial.ObjectIsARoom(cm, I) != 0)
            {
                foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.DirectionInf))
                {
                    InferenceSubject? infs1 = null, unused = null;
                    GetMapReferences(cm, inf, ref infs1, ref unused);
                    var to = InstanceSubjects.ToObjectInstance(cm, infs1);
                    if (InstanceIsADoor(cm, to) != 0)
                    {
                        var exit1 = Data(cm, to).MapConnectionA;
                        var exit2 = Data(cm, to).MapConnectionB;
                        if ((I != exit1) && (exit2 is null))
                        {
                            CoreProblems.QuoteObject(cm, 1, I);
                            CoreProblems.QuoteObject(cm, 2, to);
                            CoreProblems.QuoteObject(cm, 3, exit1);
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                                P("PM_RoomTwistyDoor", 812));
                            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                                "%1, a room, seems to have a map connection which goes " +
                                "through %2, a door: but that doesn't seem physically " +
                                "possible, since %2 seems to connect to %3 in the same " +
                                "direction. Something's twisty here.");
                            Quiddity.Problems.Problems.IssueProblemEnd(pm);
                        }
                        else if ((I != exit1) && (I != exit2))
                        {
                            CoreProblems.QuoteObject(cm, 1, I);
                            CoreProblems.QuoteObject(cm, 2, to);
                            CoreProblems.QuoteObject(cm, 3, exit1);
                            CoreProblems.QuoteObject(cm, 4, exit2);
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                                P("PM_RoomMissingDoor", 825));
                            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                                "%1, a room, seems to have a map connection which goes " +
                                "through %2, a door: but that doesn't seem physically " +
                                "possible, since the rooms on each side of %2 have " +
                                "been established as %3 and %4.");
                            Quiddity.Problems.Problems.IssueProblemEnd(pm);
                        }
                    }
                }
            }
        if (ProblemCount(cm) > 0) return;
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            if ((InstanceIsADoor(cm, I) != 0) &&
                (Data(cm, I).MapConnectionA is not null) &&
                (Data(cm, I).MapConnectionB is not null) &&
                (PropertyInferences.ValueOf(cm, Instances.AsSubject(cm, I), m.POtherSide) is not null))
                CoreStandardProblems.ObjectProblem(cm, P("PM_BothWaysDoor", 845),
                    I, "seems to be a door whose connections have been given in both " +
                    "of the alternative ways at once",
                    "by directly giving its map connections (the normal way to set up " +
                    "a two-sided door) and also by saying what is through it (the normal " +
                    "way to set up a one-sided door). As a door can't be both one- and " +
                    "two-sided at once, I'm going to object to this.");
        if (ProblemCount(cm) > 0) return;
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            if ((InstanceIsADoor(cm, I) != 0) &&
                (Spatial.Progenitor(cm, I) is not null) &&
                (Spatial.Progenitor(cm, I) != Data(cm, I).MapConnectionA) &&
                (Spatial.Progenitor(cm, I) != Data(cm, I).MapConnectionB))
                CoreStandardProblems.ObjectProblem(cm, P("PM_DoorInThirdRoom", 867),
                    I, "seems to be a door which is present in a room to which it is not connected",
                    "but this is not allowed. A door must be in one or both of the rooms it is " +
                    "between, but not in a third place altogether.");
        if (ProblemCount(cm) > 0) return;
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            if ((InstanceIsADoor(cm, I) != 0) &&
                (Data(cm, I).MapConnectionB is null) &&
                (Spatial.Progenitor(cm, I) is null))
                Spatial.SetProgenitor(cm, I, Data(cm, I).MapConnectionA, null);
        {
            m.PDoor = EitherOrProperties.NewNameless(cm, Str.Literal("door"));
            m.PDoorDir = ValueProperties.NewNameless(cm, Str.Literal("door_dir"), k.KValue);
            m.PDoorTo = ValueProperties.NewNameless(cm, Str.Literal("door_to"), k.KValue);

            foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
                if (InstanceIsADoor(cm, I) != 0)
                {
                    EitherOrProperties.Assert(cm,
                        m.PDoor, Instances.AsSubject(cm, I), 1, Certainty.CertainCe);
                    var R1 = Data(cm, I).MapConnectionA;
                    var R2 = Data(cm, I).MapConnectionB;
                    var D1 = Data(cm, I).MapDirectionA;
                    var D2 = Data(cm, I).MapDirectionB;
                    if ((R1 is not null) && (R2 is not null))
                    {
                        {
                            var val = RTDoors.FoundInFor2Sided(cm, I, R1, R2);
                            SetFoundIn(cm, I, val);
                        }
                        {
                            var val = RTDoors.DoorDirFor2Sided(cm, I, R1, D1, D2);
                            ValueProperties.Assert(cm, m.PDoorDir, Instances.AsSubject(cm, I), val, Certainty.CertainCe);
                        }
                        {
                            var val = RTDoors.DoorToFor2Sided(cm, I, R1, R2);
                            ValueProperties.Assert(cm, m.PDoorTo, Instances.AsSubject(cm, I), val, Certainty.CertainCe);
                        }
                    }
                    else if (R1 is not null)
                    {
                        var backwards = GetValueOfOppositeProperty(cm, D1);
                        if (backwards is not null)
                            ValueProperties.Assert(cm, m.PDoorDir, Instances.AsSubject(cm, I),
                                Rvalues.FromIname(cm, RTInstances.ValueIname(cm, backwards)), Certainty.CertainCe);
                    }
                }
        }
    }
}
