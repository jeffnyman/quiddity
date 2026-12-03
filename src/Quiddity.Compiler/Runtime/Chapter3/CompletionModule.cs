// Ported from Inform 7, runtime module: Chapter 3/Completion Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>heading_compilation_data</c>.</summary>
public sealed class HeadingCompilationData : Allocated
{
    public PackageRequest? HeadingPackage;
    public InterName? HeadingID;
}

/// <summary>Upstream's <c>contents_entry</c>.</summary>
public sealed class ContentsEntry : Allocated
{
    public Heading? HeadingEntered;
    public ContentsEntry? Next;
}

public sealed partial class RuntimeModule
{
    public int HeadingsIndexed; // headings_indexed
}

public static partial class CompletionModule
{
    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("CompletionModule__compile");

    public static void WriteRTPPath(CompilerModule cm, TextStream? OUT, Pathname? P) =>
        throw Seam.NotPorted("CompletionModule__write_RTP_path");

    public static HeadingCompilationData? NewCompilationData(CompilerModule cm, Heading? h) =>
        throw Seam.NotPorted("CompletionModule__new_compilation_data");

    public static int HasHeadingId(CompilerModule cm, Heading? h) =>
        throw Seam.NotPorted("CompletionModule__has_heading_id");

    public static InterName? HeadingId(CompilerModule cm, Heading? h) =>
        throw Seam.NotPorted("CompletionModule__heading_id");

    public static void IndexHeadingRecursively(CompilerModule cm, Heading? h) =>
        throw Seam.NotPorted("CompletionModule__index_heading_recursively");
}
