// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Primitive Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The primitive construct (upstream's <c>PrimitiveInstruction::</c>).</summary>
public static class PrimitiveInstruction
{
    public const int DefnPrimIfld = Inode.DataIfld + 0;
    public const int BipPrimIfld = Inode.DataIfld + 1;
    public const int SignaturePrimIfld = Inode.DataIfld + 2;

    public const uint ValPrimCat = 1;
    public const uint RefPrimCat = 2;
    public const uint LabPrimCat = 3;
    public const uint CodePrimCat = 4;

    /// <summary>Upstream's <c>MAX_BIPS</c>, defined in building's Inter Primitives section.</summary>
    public const uint MaxBips = 100;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.PrimitiveIst, "primitive");
        InterInstruction.DefinesSymbolInFields(IC, DefnPrimIfld, -1);
        InterInstruction.SpecifySyntax(IC, "primitive !IDENTIFIER TOKENS -> TOKEN");
        InterInstruction.DataExtentAtLeast(IC, 3);
        InterInstruction.Permit(IC, InterInstruction.OutsideOfPackagesIcup);
        IC.Read = Read;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? primName, TextStream? from, TextStream? to,
        uint level, InterErrorLocation? eloc)
    {
        var F = Inode.NewWith2DataFields(IBM, InterInstruction.PrimitiveIst,
            InterSymbolsTable.IdAtBookmark(IBM, primName), 0, eloc, level);

        InterErrorMessage? E = null;
        var input = from;
        var mr = new MatchResults();
        while (Regexp.Match(mr, input, " *(%i+) *(%c*)"))
        {
            var lcat = ReadCategory(eloc, mr.Exp[0], out E);
            if (E is not null) break;
            if (lcat == 0) break;
            Inode.ExtendInstructionBy(F, 1);
            F.W.Instruction[F.W.Extent - 1] = lcat;
            Str.Copy(input, mr.Exp[1]);
        }
        mr.DisposeOf();
        if (E is not null) return E;

        var rcat = ReadCategory(eloc, to, out E);
        if (E is not null) return E;
        Inode.ExtendInstructionBy(F, 1);
        F.W.Instruction[F.W.Extent - 1] = rcat;

        E = VerifyingInter.Instruction(InterBookmark.Package(IBM), F);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(F, IBM);
        return null;
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        if (P.W.Instruction[BipPrimIfld] >= MaxBips)
        {
            E = Inode.Error(P, "primitive with impossible BIP code", null);
            return;
        }
        var primName = Primitive(P);
        if (primName is null || Str.GetFirstChar(InterSymbol.Identifier(primName)) != '!')
        {
            E = Inode.Error(P, "primitive name not beginning with '!'", null);
            return;
        }
        int voids = 0, args = 0;
        for (var i = SignaturePrimIfld; i < P.W.Extent - 1; i++)
        {
            var primCat = P.W.Instruction[i];
            if (!CategoryIsValid(primCat))
            {
                E = Inode.Error(P, "unknown primitive category", null);
                return;
            }
            if (primCat == 0) voids++;
            args++;
        }
        if (voids > 1 || (voids == 1 && args > 1))
        {
            E = Inode.Error(P, "if used on the left, 'void' must be the only argument", null);
        }
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var primName = TextualInter.NewSymbol(eloc, InterBookmark.Scope(IBM), ilp.Mr.Exp[0], out E);
        if (E is not null) return;
        E = New(IBM, primName, ilp.Mr.Exp[1], ilp.Mr.Exp[2], (uint)ilp.IndentLevel, eloc);
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var primName = InterSymbolsTable.SymbolFromIdAtNode(P, DefnPrimIfld);
        P.Tree.Module.Foundation.WriteTo(OUT, "primitive %S", InterSymbol.Identifier(primName));
        for (var i = SignaturePrimIfld; i < P.W.Extent - 1; i++)
        {
            Writers.WriteLiteral(OUT, " ");
            WriteCategory(OUT, P.W.Instruction[i]);
        }
        if (SignaturePrimIfld == P.W.Extent - 1) Writers.WriteLiteral(OUT, " void");
        Writers.WriteLiteral(OUT, " -> ");
        WriteCategory(OUT, P.W.Instruction[P.W.Extent - 1]);
    }

    public static uint GetBip(InterSymbol? prim)
    {
        if (prim is null) return 0;
        var D = InterSymbol.Definition(prim);
        if (D is null) return 0;
        return D.W.Instruction[BipPrimIfld];
    }

    public static void SetBip(InterSymbol? prim, uint BIP)
    {
        if (prim is null) InternalErrorException.Raise("no primitive for BIP", "inter/bytecode-module/Chapter 4/The Primitive Construct.w", 143);
        var D = InterSymbol.Definition(prim);
        if (D is null) InternalErrorException.Raise("undefined primitive for BIP", "inter/bytecode-module/Chapter 4/The Primitive Construct.w", 145);
        D!.W.Instruction[BipPrimIfld] = BIP;
    }

    public static uint ReadCategory(InterErrorLocation? eloc, TextStream? T, out InterErrorMessage? E)
    {
        E = null;
        if (Str.Eq(T, Str.Literal("void"))) return 0;
        if (Str.Eq(T, Str.Literal("val"))) return ValPrimCat;
        if (Str.Eq(T, Str.Literal("ref"))) return RefPrimCat;
        if (Str.Eq(T, Str.Literal("lab"))) return LabPrimCat;
        if (Str.Eq(T, Str.Literal("code"))) return CodePrimCat;
        E = InterErrors.Quoted(Str.Literal("no such category"), T, eloc);
        return ValPrimCat;
    }

    public static void WriteCategory(TextStream? OUT, uint cat) => Writers.WriteLiteral(OUT, CatName(cat));

    public static string CatName(uint cat) => cat switch
    {
        RefPrimCat => "ref",
        ValPrimCat => "val",
        LabPrimCat => "lab",
        CodePrimCat => "code",
        0 => "void",
        _ => "<unknown>",
    };

    public static bool CategoryIsValid(uint cat) =>
        cat is ValPrimCat or RefPrimCat or LabPrimCat or CodePrimCat or 0;

    public static int Arity(InterSymbol? prim)
    {
        if (prim is null) return 0;
        var D = InterSymbol.Definition(prim);
        if (D is null) return 0;
        return D.W.Extent - SignaturePrimIfld - 1;
    }

    public static uint OperandCategory(InterSymbol? prim, int i)
    {
        if (prim is null) return 0;
        var D = InterSymbol.Definition(prim);
        if (D is null) return 0;
        return D.W.Instruction[SignaturePrimIfld + i];
    }

    public static uint ResultCategory(InterSymbol? prim)
    {
        if (prim is null) return 0;
        var D = InterSymbol.Definition(prim);
        if (D is null) return 0;
        return D.W.Instruction[D.W.Extent - 1];
    }

    public static InterSymbol? Primitive(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.PrimitiveIst)) return null;
        return InterSymbolsTable.SymbolFromIdAtNode(P, DefnPrimIfld);
    }
}
