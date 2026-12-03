// Ported from Inform 7, runtime module: Chapter 6/The Player.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTPlayer
{
    public static void CompileGenericConstants(CompilerModule cm)
    {
        InitialSituationDefine(cm, RuntimeModule.PlayerObjectInisHl, 0);
        InitialSituationDefine(cm, RuntimeModule.StartObjectInisHl, 1);
        InitialSituationDefine(cm, RuntimeModule.StartRoomInisHl, 2);
        InitialSituationDefine(cm, RuntimeModule.StartTimeInisHl, 3);
        InitialSituationDefine(cm, RuntimeModule.StartBeatInisHl, 4);
        InitialSituationDefine(cm, RuntimeModule.DoneInisHl, 5);
    }

    public static void InitialSituation(CompilerModule cm)
    {
        var ifm = cm.If;
        var iname = Hierarchy.Find(cm, RuntimeModule.InitialsituationHl);
        var save = EmitArrays.BeginWord(cm, iname, cm.Kinds.KValue);
        RTVariables.InitialValueAsArrayEntry(cm, ifm.PlayerVar);
        if (ifm.StartObject is null) EmitArrays.NumericEntry(cm, 0);
        else EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, ifm.StartObject));
        if (ifm.StartRoom is null) EmitArrays.NumericEntry(cm, 0);
        else EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, ifm.StartRoom));
        RTVariables.InitialValueAsArrayEntry(cm, ifm.TimeOfDayVar);
        RTDialogueBeats.CompileStartingBeatEntry(cm);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);
        Hierarchy.MakeAvailable(cm, iname);
    }

    public static void InitialSituationDefine(CompilerModule cm, int id, int val)
    {
        var iname = Hierarchy.Find(cm, id);
        // upstream begins an array here which it never ends
        EmitArrays.BeginWord(cm, iname, cm.Kinds.KValue);
        Emit.NumericConstant(cm, iname, unchecked((uint)val));
        Hierarchy.MakeAvailable(cm, iname);
    }

    public static void PlayerSchema(CompilerModule cm, NonlocalVariable? nlv) =>
        RTVariables.SetWriteSchema(cm, nlv, Str.Literal("ChangePlayer(*2)"));
}
