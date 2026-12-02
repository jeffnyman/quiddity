// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Val Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The val construct (upstream's <c>ValInstruction::</c>).</summary>
public static class ValInstruction
{
    public const int TypeValIfld = Inode.DataIfld + 0;
    public const int Val1ValIfld = Inode.DataIfld + 1;
    public const int Val2ValIfld = Inode.DataIfld + 2;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.ValIst, "val");
        InterInstruction.SpecifySyntax(IC, "val TOKENS");
        InterInstruction.DataExtentAlways(IC, 3);
        InterInstruction.AllowInDepthRange(IC, 1, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterType valType, int level, InterPair val,
        InterErrorLocation? eloc)
    {
        var P = Inode.NewWith3DataFields(IBM, InterInstruction.ValIst,
            InterTypes.ToTidAt(IBM, valType),
            InterValuePairs.ToWord1(val),
            InterValuePairs.ToWord2(val),
            eloc, unchecked((uint)level));
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E) =>
        InterValuePairs.Set(P, Val1ValIfld,
            InterValuePairs.Transpose(InterValuePairs.Get(P, Val1ValIfld), grid, gridExtent, ref E));

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.TidField(owner, P, TypeValIfld);
        if (E is not null) return;
        var type = InterTypes.FromTidInField(P, TypeValIfld);
        E = VerifyingInter.DataPairFields(owner, P, Val1ValIfld, type);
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
        var valType = InterTypes.ParseSimple(InterBookmark.Scope(IBM), eloc, typeText, out E);
        if (E is null)
        {
            var typenameAsValue = TextualInter.FindSymbol(IBM, eloc, valueText, InterInstruction.TypenameIst, out E);
            if (typenameAsValue is not null)
            {
                E = null;
                val = InterValuePairs.Symbolic(IBM, typenameAsValue);
            }
            else
            {
                E = TextualInter.ParsePair(ilp.Line, eloc, IBM, valType, valueText!, out val);
            }
        }
        mr.DisposeOf();
        if (E is not null) return;

        E = New(IBM, valType, ilp.IndentLevel, val, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        Writers.WriteLiteral(OUT, "val ");
        TextualInter.WriteOptionalTypeMarker(OUT, P, TypeValIfld);
        TextualInter.WritePair(OUT, P, Value(P));
    }

    public static InterPair Value(InterTreeNode? P)
    {
        if (P is null) return InterValuePairs.Undef();
        if (Inode.Isnt(P, InterInstruction.ValIst)) return InterValuePairs.Undef();
        return InterValuePairs.Get(P, Val1ValIfld);
    }
}
