// Ported from Inform 7, assertions module: Chapter 3/Licence Declaration Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int LicenceLicencedetail = 1; // LICENCE_LICENCEDETAIL
    public const int CopyrightLicencedetail = 2; // COPYRIGHT_LICENCEDETAIL
    public const int UrlLicencedetail = 3; // URL_LICENCEDETAIL
    public const int RightsLicencedetail = 4; // RIGHTS_LICENCEDETAIL
    public const int I6TextLicensesformat = 1; // I6_TEXT_LICENSESFORMAT
    public const int PlainLicensesformat = 2; // PLAIN_LICENSESFORMAT
    public const int HtmlLicensesformat = 3; // HTML_LICENSESFORMAT
    public const int NoDefinedLicencedetailValues = 4; // NO_DEFINED_LICENCEDETAIL_VALUES
    public const int NoDefinedLicensesformatValues = 3; // NO_DEFINED_LICENSESFORMAT_VALUES
}

public sealed partial class AssertionsNonterminals
{
    private const string LicenceW = "inform7/assertions-module/Chapter 3/Licence Declaration Requests.w";

    private int LicenceSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[2]; break;
            case 1: x = r[1]; break;
            case 2: x = -r[2]; break;
            case 3: x = -r[1]; break;
            case 4:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_LicenceDetailUnknown", LicenceW, 35),
                    "sets an unknown licencing detail",
                    "and should declare 'licence', 'copyright', 'origin URL' or 'rights history'.");
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LicenceDetailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.LicenceLicencedetail; break;
            case 1: x = AssertionsModule.CopyrightLicencedetail; break;
            case 2: x = AssertionsModule.UrlLicencedetail; break;
            case 3: x = AssertionsModule.RightsLicencedetail; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LicenceSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_LicenceUnquoted", LicenceW, 42),
                    "should give its value in double-quotes",
                    "as in the sentence " +
                    "'The licence for this extension is \"CC-BY-4.0\".'");
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class LicenceDeclaration
{
    private const string SourceFile = "inform7/assertions-module/Chapter 3/Licence Declaration Requests.w";

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static int LicenceSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var nts = cm.Assertions.Nonterminals;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(nts.LicenceSentenceSubject, SW) != 0)
                {
                    var detail = cm.Words.Nonterminals.MostRecentResult;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, OW);
                    V.Next!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    if (detail != 0 && cm.Words.Preform.ParseNtAgainstWordRange(nts.LicenceSentenceObject, OW) != 0)
                    {
                        cm.Words.Word.Dequote(Wordings.FirstWn(OW));
                        var text = cm.Words.Lexer.WordText(Wordings.FirstWn(OW));
                        var val = Str.New();
                        cm.Foundation.WriteTo(val, "%w", text);
                        if (detail > 0)
                            Set(cm, 1, detail, val, Wordings.FirstWn(OW));
                        else
                            Set(cm, 0, -detail, val, Wordings.FirstWn(OW));
                    }
                    return 1;
                }
                break;
        }
        return 0;
    }

    /// <summary>
    /// Find appropriate licence to adjust: null where upstream returns from
    /// <c>LicenceDeclaration::set</c>, having issued a problem.
    /// </summary>
    private static InbuildLicence? FindLicence(CompilerModule cm, int extension, int wn)
    {
        InbuildLicence? L;
        var from = cm.Words.Lexer.FileOfOrigin(wn);
        var E = Quiddity.Supervisor.Extensions.CorrespondingTo(from);
        if (extension != 0)
        {
            if (E is not null) L = E.AsCopy.Licence;
            else
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_ExtensionLicenceOutsideExtensions", 204),
                    "tries to set the licence for an extension but the main source text",
                    "which is not allowed - an extension's licence must be set in the " +
                    "extension itself.");
                return null;
            }
        }
        else
        {
            L = Task.Project(cm)!.AsCopy.Licence;
            if (E is not null)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_ProjectLicenceOutsideProject", 214),
                    "tries to set the licence for a project in an extension",
                    "which is not allowed - a project's licence must be set in the " +
                    "main source text.");
                return null;
            }
        }
        if (L is null) InternalErrorException.Raise("no licence", "inform7/assertions-module/Chapter 3/Licence Declaration Requests.w", 221);
        L!.DiscussedInSource = true;
        return L;
    }

    public static void Set(CompilerModule cm, int extension, int detail, TextStream? val, int wn)
    {
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        switch (detail)
        {
            case AssertionsModule.LicenceLicencedetail:
                {
                    OpenSourceLicence? osl = null;
                    InbuildLicence? L;
                    if (Str.Eq(val, Str.Literal("Unspecified")))
                    {
                        L = FindLicence(cm, extension, wn);
                        if (L is null) return;
                        Licences.SetLicence(L, osl);
                        return;
                    }
                    osl = cm.Foundation.LicenceData.FromSpdxId(val);
                    if (osl is null)
                    {
                        StandardProblems.SentenceProblem(pm, tree, P("PM_NoSuchLicence", 91),
                            "gives a licence unknown to Inform",
                            "and must be one of those in the SPDX standard catalogue " +
                            "of licence IDs, like '\"CC-BY-4.0\"'. (See spdx.org.)");
                        return;
                    }
                    if (osl.Deprecated)
                    {
                        StandardProblems.SentenceProblem(pm, tree, P("PM_DeprecatedLicence", 99),
                            "tries to use a licence which is now deprecated",
                            "according to the SPDX standard catalogue " +
                            "of licence IDs. (See spdx.org.)");
                        return;
                    }
                    L = FindLicence(cm, extension, wn);
                    if (L is null) return;
                    Licences.SetLicence(L, osl);
                    break;
                }
            case AssertionsModule.CopyrightLicencedetail:
                {
                    if (Str.Includes(val, Str.Literal("(c)")) || Str.Includes(val, Str.Literal("(C)")) ||
                        Str.Includes(val, Str.Literal("copyright")) || Str.Includes(val, Str.Literal("Copyright")) ||
                        Str.Includes(val, Str.Literal("COPYRIGHT")) ||
                        Str.IncludesCharacter(val, 0x00A9))
                    {
                        StandardProblems.SentenceProblem(pm, tree, P("PM_CopyrightSaysCopyright", 114),
                            "contains the word 'copyright' or a symbol or abbreviation " +
                            "to that effect",
                            "which it shouldn't, because Inform adds that automatically. " +
                            "So '\"Emily Short 2024\"' is allowed, but not '\"(c) Emily Short 2024\"'.");
                        return;
                    }
                    var mr = new MatchResults();
                    if (Regexp.Match(mr, val, "(%C%c*?) (%d%d%d%d)-(%d%d%d%d)"))
                    {
                        var owner = mr.Exp[0];
                        var date = Str.Atoi(mr.Exp[1], 0);
                        var rev = Str.Atoi(mr.Exp[2], 0);
                        if (date < 1971) { AntiquatedCopyright(cm); return; }
                        if (rev <= date)
                        {
                            StandardProblems.SentenceProblem(pm, tree, P("PM_BadRevisionDate", 162),
                                "has a revision date which is too early",
                                "since it should be later than the first copyright date.");
                            return;
                        }
                        var L = FindLicence(cm, extension, wn);
                        if (L is null) return;
                        Licences.SetOwner(L, owner);
                        L = FindLicence(cm, extension, wn);
                        if (L is null) return;
                        Licences.SetDate(L, date);
                        L = FindLicence(cm, extension, wn);
                        if (L is null) return;
                        Licences.SetRevisionDate(L, rev);
                    }
                    else if (Regexp.Match(mr, val, "(%C%c*?) (%d%d%d%d)"))
                    {
                        var owner = mr.Exp[0];
                        var date = Str.Atoi(mr.Exp[1], 0);
                        if (date < 1971) { AntiquatedCopyright(cm); return; }
                        var L = FindLicence(cm, extension, wn);
                        if (L is null) return;
                        Licences.SetOwner(L, owner);
                        L = FindLicence(cm, extension, wn);
                        if (L is null) return;
                        Licences.SetDate(L, date);
                    }
                    break;
                }
            case AssertionsModule.UrlLicencedetail:
                {
                    if (Str.BeginsWith(val, Str.Literal("http://")) ||
                        Str.BeginsWith(val, Str.Literal("https://")))
                    {
                        var L = FindLicence(cm, extension, wn);
                        if (L is null) return;
                        Licences.SetOriginURL(L, val);
                        return;
                    }
                    StandardProblems.SentenceProblem(pm, tree, P("PM_BadOriginURL", 144),
                        "tries to give an invalid origin URL",
                        "which must begin 'http://' or 'https://'.");
                    return;
                }
            case AssertionsModule.RightsLicencedetail:
                {
                    var L = FindLicence(cm, extension, wn);
                    if (L is null) return;
                    Licences.SetRightsHistory(L, val);
                    return;
                }
        }
    }

    private static void AntiquatedCopyright(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_EarlyCopyrightDate", 155),
            "has too early a copyright date",
            "which should be at least 1971.");

    public static void CheckLicences(CompilerModule cm)
    {
        var proj = Task.Project(cm)!;
        var L = proj.AsCopy.Licence;
        AutoFill(cm, L);
        if (L.Modified) Quiddity.Supervisor.Projects.UpdateMetadata(proj, true, Str.Literal("licence details changed"));
        foreach (var E in proj.ExtensionsIncluded)
        {
            L = E.AsCopy.Licence;
            if (L.Modified) AutoFill(cm, L);
            if (L.Modified) Quiddity.Supervisor.Extensions.UpdateMetadata(E, true, Str.Literal("licence details changed"));
        }
    }

    /// <summary>Auto-fill copyright year and author.</summary>
    private static void AutoFill(CompilerModule cm, InbuildLicence L)
    {
        if (L.CopyrightYear == 1970)
            Licences.SetDate(L, cm.Foundation.Time.Present.Year);
        if (Str.Eq(L.RightsOwner, Str.Literal("Unknown")))
            Licences.SetOwner(L, L.OnCopy.Edition.Work.AuthorName);
    }

    public static int AnythingToDeclare(CompilerModule cm)
    {
        var proj = Task.Project(cm)!;
        var L = proj.AsCopy.Licence;
        if (ToBeDeclared(cm, L) != 0) return 1;
        foreach (var E in proj.ExtensionsIncluded)
        {
            L = E.AsCopy.Licence;
            if (ToBeDeclared(cm, L) != 0) return 1;
        }
        return 0;
    }

    public static int ToBeDeclared(CompilerModule cm, InbuildLicence? L)
    {
        if (L!.ReadFromJson || L.DiscussedInSource)
        {
            if (Str.Eq(L.RightsHistory,
                Str.Literal("This extension is basic to Inform and requires no acknowledgement.")))
                return 0;
            return 1;
        }
        return 0;
    }

    public static void Describe(CompilerModule cm, TextStream? OUT, int format, int briefer)
    {
        var f = cm.Foundation;
        var proj = Task.Project(cm)!;
        var L = proj.AsCopy.Licence;
        TextStream? mention = null;
        bool licencesCited = false, includeMIT = false, includeMIT0 = false;

        void OpenParagraph()
        {
            if (format == AssertionsModule.HtmlLicensesformat) f.WriteTo(OUT, "<p>");
        }

        void CloseParagraph()
        {
            if (format == AssertionsModule.HtmlLicensesformat) f.WriteTo(OUT, "</p>");
            if (format == AssertionsModule.I6TextLicensesformat) f.WriteTo(OUT, "^");
            f.WriteTo(OUT, "\n");
        }

        void DescribeL()
        {
            TextStream? id = null;
            if (L.StandardLicence is not null) id = L.StandardLicence.SpdxId;
            if (Str.Eq(id, Str.Literal("MIT"))) includeMIT = true;
            if (Str.Eq(id, Str.Literal("MIT-0"))) includeMIT0 = true;
            if (Str.Eq(id, Str.Literal("Unlicense")) || Str.Eq(id, Str.Literal("CC0-1.0")))
            {
                f.WriteTo(OUT, "placed in the public domain by ");
            }
            else
            {
                f.WriteTo(OUT, "(c) ");
            }
            f.WriteTo(OUT, "%S %d", L.RightsOwner, L.CopyrightYear);
            if (L.RevisionYear >= L.CopyrightYear) f.WriteTo(OUT, "-%d", L.RevisionYear);
            if (L.StandardLicence is not null)
            {
                f.WriteTo(OUT, "%S under licence %S", mention, L.StandardLicence.SpdxId);
                licencesCited = true;
            }
            f.WriteTo(OUT, ".");
            if (Str.Len(L.RightsHistory) > 0) f.WriteTo(OUT, " %S", L.RightsHistory);
            if (Str.Len(L.OriginURL) > 0)
            {
                f.WriteTo(OUT, " See: ");
                Link(cm, OUT, L.OriginURL, format);
            }
        }

        if (format == AssertionsModule.HtmlLicensesformat)
        {
            f.WriteTo(OUT, "<html><body>\n");
            f.WriteTo(OUT, "<h1>Copyright notice</h1>\n");
        }
        if (L.ReadFromJson || L.DiscussedInSource)
        {
            OpenParagraph();
            f.WriteTo(OUT, "Story ");
            DescribeL();
            CloseParagraph();
        }
        foreach (var E in proj.ExtensionsIncluded)
        {
            L = E.AsCopy.Licence;
            if (L.ReadFromJson || L.DiscussedInSource)
            {
                if (briefer == 0 || !E.AuthorialModesty)
                {
                    OpenParagraph();
                    f.WriteTo(OUT, "%X v%v is ",
                        L.OnCopy.Edition.Work, L.OnCopy.Edition.Version);
                    mention = Str.Literal(", included");
                    DescribeL();
                    CloseParagraph();
                }
            }
        }
        if (licencesCited)
        {
            OpenParagraph();
            f.WriteTo(OUT, "For information about and links to full text of licences, see: ");
            Link(cm, OUT, Str.Literal("https://spdx.org/licenses/"), format);
            CloseParagraph();
        }
        if (format == AssertionsModule.HtmlLicensesformat)
        {
            if (includeMIT)
                TextFiles.WriteFileContents(f, OUT, cm.Html.InstalledFiles.Filename(InstalledFiles.MitLicenseIres));
            if (includeMIT0)
                TextFiles.WriteFileContents(f, OUT, cm.Html.InstalledFiles.Filename(InstalledFiles.Mit0LicenseIres));
        }
        if (format == AssertionsModule.HtmlLicensesformat) f.WriteTo(OUT, "</body></html>\n");
    }

    public static void Link(CompilerModule cm, TextStream? OUT, TextStream? URL, int format)
    {
        if (format == AssertionsModule.HtmlLicensesformat) cm.Foundation.WriteTo(OUT, "<a href=\"%S\">%S</a>", URL, URL);
        else cm.Foundation.WriteTo(OUT, "%S", URL);
    }
}
