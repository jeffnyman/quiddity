// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Ref Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The ref construct (upstream's <c>RefInstruction::</c>).</summary>
public static class RefInstruction
{
    public const int TypeRefIfld = Inode.DataIfld + 0;
    public const int Val1RefIfld = Inode.DataIfld + 1;
    public const int Val2RefIfld = Inode.DataIfld + 2;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.RefIst, "ref");
        InterInstruction.SpecifySyntax(IC, "ref TOKENS");
        InterInstruction.DataExtentAlways(IC, 3);
        InterInstruction.AllowInDepthRange(IC, 1, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        IC.Read = Read;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterType refType, int level, InterPair val,
        InterErrorLocation? eloc)
    {
        var P = Inode.NewWith3DataFields(IBM, InterInstruction.RefIst,
            InterTypes.ToTidAt(IBM, refType),
            InterValuePairs.ToWord1(val),
            InterValuePairs.ToWord2(val),
            eloc, unchecked((uint)level));
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.TidField(owner, P, TypeRefIfld);
        if (E is not null) return;
        var type = InterTypes.FromTidInField(P, TypeRefIfld);
        E = VerifyingInter.DataPairFields(owner, P, Val1RefIfld, type);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        TextStream? typeText = null, valueText = ilp.Mr.Exp[0];
        var mr = new MatchResults();
        if (Regexp.Match(mr, valueText, "%((%c+)%) (%c+)"))
        {
            typeText = mr.Exp[0];
            valueText = mr.Exp[1];
        }
        var val = InterValuePairs.Undef();
        var refType = InterTypes.ParseSimple(InterBookmark.Scope(IBM), eloc, typeText, out E);
        if (E is null) E = TextualInter.ParsePair(ilp.Line, eloc, IBM, refType, valueText!, out val);
        mr.DisposeOf();
        if (E is not null) return;

        E = New(IBM, refType, ilp.IndentLevel, val, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        Writers.WriteLiteral(OUT, "ref ");
        TextualInter.WriteOptionalTypeMarker(OUT, P, TypeRefIfld);
        TextualInter.WritePair(OUT, P, Value(P));
    }

    public static InterPair Value(InterTreeNode? P)
    {
        if (P is null) return InterValuePairs.Undef();
        if (Inode.Isnt(P, InterInstruction.RefIst)) return InterValuePairs.Undef();
        return InterValuePairs.Get(P, Val1RefIfld);
    }
}
