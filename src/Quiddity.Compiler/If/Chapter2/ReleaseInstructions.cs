// Ported from Inform 7, if module: Chapter 2/Release Instructions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>release_instructions</c>.</summary>
public sealed class ReleaseInstructions : Allocated
{
    public int ReleaseWebsite;
    public WideText WebsiteTemplateLeafname;
    public int ReleaseInterpreter;
    public int SeparatedResources;
    public TextStream? InterpreterTemplateLeafname;
    public int ReleaseBooklet;
    public int ReleasePostcard;
    public int ReleaseCover;
    public ParseNode? CoverFilenameSentence;
    public int CoverAltText;
    public int ReleaseSolution;
    public int ReleaseSource;
    public int ReleaseCard;
    public int SolutionPublic;
    public int SourcePublic;
    public int CardPublic;
    public List<AuxiliaryFile>? AuxFiles;
    public string? CoverArtFormat;
    public uint Width;
    public uint Height;
    public byte[] ExistingStoryHeader = new byte[64];
}

/// <summary>Upstream's <c>auxiliary_file</c>.</summary>
public sealed class AuxiliaryFile : Allocated
{
    public Filename? NameOfOriginalFile;
    public Pathname? FolderToReleaseTo;
    public TextStream? BriefDescription;
    public int FromPayload;
}

public sealed partial class IFModule
{
    public const int LengthOfStoryFileHeader = 64; // LENGTH_OF_STORY_FILE_HEADER
    public const int SolutionPayload = 0; // SOLUTION_PAYLOAD
    public const int SourceTextPayload = 1; // SOURCE_TEXT_PAYLOAD
    public const int LibraryCardPayload = 2; // LIBRARY_CARD_PAYLOAD
    public const int CoverArtPayload = 3; // COVER_ART_PAYLOAD
    public const int ExistingStoryFilePayload = 4; // EXISTING_STORY_FILE_PAYLOAD
    public const int AuxiliaryFilePayload = 5; // AUXILIARY_FILE_PAYLOAD
    public const int BookletPayload = 6; // BOOKLET_PAYLOAD
    public const int PostcardPayload = 7; // POSTCARD_PAYLOAD
    public const int WebsitePayload = 8; // WEBSITE_PAYLOAD
    public const int ThemedWebsitePayload = 9; // THEMED_WEBSITE_PAYLOAD
    public const int InterpreterPayload = 10; // INTERPRETER_PAYLOAD
    public const int ThemedInterpreterPayload = 11; // THEMED_INTERPRETER_PAYLOAD
    public const int HiddenFilePayload = 12; // HIDDEN_FILE_PAYLOAD
    public const int HiddenFileInPayload = 13; // HIDDEN_FILE_IN_PAYLOAD
    public const int SeparateFiguresPayload = 14; // SEPARATE_FIGURES_PAYLOAD
    public const int SeparateSoundsPayload = 15; // SEPARATE_SOUNDS_PAYLOAD
    public const int CssPayload = 16; // CSS_PAYLOAD
    public const int JavascriptPayload = 17; // JAVASCRIPT_PAYLOAD
    public const int NamedExistingStoryFilePayload = 18; // NAMED_EXISTING_STORY_FILE_PAYLOAD
    public const int ExternalResourcesPayload = 19; // EXTERNAL_RESOURCES_PAYLOAD

    public ReleaseInstructions? MyInstructions; // my_instructions
}

public sealed partial class IFNonterminals
{
    /// <summary>Upstream's Preform variables <c>privacy</c> and <c>alttext</c>.</summary>
    public int Privacy, Alttext;

    private int ReleaseSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[2]; Privacy = r[1]; break;
            case 1:
                {
                    var pm = cm.Problems;
                    Quiddity.Problems.Problems.QuoteWordingAsSource(pm, 1, w);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), IfReleaseInstructions.P("PM_NoSuchPublicRelease", 159));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "I don't know how to release along with %1: the only features of " +
                        "a release which can be marked as public or private are the 'source " +
                        "text', 'solution' and 'library card'.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    x = IFModule.BookletPayload;
                }
                break;
            case 2: x = r[1]; Privacy = 2; /* NOT_APPLICABLE */ break;
            case 3: x = IFModule.CoverArtPayload; Alttext = r[1]; break;
            case 4: x = IFModule.CoverArtPayload; Alttext = -1; break;
            case 5: x = IFModule.ExistingStoryFilePayload; break;
            case 6: x = IFModule.NamedExistingStoryFilePayload; break;
            case 7: x = IFModule.AuxiliaryFilePayload; break;
            case 8: x = IFModule.HiddenFileInPayload; break;
            case 9: x = IFModule.HiddenFilePayload; break;
            case 10: x = IFModule.CssPayload; break;
            case 11: x = IFModule.JavascriptPayload; break;
            case 12: x = IFModule.BookletPayload; break;
            case 13: x = IFModule.PostcardPayload; break;
            case 14: x = IFModule.WebsitePayload; break;
            case 15: x = IFModule.SeparateFiguresPayload; break;
            case 16: x = IFModule.SeparateSoundsPayload; break;
            case 17: x = IFModule.ThemedWebsitePayload; break;
            case 18: x = IFModule.InterpreterPayload; break;
            case 19: x = IFModule.ThemedInterpreterPayload; break;
            case 20: x = IFModule.ExternalResourcesPayload; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PrivacyIndicatorC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ExposedInnardsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class IfReleaseInstructions
{
    /// <summary>Upstream's <c>NOT_APPLICABLE</c>.</summary>
    private const int NotApplicable = 2;

    internal static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 2/Release Instructions.w", line);

    public static ReleaseInstructions? NewSet(CompilerModule cm)
    {
        var set = cm.Foundation.Memory.Create<ReleaseInstructions>();
        set.ReleaseWebsite = 0;
        set.WebsiteTemplateLeafname = WideText.FromString("Standard");
        set.ReleaseInterpreter = 0;
        set.SeparatedResources = 0;
        set.InterpreterTemplateLeafname = null;
        set.ReleaseBooklet = 0;
        set.ReleasePostcard = 0;
        set.ReleaseCover = 0;
        set.CoverFilenameSentence = null;
        set.CoverAltText = -1;
        set.ReleaseSolution = 0;
        set.ReleaseSource = 0;
        set.ReleaseCard = 0;
        set.SolutionPublic = 0;
        set.SourcePublic = 1;
        set.CardPublic = 0;
        set.AuxFiles = [];
        set.CoverArtFormat = null;
        set.Width = 0; set.Height = 0;
        for (var i = 0; i < IFModule.LengthOfStoryFileHeader; i++) set.ExistingStoryHeader[i] = 0;
        return set;
    }

    public static void Start(CompilerModule cm) => cm.If.MyInstructions = NewSet(cm);

    public static void AddAuxFile(CompilerModule cm, ReleaseInstructions? rel, Filename? name, Pathname? fold, WideText desc, int payload)
    {
        var af = cm.Foundation.Memory.Create<AuxiliaryFile>();
        af.NameOfOriginalFile = name;
        af.FolderToReleaseTo = fold;
        af.BriefDescription = Str.New();
        cm.Foundation.WriteTo(af.BriefDescription, "%w", desc);
        af.FromPayload = payload;
        rel!.AuxFiles!.Add(af);
    }

    public static int ReleaseAlongWithSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var OW = (NPs is not null) ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticledList, OW);
                V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                return 1;
            case AssertionsModule.AllowInOptionsFileSmft:
                return 1;
            case AssertionsModule.Pass1Smft:
                HandleReleaseDeclarationInner(cm, V!.Next);
                break;
        }
        return 0;
    }

    private static TextStream LeafOf(CompilerModule cm, int wn)
    {
        var leaf = Str.New();
        cm.Foundation.WriteTo(leaf, "%N", wn);
        return leaf;
    }

    private static void SeparateDeprecated(CompilerModule cm, ParseNode? p)
    {
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, p);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_SeparateDeprecated", 347));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "You asked to release along with %1. " +
            "The old instruction 'Release along with separate figures', and similarly " +
            "'sounds', has now been withdrawn. The new way to do this is to " +
            "'Release along with separated resources', which does both figures and " +
            "sounds, and also provides some conveniences to interpreter tools making " +
            "use of the released data.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }

    public static void HandleReleaseDeclarationInner(CompilerModule cm, ParseNode? p)
    {
        var m = cm.If;
        var nt = m.Nonterminals;
        var w = cm.Words;
        if (Node.GetType(p) == Diagrams.AndNt)
        {
            HandleReleaseDeclarationInner(cm, p!.Down);
            HandleReleaseDeclarationInner(cm, p.Down!.Next);
            return;
        }
        cm.Syntax.CurrentSentence = p;
        var mi = m.MyInstructions!;
        if (w.Preform.ParseNtAgainstWordRange(nt.ReleaseSentenceObject, Node.GetText(p)) != 0)
        {
            var payload = w.Nonterminals.MostRecentResult;
            switch (payload)
            {
                case IFModule.SolutionPayload:
                    mi.ReleaseSolution = 1;
                    if (nt.Privacy != NotApplicable) mi.SolutionPublic = nt.Privacy;
                    break;
                case IFModule.SourceTextPayload:
                    mi.ReleaseSource = 1;
                    if (nt.Privacy != NotApplicable) mi.SourcePublic = nt.Privacy;
                    break;
                case IFModule.LibraryCardPayload:
                    mi.ReleaseCard = 1;
                    if (nt.Privacy != NotApplicable) mi.CardPublic = nt.Privacy;
                    break;
                case IFModule.CoverArtPayload:
                    mi.ReleaseCover = 1;
                    mi.CoverAltText = nt.Alttext;
                    mi.CoverFilenameSentence = cm.Syntax.CurrentSentence;
                    break;
                case IFModule.ExistingStoryFilePayload:
                case IFModule.NamedExistingStoryFilePayload:
                    if (!TargetVMs.Is16Bit(Task.Vm(cm)))
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("Untestable", 240),
                            "existing story files can only be used with the Z-machine",
                            "not with the Glulx setting.");
                        return;
                    }
                    if (payload == IFModule.NamedExistingStoryFilePayload)
                    {
                        var SW = nt.ReleaseSentenceObject.GetRW(1);
                        w.Word.Dequote(Wordings.FirstWn(SW));
                        Task.SetExistingStoryfile(cm, LeafOf(cm, Wordings.FirstWn(SW)));
                    }
                    else
                    {
                        Task.SetExistingStoryfile(cm, null);
                    }
                    break;
                case IFModule.AuxiliaryFilePayload:
                    {
                        var DW = nt.ReleaseSentenceObject.GetRW(1);
                        var LW = nt.ReleaseSentenceObject.GetRW(2);
                        w.Word.Dequote(Wordings.FirstWn(LW));
                        w.Word.Dequote(Wordings.FirstWn(DW));
                        var A = Filenames.In(Projects.MaterialsPath(Task.Project(cm)), LeafOf(cm, Wordings.FirstWn(LW)));
                        AddAuxFile(cm, mi, A,
                            Task.ReleasePath(cm),
                            w.Lexer.WordText(Wordings.FirstWn(DW)),
                            payload);
                        break;
                    }
                case IFModule.CssPayload:
                case IFModule.JavascriptPayload:
                case IFModule.HiddenFilePayload:
                    {
                        var LW = nt.ReleaseSentenceObject.GetRW(1);
                        w.Word.Dequote(Wordings.FirstWn(LW));
                        var A = Filenames.In(Projects.MaterialsPath(Task.Project(cm)), LeafOf(cm, Wordings.FirstWn(LW)));
                        AddAuxFile(cm, mi, A,
                            Task.ReleasePath(cm),
                            WideText.FromString("--"),
                            payload);
                        break;
                    }
                case IFModule.HiddenFileInPayload:
                    {
                        var LW = nt.ReleaseSentenceObject.GetRW(1);
                        var FW = nt.ReleaseSentenceObject.GetRW(2);
                        w.Word.Dequote(Wordings.FirstWn(LW));
                        w.Word.Dequote(Wordings.FirstWn(FW));
                        var A = Filenames.In(Projects.MaterialsPath(Task.Project(cm)), LeafOf(cm, Wordings.FirstWn(LW)));
                        var P2 = Pathnames.Down(Task.ReleasePath(cm), LeafOf(cm, Wordings.FirstWn(FW)));
                        AddAuxFile(cm, mi, A, P2, WideText.FromString("--"), payload);
                        break;
                    }
                case IFModule.BookletPayload: mi.ReleaseBooklet = 1; break;
                case IFModule.PostcardPayload: mi.ReleasePostcard = 1; break;
                case IFModule.WebsitePayload: mi.ReleaseWebsite = 1; break;
                case IFModule.ThemedWebsitePayload:
                    {
                        var TW = nt.ReleaseSentenceObject.GetRW(1);
                        w.Word.Dequote(Wordings.FirstWn(TW));
                        mi.WebsiteTemplateLeafname = w.Lexer.WordText(Wordings.FirstWn(TW));
                        mi.ReleaseWebsite = 1;
                        break;
                    }
                case IFModule.InterpreterPayload:
                    mi.ReleaseInterpreter = 1; mi.ReleaseWebsite = 1;
                    break;
                case IFModule.ExternalResourcesPayload:
                    mi.SeparatedResources = 1;
                    break;
                case IFModule.ThemedInterpreterPayload:
                    {
                        var TW = nt.ReleaseSentenceObject.GetRW(1);
                        w.Word.Dequote(Wordings.FirstWn(TW));
                        mi.InterpreterTemplateLeafname = Str.New();
                        cm.Foundation.WriteTo(mi.InterpreterTemplateLeafname, "%W", TW);
                        mi.ReleaseInterpreter = 1; mi.ReleaseWebsite = 1;
                        break;
                    }
                case IFModule.SeparateFiguresPayload:
                    SeparateDeprecated(cm, p);
                    break;
                case IFModule.SeparateSoundsPayload:
                    SeparateDeprecated(cm, p);
                    break;
            }
        }
        else
        {
            var pm = cm.Problems;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, p);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_ReleaseAlong", 336));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "I don't know how to release along with %1: the only forms I can " +
                "accept are - 'Release along with cover art', '...a website', " +
                "'the solution', 'the library card', 'the introductory booklet', " +
                "'the source text', 'an existing story file' or '...a file of " +
                "\"Something Useful\" called \"Something.pdf\"'.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
        }
    }

    private static TextStream OpenFile(CompilerModule cm, Filename? F, string complaint)
    {
        var xf = (F is null) ? null : Streams.OpenToFile(cm.Foundation, F, TextEncoding.Utf8);
        if (xf is null)
            Quiddity.Problems.Problems.FatalOnFile(cm.Problems, complaint, F);
        return xf!;
    }

    public static void WriteIfictionAndBlurb(CompilerModule cm)
    {
        if (Projects.StandAlone(Task.Project(cm))) return;
        var rel = cm.If.MyInstructions;
        if (EnsureMaterials(cm, rel) == 0) return;
        if (CheckCoverArt(cm, rel) == 0) return;
        if (Task.WrapsExistingStoryfile(cm) != 0)
        {
            if (ReadExistingHeader(cm, rel) == 0) return;
        }
        if (cm.Foundation.Errors.ProblemCount == 0)
        {
            {
                var xf = OpenFile(cm, Task.IfictionRecordFile(cm), "Can't open metadata file");
                IFiction.WriteIfictionRecord(cm, xf, rel);
                Streams.Close(xf);
            }
            if (LicenceDeclaration.AnythingToDeclare(cm) != 0)
            {
                var xf = OpenFile(cm, Task.LicensesFile(cm, cm.If.MyInstructions!.ReleaseWebsite), "Can't open metadata file");
                var format = AssertionsModule.PlainLicensesformat;
                if (cm.If.MyInstructions.ReleaseWebsite != 0) format = AssertionsModule.HtmlLicensesformat;
                LicenceDeclaration.Describe(cm, xf, format, 0);
                Streams.Close(xf);
            }
            {
                var xf = OpenFile(cm, Task.BlurbFile(cm), "Can't open blurb file");
                BlurbFile.Write(cm, xf, rel);
                Streams.Close(xf);
            }
            {
                var xf = OpenFile(cm, Task.ManifestFile(cm), "Can't open manifest file");
                Figures.WritePictureManifest(cm, xf, rel!.ReleaseCover, rel.CoverArtFormat);
                Streams.Close(xf);
            }
        }
    }

    public static int CheckCoverArt(CompilerModule cm, ReleaseInstructions? rel)
    {
        if (rel!.ReleaseCover != 0)
        {
            cm.Syntax.CurrentSentence = rel.CoverFilenameSentence;
            rel.CoverArtFormat = "";
            var coverFilename = Task.LargeCoverArtFile(cm, 1);
            var COVER_FILE = (coverFilename is null) ? null : BinaryFiles.TryToOpenForReading(cm.Foundation, coverFilename);
            if (COVER_FILE is not null)
            {
                rel.CoverArtFormat = "jpg";
                var rv = ImageFiles.GetJpegDimensions(COVER_FILE, out var wd, out var ht);
                rel.Width = wd; rel.Height = ht;
                BinaryFiles.Close(COVER_FILE);
                if (!rv)
                {
                    CoreStandardProblems.ReleaseProblem(cm, P("Untestable", 445),
                        "The cover image seems not to be a JPEG despite the name",
                        coverFilename);
                    return 0;
                }
            }
            else
            {
                coverFilename = Task.LargeCoverArtFile(cm, 0);
                COVER_FILE = (coverFilename is null) ? null : BinaryFiles.TryToOpenForReading(cm.Foundation, coverFilename);
                if (COVER_FILE is not null)
                {
                    rel.CoverArtFormat = "png";
                    var rv = ImageFiles.GetPngDimensions(COVER_FILE, out var wd, out var ht);
                    rel.Width = wd; rel.Height = ht;
                    BinaryFiles.Close(COVER_FILE);
                    if (!rv)
                    {
                        CoreStandardProblems.ReleaseProblem(cm, P("Untestable", 456),
                            "The cover image seems not to be a PNG despite the name",
                            coverFilename);
                        return 0;
                    }
                }
                else
                {
                    CoreStandardProblems.ReleaseProblemAtSentence(cm, P("Untestable", 463),
                        "The release instructions said that there is a cover image " +
                        "to attach to the story file, but I was unable to find it, " +
                        "having looked for both 'Cover.png' and 'Cover.jpg' in the " +
                        "'.materials' folder for this project", coverFilename);
                    return 0;
                }
            }
            if ((rel.Width < 120) || (rel.Width > 1200) ||
                (rel.Height < 120) || (rel.Height > 1200))
            {
                CoreStandardProblems.ReleaseProblem(cm, P("Untestable", 473),
                    "The height and width of the cover image, in pixels, must be " +
                    "between 120 and 1024 inclusive",
                    coverFilename);
                return 0;
            }
            if ((rel.Width > 2 * rel.Height) || (rel.Height > 2 * rel.Width))
            {
                CoreStandardProblems.ReleaseProblem(cm, P("Untestable", 480),
                    "We recommend a square cover image, but at any rate it is " +
                    "required to be no more rectangular than twice as wide as it " +
                    "is high (or vice versa)",
                    coverFilename);
                return 0;
            }
        }
        return 1;
    }

    public static int ReadExistingHeader(CompilerModule cm, ReleaseInstructions? rel)
    {
        if (!Projects.CurrentlyReleasing(Task.Project(cm)))
        {
            StandardProblems.UnlocatedProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_UnreleasedRelease", 514),
                "This is supposed to be a source text which only contains " +
                "release instructions to bind up an existing story file " +
                "(for instance, one produced using Inform 6). That's because " +
                "the instruction 'Release along with an existing story file' " +
                "is present. So the only way to build the project is to use " +
                "the Release option - not, for instance, Go or Replay, because " +
                "it would make no sense to translate the source text into " +
                "something to play. (Of course, you can play the released " +
                "story file using an interpreter such as Zoom or Windows " +
                "Frotz, etc.: just not here, within Inform.)");
            return 0;
        }
        var F = Task.ExistingStoryfileFile(cm);
        var STORYF = (F is null) ? null : BinaryFiles.TryToOpenForReading(cm.Foundation, F);
        if (STORYF is null)
        {
            StandardProblems.UnlocatedProblemOnFile(cm.Problems, Task.SyntaxTree(cm),
                P("Untestable", 497),
                "The instruction 'Release along with an existing story file' " +
                "means that I need to bind up a story file called '%1', in " +
                "the .materials folder for this project. But it doesn't seem " +
                "to be there.", F);
            return 0;
        }
        for (var i = 0; i < IFModule.LengthOfStoryFileHeader; i++)
        {
            var c = STORYF.Getc();
            if (c < 0) rel!.ExistingStoryHeader[i] = 0;
            else rel!.ExistingStoryHeader[i] = (byte)c;
        }
        BinaryFiles.Close(STORYF);
        return 1;
    }

    public static int EnsureMaterials(CompilerModule cm, ReleaseInstructions? rel)
    {
        if (!Pathnames.CreateInFileSystem(cm.Foundation, Projects.MaterialsPath(Task.Project(cm))))
        {
            CoreStandardProblems.ReleaseProblemPath(cm, P("Untestable", 546),
                "In order to release the story file along with other " +
                "resources, I tried to create a folder alongside this " +
                "Inform project, but was unable to do so. The folder " +
                "was to have been called",
                Projects.MaterialsPath(Task.Project(cm)));
            return 0;
        }
        if (!Pathnames.CreateInFileSystem(cm.Foundation, Task.ReleasePath(cm)))
        {
            CoreStandardProblems.ReleaseProblemPath(cm, P("Untestable", 557),
                "In order to release the story file along with other " +
                "resources, I tried to create a folder alongside this " +
                "Inform project, but was unable to do so. The folder " +
                "was to have been called",
                Task.ReleasePath(cm));
            return 0;
        }
        foreach (var af in rel!.AuxFiles!)
            if (!Pathnames.CreateInFileSystem(cm.Foundation, af.FolderToReleaseTo))
            {
                CoreStandardProblems.ReleaseProblemPath(cm, P("Untestable", 568),
                    "In order to release the story file along with other " +
                    "resources, I tried to create a folder alongside this " +
                    "Inform project, but was unable to do so. The folder " +
                    "was to have been called",
                    af.FolderToReleaseTo);
                return 0;
            }
        if (rel.ReleaseInterpreter != 0)
        {
            if (!Pathnames.CreateInFileSystem(cm.Foundation, Task.ReleasedInterpreterPath(cm)))
            {
                CoreStandardProblems.ReleaseProblemPath(cm, P("Untestable", 579),
                    "In order to release the story file along with an " +
                    "interpreter, I tried to create a folder alongside this " +
                    "Inform project, but was unable to do so. The folder " +
                    "was to have been called",
                    Task.ReleasedInterpreterPath(cm));
                return 0;
            }
        }
        return 1;
    }
}
