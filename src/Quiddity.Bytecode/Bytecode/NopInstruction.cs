// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Nop Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The nop construct (upstream's <c>NopInstruction::</c>).</summary>
public static class NopInstruction
{
    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.NopIst, "nop");
        InterInstruction.DataExtentAlways(IC, 0);
        InterInstruction.AllowInDepthRange(IC, 0, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.OutsideOfPackagesIcup);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, uint level, InterErrorLocation? eloc)
    {
        var P = Inode.NewWith0DataFields(IBM, InterInstruction.NopIst, eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P) => Writers.WriteLiteral(OUT, "nop");
}
