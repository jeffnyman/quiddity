// Ported from Inform 7, runtime module: Chapter 2/Emit.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public const int MaxKindArity = 128; // MAX_KIND_ARITY

    public InterTree? MainEmissionTree; // main_emission_tree
}

public static partial class Emit
{
    public static InterTree? CreateEmissionTree(CompilerModule cm) =>
        throw Seam.NotPorted("Emit__create_emission_tree");

    public static InterTree? Tree(CompilerModule cm) =>
        throw Seam.NotPorted("Emit__tree");

    public static uint SymbolId(CompilerModule cm, InterSymbol? S) =>
        throw Seam.NotPorted("Emit__symbol_id");

    public static InterWarehouse? Warehouse(CompilerModule cm) =>
        throw Seam.NotPorted("Emit__warehouse");

    public static InterBookmark? At(CompilerModule cm) =>
        throw Seam.NotPorted("Emit__at");

    public static uint Baseline(CompilerModule cm) =>
        throw Seam.NotPorted("Emit__baseline");

    public static InterPackage? Package(CompilerModule cm) =>
        throw Seam.NotPorted("Emit__package");

    public static PackageRequest? CurrentEnclosure(CompilerModule cm) =>
        throw Seam.NotPorted("Emit__current_enclosure");

    public static PackagingState NewPackagingState(CompilerModule cm) =>
        throw Seam.NotPorted("Emit__new_packaging_state");

    public static void HolsterIname(CompilerModule cm, ValueHolster? VH, InterName? iname) =>
        throw Seam.NotPorted("Emit__holster_iname");

    public static InterPair SymbolToValuePair(CompilerModule cm, InterSymbol? S) =>
        throw Seam.NotPorted("Emit__symbol_to_value_pair");

    public static InterPair ToValuePair(CompilerModule cm, InterName? iname) =>
        throw Seam.NotPorted("Emit__to_value_pair");

    public static InterPair ToValuePairInContext(CompilerModule cm, InterName? context, InterName? iname) =>
        throw Seam.NotPorted("Emit__to_value_pair_in_context");

    public static InterPair StvpInner(CompilerModule cm, InterSymbol? S, InterPackage? pack) =>
        throw Seam.NotPorted("Emit__stvp_inner");

    public static void Kind(CompilerModule cm, InterName? iname, InterName? super, uint constructor, int arity, ref Kind? operandKinds) =>
        throw Seam.NotPorted("Emit__kind");

    public static void Pragma(CompilerModule cm, TextStream? target, TextStream? text) =>
        throw Seam.NotPorted("Emit__pragma");

    public static InterName? NumericConstant(CompilerModule cm, InterName? conIname, uint val) =>
        throw Seam.NotPorted("Emit__numeric_constant");

    public static InterName? NamedNumericConstantHex(CompilerModule cm, InterName? conIname, uint val) =>
        throw Seam.NotPorted("Emit__named_numeric_constant_hex");

    public static InterName? NamedUncheckedConstantHex(CompilerModule cm, InterName? conIname, uint val) =>
        throw Seam.NotPorted("Emit__named_unchecked_constant_hex");

    public static InterName? NamedNumericConstantSigned(CompilerModule cm, InterName? conIname, int val) =>
        throw Seam.NotPorted("Emit__named_numeric_constant_signed");

    public static InterName? UncheckedNumericConstant(CompilerModule cm, InterName? conIname, uint val) =>
        throw Seam.NotPorted("Emit__unchecked_numeric_constant");

    public static InterName? NumericConstantInner(CompilerModule cm, InterName? conIname, InterPair val, uint constructorCode) =>
        throw Seam.NotPorted("Emit__numeric_constant_inner");

    public static void TextConstant(CompilerModule cm, InterName? conIname, TextStream? contents) =>
        throw Seam.NotPorted("Emit__text_constant");

    public static void TextConstantLiteral(CompilerModule cm, InterName? conIname, TextStream? contents) =>
        throw Seam.NotPorted("Emit__text_constant_literal");

    public static InterName? InameConstant(CompilerModule cm, InterName? conIname, Kind? K, InterName? valIname) =>
        throw Seam.NotPorted("Emit__iname_constant");

    public static void TextConstantFromWideString(CompilerModule cm, InterName? conIname, WideText str) =>
        throw Seam.NotPorted("Emit__text_constant_from_wide_string");

    public static void SerialNumber(CompilerModule cm, InterName? conIname, TextStream? serial) =>
        throw Seam.NotPorted("Emit__serial_number");

    public static void InitialValueAsConstant(CompilerModule cm, InterName? conIname, NonlocalVariable? var) =>
        throw Seam.NotPorted("Emit__initial_value_as_constant");

    public static void InitialValueAsRawText(CompilerModule cm, InterName? conIname, NonlocalVariable? var) =>
        throw Seam.NotPorted("Emit__initial_value_as_raw_text");

    public static void NamedGenericConstant(CompilerModule cm, InterName? conIname, InterPair val) =>
        throw Seam.NotPorted("Emit__named_generic_constant");

    public static void Instance(CompilerModule cm, InterName? instIname, Kind? K, uint v, int hasValue) =>
        throw Seam.NotPorted("Emit__instance");

    public static InterSymbol? Variable(CompilerModule cm, InterName? varIname, Kind? K, InterPair val) =>
        throw Seam.NotPorted("Emit__variable");

    public static void Property(CompilerModule cm, InterName? propIname, Kind? K) =>
        throw Seam.NotPorted("Emit__property");

    public static void Permission(CompilerModule cm, Property? prn, InterSymbol? ownerS, InterName? storageIname) =>
        throw Seam.NotPorted("Emit__permission");

    public static void Propertyvalue(CompilerModule cm, Property? P, InterName? owner, InterPair val) =>
        throw Seam.NotPorted("Emit__propertyvalue");

    public static void Intervention(CompilerModule cm, TextStream? rawMatter, TextStream? replacing) =>
        throw Seam.NotPorted("Emit__intervention");

    public static void Append(CompilerModule cm, InterName? iname, TextStream? text) =>
        throw Seam.NotPorted("Emit__append");
}
