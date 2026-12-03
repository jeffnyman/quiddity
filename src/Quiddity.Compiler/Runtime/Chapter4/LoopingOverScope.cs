// Ported from Inform 7, runtime module: Chapter 4/Looping Over Scope.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>loop_over_scope</c>.</summary>
public sealed class LoopOverScope : Allocated
{
    public ParseNode? WhatToFind;
    public InterName? LosIname;
}

public static partial class LoopingOverScope
{
    public static LoopOverScope? New(CompilerModule cm, ParseNode? what)
    {
        var los = cm.Foundation.Memory.Create<LoopOverScope>();
        los.WhatToFind = Node.Duplicate(what!);
        if (Specifications.IsDescription(cm, what) != 0)
        {
            los.WhatToFind.Down = Node.Duplicate(los.WhatToFind.Down!);
            Descriptions.ClearCalling(cm, los.WhatToFind);
        }
        los.LosIname = Enclosures.NewIname(cm, RuntimeModule.LoopsOverScopeHap, RuntimeModule.LoopOverScopeFnHl);
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "loop over scope '%W'", Node.GetText(los.WhatToFind));
        Sequence.Queue(cm, CompilationAgent, los, desc);
        return los;
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var los = (LoopOverScope)t!.Data!;
        var KValue = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, los.LosIname);
        var phsf = Frames.CurrentStackFrame(cm);
        var itLv = Frames.EnableIt(cm, phsf, Wordings.EmptyWording, cm.Kinds.KObject);
        var itS = LocalVariables.Declare(cm, itLv);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        CompileConditions.Begin(cm);
        if (los.WhatToFind is not null)
        {
            var lvSp = Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, itLv);
            RTActionPatterns.ValueMatchesSpecification(cm,
                lvSp, 0, los.WhatToFind, cm.Kinds.KObject, 0);
        }
        else
            EmitCode.ValFalse(cm);
        CompileConditions.End(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.LosRvHl));
        EmitCode.ValSymbol(cm, KValue, itS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);
    }
}
