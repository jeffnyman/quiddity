// Ported from Inform 7, assertions module: Chapter 3/Use Option Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>parsed_use_option_setting</c>.</summary>
public sealed class ParsedUseOptionSetting : Allocated
{
    public Wording TextualOption;
    public UseOption? ResolvedOption;
    public ParseNode? MadeAt;
    public int AtLeast;
    public int Value;
    public TextStream? TextualValue;
    public TextStream? LanguageForPragma;
    public TextStream? ContentOfPragma;
}

public sealed partial class AssertionsNonterminals
{
    private int UseInterPipelineC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("use_inter_pipeline_NTMC");

    private int UseIndexLanguageC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("use_index_language_NTMC");

    private int UseMemorySettingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("use_memory_setting_NTMC");

    private int UseSettingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("use_setting_NTMC");
}

public static partial class UseOptions
{
    public static int UseSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("UseOptions__use_SMF");

    public static void SetUseOptions(CompilerModule cm, ParseNode? p, int task) =>
        throw Seam.NotPorted("UseOptions__set_use_options");

    public static ParsedUseOptionSetting? NewPuos(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("UseOptions__new_puos");

    public static ParsedUseOptionSetting? ForceSetting(CompilerModule cm, int notableCode) =>
        throw Seam.NotPorted("UseOptions__force_setting");

    public static ParsedUseOptionSetting? ParseSetting(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("UseOptions__parse_setting");
}
