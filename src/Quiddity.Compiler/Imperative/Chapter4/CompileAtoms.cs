// Ported from Inform 7, imperative module: Chapter 4/Compile Atoms.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public static partial class CompileAtoms
{
    public static void CodeToPerform(CompilerModule cm, int task, PcalcProp? atom) =>
        throw Seam.NotPorted("CompileAtoms__code_to_perform");

    public static int AnnotateSchema(CompilerModule cm, AnnotatedI6Schema? asch, PcalcProp? atom, int task) =>
        throw Seam.NotPorted("CompileAtoms__annotate_schema");

    public static int IsAnActionVariable(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("CompileAtoms__is_an_action_variable");
}
