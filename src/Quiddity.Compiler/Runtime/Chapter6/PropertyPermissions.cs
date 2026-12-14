// Ported from Inform 7, runtime module: Chapter 6/Property Permissions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using QKinds = Quiddity.Kinds.Kinds;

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
    public static PackageRequest? Home(CompilerModule cm, InferenceSubject? subj)
    {
        PackageRequest? pack = null;
        var I = InstanceSubjects.ToInstance(cm, subj);
        if (I is not null) pack = RTInstances.Package(cm, I);
        var K = KindSubjects.ToKind(cm, subj);
        if (K is not null) pack = RTKindConstructors.KindPackage(cm, K);
        return pack;
    }

    public static InterName? Owner(CompilerModule cm, InferenceSubject? subj)
    {
        InterName? iname = null;
        var I = InstanceSubjects.ToInstance(cm, subj);
        if (I is not null) iname = RTInstances.ValueIname(cm, I);
        var K = KindSubjects.ToKind(cm, subj);
        if (K is not null) iname = RTKindDeclarations.Iname(cm, K);
        return iname;
    }

    public static void EmitKindPermissions(CompilerModule cm, Kind? K)
    {
        var subj = KindSubjects.FromKind(cm, K);
        var perms = InferenceSubjects.GetPermissions(cm, subj);
        var c = perms?.Count ?? 0;
        if (c == 0) return;
        if (RTKindConstructors.IsNonstandardEnumeration(cm, K) != 0)
            InternalErrorException.Raise("nonstandard enumeration with properties", "inform7/runtime-module/Chapter 6/Property Permissions.w", 37);
        var save = Packaging.Enter(Home(cm, subj));
        var ownerS = Produce.KindToSymbol(cm.Building, K);
        foreach (var pp in perms!)
            EmitPermission(cm, pp.PropertyGranted, ownerS, pp);
        if (QKinds.Eq(K, cm.Kinds.KObject))
        {
            foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
                if (prn.InterLevelOnly != 0)
                    EmitPermission(cm, prn, ownerS, null);
        }
        Packaging.Exit(Emit.Tree(cm), save);
    }

    public static void CompilePermissionsForInstance(CompilerModule cm, Instance? I)
    {
        var subj = Instances.AsSubject(cm, I);
        var perms = InferenceSubjects.GetPermissions(cm, subj);
        var c = perms?.Count ?? 0;
        if (c == 0) return;
        var instIname = RTInstances.ValueIname(cm, I);
        var instS = InterNames.ToSymbol(instIname!);
        var save = Packaging.Enter(Home(cm, subj));
        foreach (var pp in perms!)
            EmitPermission(cm, pp.PropertyGranted, instS, null);
        Packaging.Exit(Emit.Tree(cm), save);
    }

    public static void EmitPermission(CompilerModule cm, Property? prn, InterSymbol? ownerS, PropertyPermission? pp)
    {
        if (Properties.IsEitherOr(cm, prn) != 0 &&
            prn!.CompilationData.StoreInNegation != 0) return;
        InterName? storageIname = null;
        if (pp is not null) storageIname = GetTableStorageIname(cm, pp);
        Emit.Permission(cm, prn, ownerS, storageIname);
    }

    public static PropertyPermissionCompilationData? NewCompilationData(CompilerModule cm, PropertyPermission? pp) =>
        new() { StorageTableIname = null };

    public static void NewStorage(CompilerModule cm, PropertyPermission? pp) =>
        cm.Runtime.LatestStorageWorthyPpCreated = pp;

    public static void SetTableStorageIname(CompilerModule cm, InterName? store)
    {
        var pp = cm.Runtime.LatestStorageWorthyPpCreated;
        if (pp is not null)
            pp.CompilationData!.StorageTableIname = store;
    }

    public static InterName? GetTableStorageIname(CompilerModule cm, PropertyPermission? pp)
    {
        if (pp is null) return null;
        return pp.CompilationData!.StorageTableIname;
    }
}
