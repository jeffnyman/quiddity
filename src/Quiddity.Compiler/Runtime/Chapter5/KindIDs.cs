// Ported from Inform 7, runtime module: Chapter 5/Kind IDs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>runtime_kind_structure</c>.</summary>
public sealed class RuntimeKindStructure : Allocated
{
    public Kind? KindDescribed;
    public ParseNode? DefaultRequestedHere;
    public int MakeDefault;
    public PackageRequest? RksPackage;
    public InterName? RksIname;
    public int DefaultCreated;
    public InterName? RksDvIname;
}

public static partial class RTKindIDs
{
    public static TextStream? IdentifierForWeakID(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindIDs__identifier_for_weak_ID");

    public static InterName? WeakIname(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindIDs__weak_iname");

    public static InterName? WeakInameOfConstructor(CompilerModule cm, KindConstructor? kc) =>
        throw Seam.NotPorted("RTKindIDs__weak_iname_of_constructor");

    public static void WriteWeakIdentifier(CompilerModule cm, TextStream? OUT, Kind? K) =>
        throw Seam.NotPorted("RTKindIDs__write_weak_identifier");

    public static void EmitWeakIDAsVal(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindIDs__emit_weak_ID_as_val");

    public static void StrongIDArrayEntry(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindIDs__strong_ID_array_entry");

    public static void EmitStrongIDAsVal(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindIDs__emit_strong_ID_as_val");

    public static void DefineConstantAsStrongId(CompilerModule cm, InterName? iname, Kind? K) =>
        throw Seam.NotPorted("RTKindIDs__define_constant_as_strong_id");

    public static RuntimeKindStructure? GetRks(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTKindIDs__get_rks");

    public static InterName? DefaultValueFromRks(CompilerModule cm, RuntimeKindStructure? rks) =>
        throw Seam.NotPorted("RTKindIDs__default_value_from_rks");

    public static void CompileStructures(CompilerModule cm) =>
        throw Seam.NotPorted("RTKindIDs__compile_structures");

    public static int EmitElementOfCondition(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? subj, InterSymbol? t0S) =>
        throw Seam.NotPorted("RTKindIDs__emit_element_of_condition");
}
