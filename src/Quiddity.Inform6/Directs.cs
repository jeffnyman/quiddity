// Ported from Inform 6.45: directs.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

/* ------------------------------------------------------------------------- */
/*   "directs" : Directives (# commands)                                     */
/* ------------------------------------------------------------------------- */

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int no_routines</c>: number of routines compiled so far.</summary>
    internal int NoRoutines;

    /// <summary>C: <c>int no_named_routines</c>: number not embedded in objects.</summary>
    internal int NoNamedRoutines;

    /// <summary>C: <c>int no_termcs</c>: number of terminating characters.</summary>
    internal int NoTermcs;

    /// <summary>C: <c>int[32] terminating_characters</c></summary>
    internal int[] TerminatingCharacters = new int[32];

    /// <summary>
    /// C: <c>brief_location routine_starts_line</c>: source code location where the
    /// current routine starts. (Useful for reporting "unused variable" warnings on the
    /// start line rather than the end line.)
    /// </summary>
    internal BriefLocation RoutineStartsLine;

    /// <summary>C: <c>static int constant_made_yet</c>: have any constants been defined yet?</summary>
    internal int ConstantMadeYet;

    private const int MAX_IFDEF_STACK = 32;

    /// <summary>C: <c>static int[32] ifdef_stack</c></summary>
    internal int[] IfdefStack = new int[MAX_IFDEF_STACK];

    /// <summary>C: <c>static int ifdef_sp</c></summary>
    internal int IfdefSp;

    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>static ebf_error_recover</c>.</summary>
    internal int EbfErrorRecover(CStr s1)
    {
        /* Display an "expected... but found (current token)" error, then
           skim forward to the next semicolon and return FALSE. This is
           such a common case in parse_given_directive() that it's worth a
           utility function. You will see many error paths that look like:
              return ebf_error_recover(...);
        */
        EbfCurtokenError(s1);
        PanicModeErrorRecovery();
        return 0;
    }

    /// <summary>C: <c>static ebf_symbol_error_recover</c>.</summary>
    internal int EbfSymbolErrorRecover(CStr s1, CStr type, BriefLocation report_line)
    {
        /* Same for ebf_symbol_error(). */
        EbfSymbolError(s1, TokenText, type, report_line);
        PanicModeErrorRecovery();
        return 0;
    }

    // Adapters for C char arrays declared in other files (as sbyte[], byte[] or CStr).

    private static CStr DirectsText(CStr s) => s;

    private static CStr DirectsText(byte[] s) => new(s);

    private static CStr DirectsText(sbyte[] s)
    {
        var b = new byte[s.Length];
        for (var k = 0; k < s.Length; k++) b[k] = unchecked((byte)s[k]);
        return new CStr(b);
    }

    private static void DirectsStrcpy(CStr dst, CStr src) => C.Strcpy(dst, src);

    private static void DirectsStrcpy(byte[] dst, CStr src) => C.Strcpy(new CStr(dst), src);

    private static void DirectsStrcpy(sbyte[] dst, CStr src)
    {
        var k = 0;
        for (; src[k] != 0; k++) dst[k] = unchecked((sbyte)src[k]);
        dst[k] = 0;
    }

    /* ------------------------------------------------------------------------- */

    /// <summary>
    /// C: <c>parse_given_directive</c>. Internal_flag is FALSE if the directive is
    /// encountered normally, TRUE if encountered with a # prefix inside a routine or
    /// object definition. Returns: FALSE if program continues, TRUE if end of file
    /// reached.
    /// </summary>
    internal int ParseGivenDirective(int internal_flag)
    {
        // upstream's int *trace_level: 0 for NULL, else which trace level it points to
        const int TL_NULL = 0, TL_ASM = 1, TL_EXPR = 2, TL_TOKENS = 3;
        int trace_level = TL_NULL;
        int i = 0, j = 0, k, n, flag = 0, prevvalue;
        CStr constant_name;
        AssemblyOperand AO;
        DebugLocationBeginning beginning_debug_location;

        if (internal_flag != 0)
        {
            /* Only certain directives, such as #ifdef, are permitted within
               a routine or object definition. In older versions of Inform,
               nearly any directive was accepted, but this was -- to quote
               an old code comment -- "about as well-supported as Wile E.
               Coyote one beat before the plummet-lines kick in." */

            if (TokenValue != IFV3_CODE && TokenValue != IFV5_CODE
                && TokenValue != IFDEF_CODE && TokenValue != IFNDEF_CODE
                && TokenValue != IFTRUE_CODE && TokenValue != IFFALSE_CODE
                && TokenValue != IFNOT_CODE && TokenValue != ENDIF_CODE
                && TokenValue != MESSAGE_CODE && TokenValue != ORIGSOURCE_CODE
                && TokenValue != TRACE_CODE)
            {
                CStr dirname = Directives.Keywords[TokenValue];
                ErrorNamed("Cannot nest this directive inside a routine or object:", dirname);
                PanicModeErrorRecovery(); return 0;
            }
        }

        switch (TokenValue)
        {

            /* --------------------------------------------------------------------- */
            /*   Abbreviate "string1" ["string2" ...]                                */
            /* --------------------------------------------------------------------- */

            case ABBREVIATE_CODE:

                do
                {
                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                        return 0;

                    if (GlulxMode == 0 && NoAbbreviations == 96)
                    {
                        ErrorMaxAbbreviations(NoAbbreviations);
                        PanicModeErrorRecovery(); return 0;
                    }
                    if (GlulxMode == 0 && NoAbbreviations == MAX_ABBREVS)
                    {
                        ErrorMaxAbbreviations(NoAbbreviations);
                        /* This is no longer a memoryerror(); MAX_ABBREVS is an authoring decision for Z-code games. */
                        PanicModeErrorRecovery(); return 0;
                    }

                    if (AbbrevsLookupTableMade != 0)
                    {
                        Error("All abbreviations must be declared together");
                        PanicModeErrorRecovery(); return 0;
                    }
                    if (TokenType != DQ_TT)
                    {
                        return EbfErrorRecover("abbreviation string");
                    }
                    MakeAbbreviation(TokenText);
                } while (true);

            /* --------------------------------------------------------------------- */
            /*   Array <arrayname> [static] <array specification>                    */
            /* --------------------------------------------------------------------- */

            case ARRAY_CODE: MakeArray(); break;                  /* See "arrays.c" */

            /* --------------------------------------------------------------------- */
            /*   Attribute newname [alias oldname]                                   */
            /* --------------------------------------------------------------------- */

            case ATTRIBUTE_CODE:
                MakeAttribute(); break;                          /* See "objects.c" */

            /* --------------------------------------------------------------------- */
            /*   Class classname ...                                                 */
            /* --------------------------------------------------------------------- */

            case CLASS_CODE:
                MakeClass(CStr.Null);                             /* See "objects.c" */
                return 0;

            /* --------------------------------------------------------------------- */
            /*   Constant newname [[=] value] [, ...]                                */
            /* --------------------------------------------------------------------- */

            case CONSTANT_CODE:
                ConstantMadeYet = 1;

            ParseConstantSpec:
                GetNextToken(); i = TokenValue;
                beginning_debug_location = GetTokenLocationBeginning();

                if (TokenType != SYMBOL_TT)
                {
                    DiscardTokenLocation(beginning_debug_location);
                    return EbfErrorRecover("new constant name");
                }

                if ((Symbols[i].Flags & (UNKNOWN_SFLAG + REDEFINABLE_SFLAG)) == 0)
                {
                    DiscardTokenLocation(beginning_debug_location);
                    return EbfSymbolErrorRecover("new constant name", Typename(Symbols[i].Type), Symbols[i].Line);
                }

                prevvalue = Symbols[i].Value;
                AssignSymbol(i, 0, CONSTANT_T);
                constant_name = TokenText;

                GetNextToken();

                if ((TokenType == SEP_TT) && (TokenValue == COMMA_SEP))
                {
                    if (DebugfileSwitch != 0 && (Symbols[i].Flags & REDEFINABLE_SFLAG) == 0)
                    {
                        DebugFilePrintf("<constant>");
                        DebugFilePrintf("<identifier>%s</identifier>", constant_name);
                        WriteDebugSymbolOptionalBackpatch(i);
                        WriteDebugLocations(GetTokenLocationEnd(beginning_debug_location));
                        DebugFilePrintf("</constant>");
                    }
                    goto ParseConstantSpec;
                }

                if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                {
                    if (DebugfileSwitch != 0 && (Symbols[i].Flags & REDEFINABLE_SFLAG) == 0)
                    {
                        DebugFilePrintf("<constant>");
                        DebugFilePrintf("<identifier>%s</identifier>", constant_name);
                        WriteDebugSymbolOptionalBackpatch(i);
                        WriteDebugLocations(GetTokenLocationEnd(beginning_debug_location));
                        DebugFilePrintf("</constant>");
                    }
                    return 0;
                }

                if (!((TokenType == SEP_TT) && (TokenValue == SETEQUALS_SEP)))
                    PutTokenBack();

                AO = ParseExpression(CONSTANT_CONTEXT);

                if (i == GrammarVersionSymbol || i == GrammarMetaValueSymbol)
                {
                    /* Special case for changing Grammar__Version or
                       Grammar_Meta__Value. We check conditions carefully before
                       applying the change. */
                    int optnum = (i == GrammarVersionSymbol ? OPT_GRAMMAR_VERSION : OPT_GRAMMAR_META_FLAG);
                    int ok = SetGrammarOptionConstant(optnum, AO);
                    if (ok == 0)
                    {
                        /* Revert to the previous value. This is a bit hacky,
                           in that we've lost the symbol marker and type --
                           but these constants should always be CONSTANT
                           to begin with. */
                        INITAOTV(ref AO, CONSTANT_T, prevvalue);
                    }
                }

                if (AO.Marker != 0)
                {
                    AssignMarkedSymbol(i, AO.Marker, AO.Value, CONSTANT_T);
                    Symbols[i].Flags |= CHANGE_SFLAG;
                }
                else
                {
                    AssignSymbol(i, AO.Value, CONSTANT_T);
                }

                if (DebugfileSwitch != 0 && (Symbols[i].Flags & REDEFINABLE_SFLAG) == 0)
                {
                    DebugFilePrintf("<constant>");
                    DebugFilePrintf("<identifier>%s</identifier>", constant_name);
                    WriteDebugSymbolOptionalBackpatch(i);
                    WriteDebugLocations(GetTokenLocationEnd(beginning_debug_location));
                    DebugFilePrintf("</constant>");
                }

                GetNextToken();
                if ((TokenType == SEP_TT) && (TokenValue == COMMA_SEP))
                    goto ParseConstantSpec;
                PutTokenBack();
                break;

            /* --------------------------------------------------------------------- */
            /*   Default constantname integer                                        */
            /* --------------------------------------------------------------------- */

            case DEFAULT_CODE:
                GetNextToken();
                beginning_debug_location = GetTokenLocationBeginning();
                if (TokenType != SYMBOL_TT)
                    return EbfErrorRecover("name");

                i = -1;
                if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0)
                {
                    i = TokenValue;
                    Symbols[i].Flags |= DEFCON_SFLAG;
                }
                constant_name = TokenText;

                GetNextToken();
                if (!((TokenType == SEP_TT) && (TokenValue == SETEQUALS_SEP)))
                    PutTokenBack();

                {
                    AssemblyOperand AO1;
                    AO1 = ParseExpression(CONSTANT_CONTEXT);
                    if (i != -1)
                    {
                        if (AO1.Marker != 0)
                        {
                            AssignMarkedSymbol(i, AO1.Marker, AO1.Value, CONSTANT_T);
                            Symbols[i].Flags |= CHANGE_SFLAG;
                        }
                        else AssignSymbol(i, AO1.Value, CONSTANT_T);

                        if (DebugfileSwitch != 0 && (Symbols[i].Flags & REDEFINABLE_SFLAG) == 0)
                        {
                            DebugFilePrintf("<constant>");
                            DebugFilePrintf("<identifier>%s</identifier>", constant_name);
                            WriteDebugSymbolOptionalBackpatch(i);
                            WriteDebugLocations(GetTokenLocationEnd(beginning_debug_location));
                            DebugFilePrintf("</constant>");
                        }
                    }
                }

                break;

            /* --------------------------------------------------------------------- */
            /*   Dictionary 'word'                                                   */
            /*   Dictionary 'word' val1                                              */
            /*   Dictionary 'word' val1 val3                                         */
            /* --------------------------------------------------------------------- */

            case DICTIONARY_CODE:
                /* In Inform 5, this directive had the form
                     Dictionary SYMBOL "word";
                   This was deprecated as of I6 (if not earlier), and is no longer
                   supported at all. The current form just creates a dictionary word,
                   with the given values for dict_par1 and dict_par3. If the word
                   already exists, the values are bit-or'd in with the existing
                   values.
                   (We don't offer a way to set dict_par2, because that is entirely
                   reserved for the verb number. Or'ing values into it would create
                   garbage.)
                 */
                GetNextToken();
                if (TokenType != SQ_TT && TokenType != DQ_TT)
                    return EbfErrorRecover("dictionary word");

                {
                    CStr wd = TokenText;
                    int val1 = 0;
                    int val3 = 0;

                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                    {
                        PutTokenBack();
                    }
                    else
                    {
                        AssemblyOperand AO1;
                        PutTokenBack();
                        AO1 = ParseExpression(CONSTANT_CONTEXT);
                        if (AO1.Marker != 0)
                            Error("A definite value must be given as a Dictionary flag");
                        else
                            val1 = AO1.Value;

                        GetNextToken();
                        if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                        {
                            PutTokenBack();
                        }
                        else
                        {
                            AssemblyOperand AO2;
                            PutTokenBack();
                            if (ZCODE_LESS_DICT_DATA != 0 && GlulxMode == 0)
                                Warning("The third dictionary field will be ignored because ZCODE_LESS_DICT_DATA is set");
                            AO2 = ParseExpression(CONSTANT_CONTEXT);
                            if (AO2.Marker != 0)
                                Error("A definite value must be given as a Dictionary flag");
                            else
                                val3 = AO2.Value;
                        }
                    }

                    if (GlulxMode == 0)
                    {
                        if ((val1 & ~0xFF) != 0 || (val3 & ~0xFF) != 0)
                        {
                            Warning("Dictionary flag values cannot exceed $FF in Z-code");
                        }
                    }
                    else
                    {
                        if ((val1 & ~0xFFFF) != 0 || (val3 & ~0xFFFF) != 0)
                        {
                            Warning("Dictionary flag values cannot exceed $FFFF in Glulx");
                        }
                    }

                    DictionaryAdd(wd, val1, 0, val3);
                }
                break;

            /* --------------------------------------------------------------------- */
            /*   End                                                                 */
            /* --------------------------------------------------------------------- */

            case END_CODE: return 1;

            case ENDIF_CODE:
                if (IfdefSp == 0) Error("'Endif' without matching 'If...'");
                else IfdefSp--;
                break;

            /* --------------------------------------------------------------------- */
            /*   Extend ...                                                          */
            /* --------------------------------------------------------------------- */

            case EXTEND_CODE: ExtendVerb(); return 0;         /* see "tables.c" */

            /* --------------------------------------------------------------------- */
            /*   Fake_Action name                                                    */
            /* --------------------------------------------------------------------- */

            case FAKE_ACTION_CODE:
                MakeFakeAction(); break;                          /* see "verbs.c" */

            /* --------------------------------------------------------------------- */
            /*   Global <variablename> [ [=] <value> ]                               */
            /* --------------------------------------------------------------------- */

            case GLOBAL_CODE: MakeGlobal(); break;                /* See "arrays.c" */

            /* --------------------------------------------------------------------- */
            /*   If...                                                               */
            /*                                                                       */
            /*   Note that each time Inform tests an If... condition, it stacks the  */
            /*   result (TRUE or FALSE) on ifdef_stack: thus, the top of this stack  */
            /*   reveals what clause of the current If... is being compiled:         */
            /*                                                                       */
            /*               If...;  ...  Ifnot;  ...  Endif;                        */
            /*   top of stack:       TRUE        FALSE                               */
            /*                                                                       */
            /*   This is used to detect "two Ifnots in same If" errors.              */
            /* --------------------------------------------------------------------- */

            case IFDEF_CODE:
                flag = 1;
                goto DefCondition;
            case IFNDEF_CODE:
                flag = 0;

            DefCondition:
                GetNextToken();
                if (TokenType != SYMBOL_TT)
                    return EbfErrorRecover("symbol name");

                /* Special case: a symbol of the form "VN_nnnn" is considered
                   defined if the compiler version number is at least nnnn.
                   Compiler version numbers look like "1640" for Inform 6.40;
                   see RELEASE_NUMBER.
                   ("VN_nnnn" isn't a real symbol and can't be used in other
                   contexts.) */
                if ((TokenText[0] == 'V')
                    && (TokenText[1] == 'N')
                    && (TokenText[2] == '_')
                    && (C.Strlen(TokenText) == 7))
                {
                    CStr endstr;
                    i = (int)C.Strtol(TokenText + 3, out endstr, 10);
                    if (endstr[0] == 0)
                    {
                        /* All characters after the underscore were digits */
                        if (VNUMBER < i) flag = (flag != 0) ? 0 : 1;
                        goto HashIfCondition;
                    }
                }

                if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0) flag = (flag != 0) ? 0 : 1;
                else Symbols[TokenValue].Flags |= USED_SFLAG;
                goto HashIfCondition;

            case IFNOT_CODE:
                if (IfdefSp == 0)
                    Error("'Ifnot' without matching 'If...'");
                else
                    if (IfdefStack[IfdefSp - 1] == 0)
                        Error("Second 'Ifnot' for the same 'If...' condition");
                    else
                    {
                        DontEnterIntoSymbolTable = -2; n = 1;
                        Directives.Enabled = 1;
                        do
                        {
                            ReleaseTokenTexts();
                            GetNextToken();
                            if (TokenType == EOF_TT)
                            {
                                Error("End of file reached in code 'If...'d out");
                                Directives.Enabled = 0;
                                return 1;
                            }
                            if (TokenType == DIRECTIVE_TT)
                            {
                                switch (TokenValue)
                                {
                                    case ENDIF_CODE:
                                        n--; break;
                                    case IFV3_CODE:
                                    case IFV5_CODE:
                                    case IFDEF_CODE:
                                    case IFNDEF_CODE:
                                    case IFTRUE_CODE:
                                    case IFFALSE_CODE:
                                        n++; break;
                                    case IFNOT_CODE:
                                        if (n == 1)
                                        {
                                            Error("Second 'Ifnot' for the same 'If...' condition");
                                            break;
                                        }
                                        break;
                                }
                            }
                        } while (n > 0);
                        IfdefSp--;
                        DontEnterIntoSymbolTable = 0;
                        Directives.Enabled = 0;
                    }
                break;

            case IFV3_CODE:
                flag = 0;
                if (GlulxMode == 0 && VersionNumber <= 3) flag = 1;
                goto HashIfCondition;

            case IFV5_CODE:
                flag = 1;
                if (GlulxMode == 0 && VersionNumber <= 3) flag = 0;
                goto HashIfCondition;

            case IFTRUE_CODE:
                {
                    AssemblyOperand AO1;
                    AO1 = ParseExpression(CONSTANT_CONTEXT);
                    if (AO1.Marker != 0)
                    {
                        Error("This condition can't be determined");
                        flag = 0;
                    }
                    else flag = (AO1.Value != 0) ? 1 : 0;
                }
                goto HashIfCondition;

            case IFFALSE_CODE:
                {
                    AssemblyOperand AO1;
                    AO1 = ParseExpression(CONSTANT_CONTEXT);
                    if (AO1.Marker != 0)
                    {
                        Error("This condition can't be determined");
                        flag = 1;
                    }
                    else flag = (AO1.Value == 0) ? 1 : 0;
                }
                goto HashIfCondition;

            HashIfCondition:
                GetNextToken();
                if (!((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
                    return EbfErrorRecover("semicolon after 'If...' condition");

                if (IfdefSp >= MAX_IFDEF_STACK)
                {
                    Error("'If' directives nested too deeply");
                    PanicModeErrorRecovery(); return 0;
                }

                if (flag != 0)
                { IfdefStack[IfdefSp++] = 1; return 0; }
                else
                {
                    DontEnterIntoSymbolTable = -2; n = 1;
                    Directives.Enabled = 1;
                    do
                    {
                        ReleaseTokenTexts();
                        GetNextToken();
                        if (TokenType == EOF_TT)
                        {
                            Error("End of file reached in code 'If...'d out");
                            Directives.Enabled = 0;
                            return 1;
                        }
                        if (TokenType == DIRECTIVE_TT)
                        {
                            switch (TokenValue)
                            {
                                case ENDIF_CODE:
                                    n--; break;
                                case IFV3_CODE:
                                case IFV5_CODE:
                                case IFDEF_CODE:
                                case IFNDEF_CODE:
                                case IFTRUE_CODE:
                                case IFFALSE_CODE:
                                    n++; break;
                                case IFNOT_CODE:
                                    if (n == 1)
                                    {
                                        IfdefStack[IfdefSp++] = 0;
                                        n--; break;
                                    }
                                    break;
                            }
                        }
                    } while (n > 0);
                    Directives.Enabled = 0;
                    DontEnterIntoSymbolTable = 0;
                }
                break;

            /* --------------------------------------------------------------------- */
            /*   Import global <varname> [, ...]                                     */
            /* --------------------------------------------------------------------- */

            case IMPORT_CODE:
                Error("The 'Import' directive is no longer supported.");
                break;

            /* --------------------------------------------------------------------- */
            /*   Include "[>]filename"                                               */
            /*                                                                       */
            /* The ">" character means to load the file from the same directory as   */
            /* the current file, instead of relying on the include path.             */
            /* --------------------------------------------------------------------- */

            case INCLUDE_CODE:
                GetNextToken();
                if (TokenType != DQ_TT)
                    return EbfErrorRecover("filename in double-quotes");

                {
                    CStr name = TokenText;

                    GetNextToken();
                    if (!((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
                        EbfCurtokenError("semicolon ';' after Include filename");

                    if (C.Strcmp(name, "language__") == 0)
                        LoadSourcefile(DirectsText(LanguageName), 0);
                    else if (name[0] == '>')
                        LoadSourcefile(name + 1, 1);
                    else LoadSourcefile(name, 0);
                    return 0;
                }

            /* --------------------------------------------------------------------- */
            /*   Link "filename"                                                     */
            /* --------------------------------------------------------------------- */

            case LINK_CODE:
                GetNextToken();
                Error("The 'Link' directive is no longer supported.");
                break;

            /* --------------------------------------------------------------------- */
            /*   Lowstring constantname "text of string"                             */
            /* --------------------------------------------------------------------- */
            /* Unlike most constant creations, these do not require backpatching:    */
            /* the low strings always occupy a table at a fixed offset in the        */
            /* Z-machine (after the abbreviations table has finished, at 0x100).     */
            /* --------------------------------------------------------------------- */

            case LOWSTRING_CODE:
                if (GlulxMode != 0)
                {
                    Error("The LowString directive has no meaning in Glulx.");
                    PanicModeErrorRecovery(); return 0;
                }
                GetNextToken(); i = TokenValue;
                if (TokenType != SYMBOL_TT)
                    return EbfErrorRecover("new low string name");
                if ((Symbols[i].Flags & UNKNOWN_SFLAG) == 0)
                    return EbfSymbolErrorRecover("new low string name", Typename(Symbols[i].Type), Symbols[i].Line);

                GetNextToken();
                if (TokenType != DQ_TT)
                    return EbfErrorRecover("literal string in double-quotes");

                AssignSymbol(i, CompileString(TokenText, STRCTX_LOWSTRING), CONSTANT_T);
                break;

            /* --------------------------------------------------------------------- */
            /*   Message | "information"                                             */
            /*           | error "error message"                                     */
            /*           | fatalerror "fatal error message"                          */
            /*           | warning "warning message"                                 */
            /* --------------------------------------------------------------------- */

            case MESSAGE_CODE:
                DirectiveKeywords.Enabled = 1;
                GetNextToken();
                DirectiveKeywords.Enabled = 0;
                if (TokenType == DQ_TT)
                {
                    int i1;
                    if (HashPrintedSinceNewline != 0) Printf("\n");
                    for (i1 = 0; TokenText[i1] != 0; i1++)
                    {
                        if (TokenText[i1] == '^') Printf("\n");
                        else
                            if (TokenText[i1] == '~') Printf("\"");
                            else Printf("%c", TokenText[i1]);
                    }
                    Printf("\n");
                    break;
                }
                if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == ERROR_DK))
                {
                    GetNextToken();
                    if (TokenType != DQ_TT)
                    {
                        return EbfErrorRecover("error message in double-quotes");
                    }
                    Error(TokenText); break;
                }
                if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == FATALERROR_DK))
                {
                    GetNextToken();
                    if (TokenType != DQ_TT)
                    {
                        return EbfErrorRecover("fatal error message in double-quotes");
                    }
                    Fatalerror(TokenText); break;
                }
                if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == WARNING_DK))
                {
                    GetNextToken();
                    if (TokenType != DQ_TT)
                    {
                        return EbfErrorRecover("warning message in double-quotes");
                    }
                    Warning(TokenText); break;
                }
                return EbfErrorRecover("a message in double-quotes, 'error', 'fatalerror' or 'warning'");

            /* --------------------------------------------------------------------- */
            /*   Nearby objname "short name" ...                                     */
            /* --------------------------------------------------------------------- */

            case NEARBY_CODE:
                MakeObject(1, CStr.Null, -1, -1, -1);
                return 0;                                     /* See "objects.c" */

            /* --------------------------------------------------------------------- */
            /*   Object objname "short name" ...                                     */
            /* --------------------------------------------------------------------- */

            case OBJECT_CODE:
                MakeObject(0, CStr.Null, -1, -1, -1);
                return 0;                                     /* See "objects.c" */

            /* --------------------------------------------------------------------- */
            /*   Origsource <file>                                                   */
            /*   Origsource <file> <line>                                            */
            /*   Origsource <file> <line> <char>                                     */
            /*   Origsource                                                          */
            /*                                                                       */
            /*   The first three forms declare that all following lines are derived  */
            /*   from the named Inform 7 source file (with an optional line number   */
            /*   and character number). This will be reported in error messages and  */
            /*   in debug output. The declaration holds through the next Origsource  */
            /*   directive (but does not apply to included files).                   */
            /*                                                                       */
            /*   The fourth form, with no arguments, clears the declaration.         */
            /*                                                                       */
            /*   Unlike the Include directive, Origsource does not open the named    */
            /*   file or even verify that it exists. The filename is treated as an   */
            /*   opaque string.                                                      */
            /* --------------------------------------------------------------------- */

            case ORIGSOURCE_CODE:
                {
                    CStr origsource_file = CStr.Null;
                    int origsource_line = 0;
                    int origsource_char = 0;

                    /* Parse some optional tokens followed by a mandatory semicolon. */

                    GetNextToken();
                    if (!((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
                    {
                        if (TokenType != DQ_TT)
                        {
                            return EbfErrorRecover("a file name in double-quotes");
                        }
                        origsource_file = TokenText;

                        GetNextToken();
                        if (!((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
                        {
                            if (TokenType != NUMBER_TT)
                            {
                                return EbfErrorRecover("a file line number");
                            }
                            origsource_line = TokenValue;
                            if (origsource_line < 0)
                                origsource_line = 0;

                            GetNextToken();
                            if (!((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
                            {
                                if (TokenType != NUMBER_TT)
                                {
                                    return EbfErrorRecover("a file line number");
                                }
                                origsource_char = TokenValue;
                                if (origsource_char < 0)
                                    origsource_char = 0;

                                GetNextToken();
                            }
                        }
                    }

                    PutTokenBack();

                    SetOrigsourceLocation(origsource_file, origsource_line, origsource_char);
                }
                break;

            /* --------------------------------------------------------------------- */
            /*   Property [long] [additive] name                                     */
            /*   Property [long] [additive] name alias oldname                       */
            /*   Property [long] [additive] name defaultvalue                        */
            /*   Property [long] individual name                                     */
            /* --------------------------------------------------------------------- */

            case PROPERTY_CODE: MakeProperty(); break;           /* See "objects.c" */

            /* --------------------------------------------------------------------- */
            /*   Release <number>                                                    */
            /* --------------------------------------------------------------------- */

            case RELEASE_CODE:
                {
                    AssemblyOperand AO1;
                    AO1 = ParseExpression(CONSTANT_CONTEXT);
                    if (AO1.Marker != 0)
                        Error("A definite value must be given as release number");
                    else
                        ReleaseNumber = AO1.Value;
                }
                break;

            /* --------------------------------------------------------------------- */
            /*   Replace routine [routinename]                                       */
            /* --------------------------------------------------------------------- */

            case REPLACE_CODE:
                /* You can also replace system functions normally implemented in     */
                /* the "hardware" of the Z-machine, like "random()":                 */

                SystemFunctions.Enabled = 1;
                Directives.Enabled = 0;
                DirectiveKeywords.Enabled = 0;

                /* Don't count the upcoming symbol as a top-level reference
                   *to* the function. */
                DfDontNoteGlobalSymbols = 1;
                GetNextToken();
                DfDontNoteGlobalSymbols = 0;
                if (TokenType == SYSFUN_TT)
                {
                    if (SystemFunctionUsage[TokenValue] == 1)
                        Error("You can't 'Replace' a system function already used");
                    else SystemFunctionUsage[TokenValue] = 2;
                    GetNextToken();
                    if (!((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
                    {
                        Error("You can't give a 'Replace'd system function a new name");
                        PanicModeErrorRecovery(); return 0;
                    }
                    return 0;
                }

                if (TokenType != SYMBOL_TT)
                    return EbfErrorRecover("name of routine to replace");
                if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) == 0)
                    return EbfErrorRecover("name of routine not yet defined");

                Symbols[TokenValue].Flags |= REPLACE_SFLAG;

                /* If a second symbol is provided, it will refer to the
                   original (replaced) definition of the routine. */
                i = TokenValue;

                SystemFunctions.Enabled = 0;
                DfDontNoteGlobalSymbols = 1;
                GetNextToken();
                DfDontNoteGlobalSymbols = 0;
                if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                {
                    return 0;
                }

                if (TokenType != SYMBOL_TT || (Symbols[TokenValue].Flags & UNKNOWN_SFLAG) == 0)
                    return EbfErrorRecover("semicolon ';' or new routine name");

                /* Define the original-form symbol as a zero constant. Its
                   value will be overwritten later, when we define the
                   replacement. */
                AssignSymbol(TokenValue, 0, CONSTANT_T);
                AddSymbolReplacementMapping(i, TokenValue);

                break;

            /* --------------------------------------------------------------------- */
            /*   Serial "yymmdd"                                                     */
            /* --------------------------------------------------------------------- */

            case SERIAL_CODE:
                GetNextToken();
                if ((TokenType != DQ_TT) || (C.Strlen(TokenText) != 6))
                {
                    Error("The serial number must be a 6-digit date in double-quotes");
                    PanicModeErrorRecovery(); return 0;
                }
                for (i = 0; i < 6; i++)
                {
                    if (!C.Isdigit(TokenText[i]))
                    {
                        Error("The serial number must be a 6-digit date in double-quotes");
                        PanicModeErrorRecovery(); return 0;
                    }
                }
                DirectsStrcpy(SerialCodeBuffer, TokenText);
                SerialCodeGivenInProgram = 1;
                break;

            /* --------------------------------------------------------------------- */
            /*   Statusline score/time                                               */
            /* --------------------------------------------------------------------- */

            case STATUSLINE_CODE:
                DirectiveKeywords.Enabled = 1;
                GetNextToken();
                DirectiveKeywords.Enabled = 0;
                if ((TokenType != DIR_KEYWORD_TT)
                    || ((TokenValue != SCORE_DK) && (TokenValue != TIME_DK)))
                    return EbfErrorRecover("'score' or 'time' after 'statusline'");
                if (TokenValue == SCORE_DK) StatuslineFlag = SCORE_STYLE;
                else StatuslineFlag = TIME_STYLE;
                break;

            /* --------------------------------------------------------------------- */
            /*   Stub routinename number-of-locals                                   */
            /* --------------------------------------------------------------------- */

            case STUB_CODE:
                /* The upcoming symbol is a definition; don't count it as a
                   top-level reference *to* the stub function. */
                DfDontNoteGlobalSymbols = 1;
                GetNextToken();
                DfDontNoteGlobalSymbols = 0;
                if (TokenType != SYMBOL_TT)
                    return EbfErrorRecover("routine name to stub");

                i = TokenValue; flag = 0;

                if ((Symbols[i].Flags & UNKNOWN_SFLAG) != 0)
                {
                    Symbols[i].Flags |= STUB_SFLAG;
                    flag = 1;
                }

                GetNextToken(); k = TokenValue;
                if (TokenType != NUMBER_TT)
                    return EbfErrorRecover("number of local variables");
                if ((k > 4) || (k < 0))
                {
                    Error("Must specify 0 to 4 local variables for 'Stub' routine");
                    k = 0;
                }

                if (flag != 0)
                {
                    /*  Give these parameter-receiving local variables names
                        for the benefit of the debugging information file,
                        and for assembly tracing to look sensible.
                        (We don't set local_variable.keywords because we're not
                        going to be parsing any code.)                               */

                    ClearLocalVariables();
                    if (k >= 1) AddLocalVariable("dummy1");
                    if (k >= 2) AddLocalVariable("dummy2");
                    if (k >= 3) AddLocalVariable("dummy3");
                    if (k >= 4) AddLocalVariable("dummy4");

                    AssignSymbol(i,
                        AssembleRoutineHeader(0, Symbols[i].Name, 0, i),
                        ROUTINE_T);

                    /*  Ensure the return value of a stubbed routine is false,
                        since this is necessary to make the library work properly    */

                    if (GlulxMode == 0)
                        Assemblez0(rfalse_zc);
                    else
                        Assembleg1(return_gc, ZeroOperand);

                    /*  Inhibit "local variable unused" warnings  */

                    for (i = 1; i <= k; i++) Variables[i].Usage = 1;
                    SequencePointFollows = 0;
                    AssembleRoutineEnd(0, GetTokenLocations());
                }
                break;

            /* --------------------------------------------------------------------- */
            /*   Switches switchblock                                                */
            /* (this directive is ignored if the -i switch was set at command line)  */
            /* --------------------------------------------------------------------- */

            case SWITCHES_CODE:
                DontEnterIntoSymbolTable = 1;
                GetNextToken();
                DontEnterIntoSymbolTable = 0;
                if (TokenType != UQ_TT)
                    return EbfErrorRecover("string of switches");
                if (IgnoreSwitchesSwitch == 0)
                {
                    if (ConstantMadeYet != 0)
                    {
                        Error("A 'Switches' directive must must come before the first constant definition");
                        break;
                    }
                    if (NoRoutines > 1)
                    {
                        /* The built-in Main__ routine is number zero. */
                        Error("A 'Switches' directive must come before the first routine definition.");
                        break;
                    }
                    ObsoleteWarning("the Switches directive is deprecated and may produce incorrect results. Use command-line arguments or header comments.");
                    Switches(TokenText, 0);                       /* see "inform.c" */
                }
                break;

            /* --------------------------------------------------------------------- */
            /*   System_file                                                         */
            /*                                                                       */
            /* Some files are declared as "system files": this information is used   */
            /* by Inform only to skip the definition of a routine X if the designer  */
            /* has indicated his intention to Replace X.                             */
            /* --------------------------------------------------------------------- */

            case SYSTEM_CODE:
                DeclareSystemfile(); break;                        /* see "files.c" */

            /* --------------------------------------------------------------------- */
            /*   Trace dictionary   [on/NUM]                                         */
            /*         objects      [on/NUM]                                         */
            /*         symbols      [on/NUM]                                         */
            /*         verbs        [on/NUM]                                         */
            /*                      [on/off/NUM]      {same as "assembly"}           */
            /*         assembly     [on/off/NUM]                                     */
            /*         expressions  [on/off/NUM]                                     */
            /*         lines        [on/off/NUM]      {not supported}                */
            /*         tokens       [on/off/NUM]                                     */
            /*         linker       [on/off/NUM]      {not supported}                */
            /*                                                                       */
            /* The first four trace commands immediately display a compiler table.   */
            /* The rest set or clear an ongoing trace.                               */
            /* --------------------------------------------------------------------- */

            case TRACE_CODE:
                Directives.Enabled = 0;
                TraceKeywords.Enabled = 1;
                GetNextToken();
                TraceKeywords.Enabled = 0;
                Directives.Enabled = 1;

                if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                {
                    /* "Trace;" */
                    PutTokenBack();
                    i = ASSEMBLY_TK;
                    trace_level = TL_ASM;
                    j = 1;
                    goto HandleTraceKeyword;
                }
                if (TokenType == NUMBER_TT)
                {
                    /* "Trace NUM;" */
                    i = ASSEMBLY_TK;
                    trace_level = TL_ASM;
                    j = TokenValue;
                    goto HandleTraceKeyword;
                }

                /* Anything else must be "Trace KEYWORD..." Remember that
                   'on' and 'off' are trace keywords. */

                if (TokenType != TRACE_KEYWORD_TT)
                    return EbfErrorRecover("debugging keyword");

                TraceKeywords.Enabled = 1;

                /* Note that "Trace verbs" doesn't affect list_verbs_setting.
                   It shows the grammar at this point in the code. Setting
                   list_verbs_setting shows the grammar at the end of
                   compilation.
                   Same goes for "Trace dictionary" and list_dict_setting, etc. */

                i = TokenValue;

                switch (i)
                {
                    case ASSEMBLY_TK:
                        trace_level = TL_ASM; break;
                    case EXPRESSIONS_TK:
                        trace_level = TL_EXPR; break;
                    case TOKENS_TK:
                        trace_level = TL_TOKENS; break;
                    case DICTIONARY_TK:
                    case SYMBOLS_TK:
                    case OBJECTS_TK:
                    case VERBS_TK:
                        /* show a table rather than changing any trace level */
                        trace_level = TL_NULL; break;
                    case LINES_TK:
                        /* never implemented */
                        trace_level = TL_NULL; break;
                    case LINKER_TK:
                        /* no longer implemented */
                        trace_level = TL_NULL; break;
                    default:
                        /* default to "Trace assembly" */
                        PutTokenBack();
                        trace_level = TL_ASM; break;
                }

                j = 1;
                GetNextToken();
                if ((TokenType == SEP_TT) &&
                    (TokenValue == SEMICOLON_SEP))
                {
                    PutTokenBack();
                }
                else if (TokenType == NUMBER_TT)
                {
                    j = TokenValue;
                }
                else if ((TokenType == TRACE_KEYWORD_TT) && (TokenValue == ON_TK))
                {
                    j = 1;
                }
                else if ((TokenType == TRACE_KEYWORD_TT) && (TokenValue == OFF_TK))
                {
                    j = 0;
                }
                else
                {
                    PutTokenBack();
                }

                TraceKeywords.Enabled = 0;

            HandleTraceKeyword:

                if (i == LINES_TK || i == LINKER_TK)
                {
                    WarningNamed("Trace option is not supported:", TraceKeywords.Keywords[i]);
                    break;
                }

                if (trace_level == TL_NULL && j == 0)
                {
                    WarningNamed("Trace directive to display table at 'off' level has no effect: table", TraceKeywords.Keywords[i]);
                    break;
                }

                switch (i)
                {
                    case DICTIONARY_TK: ShowDictionary(j); break;
                    case OBJECTS_TK: ListObjectTree(); break;
                    case SYMBOLS_TK: ListSymbols(j); break;
                    case VERBS_TK: ListVerbTable(); break;
                    default:
                        switch (trace_level)
                        {
                            case TL_ASM: AsmTraceLevel = j; break;
                            case TL_EXPR: ExprTraceLevel = j; break;
                            case TL_TOKENS: TokensTraceLevel = j; break;
                        }
                        break;
                }
                break;

            /* --------------------------------------------------------------------- */
            /*   Undef symbol                                                        */
            /* --------------------------------------------------------------------- */

            case UNDEF_CODE:
                GetNextToken();
                if (TokenType != SYMBOL_TT)
                    return EbfErrorRecover("symbol name");

                if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0)
                {
                    break; /* undef'ing an undefined constant is okay */
                }

                if (Symbols[TokenValue].Type != CONSTANT_T)
                {
                    ErrorNamed("Cannot Undef a symbol which is not a defined constant:", Symbols[TokenValue].Name);
                    break;
                }

                if (DebugfileSwitch != 0)
                {
                    WriteDebugUndef(TokenValue);
                }
                /* We remove it from the symbol table. But previous uses of the symbol
                   were valid, so we don't set neverused true. We also mark it
                   USED so that it can't trigger "symbol not used" warnings. */
                EndSymbolScope(TokenValue, 0);
                Symbols[TokenValue].Flags |= USED_SFLAG;
                break;

            /* --------------------------------------------------------------------- */
            /*   Verb ...                                                            */
            /* --------------------------------------------------------------------- */

            case VERB_CODE: MakeVerb(); return 0;             /* see "tables.c" */

            /* --------------------------------------------------------------------- */
            /*   Version <number>                                                    */
            /* --------------------------------------------------------------------- */

            case VERSION_CODE:

                {
                    AssemblyOperand AO1;
                    AO1 = ParseExpression(CONSTANT_CONTEXT);
                    /* If a version has already been set on the command line,
                       that overrides this. */
                    if (VersionSetSwitch != 0)
                    {
                        Warning("The Version directive was overridden by a command-line argument.");
                        break;
                    }

                    if (AO1.Marker != 0)
                    {
                        Error("A definite value must be given as version number.");
                        break;
                    }
                    else if (NoRoutines > 1)
                    {
                        /* The built-in Main__ routine is number zero. */
                        Error("A 'Version' directive must come before the first routine definition.");
                        break;
                    }
                    else if (GlulxMode != 0)
                    {
                        Warning("The Version directive does not work in Glulx. Use -vX.Y.Z instead, as either a command-line argument or a header comment.");
                        break;
                    }
                    else
                    {
                        int debtok;
                        i = AO1.Value;
                        if ((i < 3) || (i > 8))
                        {
                            Error("The version number must be in the range 3 to 8");
                            break;
                        }
                        ObsoleteWarning("the Version directive is deprecated and may produce incorrect results. Use -vN instead, as either a command-line argument or a header comment.");
                        SelectVersion(i);
                        /* We must now do a small dance to reset the DICT_ENTRY_BYTES
                           constant, which was defined at startup based on the Z-code
                           version.
                           The calculation here is repeated from select_target(). */
                        DICT_ENTRY_BYTE_LENGTH = ((VersionNumber == 3) ? 7 : 9) - (ZCODE_LESS_DICT_DATA != 0 ? 1 : 0);
                        debtok = GetSymbolIndex("DICT_ENTRY_BYTES");
                        if (debtok >= 0 && (Symbols[debtok].Flags & UNKNOWN_SFLAG) == 0)
                        {
                            if ((Symbols[debtok].Flags & REDEFINABLE_SFLAG) == 0)
                            {
                                Warning("The DICT_ENTRY_BYTES symbol is not marked redefinable");
                            }
                            /* Redefine the symbol... */
                            AssignSymbol(debtok, DICT_ENTRY_BYTE_LENGTH, CONSTANT_T);
                        }
                    }
                }
                break;                                             /* see "inform.c" */

            /* --------------------------------------------------------------------- */
            /*   Zcharacter table <num> ...                                          */
            /*   Zcharacter table + <num> ...                                        */
            /*   Zcharacter terminating <num> ...                                    */
            /*   Zcharacter <string> <string> <string>                               */
            /*   Zcharacter <char>                                                   */
            /* --------------------------------------------------------------------- */

            case ZCHARACTER_CODE:

                if (GlulxMode != 0)
                {
                    Error("The Zcharacter directive has no meaning in Glulx.");
                    PanicModeErrorRecovery(); return 0;
                }

                if (VersionNumber < 5)
                {
                    Error("The Zcharacter directive requires Z-machine version 5 or later.");
                    PanicModeErrorRecovery(); return 0;
                }

                DirectiveKeywords.Enabled = 1;
                GetNextToken();
                DirectiveKeywords.Enabled = 0;

                switch (TokenType)
                {
                    case DQ_TT:
                        flag = SetCurrentOptionPrecedence(OPT_ZALPHABET, 0);
                        /* The 0 is a dummy value. We just want to know if the
                           option has been set already. */
                        if (flag != 0)
                            NewAlphabet(TokenText, 0);
                        GetNextToken();
                        if (TokenType != DQ_TT)
                            return EbfErrorRecover("double-quoted alphabet string");
                        if (flag != 0)
                            NewAlphabet(TokenText, 1);
                        GetNextToken();
                        if (TokenType != DQ_TT)
                            return EbfErrorRecover("double-quoted alphabet string");
                        if (flag != 0)
                            NewAlphabet(TokenText, 2);
                        break;

                    case SQ_TT:
                        MapNewZchar(TextToUnicode(TokenText));
                        if (TokenText[TextualFormLength] != 0)
                            return EbfErrorRecover("single character value");
                        break;

                    case DIR_KEYWORD_TT:
                        switch (TokenValue)
                        {
                            case TABLE_DK:
                                {
                                    int plus_flag = 0;
                                    flag = SetCurrentOptionPrecedence(OPT_ZCHAR_TABLE, 0);
                                    /* The 0 is a dummy value. We just want to know if the
                                       option has been set already. */
                                    GetNextToken();
                                    if ((TokenType == SEP_TT) && (TokenValue == PLUS_SEP))
                                    {
                                        plus_flag = 1;
                                        GetNextToken();
                                    }
                                    while ((TokenType != SEP_TT) || (TokenValue != SEMICOLON_SEP))
                                    {
                                        switch (TokenType)
                                        {
                                            case NUMBER_TT:
                                                if (flag != 0)
                                                    NewZsciiCharacter(TokenValue, plus_flag);
                                                plus_flag = 1;
                                                break;
                                            case SQ_TT:
                                                j = TextToUnicode(TokenText);
                                                if (flag != 0)
                                                    NewZsciiCharacter(j, plus_flag);
                                                if (TokenText[TextualFormLength] != 0)
                                                    return EbfErrorRecover("single character value");
                                                plus_flag = 1;
                                                break;
                                            default:
                                                return EbfErrorRecover("character or Unicode number");
                                        }
                                        GetNextToken();
                                    }
                                    if (flag != 0 && plus_flag != 0) NewZsciiFinished();
                                    PutTokenBack();
                                }
                                break;
                            case TERMINATING_DK:
                                GetNextToken();
                                while ((TokenType != SEP_TT) || (TokenValue != SEMICOLON_SEP))
                                {
                                    switch (TokenType)
                                    {
                                        case NUMBER_TT:
                                            TerminatingCharacters[NoTermcs++]
                                                = TokenValue;
                                            break;
                                        default:
                                            return EbfErrorRecover("ZSCII number");
                                    }
                                    GetNextToken();
                                }
                                PutTokenBack();
                                break;
                            default:
                                return EbfErrorRecover("'table', 'terminating', a string or a constant");
                        }
                        break;
                    default:
                        return EbfErrorRecover("three alphabet strings, a 'table' or 'terminating' command or a single character");
                }
                break;

                /* ===================================================================== */

        }

        /* We are now at the end of a syntactically valid directive. It
           should be terminated by a semicolon. */

        GetNextToken();
        if ((TokenType != SEP_TT) || (TokenValue != SEMICOLON_SEP))
        {
            EbfCurtokenError("';'");
            /* Put the non-semicolon back. We will continue parsing from
               that point, in hope that it's the start of a new directive.
               (This recovers cleanly from a missing semicolon at the end
               of a directive. It's not so clean if the directive *does*
               end with a semicolon, but there's extra garbage before it.) */
            PutTokenBack();
        }
        return 0;
    }

    /* ========================================================================= */
    /*   Data structure management routines                                      */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>init_directs_vars</c>.</summary>
    internal void InitDirectsVars()
    {
    }

    /// <summary>C: <c>directs_begin_pass</c>.</summary>
    internal void DirectsBeginPass()
    {
        NoRoutines = 0;
        NoNamedRoutines = 0;
        NoTermcs = 0;
        ConstantMadeYet = 0;
        IfdefSp = 0;
    }

    /// <summary>C: <c>directs_allocate_arrays</c>.</summary>
    internal void DirectsAllocateArrays()
    {
    }

    /// <summary>C: <c>directs_free_arrays</c>.</summary>
    internal void DirectsFreeArrays()
    {
    }
}
