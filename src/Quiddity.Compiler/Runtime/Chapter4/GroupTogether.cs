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
    public static InterName? New(CompilerModule cm, int includeArticles)
    {
        var gtf = cm.Foundation.Memory.Create<GroupTogetherFunction>();
        gtf.PrintingFnIname =
            Enclosures.NewIname(cm, RuntimeModule.GroupsTogetherHap, RuntimeModule.GroupTogetherFnHl);
        gtf.TextValueIname = TextLiterals.SmallBlock(cm, gtf.PrintingFnIname);
        gtf.ArticlesBit = includeArticles;
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "group together '%n'", gtf.PrintingFnIname);
        Sequence.Queue(cm, CompilationAgent, gtf, desc);
        return gtf.TextValueIname;
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var gtf = (GroupTogetherFunction)t!.Data!;
        var KValue = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, gtf.PrintingFnIname);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.InventoryStageHl));
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        Bit(Primitives.SetbitBip, KitHierarchy.EnglishBitHl);
        if (gtf.ArticlesBit == 0)
            Bit(Primitives.SetbitBip, KitHierarchy.NoarticleBitHl);
        Bit(Primitives.ClearbitBip, KitHierarchy.NewlineBitHl);
        Bit(Primitives.ClearbitBip, KitHierarchy.IndentBitHl);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Rfalse(cm);
        ImperativeFunctions.End(cm, save);

        void Bit(uint bip, int hl)
        {
            EmitCode.Inv(cm, bip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.CStyleHl));
            EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, hl));
            EmitCode.Up(cm);
        }
    }
}
