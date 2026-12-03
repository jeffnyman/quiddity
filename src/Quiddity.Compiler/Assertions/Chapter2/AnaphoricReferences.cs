// Ported from Inform 7, assertions module: Chapter 2/Anaphoric References.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public static partial class Anaphora
{
    public static InferenceSubject? GetCurrentSubject(CompilerModule cm) =>
        throw Seam.NotPorted("Anaphora__get_current_subject");

    public static InferenceSubject? GetCurrentObject(CompilerModule cm) =>
        throw Seam.NotPorted("Anaphora__get_current_object");

    public static int GetCurrentSubjectPlurality(CompilerModule cm) =>
        throw Seam.NotPorted("Anaphora__get_current_subject_plurality");

    public static void NewDiscussion(CompilerModule cm) =>
        throw Seam.NotPorted("Anaphora__new_discussion");

    public static void ChangeDiscussionFromCoupling(CompilerModule cm, ParseNode? px, ParseNode? py) =>
        throw Seam.NotPorted("Anaphora__change_discussion_from_coupling");

    public static void ChangeDiscussionTopic(CompilerModule cm, InferenceSubject? infsx, InferenceSubject? infsy, InferenceSubject? infsyFull) =>
        throw Seam.NotPorted("Anaphora__change_discussion_topic");

    public static InferenceSubject? DiscussedAtNode(CompilerModule cm, ParseNode? pn) =>
        throw Seam.NotPorted("Anaphora__discussed_at_node");

    public static void SubjectOfDiscussionAList(CompilerModule cm) =>
        throw Seam.NotPorted("Anaphora__subject_of_discussion_a_list");
}
