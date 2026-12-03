// Ported from Inform 7, values module: Chapter 1/Values Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public const int LiteralNotationsDa = 37; // LITERAL_NOTATIONS_DA
    public const int ObjectCreationsDa = 38; // OBJECT_CREATIONS_DA
    public const int PhraseUsageDa = 39; // PHRASE_USAGE_DA
    public const int SpecificitiesDa = 40; // SPECIFICITIES_DA
    public const int TextSubstitutionsDa = 41; // TEXT_SUBSTITUTIONS_DA
    public const int VariableCreationsDa = 42; // VARIABLE_CREATIONS_DA
    public const int TablesDa = 43; // TABLES_DA
    public const int UnicodeDataMreason = 15; // UNICODE_DATA_MREASON
    public const int LiteralPatternMreason = 16; // LITERAL_PATTERN_MREASON
}

public sealed partial class ValuesModule
{
    public static void Start(CompilerModule cm)
    {
        TablesRelations.Start(cm);
        cm.Foundation.Writers.RegisterWriter('I', (stream, format, data) => Instances.Writer(cm, stream, format, data));
        var log = cm.Foundation.DebuggingLog;
        log.DeclareAspect(LiteralNotationsDa, "literal notations", false, false);
        log.DeclareAspect(ObjectCreationsDa, "object creations", false, false);
        log.DeclareAspect(PhraseUsageDa, "phrase usage", false, false);
        log.DeclareAspect(SpecificitiesDa, "specificities", false, false);
        log.DeclareAspect(TextSubstitutionsDa, "text substitutions", false, false);
        log.DeclareAspect(VariableCreationsDa, "variable creations", false, false);
        log.DeclareAspect(TablesDa, "table construction", false, false);
        // Upstream names two memory reasons here; Quiddity keeps no memory report.
        AssertionsModule.Logger<Instance>(cm, 'O', Instances.Log);
        AssertionsModule.Logger<Equation>(cm, 'q', Equations.Log);
        AssertionsModule.Logger<NonlocalVariable>(cm, 'Z', NonlocalVariables.Log);

        InternalTests.MakeTestAvailable(cm, Str.Literal("evaluation"), Specifications.PerformEvaluationInternalTest, 0);
        InternalTests.MakeTestAvailable(cm, Str.Literal("dash"), Dash.PerformDashInternalTest, 1);
        InternalTests.MakeTestAvailable(cm, Str.Literal("dashlog"), Dash.PerformDashlogInternalTest, 0);
        InternalTests.MakeTestAvailable(cm, Str.Literal("sentence"), SPVerb.PerformSentenceInternalTest, 1);
        InternalTests.MakeTestAvailable(cm, Str.Literal("description"), SPVerb.PerformDescriptionInternalTest, 1);
    }

    public static void End(CompilerModule cm)
    {
    }


}
