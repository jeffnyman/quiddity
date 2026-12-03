// Ported from Inform 7, if module: Chapter 6/Performance Styles.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>performance_style</c>.</summary>
public sealed class PerformanceStyle : Allocated
{
    public Instance? AsInstance;
    public Wording StemOfName;
}

public sealed partial class IFModule
{
    public const int ConstantPerformanceStyleAnnot = 131; // constant_performance_style_ANNOT
    public const int NoDefinedAnnotValues = 131; // NO_DEFINED_ANNOT_VALUES

    public Kind? KPerformanceStyle; // K_performance_style
    public PerformanceStyle? PsSpokenNormally; // PS_spoken_normally
}

public sealed partial class IFNonterminals
{
    private int PerformanceStyleNameConventionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("performance_style_name_convention_NTMC");

    private int NotablePerformanceStylesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_performance_styles_NTMC");
}

public static partial class PerformanceStyles
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("PerformanceStyles__start");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("PerformanceStyles__new_base_kind_notify");

    public static int NewNamedInstanceNotify(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("PerformanceStyles__new_named_instance_notify");

    public static ParseNode? RvalueFromPerformanceStyle(CompilerModule cm, PerformanceStyle? val) =>
        throw Seam.NotPorted("PerformanceStyles__rvalue_from_performance_style");

    public static PerformanceStyle? RvalueToPerformanceStyle(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("PerformanceStyles__rvalue_to_performance_style");

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv) =>
        throw Seam.NotPorted("PerformanceStyles__compare_CONSTANT");

    public static void DeclareAnnotations(CompilerModule cm) =>
        throw Seam.NotPorted("PerformanceStyles__declare_annotations");

    public static void WriteConstantPerformanceStyleANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("PerformanceStyles__write_constant_performance_style_ANNOT");

    public static Wording GetName(CompilerModule cm, PerformanceStyle? ps) =>
        throw Seam.NotPorted("PerformanceStyles__get_name");

    public static PerformanceStyle? Default(CompilerModule cm) =>
        throw Seam.NotPorted("PerformanceStyles__default");

    public static void New(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("PerformanceStyles__new");

    public static PerformanceStyle? FromNamedConstant(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("PerformanceStyles__from_named_constant");

    public static PerformanceStyle? ParseStyle(CompilerModule cm, Wording CW) =>
        throw Seam.NotPorted("PerformanceStyles__parse_style");
}
