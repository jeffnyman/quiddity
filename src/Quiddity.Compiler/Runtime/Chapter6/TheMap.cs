// Ported from Inform 7, runtime module: Chapter 6/The Map.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTMap
{
    public static int CompileModelTables(CompilerModule cm) =>
        throw Seam.NotPorted("RTMap__compile_model_tables");

    public static void SetMapSchemas(CompilerModule cm, BinaryPredicate? bp, Instance? I) =>
        throw Seam.NotPorted("RTMap__set_map_schemas");
}
