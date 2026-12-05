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
    public static void Automatic(CompilerModule cm, InformProject? proj)
    {
        ForProject(cm, Projects.Path(proj));
        ForMaterials(cm, Projects.MaterialsPath(proj));
    }

    public static void ForProject(CompilerModule cm, Pathname? P)
    {
        var F = Filenames.In(P, Str.Literal(".gitignore"));
        var stanzaWanted =
            Str.Literal("Build/**\nIndex/**\nmanifest.plist\nMetadata.iFiction\nnotes.rtf\nRelease.blurb\n");
        Fix(cm, F, stanzaWanted);
    }

    public static void ForMaterials(CompilerModule cm, Pathname? P)
    {
        var F = Filenames.In(P, Str.Literal(".gitignore"));
        var stanzaWanted = Str.Literal("Release/**\n");
        Fix(cm, F, stanzaWanted);
    }

    public static void Fix(CompilerModule cm, Filename? F, TextStream? stanzaWanted)
    {
        var f = cm.Foundation;
        var H = new GitignoreHarvest
        {
            Position = 1,
            Ignore = 0,
            B = Str.New(),
            G = Str.New(),
            A = Str.New(),
        };
        if (TextFiles.Exists(cm.Foundation, F!))
            TextFiles.Read(f, F!, true, null, false, (line, tfp, state) => ReadHelper(cm, line, tfp, state), null, H);

        if (H.Ignore != 0) return;
        if (Str.Eq(stanzaWanted, H.G)) return;

        var OUT = Streams.OpenToFile(cm.Foundation, F!, TextEncoding.IsoLatin1);
        if (OUT is null) f.Errors.FatalWithFile("unable to open .gitignore file for output: %f", F);
        f.WriteTo(OUT, "%S", H.B);
        f.WriteTo(OUT, "# This stanza written automatically by inform7\n");
        f.WriteTo(OUT, "%S", stanzaWanted);
        f.WriteTo(OUT, "# End of stanza written automatically by inform7\n");
        f.WriteTo(OUT, "%S", H.A);
        Streams.Close(OUT);
    }

    public static void ReadHelper(CompilerModule cm, TextStream? line, TextFilePosition? tfp, object? state)
    {
        var H = (GitignoreHarvest)state!;
        Str.TrimWhiteSpace(line);
        if (Str.Eq(line, Str.Literal("# This stanza written automatically by inform7")))
        {
            if (H.Position == 1) H.Position = 2;
        }
        else if (Str.Eq(line, Str.Literal("# End of stanza written automatically by inform7")))
        {
            if (H.Position == 2) H.Position = 3;
        }
        else if (Str.Eq(line, Str.Literal("# No stanza written automatically by inform7")))
        {
            H.Ignore = 1;
        }
        else
        {
            switch (H.Position)
            {
                case 1: cm.Foundation.WriteTo(H.B, "%S\n", line); break;
                case 2: cm.Foundation.WriteTo(H.G, "%S\n", line); break;
                case 3: cm.Foundation.WriteTo(H.A, "%S\n", line); break;
            }
        }
    }
}
