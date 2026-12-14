// Ported from Inform 7, inbuild/supervisor-module: Chapter 5/Pipeline Services.w and
// Chapter 5/Template Services.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>The (lack of) metadata for a pipeline (upstream's <c>inform_pipeline</c>).</summary>
public sealed class InformPipeline
{
    public InbuildCopy AsCopy { get; internal set; } = null!;
    public SemanticVersionNumber Version;
}

/// <summary>Behaviour specific to copies of the pipeline genre (upstream's <c>Pipelines::</c>).</summary>
public static class Pipelines
{
    /// <summary>Called as soon as a new copy of the pipeline genre is created.</summary>
    public static void Scan(InbuildCopy? C)
    {
        var P = new InformPipeline { Version = VersionNumbers.Null() };
        if (C is null) InternalErrorException.Raise("no copy to scan", "inbuild/supervisor-module/Chapter 5/Pipeline Services.w", 22);
        P.AsCopy = C!;
        Copies.SetMetadata(C!, P);
    }
}

/// <summary>The (lack of) metadata for a website template (upstream's <c>inform_template</c>).</summary>
public sealed class InformTemplate
{
    public InbuildCopy AsCopy { get; internal set; } = null!;
    public SemanticVersionNumber Version;
}

/// <summary>Behaviour specific to copies of the template genre (upstream's <c>Templates::</c>).</summary>
public static class Templates
{
    /// <summary>Called as soon as a new copy of the template genre is created.</summary>
    public static void Scan(InbuildCopy? C)
    {
        var T = new InformTemplate { Version = VersionNumbers.Null() };
        if (C is null) InternalErrorException.Raise("no copy to scan", "inbuild/supervisor-module/Chapter 5/Template Services.w", 22);
        T.AsCopy = C!;
        Copies.SetMetadata(C!, T);
    }
}
