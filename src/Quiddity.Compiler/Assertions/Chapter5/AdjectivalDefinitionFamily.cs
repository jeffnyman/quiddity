// Ported from Inform 7, assertions module: Chapter 5/Adjectival Definition Family.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>definition</c>.</summary>
public sealed class Definition : Allocated
{
    public ParseNode? DefinitionNode;
    public ParseNode? Node;
    public int Format;
    public Wording ConditionToMatch;
    public Wording DomainCalling;
    public AdjectiveMeaning? AmOfDef;
}

public sealed partial class AssertionsModule
{
    public const int DefinedPositively = 1; // DEFINED_POSITIVELY
    public const int DefinedNegatively = -1; // DEFINED_NEGATIVELY
    public const int DefinedPhrasally = 0; // DEFINED_PHRASALLY
    public const int DefinedInSomeWayNotYetKnown = -2; // DEFINED_IN_SOME_WAY_NOT_YET_KNOWN

    public ImperativeDefnFamily? AdjectivalIdf; // adjectival_idf
}

public sealed partial class AssertionsNonterminals
{
    private int DefinitionPreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("definition_preamble_NTMC");

    private int DefinitionHeaderC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("definition_header_NTMC");

    private int AdjectiveDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("adjective_definition_NTMC");

    private int AdjectiveDomainC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("adjective_domain_NTMC");

    private int AdjectiveWordingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("adjective_wording_NTMC");
}

public static partial class AdjectivalDefinitionFamily
{
    public static void CreateFamily(CompilerModule cm) =>
        throw Seam.NotPorted("AdjectivalDefinitionFamily__create_family");

    public static void Identify(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("AdjectivalDefinitionFamily__identify");

    public static int AllowsEmpty(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("AdjectivalDefinitionFamily__allows_empty");

    public static void GivenBody(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("AdjectivalDefinitionFamily__given_body");

    public static void Compile(CompilerModule cm, ImperativeDefnFamily? self, ref int totalPhrasesCompiled, int totalPhrasesToCompile) =>
        throw Seam.NotPorted("AdjectivalDefinitionFamily__compile");

    public static void LookForHeaders(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("AdjectivalDefinitionFamily__look_for_headers");

    public static int VetName(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("AdjectivalDefinitionFamily__vet_name");

    public static Definition? NewDefinition(CompilerModule cm, ParseNode? q) =>
        throw Seam.NotPorted("AdjectivalDefinitionFamily__new_definition");
}
