// Ported from Inform 7, if module: Chapter 5/Understand Sentences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>understanding_item</c>.</summary>
public sealed class UnderstandingItem
{
    public Wording QuotedText;
    public Property? QuotedProperty;
    public UnderstandingItem? Next;
}

/// <summary>Upstream's <c>understanding_reference</c>.</summary>
public sealed class UnderstandingReference
{
    public Wording ReferenceText;
    public int CgResult;
    public int Mistaken;
    public Wording MistakeText;
    public int PluralisedReference;
    public int ReversedReference;
    public ActionName? AnReference;
    public ParseNode? SpecReference;
    public Property? PropertyReference;
    public Wording TokenText;
    public Wording WhenText;
    public UnderstandingReference? Next;
}

public sealed partial class IFModule
{
    public const int TraverseForGrammarSmft = 7; // TRAVERSE_FOR_GRAMMAR_SMFT
    public const int CommandUnderstandForm = 1; // COMMAND_UNDERSTAND_FORM
    public const int PropertyUnderstandForm = 2; // PROPERTY_UNDERSTAND_FORM
    public const int GrammarUnderstandForm = 3; // GRAMMAR_UNDERSTAND_FORM
    public const int NothingUnderstandForm = 4; // NOTHING_UNDERSTAND_FORM
    public const int NoUnderstandForm = 5; // NO_UNDERSTAND_FORM
    public const int NoDefinedSmftValues = 8; // NO_DEFINED_SMFT_VALUES
    public const int NoDefinedFormValues = 5; // NO_DEFINED_FORM_VALUES

    public int BaseProblemCount; // base_problem_count
    public UnderstandingReference UrBeingParsed = new(); // ur_being_parsed
}

public sealed partial class IFNonterminals
{
    private int UnderstandSentenceSpC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_sentence_sp_NTMC");

    private int UnderstandRegListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_reg_list_NTMC");

    private int UnderstandRegTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_reg_tail_NTMC");

    private int UnderstandRegEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_reg_entry_NTMC");

    private int UnderstandPropListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_prop_list_NTMC");

    private int UnderstandPropTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_prop_tail_NTMC");

    private int UnderstandPropEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_prop_entry_NTMC");

    private int UnderstandTextOpC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_text_op_NTMC");

    private int UnderstandTextOpUncondC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_text_op_uncond_NTMC");

    private int UnderstandTextOpTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_text_op_tail_NTMC");

    private int UnderstandTextEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_text_entry_NTMC");

    private int UnderstandAsThisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_as_this_NTMC");

    private int UnderstandRefC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_ref_NTMC");

    private int UnderstandCommandOpC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_command_op_NTMC");

    private int UnderstandPropOpC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_prop_op_NTMC");

    private int UnderstandPropOpUncondC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_prop_op_uncond_NTMC");

    private int UnderstandPropRefC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("understand_prop_ref_NTMC");
}

public static partial class Understand
{
    public static int MakeSpecialMeanings(CompilerModule cm) =>
        throw Seam.NotPorted("Understand__make_special_meanings");

    public static void Traverse(CompilerModule cm) =>
        throw Seam.NotPorted("Understand__traverse");

    public static void Visit(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("Understand__visit");

    public static int UnderstandAsSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Understand__understand_as_SMF");

    public static UnderstandingItem? TextItem(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Understand__text_item");

    public static UnderstandingItem? PropertyItem(CompilerModule cm, Property? p) =>
        throw Seam.NotPorted("Understand__property_item");

    public static UnderstandingItem? ListUi(CompilerModule cm, UnderstandingItem? ui1, UnderstandingItem? ui2) =>
        throw Seam.NotPorted("Understand__list_ui");

    public static UnderstandingReference? ListUr(CompilerModule cm, UnderstandingReference? ur1, UnderstandingReference? ur2) =>
        throw Seam.NotPorted("Understand__list_ur");

    public static void InitialiseUr(CompilerModule cm, UnderstandingReference? ur, Wording W) =>
        throw Seam.NotPorted("Understand__initialise_ur");

    public static UnderstandingReference? PreserveUr(CompilerModule cm) =>
        throw Seam.NotPorted("Understand__preserve_ur");

    public static void IssuePMUnderstandVague(CompilerModule cm) =>
        throw Seam.NotPorted("Understand__issue_PM_UnderstandVague");

    public static void UnderstandSentence(CompilerModule cm, Wording W, Wording ASW) =>
        throw Seam.NotPorted("Understand__understand_sentence");

    public static void CommandBlock(CompilerModule cm, Wording W, Wording ASW) =>
        throw Seam.NotPorted("Understand__command_block");

    public static void PropertyBlock(CompilerModule cm, Property? pr, int level, InferenceSubject? subj, Wording WHENW) =>
        throw Seam.NotPorted("Understand__property_block");

    public static void NothingBlock(CompilerModule cm, UnderstandingReference? ur, Wording WHENW) =>
        throw Seam.NotPorted("Understand__nothing_block");

    public static CommandGrammar? Consultation(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Understand__consultation");

    public static void TextBlock(CompilerModule cm, Wording W, UnderstandingReference? ur) =>
        throw Seam.NotPorted("Understand__text_block");
}
