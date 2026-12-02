// Ported from inweb, foundation module: Chapter 7/Licence Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>A standard open source licence (upstream's <c>open_source_licence</c>).</summary>
public sealed class OpenSourceLicence(TextStream spdxId, TextStream name, bool deprecated)
{
    public TextStream SpdxId { get; } = spdxId;

    public TextStream Name { get; } = name;

    public bool Deprecated { get; } = deprecated;
}

/// <summary>
/// Names and standard SPDX identifiers for common open source licences (upstream's
/// <c>LicenceData::</c>): a dictionary of IDs to licences, filled with the SPDX set
/// when created.
/// </summary>
public sealed class LicenceData
{
    private Dict? spdxLicenceIdentifiers;

    /// <summary>Creates the dictionary holding the standard SPDX licences.</summary>
    public LicenceData() => SpdxLicences.Create(this);

    public OpenSourceLicence NewLicence(TextStream? id, TextStream? name, bool deprecated)
    {
        var l = new OpenSourceLicence(Str.Duplicate(id), Str.Duplicate(name), deprecated);
        spdxLicenceIdentifiers ??= Dictionaries.New(256, false);
        Dictionaries.Create(spdxLicenceIdentifiers, l.SpdxId);
        Dictionaries.WriteValue(spdxLicenceIdentifiers, l.SpdxId, l);
        return l;
    }

    /// <summary>The licence with this SPDX identifier (case-sensitively), or null.</summary>
    public OpenSourceLicence? FromSpdxId(TextStream? id)
    {
        if (spdxLicenceIdentifiers is null) return null;
        if (Dictionaries.Find(spdxLicenceIdentifiers, id) is null) return null;
        return (OpenSourceLicence?)Dictionaries.ReadValue(spdxLicenceIdentifiers, id);
    }
}
