// Ported from Inform 6.45: states.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

/* ------------------------------------------------------------------------- */
/*   "states" :  Statement translator                                        */
/* ------------------------------------------------------------------------- */

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>static match_colon</c>.</summary>
    internal int MatchColon()
    {
        GetNextToken();
        if (TokenType == SEP_TT)
        {
            if (TokenValue == SEMICOLON_SEP)
                Warning("Unlike C, Inform uses ':' to divide parts of a 'for' loop specification: replacing ';' with ':'");
            else
                if (TokenValue != COLON_SEP)
                {
                    EbfCurtokenError("':'");
                    PanicModeErrorRecovery();
                    return 0;
                }
        }
        else
        {
            EbfCurtokenError("':'");
            PanicModeErrorRecovery();
            return 0;
        }
        return 1;
    }

    /// <summary>C: <c>static match_open_bracket</c>.</summary>
    internal void MatchOpenBracket()
    {
        GetNextToken();
        if ((TokenType == SEP_TT) && (TokenValue == OPENB_SEP)) return;
        PutTokenBack();
        EbfCurtokenError("'('");
    }

    /// <summary>C: <c>match_close_bracket</c>.</summary>
    internal void MatchCloseBracket()
    {
        GetNextToken();
        if ((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP)) return;
        PutTokenBack();
        EbfCurtokenError("')'");
    }

    /// <summary>C: <c>static parse_action</c>.</summary>
    internal void ParseAction()
    {
        int level = 1, args = 0, codegen_action;
        AssemblyOperand AO, AO2, AO3, AO4, AO5;

        /* An action statement has the form <ACTION NOUN SECOND, ACTOR>
           or <<ACTION NOUN SECOND, ACTOR>>. It simply compiles into a call
           to R_Process() with those four arguments. (The latter form,
           with double brackets, means "return true afterwards".)

           The R_Process() function should be supplied by the library,
           although a stub is defined in the veneer.

           The NOUN, SECOND, and ACTOR arguments are optional. If not
           supplied, R_Process() will be called with fewer arguments.
           (But if you supply ACTOR, it must be preceded by a comma.
           <ACTION, ACTOR> is equivalent to <ACTION 0 0, ACTOR>.)

           To complicate life, the ACTION argument may be a bare action
           name or a parenthesized expression. (So <Take> is equivalent
           to <(##Take)>.) We have to peek at the first token, checking
           whether it's an open-paren, to distinguish these cases.

           You may ask why the ACTOR argument is last; the "natural"
           Inform ordering would be "<floyd, take ball>". True! Sadly,
           Inform's lexer isn't smart enough to parse this consistently,
           so we can't do it.
        */

        DontEnterIntoSymbolTable = 1;
        GetNextToken();
        if ((TokenType == SEP_TT) && (TokenValue == LESS_SEP))
        {
            level = 2; GetNextToken();
        }
        DontEnterIntoSymbolTable = 0;

        /* Peek at the next token; see if it's an open-paren. */
        if ((TokenType == SEP_TT) && (TokenValue == OPENB_SEP))
        {
            PutTokenBack();
            AO2 = ParseExpression(ACTION_Q_CONTEXT);
            codegen_action = 1;
        }
        else
        {
            if (TokenType != UQ_TT)
            {
                EbfCurtokenError("name of action");
            }
            codegen_action = 0;
            AO2 = ActionOfName(TokenText);
        }

        GetNextToken();
        AO3 = ZeroOperand;
        AO4 = ZeroOperand;
        AO5 = ZeroOperand;
        if (!((TokenType == SEP_TT) && (TokenValue == GREATER_SEP || TokenValue == COMMA_SEP)))
        {
            PutTokenBack();
            args = 1;
            AO3 = ParseExpression(ACTION_Q_CONTEXT);

            GetNextToken();
        }
        if (!((TokenType == SEP_TT) && (TokenValue == GREATER_SEP || TokenValue == COMMA_SEP)))
        {
            PutTokenBack();
            args = 2;
            AO4 = ParseExpression(QUANTITY_CONTEXT);
            GetNextToken();
        }
        if (!((TokenType == SEP_TT) && (TokenValue == GREATER_SEP || TokenValue == COMMA_SEP)))
        {
            EbfCurtokenError("',' or '>'");
        }

        if ((TokenType == SEP_TT) && (TokenValue == COMMA_SEP))
        {
            if (GlulxMode == 0 && (VersionNumber < 4))
            {
                Error("<x, y> syntax is not available in Z-code V3 or earlier");
            }
            args = 3;
            AO5 = ParseExpression(QUANTITY_CONTEXT);
            GetNextToken();
            if (!((TokenType == SEP_TT) && (TokenValue == GREATER_SEP)))
            {
                EbfCurtokenError("'>'");
            }
        }

        if (level == 2)
        {
            GetNextToken();
            if (!((TokenType == SEP_TT) && (TokenValue == GREATER_SEP)))
            {
                PutTokenBack();
                EbfCurtokenError("'>>'");
            }
        }

        if (GlulxMode == 0)
        {

            AO = VeneerRoutine(R_Process_VR);

            switch (args)
            {
                case 0:
                    if (codegen_action != 0) AO2 = CodeGenerate(AO2, QUANTITY_CONTEXT, -1);
                    if (VersionNumber >= 5)
                        Assemblez2(call_2n_zc, AO, AO2);
                    else
                        if (VersionNumber == 4)
                            Assemblez2To(call_vs_zc, AO, AO2, TempVar1);
                        else
                            Assemblez2To(call_zc, AO, AO2, TempVar1);
                    break;
                case 1:
                    AO3 = CodeGenerate(AO3, QUANTITY_CONTEXT, -1);
                    if (codegen_action != 0) AO2 = CodeGenerate(AO2, QUANTITY_CONTEXT, -1);
                    if (VersionNumber >= 5)
                        Assemblez3(call_vn_zc, AO, AO2, AO3);
                    else
                        if (VersionNumber == 4)
                            Assemblez3To(call_vs_zc, AO, AO2, AO3, TempVar1);
                        else
                            Assemblez3To(call_zc, AO, AO2, AO3, TempVar1);
                    break;
                case 2:
                    AO4 = CodeGenerate(AO4, QUANTITY_CONTEXT, -1);
                    AO3 = CodeGenerate(AO3, QUANTITY_CONTEXT, -1);
                    if (codegen_action != 0) AO2 = CodeGenerate(AO2, QUANTITY_CONTEXT, -1);
                    if (VersionNumber >= 5)
                        Assemblez4(call_vn_zc, AO, AO2, AO3, AO4);
                    else
                        if (VersionNumber == 4)
                            Assemblez4To(call_vs_zc, AO, AO2, AO3, AO4, TempVar1);
                        else
                            Assemblez4To(call_zc, AO, AO2, AO3, AO4, TempVar1);
                    break;
                case 3:
                    AO5 = CodeGenerate(AO5, QUANTITY_CONTEXT, -1);
                    AO4 = CodeGenerate(AO4, QUANTITY_CONTEXT, -1);
                    AO3 = CodeGenerate(AO3, QUANTITY_CONTEXT, -1);
                    if (codegen_action != 0) AO2 = CodeGenerate(AO2, QUANTITY_CONTEXT, -1);
                    if (VersionNumber >= 5)
                        Assemblez5(call_vn2_zc, AO, AO2, AO3, AO4, AO5);
                    else
                        if (VersionNumber == 4)
                            Assemblez5To(call_vs2_zc, AO, AO2, AO3, AO4, AO5, TempVar1);
                    /* if V3 or earlier, we've already displayed an error */
                    break;
            }

            if (level == 2) Assemblez0(rtrue_zc);

        }
        else
        {

            AO = VeneerRoutine(R_Process_VR);

            switch (args)
            {

                case 0:
                    if (codegen_action != 0)
                        AO2 = CodeGenerate(AO2, QUANTITY_CONTEXT, -1);
                    AssemblegCall1(AO, AO2, ZeroOperand);
                    break;

                case 1:
                    AO3 = CodeGenerate(AO3, QUANTITY_CONTEXT, -1);
                    if (codegen_action != 0)
                        AO2 = CodeGenerate(AO2, QUANTITY_CONTEXT, -1);
                    AssemblegCall2(AO, AO2, AO3, ZeroOperand);
                    break;

                case 2:
                    AO4 = CodeGenerate(AO4, QUANTITY_CONTEXT, -1);
                    AO3 = CodeGenerate(AO3, QUANTITY_CONTEXT, -1);
                    if (codegen_action != 0)
                        AO2 = CodeGenerate(AO2, QUANTITY_CONTEXT, -1);
                    AssemblegCall3(AO, AO2, AO3, AO4, ZeroOperand);
                    break;

                case 3:
                    AO5 = CodeGenerate(AO5, QUANTITY_CONTEXT, -1);
                    if (!((AO5.Type == LOCALVAR_OT) && (AO5.Value == 0)))
                        AssemblegStore(StackPointer, AO5);
                    AO4 = CodeGenerate(AO4, QUANTITY_CONTEXT, -1);
                    if (!((AO4.Type == LOCALVAR_OT) && (AO4.Value == 0)))
                        AssemblegStore(StackPointer, AO4);
                    AO3 = CodeGenerate(AO3, QUANTITY_CONTEXT, -1);
                    if (!((AO3.Type == LOCALVAR_OT) && (AO3.Value == 0)))
                        AssemblegStore(StackPointer, AO3);
                    if (codegen_action != 0)
                        AO2 = CodeGenerate(AO2, QUANTITY_CONTEXT, -1);
                    if (!((AO2.Type == LOCALVAR_OT) && (AO2.Value == 0)))
                        AssemblegStore(StackPointer, AO2);
                    Assembleg3(call_gc, AO, FourOperand, ZeroOperand);
                    break;
            }

            if (level == 2)
                Assembleg1(return_gc, OneOperand);

        }
    }

    /// <summary>C: <c>parse_label</c>.</summary>
    internal int ParseLabel()
    {
        GetNextToken();

        if ((TokenType == SYMBOL_TT) &&
            (Symbols[TokenValue].Type == LABEL_T))
        {
            Symbols[TokenValue].Flags |= USED_SFLAG;
            return Symbols[TokenValue].Value;
        }

        if ((TokenType == SYMBOL_TT) && (Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0)
        {
            int label = AllocLabel();
            AssignSymbol(TokenValue, label, LABEL_T);
            DefineSymbolLabel(TokenValue);
            Symbols[TokenValue].Flags |= CHANGE_SFLAG + USED_SFLAG;
            return Symbols[TokenValue].Value;
        }

        EbfCurtokenError("label name");
        return 0;
    }

    /// <summary>C: <c>static parse_print_z</c>.</summary>
    internal void ParsePrintZ(int finally_return)
    {
        int count = 0; AssemblyOperand AO = default;

        /*  print <printlist> -------------------------------------------------- */
        /*  print_ret <printlist> ---------------------------------------------- */
        /*  <literal-string> --------------------------------------------------- */
        /*                                                                       */
        /*  <printlist> is a comma-separated list of items:                      */
        /*                                                                       */
        /*       <literal-string>                                                */
        /*       <other-expression>                                              */
        /*       (char) <expression>                                             */
        /*       (address) <expression>                                          */
        /*       (string) <expression>                                           */
        /*       (a) <expression>                                                */
        /*       (the) <expression>                                              */
        /*       (The) <expression>                                              */
        /*       (name) <expression>                                             */
        /*       (number) <expression>                                           */
        /*       (property) <expression>                                         */
        /*       (<routine>) <expression>                                        */
        /*       (object) <expression>     (for use in low-level code only)      */
        /* --------------------------------------------------------------------- */

        do
        {
            AI.Text = TokenText;
            if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)) break;
            switch (TokenType)
            {
                case DQ_TT:
                    if (TokenText[0] == '^' && TokenText[1] == 0)
                    {
                        /* The string "^" is always a simple newline. */
                        Assemblez0(new_line_zc);
                        break;
                    }
                    if (C.Strlen(TokenText) > ZCODE_MAX_INLINE_STRING)
                    {
                        INITAOT(ref AO, LONG_CONSTANT_OT);
                        AO.Marker = STRING_MV;
                        AO.Value = CompileString(TokenText, STRCTX_GAME);
                        Assemblez1(print_paddr_zc, AO);
                        if (finally_return != 0)
                        {
                            GetNextToken();
                            if ((TokenType == SEP_TT)
                                && (TokenValue == SEMICOLON_SEP))
                            {
                                Assemblez0(new_line_zc);
                                Assemblez0(rtrue_zc);
                                return;
                            }
                            PutTokenBack();
                        }
                        break;
                    }
                    if (finally_return != 0)
                    {
                        GetNextToken();
                        if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                        {
                            Assemblez0(print_ret_zc); return;
                        }
                        PutTokenBack();
                    }
                    Assemblez0(print_zc);
                    break;

                case SEP_TT:
                    if (TokenValue == OPENB_SEP)
                    {
                        MiscKeywords.Enabled = 1;
                        GetNextToken();
                        GetNextToken();
                        if ((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP))
                        {
                            AssemblyOperand AO1;

                            PutTokenBack(); PutTokenBack();
                            LocalVariables.Enabled = 0;
                            GetNextToken();
                            MiscKeywords.Enabled = 0;
                            LocalVariables.Enabled = 1;

                            if ((TokenType == STATEMENT_TT)
                                && (TokenValue == STRING_CODE))
                            {
                                TokenType = MISC_KEYWORD_TT;
                                TokenValue = STRING_MK;
                            }

                            switch (TokenType)
                            {
                                case MISC_KEYWORD_TT:
                                    switch (TokenValue)
                                    {
                                        case CHAR_MK:
                                            if (RuntimeErrorCheckingSwitch != 0)
                                            {
                                                AO = VeneerRoutine(RT__ChPrintC_VR);
                                                goto PrintByRoutine;
                                            }
                                            GetNextToken();
                                            AO1 = CodeGenerate(
                                                ParseExpression(QUANTITY_CONTEXT),
                                                QUANTITY_CONTEXT, -1);
                                            Assemblez1(print_char_zc, AO1);
                                            goto PrintTermDone;
                                        case ADDRESS_MK:
                                            if (RuntimeErrorCheckingSwitch != 0)
                                            {
                                                AO = VeneerRoutine(RT__ChPrintA_VR);
                                                goto PrintByRoutine;
                                            }
                                            GetNextToken();
                                            AO1 = CodeGenerate(
                                                ParseExpression(QUANTITY_CONTEXT),
                                                QUANTITY_CONTEXT, -1);
                                            Assemblez1(print_addr_zc, AO1);
                                            goto PrintTermDone;
                                        case STRING_MK:
                                            if (RuntimeErrorCheckingSwitch != 0)
                                            {
                                                AO = VeneerRoutine(RT__ChPrintS_VR);
                                                goto PrintByRoutine;
                                            }
                                            GetNextToken();
                                            AO1 = CodeGenerate(
                                                ParseExpression(QUANTITY_CONTEXT),
                                                QUANTITY_CONTEXT, -1);
                                            Assemblez1(print_paddr_zc, AO1);
                                            goto PrintTermDone;
                                        case OBJECT_MK:
                                            if (RuntimeErrorCheckingSwitch != 0)
                                            {
                                                AO = VeneerRoutine(RT__ChPrintO_VR);
                                                goto PrintByRoutine;
                                            }
                                            GetNextToken();
                                            AO1 = CodeGenerate(
                                                ParseExpression(QUANTITY_CONTEXT),
                                                QUANTITY_CONTEXT, -1);
                                            Assemblez1(print_obj_zc, AO1);
                                            goto PrintTermDone;
                                        case THE_MK:
                                            AO = VeneerRoutine(DefArt_VR);
                                            goto PrintByRoutine;
                                        case AN_MK:
                                        case A_MK:
                                            AO = VeneerRoutine(InDefArt_VR);
                                            goto PrintByRoutine;
                                        case CAP_THE_MK:
                                            AO = VeneerRoutine(CDefArt_VR);
                                            goto PrintByRoutine;
                                        case CAP_A_MK:
                                            AO = VeneerRoutine(CInDefArt_VR);
                                            goto PrintByRoutine;
                                        case NAME_MK:
                                            AO = VeneerRoutine(PrintShortName_VR);
                                            goto PrintByRoutine;
                                        case NUMBER_MK:
                                            AO = VeneerRoutine(EnglishNumber_VR);
                                            goto PrintByRoutine;
                                        case PROPERTY_MK:
                                            AO = VeneerRoutine(Print__Pname_VR);
                                            goto PrintByRoutine;
                                        default:
                                            ErrorNamed("A reserved word was used as a print specification:",
                                                TokenText);
                                            break;
                                    }
                                    break;

                                case SYMBOL_TT:
                                    if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0)
                                    {
                                        INITAOT(ref AO, LONG_CONSTANT_OT);
                                        AO.Value = TokenValue;
                                        AO.Marker = SYMBOL_MV;
                                        AO.Symindex = TokenValue;
                                    }
                                    else
                                    {
                                        INITAOT(ref AO, LONG_CONSTANT_OT);
                                        AO.Value = Symbols[TokenValue].Value;
                                        AO.Marker = IROUTINE_MV;
                                        AO.Symindex = TokenValue;
                                        if (Symbols[TokenValue].Type != ROUTINE_T)
                                            EbfCurtokenError("printing routine name");
                                    }
                                    Symbols[TokenValue].Flags |= USED_SFLAG;
                                    goto PrintByRoutine;

                                default:
                                    EbfCurtokenError("print specification");
                                    GetNextToken();
                                    Assemblez1(print_num_zc,
                                        CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                                            QUANTITY_CONTEXT, -1));
                                    goto PrintTermDone;
                            }
                            goto NotPrintSpecification;

                            // In upstream this label is inside the SYMBOL_TT case above.
                        PrintByRoutine:

                            GetNextToken();
                            if (VersionNumber >= 5)
                                Assemblez2(call_2n_zc, AO,
                                    CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                                        QUANTITY_CONTEXT, -1));
                            else if (VersionNumber == 4)
                                Assemblez2To(call_vs_zc, AO,
                                    CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                                        QUANTITY_CONTEXT, -1), TempVar1);
                            else
                                Assemblez2To(call_zc, AO,
                                    CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                                        QUANTITY_CONTEXT, -1), TempVar1);
                            goto PrintTermDone;
                        }
                    NotPrintSpecification:
                        PutTokenBack(); PutTokenBack(); PutTokenBack();
                        MiscKeywords.Enabled = 0;
                        Assemblez1(print_num_zc,
                            CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                                QUANTITY_CONTEXT, -1));
                        break;
                    }
                    /* Fall through */
                    goto default;

                default:
                    PutTokenBack(); MiscKeywords.Enabled = 0;
                    Assemblez1(print_num_zc,
                        CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                            QUANTITY_CONTEXT, -1));
                    break;
            }

        PrintTermDone: MiscKeywords.Enabled = 0;

            count++;
            GetNextToken();
            if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)) break;
            if ((TokenType != SEP_TT) || (TokenValue != COMMA_SEP))
            {
                EbfCurtokenError("comma");
                PanicModeErrorRecovery(); return;
            }
            else GetNextToken();
        } while (true);

        if (count == 0) EbfCurtokenError("something to print");
        if (finally_return != 0)
        {
            Assemblez0(new_line_zc);
            Assemblez0(rtrue_zc);
        }
    }

    /// <summary>C: <c>static parse_print_g</c>.</summary>
    internal void ParsePrintG(int finally_return)
    {
        int count = 0; AssemblyOperand AO = default, AO2 = default;

        /*  print <printlist> -------------------------------------------------- */
        /*  print_ret <printlist> ---------------------------------------------- */
        /*  <literal-string> --------------------------------------------------- */
        /*                                                                       */
        /*  <printlist> is a comma-separated list of items:                      */
        /*                                                                       */
        /*       <literal-string>                                                */
        /*       <other-expression>                                              */
        /*       (char) <expression>                                             */
        /*       (address) <expression>                                          */
        /*       (string) <expression>                                           */
        /*       (a) <expression>                                                */
        /*       (A) <expression>                                                */
        /*       (the) <expression>                                              */
        /*       (The) <expression>                                              */
        /*       (name) <expression>                                             */
        /*       (number) <expression>                                           */
        /*       (property) <expression>                                         */
        /*       (<routine>) <expression>                                        */
        /*       (object) <expression>     (for use in low-level code only)      */
        /* --------------------------------------------------------------------- */

        do
        {
            if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)) break;
            switch (TokenType)
            {
                case DQ_TT:
                    if (TokenText[0] == '^' && TokenText[1] == 0)
                    {
                        /* The string "^" is always a simple newline. */
                        INITAOTV(ref AO, BYTECONSTANT_OT, 0x0A);
                        Assembleg1(streamchar_gc, AO);
                        break;
                    }
                    /* We can't compile a string into the instruction,
                       so this always goes into the string area. */
                    {
                        INITAOT(ref AO, CONSTANT_OT);
                        AO.Marker = STRING_MV;
                        AO.Value = CompileString(TokenText, STRCTX_GAME);
                        Assembleg1(streamstr_gc, AO);
                        if (finally_return != 0)
                        {
                            GetNextToken();
                            if ((TokenType == SEP_TT)
                                && (TokenValue == SEMICOLON_SEP))
                            {
                                INITAOTV(ref AO, BYTECONSTANT_OT, 0x0A);
                                Assembleg1(streamchar_gc, AO);
                                INITAOTV(ref AO, BYTECONSTANT_OT, 1);
                                Assembleg1(return_gc, AO);
                                return;
                            }
                            PutTokenBack();
                        }
                        break;
                    }

                case SEP_TT:
                    if (TokenValue == OPENB_SEP)
                    {
                        MiscKeywords.Enabled = 1;
                        GetNextToken();
                        GetNextToken();
                        if ((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP))
                        {
                            AssemblyOperand AO1;

                            PutTokenBack(); PutTokenBack();
                            LocalVariables.Enabled = 0;
                            GetNextToken();
                            MiscKeywords.Enabled = 0;
                            LocalVariables.Enabled = 1;

                            if ((TokenType == STATEMENT_TT)
                                && (TokenValue == STRING_CODE))
                            {
                                TokenType = MISC_KEYWORD_TT;
                                TokenValue = STRING_MK;
                            }

                            switch (TokenType)
                            {
                                case MISC_KEYWORD_TT:
                                    switch (TokenValue)
                                    {
                                        case CHAR_MK:
                                            if (RuntimeErrorCheckingSwitch != 0)
                                            {
                                                AO = VeneerRoutine(RT__ChPrintC_VR);
                                                goto PrintByRoutine;
                                            }
                                            GetNextToken();
                                            AO1 = CodeGenerate(
                                                ParseExpression(QUANTITY_CONTEXT),
                                                QUANTITY_CONTEXT, -1);
                                            if (IsConstantOt(AO1.Type) != 0 && AO1.Marker == 0)
                                            {
                                                if (AO1.Value >= 0 && AO1.Value < 0x100)
                                                    Assembleg1(streamchar_gc, AO1);
                                                else
                                                    Assembleg1(streamunichar_gc, AO1);
                                            }
                                            else
                                            {
                                                Assembleg1(streamunichar_gc, AO1);
                                            }
                                            goto PrintTermDone;
                                        case ADDRESS_MK:
                                            if (RuntimeErrorCheckingSwitch != 0)
                                                AO = VeneerRoutine(RT__ChPrintA_VR);
                                            else
                                                AO = VeneerRoutine(Print__Addr_VR);
                                            goto PrintByRoutine;
                                        case STRING_MK:
                                            if (RuntimeErrorCheckingSwitch != 0)
                                            {
                                                AO = VeneerRoutine(RT__ChPrintS_VR);
                                                goto PrintByRoutine;
                                            }
                                            GetNextToken();
                                            AO1 = CodeGenerate(
                                                ParseExpression(QUANTITY_CONTEXT),
                                                QUANTITY_CONTEXT, -1);
                                            Assembleg1(streamstr_gc, AO1);
                                            goto PrintTermDone;
                                        case OBJECT_MK:
                                            if (RuntimeErrorCheckingSwitch != 0)
                                            {
                                                AO = VeneerRoutine(RT__ChPrintO_VR);
                                                goto PrintByRoutine;
                                            }
                                            GetNextToken();
                                            AO1 = CodeGenerate(
                                                ParseExpression(QUANTITY_CONTEXT),
                                                QUANTITY_CONTEXT, -1);
                                            INITAOT(ref AO2, BYTECONSTANT_OT);
                                            AO2.Value = GOBJFIELD_NAME();
                                            Assembleg3(aload_gc, AO1, AO2,
                                                StackPointer);
                                            Assembleg1(streamstr_gc, StackPointer);
                                            goto PrintTermDone;
                                        case THE_MK:
                                            AO = VeneerRoutine(DefArt_VR);
                                            goto PrintByRoutine;
                                        case AN_MK:
                                        case A_MK:
                                            AO = VeneerRoutine(InDefArt_VR);
                                            goto PrintByRoutine;
                                        case CAP_THE_MK:
                                            AO = VeneerRoutine(CDefArt_VR);
                                            goto PrintByRoutine;
                                        case CAP_A_MK:
                                            AO = VeneerRoutine(CInDefArt_VR);
                                            goto PrintByRoutine;
                                        case NAME_MK:
                                            AO = VeneerRoutine(PrintShortName_VR);
                                            goto PrintByRoutine;
                                        case NUMBER_MK:
                                            AO = VeneerRoutine(EnglishNumber_VR);
                                            goto PrintByRoutine;
                                        case PROPERTY_MK:
                                            AO = VeneerRoutine(Print__Pname_VR);
                                            goto PrintByRoutine;
                                        default:
                                            ErrorNamed("A reserved word was used as a print specification:",
                                                TokenText);
                                            break;
                                    }
                                    break;

                                case SYMBOL_TT:
                                    if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0)
                                    {
                                        INITAOT(ref AO, CONSTANT_OT);
                                        AO.Value = TokenValue;
                                        AO.Marker = SYMBOL_MV;
                                        AO.Symindex = TokenValue;
                                    }
                                    else
                                    {
                                        INITAOT(ref AO, CONSTANT_OT);
                                        AO.Value = Symbols[TokenValue].Value;
                                        AO.Marker = IROUTINE_MV;
                                        AO.Symindex = TokenValue;
                                        if (Symbols[TokenValue].Type != ROUTINE_T)
                                            EbfCurtokenError("printing routine name");
                                    }
                                    Symbols[TokenValue].Flags |= USED_SFLAG;
                                    goto PrintByRoutine;

                                default:
                                    EbfCurtokenError("print specification");
                                    GetNextToken();
                                    Assembleg1(streamnum_gc,
                                        CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                                            QUANTITY_CONTEXT, -1));
                                    goto PrintTermDone;
                            }
                            goto NotPrintSpecification;

                            // In upstream this label is inside the SYMBOL_TT case above.
                        PrintByRoutine:

                            GetNextToken();
                            INITAOT(ref AO2, ZEROCONSTANT_OT);
                            AssemblegCall1(AO,
                                CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                                    QUANTITY_CONTEXT, -1),
                                AO2);
                            goto PrintTermDone;
                        }
                    NotPrintSpecification:
                        PutTokenBack(); PutTokenBack(); PutTokenBack();
                        MiscKeywords.Enabled = 0;
                        Assembleg1(streamnum_gc,
                            CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                                QUANTITY_CONTEXT, -1));
                        break;
                    }
                    /* Fall through */
                    goto default;

                default:
                    PutTokenBack(); MiscKeywords.Enabled = 0;
                    Assembleg1(streamnum_gc,
                        CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                            QUANTITY_CONTEXT, -1));
                    break;
            }

        PrintTermDone: MiscKeywords.Enabled = 0;

            count++;
            GetNextToken();
            if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)) break;
            if ((TokenType != SEP_TT) || (TokenValue != COMMA_SEP))
            {
                EbfCurtokenError("comma");
                PanicModeErrorRecovery(); return;
            }
            else GetNextToken();
        } while (true);

        if (count == 0) EbfCurtokenError("something to print");
        if (finally_return != 0)
        {
            INITAOTV(ref AO, BYTECONSTANT_OT, 0x0A);
            Assembleg1(streamchar_gc, AO);
            INITAOTV(ref AO, BYTECONSTANT_OT, 1);
            Assembleg1(return_gc, AO);
        }
    }

    /// <summary>
    /// C: <c>static parse_named_label_statements</c>. Parse any number of ".Label;" lines
    /// before a statement. Returns whether a statement can in fact follow.
    /// </summary>
    internal int ParseNamedLabelStatements()
    {
        while ((TokenType == SEP_TT) && (TokenValue == PROPERTY_SEP))
        {   /*  That is, a full stop, signifying a label  */

            GetNextToken();
            if (TokenType != SYMBOL_TT)
            {
                EbfCurtokenError("label name");
                return 1;
            }

            if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0)
            {
                int label = AllocLabel();
                AssignSymbol(TokenValue, label, LABEL_T);
                Symbols[TokenValue].Flags |= USED_SFLAG;
                AssembleLabelNo(label);
                DefineSymbolLabel(TokenValue);
            }
            else
            {
                if (Symbols[TokenValue].Type != LABEL_T)
                {
                    EbfCurtokenError("label name");
                    return 1;
                }
                if ((Symbols[TokenValue].Flags & CHANGE_SFLAG) != 0)
                {
                    Symbols[TokenValue].Flags &= ~(uint)CHANGE_SFLAG;
                    AssembleLabelNo(Symbols[TokenValue].Value);
                    DefineSymbolLabel(TokenValue);
                }
                else ErrorNamed("Duplicate definition of label:", TokenText);
            }

            GetNextToken();
            if ((TokenType != SEP_TT) || (TokenValue != SEMICOLON_SEP))
            {
                EbfCurtokenError("';'");
                PutTokenBack(); return 0;
            }

            /*  Interesting point of Inform grammar: a statement can only
                consist solely of a label when it is immediately followed
                by a "}".                                                    */

            GetNextToken();
            if ((TokenType == SEP_TT) && (TokenValue == CLOSE_BRACE_SEP))
            {
                PutTokenBack(); return 0;
            }
            /* The following line prevents labels from influencing the positions
               of sequence points. */
            StatementDebugLocation = GetTokenLocation();

            /* Another label might follow */
        }

        /* On with the statement */
        return 1;
    }

    /// <summary>C: <c>static parse_statement_z</c>.</summary>
    internal void ParseStatementZ(int break_label, int continue_label)
    {
        int ln = 0, ln2 = 0, ln3 = 0, ln4 = 0, flag = 0;
        int pre_unreach, labelexists;
        AssemblyOperand AO = default, AO2 = default, AO3 = default, AO4 = default;
        DebugLocation spare_debug_location1, spare_debug_location2;

        if ((TokenType == SEP_TT) && (TokenValue == HASH_SEP))
        {
            ParseDirective(1);
            ParseStatement(break_label, continue_label); return;
        }

        if ((TokenType == SEP_TT) && (TokenValue == AT_SEP))
        {
            ParseAssembly(); return;
        }

        if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)) return;

        if ((TokenType == SEP_TT) && (TokenValue == OPEN_BRACE_SEP))
        {
            PutTokenBack();
            ParseCodeBlock(break_label, continue_label, 0);
            return;
        }

        if (TokenType == DQ_TT)
        {
            ParsePrintZ(1); return;
        }

        if ((TokenType == SEP_TT) && (TokenValue == LESS_SEP))
        { ParseAction(); goto StatementTerminator; }

        if (TokenType == EOF_TT)
        { EbfCurtokenError("statement"); return; }

        /* If we don't see a keyword, this must be a function call or
           other expression-with-side-effects. */
        if (TokenType != STATEMENT_TT)
        {
            PutTokenBack();
            AO = ParseExpression(VOID_CONTEXT);
            CodeGenerate(AO, VOID_CONTEXT, -1);
            if (VivcFlag != 0) { PanicModeErrorRecovery(); return; }
            goto StatementTerminator;
        }

        Statements.Enabled = 0;

        switch (TokenValue)
        {
            /*  -------------------------------------------------------------------- */
            /*  box <string-1> ... <string-n> -------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case BOX_CODE:
                if (VersionNumber == 3)
                    Warning("The 'box' statement has no effect in a version 3 game");
                INITAOT(ref AO3, LONG_CONSTANT_OT);
                AO3.Value = BeginTableArray();
                AO3.Marker = ARRAY_MV;
                ln = 0; ln2 = 0;
                do
                {
                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                        break;
                    if (TokenType != DQ_TT)
                        EbfCurtokenError("text of box line in double-quotes");
                    {
                        int i, j;
                        for (i = 0, j = 0; TokenText[i] != 0; j++)
                        {
                            if (TokenText[i] == '@')
                            {
                                if (TokenText[i + 1] == '@')
                                {
                                    i = i + 2;
                                    while (C.Isdigit(TokenText[i])) i++;
                                }
                                else
                                {
                                    i++;
                                    if (TokenText[i] != 0) i++;
                                    if (TokenText[i] != 0) i++;
                                }
                            }
                            else i++;
                        }
                        if (j > ln2) ln2 = j;
                    }
                    PutTokenBack();
                    ArrayEntry(ln++, 0, ParseExpression(CONSTANT_CONTEXT));
                } while (true);
                FinishArray(ln, 0);
                if (ln == 0)
                    Error("No lines of text given for 'box' display");

                if (VersionNumber == 3) return;

                INITAOTV(ref AO2, SHORT_CONSTANT_OT, ln2);
                INITAOTV(ref AO4, VARIABLE_OT, GlobalvZTempVar1);
                Assemblez3To(call_vs_zc, VeneerRoutine(Box__Routine_VR),
                    AO2, AO3, AO4);
                return;

            /*  -------------------------------------------------------------------- */
            /*  break -------------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case BREAK_CODE:
                if (break_label == -1)
                    Error("'break' can only be used in a loop or 'switch' block");
                else
                    AssemblezJump(break_label);
                break;

            /*  -------------------------------------------------------------------- */
            /*  continue ----------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case CONTINUE_CODE:
                if (continue_label == -1)
                    Error("'continue' can only be used in a loop block");
                else
                    AssemblezJump(continue_label);
                break;

            /*  -------------------------------------------------------------------- */
            /*  do <codeblock> until (<condition>) --------------------------------- */
            /*  -------------------------------------------------------------------- */

            case DO_CODE:
                AssembleLabelNo(ln = AllocLabel());
                ln2 = AllocLabel(); ln3 = AllocLabel();
                ParseCodeBlock(ln3, ln2, 0);
                Statements.Enabled = 1;
                GetNextToken();
                if ((TokenType == STATEMENT_TT)
                    && (TokenValue == UNTIL_CODE))
                {
                    AssembleForwardLabelNo(ln2);
                    MatchOpenBracket();
                    AO = ParseExpression(CONDITION_CONTEXT);
                    MatchCloseBracket();
                    CodeGenerate(AO, CONDITION_CONTEXT, ln);
                }
                else Error("'do' without matching 'until'");

                AssembleForwardLabelNo(ln3);
                break;

            /*  -------------------------------------------------------------------- */
            /*  font on/off -------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case FONT_CODE:
                MiscKeywords.Enabled = 1;
                GetNextToken();
                MiscKeywords.Enabled = 0;
                if ((TokenType != MISC_KEYWORD_TT)
                    || ((TokenValue != ON_MK)
                        && (TokenValue != OFF_MK)))
                {
                    EbfCurtokenError("'on' or 'off'");
                    PanicModeErrorRecovery();
                    break;
                }

                if (VersionNumber >= 5)
                {   /* Use the V5 @set_font opcode, setting font 4
                       (for font off) or 1 (for font on). */
                    INITAOT(ref AO, SHORT_CONSTANT_OT);
                    if (TokenValue == ON_MK)
                        AO.Value = 1;
                    else
                        AO.Value = 4;
                    Assemblez1To(set_font_zc, AO, TempVar1);
                    break;
                }

                /* Set the fixed-pitch header bit. */
                INITAOTV(ref AO, SHORT_CONSTANT_OT, 0);
                INITAOTV(ref AO2, SHORT_CONSTANT_OT, 8);
                INITAOTV(ref AO3, VARIABLE_OT, GlobalvZTempVar1);
                Assemblez2To(loadw_zc, AO, AO2, AO3);

                if (TokenValue == ON_MK)
                {
                    INITAOTV(ref AO4, LONG_CONSTANT_OT, 0xfffd);
                    Assemblez2To(and_zc, AO4, AO3, AO3);
                }
                else
                {
                    INITAOTV(ref AO4, SHORT_CONSTANT_OT, 2);
                    Assemblez2To(or_zc, AO4, AO3, AO3);
                }

                Assemblez3(storew_zc, AO, AO2, AO3);
                break;

            /*  -------------------------------------------------------------------- */
            /*  for (<initialisation> : <continue-condition> : <updating>) --------- */
            /*  -------------------------------------------------------------------- */

            /*  Note that it's legal for any or all of the three sections of a
                'for' specification to be empty.  This 'for' implementation
                often wastes 3 bytes with a redundant branch rather than keep
                expression parse trees for long periods (as previous versions
                of Inform did, somewhat crudely by simply storing the textual
                form of a 'for' loop).  It is adequate for now.                  */

            case FOR_CODE:
                MatchOpenBracket();
                GetNextToken();

                /*  Initialisation code  */
                AO.Type = OMITTED_OT;
                spare_debug_location1 = StatementDebugLocation;
                AO2.Type = OMITTED_OT; flag = 0;
                spare_debug_location2 = StatementDebugLocation;

                if (!((TokenType == SEP_TT) && (TokenValue == COLON_SEP)))
                {
                    PutTokenBack();
                    if (!((TokenType == SEP_TT) && (TokenValue == SUPERCLASS_SEP)))
                    {
                        SequencePointFollows = 1;
                        StatementDebugLocation = GetTokenLocation();
                        CodeGenerate(ParseExpression(FORINIT_CONTEXT),
                            VOID_CONTEXT, -1);
                    }
                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == SUPERCLASS_SEP))
                    {
                        GetNextToken();
                        if ((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP))
                        {
                            AssembleLabelNo(ln = AllocLabel());
                            ln2 = AllocLabel();
                            ParseCodeBlock(ln2, ln, 0);
                            SequencePointFollows = 0;
                            if (ExecutionNeverReachesHere == 0)
                                AssemblezJump(ln);
                            AssembleForwardLabelNo(ln2);
                            return;
                        }
                        goto ParseUpdate;
                    }
                    PutTokenBack();
                    if (MatchColon() == 0) break;
                }

                GetNextToken();
                if (!((TokenType == SEP_TT) && (TokenValue == COLON_SEP)))
                {
                    PutTokenBack();
                    spare_debug_location1 = GetTokenLocation();
                    AO = ParseExpression(CONDITION_CONTEXT);
                    if (MatchColon() == 0) break;
                }
                GetNextToken();

            ParseUpdate:
                if (!((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP)))
                {
                    PutTokenBack();
                    spare_debug_location2 = GetTokenLocation();
                    AO2 = ParseExpression(VOID_CONTEXT);
                    MatchCloseBracket();
                    flag = TestForIncdec(AO2);
                }

                ln = AllocLabel();
                ln2 = AllocLabel();
                ln3 = AllocLabel();

                if ((AO2.Type == OMITTED_OT) || (flag != 0))
                {
                    AssembleLabelNo(ln);
                    if (flag == 0) AssembleLabelNo(ln2);

                    /*  The "finished yet?" condition  */

                    if (AO.Type != OMITTED_OT)
                    {
                        SequencePointFollows = 1;
                        StatementDebugLocation = spare_debug_location1;
                        CodeGenerate(AO, CONDITION_CONTEXT, ln3);
                    }

                }
                else
                {
                    /*  This is the jump which could be avoided with the aid
                        of long-term expression storage  */

                    SequencePointFollows = 0;
                    AssemblezJump(ln2);

                    /*  The "update" part  */

                    AssembleLabelNo(ln);
                    SequencePointFollows = 1;
                    StatementDebugLocation = spare_debug_location2;
                    CodeGenerate(AO2, VOID_CONTEXT, -1);

                    AssembleLabelNo(ln2);

                    /*  The "finished yet?" condition  */

                    if (AO.Type != OMITTED_OT)
                    {
                        SequencePointFollows = 1;
                        StatementDebugLocation = spare_debug_location1;
                        CodeGenerate(AO, CONDITION_CONTEXT, ln3);
                    }
                }

                if (flag != 0)
                {
                    /*  In this optimised case, update code is at the end
                        of the loop block, so "continue" goes there  */

                    ParseCodeBlock(ln3, ln2, 0);
                    AssembleLabelNo(ln2);

                    SequencePointFollows = 1;
                    StatementDebugLocation = spare_debug_location2;
                    if (flag > 0)
                    {
                        INITAOTV(ref AO3, SHORT_CONSTANT_OT, flag);
                        Assemblez1(inc_zc, AO3);
                    }
                    else
                    {
                        INITAOTV(ref AO3, SHORT_CONSTANT_OT, -flag);
                        Assemblez1(dec_zc, AO3);
                    }
                    AssemblezJump(ln);
                }
                else
                {
                    /*  In the unoptimised case, update code is at the
                        start of the loop block, so "continue" goes there  */

                    ParseCodeBlock(ln3, ln, 0);
                    if (ExecutionNeverReachesHere == 0)
                    {
                        SequencePointFollows = 0;
                        AssemblezJump(ln);
                    }
                }

                AssembleForwardLabelNo(ln3);
                return;

            /*  -------------------------------------------------------------------- */
            /*  give <expression> [~]attr [, [~]attr [, ...]] ---------------------- */
            /*  -------------------------------------------------------------------- */

            case GIVE_CODE:
                AO = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                CheckWarnSymbolType(in AO, OBJECT_T, 0, "\"give\" statement");
                if ((AO.Type == VARIABLE_OT) && (AO.Value == 0))
                {
                    INITAOTV(ref AO, SHORT_CONSTANT_OT, 252);
                    if (VersionNumber != 6) Assemblez1(pull_zc, AO);
                    else Assemblez0To(pull_zc, AO);
                    AO.Type = VARIABLE_OT;
                }

                do
                {
                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                        return;
                    if ((TokenType == SEP_TT) && (TokenValue == ARTNOT_SEP))
                        ln = clear_attr_zc;
                    else
                    {
                        ln = set_attr_zc;
                        PutTokenBack();
                    }
                    AO2 = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                        QUANTITY_CONTEXT, -1);
                    CheckWarnSymbolType(in AO2, ATTRIBUTE_T, 0, "\"give\" statement");
                    if (RuntimeErrorCheckingSwitch != 0)
                    {
                        ln2 = (ln == set_attr_zc) ? RT__ChG_VR : RT__ChGt_VR;
                        if (VersionNumber >= 5)
                            Assemblez3(call_vn_zc, VeneerRoutine(ln2),
                                AO, AO2);
                        else
                        {
                            Assemblez3To(call_zc, VeneerRoutine(ln2),
                                AO, AO2, TempVar1);
                        }
                    }
                    else
                        Assemblez2(ln, AO, AO2);
                } while (true);

            /*  -------------------------------------------------------------------- */
            /*  if (<condition>) <codeblock> [else <codeblock>] -------------------- */
            /*  -------------------------------------------------------------------- */

            case IF_CODE:
                flag = 0; /* set if there's an "else" */
                ln2 = 0;
                pre_unreach = ExecutionNeverReachesHere;

                MatchOpenBracket();
                AO = ParseExpression(CONDITION_CONTEXT);
                MatchCloseBracket();

                Statements.Enabled = 1;
                GetNextToken();
                if ((TokenType == STATEMENT_TT) && (TokenValue == RTRUE_CODE))
                    ln = -4;
                else
                    if ((TokenType == STATEMENT_TT) && (TokenValue == RFALSE_CODE))
                        ln = -3;
                    else
                    {
                        PutTokenBack();
                        ln = AllocLabel();
                    }

                /* The condition */
                CodeGenerate(AO, CONDITION_CONTEXT, ln);

                if (pre_unreach == 0 && ln >= 0 && ExecutionNeverReachesHere != 0)
                {
                    /* If the condition never falls through to here, then
                       it was an "if (0)" test. Our convention is to skip
                       the "not reached" warnings for this case. */
                    ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
                }

                /* The "if" block */
                if (ln >= 0) ParseCodeBlock(break_label, continue_label, 0);
                else
                {
                    GetNextToken();
                    if ((TokenType != SEP_TT)
                        || (TokenValue != SEMICOLON_SEP))
                    {
                        EbfCurtokenError("';'");
                        PutTokenBack();
                    }
                }

                Statements.Enabled = 1;
                GetNextToken();

                /* An #if directive around the ELSE clause is legal. */
                while ((TokenType == SEP_TT) && (TokenValue == HASH_SEP))
                {
                    ParseDirective(1);
                    Statements.Enabled = 1;
                    GetNextToken();
                }

                if ((TokenType == STATEMENT_TT) && (TokenValue == ELSE_CODE))
                {
                    flag = 1;
                    if (ln >= 0)
                    {
                        ln2 = AllocLabel();
                        if (ExecutionNeverReachesHere == 0)
                        {
                            SequencePointFollows = 0;
                            AssemblezJump(ln2);
                        }
                    }
                }
                else PutTokenBack();

                /* The "else" label (or end of statement, if there is no "else") */
                labelexists = 0;
                if (ln >= 0) labelexists = AssembleForwardLabelNo(ln);

                if (flag != 0)
                {
                    /* If labelexists is false, then we started with
                       "if (1)". In this case, we don't want a "not
                       reached" warning on the "else" block. We
                       temporarily disable the NOWARN flag, and restore it
                       afterwards. */
                    int saved_unreach = 0;
                    if (ExecutionNeverReachesHere != 0 && labelexists == 0)
                    {
                        saved_unreach = ExecutionNeverReachesHere;
                        ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
                    }

                    /* The "else" block */
                    ParseCodeBlock(break_label, continue_label, 0);

                    if (ExecutionNeverReachesHere != 0 && labelexists == 0)
                    {
                        if ((saved_unreach & EXECSTATE_NOWARN) != 0)
                            ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
                        else
                            ExecutionNeverReachesHere &= ~EXECSTATE_NOWARN;
                    }

                    /* The post-"else" label */
                    if (ln >= 0) AssembleForwardLabelNo(ln2);
                }
                else
                {
                    /* There was no "else". If we're unreachable, then the
                       statement returned unconditionally, which means
                       "if (1) return". Skip warnings. */
                    if (pre_unreach == 0 && ExecutionNeverReachesHere != 0)
                    {
                        ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
                    }
                }

                return;

            /*  -------------------------------------------------------------------- */
            /*  inversion ---------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case INVERSION_CODE:
                INITAOTV(ref AO, SHORT_CONSTANT_OT, 0);
                INITAOT(ref AO2, SHORT_CONSTANT_OT);

                AO2.Value = 60;
                Assemblez2To(loadb_zc, AO, AO2, TempVar1);
                Assemblez1(print_char_zc, TempVar1);
                AO2.Value = 61;
                Assemblez2To(loadb_zc, AO, AO2, TempVar1);
                Assemblez1(print_char_zc, TempVar1);
                AO2.Value = 62;
                Assemblez2To(loadb_zc, AO, AO2, TempVar1);
                Assemblez1(print_char_zc, TempVar1);
                AO2.Value = 63;
                Assemblez2To(loadb_zc, AO, AO2, TempVar1);
                Assemblez1(print_char_zc, TempVar1);
                break;

            /*  -------------------------------------------------------------------- */
            /*  jump <label> ------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case JUMP_CODE:
                AssemblezJump(ParseLabel());
                break;

            /*  -------------------------------------------------------------------- */
            /*  move <expression> to <expression> ---------------------------------- */
            /*  -------------------------------------------------------------------- */

            case MOVE_CODE:
                MiscKeywords.Enabled = 1;
                AO = ParseExpression(QUANTITY_CONTEXT);

                GetNextToken();
                MiscKeywords.Enabled = 0;
                if ((TokenType != MISC_KEYWORD_TT)
                    || (TokenValue != TO_MK))
                {
                    EbfCurtokenError("'to'");
                    PanicModeErrorRecovery();
                    return;
                }

                AO2 = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                AO = CodeGenerate(AO, QUANTITY_CONTEXT, -1);
                CheckWarnSymbolType(in AO, OBJECT_T, 0, "\"move\" statement");
                CheckWarnSymbolType(in AO2, OBJECT_T, CLASS_T, "\"move\" statement");
                if ((RuntimeErrorCheckingSwitch != 0) && (VeneerMode == 0))
                {
                    if (VersionNumber >= 5)
                        Assemblez3(call_vn_zc, VeneerRoutine(RT__ChT_VR),
                            AO, AO2);
                    else
                    {
                        Assemblez3To(call_zc, VeneerRoutine(RT__ChT_VR),
                            AO, AO2, TempVar1);
                    }
                }
                else
                    Assemblez2(insert_obj_zc, AO, AO2);
                break;

            /*  -------------------------------------------------------------------- */
            /*  new_line ----------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case NEW_LINE_CODE: Assemblez0(new_line_zc); break;

            /*  -------------------------------------------------------------------- */
            /*  objectloop (<initialisation>) <codeblock> -------------------------- */
            /*  -------------------------------------------------------------------- */

            case OBJECTLOOP_CODE:

                MatchOpenBracket();
                GetNextToken();
                INITAOT(ref AO, VARIABLE_OT);
                if (TokenType == LOCAL_VARIABLE_TT)
                    AO.Value = TokenValue;
                else
                    if ((TokenType == SYMBOL_TT) &&
                        (Symbols[TokenValue].Type == GLOBAL_VARIABLE_T))
                        AO.Value = Symbols[TokenValue].Value;
                    else
                    {
                        EbfCurtokenError("'objectloop' variable");
                        PanicModeErrorRecovery(); break;
                    }
                MiscKeywords.Enabled = 1;
                GetNextToken(); flag = 1;
                MiscKeywords.Enabled = 0;
                if ((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP))
                    flag = 0;

                ln = 0;
                if ((TokenType == MISC_KEYWORD_TT)
                    && (TokenValue == NEAR_MK)) ln = 1;
                if ((TokenType == MISC_KEYWORD_TT)
                    && (TokenValue == FROM_MK)) ln = 2;
                if ((TokenType == CND_TT) && (TokenValue == IN_COND))
                {
                    GetNextToken();
                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP))
                        ln = 3;
                    PutTokenBack();
                    PutTokenBack();
                }

                if (ln > 0)
                {   /*  Old style (Inform 5) objectloops: note that we
                        implement objectloop (a in b) in the old way since
                        this runs through objects in a different order from
                        the new way, and there may be existing Inform code
                        relying on this.                                    */
                    AssemblyOperand AO5 = default;
                    INITAO(ref AO5);

                    SequencePointFollows = 1;
                    AO2 = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                        QUANTITY_CONTEXT, -1);
                    MatchCloseBracket();
                    if (ln == 1)
                    {
                        INITAOTV(ref AO3, VARIABLE_OT, 0);
                        if (RuntimeErrorCheckingSwitch != 0)
                            AO2 = CheckNonzeroAtRuntime(AO2, -1,
                                OBJECTLOOP_RTE);
                        Assemblez1To(get_parent_zc, AO2, AO3);
                        AssemblezObjcode(get_child_zc, AO3, AO3, -2, 1);
                        AO2 = AO3;
                    }
                    if (ln == 3)
                    {
                        INITAOTV(ref AO3, VARIABLE_OT, 0);
                        if (RuntimeErrorCheckingSwitch != 0)
                        {
                            AO5 = AO2;
                            AO2 = CheckNonzeroAtRuntime(AO2, -1,
                                CHILD_RTE);
                        }
                        AssemblezObjcode(get_child_zc, AO2, AO3, -2, 1);
                        AO2 = AO3;
                    }
                    AssemblezStore(AO, AO2);
                    Assemblez1Branch(jz_zc, AO, ln2 = AllocLabel(), 1);
                    AssembleLabelNo(ln4 = AllocLabel());
                    ParseCodeBlock(ln2, ln3 = AllocLabel(), 0);
                    SequencePointFollows = 0;
                    AssembleLabelNo(ln3);
                    if (RuntimeErrorCheckingSwitch != 0)
                    {
                        AO2 = CheckNonzeroAtRuntime(AO, ln2,
                            OBJECTLOOP2_RTE);
                        if ((ln == 3)
                            && ((AO5.Type != VARIABLE_OT) || (AO5.Value != 0))
                            && ((AO5.Type != VARIABLE_OT)
                                || (AO5.Value != AO.Value)))
                        {
                            int label = AllocLabel();
                            AssemblyOperand en_ao = default;
                            INITAOTV(ref en_ao, SHORT_CONSTANT_OT, OBJECTLOOP_BROKEN_RTE);
                            Assemblez2Branch(jin_zc, AO, AO5,
                                label, 1);
                            Assemblez3(call_vn_zc, VeneerRoutine(RT__Err_VR),
                                en_ao, AO);
                            AssemblezJump(ln2);
                            AssembleLabelNo(label);
                        }
                    }
                    else AO2 = AO;
                    AssemblezObjcode(get_sibling_zc, AO2, AO, ln4, 1);
                    AssembleLabelNo(ln2);
                    return;
                }

                SequencePointFollows = 1;
                INITAOTV(ref AO2, SHORT_CONSTANT_OT, 1);
                AssemblezStore(AO, AO2);

                AssembleLabelNo(ln = AllocLabel());
                ln2 = AllocLabel();
                ln3 = AllocLabel();
                if (flag != 0)
                {
                    PutTokenBack();
                    PutTokenBack();
                    SequencePointFollows = 1;
                    CodeGenerate(ParseExpression(CONDITION_CONTEXT),
                        CONDITION_CONTEXT, ln3);
                    MatchCloseBracket();
                }
                ParseCodeBlock(ln2, ln3, 0);

                SequencePointFollows = 0;
                AssembleLabelNo(ln3);
                AssemblezInc(AO);
                INITAOTV(ref AO2, LONG_CONSTANT_OT, NoObjects);
                AO2.Marker = NO_OBJS_MV;
                Assemblez2Branch(jg_zc, AO, AO2, ln2, 1);
                AssemblezJump(ln);
                AssembleLabelNo(ln2);
                return;

            /*  -------------------------------------------------------------------- */
            /*  (see routine above) ------------------------------------------------ */
            /*  -------------------------------------------------------------------- */

            case PRINT_CODE:
                GetNextToken();
                ParsePrintZ(0); return;
            case PRINT_RET_CODE:
                GetNextToken();
                ParsePrintZ(1); return;

            /*  -------------------------------------------------------------------- */
            /*  quit --------------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case QUIT_CODE: Assemblez0(quit_zc); break;

            /*  -------------------------------------------------------------------- */
            /*  read <expression> <expression> [<Routine>] ------------------------- */
            /*  -------------------------------------------------------------------- */

            case READ_CODE:
                INITAOTV(ref AO, VARIABLE_OT, GlobalvZTempVar4);
                AssemblezStore(AO,
                    CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                        QUANTITY_CONTEXT, -1));
                if (VersionNumber > 3)
                {
                    INITAOTV(ref AO3, SHORT_CONSTANT_OT, 1);
                    INITAOTV(ref AO4, SHORT_CONSTANT_OT, 0);
                    Assemblez3(storeb_zc, AO, AO3, AO4);
                }
                AO2 = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);

                GetNextToken();
                if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                    PutTokenBack();
                else
                {
                    if (VersionNumber == 3)
                        Error("In Version 3 no status-line drawing routine can be given");
                    else
                    {
                        AssemblyOperand AO5;
                        /* Move the temp4 (buffer) value to the stack,
                           since the routine might alter temp4. */
                        AssemblezStore(StackPointer, AO);
                        AO = StackPointer;
                        PutTokenBack();
                        AO5 = ParseExpression(CONSTANT_CONTEXT);

                        if (VersionNumber >= 5)
                            Assemblez1(call_1n_zc, AO5);
                        else
                            Assemblez1To(call_zc, AO5, TempVar1);
                    }
                }

                if (VersionNumber > 4)
                {
                    Assemblez2To(aread_zc, AO, AO2, TempVar1);
                }
                else Assemblez2(sread_zc, AO, AO2);
                break;

            /*  -------------------------------------------------------------------- */
            /*  remove <expression> ------------------------------------------------ */
            /*  -------------------------------------------------------------------- */

            case REMOVE_CODE:
                AO = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                CheckWarnSymbolType(in AO, OBJECT_T, 0, "\"remove\" statement");
                if ((RuntimeErrorCheckingSwitch != 0) && (VeneerMode == 0))
                {
                    if (VersionNumber >= 5)
                        Assemblez2(call_2n_zc, VeneerRoutine(RT__ChR_VR),
                            AO);
                    else
                    {
                        Assemblez2To(call_zc, VeneerRoutine(RT__ChR_VR),
                            AO, TempVar1);
                    }
                }
                else
                    Assemblez1(remove_obj_zc, AO);
                break;

            /*  -------------------------------------------------------------------- */
            /*  restore <label> ---------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case RESTORE_CODE:
                if (VersionNumber < 5)
                    Assemblez0Branch(restore_zc, ParseLabel(), 1);
                else
                {
                    INITAOTV(ref AO2, SHORT_CONSTANT_OT, 2);
                    Assemblez0To(restore_zc, TempVar1);
                    Assemblez2Branch(je_zc, TempVar1, AO2, ParseLabel(), 1);
                }
                break;

            /*  -------------------------------------------------------------------- */
            /*  return [<expression>] ---------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case RETURN_CODE:
                GetNextToken();
                if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                { Assemblez0(rtrue_zc); return; }
                PutTokenBack();
                AO = CodeGenerate(ParseExpression(RETURN_Q_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                if ((AO.Type == SHORT_CONSTANT_OT) && (AO.Value == 0)
                    && (AO.Marker == 0))
                { Assemblez0(rfalse_zc); break; }
                if ((AO.Type == SHORT_CONSTANT_OT) && (AO.Value == 1)
                    && (AO.Marker == 0))
                { Assemblez0(rtrue_zc); break; }
                if ((AO.Type == VARIABLE_OT) && (AO.Value == 0))
                { Assemblez0(ret_popped_zc); break; }
                Assemblez1(ret_zc, AO);
                break;

            /*  -------------------------------------------------------------------- */
            /*  rfalse ------------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case RFALSE_CODE: Assemblez0(rfalse_zc); break;

            /*  -------------------------------------------------------------------- */
            /*  rtrue -------------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case RTRUE_CODE: Assemblez0(rtrue_zc); break;

            /*  -------------------------------------------------------------------- */
            /*  save <label> ------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case SAVE_CODE:
                if (VersionNumber < 5)
                    Assemblez0Branch(save_zc, ParseLabel(), 1);
                else
                {
                    INITAOTV(ref AO, VARIABLE_OT, GlobalvZTempVar1);
                    Assemblez0To(save_zc, AO);
                    Assemblez1Branch(jz_zc, AO, ParseLabel(), 0);
                }
                break;

            /*  -------------------------------------------------------------------- */
            /*  spaces <expression> ------------------------------------------------ */
            /*  -------------------------------------------------------------------- */

            case SPACES_CODE:
                AO = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                INITAOTV(ref AO2, VARIABLE_OT, GlobalvZTempVar1);

                AssemblezStore(AO2, AO);

                INITAOTV(ref AO, SHORT_CONSTANT_OT, 32);
                INITAOTV(ref AO3, SHORT_CONSTANT_OT, 1);

                Assemblez2Branch(jl_zc, AO2, AO3, ln = AllocLabel(), 1);
                AssembleLabelNo(ln2 = AllocLabel());
                Assemblez1(print_char_zc, AO);
                AssemblezDec(AO2);
                Assemblez1Branch(jz_zc, AO2, ln2, 0);
                AssembleLabelNo(ln);
                break;

            /*  -------------------------------------------------------------------- */
            /*  string <expression> <literal-string> ------------------------------- */
            /*  -------------------------------------------------------------------- */

            case STRING_CODE:
                INITAOTV(ref AO, SHORT_CONSTANT_OT, 0);
                INITAOTV(ref AO2, SHORT_CONSTANT_OT, 12);
                INITAOTV(ref AO3, VARIABLE_OT, GlobalvZTempVar4);
                Assemblez2To(loadw_zc, AO, AO2, AO3);
                AO2 = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                if (IsConstantOt(AO2.Type) != 0 && AO2.Marker == 0)
                {
                    /* Compile-time check */
                    if (AO2.Value < 0 || AO2.Value >= 96 || AO2.Value >= MAX_DYNAMIC_STRINGS)
                    {
                        ErrorMaxDynamicStrings(AO2.Value);
                        AO2.Value = 0;
                    }
                }
                GetNextToken();
                if (TokenType == DQ_TT)
                {
                    INITAOT(ref AO4, LONG_CONSTANT_OT);
                    /* This string must be in low memory so that the
                       dynamic string table can refer to it. */
                    AO4.Value = CompileString(TokenText, STRCTX_LOWSTRING);
                }
                else
                {
                    PutTokenBack();
                    AO4 = ParseExpression(CONSTANT_CONTEXT);
                }
                Assemblez3(storew_zc, AO3, AO2, AO4);
                break;

            /*  -------------------------------------------------------------------- */
            /*  style roman/reverse/bold/underline/fixed --------------------------- */
            /*  -------------------------------------------------------------------- */

            case STYLE_CODE:
                if (VersionNumber == 3)
                {
                    Error("The 'style' statement cannot be used for Version 3 games");
                    PanicModeErrorRecovery();
                    break;
                }

                MiscKeywords.Enabled = 1;
                GetNextToken();
                MiscKeywords.Enabled = 0;
                if ((TokenType != MISC_KEYWORD_TT)
                    || ((TokenValue != ROMAN_MK)
                        && (TokenValue != REVERSE_MK)
                        && (TokenValue != BOLD_MK)
                        && (TokenValue != UNDERLINE_MK)
                        && (TokenValue != FIXED_MK)))
                {
                    EbfCurtokenError("'roman', 'bold', 'underline', 'reverse' or 'fixed'");
                    PanicModeErrorRecovery();
                    break;
                }

                INITAOT(ref AO, SHORT_CONSTANT_OT);
                switch (TokenValue)
                {
                    case ROMAN_MK: AO.Value = 0; break;
                    case REVERSE_MK: AO.Value = 1; break;
                    case BOLD_MK: AO.Value = 2; break;
                    case UNDERLINE_MK: AO.Value = 4; break;
                    case FIXED_MK: AO.Value = 8; break;
                }
                Assemblez1(set_text_style_zc, AO); break;

            /*  -------------------------------------------------------------------- */
            /*  switch (<expression>) <codeblock> ---------------------------------- */
            /*  -------------------------------------------------------------------- */

            case SWITCH_CODE:
                MatchOpenBracket();
                AO = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                MatchCloseBracket();

                INITAOTV(ref AO2, VARIABLE_OT, GlobalvZTempVar1);
                AssemblezStore(AO2, AO);

                ParseCodeBlock(ln = AllocLabel(), continue_label, 1);
                AssembleForwardLabelNo(ln);
                return;

            /*  -------------------------------------------------------------------- */
            /*  while (<condition>) <codeblock> ------------------------------------ */
            /*  -------------------------------------------------------------------- */

            case WHILE_CODE:
                AssembleLabelNo(ln = AllocLabel());
                MatchOpenBracket();

                CodeGenerate(ParseExpression(CONDITION_CONTEXT),
                    CONDITION_CONTEXT, ln2 = AllocLabel());
                MatchCloseBracket();

                ParseCodeBlock(ln2, ln, 0);
                SequencePointFollows = 0;
                if (ExecutionNeverReachesHere == 0)
                    AssemblezJump(ln);
                AssembleForwardLabelNo(ln2);
                return;

            /*  -------------------------------------------------------------------- */

            case SDEFAULT_CODE:
                Error("'default' without matching 'switch'"); break;
            case ELSE_CODE:
                Error("'else' without matching 'if'"); break;
            case UNTIL_CODE:
                Error("'until' without matching 'do'");
                PanicModeErrorRecovery(); return;
        }

    StatementTerminator:

        GetNextToken();
        if ((TokenType != SEP_TT) || (TokenValue != SEMICOLON_SEP))
        {
            EbfCurtokenError("';'");
            PutTokenBack();
        }
    }

    /// <summary>C: <c>static parse_statement_g</c>.</summary>
    internal void ParseStatementG(int break_label, int continue_label)
    {
        int ln = 0, ln2 = 0, ln3 = 0, ln4 = 0, flag = 0, onstack;
        int pre_unreach, labelexists;
        AssemblyOperand AO = default, AO2 = default, AO3 = default, AO4 = default;
        DebugLocation spare_debug_location1, spare_debug_location2;

        if ((TokenType == SEP_TT) && (TokenValue == HASH_SEP))
        {
            ParseDirective(1);
            ParseStatement(break_label, continue_label); return;
        }

        if ((TokenType == SEP_TT) && (TokenValue == AT_SEP))
        {
            ParseAssembly(); return;
        }

        if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)) return;

        if ((TokenType == SEP_TT) && (TokenValue == OPEN_BRACE_SEP))
        {
            PutTokenBack();
            ParseCodeBlock(break_label, continue_label, 0);
            return;
        }

        if (TokenType == DQ_TT)
        {
            ParsePrintG(1); return;
        }

        if ((TokenType == SEP_TT) && (TokenValue == LESS_SEP))
        { ParseAction(); goto StatementTerminator; }

        if (TokenType == EOF_TT)
        { EbfCurtokenError("statement"); return; }

        /* If we don't see a keyword, this must be a function call or
           other expression-with-side-effects. */
        if (TokenType != STATEMENT_TT)
        {
            PutTokenBack();
            AO = ParseExpression(VOID_CONTEXT);
            CodeGenerate(AO, VOID_CONTEXT, -1);
            if (VivcFlag != 0) { PanicModeErrorRecovery(); return; }
            goto StatementTerminator;
        }

        Statements.Enabled = 0;

        switch (TokenValue)
        {

            /*  -------------------------------------------------------------------- */
            /*  box <string-1> ... <string-n> -------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case BOX_CODE:
                INITAOT(ref AO3, CONSTANT_OT);
                AO3.Value = BeginTableArray();
                AO3.Marker = ARRAY_MV;
                ln = 0; ln2 = 0;
                do
                {
                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                        break;
                    if (TokenType != DQ_TT)
                        EbfCurtokenError("text of box line in double-quotes");
                    {
                        int i, j;
                        for (i = 0, j = 0; TokenText[i] != 0; j++)
                        {
                            if (TokenText[i] == '@')
                            {
                                if (TokenText[i + 1] == '@')
                                {
                                    i = i + 2;
                                    while (C.Isdigit(TokenText[i])) i++;
                                }
                                else
                                {
                                    i++;
                                    if (TokenText[i] != 0) i++;
                                    if (TokenText[i] != 0) i++;
                                }
                            }
                            else i++;
                        }
                        if (j > ln2) ln2 = j;
                    }
                    PutTokenBack();
                    ArrayEntry(ln++, 0, ParseExpression(CONSTANT_CONTEXT));
                } while (true);
                FinishArray(ln, 0);
                if (ln == 0)
                    Error("No lines of text given for 'box' display");

                INITAO(ref AO2);
                AO2.Value = ln2; SetConstantOt(ref AO2);
                AssemblegCall2(VeneerRoutine(Box__Routine_VR),
                    AO2, AO3, ZeroOperand);
                return;

            /*  -------------------------------------------------------------------- */
            /*  break -------------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case BREAK_CODE:
                if (break_label == -1)
                    Error("'break' can only be used in a loop or 'switch' block");
                else
                    AssemblegJump(break_label);
                break;

            /*  -------------------------------------------------------------------- */
            /*  continue ----------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case CONTINUE_CODE:
                if (continue_label == -1)
                    Error("'continue' can only be used in a loop block");
                else
                    AssemblegJump(continue_label);
                break;

            /*  -------------------------------------------------------------------- */
            /*  do <codeblock> until (<condition>) --------------------------------- */
            /*  -------------------------------------------------------------------- */

            case DO_CODE:
                AssembleLabelNo(ln = AllocLabel());
                ln2 = AllocLabel(); ln3 = AllocLabel();
                ParseCodeBlock(ln3, ln2, 0);
                Statements.Enabled = 1;
                GetNextToken();
                if ((TokenType == STATEMENT_TT)
                    && (TokenValue == UNTIL_CODE))
                {
                    AssembleForwardLabelNo(ln2);
                    MatchOpenBracket();
                    AO = ParseExpression(CONDITION_CONTEXT);
                    MatchCloseBracket();
                    CodeGenerate(AO, CONDITION_CONTEXT, ln);
                }
                else Error("'do' without matching 'until'");

                AssembleForwardLabelNo(ln3);
                break;

            /*  -------------------------------------------------------------------- */
            /*  font on/off -------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case FONT_CODE:
                MiscKeywords.Enabled = 1;
                GetNextToken();
                MiscKeywords.Enabled = 0;
                if ((TokenType != MISC_KEYWORD_TT)
                    || ((TokenValue != ON_MK)
                        && (TokenValue != OFF_MK)))
                {
                    EbfCurtokenError("'on' or 'off'");
                    PanicModeErrorRecovery();
                    break;
                }

                /* Call glk_set_style(normal or preformatted) */
                INITAO(ref AO);
                AO.Value = 0x0086;
                SetConstantOt(ref AO);
                if (TokenValue == ON_MK)
                    AO2 = ZeroOperand;
                else
                    AO2 = TwoOperand;
                AssemblegCall2(VeneerRoutine(Glk__Wrap_VR),
                    AO, AO2, ZeroOperand);
                break;

            /*  -------------------------------------------------------------------- */
            /*  for (<initialisation> : <continue-condition> : <updating>) --------- */
            /*  -------------------------------------------------------------------- */

            /*  Note that it's legal for any or all of the three sections of a
                'for' specification to be empty.  This 'for' implementation
                often wastes 3 bytes with a redundant branch rather than keep
                expression parse trees for long periods (as previous versions
                of Inform did, somewhat crudely by simply storing the textual
                form of a 'for' loop).  It is adequate for now.                  */

            case FOR_CODE:
                MatchOpenBracket();
                GetNextToken();

                /*  Initialisation code  */
                AO.Type = OMITTED_OT;
                spare_debug_location1 = StatementDebugLocation;
                AO2.Type = OMITTED_OT; flag = 0;
                spare_debug_location2 = StatementDebugLocation;

                if (!((TokenType == SEP_TT) && (TokenValue == COLON_SEP)))
                {
                    PutTokenBack();
                    if (!((TokenType == SEP_TT) && (TokenValue == SUPERCLASS_SEP)))
                    {
                        SequencePointFollows = 1;
                        StatementDebugLocation = GetTokenLocation();
                        CodeGenerate(ParseExpression(FORINIT_CONTEXT),
                            VOID_CONTEXT, -1);
                    }
                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == SUPERCLASS_SEP))
                    {
                        GetNextToken();
                        if ((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP))
                        {
                            AssembleLabelNo(ln = AllocLabel());
                            ln2 = AllocLabel();
                            ParseCodeBlock(ln2, ln, 0);
                            SequencePointFollows = 0;
                            if (ExecutionNeverReachesHere == 0)
                                AssemblegJump(ln);
                            AssembleForwardLabelNo(ln2);
                            return;
                        }
                        goto ParseUpdate;
                    }
                    PutTokenBack();
                    if (MatchColon() == 0) break;
                }

                GetNextToken();
                if (!((TokenType == SEP_TT) && (TokenValue == COLON_SEP)))
                {
                    PutTokenBack();
                    spare_debug_location1 = GetTokenLocation();
                    AO = ParseExpression(CONDITION_CONTEXT);
                    if (MatchColon() == 0) break;
                }
                GetNextToken();

            ParseUpdate:
                if (!((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP)))
                {
                    PutTokenBack();
                    spare_debug_location2 = GetTokenLocation();
                    AO2 = ParseExpression(VOID_CONTEXT);
                    MatchCloseBracket();
                    flag = TestForIncdec(AO2);
                }

                ln = AllocLabel();
                ln2 = AllocLabel();
                ln3 = AllocLabel();

                if ((AO2.Type == OMITTED_OT) || (flag != 0))
                {
                    AssembleLabelNo(ln);
                    if (flag == 0) AssembleLabelNo(ln2);

                    /*  The "finished yet?" condition  */

                    if (AO.Type != OMITTED_OT)
                    {
                        SequencePointFollows = 1;
                        StatementDebugLocation = spare_debug_location1;
                        CodeGenerate(AO, CONDITION_CONTEXT, ln3);
                    }

                }
                else
                {
                    /*  This is the jump which could be avoided with the aid
                        of long-term expression storage  */

                    SequencePointFollows = 0;
                    AssemblegJump(ln2);

                    /*  The "update" part  */

                    AssembleLabelNo(ln);
                    SequencePointFollows = 1;
                    StatementDebugLocation = spare_debug_location2;
                    CodeGenerate(AO2, VOID_CONTEXT, -1);

                    AssembleLabelNo(ln2);

                    /*  The "finished yet?" condition  */

                    if (AO.Type != OMITTED_OT)
                    {
                        SequencePointFollows = 1;
                        StatementDebugLocation = spare_debug_location1;
                        CodeGenerate(AO, CONDITION_CONTEXT, ln3);
                    }
                }

                if (flag != 0)
                {
                    /*  In this optimised case, update code is at the end
                        of the loop block, so "continue" goes there  */

                    ParseCodeBlock(ln3, ln2, 0);
                    AssembleLabelNo(ln2);

                    SequencePointFollows = 1;
                    StatementDebugLocation = spare_debug_location2;
                    if (flag > 0)
                    {
                        INITAO(ref AO3);
                        AO3.Value = flag;
                        if (AO3.Value >= MAX_LOCAL_VARIABLES)
                            AO3.Type = GLOBALVAR_OT;
                        else
                            AO3.Type = LOCALVAR_OT;
                        Assembleg3(add_gc, AO3, OneOperand, AO3);
                    }
                    else
                    {
                        INITAO(ref AO3);
                        AO3.Value = -flag;
                        if (AO3.Value >= MAX_LOCAL_VARIABLES)
                            AO3.Type = GLOBALVAR_OT;
                        else
                            AO3.Type = LOCALVAR_OT;
                        Assembleg3(sub_gc, AO3, OneOperand, AO3);
                    }
                    AssemblegJump(ln);
                }
                else
                {
                    /*  In the unoptimised case, update code is at the
                        start of the loop block, so "continue" goes there  */

                    ParseCodeBlock(ln3, ln, 0);
                    if (ExecutionNeverReachesHere == 0)
                    {
                        SequencePointFollows = 0;
                        AssemblegJump(ln);
                    }
                }

                AssembleForwardLabelNo(ln3);
                return;

            /*  -------------------------------------------------------------------- */
            /*  give <expression> [~]attr [, [~]attr [, ...]] ---------------------- */
            /*  -------------------------------------------------------------------- */

            case GIVE_CODE:
                AO = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                CheckWarnSymbolType(in AO, OBJECT_T, 0, "\"give\" statement");
                if ((AO.Type == LOCALVAR_OT) && (AO.Value == 0))
                    onstack = 1;
                else
                    onstack = 0;

                do
                {
                    GetNextToken();
                    if ((TokenType == SEP_TT)
                        && (TokenValue == SEMICOLON_SEP))
                    {
                        if (onstack != 0)
                        {
                            Assembleg2(copy_gc, StackPointer, ZeroOperand);
                        }
                        return;
                    }
                    if ((TokenType == SEP_TT) && (TokenValue == ARTNOT_SEP))
                        ln = 0;
                    else
                    {
                        ln = 1;
                        PutTokenBack();
                    }
                    AO2 = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                        QUANTITY_CONTEXT, -1);
                    CheckWarnSymbolType(in AO2, ATTRIBUTE_T, 0, "\"give\" statement");
                    if (RuntimeErrorCheckingSwitch != 0 && VeneerMode == 0)
                    {
                        ln2 = (ln != 0 ? RT__ChG_VR : RT__ChGt_VR);
                        if ((AO2.Type == LOCALVAR_OT) && (AO2.Value == 0))
                        {
                            /* already on stack */
                        }
                        else
                        {
                            AssemblegStore(StackPointer, AO2);
                        }
                        if (onstack != 0)
                            Assembleg2(stkpeek_gc, OneOperand, StackPointer);
                        else
                            AssemblegStore(StackPointer, AO);
                        Assembleg3(call_gc, VeneerRoutine(ln2), TwoOperand,
                            ZeroOperand);
                    }
                    else
                    {
                        if (IsConstantOt(AO2.Type) != 0 && AO2.Marker == 0)
                        {
                            AO2.Value += 8;
                            SetConstantOt(ref AO2);
                        }
                        else
                        {
                            INITAOTV(ref AO3, BYTECONSTANT_OT, 8);
                            Assembleg3(add_gc, AO2, AO3, StackPointer);
                            AO2 = StackPointer;
                        }
                        if (onstack != 0)
                        {
                            if ((AO2.Type == LOCALVAR_OT) && (AO2.Value == 0))
                                Assembleg2(stkpeek_gc, OneOperand,
                                    StackPointer);
                            else
                                Assembleg2(stkpeek_gc, ZeroOperand,
                                    StackPointer);
                        }
                        if (ln != 0)
                            AO3 = OneOperand;
                        else
                            AO3 = ZeroOperand;
                        Assembleg3(astorebit_gc, AO, AO2, AO3);
                    }
                } while (true);

            /*  -------------------------------------------------------------------- */
            /*  if (<condition>) <codeblock> [else <codeblock>] -------------------- */
            /*  -------------------------------------------------------------------- */

            case IF_CODE:
                flag = 0; /* set if there's an "else" */
                ln2 = 0;
                pre_unreach = ExecutionNeverReachesHere;

                MatchOpenBracket();
                AO = ParseExpression(CONDITION_CONTEXT);
                MatchCloseBracket();

                Statements.Enabled = 1;
                GetNextToken();
                if ((TokenType == STATEMENT_TT) && (TokenValue == RTRUE_CODE))
                    ln = -4;
                else
                    if ((TokenType == STATEMENT_TT) && (TokenValue == RFALSE_CODE))
                        ln = -3;
                    else
                    {
                        PutTokenBack();
                        ln = AllocLabel();
                    }

                /* The condition */
                CodeGenerate(AO, CONDITION_CONTEXT, ln);

                if (pre_unreach == 0 && ln >= 0 && ExecutionNeverReachesHere != 0)
                {
                    /* If the condition never falls through to here, then
                       it was an "if (0)" test. Our convention is to skip
                       the "not reached" warnings for this case. */
                    ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
                }

                /* The "if" block */
                if (ln >= 0) ParseCodeBlock(break_label, continue_label, 0);
                else
                {
                    GetNextToken();
                    if ((TokenType != SEP_TT)
                        || (TokenValue != SEMICOLON_SEP))
                    {
                        EbfCurtokenError("';'");
                        PutTokenBack();
                    }
                }

                Statements.Enabled = 1;
                GetNextToken();

                /* An #if directive around the ELSE clause is legal. */
                while ((TokenType == SEP_TT) && (TokenValue == HASH_SEP))
                {
                    ParseDirective(1);
                    Statements.Enabled = 1;
                    GetNextToken();
                }

                if ((TokenType == STATEMENT_TT) && (TokenValue == ELSE_CODE))
                {
                    flag = 1;
                    if (ln >= 0)
                    {
                        ln2 = AllocLabel();
                        if (ExecutionNeverReachesHere == 0)
                        {
                            SequencePointFollows = 0;
                            AssemblegJump(ln2);
                        }
                    }
                }
                else PutTokenBack();

                /* The "else" label (or end of statement, if there is no "else") */
                labelexists = 0;
                if (ln >= 0) labelexists = AssembleForwardLabelNo(ln);

                if (flag != 0)
                {
                    /* If labelexists is false, then we started with
                       "if (1)". In this case, we don't want a "not
                       reached" warning on the "else" block. We
                       temporarily disable the NOWARN flag, and restore it
                       afterwards. */
                    int saved_unreach = 0;
                    if (ExecutionNeverReachesHere != 0 && labelexists == 0)
                    {
                        saved_unreach = ExecutionNeverReachesHere;
                        ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
                    }

                    /* The "else" block */
                    ParseCodeBlock(break_label, continue_label, 0);

                    if (ExecutionNeverReachesHere != 0 && labelexists == 0)
                    {
                        if ((saved_unreach & EXECSTATE_NOWARN) != 0)
                            ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
                        else
                            ExecutionNeverReachesHere &= ~EXECSTATE_NOWARN;
                    }

                    /* The post-"else" label */
                    if (ln >= 0) AssembleForwardLabelNo(ln2);
                }
                else
                {
                    /* There was no "else". If we're unreachable, then the
                       statement returned unconditionally, which means
                       "if (1) return". Skip warnings. */
                    if (pre_unreach == 0 && ExecutionNeverReachesHere != 0)
                    {
                        ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
                    }
                }

                return;

            /*  -------------------------------------------------------------------- */
            /*  inversion ---------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case INVERSION_CODE:
                INITAOTV(ref AO2, DEREFERENCE_OT, GLULX_HEADER_SIZE + 8);
                Assembleg2(copyb_gc, AO2, StackPointer);
                Assembleg1(streamchar_gc, StackPointer);
                AO2.Value = GLULX_HEADER_SIZE + 9;
                Assembleg2(copyb_gc, AO2, StackPointer);
                Assembleg1(streamchar_gc, StackPointer);
                AO2.Value = GLULX_HEADER_SIZE + 10;
                Assembleg2(copyb_gc, AO2, StackPointer);
                Assembleg1(streamchar_gc, StackPointer);
                AO2.Value = GLULX_HEADER_SIZE + 11;
                Assembleg2(copyb_gc, AO2, StackPointer);
                Assembleg1(streamchar_gc, StackPointer);

                /* Upstream follows this with a block disabled by "if (0)", which
                   would print "(G" and the next four header bytes and ")". */

                break;

            /*  -------------------------------------------------------------------- */
            /*  jump <label> ------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case JUMP_CODE:
                AssemblegJump(ParseLabel());
                break;

            /*  -------------------------------------------------------------------- */
            /*  move <expression> to <expression> ---------------------------------- */
            /*  -------------------------------------------------------------------- */

            case MOVE_CODE:
                MiscKeywords.Enabled = 1;
                AO = ParseExpression(QUANTITY_CONTEXT);

                GetNextToken();
                MiscKeywords.Enabled = 0;
                if ((TokenType != MISC_KEYWORD_TT)
                    || (TokenValue != TO_MK))
                {
                    EbfCurtokenError("'to'");
                    PanicModeErrorRecovery();
                    return;
                }

                AO2 = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                AO = CodeGenerate(AO, QUANTITY_CONTEXT, -1);
                CheckWarnSymbolType(in AO, OBJECT_T, 0, "\"move\" statement");
                CheckWarnSymbolType(in AO2, OBJECT_T, CLASS_T, "\"move\" statement");
                if ((RuntimeErrorCheckingSwitch != 0) && (VeneerMode == 0))
                    AssemblegCall2(VeneerRoutine(RT__ChT_VR), AO, AO2,
                        ZeroOperand);
                else
                    AssemblegCall2(VeneerRoutine(OB__Move_VR), AO, AO2,
                        ZeroOperand);
                break;

            /*  -------------------------------------------------------------------- */
            /*  new_line ----------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case NEW_LINE_CODE:
                INITAOTV(ref AO, BYTECONSTANT_OT, 0x0A);
                Assembleg1(streamchar_gc, AO);
                break;

            /*  -------------------------------------------------------------------- */
            /*  objectloop (<initialisation>) <codeblock> -------------------------- */
            /*  -------------------------------------------------------------------- */

            case OBJECTLOOP_CODE:

                MatchOpenBracket();
                GetNextToken();
                if (TokenType == LOCAL_VARIABLE_TT)
                {
                    INITAOTV(ref AO, LOCALVAR_OT, TokenValue);
                }
                else if ((TokenType == SYMBOL_TT) &&
                  (Symbols[TokenValue].Type == GLOBAL_VARIABLE_T))
                {
                    INITAOTV(ref AO, GLOBALVAR_OT, Symbols[TokenValue].Value);
                }
                else
                {
                    EbfCurtokenError("'objectloop' variable");
                    PanicModeErrorRecovery();
                    break;
                }
                MiscKeywords.Enabled = 1;
                GetNextToken(); flag = 1;
                MiscKeywords.Enabled = 0;
                if ((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP))
                    flag = 0;

                ln = 0;
                if ((TokenType == MISC_KEYWORD_TT)
                    && (TokenValue == NEAR_MK)) ln = 1;
                if ((TokenType == MISC_KEYWORD_TT)
                    && (TokenValue == FROM_MK)) ln = 2;
                if ((TokenType == CND_TT) && (TokenValue == IN_COND))
                {
                    GetNextToken();
                    GetNextToken();
                    if ((TokenType == SEP_TT) && (TokenValue == CLOSEB_SEP))
                        ln = 3;
                    PutTokenBack();
                    PutTokenBack();
                }

                if (ln != 0)
                {
                    /*  Old style (Inform 5) objectloops: note that we
                        implement objectloop (a in b) in the old way since
                        this runs through objects in a different order from
                        the new way, and there may be existing Inform code
                        relying on this.                                    */
                    AssemblyOperand AO5 = default, AO6 = default;
                    INITAO(ref AO6);

                    SequencePointFollows = 1;
                    AO2 = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                        QUANTITY_CONTEXT, -1);
                    MatchCloseBracket();
                    if (ln == 1)
                    {
                        if (RuntimeErrorCheckingSwitch != 0)
                            AO2 = CheckNonzeroAtRuntime(AO2, -1,
                                OBJECTLOOP_RTE);
                        INITAOTV(ref AO5, BYTECONSTANT_OT, GOBJFIELD_PARENT());
                        Assembleg3(aload_gc, AO2, AO5, StackPointer);
                        INITAOTV(ref AO5, BYTECONSTANT_OT, GOBJFIELD_CHILD());
                        Assembleg3(aload_gc, StackPointer, AO5, StackPointer);
                        AO2 = StackPointer;
                    }
                    else if (ln == 3)
                    {
                        if (RuntimeErrorCheckingSwitch != 0)
                        {
                            AO6 = AO2;
                            AO2 = CheckNonzeroAtRuntime(AO2, -1,
                                CHILD_RTE);
                        }
                        INITAOTV(ref AO5, BYTECONSTANT_OT, GOBJFIELD_CHILD());
                        Assembleg3(aload_gc, AO2, AO5, StackPointer);
                        AO2 = StackPointer;
                    }
                    else
                    {
                        /* do nothing */
                    }
                    AssemblegStore(AO, AO2);
                    Assembleg1Branch(jz_gc, AO, ln2 = AllocLabel());
                    AssembleLabelNo(ln4 = AllocLabel());
                    ParseCodeBlock(ln2, ln3 = AllocLabel(), 0);
                    SequencePointFollows = 0;
                    AssembleLabelNo(ln3);
                    if (RuntimeErrorCheckingSwitch != 0)
                    {
                        AO2 = CheckNonzeroAtRuntime(AO, ln2,
                            OBJECTLOOP2_RTE);
                        if ((ln == 3)
                            && ((AO6.Type != LOCALVAR_OT) || (AO6.Value != 0))
                            && ((AO6.Type != LOCALVAR_OT) || (AO6.Value != AO.Value)))
                        {
                            int label = AllocLabel();
                            AssemblyOperand en_ao = default;
                            INITAO(ref en_ao);
                            en_ao.Value = OBJECTLOOP_BROKEN_RTE;
                            SetConstantOt(ref en_ao);
                            INITAOTV(ref AO5, BYTECONSTANT_OT, GOBJFIELD_PARENT());
                            Assembleg3(aload_gc, AO, AO5, StackPointer);
                            Assembleg2Branch(jeq_gc, StackPointer, AO6,
                                label);
                            AssemblegCall2(VeneerRoutine(RT__Err_VR),
                                en_ao, AO, ZeroOperand);
                            AssemblegJump(ln2);
                            AssembleLabelNo(label);
                        }
                    }
                    else
                    {
                        AO2 = AO;
                    }
                    INITAOTV(ref AO5, BYTECONSTANT_OT, GOBJFIELD_SIBLING());
                    Assembleg3(aload_gc, AO2, AO5, AO);
                    Assembleg1Branch(jnz_gc, AO, ln4);
                    AssembleLabelNo(ln2);
                    return;
                }

                SequencePointFollows = 1;
                ln = GetSymbolIndex("Class");
                if (ln < 0)
                {
                    Error("No 'Class' object found");
                    AO2 = ZeroOperand;
                }
                else
                {
                    INITAOT(ref AO2, CONSTANT_OT);
                    AO2.Value = Symbols[ln].Value;
                    AO2.Marker = OBJECT_MV;
                }
                AssemblegStore(AO, AO2);

                AssembleLabelNo(ln = AllocLabel());
                ln2 = AllocLabel();
                ln3 = AllocLabel();
                if (flag != 0)
                {
                    PutTokenBack();
                    PutTokenBack();
                    SequencePointFollows = 1;
                    CodeGenerate(ParseExpression(CONDITION_CONTEXT),
                        CONDITION_CONTEXT, ln3);
                    MatchCloseBracket();
                }
                ParseCodeBlock(ln2, ln3, 0);

                SequencePointFollows = 0;
                AssembleLabelNo(ln3);
                INITAOTV(ref AO4, BYTECONSTANT_OT, GOBJFIELD_CHAIN());
                Assembleg3(aload_gc, AO, AO4, AO);
                Assembleg1Branch(jnz_gc, AO, ln);
                AssembleLabelNo(ln2);
                return;

            /*  -------------------------------------------------------------------- */
            /*  (see routine above) ------------------------------------------------ */
            /*  -------------------------------------------------------------------- */

            case PRINT_CODE:
                GetNextToken();
                ParsePrintG(0); return;
            case PRINT_RET_CODE:
                GetNextToken();
                ParsePrintG(1); return;

            /*  -------------------------------------------------------------------- */
            /*  quit --------------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case QUIT_CODE:
                Assembleg0(quit_gc); break;

            /*  -------------------------------------------------------------------- */
            /*  remove <expression> ------------------------------------------------ */
            /*  -------------------------------------------------------------------- */

            case REMOVE_CODE:
                AO = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                CheckWarnSymbolType(in AO, OBJECT_T, 0, "\"remove\" statement");
                if ((RuntimeErrorCheckingSwitch != 0) && (VeneerMode == 0))
                    AssemblegCall1(VeneerRoutine(RT__ChR_VR), AO,
                        ZeroOperand);
                else
                    AssemblegCall1(VeneerRoutine(OB__Remove_VR), AO,
                        ZeroOperand);
                break;

            /*  -------------------------------------------------------------------- */
            /*  return [<expression>] ---------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case RETURN_CODE:
                GetNextToken();
                if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                {
                    Assembleg1(return_gc, OneOperand);
                    return;
                }
                PutTokenBack();
                AO = CodeGenerate(ParseExpression(RETURN_Q_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                Assembleg1(return_gc, AO);
                break;

            /*  -------------------------------------------------------------------- */
            /*  rfalse ------------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case RFALSE_CODE:
                Assembleg1(return_gc, ZeroOperand);
                break;

            /*  -------------------------------------------------------------------- */
            /*  rtrue -------------------------------------------------------------- */
            /*  -------------------------------------------------------------------- */

            case RTRUE_CODE:
                Assembleg1(return_gc, OneOperand);
                break;

            /*  -------------------------------------------------------------------- */
            /*  spaces <expression> ------------------------------------------------ */
            /*  -------------------------------------------------------------------- */

            case SPACES_CODE:
                AO = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);

                AssemblegStore(TempVar1, AO);

                INITAO(ref AO);
                AO.Value = 32; SetConstantOt(ref AO);

                Assembleg2Branch(jlt_gc, TempVar1, OneOperand,
                    ln = AllocLabel());
                AssembleLabelNo(ln2 = AllocLabel());
                Assembleg1(streamchar_gc, AO);
                AssemblegDec(TempVar1);
                Assembleg1Branch(jnz_gc, TempVar1, ln2);
                AssembleLabelNo(ln);
                break;

            /*  -------------------------------------------------------------------- */
            /*  string <expression> <literal-string> ------------------------------- */
            /*  -------------------------------------------------------------------- */

            case STRING_CODE:
                AO2 = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                if (IsConstantOt(AO2.Type) != 0 && AO2.Marker == 0)
                {
                    /* Compile-time check */
                    if (AO2.Value < 0 || AO2.Value >= MAX_DYNAMIC_STRINGS)
                    {
                        ErrorMaxDynamicStrings(AO2.Value);
                    }
                }
                GetNextToken();
                if (TokenType == DQ_TT)
                {
                    INITAOT(ref AO4, CONSTANT_OT);
                    /* This is not actually placed in low memory; Glulx
                       has no such concept. We use the LOWSTRING flag
                       for compatibility with older compiler behavior. */
                    AO4.Value = CompileString(TokenText, STRCTX_LOWSTRING);
                    AO4.Marker = STRING_MV;
                }
                else
                {
                    PutTokenBack();
                    AO4 = ParseExpression(CONSTANT_CONTEXT);
                }
                AssemblegCall2(VeneerRoutine(Dynam__String_VR),
                    AO2, AO4, ZeroOperand);
                break;

            /*  -------------------------------------------------------------------- */
            /*  style roman/reverse/bold/underline/fixed --------------------------- */
            /*  -------------------------------------------------------------------- */

            case STYLE_CODE:
                MiscKeywords.Enabled = 1;
                GetNextToken();
                MiscKeywords.Enabled = 0;
                if ((TokenType != MISC_KEYWORD_TT)
                    || ((TokenValue != ROMAN_MK)
                        && (TokenValue != REVERSE_MK)
                        && (TokenValue != BOLD_MK)
                        && (TokenValue != UNDERLINE_MK)
                        && (TokenValue != FIXED_MK)))
                {
                    EbfCurtokenError("'roman', 'bold', 'underline', 'reverse' or 'fixed'");
                    PanicModeErrorRecovery();
                    break;
                }

                /* Call glk_set_style() */

                INITAO(ref AO);
                AO.Value = 0x0086;
                SetConstantOt(ref AO);
                switch (TokenValue)
                {
                    case ROMAN_MK:
                    default:
                        AO2 = ZeroOperand; /* normal */
                        break;
                    case REVERSE_MK:
                        INITAO(ref AO2);
                        AO2.Value = 5; /* alert */
                        SetConstantOt(ref AO2);
                        break;
                    case BOLD_MK:
                        INITAO(ref AO2);
                        AO2.Value = 4; /* subheader */
                        SetConstantOt(ref AO2);
                        break;
                    case UNDERLINE_MK:
                        AO2 = OneOperand; /* emphasized */
                        break;
                    case FIXED_MK:
                        AO2 = TwoOperand; /* preformatted */
                        break;
                }
                AssemblegCall2(VeneerRoutine(Glk__Wrap_VR),
                    AO, AO2, ZeroOperand);
                break;

            /*  -------------------------------------------------------------------- */
            /*  switch (<expression>) <codeblock> ---------------------------------- */
            /*  -------------------------------------------------------------------- */

            case SWITCH_CODE:
                MatchOpenBracket();
                AO = CodeGenerate(ParseExpression(QUANTITY_CONTEXT),
                    QUANTITY_CONTEXT, -1);
                MatchCloseBracket();

                AssemblegStore(TempVar1, AO);

                ParseCodeBlock(ln = AllocLabel(), continue_label, 1);
                AssembleForwardLabelNo(ln);
                return;

            /*  -------------------------------------------------------------------- */
            /*  while (<condition>) <codeblock> ------------------------------------ */
            /*  -------------------------------------------------------------------- */

            case WHILE_CODE:
                AssembleLabelNo(ln = AllocLabel());
                MatchOpenBracket();

                CodeGenerate(ParseExpression(CONDITION_CONTEXT),
                    CONDITION_CONTEXT, ln2 = AllocLabel());
                MatchCloseBracket();

                ParseCodeBlock(ln2, ln, 0);
                SequencePointFollows = 0;
                if (ExecutionNeverReachesHere == 0)
                    AssemblegJump(ln);
                AssembleForwardLabelNo(ln2);
                return;

            /*  -------------------------------------------------------------------- */

            case SDEFAULT_CODE:
                Error("'default' without matching 'switch'"); break;
            case ELSE_CODE:
                Error("'else' without matching 'if'"); break;
            case UNTIL_CODE:
                Error("'until' without matching 'do'");
                PanicModeErrorRecovery(); return;

            /*  -------------------------------------------------------------------- */

            /* And a useful default, which will never be triggered in a complete
               Inform compiler, but which is important in development. */

            default:
                Error("*** Statement code gen: Can't generate yet ***\n");
                PanicModeErrorRecovery(); return;
        }

    StatementTerminator:

        GetNextToken();
        if ((TokenType != SEP_TT) || (TokenValue != SEMICOLON_SEP))
        {
            EbfCurtokenError("';'");
            PutTokenBack();
        }
    }

    /// <summary>C: <c>parse_statement</c>.</summary>
    internal void ParseStatement(int break_label, int continue_label)
    {
        int res;
        int saved_entire_flag;

        res = ParseNamedLabelStatements();
        if (res == 0)
            return;

        saved_entire_flag = (ExecutionNeverReachesHere & EXECSTATE_ENTIRE);
        if (ExecutionNeverReachesHere != 0)
            ExecutionNeverReachesHere |= EXECSTATE_ENTIRE;

        if (GlulxMode == 0)
            ParseStatementZ(break_label, continue_label);
        else
            ParseStatementG(break_label, continue_label);

        if (saved_entire_flag != 0)
            ExecutionNeverReachesHere |= EXECSTATE_ENTIRE;
        else
            ExecutionNeverReachesHere &= ~EXECSTATE_ENTIRE;
    }

    /// <summary>
    /// C: <c>parse_statement_singleexpr</c>. This does the same work as parse_statement(),
    /// but it's called if you've already parsed an expression (in void context) and you
    /// want to generate it as a statement. Essentially it's a copy of parse_statement()
    /// and parse_statement_z/g(), except we skip straight to the "expression-with-
    /// side-effects" bit and omit everything else.
    ///
    /// The caller doesn't need to pass break_label/continue_label; they're not used for
    /// this code path.
    /// </summary>
    internal void ParseStatementSingleexpr(AssemblyOperand AO)
    {
        int res;
        int saved_entire_flag;

        res = ParseNamedLabelStatements();
        if (res == 0)
            return;

        saved_entire_flag = (ExecutionNeverReachesHere & EXECSTATE_ENTIRE);
        if (ExecutionNeverReachesHere != 0)
            ExecutionNeverReachesHere |= EXECSTATE_ENTIRE;

        CodeGenerate(AO, VOID_CONTEXT, -1);

        if (VivcFlag != 0)
        {
            PanicModeErrorRecovery();
        }
        else
        {
            /* StatementTerminator... */
            GetNextToken();
            if ((TokenType != SEP_TT) || (TokenValue != SEMICOLON_SEP))
            {
                EbfCurtokenError("';'");
                PutTokenBack();
            }
        }

        if (saved_entire_flag != 0)
            ExecutionNeverReachesHere |= EXECSTATE_ENTIRE;
        else
            ExecutionNeverReachesHere &= ~EXECSTATE_ENTIRE;
    }

    /* ========================================================================= */
    /*   Data structure management routines                                      */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>init_states_vars</c>.</summary>
    internal void InitStatesVars()
    {
    }

    /// <summary>C: <c>states_begin_pass</c>.</summary>
    internal void StatesBeginPass()
    {
    }

    /// <summary>C: <c>states_allocate_arrays</c>.</summary>
    internal void StatesAllocateArrays()
    {
    }

    /// <summary>C: <c>states_free_arrays</c>.</summary>
    internal void StatesFreeArrays()
    {
    }
}
