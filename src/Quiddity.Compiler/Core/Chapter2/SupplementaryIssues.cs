// Ported from Inform 7, core module: Chapter 2/Supplementary Issues.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public static partial class CoreStandardProblems
{
    public static void TwoSentencesProblem(CompilerModule cm, Sigil sigil, ParseNode? otherSentence, string? message, string? explanation) =>
        throw Seam.NotPorted("StandardProblems__two_sentences_problem");

    public static void ContradictionProblem(CompilerModule cm, Sigil sigil, ParseNode? A, ParseNode? B, Instance? I, string? message, string? explanation) =>
        throw Seam.NotPorted("StandardProblems__contradiction_problem");

    public static void InfsContradictionProblem(CompilerModule cm, Sigil sigil, ParseNode? A, ParseNode? B, InferenceSubject? infs, string? message, string? explanation) =>
        throw Seam.NotPorted("StandardProblems__infs_contradiction_problem");

    public static void TableProblem(CompilerModule cm, Sigil sigil, Table? t, TableColumn? tc, ParseNode? data, string? message) =>
        throw Seam.NotPorted("StandardProblems__table_problem");

    public static void EquationProblem(CompilerModule cm, Sigil sigil, Equation? eqn, string? p, string? text) =>
        throw Seam.NotPorted("StandardProblems__equation_problem");

    public static void EquationProblemS(CompilerModule cm, Sigil sigil, Equation? eqn, TextStream? p, string? text) =>
        throw Seam.NotPorted("StandardProblems__equation_problem_S");

    public static void EquationSymbolProblem(CompilerModule cm, Sigil sigil, Equation? eqn, Wording W, string? text) =>
        throw Seam.NotPorted("StandardProblems__equation_symbol_problem");

    public static void InlineProblem(CompilerModule cm, Sigil sigil, IdBody? idb, TextStream? definition, string? message) =>
        throw Seam.NotPorted("StandardProblems__inline_problem");

    public static void TcpProblem(CompilerModule cm, Sigil sigil, TcProblemKit? tck, string? prototype) =>
        throw Seam.NotPorted("StandardProblems__tcp_problem");

    public static void ObjectProblem(CompilerModule cm, Sigil sigil, Instance? I, string? message, string? explanation) =>
        throw Seam.NotPorted("StandardProblems__object_problem");

    public static void ObjectProblemAtSentence(CompilerModule cm, Sigil sigil, Instance? I, string? message, string? explanation) =>
        throw Seam.NotPorted("StandardProblems__object_problem_at_sentence");

    public static void SubjectProblemAtSentence(CompilerModule cm, Sigil sigil, InferenceSubject? infs, string? message, string? explanation) =>
        throw Seam.NotPorted("StandardProblems__subject_problem_at_sentence");

    public static void SubjectCreationProblem(CompilerModule cm, Sigil sigil, InferenceSubject? subj, string? message, string? explanation) =>
        throw Seam.NotPorted("StandardProblems__subject_creation_problem");

    public static void InferenceProblem(CompilerModule cm, Sigil sigil, InferenceSubject? infs, Inference? inf, string? message, string? explanation) =>
        throw Seam.NotPorted("StandardProblems__inference_problem");

    public static void PropertyProblem(CompilerModule cm, Sigil sigil, Property? prn, string? message, string? explanation) =>
        throw Seam.NotPorted("StandardProblems__property_problem");

    public static void ExtensionProblem(CompilerModule cm, Sigil sigil, InformExtension? E, string? message) =>
        throw Seam.NotPorted("StandardProblems__extension_problem");

    public static void ReleaseProblem(CompilerModule cm, Sigil sigil, string? message, Filename? name) =>
        throw Seam.NotPorted("StandardProblems__release_problem");

    public static void ReleaseProblemPath(CompilerModule cm, Sigil sigil, string? message, Pathname? path) =>
        throw Seam.NotPorted("StandardProblems__release_problem_path");

    public static void ReleaseProblemAtSentence(CompilerModule cm, Sigil sigil, string? message, Filename? name) =>
        throw Seam.NotPorted("StandardProblems__release_problem_at_sentence");

    public static void MapProblem(CompilerModule cm, Sigil sigil, ParseNode? q, string? message) =>
        throw Seam.NotPorted("StandardProblems__map_problem");

    public static void MapProblemWantedBut(CompilerModule cm, Sigil sigil, ParseNode? q, string? iWantedA, int vw1) =>
        throw Seam.NotPorted("StandardProblems__map_problem_wanted_but");
}
