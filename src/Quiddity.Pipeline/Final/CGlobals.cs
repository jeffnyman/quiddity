// Ported from Inform 7, inter/final-module: Chapter 5/C Global Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>How global variables are compiled to C (upstream's <c>CGlobals::</c>).</summary>
public static class CGlobals
{
    /// <summary>Upstream's <c>C_generation_variables_data</c>.</summary>
    public sealed class Data
    {
        public int NoVariables;
    }

    public static void Initialise(CodeGenerator gtr)
    {
        gtr.DeclareVariables = DeclareVariables;
        gtr.EvaluateVariable = EvaluateVariable;
    }

    public static void InitialiseData(CodeGeneration gen) => CTarget.Data(gen).Vardata.NoVariables = 1;

    public static void Begin(CodeGeneration gen)
    {
    }

    public static void End(CodeGeneration gen)
    {
        var saved = CodeGen.Select(gen, CTarget.CIdsAndMaximaI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define i7_no_variables %d\n", CTarget.Data(gen).Vardata.NoVariables);
        CTarget.W(gen, OUT, "i7word_t i7_initial_variable_values[i7_no_variables];\n");
        CodeGen.Deselect(gen, saved);
    }

    /// <summary>
    /// Variables are stored in an array in the process state, indexed by ID numbers
    /// given as <c>#define</c>s; the ID 0 is used for <c>self</c>.
    /// </summary>
    public static void DeclareVariables(CodeGenerator gtr, CodeGeneration gen, List<InterSymbol> L)
    {
        var saved = CodeGen.Select(gen, CTarget.CGlobalsArrayI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "i7word_t i7_initial_variable_values[i7_no_variables] = {\n");

        // Define the ID for self
        {
            var saved2 = CodeGen.Select(gen, CTarget.CIdsAndMaximaI7cgs);
            var OUT2 = CodeGen.Current(gen);
            CTarget.W(gen, OUT2, "#define ");
            CNamespace.MangleVariable(OUT2, Str.Literal("self"));
            CTarget.W(gen, OUT2, " 0\n");
            CodeGen.Deselect(gen, saved2);
        }
        // Give self its initial value
        {
            var saved2 = CodeGen.Select(gen, CTarget.CGlobalsArrayI7cgs);
            var OUT2 = CodeGen.Current(gen);
            CTarget.W(gen, OUT2, "  0 /* self */\n");
            CodeGen.Deselect(gen, saved2);
        }
        // Make a symbols header constant for self
        DefineHeaderConstantForVariable(gen, Str.Literal("self"), 0);

        var N = 1;
        foreach (var varName in L)
        {
            var identifier = InterSymbol.Trans(varName);
            // Define the ID for the variable
            {
                var saved2 = CodeGen.Select(gen, CTarget.CPredeclarationsI7cgs);
                var OUT2 = CodeGen.Current(gen);
                CTarget.W(gen, OUT2, "#define ");
                CNamespace.MangleVariable(OUT2, identifier);
                CTarget.W(gen, OUT2, " %d\n", N);
                CodeGen.Deselect(gen, saved2);
            }
            // Give the variable its initial value
            {
                var saved2 = CodeGen.Select(gen, CTarget.CGlobalsArrayI7cgs);
                var OUT2 = CodeGen.Current(gen);
                CTarget.W(gen, OUT2, ", ");
                if (varName.DefinitionNode is { } P)
                    CodeGen.Pair(gen, P, VariableInstruction.Value(P));
                else
                    CTarget.W(gen, OUT2, "0");
                CTarget.W(gen, OUT2, " /* %S */\n", identifier);
                CodeGen.Deselect(gen, saved2);
            }
            // Make a symbols header constant for the variable
            {
                var name = Metadata.OptionalTextual(InterPackage.Container(varName.DefinitionNode), Str.Literal("^name"));
                if (name is not null)
                    DefineHeaderConstantForVariable(gen, name, N);
                else
                    DefineHeaderConstantForVariable(gen, identifier, N);
            }
            N++;
        }
        CTarget.Data(gen).Vardata.NoVariables = N;

        CTarget.W(gen, OUT, "};\n");
        CodeGen.Deselect(gen, saved);
    }

    public static void DefineHeaderConstantForVariable(CodeGeneration gen, TextStream? varName, int id)
    {
        var saved = CodeGen.Select(gen, CTarget.CVariableSymbolsI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define %S %d\n", CTarget.SymbolsHeaderIdentifier(gen, "V", varName), id);
        CodeGen.Deselect(gen, saved);
    }

    public static void EvaluateVariable(CodeGenerator gtr, CodeGeneration gen, InterSymbol varName, bool asReference)
    {
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "proc->state.variables[");
        CNamespace.MangleVariable(OUT, InterSymbol.Trans(varName));
        CTarget.W(gen, OUT, "]");
    }
}
