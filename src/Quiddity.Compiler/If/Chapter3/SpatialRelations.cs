// Ported from Inform 7, if module: Chapter 3/Spatial Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public BinaryPredicate? RContainment; // R_containment
    public BinaryPredicate? RSupport; // R_support
    public BinaryPredicate? RIncorporation; // R_incorporation
    public BinaryPredicate? RCarrying; // R_carrying
    public BinaryPredicate? RHolding; // R_holding
    public BinaryPredicate? RWearing; // R_wearing
    public BinaryPredicate? RRoomContainment; // R_room_containment
    public BinaryPredicate? RVisibility; // R_visibility
    public BinaryPredicate? RAudibility; // R_audibility
    public BinaryPredicate? RTouchability; // R_touchability
    public BinaryPredicate? RConcealment; // R_concealment
    public BinaryPredicate? REnclosure; // R_enclosure
}

public static partial class SpatialRelations
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/Spatial Relations.w", line);

    public static void Start(CompilerModule cm)
    {
        var f = cm.Calculus.SpatialBpFamily;
        f.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => Stock(cm, self, n)));
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, terms, kot, kr, tck) => Typecheck(cm, self, bp, terms, kot, kr, tck)));
        f.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, i0, s0, i1, s1) => Assert(cm, self, bp, (InferenceSubject?)i0, s0, (InferenceSubject?)i1, s1)));
        f.Methods.Add(BinaryPredicateFamilies.DescribeForIndexBpfMtid,
            (BpfDescribeForIndex)((self, OUT, bp) => DescribeForIndex(cm, self, OUT, bp)));
    }

    private static WordAssemblage Named(CompilerModule cm, int n) =>
        PreformUtilities.WordingOf(cm.Assertions.Nonterminals.RelationNames, n);

    private static I6Schema Sch(CompilerModule cm, string s) => Quiddity.Calculus.Schemas.New(cm.Calculus, s);

    public static void Stock(CompilerModule cm, BpFamily? self, int n)
    {
        if (n != 1) return;
        var m = cm.If;
        var c = cm.Calculus;
        var f = c.SpatialBpFamily;
        m.RContainment = BinaryPredicates.MakePair(c, f,
            BPTerms.NewFull(null, null, Wordings.EmptyWording, Sch(cm, "ContainerOf(*1)")),
            BPTerms.New(null),
            Str.Literal("contains"), Str.Literal("is-in"),
            Sch(cm, "MakeContainerOf(*2,*1)"), null,
            Named(cm, AssertionsModule.ContainmentRelationName));
        m.RContainment.LoopParentOptimisationProviso = "ContainerOf";
        m.RContainment.LoopParentOptimisationRanger = "TestContainmentRange";
        BinaryPredicates.SetIndexDetails(m.RContainment, "container/room", "thing");
        m.RSupport = BinaryPredicates.MakePair(c, f,
            BPTerms.NewFull(m.InfsSupporter, null, Wordings.EmptyWording, Sch(cm, "SupporterOf(*1)")),
            BPTerms.New(m.InfsThing),
            Str.Literal("supports"), Str.Literal("is-on"),
            Sch(cm, "MakeSupporterOf(*2,*1)"), null,
            Named(cm, AssertionsModule.SupportRelationName));
        m.RSupport.LoopParentOptimisationProviso = "SupporterOf";
        m.RIncorporation = BinaryPredicates.MakePair(c, f,
            BPTerms.NewFull(m.InfsThing, null, Wordings.EmptyWording, Sch(cm, "PartOf(*1)")),
            BPTerms.New(m.InfsThing),
            Str.Literal("incorporates"), Str.Literal("is-part-of"),
            Sch(cm, "MakePart(*2,*1)"), null,
            Named(cm, AssertionsModule.IncorporationRelationName));
        m.RCarrying = BinaryPredicates.MakePair(c, f,
            BPTerms.NewFull(m.InfsPerson, null, Wordings.EmptyWording, Sch(cm, "CarrierOf(*1)")),
            BPTerms.New(m.InfsThing),
            Str.Literal("carries"), Str.Literal("is-carried-by"),
            Sch(cm, "MakeCarrierOf(*2,*1)"), null,
            Named(cm, AssertionsModule.CarryingRelationName));
        m.RCarrying.LoopParentOptimisationProviso = "CarrierOf";
        m.RCarrying.TaskFunctions[BinaryPredicateFamilies.NowAtomFalseTask] =
            Sch(cm, "UncarryObject(*2,*1)");
        m.RHolding = BinaryPredicates.MakePair(c, f,
            BPTerms.NewFull(null, cm.Kinds.KObject, Wordings.EmptyWording, Sch(cm, "HolderOf(*1)")),
            BPTerms.NewFull(null, cm.Kinds.KObject, Wordings.EmptyWording, null),
            Str.Literal("holds"), Str.Literal("is-held-by"),
            Sch(cm, "MakeHolderOf(*2,*1)"), null,
            Named(cm, AssertionsModule.HoldingRelationName));
        m.RWearing = BinaryPredicates.MakePair(c, f,
            BPTerms.NewFull(m.InfsPerson, null, Wordings.EmptyWording, Sch(cm, "WearerOf(*1)")),
            BPTerms.New(m.InfsThing),
            Str.Literal("wears"), Str.Literal("is-worn-by"),
            Sch(cm, "WearObject(*2,*1)"), null,
            Named(cm, AssertionsModule.WearingRelationName));
        m.RWearing.LoopParentOptimisationProviso = "WearerOf";
        m.RWearing.TaskFunctions[BinaryPredicateFamilies.NowAtomFalseTask] =
            Sch(cm, "UnwearObject(*2,*1)");
        // The linguistics module reads upstream's R_wearing and R_carrying globals for its
        // implied relationships ("worn", "carried").
        cm.Linguistics.RWearing = m.RWearing;
        cm.Linguistics.RCarrying = m.RCarrying;

        var hasB = BinaryPredicates.MakePair(c, f,
            BPTerms.NewFull(null, null, Wordings.EmptyWording, Sch(cm, "OwnerOf(*1)")),
            BPTerms.New(null),
            Str.Literal("has"), Str.Literal("is-had-by"),
            Sch(cm, "MoveObject(*2,*1)"), null,
            Named(cm, AssertionsModule.PossessionRelationName));
        c.AHasBPredicate = hasB;
        hasB.LoopParentOptimisationProviso = "OwnerOf";
        BinaryPredicates.SetIndexDetails(hasB, "person", "thing");
        m.RRoomContainment = BinaryPredicates.MakePair(c, f,
            BPTerms.NewFull(m.InfsRoom, null, Wordings.EmptyWording, Sch(cm, "RoomContainerOf(*1)")),
            BPTerms.NewFull(null, cm.Kinds.KObject, Wordings.EmptyWording, null),
            Str.Literal("is-room-of"), Str.Literal("is-in-room"),
            Sch(cm, "MakeRoomContainerOf(*2,*1)"), null,
            Named(cm, AssertionsModule.RoomContainmentRelationName));
        m.RRoomContainment.LoopParentOptimisationProviso = "LocationOf";

        m.RVisibility = BinaryPredicates.MakePair(c, f,
            BPTerms.New(m.InfsThing),
            BPTerms.New(m.InfsThing),
            Str.Literal("can-see"), Str.Literal("can-be-seen-by"),
            null, Sch(cm, "TestVisibility(*1,*2)"),
            Named(cm, AssertionsModule.VisibilityRelationName));
        m.RAudibility = BinaryPredicates.MakePair(c, f,
            BPTerms.New(m.InfsThing),
            BPTerms.New(m.InfsThing),
            Str.Literal("can-hear"), Str.Literal("can-be-heard-by"),
            null, Sch(cm, "TestAudibility(*1,*2)"),
            Named(cm, AssertionsModule.AudibilityRelationName));
        m.RTouchability = BinaryPredicates.MakePair(c, f,
            BPTerms.New(m.InfsThing),
            BPTerms.New(m.InfsThing),
            Str.Literal("can-touch"), Str.Literal("can-be-touched-by"),
            null, Sch(cm, "TestTouchability(*1,*2)"),
            Named(cm, AssertionsModule.TouchabilityRelationName));
        m.RConcealment = BinaryPredicates.MakePair(c, f,
            BPTerms.New(m.InfsThing),
            BPTerms.New(m.InfsThing),
            Str.Literal("conceals"), Str.Literal("is-concealed-by"),
            null, Sch(cm, "TestConcealment(*1,*2)"),
            Named(cm, AssertionsModule.ConcealmentRelationName));
        m.REnclosure = BinaryPredicates.MakePair(c, f,
            BPTerms.New(KindSubjects.FromKind(cm, cm.Kinds.KObject)),
            BPTerms.New(KindSubjects.FromKind(cm, cm.Kinds.KObject)),
            Str.Literal("encloses"), Str.Literal("is-enclosed-by"),
            null, Sch(cm, "IndirectlyContains(*1,*2)"),
            Named(cm, AssertionsModule.EnclosureRelationName));

        MapRelations.CreateRelations(cm);
        Regions.CreateRelations(cm);
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms, Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck) =>
        TypecheckPropositions.DeclineToMatch;

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1)
    {
        var m = cm.If;
        var pm = cm.Problems;
        var I0 = InstanceSubjects.ToObjectInstance(cm, infs0);
        var I1 = InstanceSubjects.ToObjectInstance(cm, infs1);
        if ((I0 is not null) && (I1 is not null))
        {
            if (I1 == I0)
            {
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_MiseEnAbyme", 195),
                    "this asks to put something inside itself",
                    "like saying 'the bottle is in the bottle'.");
                return 1;
            }
            if (Backdrops.AssertRelations(cm, bp, I0, I1) != 0) return 1;
            if (Regions.AssertRelations(cm, bp, I0, I1) != 0) return 1;

            if (!BinaryPredicates.CanBeMadeTrueAtRuntime(bp!))
            {
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_Unassertable", 243),
                    "the relationship you describe is not exact enough",
                    "so that I do not know how to make this assertion come true. " +
                    "For instance, saying 'The Study is adjacent to the Hallway.' " +
                    "is not good enough because I need to know in what direction: " +
                    "is it east of the Hallway, perhaps, or west?");
                return 1;
            }
            if ((bp == m.RIncorporation) && (Instances.OfKind(cm, I0, m.KRoom) != 0))
            {
                StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_PartOfRoom", 254),
                    "this asks to make something a part of a room",
                    "when only things are allowed to have parts.");
                return 1;
            }

            {
                var item = Instances.AsSubject(cm, I1);
                var loc = Instances.AsSubject(cm, I0);
                SpatialInferences.InferPartOf(cm, item,
                    (bp == m.RIncorporation) ? Certainty.CertainCe : Certainty.ImpossibleCe, loc);
                if (bp == m.RContainment)
                    SpatialInferences.InferContainsThings(cm, loc, Certainty.CertainCe);
                SpatialInferences.InferParentage(cm, item, Certainty.CertainCe, loc);
                SpatialInferences.InferIsRoom(cm, item, Certainty.ImpossibleCe);
            }
            if (bp == m.RWearing)
            {
                var item = Instances.AsSubject(cm, I1);
                if (m.PWearable is not null)
                    PropertyInferences.Draw(cm, item, m.PWearable, null);
                if (m.PWorn is null)
                {
                    m.PWorn = EitherOrProperties.NewNameless(cm, Str.Literal("worn"));
                }
                PropertyInferences.Draw(cm, item, m.PWorn, null);
            }
            if (bp == m.RHolding)
            {
                PropositionsAbstract.AssertKindOfInstance(cm, I0, m.KPerson);
                PropositionsAbstract.AssertKindOfInstance(cm, I1, m.KThing);
            }
            return 1;
        }
        if (I1 is null)
        {
            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_UndefinedContainment", 215),
                "this asks to put something whose identity I don't know inside something else",
                "and the reason I don't know that identity is that it isn't either a name " +
                "of a room or thing, or of a constant or variable set to a room or thing.");
            return 1;
        }
        if (I0 is null)
        {
            StandardProblems.SentenceProblem(pm, Task.SyntaxTree(cm), P("PM_UndefinedContainment2", 222),
                "this asks to put something inside something else whose identity I don't know",
                "and the reason I don't know that identity is that it isn't either a name " +
                "of a room or thing, or of a constant or variable set to a room or thing.");
            return 1;
        }

        return 0;
    }

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        cm.Foundation.WriteTo(OUT, "spatial");
}
