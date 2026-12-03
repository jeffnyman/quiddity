// Ported from Inform 7, core module: Chapter 2/Calculus Problems.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public static partial class CalculusProblems
{
    public static void IssueProblem(CompilerModule cm, int errNo, ParseNode? spec, Wording W, Kind? K1, Kind? K2, BinaryPredicate? bp, TcProblemKit? tck) =>
        throw Seam.NotPorted("CalculusProblems__issue_problem");
}
