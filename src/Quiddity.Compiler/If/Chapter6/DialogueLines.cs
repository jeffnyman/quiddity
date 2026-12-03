// Ported from Inform 7, if module: Chapter 6/Dialogue Lines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>dialogue_line</c>.</summary>
public sealed class DialogueLine : Allocated
{
    public Wording LineName;
    public Instance? AsInstance;
    public ParseNode? LineAt;
    public int Narration;
    public int Elaborated;
    public int WithoutSpeaking;
    public Wording SpeakerText;
    public int SpeakerIsPlayer;
    public ParseNode? SpeakerDescription;
    public Wording InterlocutorText;
    public int InterlocutorIsPlayer;
    public ParseNode? InterlocutorDescription;
    public Wording SpeechText;
    public List<ParseNode>? Mentioning;
    public PerformanceStyle? HowPerformed;
    public DialogueNode? AsNode;
    public DialogueLineCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int LineNameDlc = 1; // LINE_NAME_DLC
    public const int MentioningDlc = 2; // MENTIONING_DLC
    public const int IfDlc = 3; // IF_DLC
    public const int UnlessDlc = 4; // UNLESS_DLC
    public const int BeforeDlc = 5; // BEFORE_DLC
    public const int AfterDlc = 6; // AFTER_DLC
    public const int NowDlc = 7; // NOW_DLC
    public const int ToDlc = 8; // TO_DLC
    public const int WithoutSpeakingDlc = 9; // WITHOUT_SPEAKING_DLC
    public const int StyleDlc = 10; // STYLE_DLC
    public const int NoDefinedDlcValues = 10; // NO_DEFINED_DLC_VALUES
}

public sealed partial class IFNonterminals
{
    private int DialogueIsNarrationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("dialogue_is_narration_NTMC");

    private int DialogueLineClauseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("dialogue_line_clause_NTMC");

    private int SpeakerDescriptionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("speaker_description_NTMC");
}

public static partial class DialogueLines
{
    public static DialogueLine? New(CompilerModule cm, ParseNode? PN) =>
        throw Seam.NotPorted("DialogueLines__new");

    public static void WriteDlc(CompilerModule cm, TextStream? OUT, int c) =>
        throw Seam.NotPorted("DialogueLines__write_dlc");

    public static void DecideLineMentions(CompilerModule cm) =>
        throw Seam.NotPorted("DialogueLines__decide_line_mentions");

    public static void ApplyProperty(CompilerModule cm, DialogueLine? dl, Property? prn) =>
        throw Seam.NotPorted("DialogueLines__apply_property");

    public static void ApplyPropertyValue(CompilerModule cm, DialogueLine? dl, ParseNode? val) =>
        throw Seam.NotPorted("DialogueLines__apply_property_value");
}
