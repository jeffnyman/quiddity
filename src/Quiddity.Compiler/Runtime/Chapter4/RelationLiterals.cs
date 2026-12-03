// Ported from Inform 7, runtime module: Chapter 4/Relation Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Runtime;

public static partial class RelationLiterals
{
    public static InterName? Default(CompilerModule cm, Kind? K)
    {
        var smallBlock = Enclosures.NewSmallBlockForConstant(cm);
        var save = EmitArrays.BeginUnchecked(cm, smallBlock);
        TheHeap.EmitBlockValueHeader(cm, K, 0, 34);
        EmitArrays.NullEntry(cm);
        EmitArrays.NullEntry(cm);
        var DVT = Str.New();
        cm.Foundation.WriteTo(DVT, "anonymous "); KindsTextual.Write(cm.Kinds, DVT, K);
        EmitArrays.TextEntry(cm, DVT);
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RuntimeModule.TtfSumHl));
        EmitArrays.NumericEntry(cm, 7);
        RTKindIDs.StrongIDArrayEntry(cm, K);
        var EK = QKinds.UnaryConstructionMaterial(K);
        if (KindsBehaviour.UsesBlockValues(cm.Kinds, EK))
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, KitHierarchy.HashlistrelationhandlerHl));
        else
            EmitArrays.InameEntry(cm, Hierarchy.Find(cm, KitHierarchy.DoublehashsetrelationhandlerHl));
        EmitArrays.TextEntry(cm, Str.Literal("an anonymous relation"));
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.NumericEntry(cm, 0);
        for (var i = 0; i < 24; i++) EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);
        return smallBlock;
    }
}
