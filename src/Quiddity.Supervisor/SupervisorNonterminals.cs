// Ported from Inform 7, inbuild/supervisor-module: the nonterminals defined in
// Chapter 5/Language Services.w and the sections of Chapter 6, in the order of
// upstream's Inweb_InC_register_nonterminals
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>
/// The supervisor module's nonterminals, created before the words module so that they
/// can be registered when it starts: a tool creates one, passes its
/// <see cref="Register"/> to the <see cref="WordsModule"/> constructor (after the
/// registrars of the modules imported before supervisor), and then hands it to the
/// <see cref="SupervisorModule"/>. The class is partial: the compositors and matchers
/// belong to the sections which define the nonterminals.
/// </summary>
public sealed partial class SupervisorNonterminals
{
    /// <summary>The supervisor module, set once it exists.</summary>
    public SupervisorModule? Supervisor { get; internal set; }

    /// <summary>The words module, which matchers use; set when the nonterminals are registered.</summary>
    public Nonterminals Nonterminals { get; private set; } = null!;

    // Language Services
    public Nonterminal NaturalLanguage { get; private set; } = null!;

    // Source Text
    public Nonterminal DividingSentence { get; private set; } = null!;
    public Nonterminal Heading { get; private set; } = null!;
    public Nonterminal ExtensionEndMarkerSentence { get; private set; } = null!;
    public Nonterminal StructuralSentence { get; private set; } = null!;
    public Nonterminal CommaDivisibleSentence { get; private set; } = null!;
    public Nonterminal LanguageModifyingSentence { get; private set; } = null!;

    // Headings
    public Nonterminal HeadingQualifier { get; private set; } = null!;
    public Nonterminal BracketedHeadingQualifier { get; private set; } = null!;
    public Nonterminal PlatformQualifier { get; private set; } = null!;
    public Nonterminal PlatformIdentifier { get; private set; } = null!;
    public Nonterminal ExtensionQualifier { get; private set; } = null!;
    public Nonterminal ExtensionIdentifier { get; private set; } = null!;
    public Nonterminal CurrentVirtualMachine { get; private set; } = null!;

    // The Options File
    public Nonterminal UseOptionSentenceShape { get; private set; } = null!;
    public Nonterminal ImmediateUse { get; private set; } = null!;
    public Nonterminal ImmediateUseTail { get; private set; } = null!;
    public Nonterminal ImmediateUseEntry { get; private set; } = null!;

    // Inclusions
    public Nonterminal ExtensionTitleAndVersion { get; private set; } = null!;
    public Nonterminal ExtensionUnversioned { get; private set; } = null!;
    public Nonterminal ExtensionUnversionedInner { get; private set; } = null!;
    public Nonterminal ExtensionVersion { get; private set; } = null!;
    public Nonterminal BeginsHereSentenceSubject { get; private set; } = null!;
    public Nonterminal ThePrefixForExtensions { get; private set; } = null!;

    // Control Structures
    public Nonterminal ControlStructurePhrase { get; private set; } = null!;
    public Nonterminal EndControlStructurePhrase { get; private set; } = null!;
    public Nonterminal OtherSignificantPhrase { get; private set; } = null!;
    public Nonterminal PhraseWithCommaNotation { get; private set; } = null!;
    public Nonterminal InsteadKeyword { get; private set; } = null!;
    public Nonterminal PhraseBeginningBlock { get; private set; } = null!;

    // Virtual Machine Grammar
    public Nonterminal VersionNumber { get; private set; } = null!;
    public Nonterminal VirtualMachine { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in upstream's order.</summary>
    public void Register(Nonterminals nts)
    {
        Nonterminals = nts;
        NaturalLanguage = nts.InternalNonterminal("<natural-language>", NaturalLanguageM, 1, 1000000000);
        DividingSentence = nts.RegisterNonterminal("<dividing-sentence>", DividingSentenceC);
        Heading = nts.RegisterNonterminal("<heading>", HeadingC);
        ExtensionEndMarkerSentence = nts.RegisterNonterminal("<extension-end-marker-sentence>", ExtensionEndMarkerSentenceC);
        StructuralSentence = nts.RegisterNonterminal("<structural-sentence>", StructuralSentenceC);
        CommaDivisibleSentence = nts.RegisterNonterminal("<comma-divisible-sentence>", CommaDivisibleSentenceC);
        LanguageModifyingSentence = nts.RegisterNonterminal("<language-modifying-sentence>", LanguageModifyingSentenceC);
        HeadingQualifier = nts.RegisterNonterminal("<heading-qualifier>", HeadingQualifierC);
        BracketedHeadingQualifier = nts.RegisterNonterminal("<bracketed-heading-qualifier>", BracketedHeadingQualifierC);
        PlatformQualifier = nts.RegisterNonterminal("<platform-qualifier>", PlatformQualifierC);
        PlatformIdentifier = nts.RegisterNonterminal("<platform-identifier>", PlatformIdentifierC);
        ExtensionQualifier = nts.RegisterNonterminal("<extension-qualifier>", ExtensionQualifierC);
        ExtensionIdentifier = nts.RegisterNonterminal("<extension-identifier>", ExtensionIdentifierC);
        CurrentVirtualMachine = nts.InternalNonterminal("<current-virtual-machine>", CurrentVirtualMachineM, 1, 1000000000);
        UseOptionSentenceShape = nts.RegisterNonterminal("<use-option-sentence-shape>", UseOptionSentenceShapeC);
        ImmediateUse = nts.RegisterNonterminal("<immediate-use>", ImmediateUseC);
        ImmediateUseTail = nts.RegisterNonterminal("<immediate-use-tail>", ImmediateUseTailC);
        ImmediateUseEntry = nts.RegisterNonterminal("<immediate-use-entry>", ImmediateUseEntryC);
        ExtensionTitleAndVersion = nts.RegisterNonterminal("<extension-title-and-version>", ExtensionTitleAndVersionC);
        ExtensionUnversioned = nts.RegisterNonterminal("<extension-unversioned>", ExtensionUnversionedC);
        ExtensionUnversionedInner = nts.RegisterNonterminal("<extension-unversioned-inner>", ExtensionUnversionedInnerC);
        ExtensionVersion = nts.InternalNonterminal("<extension-version>", ExtensionVersionM, 1, 1);
        BeginsHereSentenceSubject = nts.RegisterNonterminal("<begins-here-sentence-subject>", BeginsHereSentenceSubjectC);
        ThePrefixForExtensions = nts.RegisterNonterminal("<the-prefix-for-extensions>", ThePrefixForExtensionsC);
        ControlStructurePhrase = nts.RegisterNonterminal("<control-structure-phrase>", ControlStructurePhraseC);
        EndControlStructurePhrase = nts.RegisterNonterminal("<end-control-structure-phrase>", EndControlStructurePhraseC);
        OtherSignificantPhrase = nts.RegisterNonterminal("<other-significant-phrase>", OtherSignificantPhraseC);
        PhraseWithCommaNotation = nts.RegisterNonterminal("<phrase-with-comma-notation>", PhraseWithCommaNotationC);
        InsteadKeyword = nts.RegisterNonterminal("<instead-keyword>", InsteadKeywordC);
        PhraseBeginningBlock = nts.RegisterNonterminal("<phrase-beginning-block>", PhraseBeginningBlockC);
        VersionNumber = nts.InternalNonterminal("<version-number>", VersionNumberM, 1, 1);
        VirtualMachine = nts.InternalNonterminal("<virtual-machine>", VirtualMachineM, 1, 1000000000);
    }
}
