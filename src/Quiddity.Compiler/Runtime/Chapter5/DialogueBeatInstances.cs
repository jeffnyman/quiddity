// Ported from Inform 7, runtime module: Chapter 5/Dialogue Beat Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Building.Primitives;
using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>dialogue_beat_compilation_data</c>.</summary>
public sealed class DialogueBeatCompilationData
{
    public ParseNode? WhereCreated;
    public InterName? AvailableFunction;
    public InterName? RelevantFunction;
    public InterName? StructureArray;
    public InterName? BeatArrayIname;
}

/// <summary>Compiling dialogue beats (upstream's <c>RTDialogueBeats::</c>).</summary>
public static partial class RTDialogueBeats
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w";

    public static DialogueBeatCompilationData? NewBeat(CompilerModule cm, ParseNode? PN, DialogueBeat? db) =>
        new()
        {
            WhereCreated = PN,
            AvailableFunction = null,
            RelevantFunction = null,
            StructureArray = null,
            BeatArrayIname = null,
        };

    public static PackageRequest? Package(CompilerModule cm, DialogueBeat? db)
    {
        if (db!.AsInstance is null) InternalErrorException.Raise("not available yet", "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w", 28);
        return RTInstances.Package(cm, db.AsInstance);
    }

    public static InterName? Iname(CompilerModule cm, DialogueBeat? db) => RTInstances.ValueIname(cm, db!.AsInstance);

    public static InterName? AvailableFnIname(CompilerModule cm, DialogueBeat? db)
    {
        var cd = db!.CompilationData;
        cd.AvailableFunction ??= Hierarchy.MakeInameIn(cm, BeatAvailableFnHl, Package(cm, db));
        return cd.AvailableFunction;
    }

    public static InterName? RelevantFnIname(CompilerModule cm, DialogueBeat? db)
    {
        var cd = db!.CompilationData;
        cd.RelevantFunction ??= Hierarchy.MakeInameIn(cm, BeatRelevantFnHl, Package(cm, db));
        return cd.RelevantFunction;
    }

    public static InterName? StructureArrayIname(CompilerModule cm, DialogueBeat? db)
    {
        var cd = db!.CompilationData;
        cd.StructureArray ??= Hierarchy.MakeInameIn(cm, BeatStructureHl, Package(cm, db));
        return cd.StructureArray;
    }

    public static InterName? BeatArrayIname(CompilerModule cm, DialogueBeat? db)
    {
        var cd = db!.CompilationData;
        cd.BeatArrayIname ??= Hierarchy.MakeInameIn(cm, BeatArrayHl, Package(cm, db));
        return cd.BeatArrayIname;
    }

    public static void Compile(CompilerModule cm)
    {
        var c = 0;
        foreach (var db in cm.Foundation.Memory.LoopOver<DialogueBeat>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "dialogue beat %d", db.AllocationId);
            Sequence.Queue(cm, BeatCompilationAgent, db, desc);
            c++;
        }
        var iname = Hierarchy.Find(cm, AfterActionHookHl);
        if (c > 0) Emit.InameConstant(cm, iname, cm.Kinds.KValue, Hierarchy.Find(cm, DirectorAfterActionHl));
        else Emit.InameConstant(cm, iname, cm.Kinds.KValue, Hierarchy.Find(cm, DoNothingHl));
        Hierarchy.MakeAvailable(cm, iname);
    }

    public static void CompileStartingBeatEntry(CompilerModule cm)
    {
        DialogueBeat? startingDb = null;
        foreach (var db in cm.Foundation.Memory.LoopOver<DialogueBeat>())
            if (db.StartingBeat != 0) startingDb = db;
        if (startingDb is not null)
            EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, startingDb.AsInstance));
        else
            EmitArrays.NumericEntry(cm, 0);
    }

    public static void BeatCompilationAgent(CompilerModule cm, CompilationSubtask? ct)
    {
        var db = (DialogueBeat)ct!.Data!;
        var KValue = cm.Kinds.KValue;
        cm.Syntax.CurrentSentence = db.CompilationData.WhereCreated;
        var PR = Package(cm, db);
        var arrayIname = BeatArrayIname(cm, db);
        Hierarchy.ApplyMetadataFromIname(cm, PR, BeatArrayMdHl, arrayIname);
        bool makeAvailabilityFunction = false, makeRelevanceFunction = false;

        var save = EmitArrays.BeginWord(cm, arrayIname, KValue);
        {
            var conditions = 0;
            for (var clause = db.CueAt!.Down; clause is not null; clause = clause.Next)
            {
                var c = Annotations.ReadInt(clause, CoreModule.DialogueBeatClauseAnnot);
                if (c == IFModule.IfDbc || c == IFModule.UnlessDbc) conditions++;
            }
            if (db.ImmediatelyAfter is not null || db.SomeTimeAfter!.Count > 0 ||
                db.SomeTimeBefore!.Count > 0 || conditions > 0 || db.DuringScene is not null)
            {
                makeAvailabilityFunction = true;
                EmitArrays.InameEntry(cm, AvailableFnIname(cm, db));
            }
            else EmitArrays.NumericEntry(cm, 0);
        }
        if (db.AboutList!.Count > 0)
        {
            makeRelevanceFunction = true;
            EmitArrays.InameEntry(cm, RelevantFnIname(cm, db));
        }
        else EmitArrays.NumericEntry(cm, 0);
        EmitArrays.InameEntry(cm, StructureArrayIname(cm, db));
        if (db.AsScene is not null)
            EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, Scenes.GetInstance(cm, db.AsScene)));
        else
            EmitArrays.NumericEntry(cm, 0);
        {
            var playerSpeaks = -1;
            var L = new List<object>();
            FindSpeakersR(cm, L, db.Root, ref playerSpeaks);
            if (playerSpeaks == 0) EmitArrays.NumericEntry(cm, 1);
            else if (L.Count > 0) EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, (Instance)L[0]));
            else EmitArrays.NumericEntry(cm, 0);
        }
        {
            var playerSpeaks = -1;
            List<object> L = [.. db.Required!];
            if (db.Required!.Count == 0 && db.RequiringNothing == 0)
            {
                L = [];
                FindSpeakersR(cm, L, db.Root, ref playerSpeaks);
            }
            if (playerSpeaks == 0) EmitArrays.NumericEntry(cm, 1);
            foreach (var I in L)
                EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, (Instance)I));
            EmitArrays.NumericEntry(cm, 0);
        }
        EmitArrays.End(cm, save);

        if (makeAvailabilityFunction) CompileAvailabilityFunction(cm, db);
        if (makeRelevanceFunction) CompileRelevanceFunction(cm, db);

        var save2 = EmitArrays.BeginWord(cm, StructureArrayIname(cm, db), KValue);
        CompileStructureR(cm, db.Root, 1);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save2);
    }

    private static void CompileAvailabilityFunction(CompilerModule cm, DialogueBeat db)
    {
        var KValue = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, AvailableFnIname(cm, db));
        var latest = LocalVariables.NewInternalCommented(cm, Str.Literal("latest"), Str.Literal("most recently performed beat"));
        LocalVariables.SetKind(cm, latest, cm.If.KDialogueBeat);
        var latest_s = LocalVariables.Declare(cm, latest);
        if (db.DuringScene is not null)
        {
            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, NeBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, LookupBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, SceneStatusHl));
            EmitCode.ValNumber(cm, (uint)db.DuringScene.AllocationId);
            EmitCode.Up(cm);
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Rfalse(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        if (db.ImmediatelyAfter is not null)
        {
            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, NeBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, latest_s);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);

            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            var I = Rvalues.ToInstance(cm, db.ImmediatelyAfter);
            if (I is not null)
            {
                EmitCode.Inv(cm, NeBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, latest_s);
                EmitCode.ValIname(cm, cm.If.KDialogueBeat, RTInstances.ValueIname(cm, I));
                EmitCode.Up(cm);
            }
            else
            {
                var prop = Propositions.Negate(cm.Calculus, Descriptions.ToProposition(cm, db.ImmediatelyAfter));
                if (prop is not null)
                {
                    TypecheckPropositions.TypeCheck(cm.Calculus, prop, TypecheckPropositions.TcNoProblemReporting());
                    CompilePropositions.ToTestAsCondition(cm,
                        Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, latest), prop);
                }
                else InternalErrorException.Raise("cannot test", "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w", 239);
            }
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Rfalse(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        foreach (var desc in db.SomeTimeAfter!) CompilePerformanceTest(cm, desc, 0);
        foreach (var desc in db.SomeTimeBefore!) CompilePerformanceTest(cm, desc, 1);
        RTDialogueLines.CompileConditionClauses(cm, db.CueAt, CoreModule.DialogueBeatClauseAnnot,
            IFModule.IfDbc, IFModule.UnlessDbc, cm.If.Nonterminals.DialogueBeatClause, "beat", SectionFile, 319);
        EmitCode.Rtrue(cm);
        ImperativeFunctions.End(cm, save);
    }

    /// <summary>Returns false unless the beat described has (or has not) been performed.</summary>
    private static void CompilePerformanceTest(CompilerModule cm, ParseNode? desc, int negateMe)
    {
        var cal = cm.Calculus;
        var I = Rvalues.ToInstance(cm, desc);
        PcalcProp? prop;
        var adj = EitherOrProperties.AsAdjective(cm, cm.If.PPerformed);
        if (I is not null)
            prop = AdjectivalPredicates.NewAtom(cm, adj, negateMe, Terms.NewConstant(desc));
        else
        {
            var exists = Atoms.QuantifierNew(cal, cm.Linguistics.ExistsQuantifier, 0, 0);
            var domain = KindPredicates.NewAtom(cal, cm.If.KDialogueBeat, Terms.NewVariable(cal, 0));
            var performed = AdjectivalPredicates.NewAtom(cm, adj, negateMe, Terms.NewVariable(cal, 0));
            var descProp = Descriptions.ToProposition(cm, desc);
            prop = Propositions.Concatenate(cal, exists,
                Propositions.Concatenate(cal, domain,
                    Propositions.Concatenate(cal, performed, descProp)));
        }
        prop = Propositions.Negate(cal, prop);
        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        TypecheckPropositions.TypeCheck(cal, prop, TypecheckPropositions.TcNoProblemReporting());
        CompilePropositions.ToTestAsCondition(cm, null, prop);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Rfalse(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void CompileRelevanceFunction(CompilerModule cm, DialogueBeat db)
    {
        var KValue = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, RelevantFnIname(cm, db));
        var pool = LocalVariables.NewInternalCommented(cm, Str.Literal("pool"), Str.Literal("pool of live topics"));
        var set = LocalVariables.NewInternalCommented(cm, Str.Literal("set"), Str.Literal("if true, make these relevant"));
        var iv = LocalVariables.NewInternalCommented(cm, Str.Literal("iv"), Str.Literal("index variable"));
        var topic = LocalVariables.NewInternalCommented(cm, Str.Literal("topic"), Str.Literal("live topic"));
        var pool_s = LocalVariables.Declare(cm, pool);
        var set_s = LocalVariables.Declare(cm, set);
        var iv_s = LocalVariables.Declare(cm, iv);
        var topic_s = LocalVariables.Declare(cm, topic);

        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, set_s);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        foreach (var desc in db.AboutList!)
        {
            var I = Rvalues.ToInstance(cm, desc);
            if (I is not null)
            {
                EmitCode.Call(cm, Hierarchy.Find(cm, DirectorAddLiveSubjectListHl));
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KValue, RTInstances.ValueIname(cm, I));
                EmitCode.Up(cm);
            }
        }
        EmitCode.Rtrue(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        var loopLabel = EmitCode.ReserveLabel(cm, Str.Literal("about_loop"));
        EmitCode.PlaceLabel(cm, loopLabel);
        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, topic_s);
        EmitCode.Inv(cm, LookupBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, pool_s);
        EmitCode.ValSymbol(cm, KValue, iv_s);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, NeBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, topic_s);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        foreach (var desc in db.AboutList!)
        {
            var I = Rvalues.ToInstance(cm, desc);
            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            if (I is not null)
            {
                EmitCode.Inv(cm, EqBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, topic_s);
                EmitCode.ValIname(cm, KValue, RTInstances.ValueIname(cm, I));
                EmitCode.Up(cm);
            }
            else
            {
                var prop = Descriptions.ToUnboundProposition(cm, desc);
                if (prop is not null)
                {
                    TypecheckPropositions.TypeCheck(cm.Calculus, prop, TypecheckPropositions.TcNoProblemReporting());
                    CompilePropositions.ToTestAsCondition(cm,
                        Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, topic), prop);
                }
                else InternalErrorException.Raise("cannot test", "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w", 403);
            }
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Rtrue(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Inv(cm, PostincrementBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, iv_s);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, JumpBip);
        EmitCode.Down(cm);
        EmitCode.Lab(cm, loopLabel);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Rfalse(cm);

        EmitCode.Rfalse(cm);
        ImperativeFunctions.End(cm, save);
    }

    public static void CompileStructureR(CompilerModule cm, DialogueNode? dn, uint depth)
    {
        while (dn is not null)
        {
            if (dn.IfLine is not null)
            {
                EmitArrays.NumericEntry(cm, depth + 100);
                EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, dn.IfLine.AsInstance));
            }
            else if (dn.IfChoice is not null)
            {
                EmitArrays.NumericEntry(cm, depth + 200);
                EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, dn.IfChoice.AsInstance));
            }
            else if (dn.IfDecision is not null)
            {
                EmitArrays.NumericEntry(cm, depth + 300);
                EmitArrays.NumericEntry(cm, (uint)dn.IfDecision.DecisionType);
            }
            else InternalErrorException.Raise("unimplemented dialogue node compilation", "inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w", 445);
            if (dn.ChildNode is not null)
                CompileStructureR(cm, dn.ChildNode, depth + 1);
            dn = dn.NextNode;
        }
    }

    public static void LogR(CompilerModule cm, DialogueNode? dn)
    {
        var f = cm.Foundation;
        while (dn is not null)
        {
            if (dn.IfLine is not null)
                f.Log("Line %d = %W\n", dn.IfLine.AllocationId, Node.GetText(dn.IfLine.CompilationData.WhereCreated));
            if (dn.IfChoice is not null)
                f.Log("Choice %d = %W\n", dn.IfChoice.AllocationId, Node.GetText(dn.IfChoice.CompilationData.WhereCreated));
            if (dn.ChildNode is not null)
            {
                if (dn.ChildNode.ParentNode != dn) f.Log("*** Broken parentage ***\n");
                Streams.Indent(f.DebugLog);
                LogR(cm, dn.ChildNode);
                Streams.Outdent(f.DebugLog);
            }
            dn = dn.NextNode;
        }
    }

    public static void FindSpeakersR(CompilerModule cm, List<object>? L, DialogueNode? dn, ref int playerSpeaks)
    {
        while (dn is not null)
        {
            if (dn.IfLine is not null)
            {
                if (dn.IfLine.SpeakerIsPlayer != 0)
                {
                    if (playerSpeaks == -1) playerSpeaks = L!.Count;
                }
                else
                {
                    var I = RTDialogueLines.SpeakerInstance(cm, dn.IfLine);
                    if (I is not null && !L!.Contains(I)) L.Add(I);
                }
            }
            if (dn.ChildNode is not null)
                FindSpeakersR(cm, L, dn.ChildNode, ref playerSpeaks);
            dn = dn.NextNode;
        }
    }
}
