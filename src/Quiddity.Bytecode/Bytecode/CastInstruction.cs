// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Cast Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The cast construct (upstream's <c>CastInstruction::</c>).</summary>
public static class CastInstruction
{
    public const int ToKindCastIfld = Inode.DataIfld + 0;
    public const int FromKindCastIfld = Inode.DataIfld + 1;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.CastIst, "cast");
        InterInstruction.SpecifySyntax(IC, "cast IDENTIFIER <- IDENTIFIER");
        InterInstruction.DataExtentAlways(IC, 2);
        InterInstruction.AllowInDepthRange(IC, 1, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        InterInstruction.Permit(IC, InterInstruction.CanHaveChildrenIcup);
        IC.Read = Read;
        IC.Verify = Verify;
        IC.Write = Write;
        IC.VerifyChildren = VerifyChildren;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterType fromType, InterType toType, uint level,
        InterErrorLocation? eloc)
    {
        var P = Inode.NewWith2DataFields(IBM, InterInstruction.CastIst,
            InterTypes.ToTidAt(IBM, toType),
            InterTypes.ToTidAt(IBM, fromType),
            eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.TidField(owner, P, ToKindCastIfld);
        if (E is not null) return;
        E = VerifyingInter.TidField(owner, P, FromKindCastIfld);
    }

    private static void VerifyChildren(InterConstruct IC, InterTreeNode P, ref InterErrorMessage? E)
    {
        var arityAsInvoked = 0;
        foreach (var C in InterTree.Children(P))
        {
            arityAsInvoked++;
            if (C.W.Instruction[0] != InterInstruction.InvIst &&
                C.W.Instruction[0] != InterInstruction.ValIst &&
                C.W.Instruction[0] != InterInstruction.EvaluationIst &&
                C.W.Instruction[0] != InterInstruction.CastIst)
            {
                E = Inode.Error(P, "only a value can be under a cast", null);
                return;
            }
        }
        if (arityAsInvoked != 1)
            E = Inode.Error(P, "a cast should have exactly one child", null);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var toText = ilp.Mr.Exp[0];
        var fromText = ilp.Mr.Exp[1];

        var T = InterBookmark.Scope(IBM);
        var fromType = InterTypes.ParseSimple(T, eloc, fromText, out E);
        if (E is not null) return;
        var toType = InterTypes.ParseSimple(T, eloc, toText, out E);
        if (E is not null) return;

        E = New(IBM, fromType, toType, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        Writers.WriteLiteral(OUT, "cast ");
        TextualInter.WriteCompulsoryTypeMarker(OUT, P, ToKindCastIfld);
        Writers.WriteLiteral(OUT, " <- ");
        TextualInter.WriteCompulsoryTypeMarker(OUT, P, FromKindCastIfld);
    }
}
