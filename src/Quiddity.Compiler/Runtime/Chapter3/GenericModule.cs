// Ported from Inform 7, runtime module: Chapter 3/Generic Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>The generic module of the Inter hierarchy (upstream's <c>GenericModule::</c>).</summary>
public static partial class GenericModule
{
    public static void Compile(CompilerModule cm)
    {
        var VM = Task.Vm(cm);
        if (VM is null) InternalErrorException.Raise("target VM not set yet", "inform7/runtime-module/Chapter 3/Generic Module.w", 8);
        LargeScale.MakeArchitecturalDefinitions(Emit.Tree(cm), TargetVMs.GetArchitecture(VM));
        RTVerbs.CompileGenericConstants(cm);
        RTCommandGrammars.CompileGenericConstants(cm);
        RTPlayer.CompileGenericConstants(cm);
        RTRelations.CompileGenericConstants(cm);
    }
}
