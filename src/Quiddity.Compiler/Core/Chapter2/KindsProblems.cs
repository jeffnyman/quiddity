// Ported from Inform 7, core module: Chapter 2/Kinds Problems.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public static partial class KindsProblems
{
    public static void KindsProblemHandler(CompilerModule cm, int errNo, ParseNode? pn, TextStream? E, Kind? K1, Kind? K2) =>
        throw Seam.NotPorted("KindsProblems__kinds_problem_handler");
}
