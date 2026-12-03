// Ported from Inform 7, assertions module: Chapter 3/New Use Option Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>use_option</c>.</summary>
public sealed class UseOption : Allocated
{
    public Wording Name;
    public Wording Expansion;
    public int DefinitionForm;
    public TextStream? SymbolName;
    public TextStream? KitName;
    public ParseNode? WhereCreated;
    public int SourceFileScoped;
    public ParsedUseOptionSetting? DefaultValue;
    public List<ParsedUseOptionSetting>? SettingsMade;
    public int IsExplicitlyNumerical;
    public int IsExplicitlyTextual;
    public int NotableOptionCode;
    public int Urgent;
    public UseOptionCompilationData CompilationData = new();
    public int NoInterPresence;
}

/// <summary>Upstream's <c>target_pragma_setting</c>.</summary>
public sealed class TargetPragmaSetting : Allocated
{
    public TextStream? Target;
    public TextStream? Content;
}

/// <summary>Upstream's <c>i6_memory_setting</c>.</summary>
public sealed class I6MemorySetting : Allocated
{
    public TextStream? ICLIdentifier;
    public int Number;
}

public sealed partial class AssertionsModule
{
    public const int NoUtas = 0; // NO_UTAS
    public const int InlineUtas = 1; // INLINE_UTAS
    public const int ConfigNamelessFlagUtas = 2; // CONFIG_NAMELESS_FLAG_UTAS
    public const int ConfigFlagUtas = 3; // CONFIG_FLAG_UTAS
    public const int ConfigFlagInUtas = 4; // CONFIG_FLAG_IN_UTAS
    public const int ConfigNamelessValueUtas = 5; // CONFIG_NAMELESS_VALUE_UTAS
    public const int ConfigValueUtas = 6; // CONFIG_VALUE_UTAS
    public const int ConfigValueEqUtas = 7; // CONFIG_VALUE_EQ_UTAS
    public const int ConfigValueInUtas = 8; // CONFIG_VALUE_IN_UTAS
    public const int ConfigValueInEqUtas = 9; // CONFIG_VALUE_IN_EQ_UTAS
    public const int CompilerUtas = 10; // COMPILER_UTAS
    public const int NoDefinedUtasValues = 11; // NO_DEFINED_UTAS_VALUES
}

public sealed partial class AssertionsNonterminals
{
    private int UseTranslatesAsSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("use_translates_as_sentence_subject_NTMC");

    private int UseTranslatesAsSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("use_translates_as_sentence_object_NTMC");

    private int UseTranslatesAsConfigurationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("use_translates_as_configuration_NTMC");
}

public static partial class NewUseOptions
{
    public static int UseTranslatesAsSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("NewUseOptions__use_translates_as_SMF");

    public static UseOption? ParseUo(CompilerModule cm, Wording OW) =>
        throw Seam.NotPorted("NewUseOptions__parse_uo");

    public static UseOption? FindUo(CompilerModule cm, int notableCode) =>
        throw Seam.NotPorted("NewUseOptions__find_uo");

    public static void Set(CompilerModule cm, ParsedUseOptionSetting? puos) =>
        throw Seam.NotPorted("NewUseOptions__set");

    public static void PragmaSetting(CompilerModule cm, ParsedUseOptionSetting? puos) =>
        throw Seam.NotPorted("NewUseOptions__pragma_setting");

    public static void MemorySetting(CompilerModule cm, TextStream? identifier, int n) =>
        throw Seam.NotPorted("NewUseOptions__memory_setting");
}
