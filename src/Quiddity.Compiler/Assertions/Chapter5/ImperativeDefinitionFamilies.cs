// Ported from Inform 7, assertions module: Chapter 5/Imperative Definition Families.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>imperative_defn_family</c>.</summary>
public sealed class ImperativeDefnFamily : Allocated
{
    public TextStream? FamilyName;
    public MethodSet? Methods;
    public int CompileLast;
}

public sealed partial class AssertionsModule
{
    public const int IdentifyImpDefnMtid = 75; // IDENTIFY_IMP_DEFN_MTID
    public const int AssessImpDefnMtid = 76; // ASSESS_IMP_DEFN_MTID
    public const int GivenBodyImpDefnMtid = 77; // GIVEN_BODY_IMP_DEFN_MTID
    public const int RegisterImpDefnMtid = 78; // REGISTER_IMP_DEFN_MTID
    public const int ToRcdImpDefnMtid = 79; // TO_RCD_IMP_DEFN_MTID
    public const int AssessmentCompleteImpDefnMtid = 80; // ASSESSMENT_COMPLETE_IMP_DEFN_MTID
    public const int AllowsRuleOnlyPhrasesImpDefnMtid = 81; // ALLOWS_RULE_ONLY_PHRASES_IMP_DEFN_MTID
    public const int AllowsEmptyImpDefnMtid = 82; // ALLOWS_EMPTY_IMP_DEFN_MTID
    public const int AllowsInlineImpDefnMtid = 83; // ALLOWS_INLINE_IMP_DEFN_MTID
    public const int CompileImpDefnMtid = 84; // COMPILE_IMP_DEFN_MTID
    public const int PhrasebookIndexImpDefnMtid = 85; // PHRASEBOOK_INDEX_IMP_DEFN_MTID

    public ImperativeDefnFamily? UnknownIdf; // unknown_idf
}

public static partial class ImperativeDefinitionFamilies
{
    public static void Create(CompilerModule cm) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__create");

    public static ImperativeDefnFamily? New(CompilerModule cm, TextStream? name, int last) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__new");

    public static void Identify(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__identify");

    public static void Assess(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__assess");

    public static void GivenBody(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__given_body");

    public static void Register(CompilerModule cm, ImperativeDefnFamily? f) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__register");

    public static IdRuntimeContextData? ToPhrcd(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__to_phrcd");

    public static void AssessmentComplete(CompilerModule cm, ImperativeDefnFamily? f) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__assessment_complete");

    public static int GoesInRulebooks(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__goes_in_rulebooks");

    public static int AllowsEmpty(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__allows_empty");

    public static int AllowsInline(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__allows_inline");

    public static void Compile(CompilerModule cm, ImperativeDefnFamily? f, ref int totalPhrasesCompiled, int totalPhrasesToCompile) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__compile");

    public static int IncludeInPhrasebookIndex(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitionFamilies__include_in_Phrasebook_index");
}
