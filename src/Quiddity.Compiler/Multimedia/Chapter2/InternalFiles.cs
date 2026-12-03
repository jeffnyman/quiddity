// Ported from Inform 7, multimedia module: Chapter 2/Internal Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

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
    private const string InternalFilesW = "inform7/multimedia-module/Chapter 2/Internal Files.w";

    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)FilesNewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.NewInstanceNotifyPlug,
            (Func<CompilerModule, Instance?, int>)FilesNewNamedInstanceNotify);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.Inter1Cseq)
            Sequence.Bench(cm, sequenceTimer, "RTMultimedia__compile_internal_files",
                RTMultimedia.CompileInternalFiles);
        return 0;
    }

    public static int FilesNewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (Str.EqWideString(name, "INTERNAL_FILE_TY"))
        {
            cm.Multimedia.KInternalFile = newBase;
            return 1;
        }
        return 0;
    }

    public static Instance? FilesCreate(CompilerModule cm, int format, Wording W, Wording FN)
    {
        var m = cm.Multimedia;
        m.AllowInfCreations = 1;
        Assert.True(cm, PropositionsAbstract.ToCreateSomething(cm, m.KInternalFile, W), Certainty.CertainCe);
        m.AllowInfCreations = 0;
        var I = Instances.Latest(cm);
        var ifd = (InternalFilesData)I!.AsSubject!.AdditionalDataForFeatures[m.InternalFilesFeature!.AllocationId]!;
        ifd.Name = W;
        ifd.UnextendedFilename = Wordings.FirstWn(FN);
        ifd.FileFormat = format;
        ifd.WhereCreated = cm.Syntax.CurrentSentence;
        ifd.AsInstance = I;
        ifd.ResourceId = Task.GetNextFreeBlorbResourceID(cm);
        var leaf = Str.New();
        cm.Words.Word.Dequote(Wordings.FirstWn(FN));
        cm.Foundation.WriteTo(leaf, "%N", Wordings.FirstWn(FN));
        ifd.LocalFilename = ResourceFinder.FindResource(cm, Task.DataDepartment(cm), leaf, FN);
        return I;
    }

    public static int FilesNewNamedInstanceNotify(CompilerModule cm, Instance? I)
    {
        var m = cm.Multimedia;
        if (m.KInternalFile is null) return 0;
        var K = Instances.ToKind(cm, I);
        if (KindsK.Eq(K, m.KInternalFile))
        {
            if (m.AllowInfCreations == 0)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_BackdoorInternalFileCreation", InternalFilesW, 87),
                    "this is not the way to create a new internal file",
                    "which should be done with a special 'The internal data file " +
                    "... is called ...' sentence.");
            I!.AsSubject!.AdditionalDataForFeatures[m.InternalFilesFeature!.AllocationId] =
                cm.Foundation.Memory.Create<InternalFilesData>();
            return 1;
        }
        return 0;
    }

    public static void WriteFilesManifest(CompilerModule cm, TextStream? OUT)
    {
        if (cm.Multimedia.KInternalFile is null) return;
        var f = cm.Foundation;
        if (f.Memory.NumberCreated<InternalFilesData>() == 0) return;
        f.WriteTo(OUT, "<key>Data</key>\n");
        f.WriteTo(OUT, "<dict>\n"); Streams.Indent(OUT);
        foreach (var ifd in f.Memory.LoopOver<InternalFilesData>())
        {
            f.WriteTo(OUT, "<key>%d</key>\n", ifd.ResourceId);
            var rel = Str.New();
            Filenames.ToTextRelative(rel, ifd.LocalFilename, Projects.MaterialsPath(Task.Project(cm)));
            f.WriteTo(OUT, "<string>%S</string>\n", rel);
        }
        Streams.Outdent(OUT, f.Errors.HaveOccurred); f.WriteTo(OUT, "</dict>\n");
    }

    public static void WriteBlurbCommands(CompilerModule cm, TextStream? OUT)
    {
        if (cm.Multimedia.KInternalFile is null) return;
        var f = cm.Foundation;
        foreach (var ifd in f.Memory.LoopOver<InternalFilesData>())
        {
            f.WriteTo(OUT, "data %d \"%f\" type ", ifd.ResourceId, ifd.LocalFilename);
            switch (ifd.FileFormat)
            {
                case MultimediaModule.InternalTextFileNfsmf: f.WriteTo(OUT, "TEXT"); break;
                case MultimediaModule.InternalBinaryFileNfsmf: f.WriteTo(OUT, "BINA"); break;
            }
            f.WriteTo(OUT, "\n");
        }
    }
}
