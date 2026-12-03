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
    public static PropertyPermission? Find(CompilerModule cm, InferenceSubject? infs, Property? prn, int allowInheritance)
    {
        Property? prnbar = null;
        if (Properties.IsEitherOr(cm, prn) != 0) prnbar = EitherOrProperties.GetNegation(cm, prn);
        if (prn is not null)
            while (infs is not null)
            {
                foreach (var pp in InferenceSubjects.GetPermissions(cm, infs)!)
                    if (pp.PropertyGranted == prn || pp.PropertyGranted == prnbar)
                        return pp;
                infs = allowInheritance != 0 ? InferenceSubjects.NarrowestBroaderSubject(cm, infs) : null;
            }
        return null;
    }

    public static PropertyPermission? FindAnyObject(CompilerModule cm, Property? prn)
    {
        Property? prnbar = null;
        if (Properties.IsEitherOr(cm, prn) != 0) prnbar = EitherOrProperties.GetNegation(cm, prn);
        if (prn is not null)
        {
            var L = Properties.GetPermissions(cm, prn);
            if (L is not null)
                foreach (var pp in L)
                {
                    var owner = pp.PropertyOwner;
                    while (owner is not null)
                    {
                        if (owner == KindSubjects.FromKind(cm, cm.Kinds.KObject)) return pp;
                        owner = InferenceSubjects.NarrowestBroaderSubject(cm, owner);
                    }
                }
        }
        return null;
    }

    public static PropertyPermission? Grant(CompilerModule cm, InferenceSubject? infs, Property? prn, int allowInheritance)
    {
        var newPp = Find(cm, infs, prn, allowInheritance);
        if (newPp is null)
        {
            cm.Foundation.LogIf(KnowledgeModule.PropertyProvisionDa, "Allowing $j to provide $Y\n", infs, prn);
            // Create the new permission structure
            newPp = cm.Foundation.Memory.Create<PropertyPermission>();
            newPp.PropertyOwner = infs;
            newPp.PropertyGranted = prn;
            newPp.WhereGranted = cm.Syntax.CurrentSentence;
            newPp.CompilationData = RTPropertyPermissions.NewCompilationData(cm, newPp)!;
            InferenceSubjects.NewPermissionGranted(cm, infs, newPp);
            // Add the new permission to the owner's list
            InferenceSubjects.GetPermissions(cm, infs)!.Add(newPp);
            // Add the new permission to the property's list
            Properties.GetPermissions(cm, prn)!.Add(newPp);
            // Notify any interested features of the new permission
            for (var i = 0; i < newPp.FeaturePp.Length; i++) newPp.FeaturePp[i] = null;
            PluginCalls.NewPermissionNotify(cm, newPp);
        }
        return newPp;
    }

    public static Property? GetProperty(CompilerModule cm, PropertyPermission? pp) => pp!.PropertyGranted;

    public static InferenceSubject? GetSubject(CompilerModule cm, PropertyPermission? pp) => pp!.PropertyOwner;

    public static object? GetStorageData(CompilerModule cm, PropertyPermission? pp) => pp!.PpStorageData;

    public static ParseNode? WhereGranted(CompilerModule cm, PropertyPermission? pp) => pp!.WhereGranted;
}
