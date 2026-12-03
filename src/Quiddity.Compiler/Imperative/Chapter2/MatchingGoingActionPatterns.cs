// Ported from Inform 7, imperative module: Chapter 2/Matching Going Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int NowhereCpmc = 26; // NOWHERE_CPMC
    public const int SomewhereCpmc = 27; // SOMEWHERE_CPMC
    public const int NotNowhereCpmc = 28; // NOT_NOWHERE_CPMC
    public const int NoDefinedCpmcValues = 28; // NO_DEFINED_CPMC_VALUES
}

public static partial class RTGoing
{
    public static int SetPatternMatchRequirements(CompilerModule cm, ActionPattern? ap, ref int cpm, int[] needed, ApClause?[] neededApoc)
    {
        int cpmCount = cpm;
        if (GoingPlugin.GoingNowhere(cm, ap) != 0)
            RTActionPatterns.CpmcNeeded(ref cpmCount, needed, neededApoc, ImperativeModule.NowhereCpmc, null);
        else if (GoingPlugin.GoingSomewhere(cm, ap) != 0)
            RTActionPatterns.CpmcNeeded(ref cpmCount, needed, neededApoc, ImperativeModule.SomewhereCpmc, null);
        else if (GoingPlugin.NeedToCheckDestinationExists(cm, ap) != 0)
            RTActionPatterns.CpmcNeeded(ref cpmCount, needed, neededApoc, ImperativeModule.NotNowhereCpmc, null);
        cpm = cpmCount;
        return 0;
    }

    public static int CompilePatternMatchClause(CompilerModule cm, ActionPattern? ap, int cpmc)
    {
        var nve = RTVariables.NveFromMstack(cm, GoingPlugin.Id(cm), 1, 1);
        switch (cpmc)
        {
            case ImperativeModule.NowhereCpmc:
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                RTVariables.CompileNVEAsVal(cm, null, nve);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
                return 1;
            case ImperativeModule.NotNowhereCpmc:
                EmitCode.Inv(cm, Primitives.NeBip);
                EmitCode.Down(cm);
                RTVariables.CompileNVEAsVal(cm, null, nve);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
                return 1;
            case ImperativeModule.SomewhereCpmc:
                {
                    var somewhere = Specifications.FromKind(cm, cm.If.KRoom);
                    RTActionPatterns.VariableMatchesSpecification(cm,
                        TemporaryVariables.FromNve(cm, nve, cm.Kinds.KObject),
                        somewhere, cm.Kinds.KObject, 0);
                    return 1;
                }
        }
        return 0;
    }
}
