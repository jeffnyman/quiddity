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
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("ValuesModule__start");

    public static void End(CompilerModule cm) =>
        throw Seam.NotPorted("ValuesModule__end");
}
