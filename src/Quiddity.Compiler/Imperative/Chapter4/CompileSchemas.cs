// Ported from Inform 7, imperative module: Chapter 4/Compile Schemas.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>i6s_emission_state</c>.</summary>
public sealed class I6sEmissionState
{
    public PcalcTerm[] OpsTermwise = new PcalcTerm[2];
    public object?[] OpsTermwiseOpaque = new object?[2];
    public Action<CompilerModule, object?>? OpaqueTermCompiler;
    public int ByRef;
}

public sealed partial class ImperativeModule
{
    public Rule? RuleToWhichThisIsAResponse; // rule_to_which_this_is_a_response
    public int ResponseMarkerWithinThatRule = -1; // response_marker_within_that_rule
}

public static partial class CompileSchemas
{
    public static void FromTermsInVoidContext(CompilerModule cm, I6Schema? sch, ref PcalcTerm pt1, ref PcalcTerm pt2) =>
        throw Seam.NotPorted("CompileSchemas__from_terms_in_void_context");

    public static void FromTermsInValContext(CompilerModule cm, I6Schema? sch, ref PcalcTerm pt1, ref PcalcTerm pt2) =>
        throw Seam.NotPorted("CompileSchemas__from_terms_in_val_context");

    public static void WithCallbacksInValContext(CompilerModule cm, I6Schema? sch, object? opaque1, object? opaque2, Action<CompilerModule, object?>? f) =>
        throw Seam.NotPorted("CompileSchemas__with_callbacks_in_val_context");

    public static void FromLocalVariablesInVoidContext(CompilerModule cm, I6Schema? sch, LocalVariable? v1, LocalVariable? v2) =>
        throw Seam.NotPorted("CompileSchemas__from_local_variables_in_void_context");

    public static void FromLocalVariablesInValContext(CompilerModule cm, I6Schema? sch, LocalVariable? v1, LocalVariable? v2) =>
        throw Seam.NotPorted("CompileSchemas__from_local_variables_in_val_context");

    public static void FromAnnotatedSchema(CompilerModule cm, AnnotatedI6Schema? asch) =>
        throw Seam.NotPorted("CompileSchemas__from_annotated_schema");

    public static void SchEmitInner(CompilerModule cm, I6Schema? sch, ref PcalcTerm pt1, ref PcalcTerm pt2, object? opaque1, object? opaque2, Action<CompilerModule, object?>? f, int voidContext) =>
        throw Seam.NotPorted("CompileSchemas__sch_emit_inner");

    public static void FromSchemaToken(CompilerModule cm, ValueHolster? VH, InterSchemaToken? t, object? emsS, int primCat, TextStream? argL) =>
        throw Seam.NotPorted("CompileSchemas__from_schema_token");

    public static void CompileTermOfToken(CompilerModule cm, ref PcalcTerm pt, int m, Kind? castTo, int byReference) =>
        throw Seam.NotPorted("CompileSchemas__compile_term_of_token");

    public static void CompileTerm(CompilerModule cm, PcalcTerm pt, Kind? K, int byReference) =>
        throw Seam.NotPorted("CompileSchemas__compile_term");
}
