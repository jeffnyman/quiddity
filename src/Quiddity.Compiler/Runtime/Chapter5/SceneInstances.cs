// Ported from Inform 7, runtime module: Chapter 5/Scene Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

/// <summary>To compile run-time support for scenes (upstream's <c>RTScenes::</c>).</summary>
public static partial class RTScenes
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Scene Instances.w";

    public static void CompileExtra(CompilerModule cm, Instance? I)
    {
        if ((cm.If.KScene is not null) && (Instances.OfKind(cm, I, cm.If.KScene) != 0))
        {
            var sc = Scenes.FromNamedConstant(cm, I)!;
            var pack = RTInstances.Package(cm, I);
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsSceneMdHl, 1);
            if (Scenes.IsEntireGame(cm, I) != 0)
                Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsEntireGameMdHl, 1);
            if (sc.StartOfPlay != 0)
                Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceSceneStartsMdHl, 1);
            else if (sc.Ends[0].AnchorCondition is not null)
                Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceSceneStartsOnConditionMdHl, 1);
            if (sc.Ends[0].AsBeat is not null)
                Hierarchy.ApplyMetadataFromIname(cm, pack,
                    InstanceSceneStartsOnBeatMdHl, RTDialogueBeats.Iname(cm, sc.Ends[0].AsBeat));
            if (sc.Ends[1].AsBeat is not null)
                Hierarchy.ApplyMetadataFromIname(cm, pack,
                    InstanceSceneEndsOnBeatMdHl, RTDialogueBeats.Iname(cm, sc.Ends[1].AsBeat));
            var subj = Instances.AsSubject(cm, sc.AsInstance);
            if (PropertyInferences.EitherOrState(cm, subj, cm.If.PRecurring) > Certainty.UnknownCe)
                Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceSceneRecursMdHl, 1);
            var waysToEnd = 0;
            for (var e = 1; e < sc.NoEnds; e++)
            {
                if (sc.Ends[e].AsBeat is not null) waysToEnd++;
                if (sc.Ends[e].AnchorConnectors is not null) waysToEnd++;
                if (sc.Ends[e].AnchorCondition is not null) waysToEnd++;
            }
            if (waysToEnd == 0)
                Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceSceneNeverEndsMdHl, 1);

            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "scene change fn for "); Instances.Write(cm, desc, I);
            Sequence.Queue(cm, ChangeCompilationAgent, sc, desc);
            var desc2 = Str.New();
            // Upstream writes the instance's name to desc here, not desc2
            cm.Foundation.WriteTo(desc2, "scene status fn for "); Instances.Write(cm, desc, I);
            Sequence.Queue(cm, StatusCompilationAgent, sc, desc2);

            for (var e = 0; e < sc.NoEnds; e++)
            {
                var EP = Hierarchy.PackageWithin(cm, SceneEndsHap, pack);
                Hierarchy.ApplyMetadataFromRawWording(cm, EP, SceneEndNameMdHl, sc.Ends[e].EndNames);
                Hierarchy.ApplyMetadataFromNumber(cm, EP, SceneEndAtMdHl,
                    (uint)Wordings.FirstWn(Node.GetText(sc.Ends[e].AnchorConditionSet)));
                Hierarchy.ApplyMetadataFromRawWording(cm, EP, SceneEndConditionMdHl,
                    Node.GetText(sc.Ends[e].AnchorCondition));
                Hierarchy.ApplyMetadataFromIname(cm, EP, SceneEndRulebookMdHl,
                    RTRulebooks.IdIname(cm, sc.Ends[e].EndRulebook));
                for (var scon = sc.Ends[e].AnchorConnectors; scon is not null; scon = scon.Next)
                {
                    var CP = Hierarchy.PackageWithin(cm, SceneConnectorsHap, EP);
                    Hierarchy.ApplyMetadataFromIname(cm, CP, SceneConnectorToMdHl,
                        RTInstances.ValueIname(cm, scon.ConnectTo!.AsInstance));
                    Hierarchy.ApplyMetadataFromNumber(cm, CP, SceneConnectorEndMdHl, (uint)scon.End);
                    Hierarchy.ApplyMetadataFromNumber(cm, CP, SceneConnectorAtMdHl,
                        (uint)Wordings.FirstWn(Node.GetText(scon.WhereSaid)));
                }
            }
        }
    }

    // LOOKUP(array, sc->allocation_id), as a value
    private static void Lookup(CompilerModule cm, Kind? K, int hl, Scene sc)
    {
        EmitCode.Inv(cm, Primitives.LookupBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, K, Hierarchy.Find(cm, hl));
        EmitCode.ValNumber(cm, (uint)sc.AllocationId);
        EmitCode.Up(cm);
    }

    public static void ChangeCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var sc = (Scene)t!.Data!;
        var pack = RTInstances.Package(cm, sc.AsInstance);
        var iname = Hierarchy.MakeInameIn(cm, SceneChangeFnHl, pack);
        var save = ImperativeFunctions.Begin(cm, iname);
        var chS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("ch"), Str.Literal("flag: change made"));

        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        Lookup(cm, cm.Kinds.KObject, SceneStatusHl, sc);
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        for (var end = sc.NoEnds - 1; end >= 1; end--)
            TestSceneEnd(cm, sc, end, chS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        Lookup(cm, cm.Kinds.KObject, SceneStatusHl, sc);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        TestSceneEnd(cm, sc, 0, chS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Rfalse(cm);
        ImperativeFunctions.End(cm, save);
        var mdIname = Hierarchy.MakeInameIn(cm, InstanceScfMdHl, pack);
        Emit.InameConstant(cm, mdIname, cm.Kinds.KValue, iname);
    }

    public static void TestSceneEnd(CompilerModule cm, Scene? sc, int end, InterSymbol? chS)
    {
        if ((end == 0) && (sc!.StartOfPlay != 0))
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.BitwiseandBip);
            EmitCode.Down(cm);
            Lookup(cm, cm.Kinds.KObject, SceneEndingsHl, sc);
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            CompileSceneEnd(cm, sc, 0);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        var S = sc!.Ends[end].AnchorCondition;
        if (S is not null)
        {
            // Reparse the scene end condition in this new context
            cm.Syntax.CurrentSentence = sc.Ends[end].AnchorConditionSet;
            if (Node.Is(S, NodeType.UnknownNt))
            {
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SCondition, Node.GetText(S)) != 0)
                    S = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                sc.Ends[end].AnchorCondition = S;
            }
            if (Node.Is(S, NodeType.UnknownNt))
            {
                cm.Foundation.Log("Condition: $P\n", S);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_ScenesBadCondition", SectionFile, 207),
                    "'begins when' and 'ends when' must be followed by a condition",
                    "which this does not seem to be, or else 'when play begins', 'when play ends', " +
                    "'when S begins', or 'when S ends', where S is the name of any scene.");
                return;
            }
            if (Dash.CheckCondition(cm, S) == 0) return;

            // Compile code to test the scene end condition
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            cm.Syntax.CurrentSentence = sc.Ends[end].AnchorConditionSet;
            CompileValues.ToCodeValOfKind(cm, S, cm.Kinds.KTruthState);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, cm.Kinds.KValue, chS);
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
            CompileSceneEnd(cm, sc, end);
            EmitCode.Rtrue(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        var db = sc.Ends[end].AsBeat;
        if (db is not null)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            if (end == 0)
            {
                EmitCode.Call(cm, Hierarchy.Find(cm, DirectorBeatBeingPerformedHl));
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, cm.Kinds.KValue, RTDialogueBeats.Iname(cm, sc.Ends[end].AsBeat));
                EmitCode.Up(cm);
            }
            else if (end == 1)
            {
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                EmitCode.Call(cm, Hierarchy.Find(cm, DirectorBeatBeingPerformedHl));
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, cm.Kinds.KValue, RTDialogueBeats.Iname(cm, sc.Ends[end].AsBeat));
                EmitCode.Up(cm);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
            }
            else InternalErrorException.Raise("only ends 0 and 1 can be tied to a beat", "inform7/runtime-module/Chapter 5/Scene Instances.w", 258);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, cm.Kinds.KValue, chS);
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
            CompileSceneEnd(cm, sc, end);
            EmitCode.Rtrue(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    public static void CompileSceneEnd(CompilerModule cm, Scene? sc, int end)
    {
        foreach (var sc2 in cm.Foundation.Memory.LoopOver<Scene>()) sc2.Marker = 0;
        CompileSceneEndR(cm, sc, end);
    }

    private static void DebuggingMessage(CompilerModule cm, Scene sc, int end)
    {
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, DebugScenesHl));
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        var OUT = Str.New();
        var f = cm.Foundation;
        f.WriteTo(OUT, "[Scene '");
        if (sc.AsInstance is not null) f.WriteTo(OUT, "%+W", Instances.GetName(cm, sc.AsInstance, 0));
        f.WriteTo(OUT, "' ");
        if (end == 0) f.WriteTo(OUT, "begins"); else f.WriteTo(OUT, "ends");
        if (end >= 2) f.WriteTo(OUT, " %+W", sc.Ends[end].EndNames);
        f.WriteTo(OUT, "]\n");
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, OUT);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void StoreStatus(CompilerModule cm, Scene sc, uint v)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.Reference(cm);
        EmitCode.Down(cm);
        Lookup(cm, cm.Kinds.KValue, SceneStatusHl, sc);
        EmitCode.Up(cm);
        EmitCode.ValNumber(cm, v);
        EmitCode.Up(cm);
    }

    private static void UpdateStatus(CompilerModule cm, Scene sc, int end, int ix)
    {
        if (end == 0)
        {
            StoreStatus(cm, sc, 1);
        }
        else
        {
            EmitCode.Inv(cm, Primitives.IfelseBip);
            EmitCode.Down(cm);
            var iname = Hierarchy.Find(cm, GpropertyHl);
            EmitCode.Call(cm, iname);
            EmitCode.Down(cm);
            RTKindIDs.EmitWeakIDAsVal(cm, cm.If.KScene);
            EmitCode.ValNumber(cm, (uint)(ix + 1));
            EmitCode.ValIname(cm, cm.Kinds.KValue, RTProperties.Iname(cm, cm.If.PRecurring));
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            StoreStatus(cm, sc, 0);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            StoreStatus(cm, sc, 2);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    private static void RunRulebooks(CompilerModule cm, Scene sc, int end)
    {
        if (end == 0)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, FollowrulebookHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WhenSceneBeginsHl));
            EmitCode.ValNumber(cm, (uint)(sc.AllocationId + 1));
            EmitCode.Up(cm);
        }
        EmitCode.Call(cm, Hierarchy.Find(cm, FollowrulebookHl));
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, RTRulebooks.IdIname(cm, sc.Ends[end].EndRulebook));
        EmitCode.Up(cm);
        if (end == 1)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, FollowrulebookHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, WhenSceneEndsHl));
            EmitCode.ValNumber(cm, (uint)(sc.AllocationId + 1));
            EmitCode.Up(cm);
        }
        if ((end == 0) && (sc.Ends[0].AsBeat is not null))
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, DirectorPerformTiedBeatHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KValue, RTDialogueBeats.Iname(cm, sc.Ends[0].AsBeat));
            EmitCode.Up(cm);
        }
    }

    private static void StoreAtLookup(CompilerModule cm, InterName? array, Scene sc)
    {
        EmitCode.Reference(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.LookupBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, array);
        EmitCode.ValNumber(cm, (uint)sc.AllocationId);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void UpdateHistory(CompilerModule cm, Scene sc, int end)
    {
        var sarr = Hierarchy.Find(cm, SceneEndedHl);
        if (end == 0) sarr = Hierarchy.Find(cm, SceneStartedHl);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        StoreAtLookup(cm, sarr, sc);
        EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, TheTimeHl));
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        StoreAtLookup(cm, Hierarchy.Find(cm, SceneEndingsHl), sc);
        EmitCode.Inv(cm, Primitives.BitwiseorBip);
        EmitCode.Down(cm);
        Lookup(cm, cm.Kinds.KValue, SceneEndingsHl, sc);
        EmitCode.ValNumber(cm, (uint)(1 << end));
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        StoreAtLookup(cm, Hierarchy.Find(cm, SceneLatestEndingHl), sc);
        EmitCode.ValNumber(cm, (uint)end);
        EmitCode.Up(cm);
    }

    private static void CascadeToLinkedScenes(CompilerModule cm, Scene sc, int end)
    {
        foreach (var otherScene in cm.Foundation.Memory.LoopOver<Scene>())
        {
            var tolerance = 1;
            if (sc == otherScene) tolerance = sc.NoEnds;
            if (otherScene.Marker < tolerance)
            {
                for (var otherEnd = 0; otherEnd < otherScene.NoEnds; otherEnd++)
                {
                    for (var scon = otherScene.Ends[otherEnd].AnchorConnectors; scon is not null;
                        scon = scon.Next)
                    {
                        if ((scon.ConnectTo == sc) && (scon.End == end))
                        {
                            EmitCode.Inv(cm, Primitives.IfBip);
                            EmitCode.Down(cm);
                            EmitCode.Inv(cm, Primitives.EqBip);
                            EmitCode.Down(cm);
                            Lookup(cm, cm.Kinds.KValue, SceneStatusHl, otherScene);
                            if (otherEnd >= 1)
                                EmitCode.ValNumber(cm, 1);
                            else
                                EmitCode.ValNumber(cm, 0);
                            EmitCode.Up(cm);
                            EmitCode.Code(cm);
                            EmitCode.Down(cm);
                            CompileSceneEndR(cm, otherScene, otherEnd);
                            EmitCode.Up(cm);
                            EmitCode.Up(cm);
                        }
                    }
                }
            }
        }
    }

    public static void CompileSceneEndR(CompilerModule cm, Scene? sc, int end)
    {
        var ix = sc!.AllocationId;
        sc.Marker++;
        if (end >= 2)
        {
            var e = end; end = 1;
            DebuggingMessage(cm, sc, end);
            UpdateStatus(cm, sc, end, ix);
            UpdateHistory(cm, sc, end);
            end = e;
        }
        DebuggingMessage(cm, sc, end);
        UpdateStatus(cm, sc, end, ix);
        RunRulebooks(cm, sc, end);
        UpdateHistory(cm, sc, end);
        CascadeToLinkedScenes(cm, sc, end);
        if (end >= 2)
        {
            var e = end; end = 1;
            RunRulebooks(cm, sc, end);
            CascadeToLinkedScenes(cm, sc, end);
            end = e;
        }
    }

    public static void StatusCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var sc = (Scene)t!.Data!;
        var iname = Hierarchy.MakeInameIn(cm, SceneStatusFnHl, RTInstances.Package(cm, sc.AsInstance));
        var save = ImperativeFunctions.Begin(cm, iname);
        EmitCode.Inv(cm, Primitives.IfdebugBip);
        EmitCode.Down(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        var NW = Instances.GetName(cm, sc.AsInstance, 0);

        EmitCode.Inv(cm, Primitives.IfelseBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        Lookup(cm, cm.Kinds.KObject, SceneStatusHl, sc);
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        {
            var T = Str.New();
            cm.Foundation.WriteTo(T, "Scene '%+W' playing (for ", NW);
            EmitCode.Inv(cm, Primitives.PrintBip);
            EmitCode.Down(cm);
            EmitCode.ValText(cm, T);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, Primitives.PrintnumberBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.MinusBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, TheTimeHl));
            Lookup(cm, cm.Kinds.KObject, SceneStartedHl, sc);
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, Primitives.PrintBip);
            EmitCode.Down(cm);
            EmitCode.ValText(cm, Str.Literal(" mins now)\n"));
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.GtBip);
            EmitCode.Down(cm);
            Lookup(cm, cm.Kinds.KObject, SceneLatestEndingHl, sc);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            {
                var T = Str.New();
                cm.Foundation.WriteTo(T, "Scene '%+W' ended", NW);
                EmitCode.Inv(cm, Primitives.PrintBip);
                EmitCode.Down(cm);
                EmitCode.ValText(cm, T);
                EmitCode.Up(cm);

                if (sc.NoEnds > 2)
                {
                    EmitCode.Inv(cm, Primitives.SwitchBip);
                    EmitCode.Down(cm);
                    Lookup(cm, cm.Kinds.KObject, SceneLatestEndingHl, sc);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    for (var end = 2; end < sc.NoEnds; end++)
                    {
                        EmitCode.Inv(cm, Primitives.CaseBip);
                        EmitCode.Down(cm);
                        EmitCode.ValNumber(cm, (uint)end);
                        EmitCode.Code(cm);
                        EmitCode.Down(cm);
                        var T2 = Str.New();
                        cm.Foundation.WriteTo(T2, " %+W", sc.Ends[end].EndNames);
                        EmitCode.Inv(cm, Primitives.PrintBip);
                        EmitCode.Down(cm);
                        EmitCode.ValText(cm, T2);
                        EmitCode.Up(cm);
                        EmitCode.Up(cm);
                        EmitCode.Up(cm);
                    }
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }

                EmitCode.Inv(cm, Primitives.PrintBip);
                EmitCode.Down(cm);
                EmitCode.ValText(cm, Str.Literal("\n"));
                EmitCode.Up(cm);
            }
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);
        var mdIname = Hierarchy.MakeInameIn(cm, InstanceSsfMdHl, RTInstances.Package(cm, sc.AsInstance));
        Emit.InameConstant(cm, mdIname, cm.Kinds.KValue, iname);
    }

    public static void CompileDuringClause(CompilerModule cm, ParseNode? spec)
    {
        var stuck = true;
        if (cm.If.KScene is null) { EmitCode.ValTrue(cm); return; }
        if (Rvalues.IsRvalue(cm, spec) != 0)
        {
            Dash.CheckValue(cm, spec, cm.If.KScene);
            var I = Rvalues.ToInstance(cm, spec);
            if (Instances.OfKind(cm, I, cm.If.KScene) != 0)
            {
                var sc = Scenes.FromNamedConstant(cm, I)!;
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                Lookup(cm, cm.Kinds.KValue, SceneStatusHl, sc);
                EmitCode.ValNumber(cm, 1);
                EmitCode.Up(cm);
                stuck = false;
            }
        }
        else
        {
            if (Dash.CheckValue(cm, spec, Quiddity.Kinds.Kinds.UnaryCon(cm.Kinds, cm.Kinds.ConDescription!, cm.If.KScene)) ==
                Quiddity.Kinds.Kinds.AlwaysMatch)
            {
                var desc = Descriptions.ToRvalue(cm, spec);
                if (desc is not null)
                {
                    EmitCode.Call(cm, Hierarchy.Find(cm, DuringscenematchingHl));
                    EmitCode.Down(cm);
                    CompileValues.ToCodeVal(cm, desc);
                    EmitCode.Up(cm);
                    stuck = false;
                }
            }
        }
        if (stuck)
        {
            EmitCode.ValTrue(cm);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_ScenesBadDuring", SectionFile, 706),
                "'during' must be followed by the name of a scene or of a description which " +
                "applies to a single scene",
                "such as 'during Station Arrival' or 'during a recurring scene'.");
            return;
        }
    }
}
