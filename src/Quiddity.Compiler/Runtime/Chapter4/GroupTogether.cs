// Ported from Inform 7, runtime module: Chapter 4/Group Together.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>group_together_function</c>.</summary>
public sealed class GroupTogetherFunction : Allocated
{
    public InterName? TextValueIname;
    public InterName? PrintingFnIname;
    public int ArticlesBit;
}

public static partial class GroupTogether
{
    public static InterName? New(CompilerModule cm, int includeArticles) =>
        throw Seam.NotPorted("GroupTogether__new");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("GroupTogether__compilation_agent");
}
