// Ported from Inform 7, inter/bytecode-module: Chapter 5/The Splat Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The splat construct (upstream's <c>SplatInstruction::</c>).</summary>
public static class SplatInstruction
{
    public const int MatterSplatIfld = Inode.DataIfld + 0;
    public const int PlmSplatIfld = Inode.DataIfld + 1;
    public const int I6annotationSplatIfld = Inode.DataIfld + 2;
    public const int NamespaceSplatIfld = Inode.DataIfld + 3;
    public const int ProvenancefileSplatIfld = Inode.DataIfld + 4;
    public const int ProvenancelineSplatIfld = Inode.DataIfld + 5;

    public const uint IfdefPlm = 1;
    public const uint IfndefPlm = 2;
    public const uint IfnotPlm = 3;
    public const uint EndifPlm = 4;
    public const uint IftruePlm = 5;
    public const uint OrigsourcePlm = 6;
    public const uint ConstantPlm = 7;
    public const uint ArrayPlm = 8;
    public const uint GlobalPlm = 9;
    public const uint StubPlm = 10;
    public const uint RoutinePlm = 11;
    public const uint AttributePlm = 12;
    public const uint PropertyPlm = 13;
    public const uint VerbPlm = 14;
    public const uint FakeactionPlm = 15;
    public const uint ObjectPlm = 16;
    public const uint DefaultPlm = 17;
    public const uint MysteryPlm = 18;
    public const uint WhitespacePlm = 19;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.SplatIst, "splat");
        InterInstruction.SpecifySyntax(IC, "splat OPTIONALIDENTIFIER TEXT TEXT TEXT");
        InterInstruction.DataExtentAlways(IC, 6);
        InterInstruction.AllowInDepthRange(IC, 0, InterInstruction.InfinitelyDeep);
        InterInstruction.Permit(IC, InterInstruction.OutsideOfPackagesIcup);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        InterInstruction.Permit(IC, InterInstruction.InsideCodePackageIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, TextStream? splatter, uint plm, TextStream? annotation,
        TextStream? nameSpace, Filename? file, uint lineNumber, uint level, InterErrorLocation? eloc)
    {
        var f = InterBookmark.Tree(IBM)!.Module.Foundation;
        var fileAsText = Str.New();
        if (file is not null) f.WriteTo(fileAsText, "%f", file);
        // The fields are created in this order, as C evaluates the arguments of upstream's call.
        var matter = InterWarehouse.CreateTextAt(IBM, splatter);
        var annotationId = Str.Len(annotation) > 0 ? InterWarehouse.CreateTextAt(IBM, annotation) : 0;
        var namespaceId = Str.Len(nameSpace) > 0 ? InterWarehouse.CreateTextAt(IBM, nameSpace) : 0;
        var fileId = Str.Len(fileAsText) > 0 ? InterWarehouse.CreateTextAt(IBM, fileAsText) : 0;
        var P = Inode.NewWith6DataFields(IBM, InterInstruction.SplatIst,
            matter, plm, annotationId, namespaceId, fileId, lineNumber, eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E) =>
        P.W.Instruction[MatterSplatIfld] = grid[P.W.Instruction[MatterSplatIfld]];

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        E = VerifyingInter.TextField(owner, P, MatterSplatIfld);
        if (E is not null) return;
        if (!PlmValid(P.W.Instruction[PlmSplatIfld]))
        {
            E = Inode.Error(P, "plm out of range", null);
            return;
        }
        if (P.W.Instruction[I6annotationSplatIfld] != 0)
            E = VerifyingInter.TextField(owner, P, I6annotationSplatIfld);
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var plmText = ilp.Mr.Exp[0];
        var annotText = ilp.Mr.Exp[1];
        var namespaceText = ilp.Mr.Exp[2];
        var splatterText = ilp.Mr.Exp[3];

        var plm = ParsePlm(plmText);
        if (!PlmValid(plm))
        {
            E = InterErrors.Plain(Str.Literal("unknown PLM code before text matter"), eloc);
            return;
        }
        var raw = Str.New();
        var rawAnnot = Str.New();
        var rawNs = Str.New();
        E = TextualInter.ParseLiteralText(raw, splatterText, 0, Str.Len(splatterText), eloc);
        if (E is null)
        {
            E = TextualInter.ParseLiteralText(rawAnnot, annotText, 0, Str.Len(annotText), eloc);
            if (E is null)
            {
                // Upstream bounds the namespace by the length of the annotation text.
                E = TextualInter.ParseLiteralText(rawNs, namespaceText, 0, Str.Len(annotText), eloc);
                if (E is null)
                {
                    Filename? F = null;
                    uint lc = 0;
                    if (eloc is not null)
                    {
                        F = eloc.ErrorTfp!.TextFileFilename;
                        lc = unchecked((uint)eloc.ErrorTfp.LineCount);
                    }
                    E = New(IBM, raw, plm, rawAnnot, rawNs, F, lc, (uint)ilp.IndentLevel, eloc);
                }
            }
        }
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        Writers.WriteLiteral(OUT, "splat ");
        WritePlm(OUT, Plm(P));
        TextualInter.WriteText(OUT, I6Annotation(P));
        Writers.WriteLiteral(OUT, " ");
        TextualInter.WriteText(OUT, Namespace(P));
        Writers.WriteLiteral(OUT, " ");
        TextualInter.WriteText(OUT, Splatter(P));
    }

    public static uint Plm(InterTreeNode? P)
    {
        if (P is null) return 0;
        if (Inode.Isnt(P, InterInstruction.SplatIst)) return 0;
        return P.W.Instruction[PlmSplatIfld];
    }

    public static TextStream? Splatter(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.SplatIst)) return null;
        return Inode.IdToText(P, P.W.Instruction[MatterSplatIfld]);
    }

    public static TextStream? I6Annotation(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.SplatIst)) return null;
        return Inode.IdToText(P, P.W.Instruction[I6annotationSplatIfld]);
    }

    public static TextStream? Namespace(InterTreeNode? P)
    {
        if (P is null) return null;
        if (Inode.Isnt(P, InterInstruction.SplatIst)) return null;
        return Inode.IdToText(P, P.W.Instruction[NamespaceSplatIfld]);
    }

    public static TextProvenance Provenance(InterTreeNode? P)
    {
        if (P is null) return global::Quiddity.Bytecode.Provenance.Nowhere();
        if (Inode.Isnt(P, InterInstruction.SplatIst)) return global::Quiddity.Bytecode.Provenance.Nowhere();
        return global::Quiddity.Bytecode.Provenance.AtFileAndLine(
            Inode.IdToText(P, P.W.Instruction[ProvenancefileSplatIfld]),
            unchecked((int)P.W.Instruction[ProvenancelineSplatIfld]));
    }

    public static bool PlmValid(uint plm) => plm != 0 && plm <= WhitespacePlm;

    public static uint ParsePlm(TextStream? S)
    {
        if (Str.Len(S) == 0) return MysteryPlm;
        if (Str.Eq(S, Str.Literal("ARRAY"))) return ArrayPlm;
        if (Str.Eq(S, Str.Literal("ATTRIBUTE"))) return AttributePlm;
        if (Str.Eq(S, Str.Literal("CONSTANT"))) return ConstantPlm;
        if (Str.Eq(S, Str.Literal("DEFAULT"))) return DefaultPlm;
        if (Str.Eq(S, Str.Literal("ENDIF"))) return EndifPlm;
        if (Str.Eq(S, Str.Literal("FAKEACTION"))) return FakeactionPlm;
        if (Str.Eq(S, Str.Literal("GLOBAL"))) return GlobalPlm;
        if (Str.Eq(S, Str.Literal("IFDEF"))) return IfdefPlm;
        if (Str.Eq(S, Str.Literal("IFNDEF"))) return IfndefPlm;
        if (Str.Eq(S, Str.Literal("IFNOT"))) return IfnotPlm;
        if (Str.Eq(S, Str.Literal("IFTRUE"))) return IftruePlm;
        if (Str.Eq(S, Str.Literal("OBJECT"))) return ObjectPlm;
        if (Str.Eq(S, Str.Literal("PROPERTY"))) return PropertyPlm;
        if (Str.Eq(S, Str.Literal("ROUTINE"))) return RoutinePlm;
        if (Str.Eq(S, Str.Literal("STUB"))) return StubPlm;
        if (Str.Eq(S, Str.Literal("VERB"))) return VerbPlm;
        if (Str.Eq(S, Str.Literal("WHITESPACE"))) return WhitespacePlm;
        return 0;
    }

    public static void WritePlm(TextStream? OUT, uint plm)
    {
        switch (plm)
        {
            case ArrayPlm: Writers.WriteLiteral(OUT, "ARRAY "); break;
            case AttributePlm: Writers.WriteLiteral(OUT, "ATTRIBUTE "); break;
            case ConstantPlm: Writers.WriteLiteral(OUT, "CONSTANT "); break;
            case DefaultPlm: Writers.WriteLiteral(OUT, "DEFAULT "); break;
            case EndifPlm: Writers.WriteLiteral(OUT, "ENDIF "); break;
            case FakeactionPlm: Writers.WriteLiteral(OUT, "FAKEACTION "); break;
            case GlobalPlm: Writers.WriteLiteral(OUT, "GLOBAL "); break;
            case IfdefPlm: Writers.WriteLiteral(OUT, "IFDEF "); break;
            case IfndefPlm: Writers.WriteLiteral(OUT, "IFNDEF "); break;
            case IfnotPlm: Writers.WriteLiteral(OUT, "IFNOT "); break;
            case IftruePlm: Writers.WriteLiteral(OUT, "IFTRUE "); break;
            case ObjectPlm: Writers.WriteLiteral(OUT, "OBJECT "); break;
            case PropertyPlm: Writers.WriteLiteral(OUT, "PROPERTY "); break;
            case RoutinePlm: Writers.WriteLiteral(OUT, "ROUTINE "); break;
            case StubPlm: Writers.WriteLiteral(OUT, "STUB "); break;
            case VerbPlm: Writers.WriteLiteral(OUT, "VERB "); break;
            case WhitespacePlm: Writers.WriteLiteral(OUT, "WHITESPACE "); break;
        }
    }
}
