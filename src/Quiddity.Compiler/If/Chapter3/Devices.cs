// Ported from Inform 7, if module: Chapter 3/Devices.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public Kind? KDevice; // K_device
}

public sealed partial class IFNonterminals
{
    private int NotableDeviceKindsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class PLDevices
{
    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)NewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug, (Func<CompilerModule, int, int>)IFCompleteModel);
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableDeviceKinds, W) != 0)
        {
            cm.If.KDevice = newBase;
            return 1;
        }
        return 0;
    }

    public static int IFCompleteModel(CompilerModule cm, int stage)
    {
        if (stage == KnowledgeModule.WorldStageIii)
        {
            var pSwitchable = EitherOrProperties.NewNameless(cm, Str.Literal("switchable"));
            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
                if (Instances.OfKind(cm, I, cm.If.KDevice) != 0)
                    EitherOrProperties.Assert(cm,
                        pSwitchable, Instances.AsSubject(cm, I), 1, Certainty.CertainCe);
        }
        return 0;
    }
}
