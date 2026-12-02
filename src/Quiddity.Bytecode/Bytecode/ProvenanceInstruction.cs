// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Provenance Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The provenance construct (upstream's <c>ProvenanceInstruction::</c>).</summary>
public static class ProvenanceInstruction
{
    public const int OriginProvenanceIfld = Inode.DataIfld + 0;
    public const int LineProvenanceIfld = Inode.DataIfld + 1;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.ProvenanceIst, "provenance");
        InterInstruction.SpecifySyntax(IC, "provenance ANY");
        InterInstruction.DataExtentAlways(IC, 2);
        IC.Verify = Verify;
        IC.Read = Read;
        IC.Write = Write;
        InterInstruction.AllowInDepthRange(IC, 0, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.OutsideOfPackagesIcup);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? origin, uint lineNumber, uint level,
        InterErrorLocation? eloc)
    {
        InterTreeNode P;
        if (origin is not null)
        {
            var OID = InterSymbolsTable.IdFromSymbol(InterBookmark.Tree(IBM), null, origin);
            P = Inode.NewWith2DataFields(IBM, InterInstruction.ProvenanceIst, OID, lineNumber, eloc, level);
        }
        else
        {
            P = Inode.NewWith2DataFields(IBM, InterInstruction.ProvenanceIst, 0, 0, eloc, level);
        }
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    public static InterErrorMessage? NewFromProvenance(InterBookmark IBM, TextProvenance prov, uint level,
        InterErrorLocation? eloc)
    {
        var origin = Origins.FilenameToOrigin(InterBookmark.Tree(IBM)!, prov.TextualFilename);
        return New(IBM, origin, unchecked((uint)prov.LineNumber), level, eloc);
    }

    public static void Migrate(InterTreeNode P, InterTree I)
    {
        var prov = Provenance(P);
        var newOrigin = Origins.FilenameToOrigin(I, prov.TextualFilename);
        if (newOrigin is not null)
            P.W.Instruction[OriginProvenanceIfld] = InterSymbolsTable.IdFromSymbol(I, null, newOrigin);
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        var origin = Origin(P);
        if (origin is not null)
        {
            var D = InterSymbol.Definition(origin);
            if (D is null || Inode.Isnt(D, InterInstruction.OriginIst))
                E = Inode.Error(P, "symbol is not a valid origin", null);
        }
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var textual = ilp.Mr.Exp[0];
        var mr = new MatchResults();
        if (Regexp.Match(mr, textual, "@(%C+) (%d+)"))
        {
            var I = InterBookmark.Tree(IBM)!;
            var origin = InterSymbolsTable.SymbolFromName(InterTree.GlobalScope(I), mr.Exp[0]);
            if (origin is null) E = InterErrors.Plain(Str.Literal("not an origin"), eloc);
            else
            {
                var lineNumber = unchecked((uint)Str.Atoi(mr.Exp[1], 0));
                E = New(IBM, origin, lineNumber, (uint)ilp.IndentLevel, eloc);
            }
        }
        else if (Str.Eq(textual, Str.Literal("-")))
        {
            E = New(IBM, null, 0, (uint)ilp.IndentLevel, eloc);
        }
        else
        {
            E = InterErrors.Plain(Str.Literal("bad provenance syntax"), eloc);
        }
        mr.DisposeOf();
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        Writers.WriteLiteral(OUT, "provenance ");
        var origin = Origin(P);
        if (origin is not null)
            P.Tree.Module.Foundation.WriteTo(OUT, "@%S %d", InterSymbol.Identifier(origin),
                unchecked((int)P.W.Instruction[LineProvenanceIfld]));
        else
            Writers.WriteLiteral(OUT, "-");
    }

    public static InterSymbol? Origin(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.ProvenanceIst)) return null;
        if (P.W.Instruction[OriginProvenanceIfld] == 0) return null;
        return InterSymbolsTable.SymbolFromId(InterTree.GlobalScope(Inode.Tree(P)!), P.W.Instruction[OriginProvenanceIfld]);
    }

    public static TextProvenance Provenance(InterTreeNode? P)
    {
        var origin = Origin(P);
        if (origin is null) return global::Quiddity.Bytecode.Provenance.Nowhere();
        var D = InterSymbol.Definition(origin);
        return global::Quiddity.Bytecode.Provenance.AtFileAndLine(OriginInstruction.Filename(D),
            unchecked((int)P!.W.Instruction[LineProvenanceIfld]));
    }
}
