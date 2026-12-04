// Ported from Inform 6.45: expressc.c
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

/* ------------------------------------------------------------------------- */
/*   "expressc" :  The expression code generator                             */
/* ------------------------------------------------------------------------- */

public sealed partial class Inform6Compiler
{
    /// <summary>
    /// C: <c>int vivc_flag</c>: TRUE if the last code-generated expression produced a
    /// "value in void context" error: used to help the syntax analyser recover from
    /// unknown-keyword errors, since unknown keywords are treated as yet-to-be-defined
    /// constants and thus as values in void context.
    /// </summary>
    internal int VivcFlag;

    /* These data structures are global, because they're too useful to be
       static. */

    /// <summary>C: <c>assembly_operand stack_pointer</c></summary>
    internal AssemblyOperand StackPointer;

    /// <summary>C: <c>assembly_operand temp_var1</c></summary>
    internal AssemblyOperand TempVar1;

    /// <summary>C: <c>assembly_operand temp_var2</c></summary>
    internal AssemblyOperand TempVar2;

    /// <summary>C: <c>assembly_operand temp_var3</c></summary>
    internal AssemblyOperand TempVar3;

    /// <summary>C: <c>assembly_operand temp_var4</c></summary>
    internal AssemblyOperand TempVar4;

    /// <summary>C: <c>assembly_operand zero_operand</c></summary>
    internal AssemblyOperand ZeroOperand;

    /// <summary>C: <c>assembly_operand one_operand</c></summary>
    internal AssemblyOperand OneOperand;

    /// <summary>C: <c>assembly_operand two_operand</c></summary>
    internal AssemblyOperand TwoOperand;

    /// <summary>C: <c>assembly_operand three_operand</c></summary>
    internal AssemblyOperand ThreeOperand;

    /// <summary>C: <c>assembly_operand four_operand</c></summary>
    internal AssemblyOperand FourOperand;

    /// <summary>C: <c>assembly_operand valueless_operand</c></summary>
    internal AssemblyOperand ValuelessOperand;

    /// <summary>C: <c>static make_operands</c>: <c>void (void)</c></summary>
    internal void MakeOperands()
    {
        if (GlulxMode == 0)
        {
            INITAOTV(ref StackPointer, VARIABLE_OT, 0);
            INITAOTV(ref TempVar1, VARIABLE_OT, GlobalvZTempVar1);
            INITAOTV(ref TempVar2, VARIABLE_OT, GlobalvZTempVar2);
            INITAOTV(ref TempVar3, VARIABLE_OT, GlobalvZTempVar3);
            INITAOTV(ref TempVar4, VARIABLE_OT, GlobalvZTempVar4);
            INITAOTV(ref ZeroOperand, SHORT_CONSTANT_OT, 0);
            INITAOTV(ref OneOperand, SHORT_CONSTANT_OT, 1);
            INITAOTV(ref TwoOperand, SHORT_CONSTANT_OT, 2);
            INITAOTV(ref ThreeOperand, SHORT_CONSTANT_OT, 3);
            INITAOTV(ref FourOperand, SHORT_CONSTANT_OT, 4);
            INITAOTV(ref ValuelessOperand, OMITTED_OT, 0);
        }
        else
        {
            INITAOTV(ref StackPointer, LOCALVAR_OT, 0);
            INITAOTV(ref TempVar1, GLOBALVAR_OT, MAX_LOCAL_VARIABLES + 0);
            INITAOTV(ref TempVar2, GLOBALVAR_OT, MAX_LOCAL_VARIABLES + 1);
            INITAOTV(ref TempVar3, GLOBALVAR_OT, MAX_LOCAL_VARIABLES + 2);
            INITAOTV(ref TempVar4, GLOBALVAR_OT, MAX_LOCAL_VARIABLES + 3);
            INITAOTV(ref ZeroOperand, ZEROCONSTANT_OT, 0);
            INITAOTV(ref OneOperand, BYTECONSTANT_OT, 1);
            INITAOTV(ref TwoOperand, BYTECONSTANT_OT, 2);
            INITAOTV(ref ThreeOperand, BYTECONSTANT_OT, 3);
            INITAOTV(ref FourOperand, BYTECONSTANT_OT, 4);
            INITAOTV(ref ValuelessOperand, OMITTED_OT, 0);
        }
    }

    /* ------------------------------------------------------------------------- */
    /*  The table of conditionals. (Only used in Glulx)                          */

    private const int ZERO_CC = 500;
    private const int EQUAL_CC = 502;
    private const int LT_CC = 504;
    private const int GT_CC = 506;
    private const int HAS_CC = 508;
    private const int IN_CC = 510;
    private const int OFCLASS_CC = 512;
    private const int PROVIDES_CC = 514;

    private const int FIRST_CC = 500;
    private const int LAST_CC = 515;

    /// <summary>C: <c>condclass[8] condclasses</c> (initialized)</summary>
    internal Condclass[] Condclasses =
    [
        new Condclass { Posform = jz_gc, Negform = jnz_gc },
        new Condclass { Posform = jeq_gc, Negform = jne_gc },
        new Condclass { Posform = jlt_gc, Negform = jge_gc },
        new Condclass { Posform = jgt_gc, Negform = jle_gc },
        new Condclass { Posform = -1, Negform = -1 },
        new Condclass { Posform = -1, Negform = -1 },
        new Condclass { Posform = -1, Negform = -1 },
        new Condclass { Posform = -1, Negform = -1 },
    ];

    /* ------------------------------------------------------------------------- */
    /*  The table of operators.

        The ordering in this table is not significant except that it must match
        the #define's in "header.h"                                              */

    private static Operator Op(int precedence, int token_type, int token_value, int usage,
        int associativity, int requires_lvalue, int opcode_number_z, int opcode_number_g,
        int side_effect, int negation, string description) => new()
        {
            Precedence = precedence,
            TokenType = token_type,
            TokenValue = token_value,
            Usage = usage,
            Associativity = associativity,
            RequiresLvalue = requires_lvalue,
            OpcodeNumberZ = opcode_number_z,
            OpcodeNumberG = opcode_number_g,
            SideEffect = side_effect,
            Negation = negation,
            Description = description,
        };

    /// <summary>C: <c>operator[68] operators</c> (initialized)</summary>
    internal Operator[] Operators =
    [
                             /* ------------------------ */
                             /*  Level 0:  ,             */
                             /* ------------------------ */

        Op(0, SEP_TT, COMMA_SEP, IN_U, L_A, 0, -1, -1, 0, 0, "comma"),

                             /* ------------------------ */
                             /*  Level 1:  =             */
                             /* ------------------------ */

        Op(1, SEP_TT, SETEQUALS_SEP, IN_U, R_A, 1, -1, -1, 1, 0,
            "assignment operator '='"),

                             /* ------------------------ */
                             /*  Level 2:  ~~  &&  ||    */
                             /* ------------------------ */

        Op(2, SEP_TT, LOGAND_SEP, IN_U, L_A, 0, -1, -1, 0, LOGOR_OP,
            "logical conjunction '&&'"),
        Op(2, SEP_TT, LOGOR_SEP, IN_U, L_A, 0, -1, -1, 0, LOGAND_OP,
            "logical disjunction '||'"),
        Op(2, SEP_TT, LOGNOT_SEP, PRE_U, R_A, 0, -1, -1, 0, LOGNOT_OP,
            "logical negation '~~'"),

                             /* ------------------------ */
                             /*  Level 3:  ==  ~=        */
                             /*            >  >=  <  <=  */
                             /*            has  hasnt    */
                             /*            in  notin     */
                             /*            provides      */
                             /*            ofclass       */
                             /* ------------------------ */

        Op(3, -1, -1, -1, 0, 0, 400 + jz_zc, ZERO_CC + 0, 0, NONZERO_OP,
            "expression used as condition then negated"),
        Op(3, -1, -1, -1, 0, 0, 800 + jz_zc, ZERO_CC + 1, 0, ZERO_OP,
            "expression used as condition"),
        Op(3, SEP_TT, CONDEQUALS_SEP, IN_U, 0, 0, 400 + je_zc, EQUAL_CC + 0, 0, NOTEQUAL_OP,
            "'==' condition"),
        Op(3, SEP_TT, NOTEQUAL_SEP, IN_U, 0, 0, 800 + je_zc, EQUAL_CC + 1, 0, CONDEQUALS_OP,
            "'~=' condition"),
        Op(3, SEP_TT, GE_SEP, IN_U, 0, 0, 800 + jl_zc, LT_CC + 1, 0, LESS_OP,
            "'>=' condition"),
        Op(3, SEP_TT, GREATER_SEP, IN_U, 0, 0, 400 + jg_zc, GT_CC + 0, 0, LE_OP,
            "'>' condition"),
        Op(3, SEP_TT, LE_SEP, IN_U, 0, 0, 800 + jg_zc, GT_CC + 1, 0, GREATER_OP,
            "'<=' condition"),
        Op(3, SEP_TT, LESS_SEP, IN_U, 0, 0, 400 + jl_zc, LT_CC + 0, 0, GE_OP,
            "'<' condition"),
        Op(3, CND_TT, HAS_COND, IN_U, 0, 0, 400 + test_attr_zc, HAS_CC + 0, 0, HASNT_OP,
            "'has' condition"),
        Op(3, CND_TT, HASNT_COND, IN_U, 0, 0, 800 + test_attr_zc, HAS_CC + 1, 0, HAS_OP,
            "'hasnt' condition"),
        Op(3, CND_TT, IN_COND, IN_U, 0, 0, 400 + jin_zc, IN_CC + 0, 0, NOTIN_OP,
            "'in' condition"),
        Op(3, CND_TT, NOTIN_COND, IN_U, 0, 0, 800 + jin_zc, IN_CC + 1, 0, IN_OP,
            "'notin' condition"),
        Op(3, CND_TT, OFCLASS_COND, IN_U, 0, 0, 600, OFCLASS_CC + 0, 0, NOTOFCLASS_OP,
            "'ofclass' condition"),
        Op(3, CND_TT, PROVIDES_COND, IN_U, 0, 0, 601, PROVIDES_CC + 0, 0, NOTPROVIDES_OP,
            "'provides' condition"),
        Op(3, -1, -1, -1, 0, 0, 1000, OFCLASS_CC + 1, 0, OFCLASS_OP,
            "negated 'ofclass' condition"),
        Op(3, -1, -1, -1, 0, 0, 1001, PROVIDES_CC + 1, 0, PROVIDES_OP,
            "negated 'provides' condition"),

                             /* ------------------------ */
                             /*  Level 4:  or            */
                             /* ------------------------ */

        Op(4, CND_TT, OR_COND, IN_U, L_A, 0, -1, -1, 0, 0, "'or'"),

                             /* ------------------------ */
                             /*  Level 5:  +  binary -   */
                             /* ------------------------ */

        Op(5, SEP_TT, PLUS_SEP, IN_U, L_A, 0, add_zc, add_gc, 0, 0, "'+'"),
        Op(5, SEP_TT, MINUS_SEP, IN_U, L_A, 0, sub_zc, sub_gc, 0, 0, "'-'"),

                             /* ------------------------ */
                             /*  Level 6:  *  /  %       */
                             /*            &  |  ~       */
                             /* ------------------------ */

        Op(6, SEP_TT, TIMES_SEP, IN_U, L_A, 0, mul_zc, mul_gc, 0, 0, "'*'"),
        Op(6, SEP_TT, DIVIDE_SEP, IN_U, L_A, 0, div_zc, div_gc, 0, 0, "'/'"),
        Op(6, SEP_TT, REMAINDER_SEP, IN_U, L_A, 0, mod_zc, mod_gc, 0, 0,
            "remainder after division '%'"),
        Op(6, SEP_TT, ARTAND_SEP, IN_U, L_A, 0, and_zc, bitand_gc, 0, 0,
            "bitwise AND '&'"),
        Op(6, SEP_TT, ARTOR_SEP, IN_U, L_A, 0, or_zc, bitor_gc, 0, 0,
            "bitwise OR '|'"),
        Op(6, SEP_TT, ARTNOT_SEP, PRE_U, R_A, 0, -1, bitnot_gc, 0, 0,
            "bitwise NOT '~'"),

                             /* ------------------------ */
                             /*  Level 7:  ->  -->       */
                             /* ------------------------ */

        Op(7, SEP_TT, ARROW_SEP, IN_U, L_A, 0, -1, -1, 0, 0,
            "byte array operator '->'"),
        Op(7, SEP_TT, DARROW_SEP, IN_U, L_A, 0, -1, -1, 0, 0,
            "word array operator '-->'"),

                             /* ------------------------ */
                             /*  Level 8:  unary -       */
                             /* ------------------------ */

        Op(8, SEP_TT, UNARY_MINUS_SEP, PRE_U, R_A, 0, -1, neg_gc, 0, 0,
            "unary minus"),

                             /* ------------------------ */
                             /*  Level 9:  ++  --        */
                             /*  (prefix or postfix)     */
                             /* ------------------------ */

        Op(9, SEP_TT, INC_SEP, PRE_U, R_A, 2, -1, -1, 1, 0,
            "pre-increment operator '++'"),
        Op(9, SEP_TT, POST_INC_SEP, POST_U, R_A, 3, -1, -1, 1, 0,
            "post-increment operator '++'"),
        Op(9, SEP_TT, DEC_SEP, PRE_U, R_A, 4, -1, -1, 1, 0,
            "pre-decrement operator '--'"),
        Op(9, SEP_TT, POST_DEC_SEP, POST_U, R_A, 5, -1, -1, 1, 0,
            "post-decrement operator '--'"),

                             /* ------------------------ */
                             /*  Level 10: .&  .#        */
                             /*            ..&  ..#      */
                             /* ------------------------ */

        Op(10, SEP_TT, PROPADD_SEP, IN_U, L_A, 0, -1, -1, 0, 0,
            "property address operator '.&'"),
        Op(10, SEP_TT, PROPNUM_SEP, IN_U, L_A, 0, -1, -1, 0, 0,
            "property length operator '.#'"),
        Op(10, SEP_TT, MPROPADD_SEP, IN_U, L_A, 0, -1, -1, 0, 0,
            "individual property address operator '..&'"),
        Op(10, SEP_TT, MPROPNUM_SEP, IN_U, L_A, 0, -1, -1, 0, 0,
            "individual property length operator '..#'"),

                             /* ------------------------ */
                             /*  Level 11:  function (   */
                             /* ------------------------ */

        Op(11, SEP_TT, OPENB_SEP, IN_U, L_A, 0, -1, -1, 1, 0,
            "function call"),

                             /* ------------------------ */
                             /*  Level 12:  .  ..        */
                             /* ------------------------ */

        Op(12, SEP_TT, MESSAGE_SEP, IN_U, L_A, 0, -1, -1, 0, 0,
            "individual property selector '..'"),
        Op(12, SEP_TT, PROPERTY_SEP, IN_U, L_A, 0, -1, -1, 0, 0,
            "property selector '.'"),

                             /* ------------------------ */
                             /*  Level 13:  ::           */
                             /* ------------------------ */

        Op(13, SEP_TT, SUPERCLASS_SEP, IN_U, L_A, 0, -1, -1, 0, 0,
            "superclass operator '::'"),

                             /* ------------------------ */
                             /*  Miscellaneous operators */
                             /*  generated at lvalue     */
                             /*  checking time           */
                             /* ------------------------ */

        Op(1, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      ->   =   */
            "byte array entry assignment"),
        Op(1, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      -->  =   */
            "word array entry assignment"),
        Op(1, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      ..   =   */
            "individual property assignment"),
        Op(1, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      .    =   */
            "common property assignment"),

        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*   ++ ->       */
            "byte array entry preincrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*   ++ -->      */
            "word array entry preincrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*   ++ ..       */
            "individual property preincrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*   ++ .        */
            "common property preincrement"),

        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*   -- ->       */
            "byte array entry predecrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*   -- -->      */
            "word array entry predecrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*   -- ..       */
            "individual property predecrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*   -- .        */
            "common property predecrement"),

        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      ->  ++   */
            "byte array entry postincrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      --> ++   */
            "word array entry postincrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      ..  ++   */
            "individual property postincrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      .   ++   */
            "common property postincrement"),

        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      ->  --   */
            "byte array entry postdecrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      --> --   */
            "word array entry postdecrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      ..  --   */
            "individual property postdecrement"),
        Op(9, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*      .   --   */
            "common property postdecrement"),

        Op(11, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*   x.y(args)   */
            "call to common property"),
        Op(11, -1, -1, -1, -1, 0, -1, -1, 1, 0, /*   x..y(args)  */
            "call to individual property"),

                             /* ------------------------ */
                             /*  And one Glulx-only op   */
                             /*  which just pushes its   */
                             /*  argument on the stack,  */
                             /*  unchanged.              */
                             /* ------------------------ */

        Op(14, -1, -1, -1, -1, 0, -1, -1, 1, 0,
            "push on stack"),
    ];

    /* --- Condition annotater ------------------------------------------------- */

    /// <summary>C: <c>static annotate_for_conditions</c>: <c>void (int, int, int)</c></summary>
    internal void AnnotateForConditions(int n, int a, int b)
    {
        int i, opnum = ET[n].OperatorNumber;

        ET[n].LabelAfter = -1;
        ET[n].ToExpression = FALSE;
        ET[n].TrueLabel = a;
        ET[n].FalseLabel = b;

        if (ET[n].Down == -1) return;

        if ((Operators[opnum].Precedence == 2)
            || (Operators[opnum].Precedence == 3))
        {
            if ((a == -1) && (b == -1))
            {
                if (opnum == LOGAND_OP)
                {
                    b = AllocLabel();
                    ET[n].FalseLabel = b;
                    ET[n].ToExpression = TRUE;
                }
                else
                {
                    a = AllocLabel();
                    ET[n].TrueLabel = a;
                    ET[n].ToExpression = TRUE;
                }
            }
        }

        switch (opnum)
        {
            case LOGAND_OP:
                if (b == -1)
                {
                    b = AllocLabel();
                    ET[n].FalseLabel = b;
                    ET[n].LabelAfter = b;
                }
                AnnotateForConditions(ET[n].Down, -1, b);
                if (b == ET[n].LabelAfter)
                    AnnotateForConditions(ET[ET[n].Down].Right, a, -1);
                else AnnotateForConditions(ET[ET[n].Down].Right, a, b);
                return;
            case LOGOR_OP:
                if (a == -1)
                {
                    a = AllocLabel();
                    ET[n].TrueLabel = a;
                    ET[n].LabelAfter = a;
                }
                AnnotateForConditions(ET[n].Down, a, -1);
                if (a == ET[n].LabelAfter)
                    AnnotateForConditions(ET[ET[n].Down].Right, -1, b);
                else AnnotateForConditions(ET[ET[n].Down].Right, a, b);
                return;
        }

        i = ET[n].Down;
        while (i != -1)
        { AnnotateForConditions(i, -1, -1); i = ET[i].Right; }
    }

    /* --- Code generator ------------------------------------------------------ */

    /// <summary>C: <c>static value_in_void_context_z</c>: <c>void (assembly_operand)</c></summary>
    internal void ValueInVoidContextZ(AssemblyOperand AO)
    {
        CStr t;

        switch (AO.Type)
        {
            case LONG_CONSTANT_OT:
            case SHORT_CONSTANT_OT:
                t = "<constant>";
                if (AO.Marker == SYMBOL_MV)
                    t = (Symbols[AO.Value].Name);
                break;
            case VARIABLE_OT:
                t = VariableName(AO.Value);
                break;
            default:
                CompilerError("Unable to print value in void context");
                t = "<expression>";
                break;
        }
        VivcFlag = TRUE;

        if (C.Strcmp(t, "print_paddr") == 0)
            ObsoleteWarning("ignoring 'print_paddr': use 'print (string)' instead");
        else
            if (C.Strcmp(t, "print_addr") == 0)
                ObsoleteWarning("ignoring 'print_addr': use 'print (address)' instead");
            else
                if (C.Strcmp(t, "print_char") == 0)
                    ObsoleteWarning("ignoring 'print_char': use 'print (char)' instead");
                else
                    EbfError("expression with side-effects", t);
    }

    /// <summary>C: <c>static write_result_z</c>: <c>void (assembly_operand, assembly_operand)</c></summary>
    internal void WriteResultZ(AssemblyOperand to, AssemblyOperand from)
    {
        if (to.Value == from.Value) return;
        if (to.Value == 0) Assemblez1(push_zc, from);
        else AssemblezStore(to, from);
    }

    /// <summary>C: <c>static pop_zm_stack</c>: <c>void (void)</c></summary>
    internal void PopZmStack()
    {
        AssemblyOperand st = default;
        if (VersionNumber < 5) Assemblez0(pop_zc);
        else
        {
            INITAOTV(ref st, VARIABLE_OT, 0);
            Assemblez1Branch(jz_zc, st, -2, TRUE);
        }
    }

    /// <summary>C: <c>static access_memory_z</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void AccessMemoryZ(int oc, AssemblyOperand AO1, AssemblyOperand AO2, AssemblyOperand AO3)
    {
        int vr = 0;

        AssemblyOperand zero_ao = default, max_ao, size_ao = default, en_ao, type_ao = default, an_ao,
            index_ao;
        int x = 0, y = 0, byte_flag = FALSE, read_flag = FALSE;

        INITAO(ref zero_ao);
        INITAO(ref size_ao);
        INITAO(ref type_ao);

        if (AO1.Marker == ARRAY_MV || AO1.Marker == STATIC_ARRAY_MV)
        {
            if ((oc == loadb_zc) || (oc == storeb_zc)) byte_flag = TRUE;
            else byte_flag = FALSE;
            if ((oc == loadb_zc) || (oc == loadw_zc)) read_flag = TRUE;
            else read_flag = FALSE;

            zero_ao.Type = SHORT_CONSTANT_OT;
            zero_ao.Value = 0;

            size_ao = zero_ao; size_ao.Value = -1;
            for (x = 0; x < NoArrays; x++)
            {
                if (((AO1.Marker == ARRAY_MV) == (Arrays[x].Loc == 0))
                    && (AO1.Value == Symbols[Arrays[x].Symbol].Value))
                {
                    size_ao.Value = Arrays[x].Size; y = x;
                }
            }

            if (Arrays[y].Loc != 0 && read_flag == 0)
            {
                Error("Cannot write to a static array");
            }

            if (size_ao.Value == -1)
            {
                /* This case was originally meant for module linking.
                   It should no longer be possible. */
                CompilerError("Array size cannot be negative");
            }
            else
            {
                type_ao = zero_ao; type_ao.Value = Arrays[y].Type;

                if (IsSystemfile() == 0)
                {
                    if (byte_flag != 0)
                    {
                        if ((Arrays[y].Type == WORD_ARRAY)
                            || (Arrays[y].Type == TABLE_ARRAY))
                            Warning("Using '->' to access a --> or table array");
                    }
                    else
                    {
                        if ((Arrays[y].Type == BYTE_ARRAY)
                            || (Arrays[y].Type == STRING_ARRAY))
                            Warning("Using '-->' to access a -> or string array");
                    }
                }
            }
        }


        if ((RuntimeErrorCheckingSwitch == 0) || (VeneerMode != 0))
        {
            if ((oc == loadb_zc) || (oc == loadw_zc))
                Assemblez2To(oc, AO1, AO2, AO3);
            else
                Assemblez3(oc, AO1, AO2, AO3);
            return;
        }

        /* If we recognise AO1 as arising textually from a declared
           array, we can check bounds explicitly. */

        if ((AO1.Marker == ARRAY_MV || AO1.Marker == STATIC_ARRAY_MV))
        {
            int passed_label = AllocLabel(), failed_label = AllocLabel(),
                final_label = AllocLabel();
            /* Calculate the largest permitted array entry + 1
               Here "size_ao.value" = largest permitted entry of its own kind */
            max_ao = size_ao;

            if (byte_flag != 0
                && ((Arrays[y].Type == WORD_ARRAY)
                    || (Arrays[y].Type == TABLE_ARRAY)))
            {
                max_ao.Value = size_ao.Value * 2 + 1;
                type_ao.Value += 8;
            }
            if ((byte_flag == 0)
                && ((Arrays[y].Type == BYTE_ARRAY)
                    || (Arrays[y].Type == STRING_ARRAY)
                    || (Arrays[y].Type == BUFFER_ARRAY)))
            {
                if ((size_ao.Value % 2) == 0)
                    max_ao.Value = size_ao.Value / 2 - 1;
                else max_ao.Value = (size_ao.Value - 1) / 2;
                type_ao.Value += 16;
            }
            max_ao.Value++;

            if (size_ao.Value >= 256) size_ao.Type = LONG_CONSTANT_OT;
            if (max_ao.Value >= 256) max_ao.Type = LONG_CONSTANT_OT;

            /* Can't write to the size entry in a string or table */
            if (((Arrays[y].Type == STRING_ARRAY)
                 || (Arrays[y].Type == TABLE_ARRAY))
                && (read_flag == 0))
            {
                if ((Arrays[y].Type == TABLE_ARRAY) && byte_flag != 0)
                    zero_ao.Value = 2;
                else zero_ao.Value = 1;
            }

            en_ao = zero_ao; en_ao.Value = ABOUNDS_RTE;
            switch (oc)
            {
                case loadb_zc: en_ao.Value = ABOUNDS_RTE; break;
                case loadw_zc: en_ao.Value = ABOUNDS_RTE + 1; break;
                case storeb_zc: en_ao.Value = ABOUNDS_RTE + 2; break;
                case storew_zc: en_ao.Value = ABOUNDS_RTE + 3; break;
            }

            index_ao = AO2;
            if ((AO2.Type == VARIABLE_OT) && (AO2.Value == 0))
            {
                AssemblezStore(TempVar2, AO2);
                AssemblezStore(AO2, TempVar2);
                index_ao = TempVar2;
            }
            Assemblez2Branch(jl_zc, index_ao, zero_ao, failed_label, TRUE);
            Assemblez2Branch(jl_zc, index_ao, max_ao, passed_label, TRUE);
            AssembleLabelNo(failed_label);
            an_ao = zero_ao; an_ao.Value = y;
            Assemblez6(call_vn2_zc, VeneerRoutine(RT__Err_VR), en_ao,
                index_ao, size_ao, type_ao, an_ao);

            /* We have to clear any of AO1, AO2, AO3 off the stack if
               present, so that we can achieve the same effect on the stack
               that executing the opcode would have had */

            if ((AO1.Type == VARIABLE_OT) && (AO1.Value == 0)) PopZmStack();
            if ((AO2.Type == VARIABLE_OT) && (AO2.Value == 0)) PopZmStack();
            if ((AO3.Type == VARIABLE_OT) && (AO3.Value == 0))
            {
                if ((oc == loadb_zc) || (oc == loadw_zc))
                {
                    AssemblezStore(AO3, zero_ao);
                }
                else PopZmStack();
            }
            AssemblezJump(final_label);

            AssembleLabelNo(passed_label);
            if ((oc == loadb_zc) || (oc == loadw_zc))
                Assemblez2To(oc, AO1, AO2, AO3);
            else
                Assemblez3(oc, AO1, AO2, AO3);
            AssembleLabelNo(final_label);
            return;
        }

        /* Otherwise, compile a call to the veneer which verifies that
           the proposed read/write is within dynamic Z-machine memory. */

        switch (oc)
        {
            case loadb_zc: vr = RT__ChLDB_VR; break;
            case loadw_zc: vr = RT__ChLDW_VR; break;
            case storeb_zc: vr = RT__ChSTB_VR; break;
            case storew_zc: vr = RT__ChSTW_VR; break;
            default: CompilerError("unknown array opcode"); break;
        }

        if ((oc == loadb_zc) || (oc == loadw_zc))
            Assemblez3To(call_vs_zc, VeneerRoutine(vr), AO1, AO2, AO3);
        else
            Assemblez4(call_vn_zc, VeneerRoutine(vr), AO1, AO2, AO3);
    }

    /// <summary>C: <c>static check_nonzero_at_runtime_z</c>: <c>assembly_operand (assembly_operand, int, int)</c></summary>
    internal AssemblyOperand CheckNonzeroAtRuntimeZ(AssemblyOperand AO1, int error_label, int rte_number)
    {
        AssemblyOperand AO2 = default, AO3 = default;
        int check_sp = FALSE, passed_label, failed_label, last_label;
        if (VeneerMode != 0) return AO1;

        /*  Assemble to code to check that the operand AO1 is ofclass Object:
            if it is, execution should continue and the stack should be
            unchanged.  Otherwise, call the veneer's run-time-error routine
            with the given error number, and then: if the label isn't -1,
            switch execution to this label, with the value popped from
            the stack if it was on the stack in the first place;
            if the label is -1, either replace the top of the stack with
            the constant 2, or return the operand (short constant) 2.

            The point of 2 is that object 2 is the class-object Object
            and therefore has no parent, child or sibling, so that the
            built-in tree functions will safely return 0 on this object. */

        /*  Sometimes we can already see that the object number is valid. */
        if (((AO1.Type == LONG_CONSTANT_OT) || (AO1.Type == SHORT_CONSTANT_OT))
            && (AO1.Marker == 0) && (AO1.Value >= 1) && (AO1.Value < NoObjects))
            return AO1;

        passed_label = AllocLabel();
        failed_label = AllocLabel();
        INITAOTV(ref AO2, LONG_CONSTANT_OT, actual_largest_object_SC);
        AO2.Marker = INCON_MV;
        INITAOTV(ref AO3, SHORT_CONSTANT_OT, 5);

        if ((rte_number == IN_RTE) || (rte_number == HAS_RTE)
            || (rte_number == PROPERTY_RTE) || (rte_number == PROP_NUM_RTE)
            || (rte_number == PROP_ADD_RTE))
        {   /* Allow classes */
            AO3.Value = 1;
            if ((AO1.Type == VARIABLE_OT) && (AO1.Value == 0))
            {   /* That is, if AO1 is the stack pointer */
                check_sp = TRUE;
                AssemblezStore(TempVar2, AO1);
                AssemblezStore(AO1, TempVar2);
                Assemblez2Branch(jg_zc, AO3, TempVar2, failed_label, TRUE);
                Assemblez2Branch(jg_zc, TempVar2, AO2, passed_label, FALSE);
            }
            else
            {
                Assemblez2Branch(jg_zc, AO3, AO1, failed_label, TRUE);
                Assemblez2Branch(jg_zc, AO1, AO2, passed_label, FALSE);
            }
        }
        else
        {
            if ((AO1.Type == VARIABLE_OT) && (AO1.Value == 0))
            {   /* That is, if AO1 is the stack pointer */
                check_sp = TRUE;
                AssemblezStore(TempVar2, AO1);
                AssemblezStore(AO1, TempVar2);
                Assemblez2Branch(jg_zc, AO3, TempVar2, failed_label, TRUE);
                Assemblez2Branch(jg_zc, TempVar2, AO2, failed_label, TRUE);
                AO3.Value = 1;
                Assemblez2Branch(jin_zc, TempVar2, AO3, passed_label, FALSE);
            }
            else
            {
                Assemblez2Branch(jg_zc, AO3, AO1, failed_label, TRUE);
                Assemblez2Branch(jg_zc, AO1, AO2, failed_label, TRUE);
                AO3.Value = 1;
                Assemblez2Branch(jin_zc, AO1, AO3, passed_label, FALSE);
            }
        }

        AssembleLabelNo(failed_label);
        INITAOTV(ref AO2, SHORT_CONSTANT_OT, rte_number);
        if (VersionNumber >= 5)
            Assemblez3(call_vn_zc, VeneerRoutine(RT__Err_VR), AO2, AO1);
        else
            Assemblez3To(call_zc, VeneerRoutine(RT__Err_VR), AO2, AO1, TempVar2);

        if (error_label != -1)
        {   /* Jump to the error label */
            if (error_label == -3) Assemblez0(rfalse_zc);
            else if (error_label == -4) Assemblez0(rtrue_zc);
            else AssemblezJump(error_label);
        }
        else
        {
            if (check_sp != 0)
            {   /* Push the short constant 2 */
                INITAOTV(ref AO2, SHORT_CONSTANT_OT, 2);
                AssemblezStore(AO1, AO2);
            }
            else
            {   /* Store either short constant 2 or the operand's value in
                   the temporary variable */
                INITAOTV(ref AO2, SHORT_CONSTANT_OT, 2);
                AO3 = TempVar2; AssemblezStore(AO3, AO2);
                last_label = AllocLabel();
                AssemblezJump(last_label);
                AssembleLabelNo(passed_label);
                AssemblezStore(AO3, AO1);
                AssembleLabelNo(last_label);
                return AO3;
            }
        }
        AssembleLabelNo(passed_label);
        return AO1;
    }

    /// <summary>C: <c>static compile_conditional_z</c>: <c>void (int, assembly_operand, assembly_operand, int, int)</c></summary>
    internal void CompileConditionalZ(int oc, AssemblyOperand AO1, AssemblyOperand AO2, int label, int flag)
    {
        AssemblyOperand AO3 = default; int the_zc, error_label = label,
        va_flag = FALSE, va_label = 0;

        switch (oc)
        {
            case test_attr_zc:
                CheckWarnSymbolType(in AO1, OBJECT_T, 0, "\"has/hasnt\" expression");
                CheckWarnSymbolType(in AO2, ATTRIBUTE_T, 0, "\"has/hasnt\" expression");
                break;
            case jin_zc:
                CheckWarnSymbolType(in AO1, OBJECT_T, 0, "\"in/notin\" expression");
                CheckWarnSymbolType(in AO2, OBJECT_T, CLASS_T, "\"in/notin\" expression");
                break;
            case 200:
                /* first argument can be anything */
                CheckWarnSymbolType(in AO2, CLASS_T, 0, "\"ofclass\" expression");
                break;
            case 201:
                /* first argument can be anything */
                CheckWarnSymbolType(in AO2, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\"provides\" expression");
                break;
        }

        if (oc < 200)
        {
            if ((RuntimeErrorCheckingSwitch != 0) && (oc == jin_zc))
            {
                if (flag != 0) error_label = AllocLabel();
                AO1 = CheckNonzeroAtRuntime(AO1, error_label, IN_RTE);
            }
            if ((RuntimeErrorCheckingSwitch != 0) && (oc == test_attr_zc))
            {
                if (flag != 0) error_label = AllocLabel();
                AO1 = CheckNonzeroAtRuntime(AO1, error_label, HAS_RTE);
                switch (AO2.Type)
                {
                    case SHORT_CONSTANT_OT:
                    case LONG_CONSTANT_OT:
                        if (AO2.Marker == 0)
                        {
                            if ((AO2.Value < 0) || (AO2.Value > 47))
                                Error("'has'/'hasnt' applied to illegal attribute number");
                            break;
                        }
                        /* Fall through */
                        goto case VARIABLE_OT;
                    case VARIABLE_OT:
                        {
                            int pa_label = AllocLabel(), fa_label = AllocLabel();
                            AssemblyOperand en_ao, zero_ao = default, max_ao;
                            AssemblezStore(TempVar1, AO1);
                            if ((AO1.Type == VARIABLE_OT) && (AO1.Value == 0))
                                AssemblezStore(AO1, TempVar1);
                            AssemblezStore(TempVar2, AO2);
                            if ((AO2.Type == VARIABLE_OT) && (AO2.Value == 0))
                                AssemblezStore(AO2, TempVar2);
                            INITAOT(ref zero_ao, SHORT_CONSTANT_OT);
                            zero_ao.Value = 0;
                            max_ao = zero_ao; max_ao.Value = 48;
                            Assemblez2Branch(jl_zc, TempVar2, zero_ao, fa_label, TRUE);
                            Assemblez2Branch(jl_zc, TempVar2, max_ao, pa_label, TRUE);
                            AssembleLabelNo(fa_label);
                            en_ao = zero_ao; en_ao.Value = 19;
                            Assemblez4(call_vn_zc, VeneerRoutine(RT__Err_VR),
                                en_ao, TempVar1, TempVar2);
                            va_flag = TRUE; va_label = AllocLabel();
                            AssemblezJump(va_label);
                            AssembleLabelNo(pa_label);
                        }
                        break;
                }
            }
            Assemblez2Branch(oc, AO1, AO2, label, flag);
            if (error_label != label) AssembleLabelNo(error_label);
            if (va_flag != 0) AssembleLabelNo(va_label);
            return;
        }

        INITAOTV(ref AO3, VARIABLE_OT, 0);

        the_zc = (VersionNumber == 3) ? call_zc : call_vs_zc;
        if (oc == 201)
            Assemblez3To(the_zc, VeneerRoutine(OP__Pr_VR), AO1, AO2, AO3);
        else
            Assemblez3To(the_zc, VeneerRoutine(OC__Cl_VR), AO1, AO2, AO3);

        Assemblez1Branch(jz_zc, AO3, label, (flag == 0) ? 1 : 0);
    }

    /* Pinhole optimizer for simple expression trees. */

    /// <summary>C: <c>static try_optimize_expr_z</c>: <c>int (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal int TryOptimizeExprZ(int o_n, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand st)
    {
        switch (o_n)
        {

            case add_zc:
                if (OperandsIdentical(in o1, in st) != 0 && o2.Type == SHORT_CONSTANT_OT && o2.Value == 1 && o2.Marker == 0)
                {
                    /* x = x + 1 ==> x++ */
                    AssemblezInc(st);
                    return TRUE;
                }
                if (OperandsIdentical(in o2, in st) != 0 && o1.Type == SHORT_CONSTANT_OT && o1.Value == 1 && o1.Marker == 0)
                {
                    /* x = 1 + x ==> x++ */
                    AssemblezInc(st);
                    return TRUE;
                }
                if (o2.Type == SHORT_CONSTANT_OT && o2.Value == 0 && o2.Marker == 0)
                {
                    if (OperandsIdentical(in o1, in st) != 0)
                    {
                        /* x = x + 0 ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = x + 0 ==> store */
                        AssemblezStore(st, o1);
                        return TRUE;
                    }
                }
                if (o1.Type == SHORT_CONSTANT_OT && o1.Value == 0 && o1.Marker == 0)
                {
                    if (OperandsIdentical(in o2, in st) != 0)
                    {
                        /* x = 0 + x ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = 0 + x ==> store */
                        AssemblezStore(st, o2);
                        return TRUE;
                    }
                }
                break;

            case sub_zc:
                if (OperandsIdentical(in o1, in st) != 0 && o2.Type == SHORT_CONSTANT_OT && o2.Value == 1 && o2.Marker == 0)
                {
                    /* x = x - 1 ==> x-- */
                    AssemblezDec(st);
                    return TRUE;
                }
                if (o2.Type == SHORT_CONSTANT_OT && o2.Value == 0 && o2.Marker == 0)
                {
                    if (OperandsIdentical(in o1, in st) != 0)
                    {
                        /* x = x - 0 ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = x - 0 ==> store */
                        AssemblezStore(st, o1);
                        return TRUE;
                    }
                }
                break;

            case mul_zc:
                if (o2.Type == SHORT_CONSTANT_OT && o2.Value == 1 && o2.Marker == 0)
                {
                    if (OperandsIdentical(in o1, in st) != 0)
                    {
                        /* x = x * 1 ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = x * 1 ==> store */
                        AssemblezStore(st, o1);
                        return TRUE;
                    }
                }
                if (o1.Type == SHORT_CONSTANT_OT && o1.Value == 1 && o1.Marker == 0)
                {
                    if (OperandsIdentical(in o2, in st) != 0)
                    {
                        /* x = 1 * x ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = 1 * x ==> store */
                        AssemblezStore(st, o2);
                        return TRUE;
                    }
                }
                break;

            case div_zc:
                if (o2.Type == SHORT_CONSTANT_OT && o2.Value == 1 && o2.Marker == 0)
                {
                    if (OperandsIdentical(in o1, in st) != 0)
                    {
                        /* x = x / 1 ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = x / 1 ==> store */
                        AssemblezStore(st, o1);
                        return TRUE;
                    }
                }
                break;
        }

        return FALSE;
    }

    /// <summary>C: <c>static try_optimize_expr_g</c>: <c>int (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal int TryOptimizeExprG(int o_n, AssemblyOperand o1, AssemblyOperand o2, AssemblyOperand st)
    {
        switch (o_n)
        {

            case add_gc:
                if (o2.Type == ZEROCONSTANT_OT && o2.Value == 0 && o2.Marker == 0)
                {
                    if (OperandsIdentical(in o1, in st) != 0)
                    {
                        /* x = x + 0 ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = x + 0 ==> store */
                        AssemblegStore(st, o1);
                        return TRUE;
                    }
                }
                if (o1.Type == ZEROCONSTANT_OT && o1.Value == 0 && o1.Marker == 0)
                {
                    if (OperandsIdentical(in o2, in st) != 0)
                    {
                        /* x = 0 + x ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = 0 + x ==> store */
                        AssemblegStore(st, o2);
                        return TRUE;
                    }
                }
                break;

            case sub_gc:
                if (o2.Type == ZEROCONSTANT_OT && o2.Value == 0 && o2.Marker == 0)
                {
                    if (OperandsIdentical(in o1, in st) != 0)
                    {
                        /* x = x - 0 ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = x - 0 ==> store */
                        AssemblegStore(st, o1);
                        return TRUE;
                    }
                }
                break;

            case mul_gc:
                if (o2.Type == BYTECONSTANT_OT && o2.Value == 1 && o2.Marker == 0)
                {
                    if (OperandsIdentical(in o1, in st) != 0)
                    {
                        /* x = x * 1 ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = x * 1 ==> store */
                        AssemblegStore(st, o1);
                        return TRUE;
                    }
                }
                if (o1.Type == BYTECONSTANT_OT && o1.Value == 1 && o1.Marker == 0)
                {
                    if (OperandsIdentical(in o2, in st) != 0)
                    {
                        /* x = 1 * x ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = 1 * x ==> store */
                        AssemblegStore(st, o2);
                        return TRUE;
                    }
                }
                break;

            case div_gc:
                if (o2.Type == BYTECONSTANT_OT && o2.Value == 1 && o2.Marker == 0)
                {
                    if (OperandsIdentical(in o1, in st) != 0)
                    {
                        /* x = x / 1 ==> skip */
                        return TRUE;
                    }
                    else
                    {
                        /* y = x / 1 ==> store */
                        AssemblegStore(st, o1);
                        return TRUE;
                    }
                }
                break;
        }

        return FALSE;
    }

    /// <summary>C: <c>static value_in_void_context_g</c>: <c>void (assembly_operand)</c></summary>
    internal void ValueInVoidContextG(AssemblyOperand AO)
    {
        CStr t;

        switch (AO.Type)
        {
            case CONSTANT_OT:
            case HALFCONSTANT_OT:
            case BYTECONSTANT_OT:
            case ZEROCONSTANT_OT:
                t = "<constant>";
                if (AO.Marker == SYMBOL_MV)
                    t = (Symbols[AO.Value].Name);
                break;
            case GLOBALVAR_OT:
            case LOCALVAR_OT:
                t = VariableName(AO.Value);
                break;
            default:
                CompilerError("Unable to print value in void context");
                t = "<expression>";
                break;
        }
        VivcFlag = TRUE;

        EbfError("expression with side-effects", t);
    }

    /// <summary>C: <c>static write_result_g</c>: <c>void (assembly_operand, assembly_operand)</c></summary>
    internal void WriteResultG(AssemblyOperand to, AssemblyOperand from)
    {
        if (to.Value == from.Value && to.Type == from.Type) return;
        AssemblegStore(to, from);
    }

    /// <summary>C: <c>static access_memory_g</c>: <c>void (int, assembly_operand, assembly_operand, assembly_operand)</c></summary>
    internal void AccessMemoryG(int oc, AssemblyOperand AO1, AssemblyOperand AO2, AssemblyOperand AO3)
    {
        int vr = 0;
        int data_len, read_flag;
        AssemblyOperand zero_ao = default, max_ao, size_ao = default, en_ao, type_ao = default, an_ao,
            index_ao, five_ao;
        int passed_label, failed_label, final_label, x = 0, y = 0;

        if ((oc == aloadb_gc) || (oc == astoreb_gc)) data_len = 1;
        else if ((oc == aloads_gc) || (oc == astores_gc)) data_len = 2;
        else data_len = 4;

        if ((oc == aloadb_gc) || (oc == aloads_gc) || (oc == aload_gc))
            read_flag = TRUE;
        else
            read_flag = FALSE;

        INITAO(ref zero_ao);
        INITAO(ref size_ao);
        INITAO(ref type_ao);

        if (AO1.Marker == ARRAY_MV || AO1.Marker == STATIC_ARRAY_MV)
        {
            size_ao = zero_ao; size_ao.Value = -1;
            for (x = 0; x < NoArrays; x++)
            {
                if (((AO1.Marker == ARRAY_MV) == (Arrays[x].Loc == 0))
                    && (AO1.Value == Symbols[Arrays[x].Symbol].Value))
                {
                    size_ao.Value = Arrays[x].Size; y = x;
                }
            }
            if (size_ao.Value == -1) CompilerError("Array size can't be found");

            type_ao = zero_ao; type_ao.Value = Arrays[y].Type;

            if (Arrays[y].Loc != 0 && read_flag == 0)
            {
                Error("Cannot write to a static array");
            }

            if (IsSystemfile() == 0)
            {
                if (data_len == 1)
                {
                    if ((Arrays[y].Type == WORD_ARRAY)
                        || (Arrays[y].Type == TABLE_ARRAY))
                        Warning("Using '->' to access a --> or table array");
                }
                else
                {
                    if ((Arrays[y].Type == BYTE_ARRAY)
                        || (Arrays[y].Type == STRING_ARRAY))
                        Warning("Using '-->' to access a -> or string array");
                }
            }
        }


        if ((RuntimeErrorCheckingSwitch == 0) || (VeneerMode != 0))
        {
            Assembleg3(oc, AO1, AO2, AO3);
            return;
        }

        /* If we recognise AO1 as arising textually from a declared
           array, we can check bounds explicitly. */

        if (AO1.Marker == ARRAY_MV || AO1.Marker == STATIC_ARRAY_MV)
        {
            /* Calculate the largest permitted array entry + 1
               Here "size_ao.value" = largest permitted entry of its own kind */
            max_ao = size_ao;
            if (data_len == 1
                && ((Arrays[y].Type == WORD_ARRAY)
                    || (Arrays[y].Type == TABLE_ARRAY)))
            {
                max_ao.Value = size_ao.Value * 4 + 3;
                type_ao.Value += 8;
            }
            if (data_len == 4
                && ((Arrays[y].Type == BYTE_ARRAY)
                    || (Arrays[y].Type == STRING_ARRAY)
                    || (Arrays[y].Type == BUFFER_ARRAY)))
            {
                max_ao.Value = (size_ao.Value - 3) / 4;
                type_ao.Value += 16;
            }
            max_ao.Value++;

            /* Can't write to the size entry in a string or table */
            if (((Arrays[y].Type == STRING_ARRAY)
                 || (Arrays[y].Type == TABLE_ARRAY))
                && (read_flag == 0))
            {
                if ((Arrays[y].Type == TABLE_ARRAY) && data_len == 1)
                    zero_ao.Value = 4;
                else zero_ao.Value = 1;
            }

            en_ao = zero_ao; en_ao.Value = ABOUNDS_RTE;

            switch (oc)
            {
                case aloadb_gc: en_ao.Value = ABOUNDS_RTE; break;
                case aload_gc: en_ao.Value = ABOUNDS_RTE + 1; break;
                case astoreb_gc: en_ao.Value = ABOUNDS_RTE + 2; break;
                case astore_gc: en_ao.Value = ABOUNDS_RTE + 3; break;
            }

            SetConstantOt(ref zero_ao);
            SetConstantOt(ref size_ao);
            SetConstantOt(ref max_ao);
            SetConstantOt(ref type_ao);
            SetConstantOt(ref en_ao);

            /* If we recognize A02 as a constant, we can do the test right
               now. */
            if (IsConstantOt(AO2.Type) != 0 && AO2.Marker == 0)
            {
                if (AO2.Value < zero_ao.Value || AO2.Value >= max_ao.Value)
                {
                    Error("Array reference is out-of-bounds");
                }
                Assembleg3(oc, AO1, AO2, AO3);
                return;
            }

            passed_label = AllocLabel();
            failed_label = AllocLabel();
            final_label = AllocLabel();

            index_ao = AO2;
            if ((AO2.Type == LOCALVAR_OT) && (AO2.Value == 0))
            {
                AssemblegStore(TempVar2, AO2); /* ### could peek */
                AssemblegStore(AO2, TempVar2);
                index_ao = TempVar2;
            }
            Assembleg2Branch(jlt_gc, index_ao, zero_ao, failed_label);
            Assembleg2Branch(jlt_gc, index_ao, max_ao, passed_label);
            AssembleLabelNo(failed_label);

            an_ao = zero_ao; an_ao.Value = y;
            SetConstantOt(ref an_ao);
            five_ao = zero_ao; five_ao.Value = 5;
            SetConstantOt(ref five_ao);

            /* Call the error veneer routine. */
            AssemblegStore(StackPointer, an_ao);
            AssemblegStore(StackPointer, type_ao);
            AssemblegStore(StackPointer, size_ao);
            AssemblegStore(StackPointer, index_ao);
            AssemblegStore(StackPointer, en_ao);
            Assembleg3(call_gc, VeneerRoutine(RT__Err_VR),
                five_ao, ZeroOperand);

            /* We have to clear any of AO1, AO2, AO3 off the stack if
               present, so that we can achieve the same effect on the stack
               that executing the opcode would have had */

            if ((AO1.Type == LOCALVAR_OT) && (AO1.Value == 0))
                Assembleg2(copy_gc, StackPointer, ZeroOperand);
            if ((AO2.Type == LOCALVAR_OT) && (AO2.Value == 0))
                Assembleg2(copy_gc, StackPointer, ZeroOperand);
            if ((AO3.Type == LOCALVAR_OT) && (AO3.Value == 0))
            {
                if ((oc == aloadb_gc) || (oc == aload_gc))
                {
                    AssemblegStore(AO3, zero_ao);
                }
                else Assembleg2(copy_gc, StackPointer, ZeroOperand);
            }
            AssemblegJump(final_label);

            AssembleLabelNo(passed_label);
            Assembleg3(oc, AO1, AO2, AO3);
            AssembleLabelNo(final_label);
            return;
        }

        /* Otherwise, compile a call to the veneer which verifies that
           the proposed read/write is within dynamic Z-machine memory. */

        switch (oc)
        {
            case aloadb_gc: vr = RT__ChLDB_VR; break;
            case aload_gc: vr = RT__ChLDW_VR; break;
            case astoreb_gc: vr = RT__ChSTB_VR; break;
            case astore_gc: vr = RT__ChSTW_VR; break;
            default: CompilerError("unknown array opcode"); break;
        }

        if ((oc == aloadb_gc) || (oc == aload_gc))
            AssemblegCall2(VeneerRoutine(vr), AO1, AO2, AO3);
        else
            AssemblegCall3(VeneerRoutine(vr), AO1, AO2, AO3, ZeroOperand);
    }

    /// <summary>C: <c>static check_nonzero_at_runtime_g</c>: <c>assembly_operand (assembly_operand, int, int)</c></summary>
    internal AssemblyOperand CheckNonzeroAtRuntimeG(AssemblyOperand AO1, int error_label, int rte_number)
    {
        AssemblyOperand AO, AO2 = default, AO3 = default;
        int ln;
        int check_sp = FALSE, passed_label, failed_label, last_label;
        int pre_unreach;

        if (VeneerMode != 0)
            return AO1;

        /*  Assemble to code to check that the operand AO1 is ofclass Object:
            if it is, execution should continue and the stack should be
            unchanged.  Otherwise, call the veneer's run-time-error routine
            with the given error number, and then: if the label isn't -1,
            switch execution to this label, with the value popped from
            the stack if it was on the stack in the first place;
            if the label is -1, either replace the top of the stack with
            the constant symbol (class-object) Object.

            The Object has no parent, child or sibling, so that the
            built-in tree functions will safely return 0 on this object. */

        /*  Sometimes we can already see that the object number is valid. */
        if (AO1.Marker == OBJECT_MV &&
            ((AO1.Value >= 1) && (AO1.Value <= NoObjects)))
        {
            return AO1;
        }

        pre_unreach = ExecutionNeverReachesHere;

        passed_label = AllocLabel();
        failed_label = AllocLabel();

        if ((AO1.Type == LOCALVAR_OT) && (AO1.Value == 0) && (AO1.Marker == 0))
        {
            /* That is, if AO1 is the stack pointer */
            check_sp = TRUE;
            AssemblegStore(TempVar2, StackPointer);
            AssemblegStore(StackPointer, TempVar2);
            AO = TempVar2;
        }
        else
        {
            AO = AO1;
        }

        if ((rte_number == IN_RTE) || (rte_number == HAS_RTE)
            || (rte_number == PROPERTY_RTE) || (rte_number == PROP_NUM_RTE)
            || (rte_number == PROP_ADD_RTE))
        {
            /* Allow classes */
            /* Test if zero... */
            Assembleg1Branch(jz_gc, AO, failed_label);
            if (pre_unreach == 0 && ExecutionNeverReachesHere != 0)
                ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
            /* Test if first byte is 0x70... */
            Assembleg3(aloadb_gc, AO, ZeroOperand, StackPointer);
            INITAO(ref AO3);
            AO3.Value = 0x70; /* type byte -- object */
            SetConstantOt(ref AO3);
            Assembleg2Branch(jeq_gc, StackPointer, AO3, passed_label);
        }
        else
        {
            /* Test if zero... */
            Assembleg1Branch(jz_gc, AO, failed_label);
            if (pre_unreach == 0 && ExecutionNeverReachesHere != 0)
                ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
            /* Test if first byte is 0x70... */
            Assembleg3(aloadb_gc, AO, ZeroOperand, StackPointer);
            INITAO(ref AO3);
            AO3.Value = 0x70; /* type byte -- object */
            SetConstantOt(ref AO3);
            Assembleg2Branch(jne_gc, StackPointer, AO3, failed_label);
            /* Test if inside the "Class" object... */
            INITAOTV(ref AO3, BYTECONSTANT_OT, GOBJFIELD_PARENT());
            Assembleg3(aload_gc, AO, AO3, StackPointer);
            ln = GetSymbolIndex("Class");
            if (ln < 0)
            {
                Error("No 'Class' object found");
                AO3 = ZeroOperand;
            }
            else
            {
                AO3.Value = Symbols[ln].Value;
                AO3.Marker = OBJECT_MV;
                AO3.Type = CONSTANT_OT;
            }
            Assembleg2Branch(jne_gc, StackPointer, AO3, passed_label);
        }

        AssembleLabelNo(failed_label);
        INITAO(ref AO2);
        AO2.Value = rte_number;
        SetConstantOt(ref AO2);
        AssemblegCall2(VeneerRoutine(RT__Err_VR), AO2, AO1, ZeroOperand);

        if (error_label != -1)
        {
            /* Jump to the error label */
            if (error_label == -3) Assembleg1(return_gc, ZeroOperand);
            else if (error_label == -4) Assembleg1(return_gc, OneOperand);
            else AssemblegJump(error_label);
        }
        else
        {
            /* Build the symbol for "Object" */
            ln = GetSymbolIndex("Object");
            if (ln < 0)
            {
                Error("No 'Object' object found");
                AO2 = ZeroOperand;
            }
            else
            {
                AO2.Value = Symbols[ln].Value;
                AO2.Marker = OBJECT_MV;
                AO2.Type = CONSTANT_OT;
            }
            if (check_sp != 0)
            {
                /* Push "Object" */
                AssemblegStore(AO1, AO2);
            }
            else
            {
                /* Store either "Object" or the operand's value in the temporary
                   variable. */
                AssemblegStore(TempVar2, AO2);
                last_label = AllocLabel();
                AssemblegJump(last_label);
                AssembleLabelNo(passed_label);
                AssemblegStore(TempVar2, AO1);
                AssembleLabelNo(last_label);
                return TempVar2;
            }
        }

        AssembleLabelNo(passed_label);
        return AO1;
    }

    /// <summary>
    /// C: <c>static compile_conditional_g</c>: <c>void (condclass *, assembly_operand, assembly_operand, int, int)</c>.
    /// Upstream's pointer into <c>condclasses</c> is here its index there, <paramref name="cc"/>.
    /// </summary>
    internal void CompileConditionalG(int cc, AssemblyOperand AO1, AssemblyOperand AO2, int label, int flag)
    {
        AssemblyOperand AO4 = default;
        int the_zc, error_label = label,
            va_flag = FALSE, va_label = 0;

        the_zc = (flag != 0 ? Condclasses[cc].Posform : Condclasses[cc].Negform);

        if (the_zc == -1)
        {
            switch (cc * 2 + 500)
            {

                case HAS_CC:
                    CheckWarnSymbolType(in AO1, OBJECT_T, 0, "\"has/hasnt\" expression");
                    CheckWarnSymbolType(in AO2, ATTRIBUTE_T, 0, "\"has/hasnt\" expression");
                    if (RuntimeErrorCheckingSwitch != 0)
                    {
                        if (flag != 0)
                            error_label = AllocLabel();
                        AO1 = CheckNonzeroAtRuntime(AO1, error_label, HAS_RTE);
                        if (IsConstantOt(AO2.Type) != 0 && AO2.Marker == 0)
                        {
                            if ((AO2.Value < 0) || (AO2.Value >= NUM_ATTR_BYTES * 8))
                            {
                                Error("'has'/'hasnt' applied to illegal attribute number");
                            }
                        }
                        else
                        {
                            int pa_label = AllocLabel(), fa_label = AllocLabel();
                            AssemblyOperand en_ao = default, max_ao = default;

                            if ((AO1.Type == LOCALVAR_OT) && (AO1.Value == 0))
                            {
                                if ((AO2.Type == LOCALVAR_OT) && (AO2.Value == 0))
                                {
                                    Assembleg2(stkpeek_gc, ZeroOperand, TempVar1);
                                    Assembleg2(stkpeek_gc, OneOperand, TempVar2);
                                }
                                else
                                {
                                    Assembleg2(stkpeek_gc, ZeroOperand, TempVar1);
                                    AssemblegStore(TempVar2, AO2);
                                }
                            }
                            else
                            {
                                AssemblegStore(TempVar1, AO1);
                                if ((AO2.Type == LOCALVAR_OT) && (AO2.Value == 0))
                                {
                                    Assembleg2(stkpeek_gc, ZeroOperand, TempVar2);
                                }
                                else
                                {
                                    AssemblegStore(TempVar2, AO2);
                                }
                            }

                            INITAO(ref max_ao);
                            max_ao.Value = NUM_ATTR_BYTES * 8;
                            SetConstantOt(ref max_ao);
                            Assembleg2Branch(jlt_gc, TempVar2, ZeroOperand, fa_label);
                            Assembleg2Branch(jlt_gc, TempVar2, max_ao, pa_label);
                            AssembleLabelNo(fa_label);
                            INITAO(ref en_ao);
                            en_ao.Value = 19; /* INVALIDATTR_RTE */
                            SetConstantOt(ref en_ao);
                            AssemblegStore(StackPointer, TempVar2);
                            AssemblegStore(StackPointer, TempVar1);
                            AssemblegStore(StackPointer, en_ao);
                            Assembleg3(call_gc, VeneerRoutine(RT__Err_VR),
                                ThreeOperand, ZeroOperand);
                            va_flag = TRUE;
                            va_label = AllocLabel();
                            AssemblegJump(va_label);
                            AssembleLabelNo(pa_label);
                        }
                    }
                    if (IsConstantOt(AO2.Type) != 0 && AO2.Marker == 0)
                    {
                        AO2.Value += 8;
                        SetConstantOt(ref AO2);
                    }
                    else
                    {
                        INITAO(ref AO4);
                        AO4.Value = 8;
                        AO4.Type = BYTECONSTANT_OT;
                        if ((AO1.Type == LOCALVAR_OT) && (AO1.Value == 0))
                        {
                            if ((AO2.Type == LOCALVAR_OT) && (AO2.Value == 0))
                                Assembleg0(stkswap_gc);
                            Assembleg3(add_gc, AO2, AO4, StackPointer);
                            Assembleg0(stkswap_gc);
                        }
                        else
                        {
                            Assembleg3(add_gc, AO2, AO4, StackPointer);
                        }
                        AO2 = StackPointer;
                    }
                    Assembleg3(aloadbit_gc, AO1, AO2, StackPointer);
                    the_zc = (flag != 0 ? jnz_gc : jz_gc);
                    AO1 = StackPointer;
                    break;

                case IN_CC:
                    CheckWarnSymbolType(in AO1, OBJECT_T, 0, "\"in/notin\" expression");
                    CheckWarnSymbolType(in AO2, OBJECT_T, CLASS_T, "\"in/notin\" expression");
                    if (RuntimeErrorCheckingSwitch != 0)
                    {
                        if (flag != 0)
                            error_label = AllocLabel();
                        AO1 = CheckNonzeroAtRuntime(AO1, error_label, IN_RTE);
                    }
                    INITAO(ref AO4);
                    AO4.Value = GOBJFIELD_PARENT();
                    AO4.Type = BYTECONSTANT_OT;
                    Assembleg3(aload_gc, AO1, AO4, StackPointer);
                    AO1 = StackPointer;
                    the_zc = (flag != 0 ? jeq_gc : jne_gc);
                    break;

                case OFCLASS_CC:
                    /* first argument can be anything */
                    CheckWarnSymbolType(in AO2, CLASS_T, 0, "\"ofclass\" expression");
                    AssemblegCall2(VeneerRoutine(OC__Cl_VR), AO1, AO2, StackPointer);
                    the_zc = (flag != 0 ? jnz_gc : jz_gc);
                    AO1 = StackPointer;
                    break;

                case PROVIDES_CC:
                    /* first argument can be anything */
                    CheckWarnSymbolType(in AO2, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\"provides\" expression");
                    AssemblegCall2(VeneerRoutine(OP__Pr_VR), AO1, AO2, StackPointer);
                    the_zc = (flag != 0 ? jnz_gc : jz_gc);
                    AO1 = StackPointer;
                    break;

                default:
                    Error("condition not yet supported in Glulx");
                    return;
            }
        }

        if (the_zc == jnz_gc || the_zc == jz_gc)
            Assembleg1Branch(the_zc, AO1, label);
        else
            Assembleg2Branch(the_zc, AO1, AO2, label);
        if (error_label != label) AssembleLabelNo(error_label);
        if (va_flag != 0) AssembleLabelNo(va_label);
    }

    /// <summary>C: <c>static value_in_void_context</c>: <c>void (assembly_operand)</c></summary>
    internal void ValueInVoidContext(AssemblyOperand AO)
    {
        if (GlulxMode == 0)
            ValueInVoidContextZ(AO);
        else
            ValueInVoidContextG(AO);
    }

    /// <summary>C: <c>check_nonzero_at_runtime</c>: <c>assembly_operand (assembly_operand, int, int)</c></summary>
    internal AssemblyOperand CheckNonzeroAtRuntime(AssemblyOperand AO1, int error_label, int rte_number)
    {
        if (GlulxMode == 0)
            return CheckNonzeroAtRuntimeZ(AO1, error_label, rte_number);
        else
            return CheckNonzeroAtRuntimeG(AO1, error_label, rte_number);
    }

    /// <summary>C: <c>static generate_code_from</c>: <c>void (int, int)</c></summary>
    internal void GenerateCodeFrom(int n, int void_flag)
    {
        /*  When void, this must not leave anything on the stack. */

        int i, j, below, above, opnum, arity; AssemblyOperand Result = default;

        below = ET[n].Down; above = ET[n].Up;
        if (below == -1)
        {
            if ((void_flag != 0) && (ET[n].Value.Type != OMITTED_OT))
                ValueInVoidContext(ET[n].Value);
            return;
        }

        opnum = ET[n].OperatorNumber;

        if (opnum == COMMA_OP)
        {
            GenerateCodeFrom(below, TRUE);
            GenerateCodeFrom(ET[below].Right, void_flag);
            ET[n].Value = ET[ET[below].Right].Value;
            goto OperatorGenerated;
        }

        if ((opnum == LOGAND_OP) || (opnum == LOGOR_OP))
        {
            GenerateCodeFrom(below, FALSE);
            if (ExecutionNeverReachesHere != 0)
            {
                /* If the condition never falls through to here, then it
                   was an "... && 0 && ..." test. Our convention is to skip
                   the "not reached" warnings for this case. */
                ExecutionNeverReachesHere |= EXECSTATE_NOWARN;
            }
            GenerateCodeFrom(ET[below].Right, FALSE);
            goto OperatorGenerated;
        }

        if (opnum == -1)
        {
            /*  Signifies a SETEQUALS_OP which has already been done */

            ET[n].Down = -1; return;
        }

        /*  Note that (except in the cases of comma and logical and/or) it
            is essential to code generate the operands right to left, because
            of the peculiar way the Z-machine's stack works:

                @sub sp sp -> a;

            (for instance) pulls to the first operand, then the second.  So

                @mul a 2 -> sp;
                @add b 7 -> sp;
                @sub sp sp -> a;

            calculates (b+7)-(a*2), not the other way around (as would be more
            usual in stack machines evaluating expressions written in reverse
            Polish notation).  (Basically this is because the Z-machine was
            designed to implement a LISP-like language naturally expressed
            in forward Polish notation: (PLUS 3 4), for instance.)               */

        /*  And the Glulx machine follows the Z-machine in this respect. */

        i = below; arity = 0;
        while (i != -1)
        {
            i = ET[i].Right; arity++;
        }
        for (j = arity; j > 0; j--)
        {
            int k = 1;
            i = below;
            while (k < j)
            {
                k++; i = ET[i].Right;
            }
            GenerateCodeFrom(i, FALSE);
        }


        /*  Check this again, because code generation lower down may have
            stubbed it into -1  */

        if (ET[n].OperatorNumber == -1)
        {
            ET[n].Down = -1; return;
        }

        if (GlulxMode == 0)
        {

            if (Operators[opnum].OpcodeNumberZ >= 400)
            {
                /*  Conditional terms such as '==': */

                int a = ET[n].TrueLabel, b = ET[n].FalseLabel,
                    branch_away, branch_other,
                    make_jump_away = FALSE, make_branch_label = FALSE;
                int oc = Operators[opnum].OpcodeNumberZ - 400, flag = TRUE;

                if (oc >= 400) { oc = oc - 400; flag = FALSE; }

                /*  A condition comparing to constant zero can be converted
                    to jz.

                    The marker check is *almost* redundant. Most backpatchable
                    values (DWORD_MV, etc) are stored as LONG_CONSTANT_OT
                    and thus fail the check against zero_operand.type. (This
                    was probably deliberate but it was never documented.)

                    ACTION_MV is stored as SHORT_CONSTANT_OT, so we check the
                    marker value to catch that case. But actions are only
                    backpatchable if GRAMMAR_META_FLAG is set. Thus the special
                    case.
                */
                if ((oc == je_zc) && (arity == 2))
                {
                    i = ET[ET[n].Down].Right;
                    if ((ET[i].Value.Value == ZeroOperand.Value)
                        && (ET[i].Value.Type == ZeroOperand.Type))
                    {
                        if (ET[i].Value.Marker == 0 || (ET[i].Value.Marker == ACTION_MV && GRAMMAR_META_FLAG == 0))
                            oc = jz_zc;
                    }
                }

                /*  If the condition has truth state flag, branch to
                    label a, and if not, to label b.  Possibly one of a, b
                    equals -1, meaning "continue from this instruction".

                    branch_away is the label which is a branch away (the one
                    which isn't immediately after) and flag is the truth
                    state to branch there.

                    Note that when multiple instructions are needed (because
                    of the use of the 'or' operator) the branch_other label
                    is created if need be.
                */

                /*  Reduce to the case where the branch_away label does exist:  */

                if (a == -1) { a = b; b = -1; flag = (flag == 0) ? 1 : 0; }

                branch_away = a; branch_other = b;
                if (branch_other != -1) make_jump_away = TRUE;

                if ((((oc != je_zc) && (arity > 2)) || (arity > 4)) && (flag == FALSE))
                {
                    /*  In this case, we have an 'or' situation where multiple
                        instructions are needed and where the overall condition
                        is negated.  That is, we have, e.g.

                           if not (A cond B or C or D) then branch_away

                        which we transform into

                           if (A cond B) then branch_other
                           if (A cond C) then branch_other
                           if not (A cond D) then branch_away
                          .branch_other                                          */

                    if (branch_other == -1)
                    {
                        branch_other = AllocLabel(); make_branch_label = TRUE;
                    }
                }

                if (oc == jz_zc)
                    Assemblez1Branch(jz_zc, ET[below].Value, branch_away, flag);
                else
                {
                    AssemblyOperand left_operand = default;

                    if (arity == 2)
                        CompileConditionalZ(oc, ET[below].Value,
                            ET[ET[below].Right].Value, branch_away, flag);
                    else
                    {
                        /*  The case of a condition using "or".
                            First: if the condition tests the stack pointer,
                            and it can't always be done in a single test, move
                            the value off the stack and into temporary variable
                            storage.  */

                        if (((ET[below].Value.Type == VARIABLE_OT)
                             && (ET[below].Value.Value == 0))
                            && ((oc != je_zc) || (arity > 4)))
                        {
                            INITAOTV(ref left_operand, VARIABLE_OT, GlobalvZTempVar1);
                            AssemblezStore(left_operand, ET[below].Value);
                        }
                        else left_operand = ET[below].Value;
                        i = ET[below].Right; arity--;

                        /*  "left_operand" now holds the quantity to be tested;
                            "i" holds the right operand reached so far;
                            "arity" the number of right operands.  */

                        while (i != -1)
                        {
                            if ((oc == je_zc) && (arity > 1))
                            {
                                /*  je_zc is an especially good case since the
                                    Z-machine implements "or" for up to three
                                    right operands automatically, though it's an
                                    especially bad case to generate code for!  */

                                if (arity == 2)
                                {
                                    Assemblez3Branch(je_zc,
                                      left_operand, ET[i].Value,
                                      ET[ET[i].Right].Value, branch_away, flag);
                                    i = ET[i].Right; arity--;
                                }
                                else
                                {
                                    if ((arity == 3) || flag != 0)
                                        Assemblez4Branch(je_zc, left_operand,
                                          ET[i].Value,
                                          ET[ET[i].Right].Value,
                                          ET[ET[ET[i].Right].Right].Value,
                                          branch_away, flag);
                                    else
                                        Assemblez4Branch(je_zc, left_operand,
                                          ET[i].Value,
                                          ET[ET[i].Right].Value,
                                          ET[ET[ET[i].Right].Right].Value,
                                          branch_other, (flag == 0) ? 1 : 0);
                                    i = ET[ET[i].Right].Right; arity -= 2;
                                }
                            }
                            else
                            {
                                /*  Otherwise we can compare the left_operand with
                                    only one right operand at the time.  There are
                                    two cases: it's the last right operand, or it
                                    isn't.  */

                                if ((arity == 1) || flag != 0)
                                    CompileConditionalZ(oc, left_operand,
                                        ET[i].Value, branch_away, flag);
                                else
                                    CompileConditionalZ(oc, left_operand,
                                        ET[i].Value, branch_other, (flag == 0) ? 1 : 0);
                            }
                            i = ET[i].Right; arity--;
                        }

                    }
                }

                /*  NB: These two conditions cannot both occur, fortunately!  */

                if (make_branch_label != 0) AssembleLabelNo(branch_other);
                if (make_jump_away != 0) AssemblezJump(branch_other);

                goto OperatorGenerated;
            }

        }
        else
        {
            if (Operators[opnum].OpcodeNumberG >= FIRST_CC
                && Operators[opnum].OpcodeNumberG <= LAST_CC)
            {
                /*  Conditional terms such as '==': */

                int a = ET[n].TrueLabel, b = ET[n].FalseLabel;
                int branch_away, branch_other, flag,
                    make_jump_away = FALSE, make_branch_label = FALSE;
                int ccode = Operators[opnum].OpcodeNumberG;
                int cc = (ccode - FIRST_CC) / 2;
                flag = ((ccode & 1) != 0) ? 0 : 1;

                /*  If the comparison is "equal to (constant) 0", change it
                    to the simple "zero" test. Unfortunately, this doesn't
                    work for the commutative form "(constant) 0 is equal to".
                    At least I don't think it does. */

                if ((cc == 1) && (arity == 2))
                {
                    i = ET[ET[n].Down].Right;
                    if ((ET[i].Value.Value == 0)
                        && (ET[i].Value.Marker == 0)
                        && IsConstantOt(ET[i].Value.Type) != 0)
                    {
                        cc = 0;
                    }
                }

                /*  If the condition has truth state flag, branch to
                    label a, and if not, to label b.  Possibly one of a, b
                    equals -1, meaning "continue from this instruction".

                    branch_away is the label which is a branch away (the one
                    which isn't immediately after) and flag is the truth
                    state to branch there.

                    Note that when multiple instructions are needed (because
                    of the use of the 'or' operator) the branch_other label
                    is created if need be.
                */

                /*  Reduce to the case where the branch_away label does exist:  */

                if (a == -1) { a = b; b = -1; flag = (flag == 0) ? 1 : 0; }

                branch_away = a; branch_other = b;
                if (branch_other != -1) make_jump_away = TRUE;

                if ((arity > 2) && (flag == FALSE))
                {
                    /*  In this case, we have an 'or' situation where multiple
                        instructions are needed and where the overall condition
                        is negated.  That is, we have, e.g.

                        if not (A cond B or C or D) then branch_away

                        which we transform into

                        if (A cond B) then branch_other
                        if (A cond C) then branch_other
                        if not (A cond D) then branch_away
                        .branch_other                                          */

                    if (branch_other == -1)
                    {
                        branch_other = AllocLabel(); make_branch_label = TRUE;
                    }
                }

                if (cc == 0)
                {
                    Assembleg1Branch((flag != 0 ? Condclasses[cc].Posform : Condclasses[cc].Negform),
                        ET[below].Value, branch_away);
                }
                else
                {
                    if (arity == 2)
                    {
                        CompileConditionalG(cc, ET[below].Value,
                            ET[ET[below].Right].Value, branch_away, flag);
                    }
                    else
                    {
                        /*  The case of a condition using "or".
                            First: if the condition tests the stack pointer,
                            and it can't always be done in a single test, move
                            the value off the stack and into temporary variable
                            storage.  */

                        AssemblyOperand left_operand;
                        if (((ET[below].Value.Type == LOCALVAR_OT)
                             && (ET[below].Value.Value == 0)))
                        {
                            AssemblegStore(TempVar1, ET[below].Value);
                            left_operand = TempVar1;
                        }
                        else
                        {
                            left_operand = ET[below].Value;
                        }
                        i = ET[below].Right;
                        arity--;

                        /*  "left_operand" now holds the quantity to be tested;
                            "i" holds the right operand reached so far;
                            "arity" the number of right operands.  */

                        while (i != -1)
                        {
                            /*  We can compare the left_operand with
                                only one right operand at the time.  There are
                                two cases: it's the last right operand, or it
                                isn't.  */

                            if ((arity == 1) || flag != 0)
                                CompileConditionalG(cc, left_operand,
                                    ET[i].Value, branch_away, flag);
                            else
                                CompileConditionalG(cc, left_operand,
                                    ET[i].Value, branch_other, (flag == 0) ? 1 : 0);

                            i = ET[i].Right;
                            arity--;
                        }
                    }
                }

                /*  NB: These two conditions cannot both occur, fortunately!  */

                if (make_branch_label != 0) AssembleLabelNo(branch_other);
                if (make_jump_away != 0) AssemblegJump(branch_other);

                goto OperatorGenerated;
            }

        }

        /*  The operator is now definitely one which produces a value  */

        if (void_flag != 0 && (Operators[opnum].SideEffect == 0))
            ErrorNamed("Evaluating this has no effect:",
                Operators[opnum].Description);

        /*  Where shall we put the resulting value? (In Glulx, this could
            be smarter, and peg the result into ZEROCONSTANT.) */

        if (void_flag != 0) Result = TempVar1;  /*  Throw it away  */
        else
        {
            if ((above != -1) && (ET[above].OperatorNumber == SETEQUALS_OP))
            {
                /*  If the node above is "set variable equal to", then
                    make that variable the place to put the result, and
                    delete the SETEQUALS_OP node since its effect has already
                    been accomplished.  */

                ET[above].OperatorNumber = -1;
                Result = ET[ET[above].Down].Value;
                ET[above].Value = Result;
            }
            else Result = StackPointer;  /*  Otherwise, put it on the stack  */
        }

        if (GlulxMode == 0)
            GenerateCodeFromZ(n, void_flag, below, opnum, Result);
        else
            GenerateCodeFromG(n, void_flag, below, opnum, Result);

        ET[n].Value = Result;

    OperatorGenerated:

        if (GlulxMode == 0)
        {

            if (ET[n].ToExpression != 0)
            {
                int donelabel;
                if (void_flag != 0)
                {
                    Warning("Logical expression has no side-effects");
                    if (ET[n].TrueLabel != -1)
                        AssembleLabelNo(ET[n].TrueLabel);
                    else
                        AssembleLabelNo(ET[n].FalseLabel);
                }
                else if (ET[n].TrueLabel != -1)
                {
                    donelabel = AllocLabel();
                    if (ExecutionNeverReachesHere == 0)
                    {
                        Assemblez1(push_zc, ZeroOperand);
                        AssemblezJump(donelabel);
                    }
                    AssembleLabelNo(ET[n].TrueLabel);
                    Assemblez1(push_zc, OneOperand);
                    AssembleForwardLabelNo(donelabel);
                }
                else
                {
                    donelabel = AllocLabel();
                    if (ExecutionNeverReachesHere == 0)
                    {
                        Assemblez1(push_zc, OneOperand);
                        AssemblezJump(donelabel);
                    }
                    AssembleLabelNo(ET[n].FalseLabel);
                    Assemblez1(push_zc, ZeroOperand);
                    AssembleForwardLabelNo(donelabel);
                }
                ET[n].Value = StackPointer;
            }
            else
                if (ET[n].LabelAfter != -1)
                    AssembleLabelNo(ET[n].LabelAfter);

        }
        else
        {

            if (ET[n].ToExpression != 0)
            {
                int donelabel;
                if (void_flag != 0)
                {
                    Warning("Logical expression has no side-effects");
                    if (ET[n].TrueLabel != -1)
                        AssembleLabelNo(ET[n].TrueLabel);
                    else
                        AssembleLabelNo(ET[n].FalseLabel);
                }
                else if (ET[n].TrueLabel != -1)
                {
                    donelabel = AllocLabel();
                    if (ExecutionNeverReachesHere == 0)
                    {
                        AssemblegStore(StackPointer, ZeroOperand);
                        AssemblegJump(donelabel);
                    }
                    AssembleLabelNo(ET[n].TrueLabel);
                    AssemblegStore(StackPointer, OneOperand);
                    AssembleForwardLabelNo(donelabel);
                }
                else
                {
                    donelabel = AllocLabel();
                    if (ExecutionNeverReachesHere == 0)
                    {
                        AssemblegStore(StackPointer, OneOperand);
                        AssemblegJump(donelabel);
                    }
                    AssembleLabelNo(ET[n].FalseLabel);
                    AssemblegStore(StackPointer, ZeroOperand);
                    AssembleForwardLabelNo(donelabel);
                }
                ET[n].Value = StackPointer;
            }
            else
                if (ET[n].LabelAfter != -1)
                    AssembleLabelNo(ET[n].LabelAfter);

        }

        ET[n].Down = -1;
    }

    /// <summary>
    /// The Z-code half of upstream's <c>generate_code_from</c>, from "Operators directly
    /// translatable into Z-code opcodes" to the end of its <c>switch</c>: split out so that
    /// its labels, which upstream reaches by <c>goto</c> from other cases, are in a method
    /// of their own.
    /// </summary>
    private void GenerateCodeFromZ(int n, int void_flag, int below, int opnum, AssemblyOperand Result)
    {
        int i = 0, j = 0;
        _ = n;

        if (Operators[opnum].OpcodeNumberZ != -1)
        {
            /*  Operators directly translatable into Z-code opcodes: infix ops
                take two operands whereas pre/postfix operators take only one */

            if (Operators[opnum].Usage == IN_U)
            {
                int o_n = Operators[opnum].OpcodeNumberZ;
                if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0)
                    && ((o_n == div_zc) || (o_n == mod_zc)))
                {
                    AssemblyOperand by_ao, error_ao = default; int ln;
                    by_ao = ET[ET[below].Right].Value;
                    if ((by_ao.Value != 0) && (by_ao.Marker == 0)
                        && ((by_ao.Type == SHORT_CONSTANT_OT)
                            || (by_ao.Type == LONG_CONSTANT_OT)))
                        Assemblez2To(o_n, ET[below].Value,
                            by_ao, Result);
                    else
                    {
                        AssemblezStore(TempVar1, ET[below].Value);
                        AssemblezStore(TempVar2, by_ao);
                        ln = AllocLabel();
                        Assemblez1Branch(jz_zc, TempVar2, ln, FALSE);
                        INITAOT(ref error_ao, SHORT_CONSTANT_OT);
                        error_ao.Value = DBYZERO_RTE;
                        Assemblez2(call_vn_zc, VeneerRoutine(RT__Err_VR),
                            error_ao);
                        AssemblezInc(TempVar2);
                        AssembleLabelNo(ln);
                        Assemblez2To(o_n, TempVar1, TempVar2, Result);
                    }
                }
                else if (TryOptimizeExprZ(o_n, ET[below].Value,
                    ET[ET[below].Right].Value, Result) != 0)
                {
                    /* generated simplified code */
                }
                else
                {
                    Assemblez2To(o_n, ET[below].Value,
                        ET[ET[below].Right].Value, Result);
                }
            }
            else
            {
                Assemblez1To(Operators[opnum].OpcodeNumberZ, ET[below].Value,
                    Result);
            }
            return;
        }

        switch (opnum)
        {
            case ARROW_OP:
                AccessMemoryZ(loadb_zc, ET[below].Value,
                                        ET[ET[below].Right].Value, Result);
                break;
            case DARROW_OP:
                AccessMemoryZ(loadw_zc, ET[below].Value,
                                        ET[ET[below].Right].Value, Result);
                break;
            case UNARY_MINUS_OP:
                Assemblez2To(sub_zc, ZeroOperand, ET[below].Value, Result);
                break;
            case ARTNOT_OP:
                Assemblez1To(not_zc, ET[below].Value, Result);
                break;

            case PROP_ADD_OP:
                {
                    AssemblyOperand AO = ET[below].Value;
                    CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".&\" expression");
                    CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".&\" expression");
                    if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0))
                        AO = CheckNonzeroAtRuntime(AO, -1, PROP_ADD_RTE);
                    if ((void_flag == 0) && Result.Type == VARIABLE_OT)
                    {
                        /* store directly to variable */
                        Assemblez2To(get_prop_addr_zc, AO,
                            ET[ET[below].Right].Value, Result);
                    }
                    else
                    {
                        Assemblez2To(get_prop_addr_zc, AO,
                            ET[ET[below].Right].Value, TempVar1);
                        if (void_flag == 0) WriteResultZ(Result, TempVar1);
                    }
                }
                break;

            case PROP_NUM_OP:
                {
                    int label;
                    AssemblyOperand AO = ET[below].Value;
                    CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".#\" expression");
                    CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".#\" expression");
                    if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0))
                        AO = CheckNonzeroAtRuntime(AO, -1, PROP_NUM_RTE);
                    label = AllocLabel();
                    Assemblez2To(get_prop_addr_zc, AO,
                        ET[ET[below].Right].Value, TempVar1);
                    Assemblez1Branch(jz_zc, TempVar1, label, TRUE);
                    Assemblez1To(get_prop_len_zc, TempVar1, TempVar1);
                    AssembleLabelNo(label);
                    if (void_flag == 0) WriteResultZ(Result, TempVar1);
                }
                break;

            case PROPERTY_OP:
                {
                    CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".\" expression");
                    CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".\" expression");
                    if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0))
                    {
                        Assemblez3To(call_vs_zc, VeneerRoutine(RT__ChPR_VR),
                            ET[below].Value, ET[ET[below].Right].Value, TempVar1);
                        if (void_flag == 0) WriteResultZ(Result, TempVar1);
                    }
                    else
                    {
                        if ((void_flag == 0) && Result.Type == VARIABLE_OT)
                        {
                            /* store directly to variable */
                            Assemblez2To(get_prop_zc, ET[below].Value,
                                ET[ET[below].Right].Value, Result);
                        }
                        else
                        {
                            Assemblez2To(get_prop_zc, ET[below].Value,
                                ET[ET[below].Right].Value, TempVar1);
                            if (void_flag == 0) WriteResultZ(Result, TempVar1);
                        }
                    }
                }
                break;

            case MESSAGE_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".\" expression");
                j = 1; AI.Operand[0] = VeneerRoutine(RV__Pr_VR);
                goto GenFunctionCallZ;
            case MPROP_ADD_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".&\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".&\" expression");
                j = 1; AI.Operand[0] = VeneerRoutine(RA__Pr_VR);
                goto GenFunctionCallZ;
            case MPROP_NUM_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".#\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".#\" expression");
                j = 1; AI.Operand[0] = VeneerRoutine(RL__Pr_VR);
                goto GenFunctionCallZ;
            case MESSAGE_SETEQUALS_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".\" expression");
                j = 1; AI.Operand[0] = VeneerRoutine(WV__Pr_VR);
                goto GenFunctionCallZ;
            case MESSAGE_INC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\"++.\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\"++.\" expression");
                j = 1; AI.Operand[0] = VeneerRoutine(IB__Pr_VR);
                goto GenFunctionCallZ;
            case MESSAGE_DEC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\"--.\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\"--.\" expression");
                j = 1; AI.Operand[0] = VeneerRoutine(DB__Pr_VR);
                goto GenFunctionCallZ;
            case MESSAGE_POST_INC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".++\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".++\" expression");
                j = 1; AI.Operand[0] = VeneerRoutine(IA__Pr_VR);
                goto GenFunctionCallZ;
            case MESSAGE_POST_DEC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".--\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".--\" expression");
                j = 1; AI.Operand[0] = VeneerRoutine(DA__Pr_VR);
                goto GenFunctionCallZ;
            case SUPERCLASS_OP:
                j = 1; AI.Operand[0] = VeneerRoutine(RA__Sc_VR);
                goto GenFunctionCallZ;
            case PROP_CALL_OP:
                CheckWarnSymbolHasMetaclass(in ET[below].Value, "\".()\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".()\" expression");
                j = 1; AI.Operand[0] = VeneerRoutine(CA__Pr_VR);
                goto GenFunctionCallZ;
            case MESSAGE_CALL_OP:
                CheckWarnSymbolHasMetaclass(in ET[below].Value, "\".()\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".()\" expression");
                j = 1; AI.Operand[0] = VeneerRoutine(CA__Pr_VR);
                goto GenFunctionCallZ;


            case FCALL_OP:
                j = 0;

                if ((ET[below].Value.Type == VARIABLE_OT)
                    && (ET[below].Value.Value >= 256))
                {
                    int sf_number = ET[below].Value.Value - 256;

                    i = ET[below].Right;
                    if (i == -1)
                    {
                        Error("Argument to system function missing");
                        AI.Operand[0] = OneOperand;
                        AI.OperandCount = 1;
                    }
                    else
                    {
                        j = 0;
                        while (i != -1) { j++; i = ET[i].Right; }

                        if (((sf_number != INDIRECT_SYSF) &&
                            (sf_number != RANDOM_SYSF) && (j > 1))
                            || ((sf_number == INDIRECT_SYSF) && (j > 7)))
                        {
                            j = 1;
                            Error("System function given with too many arguments");
                        }
                        if (sf_number != RANDOM_SYSF)
                        {
                            int jcount;
                            i = ET[below].Right;
                            for (jcount = 0; jcount < j; jcount++)
                            {
                                AI.Operand[jcount] = ET[i].Value;
                                i = ET[i].Right;
                            }
                            AI.OperandCount = j;
                        }
                    }
                    AI.StoreVariableNumber = Result.Value;
                    AI.BranchLabelNumber = -1;

                    switch (sf_number)
                    {
                        case RANDOM_SYSF:
                            if (j > 1)
                            {
                                AssemblyOperand AO = default, AO2 = default; int arg_c, arg_et;
                                INITAOTV(ref AO, SHORT_CONSTANT_OT, j);
                                INITAOT(ref AO2, LONG_CONSTANT_OT);
                                AO2.Value = BeginWordArray();
                                AO2.Marker = ARRAY_MV;

                                for (arg_c = 0, arg_et = ET[below].Right; arg_c < j;
                                     arg_c++, arg_et = ET[arg_et].Right)
                                {
                                    if (ET[arg_et].Value.Type == VARIABLE_OT)
                                        Error("Only constants can be used as possible 'random' results");
                                    ArrayEntry(arg_c, FALSE, ET[arg_et].Value);
                                }
                                FinishArray(arg_c, FALSE);

                                Assemblez1To(random_zc, AO, TempVar1);
                                AssemblezDec(TempVar1);
                                Assemblez2To(loadw_zc, AO2, TempVar1, Result);
                            }
                            else
                                Assemblez1To(random_zc,
                                    ET[ET[below].Right].Value, Result);
                            break;

                        case PARENT_SYSF:
                            {
                                AssemblyOperand AO;
                                AO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    AO = CheckNonzeroAtRuntime(AO, -1,
                                        PARENT_RTE);
                                Assemblez1To(get_parent_zc, AO, Result);
                            }
                            break;

                        case ELDEST_SYSF:
                        case CHILD_SYSF:
                            {
                                AssemblyOperand AO;
                                AO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    AO = CheckNonzeroAtRuntime(AO, -1,
                                    (sf_number == CHILD_SYSF) ? CHILD_RTE : ELDEST_RTE);
                                AssemblezObjcode(get_child_zc,
                                   AO, Result, -2, TRUE);
                            }
                            break;

                        case YOUNGER_SYSF:
                        case SIBLING_SYSF:
                            {
                                AssemblyOperand AO;
                                AO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    AO = CheckNonzeroAtRuntime(AO, -1,
                                    (sf_number == SIBLING_SYSF)
                                        ? SIBLING_RTE : YOUNGER_RTE);
                                AssemblezObjcode(get_sibling_zc,
                                   AO, Result, -2, TRUE);
                            }
                            break;

                        case INDIRECT_SYSF:
                            j = 0; i = ET[below].Right;
                            CheckWarnSymbolType(in ET[i].Value, ROUTINE_T, 0, "indirect function call");
                            goto IndirectFunctionCallZ;

                        case CHILDREN_SYSF:
                            {
                                AssemblyOperand AO;
                                int label, label2;
                                AO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    AO = CheckNonzeroAtRuntime(AO, -1,
                                        CHILDREN_RTE);
                                label = AllocLabel();
                                label2 = AllocLabel();
                                AssemblezStore(TempVar1, ZeroOperand);
                                AssemblezObjcode(get_child_zc,
                                    AO, StackPointer, label2, FALSE);
                                AssembleLabelNo(label);
                                AssemblezInc(TempVar1);
                                AssemblezObjcode(get_sibling_zc,
                                    StackPointer, StackPointer,
                                    label, TRUE);
                                AssembleLabelNo(label2);
                                AssemblezStore(TempVar2, StackPointer);
                                if (void_flag == 0) WriteResultZ(Result, TempVar1);
                            }
                            break;

                        case YOUNGEST_SYSF:
                            {
                                AssemblyOperand AO;
                                int label, label2;
                                AO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    AO = CheckNonzeroAtRuntime(AO, -1,
                                        YOUNGEST_RTE);
                                label = AllocLabel();
                                label2 = AllocLabel();
                                AssemblezObjcode(get_child_zc,
                                    AO, TempVar1, label2, FALSE);
                                Assemblez1(push_zc, TempVar1);
                                AssembleLabelNo(label);
                                AssemblezStore(TempVar1, StackPointer);
                                AssemblezObjcode(get_sibling_zc,
                                    TempVar1, StackPointer, label, TRUE);
                                AssembleLabelNo(label2);
                                if (void_flag == 0) WriteResultZ(Result, TempVar1);
                            }
                            break;

                        case ELDER_SYSF:
                            {
                                int label, label2;
                                AssemblezStore(TempVar1, ET[ET[below].Right].Value);
                                if (RuntimeErrorCheckingSwitch != 0)
                                    CheckNonzeroAtRuntime(TempVar1, -1,
                                        ELDER_RTE);
                                label = AllocLabel();
                                label2 = AllocLabel();
                                Assemblez1To(get_parent_zc, TempVar1, TempVar3);
                                Assemblez1Branch(jz_zc, TempVar3, label2, TRUE);
                                AssemblezStore(TempVar2, TempVar3);
                                AssemblezStore(TempVar3, ZeroOperand);
                                AssemblezObjcode(get_child_zc,
                                    TempVar2, TempVar2, label, TRUE);
                                AssembleLabelNo(label);
                                Assemblez2Branch(je_zc, TempVar1, TempVar2,
                                    label2, TRUE);
                                AssemblezStore(TempVar3, TempVar2);
                                AssemblezObjcode(get_sibling_zc,
                                    TempVar2, TempVar2, label, TRUE);
                                AssembleLabelNo(label2);
                                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                            }
                            break;

                        case METACLASS_SYSF:
                            Assemblez2To((VersionNumber == 3) ? call_zc : call_vs_zc,
                                VeneerRoutine(Metaclass_VR),
                                ET[ET[below].Right].Value, Result);
                            break;

                        case GLK_SYSF:
                            Error("The glk() system function does not exist in Z-code");
                            break;
                    }
                    break;
                }
                CheckWarnSymbolType(in ET[below].Value, ROUTINE_T, 0, "function call");

            GenFunctionCallZ:

                i = below;

            IndirectFunctionCallZ:

                while ((i != -1) && (j < 8))
                {
                    AI.Operand[j++] = ET[i].Value;
                    i = ET[i].Right;
                }

                if ((j > 4) && (VersionNumber == 3))
                {
                    Error("A function may be called with at most 3 arguments");
                    j = 4;
                }
                if ((j == 8) && (i != -1))
                {
                    Error("A function may be called with at most 7 arguments");
                }

                AI.OperandCount = j;

                if ((void_flag != 0) && (VersionNumber >= 5))
                {
                    AI.StoreVariableNumber = -1;
                    switch (j)
                    {
                        case 1: AI.InternalNumber = call_1n_zc; break;
                        case 2: AI.InternalNumber = call_2n_zc; break;
                        case 3: case 4: AI.InternalNumber = call_vn_zc; break;
                        case 5:
                        case 6:
                        case 7:
                        case 8:
                            AI.InternalNumber = call_vn2_zc; break;
                    }
                }
                else
                {
                    AI.StoreVariableNumber = Result.Value;
                    if (VersionNumber == 3)
                        AI.InternalNumber = call_zc;
                    else
                        switch (j)
                        {
                            case 1: AI.InternalNumber = call_1s_zc; break;
                            case 2: AI.InternalNumber = call_2s_zc; break;
                            case 3: case 4: AI.InternalNumber = call_vs_zc; break;
                            case 5:
                            case 6:
                            case 7:
                            case 8:
                                AI.InternalNumber = call_vs2_zc; break;
                        }
                }

                AI.BranchLabelNumber = -1;
                AssemblezInstruction(in AI);
                break;

            case SETEQUALS_OP:
                AssemblezStore(ET[below].Value,
                    ET[ET[below].Right].Value);
                if (void_flag == 0) WriteResultZ(Result, ET[below].Value);
                break;

            case PROPERTY_SETEQUALS_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".\" expression");
                if (void_flag == 0)
                {
                    if (RuntimeErrorCheckingSwitch != 0)
                        Assemblez4To(call_zc, VeneerRoutine(RT__ChPS_VR),
                            ET[below].Value, ET[ET[below].Right].Value,
                            ET[ET[ET[below].Right].Right].Value, Result);
                    else
                    {
                        AssemblezStore(TempVar1,
                            ET[ET[ET[below].Right].Right].Value);
                        Assemblez3(put_prop_zc, ET[below].Value,
                            ET[ET[below].Right].Value,
                            TempVar1);
                        WriteResultZ(Result, TempVar1);
                    }
                }
                else
                {
                    if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0))
                        Assemblez4(call_vn_zc, VeneerRoutine(RT__ChPS_VR),
                            ET[below].Value, ET[ET[below].Right].Value,
                            ET[ET[ET[below].Right].Right].Value);
                    else Assemblez3(put_prop_zc, ET[below].Value,
                        ET[ET[below].Right].Value,
                        ET[ET[ET[below].Right].Right].Value);
                }
                break;
            case ARROW_SETEQUALS_OP:
                if (void_flag == 0)
                {
                    AssemblezStore(TempVar1,
                        ET[ET[ET[below].Right].Right].Value);
                    AccessMemoryZ(storeb_zc, ET[below].Value,
                        ET[ET[below].Right].Value,
                        TempVar1);
                    WriteResultZ(Result, TempVar1);
                }
                else AccessMemoryZ(storeb_zc, ET[below].Value,
                        ET[ET[below].Right].Value,
                        ET[ET[ET[below].Right].Right].Value);
                break;

            case DARROW_SETEQUALS_OP:
                if (void_flag == 0)
                {
                    AssemblezStore(TempVar1,
                        ET[ET[ET[below].Right].Right].Value);
                    AccessMemoryZ(storew_zc, ET[below].Value,
                        ET[ET[below].Right].Value,
                        TempVar1);
                    WriteResultZ(Result, TempVar1);
                }
                else
                    AccessMemoryZ(storew_zc, ET[below].Value,
                        ET[ET[below].Right].Value,
                        ET[ET[ET[below].Right].Right].Value);
                break;

            case INC_OP:
                AssemblezInc(ET[below].Value);
                if (void_flag == 0) WriteResultZ(Result, ET[below].Value);
                break;
            case DEC_OP:
                AssemblezDec(ET[below].Value);
                if (void_flag == 0) WriteResultZ(Result, ET[below].Value);
                break;
            case POST_INC_OP:
                if (void_flag == 0) WriteResultZ(Result, ET[below].Value);
                AssemblezInc(ET[below].Value);
                break;
            case POST_DEC_OP:
                if (void_flag == 0) WriteResultZ(Result, ET[below].Value);
                AssemblezDec(ET[below].Value);
                break;

            case ARROW_INC_OP:
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryZ(loadb_zc, TempVar1, TempVar2, TempVar3);
                AssemblezInc(TempVar3);
                AccessMemoryZ(storeb_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                break;

            case ARROW_DEC_OP:
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryZ(loadb_zc, TempVar1, TempVar2, TempVar3);
                AssemblezDec(TempVar3);
                AccessMemoryZ(storeb_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                break;

            case ARROW_POST_INC_OP:
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryZ(loadb_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                AssemblezInc(TempVar3);
                AccessMemoryZ(storeb_zc, TempVar1, TempVar2, TempVar3);
                break;

            case ARROW_POST_DEC_OP:
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryZ(loadb_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                AssemblezDec(TempVar3);
                AccessMemoryZ(storeb_zc, TempVar1, TempVar2, TempVar3);
                break;

            case DARROW_INC_OP:
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryZ(loadw_zc, TempVar1, TempVar2, TempVar3);
                AssemblezInc(TempVar3);
                AccessMemoryZ(storew_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                break;

            case DARROW_DEC_OP:
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryZ(loadw_zc, TempVar1, TempVar2, TempVar3);
                AssemblezDec(TempVar3);
                AccessMemoryZ(storew_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                break;

            case DARROW_POST_INC_OP:
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryZ(loadw_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                AssemblezInc(TempVar3);
                AccessMemoryZ(storew_zc, TempVar1, TempVar2, TempVar3);
                break;

            case DARROW_POST_DEC_OP:
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryZ(loadw_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                AssemblezDec(TempVar3);
                AccessMemoryZ(storew_zc, TempVar1, TempVar2, TempVar3);
                break;

            case PROPERTY_INC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\"++.\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\"++.\" expression");
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                Assemblez2To(get_prop_zc, TempVar1, TempVar2, TempVar3);
                AssemblezInc(TempVar3);
                if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0))
                    Assemblez4(call_vn_zc, VeneerRoutine(RT__ChPS_VR),
                           TempVar1, TempVar2, TempVar3);
                else Assemblez3(put_prop_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                break;

            case PROPERTY_DEC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\"--.\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\"--.\" expression");
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                Assemblez2To(get_prop_zc, TempVar1, TempVar2, TempVar3);
                AssemblezDec(TempVar3);
                if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0))
                    Assemblez4(call_vn_zc, VeneerRoutine(RT__ChPS_VR),
                           TempVar1, TempVar2, TempVar3);
                else Assemblez3(put_prop_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                break;

            case PROPERTY_POST_INC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".++\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".++\" expression");
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                Assemblez2To(get_prop_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                AssemblezInc(TempVar3);
                if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0))
                    Assemblez4(call_vn_zc, VeneerRoutine(RT__ChPS_VR),
                           TempVar1, TempVar2, TempVar3);
                else Assemblez3(put_prop_zc, TempVar1, TempVar2, TempVar3);
                break;

            case PROPERTY_POST_DEC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".--\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".--\" expression");
                AssemblezStore(TempVar1, ET[below].Value);
                AssemblezStore(TempVar2, ET[ET[below].Right].Value);
                Assemblez2To(get_prop_zc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultZ(Result, TempVar3);
                AssemblezDec(TempVar3);
                if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0))
                    Assemblez4(call_vn_zc, VeneerRoutine(RT__ChPS_VR),
                           TempVar1, TempVar2, TempVar3);
                else Assemblez3(put_prop_zc, TempVar1, TempVar2, TempVar3);
                break;

            default:
                Printf("** Trouble op = %d i.e. '%s' **\n",
                    opnum, Operators[opnum].Description);
                CompilerError("Expr code gen: Can't generate yet");
                break;
        }
    }

    /// <summary>
    /// The Glulx half of upstream's <c>generate_code_from</c>, from "Operators directly
    /// translatable into opcodes" to the end of its <c>switch</c> (see <see cref="GenerateCodeFromZ"/>).
    /// </summary>
    private void GenerateCodeFromG(int n, int void_flag, int below, int opnum, AssemblyOperand Result)
    {
        int i = 0, j = 0;
        AssemblyOperand AO = default, AO2 = default;
        _ = n;

        if (Operators[opnum].OpcodeNumberG != -1)
        {
            /*  Operators directly translatable into opcodes: infix ops
                take two operands whereas pre/postfix operators take only one */

            if (Operators[opnum].Usage == IN_U)
            {
                int o_n = Operators[opnum].OpcodeNumberG;
                if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0)
                    && ((o_n == div_gc) || (o_n == mod_gc)))
                {
                    AssemblyOperand by_ao, error_ao = default; int ln;
                    by_ao = ET[ET[below].Right].Value;
                    if ((by_ao.Value != 0) && (by_ao.Marker == 0)
                        && IsConstantOt(by_ao.Type) != 0)
                        Assembleg3(o_n, ET[below].Value,
                            by_ao, Result);
                    else
                    {
                        AssemblegStore(TempVar1, ET[below].Value);
                        AssemblegStore(TempVar2, by_ao);
                        ln = AllocLabel();
                        Assembleg1Branch(jnz_gc, TempVar2, ln);
                        INITAO(ref error_ao);
                        error_ao.Value = DBYZERO_RTE;
                        SetConstantOt(ref error_ao);
                        AssemblegCall1(VeneerRoutine(RT__Err_VR),
                          error_ao, ZeroOperand);
                        AssemblegStore(TempVar2, OneOperand);
                        AssembleLabelNo(ln);
                        Assembleg3(o_n, TempVar1, TempVar2, Result);
                    }
                }
                else if (TryOptimizeExprG(o_n, ET[below].Value,
                    ET[ET[below].Right].Value, Result) != 0)
                {
                    /* generated simplified code */
                }
                else
                {
                    Assembleg3(o_n, ET[below].Value,
                        ET[ET[below].Right].Value, Result);
                }
            }
            else
                Assembleg2(Operators[opnum].OpcodeNumberG, ET[below].Value,
                    Result);
            return;
        }

        switch (opnum)
        {

            case PUSH_OP:
                if (ET[below].Value.Type == Result.Type
                  && ET[below].Value.Value == Result.Value
                  && ET[below].Value.Marker == Result.Marker)
                    break;
                Assembleg2(copy_gc, ET[below].Value, Result);
                break;

            case UNARY_MINUS_OP:
                Assembleg2(neg_gc, ET[below].Value, Result);
                break;
            case ARTNOT_OP:
                Assembleg2(bitnot_gc, ET[below].Value, Result);
                break;

            case ARROW_OP:
                AccessMemoryG(aloadb_gc, ET[below].Value,
                                         ET[ET[below].Right].Value, Result);
                break;
            case DARROW_OP:
                AccessMemoryG(aload_gc, ET[below].Value,
                                        ET[ET[below].Right].Value, Result);
                break;

            case SETEQUALS_OP:
                AssemblegStore(ET[below].Value,
                    ET[ET[below].Right].Value);
                if (void_flag == 0) WriteResultG(Result, ET[below].Value);
                break;

            case ARROW_SETEQUALS_OP:
                if (void_flag == 0)
                {
                    AssemblegStore(TempVar1,
                        ET[ET[ET[below].Right].Right].Value);
                    AccessMemoryG(astoreb_gc, ET[below].Value,
                        ET[ET[below].Right].Value,
                        TempVar1);
                    WriteResultG(Result, TempVar1);
                }
                else AccessMemoryG(astoreb_gc, ET[below].Value,
                        ET[ET[below].Right].Value,
                        ET[ET[ET[below].Right].Right].Value);
                break;

            case DARROW_SETEQUALS_OP:
                if (void_flag == 0)
                {
                    AssemblegStore(TempVar1,
                        ET[ET[ET[below].Right].Right].Value);
                    AccessMemoryG(astore_gc, ET[below].Value,
                        ET[ET[below].Right].Value,
                        TempVar1);
                    WriteResultG(Result, TempVar1);
                }
                else
                    AccessMemoryG(astore_gc, ET[below].Value,
                        ET[ET[below].Right].Value,
                        ET[ET[ET[below].Right].Right].Value);
                break;

            case INC_OP:
                AssemblegInc(ET[below].Value);
                if (void_flag == 0) WriteResultG(Result, ET[below].Value);
                break;
            case DEC_OP:
                AssemblegDec(ET[below].Value);
                if (void_flag == 0) WriteResultG(Result, ET[below].Value);
                break;
            case POST_INC_OP:
                if (void_flag == 0) WriteResultG(Result, ET[below].Value);
                AssemblegInc(ET[below].Value);
                break;
            case POST_DEC_OP:
                if (void_flag == 0) WriteResultG(Result, ET[below].Value);
                AssemblegDec(ET[below].Value);
                break;

            case ARROW_INC_OP:
                AssemblegStore(TempVar1, ET[below].Value);
                AssemblegStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryG(aloadb_gc, TempVar1, TempVar2, TempVar3);
                AssemblegInc(TempVar3);
                AccessMemoryG(astoreb_gc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultG(Result, TempVar3);
                break;

            case ARROW_DEC_OP:
                AssemblegStore(TempVar1, ET[below].Value);
                AssemblegStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryG(aloadb_gc, TempVar1, TempVar2, TempVar3);
                AssemblegDec(TempVar3);
                AccessMemoryG(astoreb_gc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultG(Result, TempVar3);
                break;

            case ARROW_POST_INC_OP:
                AssemblegStore(TempVar1, ET[below].Value);
                AssemblegStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryG(aloadb_gc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultG(Result, TempVar3);
                AssemblegInc(TempVar3);
                AccessMemoryG(astoreb_gc, TempVar1, TempVar2, TempVar3);
                break;

            case ARROW_POST_DEC_OP:
                AssemblegStore(TempVar1, ET[below].Value);
                AssemblegStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryG(aloadb_gc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultG(Result, TempVar3);
                AssemblegDec(TempVar3);
                AccessMemoryG(astoreb_gc, TempVar1, TempVar2, TempVar3);
                break;

            case DARROW_INC_OP:
                AssemblegStore(TempVar1, ET[below].Value);
                AssemblegStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryG(aload_gc, TempVar1, TempVar2, TempVar3);
                AssemblegInc(TempVar3);
                AccessMemoryG(astore_gc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultG(Result, TempVar3);
                break;

            case DARROW_DEC_OP:
                AssemblegStore(TempVar1, ET[below].Value);
                AssemblegStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryG(aload_gc, TempVar1, TempVar2, TempVar3);
                AssemblegDec(TempVar3);
                AccessMemoryG(astore_gc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultG(Result, TempVar3);
                break;

            case DARROW_POST_INC_OP:
                AssemblegStore(TempVar1, ET[below].Value);
                AssemblegStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryG(aload_gc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultG(Result, TempVar3);
                AssemblegInc(TempVar3);
                AccessMemoryG(astore_gc, TempVar1, TempVar2, TempVar3);
                break;

            case DARROW_POST_DEC_OP:
                AssemblegStore(TempVar1, ET[below].Value);
                AssemblegStore(TempVar2, ET[ET[below].Right].Value);
                AccessMemoryG(aload_gc, TempVar1, TempVar2, TempVar3);
                if (void_flag == 0) WriteResultG(Result, TempVar3);
                AssemblegDec(TempVar3);
                AccessMemoryG(astore_gc, TempVar1, TempVar2, TempVar3);
                break;

            case PROPERTY_OP:
            case MESSAGE_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".\" expression");
                AO = VeneerRoutine(RV__Pr_VR);
                goto TwoArgFunctionCall;
            case MPROP_ADD_OP:
            case PROP_ADD_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".&\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".&\" expression");
                AO = VeneerRoutine(RA__Pr_VR);
                goto TwoArgFunctionCall;
            case MPROP_NUM_OP:
            case PROP_NUM_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".#\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".#\" expression");
                AO = VeneerRoutine(RL__Pr_VR);
                goto TwoArgFunctionCall;

            case PROP_CALL_OP:
            case MESSAGE_CALL_OP:
                CheckWarnSymbolHasMetaclass(in ET[below].Value, "\".()\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".()\" expression");
                AO2 = VeneerRoutine(CA__Pr_VR);
                i = below;
                goto DoFunctionCall;

            case MESSAGE_INC_OP:
            case PROPERTY_INC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\"++.\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\"++.\" expression");
                AO = VeneerRoutine(IB__Pr_VR);
                goto TwoArgFunctionCall;
            case MESSAGE_DEC_OP:
            case PROPERTY_DEC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\"--.\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\"--.\" expression");
                AO = VeneerRoutine(DB__Pr_VR);
                goto TwoArgFunctionCall;
            case MESSAGE_POST_INC_OP:
            case PROPERTY_POST_INC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".++\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".++\" expression");
                AO = VeneerRoutine(IA__Pr_VR);
                goto TwoArgFunctionCall;
            case MESSAGE_POST_DEC_OP:
            case PROPERTY_POST_DEC_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".--\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".--\" expression");
                AO = VeneerRoutine(DA__Pr_VR);
                goto TwoArgFunctionCall;
            case SUPERCLASS_OP:
                AO = VeneerRoutine(RA__Sc_VR);
                goto TwoArgFunctionCall;

            TwoArgFunctionCall:
                {
                    AssemblyOperand tAO2 = ET[below].Value;
                    AssemblyOperand tAO3 = ET[ET[below].Right].Value;
                    if (void_flag != 0)
                        AssemblegCall2(AO, tAO2, tAO3, ZeroOperand);
                    else
                        AssemblegCall2(AO, tAO2, tAO3, Result);
                }
                break;

            case PROPERTY_SETEQUALS_OP:
            case MESSAGE_SETEQUALS_OP:
                CheckWarnSymbolType(in ET[below].Value, OBJECT_T, CLASS_T, "\".\" expression");
                CheckWarnSymbolType(in ET[ET[below].Right].Value, PROPERTY_T, INDIVIDUAL_PROPERTY_T, "\".\" expression");
                if (RuntimeErrorCheckingSwitch != 0 && (VeneerMode == 0))
                    AO = VeneerRoutine(RT__ChPS_VR);
                else
                    AO = VeneerRoutine(WV__Pr_VR);

                {
                    AssemblyOperand sAO2 = ET[below].Value;
                    AssemblyOperand sAO3 = ET[ET[below].Right].Value;
                    AssemblyOperand sAO4 = ET[ET[ET[below].Right].Right].Value;
                    if (sAO4.Type == LOCALVAR_OT && sAO4.Value == 0)
                    {
                        /* Rightmost is on the stack; reduce to previous case. */
                        if (sAO2.Type == LOCALVAR_OT && sAO2.Value == 0)
                        {
                            if (sAO3.Type == LOCALVAR_OT && sAO3.Value == 0)
                            {
                                /* both already on stack. */
                            }
                            else
                            {
                                AssemblegStore(StackPointer, sAO3);
                                Assembleg0(stkswap_gc);
                            }
                        }
                        else
                        {
                            if (sAO3.Type == LOCALVAR_OT && sAO3.Value == 0)
                            {
                                AssemblegStore(StackPointer, sAO2);
                            }
                            else
                            {
                                AssemblegStore(StackPointer, sAO3);
                                AssemblegStore(StackPointer, sAO2);
                            }
                        }
                    }
                    else
                    {
                        /* We have to get the rightmost on the stack, below the
                           others. */
                        if (sAO3.Type == LOCALVAR_OT && sAO3.Value == 0)
                        {
                            if (sAO2.Type == LOCALVAR_OT && sAO2.Value == 0)
                            {
                                AssemblegStore(StackPointer, sAO4);
                                Assembleg2(stkroll_gc, ThreeOperand, OneOperand);
                            }
                            else
                            {
                                AssemblegStore(StackPointer, sAO4);
                                Assembleg0(stkswap_gc);
                                AssemblegStore(StackPointer, sAO2);
                            }
                        }
                        else
                        {
                            if (sAO2.Type == LOCALVAR_OT && sAO2.Value == 0)
                            {
                                AssemblegStore(StackPointer, sAO4);
                                AssemblegStore(StackPointer, sAO3);
                                Assembleg2(stkroll_gc, ThreeOperand, TwoOperand);
                            }
                            else
                            {
                                AssemblegStore(StackPointer, sAO4);
                                AssemblegStore(StackPointer, sAO3);
                                AssemblegStore(StackPointer, sAO2);
                            }
                        }
                    }
                    if (void_flag != 0)
                        Assembleg3(call_gc, AO, ThreeOperand, ZeroOperand);
                    else
                        Assembleg3(call_gc, AO, ThreeOperand, Result);
                }
                break;

            case FCALL_OP:
                j = 0;

                if (ET[below].Value.Type == SYSFUN_OT)
                {
                    int sf_number = ET[below].Value.Value;

                    i = ET[below].Right;
                    if (i == -1)
                    {
                        Error("Argument to system function missing");
                        AI.Operand[0] = OneOperand;
                        AI.OperandCount = 1;
                    }
                    else
                    {
                        j = 0;
                        while (i != -1) { j++; i = ET[i].Right; }

                        if (((sf_number != INDIRECT_SYSF) &&
                            (sf_number != GLK_SYSF) &&
                            (sf_number != RANDOM_SYSF) && (j > 1)))
                        {
                            j = 1;
                            Error("System function given with too many arguments");
                        }
                        if (sf_number != RANDOM_SYSF)
                        {
                            int jcount;
                            i = ET[below].Right;
                            for (jcount = 0; jcount < j; jcount++)
                            {
                                AI.Operand[jcount] = ET[i].Value;
                                i = ET[i].Right;
                            }
                            AI.OperandCount = j;
                        }
                    }

                    switch (sf_number)
                    {
                        case RANDOM_SYSF:
                            if (j > 1)
                            {
                                AssemblyOperand rAO = default, rAO2 = default;
                                int arg_c, arg_et;
                                INITAO(ref rAO);
                                rAO.Value = j;
                                SetConstantOt(ref rAO);
                                INITAOTV(ref rAO2, CONSTANT_OT, BeginWordArray());
                                rAO2.Marker = ARRAY_MV;

                                for (arg_c = 0, arg_et = ET[below].Right; arg_c < j;
                                     arg_c++, arg_et = ET[arg_et].Right)
                                {
                                    if (ET[arg_et].Value.Type == LOCALVAR_OT
                                        || ET[arg_et].Value.Type == GLOBALVAR_OT)
                                        Error("Only constants can be used as possible 'random' results");
                                    ArrayEntry(arg_c, FALSE, ET[arg_et].Value);
                                }
                                FinishArray(arg_c, FALSE);

                                Assembleg2(random_gc, rAO, StackPointer);
                                Assembleg3(aload_gc, rAO2, StackPointer, Result);
                            }
                            else if (IsConstantOt(ET[ET[below].Right].Value.Type) != 0 && ET[ET[below].Right].Value.Marker == 0)
                            {
                                /* One argument, value known at compile time */
                                int arg = ET[ET[below].Right].Value.Value; /* signed */
                                if (arg > 0)
                                {
                                    AssemblyOperand rAO = default;
                                    INITAO(ref rAO);
                                    rAO.Value = arg;
                                    SetConstantOt(ref rAO);
                                    Assembleg2(random_gc,
                                        rAO, StackPointer);
                                    Assembleg3(add_gc, StackPointer, OneOperand,
                                        Result);
                                }
                                else
                                {
                                    /* This handles zero or negative */
                                    AssemblyOperand rAO = default;
                                    INITAO(ref rAO);
                                    rAO.Value = -arg;
                                    SetConstantOt(ref rAO);
                                    Assembleg1(setrandom_gc,
                                        rAO);
                                    AssemblegStore(Result, ZeroOperand);
                                }
                            }
                            else
                            {
                                /* One argument, not known at compile time */
                                int ln, ln2;
                                AssemblegStore(TempVar1, ET[ET[below].Right].Value);
                                ln = AllocLabel();
                                ln2 = AllocLabel();
                                Assembleg2Branch(jle_gc, TempVar1, ZeroOperand, ln);
                                Assembleg2(random_gc,
                                    TempVar1, StackPointer);
                                Assembleg3(add_gc, StackPointer, OneOperand,
                                    Result);
                                Assembleg0Branch(jump_gc, ln2);
                                AssembleLabelNo(ln);
                                Assembleg2(neg_gc, TempVar1, StackPointer);
                                Assembleg1(setrandom_gc,
                                    StackPointer);
                                AssemblegStore(Result, ZeroOperand);
                                AssembleLabelNo(ln2);
                            }
                            break;

                        case PARENT_SYSF:
                            {
                                AssemblyOperand pAO;
                                pAO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    pAO = CheckNonzeroAtRuntime(pAO, -1,
                                        PARENT_RTE);
                                INITAOTV(ref AO2, BYTECONSTANT_OT, GOBJFIELD_PARENT());
                                Assembleg3(aload_gc, pAO, AO2, Result);
                            }
                            break;

                        case ELDEST_SYSF:
                        case CHILD_SYSF:
                            {
                                AssemblyOperand pAO;
                                pAO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    pAO = CheckNonzeroAtRuntime(pAO, -1,
                                    (sf_number == CHILD_SYSF) ? CHILD_RTE : ELDEST_RTE);
                                INITAOTV(ref AO2, BYTECONSTANT_OT, GOBJFIELD_CHILD());
                                Assembleg3(aload_gc, pAO, AO2, Result);
                            }
                            break;

                        case YOUNGER_SYSF:
                        case SIBLING_SYSF:
                            {
                                AssemblyOperand pAO;
                                pAO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    pAO = CheckNonzeroAtRuntime(pAO, -1,
                                    (sf_number == SIBLING_SYSF)
                                        ? SIBLING_RTE : YOUNGER_RTE);
                                INITAOTV(ref AO2, BYTECONSTANT_OT, GOBJFIELD_SIBLING());
                                Assembleg3(aload_gc, pAO, AO2, Result);
                            }
                            break;

                        case CHILDREN_SYSF:
                            {
                                int label, label2;
                                AssemblyOperand pAO;
                                pAO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    pAO = CheckNonzeroAtRuntime(pAO, -1,
                                        CHILDREN_RTE);
                                label = AllocLabel();
                                label2 = AllocLabel();
                                INITAOTV(ref AO2, BYTECONSTANT_OT, GOBJFIELD_CHILD());
                                AssemblegStore(TempVar1, ZeroOperand);
                                Assembleg3(aload_gc, pAO, AO2, TempVar2);
                                AO2.Value = GOBJFIELD_SIBLING();
                                AssembleLabelNo(label);
                                Assembleg1Branch(jz_gc, TempVar2, label2);
                                Assembleg3(add_gc, TempVar1, OneOperand,
                                    TempVar1);
                                Assembleg3(aload_gc, TempVar2, AO2, TempVar2);
                                Assembleg0Branch(jump_gc, label);
                                AssembleLabelNo(label2);
                                if (void_flag == 0)
                                    WriteResultG(Result, TempVar1);
                            }
                            break;

                        case INDIRECT_SYSF:
                            i = ET[below].Right;
                            CheckWarnSymbolType(in ET[i].Value, ROUTINE_T, 0, "indirect function call");
                            goto IndirectFunctionCallG;

                        case GLK_SYSF:
                            AO2 = VeneerRoutine(Glk__Wrap_VR);
                            i = ET[below].Right;
                            goto DoFunctionCall;

                        case METACLASS_SYSF:
                            AssemblegCall1(VeneerRoutine(Metaclass_VR),
                                ET[ET[below].Right].Value, Result);
                            break;

                        case YOUNGEST_SYSF:
                            {
                                int label, label2;
                                AO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    AO = CheckNonzeroAtRuntime(AO, -1,
                                        YOUNGEST_RTE);
                                label = AllocLabel();
                                label2 = AllocLabel();
                                INITAOTV(ref AO2, BYTECONSTANT_OT, GOBJFIELD_CHILD());
                                Assembleg3(aload_gc, AO, AO2, TempVar1);
                                AO2.Value = GOBJFIELD_SIBLING();
                                Assembleg1Branch(jz_gc, TempVar1, label2);
                                AssembleLabelNo(label);
                                Assembleg3(aload_gc, TempVar1, AO2, TempVar2);
                                Assembleg1Branch(jz_gc, TempVar2, label2);
                                AssemblegStore(TempVar1, TempVar2);
                                Assembleg0Branch(jump_gc, label);
                                AssembleLabelNo(label2);
                                if (void_flag == 0)
                                    WriteResultG(Result, TempVar1);
                            }
                            break;

                        case ELDER_SYSF:
                            {
                                int label, label2, label3;
                                AO = ET[ET[below].Right].Value;
                                if (RuntimeErrorCheckingSwitch != 0)
                                    AO = CheckNonzeroAtRuntime(AO, -1,
                                        YOUNGEST_RTE);
                                label = AllocLabel();
                                label2 = AllocLabel();
                                label3 = AllocLabel();
                                AssemblegStore(TempVar3, AO);
                                INITAOTV(ref AO2, BYTECONSTANT_OT, GOBJFIELD_PARENT());
                                Assembleg3(aload_gc, TempVar3, AO2, TempVar1);
                                Assembleg1Branch(jz_gc, TempVar1, label3);
                                AO2.Value = GOBJFIELD_CHILD();
                                Assembleg3(aload_gc, TempVar1, AO2, TempVar1);
                                Assembleg1Branch(jz_gc, TempVar1, label3);
                                Assembleg2Branch(jeq_gc, TempVar3, TempVar1,
                                    label2);
                                AssembleLabelNo(label);
                                AO2.Value = GOBJFIELD_SIBLING();
                                Assembleg3(aload_gc, TempVar1, AO2, TempVar2);
                                Assembleg2Branch(jeq_gc, TempVar3, TempVar2,
                                    label3);
                                AssemblegStore(TempVar1, TempVar2);
                                Assembleg0Branch(jump_gc, label);
                                AssembleLabelNo(label2);
                                AssemblegStore(TempVar1, ZeroOperand);
                                AssembleLabelNo(label3);
                                if (void_flag == 0)
                                    WriteResultG(Result, TempVar1);
                            }
                            break;

                        default:
                            Error("*** system function not implemented ***");
                            break;

                    }
                    break;
                }

                CheckWarnSymbolType(in ET[below].Value, ROUTINE_T, 0, "function call");
                i = below;

            IndirectFunctionCallG:

                /* Get the function address. */
                AO2 = ET[i].Value;
                i = ET[i].Right;

            DoFunctionCall:

                {
                    /* If all the function arguments are in local/global
                       variables, we have to push them all on the stack.
                       If all of them are on the stack, we have to do nothing.
                       If some are and some aren't, we have a hopeless mess,
                       and we should throw a compiler error.
                    */

                    int onstack = 0;
                    int offstack = 0;

                    /* begin part of patch G03701 */
                    int nargs = 0;
                    j = i;
                    while (j != -1)
                    {
                        nargs++;
                        j = ET[j].Right;
                    }

                    if (nargs == 0)
                    {
                        Assembleg2(callf_gc, AO2, void_flag != 0 ? ZeroOperand : Result);
                    }
                    else if (nargs == 1)
                    {
                        AssemblegCall1(AO2, ET[i].Value, void_flag != 0 ? ZeroOperand : Result);
                    }
                    else if (nargs == 2)
                    {
                        AssemblyOperand o1 = ET[i].Value;
                        AssemblyOperand o2 = ET[ET[i].Right].Value;
                        AssemblegCall2(AO2, o1, o2, void_flag != 0 ? ZeroOperand : Result);
                    }
                    else if (nargs == 3)
                    {
                        AssemblyOperand o1 = ET[i].Value;
                        AssemblyOperand o2 = ET[ET[i].Right].Value;
                        AssemblyOperand o3 = ET[ET[ET[i].Right].Right].Value;
                        AssemblegCall3(AO2, o1, o2, o3, void_flag != 0 ? ZeroOperand : Result);
                    }
                    else
                    {

                        j = 0;
                        while (i != -1)
                        {
                            if (ET[i].Value.Type == LOCALVAR_OT
                                && ET[i].Value.Value == 0)
                            {
                                onstack++;
                            }
                            else
                            {
                                AssemblegStore(StackPointer, ET[i].Value);
                                offstack++;
                            }
                            i = ET[i].Right;
                            j++;
                        }

                        if (onstack != 0 && offstack != 0)
                            Error("*** Function call cannot be generated with mixed arguments ***");
                        if (offstack > 1)
                            Error("*** Function call cannot be generated with more than one nonstack argument ***");

                        INITAO(ref AO);
                        AO.Value = j;
                        SetConstantOt(ref AO);

                        if (void_flag != 0)
                            Assembleg3(call_gc, AO2, AO, ZeroOperand);
                        else
                            Assembleg3(call_gc, AO2, AO, Result);

                    } /* else nargs>=4 */
                } /* DoFunctionCall: */

                break;

            default:
                Printf("** Trouble op = %d i.e. '%s' **\n",
                    opnum, Operators[opnum].Description);
                CompilerError("Expr code gen: Can't generate yet");
                break;
        }
    }

    /// <summary>C: <c>code_generate</c>: <c>assembly_operand (assembly_operand, int, int)</c></summary>
    internal AssemblyOperand CodeGenerate(AssemblyOperand AO, int context, int label)
    {
        /*  Used in three contexts: VOID_CONTEXT, CONDITION_CONTEXT and
                QUANTITY_CONTEXT.

            If CONDITION_CONTEXT, then compile code branching to label number
                "label" if the condition is false: there's no return value.
            (Except that if label is -3 or -4 (internal codes for rfalse and
            rtrue rather than branch) then this is for branching when the
            condition is true.  This is used for optimising code generation
            for "if" statements.)

            Otherwise return the assembly operand containing the result
            (probably the stack pointer variable but not necessarily:
             e.g. is would be short constant 2 from the expression "j++, 2")     */

        VivcFlag = FALSE;

        if (AO.Type != EXPRESSION_OT)
        {
            switch (context)
            {
                case VOID_CONTEXT:
                    ValueInVoidContext(AO);
                    AO.Type = OMITTED_OT;
                    AO.Value = 0;
                    break;
                case CONDITION_CONTEXT:
                    if (GlulxMode == 0)
                    {
                        if (label < -2) Assemblez1Branch(jz_zc, AO, label, FALSE);
                        else Assemblez1Branch(jz_zc, AO, label, TRUE);
                    }
                    else
                    {
                        if (label < -2)
                            Assembleg1Branch(jnz_gc, AO, label);
                        else
                            Assembleg1Branch(jz_gc, AO, label);
                    }
                    AO.Type = OMITTED_OT;
                    AO.Value = 0;
                    break;
            }
            return AO;
        }

        if (ExprTraceLevel >= 2)
        {
            Printf("Raw parse tree:\n"); ShowTree(in AO, FALSE);
        }

        if (context == CONDITION_CONTEXT)
        {
            if (label < -2) AnnotateForConditions(AO.Value, label, -1);
            else AnnotateForConditions(AO.Value, -1, label);
        }
        else AnnotateForConditions(AO.Value, -1, -1);

        if (ExprTraceLevel >= 1)
        {
            Printf("Code generation for expression in ");
            switch (context)
            {
                case VOID_CONTEXT: Printf("void"); break;
                case CONDITION_CONTEXT: Printf("condition"); break;
                case QUANTITY_CONTEXT: Printf("quantity"); break;
                case ASSEMBLY_CONTEXT: Printf("assembly"); break;
                case ARRAY_CONTEXT: Printf("array initialisation"); break;
                default: Printf("* ILLEGAL *"); break;
            }
            Printf(" context with annotated tree:\n");
            ShowTree(in AO, TRUE);
        }

        GenerateCodeFrom(AO.Value, (context == VOID_CONTEXT) ? 1 : 0);
        return ET[AO.Value].Value;
    }

    /* ========================================================================= */
    /*   Data structure management routines                                      */
    /* ------------------------------------------------------------------------- */

    /// <summary>C: <c>init_expressc_vars</c>: <c>void (void)</c></summary>
    internal void InitExpresscVars()
    {
        MakeOperands();
    }

    /// <summary>C: <c>expressc_begin_pass</c>: <c>void (void)</c></summary>
    internal void ExpresscBeginPass()
    {
    }

    /// <summary>C: <c>expressc_allocate_arrays</c>: <c>void (void)</c></summary>
    internal void ExpresscAllocateArrays()
    {
    }

    /// <summary>C: <c>expressc_free_arrays</c>: <c>void (void)</c></summary>
    internal void ExpresscFreeArrays()
    {
    }
}
