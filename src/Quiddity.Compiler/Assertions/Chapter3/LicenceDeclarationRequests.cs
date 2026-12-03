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
    private int LicenceSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("licence_sentence_subject_NTMC");

    private int LicenceDetailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("licence_detail_NTMC");

    private int LicenceSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("licence_sentence_object_NTMC");
}

public static partial class LicenceDeclaration
{
    public static int LicenceSMF(CompilerModule cm, int task, ParseNode? V, ref Wording NPs) =>
        throw Seam.NotPorted("LicenceDeclaration__licence_SMF");

    public static void Set(CompilerModule cm, int extension, int detail, TextStream? val, int wn) =>
        throw Seam.NotPorted("LicenceDeclaration__set");

    public static void CheckLicences(CompilerModule cm) =>
        throw Seam.NotPorted("LicenceDeclaration__check_licences");

    public static int AnythingToDeclare(CompilerModule cm) =>
        throw Seam.NotPorted("LicenceDeclaration__anything_to_declare");

    public static int ToBeDeclared(CompilerModule cm, InbuildLicence? L) =>
        throw Seam.NotPorted("LicenceDeclaration__to_be_declared");

    public static void Describe(CompilerModule cm, TextStream? OUT, int format, int briefer) =>
        throw Seam.NotPorted("LicenceDeclaration__describe");

    public static void Link(CompilerModule cm, TextStream? OUT, TextStream? URL, int format) =>
        throw Seam.NotPorted("LicenceDeclaration__link");
}
