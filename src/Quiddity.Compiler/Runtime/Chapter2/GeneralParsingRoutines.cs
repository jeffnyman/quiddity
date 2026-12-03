// Ported from Inform 7, runtime module: Chapter 2/General Parsing Routines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>gpr_kit</c>.</summary>
public sealed class GprKit
{
    public InterSymbol? CurAddrS;
    public InterSymbol? CurLenS;
    public InterSymbol? CurWordS;
    public InterSymbol? FS;
    public InterSymbol? GS;
    public InterSymbol? GroupWnS;
    public InterSymbol? InstanceS;
    public InterSymbol? MatchedNumberS;
    public InterSymbol? MidWordS;
    public InterSymbol? NS;
    public InterSymbol? OriginalWnS;
    public InterSymbol? PassS;
    public InterSymbol? Pass1NS;
    public InterSymbol? Pass2NS;
    public InterSymbol? RangeFromS;
    public InterSymbol? RangeWordsS;
    public InterSymbol? RvS;
    public LocalVariable? RvLv;
    public InterSymbol? SgnS;
    public InterSymbol? SpnS;
    public InterSymbol? SsS;
    public InterSymbol? TotS;
    public InterSymbol? TryFromWnS;
    public InterSymbol? VS;
    public InterSymbol? WS;
    public InterSymbol? WposS;
    public InterSymbol? XS;
    public InterSymbol? FailLabel;
    public int LabelCount;
    public int CurrentGrammarBlock;
    public int GVISVALUEInstanceMode;
}

public static partial class GPRs
{
    public static GprKit? NewKit(CompilerModule cm) =>
        throw Seam.NotPorted("GPRs__new_kit");

    public static void AddStandardVars(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("GPRs__add_standard_vars");

    public static void AddInstanceVar(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("GPRs__add_instance_var");

    public static void AddRangeVars(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("GPRs__add_range_vars");

    public static void AddOriginalVar(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("GPRs__add_original_var");

    public static void AddLPVars(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("GPRs__add_LP_vars");

    public static void AddParseNameVars(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("GPRs__add_parse_name_vars");

    public static void BeginLine(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("GPRs__begin_line");
}
