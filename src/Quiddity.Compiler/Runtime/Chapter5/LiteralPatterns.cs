// Ported from Inform 7, runtime module: Chapter 5/Literal Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>literal_pattern_compilation_data</c>.</summary>
public sealed class LiteralPatternCompilationData
{
    public PackageRequest? LpPackage;
    public InterName? PrintFnIname;
    public InterName? ParseFnIname;
    public int ParseFnRequired;
    public ParseNode? WhereCreated;
}

/// <summary>Upstream's <c>digit_manager</c>.</summary>
public sealed class DigitManager : Allocated
{
    public InterName? FunctionIname;
    public TextStream? Text;
    public int Category;
}

public sealed partial class RuntimeModule
{
    public const int DigitPrinterNsdf = 0; // DIGIT_PRINTER_NSDF
    public const int ValuesPrinterNsdf = 1; // VALUES_PRINTER_NSDF
    public const int DigitReaderNsdf = 2; // DIGIT_READER_NSDF
    public const int NoDefinedNsdfValues = 3; // NO_DEFINED_NSDF_VALUES

    public int LiteralPatternParsingEnabled; // literal_pattern_parsing_enabled
    public Dict?[] DigitsInameD = new Dict?[4]; // digits_iname_D
}

public static partial class RTLiteralPatterns
{
    public static LiteralPatternCompilationData? NewCompilationData(CompilerModule cm, LiteralPattern? lp) =>
        throw Seam.NotPorted("RTLiteralPatterns__new_compilation_data");

    public static PackageRequest? Package(CompilerModule cm, LiteralPattern? lp) =>
        throw Seam.NotPorted("RTLiteralPatterns__package");

    public static InterName? PrintFnIname(CompilerModule cm, LiteralPattern? lp) =>
        throw Seam.NotPorted("RTLiteralPatterns__print_fn_iname");

    public static InterName? ParseFnIname(CompilerModule cm, LiteralPattern? lp, int require) =>
        throw Seam.NotPorted("RTLiteralPatterns__parse_fn_iname");

    public static void EnableParsing(CompilerModule cm) =>
        throw Seam.NotPorted("RTLiteralPatterns__enable_parsing");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTLiteralPatterns__compile");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTLiteralPatterns__compilation_agent");

    public static void ParserCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTLiteralPatterns__parser_compilation_agent");

    public static void PrintingRoutine(CompilerModule cm, InterName? iname, LiteralPattern? lpList) =>
        throw Seam.NotPorted("RTLiteralPatterns__printing_routine");

    public static void CommentUseOfLp(CompilerModule cm, LiteralPattern? lp) =>
        throw Seam.NotPorted("RTLiteralPatterns__comment_use_of_lp");

    public static InterName? DigitsIname(CompilerModule cm, TextStream? text) =>
        throw Seam.NotPorted("RTLiteralPatterns__digits_iname");

    public static InterName? ValuesIname(CompilerModule cm, TextStream? text) =>
        throw Seam.NotPorted("RTLiteralPatterns__values_iname");

    public static InterName? DigitValueFunctionIname(CompilerModule cm, LiteralPatternElement? lpe) =>
        throw Seam.NotPorted("RTLiteralPatterns__digit_value_function_iname");

    public static InterName? DigitsInameInner(CompilerModule cm, TextStream? text, int cat) =>
        throw Seam.NotPorted("RTLiteralPatterns__digits_iname_inner");

    public static void DmAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTLiteralPatterns__dm_agent");
}
