// Ported from Inform 7, assertions module: Chapter 5/Imperative Definitions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>imperative_defn</c>.</summary>
public sealed class ImperativeDefn : Allocated
{
    public ImperativeDefnFamily? Family;
    public object? FamilySpecificData;
    public ParseNode? At;
    public IdBody? BodyOfDefn;
    public Wording LogText;
}

/// <summary>Upstream's <c>id_body</c>.</summary>
public sealed class IdBody : Allocated
{
    public ImperativeDefn? HeadOfDefn;
    public IdTypeData TypeData = new();
    public IdRuntimeContextData RuntimeContextData = new();
    public IdCompilationData CompilationData = new();
}

public sealed partial class AssertionsModule
{
    public const int MaxInlineDefnLength = 1024; // MAX_INLINE_DEFN_LENGTH

    public int TotalPhrasesToCompile; // total_phrases_to_compile
    public int TotalPhrasesCompiled; // total_phrases_compiled
}

public sealed partial class AssertionsNonterminals
{
    private int InlinePhraseDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("inline_phrase_definition_NTMC");
}

public static partial class ImperativeDefinitions
{
    public static ImperativeDefn? New(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("ImperativeDefinitions__new");

    public static void WriteCommentDescribing(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitions__write_comment_describing");

    public static void AssessAll(CompilerModule cm) =>
        throw Seam.NotPorted("ImperativeDefinitions__assess_all");

    public static void CompileFirstBlock(CompilerModule cm) =>
        throw Seam.NotPorted("ImperativeDefinitions__compile_first_block");

    public static IdBody? NewBody(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitions__new_body");

    public static void DetectInline(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitions__detect_inline");

    public static void LogBody(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("ImperativeDefinitions__log_body");

    public static void LogBodyFuller(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("ImperativeDefinitions__log_body_fuller");

    public static void WriteHTMLRepresentation(CompilerModule cm, TextStream? OUT, IdBody? idb, int format) =>
        throw Seam.NotPorted("ImperativeDefinitions__write_HTML_representation");

    public static ParseNode? HeaderAt(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ImperativeDefinitions__header_at");

    public static ParseNode? BodyAt(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("ImperativeDefinitions__body_at");
}
