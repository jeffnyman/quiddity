// Ported from Inform 7, knowledge module: Chapter 4/Conditions of Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>condition_of_subject</c>.</summary>
public sealed class ConditionOfSubject : Allocated
{
    public InferenceSubject? ConditionOf;
    public int ConditionAnonymouslyNamed;
}

public static partial class ConditionsOfSubjects
{
    public static ConditionOfSubject? New(CompilerModule cm, InferenceSubject? subj, int anon) =>
        throw Seam.NotPorted("ConditionsOfSubjects__new");

    public static Property? Parse(CompilerModule cm, InferenceSubject? infs, Wording condW, ParseNode? set, ref int already) =>
        throw Seam.NotPorted("ConditionsOfSubjects__parse");

    public static InferenceSubject? OfWhat(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("ConditionsOfSubjects__of_what");
}
