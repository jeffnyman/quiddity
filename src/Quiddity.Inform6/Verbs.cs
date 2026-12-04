// Ported from Inform 6.45: verbs.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int grammar_version_number</c></summary>
    internal int GrammarVersionNumber;

    /// <summary>C: <c>int32 grammar_version_symbol</c></summary>
    internal int GrammarVersionSymbol;

    /// <summary>C: <c>int32 grammar_meta_value_symbol</c></summary>
    internal int GrammarMetaValueSymbol;

    /// <summary>C: <c>int no_actions</c></summary>
    internal int NoActions;

    /// <summary>C: <c>int no_fake_actions</c></summary>
    internal int NoFakeActions;

    /// <summary>C: <c>int any_action_symbols</c></summary>
    internal int AnyActionSymbols;

    /// <summary>C: <c>int no_adjectives</c></summary>
    internal int NoAdjectives;

    /// <summary>C: <c>int no_Inform_verbs</c></summary>
    internal int NoInformVerbs;

    /// <summary>C: <c>int no_grammar_token_routines</c></summary>
    internal int NoGrammarTokenRoutines;

    /// <summary>C: <c>static English_verb_t * English_verbs</c></summary>
    internal EnglishVerb[] EnglishVerbs = null!;

    /// <summary>C: <c>static memory_list English_verbs_memlist</c></summary>
    internal MemoryList EnglishVerbsMemlist = new();

    /// <summary>C: <c>static int English_verbs_count</c></summary>
    internal int EnglishVerbsCount;

    /// <summary>C: <c>static char * English_verbs_text</c></summary>
    internal CStr EnglishVerbsText;

    /// <summary>C: <c>static memory_list English_verbs_text_memlist</c></summary>
    internal MemoryList EnglishVerbsTextMemlist = new();

    /// <summary>C: <c>static int English_verbs_text_size</c></summary>
    internal int EnglishVerbsTextSize;

    /// <summary>C: <c>verbt * Inform_verbs</c></summary>
    internal Verbt[] InformVerbs = null!;

    /// <summary>C: <c>static memory_list Inform_verbs_memlist</c></summary>
    internal MemoryList InformVerbsMemlist = new();

    /// <summary>C: <c>uchar * grammar_lines</c></summary>
    internal CStr GrammarLines;

    /// <summary>C: <c>static memory_list grammar_lines_memlist</c></summary>
    internal MemoryList GrammarLinesMemlist = new();

    /// <summary>C: <c>int32 grammar_lines_top</c></summary>
    internal int GrammarLinesTop;

    /// <summary>C: <c>int no_grammar_lines</c></summary>
    internal int NoGrammarLines;

    /// <summary>C: <c>int no_grammar_tokens</c></summary>
    internal int NoGrammarTokens;

    /// <summary>C: <c>actioninfo * actions</c></summary>
    internal Actioninfo[] Actions = null!;

    /// <summary>C: <c>memory_list actions_memlist</c></summary>
    internal MemoryList ActionsMemlist = new();

    /// <summary>C: <c>int32 * grammar_token_routine</c></summary>
    internal int[] GrammarTokenRoutine = null!;

    /// <summary>C: <c>static memory_list grammar_token_routine_memlist</c></summary>
    internal MemoryList GrammarTokenRoutineMemlist = new();

    /// <summary>C: <c>actionsort * sorted_actions</c></summary>
    internal Actionsort[] SortedActions = null!;

    /// <summary>C: <c>int no_meta_actions</c></summary>
    internal int NoMetaActions;

    /// <summary>C: <c>int32 * adjectives</c></summary>
    internal int[] Adjectives = null!;

    /// <summary>C: <c>static memory_list adjectives_memlist</c></summary>
    internal MemoryList AdjectivesMemlist = new();

    /// <summary>C: <c>static uchar * adjective_sort_code</c></summary>
    internal CStr AdjectiveSortCode;

    /// <summary>C: <c>static memory_list adjective_sort_code_memlist</c></summary>
    internal MemoryList AdjectiveSortCodeMemlist = new();

    /// <summary>C: <c>static memory_list action_symname_memlist</c></summary>
    internal MemoryList ActionSymnameMemlist = new();

    private const int EXTEND_REPLACE = 1;
    private const int EXTEND_FIRST = 2;
    private const int EXTEND_LAST = 3;

    // ------------------------------------------------------------------------
    //   Grammar version
    // ------------------------------------------------------------------------

    /// <summary>C: <c>set_grammar_version</c>: <c>void (int)</c></summary>
    /// <remarks>
    /// Set grammar_version_number, or report an error if the number is not
    /// valid for the current VM.
    ///
    /// This is called at verbs_begin_pass() time, but it can be changed
    /// (carefully) by a "Constant Grammar__Version=..." directive.
    /// </remarks>
    internal void SetGrammarVersion(int val)
    {
        if (GlulxMode == 0)
        {
            if (val != 1 && val != 2 && val != 3)
            {
                Error("Z-code only supports grammar version 1, 2, or 3.");
                return;
            }
        }
        else
        {
            if (val != 2)
            {
                Error("Glulx only supports grammar version 2.");
                return;
            }
        }

        GrammarVersionNumber = val;
        /* We also have to adjust the symbol value. */
        Symbols[GrammarVersionSymbol].Value = val;
    }

    /// <summary>C: <c>set_grammar_option_constant</c>: <c>int (int, assembly_operand)</c></summary>
    /// <remarks>
    /// This is called if we encounter a "Constant Grammar__Version=X"
    /// or "Grammar_Meta__Value=Y" directive.
    /// Check that the change is valid and safe. If so, do it and return true.
    /// Otherwise, do nothing and return false.
    /// </remarks>
    internal int SetGrammarOptionConstant(int optnum, AssemblyOperand AO)
    {
        CStr symname;
        int origval;

        if (optnum == OPT_GRAMMAR_VERSION)
        {
            symname = "Grammar__Version";
            origval = GrammarVersionNumber;
        }
        else if (optnum == OPT_GRAMMAR_META_FLAG)
        {
            symname = "Grammar_Meta__Value";
            origval = GRAMMAR_META_FLAG;
        }
        else
        {
            CompilerError("set_grammar_option_constant called with invalid symbol");
            return FALSE;
        }

        if (AO.Marker != 0)
        {
            ErrorFmt("%s must be given an explicit constant value", symname);
            return FALSE;
        }
        if (SetCurrentOptionPrecedence(optnum, AO.Value) == 0)
        {
            /* already set with higher precedence */
            return FALSE;
        }
        if (origval == AO.Value)
        {
            /* no change needed */
            return FALSE;
        }
        if (NoFakeActions > 0)
        {
            ErrorFmt("Once a fake action has been defined it is too late to change %s", symname);
            return FALSE;
        }
        if (NoGrammarLines > 0)
        {
            ErrorFmt("Once an action has been defined it is too late to change %s", symname);
            return FALSE;
        }
        if (AnyActionSymbols != 0 && optnum == OPT_GRAMMAR_META_FLAG)
        {
            ErrorFmt("Once an action value has been referenced it is too late to change %s", symname);
            return FALSE;
        }

        if (optnum == OPT_GRAMMAR_VERSION)
        {
            SetGrammarVersion(AO.Value);   /* Rejects invalid values */
        }
        else if (optnum == OPT_GRAMMAR_META_FLAG)
        {
            /* The option clips the value to max 1, but that's slightly
               inconvenient here. We'll just reject it. */
            if (AO.Value != 0 && AO.Value != 1)
                ErrorFmt("%s must be 0 or 1", symname);

            GRAMMAR_META_FLAG = AO.Value;

            /* Now we have to create or destroy the GRAMMAR_META_FLAG constant,
               as appropriate. */
            if (GRAMMAR_META_FLAG != 0)
            {
                int created = 0;
                int ix = SymbolIndex("GRAMMAR_META_FLAG", -1, ref created);
                AssignSymbol(ix, 0, CONSTANT_T);
                Symbols[ix].Flags |= USED_SFLAG;
            }
            else
            {
                int ix = GetSymbolIndex("GRAMMAR_META_FLAG");
                if (ix >= 0)
                    EndSymbolScope(ix, FALSE);
            }
        }

        return TRUE;
    }

    // ------------------------------------------------------------------------
    //   Tracing for compiler maintenance
    // ------------------------------------------------------------------------

    /// <summary>Prints an action's symbol name without its "__A" suffix.</summary>
    private void PrintActionNameWithoutSuffix(int action)
    {
        int actsym = Actions[action].Symbol;
        CStr str = Symbols[actsym].Name;
        int len = C.Strlen(str) - 3;   /* remove "__A" */
        for (int ix = 0; ix < len; ix++) Stdout.Putc(str[ix]);
    }

    /// <summary>C: <c>static list_grammar_line_v1</c>: <c>void (int)</c></summary>
    internal void ListGrammarLineV1(int mark)
    {
        int action;

        /* There is no GV1 for Glulx. */
        if (GlulxMode != 0)
            return;

        action = (GrammarLines[mark] << 8) | (GrammarLines[mark + 1]);
        mark += 2;

        Printf("  *");
        while (GrammarLines[mark] != 15)
        {
            byte tok = GrammarLines[mark];
            mark += 3;

            switch (tok)
            {
                case 0:
                    Printf(" noun");
                    break;
                case 1:
                    Printf(" held");
                    break;
                case 2:
                    Printf(" multi");
                    break;
                case 3:
                    Printf(" multiheld");
                    break;
                case 4:
                    Printf(" multiexcept");
                    break;
                case 5:
                    Printf(" multiinside");
                    break;
                case 6:
                    Printf(" creature");
                    break;
                case 7:
                    Printf(" special");
                    break;
                case 8:
                    Printf(" number");
                    break;
                default:
                    if (tok >= 16 && tok < 48)
                    {
                        Printf(" noun=%d", tok - 16);
                    }
                    else if (tok >= 48 && tok < 80)
                    {
                        Printf(" routine=%d", tok - 48);
                    }
                    else if (tok >= 80 && tok < 128)
                    {
                        Printf(" scope=%d", tok - 80);
                    }
                    else if (tok >= 128 && tok < 160)
                    {
                        Printf(" attr=%d", tok - 128);
                    }
                    else if (tok >= 160)
                    {
                        Printf(" prep=%d", tok);
                    }
                    else
                    {
                        Printf(" ???");
                    }
                    break;
            }
        }

        Printf(" -> ");
        PrintActionNameWithoutSuffix(action);
        if (Actions[action].Meta != 0) Printf(" (meta)");
        Printf("\n");
    }

    /// <summary>Prints a token of a grammar line of version 2 or 3.</summary>
    private void PrintGrammarToken(int toktype, int tokdat, bool adjectiveIndex)
    {
        switch (toktype)
        {
            case 1:
                switch (tokdat)
                {
                    case 0: Printf(" noun"); break;
                    case 1: Printf(" held"); break;
                    case 2: Printf(" multi"); break;
                    case 3: Printf(" multiheld"); break;
                    case 4: Printf(" multiexcept"); break;
                    case 5: Printf(" multiinside"); break;
                    case 6: Printf(" creature"); break;
                    case 7: Printf(" special"); break;
                    case 8: Printf(" number"); break;
                    case 9: Printf(" topic"); break;
                    default: Printf(" ???"); break;
                }
                break;
            case 2:
                Printf(" '");
                PrintDictWord(adjectiveIndex ? Adjectives[tokdat] : tokdat);
                Printf("'");
                break;
            case 3:
                Printf(" noun=%d", tokdat);
                break;
            case 4:
                Printf(" attr=%d", tokdat);
                break;
            case 5:
                Printf(" scope=%d", tokdat);
                break;
            case 6:
                Printf(" routine=%d", tokdat);
                break;
            default:
                Printf(" ???%d:%d", toktype, tokdat);
                break;
        }
    }

    /// <summary>C: <c>static list_grammar_line_v2</c>: <c>void (int)</c></summary>
    internal void ListGrammarLineV2(int mark)
    {
        int action, flags;

        if (GlulxMode == 0)
        {
            action = (GrammarLines[mark] << 8) | (GrammarLines[mark + 1]);
            flags = action & 0x400;
            action &= 0x3FF;
            mark += 2;
        }
        else
        {
            action = (GrammarLines[mark] << 8) | (GrammarLines[mark + 1]);
            mark += 2;
            flags = GrammarLines[mark++];
        }

        Printf("  *");
        while (GrammarLines[mark] != 15)
        {
            int toktype, tokdat, tokalt;
            if (GlulxMode == 0)
            {
                toktype = GrammarLines[mark] & 0x0F;
                tokalt = (GrammarLines[mark] >> 4) & 0x03;
                mark += 1;
                tokdat = (GrammarLines[mark] << 8) | (GrammarLines[mark + 1]);
                mark += 2;
            }
            else
            {
                toktype = GrammarLines[mark] & 0x0F;
                tokalt = (GrammarLines[mark] >> 4) & 0x03;
                mark += 1;
                tokdat = (GrammarLines[mark] << 24) | (GrammarLines[mark + 1] << 16) | (GrammarLines[mark + 2] << 8) | (GrammarLines[mark + 3]);
                mark += 4;
            }

            if (tokalt == 3 || tokalt == 1)
                Printf(" /");

            PrintGrammarToken(toktype, tokdat, false);
        }
        Printf(" -> ");
        PrintActionNameWithoutSuffix(action);
        if (Actions[action].Meta != 0) Printf(" (meta)");
        if (flags != 0) Printf(" (reversed)");
        Printf("\n");
    }

    /// <summary>C: <c>static list_grammar_line_v3</c>: <c>void (int)</c></summary>
    internal void ListGrammarLineV3(int mark)
    {
        int action, flags, tokcount;
        int tx;

        /* There is no GV3 for Glulx. */
        if (GlulxMode != 0)
            return;

        action = (GrammarLines[mark] << 8) | (GrammarLines[mark + 1]);
        flags = action & 0x400;
        tokcount = (action >> 11) & 0x1F;
        action &= 0x3FF;
        mark += 2;

        Printf("  *");
        for (tx = 0; tx < tokcount; tx++)
        {
            int toktype, tokdat, tokalt;
            toktype = GrammarLines[mark] & 0x0F;
            tokalt = (GrammarLines[mark] >> 4) & 0x03;
            mark += 1;
            tokdat = GrammarLines[mark];
            mark += 1;

            if (tokalt == 3 || tokalt == 1)
                Printf(" /");

            PrintGrammarToken(toktype, tokdat, true);
        }
        Printf(" -> ");
        PrintActionNameWithoutSuffix(action);
        if (Actions[action].Meta != 0) Printf(" (meta)");
        if (flags != 0) Printf(" (reversed)");
        Printf("\n");
    }

    /// <summary>C: <c>list_verb_table</c>: <c>void (void)</c></summary>
    internal void ListVerbTable()
    {
        int verb, lx;
        Printf("Grammar table: %d verbs\n", NoInformVerbs);
        for (verb = 0; verb < NoInformVerbs; verb++)
        {
            Printf("Verb");
            PrintVerbsByNumber(verb);
            Printf("\n");
            for (lx = 0; lx < InformVerbs[verb].Lines; lx++)
            {
                int mark = InformVerbs[verb].L[lx];
                switch (GrammarVersionNumber)
                {
                    case 1:
                        ListGrammarLineV1(mark);
                        break;
                    case 2:
                        ListGrammarLineV2(mark);
                        break;
                    case 3:
                        ListGrammarLineV3(mark);
                        break;
                }
            }
        }
    }

    /// <summary>C: <c>list_action_table</c>: <c>void (void)</c></summary>
    internal void ListActionTable()
    {
        int ix;
        Printf("Action table: %d actions, %d fake actions\n", NoActions, NoFakeActions);
        for (ix = 0; ix < NoActions; ix++)
        {
            int @internal = ix;
            if (SortedActions is not null)
                @internal = SortedActions[ix].ExternalToInt;
            Printf("%d: %s", ix, Symbols[Actions[@internal].Symbol].Name);
            if (Actions[@internal].Meta != 0)
                Printf(" (meta)");
            if (SortedActions is not null)
                Printf(" (originally numbered %d)", @internal);
            Printf("\n");
        }
        /* Fake action names don't get recorded anywhere, so we can't list
           them. */
    }

    // ------------------------------------------------------------------------
    //   Actions.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static new_action</c>: <c>void (char *, int)</c></summary>
    internal void NewAction(CStr b, int c)
    {
        /*  Called whenever a new action (or fake action) is created (either
            by using make_action above, or the Fake_Action directive).
            At present just a hook for some tracing code.                        */

        if (PrintactionsSwitch > 1)
            Printf("%s: Action '%s' is numbered %d\n", CurrentLocationText(), b, c);
    }

    /// <summary>C: <c>lowest_fake_action</c>: <c>int (void)</c></summary>
    /// <remarks>
    /// Note that fake actions are numbered from a high base point upwards;
    /// real actions are numbered from 0 upward in GV2/3.
    /// </remarks>
    internal int LowestFakeAction()
    {
        if (GrammarVersionNumber == 1)
            return 256;
        else if (GrammarVersionNumber == 2)
            return 4096;
        else if (GrammarVersionNumber == 3)
            return 4096;
        CompilerError("invalid grammar version");
        return 0;
    }

    /// <summary>C: <c>make_fake_action</c>: <c>void (void)</c></summary>
    internal void MakeFakeAction()
    {
        CStr action_sub;
        int i;
        var beginning_debug_location = GetTokenLocationBeginning();

        GetNextToken();
        if (TokenType != SYMBOL_TT)
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfCurtokenError("new fake action name");
            PanicModeErrorRecovery(); return;
        }

        /* Enough space for "token__A". */
        EnsureMemoryListAvailable(ActionSymnameMemlist, C.Strlen(TokenText) + 4);
        action_sub = ByteMemlistData(ActionSymnameMemlist);
        C.Strcpy(action_sub, TokenText);
        C.Strcat(action_sub, "__A");

        /* Action symbols (including fake_actions) may collide with other kinds of symbols. So we don't check that. */

        int created = 0;
        i = SymbolIndex(action_sub, -1, ref created);

        if ((Symbols[i].Flags & UNKNOWN_SFLAG) == 0)
        {
            DiscardTokenLocation(beginning_debug_location);
            /* The user didn't know they were defining FOO__A, but they were and it's a problem. */
            EbfSymbolError("new fake action name", action_sub, Typename(Symbols[i].Type), Symbols[i].Line);
            PanicModeErrorRecovery(); return;
        }

        AssignSymbol(i, LowestFakeAction() + NoFakeActions++,
            FAKE_ACTION_T);

        NewAction(TokenText, i);

        if (DebugfileSwitch != 0)
        {
            DebugFilePrintf("<fake-action>");
            DebugFilePrintf("<identifier>##%s</identifier>", TokenText);
            DebugFilePrintf("<value>%d</value>", Symbols[i].Value);
            GetNextToken();
            WriteDebugLocations
                (GetTokenLocationEnd(beginning_debug_location));
            PutTokenBack();
            DebugFilePrintf("</fake-action>");
        }

        return;
    }

    /// <summary>C: <c>action_of_name</c>: <c>assembly_operand (char *)</c></summary>
    internal AssemblyOperand ActionOfName(CStr name)
    {
        /*  Returns the action number of the given name, creating it as a new
            action name if it isn't already known as such.                       */

        CStr action_sub;
        int j;
        AssemblyOperand AO = default;

        /* Enough space for "name__A". */
        EnsureMemoryListAvailable(ActionSymnameMemlist, C.Strlen(name) + 4);
        action_sub = ByteMemlistData(ActionSymnameMemlist);
        C.Strcpy(action_sub, name);
        C.Strcat(action_sub, "__A");

        int created = 0;
        j = SymbolIndex(action_sub, -1, ref created);

        if (Symbols[j].Type == FAKE_ACTION_T)
        {
            INITAO(ref AO);
            AO.Value = Symbols[j].Value;
            if (GlulxMode == 0)
                AO.Type = LONG_CONSTANT_OT;
            else
                SetConstantOt(ref AO);
            Symbols[j].Flags |= USED_SFLAG;
            return AO;
        }

        if ((Symbols[j].Flags & UNKNOWN_SFLAG) != 0)
        {
            if (NoActions >= LowestFakeAction())
            {
                if (GrammarVersionNumber == 1)
                {
                    ErrorNamed("Cannot create action (grammar version 1 is limited to 256):", name);
                }
                else
                {
                    /* Note that we'll never reach this limit in Z-code (see below), but it still applies in Glulx because we run into the fake action values. */
                    ErrorNamed("Cannot create action (grammar is limited to 4096):", name);
                }
                INITAO(ref AO);
                return AO;
            }
            if (GlulxMode == 0 && NoActions >= 1024)
            {
                /* Z grammar tokens store the action number in a 10-bit field, so we have this additional limit. */
                ErrorNamed("Cannot create action (Z-machine grammar is limited to 1024):", name);
                INITAO(ref AO);
                return AO;
            }

            EnsureMemoryListAvailable(ActionsMemlist, NoActions + 1);
            NewAction(name, NoActions);
            Actions[NoActions].Symbol = j;
            Actions[NoActions].Meta = FALSE;
            Actions[NoActions].ByteOffset = 0; /* fill in later */
            AssignSymbol(j, NoActions++, CONSTANT_T);
            Symbols[j].Flags |= ACTION_SFLAG;
        }
        Symbols[j].Flags |= USED_SFLAG;

        AnyActionSymbols = TRUE;

        INITAO(ref AO);
        AO.Value = Symbols[j].Value;
        AO.Marker = ACTION_MV;
        if (GlulxMode == 0)
        {
            AO.Type = SHORT_CONSTANT_OT;
            if (Symbols[j].Value >= 256) AO.Type = LONG_CONSTANT_OT;
        }
        else
        {
            AO.Type = CONSTANT_OT;
        }
        return AO;
    }

    /// <summary>C: <c>find_the_actions</c>: <c>void (void)</c></summary>
    internal void FindTheActions()
    {
        int i; int j;

        for (i = 0; i < NoActions; i++)
        {
            /* The name looks like "action__A". We're going to convert that to
               "actionSub". Allocate enough space for both. */
            int namelen = C.Strlen(Symbols[Actions[i].Symbol].Name);
            CStr action_sub, action_name;
            EnsureMemoryListAvailable(ActionSymnameMemlist, 2 * (namelen + 1));
            action_sub = ByteMemlistData(ActionSymnameMemlist);
            action_name = ByteMemlistData(ActionSymnameMemlist) + (namelen + 1);

            C.Strcpy(action_name, Symbols[Actions[i].Symbol].Name);
            action_name[namelen - 3] = 0; /* remove "__A" */
            C.Strcpy(action_sub, action_name);
            C.Strcat(action_sub, "Sub");
            int created = 0;
            j = SymbolIndex(action_sub, -1, ref created);
            if ((Symbols[j].Flags & UNKNOWN_SFLAG) != 0)
            {
                ErrorNamedAt("No ...Sub action routine found for action:", action_name, Symbols[Actions[i].Symbol].Line);
            }
            else if (Symbols[j].Type != ROUTINE_T)
            {
                EbfSymbolError("action's ...Sub routine", action_sub, Typename(Symbols[j].Type), Symbols[j].Line);
            }
            else
            {
                Actions[i].ByteOffset = Symbols[j].Value;
                Symbols[j].Flags |= USED_SFLAG;
            }
        }
    }

    // ------------------------------------------------------------------------
    //   Adjectives.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static make_adjective_v1</c>: <c>int (char *)</c></summary>
    internal int MakeAdjectiveV1(CStr English_word)
    {
        /*  Returns adjective number of the English word supplied, creating
            a new adjective number if need be.

            Note that (partly for historical reasons) adjectives are numbered
            from 0xff downwards.  (And partly to make them stand out as tokens.)

            This routine is used only in grammar version 1: the corresponding
            table is left empty in GV2. For GV3, see below.                      */

        CStr new_sort_code;
        int i;

        if (NoAdjectives >= 255)
        {
            Error("Grammar version 1 cannot support more than 255 prepositions");
            return 0;
        }
        if (ZCODE_LESS_DICT_DATA != 0 && GlulxMode == 0)
        {
            /* We need to use #dict_par3 for the preposition number. */
            Error("Grammar version 1 cannot be used with ZCODE_LESS_DICT_DATA");
            return 0;
        }

        /* Allocate the extra space even though we might not need it. We'll use
           the prospective new adjective_sort_code slot as a workspace. */
        EnsureMemoryListAvailable(AdjectivesMemlist, NoAdjectives + 1);
        EnsureMemoryListAvailable(AdjectiveSortCodeMemlist, (NoAdjectives + 1) * DICT_WORD_BYTES);

        new_sort_code = AdjectiveSortCode + NoAdjectives * DICT_WORD_BYTES;
        DictionaryPrepare(English_word, new_sort_code);
        for (i = 0; i < NoAdjectives; i++)
            if (CompareSorts(new_sort_code,
                AdjectiveSortCode + i * DICT_WORD_BYTES) == 0)
                return 0xff - i;
        Adjectives[NoAdjectives]
            = DictionaryAdd(English_word, PREP_DFLAG, 0, 0xff - NoAdjectives);
        return 0xff - NoAdjectives++;
    }

    /// <summary>C: <c>static make_adjective_v3</c>: <c>int (char *)</c></summary>
    internal int MakeAdjectiveV3(CStr English_word)
    {
        /*  Returns adjective number of the English word supplied, creating
            a new adjective number if need be.

            Adjectives are numbered from 0 upwards.

            This routine is used only in grammar version 3.
        */

        int l;
        int dict_address;

        if (NoAdjectives >= 255)
        {
            Error("Grammar version 3 cannot support more than 255 prepositions");
            return 0;
        }

        dict_address = DictionaryAdd(English_word, PREP_DFLAG, 0, 0);
        for (l = 0; l < NoAdjectives; l++)
            if (Adjectives[l] == dict_address)
                return l;

        EnsureMemoryListAvailable(AdjectivesMemlist, NoAdjectives + 1);

        Adjectives[NoAdjectives] = dict_address;
        return NoAdjectives++;
    }

    // ------------------------------------------------------------------------
    //   Parsing routines.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static make_parsing_routine</c>: <c>int (int32)</c></summary>
    internal int MakeParsingRoutine(int routine_address)
    {
        /*  This routine is used only in grammar version 1 and 3: the
            corresponding table is left empty in GV2.                            */

        int l;
        for (l = 0; l < NoGrammarTokenRoutines; l++)
            if (GrammarTokenRoutine[l] == routine_address)
                return l;

        EnsureMemoryListAvailable(GrammarTokenRoutineMemlist, NoGrammarTokenRoutines + 1);

        GrammarTokenRoutine[NoGrammarTokenRoutines] = routine_address;
        return NoGrammarTokenRoutines++;
    }

    // ------------------------------------------------------------------------
    //   The English-verb list.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static find_verb_entry</c>: <c>int (int)</c></summary>
    internal int FindVerbEntry(int dictword)
    {
        /*  Returns the English-verb index which matches the given dict word,
         *  or -1 if not found. */
        int ix;
        for (ix = 0; ix < EnglishVerbsCount; ix++)
        {
            if (EnglishVerbs[ix].Dictword == dictword)
            {
                return ix;
            }
        }
        return -1;
    }

    /// <summary>C: <c>static renumber_verb</c>: <c>int (int, int)</c></summary>
    internal int RenumberVerb(int dictword, int new_number)
    {
        /*  Renumbers the Inform-verb number which English_verb matches in
         *  English_verbs to account for the case when we are
         *  extending a verb. Returns 0 if successful, or -1 if the given
         *  verb is not in the dictionary (which shouldn't happen as
         *  get_existing_verb() has already run). */
        int ix;
        for (ix = 0; ix < EnglishVerbsCount; ix++)
        {
            if (EnglishVerbs[ix].Dictword == dictword)
            {
                EnglishVerbs[ix].Verbnum = new_number;
                return 0;
            }
        }
        return -1;
    }

    /// <summary>C: <c>static print_verbs_by_number</c>: <c>void (int)</c></summary>
    internal void PrintVerbsByNumber(int num)
    {
        /*  Print all English verb strings with the given verb number. */
        int ix;
        int count = 0;
        for (ix = 0; ix < EnglishVerbsCount; ix++)
        {
            if (EnglishVerbs[ix].Verbnum == num)
            {
                CStr str = EnglishVerbsText + EnglishVerbs[ix].Textpos;
                Printf(" '%s'", str);
                count++;
            }
        }
        if (count == 0)
            Printf(" <none>");
    }

    /// <summary>C: <c>static get_existing_verb</c>: <c>int (int *)</c></summary>
    /// <remarks>Upstream passes NULL where the dictionary reference is not wanted; here a dummy.</remarks>
    internal int GetExistingVerb(ref int dictref)
    {
        /*  Look at the last-read token: if it's the name of an English verb
            understood by Inform, in double-quotes, then return the Inform-verb
            that word refers to: otherwise give an error and return -1.
            Optionally also return the dictionary word index in dictref.
        */

        int j, evnum, dictword;

        dictref = -1;

        if ((TokenType != DQ_TT) && (TokenType != SQ_TT))
        {
            EbfCurtokenError("an English verb in quotes");
            return -1;
        }

        dictword = DictionaryFind(TokenText);
        if (dictword < 0)
        {
            ErrorNamed("There is no previous grammar for the verb",
                TokenText);
            return -1;
        }

        evnum = FindVerbEntry(dictword);
        j = (evnum < 0) ? -1 : EnglishVerbs[evnum].Verbnum;
        if (j < 0)
        {
            ErrorNamed("There is no previous grammar for the verb",
                TokenText);
            return -1;
        }

        dictref = dictword;
        return j;
    }

    /// <summary>C: <c>locate_dead_grammar_lines</c>: <c>void ()</c></summary>
    internal void LocateDeadGrammarLines()
    {
        /* Run through the grammar table and check whether each entry is
           associated with a verb word. (Some might have been detached by
           "Extend only".)
        */
        int verb;
        int ix;

        for (verb = 0; verb < NoInformVerbs; verb++)
        {
            InformVerbs[verb].Used = FALSE;
        }

        for (ix = 0; ix < EnglishVerbsCount; ix++)
        {
            verb = EnglishVerbs[ix].Verbnum;
            if (verb < 0 || verb >= NoInformVerbs)
            {
                CStr str = EnglishVerbsText + EnglishVerbs[ix].Textpos;
                ErrorNamed("An entry in the English verb list had an invalid verb number", str);
            }
            else
            {
                InformVerbs[verb].Used = TRUE;
            }
        }

        for (verb = 0; verb < NoInformVerbs; verb++)
        {
            if (InformVerbs[verb].Used == 0)
            {
                WarningAt("Verb declaration no longer has any verbs associated. Use \"Extend replace\" instead of \"Extend only\"?", InformVerbs[verb].Line);
            }
        }
    }

    // ------------------------------------------------------------------------
    //   Grammar lines for Verb/Extend directives.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static ensure_grammar_lines_available</c>: <c>void (int, int)</c></summary>
    internal void EnsureGrammarLinesAvailable(int verbnum, int num)
    {
        /* Note that the size field always starts positive. */
        if (num > InformVerbs[verbnum].Size)
        {
            int newsize = 2 * num + 4;
            int[]? l = InformVerbs[verbnum].L;
            MyRealloc(ref l, Sizeof.@int * InformVerbs[verbnum].Size, Sizeof.@int * newsize, newsize, "grammar lines for one verb");
            InformVerbs[verbnum].L = l!;
            InformVerbs[verbnum].Size = newsize;
        }
    }

    /// <summary>C: <c>static grammar_line</c>: <c>int (int, int, int)</c></summary>
    internal int GrammarLine(int verbnum, int allmeta, int line)
    {
        /*  Parse a grammar line, to be written into grammar_lines[] starting
            at grammar_lines_top. grammar_lines_top is left at the end
            of the new line.

            This stores the line position in Inform_verbs[verbnum].l[line].
            (It does not increment Inform_verbs[verbnum].lines; the caller
            must do that.)

            Syntax: * <token1> ... <token-n> -> <action>

            is compiled to a table in the form:

                    <action : word>
                    <token 1> ... <token n> <ENDIT>

            where <ENDIT> is the byte 15, and each <token> is 2 or 3 bytes
            long. The action word contains the action number (bottom 10 bits)
            and the "reverse" flag (bit 10).

            The token format is:

                    <bytecode> 00    00     [GV1]
                    <bytecode> <dat> <dat>  [GV2]
                    <bytecode> <dat>        [GV3]

            If grammar_version_number is 3, we omit the <ENDIT> and instead
            encode the token count in the top 5 bits of the action word.
            Also, tokens only have one byte of data; we store adjective
            and parsing routine index numbers instead of addresses.

            Return TRUE if grammar continues after the line, FALSE if the
            directive comes to an end.                                           */

        int j, bytecode, mark; int wordcode;
        int grammar_token, slash_mode, last_was_slash;
        int reverse_action, meta_action, TOKEN_SIZE;
        var beginning_debug_location = GetTokenLocationBeginning();

        GetNextToken();
        if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
        {
            DiscardTokenLocation(beginning_debug_location);
            return FALSE;
        }
        if (!((TokenType == SEP_TT) && (TokenValue == TIMES_SEP)))
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfCurtokenError("'*' divider");
            PanicModeErrorRecovery();
            return FALSE;
        }

        mark = GrammarLinesTop;

        EnsureGrammarLinesAvailable(verbnum, line + 1);
        InformVerbs[verbnum].L[line] = mark;

        if (GlulxMode == 0)
        {
            mark = mark + 2;
            TOKEN_SIZE = (GrammarVersionNumber == 3) ? 2 : 3;
        }
        else
        {
            mark = mark + 3;
            TOKEN_SIZE = 5;
        }
        EnsureMemoryListAvailable(GrammarLinesMemlist, mark);

        grammar_token = 0; last_was_slash = TRUE; slash_mode = FALSE;
        NoGrammarLines++;

        do
        {
            GetNextToken();
            bytecode = 0; wordcode = 0;
            if ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
            {
                DiscardTokenLocation(beginning_debug_location);
                EbfCurtokenError("'->' clause");
                return FALSE;
            }
            if ((TokenType == SEP_TT) && (TokenValue == ARROW_SEP))
            {
                if (last_was_slash != 0 && (grammar_token > 0))
                    EbfCurtokenError("grammar token");
                break;
            }

            if (last_was_slash == 0) slash_mode = FALSE;
            if ((TokenType == SEP_TT) && (TokenValue == DIVIDE_SEP))
            {
                if (GrammarVersionNumber == 1)
                    Error("'/' can only be used with grammar version 2 or later");
                if (last_was_slash != 0)
                    EbfCurtokenError("grammar token or '->'");
                else
                {
                    last_was_slash = TRUE;
                    slash_mode = TRUE;
                    if (((GrammarLines[mark - TOKEN_SIZE]) & 0x0f) != 2)
                        Error("'/' can only be applied to prepositions");
                    GrammarLines[mark - TOKEN_SIZE] |= 0x20;
                    continue;
                }
            }
            else last_was_slash = FALSE;

            if ((TokenType == DQ_TT) || (TokenType == SQ_TT))
            {
                if (GrammarVersionNumber == 1)
                {
                    bytecode = MakeAdjectiveV1(TokenText);
                }
                else if (GrammarVersionNumber == 2)
                {
                    bytecode = 0x42;
                    wordcode = DictionaryAdd(TokenText, PREP_DFLAG, 0, 0);
                }
                else if (GrammarVersionNumber == 3)
                {
                    bytecode = 0x42;
                    wordcode = MakeAdjectiveV3(TokenText);
                }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == NOUN_DK))
            {
                GetNextToken();
                if ((TokenType == SEP_TT) && (TokenValue == SETEQUALS_SEP))
                {
                    /*  noun = <routine>                                    */

                    GetNextToken();
                    if ((TokenType != SYMBOL_TT)
                        || (Symbols[TokenValue].Type != ROUTINE_T))
                    {
                        DiscardTokenLocation(beginning_debug_location);
                        EbfCurtokenError("routine name after 'noun='");
                        PanicModeErrorRecovery();
                        return FALSE;
                    }
                    if (GrammarVersionNumber == 1)
                    {
                        bytecode = 16 +
                            MakeParsingRoutine(Symbols[TokenValue].Value);
                    }
                    else if (GrammarVersionNumber == 2)
                    {
                        bytecode = 0x83;
                        wordcode = Symbols[TokenValue].Value;
                    }
                    else if (GrammarVersionNumber == 3)
                    {
                        bytecode = 0x83;
                        wordcode = MakeParsingRoutine(Symbols[TokenValue].Value);
                    }
                    Symbols[TokenValue].Flags |= USED_SFLAG;
                }
                else
                {
                    PutTokenBack();
                    if (GrammarVersionNumber == 1) bytecode = 0;
                    else { bytecode = 1; wordcode = 0; }
                }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == HELD_DK))
            {
                if (GrammarVersionNumber == 1) bytecode = 1;
                else { bytecode = 1; wordcode = 1; }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == MULTI_DK))
            {
                if (GrammarVersionNumber == 1) bytecode = 2;
                else { bytecode = 1; wordcode = 2; }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == MULTIHELD_DK))
            {
                if (GrammarVersionNumber == 1) bytecode = 3;
                else { bytecode = 1; wordcode = 3; }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == MULTIEXCEPT_DK))
            {
                if (GrammarVersionNumber == 1) bytecode = 4;
                else { bytecode = 1; wordcode = 4; }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == MULTIINSIDE_DK))
            {
                if (GrammarVersionNumber == 1) bytecode = 5;
                else { bytecode = 1; wordcode = 5; }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == CREATURE_DK))
            {
                if (GrammarVersionNumber == 1) bytecode = 6;
                else { bytecode = 1; wordcode = 6; }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == SPECIAL_DK))
            {
                if (GrammarVersionNumber == 1) bytecode = 7;
                else { bytecode = 1; wordcode = 7; }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == NUMBER_DK))
            {
                if (GrammarVersionNumber == 1) bytecode = 8;
                else { bytecode = 1; wordcode = 8; }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == TOPIC_DK))
            {
                if (GrammarVersionNumber == 1)
                    Error("The 'topic' token is only available if you are using grammar version 2 or later");
                else { bytecode = 1; wordcode = 9; }
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == SCOPE_DK))
            {
                /*  scope = <routine> */

                GetNextToken();
                if (!((TokenType == SEP_TT) && (TokenValue == SETEQUALS_SEP)))
                {
                    DiscardTokenLocation(beginning_debug_location);
                    EbfCurtokenError("'=' after 'scope'");
                    PanicModeErrorRecovery();
                    return FALSE;
                }

                GetNextToken();
                if ((TokenType != SYMBOL_TT)
                    || (Symbols[TokenValue].Type != ROUTINE_T))
                {
                    DiscardTokenLocation(beginning_debug_location);
                    EbfCurtokenError("routine name after 'scope='");
                    PanicModeErrorRecovery();
                    return FALSE;
                }

                if (GrammarVersionNumber == 1)
                {
                    bytecode = 80 +
                        MakeParsingRoutine(Symbols[TokenValue].Value);
                }
                else if (GrammarVersionNumber == 2)
                {
                    bytecode = 0x85;
                    wordcode = Symbols[TokenValue].Value;
                }
                else if (GrammarVersionNumber == 3)
                {
                    bytecode = 0x85;
                    wordcode = MakeParsingRoutine(Symbols[TokenValue].Value);
                }
                Symbols[TokenValue].Flags |= USED_SFLAG;
            }
            else if ((TokenType == SEP_TT) && (TokenValue == SETEQUALS_SEP))
            {
                DiscardTokenLocation(beginning_debug_location);
                Error("'=' is only legal here as 'noun=Routine'");
                PanicModeErrorRecovery();
                return FALSE;
            }
            else
            {   /*  <attribute>  or  <general-parsing-routine>  tokens      */

                if ((TokenType != SYMBOL_TT)
                    || ((Symbols[TokenValue].Type != ATTRIBUTE_T)
                        && (Symbols[TokenValue].Type != ROUTINE_T)))
                {
                    DiscardTokenLocation(beginning_debug_location);
                    ErrorNamed("No such grammar token as", TokenText);
                    PanicModeErrorRecovery();
                    return FALSE;
                }
                if (Symbols[TokenValue].Type == ATTRIBUTE_T)
                {
                    if (GrammarVersionNumber == 1)
                        bytecode = 128 + Symbols[TokenValue].Value;
                    else { bytecode = 4; wordcode = Symbols[TokenValue].Value; }
                }
                else
                {
                    if (GrammarVersionNumber == 1)
                    {
                        bytecode = 48 +
                            MakeParsingRoutine(Symbols[TokenValue].Value);
                    }
                    else if (GrammarVersionNumber == 2)
                    {
                        bytecode = 0x86;
                        wordcode = Symbols[TokenValue].Value;
                    }
                    else if (GrammarVersionNumber == 3)
                    {
                        bytecode = 0x86;
                        wordcode = MakeParsingRoutine(Symbols[TokenValue].Value);
                    }
                }
                Symbols[TokenValue].Flags |= USED_SFLAG;
            }

            grammar_token++; NoGrammarTokens++;
            if ((GrammarVersionNumber == 1) && (grammar_token > 6))
            {
                if (grammar_token == 7)
                    Warning("Grammar line cut short: you can only have up to 6 tokens in any line (for grammar version 1)");
            }
            else if ((GrammarVersionNumber == 3) && (grammar_token > 31))
            {
                if (grammar_token == 32)
                    Warning("Grammar line cut short: you can only have up to 31 tokens in any line (for grammar version 3)");
            }
            else
            {
                if (slash_mode != 0)
                {
                    if (bytecode != 0x42)
                        Error("'/' can only be applied to prepositions");
                    bytecode |= 0x10;
                }
                EnsureMemoryListAvailable(GrammarLinesMemlist, mark + 5);
                GrammarLines[mark++] = (byte)bytecode;
                if (GlulxMode == 0)
                {
                    if (GrammarVersionNumber == 3)
                    {
                        GrammarLines[mark++] = (byte)(wordcode & 0xFF);
                    }
                    else
                    {
                        GrammarLines[mark++] = (byte)(wordcode / 256);
                        GrammarLines[mark++] = (byte)(wordcode % 256);
                    }
                }
                else
                {
                    GrammarLines[mark++] = (byte)((wordcode >> 24) & 0xFF);
                    GrammarLines[mark++] = (byte)((wordcode >> 16) & 0xFF);
                    GrammarLines[mark++] = (byte)((wordcode >> 8) & 0xFF);
                    GrammarLines[mark++] = (byte)(wordcode & 0xFF);
                }
            }

        } while (true);

        EnsureMemoryListAvailable(GrammarLinesMemlist, mark + 1);
        if (GrammarVersionNumber != 3)
        {
            GrammarLines[mark++] = 15; /* ENDIT */
        }
        GrammarLinesTop = mark;

        DontEnterIntoSymbolTable = TRUE;
        GetNextToken();
        DontEnterIntoSymbolTable = FALSE;

        if (TokenType != UQ_TT)
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfCurtokenError("name of new or existing action");
            PanicModeErrorRecovery();
            return FALSE;
        }

        {
            AssemblyOperand AO = ActionOfName(TokenText);
            j = AO.Value; /* the action number */
            if (j >= LowestFakeAction())
                ErrorNamed("This is a fake action, not a real one:", TokenText);
        }

        reverse_action = FALSE;
        /* allmeta is set if this is a "Verb meta" declaration; that is, all
           actions mentioned are implicitly meta. */
        meta_action = allmeta;

        while (true)
        {
            GetNextToken();
            if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == REVERSE_DK))
            {
                if (GrammarVersionNumber == 1)
                    Error("'reverse' actions can only be used with grammar version 2 or later");
                reverse_action = TRUE;
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == META_DK))
            {
                if (GRAMMAR_META_FLAG == 0)
                    Error("$GRAMMAR_META_FLAG must be set before marking individual actions as 'meta'");
                meta_action = TRUE;
            }
            else
            {
                break;
            }
        }
        PutTokenBack();

        if (meta_action != 0)
        {
            if (j >= 0 && j < NoActions)
            {
                Actions[j].Meta = TRUE;
            }
        }

        mark = InformVerbs[verbnum].L[line];

        if (DebugfileSwitch != 0)
        {
            DebugFilePrintf("<table-entry>");
            DebugFilePrintf("<type>grammar line</type>");
            DebugFilePrintf("<address>");
            WriteDebugGrammarBackpatch(mark);
            DebugFilePrintf("</address>");
            DebugFilePrintf("<end-address>");
            WriteDebugGrammarBackpatch(GrammarLinesTop);
            DebugFilePrintf("</end-address>");
            WriteDebugLocations
                (GetTokenLocationEnd(beginning_debug_location));
            DebugFilePrintf("</table-entry>");
        }

        EnsureMemoryListAvailable(GrammarLinesMemlist, mark + 3);
        if (GlulxMode == 0)
        {
            if (GrammarVersionNumber == 3)
                j = j + (grammar_token << 11);
            if (reverse_action != 0)
                j = j + 0x400;
            GrammarLines[mark++] = (byte)(j / 256);
            GrammarLines[mark++] = (byte)(j % 256);
        }
        else
        {
            GrammarLines[mark++] = (byte)((j >> 8) & 0xFF);
            GrammarLines[mark++] = (byte)(j & 0xFF);
            GrammarLines[mark++] = (byte)((reverse_action != 0) ? 1 : 0);
        }

        return TRUE;
    }

    // ------------------------------------------------------------------------
    //   The Verb directive:
    //
    //       Verb [meta] "word-1" ... "word-n" | = "existing-English-verb"
    //                                         | <grammar-line-1> ... <g-line-n>
    // ------------------------------------------------------------------------

    /// <summary>C: <c>make_verb</c>: <c>void (void)</c></summary>
    internal void MakeVerb()
    {
        /*  Parse an entire Verb ... directive.                                  */

        int Inform_verb, meta_verb_flag = FALSE, verb_equals_form = FALSE;
        int first_given_verb = EnglishVerbsCount;
        int firsttime = TRUE;
        int ix;

        DirectiveKeywords.Enabled = TRUE;
        /* TODO: We should really turn off directive_keywords for all exit paths.
           Currently we don't bother after an error. */

        GetNextToken();

        if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == META_DK))
        {
            meta_verb_flag = TRUE;
            GetNextToken();
        }

        while ((TokenType == DQ_TT) || (TokenType == SQ_TT))
        {
            int wordlen, textpos, dictword, evnum;
            CStr tmpstr;

            int flags = VERB_DFLAG
                + ((DICT_TRUNCATE_FLAG != 0) ? NONE_DFLAG : TRUNC_DFLAG)
                + ((meta_verb_flag != 0) ? META_DFLAG : NONE_DFLAG);
            dictword = DictionaryAdd(TokenText, flags, 0, 0);

            evnum = FindVerbEntry(dictword);
            if (evnum >= 0)
            {
                /* The word already has a verb definition.

                   We can accept this as an "Extend last" if this is the
                   first given word, and all following words (through the *)
                   have the same definition. */
                int foundverb = EnglishVerbs[evnum].Verbnum;
                if (firsttime != 0)
                {
                    GetNextToken();
                    while ((TokenType == DQ_TT) || (TokenType == SQ_TT))
                    {
                        int dictword2 = DictionaryAdd(TokenText, flags, 0, 0);
                        int evnum2 = FindVerbEntry(dictword2);
                        int foundverb2 = (evnum2 < 0) ? -1 : EnglishVerbs[evnum2].Verbnum;
                        if (foundverb2 != foundverb)
                        {
                            foundverb = -1; /* mismatch or not found */
                            break;
                        }
                        GetNextToken();
                    }
                    if (foundverb >= 0
                        && ((TokenType == SEP_TT) && (TokenValue == TIMES_SEP)))
                    {
                        tmpstr = EnglishVerbsText + EnglishVerbs[evnum].Textpos;
                        WarningFmt("This verb definition refers to \"%s\", which has already been defined. Use \"Extend last\" instead.", tmpstr);

                        PutTokenBack();

                        /* Keyword settings used in extend_verb() */
                        DirectiveKeywords.Enabled = TRUE;
                        Directives.Enabled = FALSE;

                        DoExtendVerb(foundverb, EXTEND_LAST);

                        DirectiveKeywords.Enabled = FALSE;
                        Directives.Enabled = TRUE;
                        return;
                    }
                    PutTokenBack();
                }

                /* Not a valid "Extend last". Complain and continue. */
                tmpstr = EnglishVerbsText + EnglishVerbs[evnum].Textpos;
                ErrorNamed("Two different verb definitions refer to", tmpstr);

                firsttime = FALSE;
                GetNextToken();
                continue;
            }

            /* Brand-new verb word. */
            wordlen = C.Strlen(TokenText);
            textpos = EnglishVerbsTextSize;
            EnsureMemoryListAvailable(EnglishVerbsTextMemlist, EnglishVerbsTextSize + (wordlen + 1));
            C.Strcpy(EnglishVerbsText + textpos, TokenText);
            EnglishVerbsTextSize += wordlen + 1;

            EnsureMemoryListAvailable(EnglishVerbsMemlist, EnglishVerbsCount + 1);
            EnglishVerbs[EnglishVerbsCount].Textpos = textpos;
            EnglishVerbs[EnglishVerbsCount].Verbnum = -1;
            EnglishVerbs[EnglishVerbsCount].Dictword = dictword;
            EnglishVerbsCount++;

            firsttime = FALSE;
            GetNextToken();
        }

        /* The E-verbs defined in this directive run from first_given_verb
           to English_verbs_count. */

        if (first_given_verb == EnglishVerbsCount)
        {   /* No E-verbs given at all! */
            EbfCurtokenError("English verb in quotes");
            PanicModeErrorRecovery(); return;
        }

        if ((TokenType == SEP_TT) && (TokenValue == SETEQUALS_SEP))
        {   /* Define those E-verbs to match an existing I-verb. */
            verb_equals_form = TRUE;
            GetNextToken();
            int unwanted = 0;
            Inform_verb = GetExistingVerb(ref unwanted);
            if (Inform_verb == -1)
                return; /* error already printed */
            GetNextToken();
            if (!((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
                EbfCurtokenError("';' after English verb");
        }
        else
        {   /* Define those E-verbs to be a brand-new I-verb. */
            verb_equals_form = FALSE;
            if (GlulxMode == 0 && NoInformVerbs >= 255)
            {
                Error("Z-code is limited to 255 verbs.");
                PanicModeErrorRecovery(); return;
            }
            if (NoInformVerbs >= 65535)
            {
                Error("Inform is limited to 65535 verbs.");
                PanicModeErrorRecovery(); return;
            }
            EnsureMemoryListAvailable(InformVerbsMemlist, NoInformVerbs + 1);
            Inform_verb = NoInformVerbs;
            InformVerbs[NoInformVerbs].Lines = 0;
            InformVerbs[NoInformVerbs].Size = 4;
            InformVerbs[NoInformVerbs].L = MyMalloc<int>(Sizeof.@int * InformVerbs[NoInformVerbs].Size, InformVerbs[NoInformVerbs].Size, "grammar lines for one verb")!;
            InformVerbs[NoInformVerbs].Line = GetBriefLocation(ref ErrorReport);
            InformVerbs[NoInformVerbs].Used = FALSE;
        }

        /* Inform_verb is now the I-verb which those E-verbs should invoke. */

        for (ix = first_given_verb; ix < EnglishVerbsCount; ix++)
        {
            EnglishVerbs[ix].Verbnum = Inform_verb;
            DictionarySetVerbNumber(EnglishVerbs[ix].Dictword, Inform_verb);
        }

        if (verb_equals_form == 0)
        {
            int lines = 0;
            PutTokenBack();
            while (GrammarLine(NoInformVerbs, meta_verb_flag, lines++) != 0) { }
            InformVerbs[NoInformVerbs++].Lines = --lines;
        }

        DirectiveKeywords.Enabled = FALSE;
    }

    // ------------------------------------------------------------------------
    //   The Extend directive:
    //
    //      Extend | only "verb-1" ... "verb-n"  |             <grammar-lines>
    //             | "verb"                      | "replace"
    //                                           | "first"
    //                                           | "last"
    // ------------------------------------------------------------------------

    /// <summary>C: <c>extend_verb</c>: <c>void (void)</c></summary>
    internal void ExtendVerb()
    {
        /*  Parse an entire Extend ... directive.                                */

        int Inform_verb = -1, k, l, extend_mode;

        DirectiveKeywords.Enabled = TRUE;
        Directives.Enabled = FALSE;

        GetNextToken();
        if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == ONLY_DK))
        {
            if (GlulxMode == 0 && NoInformVerbs >= 255)
            {
                Error("Z-code is limited to 255 verbs.");
                PanicModeErrorRecovery(); return;
            }
            if (NoInformVerbs >= 65535)
            {
                Error("Inform is limited to 65535 verbs.");
                PanicModeErrorRecovery(); return;
            }
            EnsureMemoryListAvailable(InformVerbsMemlist, NoInformVerbs + 1);
            l = -1;
            while (true)
            {
                GetNextToken();
                if (!((TokenType == DQ_TT) || (TokenType == SQ_TT))) break;
                int dictword = 0;
                Inform_verb = GetExistingVerb(ref dictword);
                if (Inform_verb == -1)
                    return; /* error already printed */
                /* dictword is the dict index number of token_text */
                if ((l != -1) && (Inform_verb != l))
                    WarningNamed("Verb disagrees with previous verbs:", TokenText);
                l = Inform_verb;
                DictionarySetVerbNumber(dictword, NoInformVerbs);
                /* make call to renumber verb in English_verbs too */
                if (RenumberVerb(dictword, NoInformVerbs) == -1)
                    WarningNamed("Verb to extend not found in English_verbs:",
                       TokenText);
            }

            /*  Copy the old Inform-verb into a new one which the list of
                English-verbs given have had their dictionary entries modified
                to point to                                                      */
            /*  (We are copying entry Inform_verb to no_Inform_verbs here.) */

            l = InformVerbs[Inform_verb].Lines; /* number of lines to copy */

            InformVerbs[NoInformVerbs].Lines = l;
            InformVerbs[NoInformVerbs].Size = l + 4;
            InformVerbs[NoInformVerbs].L = MyMalloc<int>(Sizeof.@int * InformVerbs[NoInformVerbs].Size, InformVerbs[NoInformVerbs].Size, "grammar lines for one verb")!;
            for (k = 0; k < l; k++)
                InformVerbs[NoInformVerbs].L[k] = InformVerbs[Inform_verb].L[k];
            InformVerbs[NoInformVerbs].Line = GetBriefLocation(ref ErrorReport);
            InformVerbs[NoInformVerbs].Used = FALSE;
            Inform_verb = NoInformVerbs++;
        }
        else
        {
            int unwanted = 0;
            Inform_verb = GetExistingVerb(ref unwanted);
            if (Inform_verb == -1)
                return; /* error already printed */
            GetNextToken();
        }

        /*  Inform_verb now contains the number of the Inform-verb to extend...  */

        extend_mode = EXTEND_LAST;
        if ((TokenType == SEP_TT) && (TokenValue == TIMES_SEP))
            PutTokenBack();
        else
        {
            extend_mode = 0;
            if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == REPLACE_DK))
                extend_mode = EXTEND_REPLACE;
            if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == FIRST_DK))
                extend_mode = EXTEND_FIRST;
            if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == LAST_DK))
                extend_mode = EXTEND_LAST;

            if (extend_mode == 0)
            {
                EbfCurtokenError("'replace', 'last', 'first' or '*'");
                extend_mode = EXTEND_LAST;
            }
        }

        DoExtendVerb(Inform_verb, extend_mode);

        DirectiveKeywords.Enabled = FALSE;
        Directives.Enabled = TRUE;
    }

    /// <summary>C: <c>static do_extend_verb</c>: <c>void (int, int)</c></summary>
    internal void DoExtendVerb(int Inform_verb, int extend_mode)
    {
        /* The execution of Extend. This is called both from extend_verb()
           and from the implicit-extend case of make_verb(). */

        int k, l, lines;

        l = InformVerbs[Inform_verb].Lines;
        lines = 0;
        if (extend_mode == EXTEND_LAST) lines = l;
        do
        {
            if (extend_mode == EXTEND_FIRST)
            {
                EnsureGrammarLinesAvailable(Inform_verb, l + lines + 1);
                for (k = l; k > 0; k--)
                    InformVerbs[Inform_verb].L[k + lines]
                        = InformVerbs[Inform_verb].L[k - 1 + lines];
            }
        } while (GrammarLine(Inform_verb, FALSE, lines++) != 0);

        if (extend_mode == EXTEND_FIRST)
        {
            EnsureGrammarLinesAvailable(Inform_verb, l + lines + 1);
            InformVerbs[Inform_verb].Lines = l + lines - 1;
            for (k = 0; k < l; k++)
            {
                InformVerbs[Inform_verb].L[k + lines - 1]
                    = InformVerbs[Inform_verb].L[k + lines];
            }
        }
        else InformVerbs[Inform_verb].Lines = --lines;
    }

    // ------------------------------------------------------------------------
    //   Action table sorter.
    //   This is only invoked if GRAMMAR_META_FLAG is set. It creates a new
    //   ordering for actions in which the meta entries are all first.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>sort_actions</c>: <c>void (void)</c></summary>
    internal void SortActions()
    {
        int ix, pos;

        SortedActions = MyMalloc<Actionsort>(Sizeof.actionsort * NoActions, NoActions, "sorted action table")!;

        /* No fancy sorting algorithm. We just go through the actions table
           twice. */

        pos = 0;

        for (ix = 0; ix < NoActions; ix++)
        {
            if (Actions[ix].Meta != 0)
            {
                SortedActions[ix].InternalToExt = pos;
                SortedActions[pos].ExternalToInt = ix;
                pos++;
            }
        }

        NoMetaActions = pos;

        for (ix = 0; ix < NoActions; ix++)
        {
            if (Actions[ix].Meta == 0)
            {
                SortedActions[ix].InternalToExt = pos;
                SortedActions[pos].ExternalToInt = ix;
                pos++;
            }
        }

        if (pos != NoActions)
        {
            CompilerError("action sorting length mismatch");
        }
    }

    // ========================================================================
    //   Data structure management routines
    // ------------------------------------------------------------------------

    /// <summary>C: <c>init_verbs_vars</c>: <c>void (void)</c></summary>
    internal void InitVerbsVars()
    {
        NoFakeActions = 0;
        NoActions = 0;
        AnyActionSymbols = FALSE;
        NoMetaActions = -1;
        NoGrammarLines = 0;
        NoGrammarTokens = 0;
        EnglishVerbsCount = 0;
        EnglishVerbsTextSize = 0;

        InformVerbs = null!;
        Actions = null!;
        GrammarLines = CStr.Null;
        GrammarTokenRoutine = null!;
        Adjectives = null!;
        AdjectiveSortCode = CStr.Null;
        EnglishVerbs = null!;
        EnglishVerbsText = CStr.Null;

        /* Set the default grammar version value (will be adjusted later) */
        if (GlulxMode == 0)
            GrammarVersionNumber = 1;
        else
            GrammarVersionNumber = 2;
        /* This is set at allocate_arrays time */
        GrammarVersionSymbol = -1;
    }

    /// <summary>C: <c>verbs_begin_pass</c>: <c>void (void)</c></summary>
    internal void VerbsBeginPass()
    {
        NoInformVerbs = 0; NoAdjectives = 0;
        NoGrammarTokenRoutines = 0;
        NoActions = 0;

        NoFakeActions = 0;
        AnyActionSymbols = FALSE;
        GrammarLinesTop = 0;

        /* Set the version requested by compiler setting (with validity check) */
        SetGrammarVersion(GetCurrentOptionValue(OPT_GRAMMAR_VERSION));
    }

    /// <summary>C: <c>verbs_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void VerbsAllocateArrays()
    {
        InitialiseMemoryList<Verbt>(InformVerbsMemlist,
            Sizeof.verbt, 128, v => InformVerbs = v!,
            "verbs");

        InitialiseMemoryList<byte>(GrammarLinesMemlist,
            Sizeof.uchar, 4000, v => GrammarLines = new CStr(v),
            "grammar lines");

        InitialiseMemoryList<Actioninfo>(ActionsMemlist,
            Sizeof.actioninfo, 128, v => Actions = v!,
            "actions");

        SortedActions = null!;

        InitialiseMemoryList<int>(GrammarTokenRoutineMemlist,
            Sizeof.int32, 50, v => GrammarTokenRoutine = v!,
            "grammar token routines");

        InitialiseMemoryList<int>(AdjectivesMemlist,
            Sizeof.int32, 50, v => Adjectives = v!,
            "adjectives");
        InitialiseMemoryList<byte>(AdjectiveSortCodeMemlist,
            Sizeof.uchar, 50 * DICT_WORD_BYTES, v => AdjectiveSortCode = new CStr(v),
            "adjective sort codes");

        InitialiseMemoryList<byte>(ActionSymnameMemlist,
            Sizeof.uchar, 32, null,
            "action temporary symbols");

        /* sizeof(English_verb_t) is 12 in the reference build */
        InitialiseMemoryList<EnglishVerb>(EnglishVerbsMemlist,
            12, 256, v => EnglishVerbs = v!,
            "register of verbs");

        InitialiseMemoryList<byte>(EnglishVerbsTextMemlist,
            Sizeof.uchar, 2048, v => EnglishVerbsText = new CStr(v),
            "text of registered verbs");
    }

    /// <summary>C: <c>verbs_free_arrays</c>: <c>void (void)</c></summary>
    internal void VerbsFreeArrays()
    {
        int ix;
        for (ix = 0; ix < NoInformVerbs; ix++)
        {
            int[]? l = InformVerbs[ix].L;
            MyFree(ref l, "grammar lines for one verb");
            InformVerbs[ix].L = l!;
        }
        if (SortedActions is not null)
        {
            Actionsort[]? sorted = SortedActions;
            MyFree(ref sorted, "sorted action table");
            SortedActions = sorted!;
        }
        DeallocateMemoryList(InformVerbsMemlist);
        DeallocateMemoryList(GrammarLinesMemlist);
        DeallocateMemoryList(ActionsMemlist);
        DeallocateMemoryList(GrammarTokenRoutineMemlist);
        DeallocateMemoryList(AdjectivesMemlist);
        DeallocateMemoryList(AdjectiveSortCodeMemlist);
        DeallocateMemoryList(ActionSymnameMemlist);
        DeallocateMemoryList(EnglishVerbsMemlist);
        DeallocateMemoryList(EnglishVerbsTextMemlist);
    }
}
