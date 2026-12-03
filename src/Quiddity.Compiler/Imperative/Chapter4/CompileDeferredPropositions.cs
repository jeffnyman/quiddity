// Ported from Inform 7, imperative module: Chapter 4/Compile Deferred Propositions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>r_stack_data</c>.</summary>
public sealed class RStackData
{
    public int Reason;
    public int Parity;
}

/// <summary>Upstream's <c>q_stack_data</c>.</summary>
public sealed class QStackData
{
    public Quantifier? Quant;
    public int Parameter;
    public int CStackLevel;
    public int LStackLevel;
    public int Existential;
}

/// <summary>Upstream's <c>c_stack_data</c>.</summary>
public sealed class CStackData
{
    public PcalcTerm Term;
    public int StashIndex;
}

/// <summary>Upstream's <c>l_stack_data</c>.</summary>
public sealed class LStackData
{
    public int Level;
}

public sealed partial class ImperativeModule
{
    public const int MaxQcVariables = 100; // MAX_QC_VARIABLES
    public const int RStackCapacity = 27; // R_STACK_CAPACITY
    public const int QStackCapacity = 27; // Q_STACK_CAPACITY
    public const int CStackCapacity = 27; // C_STACK_CAPACITY
    public const int LStackCapacity = 27; // L_STACK_CAPACITY
    public const int FilterDefer = 10000; // FILTER_DEFER

    public I6Schema? LoopSchema; // loop_schema
}

public static partial class DeferredPropositions
{
    public static void CompileCommentAboutDeferralReason(CompilerModule cm, int reason) =>
        throw Seam.NotPorted("DeferredPropositions__compile_comment_about_deferral_reason");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("DeferredPropositions__compilation_agent");

    public static void Compile(CompilerModule cm, PcalcPropDeferral? pdef) =>
        throw Seam.NotPorted("DeferredPropositions__compile");

    public static PcalcProp? CompileLoopHeader(CompilerModule cm, int var, LocalVariable? indexVar, PcalcProp? proposition, int avoidParentOptimisation, int grouped, PcalcPropDeferral? pdef, ref Kind? domainK) =>
        throw Seam.NotPorted("DeferredPropositions__compile_loop_header");
}
