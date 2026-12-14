// Ported from Inform 7, if module: Chapter 3/Map Connection Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int MaxMappingRelationNameLength = 3594; // MAX_MAPPING_RELATION_NAME_LENGTH

    public BpFamily? MapConnectingBpFamily; // map_connecting_bp_family
    public int MmpCallCounter; // mmp_call_counter
}

public sealed partial class IFNonterminals
{
    private int MappingRelationConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int MappingPrepositionConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotableDirectionsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class MapRelations
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/Map Connection Relations.w", line);

    public static void Start(CompilerModule cm)
    {
        var f = BinaryPredicateFamilies.New(cm.Calculus);
        cm.If.MapConnectingBpFamily = f;
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, terms, kot, kr, tck) => Typecheck(cm, self, bp, terms, kot, kr, tck)));
        f.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, i0, s0, i1, s1) => Assert(cm, self, bp, (InferenceSubject?)i0, s0, (InferenceSubject?)i1, s1)));
        f.Methods.Add(BinaryPredicateFamilies.DescribeForIndexBpfMtid,
            (BpfDescribeForIndex)((self, OUT, bp) => DescribeForIndex(cm, self, OUT, bp)));
    }

    public static BinaryPredicate? CreateSketchyMappingDirection(CompilerModule cm, Wording W)
    {
        var m = cm.If;
        var ling = cm.Linguistics;
        if (Wordings.Length(W) > IFModule.MaxWordsInDirection)
            W = Wordings.Truncate(W, IFModule.MaxWordsInDirection);

        var relname = Str.New();
        cm.Foundation.WriteTo(relname, "%W-map", W);
        for (var i = 0; i < Str.Len(relname); i++)
            if (Str.GetAt(relname, i) == ' ') Str.PutAt(relname, i, '-');
        var roomTerm = BPTerms.New(null);
        var bp = BinaryPredicates.MakePair(cm.Calculus, m.MapConnectingBpFamily!,
            roomTerm, roomTerm, relname, null, null, null,
            PreformUtilities.Merge(m.Nonterminals.MappingRelationConstruction, 0,
                cm.Words.WordAssemblages.FromWording(W)));

        var mpcForm = 0;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableDirections, W) != 0) mpcForm = 1;

        var prep1 = Prepositions.Make(ling,
            PreformUtilities.Merge(m.Nonterminals.MappingPrepositionConstruction, mpcForm,
                cm.Words.WordAssemblages.FromWording(W)),
            false, cm.Syntax.CurrentSentence);
        var prep2 = Prepositions.Make(ling,
            PreformUtilities.Merge(m.Nonterminals.MappingPrepositionConstruction, 2,
                cm.Words.WordAssemblages.FromWording(W)),
            false, cm.Syntax.CurrentSentence);
        var prep3 = Prepositions.Make(ling,
            PreformUtilities.Merge(m.Nonterminals.MappingPrepositionConstruction, 3,
                cm.Words.WordAssemblages.FromWording(W)),
            false, cm.Syntax.CurrentSentence);

        var vm = VerbMeanings.Regular(ling, bp);
        Verbs.AddForm(ling, ling.CopularVerb, prep1, null, vm, Verbs.SvoFsBit);
        Verbs.AddForm(ling, ling.CopularVerb, prep2, null, vm, Verbs.SvoFsBit);
        Verbs.AddForm(ling, ling.CopularVerb, prep3, null, vm, Verbs.SvoFsBit);
        return bp;
    }

    public static void MakeMappedPredicate(CompilerModule cm, Instance? I)
    {
        var m = cm.If;
        var W = Instances.GetName(cm, I, 0);
        if (Wordings.Empty(W) || (Wordings.Length(W) > IFModule.MaxWordsInDirection))
            InternalErrorException.Raise("bad direction name", "inform7/if-module/Chapter 3/Map Connection Relations.w", 135);
        var bp = m.DirectionRelationsNoticed[m.MmpCallCounter++];
        if (bp is null)
        {
            cm.Foundation.Log("Improper text: %W\n", W);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_ImproperlyMadeDirection", 140),
                "directions must be created by only the simplest possible sentences",
                "in the form 'North-north-west is a direction' only. Using adjectives, " +
                "'called', 'which', and so on is not allowed. (In practice this is not " +
                "too much of a restriction. I won't allow 'Clockwise is a privately-named " +
                "direction.', but I will allow 'Clockwise is a direction. Clockwise " +
                "is privately-named.')");
            return;
        }
        bp.TermDetails[0] = BPTerms.New(null);
        bp.TermDetails[1] = BPTerms.New(null);
        BinaryPredicates.SetIndexDetails(bp, "room/door", "room/door");
        RTMap.SetMapSchemas(cm, bp, I);
        Map.Data(cm, I).DirectionRelation = bp;
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms, Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck)
    {
        for (var t = 0; t < 2; t++)
            if ((Quiddity.Kinds.Kinds.Compatible(cm.Kinds, kindsOfTerms[t], cm.If.KRoom) == Quiddity.Kinds.Kinds.NeverMatch) &&
                (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, kindsOfTerms[t], cm.If.KDoor) == Quiddity.Kinds.Kinds.NeverMatch))
            {
                TypecheckPropositions.IssueBpTypecheckError(cm.Calculus, bp, kindsOfTerms[0],
                    kindsOfTerms[1], tck!);
                return Quiddity.Kinds.Kinds.NeverMatch;
            }
        return Quiddity.Kinds.Kinds.AlwaysMatch;
    }

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1)
    {
        var oDir = GetMappingDirection(cm, bp);
        var infsTo = infs0;
        var infsFrom = infs1;
        SpatialInferences.InferIsRoom(cm, infsFrom, cm.Knowledge.PrevailingMood);
        if ((cm.Knowledge.PrevailingMood >= 0) && (infsTo is not null))
            SpatialInferences.InferIsRoom(cm, infsTo, Certainty.LikelyCe);
        Map.InferDirection(cm, infsFrom, infsTo, oDir);
        return 1;
    }

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        cm.Foundation.WriteTo(OUT, "map");

    public static BinaryPredicate? GetMappingRelation(CompilerModule cm, Instance? dir)
    {
        if (dir is null) return null;
        return Map.Data(cm, dir).DirectionRelation;
    }

    public static Instance? GetMappingDirection(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp is null) return null;
        foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
            if (Map.Data(cm, I).DirectionRelation == bp)
                return I;
        return null;
    }

    public static Instance? GetMappingRelationship(CompilerModule cm, ParseNode? p)
    {
        var bp = cm.Linguistics.Annot.Relationship.Get(p) as BinaryPredicate;
        if ((bp is not null) && Features.IsActive(cm.If.MapFeature!))
        {
            var dir = GetMappingDirection(cm, BinaryPredicates.GetReversal(cm.Calculus, bp));
            if (dir is null) dir = GetMappingDirection(cm, bp);
            return dir;
        }
        return null;
    }

    public static void CreateRelations(CompilerModule cm)
    {
        BinaryPredicates.MakePair(cm.Calculus, cm.Calculus.SpatialBpFamily,
            BPTerms.New(cm.If.InfsRoom),
            BPTerms.New(cm.If.InfsRoom),
            Str.Literal("adjacent-to"), Str.Literal("adjacent-from"),
            null, Quiddity.Calculus.Schemas.New(cm.Calculus, "TestAdjacency(*1,*2)"),
            PreformUtilities.WordingOf(cm.Assertions.Nonterminals.RelationNames, AssertionsModule.AdjacencyRelationName));
    }
}
