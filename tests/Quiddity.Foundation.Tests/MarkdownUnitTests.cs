// Ported from inweb: foundation-test/Sections/Unit Tests.w (the Markdown test)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>
/// Upstream's <c>-test-markdown</c>: each case file holds several Markdown documents,
/// each introduced by a <c>! ...</c> line naming the variation to use (with a trailing
/// <c>*</c> for tracing) and ending with <c>! End</c>. The document is echoed, then
/// its rendering.
/// </summary>
internal sealed class MarkdownUnitTests
{
    /// <summary>The feature IDs foundation-test gives its two test features (after foundation's own).</summary>
    private const int BoxedQuotesMarkdownFeature = 42;
    private const int PasteIconsMarkdownFeature = 43;

    private readonly FoundationModule f;
    private readonly Markdown md;
    private MarkdownVariation variationToTestAgainst;
    private readonly MarkdownVariation testyMarkdown;

    public MarkdownUnitTests(FoundationModule f)
    {
        this.f = f;
        md = f.Markdown;
        md.InformFlavoured.Variation();

        variationToTestAgainst = md.Variations.CommonMark;
        testyMarkdown = md.Variations.New(Str.Literal("Testy Markdown 1.0"));
        md.Variations.MakeGitHubFeaturesActive(testyMarkdown);
        MarkdownVariations.MakeInwebFeaturesActive(testyMarkdown);

        MarkdownVariations.RemoveFeature(testyMarkdown, MarkdownFeatures.HtmlBlocks);
        MarkdownVariations.RemoveFeature(testyMarkdown, MarkdownFeatures.InlineHtml);
        MarkdownVariations.RemoveFeature(testyMarkdown, MarkdownFeatures.AtxHeadings);
        MarkdownVariations.RemoveFeature(testyMarkdown, MarkdownFeatures.Entities);

        MarkdownVariations.AddFeature(testyMarkdown, MarkdownFeatures.DescriptiveInformHeadings);

        var boxedQuotes = md.Variations.NewFeature(Str.Literal("boxed code blocks"), BoxedQuotesMarkdownFeature);
        boxedQuotes.Methods.Add(MarkdownMethods.RenderMarkdown, new RenderMarkdownMethod(BoxedQuoteRenderer));
        MarkdownVariations.AddFeature(testyMarkdown, BoxedQuotesMarkdownFeature);

        var pasteIcons = md.Variations.NewFeature(Str.Literal("paste icons"), PasteIconsMarkdownFeature);
        pasteIcons.Methods.Add(MarkdownMethods.RenderMarkdown, new RenderMarkdownMethod(PasteIconsRenderer));
        pasteIcons.Methods.Add(MarkdownMethods.PostPhaseI, new PostPhaseMarkdownMethod(PasteIconsInterveneAfterPhaseI));
        MarkdownVariations.AddFeature(testyMarkdown, PasteIconsMarkdownFeature);
    }

    public void Run(byte[] caseFile)
    {
        var markedUp = Str.New();
        TextFiles.Read(caseFile, false, MdHelper, null, markedUp);
    }

    private static bool TestGatekeeper(TextStream? text) => Str.EqInsensitive(text, Str.Literal("PLUGH"));

    private void MdHelper(TextStream text, TextFilePosition tfp, TextStream markedUp)
    {
        if (Str.Eq(text, Str.Literal("! End")))
        {
            Str.DeleteLastCharacter(markedUp);
            f.WriteTo(f.StdOut, "%S\n! Solution\n", markedUp);
            md.RenderExtended(f.StdOut, md.ParseExtended(markedUp, variationToTestAgainst), variationToTestAgainst);
            f.WriteTo(f.StdOut, "! End\n\n");
            Str.Clear(markedUp);
            md.SetTracing(false);
            variationToTestAgainst = md.Variations.CommonMark;
            md.InformFlavoured.SetGatekeeperFunction(null);
        }
        else if (Str.GetFirstChar(text) == '!' && Str.GetAt(text, 1) == ' ')
        {
            f.WriteTo(f.StdOut, "%S\n", text);
            Str.Clear(markedUp);
            if (Str.Includes(text, Str.Literal("Variation"))) variationToTestAgainst = testyMarkdown;
            if (Str.Includes(text, Str.Literal("GitHub"))) variationToTestAgainst = md.Variations.GitHubFlavoredMarkdown;
            if (Str.Includes(text, Str.Literal("Inform"))) variationToTestAgainst = md.InformFlavoured.Variation();
            if (Str.Includes(text, Str.Literal("Inweb"))) variationToTestAgainst = md.Variations.InwebFlavouredMarkdown;
            if (Str.Includes(text, Str.Literal("Inform-PLUGH")))
            {
                variationToTestAgainst = md.InformFlavoured.Variation();
                md.InformFlavoured.SetGatekeeperFunction(TestGatekeeper);
            }
            if (Str.GetLastChar(text) == '*') md.SetTracing(true);
        }
        else
        {
            f.WriteTo(markedUp, "%S\n", text);
        }
    }

    private bool BoxedQuoteRenderer(MarkdownFeature feature, TextStream? output, MarkdownItem item, int mode)
    {
        if (item.Type != Mit.BlockQuote) return false;
        f.Html.OpenWith(output, "div", "border=\"1\"");
        md.Renderer.Recurse(output, null, item, mode, md.Variations.CommonMark);
        f.Html.Close(output, "div");
        return true;
    }

    private void PasteIconsInterveneAfterPhaseI(MarkdownFeature feature, MarkdownItem tree, MdLinksDictionary? linkReferences) =>
        PaiapiR(tree);

    private static void PaiapiR(MarkdownItem item)
    {
        MarkdownItem? currentSample = null;
        for (var ch = item.Down; ch is not null; ch = ch.Next)
        {
            if (ch.Type == Mit.CodeBlock && Str.PrefixEq(ch.Stashed, Str.Literal("{*}"), 3))
            {
                ch.UserState = ch;
                currentSample = ch;
                for (var i = 0; i < 3; i++) Str.DeleteFirstCharacter(ch.Stashed);
            }
            else if (ch.Type == Mit.CodeBlock && Str.PrefixEq(ch.Stashed, Str.Literal("{**}"), 3) && currentSample is not null)
            {
                ch.UserState = currentSample;
                for (var i = 0; i < 4; i++) Str.DeleteFirstCharacter(ch.Stashed);
            }
            PaiapiR(ch);
        }
    }

    private bool PasteIconsRenderer(MarkdownFeature feature, TextStream? output, MarkdownItem item, int mode)
    {
        if (item.Type == Mit.CodeBlock && item.UserState is MarkdownItem first)
        {
            var accumulated = Streams.NewInMemory();
            for (var ch = item; ch is not null; ch = ch.Next)
                if (ch.Type == Mit.CodeBlock && ch.UserState is MarkdownItem latest && latest == first)
                    f.WriteTo(accumulated, "%S", ch.Stashed);
            var link = Streams.NewInMemory();
            f.WriteTo(link, "class=\"pastelink\" href=\"javascript:pasteCode('%S')\"", accumulated);
            f.Html.OpenWith(output, "a", "%S", link);
            f.Html.TagWith(output, "img", "border=0 src=paste.png");
            f.Html.Close(output, "a");
        }
        return false;
    }
}
