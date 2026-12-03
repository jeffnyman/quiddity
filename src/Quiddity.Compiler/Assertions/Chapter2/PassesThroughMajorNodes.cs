// Ported from Inform 7, assertions module: Chapter 2/Passes through Major Nodes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>pass_state</c>.</summary>
public sealed class PassState
{
    public int Pass;
    public int NearStartOfExtension;
    public ParseNode? AssemblyPosition;
    public InferenceSubject? ObjectOfSentences;
    public InferenceSubject? SubjectOfSentences;
    public int SubjectSeemsToBePlural;
}

public sealed partial class AssertionsModule
{
    public const int Pass1Smft = 1; // PASS_1_SMFT
    public const int Pass2Smft = 2; // PASS_2_SMFT

    public PassState GlobalPassState = new(); // global_pass_state
}

public static partial class MajorNodes
{
    public static void PrePass(CompilerModule cm) =>
        throw Seam.NotPorted("MajorNodes__pre_pass");

    public static void Pass1(CompilerModule cm) =>
        throw Seam.NotPorted("MajorNodes__pass_1");

    public static void Pass2(CompilerModule cm) =>
        throw Seam.NotPorted("MajorNodes__pass_2");

    public static void Traverse(CompilerModule cm, int pass) =>
        throw Seam.NotPorted("MajorNodes__traverse");

    public static void Visit(CompilerModule cm, ParseNode? p, ref ParseNode? last) =>
        throw Seam.NotPorted("MajorNodes__visit");

    public static void TrySpecialMeaning(CompilerModule cm, int task, ParseNode? p) =>
        throw Seam.NotPorted("MajorNodes__try_special_meaning");

    public static void ExtraSentence(CompilerModule cm, ParseNode? @new) =>
        throw Seam.NotPorted("MajorNodes__extra_sentence");

    public static int TraceParsing(CompilerModule cm, int A) =>
        throw Seam.NotPorted("MajorNodes__trace_parsing");
}
