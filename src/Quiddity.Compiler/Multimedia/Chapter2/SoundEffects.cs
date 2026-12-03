// Ported from Inform 7, multimedia module: Chapter 2/Sound Effects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Multimedia;

/// <summary>Upstream's <c>sounds_data</c>.</summary>
public sealed class SoundsData : Allocated
{
    public Wording Name;
    public Filename? FilenameOfSoundFile;
    public int SoundNumber;
    public int AltDescription;
    public Instance? AsInstance;
}

public sealed partial class MultimediaModule
{
    public Kind? KSoundName; // K_sound_name
    public int AllowSoundCreations; // allow_sound_creations
}

public sealed partial class MultimediaNonterminals
{
    private int NewSoundSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_sound_sentence_object_NTMC");

    private int NewSoundSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_sound_sentence_object_unarticled_NTMC");

    private int NounphraseSoundC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("nounphrase_sound_NTMC");

    private int SoundSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("sound_sentence_object_NTMC");

    private int SoundSourceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("sound_source_NTMC");
}

public static partial class Sounds
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("Sounds__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("Sounds__production_line");

    public static int MakeSpecialMeanings(CompilerModule cm) =>
        throw Seam.NotPorted("Sounds__make_special_meanings");

    public static int NewSoundSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("Sounds__new_sound_SMF");

    public static void RegisterSound(CompilerModule cm, Wording W, Wording FN) =>
        throw Seam.NotPorted("Sounds__register_sound");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("Sounds__new_base_kind_notify");

    public static Instance? SoundsCreate(CompilerModule cm, Wording W, int id, Filename? soundFile, int alt) =>
        throw Seam.NotPorted("Sounds__sounds_create");

    public static int NewNamedInstanceNotify(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Sounds__new_named_instance_notify");

    public static void WriteSoundsManifest(CompilerModule cm, TextStream? OUT) =>
        throw Seam.NotPorted("Sounds__write_sounds_manifest");

    public static void WriteBlurbCommands(CompilerModule cm, TextStream? OUT) =>
        throw Seam.NotPorted("Sounds__write_blurb_commands");

    public static void WriteCopyCommands(CompilerModule cm, ReleaseInstructions? rel) =>
        throw Seam.NotPorted("Sounds__write_copy_commands");
}
