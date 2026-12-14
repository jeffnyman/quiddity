// Ported from Inform 7, inter/pipeline-module: Chapter 4/Detect Indirect Calls Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// The <c>detect-indirect-calls</c> stage, which turns invocations of symbols that
/// turn out to be variables into indirect calls (upstream's <c>DetectIndirectCallsStage::</c>).
/// </summary>
public static class DetectIndirectCallsStage
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "detect-indirect-calls", Run, ParsingPipelines.NoStageArg, false);
    }

    public static bool Run(PipelineStep step)
    {
        InterTree.Traverse(step.Ephemera.Tree!, Visitor, step, null, (int)InterInstruction.PackageIst);
        return true;
    }

    private static void Visitor(InterTree I, InterTreeNode P, object? state)
    {
        var step = (PipelineStep)state!;
        var pack = PackageInstruction.AtThisHead(P);
        if (InterPackage.IsAFunctionBody(pack))
        {
            var D = InterPackage.Head(pack);
            TraverseCodeTree(D!, step);
        }
    }

    private static void TraverseCodeTree(InterTreeNode P, PipelineStep step)
    {
        foreach (var F in InterTree.ChildrenProtected(P))
            TraverseCodeTree(F, step);
        foreach (var F in InterTree.ChildrenProtected(P))
        {
            if (Inode.Is(F, InterInstruction.InvIst) && InvInstruction.Method(F) == InvInstruction.FunctionInvmeth)
            {
                var var = InvInstruction.Function(F);
                if (var is null) InternalErrorException.Raise("bad invocation", "inter/pipeline-module/Chapter 4/Detect Indirect Calls Stage.w", 67);
                var D = var!.DefinitionNode;
                if (Inode.Is(D, InterInstruction.VariableIst))
                {
                    // This is an invocation of a variable not a function
                    var I = F.Tree;
                    // Change to be an invocation of a primitive
                    var arity = 0;
                    foreach (var _ in InterTree.Children(F)) arity++;
                    var prim = Primitives.BipForIndirectCallReturningValue(arity);
                    var primS = Primitives.FromBip(I, prim);
                    InvInstruction.WritePrimitive(I, F, primS);
                    // Insert the variable as the new first argument
                    var IBM = InterBookmark.FirstChildOf(F);
                    var val = InterValuePairs.Symbolic(IBM, var);
                    ValInstruction.New(IBM, InterTypes.Unchecked(), Inode.GetLevel(F) + 1, val, null);
                }
            }
        }
    }
}
