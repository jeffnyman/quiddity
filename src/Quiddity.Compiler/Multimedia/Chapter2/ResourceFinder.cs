// Ported from Inform 7, multimedia module: Chapter 2/Resource Finder.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Multimedia;

public sealed partial class MultimediaModule
{
    public int CheckResourcesArePresent = 1; // check_resources_are_present
}

public static partial class ResourceFinder
{
    public static void SetMode(CompilerModule cm, int val) =>
        throw Seam.NotPorted("ResourceFinder__set_mode");

    public static Filename? FindResource(CompilerModule cm, TextStream? department, TextStream? leaf, Wording W) =>
        throw Seam.NotPorted("ResourceFinder__find_resource");

    public static Filename? IfPresent(CompilerModule cm, Filename? F) =>
        throw Seam.NotPorted("ResourceFinder__if_present");
}
