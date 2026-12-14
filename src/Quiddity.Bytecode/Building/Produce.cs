// Ported from Inform 7, inter/building-module: Chapter 3/Produce.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>
/// Where code is being written inside a function body (upstream's
/// <c>code_insertion_point</c>). Upstream keeps these by value in a small stack and
/// passes pointers into it; here the stack holds fixed objects, and pushing copies into
/// one.
/// </summary>
public sealed class CodeInsertionPoint
{
    /// <summary>Upstream's <c>MAX_NESTED_NOTEWORTHY_LEVELS</c>.</summary>
    public const int MaxNestedNoteworthyLevels = 256;

    public int InterLevel;
    internal readonly int[] NotedLevels = new int[MaxNestedNoteworthyLevels];
    public int NotedSp;
    public bool LevelErrorOccurred;
    public InterBookmark? InsertionBm;

    /// <summary>Upstream's <c>saved_bm</c>, held by value.</summary>
    public InterBookmark SavedBm { get; } = new();
}

/// <summary>
/// Convenient functions for emitting Inter code into a tree (upstream's
/// <c>Produce::</c>). Kinds are opaque here: see <see cref="BuildingModule.KindToSymbol"/>.
/// </summary>
public static class Produce
{
    /// <summary>Upstream's <c>MAX_CIP_STACK_SIZE</c>.</summary>
    public const int MaxCipStackSize = 2;

    public static void ClearSiteData(InterTree I)
    {
        var B = I.Site;
        Bookmarks.Assign(B.FunctionBodyStartBookmark, InterBookmark.AtStartOfThisRepository(I));
        Bookmarks.Assign(B.FunctionLocalsBookmark, InterBookmark.AtStartOfThisRepository(I));
        Bookmarks.Assign(B.FunctionBodyCodeBookmark, InterBookmark.AtStartOfThisRepository(I));
        B.CipSp = 0;
        B.CurrentInterFunction = null;
    }

    // ------------------------------------------------------------------------
    // Code insertion points

    public static void PushNewCodePositionSaving(InterTree I, InterBookmark newIBM, InterBookmark oldIBM)
    {
        if (I.Site.CipSp >= MaxCipStackSize) InternalErrorException.Raise("CIP overflow", "inter/building-module/Chapter 3/Produce.w", 78);
        var cip = I.Site.CipStack[I.Site.CipSp++];
        cip.InterLevel = (int)(Baseline(newIBM) + 2);
        cip.NotedSp = 2;
        cip.LevelErrorOccurred = false;
        cip.InsertionBm = newIBM;
        Bookmarks.Assign(cip.SavedBm, oldIBM);
    }

    public static void PushNewCodePosition(InterTree I, InterBookmark IBM) =>
        PushNewCodePositionSaving(I, IBM, InterBookmark.Snapshot(Packaging.At(I)!));

    public static void PopCodePosition(InterTree I)
    {
        if (I.Site.CipSp <= 0) InternalErrorException.Raise("CIP underflow", "inter/building-module/Chapter 3/Produce.w", 94);
        if (I.Site.CipStack[I.Site.CipSp - 1].LevelErrorOccurred && BuildingModule.Of(I).ProblemCount == 0)
            InternalErrorException.Raise("levelling error in CIP", "inter/building-module/Chapter 3/Produce.w", 97);
        Packaging.SetAt(I, I.Site.CipStack[I.Site.CipSp - 1].SavedBm);
        I.Site.CipSp--;
    }

    public static InterBookmark At(InterTree I)
    {
        if (I.Site.CipSp <= 0) InternalErrorException.Raise("CIP level accessed outside function", "inter/building-module/Chapter 3/Produce.w", 106);
        return I.Site.CipStack[I.Site.CipSp - 1].InsertionBm!;
    }

    public static int Level(InterTree I)
    {
        if (I.Site.CipSp <= 0) InternalErrorException.Raise("CIP level accessed outside function", "inter/building-module/Chapter 3/Produce.w", 116);
        return I.Site.CipStack[I.Site.CipSp - 1].InterLevel;
    }

    public static void Down(InterTree I) => SetLevel(I, Level(I) + 1);

    public static void Up(InterTree I) => SetLevel(I, Level(I) - 1);

    public static void SetLevelToCurrentCodeBlockPlus(InterTree I, int delta)
    {
        if (I.Site.CipSp <= 0) InternalErrorException.Raise("CIP level accessed outside routine", "inter/building-module/Chapter 3/Produce.w", 149);
        var cip = I.Site.CipStack[I.Site.CipSp - 1];
        if (cip.NotedSp <= 0)
        {
            cip.LevelErrorOccurred = true;
            cip.NotedSp = 0;
        }
        else
        {
            SetLevel(I, cip.NotedLevels[cip.NotedSp - 1] + delta);
        }
    }

    public static void NoteLevelOfNewlyOpeningCodeBlock(InterTree I)
    {
        if (I.Site.CipSp <= 0) InternalErrorException.Raise("CIP level accessed outside routine", "inter/building-module/Chapter 3/Produce.w", 163);
        var cip = I.Site.CipStack[I.Site.CipSp - 1];
        if (cip.NotedSp >= CodeInsertionPoint.MaxNestedNoteworthyLevels) return;
        cip.NotedLevels[cip.NotedSp++] = Level(I);
    }

    public static void SetLevel(InterTree I, int N)
    {
        if (I.Site.CipSp <= 0) InternalErrorException.Raise("CIP level accessed outside function", "inter/building-module/Chapter 3/Produce.w", 170);
        var cip = I.Site.CipStack[I.Site.CipSp - 1];
        if (N < 2)
        {
            cip.LevelErrorOccurred = true;
            N = 2;
        }
        while (cip.NotedSp > 0)
        {
            if (cip.NotedLevels[cip.NotedSp - 1] < N) break;
            cip.NotedSp--;
        }
        cip.InterLevel = N;
    }

    // ------------------------------------------------------------------------
    // Function bodies

    /// <summary>
    /// Opens a function body, entering the package of <paramref name="iname"/> and saving
    /// the packaging state into <paramref name="save"/> (upstream's <c>Produce::function_body</c>
    /// with a non-null <c>save</c>).
    /// </summary>
    public static InterPackage? FunctionBody(InterTree I, out PackagingState save, InterName iname)
    {
        if (Packaging.At(I) is null) InternalErrorException.Raise("no inter repository", "inter/building-module/Chapter 3/Produce.w", 189);
        save = Packaging.EnterHomeOf(iname);
        var R = InterNames.Location(iname);
        if (R is null || R == LargeScale.MainRequest(I))
        {
            I.Module.Foundation.Log("Routine outside of package: %n\n", iname);
            InternalErrorException.Raise("routine outside of package", "inter/building-module/Chapter 3/Produce.w", 195);
        }
        return OpenFunctionBody(I, iname);
    }

    /// <summary>Upstream's <c>Produce::function_body</c> with a null <c>save</c>.</summary>
    public static InterPackage? FunctionBody(InterTree I, InterName iname)
    {
        if (Packaging.At(I) is null) InternalErrorException.Raise("no inter repository", "inter/building-module/Chapter 3/Produce.w", 189);
        return OpenFunctionBody(I, iname);
    }

    private static InterPackage? OpenFunctionBody(InterTree I, InterName iname)
    {
        var blockIname = iname;
        var saveIb = InterBookmark.Snapshot(Packaging.At(I)!);
        SetFunction(I, MakeAndSetPackage(I, blockIname, LargeScale.PackageType(I, Str.Literal("_code"))));

        Guard(I.Module, CodeInstruction.New(Packaging.At(I)!, (int)Baseline(Packaging.At(I)) + 1, null));

        Bookmarks.Assign(I.Site.FunctionBodyStartBookmark,
            InterBookmark.Shifted(Packaging.At(I)!, NodePlacement.ImmediatelyAfterNodeplacement));

        Bookmarks.Assign(I.Site.FunctionLocalsBookmark,
            InterBookmark.Shifted(Packaging.At(I)!, NodePlacement.BeforeNodeplacement));

        Bookmarks.Assign(I.Site.FunctionBodyCodeBookmark, InterBookmark.Snapshot(Packaging.At(I)!));

        PushNewCodePositionSaving(I, I.Site.FunctionBodyCodeBookmark, saveIb);
        return I.Site.CurrentInterFunction;
    }

    public static bool FunctionBodyIsOpen(InterTree I) => I.Site.CurrentInterFunction is not null;

    public static InterBookmark FunctionBodyStartBookmark(InterTree I) => I.Site.FunctionBodyStartBookmark;

    public static InterSymbol NewLocalSymbol(InterTree I, TextStream? name) =>
        InterSymbolsTable.CreateWithUniqueName(InterPackage.Scope(I.Site.CurrentInterFunction), name);

    public static void EndFunctionBody(InterTree I)
    {
        SetFunction(I, null);
        PopCodePosition(I);
    }

    public static void SetFunction(InterTree I, InterPackage? P) => I.Site.CurrentInterFunction = P;

    // ------------------------------------------------------------------------
    // Guarding against errors

    /// <summary>
    /// Upstream's <c>Produce::guard</c>: an Inter error made while producing code is an
    /// internal error, unless problems have already been reported.
    /// </summary>
    public static void Guard(BytecodeModule m, InterErrorMessage? ERR)
    {
        if (ERR is not null && m.Foundation.Errors.ProblemCount == 0)
        {
            InterErrors.Issue(m, ERR);
            InternalErrorException.Raise("inter error", "inter/building-module/Chapter 3/Produce.w", 272);
        }
    }

    public static uint Baseline(InterBookmark? IBM)
    {
        if (IBM is null) return 0;
        var pack = InterBookmark.Package(IBM);
        if (pack is null) return 0;
        if (InterPackage.IsARootPackage(pack)) return 0;
        if (InterPackage.IsAFunctionBody(pack))
            return (uint)InterPackage.Baseline(InterPackage.Parent(pack)) + 1;
        return (uint)InterPackage.Baseline(pack) + 1;
    }

    // ------------------------------------------------------------------------
    // Outside function bodies

    public static void Nop(InterTree I) => NopAt(Packaging.At(I)!, 0);

    public static void NopAt(InterBookmark IBM, uint delta)
    {
        var I = InterBookmark.Tree(IBM)!;
        Guard(I.Module, NopInstruction.New(IBM, Baseline(IBM) + delta, null));
    }

    public static void Comment(InterTree I, TextStream? text)
    {
        var IBM = Packaging.At(I)!;
        Guard(I.Module, CommentInstruction.New(IBM, text, null, Baseline(IBM)));
    }

    public static InterName NumericConstant(InterTree I, InterName conIname, object? K, uint val)
    {
        var save = Packaging.EnterHomeOf(conIname);
        var conS = InterNames.ToSymbol(conIname);
        var IBM = Packaging.At(I)!;
        Guard(I.Module, ConstantInstruction.New(IBM, conS, KindToType(I, K), InterValuePairs.Number(val), Baseline(IBM), null));
        Packaging.Exit(I, save);
        return conIname;
    }

    public static InterName SymbolConstant(InterTree I, InterName conIname, object? K, InterSymbol? valS)
    {
        var save = Packaging.EnterHomeOf(conIname);
        var IBM = Packaging.At(I)!;
        var conS = InterNames.ToSymbol(conIname);
        var val = InterValuePairs.Symbolic(IBM, valS);
        Guard(I.Module, ConstantInstruction.New(IBM, conS, KindToType(I, K), val, Baseline(IBM), null));
        Packaging.Exit(I, save);
        return conIname;
    }

    public static InterPackage? MakeAndSetPackage(InterTree I, InterName? iname, InterSymbol? ptype)
    {
        var textualName = Str.New();
        I.Module.Foundation.WriteTo(textualName, "%n", iname);
        Guard(I.Module, PackageInstruction.New(Packaging.At(I)!, textualName, InterTypes.Unchecked(), true,
            ptype, Baseline(Packaging.At(I)), null, out var P));
        if (P is not null) InterBookmark.MoveIntoPackage(Packaging.At(I), P);
        return P;
    }

    public static InterPackage? MakeSubpackage(InterBookmark IBM, TextStream? name, InterSymbol? ptype)
    {
        var I = InterBookmark.Tree(IBM)!;
        Guard(I.Module, PackageInstruction.New(IBM, name, InterTypes.Unchecked(), true,
            ptype, (uint)InterBookmark.Baseline(IBM) + 1, null, out var P));
        return P;
    }

    // ------------------------------------------------------------------------
    // Inside function bodies

    public static void InvPrimitive(InterTree I, uint bip)
    {
        var primSymb = Primitives.FromBip(I, bip);
        if (Primitives.TakesCodeBlocks(bip) && bip != Primitives.CaseBip && bip != Primitives.DefaultBip)
            NoteLevelOfNewlyOpeningCodeBlock(I);
        Guard(I.Module, InvInstruction.NewPrimitive(At(I), primSymb, (uint)Level(I), null));
    }

    public static void Rtrue(InterTree I)
    {
        InvPrimitive(I, Primitives.ReturnBip);
        Down(I);
        Val(I, BuildingModule.Of(I).KValue, InterValuePairs.Number(1));
        Up(I);
    }

    public static void Rfalse(InterTree I)
    {
        InvPrimitive(I, Primitives.ReturnBip);
        Down(I);
        Val(I, BuildingModule.Of(I).KValue, InterValuePairs.Number(0));
        Up(I);
    }

    public static void Push(InterTree I, InterName? iname)
    {
        InvPrimitive(I, Primitives.PushBip);
        Down(I);
        ValIname(I, BuildingModule.Of(I).KValue, iname);
        Up(I);
    }

    public static void Pull(InterTree I, InterName iname)
    {
        InvPrimitive(I, Primitives.PullBip);
        Down(I);
        RefIname(I, BuildingModule.Of(I).KValue, iname);
        Up(I);
    }

    public static void InvAssembly(InterTree I, TextStream? opcode)
    {
        var IBM = At(I);
        Guard(I.Module, InvInstruction.NewAssembly(IBM, opcode, (uint)Level(I), null));
    }

    public static void AssemblyMarker(InterTree I, uint which) =>
        Guard(I.Module, AssemblyInstruction.New(At(I), which, (uint)Level(I), null));

    public static void InvCallSymbol(InterTree I, InterSymbol? fnS) =>
        Guard(I.Module, InvInstruction.NewFunctionCall(At(I), fnS, (uint)Level(I), null));

    public static void InvCallIname(InterTree I, InterName fnIname) =>
        InvCallSymbol(I, InterNames.ToSymbol(fnIname));

    public static void InvIndirectCall(InterTree I, int arity) =>
        InvPrimitive(I, Primitives.BipForIndirectCallReturningValue(arity));

    public static void Code(InterTree I) => Guard(I.Module, CodeInstruction.New(At(I), Level(I), null));

    public static void Evaluation(InterTree I) => Guard(I.Module, EvaluationInstruction.New(At(I), Level(I), null));

    public static void Reference(InterTree I) => Guard(I.Module, ReferenceInstruction.New(At(I), Level(I), null));

    public static void ValIname(InterTree I, object? K, InterName? iname)
    {
        var b = BuildingModule.Of(I);
        if (iname is null)
        {
            if (b.ProblemCount == 0) InternalErrorException.Raise("no iname", "inter/building-module/Chapter 3/Produce.w", 465);
            else Val(I, b.KValue, InterValuePairs.Number(0));
        }
        else
        {
            ValSymbol(I, K, InterNames.ToSymbol(iname));
        }
    }

    public static void ValSymbol(InterTree I, object? K, InterSymbol? s)
    {
        var val = InterValuePairs.Symbolic(Packaging.At(I)!, s);
        Val(I, K, val);
    }

    public static void Val(InterTree I, object? K, InterPair val)
    {
        var b = BuildingModule.Of(I);
        InterSymbol? valKind = null;
        if (K is not null && K != b.KValue)
        {
            valKind = KindToSymbol(b, K);
            if (valKind is null) InternalErrorException.Raise("no kind for val", "inter/building-module/Chapter 3/Produce.w", 488);
        }
        Guard(I.Module, ValInstruction.New(At(I), InterTypes.FromTypeName(valKind), Level(I), val, null));
    }

    public static void ValNothing(InterTree I) => Val(I, BuildingModule.Of(I).KValue, InterValuePairs.Number(0));

    public static void ValText(InterTree I, TextStream? S) =>
        Val(I, BuildingModule.Of(I).KValue, InterValuePairs.FromText(Packaging.At(I)!, S));

    public static void ValChar(InterTree I, uint c) => Val(I, BuildingModule.Of(I).KValue, InterValuePairs.Number(c));

    public static void ValReal(InterTree I, double g) =>
        Val(I, BuildingModule.Of(I).KValue, InterValuePairs.Real(Packaging.At(I)!, g));

    public static void ValRealFromText(InterTree I, TextStream? S) =>
        Val(I, BuildingModule.Of(I).KValue, InterValuePairs.RealFromI6Notation(Packaging.At(I)!, S));

    public static void ValDword(InterTree I, TextStream? S) =>
        Val(I, BuildingModule.Of(I).KValue, InterValuePairs.FromSingularDword(Packaging.At(I)!, S));

    public static void RefIname(InterTree I, object? K, InterName iname) => RefSymbol(I, K, InterNames.ToSymbol(iname));

    public static void RefSymbol(InterTree I, object? K, InterSymbol? s)
    {
        var b = BuildingModule.Of(I);
        var val = InterValuePairs.Symbolic(Packaging.At(I)!, s);
        InterSymbol? valKind = null;
        if (K is not null && K != b.KValue)
        {
            valKind = KindToSymbol(b, K);
            if (valKind is null) InternalErrorException.Raise("no kind for ref", "inter/building-module/Chapter 3/Produce.w", 534);
        }
        Guard(I.Module, RefInstruction.New(At(I), InterTypes.FromTypeName(valKind), Level(I), val, null));
    }

    public static void Cast(InterTree I, object? F, object? T)
    {
        var fT = KindToType(I, F);
        var tT = KindToType(I, T);
        Guard(I.Module, CastInstruction.New(At(I), fT, tT, (uint)Level(I), null));
    }

    // ------------------------------------------------------------------------
    // Kinds

    /// <summary>
    /// Upstream's <c>Produce::kind_to_symbol</c>: with the core module, the symbol
    /// declaring a kind (through <see cref="BuildingModule.KindToSymbol"/>); without it,
    /// always null.
    /// </summary>
    public static InterSymbol? KindToSymbol(BuildingModule b, object? K) => b.KindToSymbol?.Invoke(K);

    public static InterType KindToType(InterTree I, object? K)
    {
        var type = InterTypes.Unchecked();
        var S = KindToSymbol(BuildingModule.Of(I), K);
        if (S is not null) type = InterTypes.FromTypeName(S);
        return type;
    }

    public static uint KindToTid(InterBookmark IBM, object? K) =>
        InterTypes.ToTidAt(IBM, KindToType(InterBookmark.Tree(IBM)!, K));

    // ------------------------------------------------------------------------
    // Labels and locals

    public static InterSymbol ReserveLabel(InterTree I, TextStream? lname)
    {
        if (Str.GetFirstChar(lname) != '.')
        {
            var dotted = Str.New();
            I.Module.Foundation.WriteTo(dotted, ".%S", lname);
            return ReserveLabel(I, dotted);
        }
        var labName = LocalExists(I, lname);
        if (labName is not null) return labName;
        labName = NewLocalSymbol(I, lname);
        InterSymbol.MakeLabel(labName);
        return labName;
    }

    public static void PlaceLabel(InterTree I, InterSymbol labName) =>
        Guard(I.Module, LabelInstruction.New(At(I), labName, (uint)Level(I), null));

    public static void Lab(InterTree I, InterSymbol L) =>
        Guard(I.Module, LabInstruction.New(At(I), L, (uint)Level(I), null));

    public static InterSymbol Local(InterTree I, object? K, TextStream? lname, TextStream? comm)
    {
        var b = BuildingModule.Of(I);
        if (I.Site.CurrentInterFunction is null)
            InternalErrorException.Raise("local variable emitted outside function", "inter/building-module/Chapter 3/Produce.w", 618);
        K ??= b.KValue;
        var localS = NewLocalSymbol(I, lname);
        InterSymbol.MakeLocal(localS);
        var localsAt = I.Site.FunctionLocalsBookmark;
        if (comm is not null && Str.Len(comm) > 0)
            Guard(I.Module, CommentInstruction.New(localsAt, comm, null, Baseline(localsAt) + 1));
        var type = InterTypes.Unchecked();
        if (K is not null && K != b.KValue) type = InterTypes.FromTypeName(KindToSymbol(b, K));
        Guard(I.Module, LocalInstruction.New(localsAt, localS, type, Baseline(localsAt) + 1, null));
        return localS;
    }

    public static InterSymbol? LocalExists(InterTree I, TextStream? lname) =>
        InterSymbolsTable.SymbolFromName(InterPackage.Scope(I.Site.CurrentInterFunction), lname);

    public static void Provenance(InterTree I, TextProvenance from) =>
        Guard(I.Module, ProvenanceInstruction.NewFromProvenance(At(I), from, (uint)Level(I), null));
}
