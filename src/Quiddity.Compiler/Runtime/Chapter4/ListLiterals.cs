// Ported from Inform 7, runtime module: Chapter 4/List Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class ListLiterals
{
    public static PackagingState BeginLargeBlock(CompilerModule cm, InterName? iname, Kind? listKind, int noEntries) =>
        throw Seam.NotPorted("ListLiterals__begin_large_block");

    public static void EndLargeBlock(CompilerModule cm, PackagingState save) =>
        throw Seam.NotPorted("ListLiterals__end_large_block");

    public static InterName? SmallBlock(CompilerModule cm, InterName? largeBlock) =>
        throw Seam.NotPorted("ListLiterals__small_block");

    public static void DefaultLargeBlock(CompilerModule cm, InterName? iname, Kind? listKind) =>
        throw Seam.NotPorted("ListLiterals__default_large_block");

    public static InterName? CompileLiteralList(CompilerModule cm, LiteralList? ll) =>
        throw Seam.NotPorted("ListLiterals__compile_literal_list");

    public static InterName? LargeBlockIname(CompilerModule cm, LiteralList? ll) =>
        throw Seam.NotPorted("ListLiterals__large_block_iname");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("ListLiterals__compilation_agent");

    public static int ExtentOfInstanceList(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("ListLiterals__extent_of_instance_list");

    public static InterName? GetInstanceList(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("ListLiterals__get_instance_list");
}
