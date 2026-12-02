// Ported from Inform 7, html module: Chapter 1/HTML Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Html;

/// <summary>
/// The state of the html module for one run (upstream's globals in the html module),
/// created after the <see cref="WordsModule"/> it uses. Constructing it does what
/// upstream's <c>HTMLModule::start</c> does, and installs the hooks that foundation
/// offers this module.
/// </summary>
/// <remarks>
/// The module's nonterminals must be registered when the words module starts, so a
/// tool creates an <see cref="HtmlNonterminals"/> first, passes its
/// <see cref="HtmlNonterminals.Register"/> to the <see cref="WordsModule"/>
/// constructor (after the registrars of any modules imported before html), and then
/// hands it to this constructor.
/// </remarks>
public sealed class HtmlModule
{
    public HtmlModule(FoundationModule foundation, WordsModule words, HtmlNonterminals nonterminals)
    {
        Foundation = foundation;
        Words = words;
        Nonterminals = nonterminals;
        nonterminals.Html = this;
        InformPages = new InformPages(this);
        SourceLinks = new SourceLinks(this);
        PasteButtons = new PasteButtons(this);
        InstalledFiles = new InstalledFiles(this);
        DocReferences = new DocReferences(this);
        Localisation = new Localisation(this);

        // Upstream's DOC_FRAGMENT_MREASON names a reason in memory usage reports, which
        // Quiddity does not keep.

        foundation.Html.SourceLink = (output, fileField, line) =>
            SourceLinks.Link(output, new SourceLocation(words.TextFromFiles.FilenameToSourceFile(fileField), line), true);
        foundation.Markdown.InformFlavoured.PasteTextNewStyle = PasteButtons.PasteTextNewStyle;
    }

    public FoundationModule Foundation { get; }

    public WordsModule Words { get; }

    public HtmlNonterminals Nonterminals { get; }

    public InformPages InformPages { get; }

    public SourceLinks SourceLinks { get; }

    public PasteButtons PasteButtons { get; }

    public InstalledFiles InstalledFiles { get; }

    public DocReferences DocReferences { get; }

    public Localisation Localisation { get; }

    /// <summary>
    /// The installation's internal resources folder (upstream's
    /// <c>INSTALLED_FILES_HTML_CALLBACK</c>, which the tool defines). It must be set before
    /// any installed file is asked for.
    /// </summary>
    public Func<Pathname?>? InternalPath { get; set; }

    /// <summary>
    /// For counting uses of documentation references (upstream's code for when the core
    /// module is present): given the source file of a use, returns null if it belongs to
    /// no extension, true if it belongs to a standard extension (one built into Inform),
    /// and false otherwise. If unset, every use is counted as being in the source text.
    /// </summary>
    public Func<SourceFile?, bool?>? ExtensionIsStandard { get; set; }
}

/// <summary>
/// The html module's nonterminals, created before the words module so that they can be
/// registered when it starts (see <see cref="HtmlModule"/>).
/// </summary>
public sealed class HtmlNonterminals
{
    /// <summary>The html module, set once it exists.</summary>
    public HtmlModule? Html { get; internal set; }

    /// <summary>
    /// <c>&lt;documentation-symbol-tail&gt;</c>: text ending in a documentation symbol, in
    /// brackets or between double dashes. The result is the word number of the symbol,
    /// and range 1 is the text before it.
    /// </summary>
    public Nonterminal DocumentationSymbolTail { get; private set; } = null!;

    /// <summary><c>&lt;documentation-symbol&gt;</c>: <c>documented at ###</c>, giving the word number of the symbol.</summary>
    public Nonterminal DocumentationSymbol { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in the order of upstream's sections.</summary>
    public void Register(Words.Nonterminals nts)
    {
        DocumentationSymbolTail = nts.RegisterNonterminal("<documentation-symbol-tail>", DocumentationSymbolTailC);
        DocumentationSymbol = nts.RegisterNonterminal("<documentation-symbol>", DocumentationSymbolC);
    }

    private static int DocumentationSymbolTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
                x = r[1];
                xp = rp[1];
                break;
            case 1:
                x = r[1];
                xp = rp[1];
                break;
            default:
                x = r[0];
                break;
        }
        return 1;
    }

    private int DocumentationSymbolC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
                x = Wordings.FirstWn(DocumentationSymbol.GetRW(1));
                break;
            default:
                x = r[0];
                break;
        }
        return 1;
    }
}
