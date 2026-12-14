// Ported from Inform 7, inbuild/supervisor-module: Chapter 5/Extension Services.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Literate;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>
/// The metadata for an extension used by the compiler (upstream's <c>inform_extension</c>).
/// Created through the object registry, since kits and the compiler look through all of
/// them in creation order.
/// </summary>
public sealed class InformExtension : Allocated
{
    public InbuildCopy AsCopy { get; internal set; } = null!;
    public bool HasLiterateSource { get; internal set; }

    /// <summary>The body of source text supplied in the extension, if any.</summary>
    public Wording BodyText { get; set; }

    /// <summary>Whether this contains text waiting to be sentence-broken.</summary>
    public bool BodyTextUnbroken { get; set; }

    /// <summary>The extension's documentation, or null if none is supplied.</summary>
    public CompiledDocumentation? Documentation { get; set; }

    /// <summary>Whether the documentation has yet been looked for.</summary>
    public bool DocumentationSought { get; set; }

    /// <summary>Whether this is the (or perhaps just a) Standard Rules extension.</summary>
    public bool Standard { get; internal set; }

    /// <summary>Whether not to credit this extension in the compiled game.</summary>
    public bool AuthorialModesty { get; internal set; }

    /// <summary>The brief description found in the opening lines.</summary>
    public TextStream? RubricAsLexed { get; internal set; }

    public TextStream? ExtraCreditAsLexed { get; internal set; }

    /// <summary>The source file this was loaded from.</summary>
    public SourceFile? ReadIntoFile { get; internal set; }

    public InbuildRequirement? MustSatisfyRequirement { get; internal set; }

    /// <summary>Whether this is located within the Inform application.</summary>
    public bool LoadedFromBuiltInArea { get; set; }

    /// <summary>The project this is read into, if any.</summary>
    public InformProject? ReadIntoProject { get; internal set; }

    public ParseNodeTree SyntaxTree { get; internal set; } = null!;

    /// <summary>Where the source text called for this.</summary>
    public ParseNode? InclusionSentence { get; internal set; }

    public bool AutoIncluded { get; set; }
    public List<InbuildNest> SearchList { get; } = [];

    /// <summary>The number of words, or 0 if this has not (yet) been read.</summary>
    public int WordCount { get; internal set; }

    public List<ElementActivation> Activations { get; } = [];
    public List<InbuildRequirement> Extensions { get; } = [];
    public List<InbuildRequirement> Kits { get; } = [];
    public InbuildNest? MaterialsNestOf { get; internal set; }
    public bool DocumentedOnThisRun { get; set; }
}

public sealed partial class SupervisorModule
{
    /// <summary>Whether "authorial modesty" applies to the whole source text (upstream's <c>general_authorial_modesty</c>).</summary>
    public bool GeneralAuthorialModesty { get; internal set; }
}

/// <summary>Limits on the length of extension titles and author names.</summary>
public static class ExtensionServices
{
    public const int MaxExtensionTitleLength = 51;
    public const int MaxExtensionAuthorLength = 51;
}

/// <summary>Behaviour specific to copies of the extension genres (upstream's <c>Extensions::</c>).</summary>
public static class Extensions
{
    // ------------------------------------------------------------------------
    // Scanning metadata

    /// <summary>
    /// Called as soon as a new copy of the extension genre is created: scans the
    /// extension file for the title, author, version number and any compatibility notes
    /// given (such as "for Glulx only"), and, for an extension in a directory, its JSON
    /// metadata.
    /// </summary>
    public static void Scan(InbuildCopy C)
    {
        var s = C.Supervisor;
        var f = s.Foundation;
        var E = f.Memory.Create<InformExtension>();
        E.AsCopy = C;
        Copies.SetMetadata(C, E);
        InitialiseTheExtensionDocket(E, s);
        var claimedAuthorName = Str.New();
        var claimedTitle = Str.New();
        var reqs = Str.New();
        var V = VersionNumbers.Null();
        Filename? extensionSourceFilename = null;
        ScanTheFile(E, C, claimedAuthorName, claimedTitle, reqs, ref V, ref extensionSourceFilename);
        ChangeTheEdition(C, claimedAuthorName, claimedTitle, reqs, V);
        if (Works.IsBasicInform(s, C.Edition.Work)) E.Standard = true;
        if (Works.IsStandardRules(s, C.Edition.Work)) E.Standard = true;
        if (C.LocationIfPath is not null)
        {
            TextStream? forceJsonWrite = null;
            var missingKits = new List<TextStream>();
            var jsonAuthorName = Str.New();
            var jsonTitle = Str.New();
            ScanTheMetadataFile(E, C, jsonTitle, jsonAuthorName, ref forceJsonWrite);
            CheckThatTheJsonMetadataAgrees(C, V, jsonTitle, jsonAuthorName, ref forceJsonWrite);
            LookForKitsIncludedInTheExtension(E, C, missingKits, ref forceJsonWrite);
            if (forceJsonWrite is not null) WriteACorrectedJsonMetadataFile(C, missingKits, forceJsonWrite);
        }
    }

    private static void InitialiseTheExtensionDocket(InformExtension E, SupervisorModule s)
    {
        E.BodyText = Wordings.EmptyWording;
        E.BodyTextUnbroken = false;
        E.Documentation = null;
        E.DocumentationSought = false;
        E.Standard = false;
        E.AuthorialModesty = false;
        E.ReadIntoFile = null;
        E.RubricAsLexed = Str.New();
        E.ExtraCreditAsLexed = null;
        E.MustSatisfyRequirement = null;
        E.LoadedFromBuiltInArea = false;
        E.ReadIntoProject = null;
        E.SyntaxTree = Quiddity.Syntax.SyntaxTree.New(s.Syntax);
        E.InclusionSentence = null;
        E.AutoIncluded = false;
        E.WordCount = 0;
        E.MaterialsNestOf = null;
        E.DocumentedOnThisRun = false;
        E.HasLiterateSource = false;
    }

    private static void AttachT(InbuildCopy C, int category, TextStream text) =>
        Copies.AttachError(C.Supervisor, C, CopyErrors.NewT(category, -1, text));

    private static void AttachT(InbuildCopy C, int category, string text) =>
        AttachT(C, category, Str.Literal(text));

    /// <summary>
    /// Scans a potential extension file. If the source directory of an extension in a
    /// directory contains a <c>Contents.w</c> file, it is a literate web containing the
    /// source text.
    /// </summary>
    private static void ScanTheFile(InformExtension E, InbuildCopy C, TextStream claimedAuthorName,
        TextStream claimedTitle, TextStream reqs, ref SemanticVersionNumber V, ref Filename? extensionSourceFilename)
    {
        var s = C.Supervisor;
        var f = s.Foundation;
        var acceptablyNamed = false;
        var titlingLine = Str.New();
        var versionText = Str.New();
        var F = MainSourceFile(C);
        var EXTF = OpenCaseless(s.Foundation, F);
        if (EXTF is null)
        {
            if (C.LocationIfPath is not null)
            {
                F = Filenames.In(Pathnames.Down(C.LocationIfPath, Str.Literal("Source")), Str.Literal("Contents.w"));
                EXTF = OpenCaseless(s.Foundation, F);
            }
            if (EXTF is not null)
            {
                extensionSourceFilename = F;
                acceptablyNamed = true;
                E.HasLiterateSource = true;
                LookInsideTheFile(E, C, EXTF, titlingLine, versionText, claimedAuthorName, claimedTitle, reqs, ref V);
            }
            else
            {
                var A = AlternativeSourceFile(s.Foundation, C.LocationIfPath);
                if (A is not null)
                {
                    EXTF = OpenCaseless(s.Foundation, A);
                    if (EXTF is not null)
                    {
                        extensionSourceFilename = A;
                        LookInsideTheFile(E, C, EXTF, titlingLine, versionText, claimedAuthorName, claimedTitle,
                            reqs, ref V);
                    }
                    else Copies.AttachError(s, C, CopyErrors.NewF(CopyErrors.OpenFailedCe, -1, F));
                }
                else Copies.AttachError(s, C, CopyErrors.NewF(CopyErrors.OpenFailedCe, -1, F));
            }
        }
        else
        {
            extensionSourceFilename = F;
            LookInsideTheFile(E, C, EXTF, titlingLine, versionText, claimedAuthorName, claimedTitle, reqs, ref V);
        }
        if (C.LocationIfPath is not null && !acceptablyNamed)
        {
            var correctLeafname = Str.New();
            f.WriteTo(correctLeafname, "%S.i7x", claimedTitle);
            if (Str.NeInsensitive(correctLeafname, Filenames.GetLeafname(extensionSourceFilename)))
            {
                var allow = false;
                if (s.RepairMode && RenameFile(s, extensionSourceFilename!, correctLeafname))
                    allow = true;
                if (!allow)
                {
                    var errorText = Str.New();
                    f.WriteTo(errorText,
                        "the source file in the extension is called '%S' but should be '%S' to match the contents",
                        Filenames.GetLeafname(extensionSourceFilename), correctLeafname);
                    AttachT(C, CopyErrors.ExtBadFilenameCe, errorText);
                }
            }
        }
    }

    /// <summary>Upstream's <c>Filenames::fopen_caseless</c>: the file's characters, read unfiltered, or null.</summary>
    private static Utf8CharacterReader? OpenCaseless(FoundationModule f, Filename? F)
    {
        if (F is null) return null;
        using var fs = Filenames.OpenForReadingCaseless(f, F);
        if (fs is null) return null;
        using var ms = new MemoryStream();
        fs.CopyTo(ms);
        return new Utf8CharacterReader(ms.ToArray(), UnicodeHandling.None);
    }

    private static void LookInsideTheFile(InformExtension E, InbuildCopy C, Utf8CharacterReader EXTF,
        TextStream titlingLine, TextStream versionText, TextStream claimedAuthorName, TextStream claimedTitle,
        TextStream reqs, ref SemanticVersionNumber V)
    {
        var f = C.Supervisor.Foundation;
        ReadTheTitlingLine(C, EXTF, titlingLine);
        ReadTheRubricText(E, EXTF);
        ParseTheTitlingLine(E, C, titlingLine, versionText, claimedAuthorName, claimedTitle, reqs);
        if (Str.Len(versionText) > 0)
        {
            V = VersionNumbers.FromText(versionText);
            if (VersionNumbers.IsNull(V))
            {
                var errorText = Str.New();
                f.WriteTo(errorText, "the version number '%S' is malformed", versionText);
                AttachT(C, CopyErrors.ExtMiswordedCe, errorText);
            }
        }
        if (Str.Len(versionText) == 0 && C.LocationIfPath is not null)
        {
            AttachT(C, CopyErrors.ExtMiswordedCe, "an extension stored in a directory must have a version number");
            V = VersionNumbers.FromText(Str.Literal("1"));
        }
    }

    /// <summary>
    /// Reads the titling line, which is terminated by any of 0A, 0D, 0A 0D or 0D 0A, and
    /// normalises its casing.
    /// </summary>
    private static void ReadTheTitlingLine(InbuildCopy C, Utf8CharacterReader EXTF, TextStream titlingLine)
    {
        uint c;
        bool commentedOut = false, quoted = false, contentFound = false;
        while ((c = EXTF.Next()) != TextFiles.EndOfFile)
        {
            if (c == 0xFEFF) continue; // skip the optional Unicode BOM pseudo-character
            if (commentedOut)
            {
                if (c == ']') commentedOut = false;
            }
            else if (quoted)
            {
                if (c == '"') quoted = false;
                Streams.PutC(c, titlingLine);
            }
            else
            {
                if (c == '[') commentedOut = true;
                else
                {
                    if (c == '"') quoted = true;
                    else if (c == 0x0A || c == 0x0D || c == '\n')
                    {
                        if (contentFound) break;
                        c = ' ';
                    }
                    else if (!Characters.IsWhitespace(c))
                    {
                        contentFound = true;
                    }
                    Streams.PutC(c, titlingLine);
                }
            }
        }
        if (!contentFound)
            AttachT(C, CopyErrors.ExtMiswordedCe, "extension doesn't have an identifying title line at the top");
        Str.TrimWhiteSpace(titlingLine);
        Works.NormaliseCasingMixed(titlingLine);
    }

    /// <summary>
    /// Reads the rubric: all possible newlines become white space, and all white space
    /// before a quoted rubric text is ignored.
    /// </summary>
    private static void ReadTheRubricText(InformExtension E, Utf8CharacterReader EXTF)
    {
        uint c;
        var foundStart = false;
        while ((c = EXTF.Next()) != TextFiles.EndOfFile)
        {
            if (c == 0x0A || c == 0x0D || c == '\n' || c == '\t') c = ' ';
            if (c != ' ' && !foundStart)
            {
                if (c == '"') foundStart = true;
                else break;
            }
            else
            {
                if (c == '"') break;
                if (foundStart) Streams.PutC(c, E.RubricAsLexed);
            }
        }
    }

    /// <summary>
    /// Breaks up a case-normalised titling line such as "Version 2/070423 Of Going To The
    /// Zoo (For Glulx Only) By Cary Grant Begins Here." The top line of a literate web
    /// looks the same, but without "begins here".
    /// </summary>
    private static void ParseTheTitlingLine(InformExtension E, InbuildCopy C, TextStream titlingLine,
        TextStream versionText, TextStream claimedAuthorName, TextStream claimedTitle, TextStream reqs)
    {
        var mr = new MatchResults();
        if (Str.GetLastChar(titlingLine) == '.') Str.DeleteLastCharacter(titlingLine);
        if (Regexp.Match(mr, titlingLine, "(%c*) Begin Here") || Regexp.Match(mr, titlingLine, "(%c*) Begins Here"))
        {
            Str.Copy(titlingLine, mr.Exp[0]);
        }
        else
        {
            if (Regexp.Match(mr, titlingLine, "(%c*) Start Here") || Regexp.Match(mr, titlingLine, "(%c*) Starts Here"))
                Str.Copy(titlingLine, mr.Exp[0]);
            if (!E.HasLiterateSource)
                AttachT(C, CopyErrors.ExtMiswordedCe, "the opening line does not end 'begin(s) here'");
        }
        // Scan the version text, if any, and advance to the position past Version... Of
        if (Regexp.Match(mr, titlingLine, "Version (%c*?) Of (%c*)"))
        {
            Str.Copy(versionText, mr.Exp[0]);
            Str.Copy(titlingLine, mr.Exp[1]);
        }
        if (Regexp.Match(mr, titlingLine, "The (%c*)")) Str.Copy(titlingLine, mr.Exp[0]);
        DivideIntoAuthorAndTitle(C, titlingLine, claimedAuthorName, claimedTitle);
        // Extract the VM requirements text, if any, from the claimed title
        if (Regexp.Match(mr, claimedTitle, "(%c*?) *(%(%c*%))"))
        {
            Str.Copy(claimedTitle, mr.Exp[0]);
            Str.Copy(reqs, mr.Exp[1]);
        }
    }

    /// <summary>The earliest "by" divides title from author, since titles may not contain that word.</summary>
    private static void DivideIntoAuthorAndTitle(InbuildCopy C, TextStream titlingLine,
        TextStream claimedAuthorName, TextStream claimedTitle)
    {
        bool quoteFound = false, bracketsUnderflowed = false, bracketsInAuthor = false;
        int which = 1, bl = 0;
        var by = Str.Literal(" By ");
        for (var i = 0; i < Str.Len(titlingLine); i++)
        {
            var c = Str.GetAt(titlingLine, i);
            if (c == '(') { bl++; if (which == 2) bracketsInAuthor = true; }
            if (c == ')') { bl--; if (bl < 0) bracketsUnderflowed = true; }
            if (c == '"') quoteFound = true;
            if (bl == 0 && Str.IncludesAt(titlingLine, i, by))
            {
                if (which == 1)
                {
                    i += 3;
                    which = 2;
                    continue;
                }
            }
            if (which == 1) Streams.PutC(c, claimedTitle);
            else Streams.PutC(c, claimedAuthorName);
        }
        if (bl != 0 || bracketsUnderflowed)
            AttachT(C, CopyErrors.ExtMiswordedCe, "brackets '(' and ')' are used in an unbalanced way in the titling line");
        else if (bracketsInAuthor)
            AttachT(C, CopyErrors.ExtMiswordedCe, "brackets '(' and ')' are used as part of the author name in the titling line");
        if (quoteFound)
            AttachT(C, CopyErrors.ExtMiswordedCe, "the titling line includes a double-quotation mark");
        if (which == 1)
            AttachT(C, CopyErrors.ExtMiswordedCe, "the titling line does not give both author and title");
        Str.TrimWhiteSpace(claimedTitle);
        Str.TrimWhiteSpace(claimedAuthorName);
    }

    private static void ChangeTheEdition(InbuildCopy C, TextStream claimedAuthorName, TextStream claimedTitle,
        TextStream reqs, SemanticVersionNumber V)
    {
        var s = C.Supervisor;
        var f = s.Foundation;
        if (Str.Len(claimedTitle) == 0) f.WriteTo(claimedTitle, "Unknown");
        if (Str.Len(claimedAuthorName) == 0) f.WriteTo(claimedAuthorName, "Anonymous");
        if (Str.Len(claimedTitle) > ExtensionServices.MaxExtensionTitleLength)
            Copies.AttachError(s, C, CopyErrors.NewN(CopyErrors.ExtTitleTooLongCe, -1, Str.Len(claimedTitle)));
        if (Str.Len(claimedAuthorName) > ExtensionServices.MaxExtensionAuthorLength)
            Copies.AttachError(s, C, CopyErrors.NewN(CopyErrors.ExtAuthorTooLongCe, -1, Str.Len(claimedAuthorName)));
        C.Edition = Editions.New(Works.NewRaw(C.Edition.Work.Genre, claimedTitle, claimedAuthorName), V);
        if (Str.Len(reqs) > 0)
        {
            var CS = s.Arch.Compatibility.FromText(reqs);
            if (CS is not null) C.Edition.Compatibility = CS;
            else
            {
                var err = Str.New();
                f.WriteTo(err, "cannot read compatibility '%S'", reqs);
                AttachT(C, CopyErrors.ExtMiswordedCe, err);
            }
        }
    }

    private static void ScanTheMetadataFile(InformExtension E, InbuildCopy C, TextStream jsonTitle,
        TextStream jsonAuthorName, ref TextStream? forceJsonWrite)
    {
        var s = C.Supervisor;
        var F = Filenames.In(C.LocationIfPath, Str.Literal("extension_metadata.json"));
        if (TextFiles.Exists(s.Foundation, F))
        {
            JsonMetadata.ReadMetadataFile(C, F, jsonTitle, jsonAuthorName);
            if (C.MetadataRecord is not null)
            {
                var activates = Json.LookUpObject(C.MetadataRecord, Str.Literal("activates"));
                if (activates is not null)
                    foreach (var V in activates.IfList!)
                        Activation(E, V.IfString, true);
                var deactivates = Json.LookUpObject(C.MetadataRecord, Str.Literal("deactivates"));
                if (deactivates is not null)
                    foreach (var V in deactivates.IfList!)
                        Activation(E, V.IfString, false);
                // The extension details are not used, at present
                var needs = Json.LookUpObject(C.MetadataRecord, Str.Literal("needs"));
                if (needs is not null)
                    foreach (var V in needs.IfList!)
                        ExtractThisPossiblyConditionalRequirement(E, C, V);
            }
        }
        else
        {
            s.Explain(2, "(no JSON metadata file found at %f)\n", F);
            if (s.RepairMode)
                forceJsonWrite = Str.Literal("the JSON file is currently missing");
            else
                AttachT(C, CopyErrors.MetadataMalformedCe, "the extension directory contains no 'extension_metadata.json' file");
        }
    }

    private static void ExtractThisPossiblyConditionalRequirement(InformExtension E, InbuildCopy C, JsonValue V)
    {
        var s = C.Supervisor;
        var ifClause = Json.LookUpObject(V, Str.Literal("if"));
        var unlessClause = Json.LookUpObject(V, Str.Literal("unless"));
        if (unlessClause is not null) ifClause = unlessClause;
        if (ifClause is not null)
            AttachT(C, CopyErrors.MetadataMalformedCe, "extension dependencies must be unconditional");
        var needClause = Json.LookUpObject(V, Str.Literal("need"));
        if (needClause is not null)
        {
            var needType = Json.LookUpObject(needClause, Str.Literal("type"));
            var needTitle = Json.LookUpObject(needClause, Str.Literal("title"));
            var needAuthor = Json.LookUpObject(needClause, Str.Literal("author"));
            var needVersion = Json.LookUpObject(needClause, Str.Literal("version"));
            List<InbuildRequirement>? to = null;
            InbuildGenre? genre = null;
            if (Str.EqWideString(needType!.IfString, "extension")) { to = E.Extensions; genre = s.ExtensionGenre; }
            else if (Str.EqWideString(needType.IfString, "kit")) { to = E.Kits; genre = s.KitGenre; }
            if (to is not null)
            {
                var title = needTitle!.IfString;
                var author = needAuthor?.IfString;
                var work = Works.New(genre, title, author);
                if (needVersion is not null)
                {
                    var VN = VersionNumbers.FromText(needVersion.IfString);
                    if (VersionNumbers.IsNull(VN))
                    {
                        var err = Str.New();
                        s.Foundation.WriteTo(err, "cannot read version number '%S'", needVersion.IfString);
                        AttachT(C, CopyErrors.MetadataMalformedCe, err);
                    }
                    else
                    {
                        to.Add(Requirements.New(work, VersionNumberRanges.CompatibilityRange(VN)));
                    }
                }
                else
                {
                    to.Add(Requirements.AnyVersionOf(work));
                }
            }
            else
            {
                AttachT(C, CopyErrors.MetadataMalformedCe, "an extension can only have extensions and kits as dependencies");
            }
        }
    }

    /// <summary>
    /// If the JSON file disagrees with the source of the extension about the version
    /// number, the title or the author name, this is an error, or in repair mode a reason
    /// to rewrite the JSON.
    /// </summary>
    private static void CheckThatTheJsonMetadataAgrees(InbuildCopy C, SemanticVersionNumber V,
        TextStream jsonTitle, TextStream jsonAuthorName, ref TextStream? forceJsonWrite)
    {
        var s = C.Supervisor;
        var f = s.Foundation;
        var V2 = C.Edition.Version;
        if (VersionNumbers.Ne(V, V2))
        {
            if (s.RepairMode)
            {
                forceJsonWrite = Str.Literal("the JSON file gives the wrong version number");
                C.Edition.Version = V;
            }
            else
            {
                var errorText = Str.New();
                f.WriteTo(errorText, "the extension itself gives version number '%v', " +
                    "but the metadata file says '%v': these need to match", V, V2);
                AttachT(C, CopyErrors.MetadataMalformedCe, errorText);
            }
        }
        if (Str.Ne(jsonTitle, C.Edition.Work.Title))
        {
            if (s.RepairMode)
            {
                forceJsonWrite = Str.Literal("the JSON file gives the wrong title");
            }
            else
            {
                var errorText = Str.New();
                f.WriteTo(errorText, "the extension itself gives title '%S', " +
                    "but the metadata file says '%S': these need to match",
                    C.Edition.Work.Title, jsonTitle);
                AttachT(C, CopyErrors.MetadataMalformedCe, errorText);
            }
        }
        if (Str.Ne(jsonAuthorName, C.Edition.Work.AuthorName))
        {
            if (s.RepairMode)
            {
                forceJsonWrite = Str.Literal("the JSON file gives the wrong author name");
            }
            else
            {
                var errorText = Str.New();
                f.WriteTo(errorText, "the extension itself gives author name '%S', " +
                    "but the metadata file says '%S': these need to match",
                    C.Edition.Work.AuthorName, jsonAuthorName);
                AttachT(C, CopyErrors.MetadataMalformedCe, errorText);
            }
        }
    }

    private static void LookForKitsIncludedInTheExtension(InformExtension E, InbuildCopy C,
        List<TextStream> missingKits, ref TextStream? forceJsonWrite)
    {
        var s = C.Supervisor;
        if (!s.RepairMode) return;
        var P = C.LocationIfPath;
        P = Pathnames.Down(P, Str.Literal("Materials"));
        if (!Directories.Exists(s.Foundation, P)) return;
        P = Pathnames.Down(P, Str.Literal("Inter"));
        if (!Directories.Exists(s.Foundation, P)) return;
        foreach (var entry in Directories.Listing(s.Foundation, P))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                Str.DeleteLastCharacter(entry);
                if (Str.EndsWithWideString(entry, "Kit"))
                {
                    var kitTitle = entry;
                    var work = Works.New(s.KitGenre, kitTitle, null);
                    var found = false;
                    foreach (var req in E.Kits)
                        if (Str.EqInsensitive(req.Work.Title, kitTitle))
                            found = true;
                    if (!found)
                    {
                        E.Kits.Add(Requirements.AnyVersionOf(work));
                        forceJsonWrite = Str.Literal("the JSON file omits one or more included kit(s)");
                        missingKits.Add(kitTitle);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Repairs incorrect or missing JSON metadata: if there was metadata, it is rewritten
    /// with the correct author, title and version; if not, a minimal file is created.
    /// </summary>
    private static void WriteACorrectedJsonMetadataFile(InbuildCopy C, List<TextStream> missingKits,
        TextStream forceJsonWrite)
    {
        var s = C.Supervisor;
        var f = s.Foundation;
        if (!s.RepairMode) InternalErrorException.Raise("should not try to write JSON except in repair mode", "inbuild/supervisor-module/Chapter 5/Extension Services.w", 560);
        if (C.LocationIfPath is null)
            InternalErrorException.Raise("should not try to write JSON except for a directory extension", "inbuild/supervisor-module/Chapter 5/Extension Services.w", 562);
        var writeLegal = C.MetadataRecord is not null && Json.LookUpObject(C.MetadataRecord, Str.Literal("rights")) is not null;
        JsonValue? isObject = null;
        if (C.MetadataRecord is not null) isObject = Json.LookUpObject(C.MetadataRecord, Str.Literal("is"));
        if (isObject is null)
        {
            isObject = Json.NewObject();
            C.MetadataRecord = Json.NewObject();
            Json.AddToObject(C.MetadataRecord, Str.Literal("is"), isObject);
        }
        Json.ChangeObject(isObject, Str.Literal("type"), Json.NewString(Str.Literal("extension")));
        Json.ChangeObject(isObject, Str.Literal("title"), Json.NewString(C.Edition.Work.Title));
        Json.ChangeObject(isObject, Str.Literal("author"), Json.NewString(C.Edition.Work.AuthorName));
        var v = Str.New();
        f.WriteTo(v, "%v", C.Edition.Version);
        Json.ChangeObject(isObject, Str.Literal("version"), Json.NewString(v));
        if (missingKits.Count > 0)
        {
            JsonValue? needsArray = null;
            if (C.MetadataRecord is not null) needsArray = Json.LookUpObject(C.MetadataRecord, Str.Literal("needs"));
            if (needsArray is null)
            {
                needsArray = Json.NewArray();
                Json.AddToObject(C.MetadataRecord, Str.Literal("needs"), needsArray);
            }
            foreach (var kitTitle in missingKits)
            {
                var needObject = Json.NewObject();
                Json.AddToObject(needObject, Str.Literal("type"), Json.NewString(Str.Literal("kit")));
                Json.AddToObject(needObject, Str.Literal("title"), Json.NewString(kitTitle));
                var depObject = Json.NewObject();
                Json.AddToObject(depObject, Str.Literal("need"), needObject);
                Json.AddToArray(needsArray, depObject);
            }
        }
        if (writeLegal)
            Json.ChangeObject(C.MetadataRecord, Str.Literal("rights"), Licences.ToJson(C.Licence));
        WriteTheJsonMetadataBack(C, forceJsonWrite);
    }

    private static void WriteTheJsonMetadataBack(InbuildCopy C, TextStream? forceJsonWrite)
    {
        var f = C.Supervisor.Foundation;
        var F = Filenames.In(C.LocationIfPath, Str.Literal("extension_metadata.json"));
        var OUT = Streams.OpenToFile(C.Supervisor.Foundation, F, TextEncoding.Utf8);
        if (OUT is null)
        {
            AttachT(C, CopyErrors.MetadataMalformedCe, "extension metadata file 'extension_metadata.json' was missing " +
                "or incorrect, and I was unable to write a better one");
        }
        else
        {
            Json.Encode(OUT, C.MetadataRecord);
            Streams.Close(OUT);
            f.WriteTo(f.StdErr, "(Writing JSON metadata file to %f, because %S)\n", F, forceJsonWrite);
        }
    }

    /// <summary>Rewrites the extension's JSON metadata, optionally including its licence details.</summary>
    public static void UpdateMetadata(InformExtension E, bool writeLegal, TextStream? forceJsonWrite)
    {
        var C = E.AsCopy;
        if (writeLegal)
            Json.ChangeObject(C.MetadataRecord, Str.Literal("rights"), Licences.ToJson(C.Licence));
        WriteTheJsonMetadataBack(C, forceJsonWrite);
    }

    /// <summary>Records that a language element should be activated or deactivated.</summary>
    public static void Activation(InformExtension E, TextStream? name, bool act) =>
        E.Activations.Add(new ElementActivation { ElementName = Str.Duplicate(name), Activate = act });

    /// <summary>The extension of a copy of either of the two extension genres.</summary>
    public static InformExtension? FromCopy(InbuildCopy? C) =>
        ExtensionBundleManager.FromCopy(C) ?? ExtensionManager.FromCopy(C);

    public static Filename? MainSourceFile(InbuildCopy C)
    {
        var F = C.LocationIfFile;
        if (F is null)
        {
            var P = C.LocationIfPath;
            if (P is not null)
            {
                var leaf = Str.New();
                C.Supervisor.Foundation.WriteTo(leaf, "%S.i7x", C.Edition.Work.Title);
                F = Filenames.In(Pathnames.Down(P, Str.Literal("Source")), leaf);
            }
        }
        return F;
    }

    /// <summary>
    /// The source of an extension in a directory, if not where expected: a <c>Contents.w</c>
    /// web, or else the first <c>.i7x</c> file in its <c>Source</c> subdirectory.
    /// </summary>
    public static Filename? AlternativeSourceFile(FoundationModule f, Pathname? P)
    {
        if (P is not null)
        {
            P = Pathnames.Down(P, Str.Literal("Source"));
            Filename? A = Filenames.In(P, Str.Literal("Contents.w"));
            if (TextFiles.Exists(f, A)) return A;
            A = null;
            foreach (var entry in Directories.Listing(f, P))
            {
                if (!Platform.IsFolderSeparator(Str.GetLastChar(entry)))
                {
                    var F = Filenames.In(P, entry);
                    var fext = Str.New();
                    Filenames.WriteExtension(fext, F);
                    if (Str.EqInsensitive(fext, Str.Literal(".i7x"))) A = F;
                    if (A is not null) break;
                }
            }
            return A;
        }
        return null;
    }

    public static Pathname? MaterialsPath(InformExtension E)
    {
        var P = E.AsCopy.LocationIfPath;
        if (P is not null) P = Pathnames.Down(P, Str.Literal("Materials"));
        return P;
    }

    public static InbuildNest? MaterialsNest(InformExtension E)
    {
        var P = MaterialsPath(E);
        if (E.MaterialsNestOf is null && P is not null)
        {
            E.MaterialsNestOf = Nests.New(P);
            Nests.SetTag(E.MaterialsNestOf, Nests.ExtensionNestTag);
        }
        return E.MaterialsNestOf;
    }

    // ------------------------------------------------------------------------
    // Cached metadata

    public static void SetWordCount(InformExtension E, int wc) => E.WordCount = wc;

    public static int GetWordCount(InformExtension E) => E.WordCount;

    public static TextStream GetSortWordCount(InformExtension E)
    {
        var T = Str.New();
        E.AsCopy.Supervisor.Foundation.WriteTo(T, "%8d", E.WordCount);
        return T;
    }

    public static int CompareByEdition(InformExtension? E1, InformExtension? E2)
    {
        if (E1 is null || E2 is null) InternalErrorException.Raise("bad work match", "inbuild/supervisor-module/Chapter 5/Extension Services.w", 726);
        var d = Works.Cmp(E1!.AsCopy.Edition.Work, E2!.AsCopy.Edition.Work);
        if (d != 0) return d;
        return VersionNumbers.Cmp(E1.AsCopy.Edition.Version, E2.AsCopy.Edition.Version);
    }

    public static int CompareByAuthor(InformExtension? E1, InformExtension? E2)
    {
        if (E1 is null || E2 is null) InternalErrorException.Raise("bad work match", "inbuild/supervisor-module/Chapter 5/Extension Services.w", 734);
        var d = Str.Cmp(E2!.AsCopy.Edition.Work.AuthorName, E1!.AsCopy.Edition.Work.AuthorName);
        if (d != 0) return d;
        return CompareByEdition(E1, E2);
    }

    public static int CompareByTitle(InformExtension? E1, InformExtension? E2)
    {
        if (E1 is null || E2 is null) InternalErrorException.Raise("bad work match", "inbuild/supervisor-module/Chapter 5/Extension Services.w", 742);
        var d = Str.Cmp(E2!.AsCopy.Edition.Work.Title, E1!.AsCopy.Edition.Work.Title);
        if (d != 0) return d;
        return CompareByEdition(E1, E2);
    }

    public static int CompareByLength(InformExtension? E1, InformExtension? E2)
    {
        if (E1 is null || E2 is null) InternalErrorException.Raise("bad work match", "inbuild/supervisor-module/Chapter 5/Extension Services.w", 750);
        var d = Str.Cmp(GetSortWordCount(E2!), GetSortWordCount(E1!));
        if (d != 0) return d;
        return CompareByEdition(E1, E2);
    }

    // ------------------------------------------------------------------------
    // Search list

    /// <summary>Sets the project which this extension is being read into, if any.</summary>
    public static void SetAssociatedProject(InformExtension E, InformProject? P) => E.ReadIntoProject = P;

    /// <summary>
    /// The nests in which an extension's own inclusions are looked for: the Materials
    /// folder of the project it is read into, if any, then the shared nests.
    /// </summary>
    public static List<InbuildNest> NestList(SupervisorModule s, InformExtension? E)
    {
        if (E is null) return Supervisor.SharedNestList(s);
        Supervisor.RunOnlyFromPhase(s, Supervisor.NestedInbuildPhase);
        if (E.SearchList.Count == 0)
        {
            var proj = E.ReadIntoProject;
            if (proj is not null) E.SearchList.Add(proj.MaterialsNestOf);
            foreach (var N in Supervisor.SharedNestList(s)) E.SearchList.Add(N);
        }
        return E.SearchList;
    }

    // ------------------------------------------------------------------------
    // Language element activation

    /// <summary>
    /// Activates or deactivates the compiler features this extension asks for, and adds
    /// the kits it contains to the project; meaningful only in <c>inform7</c>.
    /// </summary>
    public static void ActivateElements(InformExtension E, InformProject proj)
    {
        var s = E.AsCopy.Supervisor;
        var features = s.Arch.Features;
        foreach (var EA in E.Activations)
        {
            var P = features.FromName(EA.ElementName);
            if (P is null)
            {
                var err = Str.New();
                s.Foundation.WriteTo(err, "extension metadata refers to unknown compiler feature '%S'", EA.ElementName);
                AttachT(E.AsCopy, CopyErrors.MetadataMalformedCe, err);
            }
            else
            {
                if (EA.Activate) features.Activate(P);
                else if (!features.Deactivate(P))
                {
                    var err = Str.New();
                    s.Foundation.WriteTo(err, "extension metadata asks to deactivate mandatory compiler feature '%S'",
                        EA.ElementName);
                    AttachT(E.AsCopy, CopyErrors.MetadataMalformedCe, err);
                }
            }
        }
        var L = new List<InbuildNest>();
        var N = MaterialsNest(E);
        L.Add(N!);
        foreach (var req in E.Kits)
        {
            if (!Projects.AddKitDependency(proj, req.Work.RawTitle, null, null, null, L))
            {
                var err = Str.New();
                s.Foundation.WriteTo(err,
                    "extension metadata says that the extension contains the kit '%S', but it doesn't",
                    req.Work.RawTitle);
                AttachT(E.AsCopy, CopyErrors.MetadataMalformedCe, err);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Graph

    /// <summary>
    /// Constructs the graph of an extension seen in isolation from any project, as when
    /// <c>inbuild</c> shows it: its dependencies are discovered by reading its text and
    /// performing its inclusions, and by finding the kits it contains.
    /// </summary>
    public static void ConstructGraph(InformExtension? E)
    {
        var s = E!.AsCopy.Supervisor;
        if (Supervisor.ProjectSetAtCommandLine(s) is null)
        {
            Copies.GetSourceText(E.AsCopy, Str.Literal("graphing extension"));
            Sentences.SetStartOfSource(s.Syntax.Sfsm, -1);
            Inclusions.Traverse(s, E.AsCopy, E.SyntaxTree);
            var L = new List<InbuildNest>();
            var N = MaterialsNest(E);
            L.Add(N!);
            foreach (var req in E.Kits)
            {
                var K = Kits.FindByName(s, req.Work.RawTitle, L, null);
                if (K is not null) Graphs.NeedThisToUse(E.AsCopy.Vertex, K.AsCopy.Vertex);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Reading source text

    /// <summary>
    /// Reads the full text of an extension, and breaks it into sentences. At present all
    /// extensions are assumed to have English as the language of syntax.
    /// </summary>
    public static void ReadSourceTextFor(InformExtension E)
    {
        var s = E.AsCopy.Supervisor;
        var f = s.Foundation;
        var L = Languages.FindFor(s, Str.Literal("English"), NestList(s, E));
        Languages.ReadPreformDefinition(L, NestList(s, E));
        Filename? F;
        LsWeb? W = null;
        if (E.HasLiterateSource)
        {
            var P = Pathnames.Down(E.AsCopy.LocationIfPath, Str.Literal("Source"));
            F = Filenames.In(P, Str.Literal("Contents.w"));
            var lit = s.Literate!;
            var D = lit.Wcl.ReadWebOrHalt(null, F, null);
            W = WebStructure.FromDeclaration(D);
            WebStructure.SetLanguage(W!, lit.Languages.Find(W, Str.Literal("Inform 7"))!);
        }
        else
        {
            F = MainSourceFile(E.AsCopy);
        }
        var synopsis = Str.New();
        ConcoctASynopsis(E, synopsis);
        E.ReadIntoFile = SourceText.ReadFile(s, E.AsCopy, W, F!, synopsis, false);
        s.Explain(1, "(from %f)\n", F);
        if (E.ReadIntoFile is not null)
        {
            var doc = TextFromFiles.TornOffDocumentation(E.ReadIntoFile);
            if (Str.Len(doc) > 0)
                E.Documentation = DocumentationCompiler.CompileFromText(s, doc, E, null);
            else E.Documentation = null;
            E.ReadIntoFile.YourRef = E.AsCopy;
            BreakTheTextIntoSentences(E);
            E.BodyTextUnbroken = false;
        }
    }

    /// <summary>
    /// A synopsis such as "Pantomime Sausages by Mr Punch", flattened to characters safe
    /// to print to standard output.
    /// </summary>
    private static void ConcoctASynopsis(InformExtension E, TextStream synopsis)
    {
        var f = E.AsCopy.Supervisor.Foundation;
        if (!VersionNumbers.IsNull(E.AsCopy.Edition.Version))
            f.WriteTo(synopsis, "version %v of ", E.AsCopy.Edition.Version);
        f.WriteTo(synopsis, "%S by %S", E.AsCopy.Edition.Work.Title, E.AsCopy.Edition.Work.AuthorName);
        for (var i = 0; i < Str.Len(synopsis); i++)
            Str.PutAt(synopsis, i, Characters.MakeFilenameSafe(Str.GetAt(synopsis, i)));
    }

    /// <summary>
    /// If a project is active, the extension is being read to be included in it, so its
    /// sentences go into the project's syntax tree; otherwise into its own.
    /// </summary>
    private static void BreakTheTextIntoSentences(InformExtension E)
    {
        var EXW = E.ReadIntoFile!.TextRead;
        E.BodyText = EXW;
        E.BodyTextUnbroken = true; // mark this to be sentence-broken
        var project = E.ReadIntoProject;
        if (project is not null) E.SyntaxTree = project.SyntaxTree;
        Sentences.BreakIntoExtensionCopy(E.SyntaxTree, E.BodyText, E.AsCopy, project);
        E.BodyTextUnbroken = false;
    }

    /// <summary>The location of the top line of the extension's source.</summary>
    public static SourceLocation TopLineLocation(InformExtension E) =>
        new() { FileOfOrigin = E.ReadIntoFile, LineNumber = 1 };

    /// <summary>
    /// The extension's documentation, which in a directory extension can be stored
    /// separately from the source.
    /// </summary>
    public static CompiledDocumentation? GetDocumentation(InformExtension? E, Filename? sitemap)
    {
        if (E is null) return null;
        var s = E.AsCopy.Supervisor;
        var was = SourceText.ForDocumentationOnly(s, true);
        Copies.GetSourceText(E.AsCopy, Str.Literal("getting documentation")); // in the unlikely event this has not happened yet
        SourceText.ForDocumentationOnly(s, was);
        if (!E.DocumentationSought)
        {
            if (E.AsCopy.LocationIfPath is not null)
            {
                var D = Pathnames.Down(E.AsCopy.LocationIfPath, Str.Literal("Documentation"));
                if (Directories.Exists(s.Foundation, D))
                {
                    if (E.Documentation is not null)
                        AttachT(E.AsCopy, CopyErrors.ExtMiswordedCe,
                            "this extension provides documentation both as a file and in its source");
                    else
                        E.Documentation = DocumentationCompiler.CompileFromPath(s, D, E, sitemap);
                }
            }
            E.DocumentationSought = true;
        }
        return E.Documentation;
    }

    /// <summary>The <c>-document</c> feature of <c>inbuild</c>.</summary>
    public static void Document(InformExtension E, Pathname? dest, Filename? sitemap)
    {
        var s = E.AsCopy.Supervisor;
        if (s.SupervisorVerbosity >= 1)
            s.Explain(1, "(documenting %X to %p)\n", E.AsCopy.Edition.Work, dest);
        var cd = GetDocumentation(E, sitemap);
        DocumentationRenderer.AsHtml(s, dest, cd, null, null);
    }

    /// <summary>The extension which a source file was read from, if it was one.</summary>
    public static InformExtension? CorrespondingTo(SourceFile? sf)
    {
        if (sf is null) return null;
        if (sf.YourRef is not InbuildCopy C) return null;
        var s = C.Supervisor;
        if (C.Edition.Work.Genre != s.ExtensionGenre && C.Edition.Work.Genre != s.ExtensionBundleGenre) return null;
        return FromCopy(C);
    }

    /// <summary>The extension containing a sentence, if any.</summary>
    public static InformExtension? Containing(SupervisorModule s, ParseNode? sentence)
    {
        var W = Node.GetText(sentence);
        SourceFile? from = null;
        if (Wordings.Nonempty(W)) from = s.Words.Lexer.FileOfOrigin(Wordings.FirstWn(W));
        return CorrespondingTo(from);
    }

    // ------------------------------------------------------------------------
    // Miscellaneous

    public static void Write(FoundationModule f, TextStream? OUT, InformExtension? E)
    {
        if (E is null) f.WriteTo(OUT, "none");
        else f.WriteTo(OUT, "%X", E.AsCopy.Edition.Work);
    }

    public static void WriteNameToFile(InformExtension E, TextStream? OUT) =>
        E.AsCopy.Supervisor.Foundation.WriteTo(OUT, "%S", E.AsCopy.Edition.Work.RawTitle);

    public static void WriteAuthorToFile(InformExtension E, TextStream? OUT) =>
        E.AsCopy.Supervisor.Foundation.WriteTo(OUT, "%S", E.AsCopy.Edition.Work.RawAuthorName);

    /// <summary>Sets the rubric, the double-quoted matter just below the "begins here" line.</summary>
    public static void SetRubric(InformExtension? E, TextStream? text)
    {
        if (E is null) InternalErrorException.Raise("no extension", "inbuild/supervisor-module/Chapter 5/Extension Services.w", 1030);
        var s = E!.AsCopy.Supervisor;
        E.RubricAsLexed = Str.Duplicate(text);
        s.Foundation.LogIf(s.ExtensionsCensusDA, "Extension rubric: %S\n", E.RubricAsLexed);
    }

    public static TextStream? GetRubric(InformExtension? E) => E?.RubricAsLexed;

    /// <summary>Sets the optional extra credit line, acknowledging sources, collaborators and so on.</summary>
    public static void SetExtraCredit(InformExtension? E, TextStream? text)
    {
        if (E is null) InternalErrorException.Raise("no extension", "inbuild/supervisor-module/Chapter 5/Extension Services.w", 1045);
        var s = E!.AsCopy.Supervisor;
        E.ExtraCreditAsLexed = Str.Duplicate(text);
        s.Foundation.LogIf(s.ExtensionsCensusDA, "Extension extra credit: %S\n", E.ExtraCreditAsLexed);
    }

    /// <summary>The use option "authorial modesty", found in this extension.</summary>
    public static void SetAuthorialModesty(InformExtension? E)
    {
        if (E is null) InternalErrorException.Raise("no extension", "inbuild/supervisor-module/Chapter 5/Extension Services.w", 1058);
        E!.AuthorialModesty = true;
    }

    /// <summary>The use option "authorial modesty", found in the main source text.</summary>
    public static void SetGeneralAuthorialModesty(SupervisorModule s) => s.GeneralAuthorialModesty = true;

    /// <summary>Sets where a project's syntax tree Included this extension.</summary>
    public static void SetInclusionSentence(InformExtension E, ParseNode? N) => E.InclusionSentence = N;

    public static ParseNode? GetInclusionSentence(InformExtension? E) => E?.InclusionSentence;

    /// <summary>Whether this is the Standard Rules or Basic Inform.</summary>
    public static bool IsStandard(InformExtension? E) => E is not null && E.Standard;

    /// <summary>Finds an extension by name: used only to locate the standard extensions.</summary>
    public static InformExtension? FindByName(SupervisorModule s, TextStream? name, TextStream? author,
        List<InbuildNest> nestList, InbuildRequirement? req)
    {
        req ??= Requirements.AnyVersionOf(Works.New(s.ExtensionBundleGenre, name, author));
        var R = Nests.SearchForBest(s, req, nestList);
        if (R is null) return null;
        return ExtensionBundleManager.FromCopy(R.Copy);
    }

    // ------------------------------------------------------------------------
    // Version requirements

    /// <summary>
    /// Requires the extension to satisfy a version requirement. If incompatible
    /// requirements are placed on it, the range becomes empty and stays that way.
    /// </summary>
    public static void MustSatisfy(InformExtension E, InbuildRequirement req)
    {
        if (E.MustSatisfyRequirement is null) E.MustSatisfyRequirement = req;
        else VersionNumberRanges.IntersectRange(E.MustSatisfyRequirement.VersionRange, req.VersionRange);
    }

    /// <summary>Whether the extension still meets the requirements placed on it.</summary>
    public static bool Satisfies(InformExtension? E)
    {
        if (E is null) return false;
        return Requirements.Meets(E.AsCopy.Edition, E.MustSatisfyRequirement);
    }

    // ------------------------------------------------------------------------
    // File hierarchy tidying

    public static bool RenameDirectory(SupervisorModule s, Pathname P, TextStream newName)
    {
        var f = s.Foundation;
        var task = Str.New();
        f.WriteTo(task, "(Changing directory name '%p' to '%S')\n", P, newName);
        var rv = Directories.Rename(s.Foundation, P, newName);
        if (rv) f.WriteTo(f.StdOut, "%S", task);
        return rv;
    }

    public static bool RenameFile(SupervisorModule s, Filename F, TextStream newName)
    {
        var f = s.Foundation;
        var task = Str.New();
        f.WriteTo(task, "(Changing file name '%f' to '%S')\n", F, newName);
        var rv = Filenames.Rename(s.Foundation, F, newName);
        if (rv) f.WriteTo(f.StdOut, "%S", task);
        return rv;
    }

    // ------------------------------------------------------------------------
    // Modernisation

    public static bool Modernise(InformExtension E, TextStream? OUT)
    {
        var s = E.AsCopy.Supervisor;
        if (E.AsCopy.Edition.Work.Genre == s.ExtensionBundleGenre)
        {
            s.Foundation.WriteTo(OUT, "already in directory format\n");
            return true;
        }
        ExtensionConverter.Go(E, OUT);
        return true;
    }
}
