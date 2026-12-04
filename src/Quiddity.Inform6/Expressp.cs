// Ported from Inform 6.45: expressp.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

/* ------------------------------------------------------------------------- */
/*   "expressp" :  The expression parser                                     */
/* ------------------------------------------------------------------------- */

public sealed partial class Inform6Compiler
{
    /* --- Interface to lexer -------------------------------------------------- */

    /// <summary>C: <c>static char[103] separators_to_operators</c></summary>
    internal sbyte[] SeparatorsToOperators = new sbyte[103];

    /// <summary>C: <c>static char[7] conditionals_to_operators</c></summary>
    internal sbyte[] ConditionalsToOperators = new sbyte[7];

    /// <summary>C: <c>static char[301] token_type_allowable</c></summary>
    internal sbyte[] TokenTypeAllowable = new sbyte[301];

    /// <summary>C: <c>#define NOT_AN_OPERATOR (char) 0x7e</c></summary>
    private const sbyte NOT_AN_OPERATOR = 0x7e;

    /// <summary>C: <c>static make_lexical_interface_tables</c>: <c>void (void)</c></summary>
    internal void MakeLexicalInterfaceTables()
    {
        int i;
        for (i = 0; i < 103; i++)
            SeparatorsToOperators[i] = NOT_AN_OPERATOR;
        for (i = 0; i < NUM_OPERATORS; i++)
            if (Operators[i].TokenType == SEP_TT)
                SeparatorsToOperators[Operators[i].TokenValue] = (sbyte)i;

        for (i = 0; i < 7; i++)  /*  7 being the size of keyword_group "conditions"  */
            ConditionalsToOperators[i] = NOT_AN_OPERATOR;
        for (i = 0; i < NUM_OPERATORS; i++)
            if (Operators[i].TokenType == CND_TT)
                ConditionalsToOperators[Operators[i].TokenValue] = (sbyte)i;

        for (i = 0; i < 301; i++) TokenTypeAllowable[i] = 0;

        TokenTypeAllowable[VARIABLE_TT] = 1;
        TokenTypeAllowable[SYSFUN_TT] = 1;
        TokenTypeAllowable[DQ_TT] = 1;
        TokenTypeAllowable[DICTWORD_TT] = 1;
        TokenTypeAllowable[SUBOPEN_TT] = 1;
        TokenTypeAllowable[SUBCLOSE_TT] = 1;
        TokenTypeAllowable[SMALL_NUMBER_TT] = 1;
        TokenTypeAllowable[LARGE_NUMBER_TT] = 1;
        TokenTypeAllowable[ACTION_TT] = 1;
        TokenTypeAllowable[SYSTEM_CONSTANT_TT] = 1;
        TokenTypeAllowable[OP_TT] = 1;
    }

    /// <summary>C: <c>static token_data current_token</c></summary>
    internal TokenData CurrentToken;

    /// <summary>C: <c>static token_data previous_token</c></summary>
    internal TokenData PreviousToken;

    /// <summary>C: <c>static token_data heldback_token</c></summary>
    internal TokenData HeldbackToken;

    /// <summary>C: <c>static int comma_allowed</c></summary>
    internal int CommaAllowed;

    /// <summary>C: <c>static int arrow_allowed</c></summary>
    internal int ArrowAllowed;

    /// <summary>C: <c>static int superclass_allowed</c></summary>
    internal int SuperclassAllowed;

    /// <summary>C: <c>static int bare_prop_allowed</c></summary>
    internal int BarePropAllowed;

    /// <summary>C: <c>static int array_init_ambiguity</c></summary>
    internal int ArrayInitAmbiguity;

    /// <summary>C: <c>static int action_ambiguity</c></summary>
    internal int ActionAmbiguity;

    /// <summary>C: <c>static int etoken_count</c></summary>
    internal int EtokenCount;

    /// <summary>C: <c>static int inserting_token</c></summary>
    internal int InsertingToken;

    /// <summary>C: <c>static int bracket_level</c></summary>
    internal int BracketLevel;

    /// <summary>C: <c>int[12] system_function_usage</c></summary>
    internal int[] SystemFunctionUsage = new int[12];

    /// <summary>C: <c>static get_next_etoken</c>: <c>int (void)</c></summary>
    internal int GetNextEtoken()
    {
        int v, symbol = 0, mark_symbol_as_used = FALSE,
            initial_bracket_level = BracketLevel;

        EtokenCount++;

        if (InsertingToken != 0)
        {
            CurrentToken = HeldbackToken;
            InsertingToken = FALSE;
        }
        else
        {
            GetNextToken();
            CurrentToken.Text = TokenText;
            CurrentToken.Value = TokenValue;
            CurrentToken.Type = TokenType;
            CurrentToken.Marker = 0;
            CurrentToken.Symindex = -1;
            CurrentToken.Symtype = 0;
            CurrentToken.Symflags = -1;
        }

        switch (CurrentToken.Type)
        {
            case LOCAL_VARIABLE_TT:
                CurrentToken.Type = VARIABLE_TT;
                Variables[CurrentToken.Value].Usage = TRUE;
                break;

            case DQ_TT:
                CurrentToken.Marker = STRING_MV;
                break;

            case SQ_TT:
                {
                    int unicode = TextToUnicode(TokenText);
                    if (TokenText[TextualFormLength] == 0)
                    {
                        if (GlulxMode == 0)
                        {
                            CurrentToken.Value = UnicodeToZscii(unicode);
                            if (CurrentToken.Value == 5)
                            {
                                UnicodeCharError("Character can be printed but not used as a value:", unicode);
                                CurrentToken.Value = '?';
                            }
                            if (CurrentToken.Value >= 0x100)
                                CurrentToken.Type = LARGE_NUMBER_TT;
                            else CurrentToken.Type = SMALL_NUMBER_TT;
                        }
                        else
                        {
                            CurrentToken.Value = unicode;
                            if (CurrentToken.Value >= 0x8000
                              || CurrentToken.Value < -0x8000)
                                CurrentToken.Type = LARGE_NUMBER_TT;
                            else CurrentToken.Type = SMALL_NUMBER_TT;
                        }
                    }
                    else
                    {
                        CurrentToken.Type = DICTWORD_TT;
                        CurrentToken.Marker = DWORD_MV;
                    }
                }
                break;

            case SYMBOL_TT:
                ReceiveSymbol(ref symbol, ref mark_symbol_as_used);
                break;

            case NUMBER_TT:
                if (GlulxMode == 0)
                {
                    if (CurrentToken.Value >= 256)
                        CurrentToken.Type = LARGE_NUMBER_TT;
                    else
                        CurrentToken.Type = SMALL_NUMBER_TT;
                }
                else
                {
                    if (CurrentToken.Value < -0x8000
                      || CurrentToken.Value >= 0x8000)
                        CurrentToken.Type = LARGE_NUMBER_TT;
                    else
                        CurrentToken.Type = SMALL_NUMBER_TT;
                }
                break;

            case SEP_TT:
                switch (CurrentToken.Value)
                {
                    case ARROW_SEP:
                        if (ArrowAllowed == 0)
                            CurrentToken.Type = ENDEXP_TT;
                        break;

                    case COMMA_SEP:
                        if ((BracketLevel == 0) && (CommaAllowed == 0))
                            CurrentToken.Type = ENDEXP_TT;
                        break;

                    case SUPERCLASS_SEP:
                        if ((BracketLevel == 0) && (SuperclassAllowed == 0))
                            CurrentToken.Type = ENDEXP_TT;
                        break;

                    case GREATER_SEP:
                        GetNextToken();
                        if ((TokenType == SEP_TT)
                            && ((TokenValue == SEMICOLON_SEP)
                               || (TokenValue == GREATER_SEP)))
                            CurrentToken.Type = ENDEXP_TT;
                        PutTokenBack();
                        break;

                    case OPENB_SEP:
                        BracketLevel++;
                        if (ExprTraceLevel >= 3)
                        {
                            Printf("Previous token type = %d\n", PreviousToken.Type);
                            Printf("Previous token val  = %d\n", PreviousToken.Value);
                        }
                        if ((PreviousToken.Type == OP_TT)
                            || (PreviousToken.Type == SUBOPEN_TT)
                            || (PreviousToken.Type == ENDEXP_TT)
                            || (ArrayInitAmbiguity != 0)
                            || ((BracketLevel == 1) && (ActionAmbiguity != 0)))
                            CurrentToken.Type = SUBOPEN_TT;
                        else
                        {
                            InsertingToken = TRUE;
                            HeldbackToken = CurrentToken;
                            CurrentToken.Text = "<call>";
                            BracketLevel--;
                        }
                        break;

                    case CLOSEB_SEP:
                        BracketLevel--;
                        if (BracketLevel < 0)
                            CurrentToken.Type = ENDEXP_TT;
                        else CurrentToken.Type = SUBCLOSE_TT;
                        break;

                    case SEMICOLON_SEP:
                        CurrentToken.Type = ENDEXP_TT; break;

                    case MINUS_SEP:
                        if ((PreviousToken.Type == OP_TT)
                            || (PreviousToken.Type == SUBOPEN_TT)
                            || (PreviousToken.Type == ENDEXP_TT))
                            CurrentToken.Value = UNARY_MINUS_SEP;
                        break;

                    case INC_SEP:
                        if ((PreviousToken.Type == VARIABLE_TT)
                            || (PreviousToken.Type == SUBCLOSE_TT)
                            || (PreviousToken.Type == LARGE_NUMBER_TT)
                            || (PreviousToken.Type == SMALL_NUMBER_TT))
                            CurrentToken.Value = POST_INC_SEP;
                        break;

                    case DEC_SEP:
                        if ((PreviousToken.Type == VARIABLE_TT)
                            || (PreviousToken.Type == SUBCLOSE_TT)
                            || (PreviousToken.Type == LARGE_NUMBER_TT)
                            || (PreviousToken.Type == SMALL_NUMBER_TT))
                            CurrentToken.Value = POST_DEC_SEP;
                        break;

                    case HASHHASH_SEP:
                        TokenText = CurrentToken.Text + 2;

                        /* ActionUsedAsConstant: */
                        CurrentToken.Type = ACTION_TT;
                        CurrentToken.Text = TokenText;
                        CurrentToken.Value = 0;
                        CurrentToken.Marker = ACTION_MV;
                        break;

                    case HASHADOLLAR_SEP:
                        ObsoleteWarning("'#a$Act' is now superseded by '##Act'");
                        TokenText = CurrentToken.Text + 3;

                        /* goto ActionUsedAsConstant: */
                        CurrentToken.Type = ACTION_TT;
                        CurrentToken.Text = TokenText;
                        CurrentToken.Value = 0;
                        CurrentToken.Marker = ACTION_MV;
                        break;

                    case HASHGDOLLAR_SEP:

                        /* This form generates the position of a global variable
                           in the global variables array. So Glob is the same as
                           #globals_array --> #g$Glob                                */

                        CurrentToken.Text += 3;
                        CurrentToken.Type = SYMBOL_TT;
                        symbol = GetSymbolIndex(CurrentToken.Text);
                        if (symbol < 0 || Symbols[symbol].Type != GLOBAL_VARIABLE_T)
                        {
                            EbfError(
                            "global variable name after '#g$'",
                            CurrentToken.Text);
                            CurrentToken.Value = 0;
                            CurrentToken.Type = SMALL_NUMBER_TT;
                            CurrentToken.Marker = 0;
                            break;
                        }
                        mark_symbol_as_used = TRUE;
                        CurrentToken.Value = Symbols[symbol].Value - MAX_LOCAL_VARIABLES;
                        CurrentToken.Marker = 0;
                        if (GlulxMode == 0)
                        {
                            if (CurrentToken.Value >= 0x100)
                                CurrentToken.Type = LARGE_NUMBER_TT;
                            else CurrentToken.Type = SMALL_NUMBER_TT;
                        }
                        else
                        {
                            if (CurrentToken.Value >= 0x8000
                              || CurrentToken.Value < -0x8000)
                                CurrentToken.Type = LARGE_NUMBER_TT;
                            else CurrentToken.Type = SMALL_NUMBER_TT;
                        }
                        break;

                    case HASHNDOLLAR_SEP:

                        /* This form is still needed for constants like #n$a (the
                           dictionary address of the word "a"), since 'a' means
                           the ASCII value of 'a'                                    */

                        if (C.Strlen(TokenText) > 4)
                            ObsoleteWarning(
                                "'#n$word' is now superseded by ''word''");
                        CurrentToken.Type = DICTWORD_TT;
                        CurrentToken.Value = 0;
                        CurrentToken.Text = TokenText + 3;
                        CurrentToken.Marker = DWORD_MV;
                        break;

                    case HASHRDOLLAR_SEP:

                        /*  This form -- #r$Routinename, to return the routine's     */
                        /*  packed address -- is needed far less often in Inform 6,  */
                        /*  where just giving the name Routine returns the packed    */
                        /*  address.  But it's used in a lot of Inform 5 code.       */

                        ObsoleteWarning(
                            "'#r$Routine' can now be written just 'Routine'");
                        CurrentToken.Text += 3;
                        CurrentToken.Type = SYMBOL_TT;
                        {
                            var unused = 0;
                            CurrentToken.Value = SymbolIndex(CurrentToken.Text, -1, ref unused);
                        }
                        /* goto ReceiveSymbol; */
                        ReceiveSymbol(ref symbol, ref mark_symbol_as_used);
                        break;

                    case HASHWDOLLAR_SEP:
                        Error("The obsolete '#w$word' construct has been removed");
                        break;

                    case HASH_SEP:
                        SystemConstants.Enabled = TRUE;
                        GetNextToken();
                        SystemConstants.Enabled = FALSE;
                        if (TokenType != SYSTEM_CONSTANT_TT)
                        {
                            EbfCurtokenError(
                            "'r$', 'n$', 'g$' or internal Inform constant name after '#'");
                            break;
                        }
                        else
                        {
                            CheckSystemConstantAvailable(TokenValue);
                            CurrentToken.Type = TokenType;
                            CurrentToken.Value = TokenValue;
                            CurrentToken.Text = TokenText;
                            CurrentToken.Marker = INCON_MV;
                        }
                        break;
                }
                break;

            case CND_TT:
                v = ConditionalsToOperators[CurrentToken.Value];
                if (v != NOT_AN_OPERATOR)
                {
                    CurrentToken.Type = OP_TT; CurrentToken.Value = v;
                }
                break;
        }

        if (CurrentToken.Type == SEP_TT)
        {
            v = SeparatorsToOperators[CurrentToken.Value];
            if (v != NOT_AN_OPERATOR)
            {
                if ((VeneerMode != 0)
                    || ((v != MESSAGE_OP) && (v != MPROP_NUM_OP)))
                {
                    CurrentToken.Type = OP_TT; CurrentToken.Value = v;
                    if (ArrayInitAmbiguity != 0 &&
                        ((v == MINUS_OP) || (v == UNARY_MINUS_OP)) &&
                        (initial_bracket_level == 0) &&
                        (EtokenCount != 1))
                        Warning("Without bracketing, the minus sign '-' is ambiguous");
                }
            }
        }

        /*  A feature of Inform making it annoyingly hard to parse left-to-right
            is that there is no clear delimiter for expressions; that is, the
            legal syntax often includes sequences of expressions with no
            intervening markers such as commas.  We therefore need to use some
            internal context to determine whether an end is in sight...          */

        if (TokenTypeAllowable[CurrentToken.Type] == 0)
        {
            if (ExprTraceLevel >= 3)
            {
                Printf("Discarding as not allowable: '%s' ", CurrentToken.Text);
                DescribeToken(in CurrentToken);
                Printf("\n");
            }
            CurrentToken.Type = ENDEXP_TT;
        }
        else
            if ((!((initial_bracket_level > 0)
                   || (PreviousToken.Type == ENDEXP_TT)
                   || ((PreviousToken.Type == OP_TT)
                       && (Operators[PreviousToken.Value].Usage != POST_U))
                   || (PreviousToken.Type == SYSFUN_TT)))
                && ((CurrentToken.Type != OP_TT)
                    || (Operators[CurrentToken.Value].Usage == PRE_U)))
            {
                if (ExprTraceLevel >= 3)
                {
                    Printf("Discarding as no longer part: '%s' ", CurrentToken.Text);
                    DescribeToken(in CurrentToken);
                    Printf("\n");
                }
                CurrentToken.Type = ENDEXP_TT;
            }
            else
            {
                if (mark_symbol_as_used != 0) Symbols[symbol].Flags |= USED_SFLAG;
                if (ExprTraceLevel >= 3)
                {
                    Printf("Expr token = '%s' ", CurrentToken.Text);
                    DescribeToken(in CurrentToken);
                    Printf("\n");
                }
            }

        if ((PreviousToken.Type == ENDEXP_TT)
            && (CurrentToken.Type == ENDEXP_TT)) return FALSE;

        PreviousToken = CurrentToken;

        return TRUE;
    }

    /// <summary>
    /// The code at upstream's label <c>ReceiveSymbol</c> in <c>get_next_etoken</c>, reached
    /// both for a symbol token and (by <c>goto</c>) for <c>#r$Routine</c>.
    /// </summary>
    private void ReceiveSymbol(ref int symbol, ref int mark_symbol_as_used)
    {
        int v;
        symbol = CurrentToken.Value;

        mark_symbol_as_used = TRUE;

        v = Symbols[symbol].Value;

        CurrentToken.Symindex = symbol;
        CurrentToken.Symtype = Symbols[symbol].Type;
        CurrentToken.Symflags = unchecked((int)Symbols[symbol].Flags);
        switch (Symbols[symbol].Type)
        {
            case ROUTINE_T:
                /* Replaced functions must always be backpatched
                   because there could be another definition coming. */
                if ((Symbols[symbol].Flags & REPLACE_SFLAG) != 0)
                {
                    CurrentToken.Marker = SYMBOL_MV;
                    v = symbol;
                    break;
                }
                CurrentToken.Marker = IROUTINE_MV;
                break;
            case GLOBAL_VARIABLE_T:
                CurrentToken.Marker = VARIABLE_MV;
                break;
            case OBJECT_T:
            case CLASS_T:
                /* All objects must be backpatched in Glulx. */
                if (GlulxMode != 0)
                    CurrentToken.Marker = OBJECT_MV;
                break;
            case ARRAY_T:
                CurrentToken.Marker = ARRAY_MV;
                break;
            case STATIC_ARRAY_T:
                CurrentToken.Marker = STATIC_ARRAY_MV;
                break;
            case INDIVIDUAL_PROPERTY_T:
                break;
            case CONSTANT_T:
                if ((Symbols[symbol].Flags & (UNKNOWN_SFLAG + CHANGE_SFLAG)) != 0)
                {
                    CurrentToken.Marker = SYMBOL_MV;
                    v = symbol;
                }
                else CurrentToken.Marker = 0;
                break;
            case LABEL_T:
                ErrorNamed("Label name used as value:", TokenText);
                break;
            default:
                CurrentToken.Marker = 0;
                break;
        }
        if ((Symbols[symbol].Flags & SYSTEM_SFLAG) != 0)
            CurrentToken.Marker = 0;

        CurrentToken.Value = v;

        if (GlulxMode == 0)
        {
            if (((CurrentToken.Marker != 0)
              && (CurrentToken.Marker != VARIABLE_MV))
              || (v < 0) || (v > 255))
                CurrentToken.Type = LARGE_NUMBER_TT;
            else CurrentToken.Type = SMALL_NUMBER_TT;
        }
        else
        {
            if (((CurrentToken.Marker != 0)
              && (CurrentToken.Marker != VARIABLE_MV))
              || (v < -0x8000) || (v >= 0x8000))
                CurrentToken.Type = LARGE_NUMBER_TT;
            else CurrentToken.Type = SMALL_NUMBER_TT;
        }

        if (Symbols[symbol].Type == GLOBAL_VARIABLE_T)
        {
            CurrentToken.Type = VARIABLE_TT;
            Variables[CurrentToken.Value].Usage = TRUE;
        }
    }

    /* --- Operator precedences and error values-------------------------------- */

    private const int LOWER_P = 101;
    private const int EQUAL_P = 102;
    private const int GREATER_P = 103;

    private const int BYPREC = -1;       /* Compare the precedence of two operators */

    private const int NOVAL_E = 1;       /* Missing operand error                */
    private const int CLOSEB_E = 2;      /* Unexpected close bracket             */
    private const int NOOP_E = 3;        /* Missing operator error               */
    private const int OPENB_E = 4;       /* Expression ends with an open bracket */
    private const int ASSOC_E = 5;       /* Associativity illegal error          */

    /// <summary>C: <c>const int[49] prec_table</c> (initialized)</summary>
    internal int[] PrecTable =
    [
        /*   a .......   (         )           end       op:pre      op:bin      op:post     term      */

        /* b  (    */    LOWER_P,  NOOP_E,     LOWER_P,  LOWER_P,    LOWER_P,    NOOP_E,     NOOP_E,
        /* .  )    */    EQUAL_P,  GREATER_P,  CLOSEB_E, GREATER_P,  GREATER_P,  GREATER_P,  GREATER_P,
        /* .  end  */    OPENB_E,  GREATER_P,  NOVAL_E,  GREATER_P,  GREATER_P,  GREATER_P,  GREATER_P,
        /* .  op:pre  */ LOWER_P,  NOOP_E,     LOWER_P,  BYPREC,     BYPREC,     NOOP_E,     NOOP_E,
        /* .  op:bin  */ LOWER_P,  GREATER_P,  LOWER_P,  BYPREC,     BYPREC,     BYPREC,     GREATER_P,
        /* .  op:post */ LOWER_P,  GREATER_P,  LOWER_P,  BYPREC,     BYPREC,     BYPREC,     GREATER_P,
        /* .  term */    LOWER_P,  NOOP_E,     LOWER_P,  LOWER_P,    LOWER_P,    NOOP_E,     NOOP_E,
    ];

    /// <summary>C: <c>static find_prec</c>: <c>int (const token_data *, const token_data *)</c></summary>
    internal int FindPrec(in TokenData a, in TokenData b)
    {
        /*  We are comparing the precedence of tokens  a  and  b
            (where a occurs to the left of b).  If the expression is correct,
            the only possible values are GREATER_P, LOWER_P or EQUAL_P;
            if it is malformed then one of the *_E results.

            Note that this routine is not symmetrical and that the relation
            is not trichotomous.

            If a and b are equal (and aren't brackets), then

                a LOWER_P a     if a right-associative
                a GREATER_P a   if a left-associative
        */

        int ai, bi, j, l1, l2;

        /*   Select a column and row in prec_table, based on the type of
             a and b. If a/b is an operator, we have to distinguish three
             columns/rows depending on whether the operator is prefix,
             postfix, or neither.
        */

        switch (a.Type)
        {
            case SUBOPEN_TT: ai = 0; break;
            case SUBCLOSE_TT: ai = 1; break;
            case ENDEXP_TT: ai = 2; break;
            case OP_TT:
                if (Operators[a.Value].Usage == PRE_U)
                    ai = 3;
                else if (Operators[a.Value].Usage == POST_U)
                    ai = 5;
                else
                    ai = 4;
                break;
            default: ai = 6; break;
        }
        switch (b.Type)
        {
            case SUBOPEN_TT: bi = 0; break;
            case SUBCLOSE_TT: bi = 1; break;
            case ENDEXP_TT: bi = 2; break;
            case OP_TT:
                if (Operators[b.Value].Usage == PRE_U)
                    bi = 3;
                else if (Operators[b.Value].Usage == POST_U)
                    bi = 5;
                else
                    bi = 4;
                break;
            default: bi = 6; break;
        }

        j = PrecTable[ai + 7 * bi];
        if (j != BYPREC) return j;

        /* BYPREC is the (a=OP, b=OP) cases. We must compare the precedence of the
           two operators.
           (We've already eliminated invalid cases like (a++ --b).)
        */
        l1 = Operators[a.Value].Precedence;
        l2 = Operators[b.Value].Precedence;
        if (Operators[b.Value].Usage == PRE_U) return LOWER_P;
        if (Operators[a.Value].Usage == POST_U) return GREATER_P;

        /*  Anomalous rule to resolve the function call precedence, which is
            different on the right from on the left, e.g., in:

                     alpha.beta(gamma)
                     beta(gamma).alpha
        */

        if ((l1 == 11) && (l2 > 11)) return GREATER_P;

        if (l1 < l2) return LOWER_P;
        if (l1 > l2) return GREATER_P;
        switch (Operators[a.Value].Associativity)
        {
            case L_A: return GREATER_P;
            case R_A: return LOWER_P;
            case 0: return ASSOC_E;
        }
        return GREATER_P;
    }

    /* --- Converting token to operand ----------------------------------------- */

    /* List used to generate gameinfo.dbg.
       Must match the switch statement below. */
    /// <summary>C: <c>int[45] z_system_constant_list</c> (initialized)</summary>
    internal int[] ZSystemConstantList =
    [
        adjectives_table_SC,
        actions_table_SC,
        classes_table_SC,
        identifiers_table_SC,
        preactions_table_SC,
        largest_object_SC,
        strings_offset_SC,
        code_offset_SC,
        actual_largest_object_SC,
        static_memory_offset_SC,
        array_names_offset_SC,
        readable_memory_offset_SC,
        cpv__start_SC,
        cpv__end_SC,
        ipv__start_SC,
        ipv__end_SC,
        array__start_SC,
        array__end_SC,
        highest_attribute_number_SC,
        attribute_names_array_SC,
        highest_property_number_SC,
        property_names_array_SC,
        highest_action_number_SC,
        action_names_array_SC,
        highest_fake_action_number_SC,
        fake_action_names_array_SC,
        highest_routine_number_SC,
        routine_names_array_SC,
        routines_array_SC,
        routine_flags_array_SC,
        highest_global_number_SC,
        global_names_array_SC,
        globals_array_SC,
        global_flags_array_SC,
        highest_array_number_SC,
        array_names_array_SC,
        array_flags_array_SC,
        highest_constant_number_SC,
        constant_names_array_SC,
        highest_class_number_SC,
        class_objects_array_SC,
        highest_object_number_SC,
        dictionary_table_SC,
        grammar_table_SC,
        -1,
    ];

    /// <summary>C: <c>static check_system_constant_available</c>: <c>void (int)</c></summary>
    internal void CheckSystemConstantAvailable(int t)
    {
        if (OMIT_SYMBOL_TABLE != 0)
        {
            /* Certain system constants refer to the symbol table, which
               is meaningless if OMIT_SYMBOL_TABLE is set. */
            switch (t)
            {
                case identifiers_table_SC:
                case attribute_names_array_SC:
                case property_names_array_SC:
                case action_names_array_SC:
                case fake_action_names_array_SC:
                case array_names_offset_SC:
                case global_names_array_SC:
                case routine_names_array_SC:
                case constant_names_array_SC:
                    ErrorNamed("OMIT_SYMBOL_TABLE omits system constant", SystemConstants.Keywords[t]);
                    break;
                default:
                    break;
            }
        }
    }

    /// <summary>C: <c>static value_of_system_constant_z</c>: <c>int32 (int)</c></summary>
    internal int ValueOfSystemConstantZ(int t)
    {
        switch (t)
        {
            case adjectives_table_SC:
                return AdjectivesOffset;
            case actions_table_SC:
                return ActionsOffset;
            case classes_table_SC:
                return ClassNumbersOffset;
            case identifiers_table_SC:
                return IdentifierNamesOffset;
            case preactions_table_SC:
                return PreactionsOffset;
            case largest_object_SC:
                return 256 + NoObjects - 1;
            case strings_offset_SC:
                return StringsOffset / ScaleFactor;
            case code_offset_SC:
                return CodeOffset / ScaleFactor;
            case actual_largest_object_SC:
                return NoObjects;
            case static_memory_offset_SC:
                return StaticMemoryOffset;
            case array_names_offset_SC:
                return ArrayNamesOffset;
            case readable_memory_offset_SC:
                return WriteCodeAt;
            case cpv__start_SC:
                return PropValuesOffset;
            case cpv__end_SC:
                return ClassNumbersOffset;
            case ipv__start_SC:
                return IndividualsOffset;
            case ipv__end_SC:
                return VariablesOffset;
            case array__start_SC:
                return ArraysOffset;
            case array__end_SC:
                return StaticMemoryOffset;
            case dictionary_table_SC:
                return DictionaryOffset;
            case grammar_table_SC:
                return StaticMemoryOffset;

            case highest_attribute_number_SC:
                return NoAttributes - 1;
            case attribute_names_array_SC:
                return AttributeNamesOffset;

            case highest_property_number_SC:
                return NoIndividualProperties - 1;
            case property_names_array_SC:
                return IdentifierNamesOffset + 2;

            case highest_action_number_SC:
                return NoActions - 1;
            case action_names_array_SC:
                return ActionNamesOffset;

            case highest_fake_action_number_SC:
                return LowestFakeAction() + NoFakeActions - 1;
            case fake_action_names_array_SC:
                return FakeActionNamesOffset;

            case highest_routine_number_SC:
                return NoNamedRoutines - 1;
            case routine_names_array_SC:
                return RoutineNamesOffset;
            case routines_array_SC:
                return RoutinesArrayOffset;
            case routine_flags_array_SC:
                return RoutineFlagsArrayOffset;
            case highest_global_number_SC:
                return 16 + NoGlobals - 1;
            case global_names_array_SC:
                return GlobalNamesOffset;
            case globals_array_SC:
                return VariablesOffset;
            case global_flags_array_SC:
                return GlobalFlagsArrayOffset;
            case highest_array_number_SC:
                return NoArrays - 1;
            case array_names_array_SC:
                return ArrayNamesOffset;
            case array_flags_array_SC:
                return ArrayFlagsArrayOffset;
            case highest_constant_number_SC:
                return NoNamedConstants - 1;
            case constant_names_array_SC:
                return ConstantNamesOffset;
            case highest_class_number_SC:
                return NoClasses - 1;
            case class_objects_array_SC:
                return ClassNumbersOffset;
            case highest_object_number_SC:
                return NoObjects - 1;
            case highest_meta_action_number_SC:
                if (GRAMMAR_META_FLAG == 0)
                    ErrorNamed("Must set $GRAMMAR_META_FLAG to use option:", SystemConstants.Keywords[t]);
                return (NoMetaActions - 1) & 0xFFFF;
        }

        ErrorNamed("System constant not implemented in Z-code",
            SystemConstants.Keywords[t]);

        return 0;
    }

    /* List used to generate gameinfo.dbg.
       Must match the switch statement below. */
    /// <summary>C: <c>int[13] glulx_system_constant_list</c> (initialized)</summary>
    internal int[] GlulxSystemConstantList =
    [
        classes_table_SC,
        identifiers_table_SC,
        array_names_offset_SC,
        cpv__start_SC,
        cpv__end_SC,
        dictionary_table_SC,
        dynam_string_table_SC,
        grammar_table_SC,
        actions_table_SC,
        globals_array_SC,
        highest_class_number_SC,
        highest_object_number_SC,
        -1,
    ];

    /// <summary>C: <c>static value_of_system_constant_g</c>: <c>int32 (int)</c></summary>
    internal int ValueOfSystemConstantG(int t)
    {
        switch (t)
        {
            case classes_table_SC:
                return WriteRAMAt + ClassNumbersOffset;
            case identifiers_table_SC:
                return WriteRAMAt + IdentifierNamesOffset;
            case array_names_offset_SC:
                return WriteRAMAt + ArrayNamesOffset;
            case cpv__start_SC:
                return PropDefaultsOffset;
            case cpv__end_SC:
                return WriteRAMAt + ClassNumbersOffset;
            case dictionary_table_SC:
                return DictionaryOffset;
            case dynam_string_table_SC:
                return AbbreviationsOffset;
            case grammar_table_SC:
                return GrammarTableOffset;
            case actions_table_SC:
                return ActionsOffset;
            case globals_array_SC:
                return VariablesOffset;
            case highest_class_number_SC:
                return NoClasses - 1;
            case highest_object_number_SC:
                return NoObjects - 1;
            case highest_action_number_SC:
                return NoActions - 1;
            case action_names_array_SC:
                return WriteRAMAt + ActionNamesOffset;
            case lowest_fake_action_number_SC:
                return LowestFakeAction();
            case highest_fake_action_number_SC:
                return LowestFakeAction() + NoFakeActions - 1;
            case fake_action_names_array_SC:
                return WriteRAMAt + FakeActionNamesOffset;

            case highest_meta_action_number_SC:
                if (GRAMMAR_META_FLAG == 0)
                    ErrorNamed("Must set $GRAMMAR_META_FLAG to use option:", SystemConstants.Keywords[t]);
                return NoMetaActions - 1;
        }

        ErrorNamed("System constant not implemented in Glulx",
                    SystemConstants.Keywords[t]);

        return 0;
    }

    /// <summary>C: <c>value_of_system_constant</c>: <c>int32 (int)</c></summary>
    internal int ValueOfSystemConstant(int t)
    {
        if (GlulxMode == 0)
            return ValueOfSystemConstantZ(t);
        else
            return ValueOfSystemConstantG(t);
    }

    /// <summary>C: <c>name_of_system_constant</c>: <c>char *(int)</c></summary>
    internal CStr NameOfSystemConstant(int t)
    {
        if (t < 0 || t >= NO_SYSTEM_CONSTANTS)
        {
            return "???";
        }
        return SystemConstants.Keywords[t];
    }

    /// <summary>C: <c>static evaluate_term</c>: <c>int (const token_data *, assembly_operand *)</c></summary>
    internal int EvaluateTerm(in TokenData t, ref AssemblyOperand o)
    {
        /*  If the given token is a constant, evaluate it into the operand.
            For now, the identifiers are considered variables.

            Returns FALSE if it fails to understand type. */

        int v;

        o.Marker = t.Marker;
        o.Symindex = t.Symindex;

        switch (t.Type)
        {
            case LARGE_NUMBER_TT:
                v = t.Value;
                if (GlulxMode == 0)
                {
                    if (v < 0) v = v + 0x10000;
                    o.Type = LONG_CONSTANT_OT;
                    o.Value = v;
                }
                else
                {
                    o.Value = v;
                    o.Type = CONSTANT_OT;
                }
                return TRUE;
            case SMALL_NUMBER_TT:
                v = t.Value;
                if (GlulxMode == 0)
                {
                    if (v < 0) v = v + 0x10000;
                    o.Type = SHORT_CONSTANT_OT;
                    o.Value = v;
                }
                else
                {
                    o.Value = v;
                    SetConstantOt(ref o);
                }
                return TRUE;
            case DICTWORD_TT:
                /*  Find the dictionary address, adding to dictionary if absent */
                if (GlulxMode == 0)
                    o.Type = LONG_CONSTANT_OT;
                else
                    o.Type = CONSTANT_OT;
                o.Value = DictionaryAdd(t.Text, NOUN_DFLAG, 0, 0);
                return TRUE;
            case DQ_TT:
                /*  Create as a static string  */
                if (GlulxMode == 0)
                    o.Type = LONG_CONSTANT_OT;
                else
                    o.Type = CONSTANT_OT;
                o.Value = CompileString(t.Text, STRCTX_GAME);
                return TRUE;
            case VARIABLE_TT:
                if (GlulxMode == 0)
                {
                    o.Type = VARIABLE_OT;
                }
                else
                {
                    if (t.Value >= MAX_LOCAL_VARIABLES)
                    {
                        o.Type = GLOBALVAR_OT;
                    }
                    else
                    {
                        /* This includes "local variable zero", which is really
                           the stack-pointer magic variable. */
                        o.Type = LOCALVAR_OT;
                    }
                }
                o.Value = t.Value;
                return TRUE;
            case SYSFUN_TT:
                if (GlulxMode == 0)
                {
                    o.Type = VARIABLE_OT;
                    o.Value = t.Value + 256;
                }
                else
                {
                    o.Type = SYSFUN_OT;
                    o.Value = t.Value;
                }
                SystemFunctionUsage[t.Value] = 1;
                return TRUE;
            case ACTION_TT:
                o = ActionOfName(t.Text);
                return TRUE;
            case SYSTEM_CONSTANT_TT:
                /*  Certain system constants depend only on the
                    version number and need no backpatching, as they
                    are known in advance.  We can therefore evaluate
                    them immediately.  */
                if (GlulxMode == 0)
                {
                    o.Type = LONG_CONSTANT_OT;
                    switch (t.Value)
                    {
                        case version_number_SC:
                            o.Type = SHORT_CONSTANT_OT;
                            o.Marker = 0;
                            v = VersionNumber; break;
                        case dict_par1_SC:
                            o.Type = SHORT_CONSTANT_OT;
                            o.Marker = 0;
                            v = (VersionNumber == 3) ? 4 : 6; break;
                        case dict_par2_SC:
                            o.Type = SHORT_CONSTANT_OT;
                            o.Marker = 0;
                            v = (VersionNumber == 3) ? 5 : 7; break;
                        case dict_par3_SC:
                            o.Type = SHORT_CONSTANT_OT;
                            o.Marker = 0;
                            if (ZCODE_LESS_DICT_DATA != 0)
                                Error("#dict_par3 is unavailable when ZCODE_LESS_DICT_DATA is set");
                            v = (VersionNumber == 3) ? 6 : 8; break;
                        case lowest_attribute_number_SC:
                        case lowest_action_number_SC:
                        case lowest_routine_number_SC:
                        case lowest_array_number_SC:
                        case lowest_constant_number_SC:
                        case lowest_class_number_SC:
                            o.Type = SHORT_CONSTANT_OT; o.Marker = 0; v = 0; break;
                        case lowest_object_number_SC:
                        case lowest_property_number_SC:
                            o.Type = SHORT_CONSTANT_OT; o.Marker = 0; v = 1; break;
                        case lowest_global_number_SC:
                            o.Type = SHORT_CONSTANT_OT; o.Marker = 0; v = 16; break;
                        case lowest_fake_action_number_SC:
                            o.Type = LONG_CONSTANT_OT; o.Marker = 0;
                            v = LowestFakeAction(); break;
                        case oddeven_packing_SC:
                            o.Type = SHORT_CONSTANT_OT; o.Marker = 0;
                            v = OddevenPackingSwitch; break;
                        default:
                            v = t.Value;
                            o.Marker = INCON_MV;
                            break;
                    }
                    o.Value = v;
                }
                else
                {
                    o.Type = CONSTANT_OT;
                    switch (t.Value)
                    {
                        /* The three dict_par flags point at the lower byte
                           of the flag field, because the library is written
                           to expect one-byte fields, even though the compiler
                           generates a dictionary with room for two. */
                        case dict_par1_SC:
                            o.Marker = 0;
                            o.Value = DICT_ENTRY_FLAG_POS + 1;
                            SetConstantOt(ref o);
                            return TRUE;
                        case dict_par2_SC:
                            o.Marker = 0;
                            o.Value = DICT_ENTRY_FLAG_POS + 3;
                            SetConstantOt(ref o);
                            return TRUE;
                        case dict_par3_SC:
                            o.Marker = 0;
                            o.Value = DICT_ENTRY_FLAG_POS + 5;
                            SetConstantOt(ref o);
                            return TRUE;

                        case lowest_attribute_number_SC:
                        case lowest_action_number_SC:
                        case lowest_routine_number_SC:
                        case lowest_array_number_SC:
                        case lowest_constant_number_SC:
                        case lowest_class_number_SC:
                            o.Type = BYTECONSTANT_OT;
                            o.Marker = 0;
                            v = 0;
                            break;
                        case lowest_object_number_SC:
                        case lowest_property_number_SC:
                            o.Type = BYTECONSTANT_OT;
                            o.Marker = 0;
                            v = 1;
                            break;

                        default:
                            v = t.Value;
                            o.Marker = INCON_MV;
                            break;
                    }
                    o.Value = v;
                }
                return TRUE;
            default:
                return FALSE;
        }
    }

    /* --- Emitter ------------------------------------------------------------- */

    /// <summary>C: <c>expression_tree_node * ET</c> (allocated to ET_used)</summary>
    internal ExpressionTreeNode[] ET = null!;

    /// <summary>C: <c>static memory_list ET_memlist</c></summary>
    internal MemoryList ETMemlist = new();

    /// <summary>C: <c>static int ET_used</c></summary>
    internal int ETUsed;

    /// <summary>C: <c>clear_expression_space</c>: <c>void (void)</c></summary>
    internal void ClearExpressionSpace()
    {
        ETUsed = 0;
    }

    private const int FUNCTION_VALUE_MARKER = 1;
    private const int ARGUMENT_VALUE_MARKER = 2;
    private const int OR_VALUE_MARKER = 3;

    /// <summary>C: <c>static emitterstackinfo * emitter_stack</c> (allocated to emitter_sp)</summary>
    internal Emitterstackinfo[] EmitterStack = null!;

    /// <summary>C: <c>static memory_list emitter_stack_memlist</c></summary>
    internal MemoryList EmitterStackMemlist = new();

    /// <summary>C: <c>static int emitter_sp</c></summary>
    internal int EmitterSp;

    /// <summary>C: <c>static is_property_t</c>: <c>int (int)</c></summary>
    internal int IsPropertyT(int symbol_type)
    {
        return ((symbol_type == PROPERTY_T) || (symbol_type == INDIVIDUAL_PROPERTY_T)) ? 1 : 0;
    }

    /// <summary>C: <c>static mark_top_of_emitter_stack</c>: <c>void (int, const token_data *)</c></summary>
    internal void MarkTopOfEmitterStack(int marker, in TokenData t)
    {
        if (EmitterSp < 1)
        {
            CompilerError("SR error: Attempt to add a marker to the top of an empty emitter stack");
            return;
        }
        if (ExprTraceLevel >= 2)
        {
            Printf("Marking top of emitter stack (which is ");
            PrintOperand(in EmitterStack[EmitterSp - 1].Op, FALSE);
            Printf(") as ");
            switch (marker)
            {
                case FUNCTION_VALUE_MARKER:
                    Printf("FUNCTION");
                    break;
                case ARGUMENT_VALUE_MARKER:
                    Printf("ARGUMENT");
                    break;
                case OR_VALUE_MARKER:
                    Printf("OR_VALUE");
                    break;
                default:
                    Printf("UNKNOWN");
                    break;
            }
            Printf("\n");
        }
        if (EmitterStack[EmitterSp - 1].Marker != 0)
        {
            if (marker == ARGUMENT_VALUE_MARKER)
            {
                Warning("Ignoring spurious leading comma");
                return;
            }
            ErrorNamed("Missing operand for", t.Text);
            EnsureMemoryListAvailable(EmitterStackMemlist, EmitterSp + 1);
            EmitterStack[EmitterSp].Marker = 0;
            EmitterStack[EmitterSp].BracketCount = 0;
            EmitterStack[EmitterSp].Op = ZeroOperand;
            EmitterSp++;
        }
        EmitterStack[EmitterSp - 1].Marker = marker;
    }

    /// <summary>C: <c>static add_bracket_layer_to_emitter_stack</c>: <c>void (int)</c></summary>
    internal void AddBracketLayerToEmitterStack(int depth)
    {
        /* There's no point in tracking bracket layers that don't fence off any values. */
        if (EmitterSp < depth + 1) return;
        if (ExprTraceLevel >= 2)
            Printf("Adding bracket layer (depth %d)\n", depth);
        ++EmitterStack[EmitterSp - depth - 1].BracketCount;
    }

    /// <summary>C: <c>static remove_bracket_layer_from_emitter_stack</c>: <c>void ()</c></summary>
    internal void RemoveBracketLayerFromEmitterStack()
    {
        /* Bracket layers that don't fence off any values will not have been tracked. */
        if (EmitterSp < 2) return;
        if (ExprTraceLevel >= 2)
            Printf("Removing bracket layer\n");
        if (EmitterStack[EmitterSp - 2].BracketCount <= 0)
        {
            CompilerError("SR error: Attempt to remove a nonexistent bracket layer from the emitter stack");
            return;
        }
        --EmitterStack[EmitterSp - 2].BracketCount;
    }

    /// <summary>C: <c>static emit_token</c>: <c>void (const token_data *)</c></summary>
    internal void EmitToken(in TokenData t)
    {
        AssemblyOperand o1 = default, o2 = default; int arity, stack_size, i;
        int op_node_number, operand_node_number, previous_node_number;
        int x = 0;

        if (ExprTraceLevel >= 2)
        {
            Printf("Output: %-19s%21s ", t.Text, "");
            for (i = 0; i < EmitterSp; i++)
            {
                PrintOperand(in EmitterStack[i].Op, FALSE); Printf(" ");
                if (EmitterStack[i].Marker == FUNCTION_VALUE_MARKER) Printf(":FUNCTION ");
                if (EmitterStack[i].Marker == ARGUMENT_VALUE_MARKER) Printf(":ARGUMENT ");
                if (EmitterStack[i].Marker == OR_VALUE_MARKER) Printf(":OR ");
                if (EmitterStack[i].BracketCount != 0) Printf(":BRACKETS(%d) ", EmitterStack[i].BracketCount);
            }
            Printf("\n");
        }

        if (t.Type == SUBOPEN_TT) return;

        stack_size = 0;
        while ((stack_size < EmitterSp) &&
               EmitterStack[EmitterSp - stack_size - 1].Marker == 0 &&
               EmitterStack[EmitterSp - stack_size - 1].BracketCount == 0)
            stack_size++;

        if (t.Type == SUBCLOSE_TT)
        {
            if (stack_size < EmitterSp && EmitterStack[EmitterSp - stack_size - 1].BracketCount != 0)
            {
                if (stack_size == 0)
                {
                    Error("No expression between brackets '(' and ')'");
                    EnsureMemoryListAvailable(EmitterStackMemlist, EmitterSp + 1);
                    EmitterStack[EmitterSp].Op = ZeroOperand;
                    EmitterStack[EmitterSp].Marker = 0;
                    EmitterStack[EmitterSp].BracketCount = 0;
                    EmitterSp++;
                }
                else if (stack_size < 1)
                    CompilerError("SR error: emitter stack empty in subexpression");
                else if (stack_size > 1)
                    CompilerError("SR error: emitter stack overfull in subexpression");
                RemoveBracketLayerFromEmitterStack();
            }
            return;
        }

        if (t.Type != OP_TT)
        {
            EnsureMemoryListAvailable(EmitterStackMemlist, EmitterSp + 1);
            EmitterStack[EmitterSp].Marker = 0;
            EmitterStack[EmitterSp].BracketCount = 0;

            if (EvaluateTerm(in t, ref EmitterStack[EmitterSp++].Op) == 0)
                CompilerErrorNamed("Emit token error:", t.Text);
            return;
        }

        /* A comma is argument-separating if it follows an argument (or a function
           call, since we ignore spurious leading commas in function argument lists)
           with no intervening brackets.  Function calls are variadic, so we don't
           apply argument-separating commas. */
        if (t.Value == COMMA_OP &&
            stack_size < EmitterSp &&
            (EmitterStack[EmitterSp - stack_size - 1].Marker == ARGUMENT_VALUE_MARKER ||
             EmitterStack[EmitterSp - stack_size - 1].Marker == FUNCTION_VALUE_MARKER) &&
            EmitterStack[EmitterSp - stack_size - 1].BracketCount == 0)
        {
            if (ExprTraceLevel >= 2)
                Printf("Treating comma as argument-separating\n");
            return;
        }

        if (t.Value == OR_OP)
            return;

        arity = 1;
        if (t.Value == FCALL_OP)
        {
            if (ExprTraceLevel >= 3)
            {
                Printf("FCALL_OP finds marker stack: ");
                for (x = 0; x < EmitterSp; x++) Printf("%d ", EmitterStack[x].Marker);
                Printf("\n");
            }
            if (EmitterStack[EmitterSp - 1].Marker == ARGUMENT_VALUE_MARKER)
                Warning("Ignoring spurious trailing comma");
            while (EmitterStack[EmitterSp - arity].Marker != FUNCTION_VALUE_MARKER)
            {
                if ((GlulxMode != 0 &&
                     EmitterStack[EmitterSp - arity].Op.Type == SYSFUN_OT) ||
                    (GlulxMode == 0 &&
                     EmitterStack[EmitterSp - arity].Op.Type == VARIABLE_OT &&
                     EmitterStack[EmitterSp - arity].Op.Value >= 256 &&
                     EmitterStack[EmitterSp - arity].Op.Value < 288))
                {
                    int index = EmitterStack[EmitterSp - arity].Op.Value;
                    if (GlulxMode == 0)
                        index -= 256;
                    if (index >= 0 && index < NUMBER_SYSTEM_FUNCTIONS)
                        ErrorNamed("System function name used as a value:", SystemFunctions.Keywords[index]);
                    else
                        CompilerError("Found unnamed system function used as a value");
                    EmitterStack[EmitterSp - arity].Op = ZeroOperand;
                }
                ++arity;
            }
        }
        else
        {
            arity = 1;
            if (Operators[t.Value].Usage == IN_U) arity = 2;

            if (Operators[t.Value].Precedence == 3)
            {
                arity = 2;
                x = EmitterSp - 1;
                if (EmitterStack[x].Marker == 0 && EmitterStack[x].BracketCount == 0)
                {
                    for (--x; EmitterStack[x].Marker == OR_VALUE_MARKER && EmitterStack[x].BracketCount == 0; --x)
                    {
                        ++arity;
                        ++stack_size;
                    }
                    for (; x >= 0 && EmitterStack[x].Marker == 0 && EmitterStack[x].BracketCount == 0; --x)
                        ++stack_size;
                }
            }

            if (arity > stack_size)
            {
                ErrorNamed("Missing operand for", t.Text);
                while (arity > stack_size)
                {
                    EnsureMemoryListAvailable(EmitterStackMemlist, EmitterSp + 1);
                    EmitterStack[EmitterSp].Marker = 0;
                    EmitterStack[EmitterSp].BracketCount = 0;
                    EmitterStack[EmitterSp].Op = ZeroOperand;
                    EmitterSp++;
                    stack_size++;
                }
            }
        }

        /* pseudo-typecheck in 6.30: catch an unqualified property name */
        for (i = 1; i <= arity; i++)
        {
            o1 = EmitterStack[EmitterSp - i].Op;
            if ((o1.Symindex >= 0)
                && IsPropertyT(Symbols[o1.Symindex].Type) != 0)
            {
                switch (t.Value)
                {
                    case FCALL_OP:
                    case SETEQUALS_OP:
                    case NOTEQUAL_OP:
                    case CONDEQUALS_OP:
                    case PROVIDES_OP:
                    case NOTPROVIDES_OP:
                    case PROP_ADD_OP:
                    case PROP_NUM_OP:
                    case SUPERCLASS_OP:
                    case MPROP_ADD_OP:
                    case MESSAGE_OP:
                    case PROPERTY_OP:
                        if (i < arity) break;
                        /* Fall through */
                        goto case GE_OP;
                    case GE_OP:
                    case LE_OP:
                        /* Direction properties "n_to", etc *are* compared
                           in some libraries. They have STAR_SFLAG to tell us
                           to skip the warning. */
                        if ((i < arity)
                            && (Symbols[o1.Symindex].Flags & STAR_SFLAG) != 0) break;
                        /* Fall through */
                        Warning("Property name in expression is not qualified by object");
                        break;
                    default:
                        Warning("Property name in expression is not qualified by object");
                        break;
                }
            }
        }

        switch (arity)
        {
            case 1:
                o1 = EmitterStack[EmitterSp - 1].Op;
                if ((o1.Marker == 0) && IsConstantOt(o1.Type) != 0)
                {
                    switch (t.Value)
                    {
                        case UNARY_MINUS_OP:
                            if ((uint)o1.Value == 0x80000000)
                                x = unchecked((int)0x80000000);
                            else
                                x = -o1.Value;
                            goto FoldConstant;
                        case ARTNOT_OP:
                            if (GlulxMode == 0)
                                x = (~o1.Value) & 0xffff;
                            else
                                x = ~o1.Value;
                            goto FoldConstant;
                        case LOGNOT_OP:
                            if (o1.Value != 0) x = 0; else x = 1;
                            goto FoldConstant;
                    }
                }
                break;

            case 2:
                o1 = EmitterStack[EmitterSp - 2].Op;
                o2 = EmitterStack[EmitterSp - 1].Op;

                if ((o1.Marker == 0) && (o2.Marker == 0)
                    && IsConstantOt(o1.Type) != 0 && IsConstantOt(o2.Type) != 0)
                {
                    int ov1, ov2;
                    if (GlulxMode != 0)
                    {
                        ov1 = o1.Value;
                        ov2 = o2.Value;
                    }
                    else
                    {
                        ov1 = (o1.Value >= 0x8000) ? (o1.Value - 0x10000) : o1.Value;
                        ov2 = (o2.Value >= 0x8000) ? (o2.Value - 0x10000) : o2.Value;
                    }

                    switch (t.Value)
                    {
                        case PLUS_OP: x = unchecked(ov1 + ov2); goto FoldConstantC;
                        case MINUS_OP: x = unchecked(ov1 - ov2); goto FoldConstantC;
                        case TIMES_OP: x = unchecked(ov1 * ov2); goto FoldConstantC;
                        case DIVIDE_OP:
                        case REMAINDER_OP:
                            if (ov2 == 0)
                                Error("Division of constant by zero");
                            else
                                if (t.Value == DIVIDE_OP)
                                {
                                    if (ov2 < 0)
                                    {
                                        ov1 = unchecked(-ov1);
                                        ov2 = unchecked(-ov2);
                                    }
                                    if (ov1 >= 0)
                                        x = ov1 / ov2;
                                    else
                                        x = unchecked(-(unchecked(-ov1) / ov2));
                                }
                                else
                                {
                                    if (ov2 < 0)
                                    {
                                        ov2 = unchecked(-ov2);
                                    }
                                    if (ov1 >= 0)
                                        x = ov1 % ov2;
                                    else
                                        x = unchecked(-(unchecked(-ov1) % ov2));
                                }
                            goto FoldConstant;
                        case ARTAND_OP: x = o1.Value & o2.Value; goto FoldConstant;
                        case ARTOR_OP: x = o1.Value | o2.Value; goto FoldConstant;
                        case CONDEQUALS_OP:
                            if (o1.Value == o2.Value) x = 1; else x = 0;
                            goto FoldConstant;
                        case NOTEQUAL_OP:
                            if (o1.Value != o2.Value) x = 1; else x = 0;
                            goto FoldConstant;
                        case GE_OP:
                            if (o1.Value >= o2.Value) x = 1; else x = 0;
                            goto FoldConstant;
                        case GREATER_OP:
                            if (o1.Value > o2.Value) x = 1; else x = 0;
                            goto FoldConstant;
                        case LE_OP:
                            if (o1.Value <= o2.Value) x = 1; else x = 0;
                            goto FoldConstant;
                        case LESS_OP:
                            if (o1.Value < o2.Value) x = 1; else x = 0;
                            goto FoldConstant;
                        case LOGAND_OP:
                            if ((o1.Value != 0) && (o2.Value != 0)) x = 1; else x = 0;
                            goto FoldConstant;
                        case LOGOR_OP:
                            if ((o1.Value != 0) || (o2.Value != 0)) x = 1; else x = 0;
                            goto FoldConstant;
                    }

                }

                /* We can also fold logical operations if they are certain
                   to short-circuit. The right-hand argument is skipped even
                   if it's non-constant or has side effects. */

                if ((o1.Marker == 0)
                    && IsConstantOt(o1.Type) != 0)
                {

                    if (t.Value == LOGAND_OP && o1.Value == 0)
                    {
                        x = 0;
                        goto FoldConstant;
                    }

                    if (t.Value == LOGOR_OP && o1.Value != 0)
                    {
                        x = 1;
                        goto FoldConstant;
                    }
                }
                break;
        }

        EnsureMemoryListAvailable(ETMemlist, ETUsed + 1);
        op_node_number = ETUsed++;

        ET[op_node_number].OperatorNumber = t.Value;
        ET[op_node_number].Up = -1;
        ET[op_node_number].Down = -1;
        ET[op_node_number].Right = -1;

        /*  This statement is redundant, but prevents compilers from wrongly
            issuing a "used before it was assigned a value" error:  */
        previous_node_number = 0;

        for (i = EmitterSp - arity; i != EmitterSp; i++)
        {
            if (ExprTraceLevel >= 3)
                Printf("i=%d, emitter_sp=%d, arity=%d, ETU=%d\n",
                    i, EmitterSp, arity, ETUsed);
            if (EmitterStack[i].Op.Type == EXPRESSION_OT)
                operand_node_number = EmitterStack[i].Op.Value;
            else
            {
                EnsureMemoryListAvailable(ETMemlist, ETUsed + 1);
                operand_node_number = ETUsed++;
                ET[operand_node_number].Down = -1;
                ET[operand_node_number].Value = EmitterStack[i].Op;
            }
            ET[operand_node_number].Up = op_node_number;
            ET[operand_node_number].Right = -1;
            if (i == EmitterSp - arity)
            {
                ET[op_node_number].Down = operand_node_number;
            }
            else
            {
                ET[previous_node_number].Right = operand_node_number;
            }
            previous_node_number = operand_node_number;
        }

        EmitterSp = EmitterSp - arity + 1;

        EmitterStack[EmitterSp - 1].Op.Type = EXPRESSION_OT;
        EmitterStack[EmitterSp - 1].Op.Value = op_node_number;
        EmitterStack[EmitterSp - 1].Op.Marker = 0;
        EmitterStack[EmitterSp - 1].Marker = 0;
        EmitterStack[EmitterSp - 1].BracketCount = 0;
        /* Remove the marker for the brackets implied by operator precedence */
        RemoveBracketLayerFromEmitterStack();

        return;

    FoldConstantC:

        /* In Glulx, skip this test; we can't check out-of-range errors
           for 32-bit arithmetic. */

        if (GlulxMode == 0 && ((x < -32768) || (x > 32767)))
        {
            int ov1 = (o1.Value >= 0x8000) ? (o1.Value - 0x10000) : o1.Value;
            int ov2 = (o2.Value >= 0x8000) ? (o2.Value - 0x10000) : o2.Value;
            int op = '?';
            switch (t.Value)
            {
                case PLUS_OP:
                    op = '+';
                    break;
                case MINUS_OP:
                    op = '-';
                    break;
                case TIMES_OP:
                    op = '*';
                    break;
            }
            ErrorFmt("Signed arithmetic on compile-time constants overflowed the range -32768 to +32767 (%d %c %d = %d)", ov1, op, ov2, x);
        }

    FoldConstant:

        if (GlulxMode == 0)
        {
            while (x < 0) x = x + 0x10000;
            x = x & 0xffff;
        }
        else
        {
            /* x = x & 0xffffffff: no change to a 32-bit value */
        }

        EmitterSp = EmitterSp - arity + 1;

        if (GlulxMode == 0)
        {
            if (x < 256)
                EmitterStack[EmitterSp - 1].Op.Type = SHORT_CONSTANT_OT;
            else EmitterStack[EmitterSp - 1].Op.Type = LONG_CONSTANT_OT;
        }
        else
        {
            if (x == 0)
                EmitterStack[EmitterSp - 1].Op.Type = ZEROCONSTANT_OT;
            else if (x >= -128 && x <= 127)
                EmitterStack[EmitterSp - 1].Op.Type = BYTECONSTANT_OT;
            else if (x >= -32768 && x <= 32767)
                EmitterStack[EmitterSp - 1].Op.Type = HALFCONSTANT_OT;
            else
                EmitterStack[EmitterSp - 1].Op.Type = CONSTANT_OT;
        }

        EmitterStack[EmitterSp - 1].Op.Value = x;
        EmitterStack[EmitterSp - 1].Op.Marker = 0;
        EmitterStack[EmitterSp - 1].Marker = 0;
        EmitterStack[EmitterSp - 1].BracketCount = 0;

        if (ExprTraceLevel >= 2)
        {
            Printf("Folding constant to: ");
            PrintOperand(in EmitterStack[EmitterSp - 1].Op, FALSE);
            Printf("\n");
        }

        /* Remove the marker for the brackets implied by operator precedence */
        RemoveBracketLayerFromEmitterStack();
        return;
    }

    /* --- Pretty printing ----------------------------------------------------- */

    /// <summary>C: <c>static show_node</c>: <c>void (int, int, int)</c></summary>
    internal void ShowNode(int n, int depth, int annotate)
    {
        int j;
        for (j = 0; j < 2 * depth + 2; j++) Printf(" ");

        if (ET[n].Down == -1)
        {
            PrintOperand(in ET[n].Value, annotate);
            Printf("\n");
        }
        else
        {
            Printf("%s ", Operators[ET[n].OperatorNumber].Description);
            j = Operators[ET[n].OperatorNumber].Precedence;
            if ((annotate != 0) && ((j == 2) || (j == 3)))
            {
                Printf(" %d|%d ", ET[n].TrueLabel, ET[n].FalseLabel);
                if (ET[n].LabelAfter != -1) Printf(" def %d after ",
                    ET[n].LabelAfter);
                if (ET[n].ToExpression != 0) Printf(" con to expr ");
            }
            Printf("\n");
            ShowNode(ET[n].Down, depth + 1, annotate);
        }

        if (ET[n].Right != -1) ShowNode(ET[n].Right, depth, annotate);
    }

    /// <summary>C: <c>show_tree</c>: <c>void (const assembly_operand *, int)</c></summary>
    internal void ShowTree(in AssemblyOperand AO, int annotate)
    {
        if (AO.Type == EXPRESSION_OT) ShowNode(AO.Value, 0, annotate);
        else
        {
            Printf("Constant: "); PrintOperand(in AO, annotate);
            Printf("\n");
        }
    }

    /* --- Lvalue transformations ---------------------------------------------- */

    /* This only gets called in Z-code, since Glulx doesn't distinguish
       individual property operators from general ones. */
    /// <summary>C: <c>static check_property_operator</c>: <c>void (int)</c></summary>
    internal void CheckPropertyOperator(int from_node)
    {
        int below = ET[from_node].Down;
        int opnum = ET[from_node].OperatorNumber;

        if (VeneerMode != 0) return;

        if ((below != -1) && (ET[below].Right != -1))
        {
            int n = ET[below].Right, flag = FALSE;

            /* Can we handle this dot operator as a native @get_prop (etc)
               opcode? Only if we recognize the property value as a declared
               common property constant. */
            if ((ET[n].Down == -1)
                    && ((ET[n].Value.Type == LONG_CONSTANT_OT)
                        || (ET[n].Value.Type == SHORT_CONSTANT_OT))
                    && ((ET[n].Value.Value > 0) && (ET[n].Value.Value < 64))
                    && (ET[n].Value.Marker == 0))
                flag = TRUE;

            if (flag == 0)
            {
                switch (opnum)
                {
                    case PROPERTY_OP: opnum = MESSAGE_OP; break;
                    case PROP_ADD_OP: opnum = MPROP_ADD_OP; break;
                    case PROP_NUM_OP: opnum = MPROP_NUM_OP; break;
                }
            }

            ET[from_node].OperatorNumber = opnum;
        }

        if (below != -1)
            CheckPropertyOperator(below);
        if (ET[from_node].Right != -1)
            CheckPropertyOperator(ET[from_node].Right);
    }

    /// <summary>C: <c>static check_lvalues</c>: <c>void (int)</c></summary>
    internal void CheckLvalues(int from_node)
    {
        int below = ET[from_node].Down;
        int opnum = ET[from_node].OperatorNumber, opnum_below;
        int lvalue_form, i, j = 0;

        if (below != -1)
        {
            if ((opnum == FCALL_OP) && (ET[below].Down != -1))
            {
                opnum_below = ET[below].OperatorNumber;
                if ((opnum_below == PROPERTY_OP) || (opnum_below == MESSAGE_OP))
                {
                    i = ET[ET[from_node].Down].Right;
                    ET[from_node].Down = ET[below].Down;
                    ET[ET[below].Down].Up = from_node;
                    ET[ET[ET[below].Down].Right].Up = from_node;
                    ET[ET[ET[below].Down].Right].Right = i;
                    opnum = PROP_CALL_OP;
                    ET[from_node].OperatorNumber = opnum;
                }
            }

            if (Operators[opnum].RequiresLvalue != 0)
            {
                opnum_below = ET[below].OperatorNumber;

                if (ET[below].Down == -1)
                {
                    if (IsVariableOt(ET[below].Value.Type) == 0)
                    {
                        Error("'=' applied to undeclared variable");
                        goto LvalueError;
                    }
                }
                else
                {
                    lvalue_form = 0;
                    switch (opnum)
                    {
                        case SETEQUALS_OP:
                            switch (opnum_below)
                            {
                                case ARROW_OP: lvalue_form = ARROW_SETEQUALS_OP; break;
                                case DARROW_OP: lvalue_form = DARROW_SETEQUALS_OP; break;
                                case MESSAGE_OP: lvalue_form = MESSAGE_SETEQUALS_OP; break;
                                case PROPERTY_OP: lvalue_form = PROPERTY_SETEQUALS_OP; break;
                            }
                            break;
                        case INC_OP:
                            switch (opnum_below)
                            {
                                case ARROW_OP: lvalue_form = ARROW_INC_OP; break;
                                case DARROW_OP: lvalue_form = DARROW_INC_OP; break;
                                case MESSAGE_OP: lvalue_form = MESSAGE_INC_OP; break;
                                case PROPERTY_OP: lvalue_form = PROPERTY_INC_OP; break;
                            }
                            break;
                        case POST_INC_OP:
                            switch (opnum_below)
                            {
                                case ARROW_OP: lvalue_form = ARROW_POST_INC_OP; break;
                                case DARROW_OP: lvalue_form = DARROW_POST_INC_OP; break;
                                case MESSAGE_OP: lvalue_form = MESSAGE_POST_INC_OP; break;
                                case PROPERTY_OP: lvalue_form = PROPERTY_POST_INC_OP; break;
                            }
                            break;
                        case DEC_OP:
                            switch (opnum_below)
                            {
                                case ARROW_OP: lvalue_form = ARROW_DEC_OP; break;
                                case DARROW_OP: lvalue_form = DARROW_DEC_OP; break;
                                case MESSAGE_OP: lvalue_form = MESSAGE_DEC_OP; break;
                                case PROPERTY_OP: lvalue_form = PROPERTY_DEC_OP; break;
                            }
                            break;
                        case POST_DEC_OP:
                            switch (opnum_below)
                            {
                                case ARROW_OP: lvalue_form = ARROW_POST_DEC_OP; break;
                                case DARROW_OP: lvalue_form = DARROW_POST_DEC_OP; break;
                                case MESSAGE_OP: lvalue_form = MESSAGE_POST_DEC_OP; break;
                                case PROPERTY_OP: lvalue_form = PROPERTY_POST_DEC_OP; break;
                            }
                            break;
                    }
                    if (lvalue_form == 0)
                    {
                        ErrorNamed("'=' applied to",
                            Operators[opnum_below].Description);
                        goto LvalueError;
                    }

                    /*  Transform  from_node                     from_node
                                     |      \                       | \\\  \
                                   below    value       to                 value
                                     | \\\
                    */

                    ET[from_node].OperatorNumber = lvalue_form;
                    i = ET[below].Down;
                    ET[from_node].Down = i;
                    while (i != -1)
                    {
                        ET[i].Up = from_node;
                        j = i;
                        i = ET[i].Right;
                    }
                    ET[j].Right = ET[below].Right;
                }
            }
            CheckLvalues(below);
        }
        if (ET[from_node].Right != -1)
            CheckLvalues(ET[from_node].Right);
        return;

    LvalueError:
        ET[from_node].Down = -1;
        ET[from_node].Value = ZeroOperand;
        if (ET[from_node].Right != -1)
            CheckLvalues(ET[from_node].Right);
    }

    /* --- Tree surgery for conditionals --------------------------------------- */

    /// <summary>C: <c>static negate_condition</c>: <c>void (int)</c></summary>
    internal void NegateCondition(int n)
    {
        int i;

        if (ET[n].Right != -1) NegateCondition(ET[n].Right);
        if (ET[n].Down == -1) return;
        i = Operators[ET[n].OperatorNumber].Negation;
        if (i != 0) ET[n].OperatorNumber = i;
        if (Operators[i].Precedence == 2) NegateCondition(ET[n].Down);
    }

    /// <summary>C: <c>static delete_negations</c>: <c>void (int, int)</c></summary>
    internal void DeleteNegations(int n, int context)
    {
        /*  Recursively apply

                ~~(x && y)   =   ~~x || ~~y
                ~~(x || y)   =   ~~x && ~~y
                ~~(x == y)   =   x ~= y

            (etc) to delete the ~~ operator from the tree.  Since this is
            depth first, the ~~ being deleted has no ~~s beneath it, which
            is important to make "negate_condition" work.

            We also do the check for (x <= y or z) here. This must be done
            before negate_condition.
        */

        int i;

        if (ET[n].OperatorNumber == LE_OP || ET[n].OperatorNumber == GE_OP)
        {
            if (ET[n].Down != -1
                && ET[ET[n].Down].Right != -1
                && ET[ET[ET[n].Down].Right].Right != -1)
            {
                if (ET[n].OperatorNumber == LE_OP)
                    Warning("The behavior of (<= or) may be unexpected.");
                else
                    Warning("The behavior of (>= or) may be unexpected.");
            }
        }

        if (ET[n].Right != -1) DeleteNegations(ET[n].Right, context);
        if (ET[n].Down == -1) return;
        DeleteNegations(ET[n].Down, context);

        if (ET[n].OperatorNumber == LOGNOT_OP)
        {
            NegateCondition(ET[n].Down);
            ET[n].OperatorNumber
                = ET[ET[n].Down].OperatorNumber;
            ET[n].Down = ET[ET[n].Down].Down;
            i = ET[n].Down;
            while (i != -1) { ET[i].Up = n; i = ET[i].Right; }
        }
    }

    /// <summary>C: <c>static insert_exp_to_cond</c>: <c>void (int, int)</c></summary>
    internal void InsertExpToCond(int n, int context)
    {
        /*  Insert a ~= test when an expression is used as a condition.

            Check for possible confusion over = and ==, e.g. "if (a = 1) ..."    */

        int @new, i;

        if (ET[n].Right != -1) InsertExpToCond(ET[n].Right, context);

        if (ET[n].Down == -1)
        {
            if (context == CONDITION_CONTEXT)
            {
                EnsureMemoryListAvailable(ETMemlist, ETUsed + 1);
                @new = ETUsed++;
                ET[@new] = ET[n];
                ET[n].Down = @new; ET[n].OperatorNumber = NONZERO_OP;
                ET[@new].Up = n; ET[@new].Right = -1;
            }
            return;
        }

        switch (Operators[ET[n].OperatorNumber].Precedence)
        {
            case 3:                                 /* Conditionals have level 3 */
                context = QUANTITY_CONTEXT;
                break;
            case 2:                                 /* Logical operators level 2 */
                context = CONDITION_CONTEXT;
                break;
            case 1:                                 /* Forms of '=' have level 1 */
                if (context == CONDITION_CONTEXT)
                    Warning("'=' used as condition: '==' intended?");
                /* Fall through */
                goto default;
            default:
                if (context != CONDITION_CONTEXT) break;

                EnsureMemoryListAvailable(ETMemlist, ETUsed + 1);
                @new = ETUsed++;
                ET[@new] = ET[n];
                ET[n].Down = @new; ET[n].OperatorNumber = NONZERO_OP;
                ET[@new].Up = n; ET[@new].Right = -1;

                i = ET[@new].Down;
                while (i != -1) { ET[i].Up = @new; i = ET[i].Right; }
                context = QUANTITY_CONTEXT; n = @new;
                break;
        }

        InsertExpToCond(ET[n].Down, context);
    }

    /// <summary>C: <c>static etoken_num_children</c>: <c>unsigned int (int)</c></summary>
    internal uint EtokenNumChildren(int n)
    {
        int count = 0;
        int i;
        i = ET[n].Down;
        if (i == -1) { return 0; }
        do
        {
            count++;
            i = ET[i].Right;
        } while (i != -1);
        return (uint)count;
    }

    /// <summary>C: <c>static func_args_on_stack</c>: <c>void (int, int)</c></summary>
    internal void FuncArgsOnStack(int n, int context)
    {
        /* Make sure that the arguments of every function-call expression
           are stored to the stack. If any aren't (ie, if any arguments are
           constants or variables), cover them with push operators.
           (The very first argument does not need to be so treated, because
           it's the function address, not a function argument. We also
           skip the treatment for most system functions.) */

        int @new, pn, fnaddr, opnum;

        if (ET[n].Right != -1)
            FuncArgsOnStack(ET[n].Right, context);
        if (ET[n].Down == -1)
        {
            pn = ET[n].Up;
            if (pn != -1)
            {
                opnum = ET[pn].OperatorNumber;
                if (opnum == FCALL_OP
                    || opnum == MESSAGE_CALL_OP
                    || opnum == PROP_CALL_OP)
                {
                    /* If it's an FCALL, get the operand which contains the function
                       address (or system-function number) */
                    if (opnum == MESSAGE_CALL_OP
                        || opnum == PROP_CALL_OP
                        || ((fnaddr = ET[pn].Down) != n
                            && (ET[fnaddr].Value.Type != SYSFUN_OT
                                || ET[fnaddr].Value.Value == INDIRECT_SYSF
                                || ET[fnaddr].Value.Value == GLK_SYSF)))
                    {
                        if (EtokenNumChildren(pn) > (uint)(opnum == FCALL_OP ? 4 : 3))
                        {
                            EnsureMemoryListAvailable(ETMemlist, ETUsed + 1);
                            @new = ETUsed++;
                            ET[@new] = ET[n];
                            ET[n].Down = @new;
                            ET[n].OperatorNumber = PUSH_OP;
                            ET[@new].Up = n;
                            ET[@new].Right = -1;
                        }
                    }
                }
            }
            return;
        }

        FuncArgsOnStack(ET[n].Down, context);
    }

    /// <summary>C: <c>static check_conditions</c>: <c>assembly_operand (assembly_operand, int)</c></summary>
    internal AssemblyOperand CheckConditions(AssemblyOperand AO, int context)
    {
        int n;

        if (AO.Type != EXPRESSION_OT)
        {
            if (context != CONDITION_CONTEXT) return AO;
            EnsureMemoryListAvailable(ETMemlist, ETUsed + 1);
            n = ETUsed++;
            ET[n].Down = -1;
            ET[n].Up = -1;
            ET[n].Right = -1;
            ET[n].Value = AO;
            INITAOT(ref AO, EXPRESSION_OT);
            AO.Value = n;
        }

        InsertExpToCond(AO.Value, context);
        DeleteNegations(AO.Value, context);

        if (GlulxMode != 0)
            FuncArgsOnStack(AO.Value, context);

        return AO;
    }

    /* --- Shift-reduce parser ------------------------------------------------- */

    /// <summary>C: <c>static int sr_sp</c></summary>
    internal int SrSp;

    /// <summary>C: <c>static token_data * sr_stack</c> (allocated to sr_sp)</summary>
    internal TokenData[] SrStack = null!;

    /// <summary>C: <c>static memory_list sr_stack_memlist</c></summary>
    internal MemoryList SrStackMemlist = new();

    /// <summary>C: <c>parse_expression</c>: <c>assembly_operand (int)</c></summary>
    internal AssemblyOperand ParseExpression(int context)
    {
        /*  Parses an expression, evaluating it as a constant if possible.

            Possible contexts are:

                VOID_CONTEXT        the expression is used as a statement, so that
                                    its value will be thrown away and it only
                                    needs to exist for any resulting side-effects
                                    (function calls and assignments)

                CONDITION_CONTEXT   the result must be a condition

                CONSTANT_CONTEXT    there is required to be a constant result
                                    (so that, for instance, comma becomes illegal)

                QUANTITY_CONTEXT    the default: a quantity is to be specified

                ACTION_Q_CONTEXT    like QUANTITY_CONTEXT, but postfixed brackets
                                    at the top level do not indicate function call:
                                    used for e.g.
                                       <Insert button (random(pocket1, pocket2))>

                RETURN_Q_CONTEXT    like QUANTITY_CONTEXT, but a single property
                                    name does not generate a warning

                ASSEMBLY_CONTEXT    a quantity which cannot use the '->' operator
                                    (needed for assembly language to indicate
                                    store destinations)

                FORINIT_CONTEXT     a quantity which cannot use an (unbracketed)
                                    '::' operator

                ARRAY_CONTEXT       like CONSTANT_CONTEXT, but where an unbracketed
                                    minus sign is ambiguous, and brackets always
                                    indicate subexpressions, not function calls

            Return value: an assembly operand.

            If the type is OMITTED_OT, then the expression has no resulting value.

            If the type is EXPRESSION_OT, then the value will need to be
            calculated at run-time by code compiled from the expression tree
            whose root node-number is the operand value.

            Otherwise the assembly operand is the value of the expression, which
            is constant and thus known at compile time.

            If an error has occurred in the expression, which recovery from was
            not possible, then the return is (short constant) 0 with marker
            value ERROR_MV.  The caller may check for this marker value to
            decide whether to (e.g.) stop reading array values. Otherwise, it
            will just be treated as a zero, which should minimise the chance
            of a cascade of further error messages.
        */

        TokenData a, b, pop; int i;
        AssemblyOperand AO;

        SuperclassAllowed = (context != FORINIT_CONTEXT) ? 1 : 0;
        if (context == FORINIT_CONTEXT) context = VOID_CONTEXT;

        CommaAllowed = (context == VOID_CONTEXT) ? 1 : 0;
        ArrowAllowed = (context != ASSEMBLY_CONTEXT) ? 1 : 0;
        BarePropAllowed = (context == RETURN_Q_CONTEXT) ? 1 : 0;
        ArrayInitAmbiguity = ((context == ARRAY_CONTEXT) ||
            (context == ASSEMBLY_CONTEXT)) ? 1 : 0;

        ActionAmbiguity = (context == ACTION_Q_CONTEXT) ? 1 : 0;

        if (context == ASSEMBLY_CONTEXT) context = QUANTITY_CONTEXT;
        if (context == ACTION_Q_CONTEXT) context = QUANTITY_CONTEXT;
        if (context == RETURN_Q_CONTEXT) context = QUANTITY_CONTEXT;
        if (context == ARRAY_CONTEXT) context = CONSTANT_CONTEXT;

        EtokenCount = 0;
        InsertingToken = FALSE;

        EmitterSp = 0;
        BracketLevel = 0;

        PreviousToken.Text = "$";
        PreviousToken.Type = ENDEXP_TT;
        PreviousToken.Value = 0;

        EnsureMemoryListAvailable(SrStackMemlist, 1);
        SrSp = 1;
        SrStack[0] = PreviousToken;

        AO = ZeroOperand;

        Statements.Enabled = FALSE;
        Directives.Enabled = FALSE;

        if (GetNextEtoken() == FALSE)
        {
            EbfCurtokenError("expression");
            AO.Marker = ERROR_MV;
            return AO;
        }

        do
        {
            if (ExprTraceLevel >= 2)
            {
                Printf("Input: %-20s", CurrentToken.Text);
                for (i = 0; i < SrSp; i++) Printf("%s ", SrStack[i].Text);
                Printf("\n");
            }
            if (ExprTraceLevel >= 3) Printf("ET_used = %d\n", ETUsed);

            if (SrSp == 0)
            {
                CompilerError("SR error: stack empty");
                AO.Marker = ERROR_MV;
                return AO;
            }

            a = SrStack[SrSp - 1]; b = CurrentToken;

            if ((a.Type == ENDEXP_TT) && (b.Type == ENDEXP_TT))
            {
                if (EmitterSp == 0)
                {
                    Error("No expression between brackets '(' and ')'");
                    PutTokenBack();
                    AO.Marker = ERROR_MV;
                    return AO;
                }
                if (EmitterSp > 1)
                {
                    CompilerError("SR error: emitter stack overfull");
                    AO.Marker = ERROR_MV;
                    return AO;
                }

                AO = EmitterStack[0].Op;
                if (AO.Type == EXPRESSION_OT)
                {
                    if (ExprTraceLevel >= 3)
                    {
                        Printf("Tree before lvalue checking:\n");
                        ShowTree(in AO, FALSE);
                    }
                    if (GlulxMode == 0)
                        CheckPropertyOperator(AO.Value);
                    CheckLvalues(AO.Value);
                    ET[AO.Value].Up = -1;
                }
                else
                {
                    if ((context != CONSTANT_CONTEXT)
                        && (AO.Symindex >= 0)
                        && IsPropertyT(Symbols[AO.Symindex].Type) != 0
                        && (ArrowAllowed != 0) && (BarePropAllowed == 0))
                        Warning("Bare property name found. \"self.prop\" intended?");
                }

                CheckConditions(AO, context);

                if (context == CONSTANT_CONTEXT)
                    if (IsConstantOt(AO.Type) == 0)
                    {
                        AO = ZeroOperand;
                        AO.Marker = ERROR_MV;
                        EbfError("constant", "<expression>");
                    }
                PutTokenBack();

                return AO;
            }

            switch (FindPrec(in a, in b))
            {
                case ASSOC_E:            /* Associativity error                  */
                    ErrorNamed("Brackets mandatory to clarify order of:",
                        a.Text);
                    /* Fall through */
                    goto case LOWER_P;

                case LOWER_P:
                case EQUAL_P:
                    EnsureMemoryListAvailable(SrStackMemlist, SrSp + 1);
                    SrStack[SrSp++] = b;
                    switch (b.Type)
                    {
                        case SUBOPEN_TT:
                            if (SrSp >= 2 && SrStack[SrSp - 2].Type == OP_TT && SrStack[SrSp - 2].Value == FCALL_OP)
                                MarkTopOfEmitterStack(FUNCTION_VALUE_MARKER, in b);
                            else
                                AddBracketLayerToEmitterStack(0);
                            break;
                        case OP_TT:
                            switch (b.Value)
                            {
                                case OR_OP:
                                    if (SrStack[SrSp - 2].Type == OP_TT &&
                                        Operators[SrStack[SrSp - 2].Value].Precedence == 3)
                                        MarkTopOfEmitterStack(OR_VALUE_MARKER, in b);
                                    else
                                    {
                                        Error("'or' not between values to the right of a condition");
                                        /* Convert to + for error recovery purposes */
                                        SrStack[SrSp - 1].Value = PLUS_OP;
                                    }
                                    break;
                                case COMMA_OP:
                                    {
                                        /* A comma separates arguments only if the shallowest open bracket belongs to a function call. */
                                        int shallowest_open_bracket_index = SrSp - 2;
                                        while (shallowest_open_bracket_index > 0 && SrStack[shallowest_open_bracket_index].Type != SUBOPEN_TT)
                                            --shallowest_open_bracket_index;
                                        if (shallowest_open_bracket_index > 0 &&
                                            SrStack[shallowest_open_bracket_index - 1].Type == OP_TT &&
                                            SrStack[shallowest_open_bracket_index - 1].Value == FCALL_OP)
                                        {
                                            MarkTopOfEmitterStack(ARGUMENT_VALUE_MARKER, in b);
                                            break;
                                        }
                                        /* Non-argument-separating commas get treated like any other operator; we fall through to the default case. */
                                    }
                                    /* Fall through */
                                    goto default;
                                default:
                                    {
                                        /* Add a marker for the brackets implied by operator precedence */
                                        int operands_on_left = (Operators[b.Value].Usage == PRE_U) ? 0 : 1;
                                        AddBracketLayerToEmitterStack(operands_on_left);
                                    }
                                    break;
                            }
                            break;
                    }
                    GetNextEtoken();
                    break;
                case GREATER_P:
                    do
                    {
                        pop = SrStack[SrSp - 1];
                        EmitToken(in pop);
                        SrSp--;
                    } while (FindPrec(in SrStack[SrSp - 1], in pop) != LOWER_P);
                    break;

                case NOVAL_E:            /* Missing operand error                */
                    ErrorNamed("Missing operand after", a.Text);
                    /* We insert a "0" token so that the rest of the expression
                       can be compiled. */
                    PutTokenBack();
                    CurrentToken.Type = NUMBER_TT;
                    CurrentToken.Value = 0;
                    CurrentToken.Marker = 0;
                    CurrentToken.Text = "0";
                    break;

                case CLOSEB_E:           /* Unexpected close bracket             */
                    Error("Found '(' without matching ')'");
                    GetNextEtoken();
                    break;

                case NOOP_E:             /* Missing operator error               */
                    ErrorNamed("Missing operator after", a.Text);
                    /* We insert a "+" token so that the rest of the expression
                       can be compiled. */
                    PutTokenBack();
                    CurrentToken.Type = OP_TT;
                    CurrentToken.Value = PLUS_OP;
                    CurrentToken.Marker = 0;
                    CurrentToken.Text = "+";
                    break;

                case OPENB_E:            /* Expression ends with an open bracket */
                    Error("Found '(' without matching ')'");
                    SrSp--;
                    break;

            }
        }
        while (true);
    }

    /* --- Test for simple ++ or -- usage: used to optimise "for" loop code ---- */

    /// <summary>C: <c>test_for_incdec</c>: <c>int (assembly_operand)</c></summary>
    internal int TestForIncdec(AssemblyOperand AO)
    {
        int s = 0;
        if (AO.Type != EXPRESSION_OT) return 0;
        if (ET[AO.Value].Down == -1) return 0;
        switch (ET[AO.Value].OperatorNumber)
        {
            case INC_OP: s = 1; break;
            case POST_INC_OP: s = 1; break;
            case DEC_OP: s = -1; break;
            case POST_DEC_OP: s = -1; break;
        }
        if (s == 0) return 0;
        if (ET[ET[AO.Value].Down].Down != -1) return 0;
        if (IsVariableOt(ET[ET[AO.Value].Down].Value.Type) == 0) return 0;
        return s * (ET[ET[AO.Value].Down].Value.Value);
    }

    /* Determine if the operand (a parsed expression) is a constant (as
       per is_constant_ot()) or a comma-separated list of such constants.

       "(1)" and "(1,2,3)" both count, and even "((1,2),3)", but
       not "(1,(2,3))"; the list must be left-associated.

       Backpatched constants (function names, etc) are acceptable, as are
       folded constant expressions. Variables are right out.

       The constants are stored in the ops_found array, up to a maximum of
       max_ops_found. For Inform parsing reasons, the array list is backwards
       from the order found.

       Returns the number of constants found. If the expression is not a list of
       constants, returns zero.

       (The return value may be more than max_ops_found, in which case we weren't
       able to return them all in the array.)
    */
    /// <summary>
    /// C: <c>test_constant_op_list</c>: <c>int (const assembly_operand *, assembly_operand *, int)</c>.
    /// <paramref name="ops_found"/> is upstream's array (or null pointer).
    /// </summary>
    internal int TestConstantOpList(in AssemblyOperand AO, AssemblyOperand[]? ops_found, int max_ops_found)
    {
        int count = 0;
        int n;

        if (AO.Type != EXPRESSION_OT)
        {
            if (IsConstantOt(AO.Type) == 0)
                return 0;

            if (ops_found is not null && max_ops_found > 0)
                ops_found[0] = AO;
            return 1;
        }

        n = AO.Value;

        /* For some reason the top node is always a COMMA with no .right,
           just a .down. Should we rely on this? For now yes. */

        if (Operators[ET[n].OperatorNumber].TokenValue != COMMA_SEP)
            return 0;
        if (ET[n].Right != -1)
            return 0;
        n = ET[n].Down;

        while (true)
        {
            if (ET[n].Right != -1)
            {
                if (ET[ET[n].Right].Down != -1)
                    return 0;
                if (IsConstantOt(ET[ET[n].Right].Value.Type) == 0)
                    return 0;

                if (ops_found is not null && max_ops_found > count)
                    ops_found[count] = ET[ET[n].Right].Value;
                count++;
            }

            if (ET[n].Down == -1)
            {
                if (IsConstantOt(ET[n].Value.Type) == 0)
                    return 0;

                if (ops_found is not null && max_ops_found > count)
                    ops_found[count] = ET[n].Value;
                count++;
                return count;
            }

            if (Operators[ET[n].OperatorNumber].TokenValue != COMMA_SEP)
                return 0;

            n = ET[n].Down;
        }
    }

    /* ========================================================================= */
    /*   Data structure management routines                                      */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>init_expressp_vars</c>: <c>void (void)</c></summary>
    internal void InitExpresspVars()
    {
        int i;
        /* make_operands(); */
        MakeLexicalInterfaceTables();
        for (i = 0; i < NUMBER_SYSTEM_FUNCTIONS; i++)
            SystemFunctionUsage[i] = 0;

        ET = null!;
        EmitterStack = null!;
        SrStack = null!;
    }

    /// <summary>C: <c>expressp_begin_pass</c>: <c>void (void)</c></summary>
    internal void ExpresspBeginPass()
    {
    }

    /// <summary>C: <c>expressp_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void ExpresspAllocateArrays()
    {
        InitialiseMemoryList<ExpressionTreeNode>(ETMemlist,
            Sizeof.expression_tree_node, 100, v => ET = v!,
            "expression parse trees");

        InitialiseMemoryList<Emitterstackinfo>(EmitterStackMemlist,
            SizeofEmitterstackinfo, 100, v => EmitterStack = v!,
            "expression stack");

        InitialiseMemoryList<TokenData>(SrStackMemlist,
            Sizeof.token_data, 100, v => SrStack = v!,
            "shift-reduce parser stack");
    }

    /// <summary>C: <c>sizeof(emitterstackinfo)</c> in the reference build: an operand (16) and two ints.</summary>
    private const int SizeofEmitterstackinfo = 24;

    /// <summary>C: <c>expressp_free_arrays</c>: <c>void (void)</c></summary>
    internal void ExpresspFreeArrays()
    {
        DeallocateMemoryList(ETMemlist);

        DeallocateMemoryList(EmitterStackMemlist);

        DeallocateMemoryList(SrStackMemlist);
    }
}
