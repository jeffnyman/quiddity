// Ported from Inform 7, core module: the registration of its nonterminals.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

/// <summary>
/// The nonterminals the core module defines, registered with the words module as
/// upstream registers them (in the order of <c>Inweb_InC_register_nonterminals</c>).
/// The compositors (<c>XC</c>) and internal definitions (<c>XR</c>) are in the files of
/// the sections defining them.
/// </summary>
public sealed partial class CoreNonterminals
{
    /// <summary>The compilation the nonterminals belong to, once it exists.</summary>
    public CompilerModule? Module { get; set; }

    /// <summary><c>&lt;notable-use-option-name&gt;</c></summary>
    public Nonterminal NotableUseOptionName { get; private set; } = null!;

    /// <summary><c>&lt;language-element&gt;</c></summary>
    public Nonterminal LanguageElement { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in upstream's order.</summary>
    public void Register(Nonterminals nts)
    {
        const int Inf = LengthExtremes.InfiniteWordCount;
        NotableUseOptionName = nts.RegisterNonterminal("<notable-use-option-name>", NotableUseOptionNameC);
        LanguageElement = nts.InternalNonterminal("<language-element>", LanguageElementR, 1, Inf);
    }
}
