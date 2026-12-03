// Ported from Inform 7, runtime module: Chapter 7/Kind GPRs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class KindGPRs
{
    public static void Number(CompilerModule cm) =>
        throw Seam.NotPorted("KindGPRs__number");

    public static void Time(CompilerModule cm) =>
        throw Seam.NotPorted("KindGPRs__time");

    public static void TruthState(CompilerModule cm) =>
        throw Seam.NotPorted("KindGPRs__truth_state");

    public static void QuasinumericalAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("KindGPRs__quasinumerical_agent");

    public static void EnumerationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("KindGPRs__enumeration_agent");
}
