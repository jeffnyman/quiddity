// Ported from Inform 7, inter/final-module: Chapter 5/C Input-Output Model.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;

namespace Quiddity.Final;

/// <summary>
/// How printing and other input-output primitives are compiled to C (upstream's
/// <c>CInputOutputModel::</c>). The rest of upstream's section is C library code,
/// shipped in <c>inform7_clib.c</c>.
/// </summary>
public static class CInputOutputModel
{
    public static void Initialise(CodeGenerator gtr)
    {
    }

    public static void InitialiseData(CodeGeneration gen)
    {
    }

    public static void Begin(CodeGeneration gen)
    {
    }

    public static void End(CodeGeneration gen)
    {
    }

    public static int InvokePrimitive(CodeGeneration gen, uint bip, InterTreeNode P)
    {
        var OUT = CodeGen.Current(gen);
        switch (bip)
        {
            case Primitives.SpacesBip:
                CTarget.W(gen, OUT, "for (int j = "); CTarget.VNode(gen, P, 1);
                CTarget.W(gen, OUT, "; j > 0; j--) i7_print_char(proc, 32);"); break;
            case Primitives.FontBip:
                CTarget.W(gen, OUT, "i7_styling(proc, 1, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.StyleBip:
                CTarget.W(gen, OUT, "i7_styling(proc, 2, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.PrintBip:
                CTarget.W(gen, OUT, "i7_print_C_string(proc, ");
                CodeGen.LtMode(gen, CodeGen.PrintingLtm); CTarget.VNode(gen, P, 1);
                CodeGen.LtMode(gen, CodeGen.RegularLtm); CTarget.W(gen, OUT, ")"); break;
            case Primitives.PrintcharBip:
                CTarget.W(gen, OUT, "i7_print_char(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.PrintnlBip:
                CTarget.W(gen, OUT, "i7_print_char(proc, '\\n')"); break;
            case Primitives.PrintobjBip:
                CTarget.W(gen, OUT, "i7_print_object(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.PrintnumberBip:
                CTarget.W(gen, OUT, "i7_print_decimal(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.PrintstringBip:
                CTarget.W(gen, OUT, "i7_print_C_string(proc, i7_text_to_C_string("); CTarget.VNode(gen, P, 1);
                CTarget.W(gen, OUT, "))"); break;
            case Primitives.PrintdwordBip:
                CTarget.W(gen, OUT, "i7_print_dword(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.BoxBip:
                CTarget.W(gen, OUT, "i7_print_box(proc, "); CodeGen.LtMode(gen, CodeGen.BoxLtm); CTarget.VNode(gen, P, 1);
                CodeGen.LtMode(gen, CodeGen.RegularLtm); CTarget.W(gen, OUT, ")"); break;
            case Primitives.EnableprintingBip:
                CTarget.W(gen, OUT, "{ i7word_t window_id = 0;\n");
                CTarget.W(gen, OUT, "i7_opcode_setiosys(proc, 2, 0); // Set to use Glk\n");
                CTarget.W(gen, OUT, "i7_push(proc, 201); // = GG_MAINWIN_ROCK;\n");
                CTarget.W(gen, OUT, "i7_push(proc, 3); // = wintype_TextBuffer;\n");
                CTarget.W(gen, OUT, "i7_push(proc, 0);\n");
                CTarget.W(gen, OUT, "i7_push(proc, 0);\n");
                CTarget.W(gen, OUT, "i7_push(proc, 0);\n");
                CTarget.W(gen, OUT, "i7_opcode_glk(proc, 35, 5, &window_id); // glk_window_open, pushing a window ID\n");
                CTarget.W(gen, OUT, "i7_push(proc, window_id);\n");
                CTarget.W(gen, OUT, "i7_opcode_glk(proc, 47, 1, NULL); // glk_set_window to that window ID\n");
                CTarget.W(gen, OUT, "}\n");
                break;
            default: return CProgramControl.NotApplicable;
        }
        return 0;
    }
}
