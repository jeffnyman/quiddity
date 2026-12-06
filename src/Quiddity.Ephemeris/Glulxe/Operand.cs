// Ported from Glulxe 0.6.1: operand.c
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glulxe;

// Code for instruction operands, reading and writing.
#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    /// <summary>
    /// <c>fast_operandlist[]</c>: a handy array in which to look up operandlists quickly.
    /// It stores the operandlists for the first 128 opcodes, which are the ones used most
    /// frequently.
    /// </summary>
    internal readonly OperandList?[] FastOperandlist = new OperandList?[0x80];

    // The actual immutable structures which lookup_operandlist() returns.
    private static readonly OperandList list_none = new(0, 4, []);

    private static readonly int[] array_S = [modeform_Store];
    private static readonly OperandList list_S = new(1, 4, array_S);
    private static readonly int[] array_LS = [modeform_Load, modeform_Store];
    private static readonly OperandList list_LS = new(2, 4, array_LS);
    private static readonly int[] array_LLS = [modeform_Load, modeform_Load, modeform_Store];
    private static readonly OperandList list_LLS = new(3, 4, array_LLS);
    private static readonly int[] array_LLLS = [modeform_Load, modeform_Load, modeform_Load, modeform_Store];
    private static readonly OperandList list_LLLS = new(4, 4, array_LLLS);
    private static readonly int[] array_LLLLS = [modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Store];
    private static readonly OperandList list_LLLLS = new(5, 4, array_LLLLS);
    // (list_LLLLLS is not currently used.)
    private static readonly int[] array_LLLLLLS = [modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Store];
    private static readonly OperandList list_LLLLLLS = new(7, 4, array_LLLLLLS);
    private static readonly int[] array_LLLLLLLS = [modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Store];
    private static readonly OperandList list_LLLLLLLS = new(8, 4, array_LLLLLLLS);

    private static readonly int[] array_L = [modeform_Load];
    private static readonly OperandList list_L = new(1, 4, array_L);
    private static readonly int[] array_LL = [modeform_Load, modeform_Load];
    private static readonly OperandList list_LL = new(2, 4, array_LL);
    private static readonly int[] array_LLL = [modeform_Load, modeform_Load, modeform_Load];
    private static readonly OperandList list_LLL = new(3, 4, array_LLL);
    private static readonly OperandList list_2LS = new(2, 2, array_LS);
    private static readonly OperandList list_1LS = new(2, 1, array_LS);
    private static readonly int[] array_LLLL = [modeform_Load, modeform_Load, modeform_Load, modeform_Load];
    private static readonly OperandList list_LLLL = new(4, 4, array_LLLL);
    private static readonly int[] array_LLLLL = [modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load];
    private static readonly OperandList list_LLLLL = new(5, 4, array_LLLLL);
    private static readonly int[] array_LLLLLL = [modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load];
    private static readonly OperandList list_LLLLLL = new(6, 4, array_LLLLLL);
    private static readonly int[] array_LLLLLLL = [modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Load];
    private static readonly OperandList list_LLLLLLL = new(7, 4, array_LLLLLLL);
    private static readonly int[] array_SL = [modeform_Store, modeform_Load];
    private static readonly OperandList list_SL = new(2, 4, array_SL);
    private static readonly int[] array_SS = [modeform_Store, modeform_Store];
    private static readonly OperandList list_SS = new(2, 4, array_SS);
    private static readonly int[] array_LSS = [modeform_Load, modeform_Store, modeform_Store];
    private static readonly OperandList list_LSS = new(3, 4, array_LSS);
    private static readonly int[] array_LLSS = [modeform_Load, modeform_Load, modeform_Store, modeform_Store];
    private static readonly OperandList list_LLSS = new(4, 4, array_LLSS);
    private static readonly int[] array_LLLLSS = [modeform_Load, modeform_Load, modeform_Load, modeform_Load, modeform_Store, modeform_Store];
    private static readonly OperandList list_LLLLSS = new(6, 4, array_LLLLSS);

    /// <summary>
    /// <c>init_operands()</c>: set up the fast-lookup array of operandlists. This is called
    /// just once, when the terp starts up.
    /// </summary>
    internal void InitOperands()
    {
        int ix;
        for (ix = 0; ix < 0x80; ix++)
            FastOperandlist[ix] = LookupOperandlist((uint)ix);
    }

    /// <summary>
    /// <c>lookup_operandlist()</c>: return the operandlist for a given opcode. For opcodes
    /// in the range 00..7F, it's faster to use the array <see cref="FastOperandlist"/>.
    /// </summary>
    internal static OperandList? LookupOperandlist(uint opcode)
    {
        switch (opcode)
        {
            case op_nop:
                return list_none;

            case op_add:
            case op_sub:
            case op_mul:
            case op_div:
            case op_mod:
            case op_bitand:
            case op_bitor:
            case op_bitxor:
            case op_shiftl:
            case op_sshiftr:
            case op_ushiftr:
                return list_LLS;

            case op_neg:
            case op_bitnot:
                return list_LS;

            case op_jump:
            case op_jumpabs:
                return list_L;
            case op_jz:
            case op_jnz:
                return list_LL;
            case op_jeq:
            case op_jne:
            case op_jlt:
            case op_jge:
            case op_jgt:
            case op_jle:
            case op_jltu:
            case op_jgeu:
            case op_jgtu:
            case op_jleu:
                return list_LLL;

            case op_call:
                return list_LLS;
            case op_return:
                return list_L;
            case op_catch:
                return list_SL;
            case op_throw:
                return list_LL;
            case op_tailcall:
                return list_LL;

            case op_sexb:
            case op_sexs:
                return list_LS;

            case op_copy:
                return list_LS;
            case op_copys:
                return list_2LS;
            case op_copyb:
                return list_1LS;
            case op_aload:
            case op_aloads:
            case op_aloadb:
            case op_aloadbit:
                return list_LLS;
            case op_astore:
            case op_astores:
            case op_astoreb:
            case op_astorebit:
                return list_LLL;

            case op_stkcount:
                return list_S;
            case op_stkpeek:
                return list_LS;
            case op_stkswap:
                return list_none;
            case op_stkroll:
                return list_LL;
            case op_stkcopy:
                return list_L;

            case op_streamchar:
            case op_streamunichar:
            case op_streamnum:
            case op_streamstr:
                return list_L;
            case op_getstringtbl:
                return list_S;
            case op_setstringtbl:
                return list_L;
            case op_getiosys:
                return list_SS;
            case op_setiosys:
                return list_LL;

            case op_random:
                return list_LS;
            case op_setrandom:
                return list_L;

            case op_verify:
                return list_S;
            case op_restart:
                return list_none;
            case op_save:
            case op_restore:
                return list_LS;
            case op_saveundo:
            case op_restoreundo:
            case op_hasundo:
                return list_S;
            case op_discardundo:
                return list_none;
            case op_protect:
                return list_LL;

            case op_quit:
                return list_none;

            case op_gestalt:
                return list_LLS;

            case op_debugtrap:
                return list_L;

            case op_getmemsize:
                return list_S;
            case op_setmemsize:
                return list_LS;

            case op_linearsearch:
                return list_LLLLLLLS;
            case op_binarysearch:
                return list_LLLLLLLS;
            case op_linkedsearch:
                return list_LLLLLLS;

            case op_glk:
                return list_LLS;

            case op_callf:
                return list_LS;
            case op_callfi:
                return list_LLS;
            case op_callfii:
                return list_LLLS;
            case op_callfiii:
                return list_LLLLS;

            case op_mzero:
                return list_LL;
            case op_mcopy:
                return list_LLL;
            case op_malloc:
                return list_LS;
            case op_mfree:
                return list_L;

            case op_accelfunc:
            case op_accelparam:
                return list_LL;

            // FLOAT_SUPPORT

            case op_numtof:
            case op_ftonumz:
            case op_ftonumn:
            case op_ceil:
            case op_floor:
            case op_sqrt:
            case op_exp:
            case op_log:
                return list_LS;
            case op_fadd:
            case op_fsub:
            case op_fmul:
            case op_fdiv:
            case op_pow:
            case op_atan2:
                return list_LLS;
            case op_fmod:
                return list_LLSS;
            case op_sin:
            case op_cos:
            case op_tan:
            case op_asin:
            case op_acos:
            case op_atan:
                return list_LS;
            case op_jfeq:
            case op_jfne:
                return list_LLLL;
            case op_jflt:
            case op_jfle:
            case op_jfgt:
            case op_jfge:
                return list_LLL;
            case op_jisnan:
            case op_jisinf:
                return list_LL;

            // DOUBLE_SUPPORT

            case op_numtod:
            case op_ftod:
                return list_LSS;
            case op_dtonumz:
            case op_dtonumn:
            case op_dtof:
                return list_LLS;
            case op_dceil:
            case op_dfloor:
            case op_dsqrt:
            case op_dexp:
            case op_dlog:
                return list_LLSS;
            case op_dadd:
            case op_dsub:
            case op_dmul:
            case op_ddiv:
            case op_dpow:
            case op_datan2:
                return list_LLLLSS;
            case op_dmodr:
            case op_dmodq:
                return list_LLLLSS;
            case op_dsin:
            case op_dcos:
            case op_dtan:
            case op_dasin:
            case op_dacos:
            case op_datan:
                return list_LLSS;
            case op_jdeq:
            case op_jdne:
                return list_LLLLLLL;
            case op_jdlt:
            case op_jdle:
            case op_jdgt:
            case op_jdge:
                return list_LLLLL;
            case op_jdisnan:
            case op_jdisinf:
                return list_LLL;

            default:
                return null;
        }
    }

    /// <summary>
    /// <c>parse_operands()</c>: read the list of operands of an instruction, and put the
    /// values in args. This assumes that the PC is at the beginning of the operand mode
    /// list (right after an opcode number.) Upon return, the PC will be at the beginning
    /// of the next instruction. This also assumes that args has at least MAX_OPERANDS
    /// entries.
    /// </summary>
    internal void ParseOperands(OpArg[] args, OperandList oplist)
    {
        int ix;
        int numops = oplist.NumOps;
        int argsize = oplist.ArgSize;
        int[] formlist = oplist.Formlist;
        uint modeaddr = Pc;
        int modeval = 0;

        Pc += (uint)((numops + 1) / 2);

        for (ix = 0; ix < numops; ix++)
        {
            ref OpArg curarg = ref args[ix];
            int mode;
            uint value;
            uint addr;

            curarg.Desttype = 0;

            if ((ix & 1) == 0)
            {
                modeval = (int)Mem1(modeaddr);
                mode = (modeval & 0x0F);
            }
            else
            {
                mode = ((modeval >> 4) & 0x0F);
                modeaddr++;
            }

            if (formlist[ix] == modeform_Load)
            {
                // The C's gotos to MainMemAddr and LocalsAddr become calls to
                // LoadMainMemArg and LoadLocalsArg.
                switch (mode)
                {
                    case 8: // pop off stack
                        if (Stackptr < Valstackbase + 4)
                        {
                            FatalError("Stack underflow in operand.");
                        }
                        Stackptr -= 4;
                        value = Stk4(Stackptr);
                        break;

                    case 0: // constant zero
                        value = 0;
                        break;

                    case 1: // one-byte constant
                        // Sign-extend from 8 bits to 32
                        value = (uint)(int)(sbyte)Mem1(Pc);
                        Pc++;
                        break;

                    case 2: // two-byte constant
                        // Sign-extend the first byte from 8 bits to 32; the subsequent byte
                        // must not be sign-extended.
                        value = (uint)(int)(sbyte)Mem1(Pc);
                        Pc++;
                        value = (value << 8) | Mem1(Pc);
                        Pc++;
                        break;

                    case 3: // four-byte constant
                        // Bytes must not be sign-extended.
                        value = Mem4(Pc);
                        Pc += 4;
                        break;

                    case 15: // main memory RAM, four-byte address
                        addr = Mem4(Pc);
                        addr += Ramstart;
                        Pc += 4;
                        value = LoadMainMemArg(addr, argsize);
                        break;

                    case 14: // main memory RAM, two-byte address
                        addr = Mem2(Pc);
                        addr += Ramstart;
                        Pc += 2;
                        value = LoadMainMemArg(addr, argsize);
                        break;

                    case 13: // main memory RAM, one-byte address
                        addr = Mem1(Pc);
                        addr += Ramstart;
                        Pc++;
                        value = LoadMainMemArg(addr, argsize);
                        break;

                    case 7: // main memory, four-byte address
                        addr = Mem4(Pc);
                        Pc += 4;
                        value = LoadMainMemArg(addr, argsize);
                        break;

                    case 6: // main memory, two-byte address
                        addr = Mem2(Pc);
                        Pc += 2;
                        value = LoadMainMemArg(addr, argsize);
                        break;

                    case 5: // main memory, one-byte address
                        addr = Mem1(Pc);
                        Pc++;
                        value = LoadMainMemArg(addr, argsize);
                        break;

                    case 11: // locals, four-byte address
                        addr = Mem4(Pc);
                        Pc += 4;
                        value = LoadLocalsArg(addr, argsize);
                        break;

                    case 10: // locals, two-byte address
                        addr = Mem2(Pc);
                        Pc += 2;
                        value = LoadLocalsArg(addr, argsize);
                        break;

                    case 9: // locals, one-byte address
                        addr = Mem1(Pc);
                        Pc++;
                        value = LoadLocalsArg(addr, argsize);
                        break;

                    default:
                        value = 0;
                        FatalError("Unknown addressing mode in load operand.");
                        break;
                }

                curarg.Value = value;
            }
            else
            {
                // modeform_Store
                switch (mode)
                {
                    case 0: // discard value
                        curarg.Desttype = 0;
                        curarg.Value = 0;
                        break;

                    case 8: // push on stack
                        curarg.Desttype = 3;
                        curarg.Value = 0;
                        break;

                    case 15: // main memory RAM, four-byte address
                        addr = Mem4(Pc);
                        addr += Ramstart;
                        Pc += 4;
                        curarg.Desttype = 1;
                        curarg.Value = addr;
                        break;

                    case 14: // main memory RAM, two-byte address
                        addr = Mem2(Pc);
                        addr += Ramstart;
                        Pc += 2;
                        curarg.Desttype = 1;
                        curarg.Value = addr;
                        break;

                    case 13: // main memory RAM, one-byte address
                        addr = Mem1(Pc);
                        addr += Ramstart;
                        Pc++;
                        curarg.Desttype = 1;
                        curarg.Value = addr;
                        break;

                    case 7: // main memory, four-byte address
                        addr = Mem4(Pc);
                        Pc += 4;
                        curarg.Desttype = 1;
                        curarg.Value = addr;
                        break;

                    case 6: // main memory, two-byte address
                        addr = Mem2(Pc);
                        Pc += 2;
                        curarg.Desttype = 1;
                        curarg.Value = addr;
                        break;

                    case 5: // main memory, one-byte address
                        addr = Mem1(Pc);
                        Pc++;
                        curarg.Desttype = 1;
                        curarg.Value = addr;
                        break;

                    // Cases 9, 10, 11 (locals). It's illegal for addr to not be four-byte
                    // aligned, but we don't check this explicitly. We don't add localsbase
                    // here; the store address for desttype 2 is relative to the current
                    // locals segment, not an absolute stack position.

                    case 11: // locals, four-byte address
                        addr = Mem4(Pc);
                        Pc += 4;
                        curarg.Desttype = 2;
                        curarg.Value = addr;
                        break;

                    case 10: // locals, two-byte address
                        addr = Mem2(Pc);
                        Pc += 2;
                        curarg.Desttype = 2;
                        curarg.Value = addr;
                        break;

                    case 9: // locals, one-byte address
                        addr = Mem1(Pc);
                        Pc++;
                        curarg.Desttype = 2;
                        curarg.Value = addr;
                        break;

                    case 1:
                    case 2:
                    case 3:
                        FatalError("Constant addressing mode in store operand.");
                        break;

                    default:
                        FatalError("Unknown addressing mode in store operand.");
                        break;
                }
            }
        }
    }

    /// <summary>The C's <c>MainMemAddr</c> label: cases 5, 6, 7, 13, 14, 15 all wind up here.</summary>
    private uint LoadMainMemArg(uint addr, int argsize)
    {
        if (argsize == 4)
        {
            return Mem4(addr);
        }
        else if (argsize == 2)
        {
            return Mem2(addr);
        }
        else
        {
            return Mem1(addr);
        }
    }

    /// <summary>
    /// The C's <c>LocalsAddr</c> label: cases 9, 10, 11 all wind up here. It's illegal for
    /// addr to not be four-byte aligned, but we don't check this explicitly. It's also
    /// illegal for addr to be less than zero or greater than the size of the locals segment.
    /// </summary>
    private uint LoadLocalsArg(uint addr, int argsize)
    {
        addr += Localsbase;
        if (argsize == 4)
        {
            return Stk4(addr);
        }
        else if (argsize == 2)
        {
            return Stk2(addr);
        }
        else
        {
            return Stk1(addr);
        }
    }

    /// <summary>
    /// <c>store_operand()</c>: store a result value, according to the desttype and
    /// destaddress given. This is usually used to store the result of an opcode, but it's
    /// also used by any code that pulls a call-stub off the stack.
    /// </summary>
    internal void StoreOperand(uint desttype, uint destaddr, uint storeval)
    {
        switch (desttype)
        {
            case 0: // do nothing; discard the value.
                return;

            case 1: // main memory.
                MemW4(destaddr, storeval);
                return;

            case 2: // locals.
                destaddr += Localsbase;
                StkW4(destaddr, storeval);
                return;

            case 3: // push on stack.
                if (Stackptr + 4 > Stacksize)
                {
                    FatalError("Stack overflow in store operand.");
                }
                StkW4(Stackptr, storeval);
                Stackptr += 4;
                return;

            default:
                FatalError("Unknown destination type in store operand.");
                return;
        }
    }

    /// <summary><c>store_operand_s()</c>: store a 16-bit value.</summary>
    internal void StoreOperandS(uint desttype, uint destaddr, uint storeval)
    {
        storeval &= 0xFFFF;

        switch (desttype)
        {
            case 0: // do nothing; discard the value.
                return;

            case 1: // main memory.
                MemW2(destaddr, storeval);
                return;

            case 2: // locals.
                destaddr += Localsbase;
                StkW2(destaddr, storeval);
                return;

            case 3: // push on stack. A four-byte value is actually pushed.
                if (Stackptr + 4 > Stacksize)
                {
                    FatalError("Stack overflow in store operand.");
                }
                StkW4(Stackptr, storeval);
                Stackptr += 4;
                return;

            default:
                FatalError("Unknown destination type in store operand.");
                return;
        }
    }

    /// <summary><c>store_operand_b()</c>: store an 8-bit value.</summary>
    internal void StoreOperandB(uint desttype, uint destaddr, uint storeval)
    {
        storeval &= 0xFF;

        switch (desttype)
        {
            case 0: // do nothing; discard the value.
                return;

            case 1: // main memory.
                MemW1(destaddr, storeval);
                return;

            case 2: // locals.
                destaddr += Localsbase;
                StkW1(destaddr, storeval);
                return;

            case 3: // push on stack. A four-byte value is actually pushed.
                if (Stackptr + 4 > Stacksize)
                {
                    FatalError("Stack overflow in store operand.");
                }
                StkW4(Stackptr, storeval);
                Stackptr += 4;
                return;

            default:
                FatalError("Unknown destination type in store operand.");
                return;
        }
    }
}
#pragma warning restore CA1707
