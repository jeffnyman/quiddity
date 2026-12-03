// Ported from Inform 7, knowledge module: Chapter 4/Property Permissions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>property_permission</c>.</summary>
public sealed class PropertyPermission : Allocated
{
    public InferenceSubject? PropertyOwner;
    public Property? PropertyGranted;
    public ParseNode? WhereGranted;
    public object? PpStorageData;
    public object?[] FeaturePp = new object?[32];
    public PropertyPermissionCompilationData CompilationData = new();
}

public static partial class PropertyPermissions
{
    public static PropertyPermission? Find(CompilerModule cm, InferenceSubject? infs, Property? prn, int allowInheritance) =>
        throw Seam.NotPorted("PropertyPermissions__find");

    public static PropertyPermission? FindAnyObject(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("PropertyPermissions__find_any_object");

    public static PropertyPermission? Grant(CompilerModule cm, InferenceSubject? infs, Property? prn, int allowInheritance) =>
        throw Seam.NotPorted("PropertyPermissions__grant");

    public static Property? GetProperty(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("PropertyPermissions__get_property");

    public static InferenceSubject? GetSubject(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("PropertyPermissions__get_subject");

    public static object? GetStorageData(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("PropertyPermissions__get_storage_data");

    public static ParseNode? WhereGranted(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("PropertyPermissions__where_granted");
}
