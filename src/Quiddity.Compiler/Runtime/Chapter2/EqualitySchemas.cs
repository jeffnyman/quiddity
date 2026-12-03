// Ported from Inform 7, runtime module: Chapter 2/Equality Schemas.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class EqualitySchemas
{
    public static TextStream? InterpretEquality(CompilerModule cm, Kind? left, Kind? right) =>
        throw Seam.NotPorted("EqualitySchemas__interpret_equality");
}
