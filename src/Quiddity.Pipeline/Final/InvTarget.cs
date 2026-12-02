// Ported from Inform 7, inter/final-module: Chapter 3/Final Inventory.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>The generator printing an inventory of an Inter tree (upstream's <c>InvTarget::</c>).</summary>
public static class InvTarget
{
    public static void CreateGenerator(FinalModule m)
    {
        var invCgt = Generators.New(m, "inventory");
        invCgt.BeginGeneration = Inv;
    }

    public static bool Inv(CodeGenerator gtr, CodeGeneration gen)
    {
        if (gen.ToStream is not null)
            InterTree.Traverse(gen.From, Visitor, gen.ToStream, gen.JustThisPackage, (int)InterInstruction.PackageIst);
        return true;
    }

    public static void InvTo(TextStream OUT, InterTree I) =>
        InterTree.Traverse(I, Visitor, OUT, null, (int)InterInstruction.PackageIst);

    public static void Visitor(InterTree I, InterTreeNode P, object? state)
    {
        var OUT = (TextStream)state!;
        var f = I.Module.Foundation;
        var from = PackageInstruction.AtThisHead(P);
        var ptype = InterPackage.Type(from);
        if (Str.EqWideString(InterSymbol.Identifier(ptype), "_module"))
        {
            // Produce a heading for a module package
            f.WriteTo(OUT, "Module '%S'\n", InterPackage.Name(from));
            var title = Metadata.OptionalTextual(from, Str.Literal("^title"));
            if (title is not null)
                f.WriteTo(OUT, "From extension '%S by %S' version %S\n", title,
                    Metadata.RequiredTextual(from, Str.Literal("^author")),
                    Metadata.RequiredTextual(from, Str.Literal("^version")));
        }
        else if (Str.EqWideString(InterSymbol.Identifier(ptype), "_submodule"))
        {
            var contents = InterTree.Children(P).Count();
            if (contents > 0)
            {
                Streams.Indent(OUT);
                f.WriteTo(OUT, "%S:\n", InterPackage.Name(from));
                Streams.Indent(OUT);
                InterPackage.UnmarkAll(I.Module);
                foreach (var C in InterTree.Children(P))
                    if (Inode.Is(C, InterInstruction.PackageIst))
                        InventorySubpackage(f, OUT, P, C);
                InterPackage.UnmarkAll(I.Module);
                Streams.Outdent(OUT);
                Streams.Outdent(OUT);
            }
        }
    }

    private static void InventorySubpackage(FoundationModule f, TextStream OUT, InterTreeNode P, InterTreeNode C)
    {
        var R = PackageInstruction.AtThisHead(C);
        if (InterPackage.GetFlag(R, InterPackage.MarkPackageFlag)) return;
        var ptype = InterPackage.Type(R);
        Streams.Outdent(OUT);
        f.WriteTo(OUT, "  %S ", InterSymbol.Identifier(ptype));
        var N = 0;
        foreach (var D in InterTree.Children(P))
            if (Inode.Is(D, InterInstruction.PackageIst) && InterPackage.Type(PackageInstruction.AtThisHead(D)) == ptype)
                N++;
        f.WriteTo(OUT, "x %d: ", N);
        Streams.Indent(OUT);
        var pos = Str.Len(InterSymbol.Identifier(ptype)) + 7;
        var first = true;
        foreach (var D in InterTree.Children(P))
        {
            if (!Inode.Is(D, InterInstruction.PackageIst)) continue;
            var R2 = PackageInstruction.AtThisHead(D);
            if (InterPackage.Type(R2) != ptype) continue;
            var name = Metadata.OptionalTextual(R2, Str.Literal("^name")) ?? InterPackage.Name(R2);
            if (pos > 0 && !first) f.WriteTo(OUT, ", ");
            pos += Str.Len(name) + 2;
            if (pos > 80)
            {
                f.WriteTo(OUT, "\n");
                pos = Str.Len(name) + 2;
            }
            f.WriteTo(OUT, "%S", name);
            InterPackage.SetFlag(R2, InterPackage.MarkPackageFlag);
            first = false;
        }
        if (pos > 0) f.WriteTo(OUT, "\n");
    }
}
