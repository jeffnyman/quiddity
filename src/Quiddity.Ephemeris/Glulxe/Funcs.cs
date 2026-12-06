// Ported from Glulxe 0.6.1: funcs.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glulxe;

// Function-handling functions. (The profiler is not compiled in, so profile_in and
// profile_out do nothing; the debugger is not, so neither does
// debugger_check_func_breakpoint.)
public sealed partial class Glulxe
{
    /// <summary>
    /// <c>enter_function()</c>: this writes a new call frame onto the stack, at stackptr.
    /// It leaves frameptr pointing to the frame (ie, the original stackptr value.) argc and
    /// argv are an array of arguments. Note that if argc is zero, argv may be NULL.
    /// </summary>
    internal void EnterFunction(uint funcaddr, uint argc, Ptr<uint> argv)
    {
        int ix, jx;
        AccelerationFunc? accelfunc;
        int locallen;
        int functype;
        uint modeaddr, opaddr, val;
        int loctype, locnum;
        uint addr = funcaddr;

        accelfunc = AccelGetFunc(addr);
        if (accelfunc is not null)
        {
            val = accelfunc(argc, argv);
            PopCallstub(val);
            return;
        }

        // Check the Glulx type identifier byte.
        functype = (int)Mem1(addr);
        if (functype != 0xC0 && functype != 0xC1)
        {
            if (functype >= 0xC0 && functype <= 0xDF)
                FatalErrorI("Call to unknown type of function.", addr);
            else
                FatalErrorI("Call to non-function.", addr);
        }
        addr++;

        // Bump the frameptr to the top.
        Frameptr = Stackptr;

        // Go through the function's locals-format list, copying it to the call frame. At
        // the same time, we work out how much space the locals will actually take up.
        // (Including padding.)
        ix = 0;
        locallen = 0;
        while (true)
        {
            // Grab two bytes from the locals-format list. These are unsigned (0..255 range).
            loctype = (int)Mem1(addr);
            addr++;
            locnum = (int)Mem1(addr);
            addr++;

            // Copy them into the call frame.
            StkW1((uint)(Frameptr + 8 + 2 * ix), (uint)loctype);
            StkW1((uint)(Frameptr + 8 + 2 * ix + 1), (uint)locnum);
            ix++;

            // If the type is zero, we're done, except possibly for two more zero bytes in
            // the call frame (to ensure 4-byte alignment.)
            if (loctype == 0)
            {
                // Make sure ix is even.
                if ((ix & 1) != 0)
                {
                    StkW1((uint)(Frameptr + 8 + 2 * ix), 0);
                    StkW1((uint)(Frameptr + 8 + 2 * ix + 1), 0);
                    ix++;
                }
                break;
            }

            // Pad to 4-byte or 2-byte alignment if these locals are 4 or 2 bytes long.
            if (loctype == 4)
            {
                while ((locallen & 3) != 0)
                    locallen++;
            }
            else if (loctype == 2)
            {
                while ((locallen & 1) != 0)
                    locallen++;
            }
            else if (loctype == 1)
            {
                // no padding
            }
            else
            {
                FatalError("Illegal local type in locals-format list.");
            }

            // Add the length of the locals themselves.
            locallen += (loctype * locnum);
        }

        // Pad the locals to 4-byte alignment.
        while ((locallen & 3) != 0)
            locallen++;

        // We now know how long the locals-frame and locals segments are.
        Localsbase = (uint)(Frameptr + 8 + 2 * ix);
        Valstackbase = (uint)(Localsbase + locallen);

        // Test for stack overflow.
        // This really isn't good enough; if the format list overflowed the stack, we've
        // already written outside the stack array. (In the port, the StkW1 checks above
        // would already have stopped with a fatal error.)
        if (Valstackbase >= Stacksize)
            FatalError("Stack overflow in function call.");

        // Fill in the beginning of the stack frame.
        StkW4(Frameptr + 4, (uint)(8 + 2 * ix));
        StkW4(Frameptr, (uint)(8 + 2 * ix + locallen));

        // Set the stackptr and PC.
        Stackptr = Valstackbase;
        Pc = addr;

        // Zero out all the locals.
        for (jx = 0; jx < locallen; jx++)
            StkW1((uint)(Localsbase + jx), 0);

        if (functype == 0xC0)
        {
            // Push the function arguments on the stack. The locals have already been zeroed.
            if (Stackptr + 4 * (argc + 1) >= Stacksize)
                FatalError("Stack overflow in function arguments.");
            for (ix = 0; ix < argc; ix++)
            {
                val = argv[(int)((argc - 1) - (uint)ix)];
                StkW4(Stackptr, val);
                Stackptr += 4;
            }
            StkW4(Stackptr, argc);
            Stackptr += 4;
        }
        else
        {
            // Copy in function arguments. This is a bit gross, since we have to follow the
            // locals format. If there are fewer arguments than locals, that's fine -- we've
            // already zeroed out this space. If there are more arguments than locals, the
            // extras are silently dropped.
            modeaddr = Frameptr + 8;
            opaddr = Localsbase;
            ix = 0;
            while (ix < argc)
            {
                loctype = (int)Stk1(modeaddr);
                modeaddr++;
                locnum = (int)Stk1(modeaddr);
                modeaddr++;
                if (loctype == 0)
                    break;
                if (loctype == 4)
                {
                    while ((opaddr & 3) != 0)
                        opaddr++;
                    while (ix < argc && locnum != 0)
                    {
                        val = argv[ix];
                        StkW4(opaddr, val);
                        opaddr += 4;
                        ix++;
                        locnum--;
                    }
                }
                else if (loctype == 2)
                {
                    while ((opaddr & 1) != 0)
                        opaddr++;
                    while (ix < argc && locnum != 0)
                    {
                        val = argv[ix] & 0xFFFF;
                        StkW2(opaddr, val);
                        opaddr += 2;
                        ix++;
                        locnum--;
                    }
                }
                else if (loctype == 1)
                {
                    while (ix < argc && locnum != 0)
                    {
                        val = argv[ix] & 0xFF;
                        StkW1(opaddr, val);
                        opaddr += 1;
                        ix++;
                        locnum--;
                    }
                }
            }
        }
    }

    /// <summary><c>leave_function()</c>: pop the current call frame off the stack. This is very simple.</summary>
    internal void LeaveFunction()
    {
        Stackptr = Frameptr;
    }

    /// <summary>
    /// <c>push_callstub()</c>: push the magic four values on the stack: result destination,
    /// PC, and frameptr.
    /// </summary>
    internal void PushCallstub(uint desttype, uint destaddr)
    {
        if (Stackptr + 16 > Stacksize)
            FatalError("Stack overflow in callstub.");
        StkW4(Stackptr + 0, desttype);
        StkW4(Stackptr + 4, destaddr);
        StkW4(Stackptr + 8, Pc);
        StkW4(Stackptr + 12, Frameptr);
        Stackptr += 16;
    }

    /// <summary>
    /// <c>pop_callstub()</c>: remove the magic four values from the stack, and use them.
    /// The returnvalue, whatever it is, is put at the result destination; the PC and
    /// frameptr registers are set.
    /// </summary>
    internal void PopCallstub(uint returnvalue)
    {
        uint desttype, destaddr;
        uint newpc, newframeptr;

        if (Stackptr < 16)
            FatalError("Stack underflow in callstub.");
        Stackptr -= 16;

        newframeptr = Stk4(Stackptr + 12);
        newpc = Stk4(Stackptr + 8);
        destaddr = Stk4(Stackptr + 4);
        desttype = Stk4(Stackptr + 0);

        Pc = newpc;
        Frameptr = newframeptr;

        // Recompute valstackbase and localsbase
        Valstackbase = Frameptr + Stk4(Frameptr);
        Localsbase = Frameptr + Stk4(Frameptr + 4);

        switch (desttype)
        {
            case 0x11:
                FatalError("String-terminator call stub at end of function call.");
                break;

            case 0x10:
                // This call stub was pushed during a string-decoding operation! We have to
                // restart it. (Note that the return value is discarded.)
                StreamString(Pc, 0xE1, (int)destaddr);
                break;

            case 0x12:
                // This call stub was pushed during a number-printing operation. Restart
                // that. (Return value discarded.)
                StreamNum((int)Pc, 1, (int)destaddr);
                break;

            case 0x13:
                // This call stub was pushed during a C-string printing operation. We have
                // to restart it. (Note that the return value is discarded.)
                StreamString(Pc, 0xE0, (int)destaddr);
                break;

            case 0x14:
                // This call stub was pushed during a Unicode printing operation. We have to
                // restart it. (Note that the return value is discarded.)
                StreamString(Pc, 0xE2, (int)destaddr);
                break;

            default:
                // We're back in the original frame, so we can store the returnvalue. (If
                // we tried to do this before resetting frameptr, a result destination on
                // the stack would go astray.)
                StoreOperand(desttype, destaddr, returnvalue);
                break;
        }
    }

    /// <summary>
    /// <c>pop_callstub_string()</c>: remove the magic four values, but interpret them as a
    /// string restart state. Returns zero if it's a termination stub, or returns the
    /// restart address. The bitnum is extra. (The C's <c>int *bitnum</c> is an out
    /// parameter here; it is set to 0 where the C leaves it unchanged, which no caller
    /// observes.)
    /// </summary>
    internal uint PopCallstubString(out int bitnum)
    {
        uint desttype, destaddr, newpc;

        bitnum = 0;

        if (Stackptr < 16)
            FatalError("Stack underflow in callstub.");
        Stackptr -= 16;

        newpc = Stk4(Stackptr + 8);
        destaddr = Stk4(Stackptr + 4);
        desttype = Stk4(Stackptr + 0);

        Pc = newpc;

        if (desttype == 0x11)
        {
            return 0;
        }
        if (desttype == 0x10)
        {
            bitnum = (int)destaddr;
            return Pc;
        }

        FatalError("Function-terminator call stub at end of string.");
        return 0;
    }
}
