// Ported from Inform 7, imperative module: Chapter 3/Functions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>function_under_compilation</c>.</summary>
public sealed class FunctionUnderCompilation
{
    public IdBody? FromIdb;
    public StackFrame? FunctionStackFrame;
    public int CurrentlyCompilingNnp;
    public InterPackage? IntoPackage;
    public InterName? CurrentlyCompilingIname;
    public List<LabelNamespace>? LabelNamespaces;
}

public sealed partial class ImperativeModule
{
    public int FunctionCompilationIsHappeningNow; // function_compilation_is_happening_now
    public FunctionUnderCompilation CurrentFunction = new(); // current_function
}

public static partial class ImperativeFunctions
{
    public static PackagingState Begin(CompilerModule cm, InterName? iname) =>
        throw Seam.NotPorted("Functions__begin");

    public static PackagingState BeginFramed(CompilerModule cm, InterName? iname, StackFrame? frame) =>
        throw Seam.NotPorted("Functions__begin_framed");

    public static int AFunctionIsBeingCompiled(CompilerModule cm) =>
        throw Seam.NotPorted("Functions__a_function_is_being_compiled");

    public static IdBody? DefnBeingCompiled(CompilerModule cm) =>
        throw Seam.NotPorted("Functions__defn_being_compiled");

    public static ParseNode? LineBeingCompiled(CompilerModule cm) =>
        throw Seam.NotPorted("Functions__line_being_compiled");

    public static InterPackage? PackageBeingCompiled(CompilerModule cm) =>
        throw Seam.NotPorted("Functions__package_being_compiled");

    public static List<object>? CurrentLabelNamespaces(CompilerModule cm) =>
        throw Seam.NotPorted("Functions__current_label_namespaces");

    public static PackagingState BeginFromIdb(CompilerModule cm, InterName? iname, StackFrame? frame, IdBody? idb) =>
        throw Seam.NotPorted("Functions__begin_from_idb");

    public static void End(CompilerModule cm, PackagingState save) =>
        throw Seam.NotPorted("Functions__end");

    public static InterName? FunctionKernel(CompilerModule cm, InterTree? I, InterName? publicName) =>
        throw Seam.NotPorted("Functions__function_kernel");
}
