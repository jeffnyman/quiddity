// Ported from Inform 7, runtime module: Chapter 2/Emit Arrays.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>nascent_array</c>: an array whose entries are still being emitted.</summary>
public sealed class NascentArray : Allocated
{
    public InterSymbol? ArrayNameSymbol;
    public Kind? EntryKind;
    public uint ArrayForm;
    public int SpaceUsed;
    public int Capacity;
    public InterPair[]? EntryStorage;
}

public sealed partial class RuntimeModule
{
    public Stack<NascentArray>? EmissionArrayStack; // emission_array_stack
}

/// <summary>
/// Emitting arrays of Inter data: each begun, filled with entries, and ended
/// (upstream's <c>EmitArrays::</c>). Arrays can be nested, so a stack is kept.
/// </summary>
public static partial class EmitArrays
{
    public static PackagingState BeginWord(CompilerModule cm, InterName? name, Kind? K) =>
        BeginWith(cm, name, K, 0, ConstantInstruction.ConstListFormatWords);

    public static PackagingState BeginWordByExtent(CompilerModule cm, InterName? name, Kind? K) =>
        BeginWith(cm, name, K, 0, ConstantInstruction.ConstListFormatWordsByExtent);

    public static PackagingState BeginUnchecked(CompilerModule cm, InterName? name) =>
        BeginWith(cm, name, null, 1, ConstantInstruction.ConstListFormatWords);

    public static PackagingState BeginByte(CompilerModule cm, InterName? name, Kind? K) =>
        BeginWith(cm, name, K, 0, ConstantInstruction.ConstListFormatBytes);

    public static PackagingState BeginByteByExtent(CompilerModule cm, InterName? name, Kind? K) =>
        BeginWith(cm, name, K, 0, ConstantInstruction.ConstListFormatBytesByExtent);

    public static PackagingState BeginBounded(CompilerModule cm, InterName? name, Kind? K) =>
        BeginWith(cm, name, K, 0, ConstantInstruction.ConstListFormatBWords);

    public static PackagingState BeginVerb(CompilerModule cm, InterName? name, Kind? K) =>
        BeginWith(cm, name, K, 0, ConstantInstruction.ConstListFormatGrammar);

    public static PackagingState BeginInline(CompilerModule cm, InterName? name, Kind? K) =>
        BeginWith(cm, name, K, 0, ConstantInstruction.ConstListFormatInline);

    public static PackagingState BeginSumConstant(CompilerModule cm, InterName? name, Kind? K) =>
        BeginWith(cm, name, K, 0, ConstantInstruction.ConstListFormatSum);

    private static PackagingState BeginWith(CompilerModule cm, InterName? name, Kind? K, int @unchecked, uint format)
    {
        var save = Packaging.EnterHomeOf(name);
        BeginInner(cm, name, K, @unchecked, format);
        return save;
    }

    public static void NumericEntry(CompilerModule cm, uint N) => EntryInner(cm, InterValuePairs.Number(N));

    public static void InameEntry(CompilerModule cm, InterName? iname)
    {
        InterSymbol alias;
        if (iname is null) alias = InterNames.ToSymbol(Hierarchy.Find(cm, KitHierarchy.NothingHl)!);
        else alias = InterNames.ToSymbol(iname);
        EntryInner(cm, Emit.SymbolToValuePair(cm, alias));
    }

    public static void NullEntry(CompilerModule cm) => InameEntry(cm, Hierarchy.Find(cm, RuntimeModule.NullHl));

    public static void TextEntry(CompilerModule cm, TextStream? content) =>
        EntryInner(cm, InterValuePairs.FromText(Emit.At(cm), content));

    public static void DwordEntry(CompilerModule cm, TextStream? content) =>
        EntryInner(cm, InterValuePairs.FromSingularDword(Emit.At(cm), content));

    public static void PluralDwordEntry(CompilerModule cm, TextStream? content) =>
        EntryInner(cm, InterValuePairs.FromPluralDword(Emit.At(cm), content));

    public static void GenericEntry(CompilerModule cm, InterPair val) => EntryInner(cm, val);

    public static void End(CompilerModule cm, PackagingState save)
    {
        EndInner(cm);
        Packaging.Exit(Emit.Tree(cm), save);
    }

    // ------------------------------------------------------------------------
    // The stack of nascent arrays

    public static NascentArray? Current(CompilerModule cm)
    {
        var stack = cm.Runtime.EmissionArrayStack;
        if (stack is not null && stack.Count > 0) return stack.Peek();
        return null;
    }

    public static NascentArray PushNew(CompilerModule cm)
    {
        cm.Runtime.EmissionArrayStack ??= new Stack<NascentArray>();
        var A = cm.Foundation.Memory.Create<NascentArray>();
        A.Capacity = 0;
        A.SpaceUsed = 0;
        A.EntryKind = null;
        A.ArrayNameSymbol = null;
        A.ArrayForm = ConstantInstruction.ConstListFormatWords;
        A.EntryStorage = null;
        cm.Runtime.EmissionArrayStack.Push(A);
        return A;
    }

    public static NascentArray? Pull(CompilerModule cm)
    {
        var stack = cm.Runtime.EmissionArrayStack;
        if (stack is not null)
            return stack.Count > 0 ? stack.Pop() : null;
        InternalErrorException.Raise("no array stack", "inform7/runtime-module/Chapter 2/Emit Arrays.w", 182);
        return null;
    }

    public static void BeginInner(CompilerModule cm, InterName? N, Kind? K, int @unchecked, uint format)
    {
        var symb = InterNames.ToSymbol(N!);
        var currentA = PushNew(cm);
        currentA.EntryKind = @unchecked != 0 ? null : (K ?? cm.Kinds.KValue);
        currentA.ArrayNameSymbol = symb;
        currentA.ArrayForm = format;
    }

    public static void EntryInner(CompilerModule cm, InterPair val)
    {
        var currentA = Current(cm);
        if (currentA is null) { InternalErrorException.Raise("no nascent array", "inform7/runtime-module/Chapter 2/Emit Arrays.w", 202); return; }
        var N = currentA.SpaceUsed;
        if (N >= currentA.Capacity)
        {
            var M = 4 * (N + 1);
            if (currentA.Capacity == 0) M = 16;
            var oldStorage = currentA.EntryStorage;
            currentA.EntryStorage = new InterPair[M];
            for (var i = 0; i < currentA.Capacity; i++) currentA.EntryStorage[i] = oldStorage![i];
            currentA.Capacity = M;
        }
        currentA.EntryStorage![currentA.SpaceUsed++] = val;
    }

    public static void EndInner(CompilerModule cm)
    {
        var currentA = Pull(cm);
        if (currentA is null) { InternalErrorException.Raise("no nascent array", "inform7/runtime-module/Chapter 2/Emit Arrays.w", 225); return; }
        var conS = currentA.ArrayNameSymbol;
        var K = currentA.EntryKind;
        var CID = InterTypes.ToTid(InterBookmark.Scope(Emit.At(cm)), InterTypes.Unchecked());
        if (K is not null)
        {
            InterSymbol? conKind;
            if (ConstantInstruction.IsAGenuineListFormat(currentA.ArrayForm))
                conKind = Produce.KindToSymbol(cm.Building, KindsOps.UnaryCon(cm.Kinds, cm.Kinds.ConListOf!, K));
            else
                conKind = Produce.KindToSymbol(cm.Building, K);
            if (conKind is not null) CID = Emit.SymbolId(cm, conKind);
        }
        var arrayInProgress = Inode.NewWith3DataFields(Emit.At(cm), InterInstruction.ConstantIst,
            Emit.SymbolId(cm, conS), CID, currentA.ArrayForm, null, Emit.Baseline(cm));
        var pos = (int)arrayInProgress.W.Extent;
        Inode.ExtendInstructionBy(arrayInProgress, (uint)(2 * currentA.SpaceUsed));
        for (var i = 0; i < currentA.SpaceUsed; i++, pos += 2)
            InterValuePairs.Set(arrayInProgress, pos, currentA.EntryStorage![i]);
        Produce.Guard(cm.Bytecode, VerifyingInter.Instruction(Emit.Package(cm), arrayInProgress));
        NodePlacement.MoveToMovingBookmark(arrayInProgress, Emit.At(cm));
    }
}
