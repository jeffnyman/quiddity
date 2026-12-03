// Ported from Inform 7, runtime module: Chapter 5/Adjectives.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>adjective_compilation_data</c>.</summary>
public sealed class AdjectiveCompilationData
{
    public InterName? AdaptivePrintingFnIname;
    public PackageRequest? AphPackage;
    public List<AdjectiveInameHolder>?[] HeldInames = new List<AdjectiveInameHolder>?[4];
    public Wording IndexWording;
}

/// <summary>Upstream's <c>measurement_compilation_data</c>.</summary>
public sealed class MeasurementCompilationData
{
    public InterName? MdefIname;
    public int PropertySchemaWritten;
}

/// <summary>Upstream's <c>adjective_iname_holder</c>.</summary>
public sealed class AdjectiveInameHolder : Allocated
{
    public Kind? WeakenedDomain;
    public InterName? TaskFnIname;
}

public static partial class RTAdjectives
{
    public static void InitialiseCompilationData(CompilerModule cm, Adjective? adj, Wording W) =>
        throw Seam.NotPorted("RTAdjectives__initialise_compilation_data");

    public static InterName? TaskFnIname(CompilerModule cm, Adjective? adj, int task, Kind? K) =>
        throw Seam.NotPorted("RTAdjectives__task_fn_iname");

    public static InterName? GuessATestFunction(CompilerModule cm, Adjective? adj) =>
        throw Seam.NotPorted("RTAdjectives__guess_a_test_function");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTAdjectives__compile");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTAdjectives__compilation_agent");

    public static void Print(CompilerModule cm, TextStream? OUT, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("RTAdjectives__print");

    public static void CompileAdaptivePrintingFn(CompilerModule cm, Adjective? adj) =>
        throw Seam.NotPorted("RTAdjectives__compile_adaptive_printing_fn");

    public static void Invoke(CompilerModule cm, Adjective? adj) =>
        throw Seam.NotPorted("RTAdjectives__invoke");

    public static void MakeAdjectivePhrasePackage(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("RTAdjectives__make_adjective_phrase_package");

    public static void SetSchemasForRawInterCondition(CompilerModule cm, AdjectiveMeaning? am, int wn) =>
        throw Seam.NotPorted("RTAdjectives__set_schemas_for_raw_Inter_condition");

    public static void SetSchemasForRawInterFunction(CompilerModule cm, AdjectiveMeaning? am, Wording RW, int setting) =>
        throw Seam.NotPorted("RTAdjectives__set_schemas_for_raw_Inter_function");

    public static void SetSchemasForI7Phrase(CompilerModule cm, AdjectiveMeaning? am, IdBody? idb) =>
        throw Seam.NotPorted("RTAdjectives__set_schemas_for_I7_phrase");

    public static int SupportForI7Condition(CompilerModule cm, AdjectiveMeaningFamily? family, AdjectiveMeaning? am, int T, int emitFlag, StackFrame? frame) =>
        throw Seam.NotPorted("RTAdjectives__support_for_I7_condition");

    public static MeasurementCompilationData? NewMeasurementCompilationData(CompilerModule cm, MeasurementDefinition? mdef) =>
        throw Seam.NotPorted("RTAdjectives__new_measurement_compilation_data");

    public static void MakeMdefTestSchema(CompilerModule cm, MeasurementDefinition? mdef, int T) =>
        throw Seam.NotPorted("RTAdjectives__make_mdef_test_schema");

    public static void CompileMdefTestFunctions(CompilerModule cm) =>
        throw Seam.NotPorted("RTAdjectives__compile_mdef_test_functions");

    public static void MdefCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTAdjectives__mdef_compilation_agent");
}
