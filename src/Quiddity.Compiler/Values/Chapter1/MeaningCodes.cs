// Ported from Inform 7, values module: Chapter 1/Meaning Codes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public const int VoidPhraseMc = 16; // VOID_PHRASE_MC
    public const int ValuePhraseMc = 32; // VALUE_PHRASE_MC
    public const int CondPhraseMc = 64; // COND_PHRASE_MC
    public const int PropertyMc = 128; // PROPERTY_MC
    public const int NamedConstantMc = 256; // NAMED_CONSTANT_MC
    public const int TableMc = 512; // TABLE_MC
    public const int TableColumnMc = 1024; // TABLE_COLUMN_MC
    public const int RuleMc = 2048; // RULE_MC
    public const int RulebookMc = 4096; // RULEBOOK_MC
    public const int ActivityMc = 8192; // ACTIVITY_MC
    public const int EquationMc = 16384; // EQUATION_MC
    public const int VariableMc = 32768; // VARIABLE_MC
    public const int NamedApMc = 65536; // NAMED_AP_MC
    public const int SayPhraseMc = 131072; // SAY_PHRASE_MC
    public const int PhraseConstantMc = 262144; // PHRASE_CONSTANT_MC
    public const int ActionParticipleMc = 33554432; // ACTION_PARTICIPLE_MC
    public const int ExactParsingBitmap = 917389; // EXACT_PARSING_BITMAP
    public const int SubsetParsingBitmap = 2; // SUBSET_PARSING_BITMAP
    public const int ParametrisedParsingBitmap = 131184; // PARAMETRISED_PARSING_BITMAP
}

public static partial class MeaningCodes
{
    public static int CaseSensitivity(CompilerModule cm, uint mc) =>
        throw Seam.NotPorted("MeaningCodes__case_sensitivity");

    public static int AllowBlank(CompilerModule cm, uint mc) =>
        throw Seam.NotPorted("MeaningCodes__allow_blank");

    public static int IgnoreDefiniteArticle(CompilerModule cm, uint mc) =>
        throw Seam.NotPorted("MeaningCodes__ignore_definite_article");

    public static void LinguisticsProblemHandler(CompilerModule cm, int errNo, Wording W, object? @ref, int k) =>
        throw Seam.NotPorted("MeaningCodes__linguistics_problem_handler");

    public static void LogMeaningCode(CompilerModule cm, TextStream? OUT, uint mc) =>
        throw Seam.NotPorted("MeaningCodes__log_meaning_code");
}
