// Ported from Inform 7, assertions module: Chapter 1/Assertions Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int AssembliesDa = 31; // ASSEMBLIES_DA
    public const int AssertionsDa = 32; // ASSERTIONS_DA
    public const int ImplicationsDa = 33; // IMPLICATIONS_DA
    public const int NounResolutionDa = 34; // NOUN_RESOLUTION_DA
    public const int PronounsDa = 35; // PRONOUNS_DA
    public const int RelationDefinitionsDa = 36; // RELATION_DEFINITIONS_DA
}

public sealed partial class AssertionsModule
{
    public static void Start(CompilerModule cm)
    {
        AdjectivalPredicates.Start(cm);
        CreationPredicates.Start(cm);
        CalculusQuasinumericRelations.Start(cm);
        RelationsUniversal.Start(cm);
        ExplicitRelations.Start(cm);
        EqualityDetails.Start(cm);
        KindPredicatesRevisited.Start(cm);
        ImperativeDefinitionFamilies.Create(cm);
        AdjectivesByPhrase.Start(cm);
        AdjectivesByCondition.Start(cm);
        AdjectivesByInterFunction.Start(cm);
        AdjectivesByInterCondition.Start(cm);

        Logger<Heading>(cm, 'H', NameResolution.LogHeadings);
        Logger<Table>(cm, 'B', Tables.Log);
        Logger<TableColumn>(cm, 'C', TablesColumns.Log);

        var log = cm.Foundation.DebuggingLog;
        log.DeclareAspect(AssembliesDa, "assemblies", false, false);
        log.DeclareAspect(AssertionsDa, "assertions", false, true);
        log.DeclareAspect(ImplicationsDa, "implications", false, true);
        log.DeclareAspect(NounResolutionDa, "noun resolution", false, false);
        log.DeclareAspect(PronounsDa, "pronouns", false, false);
        log.DeclareAspect(RelationDefinitionsDa, "relation definitions", false, false);

        InternalTests.MakeTestAvailable(cm, Str.Literal("refinery"), Classifying.PerformRefineryInternalTest, 1);
        InternalTests.MakeTestAvailable(cm, Str.Literal("equation"), Equations.PerformEquationInternalTest, 1);
    }

    public static void End(CompilerModule cm)
    {
    }

    /// <summary>Upstream's <c>REGISTER_WRITER</c>: a <c>$</c> logger which writes to its stream as the debugging log.</summary>
    internal static void Logger<T>(CompilerModule cm, char c, Action<CompilerModule, T?> f) where T : class =>
        cm.Foundation.Writers.RegisterLogger(c, (stream, data) =>
        {
            var save = cm.Foundation.DebugLog;
            cm.Foundation.DebugLog = stream;
            if (cm.Foundation.DebugLog is not null) f(cm, data as T);
            cm.Foundation.DebugLog = save;
        });


}
