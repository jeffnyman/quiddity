// Ported from Inform 7, knowledge module: Chapter 5/Indefinite Appearance.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public static partial class PropertiesAppearance
{
    public static void Infer(CompilerModule cm, InferenceSubject? infs, ParseNode? spec) =>
        throw Seam.NotPorted("Properties__Appearance__infer");

    public static void Reallocate(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("Properties__Appearance__reallocate");
}
