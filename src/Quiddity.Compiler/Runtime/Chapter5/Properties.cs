// Ported from Inform 7, runtime module: Chapter 5/Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;

/// <summary>Upstream's <c>property_compilation_data</c>.</summary>
public sealed class PropertyCompilationData
{
    public PackageRequest? PropPackage;
    public InterName? PropIname;
    public TextStream? Translation;
    public TextStream? Accessed;
    public InterName? AccessibilityIname;
    public int DoNotCompile;
    public int Translated;
    public int ImplementedAsAttribute;
    public int StoreInNegation;
    public int VisitedOnTraverse;
    public int UseNonTypesafe0;
    public int IncludeInIndex;
    public int IndexedAlready;
}

/// <summary>To compile the properties submodule (upstream's <c>RTProperties::</c>).</summary>
public static partial class RTProperties
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Properties.w";

    public static void InitialisePcd(CompilerModule cm, Property? prn, PackageRequest? pkg, InterName? iname, TextStream? translation)
    {
        var cd = prn!.CompilationData;
        cd.PropPackage = pkg;
        cd.PropIname = iname;
        cd.Translation = Str.Duplicate(translation);
        cd.Accessed = null;
        cd.AccessibilityIname = null;
        cd.DoNotCompile = 0;
        cd.Translated = 0;
        cd.StoreInNegation = 0;
        cd.ImplementedAsAttribute = 2; // NOT_APPLICABLE
        cd.VisitedOnTraverse = -1;
        cd.UseNonTypesafe0 = 0;
        cd.IncludeInIndex = 1;
        cd.IndexedAlready = 0;
    }

    public static PackageRequest? Package(CompilerModule cm, Property? prn)
    {
        if (prn is null) InternalErrorException.Raise("tried to find package for null property", "inform7/runtime-module/Chapter 5/Properties.w", 50);
        if ((Properties.IsEitherOr(cm, prn) != 0) && (prn!.CompilationData.StoreInNegation != 0))
            return Package(cm, EitherOrProperties.GetNegation(cm, prn));
        prn!.CompilationData.PropPackage ??= Hierarchy.LocalPackageTo(cm, PropertiesHap, prn.WhereCreated);
        return prn.CompilationData.PropPackage;
    }

    public static InterName? Iname(CompilerModule cm, Property? prn)
    {
        if (prn is null) InternalErrorException.Raise("tried to find iname for null property", "inform7/runtime-module/Chapter 5/Properties.w", 60);
        if ((Properties.IsEitherOr(cm, prn) != 0) && (prn!.CompilationData.StoreInNegation != 0))
            return Iname(cm, EitherOrProperties.GetNegation(cm, prn));
        var cd = prn!.CompilationData;
        if (cd.PropIname is null)
        {
            var memo = prn.Name;
            if ((Wordings.Empty(memo)) && (Str.Len(cd.Translation) > 0))
                memo = cm.Words.Feeds.FeedText(cd.Translation);
            cd.PropIname = Hierarchy.MakeInameWithMemo(cm, PropertyHl, Package(cm, prn), memo);
            if (Str.Len(cd.Translation) > 0)
            {
                var T = Str.New();
                for (var i = 0; i < Str.Len(cd.Translation); i++)
                {
                    var c = Str.GetAt(cd.Translation, i);
                    if ((Characters.IsAlpha(c)) || (Characters.IsDigit(c)) || (c == '_'))
                        Streams.PutC(c, T);
                    else
                        Streams.PutC('_', T);
                }
                Str.Truncate(T, 31);
                InterNames.SetTranslation(cd.PropIname!, T);
                cd.Translated = 1;
            }
        }
        return cd.PropIname;
    }

    public static void DoNotCompile(CompilerModule cm, Property? prn) =>
        prn!.CompilationData.DoNotCompile = 1;

    public static int CanBeCompiled(CompilerModule cm, Property? prn)
    {
        if ((prn is null) || (prn.CompilationData.DoNotCompile != 0)) return 0;
        return 1;
    }

    public static int StoredInNegation(CompilerModule cm, Property? prn)
    {
        if ((prn is null) || (prn.EitherOrData is null))
            InternalErrorException.Raise("non-EO property", "inform7/runtime-module/Chapter 5/Properties.w", 119);
        return prn!.CompilationData.StoreInNegation;
    }

    public static void StoreInNegation(CompilerModule cm, Property? prn)
    {
        if ((prn is null) || (prn.EitherOrData is null)) InternalErrorException.Raise("non-EO property", "inform7/runtime-module/Chapter 5/Properties.w", 124);
        var neg = EitherOrProperties.GetNegation(cm, prn);
        if (neg is null) InternalErrorException.Raise("singleton EO cannot store in negation", "inform7/runtime-module/Chapter 5/Properties.w", 126);
        prn!.CompilationData.StoreInNegation = 1;
        neg!.CompilationData.StoreInNegation = 0;
    }

    public static void SetTranslation(CompilerModule cm, Property? prn, TextStream? T)
    {
        var iname = Iname(cm, prn);
        InterNames.SetTranslation(iname!, T);
        prn!.CompilationData.Translated = 1;
    }

    public static void SetTranslationAndMakeAvailable(CompilerModule cm, Property? prn, TextStream? T)
    {
        var iname = Iname(cm, prn);
        InterNames.SetTranslation(iname!, T);
        var I = InterPackage.Tree(InterSymbol.Package(InterNames.ToSymbol(iname!)));
        if (Wiring.FindSocket(I!, T) is null) Hierarchy.MakeAvailable(cm, iname);
        prn!.CompilationData.Translated = 1;
    }

    public static int HasBeenTranslated(CompilerModule cm, Property? prn) =>
        prn!.CompilationData.Translated;

    public static TextStream? CurrentTranslation(CompilerModule cm, Property? prn)
    {
        if (prn!.CompilationData.Translated == 0) return null;
        return InterNames.GetTranslation(Iname(cm, prn)!);
    }

    public static void SetAccessible(CompilerModule cm, Property? prn, Wording W)
    {
        if (Str.Len(prn!.CompilationData.Accessed) > 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TranslatesPropertyAlready", SectionFile, 164),
                "this property has already been translated",
                "so there must be some duplication somewhere.");
            return;
        }
        prn.CompilationData.Accessed = Str.New();
        cm.Foundation.WriteTo(prn.CompilationData.Accessed, "%N", Wordings.FirstWn(W));
    }

    public static InterName? AccessibilityIname(CompilerModule cm, Property? prn)
    {
        var cd = prn!.CompilationData;
        if (Str.Len(cd.Accessed) == 0) return null;
        if (cd.AccessibilityIname is null)
        {
            cd.AccessibilityIname = InterNames.ExplicitlyNamed(cd.Accessed, Package(cm, prn));
            Hierarchy.MakeAvailable(cm, cd.AccessibilityIname);
        }
        return cd.AccessibilityIname;
    }

    public static int IsShownInIndex(CompilerModule cm, Property? prn) =>
        prn!.CompilationData.IncludeInIndex;

    public static void DontShowInIndex(CompilerModule cm, Property? prn) =>
        prn!.CompilationData.IncludeInIndex = 0;

    public static void SetIndexedAlreadyFlag(CompilerModule cm, Property? prn, int state) =>
        prn!.CompilationData.IndexedAlready = state;

    public static int GetIndexedAlreadyFlag(CompilerModule cm, Property? prn) =>
        prn!.CompilationData.IndexedAlready;

    public static void Compile(CompilerModule cm)
    {
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
        {
            if ((Properties.IsEitherOr(cm, prn) != 0) &&
                (prn.CompilationData.StoreInNegation != 0)) continue;
            var K = Properties.KindOfContents(cm, prn);
            if (K is null) InternalErrorException.Raise("kindless property", "inform7/runtime-module/Chapter 5/Properties.w", 210);
            var pack = Package(cm, prn);
            var iname = Iname(cm, prn);
            Emit.Property(cm, iname, K);
            if (Wordings.Nonempty(prn.Name))
                Hierarchy.ApplyMetadataFromWording(cm, pack, PropertyNameMdHl, prn.Name);
            else
                Hierarchy.ApplyMetadata(cm, pack, PropertyNameMdHl, InterNames.GetTranslation(iname!));
            InterSymbol.SetFlag(InterNames.ToSymbol(iname!), InterSymbol.PermitNameClashIsymf);
            Hierarchy.ApplyMetadataFromNumber(cm, pack, PropertyOrderMdHl, (uint)prn.AllocationId);
            var accessible = AccessibilityIname(cm, prn);
            if (accessible is not null) Emit.InameConstant(cm, accessible, cm.Kinds.KValue, iname);
            var idIname = Hierarchy.MakeInameIn(cm, PropertyIdHl, pack);
            Emit.NumericConstant(cm, idIname, 0);
        }
    }

    public static void UseNonTypesafe0(CompilerModule cm, Property? prn)
    {
        if ((prn is null) || (prn.EitherOrData is not null)) InternalErrorException.Raise("non-value property", "inform7/runtime-module/Chapter 5/Properties.w", 253);
        prn!.CompilationData.UseNonTypesafe0 = 1;
    }

    public static int UsesNonTypesafe0(CompilerModule cm, Property? prn)
    {
        if ((prn is null) || (prn.EitherOrData is not null)) InternalErrorException.Raise("non-value property", "inform7/runtime-module/Chapter 5/Properties.w", 258);
        return prn!.CompilationData.UseNonTypesafe0;
    }

    public static int CompileVpDefaultValue(CompilerModule cm, ValueHolster? VH, Property? prn)
    {
        if (UsesNonTypesafe0(cm, prn) != 0)
        {
            if (Holsters.ValuePairAllowed(VH))
                Holsters.HolsterPair(VH, InterValuePairs.Number(0));
            return 1;
        }
        var K = ValueProperties.Kind(cm, prn);
        return DefaultValues.ToHolster(cm, VH, K, prn!.Name, "property", 0);
    }

    public static int TestPropertyValueSchema(CompilerModule cm, AnnotatedI6Schema? asch, Property? prn)
    {
        var K = Cinders.KindOfTerm(cm, asch!.Pt0);
        if (KindsBehaviour.IsObject(cm.Kinds, K)) return 0;
        Schemas.Modify(cm.Calculus, asch.Schema!, "%k >> *1 . %n == *2", K, Iname(cm, prn));
        return 1;
    }

    public static int SetPropertyValueSchema(CompilerModule cm, AnnotatedI6Schema? asch, Property? prn)
    {
        var K = Cinders.KindOfTerm(cm, asch!.Pt0);
        if (KindsBehaviour.IsObject(cm.Kinds, K)) return 0;
        Schemas.Modify(cm.Calculus, asch.Schema!, "WriteGProperty(%k, *1, %n, *2)", K, Iname(cm, prn));
        return 1;
    }

    public static void WriteEitherOrSchemas(CompilerModule cm, AdjectiveMeaning? am, Property? prn, int T)
    {
        var K = AdjectiveMeaningDomains.GetKind(cm, am);
        if (StoredInNegation(cm, prn) != 0)
        {
            var neg = EitherOrProperties.GetNegation(cm, prn);
            var sch = AdjectiveMeanings.MakeSchema(cm, am, BinaryPredicateFamilies.TestAtomTask);
            Schemas.Modify(cm.Calculus, sch!, "%k >> *1 . %n == false", K, Iname(cm, neg));
            sch = AdjectiveMeanings.MakeSchema(cm, am, BinaryPredicateFamilies.NowAtomTrueTask);
            Schemas.Modify(cm.Calculus, sch!, "WriteGProperty(%k, *1, %n, 0)", K, Iname(cm, neg));
            sch = AdjectiveMeanings.MakeSchema(cm, am, BinaryPredicateFamilies.NowAtomFalseTask);
            Schemas.Modify(cm.Calculus, sch!, "WriteGProperty(%k, *1, %n, 1)", K, Iname(cm, neg));
        }
        else
        {
            var sch = AdjectiveMeanings.MakeSchema(cm, am, BinaryPredicateFamilies.TestAtomTask);
            Schemas.Modify(cm.Calculus, sch!, "%k >> *1 . %n", K, Iname(cm, prn));
            sch = AdjectiveMeanings.MakeSchema(cm, am, BinaryPredicateFamilies.NowAtomTrueTask);
            Schemas.Modify(cm.Calculus, sch!, "WriteGProperty(%k, *1, %n, 1)", K, Iname(cm, prn));
            sch = AdjectiveMeanings.MakeSchema(cm, am, BinaryPredicateFamilies.NowAtomFalseTask);
            Schemas.Modify(cm.Calculus, sch!, "WriteGProperty(%k, *1, %n, 0)", K, Iname(cm, prn));
        }
    }

    public static int TestProvisionSchema(CompilerModule cm, AnnotatedI6Schema? asch)
    {
        var K = Cinders.KindOfTerm(cm, asch!.Pt0);
        var prn = Rvalues.ToProperty(cm, asch.Pt1.Constant);
        if (K is not null)
        {
            if (prn is not null)
            {
                if (KindsBehaviour.IsObject(cm.Kinds, K))
                    Schemas.Modify(cm.Calculus, asch.Schema!, "ProvidesProperty(%k, *1, *2)", K);
                else
                {
                    if (PropertyPermissions.Find(cm, KindSubjects.FromKind(cm, K), prn, 1) is not null)
                        Schemas.Modify(cm.Calculus, asch.Schema!, "true");
                    else
                        Schemas.Modify(cm.Calculus, asch.Schema!, "false");
                }
                return 1;
            }
            else if (KindsBehaviour.IsObject(cm.Kinds, K))
            {
                var PK = Cinders.KindOfTerm(cm, asch.Pt1);
                if (Quiddity.Kinds.Kinds.GetConstruct(PK) == cm.Kinds.ConProperty)
                {
                    Schemas.Modify(cm.Calculus, asch.Schema!, "ProvidesProperty(%k, *1, *2)", K);
                    return 1;
                }
            }
        }
        return 0;
    }
}
