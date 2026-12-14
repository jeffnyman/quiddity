// Ported from Inform 7, runtime module: Chapter 2/Shared Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>The creator functions for sets of shared variables (upstream's <c>RTSharedVariables::</c>).</summary>
public static partial class RTSharedVariables
{
    public static void CompileCreatorFn(CompilerModule cm, SharedVariableSet? set, InterName? iname)
    {
        if (set is null) { InternalErrorException.Raise("no shared variable set", "inform7/runtime-module/Chapter 2/Shared Variables.w", 14); return; }

        var save = ImperativeFunctions.Begin(cm, iname);
        var posS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("pos"));
        var stateS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("state"));
        var KV = cm.Kinds.KValue;

        EmitCode.Inv(cm, Primitives.IfelseBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, stateS);
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        foreach (var shv in set.Variables!)
        {
            var q = Quiddity.Compiler.Assertions.SharedVariables.GetVariable(cm, shv);
            var K = NonlocalVariables.Kind(cm, q);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.Reference(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.LookupBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KitHierarchy.MstackHl));
            EmitCode.ValSymbol(cm, KV, posS);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            if (KindsBehaviour.UsesBlockValues(cm.Kinds, K))
                TheHeap.EmitAllocation(cm, TheHeap.MakeAllocation(cm, K, 1, -1));
            else
                RTVariables.InitialValueAsVal(cm, q);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, Primitives.PostincrementBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, posS);
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        foreach (var shv in set.Variables!)
        {
            var q = Quiddity.Compiler.Assertions.SharedVariables.GetVariable(cm, shv);
            var K = NonlocalVariables.Kind(cm, q);
            if (KindsBehaviour.UsesBlockValues(cm.Kinds, K))
            {
                EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.DestroypvHl));
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.LookupBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KitHierarchy.MstackHl));
                EmitCode.ValSymbol(cm, KV, posS);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            EmitCode.Inv(cm, Primitives.PostincrementBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, posS);
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, (uint)set.Variables.Count);
        EmitCode.Up(cm);

        ImperativeFunctions.End(cm, save);
    }
}
