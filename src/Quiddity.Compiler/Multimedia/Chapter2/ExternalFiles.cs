// Ported from Inform 7, multimedia module: Chapter 2/External Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Multimedia;

/// <summary>Upstream's <c>files_data</c>.</summary>
public sealed class FilesData : Allocated
{
    public Wording Name;
    public int UnextendedFilename;
    public TextStream? ExfIdentifier;
    public int FileIsBinary;
    public int FileOwnership;
    public TextStream? IFIDOfOwner;
    public Instance? AsInstance;
    public ParseNode? WhereCreated;
}

public sealed partial class MultimediaModule
{
    public const int OwnedByThisProject = 1; // OWNED_BY_THIS_PROJECT
    public const int OwnedByAnotherProject = 2; // OWNED_BY_ANOTHER_PROJECT
    public const int OwnedBySpecificProject = 3; // OWNED_BY_SPECIFIC_PROJECT

    public Kind? KExternalFile; // K_external_file
    public int AllowExfCreations; // allow_exf_creations
}

public sealed partial class MultimediaNonterminals
{
    private int ExternalFileSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("external_file_sentence_subject_NTMC");

    private int ExternalFileNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("external_file_name_NTMC");

    private int ExternalFileOwnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("external_file_owner_NTMC");

    private int ExternalFileSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("external_file_sentence_object_NTMC");

    private int NewFileSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_file_sentence_object_NTMC");

    private int NewFileSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_file_sentence_object_unarticled_NTMC");

    private int NounphraseExternalFileC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("nounphrase_external_file_NTMC");
}

public static partial class ExternalFiles
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("ExternalFiles__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("ExternalFiles__production_line");

    public static int MakeSpecialMeanings(CompilerModule cm) =>
        throw Seam.NotPorted("ExternalFiles__make_special_meanings");

    public static int NewFileSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("ExternalFiles__new_file_SMF");

    public static void RegisterFile(CompilerModule cm, Wording W, Wording FN) =>
        throw Seam.NotPorted("ExternalFiles__register_file");

    public static int FilesNewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("ExternalFiles__files_new_base_kind_notify");

    public static Instance? FilesCreate(CompilerModule cm, Wording W, int binary, int ownership, TextStream? ifidOfFile, Wording FN) =>
        throw Seam.NotPorted("ExternalFiles__files_create");

    public static int FilesNewNamedInstanceNotify(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("ExternalFiles__files_new_named_instance_notify");
}
