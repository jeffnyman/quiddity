// Ported from Inform 7, imperative module: Chapter 1/Imperative Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int InvListMreason = 20; // INV_LIST_MREASON
    public const int DescriptionCompilationDa = 52; // DESCRIPTION_COMPILATION_DA
    public const int ExpressionsDa = 53; // EXPRESSIONS_DA
    public const int LocalVariablesDa = 54; // LOCAL_VARIABLES_DA
    public const int PhraseComparisonsDa = 55; // PHRASE_COMPARISONS_DA
    public const int PhraseCompilationDa = 56; // PHRASE_COMPILATION_DA
    public const int PhraseCreationsDa = 57; // PHRASE_CREATIONS_DA
    public const int PhraseRegistrationDa = 58; // PHRASE_REGISTRATION_DA
}

public sealed partial class ImperativeModule
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("ImperativeModule__start");

    public static void End(CompilerModule cm) =>
        throw Seam.NotPorted("ImperativeModule__end");
}
