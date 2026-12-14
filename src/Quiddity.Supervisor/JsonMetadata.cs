// Ported from Inform 7, inbuild/supervisor-module: Chapter 2/JSON Metadata.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Html;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>Upstream's <c>JSON_resource_metadata_requirements</c>, loaded once.</summary>
    internal Dict? JsonResourceMetadataRequirements;
}

/// <summary>
/// Reading JSON-encoded metadata files for resources such as kits (upstream's
/// <c>JSONMetadata::</c>), validating them as JSON, against the schema for metadata,
/// and as identifying the copy they purport to identify.
/// </summary>
public static class JsonMetadata
{
    /// <summary>
    /// Reads a metadata file into <c>C.MetadataRecord</c>, attaching errors to the copy.
    /// If <paramref name="repairingTitle"/> or <paramref name="repairingAuthor"/> is
    /// given, the title or author the file gives is written there, and a mismatch is not
    /// an error.
    /// </summary>
    public static void ReadMetadataFile(InbuildCopy C, Filename F, TextStream? repairingTitle,
        TextStream? repairingAuthor)
    {
        var s = C.Supervisor;
        var f = s.Foundation;
        var req = Requirements(s);
        var contents = Str.New();
        TextFiles.Read(f, F, false, "unable to read file of JSON metadata", true,
            ReadMetadataFileHelper, null, contents);
        s.Explain(2, "(read JSON metadata file found at %f)\n", F);
        var tfp = TextFiles.At(F, 1);
        var obj = Json.Decode(contents, tfp);
        if (obj is not null && obj.JsonType == JsonType.Error)
        {
            // Report a syntax error in JSON
            var err = Str.New();
            f.WriteTo(err, "the metadata contains a syntax error: '%S'", obj.IfError);
            Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));
            return;
        }
        if (req is not null)
        {
            // Validate the JSON read in
            var validationErrors = new List<TextStream>();
            if (!Json.Validate(obj, req, validationErrors))
            {
                foreach (var err in validationErrors)
                {
                    var msg = Str.New();
                    f.WriteTo(msg, "the metadata did not validate: '%S'", err);
                    Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, msg));
                }
                return;
            }
        }
        C.MetadataRecord = obj;
        ExamineTheIsMember(C, obj, repairingTitle, repairingAuthor);
        PoliceTheNeeds(C, obj);
        var compatibility = Json.LookUpObject(obj, Str.Literal("compatibility"));
        if (compatibility is not null)
        {
            // Extract compatibility
            var CS = s.Arch.Compatibility.FromText(compatibility.IfString);
            if (CS is not null)
            {
                C.Edition.Compatibility = CS;
            }
            else
            {
                var err = Str.New();
                f.WriteTo(err, "cannot read compatibility '%S'", compatibility.IfString);
                Copies.AttachError(s, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));
            }
        }
        var rights = Json.LookUpObject(C.MetadataRecord, Str.Literal("rights"));
        if (rights is not null) Licences.FromJson(C.Licence, rights);
    }

    public static void ReadMetadataFileHelper(TextStream text, TextFilePosition tfp, TextStream contents)
    {
        Streams.Copy(contents, text);
        Streams.PutC('\n', contents);
    }

    private static void Attach(InbuildCopy C, TextStream err) =>
        Copies.AttachError(C.Supervisor, C, CopyErrors.NewT(CopyErrors.MetadataMalformedCe, -1, err));

    private static void ExamineTheIsMember(InbuildCopy C, JsonValue? obj, TextStream? repairingTitle,
        TextStream? repairingAuthor)
    {
        var s = C.Supervisor;
        var f = s.Foundation;
        var isMember = Json.LookUpObject(obj, Str.Literal("is"));
        var type = Json.LookUpObject(isMember, Str.Literal("type"));
        if (type is not null)
        {
            // Make sure the type is correct
            var typeText = type.IfString;
            var requiredText = Str.Literal("<unknown");
            var G = C.Edition.Work.Genre;
            if (G == s.KitGenre) requiredText = Str.Literal("kit");
            if (G == s.ExtensionGenre) requiredText = Str.Literal("extension");
            if (G == s.ExtensionBundleGenre) requiredText = Str.Literal("extension");
            if (G == s.LanguageGenre) requiredText = Str.Literal("language");
            if (G == s.ProjectFileGenre) requiredText = Str.Literal("project");
            if (G == s.ProjectBundleGenre) requiredText = Str.Literal("project");
            if (Str.Ne(typeText, requiredText))
            {
                var msg = Str.New();
                f.WriteTo(msg, "the metadata misidentifies the type as '%S', but it should be '%S'",
                    typeText, requiredText);
                Attach(C, msg);
            }
            DetailsOnlyFor(C, obj, typeText, "kit-details", "kit", "the metadata contains kit-details but is not for a kit");
            DetailsOnlyFor(C, obj, typeText, "extension-details", "extension",
                "the metadata contains extension-details but is not for an extension");
            DetailsOnlyFor(C, obj, typeText, "language-details", "language",
                "the metadata contains language-details but is not for a language");
            DetailsOnlyFor(C, obj, typeText, "project-details", "project",
                "the metadata contains project-details but is not for a project");
        }
        var title = Json.LookUpObject(isMember, Str.Literal("title"));
        if (title is not null)
        {
            // Make sure the title is correct
            f.WriteTo(repairingTitle, "%S", title.IfString);
            if (Str.Ne(title.IfString, C.Edition.Work.Title) && repairingTitle is null)
            {
                var err = Str.New();
                if (Str.Len(C.Edition.Work.Title) > 0)
                    f.WriteTo(err, "the metadata says the title is '%S' when it should be '%S'",
                        title.IfString, C.Edition.Work.Title);
                else
                    f.WriteTo(err, "the metadata says the title is '%S' but it is untitled", title.IfString);
                Attach(C, err);
            }
        }
        var author = Json.LookUpObject(isMember, Str.Literal("author"));
        if (author is not null)
        {
            // Make sure the author is correct
            f.WriteTo(repairingAuthor, "%S", author.IfString);
            if (Str.Ne(author.IfString, C.Edition.Work.AuthorName) && repairingAuthor is null)
            {
                var err = Str.New();
                if (Str.Len(C.Edition.Work.AuthorName) > 0)
                    f.WriteTo(err, "the metadata says the author is '%S' when it should be '%S'",
                        author.IfString, C.Edition.Work.AuthorName);
                else
                    f.WriteTo(err, "the metadata says the author is '%S', but it has no author", author.IfString);
                Attach(C, err);
            }
        }
        var version = Json.LookUpObject(isMember, Str.Literal("version"));
        if (version is not null)
        {
            // Read the version number and apply it: here the metadata is simply trusted
            var V = VersionNumbers.FromText(version.IfString);
            if (VersionNumbers.IsNull(V))
            {
                var err = Str.New();
                f.WriteTo(err, "cannot read version number '%S'", version.IfString);
                Attach(C, err);
            }
            else
            {
                C.Edition.Version = VersionNumbers.FromText(version.IfString);
            }
        }
        var versionRange = Json.LookUpObject(isMember, Str.Literal("version-range"));
        if (versionRange is not null)
        {
            // Forbid the use of a version range
            var err = Str.New();
            f.WriteTo(err, "the metadata should specify an exact version, not a range");
            Attach(C, err);
        }
    }

    private static void DetailsOnlyFor(InbuildCopy C, JsonValue? obj, TextStream? typeText, string key,
        string type, string message)
    {
        var details = Json.LookUpObject(obj, Str.Literal(key));
        if (details is not null && Str.Ne(typeText, Str.Literal(type)))
        {
            var err = Str.New();
            C.Supervisor.Foundation.WriteTo(err, message);
            Attach(C, err);
        }
    }

    private static void PoliceTheNeeds(InbuildCopy C, JsonValue? obj)
    {
        var needs = Json.LookUpObject(obj, Str.Literal("needs"));
        if (needs is null) return;
        foreach (var E in needs.IfList!)
        {
            var ifClause = Json.LookUpObject(E, Str.Literal("if"));
            var unlessClause = Json.LookUpObject(E, Str.Literal("unless"));
            var needsClause = Json.LookUpObject(E, Str.Literal("needs"));
            if (ifClause is not null && unlessClause is not null)
            {
                var err = Str.New();
                C.Supervisor.Foundation.WriteTo(err, "cannot give both 'if' and 'unless' in same requirement");
                Attach(C, err);
            }
            NotBoth(C, ifClause, Str.Literal("'if' clause of a requirement"));
            NotBoth(C, unlessClause, Str.Literal("'unless' clause of a requirement"));
            NotBoth(C, needsClause, Str.Literal("'needs' clause of a requirement"));
        }
    }

    public static void NotBoth(InbuildCopy C, JsonValue? clause, TextStream where)
    {
        if (clause is null) return;
        var f = C.Supervisor.Foundation;
        var version = Json.LookUpObject(clause, Str.Literal("version"));
        var versionRange = Json.LookUpObject(clause, Str.Literal("version-range"));
        if (version is not null && versionRange is not null)
        {
            var err = Str.New();
            f.WriteTo(err, "%S specifies both a version and a version-range", where);
            Attach(C, err);
        }
        if (version is not null)
        {
            var V = VersionNumbers.FromText(version.IfString);
            if (VersionNumbers.IsNull(V))
            {
                var err = Str.New();
                f.WriteTo(err, "cannot read version '%S' in %S", version.IfString, where);
                Attach(C, err);
            }
        }
        if (versionRange is not null)
        {
            var err = Str.New();
            f.WriteTo(err, "'version-range' is not yet supported in %S", where);
            Attach(C, err);
        }
    }

    /// <summary>
    /// The schema for resource metadata, loaded from the installation the first time it
    /// is needed; null if the installation does not provide it.
    /// </summary>
    public static JsonRequirement? Requirements(SupervisorModule s)
    {
        if (s.JsonResourceMetadataRequirements is null)
        {
            var F = s.Html.InstalledFiles.Filename(InstalledFiles.ResourceJsonReqsIres);
            if (!TextFiles.Exists(s.Foundation, F)) return null;
            s.JsonResourceMetadataRequirements = Json.ReadRequirementsFile(s.Foundation, null, F);
        }
        var req = Json.LookUpRequirements(s.JsonResourceMetadataRequirements, Str.Literal("resource-metadata"));
        if (req is null) InternalErrorException.Raise("JSON metadata file did not define <resource-metadata>", "inbuild/supervisor-module/Chapter 2/JSON Metadata.w", 261);
        return req;
    }
}
