// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Assembly Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The assembly construct (upstream's <c>AssemblyInstruction::</c>).</summary>
public static class AssemblyInstruction
{
    public const int WhichAssemblyIfld = Inode.DataIfld + 0;

    public const uint AsmArrowAsmmarker = 1;
    public const uint AsmSpAsmmarker = 2;
    public const uint AsmRtrueAsmmarker = 3;
    public const uint AsmRfalseAsmmarker = 4;
    public const uint AsmNegAsmmarker = 5;
    public const uint AsmNegRtrueAsmmarker = 6;
    public const uint AsmNegRfalseAsmmarker = 7;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.AssemblyIst, "assembly");
        InterInstruction.SpecifySyntax(IC, "assembly TOKEN");
        InterInstruction.DataExtentAlways(IC, 1);
        InterInstruction.AllowInDepthRange(IC, 1, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        IC.Read = Read;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, uint which, uint level, InterErrorLocation? eloc)
    {
        var P = Inode.NewWith1DataField(IBM, InterInstruction.AssemblyIst, which, eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        var which = P.W.Instruction[WhichAssemblyIfld];
        if (which == 0 || which > AsmNegRfalseAsmmarker)
            E = Inode.Error(P, "bad assembly marker code", null);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var markerText = ilp.Mr.Exp[0];
        uint which;
        if (Str.Eq(markerText, Str.Literal("store_to"))) which = AsmArrowAsmmarker;
        else if (Str.Eq(markerText, Str.Literal("stack"))) which = AsmSpAsmmarker;
        else if (Str.Eq(markerText, Str.Literal("return_true_if_true"))) which = AsmRtrueAsmmarker;
        else if (Str.Eq(markerText, Str.Literal("return_false_if_true"))) which = AsmRfalseAsmmarker;
        else if (Str.Eq(markerText, Str.Literal("branch_if_false"))) which = AsmNegAsmmarker;
        else if (Str.Eq(markerText, Str.Literal("return_true_if_false"))) which = AsmNegRtrueAsmmarker;
        else if (Str.Eq(markerText, Str.Literal("return_false_if_false"))) which = AsmNegRfalseAsmmarker;
        else
        {
            E = InterErrors.Plain(Str.Literal("unrecognised 'assembly' marker"), eloc);
            return;
        }
        E = New(IBM, which, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        switch (WhichMarker(P))
        {
            case AsmArrowAsmmarker: Writers.WriteLiteral(OUT, "assembly store_to"); break;
            case AsmSpAsmmarker: Writers.WriteLiteral(OUT, "assembly stack"); break;
            case AsmRtrueAsmmarker: Writers.WriteLiteral(OUT, "assembly return_true_if_true"); break;
            case AsmRfalseAsmmarker: Writers.WriteLiteral(OUT, "assembly return_false_if_true"); break;
            case AsmNegAsmmarker: Writers.WriteLiteral(OUT, "assembly branch_if_false"); break;
            case AsmNegRtrueAsmmarker: Writers.WriteLiteral(OUT, "assembly return_true_if_false"); break;
            case AsmNegRfalseAsmmarker: Writers.WriteLiteral(OUT, "assembly return_false_if_false"); break;
        }
    }

    public static uint WhichMarker(InterTreeNode P)
    {
        var which = P.W.Instruction[WhichAssemblyIfld];
        if (which == 0 || which > AsmNegRfalseAsmmarker) InternalErrorException.Raise("bad assembly marker", "inter/bytecode-module/Chapter 5/The Assembly Construct.w", 100);
        return which;
    }
}
