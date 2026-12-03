// Ported from Inform 7, knowledge module: Chapter 3/Setting Property Relation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>property_setting_bp_data</c>.</summary>
public sealed class PropertySettingBpData : Allocated
{
    public Wording PropertyPendingText;
    public Property? SetProperty;
}

public sealed partial class KnowledgeModule
{
    public BpFamily? PropertySettingBpFamily; // property_setting_bp_family
}

public sealed partial class KnowledgeNonterminals
{
    private int RelationPropertyNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_RelationWithEitherOrProperty", "Chapter 3/Setting Property Relation.w", 127),
                    "verbs can only set properties with values",
                    "not either/or properties like this one.");
                x = 0;
                break;
            case 1: x = 1; xp = rp[1]; break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_RelationWithBadProperty", "Chapter 3/Setting Property Relation.w", 134),
                    "that doesn't seem to be a property",
                    "perhaps because you haven't defined it yet?");
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class SettingPropertyRelations
{
    private const string Section = "Chapter 3/Setting Property Relation.w";

    public static void Start(CompilerModule cm)
    {
        var f = BinaryPredicateFamilies.New(cm.Calculus);
        cm.Knowledge.PropertySettingBpFamily = f;
        f.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => Stock(cm, self, n)));
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, terms, kot, kr, tck) => Typecheck(cm, self, bp, terms, kot, kr, tck)));
        f.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, s0, sp0, s1, sp1) => Assert(cm, self, bp, (InferenceSubject?)s0, sp0, (InferenceSubject?)s1, sp1)));
        f.Methods.Add(BinaryPredicateFamilies.SchemaBpfMtid,
            (BpfSchema)((self, task, bp, asch) => Schema(cm, self, task, bp, asch)));
    }

    public static int BpSetsAProperty(CompilerModule cm, BinaryPredicate? bp) =>
        bp!.RelationFamily == cm.Knowledge.PropertySettingBpFamily ? 1 : 0;

    public static void Stock(CompilerModule cm, BpFamily? self, int n)
    {
        if (n == 2)
        {
            foreach (var bp in cm.Foundation.Memory.LoopOver<BinaryPredicate>())
                if (bp.RelationFamily == cm.Knowledge.PropertySettingBpFamily)
                {
                    var PSD = (PropertySettingBpData)bp.FamilySpecific!;
                    if (Wordings.Nonempty(PSD.PropertyPendingText))
                        FixPropertyBp(cm, bp);
                }
        }
    }

    public static BinaryPredicate? MakeSetPropertyBP(CompilerModule cm, Wording W)
    {
        var bp = BinaryPredicates.MakePair(cm.Calculus, cm.Knowledge.PropertySettingBpFamily!,
            BPTerms.New(KindSubjects.FromKind(cm, cm.Kinds.KObject)),
            BPTerms.New(null),
            Str.Literal("set-property"), null, null, null, WordAssemblages.Lit0());
        var PSD = cm.Foundation.Memory.Create<PropertySettingBpData>();
        PSD.PropertyPendingText = W;
        bp.FamilySpecific = PSD;
        bp.Reversal!.FamilySpecific = PSD;
        return bp;
    }

    public static BinaryPredicate? FindSetPropertyBP(CompilerModule cm, Wording W)
    {
        foreach (var bp in cm.Foundation.Memory.LoopOver<BinaryPredicate>())
            if (bp.RelationFamily == cm.Knowledge.PropertySettingBpFamily)
                if (bp.RightWayRound)
                {
                    var PSD = (PropertySettingBpData)bp.FamilySpecific!;
                    if (cm.Words.Wordings.Match(W, PSD.PropertyPendingText))
                        return bp;
                }
        return null;
    }

    public static void FixPropertyBp(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp!.RelationFamily == cm.Knowledge.PropertySettingBpFamily)
        {
            var PSD = (PropertySettingBpData)bp.FamilySpecific!;
            var W = PSD.PropertyPendingText;
            if (Wordings.Nonempty(W))
            {
                PSD.PropertyPendingText = Wordings.EmptyWording;
                cm.Syntax.CurrentSentence = bp.BpCreatedAt;
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.RelationPropertyName, W);
                if (cm.Words.Nonterminals.MostRecentResult == 0) return; // a problem was issued
                var prn = (Property?)cm.Words.Nonterminals.MostRecentResultP;
                PSD.SetProperty = prn;
                if (bp.RightWayRound)
                    SetPropertyBPSchemas(cm, bp, prn);
                else
                    SetPropertyBPSchemas(cm, bp.Reversal, prn);
            }
        }
    }

    public static BinaryPredicate? MakeSetNamelessPropertyBP(CompilerModule cm, Property? prn)
    {
        var bp = MakeSetPropertyBP(cm, Wordings.EmptyWording)!;
        var PSD = (PropertySettingBpData)bp.FamilySpecific!;
        PSD.SetProperty = prn;
        SetPropertyBPSchemas(cm, bp, prn);
        return bp;
    }

    public static void SetPropertyBPSchemas(CompilerModule cm, BinaryPredicate? bp, Property? prn)
    {
        if (KindsBehaviour.UsesBlockValues(cm.Kinds, ValueProperties.Kind(cm, prn)))
        {
            bp!.TaskFunctions[BinaryPredicateFamilies.TestAtomTask] =
                Schemas.New(cm.Calculus, "ComparePV(*1.%n, *2) == 0", RTProperties.Iname(cm, prn));
            bp.TaskFunctions[BinaryPredicateFamilies.NowAtomTrueTask] =
                Schemas.New(cm.Calculus, "CopyPV(*1.%n, *2)", RTProperties.Iname(cm, prn));
        }
        else
        {
            bp!.TaskFunctions[BinaryPredicateFamilies.TestAtomTask] =
                Schemas.New(cm.Calculus, "*1.%n == *2", RTProperties.Iname(cm, prn));
            bp.TaskFunctions[BinaryPredicateFamilies.NowAtomTrueTask] =
                Schemas.New(cm.Calculus, "*1.%n = *2", RTProperties.Iname(cm, prn));
        }
        BPTerms.SetDomain(cm.Calculus, ref bp.TermDetails[1], ValueProperties.Kind(cm, prn));
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms, Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck)
    {
        var PSD = (PropertySettingBpData)bp!.FamilySpecific!;
        var prn = PSD.SetProperty;
        var valKind = ValueProperties.Kind(cm, prn);
        // Require the value to be type-safe for storage in the property
        {
            var safe = false;
            var compatible = KindsK.Compatible(cm.Kinds, kindsOfTerms[1], valKind);
            if (compatible == KindsK.AlwaysMatch) safe = true;
            if (compatible == KindsK.SometimesMatch)
            {
                if (!KindsBehaviour.IsObject(cm.Kinds, valKind)) safe = true;
                if (KindsK.Eq(valKind, cm.If.KDirection) ||
                    KindsK.Eq(valKind, cm.If.KRoom) ||
                    KindsK.Eq(valKind, cm.If.KContainer) ||
                    KindsK.Eq(valKind, cm.If.KSupporter)) safe = true;
            }
            if (!safe)
            {
                var K1 = kindsOfTerms[1];
                var K2 = valKind;
                cm.Foundation.Log("Property value given as %u not %u\n", K1, K2);
                CoreProblems.QuoteKind(cm, 4, K1);
                CoreProblems.QuoteKind(cm, 5, K2);
                if (KindsK.GetConstruct(K1) == cm.Kinds.ConProperty)
                    CoreStandardProblems.TcpProblem(cm, KnowledgeSigils.P("PM_PropertiesEquated", Section, 232), tck,
                        "that seems to say that two different properties are the same - " +
                        "like saying 'The indefinite article is the printed name': that " +
                        "might be true for some things, some of the time, but it makes no " +
                        "sense in a general statement like this one.");
                else if (prn is null)
                    CoreStandardProblems.TcpProblem(cm, KnowledgeSigils.P("PM_UnknownPropertyType", Section, 238), tck,
                        "that tries to set the value of an unknown property to %4.");
                else
                {
                    CoreProblems.QuoteProperty(cm, 6, prn);
                    string msg;
                    if ((KindsK.Eq(K1, cm.Values.KTime) && KindsK.Eq(K2, cm.Values.KTimePeriod)) ||
                        (KindsK.Eq(K2, cm.Values.KTime) && KindsK.Eq(K1, cm.Values.KTimePeriod)))
                        msg = "that tries to set the value of the '%6' property to %4 - which " +
                            "must be wrong because this property has to be %5. Note that " +
                            "'time period', introduced in Inform in 2024, holds values like " +
                            "'10 minutes', and is not the same kind as 'time', which is for " +
                            "times of day like '6:12 PM'. (Before 2024, the same kind was " +
                            "used for both.)";
                    else
                        msg = "that tries to set the value of the '%6' property to %4 - which " +
                            "must be wrong because this property has to be %5.";
                    CoreStandardProblems.TcpProblem(cm, KnowledgeSigils.P("PM_PropertyType", Section, 254), tck, msg);
                }
                return KindsK.NeverMatch;
            }
        }
        // Require the subject to be able to have properties
        if (KindSubjects.HasProperties(cm, kindsOfTerms[0]) == 0)
        {
            cm.Foundation.Log("Property value for impossible domain %u\n", kindsOfTerms[0]);
            CoreProblems.QuoteKind(cm, 4, kindsOfTerms[0]);
            CoreProblems.QuoteProperty(cm, 5, prn);
            CoreStandardProblems.TcpProblem(cm, KnowledgeSigils.P("BelievedImpossible", Section, 264), tck,
                "that tries to set the property '%5' for %4. Values of that kind " +
                "are not allowed to have properties. (Some kinds of value are, " +
                "some aren't - see the Kinds index for details. It's a matter " +
                "of what is practical in terms of how much memory is needed.)");
            return KindsK.NeverMatch;
        }
        return KindsK.AlwaysMatch;
    }

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1)
    {
        var PSD = (PropertySettingBpData)bp!.FamilySpecific!;
        PropertyInferences.Draw(cm, infs0, PSD.SetProperty, spec1);
        return 1;
    }

    public static int Schema(CompilerModule cm, BpFamily? self, int task, BinaryPredicate? bp, AnnotatedI6Schema? asch)
    {
        var PSD = (PropertySettingBpData)bp!.FamilySpecific!;
        var prn = PSD.SetProperty;
        switch (task)
        {
            case BinaryPredicateFamilies.TestAtomTask: return RTProperties.TestPropertyValueSchema(cm, asch, prn);
            case BinaryPredicateFamilies.NowAtomFalseTask: break;
            case BinaryPredicateFamilies.NowAtomTrueTask: return RTProperties.SetPropertyValueSchema(cm, asch, prn);
        }
        return 0;
    }
}
