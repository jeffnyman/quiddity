// Ported from Inform 6.45: errors.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    // "errors" : Warnings, errors and fatal errors. (The error throwback code for
    // RISC OS machines, compiled only with ARC_THROWBACK, is not ported.)

    private const int ERROR_BUFLEN = 256;

    /// <summary>C: <c>static char error_message_buff[ERROR_BUFLEN+4]</c> (room for ellipsis)</summary>
    internal CStr ErrorMessageBuff = CStr.Alloc(ERROR_BUFLEN + 4);

    /// <summary>C: <c>ErrorPosition ErrorReport</c>: maintained by "lexer.c"</summary>
    internal ErrorPosition ErrorReport;

    /// <summary>C: <c>static char other_pos_buff[ERROR_BUFLEN+1]</c>: used by location_text()</summary>
    internal CStr OtherPosBuff = CStr.Alloc(ERROR_BUFLEN + 1);

    /// <summary>C: <c>int no_errors</c></summary>
    internal int NoErrors;

    /// <summary>C: <c>int no_warnings</c></summary>
    internal int NoWarnings;

    /// <summary>C: <c>int no_suppressed_warnings</c></summary>
    internal int NoSuppressedWarnings;

    /// <summary>C: <c>int no_compiler_errors</c></summary>
    internal int NoCompilerErrors;

    /// <summary>C: <c>char * forerrors_buff</c></summary>
    internal CStr ForerrorsBuff;

    /// <summary>C: <c>int forerrors_pointer</c></summary>
    internal int ForerrorsPointer;

    /// <summary>C: <c>static print_preamble</c></summary>
    internal void PrintPreamble()
    {
        // Only really prints the preamble to an error or warning message:
        //   e.g.  "jigsaw.apollo", line 24:
        // The format is controllable (from an ICL switch) since this assists
        // the working of some development environments.
        int j;
        var with_extension_flag = FALSE;
        CStr p;

        j = ErrorReport.FileNumber;
        if (j <= 0 || j > TotalFiles) p = ErrorReport.Source;
        else p = InputFiles[j - 1].Filename;

        if (p.IsNull) p = "";

        switch (ErrorFormat)
        {
            case 0: // RISC OS error message format
                if (ErrorReport.MainFlag == 0) Printf("\"%s\", ", p);
                Printf("line %d: ", ErrorReport.LineNumber);
                if (ErrorReport.OrigFile != 0)
                {
                    var op = OrigSourceOf(ErrorReport);
                    Printf("(\"%s\"", op);
                    if (ErrorReport.OrigLine != 0)
                    {
                        Printf(", %d", ErrorReport.OrigLine);
                        if (ErrorReport.OrigChar != 0) Printf(":%d", ErrorReport.OrigChar);
                    }
                    Printf("): ");
                }
                break;

            case 1: // Microsoft error message format
                for (j = 0; p[j] != 0; j++)
                {
                    if (p[j] == FN_SEP) with_extension_flag = TRUE;
                    if (p[j] == '.') with_extension_flag = FALSE;
                }
                Printf("%s", p);
                if (with_extension_flag != 0) Printf("%s", Source_Extension);
                Printf("(%d)", ErrorReport.LineNumber);
                if (ErrorReport.OrigFile != 0)
                {
                    var op = OrigSourceOf(ErrorReport);
                    Printf("|%s", op);
                    if (ErrorReport.OrigLine != 0)
                    {
                        Printf("(%d", ErrorReport.OrigLine);
                        if (ErrorReport.OrigChar != 0) Printf(":%d", ErrorReport.OrigChar);
                        Printf(")");
                    }
                }
                Printf(": ");
                break;

            case 2: // Macintosh Programmer's Workshop error message format
                Printf("File \"%s\"; Line %d", p, ErrorReport.LineNumber);
                if (ErrorReport.OrigFile != 0)
                {
                    var op = OrigSourceOf(ErrorReport);
                    Printf(": (\"%s\"", op);
                    if (ErrorReport.OrigLine != 0)
                    {
                        Printf("; Line %d", ErrorReport.OrigLine);
                        if (ErrorReport.OrigChar != 0) Printf("; Char %d", ErrorReport.OrigChar);
                    }
                    Printf(")");
                }
                Printf("\t# ");
                break;
        }
    }

    private CStr OrigSourceOf(in ErrorPosition e) =>
        e.OrigFile <= 0 || e.OrigFile > TotalFiles ? e.OrigSource : InputFiles[e.OrigFile - 1].Filename;

    /// <summary>C: <c>static location_text</c></summary>
    internal CStr LocationText(BriefLocation report_line)
    {
        // Convert the location to a brief string. (Some error messages need to
        // report a secondary location.) This uses the static buffer other_pos_buff.
        int j;
        CStr p;
        int len;

        var errpos = new ErrorPosition
        {
            FileNumber = -1,
            Source = CStr.Null,
            LineNumber = 0,
            MainFlag = 0,
            OrigSource = CStr.Null,
        };
        ExportBriefLocation(report_line, ref errpos);

        j = errpos.FileNumber;
        if (j <= 0 || j > TotalFiles) p = errpos.Source;
        else p = InputFiles[j - 1].Filename;

        if (p.IsNull && errpos.LineNumber == 0)
        {
            // Special case
            C.Strcpy(OtherPosBuff, "compiler setup");
            return OtherPosBuff;
        }

        if (p.IsNull) p = "";

        len = 0;
        if (errpos.MainFlag == 0)
        {
            C.Snprintf(OtherPosBuff + len, ERROR_BUFLEN - len, "\"%s\", ", p);
            len = C.Strlen(OtherPosBuff);
        }
        C.Snprintf(OtherPosBuff + len, ERROR_BUFLEN - len, "line %d", errpos.LineNumber);
        return OtherPosBuff;
    }

    /// <summary>C: <c>current_location_text</c></summary>
    internal CStr CurrentLocationText() =>
        // Convert the current lexer location to a brief string. (Called by some
        // trace messages.) This uses the static buffer other_pos_buff.
        LocationText(GetBriefLocation(ref ErrorReport));

    /// <summary>C: <c>static ellipsize_error_message_buff</c></summary>
    internal void EllipsizeErrorMessageBuff()
    {
        // If the error buffer was actually filled up by a message, it was probably
        // truncated too. Add an ellipsis, for which we left extra room.
        if (C.Strlen(ErrorMessageBuff) == ERROR_BUFLEN - 1)
            C.Strcat(ErrorMessageBuff, "...");
    }

    // ---- Fatal errors (which have style 0)

    /// <summary>C: <c>fatalerror</c></summary>
    internal void Fatalerror(CStr s)
    {
        PrintPreamble();
        Printf("Fatal error: %s\n", s);
        Issue(Inform6MessageKind.FatalError, s); // Quiddity's own
        if (NoCompilerErrors > 0) PrintSorryMessage();
        throw new CExit(1);
    }

    /// <summary>C: <c>fatalerror_fmt</c></summary>
    internal void FatalerrorFmt(CStr format, params object[] args)
    {
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, format, args);
        EllipsizeErrorMessageBuff();
        Fatalerror(ErrorMessageBuff);
    }

    /// <summary>C: <c>fatalerror_named</c></summary>
    internal void FatalerrorNamed(CStr m, CStr fn)
    {
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s \"%s\"", m, fn);
        EllipsizeErrorMessageBuff();
        Fatalerror(ErrorMessageBuff);
    }

    /// <summary>C: <c>fatalerror_memory_out</c></summary>
    internal void FatalerrorMemoryOut(int size, int howmany, CStr name)
    {
        if (howmany == 1)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Run out of memory allocating %d bytes for %s", size, name);
        else
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Run out of memory allocating array of %dx%d bytes for %s", howmany, size, name);
        EllipsizeErrorMessageBuff();
        Fatalerror(ErrorMessageBuff);
    }

    // ---- Survivable diagnostics:
    //    compilation errors   style 1
    //    warnings             style 2
    //    linkage errors       style 3 (no longer used)
    //    compiler errors      style 4 (these should never happen and indicate a bug in Inform)

    /// <summary>C: <c>static message</c></summary>
    internal void Message(int style, CStr s)
    {
        if (HashPrintedSinceNewline != 0) Printf("\n");
        HashPrintedSinceNewline = FALSE;
        PrintPreamble();
        switch (style)
        {
            case 1: Printf("Error: "); NoErrors++; break;
            case 2: Printf("Warning: "); NoWarnings++; break;
            case 3: Printf("Error:  [linking]  "); NoErrors++; break;
            case 4: Printf("*** Compiler error: "); NoCompilerErrors++; break;
        }
        Printf(" %s\n", s);
        // Quiddity's own
        Issue(style switch { 2 => Inform6MessageKind.Warning, 4 => Inform6MessageKind.CompilerError, _ => Inform6MessageKind.Error }, s);
        if (ConciseSwitch == 0 && ForerrorsPointer > 0 && style <= 2)
        {
            ForerrorsBuff[ForerrorsPointer] = 0;
            C.Sprintf(ForerrorsBuff + 68, "  ...etc");
            Printf("> %s\n", ForerrorsBuff);
        }
    }

    // ---- Style 1: Error message routines

    /// <summary>C: <c>error</c></summary>
    internal void Error(CStr s)
    {
        if (NoErrors == MAX_ERRORS) Fatalerror("Too many errors: giving up");
        Message(1, s);
    }

    /// <summary>C: <c>error_fmt</c></summary>
    internal void ErrorFmt(CStr format, params object[] args)
    {
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, format, args);
        EllipsizeErrorMessageBuff();
        Error(ErrorMessageBuff);
    }

    /// <summary>C: <c>error_named</c></summary>
    internal void ErrorNamed(CStr s1, CStr s2)
    {
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s \"%s\"", s1, s2);
        EllipsizeErrorMessageBuff();
        Error(ErrorMessageBuff);
    }

    /// <summary>C: <c>error_named_at</c></summary>
    internal void ErrorNamedAt(CStr s1, CStr s2, BriefLocation report_line)
    {
        int i;
        var E = ErrorReport;
        ExportBriefLocation(report_line, ref ErrorReport);

        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s \"%s\"", s1, s2);
        EllipsizeErrorMessageBuff();

        i = ConciseSwitch; ConciseSwitch = TRUE;
        Error(ErrorMessageBuff);
        ErrorReport = E; ConciseSwitch = i;
    }

    /// <summary>C: <c>ebf_error</c></summary>
    internal void EbfError(CStr s1, CStr s2)
    {
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Expected %s but found %s", s1, s2);
        EllipsizeErrorMessageBuff();
        Error(ErrorMessageBuff);
    }

    /// <summary>C: <c>ebf_curtoken_error</c></summary>
    internal void EbfCurtokenError(CStr s)
    {
        // This is "Expected (s) but found (the current token_text)". We use
        // token_type as a hint for how to display token_text.
        if (TokenType == DQ_TT)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Expected %s but found string \"%s\"", s, TokenText);
        else if (TokenType == SQ_TT && C.Strlen(TokenText) == 1)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Expected %s but found char '%s'", s, TokenText);
        else if (TokenType == SQ_TT)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Expected %s but found dict word '%s'", s, TokenText);
        else
            // Symbols, unquoted strings, and numbers can be printed directly. EOF
            // will have "<end of file>" in token_text.
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Expected %s but found %s", s, TokenText);
        EllipsizeErrorMessageBuff();
        Error(ErrorMessageBuff);
    }

    /// <summary>C: <c>ebf_symbol_error</c></summary>
    internal void EbfSymbolError(CStr s1, CStr name, CStr type, BriefLocation report_line)
    {
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "\"%s\" is a name already in use and may not be used as a %s (%s \"%s\" was defined at %s)", name, s1, type, name, LocationText(report_line));
        EllipsizeErrorMessageBuff();
        Error(ErrorMessageBuff);
    }

    /// <summary>C: <c>char_error</c></summary>
    internal void CharError(CStr s, int ch)
    {
        int uni;

        uni = IsoToUnicode(ch);

        if (CharacterSetUnicode != 0)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s (unicode) $%04x", s, uni);
        else if (uni >= 0x100)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s (unicode) $%04x = (ISO %s) $%02x", s, uni, NameOfIsoSet(CharacterSetSetting), ch);
        else
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s (ISO Latin1) $%02x", s, uni);

        // If the character set is set to Latin-1, and the char in question is a
        // printable Latin-1 character, we print it in the error message.
        AppendPrintableChar(uni);

        EllipsizeErrorMessageBuff();
        Error(ErrorMessageBuff);
    }

    private void AppendPrintableChar(int uni)
    {
        if ((uni >= 32 && uni < 127)
            || (uni >= 0xa1 && uni <= 0xff && CharacterSetSetting == 1 && CharacterSetUnicode == 0))
        {
            var curlen = C.Strlen(ErrorMessageBuff);
            C.Snprintf(ErrorMessageBuff + curlen, ERROR_BUFLEN - curlen, ", i.e., '%c'", uni);
        }
    }

    /// <summary>C: <c>unicode_char_error</c></summary>
    internal void UnicodeCharError(CStr s, int uni)
    {
        if (uni >= 0x100)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s (unicode) $%04x", s, uni);
        else
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s (ISO Latin1) $%02x", s, uni);
        AppendPrintableChar(uni);
        EllipsizeErrorMessageBuff();
        Error(ErrorMessageBuff);
    }

    /// <summary>C: <c>error_max_dynamic_strings</c></summary>
    internal void ErrorMaxDynamicStrings(int index)
    {
        if (index >= 96 && GlulxMode == 0)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Only dynamic strings @(00) to @(95) may be used in Z-code");
        else if (MAX_DYNAMIC_STRINGS == 0)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Dynamic strings may not be used, because $MAX_DYNAMIC_STRINGS has been set to 0. Increase MAX_DYNAMIC_STRINGS.");
        else if (MAX_DYNAMIC_STRINGS == 32 && GlulxMode == 0)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Only dynamic strings @(00) to @(%02d) may be used, because $MAX_DYNAMIC_STRINGS has its default value of %d. Increase MAX_DYNAMIC_STRINGS.", MAX_DYNAMIC_STRINGS - 1, MAX_DYNAMIC_STRINGS);
        else
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Only dynamic strings @(00) to @(%02d) may be used, because $MAX_DYNAMIC_STRINGS has been set to %d. Increase MAX_DYNAMIC_STRINGS.", MAX_DYNAMIC_STRINGS - 1, MAX_DYNAMIC_STRINGS);
        EllipsizeErrorMessageBuff();
        Error(ErrorMessageBuff);
    }

    /// <summary>C: <c>error_max_abbreviations</c></summary>
    internal void ErrorMaxAbbreviations(int index)
    {
        // This is only called for Z-code.
        if (index >= 96)
            Error("The number of abbreviations has exceeded 96, the limit in Z-code");
        else
            Error("The number of abbreviations has exceeded MAX_ABBREVS. Increase MAX_ABBREVS.");
    }

    // ---- Style 2: Warning message routines

    /// <summary>C: <c>warning</c></summary>
    internal void Warning(CStr s1)
    {
        if (NowarningsSwitch != 0) { NoSuppressedWarnings++; return; }
        Message(2, s1);
    }

    /// <summary>C: <c>warning_fmt</c></summary>
    internal void WarningFmt(CStr format, params object[] args)
    {
        if (NowarningsSwitch != 0) { NoSuppressedWarnings++; return; }
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, format, args);
        EllipsizeErrorMessageBuff();
        Message(2, ErrorMessageBuff);
    }

    /// <summary>C: <c>warning_named</c></summary>
    internal void WarningNamed(CStr s1, CStr s2)
    {
        if (NowarningsSwitch != 0) { NoSuppressedWarnings++; return; }
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s \"%s\"", s1, s2);
        EllipsizeErrorMessageBuff();
        Message(2, ErrorMessageBuff);
    }

    /// <summary>C: <c>warning_at</c></summary>
    internal void WarningAt(CStr name, BriefLocation report_line)
    {
        int i;
        var E = ErrorReport;
        if (NowarningsSwitch != 0) { NoSuppressedWarnings++; return; }
        ExportBriefLocation(report_line, ref ErrorReport);
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s", name);
        EllipsizeErrorMessageBuff();
        i = ConciseSwitch; ConciseSwitch = TRUE;
        Message(2, ErrorMessageBuff);
        ConciseSwitch = i;
        ErrorReport = E;
    }

    /// <summary>C: <c>symtype_warning</c></summary>
    internal void SymtypeWarning(CStr context, CStr name, CStr type, CStr wanttype)
    {
        if (NowarningsSwitch != 0) { NoSuppressedWarnings++; return; }
        if (!name.IsNull)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "In %s, expected %s but found %s \"%s\"", context, wanttype, type, name);
        else
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "In %s, expected %s but found %s", context, wanttype, type);
        EllipsizeErrorMessageBuff();
        Message(2, ErrorMessageBuff);
    }

    /// <summary>C: <c>dbnu_warning</c></summary>
    internal void DbnuWarning(CStr type, CStr name, BriefLocation report_line)
    {
        int i;
        var E = ErrorReport;
        if (NowarningsSwitch != 0) { NoSuppressedWarnings++; return; }
        ExportBriefLocation(report_line, ref ErrorReport);
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s \"%s\" declared but not used", type, name);
        EllipsizeErrorMessageBuff();
        i = ConciseSwitch; ConciseSwitch = TRUE;
        Message(2, ErrorMessageBuff);
        ConciseSwitch = i;
        ErrorReport = E;
    }

    /// <summary>C: <c>uncalled_routine_warning</c></summary>
    internal void UncalledRoutineWarning(CStr type, CStr name, BriefLocation report_line)
    {
        int i;
        // This is called for functions which have been detected by the
        // track-unused-routines module. These will often (but not always) be also
        // caught by dbnu_warning(), which tracks symbols rather than routine addresses.
        var E = ErrorReport;
        if (NowarningsSwitch != 0) { NoSuppressedWarnings++; return; }
        ExportBriefLocation(report_line, ref ErrorReport);
        if (OMIT_UNUSED_ROUTINES != 0)
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s \"%s\" unused and omitted", type, name);
        else
            C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s \"%s\" unused (not omitted)", type, name);
        EllipsizeErrorMessageBuff();
        i = ConciseSwitch; ConciseSwitch = TRUE;
        Message(2, ErrorMessageBuff);
        ConciseSwitch = i;
        ErrorReport = E;
    }

    /// <summary>C: <c>obsolete_warning</c></summary>
    internal void ObsoleteWarning(CStr s1)
    {
        if (IsSystemfile() == 1) return;
        if (ObsoleteSwitch != 0 || NowarningsSwitch != 0) { NoSuppressedWarnings++; return; }
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "Obsolete usage: %s", s1);
        EllipsizeErrorMessageBuff();
        Message(2, ErrorMessageBuff);
    }

    // ---- Style 4: Compiler error message routines

    /// <summary>C: <c>print_sorry_message</c></summary>
    internal void PrintSorryMessage()
    {
        Printf(
"***********************************************************************\n" +
"* 'Compiler errors' should never occur if Inform is working properly. *\n" +
"* This is version %d.%02d of Inform, dated %20s: so      *\n" +
"* if that was more than a year ago, there may be a more recent        *\n" +
"* version available, from which the problem may have been removed.    *\n" +
"* If not, please report this fault as an issue at                     *\n" +
"* https://github.com/DavidKinder/Inform6/ and if at all possible,     *\n" +
"* please include your source code, as faults such as these are rare   *\n" +
"* and often difficult to reproduce.  Sorry.                           *\n" +
"***********************************************************************\n",
            RELEASE_NUMBER / 100 % 10, RELEASE_NUMBER % 100, RELEASE_DATE);
    }

    /// <summary>C: <c>compiler_error</c></summary>
    internal int CompilerError(CStr s)
    {
        if (NoErrors > 0) return FALSE;
        if (NoCompilerErrors == MAX_ERRORS) Fatalerror("Too many compiler errors: giving up");
        Message(4, s);
        return TRUE;
    }

    /// <summary>C: <c>compiler_error_named</c></summary>
    internal int CompilerErrorNamed(CStr s1, CStr s2)
    {
        if (NoErrors > 0) return FALSE;
        C.Snprintf(ErrorMessageBuff, ERROR_BUFLEN, "%s \"%s\"", s1, s2);
        EllipsizeErrorMessageBuff();
        CompilerError(ErrorMessageBuff);
        return TRUE;
    }

    // ---- Data structure management routines

    /// <summary>C: <c>init_errors_vars</c></summary>
    internal void InitErrorsVars()
    {
        ForerrorsBuff = CStr.Null;
        NoErrors = 0; NoWarnings = 0; NoSuppressedWarnings = 0;
        NoCompilerErrors = 0;
    }

    /// <summary>C: <c>errors_begin_pass</c></summary>
    internal void ErrorsBeginPass()
    {
        ErrorReport.LineNumber = 0;
        ErrorReport.FileNumber = -1;
        ErrorReport.Source = "<no text read yet>";
        ErrorReport.MainFlag = FALSE;
        ErrorReport.OrigSource = CStr.Null;
        ErrorReport.OrigFile = 0;
        ErrorReport.OrigLine = 0;
        ErrorReport.OrigChar = 0;
    }

    /// <summary>C: <c>errors_allocate_arrays</c></summary>
    internal void ErrorsAllocateArrays() => ForerrorsBuff = MyMalloc(FORERRORS_SIZE, "errors buffer");

    /// <summary>C: <c>errors_free_arrays</c></summary>
    internal void ErrorsFreeArrays() => MyFree(ref ForerrorsBuff, "errors buffer");
}
