// Ported from Inform 7, runtime module: Chapter 2/Showme Command.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int ShowmeIsActive; // SHOWME_is_active
}

public static partial class RTShowmeCommand
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("RTShowmeCommand__start");

    public static int NeededForKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTShowmeCommand__needed_for_kind");

    public static int NeededForInstance(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTShowmeCommand__needed_for_instance");

    public static void CompileKindShowmeFn(CompilerModule cm, InterName? iname, Kind? K) =>
        throw Seam.NotPorted("RTShowmeCommand__compile_kind_showme_fn");

    public static void CompileInstanceShowmeFn(CompilerModule cm, InterName? iname, Instance? I) =>
        throw Seam.NotPorted("RTShowmeCommand__compile_instance_showme_fn");

    public static void CompileSHOWMETypeSubj(CompilerModule cm, int val, InferenceSubject? subj, InterSymbol? t0S, InterSymbol? naS) =>
        throw Seam.NotPorted("RTShowmeCommand__compile_SHOWME_type_subj");

    public static int IsPropertyWorthSHOWME(CompilerModule cm, InferenceSubject? subj, Property? prn, InterSymbol? t0S, InterSymbol? naS) =>
        throw Seam.NotPorted("RTShowmeCommand__is_property_worth_SHOWME");

    public static void CompilePropertySHOWME(CompilerModule cm, InferenceSubject? subj, Property? prn, InterSymbol? t0S, InterSymbol? naS) =>
        throw Seam.NotPorted("RTShowmeCommand__compile_property_SHOWME");

    public static int SHOWMEPrimitive(CompilerModule cm, InferenceSubject? subj, Property? prn, int comp, InterSymbol? t0S, InterSymbol? naS) =>
        throw Seam.NotPorted("RTShowmeCommand__SHOWME_primitive");
}
