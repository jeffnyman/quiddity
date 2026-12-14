// Ported from Inform 7, multimedia module: Chapter 2/External Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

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

    public const int ExternalTextFileNfsmf = 0; // EXTERNAL_TEXT_FILE_NFSMF
    public const int ExternalBinaryFileNfsmf = 1; // EXTERNAL_BINARY_FILE_NFSMF
    public const int InternalTextFileNfsmf = 2; // INTERNAL_TEXT_FILE_NFSMF
    public const int InternalBinaryFileNfsmf = 3; // INTERNAL_BINARY_FILE_NFSMF

    public Kind? KExternalFile; // K_external_file
    public int AllowExfCreations; // allow_exf_creations
}

public sealed partial class MultimediaNonterminals
{
    private const string ExternalFilesW = "inform7/multimedia-module/Chapter 2/External Files.w";
    private const int NotApplicable = 2; // NOT_APPLICABLE

    /// <summary>Upstream's Preform variable <c>&lt;&lt;ownership&gt;&gt;</c>.</summary>
    public int Ownership;

    private int ExternalFileSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = MultimediaModule.InternalBinaryFileNfsmf; Ownership = r[1]; break;
            case 2: x = MultimediaModule.InternalTextFileNfsmf; Ownership = r[1]; break;
            case 3: x = MultimediaModule.ExternalTextFileNfsmf; Ownership = r[1]; break;
            case 4: x = MultimediaModule.ExternalBinaryFileNfsmf; Ownership = r[1]; break;
            case 5: x = MultimediaModule.ExternalTextFileNfsmf; Ownership = r[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ExternalFileNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = NotApplicable; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ExternalFileOwnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; break;
            case 1: x = 1; break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_BadFileOwner", ExternalFilesW, 81),
                    "the owner of this file is wrongly specified",
                    "since it is not one of the three possibilities - " +
                    "(1) Specify nothing: making the file belong to this " +
                    "project. (2) Specify only that it belongs to someone, " +
                    "without saying whom: 'The File of Wisdom (owned by " +
                    "another project) is called \"wisdom\".' (3) Specify " +
                    "that it belongs to a project with a given double-quoted " +
                    "IFID: 'The File of Wisdom (owned by project " +
                    "\"4122DDA8-A153-46BC-8F57-42220F9D8795\") " +
                    "is called \"wisdom\".'");
                x = NotApplicable;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ExternalFileSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_FilenameNotTextual", ExternalFilesW, 114),
                    "a file can only be called with a single quoted piece of text",
                    "as in: 'The File of Wisdom is called \"wisdom\".'");
                x = -1;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NewFileSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NewFileSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NounphraseExternalFileC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = Diagrams.NewUnparsedNoun(Module!.Linguistics, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class ExternalFiles
{
    private const string ExternalFilesW = "inform7/multimedia-module/Chapter 2/External Files.w";

    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
        PluginCalls.Plug(cm, CoreModule.MakeSpecialMeaningsPlug,
            (Func<CompilerModule, int>)MakeSpecialMeanings);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)FilesNewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.NewInstanceNotifyPlug,
            (Func<CompilerModule, Instance?, int>)FilesNewNamedInstanceNotify);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.Inter1Cseq)
            Sequence.Bench(cm, sequenceTimer, "RTMultimedia__compile_files", RTMultimedia.CompileFiles);
        return 0;
    }

    public static int MakeSpecialMeanings(CompilerModule cm)
    {
        BootVerbs.Declare(cm, NewFileSMF, "new-file", 2);
        return 0;
    }

    public static int NewFileSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var nts = cm.Multimedia.Nonterminals;
        var preform = cm.Words.Preform;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if ((preform.ParseNtAgainstWordRange(nts.NounphraseExternalFile, SW) != 0) &&
                    (preform.ParseNtAgainstWordRange(nts.NewFileSentenceObject, OW) != 0))
                {
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
                RegisterFile(cm, Node.GetText(V!.Next), Node.GetText(V.Next!.Next));
                break;
        }
        return 0;
    }

    /// <summary>
    /// Upstream logs a wide string with <c>%s</c>, which reads it as a C string of bytes:
    /// that is, the bytes of its code points as they lie in memory, up to the first zero byte.
    /// </summary>
    private static byte[] AsCBytes(WideText p)
    {
        var bytes = new List<byte>();
        for (var i = 0; ; i++)
        {
            var c = p[i];
            for (var k = 0; k < 4; k++)
            {
                var b = (byte)((c >> (8 * k)) & 0xFF);
                if (b == 0) return bytes.ToArray();
                bytes.Add(b);
            }
        }
    }

    public static void RegisterFile(CompilerModule cm, Wording W, Wording FN)
    {
        var f = cm.Foundation;
        var nts = cm.Multimedia.Nonterminals;
        var preform = cm.Words.Preform;
        preform.ParseNtAgainstWordRange(nts.ExternalFileSentenceObject, FN);
        FN = Wordings.From(FN, cm.Words.Nonterminals.MostRecentResult);
        if (Wordings.Empty(FN)) return;
        var p = cm.Words.Lexer.WordText(Wordings.FirstWn(FN));
        if (preform.ParseNtAgainstWordRange(nts.ExternalFileSentenceSubject, W) == 0)
            InternalErrorException.Raise("bad ef grammar", "inform7/multimedia-module/Chapter 2/External Files.w", 128);
        var NW = nts.ExternalFileName.GetRW(1);
        var format = cm.Words.Nonterminals.MostRecentResult;
        // Reject a bad filename
        {
            var badFilename = false;
            if (p.Length < 5) badFilename = true;
            if (!Characters.IsAlpha(p[1])) badFilename = true;
            for (var i = 0; p[i] != 0; i++)
            {
                if (p[i] == '"')
                {
                    if ((i == 0) || (p[i + 1] == 0)) continue;
                }
                if (i > 24) badFilename = true;
                if (Characters.IsAlpha(p[i]) || Characters.IsDigit(p[i])) continue;
                if ((format == MultimediaModule.InternalTextFileNfsmf) ||
                    (format == MultimediaModule.InternalBinaryFileNfsmf))
                    if ((p[i] == '.') || (p[i] == '_') || (p[i] == ' ')) continue;
                f.Log("Objected to character %c\n", (int)p[i]);
                badFilename = true;
            }
            if (badFilename)
            {
                f.Log("Filename: %s\n", AsCBytes(p));
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_FilenameUnsafe", ExternalFilesW, 173),
                    "filenames must be very conservatively chosen",
                    "in order to be viable on a wide range of computers. They must " +
                    "consist of 3 to 23 English letters or digits, with the first being " +
                    "a letter. Spaces are not allowed, and nor are periods. (A file " +
                    "extension, such as '.glkdata', may be added on some platforms " +
                    "automatically: this is invisible to Inform.)");
                return;
            }
        }
        var binary = 0;
        var ownership = MultimediaModule.OwnedByThisProject;
        switch (format)
        {
            case MultimediaModule.ExternalTextFileNfsmf:
            case MultimediaModule.ExternalBinaryFileNfsmf:
                {
                    if (format == MultimediaModule.ExternalBinaryFileNfsmf) binary = 1;
                    var ifidOfFile = Str.New();
                    // Make sure the name of the file is a viable noun
                    W = nts.ExternalFileName.GetRW(1);
                    AssertionsCreator.VetNameForNoun(cm, W);
                    if ((preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, W) != 0) &&
                        (Rvalues.IsCONSTANTOfKind(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP,
                            cm.Multimedia.KExternalFile) != 0))
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            new Sigil("PM_FilenameDuplicate", ExternalFilesW, 221),
                            "this is already the name of a file",
                            "so there must be some duplication somewhere.");
                        return;
                    }
                    if (nts.Ownership == 1)
                    {
                        var OW = nts.ExternalFileOwner.GetRW(1);
                        int j;
                        var invalid = false;
                        p = cm.Words.Lexer.WordText(Wordings.LastWn(OW));
                        for (j = 1; (j < 47) && (p[j] != 0); j++)
                        {
                            if ((p[j] == '"') && (p[j + 1] == 0)) break;
                            Streams.PutC(p[j], ifidOfFile);
                            if (Characters.IsAlpha(p[j]) || Characters.IsDigit(p[j])) continue;
                            if (p[j] == '-') continue;
                            invalid = true;
                            f.Log("Objected to character %c\n", (int)p[j]);
                        }
                        if (invalid || (j == 47))
                            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                                new Sigil("PM_BadFileIFID", ExternalFilesW, 206),
                                "the owner of the file should be specified " +
                                "using a valid double-quoted IFID",
                                "as in: 'The File of Wisdom (owned by project " +
                                "\"4122DDA8-A153-46BC-8F57-42220F9D8795\") " +
                                "is called \"wisdom\".'");
                        else
                            ownership = MultimediaModule.OwnedBySpecificProject;
                    }
                    if (nts.Ownership == 0) ownership = MultimediaModule.OwnedByAnotherProject;
                    FilesCreate(cm, W, binary, ownership, ifidOfFile, FN);
                    if (f.DebuggingLog.AspectSwitchedOn(MultimediaModule.MultimediaCreationsDa))
                        f.Log("Created external file <%W> = filename '%N'\n", W, FN);
                    break;
                }
            case MultimediaModule.InternalTextFileNfsmf:
            case MultimediaModule.InternalBinaryFileNfsmf:
                InternalFiles.FilesCreate(cm, cm.Words.Nonterminals.MostRecentResult, NW, FN);
                if (f.DebuggingLog.AspectSwitchedOn(MultimediaModule.MultimediaCreationsDa))
                    f.Log("Created internal file <%W> = filename '%N'\n", NW, FN);
                break;
        }
    }

    public static int FilesNewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (Str.EqWideString(name, "EXTERNAL_FILE_TY"))
        {
            cm.Multimedia.KExternalFile = newBase;
            return 1;
        }
        return 0;
    }

    public static Instance? FilesCreate(CompilerModule cm, Wording W, int binary, int ownership, TextStream? ifidOfFile, Wording FN)
    {
        var m = cm.Multimedia;
        m.AllowExfCreations = 1;
        Assert.True(cm, PropositionsAbstract.ToCreateSomething(cm, m.KExternalFile, W), Certainty.CertainCe);
        m.AllowExfCreations = 0;
        var I = Instances.Latest(cm);
        var fd = (FilesData)I!.AsSubject!.AdditionalDataForFeatures[m.FilesFeature!.AllocationId]!;
        fd.Name = W;
        fd.UnextendedFilename = Wordings.FirstWn(FN);
        fd.FileIsBinary = binary;
        fd.FileOwnership = ownership;
        fd.IFIDOfOwner = Str.Duplicate(ifidOfFile);
        fd.WhereCreated = cm.Syntax.CurrentSentence;
        fd.AsInstance = I;
        return I;
    }

    public static int FilesNewNamedInstanceNotify(CompilerModule cm, Instance? I)
    {
        var m = cm.Multimedia;
        if (m.KExternalFile is null) return 0;
        var K = Instances.ToKind(cm, I);
        if (KindsK.Eq(K, m.KExternalFile))
        {
            if (m.AllowExfCreations == 0)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_BackdoorFileCreation", ExternalFilesW, 285),
                    "this is not the way to create a new external file",
                    "which should be done with a special 'The File ... is called ...' " +
                    "sentence.");
            I!.AsSubject!.AdditionalDataForFeatures[m.FilesFeature!.AllocationId] =
                cm.Foundation.Memory.Create<FilesData>();
            return 1;
        }
        return 0;
    }
}
