// Ported from Inform 7, inter/pipeline-module: Chapter 5/Literal Text.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// Collates the text literals of the whole tree into alphabetical order in the
/// synoptic module, so that each distinct text is compiled once (upstream's
/// <c>SynopticText::</c>).
/// </summary>
public static class SynopticText
{
    public static void Compile(InterTree I, PipelineStep step, TreeInventory inv)
    {
        if (InterNodeList.ArrayLen(inv.TextNodes) > 0)
        {
            InterNodeList.ArraySort(inv.TextNodes, Cmp);
            var b = step.Pipeline.Module.Building;
            var textsPack = Packaging.Incarnate(
                LargeScale.SynopticSubmodule(I,
                    LargeScale.RegisterSubmoduleIdentity(b, Str.Literal("text"))));
            var IBM = InterBookmark.AtEndOfThisPackage(textsPack);
            TextStream? latestText = null;
            InterSymbol? latestS = null;
            for (int i = 0, j = 0; i < InterNodeList.ArrayLen(inv.TextNodes); i++)
            {
                var P = inv.TextNodes.List[i].Node;
                var pack = InterPackage.Container(P);
                var S = TextQuotedHere(P);
                if (latestText is null || Str.Ne(S, latestText))
                {
                    // Compile a new text
                    var A = Str.New();
                    step.Pipeline.Module.Foundation.WriteTo(A, "alphabetised_text_%d", j++);
                    var alphaS = Synoptic.NewSymbol(textsPack, A);
                    Synoptic.TextualConstant(I, step, alphaS, S, IBM);
                    latestS = alphaS;
                    latestText = S;
                }
                // Change the constant to a reference to the alphabetised one
                var refS = Synoptic.NewSymbol(pack, Str.Literal("ref_to_text"));
                Wiring.WireTo(refS, latestS);
                var val = InterValuePairs.SymbolicIn(InterPackage.Container(P), refS);
                ConstantInstruction.SetConstant(P, val);
                ConstantInstruction.SetType(P, InterTypes.Unchecked());
            }
        }
    }

    public static TextStream? TextQuotedHere(InterTreeNode P)
    {
        if (ConstantInstruction.ListFormat(P) == ConstantInstruction.ConstListFormatNone)
        {
            var val = ConstantInstruction.Constant(P);
            return InterValuePairs.ToText(Inode.Tree(P)!, val);
        }
        return null;
    }

    public static int Cmp(InaEntry E1, InaEntry E2)
    {
        var S1 = TextQuotedHere(E1.Node);
        var S2 = TextQuotedHere(E2.Node);
        return Str.Cmp(S1, S2);
    }
}
