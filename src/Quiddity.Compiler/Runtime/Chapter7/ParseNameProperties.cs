// Ported from Inform 7, runtime module: Chapter 7/Parse Name Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int UniquePvpCounter; // unique_pvp_counter
}

public static partial class ParseName
{
    public static InterName? CompileIfNeeded(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("ParseName__compile_if_needed");

    public static void DistinguisherAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("ParseName__distinguisher_agent");

    public static void ParserAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("ParseName__parser_agent");

    public static void CompileHead(CompilerModule cm, GprKit? kit, InferenceSubject? subj, int thereIsGrammar) =>
        throw Seam.NotPorted("ParseName__compile_head");

    public static void CompileResetCodeAfterFailedLine(CompilerModule cm, GprKit? kit, int pluralised) =>
        throw Seam.NotPorted("ParseName__compile_reset_code_after_failed_line");

    public static void CompileTail(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("ParseName__compile_tail");

    public static void ConsiderVisibleProperties(CompilerModule cm, GprKit? kit, InferenceSubject? subj, int testDistinguishability) =>
        throw Seam.NotPorted("ParseName__consider_visible_properties");

    public static void BeginDistinguishingVisibleProperties(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("ParseName__begin_distinguishing_visible_properties");

    public static void TestDistinguishVisibleProperty(CompilerModule cm, GprKit? kit, ParseNode? spec) =>
        throw Seam.NotPorted("ParseName__test_distinguish_visible_property");

    public static void DistinguishVisibleProperty(CompilerModule cm, GprKit? kit, Property? prn) =>
        throw Seam.NotPorted("ParseName__distinguish_visible_property");

    public static void FinishDistinguishingVisibleProperties(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("ParseName__finish_distinguishing_visible_properties");

    public static void BeginParsingVisibleProperties(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("ParseName__begin_parsing_visible_properties");

    public static void TestParseVisibleProperty(CompilerModule cm, GprKit? kit, ParseNode? spec) =>
        throw Seam.NotPorted("ParseName__test_parse_visible_property");

    public static void ParseVisibleProperty(CompilerModule cm, GprKit? kit, InferenceSubject? subj, Property? prn, int visibilityLevel) =>
        throw Seam.NotPorted("ParseName__parse_visible_property");

    public static void ParseVisibleEitherOr(CompilerModule cm, GprKit? kit, Property? prn, int visibilityLevel, InterSymbol? passL) =>
        throw Seam.NotPorted("ParseName__parse_visible_either_or");

    public static void FinishParsingVisibleProperties(CompilerModule cm, GprKit? kit) =>
        throw Seam.NotPorted("ParseName__finish_parsing_visible_properties");
}
