// Ported from Inform 7, runtime module: Chapter 4/Version Number Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class VersionNumberLiterals
{
    public static InterName? Default(CompilerModule cm)
    {
        var smallBlock = Enclosures.NewSmallBlockForConstant(cm);
        var save = EmitArrays.BeginUnchecked(cm, smallBlock);
        TheHeap.EmitBlockValueHeader(cm, cm.Kinds.KVersionNumber, 0, 3);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);
        return smallBlock;
    }

    public static InterName? SmallBlock(CompilerModule cm, SemanticVersionNumber V)
    {
        if (cm.Kinds.KVersionNumber is null) InternalErrorException.Raise("no version number kind exists", "inform7/runtime-module/Chapter 4/Version Number Literals.w", 41);
        var smallBlock = Enclosures.NewSmallBlockForConstant(cm);
        var save = EmitArrays.BeginUnchecked(cm, smallBlock);
        TheHeap.EmitBlockValueHeader(cm, cm.Kinds.KVersionNumber, 0, 3);
        for (var s = 0; s < 3; s++)
        {
            var v = V.VersionNumbers[s];
            if (v != -1) EmitArrays.NumericEntry(cm, unchecked((uint)v));
            else EmitArrays.NumericEntry(cm, 0);
        }
        EmitArrays.End(cm, save);
        return smallBlock;
    }
}
