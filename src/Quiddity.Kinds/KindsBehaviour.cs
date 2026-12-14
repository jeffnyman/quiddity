// Ported from Inform 7, kinds module: Chapter 2/Using Kinds.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>The characteristics of different kinds, enabling them to be used in practice (upstream's <c>Kinds::Behaviour::</c>).</summary>
public static class KindsBehaviour
{
    // ------------------------------------------------------------------------
    // Names of kinds

    public static Wording GetName(KindsModule m, Kind? k, bool pluralForm) =>
        k is null ? Wordings.EmptyWording : KindConstructors.GetName(m, k.Construct, pluralForm);

    public static Wording GetNameInPlay(KindsModule m, Kind? k, bool pluralForm, object? nl) =>
        k is null ? Wordings.EmptyWording : KindConstructors.GetNameInPlay(m, k.Construct, pluralForm, nl);

    public static Noun? GetNoun(Kind? k) => k?.Construct.DtTag;

    public static int GetRangeNumber(Kind? k) => k is null ? 0 : k.Construct.ClassNumber;

    public static void SetRangeNumber(Kind? k, int r)
    {
        if (k is null) return;
        k.Construct.ClassNumber = r;
    }

    // ------------------------------------------------------------------------
    // Being an object

    public static bool IsObject(KindsModule m, Kind? k) =>
        Kinds.ConformsTo(m, k, m.KObject) && !Kinds.Eq(k, m.KNil) && !Kinds.Eq(k, m.KVoid);

    public static bool IsSubkindOfObject(KindsModule m, Kind? k) =>
        Kinds.ConformsTo(m, k, m.KObject) && !Kinds.Eq(k, m.KObject) &&
        !Kinds.Eq(k, m.KNil) && !Kinds.Eq(k, m.KVoid);

    public static bool IsObjectOfKind(KindsModule m, Kind? k, Kind? l) =>
        Kinds.ConformsTo(m, k, m.KObject) && Kinds.ConformsTo(m, k, l) &&
        !Kinds.Eq(k, m.KNil) && !Kinds.Eq(k, m.KVoid);

    // ------------------------------------------------------------------------
    // Definiteness

    /// <summary>Whether a kind is a kind of kind, like "arithmetic value".</summary>
    public static bool IsKindOfKind(Kind? k) => k is not null && k.Construct.Group == KindConstructors.ProtocolGrp;

    /// <summary>Whether a kind is definite: neither a kind of kind, nor a variable, nor made from something indefinite.</summary>
    public static bool Definite(KindsModule m, Kind? k)
    {
        if (k is null) return true;
        if (!KindConstructors.IsDefinite(m, k.Construct)) return false;
        var arity = KindConstructors.Arity(k.Construct);
        for (var i = 0; i < arity; i++)
            if (!Definite(m, k.KcArgs[i]))
                return false;
        return true;
    }

    public static bool Semidefinite(KindsModule m, Kind? k)
    {
        if (k is null) return true;
        if (k.Construct == m.ConKindVariable) return true;
        if (k.Construct == m.ConNil) return false;
        if (!KindConstructors.IsDefinite(m, k.Construct)) return false;
        var arity = KindConstructors.Arity(k.Construct);
        if (k.Construct == m.ConTupleEntry && Kinds.Eq(k.KcArgs[1], m.KVoid)) arity = 1;
        if (k.Construct == m.ConPhrase || k.Construct == m.ConActivity ||
            k.Construct == m.ConRulebook || k.Construct == m.ConRule)
        {
            for (var i = 0; i < arity; i++)
                if (!Kinds.Eq(k.KcArgs[i], m.KNil) && !Semidefinite(m, k.KcArgs[i]))
                    return false;
        }
        else
        {
            for (var i = 0; i < arity; i++)
                if (!Semidefinite(m, k.KcArgs[i]))
                    return false;
        }
        return true;
    }

    public static bool InvolvesVar(KindsModule m, Kind? k, int v)
    {
        if (k is null) return false;
        if (k.Construct == m.ConKindVariable && v == k.KindVariableNumber)
            return true;
        var arity = KindConstructors.Arity(k.Construct);
        for (var i = 0; i < arity; i++)
            if (InvolvesVar(m, k.KcArgs[i], v))
                return true;
        return false;
    }

    // ------------------------------------------------------------------------
    // (A) How this came into being

    /// <summary>Whether a kind was made by a Neptune file rather than in source text.</summary>
    public static bool IsBuiltIn(Kind? k) => k is not null && k.Construct.WhereDefinedInSourceText is null;

    public static ParseNode? GetCreatingSentence(Kind? k) => k?.Construct.WhereDefinedInSourceText;

    public static bool IsUncertainlyDefined(Kind? k) => k is not null && k.Construct.IsIncompletelyDefined != 0;

    public static bool IsAnEnumeration(KindsModule m, Kind? k) =>
        k is not null && KindConstructors.IsAnEnumeration(m, k.Construct);

    /// <summary>Converts a kind to a unit: true if it was already one or now is, false if it is now too late.</summary>
    public static bool ConvertToUnit(KindsModule m, Kind? k) =>
        k is not null && KindConstructors.ConvertToUnit(m, k.Construct);

    public static void ConvertToEnumeration(KindsModule m, Kind? k)
    {
        if (k is not null) KindConstructors.ConvertToEnumeration(m, k.Construct);
    }

    public static void ConvertToReal(KindsModule m, Kind? k)
    {
        if (k is not null) KindConstructors.ConvertToReal(m, k.Construct);
    }

    /// <summary>A value which can be held by the next instance of an enumeration to be created.</summary>
    public static int NewEnumeratedValue(KindsModule m, Kind? k)
    {
        if (k is null) return 0;
        ConvertToEnumeration(m, k);
        return k.Construct.NextFreeValue++;
    }

    // ------------------------------------------------------------------------
    // (B) Command parsing

    public static bool IsUnderstandable(KindsModule m, Kind? k) =>
        k is not null && KindConstructors.IsUnderstandable(m, k.Construct);

    public static TextStream? GprIdentifier(Kind? k) => k?.Construct.UnderstandFunction;

    public static TextStream? RecognitionOnlyGprIdentifier(Kind? k) => k?.Construct.RecogniseFunction;

    // ------------------------------------------------------------------------
    // (C) Compatibility with other kinds

    public static void SetSuperkindSetAt(Kind? k, ParseNode? s)
    {
        if (k is null) InternalErrorException.Raise("set_superkind_set_at for null kind", "services/kinds-module/Chapter 2/Using Kinds.w", 215);
        k!.Construct.SuperkindSetAt = s;
    }

    public static ParseNode? GetSuperkindSetAt(Kind? k) => k?.Construct.SuperkindSetAt;

    // ------------------------------------------------------------------------
    // (D) How constant values of this kind are expressed

    public static bool HasNamedConstantValues(KindsModule m, Kind? k)
    {
        if (k is null) return false;
        if (IsAnEnumeration(m, k)) return true;
        if (IsUncertainlyDefined(k)) return true;
        return false;
    }

    public static bool ForbidAssertionCreation(Kind? k) => k is not null && k.Construct.ForbidAssertionCreation != 0;

    public static int GetConstantCompilationMethod(Kind? k) =>
        k is null ? KindConstructors.NoneCcm : k.Construct.ConstantCompilationMethod;

    // ------------------------------------------------------------------------
    // (G) Performing arithmetic

    public static bool UsesSignedComparisons(Kind? k) =>
        k is not null && KindConstructors.UsesSignedComparisons(k.Construct);

    public static TextStream? GetComparisonRoutine(KindsModule m, Kind? k) =>
        k is null ? null : KindConstructors.GetComparisonFnIdentifier(m, k.Construct);

    public static bool IsQuasinumerical(KindsModule m, Kind? k) =>
        k is not null && KindConstructors.IsArithmetic(m, k.Construct);

    public static UnitSequence? GetDimensionalForm(KindsModule m, Kind? k)
    {
        if (k is null) return null;
        if (!IsQuasinumerical(m, k)) return null;
        if (k.Construct == m.ConIntermediate) return k.IntermediateResult;
        return k.Construct.DimensionalForm;
    }

    public static bool TestIfDerived(Kind? k) => k is not null && k.Construct.DimensionalFormFixed;

    public static void NowDerived(Kind? k)
    {
        if (k is null) InternalErrorException.Raise("can't derive null kind", "services/kinds-module/Chapter 2/Using Kinds.w", 298);
        k!.Construct.DimensionalFormFixed = true;
    }

    public static int ScaleFactor(KindsModule m, Kind? k)
    {
        if (k is null) return 1;
        if (k.IntermediateResult is not null)
            return KindsDimensions.UsGetScalingFactor(k.IntermediateResult);
        if (m.DetermineScaleFactorKindsCallback is not null) return m.DetermineScaleFactorKindsCallback(k);
        return 1;
    }

    /// <summary>The conventions on whether arithmetic operations can be applied, and with what result.</summary>
    public static DimensionalRules? GetDimRules(Kind? k) => k?.Construct.DimRules;

    // ------------------------------------------------------------------------
    // (H) An identifier name

    public static bool ComesFromNeptune(Kind? k) => k is not null && Str.Len(k.Construct.ExplicitIdentifier) > 0;

    public static TextStream? GetIdentifier(Kind? k) => k is null ? Str.Literal("UNKNOWN_NT") : k.Construct.ExplicitIdentifier;

    // ------------------------------------------------------------------------
    // (I) Storing values at run-time

    public static bool UsesBlockValues(KindsModule m, Kind? k) =>
        k is not null && KindConstructors.UsesBlockValues(m, k.Construct);

    /// <summary>
    /// The size of the short block; the 2 added for a short-block-only value is its header,
    /// and must correspond to <c>SBONLYPV_FIELDS</c> in BasicInformKit.
    /// </summary>
    public static int GetShortBlockSize(Kind? k)
    {
        if (k is null) return 0;
        var sb = k.Construct.ShortBlockSize;
        if (k.Construct.LongBlockSize == 0 && k.Construct.FlexibleLongBlockSize == 0) sb += 2;
        return sb;
    }

    public static int GetLongBlockSize(Kind? k) => k is null ? 0 : k.Construct.LongBlockSize;

    public static int GetFlexibleLongBlockSize(Kind? k) => k is null ? 0 : k.Construct.FlexibleLongBlockSize;

    public static TextStream? GetDistinguisher(Kind? k) => k?.Construct.DistinguishFunction;

    public static bool CanExchange(Kind? k) => k is not null && k.Construct.CanExchange != 0;

    // ------------------------------------------------------------------------
    // (K) Pointer-value support

    public static TextStream? GetCreateFunction(Kind? k) => k is null ? null : KindConstructors.GetCreateFnIdentifier(k.Construct);
    public static TextStream? GetCastFunction(Kind? k) => k is null ? null : KindConstructors.GetCastFnIdentifier(k.Construct);
    public static TextStream? GetCopyFunction(Kind? k) => k is null ? null : KindConstructors.GetCopyFnIdentifier(k.Construct);
    public static TextStream? GetCopyShortBlockFunction(Kind? k) => k is null ? null : KindConstructors.GetCopyShortBlockFnIdentifier(k.Construct);
    public static TextStream? GetQuickCopyFunction(Kind? k) => k is null ? null : KindConstructors.GetQuickCopyFnIdentifier(k.Construct);
    public static TextStream? GetDestroyFunction(Kind? k) => k is null ? null : KindConstructors.GetDestroyFnIdentifier(k.Construct);
    public static TextStream? GetMakeMutableFunction(Kind? k) => k is null ? null : KindConstructors.GetMakeMutableFnIdentifier(k.Construct);
    public static TextStream? GetHashFunction(Kind? k) => k is null ? null : KindConstructors.GetHashFnIdentifier(k.Construct);
    public static TextStream? GetLongBlockSizeFunction(Kind? k) => k is null ? null : KindConstructors.GetLongBlockSizeFnIdentifier(k.Construct);
    public static TextStream? GetSerialiseFunction(Kind? k) => k is null ? null : KindConstructors.GetSerialiseFnIdentifier(k.Construct);
    public static TextStream? GetUnserialiseFunction(Kind? k) => k is null ? null : KindConstructors.GetUnserialiseFnIdentifier(k.Construct);

    public static TextStream? GetArithmeticSchema(KindsModule m, int op, Kind? k1, Kind? k2) =>
        KindConstructors.GetArithmeticSchema(m, op, k1?.Construct, k2?.Construct);

    public static int GetArithmeticModulus(Kind? k) => k is null ? 0 : KindConstructors.GetArithmeticModulus(k.Construct);

    // ------------------------------------------------------------------------
    // (L) Indexing and documentation

    public static TextStream? GetDocumentationReference(Kind? k) => k?.Construct.DocumentationReference;

    public static void SetDocumentationReference(Kind? k, TextStream? dr)
    {
        if (k is null) return;
        k.Construct.DocumentationReference = Str.Duplicate(dr);
    }

    public static TextStream? GetIndexDefaultValue(Kind? k) => k?.Construct.IndexDefaultValue;

    public static TextStream? GetIndexMinimumValue(Kind? k) => k?.Construct.IndexMinimumValue;

    public static TextStream? GetIndexMaximumValue(Kind? k) => k?.Construct.IndexMaximumValue;

    public static int GetIndexPriority(Kind? k) => k is null ? 0 : k.Construct.IndexPriority;

    public static bool IndexedGreyIfEmpty(Kind? k) => k is not null && k.Construct.IndexedGreyIfEmpty != 0;

    /// <summary>The specification pseudo-property: a little text used only on the index pages.</summary>
    public static void SetSpecificationText(Kind? k, TextStream? desc)
    {
        if (k is null) InternalErrorException.Raise("can't set specification for null kind", "services/kinds-module/Chapter 2/Using Kinds.w", 515);
        k!.Construct.SpecificationText = Str.Duplicate(desc);
    }

    public static TextStream? GetSpecificationText(Kind? k)
    {
        if (k is null) InternalErrorException.Raise("can't get specification of null kind", "services/kinds-module/Chapter 2/Using Kinds.w", 520);
        return k!.Construct.SpecificationText;
    }
}
