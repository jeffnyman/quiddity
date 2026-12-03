// Ported from Inform 7, core module: Chapter 1/Gitignoring.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

/// <summary>Upstream's <c>gitignore_harvest</c>.</summary>
public sealed class GitignoreHarvest
{
    public int Position;
    public int Ignore;
    public TextStream? B;
    public TextStream? G;
    public TextStream? A;
}

public static partial class Gitignoring
{
    public static void Automatic(CompilerModule cm, InformProject? proj) =>
        throw Seam.NotPorted("Gitignoring__automatic");

    public static void ForProject(CompilerModule cm, Pathname? P) =>
        throw Seam.NotPorted("Gitignoring__for_project");

    public static void ForMaterials(CompilerModule cm, Pathname? P) =>
        throw Seam.NotPorted("Gitignoring__for_materials");

    public static void Fix(CompilerModule cm, Filename? F, TextStream? stanzaWanted) =>
        throw Seam.NotPorted("Gitignoring__fix");

    public static void ReadHelper(CompilerModule cm, TextStream? line, TextFilePosition? tfp, object? state) =>
        throw Seam.NotPorted("Gitignoring__read_helper");
}
