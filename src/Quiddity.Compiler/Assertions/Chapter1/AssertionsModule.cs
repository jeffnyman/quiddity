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
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("AssertionsModule__start");

    public static void End(CompilerModule cm) =>
        throw Seam.NotPorted("AssertionsModule__end");
}
