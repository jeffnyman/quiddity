// Ported from Inform 7, inter/pipeline-module: Chapter 4/Reconcile Verbs Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Final;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// The <c>reconcile-verbs</c> stage, which resolves clashes between command verbs
/// defined in different compilation units (upstream's <c>ReconcileVerbsStage::</c>).
/// </summary>
public static class ReconcileVerbsStage
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "reconcile-verbs", Run, ParsingPipelines.NoStageArg, false);
    }

    public static bool Run(PipelineStep step)
    {
        var f = step.Pipeline.Module.Foundation;
        var I = step.Ephemera.Tree!;
        var observedVerbs = Dictionaries.New(1024, true);
        var VL = new List<InterTreeNode>();
        InterTree.Traverse(I, Visitor, VL, null, (int)InterInstruction.ConstantIst);
        // Attend to the command verb definitions, non-meta ones first
        foreach (var P in VL)
            if (!VanillaIF.IsVerbMeta(P))
                AttendToVerb(f, I, P, observedVerbs);
        foreach (var P in VL)
            if (VanillaIF.IsVerbMeta(P))
                AttendToVerb(f, I, P, observedVerbs);
        return true;
    }

    private static void Visitor(InterTree I, InterTreeNode P, object? vVL)
    {
        var VL = (List<InterTreeNode>)vVL!;
        if (ConstantInstruction.ListFormat(P) == ConstantInstruction.ConstListFormatGrammar)
            VL.Add(P);
    }

    private static void AttendToVerb(FoundationModule f, InterTree I, InterTreeNode P, Dict observedVerbs)
    {
        if (ConstantInstruction.ListLen(P) <= 0) return;
        var val = ConstantInstruction.ListEntry(P, 0);
        if (VanillaIF.IsVerbMeta(P)) val = ConstantInstruction.ListEntry(P, 1);
        if (InterValuePairs.IsDword(val))
        {
            var wordText = InterValuePairs.ToDictionaryWord(I, val);
            if (Dictionaries.Find(observedVerbs, wordText) is not null)
            {
                var nv = Str.New();
                f.WriteTo(nv, "!%S", wordText);
                Str.Clear(wordText);
                Str.Copy(wordText, nv);
            }
            Dictionaries.Create(observedVerbs, wordText);
        }
    }
}
