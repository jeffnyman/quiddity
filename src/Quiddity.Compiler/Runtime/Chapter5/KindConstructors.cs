// Ported from Inform 7, runtime module: Chapter 5/Kind Constructors.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Building.Primitives;
using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;
using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>kind_constructor_compilation_data</c>.</summary>
public sealed class KindConstructorCompilationData
{
    public PackageRequest? KcPackage;
    public InterName? XrefIname;
    public InterName? WeakIDIname;
    public InterName? FirstInstanceIname;
    public InterName? NextInstanceIname;
    public InterName? BaseIKIname;
    public InterName? IcountIname;
    public InterName? InstancesArrayIname;
    public InterName? InstanceListIname;
    public InterName? IndexingFnIname;
    public InterName? IncrementFnIname;
    public InterName? DecrementFnIname;
    public InterName? DefaultValueFnIname;
    public InterName? RandomValueFnIname;
    public InterName? ComparisonFnIname;
    public InterName? PrintFnIname;
    public InterName? DebugPrintFnIname;
    public InterName? ShowmeFnIname;
    public InterName? GPRIname;
    public int GPRRequired;
    public InterName? InstanceGPRIname;
    public InterName? RecognitionOnlyGPRIname;
    public InterName? DistinguisherFunctionIname;
    public int DeclarationSequenceNumber;
    public int NonstandardEnumeration;
    public int EnumerationChecked;
    public int PermissionsEmitted;
    public TextStream? AccessibilityName;
}

public sealed partial class RuntimeModule
{
    public int GprCompilationEnabled; // GPR_compilation_enabled
    public uint KindSequenceCounter; // kind_sequence_counter
}

public sealed partial class RuntimeNonterminals
{
    private int TraditionalClassNumberC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0] switch
        {
            0 => 1,
            1 => 2,
            2 => 3,
            3 => 4,
            4 => 5,
            5 => 6,
            6 => 7,
            7 => 8,
            8 => 9,
            _ => r[0],
        };
        return 1;
    }
}

/// <summary>
/// Compiling kind constructors: their packages, the many functions and arrays
/// they need at runtime, and their metadata (upstream's <c>RTKindConstructors::</c>).
/// </summary>
public static partial class RTKindConstructors
{
    /// <summary>
    /// The compilation data of a constructor. Upstream holds it by value inside the
    /// constructor; the kinds module keeps a slot for it, which the core module's
    /// new-constructor hook fills.
    /// </summary>
    public static KindConstructorCompilationData Data(CompilerModule cm, KindConstructor? kc)
    {
        if (kc!.CompilationData is not KindConstructorCompilationData kccd)
        {
            kccd = NewCompilationData(cm, kc)!;
            kc.CompilationData = kccd;
        }
        return kccd;
    }

    public static KindConstructorCompilationData? NewCompilationData(CompilerModule cm, KindConstructor? kc) =>
        new()
        {
            KcPackage = null,
            XrefIname = null,
            WeakIDIname = null,
            FirstInstanceIname = null,
            NextInstanceIname = null,
            BaseIKIname = null,
            IcountIname = null,
            InstancesArrayIname = null,
            InstanceListIname = null,
            IndexingFnIname = null,
            IncrementFnIname = null,
            DecrementFnIname = null,
            DefaultValueFnIname = null,
            RandomValueFnIname = null,
            ComparisonFnIname = null,
            PrintFnIname = null,
            DebugPrintFnIname = null,
            ShowmeFnIname = null,
            GPRIname = null,
            GPRRequired = 0,
            InstanceGPRIname = null,
            RecognitionOnlyGPRIname = null,
            DistinguisherFunctionIname = null,
            DeclarationSequenceNumber = -1,
            NonstandardEnumeration = 0,
            EnumerationChecked = 0,
            PermissionsEmitted = 0,
            AccessibilityName = null,
        };

    public static void SetAccessibilityName(CompilerModule cm, Kind? K, TextStream? name) =>
        Data(cm, K!.Construct).AccessibilityName = Str.Duplicate(name);

    public static PackageRequest? KindPackage(CompilerModule cm, Kind? K) => Package(cm, K!.Construct);

    public static PackageRequest? Package(CompilerModule cm, KindConstructor? kc)
    {
        var kccd = Data(cm, kc);
        if (kccd.KcPackage is null)
        {
            PackageRequest? pack;
            if (kc!.WhereDefinedInSourceText is not null)
                pack = Hierarchy.LocalPackageTo(cm, KindHap, kc.WhereDefinedInSourceText);
            else if (kc.SuperkindSetAt is not null)
                pack = Hierarchy.LocalPackageTo(cm, KindHap, kc.SuperkindSetAt);
            else
                pack = Hierarchy.SynopticPackage(cm, KindHap);
            kccd.KcPackage = pack;
        }
        return kccd.KcPackage;
    }

    public static InterName? InameOfKitFunction(CompilerModule cm, Kind? K, TextStream? identifier)
    {
        var iname = HierarchyLocations.FindByName(Emit.Tree(cm), identifier);
        if (iname is null)
        {
            var pm = cm.Problems;
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                new Sigil("Untestable", SectionFile, 123));
            CoreProblems.QuoteKind(cm, 1, K);
            Quiddity.Problems.Problems.QuoteStream(pm, 2, identifier);
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The kind %1 is declared in a Neptune file to make use of a " +
                "function called '%2', but this does not seem to exist.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
        }
        return iname;
    }

    private const string SectionFile = "inform7/runtime-module/Chapter 5/Kind Constructors.w";

    /// <summary>Upstream's <c>RETURN_INAME_IN</c>: create the iname on first request.</summary>
    private static InterName? ReturnInameIn(ref InterName? slot, Func<InterName?> creator)
    {
        slot ??= creator();
        return slot;
    }

    /// <summary>Upstream's <c>RETURN_AVAILABLE_INAME_IN</c>: the same, and make it available.</summary>
    private static InterName? ReturnAvailableInameIn(CompilerModule cm, ref InterName? slot, Func<InterName?> creator)
    {
        if (slot is null)
        {
            slot = creator();
            Hierarchy.MakeAvailable(cm, slot);
        }
        return slot;
    }

    /// <summary>Upstream's <c>PASS_KC_FUNCTION</c>.</summary>
    private static InterName? PassKcFunction(CompilerModule cm, TextStream? identifier)
    {
        if (Str.Len(identifier) > 0)
            return HierarchyLocations.FindByName(Emit.Tree(cm), identifier);
        return null;
    }

    public static InterName? XrefIname(CompilerModule cm, KindConstructor? kc) =>
        ReturnInameIn(ref Data(cm, kc).XrefIname,
            () => Hierarchy.MakeInameIn(cm, KindXrefSymbolHl, Package(cm, kc)));

    public static InterName? WeakIDIname(CompilerModule cm, KindConstructor? kc) =>
        ReturnAvailableInameIn(cm, ref Data(cm, kc).WeakIDIname,
            () => Hierarchy.MakeInameWithSpecificTranslation(cm, WeakIdHl,
                RTKindIDs.IdentifierForWeakID(cm, kc), Package(cm, kc)));

    public static InterName? IncrementFnIname(CompilerModule cm, Kind? K)
    {
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).IncrementFnIname,
            () => Hierarchy.MakeInameIn(cm, IncrementFnHl, Package(cm, kc)));
    }

    public static InterName? DecrementFnIname(CompilerModule cm, Kind? K)
    {
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).DecrementFnIname,
            () => Hierarchy.MakeInameIn(cm, DecrementFnHl, Package(cm, kc)));
    }

    public static InterName? DefaultValueFnIname(CompilerModule cm, KindConstructor? kc) =>
        ReturnInameIn(ref Data(cm, kc).DefaultValueFnIname,
            () => Hierarchy.MakeInameIn(cm, MkdefFnHl, Package(cm, kc)));

    public static InterName? RandomValueFnIname(CompilerModule cm, Kind? K)
    {
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).RandomValueFnIname,
            () => Hierarchy.MakeInameIn(cm, RangerFnHl, Package(cm, kc)));
    }

    public static int ComparisonFunctionProvidedByKit(CompilerModule cm, Kind? K)
    {
        if (K is null) return 0;
        var identifier = KindsBehaviour.GetComparisonRoutine(cm.Kinds, K);
        if (Str.Len(identifier) > 0) return 1;
        return 0;
    }

    public static InterName? ComparisonFnIname(CompilerModule cm, Kind? K)
    {
        if (ComparisonFunctionProvidedByKit(cm, K) == 0) return null;
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).ComparisonFnIname,
            () => InameOfKitFunction(cm, K, KindsBehaviour.GetComparisonRoutine(cm.Kinds, K)));
    }

    public static InterName? CreateFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetCreateFunction(K));

    public static InterName? CastFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetCastFunction(K));

    public static InterName? CopyFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetCopyFunction(K));

    public static InterName? QuickCopyFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetQuickCopyFunction(K));

    public static InterName? CopyShortBlockFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetCopyShortBlockFunction(K));

    public static InterName? DestroyFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetDestroyFunction(K));

    public static InterName? MakeMutableFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetMakeMutableFunction(K));

    public static InterName? HashFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetHashFunction(K));

    public static InterName? LongBlockSizeFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetLongBlockSizeFunction(K));

    public static InterName? SerialiseFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetSerialiseFunction(K));

    public static InterName? UnserialiseFnIname(CompilerModule cm, Kind? K) =>
        PassKcFunction(cm, KindsBehaviour.GetUnserialiseFunction(K));

    public static InterName? FirstInstanceIname(CompilerModule cm, Kind? K)
    {
        var kc = KindsOps.GetConstruct(K);
        return ReturnAvailableInameIn(cm, ref Data(cm, kc).FirstInstanceIname,
            () => Hierarchy.DeriveInameInTranslating(cm, FirstInstanceHl,
                RTKindDeclarations.Iname(cm, K), Package(cm, kc)));
    }

    public static InterName? NextInstanceIname(CompilerModule cm, Kind? K)
    {
        var kc = KindsOps.GetConstruct(K);
        return ReturnAvailableInameIn(cm, ref Data(cm, kc).NextInstanceIname,
            () => Hierarchy.DeriveInameInTranslating(cm, NextInstanceHl,
                RTKindDeclarations.Iname(cm, K), Package(cm, kc)));
    }

    public static InterName? BaseIKIname(CompilerModule cm, Kind? K)
    {
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).BaseIKIname, () => CreateBaseIKIname(cm, K));
    }

    public static InterName? CreateBaseIKIname(CompilerModule cm, Kind? K)
    {
        var pack = KindPackage(cm, K);
        var N = TraditionalClassNumber(cm, K);
        var hl = N switch
        {
            1 => BaseIk1Hl,
            2 => BaseIk2Hl,
            3 => BaseIk3Hl,
            4 => BaseIk4Hl,
            5 => BaseIk5Hl,
            6 => BaseIk6Hl,
            7 => BaseIk7Hl,
            8 => BaseIk8Hl,
            9 => BaseIk9Hl,
            10 => BaseIk10Hl,
            _ => -1,
        };
        if (hl >= 1) return Hierarchy.MakeInameIn(cm, hl, pack);

        return Hierarchy.DeriveInameInTranslating(cm, BaseIkHl, RTKindDeclarations.Iname(cm, K), pack);
    }

    public static InterName? IcountIname(CompilerModule cm, Kind? K)
    {
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).IcountIname, () => CreateIcountIname(cm, K));
    }

    public static InterName? CreateIcountIname(CompilerModule cm, Kind? K)
    {
        var pack = KindPackage(cm, K);
        var ICN = Str.New();
        cm.Foundation.WriteTo(ICN, "ICOUNT_");
        KindsTextual.Write(cm.Kinds, ICN, K);
        Str.Truncate(ICN, 31);
        for (var i = 0; i < Str.Len(ICN); i++)
        {
            Str.PutAt(ICN, i, Characters.ToUpper(Str.GetAt(ICN, i)));
            if (!Characters.IsAlnum(Str.GetAt(ICN, i))) Str.PutAt(ICN, i, '_');
        }
        var iname = Hierarchy.MakeInameWithSpecificTranslation(cm, IcountHl,
            InterSymbolsTable.RenderIdentifierUnique(LargeScale.MainScope(Emit.Tree(cm)), ICN), pack);
        Hierarchy.MakeAvailable(cm, iname);
        return iname;
    }

    public static InterName? InstancesArrayIname(CompilerModule cm, Kind? K)
    {
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).InstancesArrayIname,
            () => Hierarchy.DeriveInameInTranslating(cm, InstancesArrayHl,
                RTKindDeclarations.Iname(cm, K), Package(cm, kc)));
    }

    public static InterName? ListIname(CompilerModule cm, KindConstructor? kc) =>
        Data(cm, kc).InstanceListIname;

    public static void SetListIname(CompilerModule cm, KindConstructor? kc, InterName? iname) =>
        Data(cm, kc).InstanceListIname = iname;

    public static InterName? IndexingFnIname(CompilerModule cm, Kind? K)
    {
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).IndexingFnIname,
            () => Hierarchy.MakeInameIn(cm, IndexingFnHl, Package(cm, kc)));
    }

    public static InterName? PrintingFnIname(CompilerModule cm, Kind? K)
    {
        K ??= cm.Kinds.KNumber;
        if (K is null) InternalErrorException.Raise("null kind has no printing routine", "inform7/runtime-module/Chapter 5/Kind Constructors.w", 403);
        K = KindsOps.Weaken(cm.Kinds, K, cm.Kinds.KObject);

        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).PrintFnIname, () => ObtainPrintingFnIname(cm, K));
    }

    public static InterName? ObtainPrintingFnIname(CompilerModule cm, Kind? K)
    {
        var kc = KindsOps.GetConstruct(K);
        var pack = Package(cm, kc);
        var X = kc!.PrintIdentifier;

        var synopticIname = SynopticPrintingFunctionIname(cm, K);
        if (synopticIname is not null) return synopticIname;

        if (!KindsBehaviour.ComesFromNeptune(K) || KindsBehaviour.IsAnEnumeration(cm.Kinds, K))
        {
            if (Str.Len(X) > 0)
            {
                var iname = Hierarchy.MakeInameIn(cm, PrintFnHl, pack);
                InterNames.SetTranslation(iname!, X);
                Hierarchy.MakeAvailable(cm, iname);
                return iname;
            }
            return Hierarchy.MakeInameIn(cm, PrintDashFnHl, pack);
        }
        if (Str.Len(X) > 0) return InameOfKitFunction(cm, K, X);
        return InameOfKitFunction(cm, K, Str.Literal("DecimalNumber"));
    }

    /// <summary>
    /// Upstream's <c>SynopticHierarchy::printing_function_iname</c>, which the pipeline
    /// module compiles only when the core module is present.
    /// </summary>
    private static InterName? SynopticPrintingFunctionIname(CompilerModule cm, Kind? K)
    {
        var I = Emit.Tree(cm);
        var km = cm.Kinds;
        if (KindsOps.Eq(K, km.KUseOption)) return HierarchyLocations.Iname(I, SynopticHierarchy.PrintUseOptionHl);
        if (KindsOps.Eq(K, km.KTable)) return HierarchyLocations.Iname(I, SynopticHierarchy.PrintTableHl);
        if (KindsOps.Eq(K, km.KResponse)) return HierarchyLocations.Iname(I, SynopticHierarchy.PrintResponseHl);
        return null;
    }

    public static InterName? DebugPrintFnIname(CompilerModule cm, Kind? K)
    {
        K ??= cm.Kinds.KNumber;
        if (K is null) InternalErrorException.Raise("null kind has no printing routine", "inform7/runtime-module/Chapter 5/Kind Constructors.w", 468);
        K = KindsOps.Weaken(cm.Kinds, K, cm.Kinds.KObject);

        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).DebugPrintFnIname, () => ObtainDebugPrintFnIname(cm, K));
    }

    public static InterName? ObtainDebugPrintFnIname(CompilerModule cm, Kind? K)
    {
        var identifier = K!.Construct!.ACTIONSIdentifier;
        if (Str.Len(identifier) > 0) return InameOfKitFunction(cm, K, identifier);
        return PrintingFnIname(cm, K);
    }

    public static InterName? ShowmeFnIname(CompilerModule cm, Kind? K)
    {
        if (K is null) return null;
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).ShowmeFnIname,
            () => Hierarchy.MakeInameIn(cm, ShowmeFnHl, KindPackage(cm, K)));
    }

    public static void EnableParsing(CompilerModule cm) => cm.Runtime.GprCompilationEnabled = 1;

    public static int GPRCompilationEnabled(CompilerModule cm) => cm.Runtime.GprCompilationEnabled;

    public static int GPRProvidedByKit(CompilerModule cm, Kind? K)
    {
        if (K is null) return 0;
        var identifier = KindsBehaviour.GprIdentifier(K);
        if (Str.Len(identifier) > 0) return 1;
        return 0;
    }

    public static InterName? GPRIname(CompilerModule cm, Kind? K, int requireExistence)
    {
        if (K is null) return null;
        var kc = KindsOps.GetConstruct(K);
        if (requireExistence != 0) RequireGPRs(cm, K);
        return ReturnInameIn(ref Data(cm, kc).GPRIname, () => CreateGPRIname(cm, K));
    }

    public static void RequireGPRs(CompilerModule cm, Kind? K)
    {
        if (K is null) return;
        var kc = KindsOps.GetConstruct(K);
        var kccd = Data(cm, kc);
        if (kccd.GPRRequired == 0)
        {
            if (KindsBehaviour.IsAnEnumeration(cm.Kinds, K))
            {
                var desc = Str.New();
                cm.Foundation.WriteTo(desc, "GPR for enumeration kind %u", K);
                Sequence.Queue(cm, KindGPRs.EnumerationAgent, K, desc);
            }
            else if (KindsBehaviour.IsQuasinumerical(cm.Kinds, K))
            {
                var desc = Str.New();
                cm.Foundation.WriteTo(desc, "GPR for quasinumerical kind %u", K);
                Sequence.Queue(cm, KindGPRs.QuasinumericalAgent, K, desc);
            }
            kccd.GPRRequired = 1;
        }
    }

    public static InterName? CreateGPRIname(CompilerModule cm, Kind? K)
    {
        if (GPRProvidedByKit(cm, K) != 0)
            return InameOfKitFunction(cm, K, KindsBehaviour.GprIdentifier(K));
        var kc = KindsOps.GetConstruct(K);
        return Hierarchy.MakeInameIn(cm, GprFnHl, Package(cm, kc));
    }

    public static InterName? InstanceGPRIname(CompilerModule cm, Kind? K, int requireExistence)
    {
        if (K is null) return null;
        var kc = KindsOps.GetConstruct(K);
        if (requireExistence != 0) RequireGPRs(cm, K);
        return ReturnInameIn(ref Data(cm, kc).InstanceGPRIname,
            () => Hierarchy.MakeInameIn(cm, InstanceGprFnHl, Package(cm, kc)));
    }

    public static int RecognitionOnlyGPRProvidedByKit(CompilerModule cm, Kind? K)
    {
        if (K is null) return 0;
        var identifier = KindsBehaviour.RecognitionOnlyGprIdentifier(K);
        if (Str.Len(identifier) > 0) return 1;
        return 0;
    }

    public static InterName? RecognitionOnlyGPRIname(CompilerModule cm, Kind? K)
    {
        if (RecognitionOnlyGPRProvidedByKit(cm, K) == 0) return null;
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).RecognitionOnlyGPRIname,
            () => InameOfKitFunction(cm, K, KindsBehaviour.RecognitionOnlyGprIdentifier(K)));
    }

    public static int DistinguisherFunctionProvidedByKit(CompilerModule cm, Kind? K)
    {
        if (K is null) return 0;
        var identifier = KindsBehaviour.GetDistinguisher(K);
        if (Str.Len(identifier) > 0) return 1;
        return 0;
    }

    public static InterName? DistinguisherFunctionIname(CompilerModule cm, Kind? K)
    {
        if (DistinguisherFunctionProvidedByKit(cm, K) == 0) return null;
        var kc = KindsOps.GetConstruct(K);
        return ReturnInameIn(ref Data(cm, kc).DistinguisherFunctionIname,
            () => InameOfKitFunction(cm, K, KindsBehaviour.GetDistinguisher(K)));
    }

    public static int IsSubkindOfObject(CompilerModule cm, KindConstructor? kc) =>
        KindsBehaviour.IsSubkindOfObject(cm.Kinds, KindsOps.BaseConstruction(cm.Kinds, kc)) ? 1 : 0;

    public static int IsObject(CompilerModule cm, KindConstructor? kc) =>
        KindsBehaviour.IsObject(cm.Kinds, KindsOps.BaseConstruction(cm.Kinds, kc)) ? 1 : 0;

    public static int EnumerationSize(CompilerModule cm, Kind? K)
    {
        if (K is null) return 0;
        var kc = KindsOps.GetConstruct(K);
        if (KindConstructors.IsAnEnumeration(cm.Kinds, kc)) return kc!.NextFreeValue - 1;
        return 0;
    }

    public static void SetExplicitRuntimeInstanceValue(CompilerModule cm, Kind? K, Instance? I, int val)
    {
        var kc = KindsOps.GetConstruct(K);
        RTInstances.SetExplicitRuntimeValue(cm, I, val);
        if (RTInstances.OutOfPlace(cm, I) != 0)
            Data(cm, kc).NonstandardEnumeration = 1;
    }

    public static int IsNonstandardEnumeration(CompilerModule cm, Kind? K) =>
        Data(cm, KindsOps.GetConstruct(K)).NonstandardEnumeration;

    public static void MakeEnumerationEntries(CompilerModule cm, Kind? K)
    {
        if (IsNonstandardEnumeration(cm, K) != 0)
        {
            foreach (var I in Instances.LoopOverInstances(cm, K))
                EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, I));
        }
        else
        {
            var N = EnumerationSize(cm, K);
            for (var i = 1; i <= N; i++)
                EmitArrays.NumericEntry(cm, (uint)i);
        }
    }

    public static void AssignDeclarationSequenceNumbers(CompilerModule cm)
    {
        var N = 0;
        AssignDsnR(cm, ref N, KindSubjects.FromKind(cm, cm.Kinds.KObject));
        foreach (var kc in cm.Foundation.Memory.LoopOver<KindConstructor>())
        {
            if (kc == cm.Kinds.ConKindVariable || kc == cm.Kinds.ConIntermediate) continue;
            var K = KindsOps.BaseConstruction(cm.Kinds, kc);
            if (RTKindDeclarations.BaseRepresentedInInter(cm, K) != 0 &&
                KindSubjects.HasProperties(cm, K) != 0 &&
                !KindsBehaviour.IsObject(cm.Kinds, K))
                Data(cm, K.Construct).DeclarationSequenceNumber = N++;
        }
    }

    public static void AssignDsnR(CompilerModule cm, ref int N, InferenceSubject? within)
    {
        var K = KindSubjects.ToKind(cm, within);
        Data(cm, K!.Construct).DeclarationSequenceNumber = N++;
        foreach (var subj in cm.Foundation.Memory.LoopOver<InferenceSubject>())
            if (InferenceSubjects.NarrowestBroaderSubject(cm, subj) == within &&
                InferenceSubjects.IsAKindOfObject(cm, subj) != 0)
                AssignDsnR(cm, ref N, subj);
    }

    public static int TraditionalClassNumber(CompilerModule cm, Kind? K)
    {
        if (K is null) return -1;
        var W = KindConstructors.GetName(cm.Kinds, K.Construct!, false);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Runtime.Nonterminals.TraditionalClassNumber, W) != 0)
            return cm.Words.Nonterminals.MostRecentResult;
        return 100 + KindsBehaviour.GetRangeNumber(K);
    }

    public static void Compile(CompilerModule cm)
    {
        foreach (var kc in cm.Foundation.Memory.LoopOver<KindConstructor>())
        {
            if (kc == cm.Kinds.ConKindVariable || kc == cm.Kinds.ConIntermediate) continue;
            var K = KindsOps.BaseConstruction(cm.Kinds, kc);
            var pack = Package(cm, kc);
            CompileIdentifiers(cm, kc, pack);
            CompileMetadata(cm, kc, K, pack);
            CompileRuntimeSupport(cm, kc, K, pack);
            CompileIndexMetadata(cm, kc, K, pack);
        }
        ApplyMultiplicationRuleMetadata(cm);
    }

    private static void CompileIdentifiers(CompilerModule cm, KindConstructor kc, PackageRequest? pack)
    {
        Emit.NumericConstant(cm, XrefIname(cm, kc), 561);

        Emit.NumericConstant(cm, WeakIDIname(cm, kc), 0);
        Hierarchy.MakeAvailable(cm, WeakIDIname(cm, kc));
        var trans = Data(cm, kc).AccessibilityName;
        if (Str.Len(trans) > 0 && IsSubkindOfObject(cm, kc) == 0)
        {
            var conIname = Hierarchy.MakeInameWithSpecificTranslation(cm, WeakIdAliasHl, trans, pack);
            var iname = WeakIDIname(cm, kc);
            Emit.InameConstant(cm, conIname, null, iname);
            InterNames.ClearFlag(conIname!, InterSymbol.MakeNameUniqueIsymf);
            Hierarchy.MakeAvailable(cm, conIname);
        }
    }

    private static void CompileMetadata(CompilerModule cm, KindConstructor kc, Kind K, PackageRequest? pack)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var weakIname = RTKindIDs.WeakInameOfConstructor(cm, kc);
        if (weakIname is null) InternalErrorException.Raise("no iname for weak ID", "inform7/runtime-module/Chapter 5/Kind Constructors.w", 804);
        Hierarchy.ApplyMetadataFromIname(cm, pack, KindWeakIdMdHl, weakIname);
        Hierarchy.ApplyMetadataFromIname(cm, pack, KindStrongIdMdHl, WeakIDIname(cm, kc));

        foreach (var K2 in KindsOps.LoopOverBaseKinds(km))
        {
            if (KindsBehaviour.IsKindOfKind(K2) && KindsOps.ConformsTo(km, K, K2) &&
                !KindsOps.Eq(K2, km.KPointerValue) && !KindsOps.Eq(K2, km.KStoredValue))
            {
                var R = Hierarchy.PackageWithin(cm, KindConformanceHap, pack);
                Hierarchy.ApplyMetadataFromIname(cm, R, ConformedToMdHl, XrefIname(cm, K2.Construct));
            }
        }

        var W = KindConstructors.GetName(km, kc, false);
        if (Wordings.Nonempty(W))
        {
            Hierarchy.ApplyMetadataFromWording(cm, pack, KindNameMdHl, W);
            Hierarchy.ApplyMetadataFromRawWording(cm, pack, KindPnameMdHl, W);
        }
        else if (Str.Len(kc.ExplicitIdentifier) > 0)
            Hierarchy.ApplyMetadata(cm, pack, KindNameMdHl, kc.ExplicitIdentifier);
        else
            Hierarchy.ApplyMetadata(cm, pack, KindNameMdHl, Str.Literal("(anonymous kind)"));
        var SN = Str.New();
        IndexName(cm, SN, K, 0);
        if (Str.Len(SN) > 0) Hierarchy.ApplyMetadata(cm, pack, KindIndexSingularMdHl, SN);
        var PN = Str.New();
        IndexName(cm, PN, K, 1);
        if (Str.Len(PN) > 0) Hierarchy.ApplyMetadata(cm, pack, KindIndexPluralMdHl, PN);

        if (kc.WhereDefinedInSourceText is not null)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindAtMdHl,
                (uint)Wordings.FirstWn(Node.GetText(kc.WhereDefinedInSourceText)));

        if (Data(cm, kc).DeclarationSequenceNumber >= 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindDeclarationOrderMdHl,
                (uint)Data(cm, kc).DeclarationSequenceNumber);

        var madeExp = false;
        foreach (var inf in Inferences.KnowledgeLoop(cm, KindSubjects.FromKind(cm, K), cm.Knowledge.PropertyInf))
            if (PropertyInferences.GetProperty(cm, inf) == cm.Knowledge.PSpecification)
            {
                var spec = PropertyInferences.GetValue(cm, inf);
                var exp = Str.New();
                Dequote(cm, exp, cm.Words.Lexer.WordRawText(Wordings.FirstWn(Node.GetText(spec))));
                Hierarchy.ApplyMetadata(cm, pack, KindSpecificationMdHl, exp);
                madeExp = true;
                break;
            }
        if (!madeExp && IsSubkindOfObject(cm, kc) == 0)
        {
            var exp = KindsBehaviour.GetSpecificationText(K);
            if (Str.Len(exp) > 0)
                Hierarchy.ApplyMetadata(cm, pack, KindSpecificationMdHl, exp);
        }

        if (KindConstructors.IsBase(kc))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindIsBaseMdHl, 1);
        if (KindConstructors.IsProperConstructor(kc))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindIsProperMdHl, 1);
        if (KindConstructors.IsArithmetic(km, kc))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindIsQuasinumericalMdHl, 1);
        if (IsObject(cm, kc) != 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindIsObjectMdHl, 1);
        if (IsSubkindOfObject(cm, kc) != 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindIsSkooMdHl, 1);
        if (KindConstructors.IsDefinite(km, kc))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindIsDefMdHl, 1);
        if (KindConstructors.UsesBlockValues(km, kc))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindHasBvMdHl, 1);
        if (Deferrals.HasFiniteDomain(cm, K) != 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindFiniteDomainMdHl, 1);
        if (KindSubjects.HasProperties(cm, K) != 0 && IsNonstandardEnumeration(cm, K) == 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindHasPropertiesMdHl, 1);
        if (KindsBehaviour.IsUnderstandable(km, K))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindUnderstandableMdHl, 1);
        if (KindsOps.Eq(K, cm.If.KPlayersHoldall))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, RucksackClassMdHl, 1);

        if (IsSubkindOfObject(cm, kc) != 0)
        {
            Hierarchy.ApplyMetadataFromIname(cm, pack, KindClassMdHl,
                RTKindDeclarations.Iname(cm, KindsOps.BaseConstruction(km, kc)));
            var superK = Latticework.Super(km, K);
            var SK = Str.New();
            f.WriteTo(SK, "%u", superK);
            Hierarchy.ApplyMetadata(cm, pack, IndexSuperkindMdHl, SK);
            Hierarchy.ApplyMetadataFromIname(cm, pack, SuperkindMdHl, WeakIDIname(cm, superK!.Construct));
        }
        if (KindConstructors.IsAnEnumeration(km, kc))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindDsizeMdHl, (uint)EnumerationSize(cm, K));
        if (KindsBehaviour.IsAnEnumeration(km, K) || KindsBehaviour.IsObject(km, K))
        {
            if (Instances.Count(cm, K) > 0)
                Hierarchy.ApplyMetadataFromNumber(cm, pack, KindInstanceCountMdHl, (uint)Instances.Count(cm, K));
        }
    }

    private static void CompileRuntimeSupport(CompilerModule cm, KindConstructor kc, Kind K, PackageRequest? pack)
    {
        var km = cm.Kinds;
        if (KindsBehaviour.IsAnEnumeration(km, K) || KindsBehaviour.IsObject(km, K))
        {
            Emit.NumericConstant(cm, IcountIname(cm, K), (uint)Instances.Count(cm, K));
            if (IsNonstandardEnumeration(cm, K) != 0)
            {
                var arrayIname = InstancesArrayIname(cm, K);
                Hierarchy.MakeAvailable(cm, arrayIname);
                var save = EmitArrays.BeginWord(cm, arrayIname, km.KValue);
                EmitArrays.NumericEntry(cm, (uint)Instances.Count(cm, K));
                MakeEnumerationEntries(cm, K);
                EmitArrays.NumericEntry(cm, 0);
                EmitArrays.End(cm, save);
                Hierarchy.ApplyMetadataFromIname(cm, KindPackage(cm, K), EnumerationArrayMdHl, arrayIname);
            }
            if (KindsOps.Eq(K, cm.If.KRoom))
            {
                var iname = Hierarchy.MakeInameIn(cm, FwmatrixSizeHl, KindPackage(cm, K));
                Hierarchy.MakeAvailable(cm, iname);
                uint val = 0;
                if (!TargetVMs.Is16Bit(Task.Vm(cm)))
                    val = (uint)(Instances.Count(cm, K) * Instances.Count(cm, K));
                var g = cm.Core.GlobalCompilationSettings;
                if (g.FastRouteFinding != 0)
                    val = (uint)(Instances.Count(cm, K) * Instances.Count(cm, K));
                if (g.SlowRouteFinding != 0)
                    val = 0;
                if (val <= 1) val = 2;
                Emit.NumericConstant(cm, iname, val);

                iname = Hierarchy.MakeInameIn(cm, NumRoomsHl, KindPackage(cm, K));
                Hierarchy.MakeAvailable(cm, iname);
                Emit.NumericConstant(cm, iname, (uint)Instances.Count(cm, K));
            }
            if (KindsOps.Eq(K, cm.If.KDoor))
            {
                var iname = Hierarchy.MakeInameIn(cm, NumDoorsHl, KindPackage(cm, K));
                Hierarchy.MakeAvailable(cm, iname);
                Emit.NumericConstant(cm, iname, (uint)Instances.Count(cm, K));
            }
        }
        if (KindsBehaviour.IsAnEnumeration(km, K))
        {
            CompileIncrementAndDecrement(cm, K);
            CompileRandomValueFn(cm, K);
            CompileIndexingFn(cm, K);
        }
        if (!KindsBehaviour.IsBuiltIn(K) && KindsBehaviour.IsQuasinumerical(km, K))
            CompileRandomValueFn(cm, K);
        if (KindConstructors.UsesBlockValues(km, kc))
        {
            var iname = CreateFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindCreateFnMdHl, iname);
            else InternalErrorException.Raise("kind with block values but no create function", "inform7/runtime-module/Chapter 5/Kind Constructors.w", 1323);
            iname = CastFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindCastFnMdHl, iname);
            iname = CopyFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindCopyFnMdHl, iname);
            iname = CopyShortBlockFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindCopyShortBlockFnMdHl, iname);
            iname = QuickCopyFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindQuickCopyFnMdHl, iname);
            iname = DestroyFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindDestroyFnMdHl, iname);
            iname = MakeMutableFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindMakeMutableFnMdHl, iname);
            iname = HashFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindHashFnMdHl, iname);
            var SB = KindsBehaviour.GetShortBlockSize(K);
            if (SB > 0) Hierarchy.ApplyMetadataFromNumber(cm, pack, KindShortBlockSizeMdHl, (uint)SB);
            var LB = KindsBehaviour.GetLongBlockSize(K);
            if (LB > 0) Hierarchy.ApplyMetadataFromNumber(cm, pack, KindLongBlockSizeMdHl, (uint)LB);
            iname = LongBlockSizeFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindLongBlockSizeFnMdHl, iname);
            iname = SerialiseFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindSerialiseFnMdHl, iname);
            iname = UnserialiseFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindUnserialiseFnMdHl, iname);
        }
        if (IsSubkindOfObject(cm, kc) == 0 && KindConstructors.IsDefinite(km, kc) &&
            !KindConstructors.UsesSignedComparisons(kc))
        {
            var iname = ComparisonFnIname(cm, K);
            if (iname is not null) Hierarchy.ApplyMetadataFromIname(cm, pack, KindCmpFnMdHl, iname);
            else InternalErrorException.Raise("kind with no comparison function", "inform7/runtime-module/Chapter 5/Kind Constructors.w", 1379);
        }
        if (KindsBehaviour.Definite(km, K))
        {
            Hierarchy.ApplyMetadataFromIname(cm, pack, KindMkdefFnMdHl, DefaultValueFnIname(cm, kc));
            CompileDefaultValueFn(cm, kc);
        }
        if (IsSubkindOfObject(cm, kc) == 0)
        {
            var printingRuleName = PrintingFnIname(cm, KindsOps.BaseConstruction(km, kc));
            if (printingRuleName is not null)
                Hierarchy.ApplyMetadataFromIname(cm, pack, KindPrintFnMdHl, printingRuleName);
            if (KindsBehaviour.IsAnEnumeration(km, K))
                CompileEnumerationPrintingFn(cm, K);
            if (!KindsBehaviour.IsBuiltIn(K) && !KindsBehaviour.IsAnEnumeration(km, K))
            {
                if (KindsBehaviour.IsQuasinumerical(km, K)) CompileQuasinumericalPrintingFn(cm, K);
                else CompileOtherPrintingFn(cm, K);
            }
        }
        if (KindsBehaviour.IsObject(km, K) && RTShowmeCommand.NeededForKind(cm, K) != 0)
        {
            var iname = ShowmeFnIname(cm, K);
            Hierarchy.ApplyMetadataFromIname(cm, KindPackage(cm, K), KindShowmeMdHl, iname);
            RTShowmeCommand.CompileKindShowmeFn(cm, ShowmeFnIname(cm, K), K);
        }
    }

    private static void CompileIncrementAndDecrement(CompilerModule cm, Kind K)
    {
        var km = cm.Kinds;
        var instanceCount = Instances.Count(cm, K);

        var save = ImperativeFunctions.Begin(cm, IncrementFnIname(cm, K));
        {
            var lvX = LocalVariables.NewOtherParameter(cm, Str.Literal("x"));
            LocalVariables.SetKind(cm, lvX, K);
            var x = LocalVariables.Declare(cm, lvX);

            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);

            if (instanceCount <= 1)
                EmitCode.ValSymbol(cm, K, x);
            else if (IsNonstandardEnumeration(cm, K) != 0)
            {
                EmitCode.Call(cm, Hierarchy.Find(cm, NextEnumValHl));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, K, x);
                EmitCode.ValIname(cm, km.KValue, InstancesArrayIname(cm, K));
                EmitCode.Up(cm);
            }
            else
            {
                EmitCode.Cast(cm, km.KNumber, K);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, PlusBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, ModuloBip);
                EmitCode.Down(cm);
                EmitCode.Cast(cm, K, km.KNumber);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, K, x);
                EmitCode.Up(cm);
                EmitCode.ValNumber(cm, (uint)instanceCount);
                EmitCode.Up(cm);
                EmitCode.ValNumber(cm, 1);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }

            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);

        save = ImperativeFunctions.Begin(cm, DecrementFnIname(cm, K));
        {
            var lvX = LocalVariables.NewOtherParameter(cm, Str.Literal("x"));
            LocalVariables.SetKind(cm, lvX, K);
            var x = LocalVariables.Declare(cm, lvX);

            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);

            if (instanceCount <= 1)
                EmitCode.ValSymbol(cm, K, x);
            else if (IsNonstandardEnumeration(cm, K) != 0)
            {
                EmitCode.Call(cm, Hierarchy.Find(cm, PrevEnumValHl));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, K, x);
                EmitCode.ValIname(cm, km.KValue, InstancesArrayIname(cm, K));
                EmitCode.Up(cm);
            }
            else
            {
                EmitCode.Cast(cm, km.KNumber, K);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, PlusBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, ModuloBip);
                EmitCode.Down(cm);

                if (instanceCount > 2)
                {
                    EmitCode.Inv(cm, PlusBip);
                    EmitCode.Down(cm);
                    EmitCode.Cast(cm, K, km.KNumber);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, K, x);
                    EmitCode.Up(cm);
                    EmitCode.ValNumber(cm, (uint)instanceCount - 2);
                    EmitCode.Up(cm);
                }
                else
                {
                    EmitCode.Cast(cm, K, km.KNumber);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, K, x);
                    EmitCode.Up(cm);
                }

                EmitCode.ValNumber(cm, (uint)instanceCount);
                EmitCode.Up(cm);
                EmitCode.ValNumber(cm, 1);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }

            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);
    }

    private static void CompileRandomValueFn(CompilerModule cm, Kind K)
    {
        var km = cm.Kinds;
        var KValue = km.KValue;
        var save = ImperativeFunctions.Begin(cm, RandomValueFnIname(cm, K));
        var a_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("a"));
        var b_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("b"));

        if (IsNonstandardEnumeration(cm, K) != 0)
        {
            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, RandomEnumValHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, InstancesArrayIname(cm, K));
            EmitCode.ValSymbol(cm, KValue, a_s);
            EmitCode.ValSymbol(cm, KValue, b_s);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, AndBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, a_s);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, b_s);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            var N = LiteralPatterns.FiniteExtent(cm, K);
            if (N > 0)
            {
                EmitCode.Inv(cm, MinusBip);
                EmitCode.Down(cm);
            }
            EmitCode.Inv(cm, RandomBip);
            EmitCode.Down(cm);
            if (N > 0)
                EmitCode.ValNumber(cm, (uint)N);
            else if (KindsBehaviour.IsQuasinumerical(km, K))
                EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, MaxPositiveNumberHl));
            else
                EmitCode.ValNumber(cm, (uint)EnumerationSize(cm, K));
            EmitCode.Up(cm);
            if (N > 0)
            {
                EmitCode.ValNumber(cm, 1);
                EmitCode.Up(cm);
            }
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, a_s);
            EmitCode.ValSymbol(cm, KValue, b_s);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, b_s);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, GtBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, a_s);
            EmitCode.ValSymbol(cm, KValue, b_s);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            EmitRandomInRange(cm, b_s, a_s);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            EmitRandomInRange(cm, a_s, b_s);
            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);
    }

    /// <summary>The expression <c>smaller + random(MAX_POSITIVE_NUMBER) % (larger - smaller + 1)</c>.</summary>
    private static void EmitRandomInRange(CompilerModule cm, InterSymbol? smaller, InterSymbol? larger)
    {
        var KValue = cm.Kinds.KValue;
        EmitCode.Inv(cm, PlusBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, smaller);
        EmitCode.Inv(cm, ModuloBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, RandomBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, MaxPositiveNumberHl));
        EmitCode.Up(cm);
        EmitCode.Inv(cm, PlusBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, MinusBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, larger);
        EmitCode.ValSymbol(cm, KValue, smaller);
        EmitCode.Up(cm);
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void CompileIndexingFn(CompilerModule cm, Kind K)
    {
        var KValue = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, IndexingFnIname(cm, K));
        var a_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("a"));

        if (IsNonstandardEnumeration(cm, K) != 0)
        {
            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, IndexOfEnumValHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, InstancesArrayIname(cm, K));
            EmitCode.ValSymbol(cm, KValue, a_s);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, OrBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, LtBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, a_s);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, GtBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, a_s);
            EmitCode.ValNumber(cm, (uint)EnumerationSize(cm, K));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, a_s);
            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);
    }

    private static void CompileDefaultValueFn(CompilerModule cm, KindConstructor kc)
    {
        var km = cm.Kinds;
        var save = ImperativeFunctions.Begin(cm, DefaultValueFnIname(cm, kc));
        var sk_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("sk"));
        EmitCode.Inv(cm, ReturnBip);
        EmitCode.Down(cm);
        if (KindConstructors.UsesBlockValues(km, kc))
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, CreatepvHl));
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, km.KValue, sk_s);
            EmitCode.Up(cm);
        }
        else
        {
            if (IsSubkindOfObject(cm, kc) != 0)
                EmitCode.ValFalse(cm);
            else
                DefaultValues.Val(cm, KindsOps.BaseConstruction(km, kc), Wordings.EmptyWording, "default value");
        }
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);
    }

    private static void CompileEnumerationPrintingFn(CompilerModule cm, Kind K)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var KValue = km.KValue;
        var save = ImperativeFunctions.Begin(cm, PrintingFnIname(cm, K));
        var value_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("value"));

        EmitCode.Inv(cm, SwitchBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, value_s);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        foreach (var I in Instances.LoopOverInstances(cm, K))
        {
            EmitCode.Inv(cm, CaseBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, RTInstances.ValueIname(cm, I));
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, PrintBip);
            EmitCode.Down(cm);
            var CT = Str.New();
            var NW = Instances.GetNameInPlay(cm, I, 0);
            for (var k = Wordings.FirstWn(NW); k <= Wordings.LastWn(NW); k++)
            {
                TranscodeText.FromWideString(cm, CT, cm.Words.Lexer.WordRawText(k), ValuesModule.CtRaw);
                if (k < Wordings.LastWn(NW)) f.WriteTo(CT, " ");
            }
            EmitCode.ValText(cm, CT);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Inv(cm, DefaultBip);
        EmitCode.Down(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, PrintBip);
        EmitCode.Down(cm);
        var DT = Str.New();
        var W = KindsBehaviour.GetName(km, K, false);
        f.WriteTo(DT, "<illegal ");
        if (Wordings.Nonempty(W)) f.WriteTo(DT, "%W", W);
        else f.WriteTo(DT, "value");
        f.WriteTo(DT, ">");
        EmitCode.ValText(cm, DT);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        ImperativeFunctions.End(cm, save);
    }

    private static void CompileQuasinumericalPrintingFn(CompilerModule cm, Kind K)
    {
        var printingRuleName = PrintingFnIname(cm, K);
        if (LiteralPatterns.ListOfLiteralForms(cm, K) is not null)
            RTLiteralPatterns.PrintingRoutine(cm, printingRuleName, LiteralPatterns.ListOfLiteralForms(cm, K));
        else
        {
            var save = ImperativeFunctions.Begin(cm, printingRuleName);
            var value_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("value"));
            EmitCode.Inv(cm, PrintBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
            EmitCode.Up(cm);
            ImperativeFunctions.End(cm, save);
        }
    }

    private static void CompileOtherPrintingFn(CompilerModule cm, Kind K)
    {
        var printingRuleName = PrintingFnIname(cm, K);
        var save = ImperativeFunctions.Begin(cm, printingRuleName);
        var value_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("value"));
        var C = Str.New();
        cm.Foundation.WriteTo(C, "weak kind ID: %n\n", RTKindIDs.WeakIname(cm, K));
        EmitCode.Comment(cm, C);
        EmitCode.Inv(cm, PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, value_s);
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);
    }

    private static void CompileIndexMetadata(CompilerModule cm, KindConstructor kc, Kind K, PackageRequest? pack)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        if (KindsBehaviour.IsSubkindOfObject(km, K))
        {
            var W = KindsBehaviour.GetName(km, K, false);
            if (Wordings.Nonempty(W))
            {
                var temp = Str.New();
                f.WriteTo(temp, "kind_%N", Wordings.FirstWn(W));
                if (cm.Html.DocReferences.ValidateIfPossible(temp))
                    KindsBehaviour.SetDocumentationReference(K, temp);
            }
        }
        var DR = KindsBehaviour.GetDocumentationReference(K);
        if (Str.Len(DR) > 0)
            Hierarchy.ApplyMetadata(cm, pack, KindDocumentationMdHl, DR);

        if (KindsOps.IsProperConstructor(K))
        {
            var CONS = Str.New();
            var con = KindsOps.GetConstruct(K)!;
            var a = KindConstructors.Arity(con);
            if (a == 2 && KindConstructors.Variance(con, 0) == KindConstructors.Variance(con, 1))
                a = 1;
            for (var i = 0; i < a; i++)
            {
                if (i > 0) f.WriteTo(CONS, ", ");
                if (KindConstructors.Variance(con, i) > 0)
                    f.WriteTo(CONS, "covariant");
                else
                    f.WriteTo(CONS, "contravariant");
                if (a > 1) f.WriteTo(CONS, " in %c", (uint)('K' + i));
            }
            Hierarchy.ApplyMetadata(cm, pack, KindIndexVarianceMdHl, CONS);
        }
        Hierarchy.ApplyMetadataFromNumber(cm, pack, KindIndexPriorityMdHl,
            (uint)KindsBehaviour.GetIndexPriority(K));
        if (EnumerationSize(cm, K) == 0 && KindsBehaviour.IndexedGreyIfEmpty(K))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, KindShadedMdHl, 1);

        var IDV = Str.New();
        foreach (var I in Instances.LoopOverInstances(cm, K))
        {
            Instances.WriteName(cm, IDV, I);
            break;
        }
        if (Str.Len(IDV) == 0)
        {
            var text = KindsBehaviour.GetIndexDefaultValue(K);
            if (Str.Eq(text, Str.Literal("<0-in-literal-pattern>")))
            {
                if (LiteralPatterns.ListOfLiteralForms(cm, K) is not null)
                    LiteralPatterns.IndexValue(cm, IDV, LiteralPatterns.ListOfLiteralForms(cm, K), 0);
                else
                    f.WriteTo(IDV, "--");
            }
            else if (Str.Eq(text, Str.Literal("<first-constant>")))
                f.WriteTo(IDV, "--");
            else
                f.WriteTo(IDV, "%S", text);
        }
        Hierarchy.ApplyMetadata(cm, pack, KindIndexDefaultMdHl, IDV);

        if (KindsBehaviour.IsQuasinumerical(km, K) && !KindsOps.IsIntermediate(km, K))
        {
            var OUT = Str.New();
            if (KindsOps.Eq(K, km.KNumber)) f.WriteTo(OUT, "1");
            else
            {
                var p = KindsBehaviour.GetIndexMinimumValue(K);
                if (Str.Len(p) > 0) f.WriteTo(OUT, "%S", p);
                else LiteralPatterns.IndexValue(cm, OUT, LiteralPatterns.ListOfLiteralForms(cm, K), 1);
            }
            Hierarchy.ApplyMetadata(cm, pack, MinValIndexMdHl, OUT);
            Str.Clear(OUT);
            if (KindsOps.Eq(K, km.KNumber))
            {
                if (TargetVMs.Is16Bit(Task.Vm(cm))) f.WriteTo(OUT, "32767");
                else f.WriteTo(OUT, "2147483647");
            }
            else
            {
                var p = KindsBehaviour.GetIndexMaximumValue(K);
                if (Str.Len(p) > 0) f.WriteTo(OUT, "%S", p);
                else
                {
                    if (TargetVMs.Is16Bit(Task.Vm(cm)))
                        LiteralPatterns.IndexValue(cm, OUT, LiteralPatterns.ListOfLiteralForms(cm, K), 32767);
                    else
                        LiteralPatterns.IndexValue(cm, OUT, LiteralPatterns.ListOfLiteralForms(cm, K), 2147483647);
                }
            }
            Hierarchy.ApplyMetadata(cm, pack, MaxValIndexMdHl, OUT);
            Str.Clear(OUT);

            var D = Str.New();
            if (!KindsDimensions.Dimensionless(km, K))
            {
                var deriv = KindsBehaviour.GetDimensionalForm(km, K);
                KindsDimensions.IndexUnitSequence(km, D, deriv, true);
            }
            Hierarchy.ApplyMetadata(cm, pack, DimensionsIndexMdHl, D);
        }
        if (LiteralPatterns.ListOfLiteralForms(cm, K) is not null)
        {
            var LF = Str.New();
            LiteralPatterns.IndexAll(cm, LF, K);
            Hierarchy.ApplyMetadata(cm, pack, KindIndexNotationMdHl, LF);
        }
        RTInferences.Index(cm, pack, KindBriefInferencesMdHl, KindSubjects.FromKind(cm, K), 1);
        RTInferences.Index(cm, pack, KindInferencesMdHl, KindSubjects.FromKind(cm, K), 0);
    }

    /// <summary>Upstream's <c>IndexUtilities::dequote</c>, from the index module.</summary>
    private static void Dequote(CompilerModule cm, TextStream? OUT, WideText p)
    {
        if (p[0] == 0 || p[1] == 0) return;
        for (var i = 1; p[i + 1] != 0; i++)
        {
            var c = p[i];
            if (c == '"') cm.Foundation.WriteTo(OUT, "&quot;");
            else Streams.PutC(c, OUT);
        }
    }

    public static void IndexName(CompilerModule cm, TextStream? OUT, Kind? K, int plural)
    {
        var f = cm.Foundation;
        var W = KindsBehaviour.GetName(cm.Kinds, K, plural != 0);
        if (!Wordings.Nonempty(W)) return;
        if (!KindsOps.IsProperConstructor(K))
        {
            f.WriteTo(OUT, "%W", W);
            return;
        }
        var lexer = cm.Words.Lexer;
        var voc = cm.Words.Vocabulary;
        int length = Wordings.Length(W), w1 = Wordings.FirstWn(W);
        var tinted = true;
        int firstStroke = -1, lastStroke = -1;
        for (var i = 0; i < length; i++)
        {
            if (lexer.Word(w1 + i) == voc.StrokeV)
            {
                if (firstStroke == -1) firstStroke = i;
                lastStroke = i;
            }
        }
        int from = 0, to = length - 1;
        if (lastStroke >= 0) from = lastStroke + 1; else tinted = false;
        if (tinted) f.Html.BeginSpan(OUT, Str.Literal("indexgrey"));
        for (var i = from; i <= to; i++)
        {
            var untinted = false;
            for (var j = 0; j < firstStroke; j++)
                if (lexer.Word(w1 + j) == lexer.Word(w1 + i))
                    untinted = true;
            if (untinted) f.Html.EndSpan(OUT);
            if (i > from) f.WriteTo(OUT, " ");
            if (lexer.Word(w1 + i) == cm.Words.LoadPreform.CapitalKV) f.WriteTo(OUT, "K");
            else if (lexer.Word(w1 + i) == cm.Words.LoadPreform.CapitalLV) f.WriteTo(OUT, "L");
            else f.WriteTo(OUT, "%V", lexer.Word(w1 + i));
            if (untinted) f.Html.BeginSpan(OUT, Str.Literal("indexgrey"));
        }
        if (tinted) f.Html.EndSpan(OUT);
    }

    public static void ApplyMultiplicationRuleMetadata(CompilerModule cm)
    {
        var f = cm.Foundation;
        foreach (var (L, R, O, wn) in KindsDimensions.LoopOverMultiplications(cm.Kinds))
        {
            var pack = Hierarchy.CompletionPackage(cm, MultiplicationRuleHap);
            if (wn >= 0) Hierarchy.ApplyMetadataFromNumber(cm, pack, SetAtMdHl, (uint)wn);
            var OUT = Str.New();
            f.WriteTo(OUT, "%u", L);
            Hierarchy.ApplyMetadata(cm, pack, LeftOperandMdHl, OUT);
            Str.Clear(OUT);
            f.WriteTo(OUT, "%u", R);
            Hierarchy.ApplyMetadata(cm, pack, RightOperandMdHl, OUT);
            Str.Clear(OUT);
            f.WriteTo(OUT, "%u", O);
            Hierarchy.ApplyMetadata(cm, pack, ResultMdHl, OUT);
            Str.Clear(OUT);
            LiteralPatterns.IndexBenchmarkValue(cm, OUT, L);
            Hierarchy.ApplyMetadata(cm, pack, LeftOperandBmMdHl, OUT);
            Str.Clear(OUT);
            LiteralPatterns.IndexBenchmarkValue(cm, OUT, R);
            Hierarchy.ApplyMetadata(cm, pack, RightOperandBmMdHl, OUT);
            Str.Clear(OUT);
            LiteralPatterns.IndexBenchmarkValue(cm, OUT, O);
            Hierarchy.ApplyMetadata(cm, pack, ResultBmMdHl, OUT);
        }
    }

    public static void CompilePermissions(CompilerModule cm)
    {
        foreach (var kc in cm.Foundation.Memory.LoopOver<KindConstructor>())
        {
            if (kc == cm.Kinds.ConKindVariable || kc == cm.Kinds.ConIntermediate) continue;
            CompilePermissionsR(cm, kc);
        }
    }

    public static void CompilePermissionsR(CompilerModule cm, KindConstructor? kc)
    {
        var kccd = Data(cm, kc);
        if (kccd.PermissionsEmitted != 0) return;
        kccd.PermissionsEmitted = 1;
        var K = KindsOps.BaseConstruction(cm.Kinds, kc);
        if (RTKindDeclarations.BaseRepresentedInInter(cm, K) != 0)
        {
            var S = Latticework.Super(cm.Kinds, K);
            if (S is not null) CompilePermissionsR(cm, KindsOps.GetConstruct(S));
            RTPropertyPermissions.EmitKindPermissions(cm, K);
            RTPropertyValues.CompileValuesForKind(cm, K);
        }
    }
}
