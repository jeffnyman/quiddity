// Ported from Inform 7, core module: Chapter 1/How To Compile.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

/// <summary>Upstream's <c>compilation_subtask</c>.</summary>
public sealed class CompilationSubtask : Allocated
{
    public CompilationSubtask? CausedBy;
    public CompilationSubtask? NextTask;
    public Action<CompilerModule, CompilationSubtask?>? Agent;
    public object? Data;
    public ParseNode? CurrentSentenceWhenQueued;
    public TextStream? Description;
}

public sealed partial class CoreModule
{
    public const int SubdividingCseq = 0; // SUBDIVIDING_CSEQ
    public const int BuiltInStuffCseq = 1; // BUILT_IN_STUFF_CSEQ
    public const int SemanticAnalysisCseq = 2; // SEMANTIC_ANALYSIS_CSEQ
    public const int AssertionsPass1Cseq = 3; // ASSERTIONS_PASS_1_CSEQ
    public const int AssertionsPass2Cseq = 4; // ASSERTIONS_PASS_2_CSEQ
    public const int ModelCseq = 5; // MODEL_CSEQ
    public const int ModelCompleteCseq = 6; // MODEL_COMPLETE_CSEQ
    public const int TablesCseq = 7; // TABLES_CSEQ
    public const int AugmentCseq = 8; // AUGMENT_CSEQ
    public const int PhrasesCseq = 9; // PHRASES_CSEQ
    public const int Inter1Cseq = 10; // INTER1_CSEQ
    public const int Inter2Cseq = 11; // INTER2_CSEQ
    public const int Inter3Cseq = 12; // INTER3_CSEQ
    public const int Inter4Cseq = 13; // INTER4_CSEQ
    public const int Inter5Cseq = 14; // INTER5_CSEQ
    public const int BibliographicCseq = 15; // BIBLIOGRAPHIC_CSEQ
    public const int FinishedCseq = 16; // FINISHED_CSEQ
    public const int NoDefinedCseqValues = 17; // NO_DEFINED_CSEQ_VALUES

    public TextStream? CurrentSequenceBench; // current_sequence_bench
    public CompilationSubtask? FirstTask; // first_task
    public CompilationSubtask? LastTask; // last_task
    public CompilationSubtask? LastTaskUndetaken; // last_task_undetaken
    public CompilationSubtask? CurrentTask; // current_task
    public CompilationSubtask? CurrentHorizon; // current_horizon
    public int TaskQueueIsClosed; // task_queue_is_closed
}

/// <summary>
/// Thrown in place of upstream's <c>exit(0)</c> after internal test cases have been
/// run: the tool's entry point ends the run there with exit code 0.
/// </summary>
public sealed class InternalTestsCompleteException() : Exception("internal tests complete");

public static partial class Sequence
{
    private static int ProblemCount(CompilerModule cm) => cm.Foundation.Errors.ProblemCount;

    public static int CarryOut(CompilerModule cm, int debugging)
    {
        var f = cm.Foundation;
        var timer = f.Time.StartStopwatch(cm.Core.Inform7Timer, Str.Literal("compilation to Inter"));
        cm.Core.CurrentSequenceBench = Str.New();

        // Divide into compilation units
        Task.AdvanceStageTo(cm, CoreModule.SubdividingCseq, Str.Literal("Dividing source into compilation units"),
            -1, debugging, timer);
        Bench(cm, timer, "CompilationSettings__initialise_gcs", CoreCompilationSettings.InitialiseGcs);
        Bench(cm, timer, "Emit__create_emission_tree", c => Emit.CreateEmissionTree(c));
        Bench(cm, timer, "Hierarchy__establish", Hierarchy.Establish);
        Bench(cm, timer, "GenericModule__compile", GenericModule.Compile);
        Bench(cm, timer, "NameResolution__make_the_tree", NameResolution.MakeTheTree);
        Bench(cm, timer, "Task__write_XML_headings_file", Task.WriteXMLHeadingsFile);
        Bench(cm, timer, "CompilationUnits__determine", CompilationUnits.Determine);
        Bench(cm, timer, "Task__warn_about_deprecated_nests", Task.WarnAboutDeprecatedNests);

        // Build a rudimentary set of kinds, relations, verbs and inference subjects
        Task.AdvanceStageTo(cm, CoreModule.BuiltInStuffCseq, Str.Literal("Making built in infrastructure"),
            -1, debugging, timer);
        Bench(cm, timer, "InferenceSubjects__make_built_in", InferenceSubjects.MakeBuiltIn);
        Bench(cm, timer, "Task__make_built_in_kind_constructors", Task.MakeBuiltInKindConstructors);
        Bench(cm, timer, "BinaryPredicateFamilies__first_stock", c => BinaryPredicateFamilies.FirstStock(c.Calculus));
        Bench(cm, timer, "BootVerbs__make_built_in", BootVerbs.MakeBuiltIn);
        Bench(cm, timer, "Instances__make_instances_from_Neptune", Instances.MakeInstancesFromNeptune);

        // Pass three times through the major nodes
        Task.AdvanceStageTo(cm, CoreModule.SemanticAnalysisCseq, Str.Literal("Pre-pass through major nodes"),
            1, debugging, timer);
        Bench(cm, timer, "MajorNodes__pre_pass", MajorNodes.PrePass);
        Bench(cm, timer, "Task__verify", Task.Verify);
        Task.AdvanceStageTo(cm, CoreModule.AssertionsPass1Cseq, Str.Literal("First pass through major nodes"),
            2, debugging, timer);
        Bench(cm, timer, "MajorNodes__pass_1", MajorNodes.Pass1);
        Bench(cm, timer, "Tables__traverse_to_stock", Tables.TraverseToStock);
        Bench(cm, timer, "LiteralPatterns__after_pass_1", LiteralPatterns.AfterPass1);
        Bench(cm, timer, "Dialogue__after_pass_1", Dialogue.AfterPass1);
        Task.AdvanceStageTo(cm, CoreModule.AssertionsPass2Cseq, Str.Literal("Second pass through major nodes"),
            -1, debugging, timer);
        Bench(cm, timer, "MajorNodes__pass_2", MajorNodes.Pass2);
        Bench(cm, timer, "DialogueBeats__decide_cue_topics", DialogueBeats.DecideCueTopics);
        Bench(cm, timer, "LicenceDeclaration__check_licences", LicenceDeclaration.CheckLicences);
        Bench(cm, timer, "BibliographicData__fill_licence_variables", BibliographicData.FillLicenceVariables);

        // Make the model world
        Task.AdvanceStageTo(cm, CoreModule.ModelCseq, Str.Literal("Making the model world"), -1, debugging, timer);
        Bench(cm, timer, "RTKindDeclarations__declare_base_kinds", RTKindDeclarations.DeclareBaseKinds);
        Bench(cm, timer, "Translations__traverse_for_late_namings", Translations.TraverseForLateNamings);
        Bench(cm, timer, "OrderingInstances__objects_in_definition_sequence", OrderingInstances.ObjectsInDefinitionSequence);
        Task.AdvanceStageTo(cm, CoreModule.ModelCompleteCseq, Str.Literal("Completing the model world"),
            -1, debugging, timer);
        Bench(cm, timer, "World__stages_II_and_III", World.StagesIIAndIII);
        Bench(cm, timer, "World__stage_IV", World.StageIV);

        // Tables and grammar
        Task.AdvanceStageTo(cm, CoreModule.TablesCseq, Str.Literal("Tables and grammar"), -1, debugging, timer);
        Bench(cm, timer, "Measurements__validate_definitions", Measurements.ValidateDefinitions);
        Bench(cm, timer, "BinaryPredicateFamilies__second_stock", c => BinaryPredicateFamilies.SecondStock(c.Calculus));
        Bench(cm, timer, "Tables__check_tables_for_kind_clashes", Tables.CheckTablesForKindClashes);

        // Augment model world with low-level properties
        Task.AdvanceStageTo(cm, CoreModule.AugmentCseq, Str.Literal("Augment model world"), -1, debugging, timer);
        Bench(cm, timer, "World__stage_V", World.StageV);
        Bench(cm, timer, "MappingHints__traverse_for_map_parameters", MappingHints.TraverseForMapParameters);

        // Phrases and rules
        Task.AdvanceStageTo(cm, CoreModule.PhrasesCseq, Str.Literal("Phrases and rules"), 3, debugging, timer);
        Bench(cm, timer, "LiteralPatterns__define_named_phrases", LiteralPatterns.DefineNamedPhrases);
        Bench(cm, timer, "ImperativeDefinitions__assess_all", ImperativeDefinitions.AssessAll);
        Bench(cm, timer, "Equations__traverse_to_stock", Equations.TraverseToStock);
        Bench(cm, timer, "Tables__traverse_to_stock", Tables.TraverseToStock);
        Bench(cm, timer, "RTRulebooks__RulebookOutcomePrintingRule", RTRulebooks.RulebookOutcomePrintingRule);

        // Run any internal tests
        if (debugging != 0 && ProblemCount(cm) == 0)
        {
            var testsRun = InternalTests.Run(cm, 1);
            if (testsRun > 0) throw new InternalTestsCompleteException();
        }

        // Generate inter, part 1
        Task.AdvanceStageTo(cm, CoreModule.Inter1Cseq, Str.Literal("Generating inter (1)"), 4, debugging, timer);
        Bench(cm, timer, "RTUseOptions__compile", RTUseOptions.Compile);
        Bench(cm, timer, "RTCommandGrammars__compile_non_generic_constants", RTCommandGrammars.CompileNonGenericConstants);
        Bench(cm, timer, "Interventions__make_all", Interventions.MakeAll);
        Bench(cm, timer, "RTKindConstructors__assign_declaration_sequence_numbers",
            RTKindConstructors.AssignDeclarationSequenceNumbers);
        Bench(cm, timer, "RTKindConstructors__compile", RTKindConstructors.Compile);
        Bench(cm, timer, "RTLiteralPatterns__compile", RTLiteralPatterns.Compile);

        // Generate inter, part 2
        Task.AdvanceStageTo(cm, CoreModule.Inter2Cseq, Str.Literal("Generating inter (2)"), -1, debugging, timer);
        Bench(cm, timer, "CompletionModule__compile", CompletionModule.Compile);
        Bench(cm, timer, "RTProperties__compile", RTProperties.Compile);
        Bench(cm, timer, "RTKindConstructors__compile_permissions", RTKindConstructors.CompilePermissions);
        Bench(cm, timer, "InferenceSubjects__emit_all", InferenceSubjects.EmitAll);
        Bench(cm, timer, "Tables__complete", Tables.Complete);
        Bench(cm, timer, "RTTables__compile", RTTables.Compile);
        Bench(cm, timer, "RTTableColumns__compile", RTTableColumns.Compile);
        Bench(cm, timer, "RTEquations__compile", RTEquations.Compile);
        Bench(cm, timer, "ImperativeDefinitions__compile_first_block", ImperativeDefinitions.CompileFirstBlock);
        Bench(cm, timer, "RTDialogueBeats__compile", RTDialogueBeats.Compile);
        Bench(cm, timer, "RTDialogueLines__compile", RTDialogueLines.Compile);
        Bench(cm, timer, "RTDialogueChoices__compile", RTDialogueChoices.Compile);
        Bench(cm, timer, "RTRules__compile", RTRules.Compile);
        Bench(cm, timer, "RTRulebooks__compile", RTRulebooks.Compile);
        Bench(cm, timer, "RTRulebooks__compile_nros", RTRulebooks.CompileNros);
        Bench(cm, timer, "RTActivities__compile", RTActivities.Compile);
        Bench(cm, timer, "RTVerbs__compile_conjugations", RTVerbs.CompileConjugations);
        Bench(cm, timer, "RTVerbs__compile_forms", RTVerbs.CompileForms);
        Bench(cm, timer, "CompilationUnits__complete_metadata", CompilationUnits.CompleteMetadata);

        // Generate inter, part 3
        Task.AdvanceStageTo(cm, CoreModule.Inter3Cseq, Str.Literal("Generating inter (3)"), -1, debugging, timer);
        Bench(cm, timer, "PhraseRequests__invoke_to_begin", PhraseRequests.InvokeToBegin);
        Bench(cm, timer, "Closures__compile_closures", Closures.CompileClosures);
        Bench(cm, timer, "Sequence__undertake_queued_tasks", UndertakeQueuedTasks);
        Bench(cm, timer, "RTRelations__compile", RTRelations.Compile);
        Bench(cm, timer, "RTAdjectives__compile_mdef_test_functions", RTAdjectives.CompileMdefTestFunctions);
        Bench(cm, timer, "Sequence__undertake_queued_tasks", UndertakeQueuedTasks);
        Bench(cm, timer, "RTPhrasebook__compile_entries", RTPhrasebook.CompileEntries);
        Bench(cm, timer, "RTMappingHints__compile", RTMappingHints.Compile);

        // Generate inter, part 4
        Task.AdvanceStageTo(cm, CoreModule.Inter4Cseq, Str.Literal("Generating inter (4)"), -1, debugging, timer);

        // Generate inter, part 5
        Task.AdvanceStageTo(cm, CoreModule.Inter5Cseq, Str.Literal("Generating inter (5)"), -1, debugging, timer);
        Bench(cm, timer, "Sequence__undertake_queued_tasks", UndertakeQueuedTasks);
        Bench(cm, timer, "RTKindIDs__compile_structures", RTKindIDs.CompileStructures);
        Bench(cm, timer, "Sequence__undertake_queued_tasks", UndertakeQueuedTasks);
        Bench(cm, timer, "Sequence__allow_no_further_queued_tasks", AllowNoFurtherQueuedTasks);
        Bench(cm, timer, "TheHeap__compile_configuration", TheHeap.CompileConfiguration);
        Bench(cm, timer, "Rules__check_response_usages", Rules.CheckResponseUsages);
        Bench(cm, timer, "Responses__declare_deferred_inames", Responses.DeclareDeferredInames);
        Bench(cm, timer, "LocalParking__compile_array", LocalParking.CompileArray);
        Bench(cm, timer, "RTBibliographicData__IFID_text", RTBibliographicData.IFIDText);
        Bench(cm, timer, "Sequence__lint_inter", LintInter);

        // Generate index and bibliographic file
        Task.AdvanceStageTo(cm, CoreModule.BibliographicCseq, Str.Literal("Bibliographic work"), -1, debugging, timer);
        Bench(cm, timer, "Hierarchy__log", Hierarchy.Log);
        if (debugging != 0 && ProblemCount(cm) == 0)
        {
            var testsRun = InternalTests.Run(cm, 2);
            if (testsRun > 0) throw new InternalTestsCompleteException();
        }
        Bench(cm, timer, "Task__specify_index_requirements", Task.SpecifyIndexRequirements);
        if (f.DebuggingLog.AspectSwitchedOn(CoreModule.InterDa))
            InterSkill.SetDebugging(cm.Supervisor);
        if (f.DebuggingLog.AspectSwitchedOn(CoreModule.InformInterDa))
            TextualInter.Write(f.DebugLog, Emit.Tree(cm), null);
        var L = Dash.PhrasesToLog(cm);
        if (L is not null)
        {
            f.Log("Phrase or rule bodies for which textual Inter was requested by '***':\n");
            var n = 1;
            foreach (var item in L)
            {
                var pack = (InterPackage)item;
                f.Log("\n%d. Package at $6:\n", n++, pack);
                TextualInter.WritePackage(f.DebugLog, Emit.Tree(cm), pack);
            }
        }

        if (ProblemCount(cm) == 0) ThrowErrorIfSubtasksRemain(cm);
        Task.AdvanceStageTo(cm, CoreModule.FinishedCseq, Str.Literal("Complete"), -1, debugging, timer);
        Str.Clear(cm.Core.CurrentSequenceBench);
        var cpuTimeUsed = f.Time.StopStopwatch(timer);
        f.Log("Compile CPU time: %d centiseconds\n", cpuTimeUsed);
        if (ProblemCount(cm) > 0) return 0;
        return 1;
    }

    /// <summary>
    /// Upstream's <c>BENCH(routine)</c>: carries out one step of the production line,
    /// unless problems have occurred, timing it and noting it as the current bench.
    /// <paramref name="routine"/> is the name of the step's function in the tangled C.
    /// </summary>
    public static void Bench(CompilerModule cm, StopwatchTimer? sequenceTimer, string routine, Action<CompilerModule> body)
    {
        if (ProblemCount(cm) != 0) return;
        var f = cm.Foundation;
        f.ThrowIfCancelled();
        var name = Str.New();
        f.WriteTo(name, "//");
        f.WriteTo(name, "%s", routine);
        f.WriteTo(name, "//");
        for (var i = 0; i < Str.Len(name) - 1; i++)
            if (Str.GetAt(name, i) == '_' && Str.GetAt(name, i + 1) == '_')
            {
                Str.PutAt(name, i, ':');
                Str.PutAt(name, i + 1, ':');
            }
        var st = f.Time.StartStopwatch(sequenceTimer, name);
        Str.Clear(cm.Core.CurrentSequenceBench);
        f.WriteTo(cm.Core.CurrentSequenceBench, "%S", name);
        body(cm);
        var cs = f.Time.StopStopwatch(st);
        if (cs > 0) f.Log(".... %s() took %dcs\n", routine, cs);
    }

    public static CompilationSubtask? NewSubtask(CompilerModule cm, Action<CompilerModule, CompilationSubtask?>? agent, object? gp, TextStream? desc)
    {
        var t = cm.Foundation.Memory.Create<CompilationSubtask>();
        t.CausedBy = null;
        t.NextTask = null;
        t.Agent = agent;
        t.Data = gp;
        t.CurrentSentenceWhenQueued = cm.Syntax.CurrentSentence;
        t.Description = desc;
        return t;
    }

    public static void Queue(CompilerModule cm, Action<CompilerModule, CompilationSubtask?>? agent, object? gp, TextStream? desc)
    {
        var t = NewSubtask(cm, agent, gp, desc)!;
        QueueTask(cm, t);
    }

    public static void QueueAt(CompilerModule cm, Action<CompilerModule, CompilationSubtask?>? agent, object? gp, TextStream? desc, ParseNode? at)
    {
        var t = NewSubtask(cm, agent, gp, desc)!;
        t.CurrentSentenceWhenQueued = at;
        QueueTask(cm, t);
    }

    /// <summary>Upstream's paragraph "Queue the task", shared by the two functions above.</summary>
    private static void QueueTask(CompilerModule cm, CompilationSubtask t)
    {
        var core = cm.Core;
        var f = cm.Foundation;
        t.CausedBy = core.CurrentTask;
        if (core.FirstTask is null)
        {
            core.FirstTask = t;
            core.LastTask = t;
            return;
        }
        if (core.CurrentHorizon is not null)
        {
            t.NextTask = core.CurrentHorizon.NextTask;
            core.CurrentHorizon.NextTask = t;
            core.CurrentHorizon = t;
        }
        else
        {
            t.NextTask = null;
            core.LastTask!.NextTask = t;
        }
        if (t.NextTask is null) core.LastTask = t;
        if (t.CausedBy is not null) f.WriteTo(t.Description, " from [%d]", t.CausedBy.AllocationId);
        else f.WriteTo(t.Description, " from %S", core.CurrentSequenceBench);
        if (core.TaskQueueIsClosed != 0)
        {
            f.Log("offending task was: ");
            WriteTask(cm, f.DebugLog, t);
            InternalErrorException.Raise("too late to schedule further compilation tasks", "inform7/core-module/Chapter 1/How To Compile.w", 429);
        }
        if (f.DebuggingLog.AspectSwitchedOn(CoreModule.TaskQueueDa))
        {
            f.Log("queued:    ");
            WriteTask(cm, f.DebugLog, t);
        }
    }

    public static void AllowNoFurtherQueuedTasks(CompilerModule cm) => cm.Core.TaskQueueIsClosed = 1;

    public static void UndertakeQueuedTasks(CompilerModule cm)
    {
        var core = cm.Core;
        CompilationSubtask? t;
        do
        {
            t = core.FirstTask;
            if (core.LastTaskUndetaken is not null) t = core.LastTaskUndetaken.NextTask;
            if (t is not null)
            {
                core.LastTaskUndetaken = t;
                var saveTask = core.CurrentTask;
                var saveHorizon = core.CurrentHorizon;
                var save = cm.Syntax.CurrentSentence;
                core.CurrentTask = t;
                core.CurrentHorizon = t;
                cm.Syntax.CurrentSentence = t.CurrentSentenceWhenQueued;
                t.Agent!(cm, t);
                if (cm.Foundation.DebuggingLog.AspectSwitchedOn(CoreModule.TaskQueueDa))
                {
                    cm.Foundation.Log("completed: ");
                    WriteTask(cm, cm.Foundation.DebugLog, t);
                }
                cm.Syntax.CurrentSentence = save;
                core.CurrentTask = saveTask;
                core.CurrentHorizon = saveHorizon;
                cm.Syntax.CurrentSentence = save;
            }
        } while (t is not null);
    }

    public static void ThrowErrorIfSubtasksRemain(CompilerModule cm)
    {
        var core = cm.Core;
        if (core.FirstTask is not null)
        {
            var t = core.FirstTask;
            if (core.LastTaskUndetaken is not null) t = core.LastTaskUndetaken.NextTask;
            if (t is not null)
            {
                WriteFrom(cm, cm.Foundation.DebugLog, t);
                InternalErrorException.Raise("there are compilation tasks never reached", "inform7/core-module/Chapter 1/How To Compile.w", 481);
            }
        }
    }

    public static void Backtrace(CompilerModule cm)
    {
        var f = cm.Foundation;
        var t = cm.Core.CurrentTask;
        var d = 0;
        while (t is not null)
        {
            if (d++ == 0) f.Log("During compilation task: ");
            else f.Log("caused by compilation task: ");
            WriteTask(cm, f.DebugLog, t);
            t = t.CausedBy;
        }
        if (Str.Len(cm.Core.CurrentSequenceBench) > 0)
            f.Log("During bench %S\n", cm.Core.CurrentSequenceBench);
    }

    public static void WriteFrom(CompilerModule cm, TextStream? OUT, CompilationSubtask? t)
    {
        while (t is not null)
        {
            WriteTask(cm, OUT, t);
            t = t.NextTask;
        }
    }

    public static void WriteTask(CompilerModule cm, TextStream? OUT, CompilationSubtask? t)
    {
        if (t is null) cm.Foundation.WriteTo(OUT, "[NULL]\n");
        else cm.Foundation.WriteTo(OUT, "[%d] %S\n", t.AllocationId, t.Description);
    }

    public static void LintInter(CompilerModule cm) => InterInstruction.TreeLint(Emit.Tree(cm)!);
}
