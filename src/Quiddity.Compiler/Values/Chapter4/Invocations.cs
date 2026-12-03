// Ported from Inform 7, values module: Chapter 4/Invocations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

/// <summary>Upstream's <c>invocation_options</c>.</summary>
public sealed class InvocationOptions
{
    public int Options;
    public Wording OptionsInvokedText;
}

public static partial class Invocations
{
    public static ParseNode? New(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Invocations__new");

    public static void InvokeToPhrase(CompilerModule cm, ParseNode? inv, IdBody? idb) =>
        throw Seam.NotPorted("Invocations__invoke_To_phrase");

    public static void InvokeAdaptiveVerb(CompilerModule cm, ParseNode? inv, VerbConjugation? vc, VerbConjugation? modal, int neg) =>
        throw Seam.NotPorted("Invocations__invoke_adaptive_verb");

    public static void InvokeAdaptiveAdjective(CompilerModule cm, ParseNode? inv, Adjective? aph) =>
        throw Seam.NotPorted("Invocations__invoke_adaptive_adjective");

    public static void MarkUnproven(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Invocations__mark_unproven");

    public static int IsMarkedUnproven(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Invocations__is_marked_unproven");

    public static void MarkToSaveSelf(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Invocations__mark_to_save_self");

    public static int IsMarkedToSaveSelf(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Invocations__is_marked_to_save_self");

    public static int GetNoTokensNeeded(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Invocations__get_no_tokens_needed");

    public static int GetNoTokens(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Invocations__get_no_tokens");

    public static ParseNode? GetToken(CompilerModule cm, ParseNode? inv, int i) =>
        throw Seam.NotPorted("Invocations__get_token");

    public static ParseNode? GetTokenCreating(CompilerModule cm, ParseNode? inv, int i) =>
        throw Seam.NotPorted("Invocations__get_token_creating");

    public static void AttachToken(CompilerModule cm, ParseNode? inv, int i, uint t, Wording W) =>
        throw Seam.NotPorted("Invocations__attach_token");

    public static void SetTokenAsParsed(CompilerModule cm, ParseNode? inv, int i, ParseNode? val) =>
        throw Seam.NotPorted("Invocations__set_token_as_parsed");

    public static ParseNode? GetTokenAsParsed(CompilerModule cm, ParseNode? inv, int i) =>
        throw Seam.NotPorted("Invocations__get_token_as_parsed");

    public static void SetKindRequiredByContext(CompilerModule cm, ParseNode? inv, int i, Kind? K) =>
        throw Seam.NotPorted("Invocations__set_kind_required_by_context");

    public static Kind? GetKindRequiredByContext(CompilerModule cm, ParseNode? inv, int i) =>
        throw Seam.NotPorted("Invocations__get_kind_required_by_context");

    public static void SetTokenToBeParsedAgainst(CompilerModule cm, ParseNode? inv, int i, ParseNode? spec) =>
        throw Seam.NotPorted("Invocations__set_token_to_be_parsed_against");

    public static ParseNode? GetTokenToBeParsedAgainst(CompilerModule cm, ParseNode? inv, int i) =>
        throw Seam.NotPorted("Invocations__get_token_to_be_parsed_against");

    public static void SetTokenCheckToDo(CompilerModule cm, ParseNode? inv, int i, ParseNode? spec) =>
        throw Seam.NotPorted("Invocations__set_token_check_to_do");

    public static ParseNode? GetTokenCheckToDo(CompilerModule cm, ParseNode? inv, int i) =>
        throw Seam.NotPorted("Invocations__get_token_check_to_do");

    public static void SetTokenVariableKind(CompilerModule cm, ParseNode? inv, int i, Kind? K) =>
        throw Seam.NotPorted("Invocations__set_token_variable_kind");

    public static Kind? GetTokenVariableKind(CompilerModule cm, ParseNode? inv, int i) =>
        throw Seam.NotPorted("Invocations__get_token_variable_kind");

    public static InvocationOptions? CreateInvo(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Invocations__create_invo");

    public static void SetPhraseOptions(CompilerModule cm, ParseNode? inv, Wording W) =>
        throw Seam.NotPorted("Invocations__set_phrase_options");

    public static Wording GetPhraseOptions(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Invocations__get_phrase_options");

    public static int GetPhraseOptionsBitmap(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Invocations__get_phrase_options_bitmap");

    public static void SetPhraseOptionsBitmap(CompilerModule cm, ParseNode? inv, int furtherBits) =>
        throw Seam.NotPorted("Invocations__set_phrase_options_bitmap");

    public static int SamePhraseAndTokens(CompilerModule cm, ParseNode? inv1, ParseNode? inv2) =>
        throw Seam.NotPorted("Invocations__same_phrase_and_tokens");

    public static void Log(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("Invocations__log");
}
