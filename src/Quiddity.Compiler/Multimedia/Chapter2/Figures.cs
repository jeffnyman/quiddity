// Ported from Inform 7, multimedia module: Chapter 2/Figures.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Multimedia;

/// <summary>Upstream's <c>figures_data</c>.</summary>
public sealed class FiguresData : Allocated
{
    public Wording Name;
    public Filename? FilenameOfImageFile;
    public int FigureNumber;
    public int AltDescription;
    public Instance? AsInstance;
}

public sealed partial class MultimediaModule
{
    public Kind? KFigureName; // K_figure_name
    public FiguresData? FCoverArt; // F_cover_art
    public int AllowFigureCreations; // allow_figure_creations
}

public sealed partial class MultimediaNonterminals
{
    private int NewFigureSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_figure_sentence_object_NTMC");

    private int NewFigureSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_figure_sentence_object_unarticled_NTMC");

    private int NounphraseFigureC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("nounphrase_figure_NTMC");

    private int FigureSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("figure_sentence_object_NTMC");

    private int FigureSourceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("figure_source_NTMC");

    private int NotableFiguresC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_figures_NTMC");
}

public static partial class Figures
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Figures__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("Figures__production_line");

    public static int MakeSpecialMeanings(CompilerModule cm) =>
        throw Seam.NotPorted("Figures__make_special_meanings");

    public static int NewFigureSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Figures__new_figure_SMF");

    public static void RegisterFigure(CompilerModule cm, Wording W, Wording FN) =>
        throw Seam.NotPorted("Figures__register_figure");

    public static int FiguresNewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("Figures__figures_new_base_kind_notify");

    public static Instance? FiguresCreate(CompilerModule cm, Wording W, int id, Filename? figureFile, int alt) =>
        throw Seam.NotPorted("Figures__figures_create");

    public static int FiguresNewNamedInstanceNotify(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Figures__figures_new_named_instance_notify");

    public static WideText DescriptionOfCoverArt(CompilerModule cm) =>
        throw Seam.NotPorted("Figures__description_of_cover_art");

    public static void WritePictureManifest(CompilerModule cm, TextStream? OUT, int includeCover, string? coverArtFormat) =>
        throw Seam.NotPorted("Figures__write_picture_manifest");

    public static void WriteBlurbCommands(CompilerModule cm, TextStream? OUT) =>
        throw Seam.NotPorted("Figures__write_blurb_commands");

    public static void WriteCoverBlurbCommand(CompilerModule cm, TextStream? OUT, Filename? F, int altWn) =>
        throw Seam.NotPorted("Figures__write_cover_blurb_command");

    public static void WriteBlurbCommandFor(CompilerModule cm, TextStream? OUT, int n, int altWn, Filename? F) =>
        throw Seam.NotPorted("Figures__write_blurb_command_for");

    public static void WriteCopyCommands(CompilerModule cm, ReleaseInstructions? rel) =>
        throw Seam.NotPorted("Figures__write_copy_commands");
}
