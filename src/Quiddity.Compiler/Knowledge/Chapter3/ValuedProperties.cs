// Ported from Inform 7, knowledge module: Chapter 3/Valued Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>value_property_data</c>.</summary>
public sealed class ValuePropertyData : Allocated
{
    public Kind? PropertyValueKind;
    public BinaryPredicate? SettingBp;
    public BinaryPredicate? RelationWhoseStateThisStores;
    public ConditionOfSubject? AsConditionOfSubject;
    public int NameCoincidesWithKind;
}

public static partial class ValueProperties
{
    private const string Section = "Chapter 3/Valued Properties.w";

    public static ValuePropertyData? NewValueData(CompilerModule cm, Property? prn)
    {
        var vod = cm.Foundation.Memory.Create<ValuePropertyData>();
        vod.PropertyValueKind = null;
        vod.SettingBp = null;
        vod.NameCoincidesWithKind = 0;
        vod.AsConditionOfSubject = null;
        vod.RelationWhoseStateThisStores = null;
        return vod;
    }

    public static Property? Obtain(CompilerModule cm, Wording W) => Properties.Obtain(cm, W, 1);

    private static void BadKovProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            KnowledgeSigils.P("PM_BadKOVForRelationProperty", Section, 69),
            "that property already exists and contains a kind of value incompatible " +
            "with what we need here",
            "so you will need to give it a different name.");

    public static Property? ObtainWithinKind(CompilerModule cm, Wording W, Kind? K)
    {
        Property? prn;
        if (K is null) K = cm.Kinds.KObject;
        K = KindsK.Weaken(cm.Kinds, K, cm.Kinds.KObject);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.PropertyName, W) != 0)
        {
            prn = (Property?)cm.Words.Nonterminals.MostRecentResultP;
            if (prn!.ValueData is null) { BadKovProblem(cm); return null; }
            var existingKind = prn.ValueData.PropertyValueKind;
            switch (KindsK.Compatible(cm.Kinds, K, existingKind))
            {
                case KindsK.SometimesMatch:
                    if (KindsK.Compatible(cm.Kinds, existingKind, K) != KindsK.AlwaysMatch)
                    {
                        BadKovProblem(cm);
                        return null;
                    }
                    prn.ValueData.PropertyValueKind = K;
                    break;
                case KindsK.NeverMatch:
                    BadKovProblem(cm);
                    return null;
            }
        }
        else
        {
            prn = Properties.Obtain(cm, W, 1);
            prn!.ValueData!.PropertyValueKind = K;
        }
        return prn;
    }

    private static void MakeNamelessIntoInterLevelOnly(CompilerModule cm, Property? prn, Kind? K)
    {
        RTProperties.DontShowInIndex(cm, prn);
        prn!.ValueData!.PropertyValueKind = K;
        prn.ValueData.SettingBp = SettingPropertyRelations.MakeSetNamelessPropertyBP(cm, prn);
        prn.InterLevelOnly = 1;
    }

    public static Property? NewNameless(CompilerModule cm, TextStream? interIdentifier, Kind? K)
    {
        if (K is null) InternalErrorException.Raise("new nameless property without kind", "inform7/knowledge-module/Chapter 3/Valued Properties.w", 90);
        var prn = Properties.Create(cm, Wordings.EmptyWording,
            Hierarchy.CompletionPackage(cm, RuntimeModule.PropertiesHap), null, 0, interIdentifier);
        RTProperties.DontShowInIndex(cm, prn);
        MakeNamelessIntoInterLevelOnly(cm, prn, K);
        return prn;
    }

    public static Property? NewNamelessUsing(CompilerModule cm, Kind? K, PackageRequest? R, InterName? @using)
    {
        if (K is null) InternalErrorException.Raise("new nameless property without kind", "inform7/knowledge-module/Chapter 3/Valued Properties.w", 100);
        var PR = Hierarchy.PackageWithin(cm, RuntimeModule.KindPropertiesHap, R);
        var prn = Properties.Create(cm, Wordings.EmptyWording, PR, @using, 0, InterNames.ToText(@using));
        MakeNamelessIntoInterLevelOnly(cm, prn, K);
        return prn;
    }

    public static void MakeSettingBp(CompilerModule cm, Property? prn, Wording W)
    {
        if (prn is null || prn.EitherOrData is not null) InternalErrorException.Raise("non-value property", "inform7/knowledge-module/Chapter 3/Valued Properties.w", 121);
        var bp = SettingPropertyRelations.FindSetPropertyBP(cm, W);
        if (bp is null) bp = SettingPropertyRelations.MakeSetPropertyBP(cm, W);
        SettingPropertyRelations.FixPropertyBp(cm, bp);
        SettingPropertyRelations.FixPropertyBp(cm, BinaryPredicates.GetReversal(cm.Calculus, bp));
        prn!.ValueData!.SettingBp = bp;
    }

    public static BinaryPredicate? GetSettingBp(CompilerModule cm, Property? prn)
    {
        if (prn is null || prn.EitherOrData is not null) InternalErrorException.Raise("non-value property", "inform7/knowledge-module/Chapter 3/Valued Properties.w", 130);
        return prn!.ValueData!.SettingBp;
    }

    public static Kind? Kind(CompilerModule cm, Property? prn)
    {
        if (prn is null || prn.EitherOrData is not null) return null;
        return prn.ValueData!.PropertyValueKind;
    }

    public static void SetKind(CompilerModule cm, Property? prn, Kind? K)
    {
        if (K is null) InternalErrorException.Raise("tried to set null kind", "inform7/knowledge-module/Chapter 3/Valued Properties.w", 144);
        if (prn is null || prn.EitherOrData is not null) InternalErrorException.Raise("non-value property", "inform7/knowledge-module/Chapter 3/Valued Properties.w", 145);
        if (!KindsBehaviour.Definite(cm.Kinds, K) && RTProperties.CanBeCompiled(cm, prn) != 0)
        {
            PM.QuoteWording(cm.Problems, 1, prn!.Name);
            CoreProblems.QuoteKind(cm, 2, K);
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_PropertyIndefinite", Section, 150));
            if (cm.Syntax.CurrentSentence is not null)
            {
                PM.QuoteSource(cm.Problems, 3, cm.Syntax.CurrentSentence);
                PM.IssueProblemSegment(cm.Problems,
                    "In the sentence %3, I am unable to create the property '%1', because " +
                    "it has too vague a kind ('%2'). I need to know exactly what kind of " +
                    "value goes into each property: for instance, it's not enough to say " +
                    "'A door has a list of values called the access list', because I don't " +
                    "know what the entries in this list would have to be - 'A door has a " +
                    "list of people called the access list' would be better.");
            }
            else
            {
                PM.IssueProblemSegment(cm.Problems,
                    "I am unable to create the property '%1', because it has too vague " +
                    "a kind ('%2'). I need to know exactly what kind of value goes into each " +
                    "property: for instance, it's not enough to say 'A door has a list of " +
                    "values called the access list', because I don't know what the entries " +
                    "in this list would have to be - 'A door has a list of people called the " +
                    "access list' would be better.");
            }
            PM.IssueProblemEnd(cm.Problems);
        }
        prn!.ValueData!.PropertyValueKind = K;
    }

    public static void MakeCoincideWithKind(CompilerModule cm, Property? prn, Kind? K)
    {
        if (prn is null || prn.EitherOrData is not null) InternalErrorException.Raise("non-value property", "inform7/knowledge-module/Chapter 3/Valued Properties.w", 182);
        SetKind(cm, prn, K);
        if (KindsK.Eq(K, cm.Kinds.KGrammaticalGender)) cm.Knowledge.PGrammaticalGender = prn;
        prn!.ValueData!.NameCoincidesWithKind = 1;
        if (Properties.CanNameCoincideWithKind(cm, K) != 0)
            Instances.MakeKindCoincident(cm, K, prn);
    }

    public static int CoincidesWithKind(CompilerModule cm, Property? prn)
    {
        if (prn is null || prn.EitherOrData is not null) InternalErrorException.Raise("non-value property", "inform7/knowledge-module/Chapter 3/Valued Properties.w", 191);
        return prn!.ValueData!.NameCoincidesWithKind;
    }

    public static void SetStoredRelation(CompilerModule cm, Property? prn, BinaryPredicate? bp)
    {
        if (prn is null || prn.EitherOrData is not null) InternalErrorException.Raise("non-value property", "inform7/knowledge-module/Chapter 3/Valued Properties.w", 200);
        prn!.ValueData!.RelationWhoseStateThisStores = bp;
    }

    public static BinaryPredicate? GetStoredRelation(CompilerModule cm, Property? prn)
    {
        if (prn is null || prn.EitherOrData is not null) InternalErrorException.Raise("non-value property", "inform7/knowledge-module/Chapter 3/Valued Properties.w", 205);
        return prn!.ValueData!.RelationWhoseStateThisStores;
    }

    public static void Assert(CompilerModule cm, Property? prn, InferenceSubject? owner, ParseNode? val, int certainty)
    {
        var prop = PropositionsAbstract.ToSetProperty(cm, prn, val);
        Knowledge.Assert.TrueAbout(cm, prop, owner, certainty);
    }
}
