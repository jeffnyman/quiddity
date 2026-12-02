// Ported from Inform 7, inter/pipeline-module: Chapter 4/Make Identifiers Unique Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// The <c>make-identifiers-unique</c> stage, which gives unique translated names to
/// symbols which need them (upstream's <c>MakeIdentifiersUniqueStage::</c>).
/// </summary>
public static class MakeIdentifiersUniqueStage
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "make-identifiers-unique", RunPipelineStage, ParsingPipelines.NoStageArg, false);
    }

    /// <summary>Upstream's <c>uniqueness_count</c>.</summary>
    private sealed class UniquenessCount
    {
        public int Count;
    }

    private sealed class UniqueState
    {
        public FoundationModule Foundation = null!;
        public Dict D = null!;
    }

    public static bool RunPipelineStage(PipelineStep step)
    {
        var I = step.Ephemera.Tree!;
        var state = new UniqueState { Foundation = step.Pipeline.Module.Foundation, D = Dictionaries.New(16, false) };
        InterTree.Traverse(I, Visitor, state, null, 0);
        return true;
    }

    private static void Visitor(InterTree I, InterTreeNode P, object? vState)
    {
        var state = (UniqueState)vState!;
        if (!Inode.Is(P, InterInstruction.PackageIst)) return;
        var Q = PackageInstruction.AtThisHead(P);
        var ST = InterPackage.Scope(Q);
        foreach (var S in InterSymbolsTable.Symbols(ST))
        {
            if (Wiring.IsWired(S)) continue;
            if (Str.Len(InterSymbol.GetTranslate(S)) == 0)
            {
                var N = InterSymbol.Identifier(S);
                var lastTick = -1;
                for (var i = 0; i < Str.Len(N); i++)
                    if (Str.GetAt(N, i) == '`')
                        lastTick = i;
                if (lastTick >= 0)
                {
                    var T = Str.New();
                    state.Foundation.WriteTo(T, "NS_");
                    for (var i = lastTick + 1; i < Str.Len(N); i++)
                        Streams.PutC(Str.GetAt(N, i), T);
                    InterSymbol.SetTranslate(S, T);
                    InterSymbol.SetFlag(S, InterSymbol.MakeNameUniqueIsymf);
                }
            }
            if (InterSymbol.GetFlag(S, InterSymbol.MakeNameUniqueIsymf))
            {
                GiveUniqueTranslation(state, S);
                InterSymbol.ClearFlag(S, InterSymbol.MakeNameUniqueIsymf);
            }
            else if (SymbolAnnotation.GetB(S, SymbolAnnotation.PrivateIann))
            {
                GiveUniqueTranslation(state, S);
            }
        }
    }

    private static void GiveUniqueTranslation(UniqueState state, InterSymbol S)
    {
        var D = state.D;
        var N = InterSymbol.Trans(S);
        UniquenessCount U;
        var de = Dictionaries.Find(D, N);
        if (de is not null)
        {
            U = (UniquenessCount)Dictionaries.ValueForEntry(de)!;
        }
        else
        {
            U = new UniquenessCount { Count = 0 };
            Dictionaries.Create(D, N);
            Dictionaries.WriteValue(D, N, U);
        }
        U.Count++;
        var T = Str.New();
        state.Foundation.WriteTo(T, "%S_U%d", N, U.Count);
        InterSymbol.SetTranslate(S, T);
    }
}
