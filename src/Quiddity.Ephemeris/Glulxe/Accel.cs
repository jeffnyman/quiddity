// Ported from Glulxe 0.6.1: accel.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glulxe;

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    // accel.c: Glulxe code for accelerated functions. ARGS_REVERSED is not defined, so
    // ARG(argv, argc, ix) is argv[ix].

    /// <summary>
    /// <c>ARG_IF_GIVEN</c>: any function can be called with any number of arguments; this
    /// snarfs a given argument, or zero if it wasn't supplied.
    /// </summary>
    private static uint ArgIfGiven(Ptr<uint> argv, uint argc, uint ix) => argc > ix ? argv[(int)ix] : 0;

    // Parameters, set by @accelparam.
    internal uint ClassesTable;     // class object array
    internal uint IndivPropStart;   // first individual prop ID
    internal uint ClassMetaclass;   // "Class" class object
    internal uint ObjectMetaclass;  // "Object" class object
    internal uint RoutineMetaclass; // "Routine" class object
    internal uint StringMetaclass;  // "String" class object
    internal uint Self;             // address of global "self"
    internal uint NumAttrBytes;     // number of attributes / 8
    internal uint CpvStart;         // array of common prop defaults ("cpv__start")

    /// <summary><c>accelentry_t</c>.</summary>
    internal sealed class AccelEntry
    {
        public uint Addr;
        public uint Index;
        public AccelerationFunc? Func;
        public AccelEntry? Next;
    }

    internal const int ACCEL_HASH_SIZE = 511;

    internal AccelEntry?[]? Accelentries;

    internal void InitAccel()
    {
        Accelentries = null;
    }

    internal AccelerationFunc? AccelFindFunc(uint index)
    {
        switch (index)
        {
            case 0: return null; // 0 always means no acceleration
            case 1: return Func1ZRegion;
            case 2: return Func2CpTab;
            case 3: return Func3RaPr;
            case 4: return Func4RlPr;
            case 5: return Func5OcCl;
            case 6: return Func6RvPr;
            case 7: return Func7OpPr;
            case 8: return Func8CpTab;
            case 9: return Func9RaPr;
            case 10: return Func10RlPr;
            case 11: return Func11OcCl;
            case 12: return Func12RvPr;
            case 13: return Func13OpPr;
        }
        return null;
    }

    internal AccelerationFunc? AccelGetFunc(uint addr)
    {
        int bucknum;
        AccelEntry? ptr;

        if (Accelentries is null)
            return null;

        bucknum = (int)(addr % ACCEL_HASH_SIZE);
        for (ptr = Accelentries[bucknum]; ptr is not null; ptr = ptr.Next)
        {
            if (ptr.Addr == addr)
                return ptr.Func;
        }
        return null;
    }

    /// <summary>
    /// <c>accel_iterate_funcs()</c>: iterate the entire acceleration table, calling the
    /// callback for each (non-NULL) entry. This is used only for autosave.
    /// </summary>
    internal void AccelIterateFuncs(Action<uint, uint> func)
    {
        if (Accelentries is null)
            return;

        for (int bucknum = 0; bucknum < ACCEL_HASH_SIZE; bucknum++)
        {
            for (AccelEntry? ptr = Accelentries[bucknum]; ptr is not null; ptr = ptr.Next)
            {
                if (ptr.Func is not null)
                    func(ptr.Index, ptr.Addr);
            }
        }
    }

    internal void AccelSetFunc(uint index, uint addr)
    {
        int bucknum;
        AccelEntry? ptr;
        int functype;
        AccelerationFunc? newFunc;

        // Check the Glulx type identifier byte.
        functype = (int)Mem1(addr);
        if (functype != 0xC0 && functype != 0xC1)
            FatalErrorHandler("Attempt to accelerate non-function.", null, 1, unchecked((int)addr));

        Accelentries ??= new AccelEntry?[ACCEL_HASH_SIZE];

        newFunc = AccelFindFunc(index);
        // Might be NULL, if the index is zero or not recognized.

        bucknum = (int)(addr % ACCEL_HASH_SIZE);
        for (ptr = Accelentries[bucknum]; ptr is not null; ptr = ptr.Next)
        {
            if (ptr.Addr == addr)
                break;
        }
        if (ptr is null)
        {
            if (newFunc is null)
                return; // no need for a new entry
            ptr = new AccelEntry
            {
                Addr = addr,
                Index = 0,
                Func = null,
                Next = Accelentries[bucknum],
            };
            Accelentries[bucknum] = ptr;
        }

        ptr.Index = index;
        ptr.Func = newFunc;
    }

    internal void AccelSetParam(uint index, uint val)
    {
        switch (index)
        {
            case 0: ClassesTable = val; break;
            case 1: IndivPropStart = val; break;
            case 2: ClassMetaclass = val; break;
            case 3: ObjectMetaclass = val; break;
            case 4: RoutineMetaclass = val; break;
            case 5: StringMetaclass = val; break;
            case 6: Self = val; break;
            case 7: NumAttrBytes = val; break;
            case 8: CpvStart = val; break;
        }
    }

    /// <summary>This is used only for autosave.</summary>
    internal uint AccelGetParamCount()
    {
        return 9;
    }

    /// <summary>This is used only for autosave.</summary>
    internal uint AccelGetParam(uint index)
    {
        switch (index)
        {
            case 0: return ClassesTable;
            case 1: return IndivPropStart;
            case 2: return ClassMetaclass;
            case 3: return ObjectMetaclass;
            case 4: return RoutineMetaclass;
            case 5: return StringMetaclass;
            case 6: return Self;
            case 7: return NumAttrBytes;
            case 8: return CpvStart;
            default: return 0;
        }
    }

    private void AccelError(string msg)
    {
        StreamGetIosys(out uint mode, out _);
        if (mode == 2)
        {
            // iosys_Glk
            Glk.PutChar((byte)'\n');
            var cstr = new byte[msg.Length + 1];
            for (int ix = 0; ix < msg.Length; ix++)
                cstr[ix] = (byte)msg[ix]; // the messages are ASCII
            Glk.PutString(new Ptr<byte>(cstr));
            Glk.PutChar((byte)'\n');
        }
        // If we're in iosys_Filter, there's no way to validly call the filter function,
        // and the Glk printing path might throw a fatal error. Just give up.
    }

    private int ObjInClass(uint obj)
    {
        // This checks whether obj is contained in Class, not whether it is a member of Class.
        return Mem4(obj + 13 + NumAttrBytes) == ClassMetaclass ? 1 : 0;
    }

    /// <summary><c>get_prop()</c>: look up a property entry.</summary>
    private uint GetProp(uint obj, uint id)
    {
        uint cla = 0;
        uint prop;
        var callArgv = new uint[2];

        if ((id & 0xFFFF0000) != 0)
        {
            cla = Mem4(ClassesTable + ((id & 0xFFFF) * 4));
            callArgv[0] = obj;
            callArgv[1] = cla;
            if (Func5OcCl(2, new Ptr<uint>(callArgv)) == 0)
                return 0;

            id >>= 16;
            obj = cla;
        }

        callArgv[0] = obj;
        callArgv[1] = id;
        prop = Func2CpTab(2, new Ptr<uint>(callArgv));
        if (prop == 0)
            return 0;

        if (ObjInClass(obj) != 0 && cla == 0)
        {
            if ((id < IndivPropStart) || (id >= IndivPropStart + 8))
                return 0;
        }

        if (Mem4(Self) != obj)
        {
            if ((Mem1(prop + 9) & 1) != 0)
                return 0;
        }
        return prop;
    }

    /// <summary>
    /// <c>get_prop_new()</c>: look up a property entry. This is part of the newer set of
    /// accel functions (8 through 13), which support increasing NUM_ATTR_BYTES. It is
    /// identical to get_prop() except that it calls the new versions of func_5 and func_2.
    /// </summary>
    private uint GetPropNew(uint obj, uint id)
    {
        uint cla = 0;
        uint prop;
        var callArgv = new uint[2];

        if ((id & 0xFFFF0000) != 0)
        {
            cla = Mem4(ClassesTable + ((id & 0xFFFF) * 4));
            callArgv[0] = obj;
            callArgv[1] = cla;
            if (Func11OcCl(2, new Ptr<uint>(callArgv)) == 0)
                return 0;

            id >>= 16;
            obj = cla;
        }

        callArgv[0] = obj;
        callArgv[1] = id;
        prop = Func8CpTab(2, new Ptr<uint>(callArgv));
        if (prop == 0)
            return 0;

        if (ObjInClass(obj) != 0 && cla == 0)
        {
            if ((id < IndivPropStart) || (id >= IndivPropStart + 8))
                return 0;
        }

        if (Mem4(Self) != obj)
        {
            if ((Mem1(prop + 9) & 1) != 0)
                return 0;
        }
        return prop;
    }

    private uint Func1ZRegion(uint argc, Ptr<uint> argv)
    {
        if (argc < 1)
            return 0;
        return ZRegion(argv[0]);
    }

    /// <summary>
    /// The body of func_1_z__region() for one argument. The C calls
    /// <c>func_1_z__region(1, &amp;obj)</c>; this is the same without building the array.
    /// </summary>
    private uint ZRegion(uint addr)
    {
        uint tb;

        if (addr < 36)
            return 0;
        if (addr >= Endmem)
            return 0;

        tb = Mem1(addr);
        if (tb >= 0xE0)
            return 3;
        if (tb >= 0xC0)
            return 2;
        if (tb >= 0x70 && tb <= 0x7F && addr >= Ramstart)
            return 1;
        return 0;
    }

    // The old set of accel functions (2 through 7) are deprecated; they behave badly if
    // the Inform 6 NUM_ATTR_BYTES option (parameter 7) is changed from its default value
    // (7). They will not be removed, but new games should use functions 8 through 13
    // instead.

    private uint Func2CpTab(uint argc, Ptr<uint> argv)
    {
        uint obj;
        uint id;
        uint otab, max;

        obj = ArgIfGiven(argv, argc, 0);
        id = ArgIfGiven(argv, argc, 1);

        if (ZRegion(obj) != 1)
        {
            AccelError("[** Programming error: tried to find the \".\" of (something) **]");
            return 0;
        }

        otab = Mem4(obj + 16);
        if (otab == 0)
            return 0;

        max = Mem4(otab);
        otab += 4;
        // @binarysearch id 2 otab 10 max 0 0 res;
        return BinarySearch(id, 2, otab, 10, max, 0, 0);
    }

    private uint Func3RaPr(uint argc, Ptr<uint> argv)
    {
        uint obj;
        uint id;
        uint prop;

        obj = ArgIfGiven(argv, argc, 0);
        id = ArgIfGiven(argv, argc, 1);

        prop = GetProp(obj, id);
        if (prop == 0)
            return 0;

        return Mem4(prop + 4);
    }

    private uint Func4RlPr(uint argc, Ptr<uint> argv)
    {
        uint obj;
        uint id;
        uint prop;

        obj = ArgIfGiven(argv, argc, 0);
        id = ArgIfGiven(argv, argc, 1);

        prop = GetProp(obj, id);
        if (prop == 0)
            return 0;

        return 4 * Mem2(prop + 2);
    }

    private uint Func5OcCl(uint argc, Ptr<uint> argv)
    {
        uint obj;
        uint cla;
        uint zr, prop, inlist, inlistlen, jx;

        obj = ArgIfGiven(argv, argc, 0);
        cla = ArgIfGiven(argv, argc, 1);

        zr = ZRegion(obj);
        if (zr == 3)
            return (cla == StringMetaclass) ? 1u : 0u;
        if (zr == 2)
            return (cla == RoutineMetaclass) ? 1u : 0u;
        if (zr != 1)
            return 0;

        if (cla == ClassMetaclass)
        {
            if (ObjInClass(obj) != 0)
                return 1;
            if (obj == ClassMetaclass)
                return 1;
            if (obj == StringMetaclass)
                return 1;
            if (obj == RoutineMetaclass)
                return 1;
            if (obj == ObjectMetaclass)
                return 1;
            return 0;
        }
        if (cla == ObjectMetaclass)
        {
            if (ObjInClass(obj) != 0)
                return 0;
            if (obj == ClassMetaclass)
                return 0;
            if (obj == StringMetaclass)
                return 0;
            if (obj == RoutineMetaclass)
                return 0;
            if (obj == ObjectMetaclass)
                return 0;
            return 1;
        }
        if ((cla == StringMetaclass) || (cla == RoutineMetaclass))
            return 0;

        if (ObjInClass(cla) == 0)
        {
            AccelError("[** Programming error: tried to apply 'ofclass' with non-class **]");
            return 0;
        }

        prop = GetProp(obj, 2);
        if (prop == 0)
            return 0;

        inlist = Mem4(prop + 4);
        if (inlist == 0)
            return 0;

        inlistlen = Mem2(prop + 2);
        for (jx = 0; jx < inlistlen; jx++)
        {
            if (Mem4(inlist + (4 * jx)) == cla)
                return 1;
        }
        return 0;
    }

    private uint Func6RvPr(uint argc, Ptr<uint> argv)
    {
        uint id;
        uint addr;

        id = ArgIfGiven(argv, argc, 1);

        addr = Func3RaPr(argc, argv);

        if (addr == 0)
        {
            if ((id > 0) && (id < IndivPropStart))
                return Mem4(CpvStart + (4 * id));

            AccelError("[** Programming error: tried to read (something) **]");
            return 0;
        }

        return Mem4(addr);
    }

    private uint Func7OpPr(uint argc, Ptr<uint> argv)
    {
        uint obj;
        uint id;
        uint zr;

        obj = ArgIfGiven(argv, argc, 0);
        id = ArgIfGiven(argv, argc, 1);

        zr = ZRegion(obj);
        if (zr == 3)
        {
            // print is INDIV_PROP_START+6
            if (id == IndivPropStart + 6)
                return 1;
            // print_to_array is INDIV_PROP_START+7
            if (id == IndivPropStart + 7)
                return 1;
            return 0;
        }
        if (zr == 2)
        {
            // call is INDIV_PROP_START+5
            return (id == IndivPropStart + 5) ? 1u : 0u;
        }
        if (zr != 1)
            return 0;

        if ((id >= IndivPropStart) && (id < IndivPropStart + 8))
        {
            if (ObjInClass(obj) != 0)
                return 1;
        }

        return (Func3RaPr(argc, argv) != 0) ? 1u : 0u;
    }

    // Here are the newer functions, which support changing NUM_ATTR_BYTES. These call
    // get_prop_new() instead of get_prop().

    private uint Func8CpTab(uint argc, Ptr<uint> argv)
    {
        uint obj;
        uint id;
        uint otab, max;

        obj = ArgIfGiven(argv, argc, 0);
        id = ArgIfGiven(argv, argc, 1);

        if (ZRegion(obj) != 1)
        {
            AccelError("[** Programming error: tried to find the \".\" of (something) **]");
            return 0;
        }

        otab = Mem4(obj + unchecked((uint)(4 * (3 + (int)(NumAttrBytes / 4)))));
        if (otab == 0)
            return 0;

        max = Mem4(otab);
        otab += 4;
        // @binarysearch id 2 otab 10 max 0 0 res;
        return BinarySearch(id, 2, otab, 10, max, 0, 0);
    }

    private uint Func9RaPr(uint argc, Ptr<uint> argv)
    {
        uint obj;
        uint id;
        uint prop;

        obj = ArgIfGiven(argv, argc, 0);
        id = ArgIfGiven(argv, argc, 1);

        prop = GetPropNew(obj, id);
        if (prop == 0)
            return 0;

        return Mem4(prop + 4);
    }

    private uint Func10RlPr(uint argc, Ptr<uint> argv)
    {
        uint obj;
        uint id;
        uint prop;

        obj = ArgIfGiven(argv, argc, 0);
        id = ArgIfGiven(argv, argc, 1);

        prop = GetPropNew(obj, id);
        if (prop == 0)
            return 0;

        return 4 * Mem2(prop + 2);
    }

    private uint Func11OcCl(uint argc, Ptr<uint> argv)
    {
        uint obj;
        uint cla;
        uint zr, prop, inlist, inlistlen, jx;

        obj = ArgIfGiven(argv, argc, 0);
        cla = ArgIfGiven(argv, argc, 1);

        zr = ZRegion(obj);
        if (zr == 3)
            return (cla == StringMetaclass) ? 1u : 0u;
        if (zr == 2)
            return (cla == RoutineMetaclass) ? 1u : 0u;
        if (zr != 1)
            return 0;

        if (cla == ClassMetaclass)
        {
            if (ObjInClass(obj) != 0)
                return 1;
            if (obj == ClassMetaclass)
                return 1;
            if (obj == StringMetaclass)
                return 1;
            if (obj == RoutineMetaclass)
                return 1;
            if (obj == ObjectMetaclass)
                return 1;
            return 0;
        }
        if (cla == ObjectMetaclass)
        {
            if (ObjInClass(obj) != 0)
                return 0;
            if (obj == ClassMetaclass)
                return 0;
            if (obj == StringMetaclass)
                return 0;
            if (obj == RoutineMetaclass)
                return 0;
            if (obj == ObjectMetaclass)
                return 0;
            return 1;
        }
        if ((cla == StringMetaclass) || (cla == RoutineMetaclass))
            return 0;

        if (ObjInClass(cla) == 0)
        {
            AccelError("[** Programming error: tried to apply 'ofclass' with non-class **]");
            return 0;
        }

        prop = GetPropNew(obj, 2);
        if (prop == 0)
            return 0;

        inlist = Mem4(prop + 4);
        if (inlist == 0)
            return 0;

        inlistlen = Mem2(prop + 2);
        for (jx = 0; jx < inlistlen; jx++)
        {
            if (Mem4(inlist + (4 * jx)) == cla)
                return 1;
        }
        return 0;
    }

    private uint Func12RvPr(uint argc, Ptr<uint> argv)
    {
        uint id;
        uint addr;

        id = ArgIfGiven(argv, argc, 1);

        addr = Func9RaPr(argc, argv);

        if (addr == 0)
        {
            if ((id > 0) && (id < IndivPropStart))
                return Mem4(CpvStart + (4 * id));

            AccelError("[** Programming error: tried to read (something) **]");
            return 0;
        }

        return Mem4(addr);
    }

    private uint Func13OpPr(uint argc, Ptr<uint> argv)
    {
        uint obj;
        uint id;
        uint zr;

        obj = ArgIfGiven(argv, argc, 0);
        id = ArgIfGiven(argv, argc, 1);

        zr = ZRegion(obj);
        if (zr == 3)
        {
            // print is INDIV_PROP_START+6
            if (id == IndivPropStart + 6)
                return 1;
            // print_to_array is INDIV_PROP_START+7
            if (id == IndivPropStart + 7)
                return 1;
            return 0;
        }
        if (zr == 2)
        {
            // call is INDIV_PROP_START+5
            return (id == IndivPropStart + 5) ? 1u : 0u;
        }
        if (zr != 1)
            return 0;

        if ((id >= IndivPropStart) && (id < IndivPropStart + 8))
        {
            if (ObjInClass(obj) != 0)
                return 1;
        }

        return (Func9RaPr(argc, argv) != 0) ? 1u : 0u;
    }
}
#pragma warning restore CA1707
