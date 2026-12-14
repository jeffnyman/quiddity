// Ported from Inform 7, inter/final-module: Chapter 2/Vanilla.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>
/// The plain-vanilla strategy for generating imperative code from Inter, making
/// method calls to the generator for each step (upstream's <c>Vanilla::</c>).
/// </summary>
public static class Vanilla
{
    /// <summary>The marker of a symbol's URL in a splat (upstream's <c>URL_SYMBOL_CHAR</c>).</summary>
    public const uint UrlSymbolChar = 0x00A7;

    public static void Go(CodeGeneration gen)
    {
        // Traverse for pragmas
        InterTree.TraverseRootOnly(gen.From, Pragma, gen, (int)InterInstruction.PragmaIst);
        Generators.DeclareVariables(gen, gen.GlobalVariables);
        VanillaObjects.DeclareProperties(gen);
        VanillaFunctions.PredeclareFunctions(gen);
        // General traverse
        gen.VoidLevel = -1;
        InterTree.Traverse(gen.From, Iterate, gen, null, 0);
        VanillaConstants.DeclareTextLiterals(gen);
        VanillaObjects.DeclareKindsAndInstances(gen);
    }

    public static void Pragma(InterTree I, InterTreeNode P, object? state)
    {
        var gen = (CodeGeneration)state!;
        Generators.OfferPragma(gen, P, PragmaInstruction.Target(P), PragmaInstruction.Content(P));
    }

    /// <summary>
    /// Finds the top level of packages which are not function bodies, and recurses
    /// through them with <see cref="Node"/>, declaring the functions found on the way.
    /// </summary>
    public static void Iterate(InterTree I, InterTreeNode P, object? state)
    {
        var gen = (CodeGeneration)state!;
        if (Inode.Is(P, InterInstruction.PackageIst))
        {
            var pack = PackageInstruction.AtThisHead(P);
            if (InterPackage.IsAFunctionBody(pack))
                VanillaFunctions.DeclareFunction(gen, PackageInstruction.NameSymbol(pack)!);
        }
        else
        {
            var outer = InterPackage.Container(P);
            if (outer is null || !InterPackage.IsAFunctionBody(outer))
            {
                switch (Inode.GetConstructId(P))
                {
                    case InterInstruction.ConstantIst:
                    case InterInstruction.VariableIst:
                    case InterInstruction.SplatIst:
                    case InterInstruction.InstanceIst:
                    case InterInstruction.PropertyvalueIst:
                        Node(gen, P);
                        break;
                }
            }
        }
    }

    /// <summary>Handles any node: the main way the tree is iterated through.</summary>
    public static void Node(CodeGeneration gen, InterTreeNode? P)
    {
        switch (Inode.GetConstructId(P))
        {
            case InterInstruction.ConstantIst: VanillaConstants.Constant(gen, P!); break;

            case InterInstruction.LabelIst: VanillaCode.Label(gen, P!); break;
            case InterInstruction.CodeIst: VanillaCode.Code(gen, P!); break;
            case InterInstruction.EvaluationIst: VanillaCode.Evaluation(gen, P!); break;
            case InterInstruction.ReferenceIst: VanillaCode.Reference(gen, P!); break;
            case InterInstruction.InvIst: VanillaCode.Inv(gen, P!); break;
            case InterInstruction.CastIst: VanillaCode.Cast(gen, P!); break;
            case InterInstruction.ValIst: VanillaCode.ValOrRef(gen, P!, false); break;
            case InterInstruction.RefIst: VanillaCode.ValOrRef(gen, P!, true); break;
            case InterInstruction.AssemblyIst: VanillaCode.Assembly(gen, P!); break;
            case InterInstruction.LabIst: VanillaCode.Lab(gen, P!); break;

            case InterInstruction.SplatIst: Splat(gen, P!); break;
            case InterInstruction.PackageIst: AllChildren(gen, P!); break;

            case InterInstruction.InstanceIst: break;
            case InterInstruction.VariableIst: break;
            case InterInstruction.PropertyvalueIst: break;
            case InterInstruction.LocalIst: break;
            case InterInstruction.NopIst: break;
            case InterInstruction.CommentIst: break;
            case InterInstruction.ProvenanceIst: VanillaCode.PlaceProvenance(gen, P!); break;

            case InterInstruction.InvalidIst:
                InterErrors.Backtrace(gen.Module.Foundation.DebugLog, P!);
                InternalErrorException.Raise("INVALID node type in Inter tree", "inter/final-module/Chapter 2/Vanilla.w", 119);
                break;

            default:
                InterInstruction.WriteConstructText(gen.Module.Foundation.DebugLog, P!);
                InternalErrorException.Raise("unexpected node type in Inter tree", "inter/final-module/Chapter 2/Vanilla.w", 123);
                break;
        }
    }

    /// <summary>Upstream's <c>VNODE_ALLC</c>: <see cref="Node"/> on each child in turn.</summary>
    public static void AllChildren(CodeGeneration gen, InterTreeNode P)
    {
        foreach (var C in InterTree.Children(P)) Node(gen, C);
    }

    /// <summary>
    /// Copies a splat's text verbatim to the output, except that a symbol URL marked
    /// out by <see cref="UrlSymbolChar"/> is replaced by the symbol's name.
    /// </summary>
    public static void Splat(CodeGeneration gen, InterTreeNode P)
    {
        var OUT = CodeGen.Current(gen);
        var I = gen.From;
        var S = SplatInstruction.Splatter(P);
        SplatMatter(gen.Module.Foundation, OUT, I, S);
    }

    public static void SplatMatter(FoundationModule f, TextStream? OUT, InterTree I, TextStream? S)
    {
        var L = Str.Len(S);
        for (var i = 0; i < L; i++)
        {
            var c = Str.GetAt(S, i);
            if (c == UrlSymbolChar)
            {
                var T = Str.New();
                for (i++; i < L; i++)
                {
                    var d = Str.GetAt(S, i);
                    if (d == UrlSymbolChar) break;
                    Streams.PutC(d, T);
                }
                var symb = InterSymbolsTable.UrlToSymbol(I, T);
                f.WriteTo(OUT, "%S", InterSymbol.Trans(symb));
            }
            else
            {
                Streams.PutC(c, OUT);
            }
        }
    }
}
