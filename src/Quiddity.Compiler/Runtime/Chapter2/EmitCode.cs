// Ported from Inform 7, runtime module: Chapter 2/Emit Code.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Runtime;

/// <summary>
/// Emitting Inter code inside function bodies (upstream's <c>EmitCode::</c>), a thin
/// layer over the building module's <c>Produce::</c> functions.
/// </summary>
public static partial class EmitCode
{
    public static InterBookmark At(CompilerModule cm) => Produce.At(Emit.Tree(cm));

    public static void Up(CompilerModule cm) => Produce.Up(Emit.Tree(cm));

    public static void Down(CompilerModule cm) => Produce.Down(Emit.Tree(cm));

    public static int Level(CompilerModule cm) => Produce.Level(Emit.Tree(cm));

    public static void Code(CompilerModule cm) => Produce.Code(Emit.Tree(cm));

    public static void Reference(CompilerModule cm) => Produce.Reference(Emit.Tree(cm));

    public static void Comment(CompilerModule cm, TextStream? text)
    {
        if (ImperativeFunctions.AFunctionIsBeingCompiled(cm) == 0)
            InternalErrorException.Raise("code comment emitted outside function", "inform7/runtime-module/Chapter 2/Emit Code.w", 69);
        Produce.Guard(cm.Bytecode, CommentInstruction.New(At(cm), text, null, (uint)Level(cm)));
    }

    public static void Provenance(CompilerModule cm, TextProvenance from) =>
        Produce.Provenance(Emit.Tree(cm), from);

    public static void ValNumber(CompilerModule cm, uint N) =>
        Produce.Val(Emit.Tree(cm), cm.Kinds.KNumber, InterValuePairs.Number(N));

    public static void ValTrue(CompilerModule cm) =>
        Produce.Val(Emit.Tree(cm), cm.Kinds.KTruthState, InterValuePairs.Number(1));

    public static void ValFalse(CompilerModule cm) =>
        Produce.Val(Emit.Tree(cm), cm.Kinds.KTruthState, InterValuePairs.Number(0));

    public static void ValIname(CompilerModule cm, Kind? K, InterName? iname) =>
        Produce.ValIname(Emit.Tree(cm), K, iname);

    public static void ValText(CompilerModule cm, TextStream? text) => Produce.ValText(Emit.Tree(cm), text);

    public static void ValDword(CompilerModule cm, TextStream? text) => Produce.ValDword(Emit.Tree(cm), text);

    public static void ValReal(CompilerModule cm, double g) => Produce.ValReal(Emit.Tree(cm), g);

    public static void ValNothing(CompilerModule cm) => Produce.ValNothing(Emit.Tree(cm));

    public static void ValSymbol(CompilerModule cm, Kind? K, InterSymbol? S) => Produce.ValSymbol(Emit.Tree(cm), K, S);

    public static void TestIfInameHasProperty(CompilerModule cm, Kind? K, InterName? N, Property? prn) =>
        TestIfSymbolHasProperty(cm, K, InterNames.ToSymbol(N!), prn);

    public static void TestIfSymbolHasProperty(CompilerModule cm, Kind? K, InterSymbol? S, Property? prn)
    {
        if (RTProperties.StoredInNegation(cm, prn) != 0)
        {
            Inv(cm, Primitives.NotBip);
            Down(cm);
            Inv(cm, Primitives.PropertyvalueBip);
            Down(cm);
            ValIname(cm, cm.Kinds.KValue, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
            ValSymbol(cm, K, S);
            ValIname(cm, cm.Kinds.KValue, RTProperties.Iname(cm, EitherOrProperties.GetNegation(cm, prn)));
            Up(cm);
            Up(cm);
        }
        else
        {
            Inv(cm, Primitives.PropertyvalueBip);
            Down(cm);
            ValIname(cm, cm.Kinds.KValue, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
            ValSymbol(cm, K, S);
            ValIname(cm, cm.Kinds.KValue, RTProperties.Iname(cm, prn));
            Up(cm);
        }
    }

    public static void Cast(CompilerModule cm, Kind? F, Kind? T) => Produce.Cast(Emit.Tree(cm), F, T);

    public static int CastPossible(CompilerModule cm, Kind? F, Kind? T)
    {
        F = KindsOps.Weaken(cm.Kinds, F, cm.Kinds.KObject);
        T = KindsOps.Weaken(cm.Kinds, T, cm.Kinds.KObject);
        if (T is not null && F is not null && T.Construct != F.Construct &&
            KindsBehaviour.Definite(cm.Kinds, T) && KindsBehaviour.Definite(cm.Kinds, F) &&
            !KindsOps.Eq(F, cm.Kinds.KObject) &&
            !KindsOps.Eq(T, cm.Kinds.KObject) &&
            T.Construct != cm.Kinds.ConProperty)
            return 1;
        return 0;
    }

    public static int CastingCall(CompilerModule cm, Kind? F, Kind? T, ref int down)
    {
        if (CastPossible(cm, F, T) != 0)
        {
            if (Str.Len(KindsBehaviour.GetIdentifier(T)) == 0) return 1;
            if (KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, F) && KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, T)) return 1;
            var N = Str.New();
            cm.Foundation.WriteTo(N, "%S_to_%S", KindsBehaviour.GetIdentifier(F), KindsBehaviour.GetIdentifier(T));
            var iname = HierarchyLocations.FindByName(Emit.Tree(cm), N);
            Call(cm, iname);
            down = 1;
            Down(cm);
            if (KindsBehaviour.UsesBlockValues(cm.Kinds, T)) Frames.EmitNewLocalValue(cm, T);
            return 1;
        }
        return 0;
    }

    public static void RefIname(CompilerModule cm, Kind? K, InterName? iname) => Produce.RefIname(Emit.Tree(cm), K, iname!);

    public static void RefSymbol(CompilerModule cm, Kind? K, InterSymbol? S) => Produce.RefSymbol(Emit.Tree(cm), K, S);

    public static void Inv(CompilerModule cm, uint bip) => Produce.InvPrimitive(Emit.Tree(cm), bip);

    public static void Call(CompilerModule cm, InterName? fnIname) => Produce.InvCallIname(Emit.Tree(cm), fnIname!);

    public static void CallSymbol(CompilerModule cm, InterSymbol? S) => Produce.InvCallSymbol(Emit.Tree(cm), S);

    public static void Rtrue(CompilerModule cm) => Produce.Rtrue(Emit.Tree(cm));

    public static void Rfalse(CompilerModule cm) => Produce.Rfalse(Emit.Tree(cm));

    public static void Push(CompilerModule cm, InterName? iname) => Produce.Push(Emit.Tree(cm), iname);

    public static void Pull(CompilerModule cm, InterName? iname) => Produce.Pull(Emit.Tree(cm), iname!);

    public static InterSymbol ReserveLabel(CompilerModule cm, TextStream? identifier) =>
        Produce.ReserveLabel(Emit.Tree(cm), identifier);

    public static void PlaceLabel(CompilerModule cm, InterSymbol? labS) => Produce.PlaceLabel(Emit.Tree(cm), labS!);

    public static void Lab(CompilerModule cm, InterSymbol? L) => Produce.Lab(Emit.Tree(cm), L!);
}
