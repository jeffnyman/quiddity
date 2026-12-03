// Ported from Inform 7, runtime module: Chapter 6/Property Values.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int PropertyTraverseCount; // property_traverse_count
}

public static partial class RTPropertyValues
{
    public static void CompileValuesForInstance(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTPropertyValues__compile_values_for_instance");

    public static void CompileValuesForKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTPropertyValues__compile_values_for_kind");

    public static void EmitSubject(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("RTPropertyValues__emit_subject");

    public static void BeginTraverse(CompilerModule cm) =>
        throw Seam.NotPorted("RTPropertyValues__begin_traverse");

    public static int VisitedInTraverse(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("RTPropertyValues__visited_in_traverse");

    public static void CheckKindCanHaveProperty(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTPropertyValues__check_kind_can_have_property");
}
