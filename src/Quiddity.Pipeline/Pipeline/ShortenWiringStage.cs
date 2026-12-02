// Ported from Inform 7, inter/pipeline-module: Chapter 4/Shorten Wiring Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// The <c>shorten-wiring</c> stage, which reports loose plugs, shortens chains of
/// wiring, and removes plugs and sockets no longer needed (upstream's <c>ShortenWiringStage::</c>).
/// </summary>
public static class ShortenWiringStage
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "shorten-wiring", Run, ParsingPipelines.NoStageArg, false);
    }

    /// <summary>Upstream's <c>plug_inspection_state</c>.</summary>
    private sealed class PlugInspectionState
    {
        public FoundationModule Foundation = null!;
        public Dict BadPlugs = null!;
        public readonly List<TextStream?> BadPlugNames = [];
    }

    public static bool Run(PipelineStep step)
    {
        var m = step.Pipeline.Module;
        var f = m.Foundation;
        var I = step.Ephemera.Tree!;

        // Shorten the wiring and report loose plugs
        var state = new PlugInspectionState { Foundation = f, BadPlugs = Dictionaries.New(16, false) };
        InterTree.Traverse(I, Visitor, state, null, (int)InterInstruction.PackageIst);
        if (state.BadPlugNames.Count > 0)
        {
            var stringUsed = false;
            var NS = Str.New();
            foreach (var N in state.BadPlugNames)
            {
                if (Str.Len(NS) > 0) f.WriteTo(NS, ", ");
                f.WriteTo(NS, "%S", N);
                if (Str.EqInsensitive(N, Str.Literal("string"))) stringUsed = true;
            }
            if (stringUsed)
                f.WriteTo(NS, " (did you try to use the unsupported Inform 6 'String' directive?)");
            if (state.BadPlugNames.Count == 1)
                PipelineErrors.ErrorWith(m, step, "unable to find definition for the name: %S", NS);
            else
                PipelineErrors.ErrorWith(m, step, "unable to find definitions for the following name(s): %S", NS);
            return false;
        }

        var connectors = LargeScale.ConnectorsPackageIfItExists(I);
        if (connectors is not null)
        {
            // Remove the now unnecessary plugs and sockets
            var ST = InterPackage.Scope(connectors);
            foreach (var S in InterSymbolsTable.Symbols(ST))
                if (InterSymbol.IsPlug(S) && Wiring.HasNoIncomingConnections(S))
                    InterSymbolsTable.RemoveSymbol(S);
            foreach (var S in InterSymbolsTable.Symbols(ST))
                if (InterSymbol.IsSocket(S) && Wiring.HasNoIncomingConnections(S))
                    InterSymbolsTable.RemoveSymbol(S);
        }
        return true;
    }

    private static void Visitor(InterTree I, InterTreeNode P, object? vState)
    {
        var state = (PlugInspectionState)vState!;
        var Q = PackageInstruction.AtThisHead(P);
        var ST = InterPackage.Scope(Q);
        foreach (var S in InterSymbolsTable.Symbols(ST))
        {
            var E = Wiring.CableEnd(S);
            if (S != E)
            {
                Wiring.ShortenWiring(S);
                if (Wiring.IsLoosePlug(E))
                {
                    // This is an error, because a loose plug has been used
                    var N = Wiring.NameSoughtByLoosePlug(E);
                    state.Foundation.Log("Loose plug found: $3 ~~> $3: was $3\n", S, Wiring.CableEnd(S), E);
                    if (Dictionaries.Find(state.BadPlugs, N) is null)
                    {
                        Dictionaries.Create(state.BadPlugs, N);
                        state.BadPlugNames.Add(N);
                    }
                }
            }
        }
    }
}
