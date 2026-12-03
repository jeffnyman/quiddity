// Ported from Inform 7, if module: Chapter 5/Parsing Plugin.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>parsing_data</c>.</summary>
public sealed class ParsingData : Allocated
{
    public CommandGrammar? UnderstandAsThisSubject;
    public ParsingCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int ConstantCommandGrammarAnnot = 127; // constant_command_grammar_ANNOT

    public NonlocalVariable? RealLocationVar; // real_location_VAR
    public NonlocalVariable? ActorLocationVar; // actor_location_VAR
    public NonlocalVariable? InterNounVar; // Inter_noun_VAR
    public NonlocalVariable? InterSecondNounVar; // Inter_second_noun_VAR
    public NonlocalVariable? InterActorVar; // Inter_actor_VAR
    public Property? PName; // P_name
}

public sealed partial class IFNonterminals
{
    private int NotableParsingVariablesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_parsing_variables_NTMC");
}

public static partial class ParsingPlugin
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("ParsingPlugin__start");

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer) =>
        throw Seam.NotPorted("ParsingPlugin__production_line");

    public static ParsingData? NewData(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("ParsingPlugin__new_data");

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("ParsingPlugin__new_subject_notify");

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv) =>
        throw Seam.NotPorted("ParsingPlugin__compare_CONSTANT");

    public static ParseNode? RvalueFromCommandGrammar(CompilerModule cm, CommandGrammar? val) =>
        throw Seam.NotPorted("ParsingPlugin__rvalue_from_command_grammar");

    public static CommandGrammar? RvalueToCommandGrammar(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("ParsingPlugin__rvalue_to_command_grammar");

    public static int NewVariableNotify(CompilerModule cm, NonlocalVariable? var) =>
        throw Seam.NotPorted("ParsingPlugin__new_variable_notify");

    public static Property? NameProperty(CompilerModule cm) =>
        throw Seam.NotPorted("ParsingPlugin__name_property");

    public static int CompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("ParsingPlugin__complete_model");

    public static void NodesAndAnnotations(CompilerModule cm) =>
        throw Seam.NotPorted("ParsingPlugin__nodes_and_annotations");

    public static void WriteConstantGrammarVerbANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p) =>
        throw Seam.NotPorted("ParsingPlugin__write_constant_grammar_verb_ANNOT");
}
