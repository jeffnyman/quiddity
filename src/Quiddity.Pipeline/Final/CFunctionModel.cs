// Ported from Inform 7, inter/final-module: Chapter 5/C Function Model.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>How functions are compiled to C, and called (upstream's <c>CFunctionModel::</c>).</summary>
public static class CFunctionModel
{
    /// <summary>Upstream's <c>MAX_VARARG_COUNT</c>.</summary>
    public const int MaxVarargCount = 128;

    /// <summary>Upstream's <c>C_generation_function_model_data</c>.</summary>
    public sealed class Data
    {
        public bool CompilingFunction;
        public Dict PredeclaredExternalFunctions = null!;
    }

    public static void Initialise(CodeGenerator gtr)
    {
        gtr.PredeclareFunction = PredeclareFunction;
        gtr.DeclareFunction = DeclareFunction;
        gtr.PlaceLabel = PlaceLabel;
        gtr.EvaluateLabel = EvaluateLabel;
        gtr.InvokeFunction = InvokeFunction;
    }

    public static void InitialiseData(CodeGeneration gen)
    {
        var d = CTarget.Data(gen).Fndata;
        d.CompilingFunction = false;
        d.PredeclaredExternalFunctions = Dictionaries.New(1024, true);
    }

    public static void Begin(CodeGeneration gen) => InitialiseData(gen);

    public static void End(CodeGeneration gen)
    {
        WriteGenCall(gen);
        WriteInwardCallingWrappers(gen);
    }

    /// <summary>
    /// Every vanilla function, in creation order (upstream's <c>LOOP_OVER(vf,
    /// vanilla_function)</c>, which includes any made by earlier generations in the run).
    /// </summary>
    private static IEnumerable<VanillaFunction> AllFunctions(CodeGeneration gen) =>
        gen.Module.Foundation.Memory.LoopOver<VanillaFunction>();

    public static void PredeclareFunction(CodeGenerator gtr, CodeGeneration gen, VanillaFunction vf)
    {
        var saved = CodeGen.Select(gen, CTarget.CPredeclarationsI7cgs);
        var OUT = CodeGen.Current(gen);
        CFunctionPrototype(gen, OUT, vf);
        CTarget.W(gen, OUT, ";\n");
        CodeGen.Deselect(gen, saved);
        DeclareFunctionConstant(gen, vf);
    }

    public static void CFunctionIdentifier(CodeGeneration gen, TextStream? OUT, VanillaFunction vf) =>
        CNamespace.MangleWith(null, OUT, vf.Identifier, "fn");

    /// <summary>
    /// The prototype of the "safe" form of a function, whose arguments are the call
    /// parameters, up to the maximum arity.
    /// </summary>
    public static void CFunctionPrototype(CodeGeneration gen, TextStream? OUT, VanillaFunction vf)
    {
        CTarget.W(gen, OUT, "i7word_t ");
        CFunctionIdentifier(gen, OUT, vf);
        CTarget.W(gen, OUT, "(i7process_t *proc");
        var c = 0;
        foreach (var localName in vf.Locals)
        {
            CTarget.W(gen, OUT, ", i7word_t ");
            Generators.Mangle(gen, OUT, localName);
            if (++c == vf.MaxArity) break;
        }
        CTarget.W(gen, OUT, ")");
    }

    /// <summary>A function used as a value is identified by its allocation ID, offset into the functions region.</summary>
    public static void DeclareFunctionConstant(CodeGeneration gen, VanillaFunction vf)
    {
        var saved = CodeGen.Select(gen, CTarget.CFunctionPredeclarationsI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define ");
        CNamespace.Mangle(null, OUT, vf.Identifier);
        CTarget.W(gen, OUT, " (I7VAL_FUNCTIONS_BASE + %d)\n", vf.AllocationId);
        CodeGen.Deselect(gen, saved);
    }

    public static void InvokeFunction(CodeGenerator gtr, CodeGeneration gen, InterTreeNode P, VanillaFunction vf,
        bool voidContext)
    {
        var OUT = CodeGen.Current(gen);
        CFunctionIdentifier(gen, OUT, vf);
        CTarget.W(gen, OUT, "(proc");
        if (vf.TakesVariableArguments)
        {
            // Pass the arguments on the stack, in reverse order, and their number
            var args = new InterTreeNode[MaxVarargCount];
            var c = 0;
            foreach (var F in InterTree.Children(P)) if (c < MaxVarargCount) args[c++] = F;
            CTarget.W(gen, OUT, ", (");
            for (var i = c - 1; i >= 0; i--)
            {
                CTarget.W(gen, OUT, "i7_push(proc, ");
                Vanilla.Node(gen, args[i]);
                CTarget.W(gen, OUT, "), ");
            }
            CTarget.W(gen, OUT, "%d)", c);
            for (var i = 1; i < vf.MaxArity; i++) CTarget.W(gen, OUT, ", 0");
        }
        else
        {
            var c = 0;
            foreach (var F in InterTree.Children(P))
            {
                CTarget.W(gen, OUT, ", "); Vanilla.Node(gen, F);
                c++;
            }
            for (; c < vf.MaxArity; c++) CTarget.W(gen, OUT, ", 0");
        }
        CTarget.W(gen, OUT, ")");
        if (voidContext) CTarget.W(gen, OUT, ";\n");
    }

    /// <summary><c>i7_gen_call</c>, which calls a function given its value as a function ID.</summary>
    public static void WriteGenCall(CodeGeneration gen)
    {
        var saved = CodeGen.Select(gen, CTarget.CFunctionCallersI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "i7word_t i7_gen_call(\n");
        CTarget.W(gen, OUT, "i7process_t *proc, i7word_t id, i7word_t *args, int argc) {\n"); Streams.Indent(OUT);
        CTarget.W(gen, OUT, "i7word_t rv = 0;\n");
        CTarget.W(gen, OUT, "switch (id) {\n"); Streams.Indent(OUT);
        CTarget.W(gen, OUT, "case 0: rv = 0; break;\n");
        foreach (var vf in AllFunctions(gen))
        {
            CTarget.W(gen, OUT, "case ");
            CNamespace.Mangle(null, OUT, vf.Identifier);
            CTarget.W(gen, OUT, ": ");
            if (vf.TakesVariableArguments)
            {
                CTarget.W(gen, OUT, "for (int i=argc-1; i>=0; i--) i7_push(proc, args[i]); ");
                CTarget.W(gen, OUT, "rv = ");
                CFunctionIdentifier(gen, OUT, vf);
                CTarget.W(gen, OUT, "(proc, argc");
                for (var i = 1; i < vf.MaxArity; i++) CTarget.W(gen, OUT, ", 0");
                CTarget.W(gen, OUT, ");\n");
            }
            else
            {
                CTarget.W(gen, OUT, "rv = ");
                CFunctionIdentifier(gen, OUT, vf);
                CTarget.W(gen, OUT, "(proc");
                for (var i = 0; i < vf.MaxArity; i++) CTarget.W(gen, OUT, ", args[%d]", i);
                CTarget.W(gen, OUT, ");");
            }
            CTarget.W(gen, OUT, " break;\n");
        }
        CTarget.W(gen, OUT, "default: printf(\"function %%d not found\\n\", id); i7_fatal_exit(proc); break;\n");
        Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
        CTarget.W(gen, OUT, "return rv;\n");
        Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
        CodeGen.Deselect(gen, saved);
    }

    public static void UnsafeCFunctionIdentifier(CodeGeneration gen, TextStream? OUT, VanillaFunction vf) =>
        CNamespace.MangleWith(null, OUT, vf.Identifier, "ifn");

    /// <summary>The prototype of the "unsafe" form of a function, which takes all its locals.</summary>
    public static void UnsafeCFunctionPrototype(CodeGeneration gen, TextStream? OUT, VanillaFunction vf)
    {
        CTarget.W(gen, OUT, "i7word_t ");
        UnsafeCFunctionIdentifier(gen, OUT, vf);
        CTarget.W(gen, OUT, "(i7process_t *proc");
        foreach (var localName in vf.Locals)
        {
            CTarget.W(gen, OUT, ", i7word_t ");
            Generators.Mangle(gen, OUT, localName);
        }
        CTarget.W(gen, OUT, ")");
    }

    public static void DeclareFunction(CodeGenerator gtr, CodeGeneration gen, VanillaFunction vf)
    {
        var fnName = vf.Identifier;
        var saved = CodeGen.Select(gen, CTarget.CFunctionDeclarationsI7cgs);
        var OUT = CodeGen.Current(gen);
        // Compile the inner function
        {
            if (vf.TakesVariableArguments) CFunctionPrototype(gen, OUT, vf);
            else UnsafeCFunctionPrototype(gen, OUT, vf);
            CTarget.W(gen, OUT, " {\n");
            CTarget.W(gen, OUT, "i7_debug_stack(\"%S\");\n", fnName);
            if (Str.Eq(fnName, Str.Literal("DebugAction")))
            {
                CTarget.W(gen, OUT, "switch (i7_mgl_local_a) {\n");
                foreach (var aname in gen.Actions)
                {
                    CTarget.W(gen, OUT, "case i7_ss_%S", aname);
                    CTarget.W(gen, OUT, ": printf(\"%S\"); return 1;\n", aname);
                }
                CTarget.W(gen, OUT, "}\n");
            }
            CTarget.Data(gen).Fndata.CompilingFunction = true;
            Vanilla.Node(gen, vf.FunctionBody);
            CTarget.Data(gen).Fndata.CompilingFunction = false;
            CTarget.W(gen, OUT, "return 1;\n");
            CTarget.W(gen, OUT, "\n}\n\n");
        }
        if (!vf.TakesVariableArguments)
        {
            // Compile the outer function, which preserves the stack pointer
            CFunctionPrototype(gen, OUT, vf);
            CTarget.W(gen, OUT, " {\n");
            CTarget.W(gen, OUT, "int ssp = proc->state.stack_pointer;\n");
            CTarget.W(gen, OUT, "i7word_t rv = ");
            UnsafeCFunctionIdentifier(gen, OUT, vf);
            CTarget.W(gen, OUT, "(proc");
            var c = 0;
            foreach (var localName in vf.Locals)
            {
                CTarget.W(gen, OUT, ", ");
                if (++c <= vf.MaxArity)
                    Generators.Mangle(gen, OUT, localName);
                else
                    CTarget.W(gen, OUT, "0");
            }
            CTarget.W(gen, OUT, ");\n");
            CTarget.W(gen, OUT, "proc->state.stack_pointer = ssp;\n");
            CTarget.W(gen, OUT, "return rv;\n");
            CTarget.W(gen, OUT, "\n}\n\n");
        }
        CodeGen.Deselect(gen, saved);
    }

    public static bool InsideFunction(CodeGeneration gen) => CTarget.Data(gen).Fndata.CompilingFunction;

    /// <summary>Labels lose their dots, so that <c>.Next</c> becomes <c>Next</c>.</summary>
    public static void PlaceLabel(CodeGenerator gtr, CodeGeneration gen, TextStream? labelName)
    {
        var OUT = CodeGen.Current(gen);
        for (var i = 0; i < Str.Len(labelName); i++)
        {
            var c = Str.GetAt(labelName, i);
            if (c != '.') Streams.PutC(c, OUT);
        }
        CTarget.W(gen, OUT, ": ;\n");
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

    /// <summary>
    /// Predeclares an external C function named by <c>!externalcall</c>, whose name
    /// follows a 10-character prefix, the first time it is used.
    /// </summary>
    public static TextStream EnsureExternalFunctionPredeclared(CodeGeneration gen, TextStream? externalIdentifier)
    {
        var D = CTarget.Data(gen).Fndata.PredeclaredExternalFunctions;
        var key = Str.New();
        for (var i = 10; i < Str.Len(externalIdentifier); i++)
            Streams.PutC(Str.GetAt(externalIdentifier, i), key);
        var dv = Dictionaries.GetText(D, key);
        if (dv is null)
        {
            Dictionaries.CreateText(D, key);
            var saved = CodeGen.Select(gen, CTarget.CPredeclarationsI7cgs);
            var OUT = CodeGen.Current(gen);
            CTarget.W(gen, OUT, "i7word_t %S(i7process_t *proc, i7word_t arg);\n", key);
            CodeGen.Deselect(gen, saved);
        }
        return key;
    }

    public static void InwardCFunctionIdentifier(CodeGeneration gen, TextStream? OUT, VanillaFunction vf) =>
        CNamespace.MangleWith(null, OUT, vf.Identifier, "xfn");

    public static void InwardCFunctionPrototype(CodeGeneration gen, TextStream? OUT, VanillaFunction vf)
    {
        CTarget.W(gen, OUT, "i7word_t ");
        InwardCFunctionIdentifier(gen, OUT, vf);
        CTarget.W(gen, OUT, "(i7process_t *proc");
        for (var i = 0; i < vf.FormalArity; i++) CTarget.W(gen, OUT, ", i7word_t p%d", i);
        CTarget.W(gen, OUT, ")");
    }

    /// <summary>
    /// Wrappers through which external C code can call functions, with symbols header
    /// constants naming them by their phrase syntax.
    /// </summary>
    public static void WriteInwardCallingWrappers(CodeGeneration gen)
    {
        foreach (var vf in AllFunctions(gen))
        {
            {
                var saved = CodeGen.Select(gen, CTarget.CFunctionCallersI7cgs);
                var OUT = CodeGen.Current(gen);
                InwardCFunctionPrototype(gen, OUT, vf); CTarget.W(gen, OUT, " {\n"); Streams.Indent(OUT);
                CTarget.W(gen, OUT, "return ");
                CFunctionIdentifier(gen, OUT, vf);
                CTarget.W(gen, OUT, "(proc");
                for (var i = 0; i < vf.MaxArity; i++)
                {
                    CTarget.W(gen, OUT, ", ");
                    if (i < vf.FormalArity) CTarget.W(gen, OUT, "p%d", i); else CTarget.W(gen, OUT, "0");
                }
                CTarget.W(gen, OUT, ");\n");
                Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
                CodeGen.Deselect(gen, saved);
            }
            {
                var synopsis = Str.New();
                VanillaFunctions.SyntaxSynopsis(synopsis, vf);
                var val = Str.New();
                InwardCFunctionIdentifier(gen, val, vf);
                var saved = CodeGen.Select(gen, CTarget.CFunctionSymbolsI7cgs);
                var OUT = CodeGen.Current(gen);
                CTarget.W(gen, OUT, "#define %S %S\n", CTarget.SymbolsHeaderIdentifier(gen, "F", synopsis), val);
                CodeGen.Deselect(gen, saved);
            }
            {
                var saved = CodeGen.Select(gen, CTarget.CFunctionSymbolsI7cgs);
                var OUT = CodeGen.Current(gen);
                InwardCFunctionPrototype(gen, OUT, vf); CTarget.W(gen, OUT, ";\n");
                CodeGen.Deselect(gen, saved);
            }
        }
    }

    public static int InvokePrimitive(CodeGeneration gen, uint bip, InterTreeNode P)
    {
        var OUT = CodeGen.Current(gen);
        switch (bip)
        {
            case Primitives.Indirect0Bip:
            case Primitives.Indirect0vBip:
                Call(gen, OUT, P, "i7_call_0", 1); break;
            case Primitives.Indirect1Bip:
            case Primitives.Indirect1vBip:
                Call(gen, OUT, P, "i7_call_1", 2); break;
            case Primitives.Indirect2Bip:
            case Primitives.Indirect2vBip:
                Call(gen, OUT, P, "i7_call_2", 3); break;
            case Primitives.Indirect3Bip:
            case Primitives.Indirect3vBip:
                Call(gen, OUT, P, "i7_call_3", 4); break;
            case Primitives.Indirect4Bip:
            case Primitives.Indirect4vBip:
                Call(gen, OUT, P, "i7_call_4", 5); break;
            case Primitives.Indirect5Bip:
            case Primitives.Indirect5vBip:
                Call(gen, OUT, P, "i7_call_5", 6); break;
            case Primitives.Indirect6Bip:
            case Primitives.Indirect6vBip:
                Call(gen, OUT, P, "i7_call_6", 7); break;
            case Primitives.Message0Bip: Call(gen, OUT, P, "i7_mcall_0", 2); break;
            case Primitives.Message1Bip: Call(gen, OUT, P, "i7_mcall_1", 3); break;
            case Primitives.Message2Bip: Call(gen, OUT, P, "i7_mcall_2", 4); break;
            case Primitives.Message3Bip: Call(gen, OUT, P, "i7_mcall_3", 5); break;
            case Primitives.ExternalcallBip:
                {
                    var N = InterTree.FirstChild(P);
                    if (Inode.Is(N, InterInstruction.ValIst))
                    {
                        var val = ValInstruction.Value(N);
                        if (InterValuePairs.IsText(val))
                        {
                            var text = InterValuePairs.ToText(gen.From, val);
                            CTarget.W(gen, OUT, "%S(proc, ", EnsureExternalFunctionPredeclared(gen, text));
                            CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")");
                        }
                        else
                        {
                            InternalErrorException.Raise("unimplemented form of !externalcall", "inter/final-module/Chapter 5/C Function Model.w", 584);
                        }
                    }
                    else
                    {
                        InternalErrorException.Raise("unimplemented form of !externalcall", "inter/final-module/Chapter 5/C Function Model.w", 587);
                    }
                    break;
                }
            default:
                return CProgramControl.NotApplicable;
        }
        return 0;
    }

    /// <summary>Writes <c>fn(proc, c1, ..., cN)</c> for the first <paramref name="n"/> children.</summary>
    private static void Call(CodeGeneration gen, TextStream? OUT, InterTreeNode P, string fn, int n)
    {
        CTarget.W(gen, OUT, "%s(proc, ", fn);
        for (var i = 1; i <= n; i++)
        {
            if (i > 1) CTarget.W(gen, OUT, ", ");
            CTarget.VNode(gen, P, i);
        }
        CTarget.W(gen, OUT, ")");
    }
}
