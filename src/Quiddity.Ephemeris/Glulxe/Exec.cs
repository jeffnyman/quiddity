// Ported from Glulxe 0.6.1: exec.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glulxe;

// Code for program execution. The main interpreter loop.
//
// The math functions (sinf, expf, powf, ...) are .NET's MathF and Math, which call the C
// runtime's functions: on Linux, glibc's, as the reference does; elsewhere results may
// differ in the last bit. fmodf and fmod are C#'s % on float and double, which is the same
// (exact) operation.
public sealed partial class Glulxe
{
    // A couple of functions which test a pair of glui32 words as a double.
    private static bool DOUBLE_PAIR_ISINF(uint vhi, uint vlo) =>
        (vhi == 0x7FF00000 || vhi == 0xFFF00000) && vlo == 0;

    private static bool DOUBLE_PAIR_ISNAN(uint vhi, uint vlo) =>
        (vhi & 0x7FF00000) == 0x7FF00000 && ((vhi & 0xFFFFF) != 0 || vlo != 0);

    /// <summary>
    /// The C's <c>PerformJump</c> label, which the jumping opcodes of both halves of the
    /// switch go to: returns true if the outermost function has returned, so execution is
    /// done.
    /// </summary>
    private bool PerformJump(uint value)
    {
        if (value == 0 || value == 1)
        {
            // Return from function. This is exactly what happens in return_op, but it's
            // only a few lines of code, so I won't bother with a "goto".
            LeaveFunction();
            if (Stackptr == 0)
            {
                return true;
            }
            PopCallstub(value); // zero or one
        }
        else
        {
            // Branch to a new PC value.
            Pc = (Pc + value - 2);
        }
        return false;
    }

    /// <summary><c>execute_loop()</c>: the main interpreter loop. This repeats until the program is done.</summary>
    internal void ExecuteLoop()
    {
        bool done_executing = false;
        int ix;
        uint opcode;
        OperandList? oplist;
        var inst = new OpArg[MAX_OPERANDS];
        uint value, addr, val0, val1;
        int vals0, vals1;
        Ptr<uint> arglist;
        var arglistfixArray = new uint[3];
        var arglistfix = new Ptr<uint>(arglistfixArray);

        float valf, valf1, valf2;
        uint val0hi, val0lo;
        double vald, vald1, vald2;

        while (!done_executing)
        {
            // profile_tick(): counted even without the profiler (@gestalt CPUTick reads it).
            ProfileOpcount++;
            // (debugger_tick() does nothing: the debugger is not compiled in.)
            // Do OS-specific processing, if appropriate.
            Glk.Tick();
            Ticked?.Invoke();

            // Stash the current opcode's address, in case the interpreter needs to
            // serialize the VM state out-of-band.
            Prevpc = Pc;

            // Fetch the opcode number.
            opcode = Mem1(Pc);
            Pc++;
            if ((opcode & 0x80) != 0)
            {
                // More than one-byte opcode.
                if ((opcode & 0x40) != 0)
                {
                    // Four-byte opcode
                    opcode &= 0x3F;
                    opcode = (opcode << 8) | Mem1(Pc);
                    Pc++;
                    opcode = (opcode << 8) | Mem1(Pc);
                    Pc++;
                    opcode = (opcode << 8) | Mem1(Pc);
                    Pc++;
                }
                else
                {
                    // Two-byte opcode
                    opcode &= 0x7F;
                    opcode = (opcode << 8) | Mem1(Pc);
                    Pc++;
                }
            }

            // Now we have an opcode number.

            // Fetch the structure that describes how the operands for this opcode are
            // arranged. This is an immutable, static object.
            if (opcode < 0x80)
                oplist = FastOperandlist[opcode];
            else
                oplist = LookupOperandlist(opcode);

            if (oplist is null)
            {
                FatalErrorI("Encountered unknown opcode.", opcode);
                return;
            }

            // Based on the oplist structure, load the actual operand values into inst. This
            // moves the PC up to the end of the instruction.
            ParseOperands(inst, oplist);

            // Perform the opcode. This switch statement is split in two, based on some
            // paranoid suspicions about the ability of compilers to optimize large-range
            // switches. Ignore that.

            if (opcode < 0x80)
            {
                switch (opcode)
                {
                    case op_nop:
                        break;

                    case op_add:
                        value = inst[0].Value + inst[1].Value;
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_sub:
                        value = inst[0].Value - inst[1].Value;
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_mul:
                        value = inst[0].Value * inst[1].Value;
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_div:
                        vals0 = (int)inst[0].Value;
                        vals1 = (int)inst[1].Value;
                        if (vals1 == 0)
                            FatalError("Division by zero.");
                        // Since C doesn't guarantee the results of division of negative
                        // numbers, we carefully convert everything to positive values first.
                        // They have to be unsigned values, too, otherwise the 0x80000000
                        // case goes wonky.
                        if (vals0 < 0)
                        {
                            val0 = 0u - (uint)vals0;
                            if (vals1 < 0)
                            {
                                val1 = 0u - (uint)vals1;
                                value = val0 / val1;
                            }
                            else
                            {
                                val1 = (uint)vals1;
                                value = 0u - (val0 / val1);
                            }
                        }
                        else
                        {
                            val0 = (uint)vals0;
                            if (vals1 < 0)
                            {
                                val1 = 0u - (uint)vals1;
                                value = 0u - (val0 / val1);
                            }
                            else
                            {
                                val1 = (uint)vals1;
                                value = val0 / val1;
                            }
                        }
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_mod:
                        vals0 = (int)inst[0].Value;
                        vals1 = (int)inst[1].Value;
                        if (vals1 == 0)
                            FatalError("Division by zero doing remainder.");
                        if (vals1 < 0)
                        {
                            val1 = 0u - (uint)vals1;
                        }
                        else
                        {
                            val1 = (uint)vals1;
                        }
                        if (vals0 < 0)
                        {
                            val0 = 0u - (uint)vals0;
                            value = 0u - (val0 % val1);
                        }
                        else
                        {
                            val0 = (uint)vals0;
                            value = val0 % val1;
                        }
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_neg:
                        vals0 = (int)inst[0].Value;
                        value = 0u - (uint)vals0;
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;

                    case op_bitand:
                        value = (inst[0].Value & inst[1].Value);
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_bitor:
                        value = (inst[0].Value | inst[1].Value);
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_bitxor:
                        value = (inst[0].Value ^ inst[1].Value);
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_bitnot:
                        value = ~(inst[0].Value);
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;

                    case op_shiftl:
                        vals0 = (int)inst[1].Value;
                        if (vals0 < 0 || vals0 >= 32)
                            value = 0;
                        else
                            value = inst[0].Value << vals0;
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_ushiftr:
                        vals0 = (int)inst[1].Value;
                        if (vals0 < 0 || vals0 >= 32)
                            value = 0;
                        else
                            value = inst[0].Value >> vals0;
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_sshiftr:
                        vals0 = (int)inst[1].Value;
                        if (vals0 < 0 || vals0 >= 32)
                        {
                            if ((inst[0].Value & 0x80000000) != 0)
                                value = 0xFFFFFFFF;
                            else
                                value = 0;
                        }
                        else
                        {
                            // (C# guarantees that right-shifting a signed value replicates
                            // the sign bit, as the C assumes.)
                            value = (uint)((int)inst[0].Value >> vals0);
                        }
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;

                    case op_jump:
                        value = inst[0].Value;
                        done_executing = PerformJump(value);
                        break;

                    case op_jz:
                        if (inst[0].Value == 0)
                        {
                            value = inst[1].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jnz:
                        if (inst[0].Value != 0)
                        {
                            value = inst[1].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jeq:
                        if (inst[0].Value == inst[1].Value)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jne:
                        if (inst[0].Value != inst[1].Value)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jlt:
                        vals0 = (int)inst[0].Value;
                        vals1 = (int)inst[1].Value;
                        if (vals0 < vals1)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jgt:
                        vals0 = (int)inst[0].Value;
                        vals1 = (int)inst[1].Value;
                        if (vals0 > vals1)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jle:
                        vals0 = (int)inst[0].Value;
                        vals1 = (int)inst[1].Value;
                        if (vals0 <= vals1)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jge:
                        vals0 = (int)inst[0].Value;
                        vals1 = (int)inst[1].Value;
                        if (vals0 >= vals1)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jltu:
                        val0 = inst[0].Value;
                        val1 = inst[1].Value;
                        if (val0 < val1)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jgtu:
                        val0 = inst[0].Value;
                        val1 = inst[1].Value;
                        if (val0 > val1)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jleu:
                        val0 = inst[0].Value;
                        val1 = inst[1].Value;
                        if (val0 <= val1)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jgeu:
                        val0 = inst[0].Value;
                        val1 = inst[1].Value;
                        if (val0 >= val1)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;

                    case op_call:
                        value = inst[1].Value;
                        arglist = PopArguments(value, 0);
                        PushCallstub(inst[2].Desttype, inst[2].Value);
                        EnterFunction(inst[0].Value, value, arglist);
                        break;
                    case op_return:
                        LeaveFunction();
                        if (Stackptr == 0)
                        {
                            done_executing = true;
                            break;
                        }
                        PopCallstub(inst[0].Value);
                        break;
                    case op_tailcall:
                        value = inst[1].Value;
                        arglist = PopArguments(value, 0);
                        LeaveFunction();
                        EnterFunction(inst[0].Value, value, arglist);
                        break;

                    case op_catch:
                        PushCallstub(inst[0].Desttype, inst[0].Value);
                        value = inst[1].Value;
                        val0 = Stackptr;
                        StoreOperand(inst[0].Desttype, inst[0].Value, val0);
                        done_executing = PerformJump(value);
                        break;
                    case op_throw:
                        value = inst[0].Value;
                        Stackptr = inst[1].Value;
                        PopCallstub(value);
                        break;

                    case op_copy:
                        value = inst[0].Value;
                        // (TOLERATE_SUPERGLUS_BUG is not defined.)
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_copys:
                        value = inst[0].Value;
                        StoreOperandS(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_copyb:
                        value = inst[0].Value;
                        StoreOperandB(inst[1].Desttype, inst[1].Value, value);
                        break;

                    case op_sexs:
                        val0 = inst[0].Value;
                        if ((val0 & 0x8000) != 0)
                            val0 |= 0xFFFF0000;
                        else
                            val0 &= 0x0000FFFF;
                        StoreOperand(inst[1].Desttype, inst[1].Value, val0);
                        break;
                    case op_sexb:
                        val0 = inst[0].Value;
                        if ((val0 & 0x80) != 0)
                            val0 |= 0xFFFFFF00;
                        else
                            val0 &= 0x000000FF;
                        StoreOperand(inst[1].Desttype, inst[1].Value, val0);
                        break;

                    case op_aload:
                        value = inst[0].Value;
                        value += 4 * inst[1].Value;
                        val0 = Mem4(value);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0);
                        break;
                    case op_aloads:
                        value = inst[0].Value;
                        value += 2 * inst[1].Value;
                        val0 = Mem2(value);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0);
                        break;
                    case op_aloadb:
                        value = inst[0].Value;
                        value += inst[1].Value;
                        val0 = Mem1(value);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0);
                        break;
                    case op_aloadbit:
                        value = inst[0].Value;
                        vals0 = (int)inst[1].Value;
                        val1 = (uint)(vals0 & 7);
                        if (vals0 >= 0)
                            value += (uint)(vals0 >> 3);
                        else
                            value -= (uint)(1 + ((-1 - vals0) >> 3));
                        if ((Mem1(value) & (1u << (int)val1)) != 0)
                            val0 = 1;
                        else
                            val0 = 0;
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0);
                        break;

                    case op_astore:
                        value = inst[0].Value;
                        value += 4 * inst[1].Value;
                        val0 = inst[2].Value;
                        MemW4(value, val0);
                        break;
                    case op_astores:
                        value = inst[0].Value;
                        value += 2 * inst[1].Value;
                        val0 = inst[2].Value;
                        MemW2(value, val0);
                        break;
                    case op_astoreb:
                        value = inst[0].Value;
                        value += inst[1].Value;
                        val0 = inst[2].Value;
                        MemW1(value, val0);
                        break;
                    case op_astorebit:
                        value = inst[0].Value;
                        vals0 = (int)inst[1].Value;
                        val1 = (uint)(vals0 & 7);
                        if (vals0 >= 0)
                            value += (uint)(vals0 >> 3);
                        else
                            value -= (uint)(1 + ((-1 - vals0) >> 3));
                        val0 = Mem1(value);
                        if (inst[2].Value != 0)
                            val0 |= (1u << (int)val1);
                        else
                            val0 &= ~(1u << (int)val1);
                        MemW1(value, val0);
                        break;

                    case op_stkcount:
                        value = (Stackptr - Valstackbase) / 4;
                        StoreOperand(inst[0].Desttype, inst[0].Value, value);
                        break;
                    case op_stkpeek:
                        vals0 = (int)(inst[0].Value * 4);
                        if (vals0 < 0 || (uint)vals0 >= (Stackptr - Valstackbase))
                            FatalError("Stkpeek outside current stack range.");
                        value = Stk4(Stackptr - (uint)(vals0 + 4));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_stkswap:
                        if (Stackptr < Valstackbase + 8)
                        {
                            FatalError("Stack underflow in stkswap.");
                        }
                        val0 = Stk4(Stackptr - 4);
                        val1 = Stk4(Stackptr - 8);
                        StkW4(Stackptr - 4, val1);
                        StkW4(Stackptr - 8, val0);
                        break;
                    case op_stkcopy:
                        vals0 = (int)inst[0].Value;
                        if (vals0 < 0)
                            FatalError("Negative operand in stkcopy.");
                        if (vals0 == 0)
                            break;
                        if (Stackptr < Valstackbase + (uint)(vals0 * 4))
                            FatalError("Stack underflow in stkcopy.");
                        if (Stackptr + (uint)(vals0 * 4) > Stacksize)
                            FatalError("Stack overflow in stkcopy.");
                        addr = Stackptr - (uint)(vals0 * 4);
                        for (ix = 0; ix < vals0; ix++)
                        {
                            value = Stk4(addr + (uint)(ix * 4));
                            StkW4(Stackptr + (uint)(ix * 4), value);
                        }
                        Stackptr += (uint)(vals0 * 4);
                        break;
                    case op_stkroll:
                        vals0 = (int)inst[0].Value;
                        vals1 = (int)inst[1].Value;
                        if (vals0 < 0)
                            FatalError("Negative operand in stkroll.");
                        if (Stackptr < Valstackbase + (uint)(vals0 * 4))
                            FatalError("Stack underflow in stkroll.");
                        if (vals0 == 0)
                            break;
                        // The following is a bit ugly. We want to do vals1 = vals0-vals1,
                        // because rolling down is sort of easier than rolling up. But we
                        // also want to take the result mod vals0. The % operator is annoying
                        // for negative numbers, so we need to do this in two cases.
                        if (vals1 > 0)
                        {
                            vals1 = vals1 % vals0;
                            vals1 = (vals0) - vals1;
                        }
                        else
                        {
                            // (The C computes this in unsigned arithmetic.)
                            vals1 = (int)((0u - (uint)vals1) % (uint)vals0);
                        }
                        if (vals1 == 0)
                            break;
                        addr = Stackptr - (uint)(vals0 * 4);
                        for (ix = 0; ix < vals1; ix++)
                        {
                            value = Stk4(addr + (uint)(ix * 4));
                            StkW4(Stackptr + (uint)(ix * 4), value);
                        }
                        for (ix = 0; ix < vals0; ix++)
                        {
                            value = Stk4(addr + (uint)((vals1 + ix) * 4));
                            StkW4(addr + (uint)(ix * 4), value);
                        }
                        break;

                    case op_streamchar:
                        value = inst[0].Value & 0xFF;
                        StreamCharHandler!((byte)value);
                        break;
                    case op_streamunichar:
                        value = inst[0].Value;
                        StreamUnicharHandler!(value);
                        break;
                    case op_streamnum:
                        vals0 = (int)inst[0].Value;
                        StreamNum(vals0, 0, 0);
                        break;
                    case op_streamstr:
                        StreamString(inst[0].Value, 0, 0);
                        break;

                    default:
                        FatalErrorI("Executed unknown opcode.", opcode);
                        break;
                }
            }
            else
            {
                switch (opcode)
                {
                    case op_gestalt:
                        value = DoGestalt(inst[0].Value, inst[1].Value);
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;

                    case op_debugtrap:
                        // (The debugger is not compiled in.)
                        FatalErrorI("user debugtrap encountered.", inst[0].Value);
                        break;

                    case op_jumpabs:
                        Pc = inst[0].Value;
                        break;

                    case op_callf:
                        PushCallstub(inst[1].Desttype, inst[1].Value);
                        EnterFunction(inst[0].Value, 0, arglistfix);
                        break;
                    case op_callfi:
                        arglistfixArray[0] = inst[1].Value;
                        PushCallstub(inst[2].Desttype, inst[2].Value);
                        EnterFunction(inst[0].Value, 1, arglistfix);
                        break;
                    case op_callfii:
                        arglistfixArray[0] = inst[1].Value;
                        arglistfixArray[1] = inst[2].Value;
                        PushCallstub(inst[3].Desttype, inst[3].Value);
                        EnterFunction(inst[0].Value, 2, arglistfix);
                        break;
                    case op_callfiii:
                        arglistfixArray[0] = inst[1].Value;
                        arglistfixArray[1] = inst[2].Value;
                        arglistfixArray[2] = inst[3].Value;
                        PushCallstub(inst[4].Desttype, inst[4].Value);
                        EnterFunction(inst[0].Value, 3, arglistfix);
                        break;

                    case op_getmemsize:
                        StoreOperand(inst[0].Desttype, inst[0].Value, Endmem);
                        break;
                    case op_setmemsize:
                        value = ChangeMemsize(inst[0].Value, 0);
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;

                    case op_getstringtbl:
                        value = StreamGetTable();
                        StoreOperand(inst[0].Desttype, inst[0].Value, value);
                        break;
                    case op_setstringtbl:
                        StreamSetTable(inst[0].Value);
                        break;

                    case op_getiosys:
                        StreamGetIosys(out val0, out val1);
                        StoreOperand(inst[0].Desttype, inst[0].Value, val0);
                        StoreOperand(inst[1].Desttype, inst[1].Value, val1);
                        break;
                    case op_setiosys:
                        StreamSetIosys(inst[0].Value, inst[1].Value);
                        break;

                    case op_glk:
                        value = inst[1].Value;
                        arglist = PopArguments(value, 0);
                        val0 = PerformGlk(inst[0].Value, value, arglist);
                        // (TOLERATE_SUPERGLUS_BUG is not defined.)
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0);
                        break;

                    case op_random:
                        vals0 = (int)inst[0].Value;
                        if (vals0 == 0)
                            value = GlulxRandom();
                        else if (vals0 >= 1)
                            value = GlulxRandom() % (uint)vals0;
                        else
                            value = 0u - (GlulxRandom() % (0u - (uint)vals0));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_setrandom:
                        GlulxSetrandom(inst[0].Value);
                        break;

                    case op_verify:
                        value = PerformVerify();
                        StoreOperand(inst[0].Desttype, inst[0].Value, value);
                        break;

                    case op_restart:
                        VmRestart();
                        break;

                    case op_protect:
                        val0 = inst[0].Value;
                        val1 = val0 + inst[1].Value;
                        if (val0 == val1)
                        {
                            val0 = 0;
                            val1 = 0;
                        }
                        Protectstart = val0;
                        Protectend = val1;
                        break;

                    case op_save:
                        PushCallstub(inst[1].Desttype, inst[1].Value);
                        value = PerformSave(FindStreamById(inst[0].Value));
                        PopCallstub(value);
                        break;

                    case op_restore:
                        value = PerformRestore(FindStreamById(inst[0].Value), 0);
                        if (value == 0)
                        {
                            // We've succeeded, and the stack now contains the callstub saved
                            // during saveundo. Ignore this opcode's operand.
                            value = 0xFFFFFFFF;
                            PopCallstub(value);
                        }
                        else
                        {
                            // We've failed, so we must store the failure in this opcode's
                            // operand.
                            StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        }
                        break;

                    case op_saveundo:
                        PushCallstub(inst[0].Desttype, inst[0].Value);
                        value = PerformSaveundo();
                        PopCallstub(value);
                        break;

                    case op_restoreundo:
                        value = PerformRestoreundo();
                        if (value == 0)
                        {
                            // We've succeeded, and the stack now contains the callstub saved
                            // during saveundo. Ignore this opcode's operand.
                            value = 0xFFFFFFFF;
                            PopCallstub(value);
                        }
                        else
                        {
                            // We've failed, so we must store the failure in this opcode's
                            // operand.
                            StoreOperand(inst[0].Desttype, inst[0].Value, value);
                        }
                        break;

                    case op_hasundo:
                        value = HasUndo();
                        StoreOperand(inst[0].Desttype, inst[0].Value, value);
                        break;

                    case op_discardundo:
                        DiscardUndo();
                        break;

                    case op_quit:
                        done_executing = true;
                        break;

                    case op_linearsearch:
                        value = LinearSearch(inst[0].Value, inst[1].Value, inst[2].Value,
                            inst[3].Value, inst[4].Value, inst[5].Value, inst[6].Value);
                        StoreOperand(inst[7].Desttype, inst[7].Value, value);
                        break;
                    case op_binarysearch:
                        value = BinarySearch(inst[0].Value, inst[1].Value, inst[2].Value,
                            inst[3].Value, inst[4].Value, inst[5].Value, inst[6].Value);
                        StoreOperand(inst[7].Desttype, inst[7].Value, value);
                        break;
                    case op_linkedsearch:
                        value = LinkedSearch(inst[0].Value, inst[1].Value, inst[2].Value,
                            inst[3].Value, inst[4].Value, inst[5].Value);
                        StoreOperand(inst[6].Desttype, inst[6].Value, value);
                        break;

                    case op_mzero:
                        {
                            uint lx;
                            uint count = inst[0].Value;
                            addr = inst[1].Value;
                            for (lx = 0; lx < count; lx++, addr++)
                            {
                                MemW1(addr, 0);
                            }
                        }
                        break;
                    case op_mcopy:
                        {
                            uint lx;
                            uint count = inst[0].Value;
                            uint addrsrc = inst[1].Value;
                            uint addrdest = inst[2].Value;
                            if (addrdest < addrsrc)
                            {
                                for (lx = 0; lx < count; lx++, addrsrc++, addrdest++)
                                {
                                    value = Mem1(addrsrc);
                                    MemW1(addrdest, value);
                                }
                            }
                            else
                            {
                                addrsrc += (count - 1);
                                addrdest += (count - 1);
                                for (lx = 0; lx < count; lx++, addrsrc--, addrdest--)
                                {
                                    value = Mem1(addrsrc);
                                    MemW1(addrdest, value);
                                }
                            }
                        }
                        break;
                    case op_malloc:
                        value = HeapAlloc(inst[0].Value);
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_mfree:
                        HeapFree(inst[0].Value);
                        break;

                    case op_accelfunc:
                        AccelSetFunc(inst[0].Value, inst[1].Value);
                        break;
                    case op_accelparam:
                        AccelSetParam(inst[0].Value, inst[1].Value);
                        break;

                    // FLOAT_SUPPORT

                    case op_numtof:
                        vals0 = (int)inst[0].Value;
                        value = EncodeFloat((float)vals0);
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_ftonumz:
                        valf = DecodeFloat(inst[0].Value);
                        if (!float.IsNegative(valf))
                        {
                            if (float.IsNaN(valf) || float.IsInfinity(valf) || (valf > 2147483647.0))
                                vals0 = 0x7FFFFFFF;
                            else
                                vals0 = (int)MathF.Truncate(valf);
                        }
                        else
                        {
                            if (float.IsNaN(valf) || float.IsInfinity(valf) || (valf < -2147483647.0))
                                vals0 = int.MinValue; // 0x80000000
                            else
                                vals0 = (int)MathF.Truncate(valf);
                        }
                        StoreOperand(inst[1].Desttype, inst[1].Value, (uint)vals0);
                        break;
                    case op_ftonumn:
                        valf = DecodeFloat(inst[0].Value);
                        if (!float.IsNegative(valf))
                        {
                            if (float.IsNaN(valf) || float.IsInfinity(valf) || (valf > 2147483647.0))
                                vals0 = 0x7FFFFFFF;
                            else
                                vals0 = (int)MathF.Round(valf, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            if (float.IsNaN(valf) || float.IsInfinity(valf) || (valf < -2147483647.0))
                                vals0 = int.MinValue; // 0x80000000
                            else
                                vals0 = (int)MathF.Round(valf, MidpointRounding.AwayFromZero);
                        }
                        StoreOperand(inst[1].Desttype, inst[1].Value, (uint)vals0);
                        break;

                    case op_fadd:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        value = EncodeFloat(valf1 + valf2);
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_fsub:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        value = EncodeFloat(valf1 - valf2);
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_fmul:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        value = EncodeFloat(valf1 * valf2);
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;
                    case op_fdiv:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        value = EncodeFloat(valf1 / valf2);
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;

                    case op_fmod:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        valf = valf1 % valf2; // fmodf
                        val0 = EncodeFloat(valf);
                        val1 = EncodeFloat((valf1 - valf) / valf2);
                        if (val1 == 0x0 || val1 == 0x80000000)
                        {
                            // When the quotient is zero, the sign has been lost in the
                            // shuffle. We'll set that by hand, based on the original
                            // arguments.
                            val1 = (inst[0].Value ^ inst[1].Value) & 0x80000000;
                        }
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val1);
                        break;

                    case op_floor:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Floor(valf));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_ceil:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Ceiling(valf));
                        if (value == 0x0 || value == 0x80000000)
                        {
                            // When the result is zero, the sign may have been lost in the
                            // shuffle. (This is a bug in some C libraries.) We'll set the
                            // sign by hand, based on the original argument.
                            value = inst[0].Value & 0x80000000;
                        }
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;

                    case op_sqrt:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Sqrt(valf));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_log:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Log(valf));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_exp:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Exp(valf));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_pow:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        value = EncodeFloat(GlulxPowf(valf1, valf2));
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;

                    case op_sin:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Sin(valf));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_cos:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Cos(valf));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_tan:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Tan(valf));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_asin:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Asin(valf));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_acos:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Acos(valf));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_atan:
                        valf = DecodeFloat(inst[0].Value);
                        value = EncodeFloat(MathF.Atan(valf));
                        StoreOperand(inst[1].Desttype, inst[1].Value, value);
                        break;
                    case op_atan2:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        value = EncodeFloat(MathF.Atan2(valf1, valf2));
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;

                    case op_jisinf:
                        // Infinity is well-defined, so we don't bother to convert to float.
                        val0 = inst[0].Value;
                        if (val0 == 0x7F800000 || val0 == 0xFF800000)
                        {
                            value = inst[1].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jisnan:
                        // NaN is well-defined, so we don't bother to convert to float.
                        val0 = inst[0].Value;
                        if ((val0 & 0x7F800000) == 0x7F800000 && (val0 & 0x007FFFFF) != 0)
                        {
                            value = inst[1].Value;
                            done_executing = PerformJump(value);
                        }
                        break;

                    case op_jfeq:
                        if ((inst[2].Value & 0x7F800000) == 0x7F800000 && (inst[2].Value & 0x007FFFFF) != 0)
                        {
                            // The delta is NaN, which can never match.
                            val0 = 0;
                        }
                        else if ((inst[0].Value == 0x7F800000 || inst[0].Value == 0xFF800000)
                            && (inst[1].Value == 0x7F800000 || inst[1].Value == 0xFF800000))
                        {
                            // Both are infinite. Opposite infinities are never equal, even if
                            // the difference is infinite, so this is easy.
                            val0 = (inst[0].Value == inst[1].Value) ? 1u : 0u;
                        }
                        else
                        {
                            valf1 = DecodeFloat(inst[1].Value) - DecodeFloat(inst[0].Value);
                            valf2 = MathF.Abs(DecodeFloat(inst[2].Value));
                            val0 = (valf1 <= valf2 && valf1 >= -valf2) ? 1u : 0u;
                        }
                        if (val0 != 0)
                        {
                            value = inst[3].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jfne:
                        if ((inst[2].Value & 0x7F800000) == 0x7F800000 && (inst[2].Value & 0x007FFFFF) != 0)
                        {
                            // The delta is NaN, which can never match.
                            val0 = 0;
                        }
                        else if ((inst[0].Value == 0x7F800000 || inst[0].Value == 0xFF800000)
                            && (inst[1].Value == 0x7F800000 || inst[1].Value == 0xFF800000))
                        {
                            // Both are infinite. Opposite infinities are never equal, even if
                            // the difference is infinite, so this is easy.
                            val0 = (inst[0].Value == inst[1].Value) ? 1u : 0u;
                        }
                        else
                        {
                            valf1 = DecodeFloat(inst[1].Value) - DecodeFloat(inst[0].Value);
                            valf2 = MathF.Abs(DecodeFloat(inst[2].Value));
                            val0 = (valf1 <= valf2 && valf1 >= -valf2) ? 1u : 0u;
                        }
                        if (val0 == 0)
                        {
                            value = inst[3].Value;
                            done_executing = PerformJump(value);
                        }
                        break;

                    case op_jflt:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        if (valf1 < valf2)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jfgt:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        if (valf1 > valf2)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jfle:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        if (valf1 <= valf2)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jfge:
                        valf1 = DecodeFloat(inst[0].Value);
                        valf2 = DecodeFloat(inst[1].Value);
                        if (valf1 >= valf2)
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;

                    // DOUBLE_SUPPORT

                    case op_numtod:
                        vals0 = (int)inst[0].Value;
                        EncodeDouble((double)vals0, out val0hi, out val0lo);
                        StoreOperand(inst[1].Desttype, inst[1].Value, val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0hi);
                        break;
                    case op_dtonumz:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        if (!double.IsNegative(vald))
                        {
                            if (double.IsNaN(vald) || double.IsInfinity(vald) || (vald > 2147483647.0))
                                vals0 = 0x7FFFFFFF;
                            else
                                vals0 = (int)Math.Truncate(vald);
                        }
                        else
                        {
                            if (double.IsNaN(vald) || double.IsInfinity(vald) || (vald < -2147483647.0))
                                vals0 = int.MinValue; // 0x80000000
                            else
                                vals0 = (int)Math.Truncate(vald);
                        }
                        StoreOperand(inst[2].Desttype, inst[2].Value, (uint)vals0);
                        break;
                    case op_dtonumn:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        if (!double.IsNegative(vald))
                        {
                            if (double.IsNaN(vald) || double.IsInfinity(vald) || (vald > 2147483647.0))
                                vals0 = 0x7FFFFFFF;
                            else
                                vals0 = (int)Math.Round(vald, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            if (double.IsNaN(vald) || double.IsInfinity(vald) || (vald < -2147483647.0))
                                vals0 = int.MinValue; // 0x80000000
                            else
                                vals0 = (int)Math.Round(vald, MidpointRounding.AwayFromZero);
                        }
                        StoreOperand(inst[2].Desttype, inst[2].Value, (uint)vals0);
                        break;
                    case op_ftod:
                        valf = DecodeFloat(inst[0].Value);
                        EncodeDouble((double)valf, out val0hi, out val0lo);
                        StoreOperand(inst[1].Desttype, inst[1].Value, val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0hi);
                        break;
                    case op_dtof:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        value = EncodeFloat((float)vald);
                        StoreOperand(inst[2].Desttype, inst[2].Value, value);
                        break;

                    case op_dadd:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        EncodeDouble(vald1 + vald2, out val0hi, out val0lo);
                        StoreOperand(inst[4].Desttype, inst[4].Value, val0lo);
                        StoreOperand(inst[5].Desttype, inst[5].Value, val0hi);
                        break;
                    case op_dsub:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        EncodeDouble(vald1 - vald2, out val0hi, out val0lo);
                        StoreOperand(inst[4].Desttype, inst[4].Value, val0lo);
                        StoreOperand(inst[5].Desttype, inst[5].Value, val0hi);
                        break;
                    case op_dmul:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        EncodeDouble(vald1 * vald2, out val0hi, out val0lo);
                        StoreOperand(inst[4].Desttype, inst[4].Value, val0lo);
                        StoreOperand(inst[5].Desttype, inst[5].Value, val0hi);
                        break;
                    case op_ddiv:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        EncodeDouble(vald1 / vald2, out val0hi, out val0lo);
                        StoreOperand(inst[4].Desttype, inst[4].Value, val0lo);
                        StoreOperand(inst[5].Desttype, inst[5].Value, val0hi);
                        break;

                    case op_dmodr:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        vald = vald1 % vald2; // fmod
                        EncodeDouble(vald, out val0hi, out val0lo);
                        StoreOperand(inst[4].Desttype, inst[4].Value, val0lo);
                        StoreOperand(inst[5].Desttype, inst[5].Value, val0hi);
                        break;
                    case op_dmodq:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        vald = vald1 % vald2; // fmod
                        vald = (vald1 - vald) / vald2;
                        EncodeDouble(vald, out val0hi, out val0lo);
                        if ((val0hi == 0x0 || val0hi == 0x80000000) && val0lo == 0x0)
                        {
                            // When the quotient is zero, the sign has been lost in the
                            // shuffle. We'll set that by hand, based on the original
                            // arguments.
                            val0hi = (inst[0].Value ^ inst[2].Value) & 0x80000000;
                        }
                        StoreOperand(inst[4].Desttype, inst[4].Value, val0lo);
                        StoreOperand(inst[5].Desttype, inst[5].Value, val0hi);
                        break;

                    case op_dfloor:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Floor(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;
                    case op_dceil:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Ceiling(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;

                    case op_dsqrt:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Sqrt(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;
                    case op_dlog:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Log(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;
                    case op_dexp:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Exp(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;
                    case op_dpow:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        EncodeDouble(GlulxPow(vald1, vald2), out val0hi, out val0lo);
                        StoreOperand(inst[4].Desttype, inst[4].Value, val0lo);
                        StoreOperand(inst[5].Desttype, inst[5].Value, val0hi);
                        break;

                    case op_dsin:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Sin(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;
                    case op_dcos:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Cos(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;
                    case op_dtan:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Tan(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;
                    case op_dasin:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Asin(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;
                    case op_dacos:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Acos(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;
                    case op_datan:
                        vald = DecodeDouble(inst[0].Value, inst[1].Value);
                        EncodeDouble(Math.Atan(vald), out val0hi, out val0lo);
                        StoreOperand(inst[2].Desttype, inst[2].Value, val0lo);
                        StoreOperand(inst[3].Desttype, inst[3].Value, val0hi);
                        break;
                    case op_datan2:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        vald = Math.Atan2(vald1, vald2);
                        EncodeDouble(vald, out val0hi, out val0lo);
                        StoreOperand(inst[4].Desttype, inst[4].Value, val0lo);
                        StoreOperand(inst[5].Desttype, inst[5].Value, val0hi);
                        break;

                    case op_jdisinf:
                        // Infinity is well-defined, so we don't bother to convert to float.
                        val0 = inst[0].Value;
                        val1 = inst[1].Value;
                        if (DOUBLE_PAIR_ISINF(val0, val1))
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jdisnan:
                        // NaN is well-defined, so we don't bother to convert to float.
                        val0 = inst[0].Value;
                        val1 = inst[1].Value;
                        if (DOUBLE_PAIR_ISNAN(val0, val1))
                        {
                            value = inst[2].Value;
                            done_executing = PerformJump(value);
                        }
                        break;

                    case op_jdeq:
                        if (DOUBLE_PAIR_ISNAN(inst[4].Value, inst[5].Value))
                        {
                            // The delta is NaN, which can never match.
                            val0 = 0;
                        }
                        else if (DOUBLE_PAIR_ISINF(inst[0].Value, inst[1].Value)
                            && DOUBLE_PAIR_ISINF(inst[2].Value, inst[3].Value))
                        {
                            // Both are infinite. Opposite infinities are never equal, even if
                            // the difference is infinite, so this is easy. (We only need to
                            // compare the high words, because the low word of both INF and
                            // -INF is zero.)
                            val0 = (inst[0].Value == inst[2].Value) ? 1u : 0u;
                        }
                        else
                        {
                            vald1 = DecodeDouble(inst[2].Value, inst[3].Value) - DecodeDouble(inst[0].Value, inst[1].Value);
                            vald2 = Math.Abs(DecodeDouble(inst[4].Value, inst[5].Value));
                            val0 = (vald1 <= vald2 && vald1 >= -vald2) ? 1u : 0u;
                        }
                        if (val0 != 0)
                        {
                            value = inst[6].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jdne:
                        if (DOUBLE_PAIR_ISNAN(inst[4].Value, inst[5].Value))
                        {
                            // The delta is NaN, which can never match.
                            val0 = 0;
                        }
                        else if (DOUBLE_PAIR_ISINF(inst[0].Value, inst[1].Value)
                            && DOUBLE_PAIR_ISINF(inst[2].Value, inst[3].Value))
                        {
                            // Both are infinite. Opposite infinities are never equal, even if
                            // the difference is infinite, so this is easy. (We only need to
                            // compare the high words, because the low word of both INF and
                            // -INF is zero.)
                            val0 = (inst[0].Value == inst[2].Value) ? 1u : 0u;
                        }
                        else
                        {
                            vald1 = DecodeDouble(inst[2].Value, inst[3].Value) - DecodeDouble(inst[0].Value, inst[1].Value);
                            vald2 = Math.Abs(DecodeDouble(inst[4].Value, inst[5].Value));
                            val0 = (vald1 <= vald2 && vald1 >= -vald2) ? 1u : 0u;
                        }
                        if (val0 == 0)
                        {
                            value = inst[6].Value;
                            done_executing = PerformJump(value);
                        }
                        break;

                    case op_jdlt:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        if (vald1 < vald2)
                        {
                            value = inst[4].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jdgt:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        if (vald1 > vald2)
                        {
                            value = inst[4].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jdle:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        if (vald1 <= vald2)
                        {
                            value = inst[4].Value;
                            done_executing = PerformJump(value);
                        }
                        break;
                    case op_jdge:
                        vald1 = DecodeDouble(inst[0].Value, inst[1].Value);
                        vald2 = DecodeDouble(inst[2].Value, inst[3].Value);
                        if (vald1 >= vald2)
                        {
                            value = inst[4].Value;
                            done_executing = PerformJump(value);
                        }
                        break;

                    default:
                        FatalErrorI("Executed unknown opcode.", opcode);
                        break;
                }
            }
        }
        // done executing
    }
}
