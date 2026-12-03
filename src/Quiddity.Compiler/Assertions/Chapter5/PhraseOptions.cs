// Ported from Inform 7, assertions module: Chapter 5/Phrase Options.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>id_options_data</c>.</summary>
public sealed class IdOptionsData
{
    public PhraseOption?[] OptionsPermitted = new PhraseOption?[16];
    public int NoOptionsPermitted;
    public Wording OptionsDeclaration;
    public int MultipleOptionsPermitted;
}

/// <summary>Upstream's <c>phrase_option</c>.</summary>
public sealed class PhraseOption
{
    public Wording Name;
}

public sealed partial class AssertionsModule
{
    public const int MaxOptionsPerPhrase = 16; // MAX_OPTIONS_PER_PHRASE

    public int PmTooManyPhraseOptionsIssued; // PM_TooManyPhraseOptions_issued
    public IdOptionsData? PhodBeingParsed; // phod_being_parsed
    public IdBody? IdbBeingParsed; // idb_being_parsed
    public int PhodBeingParsedSilently; // phod_being_parsed_silently
}

public sealed partial class AssertionsNonterminals
{
    private int PhraseOptionR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("phrase_option_NTMR");

    private int PhraseOptionDeclListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("phrase_option_decl_list_NTMC");

    private int PhraseOptionDeclTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("phrase_option_decl_tail_NTMC");

    private int PhraseOptionDeclSettingEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("phrase_option_decl_setting_entry_NTMC");

    private int PhraseOptionListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("phrase_option_list_NTMC");

    private int PhraseOptionTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("phrase_option_tail_NTMC");

    private int PhraseOptionSettingEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("phrase_option_setting_entry_NTMC");
}

public static partial class PhraseOptions
{
    public static IdOptionsData? New(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("PhraseOptions__new");

    public static int AllowsOptions(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("PhraseOptions__allows_options");

    public static void PhodAddPhraseOption(CompilerModule cm, IdOptionsData? phod, Wording W) =>
        throw Seam.NotPorted("PhraseOptions__phod_add_phrase_option");

    public static int ParsePhod(CompilerModule cm, IdOptionsData? phod, Wording W) =>
        throw Seam.NotPorted("PhraseOptions__parse_phod");

    public static int Parse(CompilerModule cm, IdBody? idb, Wording W) =>
        throw Seam.NotPorted("PhraseOptions__parse");

    public static void ParseDeclaredOptions(CompilerModule cm, IdOptionsData? phod, Wording W) =>
        throw Seam.NotPorted("PhraseOptions__parse_declared_options");

    public static int ParseInvokedOptions(CompilerModule cm, ParseNode? inv, int silently) =>
        throw Seam.NotPorted("PhraseOptions__parse_invoked_options");
}
