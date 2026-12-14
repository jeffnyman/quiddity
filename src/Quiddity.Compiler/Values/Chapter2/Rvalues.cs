// Ported from Inform 7, values module: Chapter 2/Rvalues.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Values;

public static partial class Rvalues
{
    public static int IsRvalue(CompilerModule cm, ParseNode? pn)
    {
        var metadata = NodeType.GetMetadata(cm.Syntax, Node.GetType(pn));
        if (metadata is not null && metadata.Category == CoreModule.RvalueNcat) return 1;
        return 0;
    }

    // Upstream's CONV_FROM macro.
    private static ParseNode ConvFrom<T>(CompilerModule cm, ObjectAnnotation<T> annot, T? val, Kind? K) where T : class
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.ConstantNt);
        SpecAnnot.KindOfValue.Set(spec, K);
        annot.Set(spec, val);
        return spec;
    }

    // Upstream's CONV_TO macro.
    private static T? ConvTo<T>(ObjectAnnotation<T> annot, ParseNode? spec) where T : class
    {
        if (spec is null) return null;
        return annot.Get(spec);
    }

    public static ParseNode? FromActivity(CompilerModule cm, Activity? val) =>
        ConvFrom(cm, SpecAnnot.ConstantActivity, val, Activities.ToKind(cm, val));

    public static ParseNode? FromBinaryPredicate(CompilerModule cm, BinaryPredicate? val) =>
        ConvFrom(cm, SpecAnnot.ConstantBinaryPredicate, val, KindsOps.BaseConstruction(cm.Kinds, cm.Kinds.ConRelation));

    public static ParseNode? FromConstantPhrase(CompilerModule cm, ConstantPhrase? val) =>
        ConvFrom(cm, SpecAnnot.ConstantConstantPhrase, val, KindsOps.BaseConstruction(cm.Kinds, cm.Kinds.ConPhrase));

    public static ParseNode? FromEquation(CompilerModule cm, Equation? val) =>
        ConvFrom(cm, SpecAnnot.ConstantEquation, val, cm.Kinds.KEquation);

    public static ParseNode? FromNamedRulebookOutcome(CompilerModule cm, NamedRulebookOutcome? val) =>
        ConvFrom(cm, SpecAnnot.ConstantNamedRulebookOutcome, val, cm.Kinds.KRulebookOutcome);

    public static ParseNode? FromProperty(CompilerModule cm, Property? val) =>
        ConvFrom(cm, SpecAnnot.ConstantProperty, val, Properties.ToKind(cm, val));

    public static ParseNode? FromRule(CompilerModule cm, Rule? val) =>
        ConvFrom(cm, SpecAnnot.ConstantRule, val, Rules.ToKind(cm, val));

    public static ParseNode? FromRulebook(CompilerModule cm, Rulebook? val) =>
        ConvFrom(cm, SpecAnnot.ConstantRulebook, val, Rulebooks.ToKind(cm, val));

    public static ParseNode? FromTable(CompilerModule cm, Table? val) =>
        ConvFrom(cm, SpecAnnot.ConstantTable, val, cm.Kinds.KTable);

    public static ParseNode? FromTableColumn(CompilerModule cm, TableColumn? val) =>
        ConvFrom(cm, SpecAnnot.ConstantTableColumn, val, TablesColumns.ToKind(cm, val));

    public static ParseNode? FromUseOption(CompilerModule cm, UseOption? val) =>
        ConvFrom(cm, SpecAnnot.ConstantUseOption, val, cm.Kinds.KUseOption);

    public static ParseNode? FromVerbForm(CompilerModule cm, VerbForm? val)
    {
        if (RTVerbs.VerbFormIsInstance(cm, val) == 0)
            InternalErrorException.Raise("created rvalue for non-instance verb form", "inform7/values-module/Chapter 2/Rvalues.w", 56);
        return ConvFrom(cm, SpecAnnot.ConstantVerbForm, val, cm.Kinds.KVerb);
    }

    public static Activity? ToActivity(CompilerModule cm, ParseNode? spec) => ConvTo(SpecAnnot.ConstantActivity, spec);

    public static BinaryPredicate? ToBinaryPredicate(CompilerModule cm, ParseNode? spec) =>
        ConvTo(SpecAnnot.ConstantBinaryPredicate, spec);

    public static ConstantPhrase? ToConstantPhrase(CompilerModule cm, ParseNode? spec) =>
        ConvTo(SpecAnnot.ConstantConstantPhrase, spec);

    public static Equation? ToEquation(CompilerModule cm, ParseNode? spec) => ConvTo(SpecAnnot.ConstantEquation, spec);

    public static NamedRulebookOutcome? ToNamedRulebookOutcome(CompilerModule cm, ParseNode? spec) =>
        ConvTo(SpecAnnot.ConstantNamedRulebookOutcome, spec);

    public static Property? ToProperty(CompilerModule cm, ParseNode? spec) => ConvTo(SpecAnnot.ConstantProperty, spec);

    public static Rule? ToRule(CompilerModule cm, ParseNode? spec) => ConvTo(SpecAnnot.ConstantRule, spec);

    public static int ToResponseMarker(CompilerModule cm, ParseNode? spec)
    {
        if (IsCONSTANTOfKind(cm, spec, cm.Kinds.KResponse) != 0)
        {
            var SW = Node.GetText(spec);
            if (Wordings.Length(SW) >= 2 &&
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.ResponseLetter,
                    Wordings.OneWord(Wordings.LastWn(SW) - 1)) != 0)
                return cm.Words.Nonterminals.MostRecentResult;
        }
        return -1;
    }

    public static Rulebook? ToRulebook(CompilerModule cm, ParseNode? spec) => ConvTo(SpecAnnot.ConstantRulebook, spec);

    public static Table? ToTable(CompilerModule cm, ParseNode? spec) => ConvTo(SpecAnnot.ConstantTable, spec);

    public static TableColumn? ToTableColumn(CompilerModule cm, ParseNode? spec) =>
        ConvTo(SpecAnnot.ConstantTableColumn, spec);

    public static UseOption? ToUseOption(CompilerModule cm, ParseNode? spec) => ConvTo(SpecAnnot.ConstantUseOption, spec);

    public static VerbForm? ToVerbForm(CompilerModule cm, ParseNode? spec) => ConvTo(SpecAnnot.ConstantVerbForm, spec);

    public static ParseNode? FromInstance(CompilerModule cm, Instance? I)
    {
        var val = Node.New(cm.Syntax, SpecAnnot.ConstantNt);
        SpecAnnot.KindOfValue.Set(val, Instances.ToKind(cm, I));
        SpecAnnot.ConstantInstance.Set(val, I);
        Annotations.WriteInt(val, CoreModule.ConstantEnumerationAnnot, Instances.GetNumericalValue(cm, I));
        Node.SetText(val, Instances.GetName(cm, I, 0));
        return val;
    }

    public static Instance? ToInstance(CompilerModule cm, ParseNode? spec) => ConvTo(SpecAnnot.ConstantInstance, spec);

    public static int IsObject(CompilerModule cm, ParseNode? spec)
    {
        if (Node.Is(spec, SpecAnnot.ConstantNt) &&
            KindsBehaviour.IsObject(cm.Kinds, SpecAnnot.KindOfValue.Get(spec)))
            return 1;
        return 0;
    }

    public static Instance? ToObjectInstance(CompilerModule cm, ParseNode? spec)
    {
        if (IsObject(cm, spec) != 0) return ToInstance(cm, spec);
        return null;
    }

    public static ParseNode? NewSelfObjectConstant(CompilerModule cm)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.ConstantNt);
        SpecAnnot.KindOfValue.Set(spec, cm.Kinds.KObject);
        Annotations.WriteInt(spec, CoreModule.SelfObjectAnnot, 1);
        return spec;
    }

    public static ParseNode? NewNothingObjectConstant(CompilerModule cm)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.ConstantNt);
        SpecAnnot.KindOfValue.Set(spec, cm.Kinds.KObject);
        Annotations.WriteInt(spec, CoreModule.NothingObjectAnnot, 1);
        return spec;
    }

    public static int IsNothingObjectConstant(CompilerModule cm, ParseNode? spec)
    {
        if (Annotations.ReadInt(spec, CoreModule.NothingObjectAnnot) != 0) return 1;
        return 0;
    }

    public static int IsSelfObjectConstant(CompilerModule cm, ParseNode? spec)
    {
        if (Annotations.ReadInt(spec, CoreModule.SelfObjectAnnot) != 0) return 1;
        return 0;
    }

    private static ParseNode NewLiteral(CompilerModule cm, Kind? K, int value, Wording W)
    {
        var spec = Node.NewWithWords(cm.Syntax, SpecAnnot.ConstantNt, W);
        SpecAnnot.KindOfValue.Set(spec, K);
        Annotations.WriteInt(spec, CoreModule.ExplicitLiteralAnnot, 1);
        Annotations.WriteInt(spec, CoreModule.ConstantNumberAnnot, value);
        return spec;
    }

    public static ParseNode? FromEncodedNotation(CompilerModule cm, Kind? K, int encodedValue, Wording W) =>
        NewLiteral(cm, K, encodedValue, W);

    public static int ToEncodedNotation(CompilerModule cm, ParseNode? spec)
    {
        if (Annotations.ReadInt(spec, CoreModule.ExplicitLiteralAnnot) != 0)
            return Annotations.ReadInt(spec, CoreModule.ConstantNumberAnnot);
        return 0;
    }

    public static ParseNode? FromInt(CompilerModule cm, int n, Wording W) => NewLiteral(cm, cm.Kinds.KNumber, n, W);

    public static int ToInt(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) return 0;
        if (Annotations.ReadInt(spec, CoreModule.ExplicitLiteralAnnot) != 0)
            return Annotations.ReadInt(spec, CoreModule.ConstantNumberAnnot);
        return 0;
    }

    public static ParseNode? FromIEEE754(CompilerModule cm, uint n, Wording W) =>
        NewLiteral(cm, cm.Kinds.KRealNumber, unchecked((int)n), W);

    public static uint ToIEEE754(CompilerModule cm, ParseNode? spec)
    {
        if (IsCONSTANTOfKind(cm, spec, cm.Kinds.KRealNumber) != 0)
            return unchecked((uint)Annotations.ReadInt(spec, CoreModule.ConstantNumberAnnot));
        return 0x7F800001;
    }

    public static ParseNode? FromBoolean(CompilerModule cm, int flag, Wording W) =>
        NewLiteral(cm, cm.Kinds.KTruthState, flag, W);

    public static int ToBoolean(CompilerModule cm, ParseNode? spec)
    {
        if (IsCONSTANTOfKind(cm, spec, cm.Kinds.KTruthState) != 0)
            return Annotations.ReadInt(spec, CoreModule.ConstantNumberAnnot);
        return 0;
    }

    public static ParseNode? FromUnicode(CompilerModule cm, int codePoint, Wording W) =>
        NewLiteral(cm, cm.Kinds.KUnicodeCharacter, codePoint, W);

    public static int ToUnicodePoint(CompilerModule cm, ParseNode? spec)
    {
        if (IsCONSTANTOfKind(cm, spec, cm.Kinds.KUnicodeCharacter) != 0)
            return Annotations.ReadInt(spec, CoreModule.ConstantNumberAnnot);
        return 0;
    }

    public static ParseNode? FromVersion(CompilerModule cm, SemanticVersionNumber V, Wording W)
    {
        var H = new SemanticVersionNumberHolder { Version = V };
        var spec = Node.NewWithWords(cm.Syntax, SpecAnnot.ConstantNt, W);
        SpecAnnot.ConstantVersionNumber.Set(spec, H);
        SpecAnnot.KindOfValue.Set(spec, cm.Kinds.KVersionNumber);
        return spec;
    }

    public static SemanticVersionNumber ToVersion(CompilerModule cm, ParseNode? spec)
    {
        if (IsCONSTANTOfKind(cm, spec, cm.Kinds.KVersionNumber) != 0)
        {
            var H = SpecAnnot.ConstantVersionNumber.Get(spec);
            return H!.Version;
        }
        return VersionNumbers.Null();
    }

    public static ParseNode? FromTime(CompilerModule cm, int minutesSinceMidnight, Wording W) =>
        NewLiteral(cm, TimesOfDay.Kind(cm), minutesSinceMidnight, W);

    public static ParseNode? FromTimePeriod(CompilerModule cm, int minutes, Wording W) =>
        NewLiteral(cm, TimesOfDay.TimePeriod(cm), minutes, W);

    public static int ToTime(CompilerModule cm, ParseNode? spec)
    {
        if (IsCONSTANTOfKind(cm, spec, TimesOfDay.Kind(cm)) != 0)
            return Annotations.ReadInt(spec, CoreModule.ConstantNumberAnnot);
        return 0;
    }

    public static int ToTimePeriod(CompilerModule cm, ParseNode? spec)
    {
        if (IsCONSTANTOfKind(cm, spec, TimesOfDay.TimePeriod(cm)) != 0)
            return Annotations.ReadInt(spec, CoreModule.ConstantNumberAnnot);
        return 0;
    }

    public static ParseNode? FromWordingOfList(CompilerModule cm, Kind? K, Wording W)
    {
        var spec = Node.NewWithWords(cm.Syntax, SpecAnnot.ConstantNt, W);
        SpecAnnot.KindOfValue.Set(spec, K);
        return spec;
    }

    public static ParseNode? FromWording(CompilerModule cm, Wording W)
    {
        var spec = Node.NewWithWords(cm.Syntax, SpecAnnot.ConstantNt, W);
        SpecAnnot.KindOfValue.Set(spec, cm.Kinds.KText);
        return spec;
    }

    public static ParseNode? FromUnescapedWording(CompilerModule cm, Wording W)
    {
        var spec = FromWording(cm, W);
        Annotations.WriteInt(spec, CoreModule.TextUnescapedAnnot, 1);
        return spec;
    }

    public static ParseNode? FromIname(CompilerModule cm, InterName? I)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.ConstantNt);
        SpecAnnot.KindOfValue.Set(spec, cm.Kinds.KText);
        Annotations.WriteInt(spec, CoreModule.ExplicitLiteralAnnot, 1);
        SpecAnnot.ExplicitIname.Set(spec, I);
        return spec;
    }

    public static ParseNode? FromPair(CompilerModule cm, ParseNode? X, ParseNode? Y)
    {
        X ??= Specifications.NewUNKNOWN(cm, Wordings.EmptyWording);
        Y ??= Specifications.NewUNKNOWN(cm, Wordings.EmptyWording);
        var kX = Specifications.ToTrueKindDisambiguated(cm, X);
        var kY = Specifications.ToTrueKindDisambiguated(cm, Y);
        var K = KindsOps.PairKind(cm.Kinds, kX, kY);
        var spec = Node.New(cm.Syntax, SpecAnnot.ConstantNt);
        SpecAnnot.KindOfValue.Set(spec, K);
        spec.Down = X;
        spec.Down!.Next = Y;
        return spec;
    }

    public static void ToPair(CompilerModule cm, ParseNode? pair, ref ParseNode? X, ref ParseNode? Y)
    {
        X = pair!.Down;
        Y = pair.Down!.Next;
    }

    public static ParseNode? ConstantDescription(CompilerModule cm, PcalcProp? prop, Wording W)
    {
        var con = Node.NewWithWords(cm.Syntax, SpecAnnot.ConstantNt, W);
        SpecAnnot.KindOfValue.Set(con, KindsOps.UnaryCon(cm.Kinds, cm.Kinds.ConDescription!, cm.Kinds.KObject));
        SetConstantDescriptionProposition(cm, con, prop);
        return con;
    }

    public static void SetConstantDescriptionProposition(CompilerModule cm, ParseNode? spec, PcalcProp? prop)
    {
        if (IsCONSTANTConstruction(cm, spec, cm.Kinds.ConDescription) != 0)
        {
            SpecAnnot.Proposition.Set(spec!, prop);
            SpecAnnot.KindOfValue.Set(spec!, KindsOps.UnaryCon(cm.Kinds, cm.Kinds.ConDescription!,
                Binding.InferKindOfVariable0(cm.Calculus, prop)));
        }
        else InternalErrorException.Raise("set constant description proposition wrongly", "inform7/values-module/Chapter 2/Rvalues.w", 393);
    }

    public static int IsCONSTANTConstruction(CompilerModule cm, ParseNode? spec, KindConstructor? con)
    {
        if (Node.Is(spec, SpecAnnot.ConstantNt) &&
            KindsOps.GetConstruct(SpecAnnot.KindOfValue.Get(spec)) == con)
            return 1;
        return 0;
    }

    public static int IsCONSTANTOfKind(CompilerModule cm, ParseNode? spec, Kind? K)
    {
        if (Node.Is(spec, SpecAnnot.ConstantNt) &&
            KindsOps.Eq(SpecAnnot.KindOfValue.Get(spec), K))
            return 1;
        return 0;
    }

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2)
    {
        if (!Node.Is(spec1, SpecAnnot.ConstantNt)) return 0;
        if (!Node.Is(spec2, SpecAnnot.ConstantNt)) return 0;
        var km = cm.Kinds;
        var K1 = SpecAnnot.KindOfValue.Get(spec1);
        var K2 = SpecAnnot.KindOfValue.Get(spec2);
        if (!KindsOps.ConformsTo(km, K1, K2) && !KindsOps.ConformsTo(km, K2, K1)) return 0;
        if (KindsOps.Eq(K1, km.KText))
        {
            if (cm.Words.Wordings.MatchPerhapsQuoted(Node.GetText(spec1), Node.GetText(spec2))) return 1;
            return 0;
        }
        switch (KindsBehaviour.GetConstantCompilationMethod(K1))
        {
            case KindConstructors.LiteralCcm:
                if (ToEncodedNotation(cm, spec1) == ToEncodedNotation(cm, spec2)) return 1;
                return 0;
            case KindConstructors.NamedConstantCcm:
                {
                    var I1 = ToInstance(cm, spec1);
                    var I2 = ToInstance(cm, spec2);
                    if (I1 == I2) return 1;
                    return 0;
                }
            case KindConstructors.SpecialCcm:
                {
                    var con = KindsOps.GetConstruct(K1);
                    if (con == km.ConActivity) return Same(ToActivity(cm, spec1), ToActivity(cm, spec2));
                    if (KindsOps.ConformsTo(km, K1, km.KObject))
                        return Same(ToObjectInstance(cm, spec1), ToObjectInstance(cm, spec2));
                    if (con == km.ConPhrase) return Same(ToConstantPhrase(cm, spec1), ToConstantPhrase(cm, spec2));
                    if (con == km.ConProperty) return Same(ToProperty(cm, spec1), ToProperty(cm, spec2));
                    if (con == km.ConRule) return Same(ToRule(cm, spec1), ToRule(cm, spec2));
                    if (con == km.ConRulebook) return Same(ToRulebook(cm, spec1), ToRulebook(cm, spec2));
                    if (con == km.ConTableColumn) return Same(ToTableColumn(cm, spec1), ToTableColumn(cm, spec2));
                    if (KindsOps.Eq(K1, km.KEquation)) return Same(ToEquation(cm, spec1), ToEquation(cm, spec2));
                    if (con == km.ConRelation)
                        return Same(ToBinaryPredicate(cm, spec1), ToBinaryPredicate(cm, spec2));
                    if (KindsOps.Eq(K1, km.KRulebookOutcome))
                        return Same(ToNamedRulebookOutcome(cm, spec1), ToNamedRulebookOutcome(cm, spec2));
                    if (KindsOps.Eq(K1, km.KTable)) return Same(ToTable(cm, spec1), ToTable(cm, spec2));
                    if (KindsOps.Eq(K1, km.KUseOption)) return Same(ToUseOption(cm, spec1), ToUseOption(cm, spec2));
                    var rv = NotApplicable;
                    PluginCalls.CompareConstant(cm, spec1, spec2, ref rv);
                    if (rv != NotApplicable) return rv;
                    break;
                }
        }
        return 0;
    }

    private const int NotApplicable = 2;

    private static int Same(object? x1, object? x2) => ReferenceEquals(x1, x2) ? 1 : 0;

    public static void WriteOutInEnglish(CompilerModule cm, TextStream? OUT, ParseNode? spec)
    {
        var f = cm.Foundation;
        switch (Node.GetType(spec))
        {
            case SpecAnnot.PhraseToDecideValueNt:
                {
                    var dtr = Specifications.ToKind(cm, spec);
                    if (dtr is null) f.WriteTo(OUT, "a phrase");
                    else
                    {
                        f.WriteTo(OUT, "an instruction to work out ");
                        KindsTextual.WriteArticled(cm.Kinds, OUT, dtr);
                    }
                    break;
                }
            case SpecAnnot.ConstantNt:
                {
                    var W = Node.GetText(spec);
                    if (IsCONSTANTConstruction(cm, spec, cm.Kinds.ConProperty) != 0)
                    {
                        if (Wordings.Nonempty(W)) f.WriteTo(OUT, "%+W", W);
                        else f.WriteTo(OUT, "the name of a property");
                        return;
                    }
                    if (Wordings.Nonempty(W)) f.WriteTo(OUT, "%+W", W);
                    else
                    {
                        f.WriteTo(OUT, "a nameless ");
                        var dtr = Specifications.ToKind(cm, spec);
                        KindsTextual.Write(cm.Kinds, OUT, dtr);
                    }
                    break;
                }
        }
    }

    public static Kind? ToKind(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) InternalErrorException.Raise("Rvalues__to_kind on NULL", "inform7/values-module/Chapter 2/Rvalues.w", 527);
        var km = cm.Kinds;
        switch (Node.GetType(spec))
        {
            case SpecAnnot.ConstantNt:
                if (IsObject(cm, spec) != 0)
                {
                    // Work out the kind for a constant object
                    if (Annotations.ReadInt(spec, CoreModule.SelfObjectAnnot) != 0) return km.KObject;
                    else if (Annotations.ReadInt(spec, CoreModule.NothingObjectAnnot) != 0) return km.KObject;
                    else
                    {
                        var I = ToInstance(cm, spec);
                        if (I is not null) return Instances.ToKind(cm, I);
                    }
                }
                if (IsCONSTANTConstruction(cm, spec, km.ConRelation) != 0)
                {
                    var bp = ToBinaryPredicate(cm, spec);
                    return BinaryPredicates.Kind(cm.Calculus, bp!);
                }
                if (IsCONSTANTConstruction(cm, spec, km.ConProperty) != 0)
                {
                    var prn = ToProperty(cm, spec);
                    if (prn!.EitherOrData is not null) return KindsOps.UnaryCon(km, km.ConProperty!, km.KTruthState);
                    return KindsOps.UnaryCon(km, km.ConProperty!, ValueProperties.Kind(cm, prn));
                }
                if (IsCONSTANTConstruction(cm, spec, km.ConPhrase) != 0)
                    return ToPhraseFamily.Kind(cm, ToConstantPhrase(cm, spec));
                if (IsCONSTANTConstruction(cm, spec, km.ConListOf) != 0)
                    return Lists.KindOfListAt(cm, Node.GetText(spec));
                if (IsCONSTANTConstruction(cm, spec, km.ConTableColumn) != 0)
                    return KindsOps.UnaryCon(km, km.ConTableColumn!,
                        TablesColumns.GetKind(cm, ToTableColumn(cm, spec)));
                return SpecAnnot.KindOfValue.Get(spec);
            case SpecAnnot.PhraseToDecideValueNt:
                {
                    var decidingInv = spec!.Down!.Down;
                    if (decidingInv is not null)
                    {
                        var idb = SpecAnnot.PhraseInvoked.Get(decidingInv);
                        if (idb is not null &&
                            IDTypeData.GetMor(cm, idb.TypeData) == AssertionsModule.DecidesValueMor)
                        {
                            if (IDTypeData.ReturnDecidedDimensionally(cm, idb.TypeData) != 0)
                            {
                                if (SpecAnnot.KindResulting.Get(decidingInv) is not null)
                                    return SpecAnnot.KindResulting.Get(decidingInv);
                                return km.KValue;
                            }
                            else
                            {
                                if (SpecAnnot.KindResulting.Get(decidingInv) is not null)
                                    return SpecAnnot.KindResulting.Get(decidingInv);
                                var K = IDTypeData.GetReturnKind(cm, idb.TypeData);
                                if (!KindsBehaviour.Definite(km, K)) return km.KValue;
                                return K;
                            }
                        }
                    }
                    return null;
                }
        }
        InternalErrorException.Raise("unknown evaluating VALUE type", "inform7/values-module/Chapter 2/Rvalues.w", 546);
        return null;
    }
}
