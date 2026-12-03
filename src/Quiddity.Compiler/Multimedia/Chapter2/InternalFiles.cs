// Ported from Inform 7, multimedia module: Chapter 2/Internal Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Multimedia;

/// <summary>Upstream's <c>internal_files_data</c>.</summary>
public sealed class InternalFilesData : Allocated
{
    public Wording Name;
    public int UnextendedFilename;
    public Filename? LocalFilename;
    public TextStream? InfIdentifier;
    public int FileFormat;
    public Instance? AsInstance;
    public ParseNode? WhereCreated;
    public int ResourceId;
}

public sealed partial class MultimediaModule
{
    public Kind? KInternalFile; // K_internal_file
    public int AllowInfCreations; // allow_inf_creations
}

public static partial class InternalFiles
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("InternalFiles__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("InternalFiles__production_line");

    public static int FilesNewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("InternalFiles__files_new_base_kind_notify");

    public static Instance? FilesCreate(CompilerModule cm, int format, Wording W, Wording FN) =>
        throw Seam.NotPorted("InternalFiles__files_create");

    public static int FilesNewNamedInstanceNotify(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("InternalFiles__files_new_named_instance_notify");

    public static void WriteFilesManifest(CompilerModule cm, TextStream? OUT) =>
        throw Seam.NotPorted("InternalFiles__write_files_manifest");

    public static void WriteBlurbCommands(CompilerModule cm, TextStream? OUT) =>
        throw Seam.NotPorted("InternalFiles__write_blurb_commands");
}
