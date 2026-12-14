// Ported from Inform 7, kinds module: Chapter 4/Kind Constructors.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>
/// The characteristics of a kind constructor (upstream's <c>kind_constructor</c>): a great
/// big rag-bag of properties, some set by commands in Neptune files, others by Inform.
/// Fields typed <c>object</c> hold structures of higher modules.
/// </summary>
/// <remarks>
/// Upstream's flags set by Neptune commands are <c>int</c>s, since a malformed command
/// can set one to <c>NOT_APPLICABLE</c>; they are kept as <c>int</c>s here.
/// </remarks>
public sealed class KindConstructor : Allocated
{
    /// <summary>Text of name.</summary>
    public Noun? DtTag;

    /// <summary>One of the four <c>KindConstructors.*Grp</c> values.</summary>
    public int Group;

    // A: how this came into being

    /// <summary>Newly defined and ambiguous as yet.</summary>
    public int IsIncompletelyDefined;

    public ParseNode? WhereDefinedInSourceText;

    // B: constructing kinds

    /// <summary>0 for base, 1 for unary, 2 for binary.</summary>
    public int ConstructorArity;

    /// <summary>Each <c>Latticework.Covariant</c> or <c>Latticework.Contravariant</c>.</summary>
    public int[] Variance = new int[KindConstructors.MaxKindConstructionArity];

    /// <summary>The extent to which tupling is permitted.</summary>
    public int[] Tupling = new int[KindConstructors.MaxKindConstructionArity];

    /// <summary>Cached result of <see cref="Kinds.BaseConstruction"/>.</summary>
    public Kind? CachedKind;

    // C: compatibility with other kinds

    /// <summary>Where it says, for example, "A rabbit is a kind of animal".</summary>
    public ParseNode? SuperkindSetAt;

    public KindConstructorCastingRule? FirstCastingRule;
    public KindConstructorInstanceRule? FirstInstanceRule;

    // D: how constant values of this kind are expressed

    /// <summary>A <c>literal_pattern</c> of the values module.</summary>
    public object? WaysToWriteLiterals;

    /// <summary>A <c>table</c> of the assertions module.</summary>
    public object? NamedValuesCreatedWithTable;

    public int NextFreeValue;

    /// <summary>One of the <c>KindConstructors.*Ccm</c> values.</summary>
    public int ConstantCompilationMethod;

    /// <summary>An enumeration which cannot be explicitly created?</summary>
    public int ForbidAssertionCreation;

    // E: knowledge about values of this kind

    /// <summary>An <c>inference_subject</c> of the knowledge module.</summary>
    public object? BaseAsInfs;

    /// <summary>Used for built-in types only.</summary>
    public TextStream? DefaultValue;

    // F: behavior as a property as well

    public int CanCoincideWithProperty;

    /// <summary>A <c>property</c> of the knowledge module.</summary>
    public object? CoincidingProperty;

    // G: performing arithmetic

    public TextStream? ComparisonRoutine;
    public int Dimensionless;
    public DimensionalRules DimRules = new();
    public UnitSequence DimensionalForm = new();
    public bool DimensionalFormFixed;
    public KindConstructor? RelativeKind;

    // H: representing this kind at run-time

    /// <summary>To become an Inter identifier.</summary>
    public TextStream? ExplicitIdentifier;

    /// <summary>For classes of object.</summary>
    public int ClassNumber;

    /// <summary>Upstream's <c>compilation_data</c>, made by the runtime module in <c>inform7</c>.</summary>
    public object? CompilationData;

    // I: storing values at run-time

    public int ShortBlockSize;
    public int LongBlockSize;
    public int FlexibleLongBlockSize;
    public int CanExchange;
    public TextStream? DistinguishFunction;
    public KindConstructorComparisonSchema? FirstComparisonSchema;
    public TextStream? LoopDomainSchema;
    public List<KindConstructorInstance> Instances = null!;

    // J: printing and parsing values at run-time

    public TextStream? PrintIdentifier;
    public TextStream? ACTIONSIdentifier;

    /// <summary>A <c>command_grammar</c> of the if module.</summary>
    public object? UnderstandAsValues;

    public TextStream? UnderstandFunction;
    public TextStream? RecogniseFunction;

    // K: pointer-value handling functions at run-time

    public TextStream? CreateFunction;
    public TextStream? CastFunction;
    public TextStream? CopyFunction;
    public TextStream? CopyShortBlockFunction;
    public TextStream? QuickCopyFunction;
    public TextStream? DestroyFunction;
    public TextStream? MakeMutableFunction;
    public TextStream? HashFunction;
    public TextStream? LongBlockSizeFunction;
    public TextStream? SerialiseFunction;
    public TextStream? UnserialiseFunction;
    public List<ArithmeticSchema>[] ArithmeticSchemas = new List<ArithmeticSchema>[KindsDimensions.NoDefinedOperationValues];
    public int ArithmeticModulus;

    // L: indexing and documentation

    public TextStream? SpecificationText;
    public TextStream? IndexDefaultValue;
    public TextStream? IndexMaximumValue;
    public TextStream? IndexMinimumValue;

    /// <summary>From 1 (highest) to <c>LOWEST_INDEX_PRIORITY</c> (lowest).</summary>
    public int IndexPriority;

    /// <summary>Divide off as having linguistics content.</summary>
    public bool Linguistic;

    public int IndexedGreyIfEmpty;
    public TextStream? DocumentationReference;

    /// <summary>
    /// Upstream's structure assignment <c>*con = *super</c>: copies every field of
    /// <paramref name="super"/>, with the arrays and structures which upstream holds by
    /// value copied, and the pointers shared.
    /// </summary>
    internal void CopyFieldsFrom(KindConstructor super)
    {
        DtTag = super.DtTag;
        Group = super.Group;
        IsIncompletelyDefined = super.IsIncompletelyDefined;
        WhereDefinedInSourceText = super.WhereDefinedInSourceText;
        ConstructorArity = super.ConstructorArity;
        Variance = (int[])super.Variance.Clone();
        Tupling = (int[])super.Tupling.Clone();
        CachedKind = super.CachedKind;
        SuperkindSetAt = super.SuperkindSetAt;
        FirstCastingRule = super.FirstCastingRule;
        FirstInstanceRule = super.FirstInstanceRule;
        WaysToWriteLiterals = super.WaysToWriteLiterals;
        NamedValuesCreatedWithTable = super.NamedValuesCreatedWithTable;
        NextFreeValue = super.NextFreeValue;
        ConstantCompilationMethod = super.ConstantCompilationMethod;
        ForbidAssertionCreation = super.ForbidAssertionCreation;
        BaseAsInfs = super.BaseAsInfs;
        DefaultValue = super.DefaultValue;
        CanCoincideWithProperty = super.CanCoincideWithProperty;
        CoincidingProperty = super.CoincidingProperty;
        ComparisonRoutine = super.ComparisonRoutine;
        Dimensionless = super.Dimensionless;
        DimRules = new DimensionalRules { Multiplications = super.DimRules.Multiplications };
        DimensionalForm = super.DimensionalForm.Copy();
        DimensionalFormFixed = super.DimensionalFormFixed;
        RelativeKind = super.RelativeKind;
        ExplicitIdentifier = super.ExplicitIdentifier;
        ClassNumber = super.ClassNumber;
        CompilationData = super.CompilationData;
        ShortBlockSize = super.ShortBlockSize;
        LongBlockSize = super.LongBlockSize;
        FlexibleLongBlockSize = super.FlexibleLongBlockSize;
        CanExchange = super.CanExchange;
        DistinguishFunction = super.DistinguishFunction;
        FirstComparisonSchema = super.FirstComparisonSchema;
        LoopDomainSchema = super.LoopDomainSchema;
        Instances = super.Instances;
        PrintIdentifier = super.PrintIdentifier;
        ACTIONSIdentifier = super.ACTIONSIdentifier;
        UnderstandAsValues = super.UnderstandAsValues;
        UnderstandFunction = super.UnderstandFunction;
        RecogniseFunction = super.RecogniseFunction;
        CreateFunction = super.CreateFunction;
        CastFunction = super.CastFunction;
        CopyFunction = super.CopyFunction;
        CopyShortBlockFunction = super.CopyShortBlockFunction;
        QuickCopyFunction = super.QuickCopyFunction;
        DestroyFunction = super.DestroyFunction;
        MakeMutableFunction = super.MakeMutableFunction;
        HashFunction = super.HashFunction;
        LongBlockSizeFunction = super.LongBlockSizeFunction;
        SerialiseFunction = super.SerialiseFunction;
        UnserialiseFunction = super.UnserialiseFunction;
        ArithmeticSchemas = (List<ArithmeticSchema>[])super.ArithmeticSchemas.Clone();
        ArithmeticModulus = super.ArithmeticModulus;
        SpecificationText = super.SpecificationText;
        IndexDefaultValue = super.IndexDefaultValue;
        IndexMaximumValue = super.IndexMaximumValue;
        IndexMinimumValue = super.IndexMinimumValue;
        IndexPriority = super.IndexPriority;
        Linguistic = super.Linguistic;
        IndexedGreyIfEmpty = super.IndexedGreyIfEmpty;
        DocumentationReference = super.DocumentationReference;
    }
}

/// <summary>A constructor from which values can be cast to the one holding the rule (upstream's <c>kind_constructor_casting_rule</c>).</summary>
public sealed class KindConstructorCastingRule
{
    public TextStream? CastFromKindUnparsed;
    public KindConstructor? CastFromKind;
    public KindConstructorCastingRule? NextCastingRule;
}

/// <summary>A constructor which the one holding the rule conforms to (upstream's <c>kind_constructor_instance_rule</c>).</summary>
public sealed class KindConstructorInstanceRule
{
    public TextStream? InstanceOfThisUnparsed;
    public KindConstructor? InstanceOfThis;
    public KindConstructorInstanceRule? NextInstanceRule;
}

/// <summary>An Inter schema to compare data of two different kinds (upstream's <c>kind_constructor_comparison_schema</c>).</summary>
public sealed class KindConstructorComparisonSchema
{
    public TextStream? ComparatorUnparsed;
    public KindConstructor? Comparator;
    public TextStream? ComparisonSchema;
    public KindConstructorComparisonSchema? NextComparisonSchema;
}

/// <summary>An instance named explicitly in a Neptune file (upstream's <c>kind_constructor_instance</c>).</summary>
public sealed class KindConstructorInstance
{
    public TextStream? NaturalLanguageName;
    public TextStream? Identifier;
    public int Value;
    public bool ValueSpecified;
}

/// <summary>An Inter schema for an arithmetic operation (upstream's <c>arithmetic_schema</c>).</summary>
public sealed class ArithmeticSchema
{
    public TextStream?[] OperandsUnparsed = new TextStream?[2];
    public KindConstructor?[] Operands = new KindConstructor?[2];
    public TextStream? Schema;
}

/// <summary>Kind constructors (upstream's <c>KindConstructors::</c>).</summary>
public static class KindConstructors
{
    /// <summary>Used in the construction of other kinds only.</summary>
    public const int PunctuationGrp = 1;

    /// <summary>Such as <c>arithmetic value</c>.</summary>
    public const int ProtocolGrp = 2;

    /// <summary>Such as <c>number</c>.</summary>
    public const int BaseConstructorGrp = 3;

    /// <summary>With positive arity, such as "list of ...".</summary>
    public const int ProperConstructorGrp = 4;

    /// <summary>Upstream's <c>MAX_KIND_CONSTRUCTION_ARITY</c>.</summary>
    public const int MaxKindConstructionArity = 2;

    /// <summary>A single kind.</summary>
    public const int NoTupling = 0;

    /// <summary>A single kind, or "nothing".</summary>
    public const int AllowNothingTupling = 1;

    /// <summary>A list of kinds of any length.</summary>
    public const int ArbitraryTupling = 10000;

    /// <summary>Constant values of this kind cannot exist.</summary>
    public const int NoneCcm = 1;

    /// <summary>A numerical annotation decides the value.</summary>
    public const int LiteralCcm = 2;

    /// <summary>An <c>instance</c> annotation decides the value.</summary>
    public const int NamedConstantCcm = 3;

    /// <summary>Special code specific to the kind of value is needed.</summary>
    public const int SpecialCcm = 4;

    /// <summary>Upstream's <c>LOWEST_INDEX_PRIORITY</c>.</summary>
    public const int LowestIndexPriority = 100;

    // ------------------------------------------------------------------------
    // Creation

    /// <summary>
    /// Makes a constructor: wholly new if <paramref name="super"/> is the constructor of
    /// <c>value</c>, and otherwise a copy of <paramref name="super"/>.
    /// </summary>
    public static KindConstructor New(KindsModule m, KindConstructor? super, TextStream? sourceName,
        TextStream? initialisationMacro, int group)
    {
        var con = m.Foundation.Memory.Create<KindConstructor>();
        FamiliarKinds.KnownCon(m, sourceName)?.Invoke(con);
        if (super == Kinds.GetConstruct(m.KValue)) FillIn(m, con, sourceName, initialisationMacro, group);
        else
        {
            // Copy the new constructor from its superconstructor
            con.CopyFieldsFrom(super!);
            con.CachedKind = null; // otherwise the superkind's cache is used by mistake
            con.ExplicitIdentifier = Str.New(); // otherwise this will be called OBJECT_TY by mistake
        }
        con.Group = group;
        con.ExplicitIdentifier = Str.Duplicate(sourceName);
        if (m.CoreModulePresent) m.NewConstructorHook?.Invoke(con);
        con.WhereDefinedInSourceText = m.Syntax.CurrentSentence;
        var setKind = FamiliarKinds.KnownKind(m, sourceName);
        if (setKind is not null) setKind(Kinds.BaseConstruction(m, con));
        return con;
    }

    /// <summary>
    /// Initialises a wholly new constructor, then applies any defaults set in Neptune files
    /// (upstream's <c>Fill in a new constructor</c>).
    /// </summary>
    private static void FillIn(KindsModule m, KindConstructor con, TextStream? sourceName,
        TextStream? initialisationMacro, int group)
    {
        con.DtTag = null;
        con.Group = 0; // which is invalid, so the interpreter needs to set it
        // A: how this came into being
        con.IsIncompletelyDefined = 0;
        con.WhereDefinedInSourceText = null; // but will be filled in imminently
        // B: constructing kinds
        con.ConstructorArity = 0; // by default a base constructor
        for (var i = 0; i < MaxKindConstructionArity; i++)
        {
            con.Variance[i] = Latticework.Covariant;
            con.Tupling[i] = NoTupling;
        }
        con.CachedKind = null;
        // C: compatibility with other kinds
        con.SuperkindSetAt = null;
        con.FirstCastingRule = null;
        con.FirstInstanceRule = null;
        // D: how constant values of this kind are expressed
        con.WaysToWriteLiterals = null;
        con.NamedValuesCreatedWithTable = null;
        con.NextFreeValue = 1;
        con.ConstantCompilationMethod = NoneCcm;
        con.ForbidAssertionCreation = 0;
        // E: knowledge about values of this kind
        con.BaseAsInfs = null; // but will be filled in imminently, in almost all cases
        con.DefaultValue = Str.New();
        // F: behavior as a property as well
        con.CanCoincideWithProperty = 0;
        con.CoincidingProperty = null;
        // G: performing arithmetic
        con.Dimensionless = 1;
        con.ComparisonRoutine = Str.New();
        m.Foundation.WriteTo(con.ComparisonRoutine, "UnsignedCompare");
        if (con == m.ConKindVariable || con == m.ConIntermediate ||
            Str.EqWideString(sourceName, "NUMBER_TY") || Str.EqWideString(sourceName, "REAL_NUMBER_TY"))
            con.DimensionalForm = KindsDimensions.FundamentalUnitSequence(null);
        else
            con.DimensionalForm = KindsDimensions.FundamentalUnitSequence(Kinds.BaseConstruction(m, con));
        con.DimensionalFormFixed = false;
        KindsDimensions.DimInitialise(con.DimRules);
        con.RelativeKind = null;
        // H: representing this kind at run-time
        con.ExplicitIdentifier = Str.New();
        con.ClassNumber = 0;
        // I: storing values at run-time
        con.LongBlockSize = 0;
        con.FlexibleLongBlockSize = 0;
        con.ShortBlockSize = 1;
        con.CanExchange = 0;
        con.FirstComparisonSchema = null;
        con.DistinguishFunction = null;
        con.LoopDomainSchema = null;
        con.Instances = [];
        // J: printing and parsing values at run-time
        con.PrintIdentifier = Str.New();
        con.ACTIONSIdentifier = Str.New();
        con.UnderstandAsValues = null;
        con.UnderstandFunction = null;
        con.RecogniseFunction = null;
        // K: pointer-value handling functions at run-time
        con.CreateFunction = null;
        con.CastFunction = null;
        con.CopyFunction = null;
        con.CopyShortBlockFunction = null;
        con.QuickCopyFunction = null;
        con.DestroyFunction = null;
        con.MakeMutableFunction = null;
        con.HashFunction = null;
        con.LongBlockSizeFunction = null;
        con.SerialiseFunction = null;
        con.UnserialiseFunction = null;
        for (var op = 0; op < KindsDimensions.NoDefinedOperationValues; op++)
            con.ArithmeticSchemas[op] = [];
        con.ArithmeticModulus = 0;
        // L: indexing and documentation
        con.SpecificationText = null;
        con.IndexDefaultValue = Str.Literal("--");
        con.IndexMaximumValue = Str.Literal("--");
        con.IndexMinimumValue = Str.Literal("--");
        con.IndexPriority = LowestIndexPriority;
        if (group == PunctuationGrp || group == ProtocolGrp)
            con.IndexPriority = 0;
        con.Linguistic = false;
        con.IndexedGreyIfEmpty = 0;
        con.DocumentationReference = null;

        KindMacroDefinition? setDefaults = null;
        switch (group)
        {
            case PunctuationGrp: setDefaults = NeptuneMacros.ParseName(m, Str.Literal("#PUNCTUATION")); break;
            case ProtocolGrp: setDefaults = NeptuneMacros.ParseName(m, Str.Literal("#PROTOCOL")); break;
            case BaseConstructorGrp: setDefaults = NeptuneMacros.ParseName(m, Str.Literal("#BASE")); break;
            case ProperConstructorGrp: setDefaults = NeptuneMacros.ParseName(m, Str.Literal("#CONSTRUCTOR")); break;
        }
        if (setDefaults is not null) NeptuneMacros.PlayBack(m, setDefaults, con, null);
        if (Str.Len(initialisationMacro) > 0)
            NeptuneMacros.PlayBack(m, NeptuneMacros.ParseName(m, initialisationMacro), con, null);
    }

    // ------------------------------------------------------------------------
    // The noun

    /// <summary>Must be called soon after the creation of the constructor.</summary>
    public static void AttachNoun(KindConstructor? con, Noun? nt)
    {
        if (con is null || nt is null) InternalErrorException.Raise("bad noun attachment", "services/kinds-module/Chapter 4/Kind Constructors.w", 373);
        con!.DtTag = nt;
    }

    public static Wording GetName(KindsModule m, KindConstructor con, bool pluralForm)
    {
        if (con.DtTag is not null) return Nouns.Nominative(m.Linguistics, con.DtTag, pluralForm);
        return Wordings.EmptyWording;
    }

    public static Wording GetNameInPlay(KindsModule m, KindConstructor con, bool pluralForm, object? nl)
    {
        if (con.DtTag is not null) return Nouns.NominativeInLanguage(m.Linguistics, con.DtTag, pluralForm, nl);
        return Wordings.EmptyWording;
    }

    public static Noun? GetNoun(KindConstructor? con) => con?.DtTag;

    public static TextStream? NameInTemplateCode(KindConstructor con) => con.ExplicitIdentifier;

    /// <summary>The constructor with the given identifier, if any.</summary>
    public static KindConstructor? Parse(KindsModule m, TextStream? sn)
    {
        if (sn is null) return null;
        foreach (var con in m.Foundation.Memory.LoopOver<KindConstructor>())
            if (Str.Eq(sn, con.ExplicitIdentifier))
                return con;
        return null;
    }

    // ------------------------------------------------------------------------
    // Transformations

    public static bool ConvertToUnit(KindsModule m, KindConstructor con)
    {
        if (con.IsIncompletelyDefined == 1)
        {
            NeptuneMacros.PlayBack(m, NeptuneMacros.ParseName(m, Str.Literal("#UNIT")), con, null);
            return true;
        }
        if (IsArithmetic(m, con)) return true; // i.e., if it succeeded
        return false;
    }

    public static bool ConvertToEnumeration(KindsModule m, KindConstructor con)
    {
        if (con.IsIncompletelyDefined == 1)
        {
            NeptuneMacros.PlayBack(m, NeptuneMacros.ParseName(m, Str.Literal("#ENUMERATION")), con, null);
            if (con.Linguistic)
                NeptuneMacros.PlayBack(m, NeptuneMacros.ParseName(m, Str.Literal("#LINGUISTIC")), con, null);
            return true;
        }
        if (IsAnEnumeration(m, con)) return true; // i.e., if it succeeded
        return false;
    }

    public static void ConvertToReal(KindsModule m, KindConstructor con) =>
        NeptuneMacros.PlayBack(m, NeptuneMacros.ParseName(m, Str.Literal("#REAL")), con, null);

    /// <summary>Marks a base kind as "linguistic", to fence it off tidily in the index.</summary>
    public static void MarkAsLinguistic(KindConstructor con) => con.Linguistic = true;

    // ------------------------------------------------------------------------
    // For construction purposes

    public static int Arity(KindConstructor? con)
    {
        if (con is null) return 0;
        if (con.Group == ProperConstructorGrp) return con.ConstructorArity;
        return 0;
    }

    public static int Tupling(KindConstructor con, int b) => con.Tupling[b];

    public static int Variance(KindConstructor con, int b) => con.Variance[b];

    public static bool IsBase(KindConstructor? con) => con is not null && con.Group == BaseConstructorGrp;

    public static bool IsProperConstructor(KindConstructor? con) => con is not null && con.Group == ProperConstructorGrp;

    // ------------------------------------------------------------------------
    // Questions about constructors

    public static bool IsDefinite(KindsModule m, KindConstructor con)
    {
        if (con.Group == BaseConstructorGrp || con.Group == ProperConstructorGrp)
            return true;
        if (con == m.ConVoid || con == m.ConNil || con == m.ConIntermediate)
            return true;
        return false;
    }

    public static bool IsUnderstandable(KindsModule m, KindConstructor? con) =>
        con is not null && IsDefinite(m, con) &&
        Compatible(m, con, Kinds.GetConstruct(m.KUnderstandableValue), false);

    public static bool IsArithmetic(KindsModule m, KindConstructor? con) =>
        con is not null && IsDefinite(m, con) &&
        Compatible(m, con, Kinds.GetConstruct(m.KArithmeticValue), false);

    public static bool IsArithmeticAndReal(KindsModule m, KindConstructor? con) =>
        con is not null && IsDefinite(m, con) &&
        Compatible(m, con, Kinds.GetConstruct(m.KRealArithmeticValue), false);

    public static bool IsAnEnumeration(KindsModule m, KindConstructor? con) =>
        con is not null && IsDefinite(m, con) &&
        Compatible(m, con, Kinds.GetConstruct(m.KEnumeratedValue), false);

    public static bool UsesSignedComparisons(KindConstructor? kc) =>
        kc is not null && Str.EqWideString(kc.ComparisonRoutine, "signed");

    /// <summary>All floating-point kinds use a common comparison function: the one for <c>real number</c>.</summary>
    public static TextStream? GetComparisonFnIdentifier(KindsModule m, KindConstructor? kc)
    {
        if (kc is null) return null;
        if (IsArithmeticAndReal(m, kc) && m.KRealNumber is not null)
            return m.KRealNumber.Construct.ComparisonRoutine;
        if (Str.EqWideString(kc.ComparisonRoutine, "signed")) return null;
        return kc.ComparisonRoutine;
    }

    // ------------------------------------------------------------------------
    // Cast and instance lists

    public static bool FindCast(KindsModule m, KindConstructor? from, KindConstructor? to)
    {
        if (to is not null)
        {
            for (var dtcr = to.FirstCastingRule; dtcr is not null; dtcr = dtcr.NextCastingRule)
            {
                if (Str.Len(dtcr.CastFromKindUnparsed) > 0)
                {
                    dtcr.CastFromKind = Parse(m, dtcr.CastFromKindUnparsed);
                    Str.Clear(dtcr.CastFromKindUnparsed);
                }
                if (from == dtcr.CastFromKind)
                    return true;
            }
        }
        return false;
    }

    public static bool FindInstance(KindsModule m, KindConstructor? from, KindConstructor? to)
    {
        for (var dti = from!.FirstInstanceRule; dti is not null; dti = dti.NextInstanceRule)
        {
            if (Str.Len(dti.InstanceOfThisUnparsed) > 0)
            {
                dti.InstanceOfThis = Parse(m, dti.InstanceOfThisUnparsed);
                Str.Clear(dti.InstanceOfThisUnparsed);
            }
            if (dti.InstanceOfThis == to) return true;
            if (FindInstance(m, dti.InstanceOfThis, to)) return true;
        }
        return false;
    }

    public static List<KindConstructorInstance>? Instances(KindConstructor? kc) => kc?.Instances;

    // ------------------------------------------------------------------------
    // Tedious access functions

    public static TextStream? GetCreateFnIdentifier(KindConstructor? kc) => kc?.CreateFunction;
    public static TextStream? GetCastFnIdentifier(KindConstructor? kc) => kc?.CastFunction;
    public static TextStream? GetCopyFnIdentifier(KindConstructor? kc) => kc?.CopyFunction;
    public static TextStream? GetCopyShortBlockFnIdentifier(KindConstructor? kc) => kc?.CopyShortBlockFunction;
    public static TextStream? GetQuickCopyFnIdentifier(KindConstructor? kc) => kc?.QuickCopyFunction;
    public static TextStream? GetDestroyFnIdentifier(KindConstructor? kc) => kc?.DestroyFunction;
    public static TextStream? GetMakeMutableFnIdentifier(KindConstructor? kc) => kc?.MakeMutableFunction;
    public static TextStream? GetHashFnIdentifier(KindConstructor? kc) => kc?.HashFunction;
    public static TextStream? GetLongBlockSizeFnIdentifier(KindConstructor? kc) => kc?.LongBlockSizeFunction;
    public static TextStream? GetSerialiseFnIdentifier(KindConstructor? kc) => kc?.SerialiseFunction;
    public static TextStream? GetUnserialiseFnIdentifier(KindConstructor? kc) => kc?.UnserialiseFunction;

    public static TextStream? GetArithmeticSchema(KindsModule m, int op, KindConstructor? kc1, KindConstructor? kc2)
    {
        if (op < 0 || op >= KindsDimensions.NoDefinedOperationValues) return null;
        var candidate = GetArithmeticSchemaFrom(m, kc1, op, kc1, kc2);
        if (Str.Len(candidate) > 0) return candidate;
        candidate = GetArithmeticSchemaFrom(m, kc2, op, kc1, kc2);
        if (Str.Len(candidate) > 0) return candidate;
        return null;
    }

    public static TextStream? GetArithmeticSchemaFrom(KindsModule m, KindConstructor? from, int op,
        KindConstructor? kc1, KindConstructor? kc2)
    {
        if (from is null) return null;
        foreach (var ars in from.ArithmeticSchemas[op])
        {
            for (var i = 0; i < 2; i++)
            {
                if (Str.Len(ars.OperandsUnparsed[i]) > 0)
                {
                    ars.Operands[i] = Parse(m, ars.OperandsUnparsed[i]);
                    Str.Clear(ars.OperandsUnparsed[i]);
                }
            }
            if ((kc1 == ars.Operands[0] || (kc1 == from && ars.Operands[0] is null)) &&
                (kc2 == ars.Operands[1] || (kc2 == from && ars.Operands[1] is null)))
                return ars.Schema;
        }
        return null;
    }

    public static int GetArithmeticModulus(KindConstructor? kc) => kc is null ? 0 : kc.ArithmeticModulus;

    public static bool IsDimensionless(KindConstructor? kc) => kc is null || kc.Dimensionless != 0;

    // ------------------------------------------------------------------------
    // Compatibility

    public static bool Compatible(KindsModule m, KindConstructor? from, KindConstructor? to, bool allowCasts)
    {
        if (to == from) return true;
        if (to is null || from is null) return false;
        if (allowCasts && FindCast(m, from, to)) return true;
        if (FindInstance(m, from, to)) return true;
        return false;
    }

    public static bool UsesBlockValues(KindsModule m, KindConstructor? con) =>
        con is not null && IsDefinite(m, con) &&
        Compatible(m, con, Kinds.GetConstruct(m.KPointerValue), false);

    public static bool AllowWordAsPointer(KindsModule m, KindConstructor? left, KindConstructor? right)
    {
        if (!UsesBlockValues(m, left)) return false;
        if (UsesBlockValues(m, right)) return false;
        if (Compatible(m, right, left, true)) return true;
        return false;
    }
}
