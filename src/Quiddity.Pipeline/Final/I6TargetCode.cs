// Ported from Inform 7, inter/final-module: Chapter 4/Inform 6 Code.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>Generating Inform 6 functions of imperative code (upstream's <c>I6TargetCode::</c>).</summary>
public static class I6TargetCode
{
    // How a property value access can be compiled
    public const int I6gCanProveIsObjAttribute = 1;
    public const int I6gCanProveIsPerhapsUnpossessedProperty = 2;
    public const int I6gCanProveIsObjProperty = 3;
    public const int I6gCannotProve = 4;

    public static void CreateGenerator(CodeGenerator gtr)
    {
        gtr.DeclareFunction = DeclareFunction;
        gtr.PlaceLabel = PlaceLabel;
        gtr.EvaluateLabel = EvaluateLabel;
        gtr.PlaceProvenance = PlaceProvenance;
        gtr.InvokePrimitive = InvokePrimitive;
        gtr.InvokeFunction = InvokeFunction;
        gtr.InvokeOpcode = InvokeOpcode;
        gtr.AssemblyMarker = AssemblyMarker;
    }

    // ------------------------------------------------------------------------
    // Functions

    public static void DeclareFunction(CodeGenerator gtr, CodeGeneration gen, VanillaFunction vf)
    {
        var f = gen.Module.Foundation;
        var saved = CodeGen.Select(gen, I6Target.FunctionsI7cgs);
        if (vf is null) InternalErrorException.Raise("no vg", "inter/final-module/Chapter 4/Inform 6 Code.w", 35);
        var fnName = vf!.Identifier;
        var OUT = CodeGen.Current(gen);

        // Open the function
        f.WriteTo(OUT, "[ %S", fnName);
        foreach (var varName in vf.Locals) f.WriteTo(OUT, " %S", varName);
        f.WriteTo(OUT, ";\n"); Streams.Indent(OUT);

        // A few functions are sneakily rewritten in passing, for features of the
        // Z-machine or Glulx which do not meaningfully exist elsewhere
        if (Str.Eq(fnName, Str.Literal("Main")))
        {
            f.WriteTo(OUT, "#ifdef TARGET_ZCODE; max_z_object = #largest_object - 255; #endif;\n");
        }
        if (Str.Eq(fnName, Str.Literal("DebugAction")))
        {
            f.WriteTo(OUT, "#ifdef TARGET_GLULX;\n");
            f.WriteTo(OUT, "if (a < 4096) {\n");
            f.WriteTo(OUT, "    if (a < 0 || a >= #identifiers_table-->7) print \"<invalid action \", a, \">\";\n");
            f.WriteTo(OUT, "    else {\n");
            f.WriteTo(OUT, "        str = #identifiers_table-->6;\n");
            f.WriteTo(OUT, "        str = str-->a;\n");
            f.WriteTo(OUT, "        if (str) print (string) str; else print \"<unnamed action \", a, \">\";\n");
            f.WriteTo(OUT, "        return;\n");
            f.WriteTo(OUT, "    }\n");
            f.WriteTo(OUT, "}\n");
            f.WriteTo(OUT, "#endif;\n");
            f.WriteTo(OUT, "#ifdef TARGET_ZCODE;\n");
            f.WriteTo(OUT, "if (a < 4096) {\n");
            f.WriteTo(OUT, "    anames = #identifiers_table;\n");
            f.WriteTo(OUT, "    anames = anames + 2*(anames-->0) + 2*48;\n");
            f.WriteTo(OUT, "    print (string) anames-->a;\n");
            f.WriteTo(OUT, "    return;\n");
            f.WriteTo(OUT, "}\n");
            f.WriteTo(OUT, "#endif;\n");
        }
        if (Str.Eq(fnName, Str.Literal("DebugAttribute")))
        {
            I6Target.Data(gen).DebugAttributeSeen = true;
            f.WriteTo(OUT, "#ifdef TARGET_GLULX;\n");
            f.WriteTo(OUT, "if (a < 0 || a >= NUM_ATTR_BYTES*8) print \"<invalid attribute \", a, \">\";\n");
            f.WriteTo(OUT, "else {\n");
            f.WriteTo(OUT, "    str = #identifiers_table-->4;\n");
            f.WriteTo(OUT, "    str = str-->a;\n");
            f.WriteTo(OUT, "    if (str) print (string) str; else print \"<unnamed attribute \", a, \">\";\n");
            f.WriteTo(OUT, "}\n");
            f.WriteTo(OUT, "return;\n");
            f.WriteTo(OUT, "#endif;\n");
            f.WriteTo(OUT, "#ifdef TARGET_ZCODE;\n");
            f.WriteTo(OUT, "if (a < 0 || a >= 48) print \"<invalid attribute \", a, \">\";\n");
            f.WriteTo(OUT, "else {\n");
            f.WriteTo(OUT, "    anames = #identifiers_table; anames = anames + 2*(anames-->0);\n");
            f.WriteTo(OUT, "    print (string) anames-->a;\n");
            f.WriteTo(OUT, "}\n");
            f.WriteTo(OUT, "return;\n");
            f.WriteTo(OUT, "#endif;\n");
        }
        if (Str.Eq(fnName, Str.Literal("DebugProperty")))
        {
            f.WriteTo(OUT, "print (property) p;\n");
            f.WriteTo(OUT, "return;\n");
        }
        if (Str.Eq(fnName, Str.Literal("PLATFORM_SPECIFIC_STARTUP_R")))
        {
            f.WriteTo(OUT, "#ifdef TARGET_GLULX;\n");
            f.WriteTo(OUT, "@gestalt GLULX_GESTALT_Acceleration 0 res;\n");
            f.WriteTo(OUT, "if (res == 0) rfalse;\n");
            f.WriteTo(OUT, "addr = #classes_table;\n");
            f.WriteTo(OUT, "@accelparam 0 addr;\n");
            f.WriteTo(OUT, "@accelparam 1 INDIV_PROP_START;\n");
            f.WriteTo(OUT, "@accelparam 2 Class;\n");
            f.WriteTo(OUT, "@accelparam 3 Object;\n");
            f.WriteTo(OUT, "@accelparam 4 Routine;\n");
            f.WriteTo(OUT, "@accelparam 5 String;\n");
            f.WriteTo(OUT, "addr = #globals_array + WORDSIZE * #g$self;\n");
            f.WriteTo(OUT, "@accelparam 6 addr;\n");
            f.WriteTo(OUT, "@accelparam 7 NUM_ATTR_BYTES;\n");
            f.WriteTo(OUT, "addr = #cpv__start;\n");
            f.WriteTo(OUT, "@accelparam 8 addr;\n");
            f.WriteTo(OUT, "@accelfunc 1 Z__Region;\n");
            f.WriteTo(OUT, "@accelfunc 8 CP__Tab;\n");
            f.WriteTo(OUT, "@accelfunc 9 RA__Pr;\n");
            f.WriteTo(OUT, "@accelfunc 10 RL__Pr;\n");
            f.WriteTo(OUT, "@accelfunc 11 OC__Cl;\n");
            f.WriteTo(OUT, "@accelfunc 12 RV__Pr;\n");
            f.WriteTo(OUT, "@accelfunc 13 OP__Pr;\n");
            f.WriteTo(OUT, "#endif;\n");
            f.WriteTo(OUT, "rfalse;\n");
        }
        Vanilla.Node(gen, vf.FunctionBody); // This compiles the body of the function

        // Close the function
        Streams.Outdent(OUT); f.WriteTo(OUT, "];\n");
        CodeGen.Deselect(gen, saved);
    }

    // ------------------------------------------------------------------------
    // Labels

    public static void PlaceLabel(CodeGenerator gtr, CodeGeneration gen, TextStream? labelName)
    {
        var OUT = CodeGen.Current(gen);
        gen.Module.Foundation.WriteTo(OUT, "%S;\n", labelName);
    }

    public static void EvaluateLabel(CodeGenerator gtr, CodeGeneration gen, TextStream? labelName)
    {
        var OUT = CodeGen.Current(gen);
        for (var i = 0; i < Str.Len(labelName); i++)
        {
            var c = Str.GetAt(labelName, i);
            if (c != '.') Streams.PutC(c, OUT);
        }
    }

    // ------------------------------------------------------------------------
    // Origsource references

    /// <summary>
    /// The conversion of filenames to I6 string literals doesn't account for special
    /// characters, but guarantees that the I6 compiler won't choke on the directive.
    /// </summary>
    public static void PlaceProvenance(CodeGenerator gtr, CodeGeneration gen, TextProvenance sourceLoc)
    {
        if (!I6Target.Data(gen).WriteOrigSourceDirectives) return;
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        if (Provenance.IsSomewhere(sourceLoc))
        {
            f.WriteTo(OUT, "#OrigSource ");
            Generators.CompileLiteralText(gen, sourceLoc.TextualFilename, true);
            if (sourceLoc.LineNumber > 0)
                f.WriteTo(OUT, " %d;\n", sourceLoc.LineNumber);
            else
                f.WriteTo(OUT, ";\n");
        }
        else
        {
            f.WriteTo(OUT, "#OrigSource;\n");
        }
    }

    // ------------------------------------------------------------------------
    // Function invocations

    public static void InvokeFunction(CodeGenerator gtr, CodeGeneration gen, InterTreeNode P, VanillaFunction vf,
        bool voidContext)
    {
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        f.WriteTo(OUT, "%S(", vf.Identifier);
        var c = 0;
        foreach (var F in InterTree.Children(P))
        {
            if (c++ > 0) f.WriteTo(OUT, ", ");
            Vanilla.Node(gen, F);
        }
        f.WriteTo(OUT, ")");
        if (voidContext) f.WriteTo(OUT, ";\n");
    }

    // ------------------------------------------------------------------------
    // Assembly language

    /// <summary>
    /// No attempt is made to police the assembly language. <c>@aread</c> is written as
    /// the Inform 6 statement <c>read</c>, since it cannot be assembled with <c>@</c>
    /// notation unless the result is saved.
    /// </summary>
    public static void InvokeOpcode(CodeGenerator gtr, CodeGeneration gen, TextStream? opcode, int operandCount,
        InterTreeNode[] operands, InterTreeNode? label, int labelSense)
    {
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        if (Str.Eq(opcode, Str.Literal("@aread"))) f.WriteTo(OUT, "read");
        else f.WriteTo(OUT, "%S", opcode);
        for (var opc = 0; opc < operandCount; opc++)
        {
            f.WriteTo(OUT, " ");
            Vanilla.Node(gen, operands[opc]);
        }
        if (label is not null)
        {
            f.WriteTo(OUT, " ?");
            if (labelSense == 0) f.WriteTo(OUT, "~");
            Vanilla.Node(gen, label);
        }
        f.WriteTo(OUT, ";\n");
    }

    public static void AssemblyMarker(CodeGenerator gtr, CodeGeneration gen, uint marker)
    {
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        switch (marker)
        {
            case AssemblyInstruction.AsmArrowAsmmarker: f.WriteTo(OUT, "->"); break;
            case AssemblyInstruction.AsmSpAsmmarker: f.WriteTo(OUT, "sp"); break;
            case AssemblyInstruction.AsmRtrueAsmmarker: f.WriteTo(OUT, "?rtrue"); break;
            case AssemblyInstruction.AsmRfalseAsmmarker: f.WriteTo(OUT, "?rfalse"); break;
            case AssemblyInstruction.AsmNegAsmmarker: f.WriteTo(OUT, "~"); break;
            case AssemblyInstruction.AsmNegRtrueAsmmarker: f.WriteTo(OUT, "?~rtrue"); break;
            case AssemblyInstruction.AsmNegRfalseAsmmarker: f.WriteTo(OUT, "?~rfalse"); break;
            default:
                f.WriteTo(f.StdErr, "Unimplemented assembly marker is '%d'\n", unchecked((int)marker));
                InternalErrorException.Raise("unimplemented assembly marker", "inter/final-module/Chapter 4/Inform 6 Code.w", 270);
                break;
        }
    }

    // ------------------------------------------------------------------------
    // Primitives

    public static void InvokePrimitive(CodeGenerator gtr, CodeGeneration gen, InterSymbol primName, InterTreeNode P,
        bool voidContext)
    {
        var I = gen.From;
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        var bip = Primitives.ToBip(I, primName);
        void W(string format, params ReadOnlySpan<object?> args) => f.WriteTo(OUT, format, args);
        void V(int n) => Vanilla.Node(gen, Child(P, n));
        void In() => Streams.Indent(OUT);
        void Out() => Streams.Outdent(OUT);

        var suppressTerminalSemicolon = !voidContext;
        switch (bip)
        {
            // Basic arithmetic and logical operations
            case Primitives.PlusBip: W("("); V(1); W(" + "); V(2); W(")"); break;
            case Primitives.MinusBip: W("("); V(1); W(" - "); V(2); W(")"); break;
            case Primitives.UnaryminusBip:
                // Unary minus is written without brackets where simple enough, since
                // I6 does not constant-fold (-(23)) as a switch case
                if (Inode.GetConstructId(InterTree.FirstChild(P)) == InterInstruction.ValIst)
                {
                    W("-"); V(1);
                }
                else
                {
                    W("(-("); V(1); W("))");
                }
                break;
            case Primitives.TimesBip: W("("); V(1); W("*"); V(2); W(")"); break;
            case Primitives.DivideBip: W("("); V(1); W("/"); V(2); W(")"); break;
            case Primitives.ModuloBip: W("("); V(1); W("%%"); V(2); W(")"); break;
            case Primitives.BitwiseandBip: W("(("); V(1); W(")&("); V(2); W("))"); break;
            case Primitives.BitwiseorBip: W("(("); V(1); W(")|("); V(2); W("))"); break;
            case Primitives.BitwisenotBip: W("(~("); V(1); W("))"); break;
            case Primitives.NotBip: W("(~~("); V(1); W("))"); break;
            case Primitives.AndBip: W("(("); V(1); W(") && ("); V(2); W("))"); break;
            case Primitives.OrBip: W("(("); V(1); W(") || ("); V(2); W("))"); break;
            case Primitives.EqBip: W("("); V(1); W(" == "); V(2); W(")"); break;
            case Primitives.NeBip: W("("); V(1); W(" ~= "); V(2); W(")"); break;
            case Primitives.GtBip: W("("); V(1); W(" > "); V(2); W(")"); break;
            case Primitives.GeBip: W("("); V(1); W(" >= "); V(2); W(")"); break;
            case Primitives.LtBip: W("("); V(1); W(" < "); V(2); W(")"); break;
            case Primitives.LeBip: W("("); V(1); W(" <= "); V(2); W(")"); break;
            case Primitives.OfclassBip: W("("); V(1); W(" ofclass "); V(2); W(")"); break;
            case Primitives.InBip: W("("); V(1); W(" in "); V(2); W(")"); break;
            case Primitives.NotinBip: W("("); V(1); W(" notin "); V(2); W(")"); break;
            case Primitives.LookupBip: W("("); V(1); W("-->("); V(2); W("))"); break;
            case Primitives.LookupbyteBip: W("("); V(1); W("->("); V(2); W("))"); break;
            case Primitives.AlternativeBip: V(1); W(" or "); V(2); break;
            case Primitives.SequentialBip: W("("); V(1); W(","); V(2); W(")"); break;
            case Primitives.TernarysequentialBip:
                // (c) + 0*((b) + (a)), since I6 evaluates the leaves right to left
                W("(\n"); In();
                W("! This evaluates last\n"); V(3);
                Out(); W("+\n"); In();
                W("0*(\n"); In();
                W("! This evaluates second\n");
                W("((\n"); In(); V(2);
                Out(); W("\n))\n");
                Out(); W("+\n"); In();
                W("! This evaluate first\n");
                W("("); V(1); W(")");
                Out(); W(")\n");
                Out(); W(")\n");
                break;
            case Primitives.RandomBip: W("random("); V(1); W(")"); break;

            // Storing or otherwise changing values
            case Primitives.StoreBip:
            case Primitives.PreincrementBip:
            case Primitives.PostincrementBip:
            case Primitives.PredecrementBip:
            case Primitives.PostdecrementBip:
            case Primitives.SetbitBip:
            case Primitives.ClearbitBip:
                PerformAStore(gen, P, bip);
                break;

            // VM stack access
            case Primitives.PushBip: W("@push "); V(1); break;
            case Primitives.PullBip: W("@pull "); V(1); break;

            // Control structures
            case Primitives.BreakBip: W("break"); break;
            case Primitives.ContinueBip: W("continue"); break;
            case Primitives.ReturnBip:
                {
                    var rboolean = 2; // NOT_APPLICABLE
                    var Vn = InterTree.FirstChild(P);
                    if (Inode.Is(Vn, InterInstruction.ValIst))
                    {
                        var val = ValInstruction.Value(Vn);
                        if (InterValuePairs.IsZero(val)) rboolean = 0;
                        else if (InterValuePairs.IsOne(val)) rboolean = 1;
                    }
                    switch (rboolean)
                    {
                        case 0: W("rfalse"); break;
                        case 1: W("rtrue"); break;
                        default: W("return "); Vanilla.Node(gen, Vn); break;
                    }
                    break;
                }
            case Primitives.JumpBip: W("jump "); V(1); break;
            case Primitives.QuitBip: W("quit"); break;
            case Primitives.RestoreBip: W("restore "); V(1); break;
            case Primitives.IfBip:
                W("if ("); V(1); W(") {\n"); In(); V(2);
                Out(); W("}\n");
                suppressTerminalSemicolon = true;
                break;
            case Primitives.IfdebugBip:
                W("#ifdef DEBUG;\n"); In(); V(1); Out(); W("#endif;\n");
                suppressTerminalSemicolon = true;
                break;
            case Primitives.IfstrictBip:
                W("#ifdef STRICT_MODE;\n"); In(); V(1); Out(); W("#endif;\n");
                suppressTerminalSemicolon = true;
                break;
            case Primitives.IfelseBip:
                W("if ("); V(1); W(") {\n"); In(); V(2); Out();
                W("} else {\n"); In(); V(3); Out(); W("}\n");
                suppressTerminalSemicolon = true;
                break;
            case Primitives.WhileBip:
                W("while ("); V(1); W(") {\n"); In(); V(2); Out(); W("}\n");
                suppressTerminalSemicolon = true;
                break;
            case Primitives.DoBip:
                W("do {"); V(2); W("} until (\n"); In(); V(1); Out(); W(")\n");
                break;
            case Primitives.ForBip:
                {
                    W("for (");
                    var INIT = InterTree.FirstChild(P);
                    if (!(Inode.Is(INIT, InterInstruction.ValIst) &&
                        InterValuePairs.IsNumber(ValInstruction.Value(INIT)) &&
                        InterValuePairs.ToNumber(ValInstruction.Value(INIT)) == 1))
                        V(1);
                    W(":"); V(2);
                    W(":");
                    var U = InterTree.ThirdChild(P);
                    if (Inode.Isnt(U, InterInstruction.ValIst))
                        Vanilla.Node(gen, U);
                    W(") {\n"); In(); V(4);
                    Out(); W("}\n");
                    suppressTerminalSemicolon = true;
                    break;
                }
            case Primitives.ObjectloopBip:
                {
                    var inFlag = false;
                    var U = InterTree.ThirdChild(P);
                    if (Inode.Is(U, InterInstruction.InvIst) &&
                        InvInstruction.Method(U) == InvInstruction.PrimitiveInvmeth)
                    {
                        var prim = InvInstruction.Primitive(U);
                        if (prim is not null && Primitives.ToBip(I, prim) == Primitives.InBip) inFlag = true;
                    }

                    W("objectloop ");
                    if (!inFlag)
                    {
                        W("("); V(1); W(" ofclass "); V(2);
                        W(" && ");
                    }
                    V(3);
                    if (!inFlag) W(")");
                    W(" {\n"); In(); V(4);
                    Out(); W("}\n");
                    suppressTerminalSemicolon = true;
                    break;
                }
            case Primitives.ObjectloopxBip:
                W("objectloop ("); V(1); W(" ofclass "); V(2);
                W(") {\n"); In(); V(3); Out(); W("}\n");
                suppressTerminalSemicolon = true;
                break;
            case Primitives.SwitchBip:
                W("switch ("); V(1);
                W(") {\n"); In(); V(2); Out(); W("}\n");
                suppressTerminalSemicolon = true;
                break;
            case Primitives.CaseBip:
                V(1); W(":\n"); In(); V(2); W(";\n"); Out();
                suppressTerminalSemicolon = true;
                break;
            case Primitives.AlternativecaseBip: V(1); W(", "); V(2); break;
            case Primitives.DefaultBip:
                W("default:\n"); In(); V(1); W(";\n"); Out();
                suppressTerminalSemicolon = true;
                break;

            // Indirect function calls: void and valued calls are written alike
            case Primitives.Indirect0Bip:
            case Primitives.Indirect0vBip:
                W("("); V(1); W(")()"); break;
            case Primitives.Indirect1Bip:
            case Primitives.Indirect1vBip:
                W("("); V(1); W(")("); V(2); W(")"); break;
            case Primitives.Indirect2Bip:
            case Primitives.Indirect2vBip:
                W("("); V(1); W(")("); V(2); W(","); V(3); W(")");
                break;
            case Primitives.Indirect3Bip:
            case Primitives.Indirect3vBip:
                W("("); V(1); W(")("); V(2); W(","); V(3); W(",");
                V(4); W(")"); break;
            case Primitives.Indirect4Bip:
            case Primitives.Indirect4vBip:
                W("("); V(1); W(")("); V(2); W(","); V(3); W(",");
                V(4); W(","); V(5); W(")"); break;
            case Primitives.Indirect5Bip:
            case Primitives.Indirect5vBip:
                W("("); V(1); W(")("); V(2); W(","); V(3); W(",");
                V(4); W(","); V(5); W(","); V(6); W(")"); break;
            case Primitives.Indirect6Bip:
            case Primitives.Indirect6vBip:
                W("("); V(1); W(")("); V(2); W(","); V(3); W(",");
                V(4); W(","); V(5); W(","); V(6); W(","); V(7); W(")"); break;
            case Primitives.ExternalcallBip: InternalErrorException.Raise("external calls impossible in Inform 6", "inter/final-module/Chapter 4/Inform 6 Code.w", 736); break;

            // Method calls
            case Primitives.Message0Bip: W("_final_message0("); V(1); W(", "); V(2); W(")"); break;
            case Primitives.Message1Bip:
                W("_final_message1("); V(1); W(", "); V(2); W(", ");
                V(3); W(")"); break;
            case Primitives.Message2Bip:
                W("_final_message2("); V(1); W(", "); V(2); W(", ");
                V(3); W(","); V(4); W(")"); break;
            case Primitives.Message3Bip:
                W("_final_message3("); V(1); W(", "); V(2); W(", ");
                V(3); W(","); V(4); W(","); V(5); W(")"); break;

            // Property value access
            case Primitives.PropertyexistsBip:
                I6Target.Data(gen).ValueRangesNeeded = true;
                I6Target.Data(gen).ValuePropertyHoldersNeeded = true;
                W("(_final_propertyexists("); V(1); W(", "); V(2); W(", ");
                V(3); W("))"); break;
            case Primitives.PropertyarrayBip:
                W("(_final_propertyarray("); V(1); W(", ");
                V(2); W(", "); V(3); W("))"); break;
            case Primitives.PropertylengthBip:
                W("(_final_propertylength("); V(1); W(", ");
                V(2); W(", "); V(3); W("))"); break;
            case Primitives.PropertyvalueBip:
                {
                    var KP = InterTree.FirstChild(P);
                    var OP = InterTree.SecondChild(P);
                    var PP = InterTree.ThirdChild(P);
                    switch (PvalCase(P))
                    {
                        case I6gCanProveIsObjAttribute:
                            W("("); V(2);
                            W(" has %S", InnerName(gen, PP)); W(")"); break;
                        case I6gCanProveIsPerhapsUnpossessedProperty:
                            EvalPropertyList(gen, KP, OP, PP, 0); break;
                        case I6gCanProveIsObjProperty:
                            W("("); V(2);
                            W(".%S", InnerName(gen, PP)); W(")"); break;
                        case I6gCannotProve:
                            I6Target.Data(gen).ValuePropertyHoldersNeeded = true;
                            EvalPropertyList(gen, KP, OP, PP, 0); break;
                    }
                    break;
                }

            // Textual output
            case Primitives.PrintBip:
                W("print "); CodeGen.LtMode(gen, CodeGen.PrintingLtm);
                V(1); CodeGen.LtMode(gen, CodeGen.RegularLtm); break;
            case Primitives.PrintcharBip: W("print (char) "); V(1); break;
            case Primitives.PrintnlBip: W("new_line"); break;
            case Primitives.PrintobjBip: W("print (object) "); V(1); break;
            case Primitives.PrintnumberBip: W("print "); V(1); break;
            case Primitives.PrintdwordBip: W("print (address) "); V(1); break;
            case Primitives.PrintstringBip: W("print (string) "); V(1); break;
            case Primitives.BoxBip:
                W("box "); CodeGen.LtMode(gen, CodeGen.BoxLtm);
                V(1); CodeGen.LtMode(gen, CodeGen.RegularLtm); break;
            case Primitives.SpacesBip: W("spaces "); V(1); break;
            case Primitives.FontBip:
                W("if ("); V(1); W(") { font on; } else { font off; }");
                suppressTerminalSemicolon = true;
                break;
            case Primitives.StyleBip:
                {
                    var N = InterTree.FirstChild(P);
                    var pair = ValInstruction.Value(N);
                    var style = InterValuePairs.ToNumber(pair);
                    switch (style)
                    {
                        case 1: W("style bold"); break;
                        case 2: W("style underline"); break;
                        case 3: W("style reverse"); break;
                        default: W("style roman"); break;
                    }
                    break;
                }
            case Primitives.EnableprintingBip:
                W("#ifdef TARGET_GLULX;\n");
                W("@setiosys 2 0; ! Set to use Glk\n");
                W("@push 201;     ! = GG_MAINWIN_ROCK;\n");
                W("@push 3;       ! = wintype_TextBuffer\n");
                W("@push 0;\n");
                W("@push 0;\n");
                W("@push 0;\n");
                W("@glk 35 5 sp;  ! glk_window_open, pushing a window ID\n");
                W("@glk 47 1 0;   ! glk_set_window to that window ID\n");
                W("#endif;\n");
                break;

            // The VM object tree
            case Primitives.MoveBip: W("move "); V(1); W(" to "); V(2); break;
            case Primitives.RemoveBip: W("remove "); V(1); break;
            case Primitives.ChildBip: W("child("); V(1); W(")"); break;
            case Primitives.ChildrenBip: W("children("); V(1); W(")"); break;
            case Primitives.ParentBip: W("parent("); V(1); W(")"); break;
            case Primitives.SiblingBip: W("sibling("); V(1); W(")"); break;
            case Primitives.MetaclassBip: W("metaclass("); V(1); W(")"); break;

            default:
                f.WriteTo(f.StdErr, "Unimplemented primitive is '%S'\n", InterSymbol.Identifier(primName));
                InternalErrorException.Raise("unimplemented prim", "inter/final-module/Chapter 4/Inform 6 Code.w", 297);
                break;
        }
        if (!suppressTerminalSemicolon) W(";\n");
    }

    /// <summary>
    /// The seven primitives which change a storage item given by a reference, the first
    /// child of the primitive node. A property value which cannot be proved to be an
    /// Inform 6 lvalue is altered by a <c>give</c> statement or a call to one of the
    /// <c>_final_*_property</c> functions.
    /// </summary>
    private static void PerformAStore(CodeGeneration gen, InterTreeNode P, uint bip)
    {
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        void W(string format, params ReadOnlySpan<object?> args) => f.WriteTo(OUT, format, args);
        void V(int n) => Vanilla.Node(gen, Child(P, n));

        var storageRef = InterTree.FirstChild(P);
        if (Inode.GetConstructId(storageRef) == InterInstruction.ReferenceIst)
            storageRef = InterTree.FirstChild(storageRef);
        if (ReferenceInstruction.NodeIsRefTo(gen.From, InterTree.FirstChild(P), Primitives.PropertyvalueBip) &&
            PvalCase(storageRef) != I6gCanProveIsObjProperty &&
            PvalCase(storageRef) != I6gCanProveIsPerhapsUnpossessedProperty)
        {
            // Alter a property value
            var VP = InterTree.SecondChild(P);
            var set = 2; // NOT_APPLICABLE
            if (Inode.Is(VP, InterInstruction.ValIst))
            {
                var val = ValInstruction.Value(VP);
                if (InterValuePairs.IsNumber(val))
                {
                    if (InterValuePairs.IsZero(val)) set = 0;
                    else if (InterValuePairs.IsOne(val)) set = 1;
                }
            }

            var c = PvalCase(storageRef);
            if (c == I6gCanProveIsObjAttribute && bip == Primitives.StoreBip && set == 1)
            {
                W("give "); Vanilla.Node(gen, InterTree.SecondChild(storageRef));
                W(" %S", InnerName(gen, InterTree.ThirdChild(storageRef)));
            }
            else if (c == I6gCanProveIsObjAttribute && bip == Primitives.StoreBip && set == 0)
            {
                W("give "); Vanilla.Node(gen, InterTree.SecondChild(storageRef));
                W(" ~%S", InnerName(gen, InterTree.ThirdChild(storageRef)));
            }
            else
            {
                W("(");
                switch (bip)
                {
                    case Primitives.StoreBip: W("_final_store_property"); break;
                    case Primitives.PreincrementBip: W("_final_preinc_property"); break;
                    case Primitives.PostincrementBip: W("_final_postinc_property"); break;
                    case Primitives.PredecrementBip: W("_final_predec_property"); break;
                    case Primitives.PostdecrementBip: W("_final_postdec_property"); break;
                    case Primitives.SetbitBip: W("_final_setbit_property"); break;
                    case Primitives.ClearbitBip: W("_final_clearbit_property"); break;
                }
                W("(");
                Vanilla.Node(gen, InterTree.FirstChild(storageRef));
                W(",");
                Vanilla.Node(gen, InterTree.SecondChild(storageRef));
                W(",");
                Vanilla.Node(gen, InterTree.ThirdChild(storageRef));
                switch (bip)
                {
                    case Primitives.StoreBip: W(", "); V(2); break;
                    case Primitives.SetbitBip: W(", "); V(2); break;
                    case Primitives.ClearbitBip: W(", "); V(2); break;
                }
                W("))");
            }
        }
        else
        {
            // Alter some other storage, which can be treated as an Inform 6 lvalue
            switch (bip)
            {
                case Primitives.PreincrementBip: W("++("); V(1); W(")"); break;
                case Primitives.PostincrementBip: W("("); V(1); W(")++"); break;
                case Primitives.PredecrementBip: W("--("); V(1); W(")"); break;
                case Primitives.PostdecrementBip: W("("); V(1); W(")--"); break;
                case Primitives.StoreBip: W("("); V(1); W(" = "); V(2); W(")"); break;
                case Primitives.SetbitBip: V(1); W(" = "); V(1); W(" | "); V(2); break;
                case Primitives.ClearbitBip: V(1); W(" = "); V(1); W(" &~ ("); V(2); W(")"); break;
            }
        }
    }

    /// <summary>
    /// Compiles a <c>!propertyvalue</c>, whose property may be given as
    /// <c>!alternative</c>s: <c>harmonium has sonorous or muted</c> becomes
    /// <c>((or_tmp_var = harmonium) &amp;&amp; ((or_tmp_var has sonorous) || (or_tmp_var has muted)))</c>.
    /// </summary>
    public static void EvalPropertyList(CodeGeneration gen, InterTreeNode? K, InterTreeNode? X, InterTreeNode? Y,
        int depth)
    {
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        if (Inode.Is(Y, InterInstruction.InvIst))
        {
            if (InvInstruction.Method(Y) == InvInstruction.PrimitiveInvmeth)
            {
                var prim = InvInstruction.Primitive(Y);
                var ybip = Primitives.ToBip(gen.From, prim);
                if (ybip == Primitives.AlternativeBip)
                {
                    if (depth == 0) { f.WriteTo(OUT, "((or_tmp_var = "); Vanilla.Node(gen, X); f.WriteTo(OUT, ") && (("); }
                    EvalPropertyList(gen, K, null, InterTree.FirstChild(Y), depth + 1);
                    f.WriteTo(OUT, ") || (");
                    EvalPropertyList(gen, K, null, InterTree.SecondChild(Y), depth + 1);
                    if (depth == 0) f.WriteTo(OUT, ")))");
                    return;
                }
            }
        }
        switch (PvalCaseInner(K, Y))
        {
            case I6gCanProveIsObjAttribute:
                f.WriteTo(OUT, "(");
                if (X is not null) Vanilla.Node(gen, X); else f.WriteTo(OUT, "or_tmp_var");
                f.WriteTo(OUT, " has %S", InnerName(gen, Y)); f.WriteTo(OUT, ")"); break;
            case I6gCanProveIsObjProperty:
                f.WriteTo(OUT, "(");
                if (X is not null) Vanilla.Node(gen, X); else f.WriteTo(OUT, "or_tmp_var");
                f.WriteTo(OUT, ".%S", InnerName(gen, Y)); f.WriteTo(OUT, ")"); break;
            case I6gCanProveIsPerhapsUnpossessedProperty:
            case I6gCannotProve:
                f.WriteTo(OUT, "_final_propertyvalue(");
                Vanilla.Node(gen, K);
                f.WriteTo(OUT, ", ");
                if (X is not null) Vanilla.Node(gen, X); else f.WriteTo(OUT, "or_tmp_var");
                f.WriteTo(OUT, ", ");
                Vanilla.Node(gen, Y);
                f.WriteTo(OUT, ")"); break;
        }
    }

    /// <summary>The <paramref name="n"/>th child of a node, counting from 1 (upstream's <c>VNODE_nC</c> macros).</summary>
    private static InterTreeNode? Child(InterTreeNode P, int n) => n switch
    {
        1 => InterTree.FirstChild(P),
        2 => InterTree.SecondChild(P),
        3 => InterTree.ThirdChild(P),
        4 => InterTree.FourthChild(P),
        5 => InterTree.FifthChild(P),
        6 => InterTree.SixthChild(P),
        _ => InterTree.SeventhChild(P),
    };

    // ------------------------------------------------------------------------
    // Support code for property accesses

    /// <summary>
    /// The inner name of the property a <c>val</c> node names, or null if the node is
    /// not the name of a property.
    /// </summary>
    public static TextStream? InnerName(CodeGeneration gen, InterTreeNode? propNode)
    {
        InterSymbol? propSymbol = null;
        if (Inode.Is(propNode, InterInstruction.ValIst))
        {
            var val = ValInstruction.Value(propNode);
            if (InterValuePairs.IsSymbolic(val))
                propSymbol = InterValuePairs.ToSymbolAt(val, propNode!);
        }
        if (propSymbol is not null && InterSymbol.GetFlag(propSymbol, InterSymbol.AttributeMarkIsymf))
            return VanillaObjects.InnerPropertyName(gen, propSymbol);
        if (propSymbol is not null && Inode.Is(propSymbol.DefinitionNode, InterInstruction.PropertyIst))
            return VanillaObjects.InnerPropertyName(gen, propSymbol);
        return null;
    }

    /// <summary>
    /// For a <c>!propertyvalue</c> invocation (kind, owner, property), whether it is one
    /// of the easy cases for which more efficient code can be compiled.
    /// </summary>
    public static int PvalCase(InterTreeNode? P)
    {
        while (Inode.Is(P, InterInstruction.ReferenceIst)) P = InterTree.FirstChild(P);
        var propNode = InterTree.ThirdChild(P);
        return PvalCaseInner(InterTree.FirstChild(P), propNode);
    }

    public static int PvalCaseInner(InterTreeNode? kindNode, InterTreeNode? propNode)
    {
        InterSymbol? kindSymbol = null;
        if (Inode.Is(kindNode, InterInstruction.ValIst))
        {
            var val = ValInstruction.Value(kindNode);
            if (InterValuePairs.IsSymbolic(val))
                kindSymbol = InterValuePairs.ToSymbolAt(val, kindNode!);
        }
        if (!Str.Eq(InterSymbol.Trans(kindSymbol), Str.Literal("OBJECT_TY")))
            return I6gCannotProve;

        InterSymbol? propSymbol = null;
        if (Inode.Is(propNode, InterInstruction.ValIst))
        {
            var val = ValInstruction.Value(propNode);
            if (InterValuePairs.IsSymbolic(val))
                propSymbol = InterValuePairs.ToSymbolAt(val, propNode!);
        }
        if (propSymbol is not null && InterSymbol.GetFlag(propSymbol, InterSymbol.AttributeMarkIsymf))
            return I6gCanProveIsObjAttribute;
        if (propSymbol is not null && InterSymbol.GetFlag(propSymbol, InterSymbol.AttributePropertyMarkIsymf))
            return I6gCanProveIsPerhapsUnpossessedProperty;
        if (propSymbol is not null && Inode.Is(propSymbol.DefinitionNode, InterInstruction.PropertyIst))
            return I6gCanProveIsObjProperty;
        return I6gCannotProve;
    }

    // ------------------------------------------------------------------------
    // The final functions

    /// <summary>
    /// Supplies the <c>_final_*</c> functions which the code above calls: they are
    /// genuine Inform 6, not kit code, since they need <c>O.P</c> to mean the
    /// VM-property <c>P</c>.
    /// </summary>
    public static void EndGeneration(CodeGenerator gtr, CodeGeneration gen)
    {
        var f = gen.Module.Foundation;
        var saved = CodeGen.Select(gen, I6Target.FunctionsI7cgs);
        var OUT = CodeGen.Current(gen);
        f.WriteTo(OUT, "#ifdef BASICINFORMKIT;\n");
        f.WriteTo(OUT, "[ _final_propertyvalue K o p t;\n");
        f.WriteTo(OUT, "    if (K == OBJECT_TY) {\n");
        f.WriteTo(OUT, "        if (metaclass(o) == Object) {\n");
        f.WriteTo(OUT, "            t = p-->0; p = p-->1;\n");
        f.WriteTo(OUT, "            if (t == 2) { if (o has p) rtrue; rfalse; }\n");
        f.WriteTo(OUT, "            if (o provides p) return o.p;\n");
        f.WriteTo(OUT, "        }\n");
        f.WriteTo(OUT, "        rfalse;\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "        t = value_property_holders-->K;\n");
        f.WriteTo(OUT, "        return (t.(p-->1))-->(o+COL_HSIZE);\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "#endif;\n");
        f.WriteTo(OUT, "#ifdef BASICINFORMKIT;\n");
        f.WriteTo(OUT, "[ _final_propertyexists K o p holder;\n");
        f.WriteTo(OUT, "if (K == OBJECT_TY) {\n");
        f.WriteTo(OUT, "    if ((o) && (metaclass(o) == Object)) {\n");
        f.WriteTo(OUT, "        if ((p-->0 == 2) || (o provides p-->1)) {\n");
        f.WriteTo(OUT, "            rtrue;\n");
        f.WriteTo(OUT, "        } else {\n");
        f.WriteTo(OUT, "            rfalse;\n");
        f.WriteTo(OUT, "        }\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "        rfalse;\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "} else {\n");
        f.WriteTo(OUT, "    if ((o >= 1) && (o <= value_ranges-->K)) {\n");
        f.WriteTo(OUT, "        holder = value_property_holders-->K;\n");
        f.WriteTo(OUT, "        if ((holder) && (holder provides p-->1)) {\n");
        f.WriteTo(OUT, "            rtrue;\n");
        f.WriteTo(OUT, "        } else {\n");
        f.WriteTo(OUT, "            rfalse;\n");
        f.WriteTo(OUT, "        }\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "        rfalse;\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "}\n");
        f.WriteTo(OUT, "rfalse; ];\n");
        f.WriteTo(OUT, "#endif;\n");
        f.WriteTo(OUT, "#ifdef BASICINFORMKIT;\n");
        f.WriteTo(OUT, "[ _final_propertyarray K o p v t;\n");
        f.WriteTo(OUT, "    if (K ~= OBJECT_TY) return 0;\n");
        f.WriteTo(OUT, "    t = p-->0; p = p-->1;\n");
        f.WriteTo(OUT, "    if (t == 2) return 0;\n");
        f.WriteTo(OUT, "    return o.&p;\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "#endif;\n");
        f.WriteTo(OUT, "#ifdef BASICINFORMKIT;\n");
        f.WriteTo(OUT, "[ _final_propertylength K o p v t;\n");
        f.WriteTo(OUT, "    if (K ~= OBJECT_TY) return 0;\n");
        f.WriteTo(OUT, "    t = p-->0; p = p-->1;\n");
        f.WriteTo(OUT, "    if (t == 2) return 0;\n");
        f.WriteTo(OUT, "    return o.#p;\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "#endif;\n");
        f.WriteTo(OUT, "#ifdef BASICINFORMKIT;\n");
        f.WriteTo(OUT, "[ _final_store_property K o p v t;\n");
        f.WriteTo(OUT, "    if (K == OBJECT_TY) {\n");
        f.WriteTo(OUT, "        if (metaclass(o) == Object) {\n");
        f.WriteTo(OUT, "            t = p-->0; p = p-->1;\n");
        f.WriteTo(OUT, "            if (t == 2) {\n");
        f.WriteTo(OUT, "                if (v) give o p; else give o ~p;\n");
        f.WriteTo(OUT, "            } else if (o provides p) {\n");
        f.WriteTo(OUT, "                o.p = v;\n");
        f.WriteTo(OUT, "            }\n");
        f.WriteTo(OUT, "        }\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "        ((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE) = v;\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "[ _final_preinc_property K o p t;\n");
        f.WriteTo(OUT, "    if (K == OBJECT_TY) {\n");
        f.WriteTo(OUT, "        if (metaclass(o) == Object) {\n");
        f.WriteTo(OUT, "            t = p-->0; p = p-->1;\n");
        f.WriteTo(OUT, "            if (t == 2) {\n");
        f.WriteTo(OUT, "                if (o has p) { give o ~p; rfalse; } give o p; rtrue;\n");
        f.WriteTo(OUT, "            } else if (o provides p) {\n");
        f.WriteTo(OUT, "                return ++(o.p);\n");
        f.WriteTo(OUT, "            }\n");
        f.WriteTo(OUT, "        }\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "       return ++(((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE));\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "    return 0;\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "[ _final_predec_property K o p t;\n");
        f.WriteTo(OUT, "    if (K == OBJECT_TY) {\n");
        f.WriteTo(OUT, "        if (metaclass(o) == Object) {\n");
        f.WriteTo(OUT, "            t = p-->0; p = p-->1;\n");
        f.WriteTo(OUT, "            if (t == 2) {\n");
        f.WriteTo(OUT, "                if (o has p) { give o ~p; rfalse; } give o p; rtrue;\n");
        f.WriteTo(OUT, "            } else if (o provides p) {\n");
        f.WriteTo(OUT, "                return --(o.p);\n");
        f.WriteTo(OUT, "            }\n");
        f.WriteTo(OUT, "        }\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "       return --(((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE));\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "    return 0;\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "[ _final_postinc_property K o p t;\n");
        f.WriteTo(OUT, "    if (K == OBJECT_TY) {\n");
        f.WriteTo(OUT, "        if (metaclass(o) == Object) {\n");
        f.WriteTo(OUT, "            t = p-->0; p = p-->1;\n");
        f.WriteTo(OUT, "            if (t == 2) {\n");
        f.WriteTo(OUT, "                if (o has p) { give o ~p; rtrue; } give o p; rfalse;\n");
        f.WriteTo(OUT, "            } else if (o provides p) {\n");
        f.WriteTo(OUT, "                return (o.p)++;\n");
        f.WriteTo(OUT, "            }\n");
        f.WriteTo(OUT, "        }\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "       return (((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE))++;\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "    return 0;\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "[ _final_postdec_property K o p t;\n");
        f.WriteTo(OUT, "    if (K == OBJECT_TY) {\n");
        f.WriteTo(OUT, "        if (metaclass(o) == Object) {\n");
        f.WriteTo(OUT, "            t = p-->0; p = p-->1;\n");
        f.WriteTo(OUT, "            if (t == 2) {\n");
        f.WriteTo(OUT, "                if (o has p) { give o ~p; rtrue; } give o p; rfalse;\n");
        f.WriteTo(OUT, "            } else if (o provides p) {\n");
        f.WriteTo(OUT, "                return (o.p)--;\n");
        f.WriteTo(OUT, "            }\n");
        f.WriteTo(OUT, "        }\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "       return (((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE))--;\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "    return 0;\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "[ _final_setbit_property K o p v t;\n");
        f.WriteTo(OUT, "    if (K == OBJECT_TY) {\n");
        f.WriteTo(OUT, "        if (metaclass(o) == Object) {\n");
        f.WriteTo(OUT, "            t = p-->0; p = p-->1;\n");
        f.WriteTo(OUT, "            if (t == 2) {\n");
        f.WriteTo(OUT, "                if (v & 1) give o p;\n");
        f.WriteTo(OUT, "            } else if (o provides p) {\n");
        f.WriteTo(OUT, "                o.p = o.p | v;\n");
        f.WriteTo(OUT, "            }\n");
        f.WriteTo(OUT, "        }\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "        ((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE) =\n");
        f.WriteTo(OUT, "            ((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE) | v;\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "[ _final_clearbit_property K o p v t;\n");
        f.WriteTo(OUT, "    if (K == OBJECT_TY) {\n");
        f.WriteTo(OUT, "        if (metaclass(o) == Object) {\n");
        f.WriteTo(OUT, "            t = p-->0; p = p-->1;\n");
        f.WriteTo(OUT, "            if (t == 2) {\n");
        f.WriteTo(OUT, "                if (v & 1) give o ~p;\n");
        f.WriteTo(OUT, "            } else if (o provides p) {\n");
        f.WriteTo(OUT, "                o.p = o.p & ~v;\n");
        f.WriteTo(OUT, "            }\n");
        f.WriteTo(OUT, "        }\n");
        f.WriteTo(OUT, "    } else {\n");
        f.WriteTo(OUT, "        ((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE) =\n");
        f.WriteTo(OUT, "            ((value_property_holders-->K).(p-->1))-->(o+COL_HSIZE) & ~v;\n");
        f.WriteTo(OUT, "    }\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "#endif;\n");
        f.WriteTo(OUT, "#ifdef BASICINFORMKIT;\n");
        f.WriteTo(OUT, "[ _final_message0 o p q x a rv;\n");
        f.WriteTo(OUT, "    if (p-->0 == 2) return 0;\n");
        f.WriteTo(OUT, "    q = p-->1; return o.q();\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "[ _final_message1 o p v1 q x a rv;\n");
        f.WriteTo(OUT, "    if (p-->0 == 2) return 0;\n");
        f.WriteTo(OUT, "    q = p-->1; return o.q(v1);\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "[ _final_message2 o p v1 v2 q x a rv;\n");
        f.WriteTo(OUT, "    if (p-->0 == 2) return 0;\n");
        f.WriteTo(OUT, "    q = p-->1; return o.q(v1, v2);\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "[ _final_message3 o p v1 v2 v3 q x a rv;\n");
        f.WriteTo(OUT, "    if (p-->0 == 2) return 0;\n");
        f.WriteTo(OUT, "    q = p-->1; return o.q(v1, v2, v3);\n");
        f.WriteTo(OUT, "];\n");
        f.WriteTo(OUT, "#endif;\n");
        CodeGen.Deselect(gen, saved);
    }
}
