// Ported from Inform 7, runtime module: Chapter 6/Inferences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTInferences
{
    public static void Index(CompilerModule cm, PackageRequest? pack, int hl, InferenceSubject? infs, int brief) =>
        throw Seam.NotPorted("RTInferences__index");

    public static void IndexProvided(CompilerModule cm, TextStream? OUT, InferenceSubject? infs, int boolean, int c, string? cert, int brief) =>
        throw Seam.NotPorted("RTInferences__index_provided");

    public static void IndexSpecific(CompilerModule cm, PackageRequest? pack, int hl, InferenceSubject? infs) =>
        throw Seam.NotPorted("RTInferences__index_specific");

    public static void IndexEitherOr(CompilerModule cm, TextStream? OUT, Property? prn) =>
        throw Seam.NotPorted("RTInferences__index_either_or");

    public static void IndexPermissions(CompilerModule cm, TextStream? OUT, Property? prn) =>
        throw Seam.NotPorted("RTInferences__index_permissions");
}
