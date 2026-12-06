// Ported from Inform 6.45: syntax.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

/* ------------------------------------------------------------------------- */
/*   "syntax" : Syntax analyser and compiler                                 */
/* ------------------------------------------------------------------------- */

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>#define MAX_SPEC_STACK (32)</c> (syntax.c)</summary>
    private const int MAX_SPEC_STACK = 32;

    /// <summary>C: <c>static char * lexical_source</c></summary>
    internal CStr LexicalSource;

    /// <summary>C: <c>int no_syntax_lines</c>: syntax line count.</summary>
    internal int NoSyntaxLines;

    /* Info for the current switch statement. Both arrays indexed by spec_sp */

    /// <summary>C: <c>static assembly_operand[32] spec_stack</c></summary>
    internal AssemblyOperand[] SpecStack = new AssemblyOperand[MAX_SPEC_STACK];

    /// <summary>C: <c>static int[32] spec_type</c></summary>
    internal int[] SpecType = new int[MAX_SPEC_STACK];

    /// <summary>C: <c>static begin_syntax_line</c></summary>
    internal void BeginSyntaxLine(int statement_mode)
    {
        NoSyntaxLines++;
        NextTokenBeginsSyntaxLine = 1;

        ClearExpressionSpace();
        if (statement_mode != 0)
        {
            Statements.Enabled = 1;
            Conditions.Enabled = 1;
            LocalVariables.Enabled = 1;
            SystemFunctions.Enabled = 1;

            MiscKeywords.Enabled = 0;
            DirectiveKeywords.Enabled = 0;
            Directives.Enabled = 0;
            SegmentMarkers.Enabled = 0;
            OpcodeNames.Enabled = 0;
        }
        else
        {
            Directives.Enabled = 1;
            SegmentMarkers.Enabled = 1;

            Statements.Enabled = 0;
            MiscKeywords.Enabled = 0;
            DirectiveKeywords.Enabled = 0;
            LocalVariables.Enabled = 0;
            SystemFunctions.Enabled = 0;
            Conditions.Enabled = 0;
            OpcodeNames.Enabled = 0;
        }

        SequencePointFollows = 1;

        if (DebugfileSwitch != 0)
        {
            GetNextToken();
            StatementDebugLocation = GetTokenLocation();
            PutTokenBack();
        }
    }

    /// <summary>C: <c>panic_mode_error_recovery</c></summary>
    internal void PanicModeErrorRecovery()
    {
        /* Consume tokens until the next semicolon (or end of file).
           This is typically called after a syntax error, in hopes of
           getting parsing back on track. */

        while ((TokenType != EOF_TT)
               && ((TokenType != SEP_TT) || (TokenValue != SEMICOLON_SEP)))

            GetNextToken();
    }

    /// <summary>C: <c>get_next_token_with_directives</c></summary>
    internal void GetNextTokenWithDirectives()
    {
        /* A higher-level version of get_next_token(), which detects and
           obeys directives such as #ifdef/#ifnot/#endif. (The # sign is
           required in this case.)

           This is called while parsing a long construct, such as Class or
           Object, where we want to support internal #ifdefs. (Although
           function-parsing predates this and doesn't make use of it.) */

        while (true)
        {
            int directives_save, segment_markers_save, statements_save,
                conditions_save, local_variables_save, misc_keywords_save,
                system_functions_save;

            GetNextToken();

            /* If the first token is not a '#', return it directly. */
            if ((TokenType != SEP_TT) || (TokenValue != HASH_SEP))
                return;

            /* Save the lexer flags, and set up for directive parsing. */
            directives_save = Directives.Enabled;
            segment_markers_save = SegmentMarkers.Enabled;
            statements_save = Statements.Enabled;
            conditions_save = Conditions.Enabled;
            local_variables_save = LocalVariables.Enabled;
            misc_keywords_save = MiscKeywords.Enabled;
            system_functions_save = SystemFunctions.Enabled;

            Directives.Enabled = 1;
            SegmentMarkers.Enabled = 0;
            Statements.Enabled = 0;
            Conditions.Enabled = 0;
            LocalVariables.Enabled = 0;
            MiscKeywords.Enabled = 0;
            SystemFunctions.Enabled = 0;

            GetNextToken();

            if ((TokenType == SEP_TT) && (TokenValue == OPEN_SQUARE_SEP))
            {
                Error("It is illegal to nest a routine inside an object using '#['");
                return;
            }

            if (TokenType == DIRECTIVE_TT)
                ParseGivenDirective(1);
            else
            {
                EbfCurtokenError("directive");
                return;
            }

            /* Restore all the lexer flags. */
            DirectiveKeywords.Enabled = 0;
            Directives.Enabled = directives_save;
            SegmentMarkers.Enabled = segment_markers_save;
            Statements.Enabled = statements_save;
            Conditions.Enabled = conditions_save;
            LocalVariables.Enabled = local_variables_save;
            MiscKeywords.Enabled = misc_keywords_save;
            SystemFunctions.Enabled = system_functions_save;
        }
    }

    /// <summary>C: <c>parse_program</c></summary>
    internal void ParseProgram(CStr source)
    {
        LexicalSource = source;
        do Cancellation.ThrowIfCancellationRequested();
        while (ParseDirective(0) != 0);
    }

    /// <summary>C: <c>parse_directive</c></summary>
    internal int ParseDirective(int internal_flag)
    {
        /*  Internal_flag is FALSE if the directive is encountered normally
            (at the top level of the program); TRUE if encountered with
            a # prefix inside a routine or object definition.

            (Only directives like #ifdef are permitted inside a definition.)

            Returns: TRUE if program continues, FALSE if end of file reached.    */

        int routine_symbol, rep_symbol;
        int is_renamed;

        BeginSyntaxLine(0);
        if (internal_flag == 0)
        {
            /* An internal directive can occur in the middle of an expression or
               object definition. So we only release for top-level directives.   */
            ReleaseTokenTexts();
        }
        GetNextToken();

        if (TokenType == EOF_TT) return 0;

        if ((TokenType == SEP_TT) && (TokenValue == HASH_SEP))
            GetNextToken();

        if ((TokenType == SEP_TT) && (TokenValue == OPEN_SQUARE_SEP))
        {
            if (internal_flag != 0)
            {
                Error("It is illegal to nest routines using '#['");
                return 1;
            }

            Directives.Enabled = 0;
            DirectiveKeywords.Enabled = 0;
            SegmentMarkers.Enabled = 0;

            /* The upcoming symbol is a definition; don't count it as a
               top-level reference *to* the function. */
            DfDontNoteGlobalSymbols = 1;
            GetNextToken();
            DfDontNoteGlobalSymbols = 0;
            if (TokenType != SYMBOL_TT)
            {
                EbfCurtokenError("routine name");
                return 0;
            }
            if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) == 0
                && (Symbols[TokenValue].Flags & REPLACE_SFLAG) == 0)
            {
                EbfSymbolError("routine name", TokenText, Typename(Symbols[TokenValue].Type), Symbols[TokenValue].Line);
                return 0;
            }

            routine_symbol = TokenValue;

            rep_symbol = routine_symbol;
            is_renamed = FindSymbolReplacement(ref rep_symbol);

            if ((Symbols[routine_symbol].Flags & REPLACE_SFLAG) != 0
                && is_renamed == 0 && (IsSystemfile() != 0))
            {
                /* The function is definitely being replaced (system_file
                   always loses priority in a replacement) but is not
                   being renamed to something else. Skip its definition
                   entirely. */
                DontEnterIntoSymbolTable = 1;
                do
                {
                    GetNextToken();
                } while (!((TokenType == EOF_TT)
                         || ((TokenType == SEP_TT)
                             && (TokenValue == CLOSE_SQUARE_SEP))));
                DontEnterIntoSymbolTable = 0;
                if (TokenType == EOF_TT) return 0;
            }
            else
            {
                /* Parse the function definition and assign its symbol. */
                AssignSymbol(routine_symbol,
                    ParseRoutine(LexicalSource, 0,
                        Symbols[routine_symbol].Name, 0, routine_symbol),
                    ROUTINE_T);
                Symbols[routine_symbol].Line = RoutineStartsLine;
            }

            if (is_renamed != 0)
            {
                /* This function was subject to a "Replace X Y" directive.
                   The first time we see a definition for symbol X, we
                   copy it to Y -- that's the "original" form of the
                   function. */
                if (Symbols[rep_symbol].Value == 0)
                {
                    AssignSymbol(rep_symbol, Symbols[routine_symbol].Value, ROUTINE_T);
                }
            }

            GetNextToken();
            if ((TokenType != SEP_TT) || (TokenValue != SEMICOLON_SEP))
            {
                EbfCurtokenError("';' after ']'");
                PutTokenBack();
            }
            return 1;
        }

        if ((TokenType == SYMBOL_TT) && (Symbols[TokenValue].Type == CLASS_T))
        {
            if (internal_flag != 0)
            {
                Error("It is illegal to nest an object in a routine using '#classname'");
                return 1;
            }
            Symbols[TokenValue].Flags |= USED_SFLAG;
            MakeObject(0, CStr.Null, -1, -1, Symbols[TokenValue].Value);
            return 1;
        }

        if (TokenType != DIRECTIVE_TT)
        {
            /* If we're internal, we expect only a directive here. If
               we're top-level, the possibilities are broader. */
            if (internal_flag != 0)
                EbfCurtokenError("directive");
            else
                EbfCurtokenError("directive, '[' or class name");
            PanicModeErrorRecovery();
            return 1;
        }

        return ParseGivenDirective(internal_flag) == 0 ? 1 : 0;
    }

    /* Check what's coming up after a switch case value.
       (This is "switch sign" in the sense of "worm sign", not like a signed
       variable.) */

    /// <summary>C: <c>static switch_sign</c></summary>
    internal int SwitchSign()
    {
        if ((TokenType == SEP_TT) && (TokenValue == COLON_SEP)) return 1;
        if ((TokenType == SEP_TT) && (TokenValue == COMMA_SEP)) return 2;
        if ((TokenType == MISC_KEYWORD_TT) && (TokenValue == TO_MK)) return 3;
        return 0;
    }

    /// <summary>C: <c>static compile_alternatives_z</c></summary>
    internal void CompileAlternativesZ(AssemblyOperand switch_value, int n, int stack_level, int label, int flag)
    {
        switch (n)
        {
            case 1:
                Assemblez2Branch(je_zc, switch_value,
                    SpecStack[stack_level],
                    label, flag); return;
            case 2:
                Assemblez3Branch(je_zc, switch_value,
                    SpecStack[stack_level], SpecStack[stack_level + 1],
                    label, flag); return;
            case 3:
                Assemblez4Branch(je_zc, switch_value,
                    SpecStack[stack_level], SpecStack[stack_level + 1],
                    SpecStack[stack_level + 2],
                    label, flag); return;
        }
    }

    /// <summary>C: <c>static compile_alternatives_g</c></summary>
    internal void CompileAlternativesG(AssemblyOperand switch_value, int n, int stack_level, int label, int flag)
    {
        var the_zc = (flag != 0) ? jeq_gc : jne_gc;

        if (n == 1)
        {
            Assembleg2Branch(the_zc, switch_value,
                SpecStack[stack_level],
                label);
        }
        else
        {
            Error("*** Cannot generate multi-equality tests in Glulx ***");
        }
    }

    /// <summary>C: <c>static compile_alternatives</c></summary>
    internal void CompileAlternatives(AssemblyOperand switch_value, int n, int stack_level, int label, int flag)
    {
        if (GlulxMode == 0)
            CompileAlternativesZ(switch_value, n, stack_level, label, flag);
        else
            CompileAlternativesG(switch_value, n, stack_level, label, flag);
    }

    /// <summary>C: <c>static parse_switch_spec</c></summary>
    internal void ParseSwitchSpec(AssemblyOperand switch_value, int label, int action_switch)
    {
        int label_after = -1, spec_sp = 0;

        SequencePointFollows = 0;

        do
        {
            if (spec_sp >= MAX_SPEC_STACK)
            {
                ErrorFmt("At most %d values can be given in a single 'switch' case", MAX_SPEC_STACK);
                PanicModeErrorRecovery();
                return;
            }

            if (action_switch != 0)
            {
                DontEnterIntoSymbolTable = 1;
                GetNextToken();
                DontEnterIntoSymbolTable = 0;
                if (TokenType == SQ_TT || TokenType == DQ_TT)
                {
                    EbfCurtokenError("action (or fake action) name");
                    continue;
                }
                SpecStack[spec_sp] = ActionOfName(TokenText);

                if (SpecStack[spec_sp].Value == -1)
                {
                    SpecStack[spec_sp].Value = 0;
                    EbfCurtokenError("action (or fake action) name");
                }
            }
            else
            {
                SpecStack[spec_sp] =
                    CodeGenerate(ParseExpression(CONSTANT_CONTEXT), CONSTANT_CONTEXT, -1);
            }

            MiscKeywords.Enabled = 1;
            GetNextToken();
            MiscKeywords.Enabled = 0;

            SpecType[spec_sp++] = SwitchSign();
            switch (SpecType[spec_sp - 1])
            {
                case 0:
                    if (action_switch != 0)
                        EbfCurtokenError("',' or ':'");
                    else EbfCurtokenError("',', ':' or 'to'");
                    PanicModeErrorRecovery();
                    return;
                case 1: goto GenSpecCode;
                case 3: if (label_after == -1) label_after = AllocLabel(); break;
            }
        } while (true);

    GenSpecCode:
        GenerateSwitchSpec(switch_value, label, label_after, spec_sp);
    }

    /* Generate code for a switch case. The case values are in spec_stack[]
       and spec_type[]. */

    /// <summary>C: <c>static generate_switch_spec</c></summary>
    internal void GenerateSwitchSpec(AssemblyOperand switch_value, int label, int label_after, int speccount)
    {
        int i, j;
        var max_equality_args = ((GlulxMode == 0) ? 3 : 1);

        SequencePointFollows = 0;

        if ((speccount > max_equality_args) && (label_after == -1))
            label_after = AllocLabel();

        if (label_after == -1)
        {
            CompileAlternatives(switch_value, speccount, 0, label, 0); return;
        }

        for (i = 0; i < speccount;)
        {
            j = i; while ((j < speccount) && (SpecType[j] != 3)) j++;

            if (j > i)
            {
                if (j - i > max_equality_args) j = i + max_equality_args;

                if (j == speccount)
                    CompileAlternatives(switch_value, j - i, i, label, 0);
                else
                    CompileAlternatives(switch_value, j - i, i, label_after, 1);

                i = j;
            }
            else
            {
                if (GlulxMode == 0)
                {
                    if (i == speccount - 2)
                    {
                        Assemblez2Branch(jl_zc, switch_value, SpecStack[i],
                            label, 1);
                        Assemblez2Branch(jg_zc, switch_value, SpecStack[i + 1],
                            label, 1);
                    }
                    else
                    {
                        var label2 = AllocLabel();
                        Assemblez2Branch(jl_zc, switch_value, SpecStack[i],
                            label2, 1);
                        Assemblez2Branch(jg_zc, switch_value, SpecStack[i + 1],
                            label_after, 0);
                        AssembleLabelNo(label2);
                    }
                }
                else
                {
                    if (i == speccount - 2)
                    {
                        Assembleg2Branch(jlt_gc, switch_value, SpecStack[i],
                            label);
                        Assembleg2Branch(jgt_gc, switch_value, SpecStack[i + 1],
                            label);
                    }
                    else
                    {
                        var label2 = AllocLabel();
                        Assembleg2Branch(jlt_gc, switch_value, SpecStack[i],
                            label2);
                        Assembleg2Branch(jle_gc, switch_value, SpecStack[i + 1],
                            label_after);
                        AssembleLabelNo(label2);
                    }
                }
                i = i + 2;
            }
        }

        AssembleLabelNo(label_after);
    }

    /// <summary>C: <c>parse_routine</c></summary>
    internal int ParseRoutine(CStr source, int embedded_flag, CStr name, int veneer_flag, int r_symbol)
    {
        int packed_address; int i; var debug_flag = false;
        bool switch_clause_made = false, default_clause_made = false;
        var switch_label = 0;
        var beginning_debug_location =
            GetTokenLocationBeginning();

        /*  (switch_label needs no initialisation here, but it prevents some
            compilers from issuing warnings)   */

        if ((source != LexicalSource) || (veneer_flag != 0))
        {
            LexicalSource = source;
            RestartLexer(LexicalSource, name);
        }

        ClearLocalVariables();

        do
        {
            Statements.Enabled = 1;
            DontEnterIntoSymbolTable = 1;
            GetNextToken();
            DontEnterIntoSymbolTable = 0;
            if ((TokenType == SEP_TT) && (TokenValue == TIMES_SEP)
                && (NoLocals == 0) && (!debug_flag))
            {
                debug_flag = true; continue;
            }

            if (TokenType != UQ_TT)
            {
                if ((TokenType == SEP_TT)
                    && (TokenValue == SEMICOLON_SEP)) break;
                EbfCurtokenError("local variable name or ';'");
                PanicModeErrorRecovery();
                break;
            }

            if (NoLocals == MAX_LOCAL_VARIABLES - 1)
            {
                ErrorFmt("Too many local variables for a routine; max is %d",
                    MAX_LOCAL_VARIABLES - 1);
                PanicModeErrorRecovery();
                break;
            }

            for (i = 0; i < NoLocals; i++)
            {
                if (Strcmpcis(TokenText, GetLocalVariableName(i)) == 0)
                    ErrorNamed("Local variable defined twice:", TokenText);
            }
            AddLocalVariable(TokenText);
        } while (true);

        /* Set up the local variable hash and the local_variables.keywords
           table. */
        ConstructLocalVariableTables();

        if ((TraceFnsSetting == 3)
            || ((TraceFnsSetting == 2) && (VeneerMode == 0))
            || ((TraceFnsSetting == 1) && (IsSystemfile() == 0)))
            debug_flag = true;
        if ((embedded_flag == 0) && (VeneerMode == 0) && debug_flag)
            Symbols[r_symbol].Flags |= STAR_SFLAG;

        packed_address = AssembleRoutineHeader(debug_flag ? 1 : 0,
            name, embedded_flag, r_symbol);

        do
        {
            BeginSyntaxLine(1);
            ReleaseTokenTexts();
            GetNextToken();

            if (TokenType == EOF_TT)
            {
                EbfCurtokenError("']'");
                AssembleRoutineEnd
                    (embedded_flag,
                     GetTokenLocationEnd(beginning_debug_location));
                PutTokenBack();
                break;
            }

            if ((TokenType == SEP_TT)
                && (TokenValue == CLOSE_SQUARE_SEP))
            {
                if (switch_clause_made && (!default_clause_made))
                    AssembleLabelNo(switch_label);
                Directives.Enabled = 1;
                SequencePointFollows = 1;
                GetNextToken();
                AssembleRoutineEnd
                    (embedded_flag,
                     GetTokenLocationEnd(beginning_debug_location));
                PutTokenBack();
                break;
            }

            if ((TokenType == STATEMENT_TT) && (TokenValue == SDEFAULT_CODE))
            {
                if (default_clause_made)
                    Error("Multiple 'default' clauses defined in same 'switch'");
                default_clause_made = true;

                if (switch_clause_made)
                {
                    if (ExecutionNeverReachesHere == 0)
                    {
                        SequencePointFollows = 0;
                        if (GlulxMode == 0)
                            Assemblez0((embedded_flag != 0) ? rfalse_zc : rtrue_zc);
                        else
                            Assembleg1(return_gc,
                                ((embedded_flag != 0) ? ZeroOperand : OneOperand));
                    }
                    AssembleLabelNo(switch_label);
                }
                switch_clause_made = true;

                GetNextToken();
                if ((TokenType == SEP_TT) &&
                    (TokenValue == COLON_SEP)) continue;
                EbfCurtokenError("':' after 'default'");
                PanicModeErrorRecovery();
                continue;
            }

            /*  Only check for the form of a case switch if the initial token
                isn't double-quoted text, as that would mean it was a print_ret
                statement: this is a mild ambiguity in the grammar.
                Action statements also cannot be cases.
                We don't try to handle parenthesized expressions as cases
                at the top level. */

            if ((TokenType != DQ_TT) && (TokenType != SEP_TT))
            {
                GetNextToken();
                if (SwitchSign() > 0)
                {
                    AssemblyOperand AO = default;
                    if (default_clause_made)
                        Error("'default' must be the last 'switch' case");

                    if (switch_clause_made)
                    {
                        if (ExecutionNeverReachesHere == 0)
                        {
                            SequencePointFollows = 0;
                            if (GlulxMode == 0)
                                Assemblez0((embedded_flag != 0) ? rfalse_zc : rtrue_zc);
                            else
                                Assembleg1(return_gc,
                                    ((embedded_flag != 0) ? ZeroOperand : OneOperand));
                        }
                        AssembleLabelNo(switch_label);
                    }

                    switch_label = AllocLabel();
                    switch_clause_made = true;
                    PutTokenBack(); PutTokenBack();

                    if (GlulxMode == 0)
                    {
                        INITAOTV(ref AO, VARIABLE_OT, GlobalvZSwVar);
                    }
                    else
                    {
                        INITAOTV(ref AO, GLOBALVAR_OT, MAX_LOCAL_VARIABLES + 6); /* sw__var */
                    }
                    ParseSwitchSpec(AO, switch_label, 1);

                    continue;
                }
                else
                {
                    PutTokenBack(); PutTokenBack(); GetNextToken();
                    SequencePointFollows = 1;
                }
            }

            ParseStatement(-1, -1);

        } while (true);

        return packed_address;
    }

    /* Parse one block of code (a statement or brace-delimited stanza).
       This is used by the IF, DO, FOR, OBJECTLOOP, SWITCH, and WHILE
       statements, as well as nested brace blocks.
       (Note that this is *not* called by the top-level parse_routine()
       handler.)
       The break_label and continue_label arguments are the labels in
       the calling block to jump to on "break" or "continue". -1 means
       we can't "break"/"continue" here (because we're not in a loop/switch).
       If switch_rule is true, we're in a switch block; case labels are
       accepted. */

    /// <summary>C: <c>parse_code_block</c></summary>
    internal void ParseCodeBlock(int break_label, int continue_label, int switch_rule)
    {
        bool switch_clause_made = false, default_clause_made = false;
        var switch_label = 0;
        bool unary_minus_flag;
        int saved_entire_flag;

        saved_entire_flag = (ExecutionNeverReachesHere & EXECSTATE_ENTIRE);
        if (ExecutionNeverReachesHere != 0)
            ExecutionNeverReachesHere |= EXECSTATE_ENTIRE;

        BeginSyntaxLine(1);
        ReleaseTokenTexts();
        GetNextToken();

        if (TokenType == SEP_TT && TokenValue == OPEN_BRACE_SEP)
        {
            /* Parse a braced stanza of statements. */
            do
            {
                BeginSyntaxLine(1);
                ReleaseTokenTexts();
                GetNextToken();

                if ((TokenType == SEP_TT) && (TokenValue == HASH_SEP))
                {
                    ParseDirective(1);
                    continue;
                }
                if (TokenType == SEP_TT && TokenValue == CLOSE_BRACE_SEP)
                {
                    if (switch_clause_made && (!default_clause_made))
                        AssembleLabelNo(switch_label);
                    break;
                }
                if (TokenType == EOF_TT)
                {
                    EbfCurtokenError("'}'");
                    break;
                }

                if (switch_rule != 0)
                {
                    /*  Within a 'switch' block  */

                    if ((TokenType == STATEMENT_TT) && (TokenValue == SDEFAULT_CODE))
                    {
                        if (default_clause_made)
                            Error("Multiple 'default' clauses defined in same 'switch'");
                        default_clause_made = true;

                        if (switch_clause_made)
                        {
                            if (ExecutionNeverReachesHere == 0)
                            {
                                SequencePointFollows = 0;
                                AssembleJump(break_label);
                            }
                            AssembleLabelNo(switch_label);
                        }
                        switch_clause_made = true;

                        GetNextToken();
                        if ((TokenType == SEP_TT) &&
                            (TokenValue == COLON_SEP)) continue;
                        EbfCurtokenError("':' after 'default'");
                        PanicModeErrorRecovery();
                        continue;
                    }

                    /*  Decide: is this an ordinary statement, or the start
                        of a new case?  */

                    /*  Again, double-quoted text is a print_ret statement. */
                    if (TokenType == DQ_TT) goto NotASwitchCase;

                    if ((TokenType == SEP_TT) && (TokenValue == OPENB_SEP))
                    {
                        /* An open-paren means we need to parse a full
                           expression. */
                        AssemblyOperand AO;
                        int constcount;
                        PutTokenBack();
                        AO = ParseExpression(VOID_CONTEXT);
                        /* If this expression is followed by a colon, we'll
                           handle it as a switch case. */
                        constcount = TestConstantOpList(AO, SpecStack, MAX_SPEC_STACK);
                        if ((TokenType == SEP_TT) && (TokenValue == COLON_SEP))
                        {
                            int ix;

                            if (constcount == 0)
                            {
                                EbfError("constant", "<expression>");
                                PanicModeErrorRecovery();
                                continue;
                            }

                            if (constcount > MAX_SPEC_STACK)
                            {
                                ErrorFmt("At most %d values can be given in a single 'switch' case", MAX_SPEC_STACK);
                                PanicModeErrorRecovery();
                                continue;
                            }

                            GetNextToken();
                            /* Gotta fill in the spec_type values for the
                               spec_stacks. */
                            for (ix = 0; ix < constcount - 1; ix++)
                                SpecType[ix] = 2; /* comma */
                            SpecType[constcount - 1] = 1; /* colon */

                            /* The rest of this is parallel to the
                               parse_switch_spec() case below. */
                            /* Before you ask: yes, the spec_stacks values
                               appear in the reverse order from how
                               parse_switch_spec() would do it. The results
                               are the same because we're just comparing
                               temp_var1 with a bunch of constants. */
                            if (default_clause_made)
                                Error("'default' must be the last 'switch' case");

                            if (switch_clause_made)
                            {
                                if (ExecutionNeverReachesHere == 0)
                                {
                                    SequencePointFollows = 0;
                                    AssembleJump(break_label);
                                }
                                AssembleLabelNo(switch_label);
                            }

                            switch_label = AllocLabel();
                            switch_clause_made = true;

                            AO = TempVar1;
                            GenerateSwitchSpec(AO, switch_label, -1, constcount);
                            continue;
                        }

                        /* Otherwise, treat this as a statement. Imagine
                           we've jumped down to NotASwitchCase, except that
                           we have the expression AO already parsed. */
                        SequencePointFollows = 1;
                        ParseStatementSingleexpr(AO);
                        continue;
                    }

                    unary_minus_flag
                        = ((TokenType == SEP_TT) && (TokenValue == MINUS_SEP));
                    if (unary_minus_flag) GetNextToken();

                    /*  Now read the token _after_ any possible constant:
                        if that's a 'to', ',' or ':' then we have a case  */

                    MiscKeywords.Enabled = 1;
                    GetNextToken();
                    MiscKeywords.Enabled = 0;

                    if (SwitchSign() > 0)
                    {
                        AssemblyOperand AO;

                        if (default_clause_made)
                            Error("'default' must be the last 'switch' case");

                        if (switch_clause_made)
                        {
                            if (ExecutionNeverReachesHere == 0)
                            {
                                SequencePointFollows = 0;
                                AssembleJump(break_label);
                            }
                            AssembleLabelNo(switch_label);
                        }

                        switch_label = AllocLabel();
                        switch_clause_made = true;
                        PutTokenBack(); PutTokenBack();
                        if (unary_minus_flag) PutTokenBack();

                        AO = TempVar1;
                        ParseSwitchSpec(AO, switch_label, 0);
                        continue;
                    }
                    else
                    {
                        PutTokenBack(); PutTokenBack();
                        if (unary_minus_flag) PutTokenBack();
                        GetNextToken();
                    }
                }

                if ((switch_rule != 0) && (!switch_clause_made))
                    EbfCurtokenError("switch value");

            NotASwitchCase:
                SequencePointFollows = 1;
                ParseStatement(break_label, continue_label);
            }
            while (true);
        }
        else
        {
            if (switch_rule != 0)
                EbfCurtokenError("braced code block after 'switch'");

            /* Parse a single statement. */
            ParseStatement(break_label, continue_label);
        }

        if (saved_entire_flag != 0)
            ExecutionNeverReachesHere |= EXECSTATE_ENTIRE;
        else
            ExecutionNeverReachesHere &= ~EXECSTATE_ENTIRE;
    }

    /* ========================================================================= */
    /*   Data structure management routines                                      */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>init_syntax_vars</c></summary>
    internal void InitSyntaxVars()
    {
    }

    /// <summary>C: <c>syntax_begin_pass</c></summary>
    internal void SyntaxBeginPass()
    {
        NoSyntaxLines = 0;
    }

    /// <summary>C: <c>syntax_allocate_arrays</c></summary>
    internal void SyntaxAllocateArrays()
    {
    }

    /// <summary>C: <c>syntax_free_arrays</c></summary>
    internal void SyntaxFreeArrays()
    {
    }
}
