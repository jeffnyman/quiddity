// Ported from Inform 7, inter/final-module: Chapter 4/Inform 6 Global Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>
/// Declaring global variables, as a mixture of I6 <c>Global</c>s and array entries
/// (upstream's <c>I6TargetVariables::</c>).
/// </summary>
public static class I6TargetVariables
{
    public static void CreateGenerator(CodeGenerator gtr)
    {
        gtr.DeclareVariables = DeclareVariables;
        gtr.EvaluateVariable = EvaluateVariable;
    }

    /// <summary>
    /// The Z-machine allows at most 240 globals, so variables from kits become
    /// <c>Global</c>s (for speed) and all others become entries in the array
    /// <c>Global_Vars</c>.
    /// </summary>
    public static void DeclareVariables(CodeGenerator gtr, CodeGeneration gen, List<InterSymbol> L)
    {
        var f = gen.Module.Foundation;
        var k = 1;
        foreach (var varName in L)
        {
            var P = varName.DefinitionNode;
            var val = VariableInstruction.Value(P);
            if (!SymbolAnnotation.GetB(varName, SymbolAnnotation.AssimilatedIann))
            {
                if (k == 1)
                {
                    // Begin the array
                    var saved0 = CodeGen.Select(gen, I6Target.GlobalVariablesArrayI7cgs);
                    f.WriteTo(CodeGen.Current(gen), "Array Global_Vars --> 0\n");
                    CodeGen.Deselect(gen, saved0);
                }
                // Variables created by Inform 7 source text all go into the array
                SymbolAnnotation.SetI(varName, SymbolAnnotation.I6GlobalOffsetIann, (uint)k);
                var saved = CodeGen.Select(gen, I6Target.GlobalVariablesArrayI7cgs);
                var OUT = CodeGen.Current(gen);
                f.WriteTo(OUT, "  (");
                CodeGen.Pair(gen, P, val);
                f.WriteTo(OUT, ") ! -->%d = %S (%S)\n", k,
                    InterSymbol.Trans(varName), InterSymbol.Identifier(varName));
                CodeGen.Deselect(gen, saved);
                k++;
            }
            else
            {
                // Variables created by kits all become Globals in I6
                var saved = CodeGen.Select(gen, I6Target.GlobalVariablesI7cgs);
                var OUT = CodeGen.Current(gen);
                f.WriteTo(OUT, "Global %S = ", InterSymbol.Trans(varName));
                CodeGen.Pair(gen, P, val);
                f.WriteTo(OUT, ";\n");
                CodeGen.Deselect(gen, saved);
            }
        }
        if (k > 1)
        {
            // End the array
            var saved = CodeGen.Select(gen, I6Target.GlobalVariablesArrayI7cgs);
            f.WriteTo(CodeGen.Current(gen), ";\n");
            CodeGen.Deselect(gen, saved);
        }
    }

    /// <summary>Compiles an lvalue (if <paramref name="asReference"/>) or rvalue for a variable.</summary>
    public static void EvaluateVariable(CodeGenerator gtr, CodeGeneration gen, InterSymbol varName, bool asReference)
    {
        var OUT = CodeGen.Current(gen);
        var k = SymbolAnnotation.GetI(varName, SymbolAnnotation.I6GlobalOffsetIann);
        if (k > 0) gen.Module.Foundation.WriteTo(OUT, "(Global_Vars-->%d)", k);
        else gen.Module.Foundation.WriteTo(OUT, "%S", InterSymbol.Trans(varName));
    }
}
