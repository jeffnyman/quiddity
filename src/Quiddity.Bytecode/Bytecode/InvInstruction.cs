// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Inv Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The inv construct (upstream's <c>InvInstruction::</c>).</summary>
public static class InvInstruction
{
    public const int MethodInvIfld = Inode.DataIfld + 0;
    public const int InvokeeInvIfld = Inode.DataIfld + 1;

    public const uint PrimitiveInvmeth = 1;
    public const uint FunctionInvmeth = 2;
    public const uint OpcodeInvmeth = 3;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.InvIst, "inv");
        InterInstruction.SpecifySyntax(IC, "inv TOKEN");
        InterInstruction.DataExtentAlways(IC, 2);
        InterInstruction.AllowInDepthRange(IC, 1, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        InterInstruction.Permit(IC, InterInstruction.CanHaveChildrenIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
        IC.VerifyChildren = VerifyChildren;
    }

    public static InterErrorMessage? NewPrimitive(InterBookmark IBM, InterSymbol? primS, uint level, InterErrorLocation? eloc)
    {
        var GID = InterSymbolsTable.IdFromSymbol(InterBookmark.Tree(IBM), null, primS);
        var P = Inode.NewWith2DataFields(IBM, InterInstruction.InvIst, PrimitiveInvmeth, GID, eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    public static InterErrorMessage? NewFunctionCall(InterBookmark IBM, InterSymbol? functionS, uint level,
        InterErrorLocation? eloc)
    {
        var P = Inode.NewWith2DataFields(IBM, InterInstruction.InvIst, FunctionInvmeth,
            InterSymbolsTable.IdAtBookmark(IBM, functionS), eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    public static InterErrorMessage? NewAssembly(InterBookmark IBM, TextStream? opcodeName, uint level,
        InterErrorLocation? eloc)
    {
        var P = Inode.NewWith2DataFields(IBM, InterInstruction.InvIst, OpcodeInvmeth,
            InterWarehouse.CreateTextAt(IBM, opcodeName), eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E)
    {
        if (P.W.Instruction[MethodInvIfld] == OpcodeInvmeth)
            P.W.Instruction[InvokeeInvIfld] = grid[P.W.Instruction[InvokeeInvIfld]];
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        switch (P.W.Instruction[MethodInvIfld])
        {
            case PrimitiveInvmeth:
                E = VerifyingInter.GsidField(P, InvokeeInvIfld, InterInstruction.PrimitiveIst);
                break;
            case OpcodeInvmeth:
                E = VerifyingInter.TextField(owner, P, InvokeeInvIfld);
                break;
            case FunctionInvmeth:
                E = VerifyingInter.SidField(owner, P, InvokeeInvIfld, InterInstruction.InvalidIst);
                break;
            default:
                E = Inode.Error(P, "bad invocation method", null);
                break;
        }
    }

    private static void VerifyChildren(InterConstruct IC, InterTreeNode P, ref InterErrorMessage? E)
    {
        var f = P.Tree.Module.Foundation;
        if (P.W.Instruction[MethodInvIfld] == PrimitiveInvmeth)
        {
            var arityAsInvoked = 0;
            foreach (var _ in InterTree.Children(P)) arityAsInvoked++;
            var I = P.Tree;
            var primS = Primitive(P);
            // Adjust the primitive for an indirect function call
            if (PrimitiveInstruction.Arity(primS) != arityAsInvoked)
            {
                var BIP = Primitives.ToBip(I, primS);
                if (Primitives.IsBipForIndirectCallReturningValue(BIP))
                {
                    if (Primitives.ArityTooGreatForIndirection(arityAsInvoked - 1))
                    {
                        E = Inode.Error(P, "over-complex indirect call", null);
                        return;
                    }
                    primS = Primitives.FromBip(I, Primitives.BipForIndirectCallReturningValue(arityAsInvoked - 1));
                    WritePrimitive(I, P, primS);
                }
                else if (Primitives.IsBipForVoidIndirectCall(BIP))
                {
                    primS = Primitives.FromBip(I, Primitives.BipForVoidIndirectCall(arityAsInvoked - 1));
                    WritePrimitive(I, P, primS);
                }
            }
            // Check that the arity now matches
            if (PrimitiveInstruction.Arity(primS) != arityAsInvoked)
            {
                var err = Str.New();
                f.WriteTo(err, "this inv of %S should have %d argument(s), but has %d",
                    primS is not null ? InterSymbol.Identifier(primS) : Str.Literal("<unknown>"),
                    PrimitiveInstruction.Arity(primS), arityAsInvoked);
                E = Inode.Error(P, err, null);
                return;
            }
        }
        var i = 0;
        foreach (var C in InterTree.Children(P))
        {
            i++;
            if (C.W.Instruction[0] == InterInstruction.SplatIst) continue;
            if (C.W.Instruction[0] != InterInstruction.InvIst &&
                C.W.Instruction[0] != InterInstruction.RefIst &&
                C.W.Instruction[0] != InterInstruction.LabIst &&
                C.W.Instruction[0] != InterInstruction.CodeIst &&
                C.W.Instruction[0] != InterInstruction.ValIst &&
                C.W.Instruction[0] != InterInstruction.EvaluationIst &&
                C.W.Instruction[0] != InterInstruction.ReferenceIst &&
                C.W.Instruction[0] != InterInstruction.CastIst &&
                C.W.Instruction[0] != InterInstruction.CommentIst &&
                C.W.Instruction[0] != InterInstruction.AssemblyIst)
            {
                E = Inode.Error(P, "forbidden instruction under an inv", null);
                return;
            }
            if (P.W.Instruction[MethodInvIfld] != OpcodeInvmeth)
            {
                // Check that the operand has the right category
                var catFound = EvaluatedCategory(C);
                var catNeeded = PrimitiveInstruction.ValPrimCat;
                if (P.W.Instruction[MethodInvIfld] == PrimitiveInvmeth)
                    catNeeded = PrimitiveInstruction.OperandCategory(Primitive(P), i - 1);
                if (catFound != catNeeded)
                {
                    InterSymbol? invokee = null;
                    if (P.W.Instruction[MethodInvIfld] == PrimitiveInvmeth) invokee = Primitive(P);
                    if (P.W.Instruction[MethodInvIfld] == FunctionInvmeth) invokee = Function(P);
                    var err = Str.New();
                    f.WriteTo(err, "operand %d of inv '%S' should be %s, but this is %s",
                        i, invokee is not null ? InterSymbol.Identifier(invokee) : Str.Literal("<unknown>"),
                        PrimitiveInstruction.CatName(catNeeded),
                        PrimitiveInstruction.CatName(catFound));
                    E = Inode.Error(C, err, null);
                    return;
                }
            }
        }
    }

    public static uint EvaluatedCategory(InterTreeNode P)
    {
        switch (P.W.Instruction[0])
        {
            case InterInstruction.RefIst: return PrimitiveInstruction.RefPrimCat;
            case InterInstruction.ReferenceIst: return PrimitiveInstruction.RefPrimCat;
            case InterInstruction.ValIst: return PrimitiveInstruction.ValPrimCat;
            case InterInstruction.EvaluationIst: return PrimitiveInstruction.ValPrimCat;
            case InterInstruction.CastIst: return PrimitiveInstruction.ValPrimCat;
            case InterInstruction.AssemblyIst: return PrimitiveInstruction.ValPrimCat;
            case InterInstruction.LabIst: return PrimitiveInstruction.LabPrimCat;
            case InterInstruction.CodeIst: return PrimitiveInstruction.CodePrimCat;
            case InterInstruction.InvIst:
                if (P.W.Instruction[MethodInvIfld] == PrimitiveInvmeth)
                    return PrimitiveInstruction.ResultCategory(Primitive(P));
                return PrimitiveInstruction.ValPrimCat;
        }
        return 0;
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var invokedText = ilp.Mr.Exp[0];
        switch (Str.GetFirstChar(invokedText))
        {
            case '!':
                {
                    var I = InterBookmark.Tree(IBM)!;
                    var primS = InterSymbolsTable.SymbolFromName(InterTree.GlobalScope(I), invokedText);
                    if (primS is null)
                    {
                        primS = Primitives.DeclareOneNamed(I, I.Site.PackageTypesBookmark, invokedText);
                        if (primS is null)
                        {
                            E = InterErrors.Quoted(Str.Literal("'inv' on undeclared primitive"), invokedText, eloc);
                            return;
                        }
                    }
                    E = NewPrimitive(IBM, primS, (uint)ilp.IndentLevel, eloc);
                    return;
                }
            case '@':
                E = NewAssembly(IBM, invokedText, (uint)ilp.IndentLevel, eloc);
                return;
            default:
                {
                    var functionS = TextualInter.FindSymbol(IBM, eloc, invokedText, 0, out E);
                    if (functionS is null)
                        E = InterErrors.Quoted(Str.Literal("'inv' on unknown function"), invokedText, eloc);
                    else
                        E = NewFunctionCall(IBM, functionS, (uint)ilp.IndentLevel, eloc);
                    return;
                }
        }
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var f = P.Tree.Module.Foundation;
        switch (Method(P))
        {
            case PrimitiveInvmeth:
                f.WriteTo(OUT, "inv %S", InterSymbol.Identifier(Primitive(P)));
                break;
            case OpcodeInvmeth:
                f.WriteTo(OUT, "inv %S", Inode.IdToText(P, P.W.Instruction[InvokeeInvIfld]));
                break;
            case FunctionInvmeth:
                Writers.WriteLiteral(OUT, "inv ");
                TextualInter.WriteSymbolFrom(OUT, P, InvokeeInvIfld);
                break;
        }
    }

    public static uint Method(InterTreeNode? P)
    {
        if (Inode.Is(P, InterInstruction.InvIst)) return P!.W.Instruction[MethodInvIfld];
        return 0;
    }

    public static InterSymbol? Function(InterTreeNode? P)
    {
        if (Inode.Is(P, InterInstruction.InvIst) && Method(P) == FunctionInvmeth)
            return InterSymbolsTable.SymbolFromIdAtNode(P!, InvokeeInvIfld);
        return null;
    }

    public static InterSymbol? Primitive(InterTreeNode? P)
    {
        if (Inode.Is(P, InterInstruction.InvIst) && Method(P) == PrimitiveInvmeth)
            return InterSymbolsTable.GlobalSymbolFromIdAtNode(P!, InvokeeInvIfld);
        return null;
    }

    public static TextStream? Opcode(InterTreeNode? P)
    {
        if (Inode.Is(P, InterInstruction.InvIst) && Method(P) == OpcodeInvmeth)
            return Inode.IdToText(P!, P!.W.Instruction[InvokeeInvIfld]);
        return null;
    }

    public static void WritePrimitive(InterTree I, InterTreeNode P, InterSymbol? prim)
    {
        if (Inode.Is(P, InterInstruction.InvIst))
        {
            P.W.Instruction[MethodInvIfld] = PrimitiveInvmeth;
            P.W.Instruction[InvokeeInvIfld] = InterSymbolsTable.IdFromSymbol(I, null, prim);
        }
        else InternalErrorException.Raise("wrote primitive to non-invocation", "inter/bytecode-module/Chapter 5/The Inv Construct.w", 333);
    }
}
