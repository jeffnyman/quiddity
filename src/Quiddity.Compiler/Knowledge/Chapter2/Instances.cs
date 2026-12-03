// Ported from Inform 7, knowledge module: Chapter 2/Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>instance</c>.</summary>
public sealed class Instance : Allocated
{
    public Noun? AsNoun;
    public Adjective? AsAdjective;
    public InferenceSubject? AsSubject;
    public ParseNode? CreatingSentence;
    public ParseNode? WhereKindIsSet;
    public int EnumerationIndex;
    public InstanceCompilationData CompilationData = new();
}

public sealed partial class KnowledgeModule
{
    public const int NoGrammaticalGenders = 3; // NO_GRAMMATICAL_GENDERS

    public Instance? LatestInstance; // latest_instance
    public int NoGgsRecorded; // no_ggs_recorded
    public Instance?[] GrammaticalGenders = new Instance?[3]; // grammatical_genders
}

public static partial class Instances
{
    public static Instance? Latest(CompilerModule cm) =>
        throw Seam.NotPorted("Instances__latest");

    public static Instance? New(CompilerModule cm, Wording W, Kind? K) =>
        throw Seam.NotPorted("Instances__new");

    public static Wording GetName(CompilerModule cm, Instance? I, int plural) =>
        throw Seam.NotPorted("Instances__get_name");

    public static Wording GetNameInPlay(CompilerModule cm, Instance? I, int plural) =>
        throw Seam.NotPorted("Instances__get_name_in_play");

    public static Noun? GetNoun(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Instances__get_noun");

    public static int GetNumericalValue(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Instances__get_numerical_value");

    public static void WriteName(CompilerModule cm, TextStream? OUT, Instance? I) =>
        throw Seam.NotPorted("Instances__write_name");

    public static InferenceSubject? AsSubject(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Instances__as_subject");

    public static Adjective? AsAdjective(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Instances__as_adjective");

    public static ParseNode? GetCreatingSentence(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Instances__get_creating_sentence");

    public static SourceFile? GetCreatingFile(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Instances__get_creating_file");

    public static void MakeKindCoincident(CompilerModule cm, Kind? K, Property? P) =>
        throw Seam.NotPorted("Instances__make_kind_coincident");

    public static void UpdateAdjectivalForms(CompilerModule cm, Property? P) =>
        throw Seam.NotPorted("Instances__update_adjectival_forms");

    public static void RegisterAsAdjectivalConstant(CompilerModule cm, Instance? I, Property? P) =>
        throw Seam.NotPorted("Instances__register_as_adjectival_constant");

    public static Kind? ToKind(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Instances__to_kind");

    public static int OfKind(CompilerModule cm, Instance? I, Kind? match) =>
        throw Seam.NotPorted("Instances__of_kind");

    public static void SetKind(CompilerModule cm, Instance? I, Kind? @new) =>
        throw Seam.NotPorted("Instances__set_kind");

    public static ParseNode? GetKindSetSentence(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Instances__get_kind_set_sentence");

    public static int Count(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("Instances__count");

    public static Instance? Grammatical(CompilerModule cm, int g) =>
        throw Seam.NotPorted("Instances__grammatical");

    public static void NewGrammatical(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Instances__new_grammatical");

    public static void MakeInstancesFromNeptune(CompilerModule cm) =>
        throw Seam.NotPorted("Instances__make_instances_from_Neptune");

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2) =>
        throw Seam.NotPorted("Instances__translates");

    public static void Log(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Instances__log");

    public static void Write(CompilerModule cm, TextStream? OUT, Instance? I) =>
        throw Seam.NotPorted("Instances__write");

    public static void Writer(CompilerModule cm, TextStream? OUT, string? formatString, object? vI) =>
        throw Seam.NotPorted("Instances__writer");
}
