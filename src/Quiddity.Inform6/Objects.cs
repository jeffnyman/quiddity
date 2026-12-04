// Ported from Inform 6.45: objects.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;

public sealed partial class Inform6Compiler
{
    /// <summary>C: <c>int no_objects</c></summary>
    internal int NoObjects;

    /// <summary>C: <c>static int no_embedded_routines</c></summary>
    internal int NoEmbeddedRoutines;

    /// <summary>C: <c>static fpropt full_object</c></summary>
    internal Fpropt FullObject = new();

    /// <summary>C: <c>static fproptg full_object_g</c></summary>
    internal Fproptg FullObjectG = new();

    /// <summary>C: <c>static char * shortname_buffer</c></summary>
    internal CStr ShortnameBuffer;

    /// <summary>C: <c>static memory_list shortname_buffer_memlist</c></summary>
    internal MemoryList ShortnameBufferMemlist = new();

    /// <summary>C: <c>static int parent_of_this_obj</c></summary>
    internal int ParentOfThisObj;

    /// <summary>C: <c>static memory_list current_object_name</c></summary>
    internal MemoryList CurrentObjectName = new();

    /// <summary>C: <c>static int current_classname_symbol</c></summary>
    internal int CurrentClassnameSymbol;

    /// <summary>C: <c>static memory_list embedded_function_name</c></summary>
    internal MemoryList EmbeddedFunctionName = new();

    /// <summary>C: <c>int no_classes</c></summary>
    internal int NoClasses;

    /// <summary>C: <c>static int current_defn_is_class</c></summary>
    internal int CurrentDefnIsClass;

    /// <summary>C: <c>static int no_classes_to_inherit_from</c></summary>
    internal int NoClassesToInheritFrom;

    /// <summary>C: <c>int no_attributes</c></summary>
    internal int NoAttributes;

    /// <summary>C: <c>int no_properties</c></summary>
    internal int NoProperties;

    /// <summary>C: <c>commonpropinfo * commonprops</c></summary>
    internal Commonpropinfo[] Commonprops = null!;

    /// <summary>C: <c>uchar * properties_table</c></summary>
    internal CStr PropertiesTable;

    /// <summary>C: <c>memory_list properties_table_memlist</c></summary>
    internal MemoryList PropertiesTableMemlist = new();

    /// <summary>C: <c>int properties_table_size</c></summary>
    internal int PropertiesTableSize;

    /// <summary>C: <c>int no_individual_properties</c></summary>
    internal int NoIndividualProperties;

    /// <summary>C: <c>static int individual_prop_table_size</c></summary>
    internal int IndividualPropTableSize;

    /// <summary>C: <c>uchar * individuals_table</c></summary>
    internal CStr IndividualsTable;

    /// <summary>C: <c>memory_list individuals_table_memlist</c></summary>
    internal MemoryList IndividualsTableMemlist = new();

    /// <summary>C: <c>int i_m</c></summary>
    internal int IM;

    /// <summary>C: <c>int individuals_length</c></summary>
    internal int IndividualsLength;

    /// <summary>C: <c>objecttz * objectsz</c></summary>
    internal Objecttz[] Objectsz = null!;

    /// <summary>C: <c>memory_list objectsz_memlist</c></summary>
    internal MemoryList ObjectszMemlist = new();

    /// <summary>C: <c>objecttg * objectsg</c></summary>
    internal Objecttg[] Objectsg = null!;

    /// <summary>C: <c>static memory_list objectsg_memlist</c></summary>
    internal MemoryList ObjectsgMemlist = new();

    /// <summary>C: <c>uchar * objectatts</c></summary>
    internal CStr Objectatts;

    /// <summary>C: <c>static memory_list objectatts_memlist</c></summary>
    internal MemoryList ObjectattsMemlist = new();

    /// <summary>C: <c>static int * classes_to_inherit_from</c></summary>
    internal int[] ClassesToInheritFrom = null!;

    /// <summary>C: <c>static memory_list classes_to_inherit_from_memlist</c></summary>
    internal MemoryList ClassesToInheritFromMemlist = new();

    /// <summary>C: <c>classinfo * class_info</c></summary>
    internal Classinfo[] ClassInfo = null!;

    /// <summary>C: <c>memory_list class_info_memlist</c></summary>
    internal MemoryList ClassInfoMemlist = new();

    /// <summary>C: <c>static int * defined_this_segment</c></summary>
    internal int[] DefinedThisSegment = null!;

    /// <summary>C: <c>static long defined_this_segment_size</c></summary>
    internal long DefinedThisSegmentSize;

    /// <summary>C: <c>static int def_t_s</c></summary>
    internal int DefTS;

    /// <summary>The data of a memory list of bytes kept without an external pointer (upstream's <c>ML.data</c>).</summary>
    private static CStr ByteMemlistData(MemoryList ML) => new((byte[]?)ML.Data);

    /// <summary>
    /// <c>initialise_memory_list</c> for a list of bytes whose items are
    /// <paramref name="itemsize"/> bytes each (upstream's <c>objectatts</c>): the array holds
    /// <c>count * itemsize</c> bytes.
    /// </summary>
    private void InitialiseByteBlockMemoryList(MemoryList ML, int itemsize, int initalloc, Action<byte[]?> extpointer, CStr whatfor)
    {
        InitialiseMemoryList<byte>(ML, itemsize, initalloc, extpointer, whatfor);
        ML.Make = n => new byte[n * itemsize];
        if (ML.Data is not null)
        {
            ML.Data = new byte[initalloc * itemsize];
            ML.Ext?.Invoke(ML.Data);
        }
    }

    // ------------------------------------------------------------------------
    //   Making attributes and properties.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static trace_s</c>: <c>void (char *, int32, int)</c></summary>
    /// <remarks>
    /// Print a PROPS trace line. The f flag is 0 for an attribute, 1 for a common
    /// property, 2 for an individual property.
    /// </remarks>
    internal void TraceS(CStr name, int number, int f)
    {
        CStr stype = "";
        if (PrintpropsSwitch == 0) return;
        if (f == 0) stype = "Attr";
        else if (f == 1) stype = "Prop";
        else if (f == 2) stype = "Indiv";
        Printf("%-5s  %02ld  ", stype, (long)number);
        if (f != 1) Printf("  ");
        else Printf("%s%s", (Commonprops[number].IsLong != 0) ? "L" : " ",
                            (Commonprops[number].IsAdditive != 0) ? "A" : " ");
        Printf("  %-24s  (%s)\n", name, CurrentLocationText());
    }

    /// <summary>C: <c>make_attribute</c>: <c>void (void)</c></summary>
    internal void MakeAttribute()
    {
        int i; CStr name;
        var beginning_debug_location = GetTokenLocationBeginning();

        if (GlulxMode == 0)
        {
            if (NoAttributes == ((VersionNumber == 3) ? 32 : 48))
            {
                DiscardTokenLocation(beginning_debug_location);
                if (VersionNumber == 3)
                    Error("All 32 attributes already declared (compile as Advanced game to get an extra 16)");
                else
                    Error("All 48 attributes already declared");
                PanicModeErrorRecovery();
                PutTokenBack();
                return;
            }
        }
        else
        {
            if (NoAttributes == NUM_ATTR_BYTES * 8)
            {
                DiscardTokenLocation(beginning_debug_location);
                ErrorFmt(
                    "All %d attributes already declared -- increase NUM_ATTR_BYTES to use more",
                    NUM_ATTR_BYTES * 8);
                PanicModeErrorRecovery();
                PutTokenBack();
                return;
            }
        }

        GetNextToken();
        i = TokenValue; name = TokenText;
        /* We hold onto token_text through the end of this Property directive, which should be okay. */
        if (TokenType != SYMBOL_TT)
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfCurtokenError("new attribute name");
            PanicModeErrorRecovery();
            PutTokenBack();
            return;
        }
        if ((Symbols[i].Flags & UNKNOWN_SFLAG) == 0)
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfSymbolError("new attribute name", TokenText, Typename(Symbols[i].Type), Symbols[i].Line);
            PanicModeErrorRecovery();
            PutTokenBack();
            return;
        }

        DirectiveKeywords.Enabled = TRUE;
        GetNextToken();
        DirectiveKeywords.Enabled = FALSE;

        if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == ALIAS_DK))
        {
            GetNextToken();
            if (!((TokenType == SYMBOL_TT)
                  && (Symbols[TokenValue].Type == ATTRIBUTE_T)))
            {
                DiscardTokenLocation(beginning_debug_location);
                EbfCurtokenError("an existing attribute name after 'alias'");
                PanicModeErrorRecovery();
                PutTokenBack();
                return;
            }
            AssignSymbol(i, Symbols[TokenValue].Value, ATTRIBUTE_T);
            Symbols[TokenValue].Flags |= ALIASED_SFLAG;
            Symbols[i].Flags |= ALIASED_SFLAG;
        }
        else
        {
            AssignSymbol(i, NoAttributes++, ATTRIBUTE_T);
            PutTokenBack();
        }

        if (DebugfileSwitch != 0)
        {
            DebugFilePrintf("<attribute>");
            DebugFilePrintf("<identifier>%s</identifier>", name);
            DebugFilePrintf("<value>%d</value>", Symbols[i].Value);
            WriteDebugLocations(GetTokenLocationEnd(beginning_debug_location));
            DebugFilePrintf("</attribute>");
        }

        TraceS(name, Symbols[i].Value, 0);
        return;
    }

    /// <summary>C: <c>make_property</c>: <c>void (void)</c></summary>
    /// <remarks>
    /// Format:
    ///    Property [long] [additive] name
    ///    Property [long] [additive] name alias oldname
    ///    Property [long] [additive] name defaultvalue
    ///    Property [long] individual name
    /// </remarks>
    internal void MakeProperty()
    {
        int default_value, i;
        int keywords, prevkeywords;
        CStr name;
        int namelen;
        int additive_flag, indiv_flag;
        var beginning_debug_location = GetTokenLocationBeginning();

        /* The next bit is tricky. We want to accept any number of the keywords
           "long", "additive", "individual" before the property name. But we
           also want to accept "Property long" -- that's a legitimate
           property name.
           The solution is to keep track of which keywords we've seen in
           a bitmask, and another for one token previous. That way we
           can back up one token if there's no name visible. */
        keywords = prevkeywords = 0;
        do
        {
            DirectiveKeywords.Enabled = TRUE;
            GetNextToken();
            if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == LONG_DK))
            {
                prevkeywords = keywords;
                keywords |= 1;
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == ADDITIVE_DK))
            {
                prevkeywords = keywords;
                keywords |= 2;
            }
            else if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == INDIVIDUAL_DK))
            {
                prevkeywords = keywords;
                keywords |= 4;
            }
            else
            {
                break;
            }
        } while (true);

        /* Re-parse the name with keywords turned off. (This allows us to
           accept a property name like "table".) */
        PutTokenBack();
        DirectiveKeywords.Enabled = FALSE;
        GetNextToken();

        if (TokenType != SYMBOL_TT && keywords != 0)
        {
            /* This can't be a name. Try putting back the last keyword. */
            keywords = prevkeywords;
            PutTokenBack();
            PutTokenBack();
            GetNextToken();
        }

        additive_flag = indiv_flag = FALSE;
        if ((keywords & 1) != 0)
            ObsoleteWarning("all properties are now automatically 'long'");
        if ((keywords & 2) != 0)
            additive_flag = TRUE;
        if ((keywords & 4) != 0)
            indiv_flag = TRUE;

        i = TokenValue; name = TokenText;
        /* We hold onto token_text through the end of this Property directive, which should be okay. */
        if (TokenType != SYMBOL_TT)
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfCurtokenError("new property name");
            PanicModeErrorRecovery();
            PutTokenBack();
            return;
        }
        if ((Symbols[i].Flags & UNKNOWN_SFLAG) == 0)
        {
            DiscardTokenLocation(beginning_debug_location);
            EbfSymbolError("new property name", TokenText, Typename(Symbols[i].Type), Symbols[i].Line);
            PanicModeErrorRecovery();
            PutTokenBack();
            return;
        }

        if (indiv_flag != 0)
        {
            int this_identifier_number;

            if (additive_flag != 0)
            {
                Error("'individual' incompatible with 'additive'");
                PanicModeErrorRecovery();
                PutTokenBack();
                return;
            }

            this_identifier_number = NoIndividualProperties++;
            AssignSymbol(i, this_identifier_number, INDIVIDUAL_PROPERTY_T);
            if (DebugfileSwitch != 0)
            {
                DebugFilePrintf("<property>");
                DebugFilePrintf("<identifier>%s</identifier>", name);
                DebugFilePrintf("<value>%d</value>", this_identifier_number);
                DebugFilePrintf("</property>");
            }
            TraceS(name, Symbols[i].Value, 2);
            return;
        }

        DirectiveKeywords.Enabled = TRUE;
        GetNextToken();
        DirectiveKeywords.Enabled = FALSE;

        namelen = C.Strlen(name);
        if (namelen > 3 && C.Strcmp(name + (namelen - 3), "_to") == 0)
        {
            /* Direction common properties "n_to", etc are compared in some
               libraries. They have STAR_SFLAG to tell us to skip a warning. */
            Symbols[i].Flags |= STAR_SFLAG;
        }

        /* Now we might have "alias" or a default value (but not both). */

        if ((TokenType == DIR_KEYWORD_TT) && (TokenValue == ALIAS_DK))
        {
            DiscardTokenLocation(beginning_debug_location);
            if (additive_flag != 0)
            {
                Error("'alias' incompatible with 'additive'");
                PanicModeErrorRecovery();
                PutTokenBack();
                return;
            }
            GetNextToken();
            if (!((TokenType == SYMBOL_TT)
                && (Symbols[TokenValue].Type == PROPERTY_T)))
            {
                EbfCurtokenError("an existing property name after 'alias'");
                PanicModeErrorRecovery();
                PutTokenBack();
                return;
            }

            AssignSymbol(i, Symbols[TokenValue].Value, PROPERTY_T);
            TraceS(name, Symbols[i].Value, 1);
            Symbols[TokenValue].Flags |= ALIASED_SFLAG;
            Symbols[i].Flags |= ALIASED_SFLAG;
            return;
        }

        /* We now know we're allocating a new common property. Make sure
           there's room. */
        if (GlulxMode == 0)
        {
            if (NoProperties == ((VersionNumber == 3) ? 32 : 64))
            {
                DiscardTokenLocation(beginning_debug_location);
                /* The maximum listed here includes "name" but not the
                   unused zero value or the two hidden properties (class
                   inheritance and indiv table). */
                if (VersionNumber == 3)
                    Error("All 29 properties already declared (compile as Advanced game to get 32 more)");
                else
                    Error("All 61 properties already declared");
                PanicModeErrorRecovery();
                PutTokenBack();
                return;
            }
        }
        else
        {
            if (NoProperties == INDIV_PROP_START)
            {
                DiscardTokenLocation(beginning_debug_location);
                ErrorFmt(
                    "All %d properties already declared (increase INDIV_PROP_START to get more)",
                    INDIV_PROP_START - 3);
                PanicModeErrorRecovery();
                PutTokenBack();
                return;
            }
        }

        default_value = 0;
        PutTokenBack();

        if (!((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
        {
            var AO = ParseExpression(CONSTANT_CONTEXT);
            default_value = AO.Value;
            if (AO.Marker != 0)
                BackpatchZmachine(AO.Marker, PROP_DEFAULTS_ZA,
                    (NoProperties - 1) * WORDSIZE);
        }

        Commonprops[NoProperties].DefaultValue = default_value;
        Commonprops[NoProperties].IsLong = TRUE;
        Commonprops[NoProperties].IsAdditive = additive_flag;

        AssignSymbol(i, NoProperties++, PROPERTY_T);

        if (DebugfileSwitch != 0)
        {
            DebugFilePrintf("<property>");
            DebugFilePrintf("<identifier>%s</identifier>", name);
            DebugFilePrintf("<value>%d</value>", Symbols[i].Value);
            WriteDebugLocations
                (GetTokenLocationEnd(beginning_debug_location));
            DebugFilePrintf("</property>");
        }

        TraceS(name, Symbols[i].Value, 1);
    }

    // ------------------------------------------------------------------------
    //   Tracing for compiler maintenance
    // ------------------------------------------------------------------------

    /// <summary>C: <c>list_object_tree</c>: <c>void (void)</c></summary>
    internal void ListObjectTree()
    {
        int i;
        Printf("Object tree:\n");
        Printf("obj name                             par nxt chl:\n");
        for (i = 0; i < NoObjects; i++)
        {
            if (GlulxMode == 0)
            {
                int sym = Objectsz[i].Symbol;
                CStr symname = (sym > 0) ? Symbols[sym].Name : "...";
                Printf("%3d %-32s %3d %3d %3d\n",
                    i + 1, symname,
                    Objectsz[i].Parent, Objectsz[i].Next, Objectsz[i].Child);
            }
            else
            {
                int sym = Objectsg[i].Symbol;
                CStr symname = (sym > 0) ? Symbols[sym].Name : "...";
                Printf("%3d %-32s %3d %3d %3d\n",
                    i + 1, symname,
                    Objectsg[i].Parent, Objectsg[i].Next, Objectsg[i].Child);
            }
        }
    }

    // ========================================================================
    //   [1]  The object-maker: builds an object from a specification, viz.:
    //
    //           full_object,
    //           shortname_buffer,
    //           parent_of_this_obj,
    //           current_defn_is_class (flag)
    //           classes_to_inherit_from[], no_classes_to_inherit_from,
    //           individual_prop_table_size (to date  )
    //
    //   For efficiency's sake, the individual properties table has already been
    //   created (as far as possible, i.e., all except for inherited individual
    //   properties); unless the flag is clear, in which case the actual
    //   definition did not specify any individual properties.
    // ========================================================================

    /// <summary>C: <c>static property_inheritance_z</c>: <c>void (void)</c></summary>
    internal void PropertyInheritanceZ()
    {
        /*  Apply the property inheritance rules to full_object, which should
            initially be complete (i.e., this routine takes place after the whole
            Nearby/Object/Class definition has been parsed through).

            On exit, full_object contains the final state of the properties to
            be written.                                                          */

        int i, j, k, kmax, @class, mark,
            prop_number, prop_length, prop_in_current_defn;
        CStr class_prop_block;

        for (@class = 0; @class < NoClassesToInheritFrom; @class++)
        {
            j = 0;
            mark = ClassInfo[ClassesToInheritFrom[@class] - 1].BeginsAt;
            class_prop_block = PropertiesTable + mark;

            while (class_prop_block[j] != 0)
            {
                if (VersionNumber == 3)
                {
                    prop_number = class_prop_block[j] % 32;
                    prop_length = 1 + class_prop_block[j++] / 32;
                }
                else
                {
                    prop_number = class_prop_block[j] % 64;
                    prop_length = 1 + class_prop_block[j++] / 64;
                    if (prop_length > 2)
                        prop_length = class_prop_block[j++] % 64;
                }

                /*  So we now have property number prop_number present in the
                    property block for the class being read: its bytes are

                    class_prop_block[j, ..., j + prop_length - 1]

                    Question now is: is there already a value given in the
                    current definition under this property name?                 */

                prop_in_current_defn = FALSE;

                kmax = FullObject.L;
                if (kmax > 64)
                    Fatalerror("More than 64 property entries in an object");

                for (k = 0; k < kmax; k++)
                    if (FullObject.Pp[k].Num == prop_number)
                    {
                        prop_in_current_defn = TRUE;

                        /*  (Note that the built-in "name" property is additive) */

                        if ((prop_number == 1) || (Commonprops[prop_number].IsAdditive != 0))
                        {
                            /*  The additive case: we accumulate the class
                                property values onto the end of the full_object
                                property                                         */

                            for (i = FullObject.Pp[k].L;
                                 i < FullObject.Pp[k].L + prop_length / 2; i++)
                            {
                                if (i >= 32)
                                {
                                    Error("An additive property has inherited so many values that the list has overflowed the maximum 32 entries");
                                    break;
                                }
                                if ((VersionNumber == 3) && i >= 4)
                                {
                                    Error("An additive property has inherited so many values that the list has overflowed the maximum 4 entries");
                                    break;
                                }
                                INITAOTV(ref FullObject.Pp[k].Ao[i], LONG_CONSTANT_OT, mark + j);
                                j += 2;
                                FullObject.Pp[k].Ao[i].Marker = INHERIT_MV;
                            }
                            FullObject.Pp[k].L += (byte)(prop_length / 2);
                        }
                        else
                            /*  The ordinary case: the full_object property
                                values simply overrides the class definition,
                                so we skip over the values in the class table    */

                            j += prop_length;

                        if (prop_number == 3)
                        {
                            int y, z, class_block_offset;

                            /*  Property 3 holds the address of the table of
                                instance variables, so this is the case where
                                the object already has instance variables in its
                                own table but must inherit some more from the
                                class  */

                            class_block_offset = class_prop_block[j - 2] * 256
                                                 + class_prop_block[j - 1];

                            z = class_block_offset;
                            while ((IndividualsTable[z] != 0) || (IndividualsTable[z + 1] != 0))
                            {
                                int already_present = FALSE, l;
                                for (l = FullObject.Pp[k].Ao[0].Value; l < IM;
                                     l = l + 3 + IndividualsTable[l + 2])
                                    if (IndividualsTable[l] == IndividualsTable[z]
                                        && IndividualsTable[l + 1] == IndividualsTable[z + 1])
                                    {
                                        already_present = TRUE; break;
                                    }
                                if (already_present == FALSE)
                                {
                                    EnsureMemoryListAvailable(IndividualsTableMemlist, IM + 3 + IndividualsTable[z + 2]);
                                    IndividualsTable[IM++] = IndividualsTable[z];
                                    IndividualsTable[IM++] = IndividualsTable[z + 1];
                                    IndividualsTable[IM++] = IndividualsTable[z + 2];
                                    for (y = 0; y < IndividualsTable[z + 2] / 2; y++)
                                    {
                                        IndividualsTable[IM++] = (byte)((z + 3 + y * 2) / 256);
                                        IndividualsTable[IM++] = (byte)((z + 3 + y * 2) % 256);
                                        BackpatchZmachine(INHERIT_INDIV_MV,
                                            INDIVIDUAL_PROP_ZA, IM - 2);
                                    }
                                }
                                z += IndividualsTable[z + 2] + 3;
                            }
                            IndividualsLength = IM;
                        }

                        /*  For efficiency we exit the loop now (this property
                            number has been dealt with)                          */

                        break;
                    }

                if (prop_in_current_defn == 0)
                {
                    /*  The case where the class defined a property which wasn't
                        defined at all in full_object: we copy out the data into
                        a new property added to full_object                      */

                    k = FullObject.L++;
                    if (k >= 64)
                        Fatalerror("More than 64 property entries in an object");
                    FullObject.Pp[k].Num = (byte)prop_number;
                    FullObject.Pp[k].L = (byte)(prop_length / 2);
                    for (i = 0; i < prop_length / 2; i++)
                    {
                        INITAOTV(ref FullObject.Pp[k].Ao[i], LONG_CONSTANT_OT, mark + j);
                        j += 2;
                        FullObject.Pp[k].Ao[i].Marker = INHERIT_MV;
                    }

                    if (prop_number == 3)
                    {
                        int y, z, class_block_offset;

                        /*  Property 3 holds the address of the table of
                            instance variables, so this is the case where
                            the object had no instance variables of its own
                            but must inherit some more from the class  */

                        if (IndividualPropTableSize++ == 0)
                        {
                            FullObject.Pp[k].Num = 3;
                            FullObject.Pp[k].L = 1;
                            INITAOTV(ref FullObject.Pp[k].Ao[0], LONG_CONSTANT_OT, IndividualsLength);
                            FullObject.Pp[k].Ao[0].Marker = INDIVPT_MV;
                            IM = IndividualsLength;
                        }
                        class_block_offset = class_prop_block[j - 2] * 256
                                             + class_prop_block[j - 1];

                        z = class_block_offset;
                        while ((IndividualsTable[z] != 0) || (IndividualsTable[z + 1] != 0))
                        {
                            EnsureMemoryListAvailable(IndividualsTableMemlist, IM + 3 + IndividualsTable[z + 2]);
                            IndividualsTable[IM++] = IndividualsTable[z];
                            IndividualsTable[IM++] = IndividualsTable[z + 1];
                            IndividualsTable[IM++] = IndividualsTable[z + 2];
                            for (y = 0; y < IndividualsTable[z + 2] / 2; y++)
                            {
                                IndividualsTable[IM++] = (byte)((z + 3 + y * 2) / 256);
                                IndividualsTable[IM++] = (byte)((z + 3 + y * 2) % 256);
                                BackpatchZmachine(INHERIT_INDIV_MV,
                                    INDIVIDUAL_PROP_ZA, IM - 2);
                            }
                            z += IndividualsTable[z + 2] + 3;
                        }
                        IndividualsLength = IM;
                    }
                }
            }
        }

        if (IndividualPropTableSize > 0)
        {
            EnsureMemoryListAvailable(IndividualsTableMemlist, IM + 2);

            IndividualsTable[IM++] = 0;
            IndividualsTable[IM++] = 0;
            IndividualsLength += 2;
        }
    }

    /// <summary>C: <c>static property_inheritance_g</c>: <c>void (void)</c></summary>
    internal void PropertyInheritanceG()
    {
        /*  Apply the property inheritance rules to full_object, which should
            initially be complete (i.e., this routine takes place after the whole
            Nearby/Object/Class definition has been parsed through).

            On exit, full_object contains the final state of the properties to
            be written. */

        int i, j, k, @class, num_props,
            prop_number, prop_length, prop_flags, prop_in_current_defn;
        int mark, prop_addr;
        CStr cpb, pe;

        for (@class = 0; @class < NoClassesToInheritFrom; @class++)
        {
            mark = ClassInfo[ClassesToInheritFrom[@class] - 1].BeginsAt;
            cpb = PropertiesTable + mark;
            /* This now points to the compiled property-table for the class.
               We'll have to go through and decompile it. (For our sins.) */
            num_props = (int)ReadInt32(cpb);
            for (j = 0; j < num_props; j++)
            {
                pe = cpb + (4 + j * 10);
                prop_number = (int)ReadInt16(pe);
                pe += 2;
                prop_length = (int)ReadInt16(pe);
                pe += 2;
                prop_addr = (int)ReadInt32(pe);
                pe += 4;
                prop_flags = (int)ReadInt16(pe);
                pe += 2;

                /*  So we now have property number prop_number present in the
                    property block for the class being read. Its bytes are
                    cpb[prop_addr ... prop_addr + prop_length - 1]
                    Question now is: is there already a value given in the
                    current definition under this property name? */

                prop_in_current_defn = FALSE;

                for (k = 0; k < FullObjectG.Numprops; k++)
                {
                    if (FullObjectG.Props[k].Num == prop_number)
                    {
                        prop_in_current_defn = TRUE;
                        break;
                    }
                }

                if (prop_in_current_defn != 0)
                {
                    if ((prop_number == 1)
                        || (prop_number < INDIV_PROP_START
                            && Commonprops[prop_number].IsAdditive != 0))
                    {
                        /*  The additive case: we accumulate the class
                            property values onto the end of the full_object
                            properties. Remember that k is still the index number
                            of the first prop-block matching our property number. */
                        int prevcont;
                        if (FullObjectG.Props[k].Continuation == 0)
                        {
                            FullObjectG.Props[k].Continuation = 1;
                            prevcont = 1;
                        }
                        else
                        {
                            prevcont = FullObjectG.Props[k].Continuation;
                            for (k++; k < FullObjectG.Numprops; k++)
                            {
                                if (FullObjectG.Props[k].Num == prop_number)
                                {
                                    prevcont = FullObjectG.Props[k].Continuation;
                                }
                            }
                        }
                        k = FullObjectG.Numprops++;
                        EnsureMemoryListAvailable(FullObjectG.PropsMemlist, k + 1);
                        FullObjectG.Props[k].Num = prop_number;
                        FullObjectG.Props[k].Flags = 0;
                        FullObjectG.Props[k].Datastart = FullObjectG.Propdatasize;
                        FullObjectG.Props[k].Continuation = prevcont + 1;
                        FullObjectG.Props[k].Datalen = prop_length;

                        EnsureMemoryListAvailable(FullObjectG.PropdataMemlist, FullObjectG.Propdatasize + prop_length);
                        for (i = 0; i < prop_length; i++)
                        {
                            int ppos = FullObjectG.Propdatasize++;
                            INITAOTV(ref FullObjectG.Propdata[ppos], CONSTANT_OT, prop_addr + 4 * i);
                            FullObjectG.Propdata[ppos].Marker = INHERIT_MV;
                        }
                    }
                    else
                    {
                        /*  The ordinary case: the full_object_g property
                            values simply overrides the class definition,
                            so we skip over the values in the class table. */
                    }
                }
                else
                {
                    /*  The case where the class defined a property which wasn't
                        defined at all in full_object_g: we copy out the data into
                        a new property added to full_object_g. */
                    k = FullObjectG.Numprops++;
                    EnsureMemoryListAvailable(FullObjectG.PropsMemlist, k + 1);
                    FullObjectG.Props[k].Num = prop_number;
                    FullObjectG.Props[k].Flags = prop_flags;
                    FullObjectG.Props[k].Datastart = FullObjectG.Propdatasize;
                    FullObjectG.Props[k].Continuation = 0;
                    FullObjectG.Props[k].Datalen = prop_length;

                    EnsureMemoryListAvailable(FullObjectG.PropdataMemlist, FullObjectG.Propdatasize + prop_length);
                    for (i = 0; i < prop_length; i++)
                    {
                        int ppos = FullObjectG.Propdatasize++;
                        INITAOTV(ref FullObjectG.Propdata[ppos], CONSTANT_OT, prop_addr + 4 * i);
                        FullObjectG.Propdata[ppos].Marker = INHERIT_MV;
                    }
                }
            }
        }
    }

    // ------------------------------------------------------------------------
    //   Construction of Z-machine-format property blocks.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static write_properties_between</c>: <c>int (int, int, int)</c></summary>
    internal int WritePropertiesBetween(int mark, int from, int to)
    {
        int j, k, prop_number;

        for (prop_number = to; prop_number >= from; prop_number--)
        {
            for (j = 0; j < FullObject.L; j++)
            {
                if ((FullObject.Pp[j].Num == prop_number)
                    && (FullObject.Pp[j].L != 100))
                {
                    int prop_length = 2 * FullObject.Pp[j].L;
                    EnsureMemoryListAvailable(PropertiesTableMemlist, mark + 2 + prop_length);
                    if (VersionNumber == 3)
                        PropertiesTable[mark++] = (byte)(prop_number + (prop_length - 1) * 32);
                    else
                    {
                        switch (prop_length)
                        {
                            case 1:
                                PropertiesTable[mark++] = (byte)prop_number; break;
                            case 2:
                                PropertiesTable[mark++] = (byte)(prop_number + 0x40); break;
                            default:
                                PropertiesTable[mark++] = (byte)(prop_number + 0x80);
                                PropertiesTable[mark++] = (byte)(prop_length + 0x80); break;
                        }
                    }

                    for (k = 0; k < FullObject.Pp[j].L; k++)
                    {
                        if (k >= 32)
                        {
                            /* We catch this earlier, but we'll check again to avoid overflowing ao[] */
                            Error("Too many values for Z-machine property");
                            break;
                        }
                        if (FullObject.Pp[j].Ao[k].Marker != 0)
                            BackpatchZmachine(FullObject.Pp[j].Ao[k].Marker,
                                PROP_ZA, mark);
                        PropertiesTable[mark++] = (byte)(FullObject.Pp[j].Ao[k].Value / 256);
                        PropertiesTable[mark++] = (byte)(FullObject.Pp[j].Ao[k].Value % 256);
                    }
                }
            }
        }

        EnsureMemoryListAvailable(PropertiesTableMemlist, mark + 1);
        PropertiesTable[mark++] = 0;
        return mark;
    }

    /// <summary>C: <c>static write_property_block_z</c>: <c>int (char *)</c></summary>
    internal int WritePropertyBlockZ(CStr shortname)
    {
        /*  Compile the (now complete) full_object properties into a
            property-table block at "p" in Inform's memory.
            "shortname" is the object's short name, if specified; otherwise
            NULL.

            Return the number of bytes written to the block.                     */

        int mark = PropertiesTableSize, i;

        if (!shortname.IsNull)
        {
            /* The limit of 510 bytes, or 765 Z-characters, is a Z-spec limit. */
            i = TranslateText(510, shortname, STRCTX_OBJNAME);
            if (i < 0)
            {
                Error("Short name of object exceeded 765 Z-characters");
                i = 0;
            }
            EnsureMemoryListAvailable(PropertiesTableMemlist, mark + 1 + i);
            C.Memcpy(PropertiesTable + (mark + 1), TranslatedText, i);
            PropertiesTable[mark] = (byte)(i / 2);
            mark += i + 1;
        }
        if (CurrentDefnIsClass != 0)
        {
            mark = WritePropertiesBetween(mark, 3, 3);
            EnsureMemoryListAvailable(PropertiesTableMemlist, mark + 6);
            for (i = 0; i < 6; i++)
                PropertiesTable[mark++] = FullObject.Atts[i];
            EnsureMemoryListAvailable(ClassInfoMemlist, NoClasses + 1);
            ClassInfo[NoClasses++].BeginsAt = mark;
        }

        mark = WritePropertiesBetween(mark, 1, (VersionNumber == 3) ? 31 : 63);

        i = mark - PropertiesTableSize;
        PropertiesTableSize = mark;

        return i;
    }

    /// <summary>C: <c>static gpropsort</c>: <c>int (void *, void *)</c></summary>
    internal static int Gpropsort(Propg prop1, Propg prop2)
    {
        if (prop2.Num == -1)
            return -1;
        if (prop1.Num == -1)
            return 1;
        if (prop1.Num < prop2.Num)
            return -1;
        if (prop1.Num > prop2.Num)
            return 1;

        return prop1.Continuation - prop2.Continuation;
    }

    /// <summary>C: <c>static write_property_block_g</c>: <c>int32 (void)</c></summary>
    internal int WritePropertyBlockG()
    {
        /*  Compile the (now complete) full_object properties into a
            property-table block at "p" in Inform's memory.
            Return the number of bytes written to the block.
            In Glulx, the shortname property isn't used here; it's already
            been compiled into an ordinary string. */

        int i;
        int ix, jx, kx, totalprops;
        int mark = PropertiesTableSize;
        int datamark;

        if (CurrentDefnIsClass != 0)
        {
            EnsureMemoryListAvailable(PropertiesTableMemlist, mark + NUM_ATTR_BYTES);
            for (i = 0; i < NUM_ATTR_BYTES; i++)
                PropertiesTable[mark++] = FullObjectG.Atts[i];
            EnsureMemoryListAvailable(ClassInfoMemlist, NoClasses + 1);
            ClassInfo[NoClasses++].BeginsAt = mark;
        }

        /* qsort(full_object_g.props, full_object_g.numprops, sizeof(propg), gpropsort),
           as the reference platform's C library sorts. */
        if (FullObjectG.Numprops > 0)
        {
            var sorting = new Propg[FullObjectG.Numprops];
            Array.Copy(FullObjectG.Props, sorting, FullObjectG.Numprops);
            Quiddity.Foundation.QSort.Sort(sorting, Gpropsort);
            Array.Copy(sorting, FullObjectG.Props, FullObjectG.Numprops);
        }

        FullObjectG.Finalpropaddr = mark;

        totalprops = 0;

        for (ix = 0; ix < FullObjectG.Numprops; ix = jx)
        {
            int propnum = FullObjectG.Props[ix].Num;
            if (propnum == -1)
                break;
            for (jx = ix;
                 jx < FullObjectG.Numprops && FullObjectG.Props[jx].Num == propnum;
                 jx++) { }
            totalprops++;
        }

        /* Write out the number of properties in this table. */
        EnsureMemoryListAvailable(PropertiesTableMemlist, mark + 4);
        WriteInt32(PropertiesTable + mark, totalprops);
        mark += 4;

        datamark = mark + 10 * totalprops;

        for (ix = 0; ix < FullObjectG.Numprops; ix = jx)
        {
            int propnum = FullObjectG.Props[ix].Num;
            int flags = FullObjectG.Props[ix].Flags;
            int totallen = 0;
            int datamarkstart = datamark;
            if (propnum == -1)
                break;
            for (jx = ix;
                 jx < FullObjectG.Numprops && FullObjectG.Props[jx].Num == propnum;
                 jx++)
            {
                int datastart = FullObjectG.Props[jx].Datastart;
                EnsureMemoryListAvailable(PropertiesTableMemlist, datamark + 4 * FullObjectG.Props[jx].Datalen);
                for (kx = 0; kx < FullObjectG.Props[jx].Datalen; kx++)
                {
                    int val = FullObjectG.Propdata[datastart + kx].Value;
                    WriteInt32(PropertiesTable + datamark, val);
                    if (FullObjectG.Propdata[datastart + kx].Marker != 0)
                        BackpatchZmachine(FullObjectG.Propdata[datastart + kx].Marker,
                                          PROP_ZA, datamark);
                    totallen++;
                    datamark += 4;
                }
            }
            EnsureMemoryListAvailable(PropertiesTableMemlist, mark + 10);
            WriteInt16(PropertiesTable + mark, propnum);
            mark += 2;
            WriteInt16(PropertiesTable + mark, totallen);
            mark += 2;
            WriteInt32(PropertiesTable + mark, datamarkstart);
            mark += 4;
            WriteInt16(PropertiesTable + mark, flags);
            mark += 2;
        }

        mark = datamark;

        i = mark - PropertiesTableSize;
        PropertiesTableSize = mark;
        return i;
    }

    // ------------------------------------------------------------------------
    //   The final stage in Nearby/Object/Class definition processing.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static manufacture_object_z</c>: <c>void (void)</c></summary>
    internal void ManufactureObjectZ()
    {
        int i, j;

        SegmentMarkers.Enabled = FALSE;
        Directives.Enabled = TRUE;

        EnsureMemoryListAvailable(ObjectszMemlist, NoObjects + 1);

        Objectsz[NoObjects].Symbol = FullObject.Symbol;

        PropertyInheritanceZ();

        Objectsz[NoObjects].Parent = ParentOfThisObj;
        Objectsz[NoObjects].Next = 0;
        Objectsz[NoObjects].Child = 0;

        if ((ParentOfThisObj > 0) && (ParentOfThisObj != 0x7fff))
        {
            i = Objectsz[ParentOfThisObj - 1].Child;
            if (i == 0)
                Objectsz[ParentOfThisObj - 1].Child = NoObjects + 1;
            else
            {
                while (Objectsz[i - 1].Next != 0) i = Objectsz[i - 1].Next;
                Objectsz[i - 1].Next = NoObjects + 1;
            }
        }

        /*  The properties table consists simply of a sequence of property
            blocks, one for each object in order of definition, exactly as
            it will appear in the final Z-machine.                           */

        j = WritePropertyBlockZ(ShortnameBuffer);

        Objectsz[NoObjects].Propsize = j;

        if (CurrentDefnIsClass != 0)
            for (i = 0; i < 6; i++) Objectsz[NoObjects].Atts[i] = 0;
        else
            for (i = 0; i < 6; i++)
                Objectsz[NoObjects].Atts[i] = FullObject.Atts[i];

        NoObjects++;

        if (VersionNumber == 3 && NoObjects == 256)
        {
            /* Only complain once, when no_objects reaches 256. */
            Error("Version 3 cannot have more than 255 objects");
        }
    }

    /// <summary>C: <c>static manufacture_object_g</c>: <c>void (void)</c></summary>
    internal void ManufactureObjectG()
    {
        int i, j;

        SegmentMarkers.Enabled = FALSE;
        Directives.Enabled = TRUE;

        EnsureMemoryListAvailable(ObjectsgMemlist, NoObjects + 1);
        EnsureMemoryListAvailable(ObjectattsMemlist, NoObjects + 1);

        Objectsg[NoObjects].Symbol = FullObjectG.Symbol;

        PropertyInheritanceG();

        Objectsg[NoObjects].Parent = ParentOfThisObj;
        Objectsg[NoObjects].Next = 0;
        Objectsg[NoObjects].Child = 0;

        if ((ParentOfThisObj > 0) && (ParentOfThisObj != 0x7fffffff))
        {
            i = Objectsg[ParentOfThisObj - 1].Child;
            if (i == 0)
                Objectsg[ParentOfThisObj - 1].Child = NoObjects + 1;
            else
            {
                while (Objectsg[i - 1].Next != 0) i = Objectsg[i - 1].Next;
                Objectsg[i - 1].Next = NoObjects + 1;
            }
        }

        Objectsg[NoObjects].Shortname = CompileString(ShortnameBuffer,
            STRCTX_OBJNAME);

        /*  The properties table consists simply of a sequence of property
            blocks, one for each object in order of definition, exactly as
            it will appear in the final machine image.                      */

        j = WritePropertyBlockG();

        Objectsg[NoObjects].Propaddr = FullObjectG.Finalpropaddr;

        Objectsg[NoObjects].Propsize = j;

        if (CurrentDefnIsClass != 0)
            for (i = 0; i < NUM_ATTR_BYTES; i++)
                Objectatts[NoObjects * NUM_ATTR_BYTES + i] = 0;
        else
            for (i = 0; i < NUM_ATTR_BYTES; i++)
                Objectatts[NoObjects * NUM_ATTR_BYTES + i] = FullObjectG.Atts[i];

        NoObjects++;
    }

    // ========================================================================
    //   [2]  The Object/Nearby/Class directives parser: translating the syntax
    //        into object specifications and then triggering off the above.
    // ========================================================================
    //   Properties ("with" or "private") segment.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static ensure_defined_this_segment</c>: <c>void (int)</c></summary>
    internal void EnsureDefinedThisSegment(int newsize)
    {
        int oldsize = (int)DefinedThisSegmentSize;
        DefinedThisSegmentSize = newsize;
        int[]? d = DefinedThisSegment;
        MyRecalloc(ref d, Sizeof.@int, oldsize,
            (int)DefinedThisSegmentSize, "defined this segment table");
        DefinedThisSegment = d!;
    }

    /// <summary>
    /// The embedded routine name for a property's value in square brackets
    /// (<c>Class::prop</c> or <c>object.prop</c>), written to <c>embedded_function_name</c>.
    /// </summary>
    private CStr MakeEmbeddedFunctionName(int property_name_symbol)
    {
        CStr prefix, sep, sym;
        sym = Symbols[property_name_symbol].Name;
        if (CurrentDefnIsClass != 0)
        {
            prefix = Symbols[CurrentClassnameSymbol].Name;
            sep = "::";
        }
        else
        {
            prefix = ByteMemlistData(CurrentObjectName);
            sep = ".";
        }
        EnsureMemoryListAvailable(EmbeddedFunctionName, C.Strlen(prefix) + C.Strlen(sep) + C.Strlen(sym) + 1);
        C.Sprintf(ByteMemlistData(EmbeddedFunctionName), "%s%s%s", prefix, sep, sym);
        return ByteMemlistData(EmbeddedFunctionName);
    }

    /// <summary>C: <c>static properties_segment_z</c>: <c>void (int)</c></summary>
    internal void PropertiesSegmentZ(int this_segment)
    {
        /*  Parse through the "with" part of an object/class definition:

            <prop-1> <values...>, <prop-2> <values...>, ..., <prop-n> <values...>

            This routine also handles "private", with this_segment being equal
            to the token value for the introductory word ("private" or "with").  */

        int i, property_name_symbol, property_number = 0, next_prop = 0, length,
              individual_property, this_identifier_number;

        do
        {
            GetNextTokenWithDirectives();
            if ((TokenType == SEGMENT_MARKER_TT)
                || (TokenType == EOF_TT)
                || ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
            {
                PutTokenBack(); return;
            }

            if (TokenType != SYMBOL_TT)
            {
                EbfCurtokenError("property name");
                return;
            }

            individual_property = (Symbols[TokenValue].Type != PROPERTY_T) ? 1 : 0;

            if (individual_property != 0)
            {
                if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0)
                {
                    this_identifier_number = NoIndividualProperties++;
                    AssignSymbol(TokenValue, this_identifier_number,
                        INDIVIDUAL_PROPERTY_T);

                    if (DebugfileSwitch != 0)
                    {
                        DebugFilePrintf("<property>");
                        DebugFilePrintf
                            ("<identifier>%s</identifier>", TokenText);
                        DebugFilePrintf
                            ("<value>%d</value>", this_identifier_number);
                        DebugFilePrintf("</property>");
                    }

                    TraceS(TokenText, Symbols[TokenValue].Value, 2);
                }
                else
                {
                    if (Symbols[TokenValue].Type == INDIVIDUAL_PROPERTY_T)
                        this_identifier_number = Symbols[TokenValue].Value;
                    else
                    {
                        EbfSymbolError("property name", TokenText, Typename(Symbols[TokenValue].Type), Symbols[TokenValue].Line);
                        return;
                    }
                }

                if (DefTS >= DefinedThisSegmentSize)
                    EnsureDefinedThisSegment(DefTS * 2);
                DefinedThisSegment[DefTS++] = TokenValue;

                if (IndividualPropTableSize++ == 0)
                {
                    int k = FullObject.L++;
                    if (k >= 64)
                        Fatalerror("More than 64 property entries in an object");
                    FullObject.Pp[k].Num = 3;
                    FullObject.Pp[k].L = 1;
                    INITAOTV(ref FullObject.Pp[k].Ao[0], LONG_CONSTANT_OT, IndividualsLength);
                    FullObject.Pp[k].Ao[0].Marker = INDIVPT_MV;

                    IM = IndividualsLength;
                }
                EnsureMemoryListAvailable(IndividualsTableMemlist, IM + 3);
                IndividualsTable[IM] = (byte)(this_identifier_number / 256);
                if (this_segment == PRIVATE_SEGMENT)
                    IndividualsTable[IM] |= 0x80;
                IndividualsTable[IM + 1] = (byte)(this_identifier_number % 256);
                IndividualsTable[IM + 2] = 0;
            }
            else
            {
                if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0)
                {
                    ErrorNamed("No such property name as", TokenText);
                    return;
                }
                if (this_segment == PRIVATE_SEGMENT)
                    ErrorNamed("Property should be declared in 'with', not 'private':", TokenText);
                if (DefTS >= DefinedThisSegmentSize)
                    EnsureDefinedThisSegment(DefTS * 2);
                DefinedThisSegment[DefTS++] = TokenValue;
                property_number = Symbols[TokenValue].Value;

                next_prop = FullObject.L++;
                if (next_prop >= 64)
                    Fatalerror("More than 64 property entries in an object");
                FullObject.Pp[next_prop].Num = (byte)property_number;
            }

            for (i = 0; i < (DefTS - 1); i++)
                if (DefinedThisSegment[i] == TokenValue)
                {
                    ErrorNamed("Property given twice in the same declaration:",
                        Symbols[TokenValue].Name);
                }
                else
                    if (Symbols[DefinedThisSegment[i]].Value == Symbols[TokenValue].Value)
                    {
                        ErrorFmt(
                            "Property given twice in the same declaration, because the names \"%s\" and \"%s\" actually refer to the same property",
                            Symbols[DefinedThisSegment[i]].Name,
                            Symbols[TokenValue].Name);
                    }

            property_name_symbol = TokenValue;
            Symbols[TokenValue].Flags |= USED_SFLAG;

            length = 0;
            do
            {
                AssemblyOperand AO = default;
                GetNextTokenWithDirectives();
                if ((TokenType == EOF_TT)
                    || ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                    || ((TokenType == SEP_TT) && (TokenValue == COMMA_SEP)))
                    break;

                if (TokenType == SEGMENT_MARKER_TT) { PutTokenBack(); break; }

                if ((individual_property == 0) && (property_number == 1)
                    && ((TokenType != SQ_TT) || (C.Strlen(TokenText) < 2))
                    && (TokenType != DQ_TT)
                    )
                    Warning("'name' property should only contain dictionary words");

                if ((TokenType == SEP_TT) && (TokenValue == OPEN_SQUARE_SEP))
                {
                    var embedded_name = MakeEmbeddedFunctionName(property_name_symbol);

                    /* parse_routine() releases lexer text! */
                    AO.Value = ParseRoutine(CStr.Null, TRUE, embedded_name, FALSE, -1);
                    AO.Type = LONG_CONSTANT_OT;
                    AO.Marker = IROUTINE_MV;

                    Directives.Enabled = FALSE;
                    SegmentMarkers.Enabled = TRUE;

                    Statements.Enabled = FALSE;
                    MiscKeywords.Enabled = FALSE;
                    LocalVariables.Enabled = FALSE;
                    SystemFunctions.Enabled = FALSE;
                    Conditions.Enabled = FALSE;
                }
                else

                    /*  A special rule applies to values in double-quotes of the
                        built-in property "name", which always has number 1: such
                        property values are dictionary entries and not static
                        strings                                                      */

                    if ((individual_property == 0) &&
                        (property_number == 1) && (TokenType == DQ_TT))
                    {
                        AO.Value = DictionaryAdd(TokenText, NOUN_DFLAG, 0, 0);
                        AO.Type = LONG_CONSTANT_OT;
                        AO.Marker = DWORD_MV;
                    }
                    else
                    {
                        if (length != 0)
                        {
                            if ((TokenType == SYMBOL_TT)
                                && (Symbols[TokenValue].Type == PROPERTY_T))
                            {
                                /*  This is not necessarily an error: it's possible
                                    to imagine a property whose value is a list
                                    of other properties to look up, but far more
                                    likely that a comma has been omitted in between
                                    two property blocks                              */

                                WarningNamed(
                       "Missing ','? Property data seems to contain the property name",
                                    TokenText);
                            }
                        }

                        /*  An ordinary value, then:                                 */

                        PutTokenBack();
                        AO = ParseExpression(ARRAY_CONTEXT);
                    }

                /* length is in bytes here, but we report the limit in words. */

                if (length == 64)
                {
                    ErrorNamed("Limit (of 32 values) exceeded for property",
                        Symbols[property_name_symbol].Name);
                    break;
                }

                if ((VersionNumber == 3) && (individual_property == 0) && length == 8)
                {
                    ErrorNamed("Limit (of 4 values) exceeded for property",
                        Symbols[property_name_symbol].Name);
                    break;
                }

                if (individual_property != 0)
                {
                    if (AO.Marker != 0)
                        BackpatchZmachine(AO.Marker, INDIVIDUAL_PROP_ZA,
                            IM + 3 + length);
                    EnsureMemoryListAvailable(IndividualsTableMemlist, IM + 3 + length + 2);
                    IndividualsTable[IM + 3 + length++] = (byte)(AO.Value / 256);
                    IndividualsTable[IM + 3 + length++] = (byte)(AO.Value % 256);
                }
                else
                {
                    FullObject.Pp[next_prop].Ao[length / 2] = AO;
                    length = length + 2;
                }

            } while (true);

            /*  People rarely do, but it is legal to declare a property without
                a value at all:

                    with  name "fish", number, time_left;

                in which case the properties "number" and "time_left" are
                created as in effect variables and initialised to zero.          */

            if (length == 0)
            {
                if (individual_property != 0)
                {
                    EnsureMemoryListAvailable(IndividualsTableMemlist, IM + 3 + length + 2);
                    IndividualsTable[IM + 3 + length++] = 0;
                    IndividualsTable[IM + 3 + length++] = 0;
                }
                else
                {
                    INITAOTV(ref FullObject.Pp[next_prop].Ao[0], LONG_CONSTANT_OT, 0);
                    length = 2;
                }
            }

            if (individual_property != 0)
            {
                EnsureMemoryListAvailable(IndividualsTableMemlist, IndividualsLength + length + 3);
                IndividualsTable[IM + 2] = (byte)length;
                IndividualsLength += length + 3;
                IM = IndividualsLength;
            }
            else
                FullObject.Pp[next_prop].L = (byte)(length / 2);

            if ((TokenType == EOF_TT)
                || ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
            {
                PutTokenBack(); return;
            }

        } while (true);
    }

    /// <summary>C: <c>static properties_segment_g</c>: <c>void (int)</c></summary>
    internal void PropertiesSegmentG(int this_segment)
    {
        /*  Parse through the "with" part of an object/class definition:

            <prop-1> <values...>, <prop-2> <values...>, ..., <prop-n> <values...>

            This routine also handles "private", with this_segment being equal
            to the token value for the introductory word ("private" or "with").  */

        int i, next_prop,
              individual_property, this_identifier_number;
        int property_name_symbol, property_number, length;

        do
        {
            GetNextTokenWithDirectives();
            if ((TokenType == SEGMENT_MARKER_TT)
                || (TokenType == EOF_TT)
                || ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
            {
                PutTokenBack(); return;
            }

            if (TokenType != SYMBOL_TT)
            {
                EbfCurtokenError("property name");
                return;
            }

            individual_property = (Symbols[TokenValue].Type != PROPERTY_T) ? 1 : 0;

            if (individual_property != 0)
            {
                if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0)
                {
                    this_identifier_number = NoIndividualProperties++;
                    AssignSymbol(TokenValue, this_identifier_number,
                        INDIVIDUAL_PROPERTY_T);

                    if (DebugfileSwitch != 0)
                    {
                        DebugFilePrintf("<property>");
                        DebugFilePrintf
                            ("<identifier>%s</identifier>", TokenText);
                        DebugFilePrintf
                            ("<value>%d</value>", this_identifier_number);
                        DebugFilePrintf("</property>");
                    }

                    TraceS(TokenText, Symbols[TokenValue].Value, 2);
                }
                else
                {
                    if (Symbols[TokenValue].Type == INDIVIDUAL_PROPERTY_T)
                        this_identifier_number = Symbols[TokenValue].Value;
                    else
                    {
                        EbfSymbolError("property name", TokenText, Typename(Symbols[TokenValue].Type), Symbols[TokenValue].Line);
                        return;
                    }
                }

                if (DefTS >= DefinedThisSegmentSize)
                    EnsureDefinedThisSegment(DefTS * 2);
                DefinedThisSegment[DefTS++] = TokenValue;
                property_number = Symbols[TokenValue].Value;

                next_prop = FullObjectG.Numprops++;
                EnsureMemoryListAvailable(FullObjectG.PropsMemlist, next_prop + 1);
                FullObjectG.Props[next_prop].Num = property_number;
                FullObjectG.Props[next_prop].Flags =
                  (this_segment == PRIVATE_SEGMENT) ? 1 : 0;
                FullObjectG.Props[next_prop].Datastart = FullObjectG.Propdatasize;
                FullObjectG.Props[next_prop].Continuation = 0;
                FullObjectG.Props[next_prop].Datalen = 0;
            }
            else
            {
                if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0)
                {
                    ErrorNamed("No such property name as", TokenText);
                    return;
                }
                if (this_segment == PRIVATE_SEGMENT)
                    ErrorNamed("Property should be declared in 'with', not 'private':", TokenText);

                if (DefTS >= DefinedThisSegmentSize)
                    EnsureDefinedThisSegment(DefTS * 2);
                DefinedThisSegment[DefTS++] = TokenValue;
                property_number = Symbols[TokenValue].Value;

                next_prop = FullObjectG.Numprops++;
                EnsureMemoryListAvailable(FullObjectG.PropsMemlist, next_prop + 1);
                FullObjectG.Props[next_prop].Num = property_number;
                FullObjectG.Props[next_prop].Flags = 0;
                FullObjectG.Props[next_prop].Datastart = FullObjectG.Propdatasize;
                FullObjectG.Props[next_prop].Continuation = 0;
                FullObjectG.Props[next_prop].Datalen = 0;
            }

            for (i = 0; i < (DefTS - 1); i++)
                if (DefinedThisSegment[i] == TokenValue)
                {
                    ErrorNamed("Property given twice in the same declaration:",
                        Symbols[TokenValue].Name);
                }
                else
                    if (Symbols[DefinedThisSegment[i]].Value == Symbols[TokenValue].Value)
                    {
                        ErrorFmt(
                            "Property given twice in the same declaration, because the names \"%s\" and \"%s\" actually refer to the same property",
                            Symbols[DefinedThisSegment[i]].Name,
                            Symbols[TokenValue].Name);
                    }

            property_name_symbol = TokenValue;
            Symbols[TokenValue].Flags |= USED_SFLAG;

            length = 0;
            do
            {
                AssemblyOperand AO = default;
                GetNextTokenWithDirectives();
                if ((TokenType == EOF_TT)
                    || ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
                    || ((TokenType == SEP_TT) && (TokenValue == COMMA_SEP)))
                    break;

                if (TokenType == SEGMENT_MARKER_TT) { PutTokenBack(); break; }

                if ((individual_property == 0) && (property_number == 1)
                    && ((TokenType != SQ_TT) || (C.Strlen(TokenText) < 2))
                    && (TokenType != DQ_TT)
                    )
                    Warning("'name' property should only contain dictionary words");

                if ((TokenType == SEP_TT) && (TokenValue == OPEN_SQUARE_SEP))
                {
                    var embedded_name = MakeEmbeddedFunctionName(property_name_symbol);

                    INITAOT(ref AO, CONSTANT_OT);
                    /* parse_routine() releases lexer text! */
                    AO.Value = ParseRoutine(CStr.Null, TRUE, embedded_name, FALSE, -1);
                    AO.Marker = IROUTINE_MV;

                    Directives.Enabled = FALSE;
                    SegmentMarkers.Enabled = TRUE;

                    Statements.Enabled = FALSE;
                    MiscKeywords.Enabled = FALSE;
                    LocalVariables.Enabled = FALSE;
                    SystemFunctions.Enabled = FALSE;
                    Conditions.Enabled = FALSE;
                }
                else

                    /*  A special rule applies to values in double-quotes of the
                        built-in property "name", which always has number 1: such
                        property values are dictionary entries and not static
                        strings                                                      */

                    if ((individual_property == 0) &&
                        (property_number == 1) && (TokenType == DQ_TT))
                    {
                        AO.Value = DictionaryAdd(TokenText, NOUN_DFLAG, 0, 0);
                        AO.Type = CONSTANT_OT;
                        AO.Marker = DWORD_MV;
                    }
                    else
                    {
                        if (length != 0)
                        {
                            if ((TokenType == SYMBOL_TT)
                                && (Symbols[TokenValue].Type == PROPERTY_T))
                            {
                                /*  This is not necessarily an error: it's possible
                                    to imagine a property whose value is a list
                                    of other properties to look up, but far more
                                    likely that a comma has been omitted in between
                                    two property blocks                              */

                                WarningNamed(
                       "Missing ','? Property data seems to contain the property name",
                                    TokenText);
                            }
                        }

                        /*  An ordinary value, then:                                 */

                        PutTokenBack();
                        AO = ParseExpression(ARRAY_CONTEXT);
                    }

                if (length == 32768) /* VENEER_CONSTRAINT_ON_PROP_TABLE_SIZE? */
                {
                    ErrorNamed("Limit (of 32768 values) exceeded for property",
                        Symbols[property_name_symbol].Name);
                    break;
                }

                EnsureMemoryListAvailable(FullObjectG.PropdataMemlist, FullObjectG.Propdatasize + 1);

                FullObjectG.Propdata[FullObjectG.Propdatasize++] = AO;
                length += 1;

            } while (true);

            /*  People rarely do, but it is legal to declare a property without
                a value at all:

                    with  name "fish", number, time_left;

                in which case the properties "number" and "time_left" are
                created as in effect variables and initialised to zero.          */

            if (length == 0)
            {
                AssemblyOperand AO = default;
                INITAOTV(ref AO, CONSTANT_OT, 0);
                EnsureMemoryListAvailable(FullObjectG.PropdataMemlist, FullObjectG.Propdatasize + 1);
                FullObjectG.Propdata[FullObjectG.Propdatasize++] = AO;
                length += 1;
            }

            FullObjectG.Props[next_prop].Datalen = length;

            if ((TokenType == EOF_TT)
                || ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
            {
                PutTokenBack(); return;
            }

        } while (true);
    }

    /// <summary>C: <c>static properties_segment</c>: <c>void (int)</c></summary>
    internal void PropertiesSegment(int this_segment)
    {
        if (GlulxMode == 0)
            PropertiesSegmentZ(this_segment);
        else
            PropertiesSegmentG(this_segment);
    }

    // ------------------------------------------------------------------------
    //   Attributes ("has") segment.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static attributes_segment</c>: <c>void (void)</c></summary>
    internal void AttributesSegment()
    {
        /*  Parse through the "has" part of an object/class definition:

            [~]<attribute-1> [~]<attribute-2> ... [~]<attribute-n>               */

        int attribute_number, truth_state, bitmask;
        byte[] attrbytes; int attrbyte;
        do
        {
            truth_state = TRUE;

        ParseAttrN:

            GetNextTokenWithDirectives();
            if ((TokenType == SEGMENT_MARKER_TT)
                || (TokenType == EOF_TT)
                || ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
            {
                if (truth_state == 0)
                    EbfCurtokenError("attribute name after '~'");
                PutTokenBack(); return;
            }
            if ((TokenType == SEP_TT) && (TokenValue == COMMA_SEP)) return;

            if ((TokenType == SEP_TT) && (TokenValue == ARTNOT_SEP))
            {
                truth_state = (truth_state == 0) ? 1 : 0; goto ParseAttrN;
            }

            if ((TokenType != SYMBOL_TT)
                || (Symbols[TokenValue].Type != ATTRIBUTE_T))
            {
                EbfCurtokenError("name of an already-declared attribute");
                return;
            }

            attribute_number = Symbols[TokenValue].Value;
            Symbols[TokenValue].Flags |= USED_SFLAG;

            if (GlulxMode == 0)
            {
                bitmask = 1 << (7 - attribute_number % 8);
                attrbytes = FullObject.Atts; attrbyte = attribute_number / 8;
            }
            else
            {
                /* In Glulx, my prejudices rule, and therefore bits are numbered
                   from least to most significant. This is the opposite of the
                   way the Z-machine works. */
                bitmask = 1 << (attribute_number % 8);
                attrbytes = FullObjectG.Atts; attrbyte = attribute_number / 8;
            }

            if (truth_state != 0)
                attrbytes[attrbyte] |= (byte)bitmask;     /* Set attribute bit */
            else
                attrbytes[attrbyte] &= (byte)~bitmask;    /* Clear attribute bit */

        } while (true);
    }

    // ------------------------------------------------------------------------
    //   Classes ("class") segment.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static add_class_to_inheritance_list</c>: <c>void (int)</c></summary>
    internal void AddClassToInheritanceList(int class_number)
    {
        int i;

        /*  The class number is actually the class's object number, which needs
            to be translated into its actual class number:                       */

        for (i = 0; i < NoClasses; i++)
            if (class_number == ClassInfo[i].ObjectNumber)
            {
                class_number = i + 1;
                break;
            }

        /*  Remember the inheritance list so that property inheritance can
            be sorted out later on, when the definition has been finished:       */

        EnsureMemoryListAvailable(ClassesToInheritFromMemlist, NoClassesToInheritFrom + 1);

        ClassesToInheritFrom[NoClassesToInheritFrom++] = class_number;

        /*  Inheriting attributes from the class at once:                        */

        if (GlulxMode == 0)
        {
            for (i = 0; i < 6; i++)
                FullObject.Atts[i]
                    |= PropertiesTable[ClassInfo[class_number - 1].BeginsAt - 6 + i];
        }
        else
        {
            for (i = 0; i < NUM_ATTR_BYTES; i++)
                FullObjectG.Atts[i]
                    |= PropertiesTable[ClassInfo[class_number - 1].BeginsAt
                        - NUM_ATTR_BYTES + i];
        }
    }

    /// <summary>C: <c>static classes_segment</c>: <c>void (void)</c></summary>
    internal void ClassesSegment()
    {
        /*  Parse through the "class" part of an object/class definition:

            <class-1> ... <class-n>                                              */

        do
        {
            GetNextTokenWithDirectives();
            if ((TokenType == SEGMENT_MARKER_TT)
                || (TokenType == EOF_TT)
                || ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
            {
                PutTokenBack(); return;
            }
            if ((TokenType == SEP_TT) && (TokenValue == COMMA_SEP)) return;

            if ((TokenType != SYMBOL_TT)
                || (Symbols[TokenValue].Type != CLASS_T))
            {
                EbfCurtokenError("name of an already-declared class");
                return;
            }
            if (CurrentDefnIsClass != 0 && TokenValue == CurrentClassnameSymbol)
            {
                Error("A class cannot inherit from itself");
                return;
            }

            Symbols[TokenValue].Flags |= USED_SFLAG;
            AddClassToInheritanceList(Symbols[TokenValue].Value);
        } while (true);
    }

    // ------------------------------------------------------------------------
    //   Parse the body of a Nearby/Object/Class definition.
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static parse_body_of_definition</c>: <c>void (void)</c></summary>
    internal void ParseBodyOfDefinition()
    {
        int commas_in_row;

        DefTS = 0;

        do
        {
            commas_in_row = -1;
            do
            {
                GetNextTokenWithDirectives(); commas_in_row++;
            } while ((TokenType == SEP_TT) && (TokenValue == COMMA_SEP));

            if (commas_in_row > 1)
                Error("Two commas ',' in a row in object/class definition");

            if ((TokenType == EOF_TT)
                || ((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP)))
            {
                if (commas_in_row > 0)
                    Error("Object/class definition finishes with ','");
                if (TokenType == EOF_TT)
                    Error("Object/class definition incomplete (no ';') at end of file");
                break;
            }

            if (TokenType != SEGMENT_MARKER_TT)
            {
                ErrorNamed("Expected 'with', 'has' or 'class' in object/class definition but found", TokenText);
                break;
            }
            else
                switch (TokenValue)
                {
                    case WITH_SEGMENT:
                        PropertiesSegment(WITH_SEGMENT);
                        break;
                    case PRIVATE_SEGMENT:
                        PropertiesSegment(PRIVATE_SEGMENT);
                        break;
                    case HAS_SEGMENT:
                        AttributesSegment();
                        break;
                    case CLASS_SEGMENT:
                        ClassesSegment();
                        break;
                }

        } while (true);
    }

    // ------------------------------------------------------------------------
    //   Class directives:
    //
    //        Class <name>  <body of definition>
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static initialise_full_object</c>: <c>void (void)</c></summary>
    internal void InitialiseFullObject()
    {
        int i;
        if (GlulxMode == 0)
        {
            FullObject.Symbol = 0;
            FullObject.L = 0;
            FullObject.Atts[0] = 0;
            FullObject.Atts[1] = 0;
            FullObject.Atts[2] = 0;
            FullObject.Atts[3] = 0;
            FullObject.Atts[4] = 0;
            FullObject.Atts[5] = 0;
        }
        else
        {
            FullObjectG.Symbol = 0;
            FullObjectG.Numprops = 0;
            FullObjectG.Propdatasize = 0;
            for (i = 0; i < NUM_ATTR_BYTES; i++)
                FullObjectG.Atts[i] = 0;
        }
    }

    /// <summary>C: <c>make_class</c>: <c>void (char *)</c></summary>
    internal void MakeClass(CStr metaclass_name)
    {
        int n, duplicates_to_make = 0, class_number = NoObjects + 1,
            metaclass_flag = metaclass_name.IsNull ? 0 : 1;
        var beginning_debug_location = GetTokenLocationBeginning();

        CurrentDefnIsClass = TRUE; NoClassesToInheritFrom = 0;
        IndividualPropTableSize = 0;

        EnsureMemoryListAvailable(ClassInfoMemlist, NoClasses + 1);

        if (NoClasses == VENEER_CONSTRAINT_ON_CLASSES)
            Fatalerror("Inform's maximum possible number of classes (whatever amount of memory is allocated) has been reached. If this causes serious inconvenience, please contact the maintainers.");

        Directives.Enabled = FALSE;

        if (metaclass_flag != 0)
        {
            TokenText = metaclass_name;
            int created = 0;
            TokenValue = SymbolIndex(TokenText, -1, ref created);
            TokenType = SYMBOL_TT;
        }
        else
        {
            GetNextToken();
            if (TokenType != SYMBOL_TT)
            {
                DiscardTokenLocation(beginning_debug_location);
                EbfCurtokenError("new class name");
                PanicModeErrorRecovery();
                return;
            }
            if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) == 0)
            {
                DiscardTokenLocation(beginning_debug_location);
                EbfSymbolError("new class name", TokenText, Typename(Symbols[TokenValue].Type), Symbols[TokenValue].Line);
                PanicModeErrorRecovery();
                return;
            }
        }

        /*  Each class also creates a modest object representing itself:         */

        EnsureMemoryListAvailable(ShortnameBufferMemlist, C.Strlen(TokenText) + 1);
        C.Strcpy(ShortnameBuffer, TokenText);

        AssignSymbol(TokenValue, class_number, CLASS_T);
        CurrentClassnameSymbol = TokenValue;

        if (GlulxMode == 0)
        {
            if (metaclass_flag != 0) Symbols[TokenValue].Flags |= SYSTEM_SFLAG;
        }
        else
        {
            /*  In Glulx, metaclasses have to be backpatched too! So we can't
                mark it as "system", but we should mark it "used". */
            if (metaclass_flag != 0) Symbols[TokenValue].Flags |= USED_SFLAG;
        }

        /*  "Class" (object 1) has no parent, whereas all other classes are
            the children of "Class".                                             */

        if (metaclass_flag != 0) ParentOfThisObj = 0;
        else ParentOfThisObj = 1;

        ClassInfo[NoClasses].ObjectNumber = class_number;
        ClassInfo[NoClasses].Symbol = CurrentClassnameSymbol;
        ClassInfo[NoClasses].BeginsAt = 0;

        InitialiseFullObject();

        /*  Give the class the (nameless in Inform syntax) "inheritance" property
            with value its own class number.  (This therefore accumulates onto
            the inheritance property of any object inheriting from the class,
            since property 2 is always set to "additive" -- see below)           */

        if (GlulxMode == 0)
        {
            FullObject.Symbol = CurrentClassnameSymbol;
            FullObject.L = 1;
            FullObject.Pp[0].Num = 2;
            FullObject.Pp[0].L = 1;
            INITAOTV(ref FullObject.Pp[0].Ao[0], LONG_CONSTANT_OT, NoObjects + 1);
            FullObject.Pp[0].Ao[0].Marker = OBJECT_MV;
        }
        else
        {
            FullObjectG.Symbol = CurrentClassnameSymbol;
            FullObjectG.Numprops = 1;
            EnsureMemoryListAvailable(FullObjectG.PropsMemlist, 1);
            FullObjectG.Props[0].Num = 2;
            FullObjectG.Props[0].Flags = 0;
            FullObjectG.Props[0].Datastart = 0;
            FullObjectG.Props[0].Continuation = 0;
            FullObjectG.Props[0].Datalen = 1;
            FullObjectG.Propdatasize = 1;
            EnsureMemoryListAvailable(FullObjectG.PropdataMemlist, 1);
            INITAOTV(ref FullObjectG.Propdata[0], CONSTANT_OT, NoObjects + 1);
            FullObjectG.Propdata[0].Marker = OBJECT_MV;
        }

        if (metaclass_flag == 0)
        {
            GetNextToken();
            if ((TokenType == SEP_TT) && (TokenValue == OPENB_SEP))
            {
                AssemblyOperand AO;
                AO = ParseExpression(CONSTANT_CONTEXT);
                if (AO.Marker != 0)
                {
                    Error("Duplicate-number not known at compile time");
                    n = 0;
                }
                else
                    n = AO.Value;
                if ((n < 0) || (n > 10000))
                {
                    Error("The number of duplicates must be 0 to 10000");
                    n = 0;
                }

                /*  Make one extra duplicate, since the veneer routines need
                    always to keep an undamaged prototype for the class in stock */

                duplicates_to_make = n + 1;

                MatchCloseBracket();
            }
            else PutTokenBack();

            /*  Parse the body of the definition:                                */

            ParseBodyOfDefinition();
        }

        if (DebugfileSwitch != 0)
        {
            DebugFilePrintf("<class>");
            DebugFilePrintf("<identifier>%s</identifier>", ShortnameBuffer);
            DebugFilePrintf("<class-number>%d</class-number>", NoClasses);
            DebugFilePrintf("<value>");
            WriteDebugObjectBackpatch(NoObjects + 1);
            DebugFilePrintf("</value>");
            WriteDebugLocations
                (GetTokenLocationEnd(beginning_debug_location));
            DebugFilePrintf("</class>");
        }

        if (GlulxMode == 0)
            ManufactureObjectZ();
        else
            ManufactureObjectG();

        if (IndividualPropTableSize >= VENEER_CONSTRAINT_ON_IP_TABLE_SIZE)
            Error("This class is too complex: it now carries too many properties. You may be able to get round this by declaring some of its property names as \"common properties\" using the 'Property' directive.");

        if (duplicates_to_make > 0)
        {
            int namelen = C.Strlen(ShortnameBuffer);
            CStr duplicate_name = MyMalloc(namelen + 16, "temporary storage for object duplicate names");
            C.Strcpy(duplicate_name, ShortnameBuffer);
            for (n = 1; (duplicates_to_make--) > 0; n++)
            {
                C.Sprintf(duplicate_name + namelen, "_%d", n);
                MakeObject(FALSE, duplicate_name, class_number, class_number, -1);
            }
            MyFree(ref duplicate_name, "temporary storage for object duplicate names");
        }

        /* Finished building the class. */
        CurrentClassnameSymbol = 0;
    }

    // ------------------------------------------------------------------------
    //   Object/Nearby directives:
    //
    //       Object  <name-1> ... <name-n> "short name"  [parent]  <body of def>
    //
    //       Nearby  <name-1> ... <name-n> "short name"  <body of definition>
    // ------------------------------------------------------------------------

    /// <summary>C: <c>static end_of_header</c>: <c>int (void)</c></summary>
    internal int EndOfHeader()
    {
        if (((TokenType == SEP_TT) && (TokenValue == SEMICOLON_SEP))
            || ((TokenType == SEP_TT) && (TokenValue == COMMA_SEP))
            || (TokenType == SEGMENT_MARKER_TT)) return TRUE;
        return FALSE;
    }

    /// <summary>C: <c>make_object</c>: <c>void (int, char *, int, int, int)</c></summary>
    internal void MakeObject(int nearby_flag, CStr textual_name, int specified_parent, int specified_class, int instance_of)
    {
        /*  Ordinarily this is called with nearby_flag TRUE for "Nearby",
            FALSE for "Object"; and textual_name NULL, specified_parent and
            specified_class both -1.  The next three arguments are used when
            the routine is called for class duplicates manufacture (see above).
            The last is used to create instances of a particular class.  */

        int i, tree_depth, internal_name_symbol = 0;
        var beginning_debug_location = GetTokenLocationBeginning();
        bool spec_parent;

        Directives.Enabled = FALSE;

        EnsureMemoryListAvailable(CurrentObjectName, 32);
        C.Sprintf(ByteMemlistData(CurrentObjectName), "nameless_obj__%d", NoObjects + 1);

        CurrentDefnIsClass = FALSE;

        NoClassesToInheritFrom = 0;

        IndividualPropTableSize = 0;

        if (nearby_flag != 0) tree_depth = 1; else tree_depth = 0;

        if (specified_class != -1) goto HeaderPassed;

        GetNextToken();

        /*  Read past and count a sequence of "->"s, if any are present          */

        if ((TokenType == SEP_TT) && (TokenValue == ARROW_SEP))
        {
            if (nearby_flag != 0)
                Error("The syntax '->' is only used as an alternative to 'Nearby'");

            while ((TokenType == SEP_TT) && (TokenValue == ARROW_SEP))
            {
                tree_depth++;
                GetNextToken();
            }
        }

        EnsureMemoryListAvailable(ShortnameBufferMemlist, 2);
        C.Sprintf(ShortnameBuffer, "?");

        SegmentMarkers.Enabled = TRUE;

        /*  This first word is either an internal name, or a textual short name,
            or the end of the header part                                        */

        if (EndOfHeader() != 0) goto HeaderPassed;

        if (TokenType == DQ_TT) textual_name = TokenText;
        else
        {
            if (TokenType != SYMBOL_TT)
            {
                EbfCurtokenError("name for new object or its textual short name");
            }
            else if ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) == 0)
            {
                EbfSymbolError("new object", TokenText, Typename(Symbols[TokenValue].Type), Symbols[TokenValue].Line);
            }
            else
            {
                internal_name_symbol = TokenValue;
                EnsureMemoryListAvailable(CurrentObjectName, C.Strlen(TokenText) + 1);
                C.Strcpy(ByteMemlistData(CurrentObjectName), TokenText);
            }
        }

        /*  The next word is either a parent object, or
            a textual short name, or the end of the header part                  */

        GetNextTokenWithDirectives();
        if (EndOfHeader() != 0) goto HeaderPassed;

        spec_parent = false;
        if (TokenType == DQ_TT)
        {
            if (!textual_name.IsNull)
                Error("Two textual short names given for only one object");
            else
                textual_name = TokenText;
        }
        else
        {
            if ((TokenType != SYMBOL_TT)
                || ((Symbols[TokenValue].Flags & UNKNOWN_SFLAG) != 0))
            {
                if (textual_name.IsNull)
                    EbfCurtokenError("parent object or the object's textual short name");
                else
                    EbfCurtokenError("parent object");
            }
            else spec_parent = true; /* upstream: goto SpecParent */
        }

        if (!spec_parent)
        {
            /*  Finally, it's possible that there is still a parent object           */

            GetNextToken();
            if (EndOfHeader() != 0) goto HeaderPassed;
        }

        if (!spec_parent && specified_parent != -1)
            EbfCurtokenError("body of object definition");
        else
        {
            /* SpecParent: */
            if ((Symbols[TokenValue].Type == OBJECT_T)
                || (Symbols[TokenValue].Type == CLASS_T))
            {
                specified_parent = Symbols[TokenValue].Value;
                Symbols[TokenValue].Flags |= USED_SFLAG;
            }
            else EbfCurtokenError("name of (the parent) object");
        }

        /*  Now it really has to be the body of the definition.                  */

        GetNextTokenWithDirectives();
        if (EndOfHeader() != 0) goto HeaderPassed;

        EbfCurtokenError("body of object definition");

    HeaderPassed:
        if (specified_class == -1) PutTokenBack();

        if (internal_name_symbol > 0)
            AssignSymbol(internal_name_symbol, NoObjects + 1, OBJECT_T);

        if (textual_name.IsNull)
        {
            if (internal_name_symbol > 0)
            {
                EnsureMemoryListAvailable(ShortnameBufferMemlist, C.Strlen(Symbols[internal_name_symbol].Name) + 4);
                C.Sprintf(ShortnameBuffer, "(%s)",
                    Symbols[internal_name_symbol].Name);
            }
            else
            {
                EnsureMemoryListAvailable(ShortnameBufferMemlist, 32);
                C.Sprintf(ShortnameBuffer, "(%d)", NoObjects + 1);
            }
        }
        else
        {
            if (GlulxMode == 0)
            {
                /* This check is only advisory. It's possible that a string of less than 765 characters will encode to more than 510 bytes. We'll double-check in write_property_block_z(). */
                if (C.Strlen(textual_name) > 765)
                    Error("Short name of object (in quotes) exceeded 765 Z-characters");
                EnsureMemoryListAvailable(ShortnameBufferMemlist, 766);
                C.Strncpy(ShortnameBuffer, textual_name, 765);
            }
            else
            {
                EnsureMemoryListAvailable(ShortnameBufferMemlist, C.Strlen(textual_name) + 1);
                C.Strcpy(ShortnameBuffer, textual_name);
            }
        }

        if (specified_parent != -1)
        {
            if (tree_depth > 0)
                Error("Use of '->' (or 'Nearby') clashes with giving a parent");
            ParentOfThisObj = specified_parent;
        }
        else
        {
            ParentOfThisObj = 0;
            if (tree_depth > 0)
            {
                /*  We have to set the parent object to the most recently defined
                    object at level (tree_depth - 1) in the tree.

                    A complication is that objects are numbered 1, 2, ... in the
                    Z-machine (and in the objects[].parent, etc., fields) but
                    0, 1, 2, ... internally (and as indices to object[]).        */

                for (i = NoObjects - 1; i >= 0; i--)
                {
                    int j = i, k = 0;

                    /*  Metaclass or class objects cannot be '->' parents:  */
                    if (i < 4)
                        continue;

                    if (GlulxMode == 0)
                    {
                        if (Objectsz[i].Parent == 1)
                            continue;
                        while (Objectsz[j].Parent != 0)
                        { j = Objectsz[j].Parent - 1; k++; }
                    }
                    else
                    {
                        if (Objectsg[i].Parent == 1)
                            continue;
                        while (Objectsg[j].Parent != 0)
                        { j = Objectsg[j].Parent - 1; k++; }
                    }

                    if (k == tree_depth - 1)
                    {
                        ParentOfThisObj = i + 1;
                        break;
                    }
                }
                if (ParentOfThisObj == 0)
                {
                    if (tree_depth == 1)
                        Error("'->' (or 'Nearby') fails because there is no previous object");
                    else
                        Error("'-> -> ...' fails because no previous object is deep enough");
                }
            }
        }

        InitialiseFullObject();
        if (GlulxMode == 0)
            FullObject.Symbol = internal_name_symbol;
        else
            FullObjectG.Symbol = internal_name_symbol;

        if (instance_of != -1) AddClassToInheritanceList(instance_of);

        if (specified_class == -1) ParseBodyOfDefinition();
        else AddClassToInheritanceList(specified_class);

        if (DebugfileSwitch != 0)
        {
            DebugFilePrintf("<object>");
            if (internal_name_symbol > 0)
            {
                DebugFilePrintf("<identifier>%s</identifier>",
                     ByteMemlistData(CurrentObjectName));
            }
            else
            {
                DebugFilePrintf
                    ("<identifier artificial=\"true\">%s</identifier>",
                     ByteMemlistData(CurrentObjectName));
            }
            DebugFilePrintf("<value>");
            WriteDebugObjectBackpatch(NoObjects + 1);
            DebugFilePrintf("</value>");
            WriteDebugLocations
                (GetTokenLocationEnd(beginning_debug_location));
            DebugFilePrintf("</object>");
        }

        if (GlulxMode == 0)
            ManufactureObjectZ();
        else
            ManufactureObjectG();
    }

    // ========================================================================
    //   Data structure management routines
    // ------------------------------------------------------------------------

    /// <summary>C: <c>init_objects_vars</c>: <c>void (void)</c></summary>
    internal void InitObjectsVars()
    {
        PropertiesTable = CStr.Null;
        IndividualsTable = CStr.Null;
        Commonprops = null!;
        ShortnameBuffer = CStr.Null;

        Objectsz = null!;
        Objectsg = null!;
        Objectatts = CStr.Null;
        ClassesToInheritFrom = null!;
        ClassInfo = null!;

        FullObjectG.Props = null!;
        FullObjectG.Propdata = null!;
    }

    /// <summary>C: <c>objects_begin_pass</c>: <c>void (void)</c></summary>
    internal void ObjectsBeginPass()
    {
        PropertiesTableSize = 0;

        /* The three predefined common properties: */
        /* (Entry 0 is not used.) */

        /* "name" */
        Commonprops[1].DefaultValue = 0;
        Commonprops[1].IsLong = TRUE;
        Commonprops[1].IsAdditive = TRUE;

        /* class inheritance property */
        Commonprops[2].DefaultValue = 0;
        Commonprops[2].IsLong = TRUE;
        Commonprops[2].IsAdditive = TRUE;

        /* instance variables table address */
        /* (This property is only meaningful in Z-code; in Glulx its entry is
           reserved but never used.) */
        Commonprops[3].DefaultValue = 0;
        Commonprops[3].IsLong = TRUE;
        Commonprops[3].IsAdditive = FALSE;

        NoProperties = 4;

        if (DebugfileSwitch != 0)
        {
            /* These two properties are not symbols, so they won't be emitted
               by emit_debug_information_for_predefined_symbol(). Do it
               manually. */
            DebugFilePrintf("<property>");
            DebugFilePrintf
                ("<identifier artificial=\"true\">inheritance class</identifier>");
            DebugFilePrintf("<value>2</value>");
            DebugFilePrintf("</property>");
            DebugFilePrintf("<property>");
            DebugFilePrintf
                ("<identifier artificial=\"true\">instance variables table address (Z-code)</identifier>");
            DebugFilePrintf("<value>3</value>");
            DebugFilePrintf("</property>");
        }

        if (DefineINFIXSwitch != 0) NoAttributes = 1;
        else NoAttributes = 0;

        NoObjects = 0;
        /* Setting the info for object zero is probably a relic of very old code, but we do it. */
        if (GlulxMode == 0)
        {
            EnsureMemoryListAvailable(ObjectszMemlist, 1);
            Objectsz[0].Parent = 0; Objectsz[0].Child = 0; Objectsz[0].Next = 0;
            NoIndividualProperties = 72;
        }
        else
        {
            EnsureMemoryListAvailable(ObjectsgMemlist, 1);
            Objectsg[0].Parent = 0; Objectsg[0].Child = 0; Objectsg[0].Next = 0;
            NoIndividualProperties = INDIV_PROP_START + 8;
        }
        NoClasses = 0;
        CurrentClassnameSymbol = 0;

        NoEmbeddedRoutines = 0;

        IndividualsLength = 0;
    }

    /// <summary>C: <c>objects_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void ObjectsAllocateArrays()
    {
        Objectsz = null!;
        Objectsg = null!;
        Objectatts = CStr.Null;

        Commonprops = MyCalloc<Commonpropinfo>(Sizeof.commonpropinfo, INDIV_PROP_START,
                                    "common property info")!;

        InitialiseMemoryList<Classinfo>(ClassInfoMemlist,
            Sizeof.classinfo, 64, v => ClassInfo = v!,
            "class info");
        InitialiseMemoryList<int>(ClassesToInheritFromMemlist,
            Sizeof.@int, 64, v => ClassesToInheritFrom = v!,
            "inherited classes list");

        InitialiseMemoryList<byte>(PropertiesTableMemlist,
            Sizeof.uchar, 10000, v => PropertiesTable = new CStr(v),
            "properties table");
        InitialiseMemoryList<byte>(IndividualsTableMemlist,
            Sizeof.uchar, 10000, v => IndividualsTable = new CStr(v),
            "individual properties table");

        DefinedThisSegmentSize = 128;
        DefinedThisSegment = MyCalloc<int>(Sizeof.@int, (int)DefinedThisSegmentSize,
                                    "defined this segment table")!;

        InitialiseMemoryList<byte>(CurrentObjectName,
            Sizeof.uchar, 32, null,
            "object name currently being defined");
        InitialiseMemoryList<byte>(ShortnameBufferMemlist,
            Sizeof.uchar, 768, v => ShortnameBuffer = new CStr(v),
            "textual name of object currently being defined");
        InitialiseMemoryList<byte>(EmbeddedFunctionName,
            Sizeof.uchar, 32, null,
            "temporary storage for inline function name");

        if (GlulxMode == 0)
        {
            InitialiseMemoryList<Objecttz>(ObjectszMemlist,
                Sizeof.objecttz, 256, v => Objectsz = v!,
                "z-objects");
        }
        else
        {
            InitialiseMemoryList<Objecttg>(ObjectsgMemlist,
                Sizeof.objecttg, 256, v => Objectsg = v!,
                "g-objects");
            InitialiseByteBlockMemoryList(ObjectattsMemlist,
                NUM_ATTR_BYTES, 256, v => Objectatts = new CStr(v),
                "g-attributes");
            InitialiseMemoryList<Propg>(FullObjectG.PropsMemlist,
                Sizeof.propg, 64, v => FullObjectG.Props = v!,
                "object property list");
            InitialiseMemoryList<AssemblyOperand>(FullObjectG.PropdataMemlist,
                Sizeof.assembly_operand, 1024, v => FullObjectG.Propdata = v!,
                "object property data table");
        }
    }

    /// <summary>C: <c>objects_free_arrays</c>: <c>void (void)</c></summary>
    internal void ObjectsFreeArrays()
    {
        Commonpropinfo[]? commonprops = Commonprops;
        MyFree(ref commonprops, "common property info");
        Commonprops = commonprops!;

        DeallocateMemoryList(CurrentObjectName);
        DeallocateMemoryList(ShortnameBufferMemlist);
        DeallocateMemoryList(EmbeddedFunctionName);
        DeallocateMemoryList(ObjectszMemlist);
        DeallocateMemoryList(ObjectsgMemlist);
        DeallocateMemoryList(ObjectattsMemlist);
        DeallocateMemoryList(ClassInfoMemlist);
        DeallocateMemoryList(ClassesToInheritFromMemlist);

        DeallocateMemoryList(PropertiesTableMemlist);
        DeallocateMemoryList(IndividualsTableMemlist);

        int[]? defined = DefinedThisSegment;
        MyFree(ref defined, "defined this segment table");
        DefinedThisSegment = defined!;

        if (GlulxMode == 0)
        {
            DeallocateMemoryList(FullObjectG.PropsMemlist);
            DeallocateMemoryList(FullObjectG.PropdataMemlist);
        }
    }
}
