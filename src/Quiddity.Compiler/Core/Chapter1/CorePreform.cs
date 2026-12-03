// Ported from Inform 7, core module: Chapter 1/Core Preform.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public static partial class CorePreform
{
    public static int Load(CompilerModule cm, InformLanguage? L) =>
        throw Seam.NotPorted("CorePreform__load");

    public static void PreformError(CompilerModule cm, WordAssemblage baseText, Nonterminal? nt, Production? pr, string? message) =>
        throw Seam.NotPorted("CorePreform__preform_error");

    public static void InflectionsProblem(CompilerModule cm, Nonterminal? nt, InformLanguage? nl, TextStream? err) =>
        throw Seam.NotPorted("CorePreform__inflections_problem");

    public static void SetCoreInternalNTIs(CompilerModule cm) =>
        throw Seam.NotPorted("CorePreform__set_core_internal_NTIs");

    public static void SetCoreInternalRequirements(CompilerModule cm) =>
        throw Seam.NotPorted("CorePreform__set_core_internal_requirements");

    public static void MarkNtAsRequiringItselfArticled(CompilerModule cm, Nonterminal? nt) =>
        throw Seam.NotPorted("CorePreform__mark_nt_as_requiring_itself_articled");
}
