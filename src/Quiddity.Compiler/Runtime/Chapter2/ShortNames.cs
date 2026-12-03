// Ported from Inform 7, runtime module: Chapter 2/Short Names.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>short_name_notice</c>.</summary>
public sealed class ShortNameNotice : Allocated
{
    public InterName? RoutineIname;
    public InterName? SnnIname;
    public Instance? Namee;
    public InferenceSubject? AfterSubject;
    public int Capped;
}

public sealed partial class RuntimeModule
{
    public Property? PCapShortName; // P_cap_short_name
}

public static partial class ShortNames
{
    public static Property? CapShortNameProperty(CompilerModule cm) =>
        throw Seam.NotPorted("ShortNames__cap_short_name_property");

    public static void CompileCapShortName(CompilerModule cm) =>
        throw Seam.NotPorted("ShortNames__compile_cap_short_name");

    public static InterName? InameForShortNameFn(CompilerModule cm, Instance? I, InferenceSubject? subj, int capped) =>
        throw Seam.NotPorted("ShortNames__iname_for_short_name_fn");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("ShortNames__compilation_agent");
}
