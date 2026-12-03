// Ported from Inform 7, imperative module: Chapter 2/Compile Conditions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int MaxCallingsInMatch = 128; // MAX_CALLINGS_IN_MATCH

    public int CurrentSessionNumber = -1; // current_session_number
    public int CallingsInConditionSp; // callings_in_condition_sp
    public int[] CallingsSessionNumber = new int[128]; // callings_session_number
    public LocalVariable?[] CallingsInCondition = new LocalVariable?[128]; // callings_in_condition
}

public static partial class CompileConditions
{
    public static void Compile(CompilerModule cm, ValueHolster? VH, ParseNode? cond) =>
        throw Seam.NotPorted("CompileConditions__compile");

    public static void Begin(CompilerModule cm) =>
        throw Seam.NotPorted("CompileConditions__begin");

    public static void AddCalling(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("CompileConditions__add_calling");

    public static void End(CompilerModule cm) =>
        throw Seam.NotPorted("CompileConditions__end");
}
