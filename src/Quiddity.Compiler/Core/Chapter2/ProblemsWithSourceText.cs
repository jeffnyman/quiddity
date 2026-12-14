// Ported from Inform 7, core module: Chapter 2/Problems With Source Text.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Core;

public sealed partial class CoreModule
{
    public TextStream? NotifiedKitName; // notified_kit_name
    public TextStream? NotifiedArchitectureName; // notified_architecture_name
    public int GeneralKitNoticeIssued; // general_kit_notice_issued
    public int TriggerKitNotice; // trigger_kit_notice
}

public static partial class SourceProblems
{
    private const string Section = "Chapter 2/Problems With Source Text.w";

    private static Sigil P(string name, int line) => CoreSigil.P(name, Section, line);

    public static void IssueProblemsArising(CompilerModule cm, InbuildCopy? C)
    {
        if (C is null) return;
        var m = cm.Problems;
        var T = Task.SyntaxTree(cm);
        foreach (var CE in C.ErrorsReadingSourceText)
        {
            switch (CE.ErrorCategory)
            {
                case CopyErrors.OpenFailedCe:
                    Pb.QuoteStream(m, 1, Filenames.GetLeafname(CE.DetailsFile));
                    StandardProblems.HandmadeProblem(m, T, P("Untestable", 18));
                    Pb.IssueProblemSegment(m,
                        "I can't open the file '%1' of source text. %P" +
                        "If you are using the 'Source' subfolder of Materials to " +
                        "hold your source text, maybe your 'Contents.txt' has a " +
                        "typo in it?");
                    Pb.IssueProblemEnd(m);
                    break;
                case CopyErrors.TangleErrorCe:
                    CoreProblems.QuoteWork(cm, 1, CE.Copy!.Edition.Work);
                    Pb.QuoteStream(m, 2, CE.Details);
                    StandardProblems.HandmadeProblem(m, T, P("Untestable", 29));
                    Pb.IssueProblemSegment(m,
                        "The extension %1 has its source text written as a literate " +
                        "program, but that program is malformed. Specifically, %2.");
                    Pb.IssueProblemEnd(m);
                    break;
                case CopyErrors.ExtMiswordedCe:
                    CoreProblems.QuoteWork(cm, 1, CE.Copy!.FoundBy!.Work);
                    Pb.QuoteStream(m, 2, CE.Details);
                    StandardProblems.HandmadeProblem(m, T, P("PM_ExtMiswordedBeginsHere", 39));
                    Pb.IssueProblemSegment(m,
                        "The extension %1, which your source text makes use of, seems to be " +
                        "damaged or incorrect: its identifying opening line is wrong. " +
                        "Specifically, %2.");
                    Pb.IssueProblemEnd(m);
                    break;
                case CopyErrors.ExtBadDirnameCe:
                    CoreProblems.QuoteWork(cm, 1, CE.Copy!.FoundBy!.Work);
                    Pb.QuoteStream(m, 2, CE.Details);
                    StandardProblems.HandmadeProblem(m, T, P("Untestable", 49));
                    Pb.IssueProblemSegment(m,
                        "The extension %1, which your source text makes use of, is stored " +
                        "in a directory (which is fine), but does not follow the rules for " +
                        "what that directory is called (which is not fine). Specifically, %2.");
                    Pb.IssueProblemEnd(m);
                    break;
                case CopyErrors.ExtBadFilenameCe:
                    CoreProblems.QuoteWork(cm, 1, CE.Copy!.FoundBy!.Work);
                    Pb.QuoteStream(m, 2, CE.Details);
                    StandardProblems.HandmadeProblem(m, T, P("Untestable", 59));
                    Pb.IssueProblemSegment(m,
                        "The extension %1, which your source text makes use of, has the wrong " +
                        "filename for its source text. Specifically, %2.");
                    Pb.IssueProblemEnd(m);
                    break;
                case CopyErrors.ExtRaneousCe:
                    CoreProblems.QuoteWork(cm, 1, CE.Copy!.FoundBy!.Work);
                    Pb.QuoteStream(m, 2, CE.Details);
                    StandardProblems.HandmadeProblem(m, T, P("Untestable", 68));
                    Pb.IssueProblemSegment(m,
                        "The extension %1, which your source text makes use of, is stored " +
                        "in a directory (which is fine), but contains files or subdirectories " +
                        "which I don't recognise (which is not fine). Specifically, %2.");
                    Pb.IssueProblemEnd(m);
                    break;
                case CopyErrors.MetadataMalformedCe:
                case CopyErrors.MalformedLicenceCe:
                    if (CE.Copy!.FoundBy is not null)
                    {
                        CoreProblems.QuoteWork(cm, 1, CE.Copy.FoundBy.Work);
                        Pb.QuoteStream(m, 2, CE.Details);
                        QuoteGenre(cm, 3, CE);
                        StandardProblems.HandmadeProblem(m, T, P("Untestable", 81));
                        Pb.IssueProblemSegment(m,
                            "The %3 %1, which your source text makes use of, seems to have " +
                            "metadata problems. Specifically: %2.");
                        Pb.IssueProblemEnd(m);
                    }
                    else
                    {
                        CoreProblems.QuoteWork(cm, 1, CE.Copy.Edition.Work);
                        Pb.QuoteStream(m, 2, CE.Details);
                        QuoteGenre(cm, 3, CE);
                        StandardProblems.HandmadeProblem(m, T, P("Untestable", 90));
                        Pb.IssueProblemSegment(m,
                            "The %3 %1 seems to have metadata problems. Specifically: %2.");
                        Pb.IssueProblemEnd(m);
                    }
                    break;
                case CopyErrors.LanguageUnavailableCe:
                    CoreProblems.QuoteWork(cm, 1, CE.Copy!.Edition.Work);
                    Pb.QuoteStream(m, 2, CE.Details);
                    QuoteGenre(cm, 3, CE);
                    StandardProblems.HandmadeProblem(m, T, P("Untestable", 100));
                    Pb.IssueProblemSegment(m,
                        "The %3 %1 seems to need me to know about a non-English language, '%2'. " +
                        "I can't find any definition for this language.");
                    Pb.IssueProblemEnd(m);
                    break;
                case CopyErrors.LanguageDeficientCe:
                    CoreProblems.QuoteWork(cm, 1, CE.Copy!.Edition.Work);
                    Pb.QuoteStream(m, 2, CE.Details);
                    QuoteGenre(cm, 3, CE);
                    StandardProblems.HandmadeProblem(m, T, P("Untestable", 110));
                    Pb.IssueProblemSegment(m,
                        "The %3 %1 seems to need me to work with a non-English language, but '%2'.");
                    Pb.IssueProblemEnd(m);
                    break;
                case CopyErrors.ExtTitleTooLongCe:
                    {
                        var max = ExtensionServices.MaxExtensionTitleLength;
                        var overage = CE.DetailsN - ExtensionServices.MaxExtensionTitleLength;
                        CoreProblems.QuoteWork(cm, 1, CE.Copy!.FoundBy!.Work);
                        Pb.QuoteNumber(m, 2, max);
                        Pb.QuoteNumber(m, 3, overage);
                        StandardProblems.HandmadeProblem(m, T, P("PM_ExtTitleTooLong", 121));
                        Pb.IssueProblemSegment(m,
                            "The extension %1, which your source text makes use of, has a " +
                            "title which is too long, exceeding the maximum allowed " +
                            "(%2 characters) by %3.");
                        Pb.IssueProblemEnd(m);
                        break;
                    }
                case CopyErrors.ExtAuthorTooLongCe:
                    {
                        var max = ExtensionServices.MaxExtensionAuthorLength;
                        var overage = CE.DetailsN - ExtensionServices.MaxExtensionAuthorLength;
                        CoreProblems.QuoteWork(cm, 1, CE.Copy!.FoundBy!.Work);
                        Pb.QuoteNumber(m, 2, max);
                        Pb.QuoteNumber(m, 3, overage);
                        StandardProblems.HandmadeProblem(m, T, P("PM_ExtAuthorTooLong", 135));
                        Pb.IssueProblemSegment(m,
                            "The extension %1, which your source text makes use of, has an " +
                            "author name which is too long, exceeding the maximum allowed " +
                            "(%2 characters) by %3.");
                        Pb.IssueProblemEnd(m);
                        break;
                    }
                case CopyErrors.LexerCe:
                    IssueLexerProblem(cm, CE);
                    break;
                case CopyErrors.SyntaxCe:
                    IssueSyntaxProblem(cm, C, CE);
                    break;
                default:
                    InternalErrorException.Raise("an unknown error occurred", "inform7/core-module/Chapter 2/Problems With Source Text.w", 595);
                    break;
            }
        }
        foreach (var CE in C.Warnings)
        {
            switch (CE.ErrorCategory)
            {
                case CopyErrors.ProjectExtraneousCe:
                    Pb.QuoteStream(m, 1, CE.Details);
                    StandardProblems.HandmadeWarning(m, T, P("Untestable", 602));
                    Pb.IssueProblemSegment(m,
                        "This project contains some unexpected files or directories. Specifically, %1.");
                    Pb.IssueWarningEnd(m);
                    break;
            }
        }
        C.Warnings.Clear();
    }

    private static void IssueLexerProblem(CompilerModule cm, CopyError CE)
    {
        var m = cm.Problems;
        var T = Task.SyntaxTree(cm);
        switch (CE.ErrorSubcategory)
        {
            case Lexer.StringTooLongLexerError:
                StandardProblems.LexicalProblem(m, T, P("PM_TooMuchQuotedText", 146),
                    "Too much text in quotation marks", WordOf(CE),
                    "...\" The maximum length is very high, so this is more " +
                    "likely to be because a close quotation mark was " +
                    "forgotten.");
                break;
            case Lexer.WordTooLongLexerError:
                StandardProblems.LexicalProblem(m, T, P("PM_WordTooLong", 153),
                    "Word too long", WordOf(CE),
                    "(Individual words of unquoted text can run up to " +
                    "128 letters long, which ought to be plenty. The longest " +
                    "recognised place name in the English speaking world is " +
                    "a hill in New Zealand called Taumatawhakatang-" +
                    "ihangakoauauot-amateaturipukaka-pikimaunga-" +
                    "horonuku-pokaiwhenuak-itanatahu. (You say tomato, " +
                    "I say taumatawhakatang-...) The longest word found in a " +
                    "classic novel is bababadalgharaghtakamminarronnkonnbronntonn" +
                    "erronntuonnthunntrovarrhounawnskawntoohoohoordenenthurnuk, " +
                    "creation's thunderclap from Finnegan's Wake. And both of those " +
                    "words are fine.)");
                break;
            case Lexer.I6TooLongLexerError:
                StandardProblems.LexicalProblem(m, T, P("Untestable", 168),
                    "Verbatim Inform 6 extract too long", WordOf(CE),
                    "... -). The maximum length is quite high, so this " +
                    "may be because a '-)' was forgotten. Still, if " +
                    "you do need to paste a huge I6 program in, try " +
                    "using several verbatim inclusions in a row.");
                break;
            case Lexer.StringNeverEndsLexerError:
                StandardProblems.LexicalProblemS(m, T, P("PM_UnendingQuote", 176),
                    "Some source text ended in the middle of quoted text",
                    CE.Details,
                    "This probably means that a quotation mark is missing " +
                    "somewhere. If you are using Inform with syntax colouring, " +
                    "look for where the quoted-text colour starts. (Sometimes " +
                    "this problem turns up because a piece of quoted text contains " +
                    "a text substitution in square brackets which in turn contains " +
                    "another piece of quoted text - this is not allowed, and causes " +
                    "me to lose track.)");
                break;
            case Lexer.CommentNeverEndsLexerError:
                StandardProblems.LexicalProblemS(m, T, P("PM_UnendingComment", 188),
                    "Some source text ended in the middle of a comment",
                    CE.Details,
                    "This probably means that a ']' is missing somewhere. " +
                    "(If you are using Inform with syntax colouring, look for " +
                    "where the comment colour starts.) Inform's convention on " +
                    "'nested comments' is that each '[' in a comment must be " +
                    "matched by a corresponding ']': so for instance '[This " +
                    "[even nested like so] acts as a comment]' is a single " +
                    "comment - the first ']' character matches the second '[' " +
                    "and so doesn't end the comment: only the second ']' ends " +
                    "the comment.");
                break;
            case Lexer.I6NeverEndsLexerError:
                StandardProblems.LexicalProblemS(m, T, P("PM_UnendingI6", 202),
                    "Some source text ended in the middle of a verbatim passage " +
                    "of Inform 6 code",
                    CE.Details,
                    "This probably means that a '-)' is missing.");
                break;
            default:
                InternalErrorException.Raise("unknown lexer error", "inform7/core-module/Chapter 2/Problems With Source Text.w", 209);
                break;
        }
    }

    private static string? WordOf(CopyError CE) => CE.DetailsWord.IsNull ? null : CE.DetailsWord.ToString();

    private static ParseNode? Unparsed(CompilerModule cm, Wording W) => Diagrams.NewUnparsedNoun(cm.Linguistics, W);

    private static void IssueSyntaxProblem(CompilerModule cm, InbuildCopy C, CopyError CE)
    {
        var m = cm.Problems;
        var T = Task.SyntaxTree(cm);
        switch (CE.ErrorSubcategory)
        {
            case Sentences.UnexpectedSemicolonSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                StandardProblems.HandmadeProblem(m, T, P("PM_UnexpectedSemicolon", 216));
                Pb.IssueProblemSegment(m,
                    "The text %1 is followed by a semicolon ';', which only makes " +
                    "sense to me inside a rule or phrase (where there's a heading, " +
                    "then a colon, then a list of instructions divided by semicolons). " +
                    "Perhaps you want a full stop '.' instead?");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.ParaEndsInColonSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                StandardProblems.HandmadeProblem(m, T, P("PM_ParaEndsInColon", 226));
                Pb.IssueProblemSegment(m,
                    "The text %1 seems to end a paragraph with a colon. (Rule declarations " +
                    "can end a sentence with a colon, so maybe there's accidentally a " +
                    "skipped line here?)");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.SentenceEndsInColonSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                StandardProblems.HandmadeProblem(m, T, P("PM_SentenceEndsInColon", 235));
                Pb.IssueProblemSegment(m,
                    "The text %1 seems to have a colon followed by a full stop, which is " +
                    "punctuation I don't understand.");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.SentenceEndsInSemicolonSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                StandardProblems.HandmadeProblem(m, T, P("PM_SentenceEndsInSemicolon", 243));
                Pb.IssueProblemSegment(m,
                    "The text %1 seems to have a semicolon followed by a full stop, which is " +
                    "punctuation I don't understand.");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.SemicolonAfterColonSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                StandardProblems.HandmadeProblem(m, T, P("PM_SemicolonAfterColon", 251));
                Pb.IssueProblemSegment(m,
                    "The text %1 seems to have a semicolon following a colon, which is " +
                    "punctuation I don't understand.");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.SemicolonAfterStopSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                StandardProblems.HandmadeProblem(m, T, P("PM_SemicolonAfterStop", 259));
                Pb.IssueProblemSegment(m,
                    "The text %1 seems to have a semicolon following a full stop, which is " +
                    "punctuation I don't understand.");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.HeadingOverLineSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                Pb.QuoteSource(m, 2, Unparsed(cm, Wordings.UpTo(CE.DetailsW, CE.DetailsN - 1)));
                Pb.QuoteSource(m, 3, Unparsed(cm, Wordings.From(CE.DetailsW, CE.DetailsN)));
                StandardProblems.HandmadeProblem(m, T, P("PM_HeadingOverLine", 269));
                Pb.IssueProblemSegment(m,
                    "The text %1 seems to be a heading, but contains a " +
                    "line break, which is not allowed: so I am reading it " +
                    "as just %2 and ignoring the continuation %3. The rule " +
                    "is that a heading must be a single line which is the " +
                    "only sentence in its paragraph, so there must be a " +
                    "skipped line above and below.");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.HeadingStopsBeforeEndOfLineSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                Pb.QuoteSource(m, 2,
                    Unparsed(cm, Wordings.New(Wordings.LastWn(CE.DetailsW) + 1, CE.DetailsN - 1)));
                StandardProblems.HandmadeProblem(m, T, P("PM_HeadingStopsBeforeEndOfLine", 283));
                Pb.IssueProblemSegment(m,
                    "The text %1 seems to be a heading, but does not occupy " +
                    "the whole of its line of source text, which continues %2. " +
                    "The rule is that a heading must occupy a whole single line " +
                    "which is the only sentence in its paragraph, so there " +
                    "must be a skipped line above and below. %P" +
                    "A heading must not contain a colon ':' or any full stop " +
                    "characters '.', even if they occur in an ellipsis '...' or a " +
                    "number '2.3.13'. (I mention that because sometimes this problem " +
                    "arises when a decimal point is misread as a full stop.)");
                Pb.IssueProblemEnd(m);
                break;

            case Sentences.ExtNoBeginsHereSynerror:
                CoreStandardProblems.ExtensionProblem(cm, P("PM_ExtNoBeginsHere", 298),
                    Extensions.FromCopy(C), "has no 'begins here' sentence");
                break;
            case Sentences.ExtNoEndsHereSynerror:
                CoreStandardProblems.ExtensionProblem(cm, P("PM_ExtNoEndsHere", 303),
                    Extensions.FromCopy(C), "has no 'ends here' sentence");
                break;
            case Sentences.ExtSpuriouslyContinuesSynerror:
                CoreStandardProblems.ExtensionProblem(cm, P("PM_ExtSpuriouslyContinues", 308),
                    Extensions.FromCopy(C), "continues after the 'ends here' sentence");
                break;
            case CopyErrors.ExtMultipleEndsHereSynerror:
                CoreStandardProblems.ExtensionProblem(cm, P("PM_ExtMultipleEndsHere", 313),
                    Extensions.FromCopy(C), "has more than one 'ends here' sentence");
                break;
            case CopyErrors.ExtMultipleBeginsHereSynerror:
                CoreStandardProblems.ExtensionProblem(cm, P("PM_ExtMultipleBeginsHere", 318),
                    Extensions.FromCopy(C), "has more than one 'begins here' sentence");
                break;
            case CopyErrors.ExtBeginsAfterEndsHereSynerror:
                CoreStandardProblems.ExtensionProblem(cm, P("PM_ExtBeginsAfterEndsHere", 323),
                    Extensions.FromCopy(C), "has a further 'begins here' after an 'ends here'");
                break;
            case CopyErrors.ExtEndsWithoutBeginsSynerror:
                CoreStandardProblems.ExtensionProblem(cm, P("BelievedImpossible", 328),
                    Extensions.FromCopy(C), "has an 'ends here' with nothing having begun");
                break;
            case CopyErrors.BadTitleSentenceSynerror:
                cm.Syntax.CurrentSentence = null;
                StandardProblems.UnlocatedProblem(m, T, P("PM_BadTitleSentence", 335),
                    "The opening bibliographic sentence can only be a title in " +
                    "double-quotes, possibly followed with 'by' and the name of " +
                    "the author, without using any punctuation.");
                break;
            case CopyErrors.UnknownLanguageElementSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                StandardProblems.SentenceProblem(m, T, P("PM_UnknownLanguageElement", 343),
                    "this heading contains a stipulation about the current " +
                    "Inform language definition which I can't understand",
                    "and should be something like '(for Glulx external files " +
                    "language element only)'.");
                break;
            case CopyErrors.UnknownVirtualMachineSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                StandardProblems.SentenceProblem(m, T, P("PM_UnknownVirtualMachine", 352),
                    "this heading contains a stipulation about the Setting " +
                    "for story file format which I can't understand",
                    "and should be something like '(for Z-machine version 5 " +
                    "or 8 only)' or '(for Glulx only)'.");
                break;
            case CopyErrors.UseElementWithdrawnSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                StandardProblems.SentenceProblem(m, T, P("PM_UseElementWithdrawn", 361),
                    "the ability to activate or deactivate compiler elements " +
                    "in source text has been withdrawn",
                    "in favour of a new system with Inform kits.");
                break;
            case CopyErrors.IncludeExtQuotedSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                StandardProblems.SentenceProblem(m, T, P("PM_IncludeExtQuoted", 369),
                    "the name of an included extension should be given without double " +
                    "quotes in an Include sentence",
                    "so for instance 'Include Oh My God by Janice Bing.' rather than " +
                    "'Include \"Oh My God\" by Janice Bing.')");
                break;
            case CopyErrors.BogusExtensionSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(m, T, P("PM_BogusExtension", 378));
                Pb.IssueProblemSegment(m, "I can't find the extension requested by: %1.");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.ExtVersionTooLowSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteStream(m, 2, CE.Details);
                StandardProblems.HandmadeProblem(m, T, P("PM_ExtVersionTooLow", 387));
                Pb.IssueProblemSegment(m,
                    "I can't find the right version of the extension requested by %1 - " +
                    "I can only find %2.");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.ExtVersionMalformedSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                StandardProblems.SentenceProblem(m, T, P("PM_ExtVersionMalformed", 396),
                    "a version number must have the form N/DDDDDD",
                    "as in the example '2/040426' for release 2 made on 26 April 2004. " +
                    "(The DDDDDD part is optional, so '3' is a legal version number too. " +
                    "N must be between 1 and 999: in particular, there is no version 0.)");
                break;
            case CopyErrors.ExtInadequateVMSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteStream(m, 2, CE.Details);
                StandardProblems.HandmadeProblem(m, T, P("PM_ExtInadequateVM", 406));
                Pb.IssueProblemSegment(m,
                    "You wrote %1: but my copy of that extension stipulates that it " +
                    "is '%2'. That means it can only be used with certain of " +
                    "the possible compiled story file formats, and at the " +
                    "moment, we don't fit the requirements. (You can change " +
                    "the format used for this project on the Settings panel.)");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.ExtMisidentifiedEndsSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                CoreProblems.QuoteExtension(cm, 1, Extensions.FromCopy(C));
                Pb.QuoteWording(m, 2, CE.DetailsW);
                StandardProblems.HandmadeProblem(m, T, P("PM_ExtMisidentifiedEnds", 419));
                Pb.IssueProblemSegment(m,
                    "The extension %1, which your source text makes use of, seems to be " +
                    "malformed: its 'begins here' sentence correctly identifies it, but " +
                    "then the 'ends here' sentence calls it '%2' instead. (They need " +
                    "to be a matching pair except that the end does not name the " +
                    "author: for instance, 'Hocus Pocus by Jan Ackerman begins here.' " +
                    "would match with 'Hocus Pocus ends here.')");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.HeadingInPlaceOfUnincludedSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteExtensionId(cm, 2, CE.DetailsWork);
                StandardProblems.HandmadeProblem(m, T, P("PM_HeadingInPlaceOfUnincluded", 434));
                Pb.IssueProblemSegment(m,
                    "In the sentence %1, it looks as if you intend to replace a section " +
                    "of source text from the extension '%2', but no extension of that " +
                    "name has been included - so it is not possible to replace any of its " +
                    "headings.");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.UnequalHeadingInPlaceOfSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                StandardProblems.SentenceProblem(m, T, P("PM_UnequalHeadingInPlaceOf", 445),
                    "these headings are not of the same level",
                    "so it is not possible to make the replacement. (Level here means " +
                    "being a Volume, Book, Part, Chapter or Section: for instance, " +
                    "only a Chapter heading can be used 'in place of' a Chapter.)");
                break;
            case CopyErrors.HeadingInPlaceOfSubordinateSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteExtensionId(cm, 2, CE.DetailsWork);
                Pb.QuoteSource(m, 3, CE.DetailsNode2);
                CoreProblems.QuoteExtensionId(cm, 4, CE.DetailsWork2);
                StandardProblems.HandmadeProblem(m, T, P("PM_HeadingInPlaceOfSubordinate", 457));
                Pb.IssueProblemSegment(m,
                    "In the sentence %1, it looks as if you intend to replace a section " +
                    "of source text from the extension '%2', but that doesn't really make " +
                    "sense because this new piece of source text is part of a superior " +
                    "heading ('%3') which is already being replaced spliced into '%4'.");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.HeadingInPlaceOfUnknownSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteExtensionId(cm, 2, CE.DetailsWork);
                Pb.QuoteWording(m, 3, CE.DetailsW);
                Pb.QuoteStream(m, 4, CE.Details);
                StandardProblems.HandmadeProblem(m, T, P("PM_HeadingInPlaceOfUnknown", 471));
                Pb.IssueProblemSegment(m,
                    "In the sentence %1, it looks as if you intend to replace a section " +
                    "of source text from the extension '%2', but that extension does " +
                    "not seem to have any heading called '%3'. (The version I loaded " +
                    "was %4.)");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.UnavailableLOSSynerror:
                cm.Syntax.CurrentSentence = null;
                Pb.QuoteStream(m, 1, CE.Details);
                StandardProblems.HandmadeProblem(m, T, P("...", 482));
                Pb.IssueProblemSegment(m,
                    "The project says that its syntax is written in a language " +
                    "other than English (specifically, %1), but the language bundle " +
                    "for that language does not provide a file of Preform definitions.");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.DialogueOnSectionsOnlySynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(m, T, P("PM_DialogueOnSectionsOnly", 493));
                Pb.IssueProblemSegment(m,
                    "In the heading %1, you've marked for '(dialogue)', but only " +
                    "Sections can be so marked - not Chapters, Books, and so on.");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.UnexpectedDialogueSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                StandardProblems.HandmadeProblem(m, T, P("PM_UnexpectedDialogue", 502));
                Pb.IssueProblemSegment(m,
                    "The text %1 appears under a section heading marked as dialogue, " +
                    "so it needs to be either a cue in brackets '(like this.)', or " +
                    "else a line of dialogue 'Speaker: \"Something to say!\"'. It " +
                    "doesn't seem to be either of those.");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.UnquotedDialogueSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                StandardProblems.HandmadeProblem(m, T, P("PM_UnquotedDialogue", 513));
                Pb.IssueProblemSegment(m,
                    "The text %1 appears to be a line of dialogue, but after the " +
                    "colon ':' there should only be a single double-quoted text.");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.EmptyDialogueClauseSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                StandardProblems.HandmadeProblem(m, T, P("PM_EmptyDialogueClause", 522));
                Pb.IssueProblemSegment(m,
                    "The text %1 appears to be a bracketed clause to do with " +
                    "dialogue, but the punctuation looks wrong because it includes " +
                    "an empty part.");
                Pb.IssueProblemEnd(m);
                break;
            case Sentences.MisbracketedDialogueClauseSynerror:
                Pb.QuoteSource(m, 1, Unparsed(cm, CE.DetailsW));
                StandardProblems.HandmadeProblem(m, T, P("PM_MisbracketedDialogueClause", 532));
                Pb.IssueProblemSegment(m,
                    "The text %1 appears to be a bracketed clause to do with " +
                    "dialogue, but the punctuation looks wrong because it uses " +
                    "brackets '(' and ')' in a way which doesn't match. There " +
                    "should be just one outer pair of brackets, and inside they " +
                    "can only be used to clarify clauses, if necessary.");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.MissingSourceFileSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteStream(m, 2, CE.Details);
                StandardProblems.HandmadeProblem(m, T, P("...", 545));
                Pb.IssueProblemSegment(m,
                    "I can't find the source file holding the content of the heading %1 - " +
                    "it should be '%2' in the 'Source' subdirectory of the materials " +
                    "for this project.");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.HeadingWithFileNonemptySynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteStream(m, 2, CE.Details);
                Pb.QuoteSource(m, 3, cm.Syntax.CurrentSentence!.Down);
                StandardProblems.HandmadeProblem(m, T, P("...", 557));
                Pb.IssueProblemSegment(m,
                    "The heading %1 should refer only to the contents of the file " +
                    "'%2' (in the 'Source' subdirectory of the materials for this " +
                    "project) but in fact goes on to contain other material too. " +
                    "That other material (see %3) needs to be put under a new " +
                    "heading of equal or greater priority (or else moved to the file).");
                Pb.IssueProblemEnd(m);
                break;
            case CopyErrors.MisheadedSourceFileSynerror:
                {
                    cm.Syntax.CurrentSentence = CE.DetailsNode;
                    Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                    Pb.QuoteStream(m, 2, CE.Details);
                    var h = cm.Supervisor.EmbodyingHeading.Get(cm.Syntax.CurrentSentence);
                    if (h is not null) Pb.QuoteWording(m, 3, h.HeadingText);
                    StandardProblems.HandmadeProblem(m, T, P("...", 572));
                    Pb.IssueProblemSegment(m,
                        "The heading %1 says that its contents are in the file " +
                        "'%2' (in the 'Source' subdirectory of the materials for this " +
                        "project). If so, then that file needs to start with a matching " +
                        "opening line, giving the same heading name '%3'; and it doesn't.");
                    Pb.IssueProblemEnd(m);
                    break;
                }
            case CopyErrors.HeadingTooGreatSynerror:
                cm.Syntax.CurrentSentence = CE.DetailsNode;
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(m, T, P("...", 583));
                Pb.IssueProblemSegment(m,
                    "The heading %1 is too high a level to appear in this source " +
                    "file. For example, if a source file contains the contents of " +
                    "a Chapter, then it cannot contain a Book heading - " +
                    "a Chapter can be part of a Book, but not vice versa.");
                Pb.IssueProblemEnd(m);
                break;
            default:
                InternalErrorException.Raise("unknown syntax error", "inform7/core-module/Chapter 2/Problems With Source Text.w", 592);
                break;
        }
    }

    public static void QuoteGenre(CompilerModule cm, int N, CopyError? CE)
    {
        var name = CE!.Copy!.Edition.Work.Genre!.GenreName;
        if (Str.Eq(name, Str.Literal("projectbundle"))) name = Str.Literal("project");
        if (Str.Eq(name, Str.Literal("projectfile"))) name = Str.Literal("project");
        if (Str.Eq(name, Str.Literal("extensionbundle"))) name = Str.Literal("extension");
        Pb.QuoteStream(cm.Problems, N, name);
    }

    public static void InterSchemaErrors(CompilerModule cm, InterSchema? sch)
    {
        var m = cm.Problems;
        Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
        Pb.QuoteStream(m, 2, sch!.ConvertedFrom);
        StandardProblems.HandmadeProblem(m, Task.SyntaxTree(cm), P("PM_InterSchemaErrors", 627));
        Pb.IssueProblemSegment(m,
            "In the sentence %1, you use a fragment of code written in Inform 6 " +
            "syntax which seems to be malformed in some way. I delegate all that " +
            "work to a lesser compiler: I gave it '%2' to compile, and it came " +
            "back with this: ");
        var c = 1;
        if (sch.ParsingErrors is not null)
            foreach (var err in sch.ParsingErrors)
            {
                Pb.QuoteStream(m, 1, err.Message);
                Pb.QuoteNumber(m, 2, c);
                Pb.IssueProblemSegment(m, "%P%2. %1 ");
                c++;
            }
        Pb.IssueProblemEnd(m);
    }

    public static void KitNotification(CompilerModule cm, TextStream? kitName, TextStream? architectureName)
    {
        cm.Core.TriggerKitNotice = Str.Len(kitName) > 0 ? 1 : 0;
        cm.Core.NotifiedKitName = Str.Duplicate(kitName);
        cm.Core.NotifiedArchitectureName = Str.Duplicate(architectureName);
    }

    public static void I6LevelError(CompilerModule cm, string? message, TextStream? quote, TextProvenance at)
    {
        var f = cm.Foundation;
        var m = cm.Problems;
        var core = cm.Core;
        var F = Provenance.GetFilename(at);
        var line = Provenance.GetLine(at);
        var file = Str.New();
        if (F is not null) f.WriteTo(file, "%f", F);
        var kit = Str.New();
        var M = Str.New();
        f.WriteTo(M, message!, quote);
        if (Provenance.IsSomewhere(at))
        {
            var EX = Str.New();
            Filenames.WriteExtension(EX, F!);
            if (Str.EqInsensitive(EX, Str.Literal(".i6t")))
            {
                var Pp = Filenames.Up(F);
                if (Str.EqInsensitive(Pathnames.DirectoryName(Pp), Str.Literal("Sections")))
                    Pp = Pathnames.Up(Pp);
                f.WriteTo(kit, "%S", Pathnames.DirectoryName(Pp));
                Str.Clear(file);
                f.WriteTo(file, "%S", Filenames.GetLeafname(F));
            }
        }
        if (core.TriggerKitNotice != 0)
        {
            if (core.GeneralKitNoticeIssued == 0)
            {
                StandardProblems.HandmadeProblem(m, Task.SyntaxTree(cm), P("...", 684));
                Pb.IssueProblemSegment(m,
                    "Before the project could be translated, one of the 'kits' of low-level " +
                    "Inter code which it uses needed to be built first. This is seldom " +
                    "necessary and normally happens silently when it is, but this time errors " +
                    "occurred and therefore translation had to be abandoned. If you are " +
                    "currently tinkering with a kit, you'll often see errors like this, " +
                    "but otherwise it probably means that a new extension you're using " +
                    "(and which contains a kit) isn't properly working.");
                core.GeneralKitNoticeIssued = 1;
                Pb.IssueProblemEnd(m);
            }
            f.WriteTo(m.ProblemsFile, "<h3>Building %S for architecture %S</h3>\n",
                core.NotifiedKitName, core.NotifiedArchitectureName);
            core.TriggerKitNotice = 0;
        }
        StandardProblems.HandmadeProblem(m, Task.SyntaxTree(cm), P("PM_I6SyntaxError", 700));
        Pb.QuoteStream(m, 1, M);
        if (Str.Len(kit) > 0)
        {
            Pb.QuoteStream(m, 2, file);
            Pb.QuoteNumber(m, 3, line);
            Pb.QuoteStream(m, 4, kit);
            if (core.GeneralKitNoticeIssued != 0) Pb.IssueProblemSegment(m, "%2, near line %3: %1.");
            else Pb.IssueProblemSegment(m, "Near line %3 of file %2 in %4: %1.");
        }
        else if (Provenance.IsSomewhere(at))
        {
            f.Log("%S, line %d:\n", file, line);
            Pb.ProblemQuoteFile(m, 2, file, line);
            Pb.IssueProblemSegment(m, "Inform 6 syntax error near here %2: %1.");
        }
        else
        {
            Pb.IssueProblemSegment(m,
                "My low-level reader of source code reported a mistake - \"%1\". " +
                "%PLow-level material written in Inform 6 syntax occurs either in kits or " +
                "in matter written inside 'Include (- ... -)' in source text, either in " +
                "the main source or in an extension used by it.");
        }
        Pb.IssueProblemEnd(m);
        if (Str.Len(kit) > 0 && core.GeneralKitNoticeIssued != 0)
        {
            f.WriteTo(m.ProblemsFile, "<p>Path: ");
            Pathname? Pf = null, MAT = null, EXT = null, INT = null;
            for (var Q = Filenames.Up(F); Q is not null; Q = Pathnames.Up(Q))
            {
                var name = Pathnames.DirectoryName(Q);
                if (Str.EqInsensitive(name, Str.Literal("Extensions"))) EXT = Q;
                if (Str.EqInsensitive(name, Str.Literal("Inter"))) INT = Q;
                if (Str.SuffixEq(name, Str.Literal(".materials"), 10)) MAT = Q;
            }
            if (MAT is not null) Pf = MAT; else if (EXT is not null) Pf = EXT; else if (INT is not null) Pf = INT;
            if (Pf is not null) Filenames.ToTextRelative(m.ProblemsFile, F, Pathnames.Up(Pf));
            else f.WriteTo(m.ProblemsFile, "%f", F);
            f.WriteTo(m.ProblemsFile, "</p>");
        }
    }
}
