// Ported from Inform 7, runtime module: Chapter 2/Here, Nowhere and Everywhere.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTSpatial
{
    public static void SchemaHere(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up, AnnotatedI6Schema? asch, Kind? K) =>
        throw Seam.NotPorted("RTSpatial__schema_here");

    public static void SchemaEverywhere(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up, AnnotatedI6Schema? asch, Kind? K) =>
        throw Seam.NotPorted("RTSpatial__schema_everywhere");

    public static void SchemaNowhere(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up, AnnotatedI6Schema? asch, Kind? K) =>
        throw Seam.NotPorted("RTSpatial__schema_nowhere");
}
