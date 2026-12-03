// Ported from Inform 7, multimedia module: Chapter 1/Multimedia Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Multimedia;

public sealed partial class MultimediaModule
{
    public const int MultimediaCreationsDa = 75; // MULTIMEDIA_CREATIONS_DA

    public CompilerFeature? MultimediaFeature; // multimedia_feature
    public CompilerFeature? FiguresFeature; // figures_feature
    public CompilerFeature? SoundsFeature; // sounds_feature
    public CompilerFeature? FilesFeature; // files_feature
    public CompilerFeature? InternalFilesFeature; // internal_files_feature
}

public sealed partial class MultimediaModule
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("MultimediaModule__start");

    public static void End(CompilerModule cm) =>
        throw Seam.NotPorted("MultimediaModule__end");
}
