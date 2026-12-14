// Ported from Inform 7, runtime module: Chapter 4/Stored Action Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class StoredActionLiterals
{
    public static InterName? Default(CompilerModule cm)
    {
        var smallBlock = Enclosures.NewSmallBlockForConstant(cm);
        var save = EmitArrays.BeginUnchecked(cm, smallBlock);
        TheHeap.EmitBlockValueHeader(cm, cm.If.KStoredAction, 0, 6);
        EmitArrays.InameEntry(cm, RTActions.DoubleSharp(cm, ActionsPlugin.DefaultActionName(cm)));
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, cm.If.IYourself));
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);
        return smallBlock;
    }

    public static InterName? SmallBlock(CompilerModule cm, ExplicitAction? ea)
    {
        var KStoredAction = cm.If.KStoredAction;
        var KUnderstanding = cm.Kinds.KUnderstanding;
        if (KStoredAction is null) InternalErrorException.Raise("no stored action kind exists", "inform7/runtime-module/Chapter 4/Stored Action Literals.w", 49);
        var smallBlock = Enclosures.NewSmallBlockForConstant(cm);
        var save = EmitArrays.BeginUnchecked(cm, smallBlock);
        TheHeap.EmitBlockValueHeader(cm, KStoredAction, 0, 6);
        var an = ea!.Action;
        EmitArrays.InameEntry(cm, RTActions.DoubleSharp(cm, an));
        var requestBits = ea.Request != 0 ? 1 : 0;
        if (ea.FirstNoun is not null)
        {
            if (KUnderstanding is not null &&
                Rvalues.IsCONSTANTOfKind(cm, ea.FirstNoun, KUnderstanding) != 0)
            {
                requestBits |= 16;
                var iname = TextLiterals.ToValue(cm, Node.GetText(ea.FirstNoun));
                EmitArrays.InameEntry(cm, iname);
            }
            else CompileValues.ToArrayEntry(cm, ea.FirstNoun);
        }
        else
        {
            EmitArrays.NumericEntry(cm, 0);
        }
        if (ea.SecondNoun is not null)
        {
            if (KUnderstanding is not null &&
                Rvalues.IsCONSTANTOfKind(cm, ea.SecondNoun, KUnderstanding) != 0)
            {
                requestBits |= 32;
                var iname = TextLiterals.ToValue(cm, Node.GetText(ea.SecondNoun));
                EmitArrays.InameEntry(cm, iname);
            }
            else CompileValues.ToArrayEntry(cm, ea.SecondNoun);
        }
        else
        {
            EmitArrays.NumericEntry(cm, 0);
        }
        if (ea.Actor is not null)
            CompileValues.ToArrayEntry(cm, ea.Actor);
        else
            EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, cm.If.IYourself));
        EmitArrays.NumericEntry(cm, (uint)requestBits);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);
        return smallBlock;
    }
}
