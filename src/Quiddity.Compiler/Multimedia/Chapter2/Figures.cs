// Ported from Inform 7, multimedia module: Chapter 2/Figures.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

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
    private const string FiguresW = "inform7/multimedia-module/Chapter 2/Figures.w";

    /// <summary>Upstream's Preform variable <c>&lt;&lt;alttext&gt;&gt;</c>, shared by figures and sounds.</summary>
    public int Alttext;

    private int NewFigureSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NewFigureSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NounphraseFigureC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = Diagrams.NewUnparsedNoun(Module!.Linguistics, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int FigureSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; Alttext = r[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int FigureSourceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = -1; break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_PictureNotTextual", FiguresW, 79),
                    "a figure can only be declared as a quoted file name",
                    "which should be the name of a JPEG or PNG image inside the " +
                    "project's .materials folder. For instance, 'Figure 2 is the " +
                    "file \"Crossed Swords.png\".'");
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NotableFiguresC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class Figures
{
    private const string FiguresW = "inform7/multimedia-module/Chapter 2/Figures.w";

    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.MakeSpecialMeaningsPlug,
            (Func<CompilerModule, int>)MakeSpecialMeanings);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)FiguresNewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.NewInstanceNotifyPlug,
            (Func<CompilerModule, Instance?, int>)FiguresNewNamedInstanceNotify);
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.Inter1Cseq)
            Sequence.Bench(cm, sequenceTimer, "RTMultimedia__compile_figures", RTMultimedia.CompileFigures);
        return 0;
    }

    public static int MakeSpecialMeanings(CompilerModule cm)
    {
        BootVerbs.Declare(cm, NewFigureSMF, "new-figure", 2);
        return 0;
    }

    public static int NewFigureSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var nts = cm.Multimedia.Nonterminals;
        var preform = cm.Words.Preform;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if ((preform.ParseNtAgainstWordRange(nts.NounphraseFigure, SW) != 0) &&
                    (preform.ParseNtAgainstWordRange(nts.NewFigureSentenceObject, OW) != 0))
                {
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
                RegisterFigure(cm, Node.GetText(V!.Next), Node.GetText(V.Next!.Next));
                break;
        }
        return 0;
    }

    public static void RegisterFigure(CompilerModule cm, Wording W, Wording FN)
    {
        var nts = cm.Multimedia.Nonterminals;
        nts.Alttext = -1;
        if (cm.Words.Preform.ParseNtAgainstWordRange(nts.FigureSentenceObject, FN) != 0)
        {
            var wn = cm.Words.Nonterminals.MostRecentResult;
            if (wn > 0) cm.Words.Word.Dequote(wn);
            if (nts.Alttext > 0) cm.Words.Word.Dequote(nts.Alttext);
            // Vet the figure name for safety
            AssertionsCreator.VetNameForNoun(cm, W);
            if ((cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, W) != 0) &&
                (Rvalues.IsCONSTANTOfKind(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP,
                    cm.Multimedia.KFigureName) != 0))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_PictureDuplicate", FiguresW, 132),
                    "this is already the name of a Figure",
                    "so there must be some duplication somewhere.");
                return;
            }
            var id = 1;
            if (wn >= 0) id = Task.GetNextFreeBlorbResourceID(cm);
            var leaf = Str.New();
            cm.Foundation.WriteTo(leaf, "%N", wn);
            if ((wn >= 0) && Str.IsWhitespace(leaf))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_FigureWhiteSpace", FiguresW, 110),
                    "this is not a filename I can use",
                    "because it is either empty or contains only spaces.");
                return;
            }
            Filename? figureFile = null;
            if (wn >= 0)
                figureFile = ResourceFinder.FindResource(cm, Task.FiguresDepartment(cm), leaf, FN);
            if ((wn < 0) || (figureFile is not null))
            {
                FiguresCreate(cm, W, id, figureFile, nts.Alttext);
                if (cm.Foundation.DebuggingLog.AspectSwitchedOn(MultimediaModule.MultimediaCreationsDa))
                    cm.Foundation.Log("Created figure <%W> = filename '%f' = resource ID %d\n",
                        W, figureFile, id);
            }
        }
    }

    public static int FiguresNewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (Str.EqWideString(name, "FIGURE_NAME_TY"))
        {
            cm.Multimedia.KFigureName = newBase;
            return 1;
        }
        return 0;
    }

    public static Instance? FiguresCreate(CompilerModule cm, Wording W, int id, Filename? figureFile, int alt)
    {
        var m = cm.Multimedia;
        m.AllowFigureCreations = 1;
        Assert.True(cm, PropositionsAbstract.ToCreateSomething(cm, m.KFigureName, W), Certainty.CertainCe);
        m.AllowFigureCreations = 0;
        var I = Instances.Latest(cm);
        var figd = Data(cm, I);
        figd.FilenameOfImageFile = figureFile;
        figd.Name = W;
        figd.FigureNumber = id;
        figd.AltDescription = alt;
        figd.AsInstance = I;
        if (id == 1) m.FCoverArt = figd;
        return I;
    }

    /// <summary>Upstream's <c>FEATURE_DATA_ON_INSTANCE(figures, I)</c>.</summary>
    private static FiguresData Data(CompilerModule cm, Instance? I) =>
        (FiguresData)I!.AsSubject!.AdditionalDataForFeatures[cm.Multimedia.FiguresFeature!.AllocationId]!;

    public static int FiguresNewNamedInstanceNotify(CompilerModule cm, Instance? I)
    {
        var m = cm.Multimedia;
        if ((m.KFigureName is not null) && KindsK.Eq(Instances.ToKind(cm, I), m.KFigureName))
        {
            if (m.AllowFigureCreations == 0)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_BackdoorFigureCreation", FiguresW, 195),
                    "this is not the way to create a new figure name",
                    "which should be done with a special 'Figure ... is the file ...' " +
                    "sentence.");
            I!.AsSubject!.AdditionalDataForFeatures[m.FiguresFeature!.AllocationId] =
                cm.Foundation.Memory.Create<FiguresData>();
            return 1;
        }
        return 0;
    }

    public static WideText DescriptionOfCoverArt(CompilerModule cm)
    {
        var art = cm.Multimedia.FCoverArt;
        if ((art is null) || (art.AltDescription == -1)) return WideText.FromString("");
        return cm.Words.Lexer.WordText(art.AltDescription);
    }

    public static void WritePictureManifest(CompilerModule cm, TextStream? OUT, int includeCover, string? coverArtFormat)
    {
        if (!Features.IsActive(cm.Multimedia.FiguresFeature!)) return;
        var f = cm.Foundation;
        f.WriteTo(OUT, "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n");
        f.WriteTo(OUT, "<!DOCTYPE plist PUBLIC \"-//Apple Computer//DTD PLIST 1.0//EN\" " +
            "\"http://www.apple.com/DTDs/PropertyList-1.0.dtd\">\n");
        f.WriteTo(OUT, "<plist version=\"1.0\">\n"); Streams.Indent(OUT);
        f.WriteTo(OUT, "<dict>\n"); Streams.Indent(OUT);
        f.WriteTo(OUT, "<key>Graphics</key>\n");
        f.WriteTo(OUT, "<dict>\n"); Streams.Indent(OUT);
        if (includeCover != 0)
        {
            f.WriteTo(OUT, "<key>1</key>\n");
            Filename? large;
            if (coverArtFormat == "jpg")
                large = Task.LargeCoverArtFile(cm, 1);
            else
                large = Task.LargeCoverArtFile(cm, 0);
            f.WriteTo(OUT, "<string>%f</string>\n", large);
        }
        foreach (var figd in f.Memory.LoopOver<FiguresData>())
            if (figd.FigureNumber > 1)
            {
                f.WriteTo(OUT, "<key>%d</key>\n", figd.FigureNumber);
                var rel = Str.New();
                Filenames.ToTextRelative(rel, figd.FilenameOfImageFile,
                    Projects.MaterialsPath(Task.Project(cm)));
                f.WriteTo(OUT, "<string>%S</string>\n", rel);
            }
        Streams.Outdent(OUT, f.Errors.HaveOccurred); f.WriteTo(OUT, "</dict>\n");
        Sounds.WriteSoundsManifest(cm, OUT);
        InternalFiles.WriteFilesManifest(cm, OUT);
        Streams.Outdent(OUT, f.Errors.HaveOccurred); f.WriteTo(OUT, "</dict>\n");
        Streams.Outdent(OUT, f.Errors.HaveOccurred); f.WriteTo(OUT, "</plist>\n");
    }

    public static void WriteBlurbCommands(CompilerModule cm, TextStream? OUT)
    {
        if (!Features.IsActive(cm.Multimedia.FiguresFeature!)) return;
        foreach (var figd in cm.Foundation.Memory.LoopOver<FiguresData>())
            if (figd.FigureNumber > 1)
                WriteBlurbCommandFor(cm, OUT, figd.FigureNumber, figd.AltDescription, figd.FilenameOfImageFile);
    }

    public static void WriteCoverBlurbCommand(CompilerModule cm, TextStream? OUT, Filename? F, int altWn) =>
        WriteBlurbCommandFor(cm, OUT, 1, altWn, F);

    public static void WriteBlurbCommandFor(CompilerModule cm, TextStream? OUT, int n, int altWn, Filename? F)
    {
        if ((altWn >= 0) && (cm.Words.Lexer.WordText(altWn).Length > 0))
            cm.Foundation.WriteTo(OUT, "picture %d \"%f\" \"%N\"\n", n, F, altWn);
        else
            cm.Foundation.WriteTo(OUT, "picture %d \"%f\"\n", n, F);
    }

    public static void WriteCopyCommands(CompilerModule cm, ReleaseInstructions? rel)
    {
        if (!Features.IsActive(cm.Multimedia.FiguresFeature!)) return;
        foreach (var figd in cm.Foundation.Memory.LoopOver<FiguresData>())
            if (figd.FigureNumber > 1)
                IfReleaseInstructions.AddAuxFile(cm, rel, figd.FilenameOfImageFile,
                    Task.ReleasedFiguresPath(cm), WideText.FromString("--"), IFModule.SeparateFiguresPayload);
    }
}
