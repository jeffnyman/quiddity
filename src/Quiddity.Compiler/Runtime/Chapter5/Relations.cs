// Ported from Inform 7, runtime module: Chapter 5/Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;
using CalcBPs = Quiddity.Calculus.BinaryPredicates;

/// <summary>Upstream's <c>bp_compilation_data</c>.</summary>
public sealed class BpCompilationData
{
    public PackageRequest? BpPackage;
    public InterName? DataIname;
    public InterName? HandlerIname;
    public InterName? InitialiserIname;
    public int RecordNeeded;
    public int FastRouteFinding;
    public RelationGuard? Guarding;
}

/// <summary>Upstream's <c>relation_guard</c>.</summary>
public sealed class RelationGuard : Allocated
{
    public BinaryPredicate? Guarding;
    public Kind? CheckL;
    public Kind? CheckR;
    public I6Schema? InnerTest;
    public I6Schema? InnerMakeTrue;
    public I6Schema? InnerMakeFalse;
    public I6Schema? F0;
    public I6Schema? F1;
    public InterName? GuardF0Iname;
    public InterName? GuardF1Iname;
    public InterName? GuardTestIname;
    public InterName? GuardMakeTrueIname;
    public InterName? GuardMakeFalseIname;
}

public sealed partial class RuntimeModule
{
    public int WordCompiled; // word_compiled
    public int BitCounter; // bit_counter
    public int WordsCompiled; // words_compiled
    public int[]? RelationIndices; // relation_indices
}

/// <summary>To compile the relations submodule (upstream's <c>RTRelations::</c>).</summary>
public static partial class RTRelations
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Relations.w";

    private static BpCompilationData Cd(BinaryPredicate bp) => (BpCompilationData)bp.CompilationData!;

    public static void DefBit(CompilerModule cm, int id, uint val)
    {
        var iname = Hierarchy.Find(cm, id);
        Hierarchy.MakeAvailable(cm, iname);
        Emit.NamedNumericConstantHex(cm, iname, val);
    }

    public static void CompileGenericConstants(CompilerModule cm)
    {
        DefBit(cm, RelsSymmetricHl, 0x8000);
        DefBit(cm, RelsEquivalenceHl, 0x4000);
        DefBit(cm, RelsXUniqueHl, 0x2000);
        DefBit(cm, RelsYUniqueHl, 0x1000);
        DefBit(cm, RelsTestHl, 0x0800);
        DefBit(cm, RelsAssertTrueHl, 0x0400);
        DefBit(cm, RelsAssertFalseHl, 0x0200);
        DefBit(cm, RelsShowHl, 0x0100);
        DefBit(cm, RelsRouteFindHl, 0x0080);
        DefBit(cm, RelsRouteFindCountHl, 0x0040);
        DefBit(cm, RelsLookupAnyHl, 0x0008);
        DefBit(cm, RelsLookupAllXHl, 0x0004);
        DefBit(cm, RelsLookupAllYHl, 0x0002);
        DefBit(cm, RelsListHl, 0x0001);
        DefBit(cm, TtfSumHl, (0x0800 + 0x0400 + 0x0200));
        if (TargetVMs.Is16Bit(Task.Vm(cm)))
            DefBit(cm, RelBlockHeaderHl, 0x100 * 5 + 13);
        else
            DefBit(cm, RelBlockHeaderHl, (0x100 * 6 + 13) * 0x10000);
    }

    public static BpCompilationData? NewCompilationData(CompilerModule cm, BinaryPredicate? bp) =>
        new()
        {
            BpPackage = null,
            DataIname = null,
            HandlerIname = null,
            InitialiserIname = null,
            RecordNeeded = 0,
            FastRouteFinding = 0,
            Guarding = null,
        };

    public static PackageRequest? Package(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp is null) InternalErrorException.Raise("null bp", "inform7/runtime-module/Chapter 5/Relations.w", 78);
        Cd(bp!).BpPackage ??= Hierarchy.LocalPackageTo(cm, RelationsHap, bp!.BpCreatedAt);
        return Cd(bp!).BpPackage;
    }

    public static void MarkAsNeeded(CompilerModule cm, BinaryPredicate? bp) => Iname(cm, bp);

    public static InterName? Iname(CompilerModule cm, BinaryPredicate? bp)
    {
        Cd(bp!).RecordNeeded = 1;
        Cd(bp!).DataIname ??= Hierarchy.MakeInameIn(cm, RelationRecordHl, Package(cm, bp));
        return Cd(bp!).DataIname;
    }

    public static InterName? InitialiserIname(CompilerModule cm, BinaryPredicate? bp)
    {
        Cd(bp!).InitialiserIname ??= Hierarchy.MakeInameIn(cm, RelationInitialiserFnHl, Package(cm, bp));
        return Cd(bp!).InitialiserIname;
    }

    public static InterName? HandlerIname(CompilerModule cm, BinaryPredicate? bp)
    {
        Cd(bp!).HandlerIname ??= Hierarchy.MakeInameIn(cm, HandlerFnHl, Package(cm, bp));
        return Cd(bp!).HandlerIname;
    }

    public static void UseFrf(CompilerModule cm, BinaryPredicate? bp)
    {
        Cd(bp!).FastRouteFinding = 1;
        Cd(bp!.Reversal!).FastRouteFinding = 1;
    }

    public static void Guard(CompilerModule cm, BinaryPredicate? bp, RelationGuard? rg) =>
        Cd(bp!).Guarding = rg;

    public static int Minimal(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp is null) return 0;
        var c = cm.Calculus;
        if ((bp == c.REquality) || (bp.Reversal == c.REquality)) return 1;
        if ((bp == cm.Assertions.RMeaning) || (bp.Reversal == cm.Assertions.RMeaning)) return 1;
        if ((bp == cm.Knowledge.RProvision) || (bp.Reversal == cm.Knowledge.RProvision)) return 1;
        if ((bp == cm.Assertions.RUniversal) || (bp.Reversal == cm.Assertions.RUniversal)) return 1;
        return 0;
    }

    public static void Compile(CompilerModule cm)
    {
        if (cm.Calculus.REmpty is not null)
        {
            var iname = Hierarchy.Find(cm, MeaninglessRrHl);
            Emit.InameConstant(cm, iname, cm.Kinds.KValue, Iname(cm, cm.Calculus.REmpty));
            Hierarchy.MakeAvailable(cm, iname);
        }

        foreach (var bp in cm.Foundation.Memory.LoopOver<BinaryPredicate>())
        {
            if (Cd(bp).RecordNeeded != 0)
            {
                var desc = Str.New();
                cm.Foundation.WriteTo(desc, "relation %A", bp.RelationName);
                Sequence.QueueAt(cm, CompilationAgent, bp, desc, bp.BpCreatedAt);
                if (Cd(bp).Guarding is not null)
                {
                    var desc2 = Str.New();
                    cm.Foundation.WriteTo(desc2, "relation guard for %A", bp.RelationName);
                    Sequence.QueueAt(cm, GuardCompilationAgent, Cd(bp).Guarding, desc2, bp.BpCreatedAt);
                }
            }
            if ((Cd(bp).RecordNeeded != 0) || (bp.RightWayRound))
            {
                var mdesc = Str.New();
                cm.Foundation.WriteTo(mdesc, "relation metadata for %A", bp.RelationName);
                Sequence.QueueAt(cm, MetadataAgent, bp, mdesc, bp.BpCreatedAt);
            }
        }
    }

    public static void MetadataAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var bp = (BinaryPredicate)t!.Data!;
        var pack = Package(cm, bp);
        var idIname = Hierarchy.MakeInameIn(cm, RelationIdHl, pack);
        Emit.NumericConstant(cm, idIname, 0);
        if (Cd(bp).RecordNeeded != 0)
        {
            var mdIname = Hierarchy.MakeInameIn(cm, RelationValueMdHl, pack);
            Emit.InameConstant(cm, mdIname, cm.Kinds.KValue, Iname(cm, bp));
        }
        var desc = Str.New();
        BinaryPredicateFamilies.DescribeForIndex(desc, bp);
        if (Str.Len(desc) > 0)
            Hierarchy.ApplyMetadata(cm, pack, RelationDescriptionMdHl, desc);
        var name = Str.New();
        cm.Foundation.WriteTo(name, "%A", bp.RelationName);
        if (Str.Len(name) > 0)
            Hierarchy.ApplyMetadata(cm, pack, RelationNameMdHl, name);
        for (var i = 0; i < 2; i++)
        {
            var details = Str.New();
            BPTerms.Index(cm.Calculus, details, in bp.TermDetails[i]);
            if (Str.Len(details) > 0)
                Hierarchy.ApplyMetadata(cm, pack,
                    (i == 0) ? RelationTerm0MdHl : RelationTerm1MdHl, details);
        }
        Hierarchy.ApplyMetadataFromNumber(cm, pack, RelationAtMdHl,
            (uint)Wordings.FirstWn(Node.GetText(bp.BpCreatedAt)));
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var bp = (BinaryPredicate)t!.Data!;
        var pack = Package(cm, bp);
        InterName? handler = null;

        if (ExplicitRelations.StoredDynamically(cm, bp) == 0)
            handler = CompileHandler(cm, bp);
        if (bp.RightWayRound)
        {
            if (ExplicitRelations.StoredDynamically(cm, bp) != 0)
            {
                CompileInitialiser(cm, bp);
                CompileCreator(cm, bp, pack);
            }
            else
            {
                var f = ExplicitRelations.GetFormOfRelation(cm, bp);
                if ((f == AssertionsModule.RelationVtoV) || (f == AssertionsModule.RelationSymVtoV))
                    CompileVtovStorage(cm, bp);
            }
            if (bp.RelationFamily == cm.Assertions.ByFunctionBpFamily)
            {
                var D = (ByFunctionBpData)bp.FamilySpecific!;
                CompileFunctionToDecide(cm, D.BpByRoutineIname,
                    D.ConditionDefnText, bp.TermDetails[0], bp.TermDetails[1]);
            }
        }
        CompileMetadataArray(cm, bp, pack, handler);
    }

    private static void CompileInitialiser(CompilerModule cm, BinaryPredicate bp)
    {
        var save = ImperativeFunctions.Begin(cm, InitialiserIname(cm, bp));
        var rtiname = Hierarchy.Find(cm, RelationtestHl);
        foreach (var i in Inferences.PositiveKnowledgeLoop(cm, RelationSubjects.FromBp(cm, bp), cm.Knowledge.RelationInf))
        {
            ParseNode? spec0 = null, spec1 = null;
            RelationInferences.GetTermSpecs(cm, i, ref spec0, ref spec1);
            EmitCode.Call(cm, rtiname);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KValue, Iname(cm, bp));
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, RelsAssertTrueHl));
            CompileValues.ToCodeVal(cm, spec0);
            CompileValues.ToCodeVal(cm, spec1);
            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);
    }

    private static void CallWithTrue(CompilerModule cm, int hl, BinaryPredicate bp)
    {
        EmitCode.Call(cm, Hierarchy.Find(cm, hl));
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Iname(cm, bp));
        EmitCode.ValTrue(cm);
        EmitCode.Up(cm);
    }

    private static void CompileCreator(CompilerModule cm, BinaryPredicate bp, PackageRequest? pack)
    {
        var iname = Hierarchy.MakeInameIn(cm, RelationCreatorFnHl, pack);
        var save = ImperativeFunctions.Begin(cm, iname);
        LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("i"), Str.Literal("loop counter"));
        LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("rel"), Str.Literal("new relation"));

        EmitCode.Call(cm, Hierarchy.Find(cm, CreatepvHl));
        EmitCode.Down(cm);
        RTKindIDs.EmitStrongIDAsVal(cm, CalcBPs.Kind(cm.Calculus, bp));
        EmitCode.ValIname(cm, cm.Kinds.KValue, Iname(cm, bp));
        EmitCode.Up(cm);

        EmitCode.Call(cm, Hierarchy.Find(cm, RelationTyNameHl));
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Iname(cm, bp));
        var A = Str.New();
        cm.Foundation.WriteTo(A, "%A", bp.RelationName);
        EmitCode.ValText(cm, A);
        EmitCode.Up(cm);

        switch (ExplicitRelations.GetFormOfRelation(cm, bp))
        {
            case AssertionsModule.RelationOtoO:
                CallWithTrue(cm, RelationTyOtooadjectiveHl, bp);
                break;
            case AssertionsModule.RelationOtoV:
                CallWithTrue(cm, RelationTyOtovadjectiveHl, bp);
                break;
            case AssertionsModule.RelationVtoO:
                CallWithTrue(cm, RelationTyVtooadjectiveHl, bp);
                break;
            case AssertionsModule.RelationSymOtoO:
                CallWithTrue(cm, RelationTyOtooadjectiveHl, bp);
                CallWithTrue(cm, RelationTySymmetricadjectiveHl, bp);
                break;
            case AssertionsModule.RelationEquiv:
                CallWithTrue(cm, RelationTyEquivalenceadjectiveHl, bp);
                break;
            case AssertionsModule.RelationVtoV: break;
            case AssertionsModule.RelationSymVtoV:
                CallWithTrue(cm, RelationTySymmetricadjectiveHl, bp);
                break;
        }
        EmitCode.Inv(cm, Primitives.Indirect0vBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, InitialiserIname(cm, bp));
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);
        var mdIname = Hierarchy.MakeInameIn(cm, RelationCreatorMdHl, pack);
        Emit.InameConstant(cm, mdIname, cm.Kinds.KValue, iname);
    }

    private static void CompileMetadataArray(CompilerModule cm, BinaryPredicate bp, PackageRequest? pack, InterName? handler)
    {
        var save = EmitArrays.BeginUnchecked(cm, Iname(cm, bp));
        if (ExplicitRelations.StoredDynamically(cm, bp) != 0)
        {
            EmitArrays.NumericEntry(cm, 1);
        }
        else
        {
            TheHeap.EmitBlockValueHeader(cm, CalcBPs.Kind(cm.Calculus, bp), 0, 8);
            EmitArrays.NullEntry(cm);
            EmitArrays.NullEntry(cm);
            // Write the name field of the relation record
            var NF = Str.New();
            cm.Foundation.WriteTo(NF, "%A relation", bp.RelationName);
            EmitArrays.TextEntry(cm, NF);
            WritePermissionsField(cm, bp, pack);
            WriteStorageField(cm, bp);
            // Write the kind field of the relation record
            RTKindIDs.StrongIDArrayEntry(cm, CalcBPs.Kind(cm.Calculus, bp));
            // Write the handler field of the relation record
            EmitArrays.InameEntry(cm, handler);
            // Write the description field of the relation record
            var DF = Str.New();
            if (ExplicitRelations.GetFormOfRelation(cm, bp) == AssertionsModule.RelationImplicit)
                cm.Foundation.WriteTo(DF, "%S", CalcBPs.GetLogName(bp));
            else TranscodeText.FromText(cm, DF, Node.GetText(bp.BpCreatedAt));
            EmitArrays.TextEntry(cm, DF);
        }
        EmitArrays.End(cm, save);
    }

    private static void FullSuite(CompilerModule cm)
    {
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsAssertTrueHl));
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsAssertFalseHl));
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsShowHl));
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsRouteFindHl));
    }

    private static void WritePermissionsField(CompilerModule cm, BinaryPredicate bp, PackageRequest? pack)
    {
        var dbp = bp;
        if (bp.RightWayRound == false) dbp = bp.Reversal!;
        var bmSymb = Hierarchy.MakeInameIn(cm, AbilitiesHl, pack);
        var saveSum = EmitArrays.BeginSumConstant(cm, bmSymb, cm.Kinds.KValue);
        if (Hierarchy.Find(cm, RelsTestHl) is null) InternalErrorException.Raise("no RELS symbols yet", "inform7/runtime-module/Chapter 5/Relations.w", 369);
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsTestHl));
        if (Minimal(cm, bp) == 0)
        {
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsLookupAnyHl));
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsLookupAllXHl));
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsLookupAllXHl));
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsListHl));
        }
        switch (ExplicitRelations.GetFormOfRelation(cm, dbp))
        {
            case AssertionsModule.RelationImplicit:
                if ((Minimal(cm, bp) == 0) &&
                    (CalcBPs.CanBeMadeTrueAtRuntime(dbp)))
                {
                    EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsAssertTrueHl));
                    EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsAssertFalseHl));
                    EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsLookupAnyHl));
                }
                break;
            case AssertionsModule.RelationOtoO:
                EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsXUniqueHl));
                EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsYUniqueHl));
                FullSuite(cm); break;
            case AssertionsModule.RelationOtoV:
                EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsXUniqueHl));
                FullSuite(cm); break;
            case AssertionsModule.RelationVtoO:
                EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsYUniqueHl));
                FullSuite(cm); break;
            case AssertionsModule.RelationSymOtoO:
                EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsSymmetricHl));
                EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsXUniqueHl));
                EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsYUniqueHl));
                FullSuite(cm); break;
            case AssertionsModule.RelationEquiv:
                EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsEquivalenceHl));
                FullSuite(cm); break;
            case AssertionsModule.RelationVtoV:
                FullSuite(cm); break;
            case AssertionsModule.RelationSymVtoV:
                EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RelsSymmetricHl));
                FullSuite(cm); break;
            default:
                InternalErrorException.Raise("Binary predicate with unknown structural type", "inform7/runtime-module/Chapter 5/Relations.w", 408);
                break;
        }
        EmitArrays.End(cm, saveSum); /* of the summation, that is */
        EmitArrays.InameEntry(cm, bmSymb);
    }

    private static void WriteStorageField(CompilerModule cm, BinaryPredicate bp)
    {
        var dbp = bp;
        if (bp.RightWayRound == false) dbp = bp.Reversal!;
        if (bp.RelationFamily == cm.Assertions.ByFunctionBpFamily)
        {
            /* Field 0 is the function used to test the relation */
            var D = (ByFunctionBpData)dbp.FamilySpecific!;
            EmitArrays.InameEntry(cm, D.BpByRoutineIname);
        }
        else
        {
            switch (ExplicitRelations.GetFormOfRelation(cm, dbp))
            {
                case AssertionsModule.RelationImplicit: /* Field 0 is not used */
                    EmitArrays.NumericEntry(cm, 0);
                    break;
                case AssertionsModule.RelationOtoO:
                case AssertionsModule.RelationOtoV:
                case AssertionsModule.RelationVtoO:
                case AssertionsModule.RelationSymOtoO:
                case AssertionsModule.RelationEquiv: /* Field 0 is the property used for run-time storage */
                    EmitArrays.InameEntry(cm,
                        RTProperties.Iname(cm, ExplicitRelations.GetI6StorageProperty(cm, dbp)));
                    break;
                case AssertionsModule.RelationVtoV:
                case AssertionsModule.RelationSymVtoV:
                    {
                        /* Field 0 is the bitmap array used for run-time storage */
                        var ED = (ExplicitBpData)bp.FamilySpecific!;
                        if (ED.V2vBitmapIname is null) InternalErrorException.Raise("gaah", "inform7/runtime-module/Chapter 5/Relations.w", 445);
                        EmitArrays.InameEntry(cm, ED.V2vBitmapIname);
                        break;
                    }
            }
        }
    }

    /// <summary>The local variables of a relation handler function.</summary>
    private sealed class HandlerLocals
    {
        public InterSymbol? RrS, TaskS, XS, YS, Z1S, Z3S;
        public LocalVariable? XLv, YLv, Z1Lv, Z2Lv, Z3Lv, Z4Lv;
    }

    private static void Case(CompilerModule cm, int hl, Action body)
    {
        EmitCode.Inv(cm, Primitives.CaseBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, hl));
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        body();
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static InterName? CompileHandler(CompilerModule cm, BinaryPredicate bp)
    {
        var dbp = bp;
        if (bp.RightWayRound == false) { dbp = bp.Reversal!; }

        var handler = HandlerIname(cm, bp);
        var save = ImperativeFunctions.Begin(cm, handler);
        var h = new HandlerLocals();
        h.RrS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("rr"));
        h.TaskS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("task"));
        h.XLv = LocalVariables.NewOtherParameter(cm, Str.Literal("X"));
        h.YLv = LocalVariables.NewOtherParameter(cm, Str.Literal("Y"));
        h.XS = LocalVariables.Declare(cm, h.XLv);
        h.YS = LocalVariables.Declare(cm, h.YLv);
        h.Z1Lv = LocalVariables.NewInternalCommented(cm, Str.Literal("Z1"), Str.Literal("loop counter"));
        h.Z2Lv = LocalVariables.NewInternalCommented(cm, Str.Literal("Z2"), Str.Literal("loop counter"));
        h.Z3Lv = LocalVariables.NewInternalCommented(cm, Str.Literal("Z3"), Str.Literal("loop counter"));
        h.Z4Lv = LocalVariables.NewInternalCommented(cm, Str.Literal("Z4"), Str.Literal("loop counter"));
        h.Z1S = LocalVariables.Declare(cm, h.Z1Lv);
        LocalVariables.Declare(cm, h.Z2Lv);
        h.Z3S = LocalVariables.Declare(cm, h.Z3Lv);
        LocalVariables.Declare(cm, h.Z4Lv);

        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.SwitchBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, h.TaskS);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        Case(cm, RelsTestHl, () => TestTask(cm, bp, dbp, h));
        if (Minimal(cm, bp) != 0)
        {
            EmitCode.Inv(cm, Primitives.DefaultBip);
            EmitCode.Down(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            // The default case for minimal relations only
            EmitCode.Call(cm, Hierarchy.Find(cm, IssueusedabstractrelationHl));
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, h.TaskS);
            EmitCode.ValIname(cm, KV, Iname(cm, bp));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            Case(cm, RelsLookupAnyHl, () => LookupAnyTask(cm, dbp, h));
            Case(cm, RelsLookupAllXHl, () => LookupAllTask(cm, dbp, h, 0));
            Case(cm, RelsLookupAllYHl, () => LookupAllTask(cm, dbp, h, 1));
            Case(cm, RelsListHl, () => ListTask(cm, dbp, h));
            if (CalcBPs.CanBeMadeTrueAtRuntime(bp))
            {
                Case(cm, RelsAssertTrueHl, () => AssertTask(cm, dbp, h, BinaryPredicateFamilies.NowAtomTrueTask));
                Case(cm, RelsAssertFalseHl, () => AssertTask(cm, dbp, h, BinaryPredicateFamilies.NowAtomFalseTask));
            }
            InterName? shower = null;
            var par = 0;
            switch (ExplicitRelations.GetFormOfRelation(cm, dbp))
            {
                case AssertionsModule.RelationOtoO: shower = Hierarchy.Find(cm, RelationRshowotooHl); break;
                case AssertionsModule.RelationOtoV: shower = Hierarchy.Find(cm, RelationRshowotooHl); break;
                case AssertionsModule.RelationVtoO: shower = Hierarchy.Find(cm, RelationShowotooHl); break;
                case AssertionsModule.RelationSymOtoO: shower = Hierarchy.Find(cm, RelationShowotooHl); par = 1; break;
                case AssertionsModule.RelationEquiv: shower = Hierarchy.Find(cm, RelationShowequivHl); break;
                case AssertionsModule.RelationVtoV: shower = Hierarchy.Find(cm, RelationShowvtovHl); break;
                case AssertionsModule.RelationSymVtoV: shower = Hierarchy.Find(cm, RelationShowvtovHl); par = 1; break;
            }
            if (shower is not null)
            {
                var spar = par;
                Case(cm, RelsShowHl, () =>
                {
                    EmitCode.Inv(cm, Primitives.Indirect2vBip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KV, shower);
                    EmitCode.ValSymbol(cm, KV, h.RrS);
                    if (spar != 0) EmitCode.ValTrue(cm); else EmitCode.ValFalse(cm);
                    EmitCode.Up(cm);
                    EmitCode.Rtrue(cm);
                });
            }
            InterName? emptier = null;
            par = 0;
            switch (ExplicitRelations.GetFormOfRelation(cm, dbp))
            {
                case AssertionsModule.RelationOtoO: emptier = Hierarchy.Find(cm, RelationEmptyotooHl); break;
                case AssertionsModule.RelationOtoV: emptier = Hierarchy.Find(cm, RelationEmptyotooHl); break;
                case AssertionsModule.RelationVtoO: emptier = Hierarchy.Find(cm, RelationEmptyotooHl); break;
                case AssertionsModule.RelationSymOtoO: emptier = Hierarchy.Find(cm, RelationEmptyotooHl); par = 1; break;
                case AssertionsModule.RelationEquiv: emptier = Hierarchy.Find(cm, RelationEmptyequivHl); break;
                case AssertionsModule.RelationVtoV: emptier = Hierarchy.Find(cm, RelationEmptyvtovHl); break;
                case AssertionsModule.RelationSymVtoV: emptier = Hierarchy.Find(cm, RelationEmptyvtovHl); par = 1; break;
            }
            if (emptier is not null)
            {
                var epar = par;
                Case(cm, RelsEmptyHl, () =>
                {
                    EmitCode.Inv(cm, Primitives.ReturnBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.Indirect3Bip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KV, emptier);
                    EmitCode.ValSymbol(cm, KV, h.RrS);
                    if (epar != 0) EmitCode.ValTrue(cm); else EmitCode.ValFalse(cm);
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KV, h.XS);
                    EmitCode.ValNumber(cm, 1);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                });
            }
            InterName? router = null;
            var idFlag = 1;
            var follow = 0;
            switch (ExplicitRelations.GetFormOfRelation(cm, dbp))
            {
                case AssertionsModule.RelationOtoO: router = Hierarchy.Find(cm, OtovrelroutetoHl); follow = 1; break;
                case AssertionsModule.RelationOtoV: router = Hierarchy.Find(cm, OtovrelroutetoHl); follow = 1; break;
                case AssertionsModule.RelationVtoO: router = Hierarchy.Find(cm, VtoorelroutetoHl); follow = 1; break;
                case AssertionsModule.RelationVtoV:
                case AssertionsModule.RelationSymVtoV:
                    idFlag = 0;
                    router = Hierarchy.Find(cm, VtovrelroutetoHl);
                    break;
            }
            if (router is not null)
            {
                Case(cm, RelsRouteFindHl, () =>
                {
                    EmitCode.Inv(cm, Primitives.ReturnBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.Indirect3Bip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KV, router);
                    ExpandIdOperand(cm, h, idFlag);
                    EmitCode.ValSymbol(cm, KV, h.XS);
                    EmitCode.ValSymbol(cm, KV, h.YS);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                });
                Case(cm, RelsRouteFindCountHl, () =>
                {
                    EmitCode.Inv(cm, Primitives.ReturnBip);
                    EmitCode.Down(cm);
                    if (follow != 0)
                    {
                        EmitCode.Call(cm, Hierarchy.Find(cm, RelfollowvectorHl));
                        EmitCode.Down(cm);
                        EmitCode.Inv(cm, Primitives.Indirect3Bip);
                        EmitCode.Down(cm);
                        EmitCode.ValIname(cm, KV, router);
                        ExpandIdOperand(cm, h, idFlag);
                        EmitCode.ValSymbol(cm, KV, h.XS);
                        EmitCode.ValSymbol(cm, KV, h.YS);
                        EmitCode.Up(cm);
                        EmitCode.ValSymbol(cm, KV, h.XS);
                        EmitCode.ValSymbol(cm, KV, h.YS);
                        EmitCode.Up(cm);
                    }
                    else
                    {
                        EmitCode.Inv(cm, Primitives.Indirect4Bip);
                        EmitCode.Down(cm);
                        EmitCode.ValIname(cm, KV, router);
                        ExpandIdOperand(cm, h, idFlag);
                        EmitCode.ValSymbol(cm, KV, h.XS);
                        EmitCode.ValSymbol(cm, KV, h.YS);
                        EmitCode.ValTrue(cm);
                        EmitCode.Up(cm);
                    }
                    EmitCode.Up(cm);
                });
            }
        }
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Rfalse(cm);
        ImperativeFunctions.End(cm, save);
        return handler;
    }

    private static void AssertTask(CompilerModule cm, BinaryPredicate dbp, HandlerLocals h, int task)
    {
        var asch = Schemas.BlankAsch(cm.Calculus);
        var i6s = BinaryPredicateFamilies.GetSchema(task, dbp, asch);
        if (i6s is null) EmitCode.Rfalse(cm);
        else
        {
            CompileSchemas.FromLocalVariablesInVoidContext(cm, i6s, h.XLv, h.YLv);
            EmitCode.Rtrue(cm);
        }
    }

    private static void TestTask(CompilerModule cm, BinaryPredicate bp, BinaryPredicate dbp, HandlerLocals h)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        var asch = Schemas.BlankAsch(cm.Calculus);
        var i6s = BinaryPredicateFamilies.GetSchema(BinaryPredicateFamilies.TestAtomTask, dbp, asch);
        var adapted = 0;
        for (var j = 0; j < 2; j++)
        {
            var fnsc = CalcBPs.GetTermAsFnOfOther(bp, j);
            if (fnsc is not null)
            {
                if (j == 0)
                {
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KV, h.XS);
                    CompileSchemas.FromLocalVariablesInValContext(cm, fnsc, h.YLv, h.YLv);
                    EmitCode.Up(cm);
                    adapted = 1;
                }
                else
                {
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KV, h.YS);
                    CompileSchemas.FromLocalVariablesInValContext(cm, fnsc, h.XLv, h.XLv);
                    EmitCode.Up(cm);
                    adapted = 1;
                }
            }
        }
        if (adapted == 0)
        {
            if (i6s is null) EmitCode.ValFalse(cm);
            else CompileSchemas.FromLocalVariablesInValContext(cm, i6s, h.XLv, h.YLv);
        }
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Rtrue(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Rfalse(cm);
    }

    private static void ExpandIdOperand(CompilerModule cm, HandlerLocals h, int idFlag)
    {
        if (idFlag != 0)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, RlngetfHl));
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, h.RrS);
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, RrStorageHl));
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, h.RrS);
        }
    }

    private static void IfYIs(CompilerModule cm, HandlerLocals h, int hl, bool rtrue)
    {
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, h.YS);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, hl));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        if (rtrue) EmitCode.Rtrue(cm); else EmitCode.Rfalse(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void LookupAnyTask(CompilerModule cm, BinaryPredicate dbp, HandlerLocals h)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.IfelseBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.OrBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, h.YS);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RlanyGetXHl));
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, h.YS);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RlanyCanGetXHl));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        WriteRelsLookup(cm, dbp, h, 0);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        WriteRelsLookup(cm, dbp, h, 1);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void LookupAllTask(CompilerModule cm, BinaryPredicate dbp, HandlerLocals h, int t)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Call(cm, Hierarchy.Find(cm, ListOfTySetlengthHl));
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, h.YS);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);

        WriteRelsLookupList(cm, dbp, h, t);

        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, h.YS);
        EmitCode.Up(cm);
    }

    private static void ListTask(CompilerModule cm, BinaryPredicate dbp, HandlerLocals h)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Call(cm, Hierarchy.Find(cm, ListOfTySetlengthHl));
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, h.XS);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.IfelseBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, h.YS);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RlistAllXHl));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        WriteRelsLookupListAll(cm, dbp, h, 0);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, h.YS);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RlistAllYHl));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        WriteRelsLookupListAll(cm, dbp, h, 1);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, h.XS);
        EmitCode.Up(cm);
    }

    private static Kind? TermKindForLookup(CompilerModule cm, BinaryPredicate dbp, int t)
    {
        var K = CalcBPs.TermKind(cm.Calculus, dbp, t);
        if ((dbp == cm.If.RContainment) && (K is null)) K = cm.Kinds.KObject;
        if ((dbp == cm.Calculus.AHasBPredicate) && (K is null)) K = cm.Kinds.KObject;
        return K;
    }

    // The INDIRECT4 call testing the relation for (Z1, X) or (X, Z1)
    private static void TestPair(CompilerModule cm, BinaryPredicate dbp, HandlerLocals h, int t)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.Indirect4Bip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV, HandlerIname(cm, dbp));
        EmitCode.ValSymbol(cm, KV, h.RrS);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RelsTestHl));
        if (t == 0)
        {
            EmitCode.ValSymbol(cm, KV, h.Z1S);
            EmitCode.ValSymbol(cm, KV, h.XS);
        }
        else
        {
            EmitCode.ValSymbol(cm, KV, h.XS);
            EmitCode.ValSymbol(cm, KV, h.Z1S);
        }
        EmitCode.Up(cm);
    }

    private static void WriteRelsLookup(CompilerModule cm, BinaryPredicate dbp, HandlerLocals h, int t)
    {
        var KV = cm.Kinds.KValue;
        var K = TermKindForLookup(cm, dbp, t);
        if (Deferrals.HasFiniteDomain(cm, K) != 0)
        {
            var loopSchema = new I6Schema();
            if (CompileLoops.Schema(cm, loopSchema, K) != 0)
            {
                CompileSchemas.FromLocalVariablesInVoidContext(cm, loopSchema, h.Z1Lv, h.Z2Lv);
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                TestPair(cm, dbp, h, t);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                IfYIs(cm, h, RlanyCanGetXHl, true);
                IfYIs(cm, h, RlanyCanGetYHl, true);
                EmitCode.Inv(cm, Primitives.ReturnBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KV, h.Z1S);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
        }

        IfYIs(cm, h, RlanyCanGetXHl, false);
        IfYIs(cm, h, RlanyCanGetYHl, false);

        if (K is null) EmitCode.Rfalse(cm);
        else
        {
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, KinddefaultvalueHl));
            EmitCode.Down(cm);
            RTKindIDs.EmitStrongIDAsVal(cm, K);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    private static void WriteRelsLookupList(CompilerModule cm, BinaryPredicate dbp, HandlerLocals h, int t)
    {
        var KV = cm.Kinds.KValue;
        var K = TermKindForLookup(cm, dbp, t);
        if (Deferrals.HasFiniteDomain(cm, K) != 0)
        {
            var loopSchema = new I6Schema();
            if (CompileLoops.Schema(cm, loopSchema, K) != 0)
            {
                CompileSchemas.FromLocalVariablesInVoidContext(cm, loopSchema, h.Z1Lv, h.Z2Lv);
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                TestPair(cm, dbp, h, t);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Call(cm, Hierarchy.Find(cm, ListOfTyInsertitemHl));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KV, h.YS);
                EmitCode.ValSymbol(cm, KV, h.Z1S);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
        }
    }

    private static void WriteRelsLookupListAll(CompilerModule cm, BinaryPredicate dbp, HandlerLocals h, int t)
    {
        var KV = cm.Kinds.KValue;
        var KL = CalcBPs.TermKind(cm.Calculus, dbp, 0);
        var KR = CalcBPs.TermKind(cm.Calculus, dbp, 1);
        if ((dbp == cm.If.RContainment) && (KL is null)) KL = cm.Kinds.KObject;
        if ((dbp == cm.If.RContainment) && (KR is null)) KR = cm.Kinds.KObject;
        if ((dbp == cm.Calculus.AHasBPredicate) && (KL is null)) KL = cm.Kinds.KObject;
        if ((dbp == cm.Calculus.AHasBPredicate) && (KR is null)) KR = cm.Kinds.KObject;
        // Upstream tests the left domain twice here
        if ((Deferrals.HasFiniteDomain(cm, KL) != 0) && (Deferrals.HasFiniteDomain(cm, KL) != 0))
        {
            var loopSchemaL = new I6Schema();
            var loopSchemaR = new I6Schema();
            if ((CompileLoops.Schema(cm, loopSchemaL, KL) != 0) &&
                (CompileLoops.Schema(cm, loopSchemaR, KR) != 0))
            {
                CompileSchemas.FromLocalVariablesInVoidContext(cm, loopSchemaL, h.Z1Lv, h.Z2Lv);
                CompileSchemas.FromLocalVariablesInVoidContext(cm, loopSchemaR, h.Z3Lv, h.Z4Lv);

                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.Indirect4Bip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KV, HandlerIname(cm, dbp));
                EmitCode.ValSymbol(cm, KV, h.RrS);
                EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RelsTestHl));
                EmitCode.ValSymbol(cm, KV, h.Z1S);
                EmitCode.ValSymbol(cm, KV, h.Z3S);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Call(cm, Hierarchy.Find(cm, ListOfTyInsertitemHl));
                EmitCode.Down(cm);
                if (t == 0)
                {
                    EmitCode.ValSymbol(cm, KV, h.XS);
                    EmitCode.ValSymbol(cm, KV, h.Z1S);
                    EmitCode.ValFalse(cm);
                    EmitCode.ValNumber(cm, 0);
                    EmitCode.ValTrue(cm);
                }
                else
                {
                    EmitCode.ValSymbol(cm, KV, h.XS);
                    EmitCode.ValSymbol(cm, KV, h.Z3S);
                    EmitCode.ValFalse(cm);
                    EmitCode.ValNumber(cm, 0);
                    EmitCode.ValTrue(cm);
                }
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
        }
    }

    public static void DefaultValueOfRelationKind(CompilerModule cm, InterName? identifier, Kind? K)
    {
        var save = EmitArrays.BeginUnchecked(cm, identifier);
        TheHeap.EmitBlockValueHeader(cm, K, 0, 8);
        EmitArrays.NullEntry(cm);
        EmitArrays.NullEntry(cm);
        var DVT = Str.New();
        cm.Foundation.WriteTo(DVT, "default value of "); KindsTextual.Write(cm.Kinds, DVT, K);
        EmitArrays.TextEntry(cm, DVT);
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, TtfSumHl));
        EmitArrays.NumericEntry(cm, 0);
        RTKindIDs.StrongIDArrayEntry(cm, K);
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, EmptyrelationhandlerHl));
        EmitArrays.TextEntry(cm, DVT);
        EmitArrays.End(cm, save);
    }

    public static void BeginBitStream(CompilerModule cm)
    {
        cm.Runtime.WordCompiled = 0; cm.Runtime.BitCounter = 0; cm.Runtime.WordsCompiled = 0;
    }

    public static void CompileBit(CompilerModule cm, int b)
    {
        var r = cm.Runtime;
        r.WordCompiled += (b << r.BitCounter);
        r.BitCounter++;
        if (r.BitCounter == 16)
        {
            EmitArrays.NumericEntry(cm, (uint)r.WordCompiled);
            r.WordsCompiled++;
            r.WordCompiled = 0; r.BitCounter = 0;
        }
    }

    public static void EndBitStream(CompilerModule cm)
    {
        while (cm.Runtime.BitCounter != 0) CompileBit(cm, 0);
    }

    public static void CompileVtovStorage(CompilerModule cm, BinaryPredicate? bp)
    {
        int leftCount, rightCount, wordsUsed = 0, bytesUsed = 0;
        AllocateIndexStorage(cm);
        leftCount = RelationRange(cm, bp, 0);
        rightCount = RelationRange(cm, bp, 1);

        InterName? v2vIname = null;
        if ((leftCount > 0) && (rightCount > 0))
        {
            // Allocate a zeroed-out memory cache for relations with fast route-finding
            var P0 = Package(cm, bp);
            var iname = Hierarchy.MakeInameIn(cm, RouteCacheHl, P0);
            var leftKind0 = CalcBPs.TermKind(cm.Calculus, bp, 0);
            var rightKind0 = CalcBPs.TermKind(cm.Calculus, bp, 1);
            if ((Cd(bp!).FastRouteFinding != 0) &&
                (Quiddity.Kinds.Kinds.Eq(leftKind0, rightKind0)) &&
                (KindsBehaviour.IsSubkindOfObject(cm.Kinds, leftKind0)) &&
                (leftCount == rightCount))
            {
                if (leftCount < 256)
                {
                    v2vIname = iname;
                    var save0 = EmitArrays.BeginByteByExtent(cm, iname, cm.Kinds.KNumber);
                    EmitArrays.NumericEntry(cm, (uint)(2 * leftCount * leftCount));
                    EmitArrays.End(cm, save0);
                    bytesUsed += 2 * leftCount * leftCount;
                }
                else
                {
                    v2vIname = iname;
                    var save0 = EmitArrays.BeginWordByExtent(cm, iname, cm.Kinds.KNumber);
                    EmitArrays.NumericEntry(cm, (uint)(2 * leftCount * leftCount));
                    EmitArrays.End(cm, save0);
                    wordsUsed += 2 * leftCount * leftCount;
                }
            }
            else
            {
                v2vIname = Emit.NumericConstant(cm, iname, 0);
            }
        }

        var P = Package(cm, bp);
        var ED = (ExplicitBpData)bp!.FamilySpecific!;
        ED.V2vBitmapIname = Hierarchy.MakeInameIn(cm, BitmapHl, P);
        var save = EmitArrays.BeginWord(cm, ED.V2vBitmapIname, cm.Kinds.KValue);

        // Compile header information in the V-to-V structure
        var leftKind = CalcBPs.TermKind(cm.Calculus, bp, 0);
        var rightKind = CalcBPs.TermKind(cm.Calculus, bp, 1);
        if ((KindsBehaviour.IsSubkindOfObject(cm.Kinds, leftKind)) && (leftCount > 0))
            EmitArrays.InameEntry(cm, InstanceCounting.IKCountProperty(cm, leftKind));
        else EmitArrays.NumericEntry(cm, 0);
        if ((KindsBehaviour.IsSubkindOfObject(cm.Kinds, rightKind)) && (rightCount > 0))
            EmitArrays.InameEntry(cm, InstanceCounting.IKCountProperty(cm, rightKind));
        else EmitArrays.NumericEntry(cm, 0);
        EmitArrays.NumericEntry(cm, (uint)leftCount);
        EmitArrays.NumericEntry(cm, (uint)rightCount);
        EmitArrays.InameEntry(cm, RTKindConstructors.PrintingFnIname(cm, leftKind));
        EmitArrays.InameEntry(cm, RTKindConstructors.PrintingFnIname(cm, rightKind));
        EmitArrays.NumericEntry(cm, 1); /* Cache broken flag */
        if ((leftCount > 0) && (rightCount > 0))
            EmitArrays.InameEntry(cm, v2vIname);
        else
            EmitArrays.NumericEntry(cm, 0);
        wordsUsed += 8;

        if ((leftCount > 0) && (rightCount > 0))
        {
            // Compile bitmap pre-initialised to the V-to-V relation at start of play
            var rowFlags = new int[rightCount];
            BeginBitStream(cm);
            foreach (var infs in cm.Foundation.Memory.LoopOver<InferenceSubject>())
                if (InfsInDomain(cm, infs, bp, 0) != 0)
                {
                    for (var j = 0; j < rightCount; j++) rowFlags[j] = 0;
                    foreach (var inf in Inferences.PositiveKnowledgeLoop(cm,
                        RelationSubjects.FromBp(cm, bp), cm.Knowledge.RelationInf))
                    {
                        InferenceSubject? leftInfs = null, rightInfs = null;
                        RelationInferences.GetTermSubjects(cm, inf, ref leftInfs, ref rightInfs);
                        if (infs == leftInfs) rowFlags[GetRelationIndex(cm, rightInfs, 1)] = 1;
                    }
                    for (var j = 0; j < rightCount; j++) CompileBit(cm, rowFlags[j]);
                }
            EndBitStream(cm);
            wordsUsed += cm.Runtime.WordsCompiled;
        }

        EmitArrays.End(cm, save);
        FreeIndexStorage(cm);
    }

    public static int InfsInDomain(CompilerModule cm, InferenceSubject? infs, BinaryPredicate? bp, int index)
    {
        if (KindSubjects.ToKind(cm, infs) is not null) return 0;
        var K = CalcBPs.TermKind(cm.Calculus, bp, index);
        if (K is null) return 0;
        var domInfs = KindSubjects.FromKind(cm, K);
        if (InferenceSubjects.IsStrictlyWithin(cm, infs, domInfs) != 0) return 1;
        return 0;
    }

    public static int RelationRange(CompilerModule cm, BinaryPredicate? bp, int index)
    {
        var t = 0;
        foreach (var infs in cm.Foundation.Memory.LoopOver<InferenceSubject>())
        {
            if (InfsInDomain(cm, infs, bp, index) != 0) SetRelationIndex(cm, infs, index, t++);
            else SetRelationIndex(cm, infs, index, -1);
        }
        return t;
    }

    public static void AllocateIndexStorage(CompilerModule cm)
    {
        var nc = cm.Foundation.Memory.NumberCreated<InferenceSubject>();
        cm.Runtime.RelationIndices = new int[2 * nc];
    }

    public static void SetRelationIndex(CompilerModule cm, InferenceSubject? infs, int i, int v)
    {
        if (cm.Runtime.RelationIndices is null) InternalErrorException.Raise("relation index unallocated", "inform7/runtime-module/Chapter 5/Relations.w", 1318);
        cm.Runtime.RelationIndices![2 * (infs!.AllocationId) + i] = v;
    }

    public static int GetRelationIndex(CompilerModule cm, InferenceSubject? infs, int i)
    {
        if (cm.Runtime.RelationIndices is null) InternalErrorException.Raise("relation index unallocated", "inform7/runtime-module/Chapter 5/Relations.w", 1323);
        return cm.Runtime.RelationIndices![2 * (infs!.AllocationId) + i];
    }

    public static void FreeIndexStorage(CompilerModule cm)
    {
        if (cm.Runtime.RelationIndices is null) InternalErrorException.Raise("relation index unallocated", "inform7/runtime-module/Chapter 5/Relations.w", 1328);
        cm.Runtime.RelationIndices = null;
    }

    public static void EquivalenceRelationMakeSingletonPartitions(CompilerModule cm, BinaryPredicate? bp, int domainSize)
    {
        if (ExplicitRelations.GetFormOfRelation(cm, bp) != AssertionsModule.RelationEquiv)
            InternalErrorException.Raise("attempt to make partition for a non-equivalence relation", "inform7/runtime-module/Chapter 5/Relations.w", 1400);
        var D = (ExplicitBpData)bp!.FamilySpecific!;
        var partitionArray = new int[domainSize];
        for (var i = 0; i < domainSize; i++) partitionArray[i] = i + 1;
        D.EquivData!.EquivalencePartition = partitionArray;
    }

    public static void EquivalenceRelationMergeClasses(CompilerModule cm, BinaryPredicate? bp, int domainSize, int ix1, int ix2)
    {
        if (ExplicitRelations.GetFormOfRelation(cm, bp) != AssertionsModule.RelationEquiv)
            InternalErrorException.Raise("attempt to merge classes for a non-equivalence relation", "inform7/runtime-module/Chapter 5/Relations.w", 1441);
        var D = (ExplicitBpData)bp!.FamilySpecific!;
        var partitionArray = D.EquivData!.EquivalencePartition;
        if (partitionArray is null)
            InternalErrorException.Raise("attempt to use null equivalence partition array", "inform7/runtime-module/Chapter 5/Relations.w", 1446);
        int little, big; /* or, The Fairies' Parliament */
        big = partitionArray![ix1]; little = partitionArray[ix2];
        if (big == little) return;
        if (big < little) { var swap = little; little = big; big = swap; }
        for (var i = 0; i < domainSize; i++)
            if (partitionArray[i] == big)
                partitionArray[i] = little;
    }

    public static void EquivalenceRelationAddProperties(CompilerModule cm, BinaryPredicate? bp)
    {
        var k = CalcBPs.TermKind(cm.Calculus, bp, 1);
        // Upstream runs the same loop in both branches of a test of whether k is an object kind
        foreach (var I in Instances.LoopOverInstances(cm, k))
        {
            var infs = Instances.AsSubject(cm, I);
            var val = Rvalues.FromInt(cm,
                EquivalenceRelationGetClass(cm, bp, infs!.AllocationId), Wordings.EmptyWording);
            ValueProperties.Assert(cm, ExplicitRelations.GetI6StorageProperty(cm, bp),
                infs, val, Certainty.CertainCe);
        }
    }

    public static int EquivalenceRelationGetClass(CompilerModule cm, BinaryPredicate? bp, int ix)
    {
        if (ExplicitRelations.GetFormOfRelation(cm, bp) != AssertionsModule.RelationEquiv)
            InternalErrorException.Raise("attempt to merge classes for a non-equivalence relation", "inform7/runtime-module/Chapter 5/Relations.w", 1490);
        if (bp!.RightWayRound == false) bp = bp.Reversal;
        var D = (ExplicitBpData)bp!.FamilySpecific!;
        var partitionArray = D.EquivData!.EquivalencePartition;
        if (partitionArray is null)
            InternalErrorException.Raise("attempt to use null equivalence partition array", "inform7/runtime-module/Chapter 5/Relations.w", 1495);
        return partitionArray![ix];
    }

    public static void GuardCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var rg = (RelationGuard)t!.Data!;
        GuardFunctionFn(cm, rg.GuardF0Iname, rg.F0, rg.CheckR);
        GuardFunctionFn(cm, rg.GuardF1Iname, rg.F1, rg.CheckL);
        GuardTestFn(cm, rg);
        GuardMakeFn(cm, rg, rg.GuardMakeTrueIname, rg.InnerMakeTrue);
        GuardMakeFn(cm, rg, rg.GuardMakeFalseIname, rg.InnerMakeFalse);
    }

    // Compile RGuard f0 or f1 function
    private static void GuardFunctionFn(CompilerModule cm, InterName? iname, I6Schema? f, Kind? check)
    {
        if (iname is null) return;
        var KV = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, iname);
        var XLv = LocalVariables.NewInternalCommented(cm, Str.Literal("X"),
            Str.Literal("which is related to at most one object"));
        var XS = LocalVariables.Declare(cm, XLv);
        if (f is not null)
        {
            if (check is not null)
            {
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                OfClass(cm, XS, check);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
            }
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            CompileSchemas.FromLocalVariablesInValContext(cm, f, XLv, XLv);
            EmitCode.Up(cm);
            if (check is not null)
            {
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Inv(cm, Primitives.ReturnBip);
                EmitCode.Down(cm);
                EmitCode.ValNothing(cm);
                EmitCode.Up(cm);
            }
        }
        else
        {
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValNothing(cm);
            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);
    }

    private static void OfClass(CompilerModule cm, InterSymbol? S, Kind? K)
    {
        EmitCode.Inv(cm, Primitives.OfclassBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, S);
        EmitCode.ValIname(cm, cm.Kinds.KValue, RTKindDeclarations.Iname(cm, K));
        EmitCode.Up(cm);
    }

    private static void GuardTestFn(CompilerModule cm, RelationGuard rg)
    {
        if (rg.GuardTestIname is null) return;
        var save = ImperativeFunctions.Begin(cm, rg.GuardTestIname);
        var LLv = LocalVariables.NewInternalCommented(cm, Str.Literal("L"), Str.Literal("left member of pair"));
        var RLv = LocalVariables.NewInternalCommented(cm, Str.Literal("R"), Str.Literal("right member of pair"));
        var LS = LocalVariables.Declare(cm, LLv);
        var RS = LocalVariables.Declare(cm, RLv);
        if (rg.InnerTest is not null)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            var downs = 0;
            if (rg.CheckL is not null)
            {
                EmitCode.Inv(cm, Primitives.AndBip);
                EmitCode.Down(cm);
                OfClass(cm, LS, rg.CheckL);
                downs++;
            }
            if (rg.CheckR is not null)
            {
                EmitCode.Inv(cm, Primitives.AndBip);
                EmitCode.Down(cm);
                OfClass(cm, RS, rg.CheckR);
                downs++;
            }
            CompileSchemas.FromLocalVariablesInValContext(cm, rg.InnerTest, LLv, RLv);
            for (var i = 0; i < downs; i++) EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Rtrue(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Rfalse(cm);
        ImperativeFunctions.End(cm, save);
    }

    // Compile RGuard MT or MF function
    private static void GuardMakeFn(CompilerModule cm, RelationGuard rg, InterName? iname, I6Schema? inner)
    {
        if (iname is null) return;
        var KV = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, iname);
        var LLv = LocalVariables.NewInternalCommented(cm, Str.Literal("L"), Str.Literal("left member of pair"));
        var RLv = LocalVariables.NewInternalCommented(cm, Str.Literal("R"), Str.Literal("right member of pair"));
        var LS = LocalVariables.Declare(cm, LLv);
        var RS = LocalVariables.Declare(cm, RLv);
        if (inner is not null)
        {
            var downs = 1;
            if ((rg.CheckL is null) && (rg.CheckR is null)) downs = 0;
            if (downs > 0)
            {
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                if ((rg.CheckL is not null) && (rg.CheckR is not null))
                {
                    EmitCode.Inv(cm, Primitives.AndBip);
                    EmitCode.Down(cm);
                    downs = 2;
                }
                if (rg.CheckL is not null) OfClass(cm, LS, rg.CheckL);
                if (rg.CheckR is not null) OfClass(cm, RS, rg.CheckR);
                for (var i = 0; i < downs - 1; i++) EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
            }
            CompileSchemas.FromLocalVariablesInVoidContext(cm, inner, LLv, RLv);
            EmitCode.Rtrue(cm);
            if (downs > 0) { EmitCode.Up(cm); EmitCode.Up(cm); }
            EmitCode.Call(cm, Hierarchy.Find(cm, IssuechangedrelationoutsidedomainHl));
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, LS);
            EmitCode.ValSymbol(cm, KV, RS);
            EmitCode.ValIname(cm, KV, Iname(cm, rg.Guarding));
            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);
    }

    public static void CompileFunctionToDecide(CompilerModule cm, InterName? rname, Wording W, BpTermDetails par1, BpTermDetails par2)
    {
        var save = ImperativeFunctions.Begin(cm, rname);
        var phsf = Frames.CurrentStackFrame(cm);
        AddTermAsCallParameter(cm, phsf, par1);
        AddTermAsCallParameter(cm, phsf, par2);
        Frames.EnableIts(cm, phsf);
        ParseNode? spec = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SCondition, W) != 0)
            spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        if ((spec is null) || (Dash.ValidateConditionalClause(cm, spec) == 0))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_BadRelationCondition", SectionFile, 1792),
                "the condition defining this relation makes no sense to me",
                "although the definition was properly formed - it is only the part after " +
                "'when' which I can't follow.");
        }
        else
        {
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, spec);
            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);
    }

    public static void AddTermAsCallParameter(CompilerModule cm, StackFrame? phsf, BpTermDetails bptd)
    {
        var K = BPTerms.Kind(cm.Calculus, in bptd);
        var PK = K;
        if ((PK is null) || (KindsBehaviour.IsSubkindOfObject(cm.Kinds, PK))) PK = cm.Kinds.KObject;
        var lv = LocalVariables.NewCallParameter(cm, phsf, bptd.CalledName, PK);
        var lvS = LocalVariables.Declare(cm, lv);
        if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.NotBip);
            EmitCode.Down(cm);
            OfClass(cm, lvS, K);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Rfalse(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }
}
