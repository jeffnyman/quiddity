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
    public static void Start(CompilerModule cm)
    {
        cm.Foundation.Writers.RegisterWriter('L', (stream, format, data) => LocalVariables.Writer(cm, stream, format, data));
        AssertionsModule.Logger<ParseNode>(cm, 'E', InvocationLists.Log);
        AssertionsModule.Logger<ParseNode>(cm, 'e', Invocations.Log);
        AssertionsModule.Logger<IdTypeData>(cm, 'h', IDTypeData.Log);
        AssertionsModule.Logger<LocalVariable>(cm, 'k', LocalVariables.Log);
        AssertionsModule.Logger<IdBody>(cm, 'R', ImperativeDefinitions.LogBody);
        // Upstream names a memory reason here; Quiddity keeps no memory report.
        var log = cm.Foundation.DebuggingLog;
        log.DeclareAspect(DescriptionCompilationDa, "description compilation", false, false);
        log.DeclareAspect(ExpressionsDa, "expressions", false, false);
        log.DeclareAspect(LocalVariablesDa, "local variables", false, false);
        log.DeclareAspect(PhraseComparisonsDa, "phrase comparisons", false, false);
        log.DeclareAspect(PhraseCompilationDa, "phrase compilation", false, false);
        log.DeclareAspect(PhraseCreationsDa, "phrase creations", false, false);
        log.DeclareAspect(PhraseRegistrationDa, "phrase registration", false, false);
    }

    public static void End(CompilerModule cm)
    {
    }


}
