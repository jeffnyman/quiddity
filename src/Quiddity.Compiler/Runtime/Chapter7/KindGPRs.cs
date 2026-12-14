// Ported from Inform 7, runtime module: Chapter 7/Kind GPRs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Compiler.Runtime.RuntimeModule;
using KH = Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

public static partial class KindGPRs
{
    // Upstream's "Save word number".
    private static void SaveWordNumber(CompilerModule cm, GprKit kit)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, cm.Kinds.KValue, kit.OriginalWnS);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KH.WnHl));
        EmitCode.Up(cm);
    }

    // Upstream's "Reset word number".
    private static void ResetWordNumber(CompilerModule cm, GprKit kit)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KH.WnHl));
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, kit.OriginalWnS);
        EmitCode.Up(cm);
    }

    // Upstream's "Fail the token".
    private static void FailTheToken(CompilerModule cm)
    {
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KH.GprFailHl));
        EmitCode.Up(cm);
    }

    // Upstream's "Compile body of kind GPR".
    private static void CompileBodyOfKindGPR(CompilerModule cm, GprKit kit, CommandGrammar cg)
    {
        GPRs.AddStandardVars(cm, kit);
        SaveWordNumber(cm, kit);
        RTCommandGrammars.CompileForValueGPR(cm, kit, cg);
    }

    // Upstream's "Match any grammar for the kind".
    private static void MatchAnyGrammar(CompilerModule cm, GprKit kit, Kind? K)
    {
        var cg = CommandGrammars.GetParsingGrammar(cm, K);
        if (cg is not null)
        {
            RTCommandGrammars.CompileForValueGPR(cm, kit, cg);
            ResetWordNumber(cm, kit);
        }
    }

    public static void Number(CompilerModule cm)
    {
        var iname = Hierarchy.Find(cm, DecimalTokenInnerHl);
        var save = ImperativeFunctions.Begin(cm, iname);
        var kit = GPRs.NewKit(cm);
        GPRs.AddOriginalVar(cm, kit);
        var cg = CommandGrammars.GetParsingGrammar(cm, cm.Kinds.KNumber);
        if (cg is not null) CompileBodyOfKindGPR(cm, kit, cg);
        FailTheToken(cm);
        ImperativeFunctions.End(cm, save);
        Hierarchy.MakeAvailable(cm, iname);
    }

    public static void Time(CompilerModule cm)
    {
        var iname = Hierarchy.Find(cm, TimeTokenInnerHl);
        var save = ImperativeFunctions.Begin(cm, iname);
        var kit = GPRs.NewKit(cm);
        GPRs.AddOriginalVar(cm, kit);
        var K = TimesOfDay.Kind(cm);
        if (K is not null)
        {
            var cg = CommandGrammars.GetParsingGrammar(cm, K);
            if (cg is not null) CompileBodyOfKindGPR(cm, kit, cg);
        }
        FailTheToken(cm);
        ImperativeFunctions.End(cm, save);
        Hierarchy.MakeAvailable(cm, iname);
    }

    public static void TruthState(CompilerModule cm)
    {
        var iname = Hierarchy.Find(cm, TruthStateTokenInnerHl);
        var save = ImperativeFunctions.Begin(cm, iname);
        var kit = GPRs.NewKit(cm);
        GPRs.AddOriginalVar(cm, kit);
        var cg = CommandGrammars.GetParsingGrammar(cm, cm.Kinds.KTruthState);
        if (cg is not null) CompileBodyOfKindGPR(cm, kit, cg);
        FailTheToken(cm);
        ImperativeFunctions.End(cm, save);
        Hierarchy.MakeAvailable(cm, iname);
    }

    public static void QuasinumericalAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var K = (Kind)t!.Data!;
        if (RTKindConstructors.GPRProvidedByKit(cm, K) != 0) return;
        if (!KindsBehaviour.IsQuasinumerical(cm.Kinds, K)) InternalErrorException.Raise("miscall", "inform7/runtime-module/Chapter 7/Kind GPRs.w", 85);
        var iname = RTKindConstructors.GPRIname(cm, K, 0);
        var save = ImperativeFunctions.Begin(cm, iname);
        var kit = GPRs.NewKit(cm);
        GPRs.AddOriginalVar(cm, kit);
        GPRs.AddStandardVars(cm, kit);
        GPRs.AddLPVars(cm, kit);
        SaveWordNumber(cm, kit);
        SaveWordNumber(cm, kit);
        MatchAnyGrammar(cm, kit, K);
        for (var lp = LiteralPatterns.ListOfLiteralForms(cm, K); lp is not null; lp = lp.NextForThisKind)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, cm.Kinds.KValue, kit.RvS);
            EmitCode.Call(cm, RTLiteralPatterns.ParseFnIname(cm, lp, 1));
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, kit.RvS);
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KH.GprNumberHl));
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, kit.RvS);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            ResetWordNumber(cm, kit);
        }
        FailTheToken(cm);
        ImperativeFunctions.End(cm, save);
    }

    public static void EnumerationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var K = (Kind)t!.Data!;
        if (RTKindConstructors.GPRProvidedByKit(cm, K) != 0) return;
        if (!KindsBehaviour.IsAnEnumeration(cm.Kinds, K)) InternalErrorException.Raise("miscall", "inform7/runtime-module/Chapter 7/Kind GPRs.w", 156);
        // Compile the GPR for an enumeration
        {
            var iname = RTKindConstructors.GPRIname(cm, K, 0);
            var save = ImperativeFunctions.Begin(cm, iname);
            var kit = GPRs.NewKit(cm);
            GPRs.AddOriginalVar(cm, kit);
            GPRs.AddStandardVars(cm, kit);
            SaveWordNumber(cm, kit);
            MatchAnyGrammar(cm, kit, K);
            ParseInstanceNames(cm, kit, K);
            FailTheToken(cm);
            ImperativeFunctions.End(cm, save);
        }
        // Compile the instance GPR for an enumeration
        {
            var iname = RTKindConstructors.InstanceGPRIname(cm, K, 0);
            var save = ImperativeFunctions.Begin(cm, iname);
            var kit = GPRs.NewKit(cm);
            GPRs.AddInstanceVar(cm, kit);
            GPRs.AddOriginalVar(cm, kit);
            GPRs.AddStandardVars(cm, kit);
            kit.GVISVALUEInstanceMode = 1;
            SaveWordNumber(cm, kit);
            MatchAnyGrammar(cm, kit, K);
            ParseInstanceNames(cm, kit, K);
            FailTheToken(cm);
            ImperativeFunctions.End(cm, save);
        }
    }

    // Upstream's "Parse the names of the instances": longest names first.
    private static void ParseInstanceNames(CompilerModule cm, GprKit kit, Kind? K)
    {
        var nextLabel = 1;

        var longest = 0;
        foreach (var I in Instances.LoopOverInstances(cm, K))
        {
            var NW = Instances.GetNameInPlay(cm, I, 0);
            var L = Wordings.Length(NW);
            if (L > longest) longest = L;
        }
        for (var len = longest; len >= 1; len--)
        {
            foreach (var I in Instances.LoopOverInstances(cm, K))
            {
                var NW = Instances.GetNameInPlay(cm, I, 0);
                if (Wordings.Length(NW) == len)
                {
                    if (kit.GVISVALUEInstanceMode != 0)
                    {
                        EmitCode.Inv(cm, Primitives.IfBip);
                        EmitCode.Down(cm);
                        EmitCode.Inv(cm, Primitives.EqBip);
                        EmitCode.Down(cm);
                        EmitCode.ValSymbol(cm, cm.Kinds.KValue, kit.InstanceS);
                        EmitCode.ValIname(cm, cm.Kinds.KValue, RTInstances.ValueIname(cm, I));
                        EmitCode.Up(cm);
                        EmitCode.Code(cm);
                        EmitCode.Down(cm);
                        MatchInstanceName(cm, I, NW, ref nextLabel);
                        FailTheToken(cm);
                        EmitCode.Up(cm);
                        EmitCode.Up(cm);
                    }
                    else
                    {
                        MatchInstanceName(cm, I, NW, ref nextLabel);
                        ResetWordNumber(cm, kit);
                    }
                }
            }
        }
    }

    // Upstream's "Parse the name of this instance".
    private static void MatchInstanceName(CompilerModule cm, Instance I, Wording NW, ref int nextLabel)
    {
        var KV = cm.Kinds.KValue;
        var L = Str.New();
        cm.Foundation.WriteTo(L, ".Failed_%d", nextLabel++);
        var failureLabel = EmitCode.ReserveLabel(cm, L);

        for (var k = Wordings.FirstWn(NW); k >= 0 && k <= Wordings.LastWn(NW); k++)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.NeBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, KH.NextwordstoppedHl));
            var W = Str.New();
            cm.Foundation.WriteTo(W, "%N", k);
            EmitCode.ValDword(cm, W);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.JumpBip);
            EmitCode.Down(cm);
            EmitCode.Lab(cm, failureLabel);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, KV, Hierarchy.Find(cm, KH.ParsedNumberHl));
        EmitCode.ValIname(cm, KV, RTInstances.ValueIname(cm, I));
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.GprNumberHl));
        EmitCode.Up(cm);

        EmitCode.PlaceLabel(cm, failureLabel);
    }
}
