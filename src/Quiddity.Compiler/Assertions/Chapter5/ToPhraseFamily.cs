// Ported from Inform 7, assertions module: Chapter 5/To Phrase Family.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>to_family_data</c>.</summary>
public sealed class ToFamilyData : Allocated
{
    public Wording PrototypeText;
    public Wording ConstantName;
    public Wording PhDocumentationSymbol;
    public ConstantPhrase? AsConstant;
    public int ExplicitNameUsedInMaths;
    public Wording ExplicitNameForInverse;
    public int ToBegin;
    public ImperativeDefn? NextInLogicalOrder;
    public int SequenceCount;
}

/// <summary>Upstream's <c>constant_phrase</c>.</summary>
public sealed class ConstantPhrase : Allocated
{
    public Noun? Name;
    public ImperativeDefn? DefnMeant;
    public Kind? CphrKind;
    public InterName? CphrIname;
    public Wording AssociatedPreambleText;
    public TextStream? InterAlias;
}

public sealed partial class AssertionsModule
{
    public const int BeforePh = -3; // BEFORE_PH
    public const int SubschemaPh = -1; // SUBSCHEMA_PH
    public const int EqualPh = 0; // EQUAL_PH
    public const int SuperschemaPh = 1; // SUPERSCHEMA_PH
    public const int IncomparablePh = 2; // INCOMPARABLE_PH
    public const int AfterPh = 3; // AFTER_PH
    public const int ConflictedPh = 4; // CONFLICTED_PH

    public ImperativeDefnFamily? ToPhraseIdf; // to_phrase_idf
    public int NoNowPhrases; // no_now_phrases
    public ImperativeDefn? FirstInLogicalOrder; // first_in_logical_order
}

public sealed partial class AssertionsNonterminals
{
    private int ToPhrasePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("to_phrase_preamble_NTMC");

    private int NowPhrasePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("now_phrase_preamble_NTMC");

    private int BeginPhrasePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("begin_phrase_preamble_NTMC");
}

public static partial class ToPhraseFamily
{
    public static void CreateFamily(CompilerModule cm) =>
        throw Seam.NotPorted("ToPhraseFamily__create_family");

    public static ToFamilyData? NewData(CompilerModule cm) =>
        throw Seam.NotPorted("ToPhraseFamily__new_data");

    public static void Claim(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__claim");

    public static void Assess(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__assess");

    public static void GivenBody(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__given_body");

    public static ImperativeDefn? GetNext(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__get_next");

    public static void SetNext(CompilerModule cm, ImperativeDefn? id, ImperativeDefn? next) =>
        throw Seam.NotPorted("ToPhraseFamily__set_next");

    public static int Cmp(CompilerModule cm, IdBody? idb1, IdBody? idb2) =>
        throw Seam.NotPorted("ToPhraseFamily__cmp");

    public static void Register(CompilerModule cm, ImperativeDefnFamily? self) =>
        throw Seam.NotPorted("ToPhraseFamily__register");

    public static void Compile(CompilerModule cm, ImperativeDefnFamily? self, ref int totalPhrasesCompiled, int totalPhrasesToCompile) =>
        throw Seam.NotPorted("ToPhraseFamily__compile");

    public static IdBody? MeaningAsPhrase(CompilerModule cm, ExcerptMeaning? em) =>
        throw Seam.NotPorted("ToPhraseFamily__meaning_as_phrase");

    public static int SequenceCount(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("ToPhraseFamily__sequence_count");

    public static int AllowsInline(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__allows_inline");

    public static int IncludeInPhrasebookIndex(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__include_in_Phrasebook_index");

    public static IdBody? Inverse(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__inverse");

    public static ConstantPhrase? ConstantPhrase(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__constant_phrase");

    public static Wording GetPrototypeText(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__get_prototype_text");

    public static Wording ConstantName(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__constant_name");

    public static int HasNameAsConstant(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__has_name_as_constant");

    public static Wording GetEquationForm(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__get_equation_form");

    public static Wording DocRef(CompilerModule cm, ImperativeDefn? id) =>
        throw Seam.NotPorted("ToPhraseFamily__doc_ref");

    public static ConstantPhrase? CreateConstant(CompilerModule cm, Wording NW, Wording RW) =>
        throw Seam.NotPorted("ToPhraseFamily__create_constant");

    public static ConstantPhrase? ParseConstant(CompilerModule cm, Wording NW) =>
        throw Seam.NotPorted("ToPhraseFamily__parse_constant");

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2) =>
        throw Seam.NotPorted("ToPhraseFamily__translates");

    public static Kind? Kind(CompilerModule cm, ConstantPhrase? cphr) =>
        throw Seam.NotPorted("ToPhraseFamily__kind");

    public static IdBody? BodyOfConstant(CompilerModule cm, ConstantPhrase? cphr) =>
        throw Seam.NotPorted("ToPhraseFamily__body_of_constant");

    public static ImperativeDefn? ToBegin(CompilerModule cm) =>
        throw Seam.NotPorted("ToPhraseFamily__to_begin");
}
