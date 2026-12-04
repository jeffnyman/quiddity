// Ported from Inform 7, inblorb: Chapter 1/Blurb Parser.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>The interpreter for the blurb language (upstream's <c>Parser::</c>).</summary>
public sealed partial class InblorbTool
{
    private const int AuthorCommand = 0;
    private const int AuxiliaryCommand = 1;
    private const int Base64Command = 2;
    private const int CopyPicturesCommand = 3;
    private const int CopySoundsCommand = 4;
    private const int CopyrightCommand = 5;
    private const int CoverCommand = 6;
    private const int CssCommand = 7;
    private const int DataCommand = 8;
    private const int DataTextCommand = 9;
    private const int IfictionCommand = 10;
    private const int IfictionPublicCommand = 11;
    private const int IfictionFileCommand = 12;
    private const int InterpreterCommand = 13;
    private const int JsResourceMapCommand = 14;
    private const int PictureCommand = 19;
    private const int PictureTextCommand = 20;
    private const int PictureNoidCommand = 21;
    private const int PictureWithAltTextCommand = 22;
    private const int PlaceholderCommand = 23;
    private const int ProjectFolderCommand = 24;
    private const int ReleaseCommand = 25;
    private const int ReleaseFileCommand = 26;
    private const int ReleaseFileFromCommand = 27;
    private const int ReleaseSourceCommand = 28;
    private const int ReleaseToCommand = 29;
    private const int ResourceMapCommand = 34;
    private const int SolutionCommand = 35;
    private const int SolutionPublicCommand = 36;
    private const int SoundCommand = 41;
    private const int SoundTextCommand = 42;
    private const int SoundNoidCommand = 43;
    private const int SoundWithAltTextCommand = 44;
    private const int SourceCommand = 45;
    private const int SourcePublicCommand = 46;
    private const int StatusCommand = 47;
    private const int StatusAlternativeCommand = 48;
    private const int StatusInstructionCommand = 49;
    private const int StoryfileIncludeCommand = 50;
    private const int StoryfileLeafnameCommand = 52;
    private const int TemplatePathCommand = 53;
    private const int WebsiteCommand = 54;

    private const int VoidOps = 1;
    private const int NOps = 2;
    private const int NNOps = 3;
    private const int NNNOps = 4;
    private const int NTOps = 5;
    private const int NTNOps = 6;
    private const int NTTOps = 7;
    private const int TOps = 8;
    private const int TTOps = 9;
    private const int TTNOps = 10;
    private const int TTTOps = 11;

    /// <summary>A legal command syntax (upstream's <c>blurb_command</c>).</summary>
    private sealed record BlurbCommand(string Explicated, string Prototype, int Operands, bool Deprecated);

    /// <summary>The syntaxes, tested in this order; a command's number is its index here.</summary>
    private static readonly BlurbCommand[] Syntaxes =
    [
        new("author \"name\"", "author \"(%q*)\"", TOps, false),
        new("auxiliary \"filename\" \"description\" \"subfolder\"",
            "auxiliary \"(%q*)\" \"(%q*)\" \"(%q*)\"", TTTOps, false),
        new("base64 \"filename\" to \"filename\"",
            "base64 \"(%q*)\" to \"(%q*)\"", TTOps, false),
        new("copy pictures to \"pathname\"",
            "copy pictures to \"(%q*)\"", TOps, false),
        new("copy sounds to \"pathname\"",
            "copy sounds to \"(%q*)\"", TOps, false),
        new("copyright \"message\"", "copyright \"(%q*)\"", TOps, false),
        new("cover \"filename\"", "cover \"(%q*)\"", TOps, false),
        new("css", "css", VoidOps, false),
        new("data N \"filename\" type TYPE", "data (%d+) \"(%q*)\" type (%i+)", NTTOps, false),
        new("data ID \"filename\" type TYPE", "data (%i+) \"(%q*)\" type (%i+)", TTTOps, false),
        new("ifiction", "ifiction", VoidOps, false),
        new("ifiction public", "ifiction public", VoidOps, false),
        new("ifiction \"filename\" include", "ifiction \"(%q*)\" include", TOps, false),
        new("interpreter \"interpreter-name\" \"vm-letter\"",
            "interpreter \"(%q*)\" \"([gz])\"", TTOps, false),
        new("js resource map to \"filename\"",
            "js resource map to \"(%q*)\"", TOps, false),
        new("palette { details }", "palette {(%c*?)}", TOps, true),
        new("palette 16 bit", "palette 16 bit", VoidOps, true),
        new("palette 32 bit", "palette 32 bit", VoidOps, true),
        new("picture ID \"filename\" scale ...",
            "picture (%i+?) \"(%q*)\" scale (%c*)", TTTOps, true),
        new("picture N \"filename\"", "picture (%d+) \"(%q*)\"", NTOps, false),
        new("picture ID \"filename\"", "picture (%i+) \"(%q*)\"", TTOps, false),
        new("picture \"filename\"", "picture \"(%q*)\"", TOps, false),
        new("picture N \"filename\" \"alt-text\"", "picture (%d+) \"(%q*)\" \"(%q*)\"", NTTOps, false),
        new("placeholder [name] = \"text\"", "placeholder %[(%C+)%] = \"(%q*)\"", TTOps, false),
        new("project folder \"pathname\"", "project folder \"(%q*)\"", TOps, false),
        new("release \"text\"", "release \"(%q*)\"", TOps, false),
        new("release file \"filename\"", "release file \"(%q*)\"", TOps, false),
        new("release file \"filename\" from \"template\"",
            "release file \"(%q*)\" from \"(%q*)\"", TTOps, false),
        new("release source \"filename\" using \"filename\" from \"template\"",
            "release source \"(%q*)\" using \"(%q*)\" from \"(%q*)\"", TTTOps, false),
        new("release to \"pathname\"", "release to \"(%q*)\"", TOps, false),
        new("resolution NxN max NxN", "resolution (%d+) max (%d+)", NNOps, true),
        new("resolution NxN min NxN max NxN", "resolution (%d+) min (%d+) max (%d+)", NNNOps, true),
        new("resolution NxN min NxN", "resolution (%d+) min (%d+)", NNOps, true),
        new("resolution NxN", "resolution (%d+)", NOps, true),
        new("resource map to \"filename\"",
            "resource map to \"(%q*)\"", TOps, false),
        new("solution", "solution", VoidOps, false),
        new("solution public", "solution public", VoidOps, false),
        new("sound ID \"filename\" music", "sound (%i+) \"(%q*)\" music", TTOps, true),
        new("sound ID \"filename\" repeat N",
            "sound (%i+) \"(%q*)\" repeat (%d+)", TTNOps, true),
        new("sound ID \"filename\" repeat forever",
            "sound (%i+) \"(%q*)\" repeat forever", TTOps, true),
        new("sound ID \"filename\" song", "sound (%i+) \"(%q*)\" song", TTOps, true),
        new("sound N \"filename\"", "sound (%d+) \"(%q*)\"", NTOps, false),
        new("sound ID \"filename\"", "sound (%i+) \"(%q*)\"", TTOps, false),
        new("sound \"filename\"", "sound \"(%q*)\"", TOps, false),
        new("sound N \"filename\" \"alt-text\"", "sound (%d+) \"(%q*)\" \"(%q*)\"", NTTOps, false),
        new("source", "source", VoidOps, false),
        new("source public", "source public", VoidOps, false),
        new("status \"template\" \"filename\"", "status \"(%q*)\" \"(%q*)\"", TTOps, false),
        new("status alternative ||link to Inform documentation||",
            "status alternative ||(%c*)||", TOps, false),
        new("status instruction ||link to Inform source text||",
            "status instruction ||(%c*)||", TOps, false),
        new("storyfile \"filename\" include", "storyfile \"(%q*)\" include", TOps, false),
        new("storyfile \"filename\"", "storyfile \"(%q*)\"", TOps, true),
        new("storyfile leafname \"leafname\"", "storyfile leafname \"(%q*)\"", TOps, false),
        new("template path \"folder\"", "template path \"(%q*)\"", TOps, false),
        new("website \"template\"", "website \"(%q*)\"", TOps, false),
    ];

    private void ParseBlurbFile(Filename F)
    {
        TextFiles.Read(f, F, false, "can't open blurb file", true, (line, tfp, _) => InterpretLine(line, tfp), null, 0);
        SetErrorPosition(null);
    }

    /// <summary>The summary of the syntaxes, for <c>-help</c> (unused by upstream's <c>main</c>).</summary>
    internal void SummariseBlurb()
    {
        f.Print("\nThe blurbfile is a script of commands, one per line, in these forms:\n");
        foreach (var s in Syntaxes)
            if (!s.Deprecated) f.Print("  %s\n", s.Explicated);
        f.Print("\nThe following syntaxes, though legal in Blorb 2001, are not supported:\n");
        foreach (var s in Syntaxes)
            if (s.Deprecated) f.Print("  %s\n", s.Explicated);
    }

    /// <summary>Called for each line of the blurb file in sequence, including blank lines.</summary>
    private void InterpretLine(TextStream command, TextFilePosition tf)
    {
        SetErrorPosition(tf);
        var mr = new MatchResults();
        if (Regexp.Match(mr, command, " *(%c*?) *")) Str.Copy(command, mr.Exp[0]);
        if (Str.Len(command) == 0) return;
        if (Str.GetFirstChar(command) == '!') return;

        if (verboseMode) f.Print("! %03d: %S\n", TextFiles.GetLineCount(tf), command);

        int num1 = 0, num2 = 0, num3 = 0, outcome = -1;
        var text1 = Str.New();
        var text2 = Str.New();
        var text3 = Str.New();

        // Parse the command and set operands appropriately
        for (var t = 0; t < Syntaxes.Length; t++)
        {
            if (!Regexp.Match(mr, command, Syntaxes[t].Prototype)) continue;
            switch (Syntaxes[t].Operands)
            {
                case VoidOps: break;
                case TOps: Str.Copy(text1, mr.Exp[0]); break;
                case TTOps:
                    Str.Copy(text1, mr.Exp[0]);
                    Str.Copy(text2, mr.Exp[1]); break;
                case TTNOps:
                    Str.Copy(text1, mr.Exp[0]);
                    Str.Copy(text2, mr.Exp[1]);
                    num1 = Str.Atoi(mr.Exp[2], 0); break;
                case NOps: num1 = Str.Atoi(mr.Exp[0], 0); break;
                case NNOps:
                    num1 = Str.Atoi(mr.Exp[0], 0);
                    num2 = Str.Atoi(mr.Exp[1], 0); break;
                case NTOps:
                    num1 = Str.Atoi(mr.Exp[0], 0);
                    Str.Copy(text1, mr.Exp[1]); break;
                case NTTOps:
                    num1 = Str.Atoi(mr.Exp[0], 0);
                    Str.Copy(text1, mr.Exp[1]);
                    Str.Copy(text2, mr.Exp[2]); break;
                case NTNOps:
                    num1 = Str.Atoi(mr.Exp[0], 0);
                    Str.Copy(text1, mr.Exp[1]);
                    num2 = Str.Atoi(mr.Exp[2], 0); break;
                case NNNOps:
                    num1 = Str.Atoi(mr.Exp[0], 0);
                    num2 = Str.Atoi(mr.Exp[1], 0);
                    num3 = Str.Atoi(mr.Exp[2], 0); break;
                case TTTOps:
                    Str.Copy(text1, mr.Exp[0]);
                    Str.Copy(text2, mr.Exp[1]);
                    Str.Copy(text3, mr.Exp[2]); break;
                default: InternalErrorException.Raise("unknown operand type"); break;
            }
            outcome = t;
            break;
        }
        _ = num2;
        _ = num3;

        if (outcome == -1)
        {
            BlorbError1S("not a valid blurb command", command);
            return;
        }
        if (Syntaxes[outcome].Deprecated)
        {
            BlorbError1("this Blurb syntax is no longer supported", Syntaxes[outcome].Explicated);
            return;
        }

        TakeActionOnTheCommand(command, outcome, num1, text1, text2, text3);
    }

    private void TakeActionOnTheCommand(TextStream command, int outcome, int num1,
        TextStream text1, TextStream text2, TextStream text3)
    {
        switch (outcome)
        {
            case AuthorCommand:
                PlaceholdersSetTo(Str.Literal("AUTHOR"), text1, 0);
                AuthorChunk(text1);
                break;
            case AuxiliaryCommand: CreateAuxiliaryFile(text1, text2, text3); break;
            case Base64Command:
                Request2(Base64Req, text1, text2, false); break;
            case CopyPicturesCommand:
                Request1(PicturesXferReq, text1, false); break;
            case CopySoundsCommand:
                Request1(SoundsXferReq, text1, false); break;
            case CopyrightCommand: CopyrightChunk(text1); break;
            case CoverCommand: DeclareWhichFileIsTheCoverArt(text1); break;
            case CssCommand: useCssCodeStyles = true; break;
            case DataCommand: DataChunk(num1, Filenames.FromText(text1), text2); break;
            case DataTextCommand: DataChunkText(text1, Filenames.FromText(text2), text3); break;
            case IfictionFileCommand: MetadataChunk(Filenames.FromText(text1)); break;
            case IfictionCommand: Request1(IfictionReq, Str.Literal(""), true); break;
            case IfictionPublicCommand: Request1(IfictionReq, Str.Literal(""), false); break;
            case InterpreterCommand:
                PlaceholdersSetTo(Str.Literal("INTERPRETERVMIS"), text2, 0);
                Request1(InterpreterReq, text1, false); break;
            case JsResourceMapCommand:
                {
                    Request1(JsResourceMapReq, text1, false);
                    var mf = Filenames.FromText(text1);
                    var asTxt = Str.New();
                    Filenames.ToTextRelative(asTxt, mf, releaseFolder);
                    PlaceholdersSetTo(Str.Literal("JSRESOURCEMAP"), asTxt, 0);
                    break;
                }
            case PictureCommand: PictureChunk(num1, Filenames.FromText(text1), Str.Literal("")); break;
            case PictureTextCommand: PictureChunkText(text1, Filenames.FromText(text2)); break;
            case PictureNoidCommand: PictureChunkText(Str.Literal(""), Filenames.FromText(text1)); break;
            case PictureWithAltTextCommand:
                PictureChunk(num1, Filenames.FromText(text1), text2); break;
            case PlaceholderCommand: PlaceholdersSetTo(text1, text2, 0); break;
            case ProjectFolderCommand: projectFolder = Pathnames.FromText(text1); break;
            case ReleaseCommand:
                PlaceholdersSetToNumber(Str.Literal("RELEASE"), num1);
                ReleaseChunk(num1);
                break;
            case ReleaseFileCommand:
                {
                    var toRelease = Filenames.FromText(text1);
                    var leaf = Str.New();
                    f.WriteTo(leaf, "%S", Filenames.GetLeafname(toRelease));
                    Request3(CopyReq, text1, leaf, Str.Literal("--"), false);
                    break;
                }
            case ReleaseFileFromCommand:
                Request2(ReleaseFileReq, text1, text2, false); break;
            case ReleaseToCommand:
                releaseFolder = Pathnames.FromText(text1);
                MakePathnamePlaceholders(text1);
                break;
            case ReleaseSourceCommand:
                Request3(ReleaseSourceReq, text1, text2, text3, false); break;
            case ResourceMapCommand:
                {
                    Request1(ResourceMapReq, text1, false);
                    var mf = Filenames.FromText(text1);
                    var asTxt = Str.New();
                    Filenames.ToTextRelative(asTxt, mf, releaseFolder);
                    PlaceholdersSetTo(Str.Literal("RESOURCEMAP"), asTxt, 0);
                    break;
                }
            case SolutionCommand: Request1(SolutionReq, Str.Literal(""), true); break;
            case SolutionPublicCommand: Request1(SolutionReq, Str.Literal(""), false); break;
            case SoundCommand: SoundChunk(num1, Filenames.FromText(text1), Str.Literal("")); break;
            case SoundTextCommand: SoundChunkText(text1, Filenames.FromText(text2)); break;
            case SoundNoidCommand: SoundChunkText(Str.Literal(""), Filenames.FromText(text1)); break;
            case SoundWithAltTextCommand: SoundChunk(num1, Filenames.FromText(text1), text2); break;
            case SourceCommand: Request1(SourceReq, Str.Literal(""), true); break;
            case SourcePublicCommand: Request1(SourceReq, Str.Literal(""), false); break;
            case StatusCommand:
                statusTemplate = Filenames.FromText(text1);
                statusFile = Filenames.FromText(text2);
                break;
            case StatusAlternativeCommand: Request1(AlternativeReq, text1, false); break;
            case StatusInstructionCommand: Request1(InstructionReq, text1, false); break;
            case StoryfileIncludeCommand: ExecutableChunk(Filenames.FromText(text1)); break;
            case StoryfileLeafnameCommand: PlaceholdersSetTo(Str.Literal("STORYFILE"), text1, 0); break;
            case TemplatePathCommand: TemplatesNewPath(Pathnames.FromText(text1)); break;
            case WebsiteCommand: Request1(WebsiteReq, text1, false); break;

            default:
                BlorbError1S("***", command);
                BlorbFatal("*** command unimplemented ***\n");
                break;
        }
    }

    /// <summary>
    /// The cover art: we only ever set the frontispiece as resource number 1, since Inform
    /// assumes that the cover art is image number 1.
    /// </summary>
    private void DeclareWhichFileIsTheCoverArt(TextStream text1)
    {
        PlaceholdersSetTo(Str.Literal("BIGCOVER"), text1, 0);
        coverExists = true;
        coverIsInJpegFormat = false;
        var coverFilename = Filenames.FromText(text1);
        if (Filenames.GuessFormat(coverFilename) == FileFormat.Jpeg)
            coverIsInJpegFormat = true;
        FrontispieceChunk(1);
        if (Str.EqWideString(Filenames.GetLeafname(coverFilename), "DefaultCover.jpg"))
            defaultCoverUsed = true;
        PlaceholdersSetTo(Str.Literal("SMALLCOVER"), text1, 0);
    }

    /// <summary>The placeholders for the Materials folder, from the pathname of the Release folder.</summary>
    private void MakePathnamePlaceholders(TextStream text1)
    {
        var release = Pathnames.FromText(text1);
        var materials = Pathnames.Up(release);

        var asTxt = Str.New();
        f.WriteTo(asTxt, "%p", release);
        PlaceholdersSetTo(Str.Literal("RELEASEFOLDERPATH"), asTxt, 0);
        Str.Clear(asTxt);
        f.WriteTo(asTxt, "%p", materials);
        PlaceholdersSetTo(Str.Literal("MATERIALSFOLDERPATH"), asTxt, 0);

        PlaceholdersSetTo(Str.Literal("MATERIALSFOLDER"), Pathnames.DirectoryName(materials), 0);

        QualifyPlaceholder(
            Str.Literal("MATERIALSFOLDERPATHOPEN"),
            Str.Literal("MATERIALSFOLDERPATHFILE"),
            Str.Literal("MATERIALSFOLDERPATH"));
    }

    /// <summary>
    /// Makes versions of a pathname held in a placeholder suitable for the Javascript
    /// functions <c>openUrl</c> and <c>fileUrl</c>, escaping spaces or reversing slashes as
    /// the platform needs.
    /// </summary>
    private void QualifyPlaceholder(TextStream openUrlPath, TextStream fileUrlPath, TextStream original)
    {
        var OU = PlaceholdersRead(openUrlPath);
        var FU = PlaceholdersRead(fileUrlPath);
        var U = PlaceholdersRead(original);
        for (var i = 0; i < Str.Len(U); i++)
        {
            var c = Str.GetAt(U, i);
            if (c == ' ')
            {
                if (escapeOpenUrl) f.WriteTo(OU, "%%2520");
                else Streams.PutC(c, OU);
                if (escapeFileUrl) f.WriteTo(FU, "%%2520");
                else Streams.PutC(c, FU);
            }
            else if (c == '\\')
            {
                Streams.PutC(reverseSlashOpenUrl ? '/' : c, OU);
                Streams.PutC(reverseSlashFileUrl ? '/' : c, FU);
            }
            else
            {
                Streams.PutC(c, OU);
                Streams.PutC(c, FU);
            }
        }
    }
}
