// Ported from Inform 7, runtime module: Chapter 4/Box Quotations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>box_quotation</c>.</summary>
public sealed class BoxQuotation : Allocated
{
    public InterName? FunctionIname;
    public InterName? SeenFlagIname;
    public TextStream? Content;
    public int FunctionCompiled;
}

public static partial class BoxQuotations
{
    public static void New(CompilerModule cm, ValueHolster? VH, Wording W) =>
        throw Seam.NotPorted("BoxQuotations__new");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("BoxQuotations__compilation_agent");
}
