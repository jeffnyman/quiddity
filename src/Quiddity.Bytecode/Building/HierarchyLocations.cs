// Ported from Inform 7, inter/building-module: Chapter 1/Hierarchy Locations.w,
// Location Requirements.w and Translation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Building;

/// <summary>
/// Where a resource must be put in the hierarchy (upstream's <c>location_requirement</c>,
/// a value copied as upstream copies it).
/// </summary>
public struct LocationRequirement
{
    public SubmoduleIdentity? AnySubmodulePackageOfThisIdentity;
    public PackageRequest? ThisExactPackage;
    public int ThisExactPackageNotYetCreated;
    public TextStream? AnyPackageOfThisType;
    public bool AnyEnclosure;
    public bool MustBePlug;
}

/// <summary>Upstream's <c>LocationRequirements::</c>.</summary>
public static class LocationRequirements
{
    public static LocationRequirement Blank() => new()
    {
        AnySubmodulePackageOfThisIdentity = null,
        ThisExactPackage = null,
        ThisExactPackageNotYetCreated = -1,
        AnyPackageOfThisType = null,
        AnyEnclosure = false,
        MustBePlug = false,
    };

    public static LocationRequirement ThisPackage(PackageRequest? P)
    {
        var req = Blank();
        req.ThisExactPackage = P;
        return req;
    }

    public static LocationRequirement AnyPackageOfType(TextStream? ptypeName)
    {
        var req = Blank();
        req.AnyPackageOfThisType = Str.Duplicate(ptypeName);
        return req;
    }

    public static LocationRequirement AnyEnclosure()
    {
        var req = Blank();
        req.AnyEnclosure = true;
        return req;
    }

    public static LocationRequirement ArchitecturalPackage(InterTree I) =>
        ThisPackage(LargeScale.ArchitectureRequest(I));

    public static LocationRequirement Plug()
    {
        var req = Blank();
        req.MustBePlug = true;
        return req;
    }

    public static LocationRequirement LocalSubmodule(SubmoduleIdentity? sid)
    {
        var req = Blank();
        req.AnySubmodulePackageOfThisIdentity = sid;
        return req;
    }

    public static LocationRequirement GenericSubmodule(InterTree I, SubmoduleIdentity sid)
    {
        var req = Blank();
        req.ThisExactPackage = LargeScale.GenericSubmodule(I, sid);
        return req;
    }

    public static LocationRequirement SynopticSubmodule(InterTree I, SubmoduleIdentity sid)
    {
        var req = Blank();
        req.ThisExactPackage = LargeScale.SynopticSubmodule(I, sid);
        return req;
    }

    public static LocationRequirement CompletionSubmodule(InterTree I, SubmoduleIdentity sid)
    {
        var req = Blank();
        req.ThisExactPackage = LargeScale.CompletionSubmodule(I, sid);
        return req;
    }

    public static LocationRequirement ThisExoticPackage(int N)
    {
        var req = Blank();
        req.ThisExactPackageNotYetCreated = N;
        return req;
    }
}

/// <summary>How a resource's name is translated (upstream's <c>name_translation</c>, a value).</summary>
public struct NameTranslation
{
    public TextStream? TranslateTo;
    public bool ThenMakeUnique;
    public InterNameGenerator? NameGenerator;
    public bool Derive;
    public bool ByImposition;
}

/// <summary>Upstream's <c>Translation::</c>.</summary>
public static class Translation
{
    public static NameTranslation Same() => new()
    {
        TranslateTo = null,
        ThenMakeUnique = false,
        NameGenerator = null,
        Derive = false,
        ByImposition = false,
    };

    public static NameTranslation Uniqued()
    {
        var nt = Same();
        nt.ThenMakeUnique = true;
        return nt;
    }

    public static NameTranslation Imposed()
    {
        var nt = Same();
        nt.ByImposition = true;
        return nt;
    }

    public static NameTranslation To(TextStream? S)
    {
        var nt = Same();
        nt.TranslateTo = S;
        return nt;
    }

    public static NameTranslation ToUniqued(TextStream? S)
    {
        var nt = Same();
        nt.TranslateTo = S;
        nt.ThenMakeUnique = true;
        return nt;
    }

    public static NameTranslation Prefix(TextStream? S)
    {
        var nt = Same();
        nt.NameGenerator = InterNames.MultipleUseGenerator(S, null, null);
        nt.Derive = true;
        return nt;
    }

    public static NameTranslation Suffix(TextStream? S)
    {
        var nt = Same();
        nt.NameGenerator = InterNames.MultipleUseGenerator(null, null, S);
        nt.Derive = true;
        return nt;
    }

    public static NameTranslation Generate(TextStream? S)
    {
        var nt = Same();
        nt.NameGenerator = InterNames.MultipleUseGenerator(null, S, null);
        return nt;
    }
}

/// <summary>Upstream's <c>hierarchy_location</c>: a named resource and where it lives.</summary>
public sealed class HierarchyLocation
{
    public int AccessNumber;
    public TextStream? AccessName;
    public TextStream? FunctionPackageName;
    public TextStream? DatumPackageName;
    public InterName? EquatesToIname;
    public TextStream? PackageType;
    public NameTranslation Trans;
    public LocationRequirement Requirements;
}

/// <summary>Upstream's <c>hierarchy_attachment_point</c>: a place where packages are attached.</summary>
public sealed class HierarchyAttachmentPoint
{
    public int HapId;
    public TextStream? NameStem;
    public TextStream? Type;
    public LocationRequirement Requirements;
}

/// <summary>Upstream's <c>HierarchyLocations::</c>.</summary>
public static class HierarchyLocations
{
    public static HierarchyLocation New(int id, LocationRequirement req) => new()
    {
        AccessNumber = id,
        AccessName = null,
        FunctionPackageName = null,
        DatumPackageName = null,
        EquatesToIname = null,
        PackageType = null,
        Trans = Translation.Same(),
        Requirements = req,
    };

    public static HierarchyLocation Ctr(InterTree I, int id, TextStream? name, NameTranslation nt, LocationRequirement req)
    {
        var hl = New(id, req);
        hl.AccessName = Str.Duplicate(name);
        hl.Trans = nt;
        Index(I, hl);
        return hl;
    }

    public static HierarchyLocation Con(InterTree I, int id, TextStream? name, LocationRequirement req) =>
        Ctr(I, id, name, Translation.Same(), req);

    public static HierarchyLocation Fun(InterTree I, int id, TextStream? name, NameTranslation nt, LocationRequirement req)
    {
        var hl = New(id, req);
        hl.AccessName = Str.Duplicate(nt.TranslateTo);
        hl.FunctionPackageName = Str.Duplicate(name);
        hl.Trans = nt;
        Index(I, hl);
        return hl;
    }

    public static HierarchyLocation Pkg(InterTree I, int id, TextStream? name, TextStream? ptypeName, LocationRequirement req)
    {
        var hl = New(id, req);
        hl.AccessName = Str.Duplicate(name);
        hl.PackageType = Str.Duplicate(ptypeName);
        Index(I, hl);
        return hl;
    }

    public static HierarchyLocation Dat(InterTree I, int id, TextStream? name, NameTranslation nt, LocationRequirement req)
    {
        var hl = New(id, req);
        hl.AccessName = Str.Duplicate(nt.TranslateTo);
        hl.DatumPackageName = Str.Duplicate(name);
        hl.Trans = nt;
        Index(I, hl);
        return hl;
    }

    public static void Index(InterTree I, HierarchyLocation hl)
    {
        var id = hl.AccessNumber;
        if (id >= 0 && id < I.Site.HLsIndexedById.Length)
            I.Site.HLsIndexedById[id] = hl;
        if (hl.Requirements.AnyPackageOfThisType is null)
        {
            Dictionaries.Create(I.Site.HLsIndexedByName, hl.AccessName);
            Dictionaries.WriteValue(I.Site.HLsIndexedByName, hl.AccessName, hl);
        }
    }

    public static HierarchyLocation IdToHL(InterTree I, int id)
    {
        if (id < 0 || id >= I.Site.HLsIndexedById.Length) InternalErrorException.Raise("HL ID out of range", "inter/building-module/Chapter 1/Hierarchy Locations.w", 138);
        if (I.Site.HLsIndexedById[id] is null) InternalErrorException.Raise("undeclared HL ID", "inter/building-module/Chapter 1/Hierarchy Locations.w", 139);
        return I.Site.HLsIndexedById[id]!;
    }

    public static HierarchyLocation? NameToHL(InterTree I, TextStream? name)
    {
        if (Str.Len(name) == 0) InternalErrorException.Raise("empty HL name", "inter/building-module/Chapter 1/Hierarchy Locations.w", 144);
        if (Dictionaries.Find(I.Site.HLsIndexedByName, name) is null) return null;
        return (HierarchyLocation?)Dictionaries.ReadValue(I.Site.HLsIndexedByName, name);
    }

    public static InterName Iname(InterTree I, int id) => FindOrCreateIname(I, IdToHL(I, id));

    public static InterName? NameToIname(InterTree I, TextStream? name)
    {
        var hl = NameToHL(I, name);
        if (hl is null) return null;
        return FindOrCreateIname(I, hl);
    }

    /// <summary>Upstream's paragraph "Find or create the iname for this location".</summary>
    private static InterName FindOrCreateIname(InterTree I, HierarchyLocation hl)
    {
        if (hl.Requirements.AnyPackageOfThisType is not null)
            InternalErrorException.Raise("this must be found with HierarchyLocations__iip", "inter/building-module/Chapter 1/Hierarchy Locations.w", 181);

        if (hl.EquatesToIname is not null) return hl.EquatesToIname;

        if (hl.Requirements.MustBePlug)
        {
            hl.EquatesToIname = InterNames.ExplicitlyNamedPlug(I, hl.AccessName);
            return hl.EquatesToIname;
        }

        var pack = hl.Requirements.ThisExactPackage;
        if (hl.Requirements.ThisExactPackageNotYetCreated >= 0)
            pack = ExoticPackage(I, hl.Requirements.ThisExactPackageNotYetCreated, true);
        if (pack is null) InternalErrorException.Raise("package can't be found", "inter/building-module/Chapter 1/Hierarchy Locations.w", 199);

        if (Str.Len(hl.FunctionPackageName) > 0)
        {
            hl.EquatesToIname = Packaging.Function(I,
                InterNames.ExplicitlyNamed(hl.FunctionPackageName, pack), hl.AccessName);
        }
        else if (Str.Len(hl.DatumPackageName) > 0)
        {
            hl.EquatesToIname = Packaging.DatumText(I,
                InterNames.ExplicitlyNamed(hl.DatumPackageName, pack), hl.AccessName);
        }
        else
        {
            hl.EquatesToIname = InterNames.ExplicitlyNamed(hl.AccessName, pack);
        }

        if (hl.Trans.TranslateTo is not null)
            InterNames.SetTranslation(hl.EquatesToIname, hl.Trans.TranslateTo);

        return hl.EquatesToIname;
    }

    /// <summary>
    /// Upstream's <c>Hierarchy::exotic_package</c>, available only with the core module
    /// (a hook here); without it, an internal error.
    /// </summary>
    private static PackageRequest? ExoticPackage(InterTree I, int N, bool mustExist)
    {
        var hook = BuildingModule.Of(I).ExoticPackage;
        if (hook is null) InternalErrorException.Raise("exotic packages are not available in inter");
        var pack = hook!(N);
        if (mustExist && pack is null) InternalErrorException.Raise("unable to determine package and therefore iname", "inter/building-module/Chapter 1/Hierarchy Locations.w", 204);
        return pack;
    }

    public static InterName MakeInameIn(InterTree I, int id, PackageRequest? P) =>
        Iip(I, id, P, Wordings.EmptyWording, null, -1, null, InterNames.DefaultInameTruncation);

    public static InterName MakeInameWithSpecificTranslation(InterTree I, int id, TextStream? translation, PackageRequest? P) =>
        Iip(I, id, P, Wordings.EmptyWording, null, -1, translation, InterNames.DefaultInameTruncation);

    public static InterName MakeInameWithMemo(InterTree I, int id, PackageRequest? P, Wording W) =>
        Iip(I, id, P, W, null, -1, null, InterNames.DefaultInameTruncation);

    public static InterName MakeInameWithShorterMemo(InterTree I, int id, PackageRequest? P, Wording W) =>
        Iip(I, id, P, W, null, -1, null, InterNames.DefaultInameTruncation - 5);

    public static InterName MakeInameWithMemoAndValue(InterTree I, int id, PackageRequest? P, Wording W, int x) =>
        Iip(I, id, P, W, null, x, null, InterNames.DefaultInameTruncation);

    public static InterName MakeInameWithShorterMemoAndValue(InterTree I, int id, PackageRequest? P, Wording W, int x) =>
        Iip(I, id, P, W, null, x, null, InterNames.DefaultInameTruncation - 10);

    public static InterName DeriveInameIn(InterTree I, int id, InterName? from, PackageRequest? P) =>
        Iip(I, id, P, Wordings.EmptyWording, from, -1, null, InterNames.DefaultInameTruncation);

    public static InterName DeriveInameInTranslating(InterTree I, int id, InterName from, PackageRequest? P)
    {
        var f = I.Module.Foundation;
        var iname = Iip(I, id, P, Wordings.EmptyWording, from, -1, null, InterNames.DefaultInameTruncation);
        var F = Str.New();
        f.WriteTo(F, "%n", from);
        if (Str.Ne(F, InterNames.GetTranslation(from)))
        {
            var hl = IdToHL(I, id);
            if (hl.Trans.NameGenerator is not null)
            {
                var T = Str.New();
                f.WriteTo(T, "%S", InterNames.GetTranslation(from));
                var TT = Str.New();
                Str.Truncate(T, 30 - Str.Len(hl.Trans.NameGenerator.DerivedPrefix)
                    - Str.Len(hl.Trans.NameGenerator.DerivedSuffix));
                f.WriteTo(TT, "%S%S%S", hl.Trans.NameGenerator.DerivedPrefix, T, hl.Trans.NameGenerator.DerivedSuffix);
                InterNames.SetTranslation(iname, Str.Duplicate(TT));
            }
        }
        return iname;
    }

    public static InterName Iip(InterTree I, int id, PackageRequest? P, Wording W, InterName? deriveFrom,
        int fix, TextStream? imposedName, int truncation)
    {
        var hl = IdToHL(I, id);

        // Check that the package request is of the right type
        if (hl.Requirements.AnyPackageOfThisType is null && !hl.Requirements.AnyEnclosure)
            InternalErrorException.Raise("this must be found with HierarchyLocations__iname", "inter/building-module/Chapter 1/Hierarchy Locations.w", 401);

        if (hl.Requirements.AnyEnclosure)
        {
            if (!LargeScale.PackageTypeEnclosing(P!.EventualType))
                InternalErrorException.Raise("subpackage not in enclosing superpackage", "inter/building-module/Chapter 1/Hierarchy Locations.w", 405);
        }
        else if (P is null)
        {
            InternalErrorException.Raise("iname in null package", "inter/building-module/Chapter 1/Hierarchy Locations.w", 407);
        }
        else if (P.EventualType != LargeScale.PackageType(I, hl.Requirements.AnyPackageOfThisType))
        {
            var f = I.Module.Foundation;
            f.Log("Access name: %S, function: %S\n", hl.AccessName, hl.FunctionPackageName);
            f.Log("Have type: $3, required: %S\n", P.EventualType, hl.Requirements.AnyPackageOfThisType);
            InternalErrorException.Raise("iname in superpackage of the wrong type", "inter/building-module/Chapter 1/Hierarchy Locations.w", 414);
        }

        InterName iname;
        if (hl.Trans.TranslateTo is not null)
        {
            iname = MakeTheIname(I, hl, P, W, imposedName, truncation, hl.Trans.TranslateTo);
        }
        else if (hl.Trans.ByImposition)
        {
            iname = MakeTheIname(I, hl, P, W, imposedName, truncation, null);
        }
        else if (hl.Trans.NameGenerator is not null)
        {
            var T = Str.New();
            var words = BuildingModule.Of(I).Words;
            var tempIname = deriveFrom is not null
                ? InterNames.Derived(hl.Trans.NameGenerator, deriveFrom, W, words)
                : InterNames.Generated(hl.Trans.NameGenerator, fix, W, words);
            W = Wordings.EmptyWording;
            I.Module.Foundation.WriteTo(T, "%n", tempIname);
            Str.Truncate(T, truncation + 5);
            iname = MakeTheIname(I, hl, P, W, imposedName, truncation, T);
        }
        else
        {
            iname = MakeTheIname(I, hl, P, W, imposedName, truncation, null);
        }

        if (hl.Trans.ThenMakeUnique) InterNames.SetFlag(iname, InterSymbol.MakeNameUniqueIsymf);
        return iname;
    }

    /// <summary>Upstream's paragraph "Make the actual iname".</summary>
    private static InterName MakeTheIname(InterTree I, HierarchyLocation hl, PackageRequest? P, Wording W,
        TextStream? imposedName, int truncation, TextStream? T)
    {
        InterName iname;
        if (Str.Len(hl.FunctionPackageName) > 0)
        {
            iname = Packaging.Function(I, InterNames.ExplicitlyNamed(hl.FunctionPackageName, P), null);
        }
        else if (hl.Trans.ByImposition)
        {
            iname = InterNames.ExplicitlyNamedWithMemo(imposedName, P, W, truncation);
        }
        else if (Str.Len(hl.AccessName) == 0)
        {
            iname = InterNames.ExplicitlyNamedWithMemo(T, P, W, truncation);
        }
        else
        {
            iname = InterNames.ExplicitlyNamedWithMemo(hl.AccessName, P, W, truncation);
        }
        if (Str.Len(T) > 0 && hl.AccessName is not null) InterNames.SetTranslation(iname, T);
        return iname;
    }

    public static PackageRequest Subpackage(InterTree I, int id, PackageRequest? P)
    {
        var hl = IdToHL(I, id);

        if (P is null) InternalErrorException.Raise("no superpackage", "inter/building-module/Chapter 1/Hierarchy Locations.w", 438);
        if (hl.PackageType is null) InternalErrorException.Raise("HL does not specify a type", "inter/building-module/Chapter 1/Hierarchy Locations.w", 439);
        if (hl.Requirements.AnyPackageOfThisType is not null)
        {
            if (P!.EventualType != LargeScale.PackageType(I, hl.Requirements.AnyPackageOfThisType))
                InternalErrorException.Raise("subpackage in superpackage of wrong type", "inter/building-module/Chapter 1/Hierarchy Locations.w", 443);
        }
        else if (hl.Requirements.AnyEnclosure)
        {
            if (!LargeScale.PackageTypeEnclosing(P!.EventualType))
                InternalErrorException.Raise("subpackage not in enclosing superpackage", "inter/building-module/Chapter 1/Hierarchy Locations.w", 446);
        }
        else InternalErrorException.Raise("HL does not call for a package", "inter/building-module/Chapter 1/Hierarchy Locations.w", 447);

        return Packaging.Request(I,
            InterNames.ExplicitlyNamed(hl.AccessName, P),
            LargeScale.PackageType(I, hl.PackageType));
    }

    // ------------------------------------------------------------------------
    // Attachment points

    public static HierarchyAttachmentPoint Att(InterTree I, int id, TextStream? stem, TextStream? ptypeName,
        LocationRequirement req)
    {
        if (id < 0 || id >= I.Site.HAPsIndexedById.Length) InternalErrorException.Raise("HAP ID out of range", "inter/building-module/Chapter 1/Hierarchy Locations.w", 477);
        var hap = new HierarchyAttachmentPoint
        {
            HapId = id,
            Requirements = req,
            NameStem = Str.Duplicate(stem),
            Type = Str.Duplicate(ptypeName),
        };
        I.Site.HAPsIndexedById[hap.HapId] = hap;
        return hap;
    }

    public static HierarchyAttachmentPoint IdToHAP(InterTree I, int id)
    {
        if (id < 0 || id >= I.Site.HAPsIndexedById.Length) InternalErrorException.Raise("HAP ID out of range", "inter/building-module/Chapter 1/Hierarchy Locations.w", 488);
        if (I.Site.HAPsIndexedById[id] is null) InternalErrorException.Raise("undeclared HAP ID", "inter/building-module/Chapter 1/Hierarchy Locations.w", 489);
        return I.Site.HAPsIndexedById[id]!;
    }

    public static PackageRequest AttachNewPackage(InterTree I, ModuleRequest? M, PackageRequest? R, int hapId)
    {
        var hap = IdToHAP(I, hapId);
        if (hap.Requirements.AnySubmodulePackageOfThisIdentity is not null)
        {
            if (M is not null) R = LargeScale.RequestSubmoduleOf(I, M, hap.Requirements.AnySubmodulePackageOfThisIdentity);
            else R = LargeScale.GenericSubmodule(I, hap.Requirements.AnySubmodulePackageOfThisIdentity);
        }
        else if (hap.Requirements.ThisExactPackage is not null)
        {
            R = hap.Requirements.ThisExactPackage;
        }
        else if (hap.Requirements.ThisExactPackageNotYetCreated >= 0)
        {
            R = ExoticPackage(I, hap.Requirements.ThisExactPackageNotYetCreated, false);
        }
        else if (hap.Requirements.AnyPackageOfThisType is not null)
        {
            if (R is null || R.EventualType != LargeScale.PackageType(I, hap.Requirements.AnyPackageOfThisType))
                InternalErrorException.Raise("subpackage in wrong superpackage", "inter/building-module/Chapter 1/Hierarchy Locations.w", 528);
        }

        return Packaging.Request(I,
            Packaging.MakeInameWithin(R, hap.NameStem),
            LargeScale.PackageType(I, hap.Type));
    }

    public static void ClearSiteData(InterTree I)
    {
        var B = I.Site;
        B.HLsIndexedByName = Dictionaries.New(512, false);
        var b = I.Module.Building;
        B.HLsIndexedById = new HierarchyLocation?[b?.NoDefinedHlValues ?? 1];
        B.HAPsIndexedById = new HierarchyAttachmentPoint?[b?.NoDefinedHapValues ?? 1];
    }

    public static InterName? FindByName(InterTree I, TextStream? name)
    {
        if (Str.Len(name) == 0) InternalErrorException.Raise("empty extern", "inter/building-module/Chapter 1/Hierarchy Locations.w", 564);
        var attempt = NameToIname(I, name);
        if (attempt is null)
        {
            Con(I, -1, name, LocationRequirements.Plug());
            attempt = NameToIname(I, name);
        }
        return attempt;
    }

    public static InterName? FindByImpliedName(InterTree I, TextStream? name, TextStream? fromNamespace)
    {
        if (Str.Len(name) == 0) InternalErrorException.Raise("empty extern", "inter/building-module/Chapter 1/Hierarchy Locations.w", 575);
        var attempt = NameToIname(I, name);
        if (attempt is null)
        {
            var N = Str.New();
            I.Module.Foundation.WriteTo(N, "implied`%S`%S", fromNamespace, name);
            Con(I, -1, N, LocationRequirements.Plug());
            attempt = NameToIname(I, N);
        }
        return attempt;
    }
}
