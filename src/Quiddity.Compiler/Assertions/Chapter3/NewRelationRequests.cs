// Ported from Inform 7, assertions module: Chapter 3/New Relation Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>relation_request_term</c>.</summary>
public sealed class RelationRequestTerm
{
    public Kind? Domain;
    public Wording CALLW;
    public int Unique;
}

/// <summary>Upstream's <c>relation_request</c>.</summary>
public sealed class RelationRequest
{
    public Wording RW;
    public RelationRequestTerm[] Terms = CArrays.New<RelationRequestTerm>(2);
    public Wording CONW;
    public int Frf;
    public int Symmetric;
    public int Equivalence;
}

/// <summary>Upstream's <c>by_function_bp_data</c>.</summary>
public sealed class ByFunctionBpData : Allocated
{
    public Wording ConditionDefnText;
    public InterName? BpByRoutineIname;
}

/// <summary>Upstream's <c>equivalence_bp_data</c>.</summary>
public sealed class EquivalenceBpData : Allocated
{
    public int[]? EquivalencePartition;
}

public sealed partial class AssertionsModule
{
    public const int FrfRbit = 1; // FRF_RBIT
    public const int OneRbit = 2; // ONE_RBIT
    public const int VarRbit = 4; // VAR_RBIT
    public const int AnotherRbit = 8; // ANOTHER_RBIT
    public const int EachotherRbit = 16; // EACHOTHER_RBIT
    public const int GroupsRbit = 32; // GROUPS_RBIT
    public const int WhenRbit = 64; // WHEN_RBIT
    public const int CalledRbit = 128; // CALLED_RBIT
}

public sealed partial class AssertionsNonterminals
{
    private int NewRelationSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NewRelationSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = Node.Compose((ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RelatesSentenceLeftObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1] | AssertionsModule.CalledRbit; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RelatesSentenceRightObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1] | AssertionsModule.FrfRbit; break;
            case 1: x = r[1] | AssertionsModule.WhenRbit; break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RelationTermRightNamedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1] | AssertionsModule.CalledRbit; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RelationTermRightC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.AnotherRbit; break;
            case 1: x = AssertionsModule.EachotherRbit; break;
            case 2: x = AssertionsModule.GroupsRbit; break;
            case 3: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RelationTermBasicC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.OneRbit; break;
            case 1: x = AssertionsModule.VarRbit; break;
            case 2: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RelationStorageConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int RelationNameFormalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class RelationRequests
{
    private const string SourceFile = "inform7/assertions-module/Chapter 3/New Relation Requests.w";

    private const int NotApplicable = 2;

    /// <summary>Upstream's <c>MAX_WORDS_IN_ASSEMBLAGE</c>.</summary>
    private const int MaxWordsInAssemblage = 32;

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static int NewRelationSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var nts = cm.Assertions.Nonterminals;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(nts.NewRelationSentenceObject, OW) != 0)
                {
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(nts.NewRelationSentenceSubject, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    var RW = Node.GetText(V.Next);
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Calculus.Nonterminals.RelationName, RW) != 0)
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_RelationExists", 37),
                            "that relation already exists",
                            "and cannot have its definition amended now.");
                    else if (Wordings.Length(RW) > MaxWordsInAssemblage - 4)
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_RelationNameTooLong", 42),
                            "this is too long a name for a single relation to have",
                            "and would become unwieldy.");
                    else Annotations.WriteObject(V.Next, CoreModule.NewRelationHereAnnot,
                        ExplicitRelations.MakePairSketchily(cm, cm.Words.WordAssemblages.FromWording(RW)));
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
                {
                    var bp = Annotations.ReadObject(V!.Next, CoreModule.NewRelationHereAnnot) as BinaryPredicate;
                    if (bp is not null) return MakeTheRequest(cm, V, bp);
                    break;
                }
        }
        return 0;
    }

    /// <summary>Make the request: returns what the SMF returns.</summary>
    private static int MakeTheRequest(CompilerModule cm, ParseNode V, BinaryPredicate bp)
    {
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        var nts = cm.Assertions.Nonterminals;
        var RR = new RelationRequest
        {
            RW = Node.GetText(V.Next), // relation name
            CONW = Wordings.EmptyWording,
            Frf = 0,
            Symmetric = 0,
            Equivalence = 0
        };
        var TW = new Wording[2];
        var bitmap = new int[2]; // bitmap of the *_RBIT values
        // Parse left and right object phrases
        cm.Words.Preform.ParseNtAgainstWordRange(nts.RelatesSentenceLeftObject, Node.GetText(V.Next!.Next));
        bitmap[0] = cm.Words.Nonterminals.MostRecentResult;
        RR.Terms[0].CALLW = Wordings.EmptyWording; // left term "calling" name
        if ((bitmap[0] & AssertionsModule.CalledRbit) != 0)
            RR.Terms[0].CALLW = nts.RelatesSentenceLeftObject.GetRW(1);
        TW[0] = nts.RelationTermBasic.GetRW(1);
        RR.Terms[0].Unique = NotApplicable;
        RR.Terms[0].Domain = null;
        cm.Words.Preform.ParseNtAgainstWordRange(nts.RelatesSentenceRightObject, Node.GetText(V.Next.Next!.Next));
        bitmap[1] = cm.Words.Nonterminals.MostRecentResult;
        RR.Terms[1].CALLW = Wordings.EmptyWording; // right term "calling" name
        if ((bitmap[1] & AssertionsModule.CalledRbit) != 0)
            RR.Terms[1].CALLW = nts.RelationTermRightNamed.GetRW(1);
        TW[1] = nts.RelationTermBasic.GetRW(1);
        RR.Terms[1].Unique = NotApplicable;
        RR.Terms[1].Domain = null;
        if ((bitmap[1] & AssertionsModule.WhenRbit) != 0)
            RR.CONW = nts.RelatesSentenceRightObject.GetRW(1);

        // Find term multiplicities and use of fast route-finding
        if ((bitmap[0] & AssertionsModule.OneRbit) != 0) RR.Terms[0].Unique = 1;
        if ((bitmap[0] & AssertionsModule.VarRbit) != 0) RR.Terms[0].Unique = 0;
        if ((bitmap[1] & AssertionsModule.OneRbit) != 0) RR.Terms[1].Unique = 1;
        if ((bitmap[1] & AssertionsModule.VarRbit) != 0) RR.Terms[1].Unique = 0;
        if ((bitmap[1] & AssertionsModule.FrfRbit) != 0) RR.Frf = 1;
        if (RR.Frf != 0 && RR.Terms[0].Unique != 0 && RR.Terms[1].Unique != 0)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_FRFUnavailable", 177),
                "fast route-finding is only possible with various-to-various " +
                "relations",
                "though this doesn't matter because with other relations the " +
                "standard route-finding algorithm is efficient already.");
            return 0;
        }

        // Detect use of symmetry in definition of second term
        var specifiedOne = RR.Terms[0].Unique;
        if ((bitmap[1] & AssertionsModule.AnotherRbit) != 0)
        {
            RR.Symmetric = 1; RR.Terms[0].Unique = 1; RR.Terms[1].Unique = 1;
        }
        if ((bitmap[1] & AssertionsModule.EachotherRbit) != 0)
        {
            RR.Symmetric = 1; RR.Terms[0].Unique = 0; RR.Terms[1].Unique = 0;
        }
        if ((bitmap[1] & AssertionsModule.GroupsRbit) != 0)
        {
            RR.Symmetric = 1; RR.Terms[0].Unique = 0; RR.Terms[1].Unique = 0;
            RR.Equivalence = 1;
        }
        if (specifiedOne == 1 && RR.Terms[0].Unique == 0)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_BothOneAndMany", 203),
                "the left-hand term in this relation seems to be both 'one' thing " +
                "and also many things",
                "given the mention of 'each other'. Try removing the 'one'.");
            return 0;
        }

        // Detect use of a condition for a test-only relation
        if ((bitmap[1] & AssertionsModule.WhenRbit) != 0)
        {
            if (RR.Terms[0].Unique != NotApplicable || RR.Terms[1].Unique != NotApplicable)
            {
                StandardProblems.SentenceProblem(pm, tree, P("PM_OneOrVariousWithWhen", 219),
                    "this relation is a mixture of different syntaxes",
                    "and must be simplified. If it is going to specify 'one' or " +
                    "'various' then it cannot also say 'when' the relation holds.");
                return 0;
            }
        }

        // Vet the use of callings for the terms of the relation
        if (Wordings.Empty(RR.CONW))
        {
            if (RR.Terms[0].Unique == 0 && Wordings.Nonempty(RR.Terms[0].CALLW))
            {
                StandardProblems.SentenceProblem(pm, tree, P("PM_CantCallLeft", 247),
                    "the left-hand term of this relation is not unique",
                    "so you cannot assign a name to it using 'called'.");
                return 0;
            }
            if (RR.Terms[1].Unique == 0 && Wordings.Nonempty(RR.Terms[1].CALLW))
            {
                StandardProblems.SentenceProblem(pm, tree, P("PM_CantCallRight", 254),
                    "the right-hand term of this relation is not unique",
                    "so you cannot assign a name to it using 'called'.");
                return 0;
            }
            if (Wordings.Nonempty(RR.Terms[0].CALLW) && Wordings.Nonempty(RR.Terms[1].CALLW))
            {
                StandardProblems.SentenceProblem(pm, tree, P("PM_CantCallBoth", 261),
                    "the terms of the relation can't be named on both sides at once",
                    "and because of that it's best to use a single even-handed name: " +
                    "for instance, 'Marriage relates one person to another (called " +
                    "the spouse).' rather than 'Employment relates one person (called " +
                    "the boss) to one person (called the underling).'");
                return 0;
            }
            if (RR.Symmetric == 0 && RR.Terms[0].Unique != 0 && RR.Terms[1].Unique != 0 &&
                Wordings.Nonempty(RR.Terms[1].CALLW))
            {
                StandardProblems.SentenceProblem(pm, tree, P("PM_OneToOneMiscalled", 271),
                    "with a one-to-one relation which is not symmetrical " +
                    "only the left-hand item can be given a name using 'called'",
                    "so this needs rephrasing to name the left in terms of the right " +
                    "rather than vice versa. For instance, 'Transmission relates " +
                    "one remote to one gadget (called the target).' should be " +
                    "rephrased as 'Transmission relates one gadget (called the " +
                    "target) to one remote.' It will then be possible to talk about " +
                    "'the gadget of' any given remote.");
                return 0;
            }
        }

        // Find the left and right domain kinds
        RR.Terms[0].Domain = ParseTerm(cm, TW[0], "left");
        if (RR.Symmetric != 0)
        {
            RR.Terms[1].Domain = RR.Terms[0].Domain;
        }
        else
        {
            RR.Terms[1].Domain = ParseTerm(cm, TW[1], "right");
        }
        if (RR.Terms[0].Domain is null || RR.Terms[1].Domain is null) return 0;

        // Infer uniqueness if not specified
        if (RR.Terms[0].Unique == NotApplicable)
        {
            RR.Terms[0].Unique = 0;
            if (Wordings.Nonempty(RR.Terms[0].CALLW) || RR.Terms[1].Unique == 0)
                RR.Terms[0].Unique = 1;
        }
        if (RR.Terms[1].Unique == NotApplicable)
        {
            RR.Terms[1].Unique = 0;
            if (Wordings.Nonempty(RR.Terms[1].CALLW) || RR.Terms[0].Unique == 0)
                RR.Terms[1].Unique = 1;
        }
        cm.Foundation.LogIf(AssertionsModule.RelationDefinitionsDa,
            "Relation defn: '%W' %s %s %s (%s %u, %s %u)\n",
            RR.RW,
            RR.Symmetric != 0 ? "symmetric" : "asymmetric",
            RR.Equivalence != 0 ? "equivalence" : "non-equivalence",
            RR.Frf != 0 ? "frf" : "no-frf",
            RR.Terms[0].Unique != 0 ? "one" : "various", RR.Terms[0].Domain,
            RR.Terms[1].Unique != 0 ? "one" : "various", RR.Terms[1].Domain);
        New(cm, bp, RR);
        return 0;
    }

    public static Kind? ParseTerm(CompilerModule cm, Wording W, string? side)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKindArticled, W) != 0)
            return (Kind?)cm.Words.Nonterminals.MostRecentResultP;
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, W);
        Quiddity.Problems.Problems.QuoteText(pm, 3, side);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_RelatedKindsUnknown", 313));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "In the relation definition %1, I am unable to understand the %3-hand " +
            "side -- I was expecting that %2 would be either the name of a kind, " +
            "or the name of a kind of value, but it wasn't either of those.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
        return null;
    }

    private static I6Schema Schema(CompilerModule cm, string fmt, params object?[] args) =>
        Quiddity.Calculus.Schemas.New(cm.Calculus, fmt, args);

    public static void New(CompilerModule cm, BinaryPredicate? bp, RelationRequest? RR)
    {
        var bpr = bp!.Reversal!;
        Property? prn = null; // used for run-time storage of this relation
        InterName? i6PrnName = null; // the I6 identifier for this property
        Kind? storageKind = null; // what kind, if any, might be stored in it
        InferenceSubject? storageInfs = null; // summing these up
        var ED = (ExplicitBpData)bp.FamilySpecific!;
        var km = cm.Kinds;
        bool dynamic = false, // use dynamic memory allocation for storage?
            provideprn = false, // allocate the storage property to the kind?
            callingMade = false; // one of the terms has been given a name
        if (bp is null) InternalErrorException.Raise("BP in relation not initially parsed", "inform7/assertions-module/Chapter 3/New Relation Requests.w", 354);
        var tf = bp!.TaskFunctions;

        // Parse the classification variables and use them to fill in the BP term details
        if (Wordings.Nonempty(RR!.Terms[0].CALLW) || Wordings.Nonempty(RR.Terms[1].CALLW))
            callingMade = true;
        if (Wordings.Empty(RR.CONW))
        {
            if (!KindsBehaviour.IsSubkindOfObject(km, RR.Terms[0].Domain) &&
                CheckFiniteRange(cm, RR.Terms[0].Domain) == 0) dynamic = true;
            if (!KindsBehaviour.IsSubkindOfObject(km, RR.Terms[1].Domain) &&
                RR.Symmetric == 0 &&
                CheckFiniteRange(cm, RR.Terms[1].Domain) == 0) dynamic = true;
        }
        if (Wordings.Empty(RR.CONW))
        {
            // Determine property used for run-time storage
            if (Wordings.Nonempty(RR.Terms[0].CALLW))
            {
                prn = ValueProperties.ObtainWithinKind(cm, RR.Terms[0].CALLW, RR.Terms[0].Domain);
                if (prn is null) return;
            }
            else if (Wordings.Nonempty(RR.Terms[1].CALLW))
            {
                prn = ValueProperties.ObtainWithinKind(cm, RR.Terms[1].CALLW, RR.Terms[1].Domain);
                if (prn is null) return;
            }
            else
            {
                var pwWa = PreformUtilities.Merge(cm.Assertions.Nonterminals.RelationStorageConstruction, 0,
                    cm.Words.WordAssemblages.FromWording(RR.RW));
                var PW = cm.Words.WordAssemblages.ToWording(pwWa);
                prn = ValueProperties.ObtainWithinKind(cm, PW, km.KObject);
                if (prn is null) return;
                RTProperties.DontShowInIndex(cm, prn);
            }
            i6PrnName = RTProperties.Iname(cm, prn);
            storageKind = RR.Terms[0].Domain;
            Kind? PK = null;
            if (RR.Terms[0].Unique != 0)
            {
                storageKind = RR.Terms[1].Domain;
                if (RR.Terms[0].Domain is not null) PK = RR.Terms[0].Domain;
            }
            else if (RR.Terms[1].Unique != 0)
            {
                storageKind = RR.Terms[0].Domain;
                if (RR.Terms[1].Domain is not null) PK = RR.Terms[1].Domain;
            }
            if (PK is not null && !KindsBehaviour.IsObject(km, PK)) ValueProperties.SetKind(cm, prn, PK);
            if (storageKind is not null) storageInfs = KindSubjects.FromKind(cm, storageKind);
            else storageInfs = null;
            if ((RR.Terms[0].Unique != 0 || RR.Terms[1].Unique != 0) && PK is not null &&
                !KindsBehaviour.IsObject(km, PK))
                RTProperties.UseNonTypesafe0(cm, prn);
        }
        // Fill in the BP term details based on the left- and right- variables
        {
            InferenceSubject? leftInfs = null, rightInfs = null;
            if (RR.Terms[0].Domain is not null) leftInfs = KindSubjects.FromKind(cm, RR.Terms[0].Domain);
            if (RR.Terms[1].Domain is not null) rightInfs = KindSubjects.FromKind(cm, RR.Terms[1].Domain);
            var leftBptd = BPTerms.NewFull(leftInfs, RR.Terms[0].Domain, RR.Terms[0].CALLW, null);
            var rightBptd = BPTerms.NewFull(rightInfs, RR.Terms[1].Domain, RR.Terms[1].CALLW, null);
            bp.TermDetails[0] = leftBptd; bp.TermDetails[1] = rightBptd;
            bpr.TermDetails[0] = rightBptd; bpr.TermDetails[1] = leftBptd;
        }

        if (RR.Frf != 0) RTRelations.UseFrf(cm, bp);
        if (prn is not null)
        {
            ED.I6StorageProperty = prn;
            ValueProperties.SetStoredRelation(cm, prn, bp);
        }
        if (dynamic)
        {
            ExplicitRelations.StoreDynamically(cm, bp);
            ExplicitRelations.StoreDynamically(cm, bpr);
            RTRelations.InitialiserIname(cm, bp);
        }
        RTRelations.MarkAsNeeded(cm, bp);
        const int TestT = BinaryPredicateFamilies.TestAtomTask;
        const int NowT = BinaryPredicateFamilies.NowAtomTrueTask;
        const int NowF = BinaryPredicateFamilies.NowAtomFalseTask;
        if (Wordings.Nonempty(RR.CONW))
        {
            // Complete as a relation-by-routine BP
            bp.RelationFamily = cm.Assertions.ByFunctionBpFamily;
            bpr.RelationFamily = cm.Assertions.ByFunctionBpFamily;
            var Pk = RTRelations.Package(cm, bp);
            var D = cm.Foundation.Memory.Create<ByFunctionBpData>();
            D.ConditionDefnText = RR.CONW;
            D.BpByRoutineIname = Hierarchy.MakeInameIn(cm, RuntimeModule.RelationFnHl, Pk);
            tf[TestT] = Schema(cm, "(%n(*1,*2))", D.BpByRoutineIname);
            bp.FamilySpecific = D;
        }
        else if (RR.Equivalence != 0)
        {
            // Complete as an equivalence-relation BP
            ED.FormOfRelation = AssertionsModule.RelationEquiv;
            var D = cm.Foundation.Memory.Create<EquivalenceBpData>();
            D.EquivalencePartition = null;
            ED.EquivData = D;
            provideprn = true;
            if (KindsBehaviour.IsObject(km, storageKind))
            {
                tf[TestT] = Schema(cm, "(*1.%n == *2.%n)", i6PrnName, i6PrnName);
                tf[NowT] = Schema(cm, "Relation_NowEquiv(*1,%n,*2)", i6PrnName);
                tf[NowF] = Schema(cm, "Relation_NowNEquiv(*1,%n,*2)", i6PrnName);
            }
            else
            {
                tf[TestT] = Schema(cm, "(%k >> *1 . %n == %k >> *2 . %n)",
                    storageKind, i6PrnName, storageKind, i6PrnName);
                tf[NowT] = Schema(cm, "Relation_NowEquivV(*1,*2,%k,%n)", storageKind, i6PrnName);
                tf[NowF] = Schema(cm, "Relation_NowNEquivV(*1,*2,%k,%n)", storageKind, i6PrnName);
            }
            ValueProperties.SetKind(cm, prn, km.KNumber);
        }
        else if (RR.Terms[0].Unique != 0)
        {
            if (RR.Terms[1].Unique != 0)
            {
                if (RR.Symmetric != 0)
                {
                    // Complete as a symmetric one-to-one BP
                    ED.FormOfRelation = AssertionsModule.RelationSymOtoO;
                    provideprn = true;
                    if (KindsBehaviour.IsObject(km, storageKind))
                    {
                        tf[NowT] = Schema(cm, "Relation_NowS1to1(*2,%n,*1)", i6PrnName);
                        tf[NowF] = Schema(cm, "Relation_NowSN1to1(*2,%n,*1)", i6PrnName);
                    }
                    else
                    {
                        tf[NowT] = Schema(cm, "Relation_NowS1to1V(*2,*1,%k,%n)", storageKind, i6PrnName);
                        tf[NowF] = Schema(cm, "Relation_NowSN1to1V(*2,*1,%k,%n)", storageKind, i6PrnName);
                    }
                }
                else
                {
                    // Complete as an asymmetric one-to-one BP
                    ED.FormOfRelation = AssertionsModule.RelationOtoO;
                    provideprn = true;
                    if (KindsBehaviour.IsObject(km, storageKind))
                    {
                        tf[NowT] = Schema(cm, "Relation_Now1to1(*2,%n,*1)", i6PrnName);
                        tf[NowF] = Schema(cm, "Relation_NowN1toV(*2,%n,*1)", i6PrnName);
                    }
                    else
                    {
                        tf[NowT] = Schema(cm, "Relation_Now1to1V(*2,*1,%k,%n)", storageKind, i6PrnName);
                        tf[NowF] = Schema(cm, "Relation_NowN1toVV(*2,*1,%k,%n)", storageKind, i6PrnName);
                    }
                }
            }
            else
            {
                // Complete as a one-to-various BP
                ED.FormOfRelation = AssertionsModule.RelationOtoV;
                provideprn = true;
                if (KindsBehaviour.IsObject(km, storageKind))
                {
                    tf[NowT] = Schema(cm, "*2.%n = *1", i6PrnName);
                    tf[NowF] = Schema(cm, "Relation_NowN1toV(*2,%n,*1)", i6PrnName);
                }
                else
                {
                    tf[NowT] = Schema(cm, "WriteGProperty(%k, *2, %n, *1)", storageKind, i6PrnName);
                    tf[NowF] = Schema(cm, "Relation_NowN1toVV(*2,*1,%k,%n)", storageKind, i6PrnName);
                }
            }
        }
        else
        {
            if (RR.Terms[1].Unique != 0)
            {
                // Complete as a various-to-one BP
                ED.FormOfRelation = AssertionsModule.RelationVtoO;
                provideprn = true;
                if (KindsBehaviour.IsObject(km, storageKind))
                {
                    tf[NowT] = Schema(cm, "*1.%n = *2", i6PrnName);
                    tf[NowF] = Schema(cm, "Relation_NowN1toV(*1,%n,*2)", i6PrnName);
                }
                else
                {
                    tf[NowT] = Schema(cm, "WriteGProperty(%k, *1, %n, *2)", storageKind, i6PrnName);
                    tf[NowF] = Schema(cm, "Relation_NowN1toVV(*1,*2,%k,%n)", storageKind, i6PrnName);
                }
            }
            else if (RR.Symmetric != 0)
            {
                // Complete as a symmetric various-to-various BP
                ED.FormOfRelation = AssertionsModule.RelationSymVtoV;
                tf[TestT] = Schema(cm, "(Relation_TestVtoV(*1,%n,*2,true))", RTRelations.Iname(cm, bp));
                tf[NowT] = Schema(cm, "(Relation_NowVtoV(*1,%n,*2,true))", RTRelations.Iname(cm, bp));
                tf[NowF] = Schema(cm, "(Relation_NowNVtoV(*1,%n,*2,true))", RTRelations.Iname(cm, bp));
            }
            else
            {
                // Complete as an asymmetric various-to-various BP
                ED.FormOfRelation = AssertionsModule.RelationVtoV;
                tf[TestT] = Schema(cm, "(Relation_TestVtoV(*1,%n,*2,false))", RTRelations.Iname(cm, bp));
                tf[NowT] = Schema(cm, "(Relation_NowVtoV(*1,%n,*2,false))", RTRelations.Iname(cm, bp));
                tf[NowF] = Schema(cm, "(Relation_NowNVtoV(*1,%n,*2,false))", RTRelations.Iname(cm, bp));
            }
        }
        if (dynamic)
        {
            if (callingMade)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_RelNotStoredInProperty", 530),
                    "a '(called ...)' name can't be used for this relation",
                    "because of the kinds involved in it. (Names for terms in a relation " +
                    "only work if it's possible to store the relation using properties, " +
                    "but that's impossible here, so Inform uses a different scheme.)");
                return;
            }
            // Override with dynamic allocation schemata
            tf[TestT] = Schema(cm, "(RelationTest(%n,RELS_TEST,*1,*2))", RTRelations.Iname(cm, bp));
            tf[NowT] = Schema(cm, "(RelationTest(%n,RELS_ASSERT_TRUE,*1,*2))", RTRelations.Iname(cm, bp));
            tf[NowF] = Schema(cm, "(RelationTest(%n,RELS_ASSERT_FALSE,*1,*2))", RTRelations.Iname(cm, bp));
            TheHeap.EnsureBasicHeapPresent(cm);
        }
        else
        {
            if (provideprn)
                Assert.TrueAbout(cm, PropositionsAbstract.ToProvideProperty(cm, prn), storageInfs,
                    cm.Knowledge.PrevailingMood);
            // Add in the reducing functions
            if (i6PrnName is not null)
            {
                I6Schema? f0 = null, f1 = null;
                if (RR.Terms[0].Unique != 0)
                {
                    if (RR.Terms[1].Domain is not null)
                        f0 = Schema(cm, "(%k >> *1 . %n)", RR.Terms[1].Domain, i6PrnName);
                }
                else if (RR.Terms[1].Unique != 0)
                {
                    if (RR.Terms[0].Domain is not null)
                        f1 = Schema(cm, "(%k >> *1 . %n)", RR.Terms[0].Domain, i6PrnName);
                }
                if (f0 is not null) BPTerms.SetFunction(ref bp.TermDetails[0], f0);
                if (f1 is not null) BPTerms.SetFunction(ref bp.TermDetails[1], f1);
            }
        }
        if (KindsBehaviour.IsSubkindOfObject(km, RR.Terms[0].Domain) ||
            KindsBehaviour.IsSubkindOfObject(km, RR.Terms[1].Domain))
        {
            var rg = cm.Foundation.Memory.Create<RelationGuard>();
            rg.CheckL = null;
            if (KindsBehaviour.IsSubkindOfObject(km, RR.Terms[0].Domain)) rg.CheckL = RR.Terms[0].Domain;
            rg.CheckR = null;
            if (KindsBehaviour.IsSubkindOfObject(km, RR.Terms[1].Domain)) rg.CheckR = RR.Terms[1].Domain;
            rg.InnerTest = tf[TestT];
            rg.InnerMakeTrue = tf[NowT];
            rg.InnerMakeFalse = tf[NowF];
            rg.Guarding = bp;
            rg.F0 = BPTerms.GetFunction(in bp.TermDetails[0]);
            rg.F1 = BPTerms.GetFunction(in bp.TermDetails[1]);
            rg.GuardF0Iname = null;
            rg.GuardF1Iname = null;
            rg.GuardTestIname = null;
            rg.GuardMakeTrueIname = null;
            rg.GuardMakeFalseIname = null;
            if (rg.F0 is not null)
            {
                var R = RTRelations.Package(cm, bp);
                rg.GuardF0Iname = Hierarchy.MakeInameIn(cm, RuntimeModule.GuardF0FnHl, R);
                BPTerms.SetFunction(ref bp.TermDetails[0], Schema(cm, "(%n(*1))", rg.GuardF0Iname));
            }
            if (rg.F1 is not null)
            {
                var R = RTRelations.Package(cm, bp);
                rg.GuardF1Iname = Hierarchy.MakeInameIn(cm, RuntimeModule.GuardF1FnHl, R);
                BPTerms.SetFunction(ref bp.TermDetails[1], Schema(cm, "(%n(*1))", rg.GuardF1Iname));
            }
            if (tf[TestT] is not null)
            {
                var R = RTRelations.Package(cm, bp);
                rg.GuardTestIname = Hierarchy.MakeInameIn(cm, RuntimeModule.GuardTestFnHl, R);
                tf[TestT] = Schema(cm, "(%n(*1,*2))", rg.GuardTestIname);
            }
            if (tf[NowT] is not null)
            {
                var R = RTRelations.Package(cm, bp);
                rg.GuardMakeTrueIname = Hierarchy.MakeInameIn(cm, RuntimeModule.GuardMakeTrueFnHl, R);
                tf[NowT] = Schema(cm, "(%n(*1,*2))", rg.GuardMakeTrueIname);
            }
            if (tf[NowF] is not null)
            {
                var R = RTRelations.Package(cm, bp);
                rg.GuardMakeFalseIname = Hierarchy.MakeInameIn(cm, RuntimeModule.GuardMakeFalseInameHl, R);
                tf[NowF] = Schema(cm, "(%n(*1,*2))", rg.GuardMakeFalseIname);
            }
            RTRelations.Guard(cm, bp, rg);
        }
        cm.Foundation.LogIf(AssertionsModule.RelationDefinitionsDa, "Defined the binary predicate:\n$2\n", bp);
    }

    public static int CheckFiniteRange(CompilerModule cm, Kind? K)
    {
        var km = cm.Kinds;
        if (KindsBehaviour.IsAnEnumeration(km, K)) return 1;
        if (K is null) return 1; // to recover from earlier problems
        if (KindsBehaviour.IsObject(km, K) || !KindsBehaviour.Definite(km, K))
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_RangeOverlyBroad", 725),
                "relations aren't allowed to range over all 'objects' or all 'values'",
                "as these are too broad. A relation has to be between two kinds of " +
                "object, or kinds of value. So 'Taming relates various people to " +
                "various animals' is fine, because 'people' and 'animals' both mean " +
                "kinds of object, but 'Wanting relates various objects to various " +
                "values' is not allowed.");
        return 0;
    }

    public static void RegisterName(CompilerModule cm, BinaryPredicate? bp, WordAssemblage sourceName)
    {
        var wa = PreformUtilities.Merge(cm.Assertions.Nonterminals.RelationNameFormal, 0, sourceName);
        var AW = cm.Words.WordAssemblages.ToWording(wa);
        Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
            LexiconModule.MiscellaneousMC, Rvalues.FromBinaryPredicate(cm, bp), Task.LanguageOfSyntax(cm));
    }
}
