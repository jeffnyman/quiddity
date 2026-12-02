// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Variable Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The variable construct (upstream's <c>VariableInstruction::</c>).</summary>
public static class VariableInstruction
{
    public const int DefnVarIfld = Inode.DataIfld + 0;
    public const int TypeVarIfld = Inode.DataIfld + 1;
    public const int Val1VarIfld = Inode.DataIfld + 2;
    public const int Val2VarIfld = Inode.DataIfld + 3;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.VariableIst, "variable");
        InterInstruction.DefinesSymbolInFields(IC, DefnVarIfld, TypeVarIfld);
        InterInstruction.SpecifySyntax(IC, "variable TOKENS = TOKENS");
        InterInstruction.DataExtentAlways(IC, 4);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? varS, InterType varType, InterPair val,
        uint level, InterErrorLocation? eloc)
    {
        var P = Inode.NewWith4DataFields(IBM, InterInstruction.VariableIst,
            InterSymbolsTable.IdAtBookmark(IBM, varS),
            InterTypes.ToTidAt(IBM, varType),
            InterValuePairs.ToWord1(val),
            InterValuePairs.ToWord2(val),
            eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    // Upstream transposes the field numbered as the propertyvalue construct's VAL1_PVAL_IFLD,
    // which is the same field as VAL1_VAR_IFLD.
    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E) =>
        InterValuePairs.Set(P, PropertyValueInstruction.Val1PvalIfld,
            InterValuePairs.Transpose(InterValuePairs.Get(P, PropertyValueInstruction.Val1PvalIfld), grid, gridExtent, ref E));

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.TidField(owner, P, TypeVarIfld);
        if (E is not null) return;
        var type = InterTypes.FromTidInField(P, TypeVarIfld);
        E = VerifyingInter.DataPairFields(owner, P, Val1VarIfld, type);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        TextStream? typeText = null, nameText = ilp.Mr.Exp[0];
        var mr = new MatchResults();
        if (Regexp.Match(mr, nameText, "%((%c+)%) (%c+)"))
        {
            typeText = mr.Exp[0];
            nameText = mr.Exp[1];
        }
        var varType = InterTypes.ParseSimple(InterBookmark.Scope(IBM), eloc, typeText, out E);
        InterSymbol? varS = null;
        if (E is null) varS = TextualInter.NewSymbol(eloc, InterBookmark.Scope(IBM), nameText, out E);
        mr.DisposeOf();
        if (E is not null) return;

        SymbolAnnotation.CopySetToSymbol(ilp.Set, varS!);

        E = TextualInter.ParsePair(ilp.Line, eloc, IBM, varType, ilp.Mr.Exp[1]!, out var val);
        if (E is not null) return;

        E = New(IBM, varS, varType, val, (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var varS = Variable(P);
        Writers.WriteLiteral(OUT, "variable ");
        TextualInter.WriteOptionalTypeMarker(OUT, P, TypeVarIfld);
        P.Tree.Module.Foundation.WriteTo(OUT, "%S = ", InterSymbol.Identifier(varS));
        TextualInter.WritePair(OUT, P, Value(P));
    }

    public static InterSymbol? Variable(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.VariableIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, DefnVarIfld);
    }

    public static InterPair Value(InterTreeNode? P)
    {
        if (P is null) return InterValuePairs.Undef();
        if (Inode.Isnt(P, InterInstruction.VariableIst)) return InterValuePairs.Undef();
        return InterValuePairs.Get(P, Val1VarIfld);
    }
}
