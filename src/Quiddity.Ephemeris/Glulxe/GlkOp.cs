// Ported from Glulxe 0.6.1: glkop.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Dispatch;
using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.Glulxe;

// Glulxe code for Glk API dispatching.
//
// This code is actually very general; it could work for almost any 32-bit VM which
// remotely resembles Glulxe or the Z-machine in design. An argument list is an array of
// 32-bit values, which can represent either integers or addresses. Character and integer
// arrays in VM memory are copied into native arrays for the call (and copied back when
// released); arrays of Glk objects are turned into arrays of object references; a Glk
// structure (such as event_t) is a set of integers in VM memory; and VM strings are
// decoded into C-style strings.
#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    /// <summary>
    /// The dispatch layer of the Glk library this program calls, created by
    /// <see cref="InitDispatch"/>. (In C it is linked into the library.)
    /// </summary>
    internal GiDispatch? Dispatcher;

    /// <summary><c>dispatch_splot_t</c>.</summary>
    private sealed class DispatchSplot
    {
        public int Numwanted;
        public int Maxargs;
        public GlUniversal[] Garglist = [];
        public Ptr<uint> Varglist;
        public int Numvargs;

        /// <summary>C's <c>glui32 *retval</c>, pointing at perform_glk's local: here the value itself.</summary>
        public uint Retval;

        /// <summary>The prototype string; C walks it with a <c>char *</c>, here an index.</summary>
        public string Proto = "";
    }

    /// <summary>
    /// <c>arrayref_t</c>. We maintain a linked list of arrays being used for Glk calls. It's
    /// not worth bothering with a hash table, since most arrays appear here only momentarily.
    /// </summary>
    private sealed class ArrayRef
    {
        /// <summary>The native array (byte[], uint[], or an array of Glk objects).</summary>
        public Array? Array;
        public uint Addr;
        public uint Elemsize;
        public uint Len; // elements
        public bool Retained;
        public ArrayRef? Next;
    }

    private ArrayRef? Arrays;

    /// <summary><c>classref_t</c>: a node of a class hash table.</summary>
    private sealed class ClassRef
    {
        public GlkObject? Obj;
        public uint Id;
        public int Bucknum;
        public ClassRef? Next;
    }

    private const int CLASSHASH_SIZE = 31;

    /// <summary><c>classtable_t</c>: a hash table for one opaque Glk class.</summary>
    private sealed class ClassTable
    {
        public uint Lastid;
        public readonly ClassRef?[] Bucket = new ClassRef?[CLASSHASH_SIZE];
    }

    // The list of hash tables, for the classes.
    private int NumClasses;
    private ClassTable[]? Classes;

    /// <summary>
    /// The library_select_hook is called every time the VM blocks for input. The app might
    /// take this opportunity to autosave, for example.
    /// </summary>
    private Action<uint, uint, uint, uint>? LibrarySelectHook;

    // prepare_glk_args's static storage for the Glk argument list, reused from call to call.
    private GlUniversal[]? PrepareGarglist;
    private int PrepareGarglistSize;

    /// <summary>get_game_id's static buffer.</summary>
    private readonly byte[] GameIdBuf = new byte[2 * 64 + 2];

    /// <summary>
    /// <c>init_dispatch</c>: set up the class hash tables and other startup-time stuff.
    /// </summary>
    internal int InitDispatch()
    {
        int ix;
        int randish;

        // What with one thing and another, this *could* be called more than once. We only
        // need to allocate the tables once.
        if (Classes is not null)
            return 1;

        Dispatcher ??= new GiDispatch(Glk);

        // Set up the game-ID hook.
        Dispatcher.GidispatchSetGameIdHook(GetGameId);

        // Allocate the class hash tables.
        NumClasses = (int)Dispatcher.GidispatchCountClasses();
        Classes = new ClassTable[NumClasses];

        randish = (int)(Time() % 101) /* time(NULL): see Time */;
        for (ix = 0; ix < NumClasses; ix++)
            Classes[ix] = NewClasstable((uint)(1 + 120 * ix + randish));

        // Set up the two callbacks.
        Dispatcher.GidispatchSetObjectRegistry(GlulxeClasstableRegister, GlulxeClasstableUnregister);
        Dispatcher.GidispatchSetRetainedRegistry(GlulxeRetainedRegister, GlulxeRetainedUnregister);

        // If the library supports autorestore callbacks, set those up too. (CheapGlk's
        // gi_dispa.h defines GIDISPATCH_AUTORESTORE_REGISTRY, but it ignores them.)
        Dispatcher.GidispatchSetAutorestoreRegistry(GlulxeArrayLocate, GlulxeArrayRestore);

        return 1;
    }

    /// <summary>
    /// <c>perform_glk</c>: turn a list of Glulx arguments into a list of Glk arguments,
    /// dispatch the function call, and return the result.
    /// </summary>
    internal uint PerformGlk(uint funcnum, uint numargs, Ptr<uint> arglist)
    {
        uint retval = 0;

        switch (funcnum)
        {
            // To speed life up, we implement commonly-used Glk functions directly --
            // instead of bothering with the whole prototype mess.

            case 0x0047: // stream_set_current
                if (numargs != 1)
                    goto WrongArgNum;
                Glk.StreamSetCurrent(FindStreamById(arglist[0]));
                break;
            case 0x0048: // stream_get_current
                if (numargs != 0)
                    goto WrongArgNum;
                retval = FindIdForStream(Glk.StreamGetCurrent());
                break;
            case 0x0062: // fileref_create_by_prompt
                // call a library hook on every glk_fileref_create_by_prompt(), because it
                // blocks and waits like glk_select()
                LibrarySelectHook?.Invoke(0x0062, arglist[0], arglist[1], arglist[2]);
                // but then fall through to full dispatcher, because there's no real need
                // for speed here
                goto default;
            case 0x0080: // put_char
                if (numargs != 1)
                    goto WrongArgNum;
                Glk.PutChar((byte)(arglist[0] & 0xFF));
                break;
            case 0x0081: // put_char_stream
                if (numargs != 2)
                    goto WrongArgNum;
                Glk.PutCharStream(FindStreamById(arglist[0]), (byte)(arglist[1] & 0xFF));
                break;
            case 0x00C0: // select
                // call a library hook on every glk_select()
                LibrarySelectHook?.Invoke(0x00C0, arglist[0], 0, 0);
                // but then fall through to full dispatcher, because there's no real need
                // for speed here
                goto default;
            case 0x00A0: // char_to_lower
                if (numargs != 1)
                    goto WrongArgNum;
                retval = Glk.CharToLower((byte)(arglist[0] & 0xFF));
                break;
            case 0x00A1: // char_to_upper
                if (numargs != 1)
                    goto WrongArgNum;
                retval = Glk.CharToUpper((byte)(arglist[0] & 0xFF));
                break;
            case 0x0128: // put_char_uni
                if (numargs != 1)
                    goto WrongArgNum;
                Glk.PutCharUni(arglist[0]);
                break;
            case 0x012B: // put_char_stream_uni
                if (numargs != 2)
                    goto WrongArgNum;
                Glk.PutCharStreamUni(FindStreamById(arglist[0]), arglist[1]);
                break;

            default:
                {
                    // Go through the full dispatcher prototype foo.
                    string? proto;
                    int cx;
                    DispatchSplot splot = new();
                    int argnum, argnum2;

                    // Grab the string.
                    proto = Dispatcher!.GidispatchPrototype(funcnum);
                    if (proto is null)
                        FatalError("Unknown Glk function.");

                    splot.Proto = proto!;
                    splot.Varglist = arglist;
                    splot.Numvargs = (int)numargs;
                    splot.Retval = retval;

                    // The work goes in four phases. First, we figure out how many arguments
                    // we want, and allocate space for the Glk argument list. Then we go
                    // through the Glulxe arguments and load them into the Glk list. Then we
                    // call. Then we go through the arguments again, unloading the data back
                    // into Glulx memory.

                    // Phase 0.
                    PrepareGlkArgs(splot);

                    // Phase 1.
                    argnum = 0;
                    cx = 0;
                    ParseGlkArgs(splot, ref cx, 0, ref argnum, 0, false);

                    // Phase 2.
                    Dispatcher.GidispatchCall(funcnum, (uint)argnum, splot.Garglist);

                    // Phase 3.
                    argnum2 = 0;
                    cx = 0;
                    UnparseGlkArgs(splot, ref cx, 0, ref argnum2, 0, false);
                    if (argnum != argnum2)
                        FatalError("Argument counts did not match.");

                    retval = splot.Retval;
                    break;
                }
        }

        return retval;

    WrongArgNum:
        FatalError("Wrong number of arguments to Glk function.");
        return retval;
    }

    /// <summary>The character at <paramref name="i"/> of a prototype; <c>'\0'</c> past its end, as in C.</summary>
    private static char ProtoAt(string proto, int i) => i < proto.Length ? proto[i] : '\0';

    /// <summary>
    /// <c>read_prefix</c>: read the prefixes of an argument string -- the "&lt;&gt;&amp;+:#!" chars.
    /// </summary>
    private static int ReadPrefix(string proto, int cx, out bool isref, out bool isarray,
        out bool passin, out bool passout, out bool nullok, out bool isretained,
        out bool isreturn)
    {
        isref = false;
        passin = false;
        passout = false;
        nullok = true;
        isarray = false;
        isretained = false;
        isreturn = false;
        while (true)
        {
            char ch = ProtoAt(proto, cx);
            if (ch == '<')
            {
                isref = true;
                passout = true;
            }
            else if (ch == '>')
            {
                isref = true;
                passin = true;
            }
            else if (ch == '&')
            {
                isref = true;
                passout = true;
                passin = true;
            }
            else if (ch == '+')
            {
                nullok = false;
            }
            else if (ch == ':')
            {
                isref = true;
                passout = true;
                nullok = false;
                isreturn = true;
            }
            else if (ch == '#')
            {
                isarray = true;
            }
            else if (ch == '!')
            {
                isretained = true;
            }
            else
            {
                break;
            }
            cx++;
        }
        return cx;
    }

    /// <summary>
    /// <c>prepare_glk_args</c>: this reads through the prototype string, and works out the
    /// maximal number of gluniversal_t objects which could be used by the Glk call in
    /// question. It then allocates space for them.
    /// </summary>
    private void PrepareGlkArgs(DispatchSplot splot)
    {
        string proto = splot.Proto;
        int ix;
        int numwanted, numvargswanted, maxargs;
        int cx;

        cx = 0;
        numwanted = 0;
        while (ProtoAt(proto, cx) >= '0' && ProtoAt(proto, cx) <= '9')
        {
            numwanted = 10 * numwanted + (ProtoAt(proto, cx) - '0');
            cx++;
        }
        splot.Numwanted = numwanted;

        maxargs = 0;
        numvargswanted = 0;
        for (ix = 0; ix < numwanted; ix++)
        {
            cx = ReadPrefix(proto, cx, out bool isref, out bool isarray, out _, out _, out _,
                out _, out bool isreturn);
            if (isref)
                maxargs += 2;
            else
                maxargs += 1;
            if (!isreturn)
            {
                if (isarray)
                    numvargswanted += 2;
                else
                    numvargswanted += 1;
            }

            char ch = ProtoAt(proto, cx);
            if (ch == 'I' || ch == 'C')
            {
                cx += 2;
            }
            else if (ch == 'Q')
            {
                cx += 2;
            }
            else if (ch == 'S' || ch == 'U')
            {
                cx += 1;
            }
            else if (ch == '[')
            {
                int refdepth, nwx;
                cx++;
                nwx = 0;
                while (ProtoAt(proto, cx) >= '0' && ProtoAt(proto, cx) <= '9')
                {
                    nwx = 10 * nwx + (ProtoAt(proto, cx) - '0');
                    cx++;
                }
                maxargs += nwx; // This is *only* correct because all structs contain plain values.
                refdepth = 1;
                while (refdepth > 0)
                {
                    if (ProtoAt(proto, cx) == '[')
                        refdepth++;
                    else if (ProtoAt(proto, cx) == ']')
                        refdepth--;
                    cx++;
                }
            }
            else
            {
                FatalError("Illegal format string.");
            }
        }

        if (ProtoAt(proto, cx) != ':' && ProtoAt(proto, cx) != '\0')
            FatalError("Illegal format string.");

        splot.Maxargs = maxargs;

        if (splot.Numvargs != numvargswanted)
            FatalError("Wrong number of arguments to Glk function.");

        if (PrepareGarglist is not null && PrepareGarglistSize < maxargs)
        {
            PrepareGarglist = null;
            PrepareGarglistSize = 0;
        }
        if (PrepareGarglist is null)
        {
            PrepareGarglistSize = maxargs + 16;
            PrepareGarglist = new GlUniversal[PrepareGarglistSize];
        }

        splot.Garglist = PrepareGarglist;
    }

    /// <summary>
    /// <c>parse_glk_args</c>: this long and unpleasant function translates a set of Floo
    /// objects into a gluniversal_t array. It's recursive, too, to deal with structures.
    /// </summary>
    private void ParseGlkArgs(DispatchSplot splot, ref int protoPos, int depth,
        ref int argnumptr, uint subaddress, bool subpassin)
    {
        string proto = splot.Proto;
        int cx;
        int ix, argx;
        int gargnum, numwanted;
        GlkObject? opref;
        GlUniversal[] garglist;
        Ptr<uint> varglist;

        garglist = splot.Garglist;
        varglist = splot.Varglist;
        gargnum = argnumptr;
        cx = protoPos;

        numwanted = 0;
        while (ProtoAt(proto, cx) >= '0' && ProtoAt(proto, cx) <= '9')
        {
            numwanted = 10 * numwanted + (ProtoAt(proto, cx) - '0');
            cx++;
        }

        for (argx = 0, ix = 0; argx < numwanted; argx++, ix++)
        {
            char typeclass;
            bool skipval;
            cx = ReadPrefix(proto, cx, out bool isref, out bool isarray, out bool passin,
                out bool passout, out bool nullok, out bool isretained, out bool isreturn);

            typeclass = ProtoAt(proto, cx);
            cx++;

            skipval = false;
            if (isref)
            {
                if (!isreturn && varglist[ix] == 0)
                {
                    if (!nullok)
                        FatalError("Zero passed invalidly to Glk function.");
                    garglist[gargnum].Ptrflag = 0;
                    gargnum++;
                    skipval = true;
                }
                else
                {
                    garglist[gargnum].Ptrflag = 1;
                    gargnum++;
                }
            }
            if (!skipval)
            {
                uint thisval;

                if (typeclass == '[')
                {
                    ParseGlkArgs(splot, ref cx, depth + 1, ref gargnum, varglist[ix], passin);
                }
                else if (isarray)
                {
                    // definitely isref

                    switch (typeclass)
                    {
                        case 'C':
                            // This test checks for a giant array length, which is deprecated.
                            // It displays a warning and cuts it down to something reasonable.
                            // Future releases of this interpreter may remove this test and go
                            // on to verify_array_addresses(), which treats this case as a
                            // fatal error.
                            if (varglist[ix + 1] > Endmem
                                || unchecked(varglist[ix] + varglist[ix + 1]) > Endmem)
                            {
                                NonfatalWarningI("Memory access was much too long -- perhaps a print_to_array call with only one argument", (int)varglist[ix + 1]);
                                varglist[ix + 1] = unchecked(Endmem - varglist[ix]);
                            }
                            VerifyArrayAddresses(varglist[ix], varglist[ix + 1], 1);
                            garglist[gargnum].Array = GrabTempCArray(varglist[ix], varglist[ix + 1], passin);
                            gargnum++;
                            ix++;
                            garglist[gargnum].Uint = varglist[ix];
                            gargnum++;
                            cx++;
                            break;
                        case 'I':
                            // See comment above.
                            if (varglist[ix + 1] > Endmem / 4
                                || varglist[ix + 1] > unchecked(Endmem - varglist[ix]) / 4)
                            {
                                NonfatalWarningI("Memory access was much too long -- perhaps a print_to_array call with only one argument", (int)varglist[ix + 1]);
                                varglist[ix + 1] = unchecked(Endmem - varglist[ix]) / 4;
                            }
                            VerifyArrayAddresses(varglist[ix], varglist[ix + 1], 4);
                            garglist[gargnum].Array = GrabTempIArray(varglist[ix], varglist[ix + 1], passin);
                            gargnum++;
                            ix++;
                            garglist[gargnum].Uint = varglist[ix];
                            gargnum++;
                            cx++;
                            break;
                        case 'Q':
                            // This case was added after the giant arrays were deprecated, so
                            // we don't bother to allow for that case. We just verify the length.
                            VerifyArrayAddresses(varglist[ix], varglist[ix + 1], 4);
                            garglist[gargnum].Array = GrabTempPtrArray(varglist[ix], varglist[ix + 1], ProtoAt(proto, cx) - 'a', passin);
                            gargnum++;
                            ix++;
                            garglist[gargnum].Uint = varglist[ix];
                            gargnum++;
                            cx++;
                            break;
                        default:
                            FatalError("Illegal format string.");
                            break;
                    }
                }
                else
                {
                    // a plain value or a reference to one.

                    if (isreturn)
                    {
                        thisval = 0;
                    }
                    else if (depth > 0)
                    {
                        // Definitely not isref or isarray.
                        if (subpassin)
                            thisval = ReadStructField(subaddress, (uint)ix);
                        else
                            thisval = 0;
                    }
                    else if (isref)
                    {
                        if (passin)
                            thisval = ReadMemory(varglist[ix]);
                        else
                            thisval = 0;
                    }
                    else
                    {
                        thisval = varglist[ix];
                    }

                    switch (typeclass)
                    {
                        case 'I':
                            if (ProtoAt(proto, cx) == 'u')
                                garglist[gargnum].Uint = thisval;
                            else if (ProtoAt(proto, cx) == 's')
                                garglist[gargnum].Sint = (int)thisval;
                            else
                                FatalError("Illegal format string.");
                            gargnum++;
                            cx++;
                            break;
                        case 'Q':
                            if (thisval != 0)
                            {
                                opref = ClassesGet(ProtoAt(proto, cx) - 'a', thisval);
                                if (opref is null)
                                    FatalError("Reference to nonexistent Glk object.");
                            }
                            else
                            {
                                opref = null;
                            }
                            garglist[gargnum].Opaqueref = opref;
                            gargnum++;
                            cx++;
                            break;
                        case 'C':
                            if (ProtoAt(proto, cx) == 'u')
                                garglist[gargnum].Uch = (byte)thisval;
                            else if (ProtoAt(proto, cx) == 's')
                                garglist[gargnum].Sch = (sbyte)thisval;
                            else if (ProtoAt(proto, cx) == 'n')
                                garglist[gargnum].Ch = (sbyte)thisval;
                            else
                                FatalError("Illegal format string.");
                            gargnum++;
                            cx++;
                            break;
                        case 'S':
                            garglist[gargnum].Charstr = MakeTempString(thisval);
                            gargnum++;
                            break;
                        case 'U': // GLK_MODULE_UNICODE
                            garglist[gargnum].Unicharstr = MakeTempUstring(thisval);
                            gargnum++;
                            break;
                        default:
                            FatalError("Illegal format string.");
                            break;
                    }
                }
            }
            else
            {
                // We got a null reference, so we have to skip the format element.
                if (typeclass == '[')
                {
                    int numsubwanted, refdepth;
                    numsubwanted = 0;
                    while (ProtoAt(proto, cx) >= '0' && ProtoAt(proto, cx) <= '9')
                    {
                        numsubwanted = 10 * numsubwanted + (ProtoAt(proto, cx) - '0');
                        cx++;
                    }
                    refdepth = 1;
                    while (refdepth > 0)
                    {
                        if (ProtoAt(proto, cx) == '[')
                            refdepth++;
                        else if (ProtoAt(proto, cx) == ']')
                            refdepth--;
                        cx++;
                    }
                }
                else if (typeclass == 'S' || typeclass == 'U')
                {
                    // leave it
                }
                else
                {
                    cx++;
                    if (isarray)
                        ix++;
                }
            }
        }

        if (depth > 0)
        {
            if (ProtoAt(proto, cx) != ']')
                FatalError("Illegal format string.");
            cx++;
        }
        else
        {
            if (ProtoAt(proto, cx) != ':' && ProtoAt(proto, cx) != '\0')
                FatalError("Illegal format string.");
        }

        protoPos = cx;
        argnumptr = gargnum;
    }

    /// <summary><c>unparse_glk_args</c>: this is about the reverse of parse_glk_args().</summary>
    private void UnparseGlkArgs(DispatchSplot splot, ref int protoPos, int depth,
        ref int argnumptr, uint subaddress, bool subpassout)
    {
        string proto = splot.Proto;
        int cx;
        int ix, argx;
        int gargnum, numwanted;
        GlkObject? opref;
        GlUniversal[] garglist;
        Ptr<uint> varglist;

        garglist = splot.Garglist;
        varglist = splot.Varglist;
        gargnum = argnumptr;
        cx = protoPos;

        numwanted = 0;
        while (ProtoAt(proto, cx) >= '0' && ProtoAt(proto, cx) <= '9')
        {
            numwanted = 10 * numwanted + (ProtoAt(proto, cx) - '0');
            cx++;
        }

        for (argx = 0, ix = 0; argx < numwanted; argx++, ix++)
        {
            char typeclass;
            bool skipval;
            cx = ReadPrefix(proto, cx, out bool isref, out bool isarray, out bool passin,
                out bool passout, out bool nullok, out bool isretained, out bool isreturn);

            typeclass = ProtoAt(proto, cx);
            cx++;

            skipval = false;
            if (isref)
            {
                if (!isreturn && varglist[ix] == 0)
                {
                    if (!nullok)
                        FatalError("Zero passed invalidly to Glk function.");
                    garglist[gargnum].Ptrflag = 0;
                    gargnum++;
                    skipval = true;
                }
                else
                {
                    garglist[gargnum].Ptrflag = 1;
                    gargnum++;
                }
            }
            if (!skipval)
            {
                uint thisval = 0;

                if (typeclass == '[')
                {
                    UnparseGlkArgs(splot, ref cx, depth + 1, ref gargnum, varglist[ix], passout);
                }
                else if (isarray)
                {
                    // definitely isref

                    switch (typeclass)
                    {
                        case 'C':
                            ReleaseTempCArray(garglist[gargnum].Array, varglist[ix], varglist[ix + 1], passout);
                            gargnum++;
                            ix++;
                            gargnum++;
                            cx++;
                            break;
                        case 'I':
                            ReleaseTempIArray(garglist[gargnum].Array, varglist[ix], varglist[ix + 1], passout);
                            gargnum++;
                            ix++;
                            gargnum++;
                            cx++;
                            break;
                        case 'Q':
                            ReleaseTempPtrArray(garglist[gargnum].Array, varglist[ix], varglist[ix + 1], ProtoAt(proto, cx) - 'a', passout);
                            gargnum++;
                            ix++;
                            gargnum++;
                            cx++;
                            break;
                        default:
                            FatalError("Illegal format string.");
                            break;
                    }
                }
                else
                {
                    // a plain value or a reference to one.

                    if (isreturn || (depth > 0 && subpassout) || (isref && passout))
                        skipval = false;
                    else
                        skipval = true;

                    switch (typeclass)
                    {
                        case 'I':
                            if (!skipval)
                            {
                                if (ProtoAt(proto, cx) == 'u')
                                    thisval = garglist[gargnum].Uint;
                                else if (ProtoAt(proto, cx) == 's')
                                    thisval = (uint)garglist[gargnum].Sint;
                                else
                                    FatalError("Illegal format string.");
                            }
                            gargnum++;
                            cx++;
                            break;
                        case 'Q':
                            if (!skipval)
                            {
                                opref = garglist[gargnum].Opaqueref;
                                if (opref is not null)
                                {
                                    DispatchRock objrock = Dispatcher!.GidispatchGetObjrock(opref, (uint)(ProtoAt(proto, cx) - 'a'));
                                    thisval = ((ClassRef)objrock.Ptr!).Id;
                                }
                                else
                                {
                                    thisval = 0;
                                }
                            }
                            gargnum++;
                            cx++;
                            break;
                        case 'C':
                            if (!skipval)
                            {
                                if (ProtoAt(proto, cx) == 'u')
                                    thisval = garglist[gargnum].Uch;
                                else if (ProtoAt(proto, cx) == 's')
                                    thisval = (uint)garglist[gargnum].Sch;
                                else if (ProtoAt(proto, cx) == 'n')
                                    thisval = (uint)garglist[gargnum].Ch;
                                else
                                    FatalError("Illegal format string.");
                            }
                            gargnum++;
                            cx++;
                            break;
                        case 'S':
                            if (!garglist[gargnum].Charstr.IsNull)
                                FreeTempString(garglist[gargnum].Charstr);
                            gargnum++;
                            break;
                        case 'U': // GLK_MODULE_UNICODE
                            if (!garglist[gargnum].Unicharstr.IsNull)
                                FreeTempUstring(garglist[gargnum].Unicharstr);
                            gargnum++;
                            break;
                        default:
                            FatalError("Illegal format string.");
                            break;
                    }

                    if (isreturn)
                    {
                        splot.Retval = thisval;
                    }
                    else if (depth > 0)
                    {
                        // Definitely not isref or isarray.
                        if (subpassout)
                            WriteStructField(subaddress, (uint)ix, thisval);
                    }
                    else if (isref)
                    {
                        if (passout)
                            WriteMemory(varglist[ix], thisval);
                    }
                }
            }
            else
            {
                // We got a null reference, so we have to skip the format element.
                if (typeclass == '[')
                {
                    int numsubwanted, refdepth;
                    numsubwanted = 0;
                    while (ProtoAt(proto, cx) >= '0' && ProtoAt(proto, cx) <= '9')
                    {
                        numsubwanted = 10 * numsubwanted + (ProtoAt(proto, cx) - '0');
                        cx++;
                    }
                    refdepth = 1;
                    while (refdepth > 0)
                    {
                        if (ProtoAt(proto, cx) == '[')
                            refdepth++;
                        else if (ProtoAt(proto, cx) == ']')
                            refdepth--;
                        cx++;
                    }
                }
                else if (typeclass == 'S' || typeclass == 'U')
                {
                    // leave it
                }
                else
                {
                    cx++;
                    if (isarray)
                        ix++;
                }
            }
        }

        if (depth > 0)
        {
            if (ProtoAt(proto, cx) != ']')
                FatalError("Illegal format string.");
            cx++;
        }
        else
        {
            if (ProtoAt(proto, cx) != ':' && ProtoAt(proto, cx) != '\0')
                FatalError("Illegal format string.");
        }

        protoPos = cx;
        argnumptr = gargnum;
    }

    // glkop.c's macros for reading and writing VM memory: an address of 0xffffffff means
    // the stack (a value is popped or pushed).

    private uint ReadMemory(uint addr)
    {
        if (addr == 0xffffffff)
        {
            Stackptr -= 4;
            return Stk4(Stackptr);
        }
        return Mem4(addr);
    }

    private void WriteMemory(uint addr, uint val)
    {
        if (addr == 0xffffffff)
        {
            StkW4(Stackptr, val);
            Stackptr += 4;
        }
        else
        {
            MemW4(addr, val);
        }
    }

    private uint ReadStructField(uint addr, uint fieldnum)
    {
        if (addr == 0xffffffff)
        {
            Stackptr -= 4;
            return Stk4(Stackptr);
        }
        return Mem4(unchecked(addr + fieldnum * 4));
    }

    private void WriteStructField(uint addr, uint fieldnum, uint val)
    {
        if (addr == 0xffffffff)
        {
            StkW4(Stackptr, val);
            Stackptr += 4;
        }
        else
        {
            MemW4(unchecked(addr + fieldnum * 4), val);
        }
    }

    /// <summary>
    /// <c>find_stream_by_id</c>: this is used by some interpreter code which has to, well,
    /// find a Glk stream given its ID.
    /// </summary>
    internal GlkStream? FindStreamById(uint objid)
    {
        if (objid == 0)
            return null;

        // Recall that class 1 ("b") is streams.
        return (GlkStream?)ClassesGet((int)GiDispatch.gidisp_Class_Stream, objid);
    }

    /// <summary>The ID behind a dispatch rock, or 0 if the object has none.</summary>
    private uint FindIdForObject(GlkObject? obj, uint objclass)
    {
        DispatchRock objrock;

        if (obj is null)
            return 0;

        objrock = Dispatcher!.GidispatchGetObjrock(obj, objclass);
        if (objrock.Ptr is null)
            return 0;
        return ((ClassRef)objrock.Ptr).Id;
    }

    /// <summary><c>find_id_for_window</c>: return the ID of a given Glk window.</summary>
    internal uint FindIdForWindow(GlkWindow? win) => FindIdForObject(win, GiDispatch.gidisp_Class_Window);

    /// <summary><c>find_id_for_stream</c>: return the ID of a given Glk stream.</summary>
    internal uint FindIdForStream(GlkStream? str) => FindIdForObject(str, GiDispatch.gidisp_Class_Stream);

    /// <summary><c>find_id_for_fileref</c>: return the ID of a given Glk fileref.</summary>
    internal uint FindIdForFileref(GlkFileRef? fref) => FindIdForObject(fref, GiDispatch.gidisp_Class_Fileref);

    /// <summary><c>find_id_for_schannel</c>: return the ID of a given Glk schannel.</summary>
    internal uint FindIdForSchannel(GlkSoundChannel? schan) => FindIdForObject(schan, GiDispatch.gidisp_Class_Schannel);

    /// <summary><c>new_classtable</c>: build a hash table to hold a set of Glk objects.</summary>
    private static ClassTable NewClasstable(uint firstid)
    {
        return new ClassTable { Lastid = firstid };
    }

    /// <summary><c>classes_get</c>: find a Glk object in the appropriate hash table.</summary>
    private GlkObject? ClassesGet(int classid, uint objid)
    {
        ClassTable ctab;
        ClassRef? cref;
        if (classid < 0 || classid >= NumClasses)
            return null;
        ctab = Classes![classid];
        cref = ctab.Bucket[objid % CLASSHASH_SIZE];
        for (; cref is not null; cref = cref.Next)
        {
            if (cref.Id == objid)
                return cref.Obj;
        }
        return null;
    }

    /// <summary>
    /// <c>classes_put</c>: put a Glk object in the appropriate hash table. If origid is zero,
    /// invent a new unique ID for it.
    /// </summary>
    private ClassRef? ClassesPut(int classid, GlkObject? obj, uint origid)
    {
        int bucknum;
        ClassTable ctab;
        ClassRef cref;
        if (classid < 0 || classid >= NumClasses)
            return null;
        ctab = Classes![classid];
        cref = new ClassRef { Obj = obj };
        if (origid == 0)
        {
            cref.Id = ctab.Lastid;
            ctab.Lastid++;
        }
        else
        {
            cref.Id = origid;
            if (ctab.Lastid <= origid)
                ctab.Lastid = origid + 1;
        }
        bucknum = (int)(cref.Id % CLASSHASH_SIZE);
        cref.Bucknum = bucknum;
        cref.Next = ctab.Bucket[bucknum];
        ctab.Bucket[bucknum] = cref;
        return cref;
    }

    /// <summary><c>classes_remove</c>: delete a Glk object from the appropriate hash table.</summary>
    private void ClassesRemove(int classid, GlkObject obj)
    {
        ClassTable ctab;
        ClassRef? cref;
        DispatchRock objrock;
        if (classid < 0 || classid >= NumClasses)
            return;
        ctab = Classes![classid];
        objrock = Dispatcher!.GidispatchGetObjrock(obj, (uint)classid);
        cref = (ClassRef?)objrock.Ptr;
        if (cref is null)
            return;
        // C walks a pointer to the link that points at each node; here, the previous node.
        ClassRef? prev = null;
        for (ClassRef? node = ctab.Bucket[cref.Bucknum]; node is not null; prev = node, node = node.Next)
        {
            if (node == cref)
            {
                if (prev is null)
                    ctab.Bucket[cref.Bucknum] = cref.Next;
                else
                    prev.Next = cref.Next;
                if (cref.Obj is null)
                    NonfatalWarning("attempt to free NULL object!");
                cref.Obj = null;
                cref.Id = 0;
                cref.Next = null;
                return;
            }
        }
    }

    // The object registration/unregistration callbacks that the library calls to keep the
    // hash tables up to date.

    private DispatchRock GlulxeClasstableRegister(object obj, uint objclass)
    {
        ClassRef? cref;
        DispatchRock objrock = default;
        cref = ClassesPut((int)objclass, (GlkObject)obj, 0);
        objrock.Ptr = cref;
        return objrock;
    }

    private void GlulxeClasstableUnregister(object obj, uint objclass, DispatchRock objrock)
    {
        ClassesRemove((int)objclass, (GlkObject)obj);
    }

    /// <summary><c>glulxe_classtable_register_existing</c>: only needed for autorestore.</summary>
    internal DispatchRock GlulxeClasstableRegisterExisting(object obj, uint objclass, uint dispid)
    {
        ClassRef? cref;
        DispatchRock objrock = default;
        cref = ClassesPut((int)objclass, (GlkObject)obj, dispid);
        objrock.Ptr = cref;
        return objrock;
    }

    // The array list: C walks a pointer to the link that points at each node, so it can
    // unlink the node it finds. FindArrayRef returns the node and the node before it.

    private ArrayRef? FindArrayRef(Array? array, out ArrayRef? prev)
    {
        prev = null;
        for (ArrayRef? aptr = Arrays; aptr is not null; prev = aptr, aptr = aptr.Next)
        {
            if (ReferenceEquals(aptr.Array, array))
                return aptr;
        }
        prev = null;
        return null;
    }

    private void UnlinkArrayRef(ArrayRef arref, ArrayRef? prev)
    {
        if (prev is null)
            Arrays = arref.Next;
        else
            prev.Next = arref.Next;
        arref.Next = null;
    }

    private void LinkArrayRef(ArrayRef arref)
    {
        arref.Next = Arrays;
        Arrays = arref;
    }

    /// <summary><c>grab_temp_c_array</c>: a boxed <c>Ptr&lt;byte&gt;</c> (null for a zero length).</summary>
    private object GrabTempCArray(uint addr, uint len, bool passin)
    {
        ArrayRef arref;
        byte[]? arr = null;
        uint ix, addr2;

        if (len != 0)
        {
            arr = new byte[len];
            arref = new ArrayRef
            {
                Array = arr,
                Addr = addr,
                Elemsize = 1,
                Retained = false,
                Len = len,
            };
            LinkArrayRef(arref);

            if (passin)
            {
                for (ix = 0, addr2 = addr; ix < len; ix++, addr2 += 1)
                    arr[ix] = (byte)Mem1(addr2);
            }
        }

        return new Ptr<byte>(arr);
    }

    private void ReleaseTempCArray(object? boxed, uint addr, uint len, bool passout)
    {
        Ptr<byte> arr = boxed is Ptr<byte> p ? p : Ptr<byte>.Null;
        ArrayRef? arref;
        uint ix, val, addr2;

        if (!arr.IsNull)
        {
            arref = FindArrayRef(arr.Array, out ArrayRef? prev);
            if (arref is null)
                FatalError("Unable to re-find array argument in Glk call.");
            if (arref!.Addr != addr || arref.Len != len)
                FatalError("Mismatched array argument in Glk call.");

            if (arref.Retained)
                return;

            UnlinkArrayRef(arref, prev);

            if (passout)
            {
                for (ix = 0, addr2 = addr; ix < len; ix++, addr2 += 1)
                {
                    val = (uint)(sbyte)arr[(int)ix]; // C's char is signed
                    MemW1(addr2, val);
                }
            }
        }
    }

    /// <summary><c>grab_temp_i_array</c>: a boxed <c>Ptr&lt;uint&gt;</c> (null for a zero length).</summary>
    private object GrabTempIArray(uint addr, uint len, bool passin)
    {
        ArrayRef arref;
        uint[]? arr = null;
        uint ix, addr2;

        if (len != 0)
        {
            arr = new uint[len];
            arref = new ArrayRef
            {
                Array = arr,
                Addr = addr,
                Elemsize = 4,
                Retained = false,
                Len = len,
            };
            LinkArrayRef(arref);

            if (passin)
            {
                for (ix = 0, addr2 = addr; ix < len; ix++, addr2 += 4)
                    arr[ix] = Mem4(addr2);
            }
        }

        return new Ptr<uint>(arr);
    }

    private void ReleaseTempIArray(object? boxed, uint addr, uint len, bool passout)
    {
        Ptr<uint> arr = boxed is Ptr<uint> p ? p : Ptr<uint>.Null;
        ArrayRef? arref;
        uint ix, val, addr2;

        if (!arr.IsNull)
        {
            arref = FindArrayRef(arr.Array, out ArrayRef? prev);
            if (arref is null)
                FatalError("Unable to re-find array argument in Glk call.");
            if (arref!.Addr != addr || arref.Len != len)
                FatalError("Mismatched array argument in Glk call.");

            if (arref.Retained)
                return;

            UnlinkArrayRef(arref, prev);

            if (passout)
            {
                for (ix = 0, addr2 = addr; ix < len; ix++, addr2 += 4)
                {
                    val = arr[(int)ix];
                    MemW4(addr2, val);
                }
            }
        }
    }

    // Arrays of Glk objects: C uses void**; here the array has the element type of the
    // class, so that the library receives a Ptr of the type its API takes.

    /// <summary><c>grab_temp_ptr_array</c>: a boxed <c>Ptr</c> of the class's object type.</summary>
    private object GrabTempPtrArray(uint addr, uint len, int objclass, bool passin) => objclass switch
    {
        (int)GiDispatch.gidisp_Class_Window => GrabTempPtrArrayOf<GlkWindow>(addr, len, objclass, passin),
        (int)GiDispatch.gidisp_Class_Stream => GrabTempPtrArrayOf<GlkStream>(addr, len, objclass, passin),
        (int)GiDispatch.gidisp_Class_Fileref => GrabTempPtrArrayOf<GlkFileRef>(addr, len, objclass, passin),
        (int)GiDispatch.gidisp_Class_Schannel => GrabTempPtrArrayOf<GlkSoundChannel>(addr, len, objclass, passin),
        _ => GrabTempPtrArrayOf<GlkObject>(addr, len, objclass, passin),
    };

    private Ptr<T?> GrabTempPtrArrayOf<T>(uint addr, uint len, int objclass, bool passin) where T : GlkObject
    {
        ArrayRef arref;
        T?[]? arr = null;
        uint ix, addr2;

        if (len != 0)
        {
            arr = new T?[len];
            arref = new ArrayRef
            {
                Array = arr,
                Addr = addr,
                Elemsize = 8, // sizeof(void *) on the reference platform
                Retained = false,
                Len = len,
            };
            LinkArrayRef(arref);

            if (passin)
            {
                for (ix = 0, addr2 = addr; ix < len; ix++, addr2 += 4)
                {
                    uint thisval = Mem4(addr2);
                    if (thisval != 0)
                        arr[ix] = (T?)ClassesGet(objclass, thisval);
                    else
                        arr[ix] = null;
                }
            }
        }

        return new Ptr<T?>(arr);
    }

    private void ReleaseTempPtrArray(object? boxed, uint addr, uint len, int objclass, bool passout)
    {
        GlkObject?[]? arr = boxed switch
        {
            Ptr<GlkWindow?> p => p.Array,
            Ptr<GlkStream?> p => p.Array,
            Ptr<GlkFileRef?> p => p.Array,
            Ptr<GlkSoundChannel?> p => p.Array,
            Ptr<GlkObject?> p => p.Array,
            _ => null,
        };
        ArrayRef? arref;
        uint ix, val, addr2;

        if (arr is not null)
        {
            arref = FindArrayRef(arr, out ArrayRef? prev);
            if (arref is null)
                FatalError("Unable to re-find array argument in Glk call.");
            if (arref!.Addr != addr || arref.Len != len)
                FatalError("Mismatched array argument in Glk call.");

            if (arref.Retained)
                return;

            UnlinkArrayRef(arref, prev);

            if (passout)
            {
                for (ix = 0, addr2 = addr; ix < len; ix++, addr2 += 4)
                {
                    GlkObject? opref = arr[ix];
                    if (opref is not null)
                    {
                        DispatchRock objrock = Dispatcher!.GidispatchGetObjrock(opref, (uint)objclass);
                        val = ((ClassRef)objrock.Ptr!).Id;
                    }
                    else
                    {
                        val = 0;
                    }
                    MemW4(addr2, val);
                }
            }
        }
    }

    /// <summary>The element size a retained-array typecode ("&amp;+#!Cn" or "&amp;+#!Iu") names: 1, 4, or 0.</summary>
    private static int TypecodeElemsize(string typecode)
    {
        char ch = typecode.Length > 4 ? typecode[4] : '\0';
        if (ch == 'C')
            return 1;
        if (ch == 'I')
            return 4;
        return 0;
    }

    /// <summary>The native array behind a boxed array pointer the library passes back.</summary>
    private static Array? ArrayOf(object? array) => array switch
    {
        Ptr<byte> p => p.Array,
        Ptr<uint> p => p.Array,
        _ => null,
    };

    private DispatchRock GlulxeRetainedRegister(object array, uint len, string typecode)
    {
        DispatchRock rock = default;
        ArrayRef? arref;
        int elemsize = TypecodeElemsize(typecode);
        Array? native = ArrayOf(array);

        if (elemsize == 0 || native is null)
        {
            rock.Ptr = null;
            return rock;
        }

        arref = FindArrayRef(native, out _);
        if (arref is null)
            FatalError("Unable to re-find array argument in Glk call.");
        if (arref!.Elemsize != elemsize || arref.Len != len)
            FatalError("Mismatched array argument in Glk call.");

        arref.Retained = true;

        rock.Ptr = arref;
        return rock;
    }

    private void GlulxeRetainedUnregister(object array, uint len, string typecode, DispatchRock objrock)
    {
        ArrayRef? arref;
        uint ix, addr2, val;
        int elemsize = TypecodeElemsize(typecode);
        Array? native = ArrayOf(array);

        if (elemsize == 0 || native is null)
            return;

        arref = FindArrayRef(native, out ArrayRef? prev);
        if (arref is null)
            FatalError("Unable to re-find array argument in Glk call.");
        if (arref != objrock.Ptr)
            FatalError("Mismatched array reference in Glk call.");
        if (!arref!.Retained)
            FatalError("Unretained array reference in Glk call.");
        if (arref.Elemsize != elemsize || arref.Len != len)
            FatalError("Mismatched array argument in Glk call.");

        UnlinkArrayRef(arref, prev);

        if (elemsize == 1)
        {
            Ptr<byte> carr = (Ptr<byte>)array;
            for (ix = 0, addr2 = arref.Addr; ix < arref.Len; ix++, addr2 += 1)
            {
                val = (uint)(sbyte)carr[(int)ix]; // C's char is signed
                MemW1(addr2, val);
            }
        }
        else if (elemsize == 4)
        {
            Ptr<uint> iarr = (Ptr<uint>)array;
            for (ix = 0, addr2 = arref.Addr; ix < arref.Len; ix++, addr2 += 4)
            {
                val = iarr[(int)ix];
                MemW4(addr2, val);
            }
        }
    }

    // The autorestore callbacks. CheapGlk never calls them (it cannot autosave), but
    // init_dispatch registers them, so they are ported.

    private long GlulxeArrayLocate(object array, uint len, string typecode, DispatchRock objrock, out int elemsizeref)
    {
        ArrayRef? arref;
        int elemsize = TypecodeElemsize(typecode);
        Array? native = ArrayOf(array);

        if (elemsize == 0 || native is null)
        {
            elemsizeref = 0; // No need to save the array separately
            // C: (unsigned char *)array - memmap, for an array within main memory.
            return array is Ptr<byte> p ? p.Offset : 0;
        }

        arref = FindArrayRef(native, out _);
        if (arref is null)
            FatalError("Unable to re-find array argument in array_locate.");
        if (arref != objrock.Ptr)
            FatalError("Mismatched array reference in array_locate.");
        if (!arref!.Retained)
            FatalError("Unretained array reference in array_locate.");
        if (arref.Elemsize != elemsize || arref.Len != len)
            FatalError("Mismatched array argument in array_locate.");

        elemsizeref = (int)arref.Elemsize;
        return arref.Addr;
    }

    private DispatchRock GlulxeArrayRestore(long bufkey, uint len, string typecode, out object? arrayref)
    {
        DispatchRock rock = default;
        int elemsize = TypecodeElemsize(typecode);

        if (elemsize == 0)
        {
            arrayref = new Ptr<byte>(Memmap, (int)bufkey);
            rock.Ptr = null;
            return rock;
        }

        if (elemsize == 1)
        {
            object cbuf = GrabTempCArray((uint)bufkey, len, false);
            rock = GlulxeRetainedRegister(cbuf, len, typecode);
            arrayref = cbuf;
        }
        else
        {
            object ubuf = GrabTempIArray((uint)bufkey, len, false);
            rock = GlulxeRetainedRegister(ubuf, len, typecode);
            arrayref = ubuf;
        }
        return rock;
    }

    /// <summary><c>set_library_select_hook</c>.</summary>
    internal void SetLibrarySelectHook(Action<uint, uint, uint, uint>? func)
    {
        LibrarySelectHook = func;
    }

    /// <summary>
    /// <c>get_game_id</c>: create a string identifying this game. We use the first 64 bytes
    /// of the memory map, encoded as hex. The buffer gets rewritten on every call, but
    /// that's okay -- the caller is supposed to copy out the result.
    /// </summary>
    private Ptr<byte> GetGameId()
    {
        byte[] buf = GameIdBuf;
        int ix, jx;

        if (Memmap is null)
            return Ptr<byte>.Null;

        for (ix = 0, jx = 0; ix < 64; ix++)
        {
            sbyte ch = (sbyte)Memmap[ix];
            int val = (ch >> 4) & 0x0F;
            buf[jx++] = (byte)((val < 10) ? (val + '0') : (val + 'A' - 10));
            val = ch & 0x0F;
            buf[jx++] = (byte)((val < 10) ? (val + '0') : (val + 'A' - 10));
        }
        buf[jx++] = 0;

        return new Ptr<byte>(buf);
    }
}
#pragma warning restore CA1707
