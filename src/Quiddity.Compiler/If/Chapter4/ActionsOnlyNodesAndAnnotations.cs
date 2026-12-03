// Ported from Inform 7, if module: Chapter 4/Actions-Only Nodes and Annotations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const long ActionNt = 2147483717; // ACTION_NT
    public const int ActionMeaningAnnot = 122; // action_meaning_ANNOT
    public const int ConstantActionNameAnnot = 123; // constant_action_name_ANNOT
    public const int ConstantActionPatternAnnot = 124; // constant_action_pattern_ANNOT
    public const int ConstantExplicitActionAnnot = 125; // constant_explicit_action_ANNOT
    public const int ConstantNamedActionPatternAnnot = 126; // constant_named_action_pattern_ANNOT
    public const int NoDefinedNtValues = 70; // NO_DEFINED_NT_VALUES
}

public static partial class ActionsNodes
{
    public static void NodesAndAnnotations(CompilerModule cm) =>
        throw Seam.NotPorted("ActionsNodes__nodes_and_annotations");

    public static void WriteActionMeaningANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("ActionsNodes__write_action_meaning_ANNOT");

    public static void WriteConstantActionNameANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("ActionsNodes__write_constant_action_name_ANNOT");

    public static void WriteConstantActionPatternANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("ActionsNodes__write_constant_action_pattern_ANNOT");

    public static void WriteConstantExplicitActionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("ActionsNodes__write_constant_explicit_action_ANNOT");

    public static void WriteConstantNamedActionPatternANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("ActionsNodes__write_constant_named_action_pattern_ANNOT");

    public static int IsActionlike(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("ActionsNodes__is_actionlike");

    public static void ConvertStoredActionConstant(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("ActionsNodes__convert_stored_action_constant");

    public static void ConvertToACTIONNode(CompilerModule cm, ParseNode? p, ActionPattern? ap) =>
        throw Seam.NotPorted("ActionsNodes__convert_to_ACTION_node");

    public static int Creation(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("ActionsNodes__creation");

    public static int UnusualPropertyValueNode(CompilerModule cm, ParseNode? py) =>
        throw Seam.NotPorted("ActionsNodes__unusual_property_value_node");
}
