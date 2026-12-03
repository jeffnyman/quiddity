// Ported from Inform 7, imperative module: Chapter 4/Compile Loops.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int MaxLoopDomainSchemaLength = 1000; // MAX_LOOP_DOMAIN_SCHEMA_LENGTH
}

public static partial class CompileLoops
{
    public static void ThroughMatches(CompilerModule cm, ParseNode? spec, LocalVariable? v1) =>
        throw Seam.NotPorted("CompileLoops__through_matches");

    public static void Iterate(CompilerModule cm, ParseNode? spec, LocalVariable? fromv) =>
        throw Seam.NotPorted("CompileLoops__iterate");

    public static int Schema(CompilerModule cm, I6Schema? sch, Kind? K) =>
        throw Seam.NotPorted("CompileLoops__schema");

    public static void ThroughList(CompilerModule cm, ParseNode? spec, LocalVariable? valVar) =>
        throw Seam.NotPorted("CompileLoops__through_list");
}
