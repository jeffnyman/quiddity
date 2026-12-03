// Ported from Inform 7, runtime module: Chapter 5/Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>instance_compilation_data</c>.</summary>
public sealed class InstanceCompilationData
{
    public PackageRequest? InstancePackage;
    public InterName? InstanceIname;
    public List<ParseNode>? Usages;
    public int DeclarationSequenceNumber;
    public int HasExplicitRuntimeValue;
    public int ExplicitRuntimeValue;
    public TextStream? AccessibilityName;
}

public sealed partial class RuntimeModule
{
    public const int AbbrevRoomsTo = 2; // ABBREV_ROOMS_TO
}

public sealed partial class RuntimeNonterminals
{
    private int MapNameAbbreviationOmissionWordsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("map_name_abbreviation_omission_words_NTMC");
}

public static partial class RTInstances
{
    public static InstanceCompilationData? NewCompilationData(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTInstances__new_compilation_data");

    public static InterName? ValueIname(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTInstances__value_iname");

    public static PackageRequest? Package(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTInstances__package");

    public static void NoteUsage(CompilerModule cm, Instance? I, ParseNode? NB) =>
        throw Seam.NotPorted("RTInstances__note_usage");

    public static void SetAccessibilityName(CompilerModule cm, Instance? I, TextStream? name) =>
        throw Seam.NotPorted("RTInstances__set_accessibility_name");

    public static int CompileAll(CompilerModule cm, InferenceSubjectFamily? family, int ignored) =>
        throw Seam.NotPorted("RTInstances__compile_all");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTInstances__compilation_agent");

    public static void XrefMetadata(CompilerModule cm, Instance? I, int hl, Instance? X) =>
        throw Seam.NotPorted("RTInstances__xref_metadata");

    public static void SetExplicitRuntimeValue(CompilerModule cm, Instance? I, int val) =>
        throw Seam.NotPorted("RTInstances__set_explicit_runtime_value");

    public static int OutOfPlace(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTInstances__out_of_place");

    public static void SetTranslation(CompilerModule cm, Instance? I, TextStream? identifier) =>
        throw Seam.NotPorted("RTInstances__set_translation");

    public static int EmitElementOfCondition(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? infs, InterSymbol? t0S) =>
        throw Seam.NotPorted("RTInstances__emit_element_of_condition");
}
