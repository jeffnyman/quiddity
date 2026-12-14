// Ported from Inform 7, if module: Chapter 3/Spatial Model.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>spatial_data</c>.</summary>
public sealed class SpatialData : Allocated
{
    public Instance? Progenitor;
    public ParseNode? ProgenitorSetAt;
    public int PartFlag;
    public int HereFlag;
    public Instance? ObjectTreeParent;
    public Instance? ObjectTreeChild;
    public Instance? ObjectTreeSibling;
    public Instance? IncorpTreeParent;
    public Instance? IncorpTreeChild;
    public Instance? IncorpTreeSibling;
    public int DefinitionDepth;
}

public sealed partial class IFModule
{
    public Kind? KRoom; // K_room
    public Kind? KThing; // K_thing
    public Kind? KContainer; // K_container
    public Kind? KSupporter; // K_supporter
    public Kind? KPerson; // K_person
    public Kind? KPlayersHoldall; // K_players_holdall
    public InferenceSubject? InfsRoom; // infs_room
    public InferenceSubject? InfsThing; // infs_thing
    public InferenceSubject? InfsSupporter; // infs_supporter
    public InferenceSubject? InfsPerson; // infs_person
    public Property? PInitialAppearance; // P_initial_appearance
    public Property? PWearable; // P_wearable
    public Property? PFixedInPlace; // P_fixed_in_place
    public Property? PComponentParent; // P_component_parent
    public Property? PComponentChild; // P_component_child
    public Property? PComponentSibling; // P_component_sibling
    public Property? PWorn; // P_worn
    public Property? PMarkAsRoom; // P_mark_as_room
    public Property? PMarkAsThing; // P_mark_as_thing
    public Property? PContainer; // P_container
    public Property? PSupporter; // P_supporter
    public Property? PMatchingKey; // P_matching_key
    public Instance? ImpliedStageRoom; // implied_Stage_room
    public Instance? BenchmarkRoom; // benchmark_room
}

public sealed partial class IFNonterminals
{
    /// <summary>Upstream's Preform variable <c>quantifier_q</c>.</summary>
    public Quantifier? QuantifierQ;

    private int NotableSpatialKindsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotableSpatialPropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int SpatialSpecifyingNounsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var m = Module!.If;
        var ling = Module.Linguistics;
        switch (r[0])
        {
            case 0: xp = m.KThing; break;
            case 1: xp = m.KRoom; break;
            case 2: xp = m.KPerson; break;
            case 3: xp = m.KThing; QuantifierQ = ling.ForAllQuantifier; break;
            case 4: xp = m.KRoom; QuantifierQ = ling.ForAllQuantifier; break;
            case 5: xp = m.KPerson; QuantifierQ = ling.ForAllQuantifier; break;
            case 6: xp = m.KRoom; QuantifierQ = ling.NotExistsQuantifier; break;
            case 7: xp = m.KPerson; QuantifierQ = ling.NotExistsQuantifier; break;
            case 8: xp = m.KPerson; QuantifierQ = ling.NotExistsQuantifier; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NotableSpatialNounPhrasesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ImpliedRoomNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

/// <summary>The shape of <c>Spatial::name_to_early_infs</c>, whose second argument is written back.</summary>
public delegate int NameToEarlyInfsFn(CompilerModule cm, Wording W, ref InferenceSubject? infs);

/// <summary>The shape of <c>Spatial::parse_composite_NQs</c>, whose arguments are written back.</summary>
public delegate int ParseCompositeNQsFn(CompilerModule cm, ref Wording W, ref Wording DW, ref Quantifier? quant, ref Kind? someKind);

public static partial class Spatial
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/Spatial Model.w", line);

    /// <summary>Upstream's <c>SPATIAL_DATA(I)</c>.</summary>
    public static SpatialData Data(CompilerModule cm, Instance? I) =>
        (SpatialData)Instances.AsSubject(cm, I)!.AdditionalDataForFeatures[cm.If.SpatialFeature!.AllocationId]!;

    public static void Start(CompilerModule cm)
    {
        SpatialInferences.Create(cm);
        PluginCalls.Plug(cm, CoreModule.CreateInferenceSubjectsPlug, (Func<CompilerModule, int>)CreateInferenceSubjects);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)NewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.ActOnSpecialNpsPlug, (Func<CompilerModule, ParseNode?, int>)ActOnSpecialNPs);
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug, (Func<CompilerModule, int, int>)IFCompleteModel);
        PluginCalls.Plug(cm, CoreModule.DefaultAppearancePlug,
            (Func<CompilerModule, InferenceSubject?, ParseNode?, int>)DefaultAppearance);
        PluginCalls.Plug(cm, CoreModule.NameToEarlyInfsPlug, (NameToEarlyInfsFn)NameToEarlyInfs);
        PluginCalls.Plug(cm, CoreModule.NewSubjectNotifyPlug, (Func<CompilerModule, InferenceSubject?, int>)NewSubjectNotify);
        PluginCalls.Plug(cm, CoreModule.NewPropertyNotifyPlug, (Func<CompilerModule, Property?, int>)NewPropertyNotify);
        PluginCalls.Plug(cm, CoreModule.ParseCompositeNqsPlug, (ParseCompositeNQsFn)ParseCompositeNQs);
        PluginCalls.Plug(cm, CoreModule.SetKindNotifyPlug, (Func<CompilerModule, Instance?, Kind?, int>)SetKindNotify);
        PluginCalls.Plug(cm, CoreModule.SetSubkindNotifyPlug, (Func<CompilerModule, Kind?, Kind?, int>)SetSubkindNotify);
        PluginCalls.Plug(cm, CoreModule.InterveneInAssertionPlug,
            (Func<CompilerModule, ParseNode?, ParseNode?, int>)InterveneInAssertion);
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        var m = cm.If;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableSpatialKinds, W) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: m.KRoom = newBase; return 1;
                case 1: m.KThing = newBase; return 1;
                case 2: m.KContainer = newBase; return 1;
                case 3: m.KSupporter = newBase; return 1;
                case 4: m.KPerson = newBase; return 1;
                case 5: m.KPlayersHoldall = newBase; return 1;
            }
        }
        return 0;
    }

    public static int SetKindNotify(CompilerModule cm, Instance? I, Kind? k)
    {
        var kw = Instances.ToKind(cm, I);
        if ((!KindsBehaviour.IsObjectOfKind(cm.Kinds, kw, cm.If.KRoom)) &&
            KindsBehaviour.IsObjectOfKind(cm.Kinds, k, cm.If.KRoom))
            SpatialInferences.InferIsRoom(cm, Instances.AsSubject(cm, I), Certainty.CertainCe);
        return 0;
    }

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super)
    {
        var m = cm.If;
        var pm = cm.Problems;
        if ((sub == m.KThing) && (super != cm.Kinds.KObject))
        {
            if (cm.Foundation.Errors.ProblemCount == 0)
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_ThingAdrift", 93),
                    "'thing' is not allowed to be a kind of anything (other than " +
                    "'object')",
                    "because it's too fundamental to the way Inform uses rooms " +
                    "and things to model the physical world.");
            return 1;
        }
        if ((sub == m.KRoom) && (super != cm.Kinds.KObject))
        {
            if (cm.Foundation.Errors.ProblemCount == 0)
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_RoomAdrift", 102),
                    "'room' is not allowed to be a kind of anything (other than " +
                    "'object')",
                    "because it's too fundamental to the way Inform uses rooms " +
                    "and things to model the physical world.");
            return 1;
        }
        if (((sub == m.KContainer) && (super == m.KSupporter)) ||
            ((sub == m.KSupporter) && (super == m.KContainer)))
        {
            if (cm.Foundation.Errors.ProblemCount == 0)
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_ContainerAdrift", 112),
                    "'container' and 'supporter' are not allowed to be kinds " +
                    "of each other",
                    "because they're too fundamental to the way Inform models the " +
                    "physical world. Both are kinds of 'thing', but they are " +
                    "different, and no object is allowed to belong to both at once.");
            return 1;
        }
        return 0;
    }

    public static int ObjectIsARoom(CompilerModule cm, Instance? I)
    {
        if ((cm.If.KRoom is not null) && (I is not null) && (Instances.OfKind(cm, I, cm.If.KRoom) != 0)) return 1;
        return 0;
    }

    public static void GetWorldSize(CompilerModule cm, ref int rooms, ref int things)
    {
        rooms = 0; things = 0;
        foreach (var _ in Instances.LoopOverInstances(cm, cm.If.KRoom)) rooms++;
        foreach (var _ in Instances.LoopOverInstances(cm, cm.If.KThing)) things++;
    }

    public static int CreateInferenceSubjects(CompilerModule cm)
    {
        var m = cm.If;
        var gc = cm.Knowledge.GlobalConstants;
        m.InfsRoom = InferenceSubjects.NewFundamental(cm, gc, "room(early)");
        m.InfsThing = InferenceSubjects.NewFundamental(cm, gc, "thing(early)");
        m.InfsSupporter = InferenceSubjects.NewFundamental(cm, gc, "supporter(early)");
        m.InfsPerson = InferenceSubjects.NewFundamental(cm, gc, "person(early)");
        return 0;
    }

    public static int NameToEarlyInfs(CompilerModule cm, Wording W, ref InferenceSubject? infs)
    {
        var m = cm.If;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableSpatialKinds, W) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: if (m.KRoom is null) infs = m.InfsRoom; break;
                case 1: if (m.KThing is null) infs = m.InfsThing; break;
                case 3: if (m.KSupporter is null) infs = m.InfsSupporter; break;
                case 4: if (m.KPerson is null) infs = m.InfsPerson; break;
            }
        }
        return 0;
    }

    public static int NewPropertyNotify(CompilerModule cm, Property? prn)
    {
        var m = cm.If;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableSpatialProperties, prn!.Name) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: m.PInitialAppearance = prn; break;
                case 1: m.PWearable = prn; break;
                case 2: m.PFixedInPlace = prn; break;
                case 3:
                    m.PMatchingKey = prn;
                    Properties.SetTranslation(cm, m.PMatchingKey, WideText.FromString("with_key"));
                    break;
            }
        }
        return 0;
    }

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj)
    {
        var sd = cm.Foundation.Memory.Create<SpatialData>();
        sd.Progenitor = null; sd.ProgenitorSetAt = null;
        sd.PartFlag = 0; sd.HereFlag = 0;
        sd.ObjectTreeParent = null; sd.ObjectTreeChild = null; sd.ObjectTreeSibling = null;
        sd.IncorpTreeChild = null; sd.IncorpTreeSibling = null; sd.IncorpTreeParent = null;
        sd.DefinitionDepth = 0;
        subj!.AdditionalDataForFeatures[cm.If.SpatialFeature!.AllocationId] = sd;
        return 0;
    }

    public static int DefaultAppearance(CompilerModule cm, InferenceSubject? infs, ParseNode? txt)
    {
        if (InferenceSubjects.IsWithin(cm, infs, KindSubjects.FromKind(cm, cm.Kinds.KObject)) != 0)
        {
            var setPrn = cm.Knowledge.PDescription;
            if (InferenceSubjects.IsWithin(cm, infs, KindSubjects.FromKind(cm, cm.If.KThing)) != 0)
            {
                var I = InstanceSubjects.ToObjectInstance(cm, infs);
                if ((I is not null) && (Backdrops.ObjectIsScenery(cm, I) != 0))
                {
                    foreach (var inf in Inferences.KnowledgeLoop(cm, infs, cm.Knowledge.PropertyInf))
                    {
                        var prn = PropertyInferences.GetProperty(cm, inf);
                        if (((prn is not null) && (Inferences.GetCertainty(cm, inf) > 0)) &&
                            (prn == cm.Knowledge.PDescription))
                        {
                            CoreStandardProblems.ObjectProblem(cm, P("PM_SceneryDoublyDescribed", 308),
                                I,
                                "is scenery, which means that it cannot sensibly have any 'initial " +
                                "appearance' property - being scenery, it isn't announced when the " +
                                "player first sees it. That means the quoted text about it has to " +
                                "be read as its 'description' instead, seen when the player examines " +
                                "it. But the source text writes out its description, too",
                                "which means we have a subtle little contradiction here.");
                            return 1;
                        }
                    }
                }
                else setPrn = cm.If.PInitialAppearance;
            }
            ValueProperties.Assert(cm, setPrn, infs, txt, Certainty.CertainCe);
            return 1;
        }
        return 0;
    }

    public static int ParseCompositeNQs(CompilerModule cm, ref Wording W, ref Wording DW, ref Quantifier? quant, ref Kind? someKind)
    {
        var m = cm.If;
        if (m.KThing is not null)
        {
            m.Nonterminals.QuantifierQ = null;
            if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.SpatialSpecifyingNouns, W) != 0)
            {
                W = Wordings.From(W, Wordings.FirstWn(m.Nonterminals.SpatialSpecifyingNouns.GetRW(1)));
                quant = m.Nonterminals.QuantifierQ;
                someKind = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
                return 1;
            }
        }
        return 0;
    }

    public static int ActOnSpecialNPs(CompilerModule cm, ParseNode? p)
    {
        if ((cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableSpatialNounPhrases, Node.GetText(p)) != 0) &&
            (!cm.Words.Word.UnexpectedlyUpperCase(Wordings.FirstWn(Node.GetText(p)))) &&
            (cm.If.KRoom is not null))
        {
            Refiner.GiveSpecToNoun(cm, p, Rvalues.NewNothingObjectConstant(cm));
            Annotations.WriteInt(p, CoreModule.NowhereAnnot, 1);
            return 1;
        }
        return 0;
    }

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        if (Annotations.ReadInt(py, CoreModule.NowhereAnnot) != 0)
        {
            var leftSubject = Anaphora.NodeSubject(px);
            if (leftSubject is not null)
            {
                if (KindSubjects.ToKind(cm, leftSubject) is not null)
                    CoreStandardProblems.SubjectProblemAtSentence(cm, P("PM_KindNowhere", 391),
                        leftSubject,
                        "seems to be said to be 'nowhere' in some way",
                        "which doesn't make sense. An individual thing can be 'nowhere', " +
                        "but here we're talking about a whole kind, and it's not allowed " +
                        "to talk about general locations of a whole kind of things at once.");
                else Assert.TrueAbout(cm,
                    PropositionsAbstract.ToPutNowhere(cm), leftSubject, cm.Knowledge.PrevailingMood);
                return 1;
            }
        }
        return 0;
    }

    public static void InferPresenceHere(CompilerModule cm, Instance? I)
    {
        var infs = Instances.AsSubject(cm, I);
        foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, infs, cm.If.ParentageHereInf))
        {
            CoreStandardProblems.ContradictionProblem(cm, P("PM_DuplicateHere", 425),
                Inferences.WhereInferred(cm, inf),
                cm.Syntax.CurrentSentence,
                I,
                "can only be said to be 'here' once",
                "in a single assertion sentence. This avoids potential confusion, " +
                "since 'here' can mean different things in different sentences.");
        }
        SpatialInferences.InferParentageHere(cm, infs, Certainty.CertainCe,
            Anaphora.GetCurrentSubject(cm));
        SpatialInferences.InferIsRoom(cm, infs, Certainty.ImpossibleCe);
    }

    public static void InferPresenceNowhere(CompilerModule cm, Instance? I)
    {
        SpatialInferences.InferIsNowhere(cm, Instances.AsSubject(cm, I), Certainty.CertainCe);
        SpatialInferences.InferIsRoom(cm, Instances.AsSubject(cm, I), Certainty.ImpossibleCe);
    }

    public static int IFCompleteModel(CompilerModule cm, int stage)
    {
        switch (stage)
        {
            case 1: SpatialStageI(cm); break;
            case 2: SpatialStageII(cm); break;
            case 3: SpatialStageIII(cm); break;
            case 4: SpatialStageIV(cm); break;
            case 5: SpatialStageV(cm); break;
        }
        return 0;
    }

    public static int SpatialStageI(CompilerModule cm)
    {
        var m = cm.If;
        var k = cm.Kinds;
        Instance? potentialStageRoom = null;
        var potentialStageRoomKind = m.KThing;
        ParseNode? potentialStageRoomKindAt = null;
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
        {
            cm.Syntax.CurrentSentence = Instances.GetCreatingSentence(cm, I);

            Kind? designersChoice = null;
            {
                Kind? f = null;
                for (var infs = KindSubjects.FromKind(cm, Instances.ToKind(cm, I));
                    infs is not null; infs = InferenceSubjects.NarrowestBroaderSubject(cm, infs))
                {
                    var K = KindSubjects.ToKind(cm, infs);
                    if (KindsBehaviour.IsSubkindOfObject(k, K))
                    {
                        f = K;
                        if (KindsK.Eq(f, m.KContainer) ||
                            KindsK.Eq(f, m.KSupporter) ||
                            KindsK.Eq(f, m.KDoor) ||
                            KindsK.Eq(f, m.KPerson))
                            designersChoice = f;
                    }
                }
                if (designersChoice is null) designersChoice = f;
            }
            if ((cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.ImpliedRoomName, Instances.GetName(cm, I, 0)) != 0) &&
                (potentialStageRoom is null))
            {
                potentialStageRoom = I;
                if (designersChoice is not null)
                {
                    potentialStageRoomKind = designersChoice;
                    potentialStageRoomKindAt = Instances.GetKindSetSentence(cm, potentialStageRoom);
                }
            }

            Kind? geographyChoice = null;
            Inference? geographyInference = null;
            var geographyCertainty = Certainty.UnknownCe;
            foreach (var inf in Inferences.KnowledgeLoop(cm, Instances.AsSubject(cm, I), m.ContainsThingsInf))
                if (Inferences.GetCertainty(cm, inf) > geographyCertainty)
                {
                    geographyChoice = m.KContainer;
                    geographyCertainty = Inferences.GetCertainty(cm, inf);
                    geographyInference = inf;
                }
            foreach (var inf in Inferences.KnowledgeLoop(cm, Instances.AsSubject(cm, I), m.IsRoomInf))
                if ((Inferences.GetCertainty(cm, inf) > Certainty.UnknownCe) ||
                    (Inferences.GetCertainty(cm, inf) > geographyCertainty))
                {
                    geographyChoice = m.KRoom;
                    geographyCertainty = Inferences.GetCertainty(cm, inf);
                    geographyInference = inf;
                }

            if ((geographyChoice is not null) &&
                (!KindsK.Eq(geographyChoice, designersChoice)))
            {
                var sentenceSettingKind = Instances.GetKindSetSentence(cm, I);
                if ((designersChoice is null) ||
                    ((geographyCertainty == Certainty.CertainCe) &&
                        KindsBehaviour.IsObjectOfKind(k, geographyChoice, designersChoice)))
                {
                    if (I == potentialStageRoom)
                    {
                        cm.Foundation.LogIf(k.KindChangesDA, "Noting potential geography choice of kind of $O as %u\n",
                            I, geographyChoice);
                        potentialStageRoomKind = geographyChoice;
                        potentialStageRoomKindAt = Inferences.WhereInferred(cm, geographyInference);
                    }
                    else
                    {
                        cm.Foundation.LogIf(k.KindChangesDA, "Accepting geography choice of kind of $O as %u\n",
                            I, geographyChoice);
                        PropositionsAbstract.AssertKindOfInstance(cm, I, geographyChoice);
                    }
                }
                else if ((geographyCertainty == Certainty.CertainCe) &&
                        (!(KindsK.Eq(designersChoice, m.KDoor) &&
                            KindsK.Eq(geographyChoice, m.KRoom))))
                {
                    cm.Foundation.Log("Choices: designer %u, geography %u.\n", designersChoice, geographyChoice);
                    var decider = Instances.GetCreatingSentence(cm, I);
                    if (sentenceSettingKind is not null) decider = sentenceSettingKind;
                    if (KindsK.Eq(designersChoice, m.KPerson))
                        CoreStandardProblems.ContradictionProblem(cm, P("PM_PersonContaining", 659),
                            sentenceSettingKind,
                            Inferences.WhereInferred(cm, geographyInference), I,
                            "cannot contain or support things like something inanimate",
                            "which is what you are implying. Instead, people must carry or wear them: " +
                            "so 'The briefcase is in Daphne.' is disallowed, but 'The briefcase is " +
                            "carried by Daphne.' is fine, or indeed 'Daphne carries the briefcase.'");
                    else if (KindsK.Eq(designersChoice, m.KSupporter) &&
                                KindsK.Eq(geographyChoice, m.KContainer))
                        CoreStandardProblems.ContradictionProblem(cm, P("PM_CantContainAndSupport", 671),
                            decider, Inferences.WhereInferred(cm, geographyInference), I,
                            "cannot both contain things and support things",
                            "which is what you're implying here. If you need both, the easiest way is " +
                            "to make it either a supporter with a container attached or vice versa. " +
                            "For instance: 'A desk is here. On the desk is a newspaper. An openable " +
                            "container called the drawer is part of the desk. In the drawer is a " +
                            "stapler.'");
                    else
                        CoreStandardProblems.ContradictionProblem(cm, P("PM_BothRoomAndSupporter", 681),
                            decider,
                            Inferences.WhereInferred(cm, geographyInference), I,
                            "would need to have two different and incompatible kinds to make both " +
                            "sentences true",
                            "and this is a contradiction.");
                }
            }

            if ((I != potentialStageRoom) &&
                KindsK.Eq(Instances.ToKind(cm, I), k.KObject))
                PropositionsAbstract.AssertKindOfInstance(cm, I, m.KThing);
        }
        var count = 0;
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            if (ObjectIsARoom(cm, I) != 0)
                count++;
        if (count == 0)
        {
            if (potentialStageRoom is not null)
            {
                if ((potentialStageRoomKind != m.KContainer) &&
                    (potentialStageRoomKind != m.KRoom))
                {
                    cm.Syntax.CurrentSentence = potentialStageRoomKindAt;
                    CoreStandardProblems.ObjectProblemAtSentence(cm, P("PM_StageNotRoomable", 503),
                        potentialStageRoom,
                        "is called 'Stage' and is in a story with no declared rooms, " +
                        "so I think it ought to be the room in which everything happens. " +
                        "However, that seems to be contradicted by this sentence",
                        "which implies that 'Stage' definitely isn't a room.");
                }
                else
                {
                    potentialStageRoomKind = m.KRoom;
                    m.ImpliedStageRoom = potentialStageRoom;
                }
            }
            else
            {
                var W = cm.Words.Feeds.FeedText(Str.Literal("Stage"));
                var prop = PropositionsAbstract.ToCreateSomething(cm, m.KRoom, W);
                Assert.True(cm, prop, Certainty.CertainCe);
                m.ImpliedStageRoom = Instances.Latest(cm);
            }
            var puos = UseOptions.ForceSetting(cm, CoreModule.NamelessRoomDescriptionsUo);
            if (puos is not null) NewUseOptions.Set(cm, puos);
        }
        if (potentialStageRoom is not null)
        {
            cm.Foundation.LogIf(k.KindChangesDA, "Setting kind of potential implied room $O as %u\n",
                potentialStageRoom, potentialStageRoomKind);
            PropositionsAbstract.AssertKindOfInstance(cm, potentialStageRoom, potentialStageRoomKind);
        }
        return 0;
    }

    public static Instance? Progenitor(CompilerModule cm, Instance? I)
    {
        if (I is null) return null;
        if (!Features.IsActive(cm.If.SpatialFeature!)) return null;
        return Data(cm, I).Progenitor;
    }

    public static ParseNode? ProgenitorSetAt(CompilerModule cm, Instance? I)
    {
        if (I is null) return null;
        if (!Features.IsActive(cm.If.SpatialFeature!)) return null;
        return Data(cm, I).ProgenitorSetAt;
    }

    public static void SetProgenitor(CompilerModule cm, Instance? of, Instance? to, Inference? reason)
    {
        if (!Features.IsActive(cm.If.SpatialFeature!))
            InternalErrorException.Raise("spatial feature inactive", "inform7/if-module/Chapter 3/Spatial Model.w", 713);
        if (to is null) InternalErrorException.Raise("set progenitor of nothing", "inform7/if-module/Chapter 3/Spatial Model.w", 714);
        Data(cm, of).Progenitor = to;
        Data(cm, of).ProgenitorSetAt =
            (reason is not null) ? Inferences.WhereInferred(cm, reason) : null;
    }

    public static void VoidProgenitor(CompilerModule cm, Instance? of)
    {
        if (!Features.IsActive(cm.If.SpatialFeature!))
            InternalErrorException.Raise("spatial feature inactive", "inform7/if-module/Chapter 3/Spatial Model.w", 725);
        Data(cm, of).Progenitor = null;
        Data(cm, of).ProgenitorSetAt = null;
    }

    public static int SpatialStageII(CompilerModule cm)
    {
        var m = cm.If;
        var k = cm.Kinds;
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
        {
            Data(cm, I).HereFlag = 0;
            foreach (var _ in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.ParentageHereInf))
                Data(cm, I).HereFlag = 1;
        }
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            if (Data(cm, I).HereFlag == 0)
                PositionObject(cm, I);
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            if (Data(cm, I).HereFlag != 0)
                PositionObject(cm, I);
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
        {
            if ((Progenitor(cm, I) is not null) &&
                (Instances.OfKind(cm, I, m.KThing) == 0) &&
                (Instances.OfKind(cm, I, m.KRoom) == 0) &&
                (Regions.ObjectIsARegion(cm, I) == 0))
            {
                var pm = cm.Problems;
                PM.QuoteSource(pm, 1, Instances.GetCreatingSentence(cm, I));
                CoreProblems.QuoteObject(cm, 2, I);
                CoreProblems.QuoteObject(cm, 3, Progenitor(cm, I));
                CoreProblems.QuoteKind(cm, 4, Instances.ToKind(cm, I));
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_NonThingInModel", 769));
                PM.IssueProblemSegment(pm,
                    "In the sentence %1, you create an object '%2' which you then seem " +
                    "to place in or on or as part of '%3', but the kind of '%2' is %4. " +
                    "Since %4 is not a kind of thing, it follows that %2 is not a thing, " +
                    "so it doesn't represent something physical and can't be put in spatial " +
                    "relationships like this. (For the same reason that you can't put " +
                    "'southeast', the direction, inside a kitchen cupboard.)");
                PM.IssueProblemEnd(pm);
            }
        }
        return 0;
    }

    /// <summary>Upstream's paragraph "Position this object spatially".</summary>
    private static void PositionObject(CompilerModule cm, Instance I)
    {
        var m = cm.If;
        Inference? parentSettingInference = null;
        void Check(Inference inf)
        {
            if (parentSettingInference is not null)
            {
                CoreStandardProblems.ContradictionProblem(cm, P("PM_DuplicateParentage", 809),
                    Inferences.WhereInferred(cm, parentSettingInference),
                    Inferences.WhereInferred(cm, inf),
                    I,
                    "can only be given its position once",
                    "in a single assertion sentence.");
            }
            parentSettingInference = inf;
        }
        foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.ParentageNowhereInf))
            Check(inf);
        foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.ParentageHereInf))
            Check(inf);
        foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.ParentageInf))
            Check(inf);
        if (parentSettingInference is not null)
        {
            var whereabouts = SpatialInferences.GetInferredProgenitor(cm, parentSettingInference);
            if (Data(cm, I).HereFlag != 0)
            {
                if (ObjectIsARoom(cm, whereabouts) == 0) whereabouts = null;
                if (whereabouts is null) whereabouts = m.ImpliedStageRoom;
                if (whereabouts is null)
                {
                    var hereSentence = Inferences.WhereInferred(cm, parentSettingInference);
                    object? found = whereabouts;
                    SyntaxTree.TraverseUpToIp(Task.SyntaxTree(cm)!, hereSentence,
                        (ParseNode sent, ref object? vI) => SeekRoom(cm, sent, ref vI), ref found);
                    whereabouts = (Instance?)found;
                    if (whereabouts is null)
                    {
                        cm.Syntax.CurrentSentence = hereSentence;
                        CoreStandardProblems.ObjectProblemAtSentence(cm, P("PM_NoHere", 828),
                            I,
                            "was described as being 'here', and there doesn't seem to be any " +
                            "location being talked about at this point in the source text",
                            "so there's nowhere you can call 'here'.");
                    }
                }
            }
            if (whereabouts is not null)
            {
                SetProgenitor(cm, I, whereabouts, parentSettingInference);
                cm.Foundation.LogIf(IFModule.ObjectTreeDa, "Progenitor of $O is $O\n", I, whereabouts);
            }
        }
        foreach (var _ in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), m.PartOfInf))
        {
            if ((ObjectIsARoom(cm, I) != 0) || (Map.InstanceIsADoor(cm, I) != 0))
            {
                CoreStandardProblems.ObjectProblem(cm, P("PM_RoomOrDoorAsPart", 848),
                    I,
                    "was set up as being part of something else, which doors and rooms " +
                    "are not allowed to be",
                    "because they are part of the fixed map of the world - if they were " +
                    "parts of something else, they might move around. (Of course, it's " +
                    "easy to make a door look as if it's part of something to the player - " +
                    "describing it as part of a wall, or bulkhead, or cottage, say - " +
                    "and if there really is an entrance that needs to move around - say, " +
                    "the hatchway on a tank - it's probably best to make it an enterable " +
                    "container.)");
            }
            Data(cm, I).PartFlag = 1;
        }
    }

    public static void SeekRoom(CompilerModule cm, ParseNode? sent, ref object? vI)
    {
        var isub = AssertionsNodeAnnotations.InterpretationOfSubject.Get(sent);
        var sub = InstanceSubjects.ToObjectInstance(cm, isub);
        if (ObjectIsARoom(cm, sub) != 0) vI = sub;
    }

    public static void LogObjectTree(CompilerModule cm)
    {
        foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
            if (Data(cm, I).ObjectTreeParent is null)
                LogObjectTreeRecursively(cm, I, 0);
    }

    public static void LogObjectTreeRecursively(CompilerModule cm, Instance? I, int depth)
    {
        var i = depth;
        while (i > 0) { cm.Foundation.Log("  "); i--; }
        cm.Foundation.Log("$O\n", I);
        if (Data(cm, I).ObjectTreeChild is not null)
            LogObjectTreeRecursively(cm, Data(cm, I).ObjectTreeChild, depth + 1);
        if (Data(cm, I).ObjectTreeSibling is not null)
            LogObjectTreeRecursively(cm, Data(cm, I).ObjectTreeSibling, depth);
    }

    /// <summary>Upstream's paragraph "Remove orphan from its current parent".</summary>
    private static void RemoveFromParent(CompilerModule cm, Instance? orphan, Instance? formerParent)
    {
        if (Data(cm, formerParent).ObjectTreeChild == orphan)
        {
            Data(cm, formerParent).ObjectTreeChild = Data(cm, orphan).ObjectTreeSibling;
        }
        else
        {
            var elder = Data(cm, formerParent).ObjectTreeChild;
            while (elder is not null)
            {
                if (Data(cm, elder).ObjectTreeSibling == orphan)
                    Data(cm, elder).ObjectTreeSibling = Data(cm, orphan).ObjectTreeSibling;
                elder = Data(cm, elder).ObjectTreeSibling;
            }
        }
        Data(cm, orphan).ObjectTreeParent = null;
        Data(cm, orphan).ObjectTreeSibling = null;
    }

    public static void AdoptObject(CompilerModule cm, Instance? orphan, Instance? foster)
    {
        cm.Foundation.LogIf(IFModule.ObjectTreeDa, "Grafting $O to be child of $O\n", orphan, foster);
        if (orphan is null) InternalErrorException.Raise("orphan is null in adoption", "inform7/if-module/Chapter 3/Spatial Model.w", 916);
        if (foster is null) InternalErrorException.Raise("foster is null in adoption", "inform7/if-module/Chapter 3/Spatial Model.w", 917);

        var formerParent = Data(cm, orphan).ObjectTreeParent;
        if (formerParent is not null) RemoveFromParent(cm, orphan, formerParent);
        if (Data(cm, foster).ObjectTreeChild is null)
        {
            Data(cm, foster).ObjectTreeChild = orphan;
        }
        else
        {
            var elder = Data(cm, foster).ObjectTreeChild;
            while (Data(cm, elder).ObjectTreeSibling is not null)
                elder = Data(cm, elder).ObjectTreeSibling;
            Data(cm, elder).ObjectTreeSibling = orphan;
        }
        Data(cm, orphan).ObjectTreeParent = foster;
    }

    public static void PartObject(CompilerModule cm, Instance? orphan)
    {
        cm.Foundation.LogIf(IFModule.ObjectTreeDa, "Parting $O\n", orphan);
        if (orphan is null) InternalErrorException.Raise("new part is null in parting", "inform7/if-module/Chapter 3/Spatial Model.w", 930);

        var formerParent = Data(cm, orphan).ObjectTreeParent;
        if (formerParent is null) InternalErrorException.Raise("new part is without parent", "inform7/if-module/Chapter 3/Spatial Model.w", 933);

        RemoveFromParent(cm, orphan, formerParent);
        if (Data(cm, formerParent).IncorpTreeChild is null)
        {
            Data(cm, formerParent).IncorpTreeChild = orphan;
        }
        else
        {
            var existingPart = Data(cm, formerParent).IncorpTreeChild;
            while (Data(cm, existingPart).IncorpTreeSibling is not null)
                existingPart = Data(cm, existingPart).IncorpTreeSibling;
            Data(cm, existingPart).IncorpTreeSibling = orphan;
        }
        Data(cm, orphan).IncorpTreeParent = formerParent;
    }

    public static int Encloses(CompilerModule cm, Instance? I1, Instance? I2)
    {
        while (I1 is not null)
        {
            I1 = Progenitor(cm, I1);
            if (I1 == I2) return 1;
        }
        return 0;
    }

    public static int SpatialStageIII(CompilerModule cm)
    {
        var m = cm.If;
        var k = cm.Kinds;
        var wellFounded = true;
        {
            var maxLoop = cm.Foundation.Memory.NumberCreated<Instance>() + 1;
            foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            {
                int kk;
                Instance? I2;
                for (I2 = Progenitor(cm, I), kk = 0; (I2 is not null) && (kk < maxLoop);
                    I2 = Progenitor(cm, I2), kk++)
                {
                    if (I2 == I)
                    {
                        var pm = cm.Problems;
                        CoreProblems.QuoteObject(cm, 1, I);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_IllFounded", 1030));
                        PM.IssueProblemSegment(pm, "The %1 seems to be containing itself: ");
                        var I3 = I;
                        while (true)
                        {
                            var IW = Instances.GetName(cm, I3, 0);
                            var creator = Diagrams.NewUnparsedNoun(cm.Linguistics, IW);
                            CoreProblems.QuoteObject(cm, 2, I3);
                            PM.QuoteSource(pm, 3, creator);
                            PM.IssueProblemSegment(pm, "%2 (created by %3) ");
                            if (Data(cm, I3).PartFlag != 0) PM.IssueProblemSegment(pm, "part of ");
                            else PM.IssueProblemSegment(pm, "in ");
                            I3 = Progenitor(cm, I3)!;
                            if (I3 == I) break;
                        }
                        PM.IssueProblemSegment(pm, "%1... and so on. This is forbidden.");
                        PM.IssueProblemEnd(pm);
                        VoidProgenitor(cm, I);
                        wellFounded = false;
                    }
                }
            }
        }
        if (wellFounded)
        {
            foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            {
                if (Progenitor(cm, I) is not null)
                    AdoptObject(cm, I, Progenitor(cm, I));
                if (Data(cm, I).PartFlag != 0)
                    PartObject(cm, I);
            }
        }
        foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
        {
            var portable = false;
            Instance? J;
            if (Data(cm, I).PartFlag == 0)
                for (J = Progenitor(cm, I); J is not null; J = Progenitor(cm, J))
                {
                    if (Data(cm, J).PartFlag != 0) break;
                    if (Instances.OfKind(cm, J, m.KPerson) != 0)
                    {
                        portable = true;
                        break;
                    }
                }
            if (portable)
            {
                cm.Syntax.CurrentSentence = Data(cm, I).ProgenitorSetAt;
                EitherOrProperties.Assert(cm,
                    m.PFixedInPlace, Instances.AsSubject(cm, I), 0, Certainty.CertainCe);
            }
        }
        if (m.KRoom is not null)
        {
            var descSeen = false;
            foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, KindSubjects.FromKind(cm, m.KRoom), cm.Knowledge.PropertyInf))
                if (PropertyInferences.GetProperty(cm, inf) == cm.Knowledge.PDescription)
                    descSeen = true;
            if (!descSeen)
            {
                var val = Str.New();
                cm.Foundation.WriteTo(val, "\"\"");
                ValueProperties.Assert(cm, cm.Knowledge.PDescription, KindSubjects.FromKind(cm, m.KRoom),
                    Rvalues.FromUnescapedWording(cm, cm.Words.Feeds.FeedText(val)), Certainty.LikelyCe);
            }
        }
        {
            m.PMarkAsRoom = EitherOrProperties.NewNameless(cm, Str.Literal("mark_as_room"));
            m.PMarkAsThing = EitherOrProperties.NewNameless(cm, Str.Literal("mark_as_thing"));
            foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            {
                if (Instances.OfKind(cm, I, m.KRoom) != 0)
                    EitherOrProperties.Assert(cm,
                        m.PMarkAsRoom, Instances.AsSubject(cm, I), 1, Certainty.CertainCe);
                if (Instances.OfKind(cm, I, m.KThing) != 0)
                    EitherOrProperties.Assert(cm,
                        m.PMarkAsThing, Instances.AsSubject(cm, I), 1, Certainty.CertainCe);
            }
        }
        {
            m.PContainer = EitherOrProperties.NewNameless(cm, Str.Literal("container"));
            m.PSupporter = EitherOrProperties.NewNameless(cm, Str.Literal("supporter"));
            foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            {
                if (Instances.OfKind(cm, I, m.KContainer) != 0)
                    EitherOrProperties.Assert(cm,
                        m.PContainer, Instances.AsSubject(cm, I), 1, Certainty.CertainCe);
                if (Instances.OfKind(cm, I, m.KSupporter) != 0)
                    EitherOrProperties.Assert(cm,
                        m.PSupporter, Instances.AsSubject(cm, I), 1, Certainty.CertainCe);
            }
        }
        {
            m.PComponentParent = ValueProperties.NewNameless(cm, Str.Literal("component_parent"), k.KObject);
            m.PComponentChild = ValueProperties.NewNameless(cm, Str.Literal("component_child"), k.KObject);
            m.PComponentSibling = ValueProperties.NewNameless(cm, Str.Literal("component_sibling"), k.KObject);

            if (m.KThing is not null)
            {
                var nothingConstant = Rvalues.NewNothingObjectConstant(cm);
                ValueProperties.Assert(cm, m.PComponentParent, KindSubjects.FromKind(cm, m.KThing),
                    nothingConstant, Certainty.CertainCe);
                ValueProperties.Assert(cm, m.PComponentChild, KindSubjects.FromKind(cm, m.KThing),
                    nothingConstant, Certainty.CertainCe);
                ValueProperties.Assert(cm, m.PComponentSibling, KindSubjects.FromKind(cm, m.KThing),
                    nothingConstant, Certainty.CertainCe);
            }

            foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
            {
                var cp = Data(cm, I).IncorpTreeParent;
                if (cp is not null) ValueProperties.Assert(cm, m.PComponentParent, Instances.AsSubject(cm, I),
                    Rvalues.FromInstance(cm, cp), Certainty.CertainCe);
                var cc = Data(cm, I).IncorpTreeChild;
                if (cc is not null) ValueProperties.Assert(cm, m.PComponentChild, Instances.AsSubject(cm, I),
                    Rvalues.FromInstance(cm, cc), Certainty.CertainCe);
                var cs = Data(cm, I).IncorpTreeSibling;
                if (cs is not null) ValueProperties.Assert(cm, m.PComponentSibling, Instances.AsSubject(cm, I),
                    Rvalues.FromInstance(cm, cs), Certainty.CertainCe);
            }
        }
        {
            OrderingInstances.Begin(cm);
            foreach (var I in Instances.LoopOverInstances(cm, k.KObject))
                if (Data(cm, I).ObjectTreeParent is null)
                    AddToObjectSequence(cm, I, 0);
        }
        if (cm.Foundation.DebuggingLog.AspectSwitchedOn(IFModule.ObjectTreeDa)) LogObjectTree(cm);
        return 0;
    }

    public static void AddToObjectSequence(CompilerModule cm, Instance? I, int depth)
    {
        OrderingInstances.PlaceNext(cm, I);
        Data(cm, I).DefinitionDepth = depth;

        if (Data(cm, I).ObjectTreeChild is not null)
            AddToObjectSequence(cm, Data(cm, I).ObjectTreeChild, depth + 1);
        if (Data(cm, I).ObjectTreeSibling is not null)
            AddToObjectSequence(cm, Data(cm, I).ObjectTreeSibling, depth);
    }

    public static int GetDefinitionDepth(CompilerModule cm, Instance? I)
    {
        if (Features.IsActive(cm.If.SpatialFeature!))
            return Data(cm, I).DefinitionDepth;
        return 0;
    }

    public static int SpatialStageIV(CompilerModule cm)
    {
        if (Task.WrapsExistingStoryfile(cm) != 0)
        {
            if (cm.If.ImpliedStageRoom is not null) return 0;
            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
                if (ObjectIsARoom(cm, I) != 0)
                {
                    StandardProblems.UnlocatedProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_RoomInIgnoredSource", 1238),
                        "This is supposed to be a source text which only contains " +
                        "release instructions to bind up an existing story file " +
                        "(for instance, one produced using Inform 6). That's because " +
                        "the instruction 'Release along with an existing story file' " +
                        "is present. So the source text must not contain rooms or " +
                        "other game design - these would be ignored.");
                    break;
                }
        }
        return 0;
    }

    public static int SpatialStageV(CompilerModule cm)
    {
        var m = cm.If;
        m.BenchmarkRoom = Player.GetStartRoom(cm);
        if (m.BenchmarkRoom is null)
        {
            foreach (var R in Instances.LoopOverInstances(cm, m.KRoom))
            {
                m.BenchmarkRoom = R;
                break;
            }
        }
        return 0;
    }

    public static Instance? GetBenchmarkRoom(CompilerModule cm) => cm.If.BenchmarkRoom;
}
