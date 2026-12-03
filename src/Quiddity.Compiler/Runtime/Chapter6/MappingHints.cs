// Ported from Inform 7, runtime module: Chapter 6/Mapping Hints.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTMappingHints
{
    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTMappingHints__compile");

    public static void ApplyMetadataFromWideString(CompilerModule cm, PackageRequest? P, int hl, WideText wide) =>
        throw Seam.NotPorted("RTMappingHints__apply_metadata_from_wide_string");
}
