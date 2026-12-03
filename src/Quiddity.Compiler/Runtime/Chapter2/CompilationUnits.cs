// Ported from Inform 7, runtime module: Chapter 2/Compilation Units.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>compilation_unit</c>.</summary>
public sealed class CompilationUnit : Allocated
{
    public ModuleRequest? ToModule;
    public ParseNode? HeadNode;
    public InterName? ExtensionId;
    public InformExtension? Extension;
}

public static partial class CompilationUnits
{
    public static void Log(CompilerModule cm, CompilationUnit? cu) =>
        throw Seam.NotPorted("CompilationUnits__log");

    public static ModuleRequest? ToModulePackage(CompilerModule cm, CompilationUnit? C) =>
        throw Seam.NotPorted("CompilationUnits__to_module_package");

    public static void Determine(CompilerModule cm) =>
        throw Seam.NotPorted("CompilationUnits__determine");

    public static void LookForCu(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("CompilationUnits__look_for_cu");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("CompilationUnits__compilation_agent");

    public static void CompleteMetadata(CompilerModule cm) =>
        throw Seam.NotPorted("CompilationUnits__complete_metadata");

    public static InterName? ExtensionId(CompilerModule cm, InformExtension? owner) =>
        throw Seam.NotPorted("CompilationUnits__extension_id");

    public static void Join(CompilerModule cm, ParseNode? p, CompilationUnit? C) =>
        throw Seam.NotPorted("CompilationUnits__join");

    public static void AssignToSameUnit(CompilerModule cm, ParseNode? to, ParseNode? from) =>
        throw Seam.NotPorted("CompilationUnits__assign_to_same_unit");

    public static CompilationUnit? Find(CompilerModule cm, ParseNode? from) =>
        throw Seam.NotPorted("CompilationUnits__find");
}
