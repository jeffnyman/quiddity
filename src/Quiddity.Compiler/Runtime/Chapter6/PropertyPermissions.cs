// Ported from Inform 7, runtime module: Chapter 6/Property Permissions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>property_permission_compilation_data</c>.</summary>
public sealed class PropertyPermissionCompilationData
{
    public InterName? StorageTableIname;
}

public sealed partial class RuntimeModule
{
    public PropertyPermission? LatestStorageWorthyPpCreated; // latest_storage_worthy_pp_created
}

public static partial class RTPropertyPermissions
{
    public static PackageRequest? Home(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("RTPropertyPermissions__home");

    public static InterName? Owner(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("RTPropertyPermissions__owner");

    public static void EmitKindPermissions(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTPropertyPermissions__emit_kind_permissions");

    public static void CompilePermissionsForInstance(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("RTPropertyPermissions__compile_permissions_for_instance");

    public static void EmitPermission(CompilerModule cm, Property? prn, InterSymbol? ownerS, PropertyPermission? pp) =>
        throw Seam.NotPorted("RTPropertyPermissions__emit_permission");

    public static PropertyPermissionCompilationData? NewCompilationData(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("RTPropertyPermissions__new_compilation_data");

    public static void NewStorage(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("RTPropertyPermissions__new_storage");

    public static void SetTableStorageIname(CompilerModule cm, InterName? store) =>
        throw Seam.NotPorted("RTPropertyPermissions__set_table_storage_iname");

    public static InterName? GetTableStorageIname(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("RTPropertyPermissions__get_table_storage_iname");
}
