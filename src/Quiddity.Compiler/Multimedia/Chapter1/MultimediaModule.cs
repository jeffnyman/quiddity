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
    public static void Start(CompilerModule cm)
    {
        var features = cm.Arch.Features;
        var m = cm.Multimedia;
        m.MultimediaFeature = features.New(null, Str.Literal("multimedia"), null);
        m.FiguresFeature = features.New(() => Figures.Start(cm), Str.Literal("figures"), m.MultimediaFeature);
        m.SoundsFeature = features.New(() => Sounds.Start(cm), Str.Literal("sounds"), m.MultimediaFeature);
        m.FilesFeature = features.New(() => ExternalFiles.Start(cm), Str.Literal("glulx external files"),
            m.MultimediaFeature);
        m.InternalFilesFeature = features.New(() => InternalFiles.Start(cm), Str.Literal("glulx internal files"),
            m.MultimediaFeature);

        cm.Foundation.DebuggingLog.DeclareAspect(MultimediaCreationsDa, "figure creations", false, false);
    }

    public static void End(CompilerModule cm)
    {
    }


}
