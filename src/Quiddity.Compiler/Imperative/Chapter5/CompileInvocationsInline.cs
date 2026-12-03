// Ported from Inform 7, imperative module: Chapter 5/Compile Invocations Inline.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>csi_state</c>.</summary>
public sealed class CsiState
{
    public SourceLocation? WhereFrom;
    public ValueHolster? VH;
    public IdBody? Idb;
    public ParseNode? Inv;
    public TokensPacket? Tokens;
    public LocalVariable?[] MyVars = new LocalVariable?[10];
}

public sealed partial class ImperativeModule
{
    public const int OptsInsub = -1; // OPTS_INSUB
    public const int LocalInsub = -2; // LOCAL_INSUB
}

public sealed partial class ImperativeNonterminals
{
    private int InlineBracingSourceTextC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("inline_bracing_source_text_NTMC");

    private int NameLocalToInlineStackFrameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("name_local_to_inline_stack_frame_NTMR");
}

public static partial class CSIInline
{
    public static int CsiInline(CompilerModule cm, ValueHolster? VH, ParseNode? inv, ref SourceLocation whereFrom, TokensPacket? tokens) =>
        throw Seam.NotPorted("CSIInline__csi_inline");

    public static void CsiInlineBack(CompilerModule cm, InterSchema? back, CsiState? CSIS) =>
        throw Seam.NotPorted("CSIInline__csi_inline_back");

    public static void FromSchema(CompilerModule cm, ParseNode? from, InterSchema? sch, CsiState? CSIS) =>
        throw Seam.NotPorted("CSIInline__from_schema");

    public static void FromSchemaToken(CompilerModule cm, ValueHolster? VH, InterSchemaToken? ist, object? csisS, int primCat, TextStream? argL) =>
        throw Seam.NotPorted("CSIInline__from_schema_token");

    public static void CompileTryAction(CompilerModule cm, ExplicitAction? ea, int silently) =>
        throw Seam.NotPorted("CSIInline__compile_try_action");

    public static ParseNode? ParseBracingOperandAsIdentifier(CompilerModule cm, TextStream? operand, IdBody? idb, TokensPacket? tokens, ref LocalVariable? myVars) =>
        throw Seam.NotPorted("CSIInline__parse_bracing_operand_as_identifier");

    public static Kind? ParseBracingOperandAsKind(CompilerModule cm, TextStream? operand, KindVariableDeclaration? kvd) =>
        throw Seam.NotPorted("CSIInline__parse_bracing_operand_as_kind");

    public static void FromSourceText(CompilerModule cm, ValueHolster? VH, TextStream? p, object? opaqueState, int primCat) =>
        throw Seam.NotPorted("CSIInline__from_source_text");

    public static void EvalBracketPlus(CompilerModule cm, ValueHolster? VH, Wording LW, int primCat) =>
        throw Seam.NotPorted("CSIInline__eval_bracket_plus");

    public static void EvalToIname(CompilerModule cm, InterName? iname, int primCat) =>
        throw Seam.NotPorted("CSIInline__eval_to_iname");

    public static void EvalBracketPlusToText(CompilerModule cm, TextStream? OUT, Wording LW) =>
        throw Seam.NotPorted("CSIInline__eval_bracket_plus_to_text");

    public static void EmitShowme(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("CSIInline__emit_showme");
}
