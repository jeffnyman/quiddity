// Ported from Inform 7, runtime module: Chapter 2/Emit Code.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class EmitCode
{
    public static InterBookmark? At(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__at");

    public static void Up(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__up");

    public static void Down(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__down");

    public static int Level(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__level");

    public static void Code(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__code");

    public static void Reference(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__reference");

    public static void Comment(CompilerModule cm, TextStream? text) =>
        throw Seam.NotPorted("EmitCode__comment");

    public static void Provenance(CompilerModule cm, TextProvenance from) =>
        throw Seam.NotPorted("EmitCode__provenance");

    public static void ValNumber(CompilerModule cm, uint N) =>
        throw Seam.NotPorted("EmitCode__val_number");

    public static void ValTrue(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__val_true");

    public static void ValFalse(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__val_false");

    public static void ValIname(CompilerModule cm, Kind? K, InterName? iname) =>
        throw Seam.NotPorted("EmitCode__val_iname");

    public static void ValText(CompilerModule cm, TextStream? text) =>
        throw Seam.NotPorted("EmitCode__val_text");

    public static void ValDword(CompilerModule cm, TextStream? text) =>
        throw Seam.NotPorted("EmitCode__val_dword");

    public static void ValReal(CompilerModule cm, double g) =>
        throw Seam.NotPorted("EmitCode__val_real");

    public static void ValNothing(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__val_nothing");

    public static void ValSymbol(CompilerModule cm, Kind? K, InterSymbol? S) =>
        throw Seam.NotPorted("EmitCode__val_symbol");

    public static void TestIfInameHasProperty(CompilerModule cm, Kind? K, InterName? N, Property? prn) =>
        throw Seam.NotPorted("EmitCode__test_if_iname_has_property");

    public static void TestIfSymbolHasProperty(CompilerModule cm, Kind? K, InterSymbol? S, Property? prn) =>
        throw Seam.NotPorted("EmitCode__test_if_symbol_has_property");

    public static void Cast(CompilerModule cm, Kind? F, Kind? T) =>
        throw Seam.NotPorted("EmitCode__cast");

    public static int CastPossible(CompilerModule cm, Kind? F, Kind? T) =>
        throw Seam.NotPorted("EmitCode__cast_possible");

    public static int CastingCall(CompilerModule cm, Kind? F, Kind? T, ref int down) =>
        throw Seam.NotPorted("EmitCode__casting_call");

    public static void RefIname(CompilerModule cm, Kind? K, InterName? iname) =>
        throw Seam.NotPorted("EmitCode__ref_iname");

    public static void RefSymbol(CompilerModule cm, Kind? K, InterSymbol? S) =>
        throw Seam.NotPorted("EmitCode__ref_symbol");

    public static void Inv(CompilerModule cm, uint bip) =>
        throw Seam.NotPorted("EmitCode__inv");

    public static void Call(CompilerModule cm, InterName? fnIname) =>
        throw Seam.NotPorted("EmitCode__call");

    public static void CallSymbol(CompilerModule cm, InterSymbol? S) =>
        throw Seam.NotPorted("EmitCode__call_symbol");

    public static void Rtrue(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__rtrue");

    public static void Rfalse(CompilerModule cm) =>
        throw Seam.NotPorted("EmitCode__rfalse");

    public static void Push(CompilerModule cm, InterName? iname) =>
        throw Seam.NotPorted("EmitCode__push");

    public static void Pull(CompilerModule cm, InterName? iname) =>
        throw Seam.NotPorted("EmitCode__pull");

    public static InterSymbol? ReserveLabel(CompilerModule cm, TextStream? identifier) =>
        throw Seam.NotPorted("EmitCode__reserve_label");

    public static void PlaceLabel(CompilerModule cm, InterSymbol? labS) =>
        throw Seam.NotPorted("EmitCode__place_label");

    public static void Lab(CompilerModule cm, InterSymbol? L) =>
        throw Seam.NotPorted("EmitCode__lab");
}
