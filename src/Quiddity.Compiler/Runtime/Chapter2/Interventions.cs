// Ported from Inform 7, runtime module: Chapter 2/Interventions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class Interventions
{
    public static void MakeAll(CompilerModule cm) =>
        throw Seam.NotPorted("Interventions__make_all");

    public static void MakeForSubject(CompilerModule cm, InterName? iname, InferenceSubject? infs) =>
        throw Seam.NotPorted("Interventions__make_for_subject");

    public static TextStream? ExpandBracketPlus(CompilerModule cm, TextStream? S) =>
        throw Seam.NotPorted("Interventions__expand_bracket_plus");
}
