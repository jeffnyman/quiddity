// Ported from Inform 7, inbuild/supervisor-module: Chapter 7/Making RTP Pages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Html;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>Upstream's <c>RTP_flavoured_Markdown</c>, created on first use.</summary>
    internal MarkdownVariation? RtpFlavouredMarkdown;
}

/// <summary>
/// Upstream's <c>RTPPages::</c>: turning Markdown into stand-alone HTML pages, such as
/// the pages explaining run-time problems, with the <c>-markdown-*</c> switches.
/// </summary>
public static class RTPPages
{
    /// <summary>
    /// Inform-flavoured Markdown without embedded examples, and in which level-1 headings
    /// are not chapter headings, since those give the problem titles.
    /// </summary>
    public static MarkdownVariation RtpFlavouredMarkdown(SupervisorModule s)
    {
        if (s.RtpFlavouredMarkdown is null)
        {
            var m = s.Foundation.Markdown;
            var v = m.Variations.New(Str.Literal("RTP-flavoured Markdown"));
            s.RtpFlavouredMarkdown = v;
            MarkdownVariations.CopyFeaturesOf(v, m.InformFlavoured.Variation());
            MarkdownVariations.RemoveFeature(v, MarkdownFeatures.DescriptiveInformHeadings);
            MarkdownVariations.RemoveFeature(v, MarkdownFeatures.EmbeddedExamples);
        }
        return s.RtpFlavouredMarkdown;
    }

    /// <summary>Models of HTML pages are looked for by default in the <c>HTML</c> folder of the internal nest.</summary>
    public static Pathname InternalHtmlPath(SupervisorModule s)
    {
        var M = Supervisor.Internal(s)!.Location;
        return Pathnames.Down(M, Str.Literal("HTML"));
    }

    public static Filename DefaultModel(SupervisorModule s) =>
        Filenames.In(InternalHtmlPath(s), Str.Literal("rtp-model.html"));

    /// <summary>The state of making one page (upstream's <c>RTP_maker_state</c>).</summary>
    private sealed class MakerState
    {
        public MarkdownItem Content = null!;
        public MarkdownVariation Variation = null!;
        public TextStream Title = null!;
        public TextStream Pcode = null!;
        public TextStream OutputStream = null!;
        public SupervisorModule S = null!;
    }

    /// <summary>
    /// Makes an HTML page from the model <paramref name="model"/>, using the Markdown in
    /// <paramref name="from"/>, writing to <paramref name="to"/>, in the dialect
    /// <paramref name="variation"/>. Only the source is mandatory.
    /// </summary>
    public static void MakeOne(SupervisorModule s, Filename? model, Filename? from, Filename? to,
        MarkdownVariation? variation)
    {
        var f = s.Foundation;
        model ??= DefaultModel(s);
        variation ??= RtpFlavouredMarkdown(s);
        to ??= Filenames.SetExtension(from!, Str.Literal("html"));
        if (from is null) InternalErrorException.Raise("required to have a source filename", "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w", 77);
        var content = Str.New();
        if (TextFiles.WriteFileContents(f, content, from!) == 0)
            f.Errors.FatalWithFile("no Markdown source", from);
        Str.TrimWhiteSpace(content);
        var OUT = Streams.OpenToFile(s.Foundation, to, TextEncoding.Utf8);
        if (OUT is null) f.Errors.FatalWithFile("unable to write RTP page file", to);
        var state = new MakerState
        {
            Content = f.Markdown.ParseExtended(content, variation),
            Variation = variation,
            Title = Str.New(),
            Pcode = Str.New(),
            OutputStream = OUT!,
            S = s,
        };
        Filenames.WriteUnextendedLeafname(state.Pcode, from!);
        if (state.Content.Down is { Type: Mit.Heading } && Markdown.GetHeadingLevel(state.Content.Down) == 1)
        {
            f.WriteTo(state.Title, "%S", state.Content.Down.Stashed);
            state.Content.Down = state.Content.Down.Next;
        }
        try
        {
            if (Str.EqInsensitive(Filenames.GetLeafname(model), Str.Literal("none")))
                f.Markdown.RenderExtended(OUT, state.Content, state.Variation);
            else
                TextFiles.Read(f, model, false, "unable to read file of model HTML", true, MakeHelper, null, state);
        }
        catch
        {
            // As upstream's exit flushes and closes the page written so far:
            Streams.Close(OUT);
            throw;
        }
        Streams.Close(OUT);
    }

    private static void MakeHelper(TextStream text, TextFilePosition tfp, MakerState ts)
    {
        var s = ts.S;
        var f = s.Foundation;
        var OUT = ts.OutputStream;
        // Expand the escapes:
        var mr = new MatchResults();
        var source = Str.New();
        f.WriteTo(source, "%S", text);
        Str.Clear(text);
        while (Regexp.Match(mr, source, "(%c*?)%[(%C+)%](%c*)"))
        {
            f.WriteTo(text, "%S", mr.Exp[0]);
            var insertion = mr.Exp[1];
            // Insert the insertion:
            if (Str.EqInsensitive(insertion, Str.Literal("INFORMCSS")))
            {
                TextFiles.WriteFileContents(f, text, s.Html.InstalledFiles.Filename(InstalledFiles.CssSetByPlatformIres));
                TextFiles.WriteFileContents(f, text, s.Html.InstalledFiles.Filename(InstalledFiles.CssForStandardPagesIres));
            }
            else if (Str.EqInsensitive(insertion, Str.Literal("RTPCODE")))
            {
                f.WriteTo(text, "%S", ts.Pcode);
            }
            else if (Str.EqInsensitive(insertion, Str.Literal("CONTENT")))
            {
                f.Markdown.RenderExtended(text, ts.Content, ts.Variation);
            }
            else if (Str.EqInsensitive(insertion, Str.Literal("TITLE")))
            {
                f.WriteTo(text, "%S", ts.Title);
            }
            else
            {
                f.WriteTo(text, "[%S]", insertion);
            }
            Str.Clear(source);
            f.WriteTo(source, "%S", mr.Exp[2]);
        }
        f.WriteTo(text, "%S", source);
        f.WriteTo(OUT, "%S\n", text);
    }

    /// <summary>
    /// Converts every Markdown file in a folder, or follows the folder's <c>roster.txt</c>
    /// if it has one. Only the source folder is mandatory.
    /// </summary>
    public static void WorkThroughDirectory(SupervisorModule s, Filename? model, Pathname? fromFolder,
        Pathname? toFolder, MarkdownVariation? variation)
    {
        var f = s.Foundation;
        if (fromFolder is null) InternalErrorException.Raise("no directory given to read from", "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w", 167);
        toFolder ??= fromFolder;
        var roster = Filenames.In(fromFolder, Str.Literal("roster.txt"));
        if (TextFiles.Exists(s.Foundation, roster))
        {
            WorkThroughRoster(s, roster, null, fromFolder, toFolder, variation);
        }
        else
        {
            var counter = 0;
            var L = Directories.Listing(s.Foundation, fromFolder);
            foreach (var entry in L)
            {
                if (!Platform.IsFolderSeparator(Str.GetLastChar(entry)))
                {
                    if (Str.EndsWith(entry, Str.Literal(".md")) || Str.EndsWith(entry, Str.Literal(".MD")))
                    {
                        var from = Filenames.In(fromFolder, entry);
                        var to = Filenames.In(toFolder, entry);
                        to = Filenames.SetExtension(to, Str.Literal("html"));
                        MakeOne(s, model, from, to, variation);
                        counter++;
                    }
                }
            }
            f.Print("%d stand-alone page(s) written (%p -> %p)\n", counter, fromFolder, toFolder);
        }
    }

    /// <summary>The state of following a roster (upstream's <c>RTP_roster_state</c>).</summary>
    private sealed class RosterState
    {
        public Pathname SourceFolder = null!;
        public Pathname DestinationFolder = null!;
        public Pathname ModelsFolder = null!;
        public MarkdownVariation? Variation;
        public int Counter;
        public SupervisorModule S = null!;
    }

    public static void WorkThroughRoster(SupervisorModule s, Filename? roster, Pathname? modelsFolder,
        Pathname? fromFolder, Pathname? toFolder, MarkdownVariation? variation)
    {
        var f = s.Foundation;
        if (fromFolder is null) InternalErrorException.Raise("no directory given to read from", "inbuild/supervisor-module/Chapter 7/Making RTP Pages.w", 207);
        modelsFolder ??= InternalHtmlPath(s);
        toFolder ??= fromFolder;
        roster ??= Filenames.In(fromFolder, Str.Literal("roster.txt"));
        var state = new RosterState
        {
            SourceFolder = fromFolder!,
            DestinationFolder = toFolder!,
            ModelsFolder = modelsFolder,
            Variation = variation,
            Counter = 0,
            S = s,
        };
        TextFiles.Read(f, roster, false, "unable to read roster file", true, RosterHelper, null, state);
        f.Print("%d stand-alone page(s) written (following %f)\n", state.Counter, roster);
    }

    /// <summary>
    /// Acts on one line of a roster file: <c>&gt; TOKEN</c>, <c>&gt; MODEL: TOKEN</c>, or
    /// <c>&gt; MODEL: FROM --&gt; TO</c>. Blank lines and lines beginning <c>!</c> are ignored.
    /// </summary>
    private static void RosterHelper(TextStream text, TextFilePosition tfp, RosterState rosterState)
    {
        var f = rosterState.S.Foundation;
        if (Str.IsWhitespace(text)) return;
        Str.TrimWhiteSpace(text);
        if (Str.GetFirstChar(text) == '!') return;
        var mr = new MatchResults();
        if (Regexp.Match(mr, text, "> *(%c*?) *: *(%C+) *--> *(%C+)"))
        {
            ActOnRosterItem(rosterState, mr.Exp[0], mr.Exp[2], mr.Exp[1]);
        }
        else if (Regexp.Match(mr, text, "> *(%c+?) *: *(%C+)"))
        {
            ActOnRosterItem(rosterState, mr.Exp[0], mr.Exp[1], mr.Exp[1]);
        }
        else if (Regexp.Match(mr, text, "> *(%C+)"))
        {
            ActOnRosterItem(rosterState, null, mr.Exp[0], mr.Exp[0]);
        }
        else
        {
            var err = Str.New();
            f.WriteTo(err, "Line not recognised in page roster file: '%S'", text);
            f.Errors.InTextFileS(err, tfp);
        }
    }

    private static void ActOnRosterItem(RosterState rosterState, TextStream? model, TextStream? token,
        TextStream? equivalent)
    {
        var f = rosterState.S.Foundation;
        var leaf = Str.New();
        f.WriteTo(leaf, "%S.html", token);
        var to = Filenames.In(rosterState.DestinationFolder, leaf);
        var mdLeaf = Str.New();
        f.WriteTo(mdLeaf, "%S.md", equivalent);
        var MD = Filenames.In(rosterState.SourceFolder, mdLeaf);
        var modelToFollow = Filenames.In(rosterState.ModelsFolder, model);
        MakeOne(rosterState.S, modelToFollow, MD, to, rosterState.Variation);
        rosterState.Counter++;
    }
}
