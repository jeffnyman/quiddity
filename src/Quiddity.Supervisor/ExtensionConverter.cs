// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/The Converter.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Supervisor;

/// <summary>
/// Upstream's <c>ExtensionConverter::</c>: converting an extension from the traditional
/// single-file format to the directory format. Every path through it writes good news or
/// bad to its report stream.
/// </summary>
public static class ExtensionConverter
{
    public static void Go(InformExtension E, TextStream? OUT)
    {
        var s = E.AsCopy.Supervisor;
        var f = s.Foundation;
        Extensions.ReadSourceTextFor(E);
        var dirname = Str.New();
        Editions.WriteCanonicalLeaf(s, dirname, E.AsCopy.Edition);
        f.WriteTo(dirname, ".i7xd");
        var PHome = Pathnames.Down(Filenames.Up(E.AsCopy.LocationIfFile), dirname);
        var PSource = Pathnames.Down(PHome, Str.Literal("Source"));
        var PDocumentation = Pathnames.Down(PHome, Str.Literal("Documentation"));
        var PExamples = Pathnames.Down(PDocumentation, Str.Literal("Examples"));

        // Create the home directory for the extension:
        if (Directories.Exists(s.Foundation, PHome))
        {
            f.WriteTo(OUT, "can't make this into %S because directory '%p' already exists", dirname, PHome);
            return;
        }
        if (!Mkdir(f, OUT, PHome)) return;

        // Construct JSON metadata and write it as a file:
        var JM = Json.NewObject();
        var isObject = Json.NewObject();
        Json.AddToObject(JM, Str.Literal("is"), isObject);
        Json.AddToObject(isObject, Str.Literal("type"), Json.NewString(Str.Literal("extension")));
        Json.AddToObject(isObject, Str.Literal("title"), Json.NewString(E.AsCopy.Edition.Work.Title));
        Json.AddToObject(isObject, Str.Literal("author"), Json.NewString(E.AsCopy.Edition.Work.AuthorName));
        var V = E.AsCopy.Edition.Version;
        if (!VersionNumbers.IsNull(V))
        {
            var vt = Str.New();
            f.WriteTo(vt, "%v", V);
            Json.AddToObject(isObject, Str.Literal("version"), Json.NewString(vt));
        }
        var JF = Filenames.In(PHome, Str.Literal("extension_metadata.json"));
        var JS = Fopen(f, OUT, JF);
        if (JS is null) return;
        Json.Encode(JS, JM);
        Streams.Close(JS);

        // Write out the source code:
        if (!Mkdir(f, OUT, PSource)) return;
        var sleaf = Str.New();
        Editions.WriteCanonicalLeaf(s, sleaf, E.AsCopy.Edition);
        f.WriteTo(sleaf, ".i7x");
        var SF = Filenames.In(PSource, sleaf);
        var SS = Fopen(f, OUT, SF);
        if (SS is null) return;
        f.WriteTo(SS, "%S", E.ReadIntoFile!.BodyText);
        Streams.Close(SS);

        // Write out the documentation:
        var source = E.ReadIntoFile.TornOffDocumentation;
        if (!Str.IsWhitespace(source))
        {
            if (!Mkdir(f, OUT, PDocumentation)) return;
            var FDocumentation = Filenames.In(PDocumentation, s.DocumentationMdLiteral);
            var SDocumentation = Fopen(f, OUT, FDocumentation);
            if (SDocumentation is null) return;
            if (!FilterTheDocumentation(f, OUT, source, SDocumentation, PExamples))
            {
                // Upstream leaves the file open, to be flushed when the tool exits.
                Streams.Close(SDocumentation);
                return;
            }
            Streams.Close(SDocumentation);
        }
        f.WriteTo(OUT, "migrated to directory '%S'\n", dirname);
    }

    /// <summary>
    /// Works through the documentation in two passes: the first counts the section and
    /// chapter headings, and the second splits the content into the main file and
    /// individual example files. Returns false if the file system refused something.
    /// </summary>
    private static bool FilterTheDocumentation(FoundationModule f, TextStream? OUT, TextStream source,
        TextStream SDocumentation, Pathname PExamples)
    {
        int chapterCount = 0, sectionCount = 0, exampleCount = 0;
        for (var pass = 1; pass <= 2; pass++)
        {
            var state = new FilterState { Dest = SDocumentation, SDocumentation = SDocumentation };
            var line = Str.New();
            int indentation = 0, spaceCount = 0;
            for (var i = 0; i < Str.Len(source); i++)
            {
                var c = Str.GetAt(source, i);
                if (c == '\n')
                {
                    if (!LineRead(f, OUT, line, indentation, pass, ref chapterCount, ref sectionCount,
                        ref exampleCount, state, PExamples)) return false;
                    Str.Clear(line);
                    indentation = 0;
                    spaceCount = 0;
                }
                else if (Str.Len(line) == 0 && Characters.IsWhitespace(c))
                {
                    if (c == '\t') indentation++;
                    if (c == ' ') spaceCount++;
                    if (spaceCount == 4) { indentation++; spaceCount = 0; }
                }
                else
                {
                    Streams.PutC(c, line);
                }
            }
            if (Str.Len(line) > 0)
                if (!LineRead(f, OUT, line, indentation, pass, ref chapterCount, ref sectionCount,
                    ref exampleCount, state, PExamples)) return false;
            if (pass == 2) EndAnyExample(state);
        }
        return true;
    }

    private sealed class FilterState
    {
        public TextStream Dest = null!;
        public TextStream SDocumentation = null!;
        public TextStream? SExample;
    }

    private static void EndAnyExample(FilterState state)
    {
        if (state.SExample is not null)
        {
            Streams.Close(state.SExample);
            state.SExample = null;
            state.Dest = state.SDocumentation;
        }
    }

    private static bool LineRead(FoundationModule f, TextStream? OUT, TextStream line, int indentation, int pass,
        ref int chapterCount, ref int sectionCount, ref int exampleCount, FilterState state, Pathname PExamples)
    {
        Str.TrimWhiteSpace(line);
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "Section *: *(%c+?)") || Regexp.Match(mr, line, "Section *- *(%c+?)"))
        {
            if (pass == 1) sectionCount++;
            if (pass == 2) EndAnyExample(state);
        }
        else if (Regexp.Match(mr, line, "Chapter *: *(%c+?)") || Regexp.Match(mr, line, "Chapter *- *(%c+?)"))
        {
            if (pass == 1) chapterCount++;
            if (pass == 2)
            {
                EndAnyExample(state);
                // Old single-file extensions tended to use Chapters as major headings and
                // no Sections; since Chapters now become pages of their own, such
                // chapters are downgraded to sections.
                if (sectionCount == 0)
                {
                    Str.Clear(line);
                    f.WriteTo(line, "Section: %S", mr.Exp[0]);
                }
            }
        }
        if (pass == 2)
        {
            if (Regexp.Match(mr, line, "Example *: *(%**) *(%c+?)") ||
                Regexp.Match(mr, line, "Example *- *(%**) *(%c+?)"))
            {
                // Deal with an example heading:
                var stars = mr.Exp[0];
                var title = mr.Exp[1];
                TextStream? desc = null;
                var mr2 = new MatchResults();
                if (Regexp.Match(mr2, title, " *(%c+?) - *(%c+) *"))
                {
                    title = mr2.Exp[0];
                    desc = mr2.Exp[1];
                }
                // Begin an example:
                if (exampleCount++ == 0 && !Mkdir(f, OUT, PExamples)) return false;
                var eleaf = Str.New();
                for (int i = 0, lastWasWs = 1; i < Str.Len(title); i++)
                {
                    var c = Str.GetAt(title, i);
                    if (Characters.IsWhitespace(c)) { lastWasWs = 1; continue; }
                    if (lastWasWs != 0) c = Characters.ToUpper(c);
                    lastWasWs = 0;
                    if (c is '.' or ',' or ';' or '"' or '\'') continue;
                    Streams.PutC(c, eleaf);
                }
                f.WriteTo(eleaf, ".txt");
                var FExample = Filenames.In(PExamples, eleaf);
                // Upstream reopens its example stream without closing any example still
                // open, leaving that file to be flushed when the tool exits.
                if (state.SExample is not null) Streams.Close(state.SExample);
                state.SExample = Fopen(f, OUT, FExample);
                if (state.SExample is null) return false;
                state.Dest = state.SExample;
                f.WriteTo(state.Dest, "Example: %S %S\n", stars, title);
                if (Str.Len(desc) > 0) f.WriteTo(state.Dest, "Description: %S\n", desc);
            }
            else
            {
                // Copy the line out to the appropriate file, amending the old-style paste
                // marker to the new style:
                for (var i = 0; i < indentation; i++) Streams.PutC('\t', state.Dest);
                var mr2 = new MatchResults();
                if (indentation == 1 && Regexp.Match(mr2, line, "%* *: *(%c+?)"))
                    f.WriteTo(state.Dest, "{*}%S\n", mr2.Exp[0]);
                else
                    f.WriteTo(state.Dest, "%S\n", line);
            }
        }
        return true;
    }

    /// <summary>Creates a directory, or writes bad news.</summary>
    public static bool Mkdir(FoundationModule f, TextStream? OUT, Pathname P)
    {
        if (!Pathnames.CreateInFileSystem(f, P))
        {
            f.WriteTo(OUT, "unable to create directory '%p'", P);
            return false;
        }
        return true;
    }

    /// <summary>Opens a file to write, or writes bad news and returns null.</summary>
    public static TextStream? Fopen(FoundationModule f, TextStream? OUT, Filename F)
    {
        var S = Streams.OpenToFile(f, F, TextEncoding.Utf8);
        if (S is null) f.WriteTo(OUT, "unable to create file '%f'", F);
        return S;
    }
}
