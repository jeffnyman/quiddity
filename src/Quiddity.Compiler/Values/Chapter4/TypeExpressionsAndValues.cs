// Ported from Inform 7, values module: Chapter 4/Type Expressions and Values.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public int LetEquationMode; // let_equation_mode
    public Kind? ProbableNounPhraseContext; // probable_noun_phrase_context
    public VocabularyEntry? PropertyWordToSuppress; // property_word_to_suppress
}

public sealed partial class ValuesNonterminals
{
    private int STypeExpressionUncachedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_type_expression_uncached_NTMC");

    private int STypeExpressionUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_type_expression_unarticled_NTMC");

    private int SDescriptiveTypeExpressionUncachedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_descriptive_type_expression_uncached_NTMC");

    private int SDescriptiveTypeExpressionUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_descriptive_type_expression_unarticled_NTMC");

    private int SVariableScopeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_variable_scope_NTMC");

    private int SVariableContentsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_variable_contents_NTMC");

    private int IfLetEquationModeR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("if_let_equation_mode_NTMR");

    private int IfPronounPresentR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("if_pronoun_present_NTMR");

    private int IfTableColumnExpectedR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("if_table_column_expected_NTMR");

    private int IfPropertyNameExpectedR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("if_property_name_expected_NTMR");

    private int SValueUncachedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_value_uncached_NTMC");

    private int SEquationUsageC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_equation_usage_NTMC");

    private int SVariableC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_variable_NTMC");

    private int SNonglobalVariableC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_nonglobal_variable_NTMC");

    private int SVariableAsValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_variable_as_value_NTMC");

    private int SLocalVariableR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_local_variable_NTMR");

    private int SStackedVariableR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_stacked_variable_NTMR");

    private int SGlobalVariableR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_global_variable_NTMR");

    private int PropertyOfShapeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("property_of_shape_NTMC");

    private int SValuePhraseNonOfR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_value_phrase_non_of_NTMR");

    private int SValuePhraseR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("s_value_phrase_NTMR");

    private int STableReferenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("s_table_reference_NTMC");
}

public static partial class SPType
{
    public static ParseNode? Val(CompilerModule cm, ParseNode? v, Wording W) =>
        throw Seam.NotPorted("SPType__val");

    public static ParseNode? POVal(CompilerModule cm, ParseNode? A, ParseNode? B) =>
        throw Seam.NotPorted("SPType__p_o_val");

    public static ParseNode? Arg(CompilerModule cm, ParseNode? val) =>
        throw Seam.NotPorted("SPType__arg");
}
