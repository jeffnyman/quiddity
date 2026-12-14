// Ported from Inform 7, inbuild/supervisor-module: Chapter 2/Licences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// What a copy claims about its own legal status (upstream's <c>inbuild_licence</c>),
/// which is not necessarily the truth.
/// </summary>
public sealed class InbuildLicence
{
    public OpenSourceLicence? StandardLicence { get; internal set; }
    public InbuildCopy OnCopy { get; internal set; } = null!;
    public TextStream? RightsOwner { get; internal set; }
    public int CopyrightYear { get; internal set; }
    public int RevisionYear { get; internal set; }
    public TextStream? OriginURL { get; internal set; }
    public TextStream? RightsHistory { get; internal set; }
    public bool ReadFromJson { get; set; }
    public bool DiscussedInSource { get; set; }
    public bool Modified { get; set; }
}

/// <summary>Licence declarations attached to copies (upstream's <c>Licences::</c>).</summary>
public static class Licences
{
    /// <summary>The blank sort of non-licence which copies begin with.</summary>
    public static InbuildLicence New(InbuildCopy copy) => new()
    {
        StandardLicence = null,
        OnCopy = copy,
        RightsOwner = Str.Literal("Unknown"),
        CopyrightYear = 1970,
        RevisionYear = 0,
        OriginURL = null,
        RightsHistory = null,
        ReadFromJson = false,
        DiscussedInSource = false,
        Modified = false,
    };

    /// <summary>Reads the optional <c>legal-metadata</c> object of a JSON metadata file.</summary>
    public static void FromJson(InbuildLicence licence, JsonValue? legalMetadata)
    {
        var id = Json.LookUpObject(legalMetadata, Str.Literal("licence"));
        var owner = Json.LookUpObject(legalMetadata, Str.Literal("rights-owner"));
        var date = Json.LookUpObject(legalMetadata, Str.Literal("date"));
        var revDate = Json.LookUpObject(legalMetadata, Str.Literal("revision-date"));
        var url = Json.LookUpObject(legalMetadata, Str.Literal("origin-url"));
        var rights = Json.LookUpObject(legalMetadata, Str.Literal("rights-history"));

        if (id is null || owner is null || date is null) return;

        licence.ReadFromJson = true;

        var C = licence.OnCopy;
        var s = C.Supervisor;
        var f = s.Foundation;

        licence.StandardLicence = null;
        if (Str.Ne(id.IfString, Str.Literal("Unspecified")))
        {
            licence.StandardLicence = f.LicenceData.FromSpdxId(id.IfString);
            if (licence.StandardLicence is null)
            {
                var errorText = Str.New();
                f.WriteTo(errorText,
                    "the licence '%S', given in JSON metadata, is not an SPDX standard licence code", id.IfString);
                Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MalformedLicenceCe, -1, errorText));
            }
            else if (licence.StandardLicence.Deprecated)
            {
                var errorText = Str.New();
                f.WriteTo(errorText,
                    "the licence '%S', is a valid SPDX code but for a licence now deprecated", id.IfString);
                Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MalformedLicenceCe, -1, errorText));
            }
        }

        licence.RightsOwner = Str.Duplicate(owner.IfString);
        if (Str.Len(licence.RightsOwner) == 0)
            Copies.AttachError(s, C, CopyErrors.NewT(
                CopyErrors.MalformedLicenceCe, -1, Str.Literal("the rights owner must be non-empty")));

        licence.CopyrightYear = date.IfInteger;
        if (licence.CopyrightYear < 1970 || licence.CopyrightYear >= 10000)
        {
            var errorText = Str.New();
            f.WriteTo(errorText, "the date '%d' needs to be a four-digit year after 1970", date.IfInteger);
            Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MalformedLicenceCe, -1, errorText));
            licence.CopyrightYear = 1970;
        }

        licence.RevisionYear = 0;
        if (revDate is not null)
        {
            licence.RevisionYear = revDate.IfInteger;
            if (licence.RevisionYear <= licence.CopyrightYear || licence.RevisionYear >= 10000)
            {
                var errorText = Str.New();
                f.WriteTo(errorText, "the revision date '%d' needs to be a four-digit year after the date",
                    revDate.IfInteger);
                Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MalformedLicenceCe, -1, errorText));
                licence.RevisionYear = 0;
            }
        }

        licence.OriginURL = url is not null ? Str.Duplicate(url.IfString) : null;
        licence.RightsHistory = rights is not null ? Str.Duplicate(rights.IfString) : null;
        licence.Modified = false;
    }

    /// <summary>The licence as a JSON object, the inverse of <see cref="FromJson"/>.</summary>
    public static JsonValue ToJson(InbuildLicence? licence)
    {
        if (licence is null) InternalErrorException.Raise("not a licence", "inbuild/supervisor-module/Chapter 2/Licences.w", 125);

        var licenceObject = Json.NewObject();
        if (licence!.StandardLicence is null)
            Json.AddToObject(licenceObject, Str.Literal("licence"), Json.NewString(Str.Literal("Unspecified")));
        else
            Json.AddToObject(licenceObject, Str.Literal("licence"), Json.NewString(licence.StandardLicence.SpdxId));

        Json.AddToObject(licenceObject, Str.Literal("rights-owner"), Json.NewString(licence.RightsOwner));

        Json.AddToObject(licenceObject, Str.Literal("date"), Json.NewNumber(licence.CopyrightYear));
        if (licence.RevisionYear > 0)
            Json.AddToObject(licenceObject, Str.Literal("revision-date"), Json.NewNumber(licence.RevisionYear));

        if (Str.Len(licence.OriginURL) > 0)
            Json.AddToObject(licenceObject, Str.Literal("origin-url"), Json.NewString(licence.OriginURL));

        if (Str.Len(licence.RightsHistory) > 0)
            Json.AddToObject(licenceObject, Str.Literal("rights-history"), Json.NewString(licence.RightsHistory));

        return licenceObject;
    }

    // ------------------------------------------------------------------------
    // Alteration

    public static void SetLicence(InbuildLicence licence, OpenSourceLicence? osl)
    {
        if (licence.StandardLicence != osl)
        {
            licence.StandardLicence = osl;
            licence.Modified = true;
        }
    }

    public static void SetOwner(InbuildLicence licence, TextStream? owner)
    {
        if (Str.Ne(licence.RightsOwner, owner))
        {
            licence.RightsOwner = Str.Duplicate(owner);
            licence.Modified = true;
        }
    }

    public static void SetDate(InbuildLicence licence, int date)
    {
        if (licence.CopyrightYear != date)
        {
            licence.CopyrightYear = date;
            licence.Modified = true;
        }
    }

    public static void SetRevisionDate(InbuildLicence licence, int date)
    {
        if (licence.RevisionYear != date)
        {
            licence.RevisionYear = date;
            licence.Modified = true;
        }
    }

    public static void SetOriginURL(InbuildLicence licence, TextStream? URL)
    {
        if (Str.Ne(licence.OriginURL, URL))
        {
            licence.OriginURL = Str.Duplicate(URL);
            licence.Modified = true;
        }
    }

    public static void SetRightsHistory(InbuildLicence licence, TextStream? rightsHistory)
    {
        if (Str.Ne(licence.RightsHistory, rightsHistory))
        {
            licence.RightsHistory = Str.Duplicate(rightsHistory);
            licence.Modified = true;
        }
    }
}
