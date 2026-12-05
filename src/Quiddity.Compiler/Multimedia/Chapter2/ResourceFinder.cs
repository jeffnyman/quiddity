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
    private const string ResourceFinderW = "inform7/multimedia-module/Chapter 2/Resource Finder.w";

    public static void SetMode(CompilerModule cm, int val) => cm.Multimedia.CheckResourcesArePresent = val;

    public static Filename? FindResource(CompilerModule cm, TextStream? department, TextStream? leaf, Wording W)
    {
        InformExtension? E = null;
        if (Wordings.Nonempty(W))
            E = Extensions.CorrespondingTo(cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(W)));

        var materialsDept = Pathnames.Down(Task.ResourcesPath(cm), department);
        var extensionDept = E is not null ? Pathnames.Down(Extensions.MaterialsPath(E), department) : null;
        if (extensionDept is not null)
        {
            // Look inside the extension's own materials
            var F = IfPresent(cm, Filenames.In(extensionDept, leaf));
            if (F is not null)
            {
                var materialsOverride = Pathnames.Down(materialsDept, E!.AsCopy.Edition.Work.Title);
                var OF = IfPresent(cm, Filenames.In(materialsOverride, leaf));
                if (OF is not null) return OF;
                return F;
            }
        }
        if (materialsDept is not null)
        {
            // Look inside the project's materials
            var F = Filenames.In(materialsDept, leaf);
            if (cm.Multimedia.CheckResourcesArePresent == 0) return F;
            var G = IfPresent(cm, F);
            if (G is not null) return G;
        }

        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, W);
        Quiddity.Problems.Problems.QuoteStream(pm, 3, department);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("Untestable", ResourceFinderW, 42));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "You wrote %1, which means I am looking for a file called %2, but I'm " +
            "unable to find it. ");
        if (extensionDept is not null)
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The file should either be in the '%3' subfolder of the materials folder, " +
                "or in the 'Materials/%3' subfolder of this extension.");
        else
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The file should be in the '%3' subfolder of the materials folder.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
        return null;
    }

    public static Filename? IfPresent(CompilerModule cm, Filename? F)
    {
        using var handle = Filenames.OpenForReading(cm.Foundation, F!);
        if (handle is null) return null;
        return F;
    }
}
