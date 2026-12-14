// Ported from Inform 7, inter/pipeline-module: Chapter 4/Load Binary Kits Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// What the supervisor module asks the <c>load-binary-kits</c> stage to attach: a
/// kit's location, and the package in its tree to attach (upstream's
/// <c>attachment_instruction</c>).
/// </summary>
public sealed class AttachmentInstruction
{
    public Pathname? Location;
    public TextStream? AttachmentPoint;
}

/// <summary>
/// The <c>load-binary-kits</c> stage, which reads the Inter trees of kits and
/// attaches them to the main tree (upstream's <c>LoadBinaryKitsStage::</c>).
/// </summary>
public static class LoadBinaryKitsStage
{
    /// <summary>Upstream's <c>LoadBinaryKitsStage::new_requirement</c>.</summary>
    public static AttachmentInstruction NewRequirement(Pathname? P, TextStream? attach) =>
        new() { Location = P, AttachmentPoint = Str.Duplicate(attach) };

    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "load-binary-kits", Run, ParsingPipelines.NoStageArg, false);
    }

    public static bool Run(PipelineStep step)
    {
        var m = step.Pipeline.Module;
        var f = m.Foundation;
        var I = step.Ephemera.Tree!;
        foreach (var req in step.Ephemera.RequirementsList)
        {
            var sidecar = InterTree.New(m.Bytecode);

            // Load the Inter for the kit into the sidecar
            var A = m.GetArchitecture();
            if (A is null) f.Errors.Fatal("no -architecture given");
            var archFile = Architectures.CanonicalBinary(f, req.Location, A);
            if (!TextFiles.Exists(m.Foundation, archFile)) continue;
            if (BinaryInter.TestFile(m.Foundation, archFile)) BinaryInter.Read(sidecar, archFile);
            else TextualInter.Read(sidecar, archFile);

            // Look for duplicate definitions
            var sidecarConnectors = LargeScale.ConnectorsPackageIfItExists(sidecar);
            if (sidecarConnectors is not null)
            {
                var T = InterPackage.Scope(sidecarConnectors)!;
                foreach (var S in InterSymbolsTable.Symbols(T))
                {
                    if (!InterSymbol.IsSocket(S)) continue;
                    var defnName = InterSymbol.Identifier(S);
                    var rival = Wiring.FindSocket(I, defnName);
                    if (rival is null) continue;
                    var sidecarEnd = Wiring.CableEnd(S)!;
                    var rivalEnd = Wiring.CableEnd(rival)!;
                    if (!InterSymbol.GetFlag(rivalEnd, InterSymbol.PermitNameClashIsymf) &&
                        !SymbolAnnotation.GetB(rivalEnd, SymbolAnnotation.PrivateIann) &&
                        !SymbolAnnotation.GetB(sidecarEnd, SymbolAnnotation.PrivateIann))
                        ClashOfDefinitions(step, req, I, sidecar, T, S, defnName, sidecarEnd, rivalEnd);
                }
            }

            // Migrate the bulk of the code from the sidecar to the main tree
            var pack = InterPackage.FromUrl(sidecar, req.AttachmentPoint);
            if (pack is null)
            {
                f.WriteTo(f.StdErr, "sought attachment material at: %S\n", req.AttachmentPoint);
                InternalErrorException.Raise("unable to find attachment point package", "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w", 188);
            }
            Transmigration.Move(pack!, LargeScale.MainPackage(I)!, false);
        }
        Wiring.ConnectPlugsToSockets(I);
        return true;
    }

    /// <summary>Upstream's paragraph "A clash of definitions seems to have occurred".</summary>
    private static void ClashOfDefinitions(PipelineStep step, AttachmentInstruction req, InterTree I, InterTree sidecar,
        InterSymbolsTable T, InterSymbol S, TextStream? defnName, InterSymbol sidecarEnd, InterSymbol rivalEnd)
    {
        var m = step.Pipeline.Module;
        var f = m.Foundation;
        var da = m.Bytecode.InterConnectorsDA;
        f.LogIf(da, "Rival definitions of '%S':\ntree: $3\nkit: $3\n", defnName, rivalEnd, Wiring.CableEnd(S));
        int overrideIt = -1; // NOT_APPLICABLE
        var L = step.Pipeline.Ephemera.ReplacementsList[step.TreeArgument];
        foreach (var N in L)
            if (Str.Eq(N, defnName)) overrideIt = 1;
        var treeReplaces = Replaces(rivalEnd, Wiring.CableEnd(S)!);
        var kitReplaces = Replaces(Wiring.CableEnd(S)!, rivalEnd);
        if (treeReplaces) f.LogIf(da, "$3 replaces $3\n", rivalEnd, Wiring.CableEnd(S));
        if (kitReplaces) f.LogIf(da, "$3 replaces $3\n", Wiring.CableEnd(S), rivalEnd);
        if (treeReplaces && !kitReplaces) overrideIt = 1;
        if (!treeReplaces && kitReplaces) overrideIt = 0;
        if (overrideIt == -1)
        {
            var rVal = ConstantInstruction.EvaluateToInt(rivalEnd);
            var sVal = ConstantInstruction.EvaluateToInt(sidecarEnd);
            if (rVal == sVal && rVal != -1) overrideIt = 1;
        }
        if (overrideIt == 1)
        {
            // Override the new definition with the existing one
            if (!InterSymbolsTable.Unname(T, defnName))
                InternalErrorException.Raise("cannot strike socket name", "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w", 137);
            var plug = Wiring.Plug(sidecar, defnName);
            DealWithOriginal(step, SymbolAnnotation.GetB(rivalEnd, SymbolAnnotation.KeepingIann),
                sidecarEnd, sidecar, defnName);
            InterSymbol.Undefine(sidecarEnd);
            Wiring.WireTo(sidecarEnd, plug);
            f.LogIf(da, "After overriding the kit definition, we have:\n");
            f.LogIf(da, "Socket renamed as $3 ~~> $3\n", S, Wiring.CableEnd(S));
            f.LogIf(da, "A new plug $3\n", plug);
            f.LogIf(da, "Kit defn symbol $3 ~~> $3\n", sidecarEnd, Wiring.CableEnd(sidecarEnd));
        }
        else if (overrideIt == 0)
        {
            // Override the existing definition with the new one
            var mainConnectors = LargeScale.ConnectorsPackageIfItExists(I);
            if (mainConnectors is not null)
            {
                var MT = InterPackage.Scope(mainConnectors)!;
                if (!InterSymbolsTable.Unname(MT, defnName))
                    InternalErrorException.Raise("cannot strike socket name", "inter/pipeline-module/Chapter 4/Load Binary Kits Stage.w", 157);
            }
            var plug = Wiring.Plug(I, defnName);
            DealWithOriginal(step, SymbolAnnotation.GetB(sidecarEnd, SymbolAnnotation.KeepingIann),
                rivalEnd, I, defnName);
            Wiring.WireTo(rivalEnd, plug);
            Wiring.WireTo(plug, S);
            f.LogIf(da, "After overriding the tree definition, we have:\n");
            f.LogIf(da, "A new plug $3\n", plug);
            f.LogIf(da, "Tree defn symbol $3 ~~> $3\n", rivalEnd, Wiring.CableEnd(rivalEnd));
        }
        else if (!InterSymbol.GetFlag(rivalEnd, InterSymbol.MakeNameUniqueIsymf))
        {
            // Throw an error for the duplication
            f.Log("Rival definitions of '%S':\ntree: $3\nkit: $3\n", defnName, rivalEnd, Wiring.CableEnd(S));
            var E = Str.New();
            f.WriteTo(E, "found a second definition of the name '%S' when loading '%S'",
                defnName, req.AttachmentPoint);
            PipelineErrors.ErrorWith(m, step, "%S", E);
        }
    }

    private static void DealWithOriginal(PipelineStep step, bool keeping, InterSymbol S, InterTree sidecar,
        TextStream? defnName)
    {
        var m = step.Pipeline.Module;
        var f = m.Foundation;
        var da = m.Bytecode.InterConnectorsDA;
        if (keeping)
        {
            // Keep the original definition
            f.LogIf(da, "Keeping original definition of $3\n", S);
            var rname = Str.New();
            f.WriteTo(rname, "replaced`%S", defnName);
            var replaced = InterSymbolsTable.SymbolFromNameCreating(S.OwningTable, rname);
            var D = InterSymbol.Definition(S);
            InterSymbol.Define(replaced, D);
            if (Inode.Is(D, InterInstruction.ConstantIst))
            {
                D!.W.Instruction[ConstantInstruction.DefnConstIfld] = replaced.SymbolId;
            }
            else if (Inode.Is(D, InterInstruction.PackageIst))
            {
                D!.W.Instruction[PackageInstruction.DefnPackageIfld] = replaced.SymbolId;
            }
            else if (Inode.Is(D, InterInstruction.VariableIst))
            {
                D!.W.Instruction[VariableInstruction.DefnVarIfld] = replaced.SymbolId;
            }
            else
            {
                f.Log("\n***** Unable to keep this:\n");
                InterInstruction.WriteConstructTextAllowingNop(f.DebugLog, D!);
                f.Log("*****\n");
                PipelineErrors.ErrorWith(m, step,
                    "'keeping' is only for routines, global variables and constants, which '%S' is not",
                    defnName);
            }
            Wiring.SocketOnePerNameOnly(sidecar, rname, replaced);
        }
        else
        {
            // Destroy the original definition
            f.LogIf(da, "Destroying original definition of $3\n", S);
            InterSymbol.StrikeDefinition(S);
        }
    }

    /// <summary>
    /// Whether <paramref name="X"/> replaces <paramref name="Y"/>: if it is marked
    /// <c>+replacing</c> from anywhere, or from a package enclosing <paramref name="Y"/>.
    /// </summary>
    public static bool Replaces(InterSymbol X, InterSymbol Y)
    {
        var XRep = InterSymbol.GetReplacement(X);
        if (Str.Eq(XRep, Str.Literal("_"))) return true;
        var P = InterSymbolsTable.Package(Y.OwningTable);
        while (P is not null)
        {
            if (Str.Eq(XRep, InterPackage.Name(P))) return true;
            P = InterPackage.Parent(P);
        }
        return false;
    }
}
