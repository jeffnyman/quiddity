// Ported from Inform 7, imperative module: Chapter 5/Compile Solutions to Equations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public static partial class EquationSolver
{
    public static void SetUsageNotes(CompilerModule cm, Equation? eqn, Wording W) =>
        throw Seam.NotPorted("EquationSolver__set_usage_notes");

    public static void CompileSolution(CompilerModule cm, Wording W, Equation? eqn) =>
        throw Seam.NotPorted("EquationSolver__compile_solution");

    public static void CompileSolutionInner(CompilerModule cm, Wording W, Equation? eqn) =>
        throw Seam.NotPorted("EquationSolver__compile_solution_inner");

    public static void CompileEnode(CompilerModule cm, Equation? eqn, EquationNode? tok) =>
        throw Seam.NotPorted("EquationSolver__compile_enode");

    public static void IssueProblemOnRoot(CompilerModule cm, Equation? eqn, EquationNode? tok) =>
        throw Seam.NotPorted("EquationSolver__issue_problem_on_root");
}
