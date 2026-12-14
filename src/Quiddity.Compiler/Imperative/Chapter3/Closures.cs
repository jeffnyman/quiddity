// Ported from Inform 7, imperative module: Chapter 3/Closures.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>default_closure_request</c>.</summary>
public sealed class DefaultClosureRequest : Allocated
{
    public InterName? ClosureIdentifier;
    public Kind? K;
}

public static partial class Closures
{
    public static InterName? Iname(CompilerModule cm, ConstantPhrase? cphr)
    {
        if (cphr!.CphrIname is null)
        {
            var idb = ToPhraseFamily.BodyOfConstant(cm, cphr);
            if (idb is null) InternalErrorException.Raise("cannot reconstruct phrase from cphr", "inform7/imperative-module/Chapter 3/Closures.w", 49);
            var P = Hierarchy.PackageWithin(cm, RuntimeModule.ClosuresHap,
                CompileImperativeDefn.RequestsPackage(cm, idb));
            cphr.CphrIname = Hierarchy.MakeInameIn(cm, RuntimeModule.ClosureDataHl, P);
        }
        return cphr.CphrIname;
    }

    public static void CompileClosures(CompilerModule cm)
    {
        foreach (var cphr in cm.Foundation.Memory.LoopOver<ConstantPhrase>())
        {
            var idb = ToPhraseFamily.BodyOfConstant(cm, cphr);
            if (idb is null) InternalErrorException.Raise("cannot reconstruct phrase from cphr", "inform7/imperative-module/Chapter 3/Closures.w", 64);
            ToPhraseFamily.Kind(cm, cphr);

            var iname = Iname(cm, cphr);
            var save = EmitArrays.BeginWord(cm, iname, cm.Kinds.KValue);

            RTKindIDs.StrongIDArrayEntry(cm, cphr.CphrKind);

            var RS = PhraseRequests.SimpleRequest(cm, idb, ToPhraseFamily.Kind(cm, cphr));
            EmitArrays.InameEntry(cm, RS);

            var name = Str.New();
            cm.Foundation.WriteTo(name, "%W", Nouns.NominativeSingular(cm.Linguistics, cphr.Name));
            EmitArrays.TextEntry(cm, name);

            EmitArrays.End(cm, save);

            if (Str.Len(cphr.InterAlias) > 0)
            {
                var P = InterNames.Location(iname);
                var conIname = Hierarchy.MakeInameIn(cm, RuntimeModule.PhraseAliasHl, P)!;
                InterNames.SetTranslation(conIname, cphr.InterAlias);
                Emit.InameConstant(cm, conIname, null, RS);
                InterNames.ClearFlag(conIname, InterSymbol.MakeNameUniqueIsymf);
                Hierarchy.MakeAvailable(cm, conIname);
            }
        }
    }

    public static void CompileDefaultClosure(CompilerModule cm, InterName? closureIdentifier, Kind? K)
    {
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "default closure for %u", K);
        var dcr = cm.Foundation.Memory.Create<DefaultClosureRequest>();
        dcr.ClosureIdentifier = closureIdentifier;
        dcr.K = K;
        Sequence.Queue(cm, CompilationAgent, dcr, desc);
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var dcr = (DefaultClosureRequest)t!.Data!;
        var P = RTKindConstructors.KindPackage(cm, dcr.K);
        var rname = Hierarchy.MakeInameIn(cm, RuntimeModule.DefaultClosureFnHl, P);

        var save = ImperativeFunctions.Begin(cm, rname);
        foreach (var v in new[] { "a", "b", "c", "d", "e", "f", "g", "h" })
            LocalVariables.NewOtherParameter(cm, Str.Literal(v));
        Quiddity.Kinds.Kinds.BinaryConstructionMaterial(dcr.K, out _, out var result);
        if (Quiddity.Kinds.Kinds.GetConstruct(result) != cm.Kinds.ConNil)
        {
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            if (KindsBehaviour.UsesBlockValues(cm.Kinds, result))
            {
                var iname = Hierarchy.Find(cm, KitHierarchy.CreatepvHl);
                EmitCode.Call(cm, iname);
                EmitCode.Down(cm);
                RTKindIDs.EmitStrongIDAsVal(cm, result);
                EmitCode.Up(cm);
            }
            else
            {
                if (DefaultValues.Val(cm, result, Wordings.EmptyWording, null) != 1)
                    EmitCode.ValNumber(cm, 0);
            }
            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);

        var arraySave = EmitArrays.BeginWord(cm, dcr.ClosureIdentifier, cm.Kinds.KValue);
        RTKindIDs.StrongIDArrayEntry(cm, dcr.K);
        EmitArrays.InameEntry(cm, rname);
        var DVT = Str.New();
        cm.Foundation.WriteTo(DVT, "default value of ");
        KindsTextual.Write(cm.Kinds, DVT, dcr.K);
        EmitArrays.TextEntry(cm, DVT);
        EmitArrays.End(cm, arraySave);
    }
}
