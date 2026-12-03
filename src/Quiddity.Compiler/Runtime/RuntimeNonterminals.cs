// Ported from Inform 7, runtime module: the registration of its nonterminals.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>
/// The nonterminals the runtime module defines, registered with the words module as
/// upstream registers them (in the order of <c>Inweb_InC_register_nonterminals</c>).
/// The compositors (<c>XC</c>) and internal definitions (<c>XR</c>) are in the files of
/// the sections defining them.
/// </summary>
public sealed partial class RuntimeNonterminals
{
    /// <summary>The compilation the nonterminals belong to, once it exists.</summary>
    public CompilerModule? Module { get; set; }

    /// <summary><c>&lt;map-name-abbreviation-omission-words&gt;</c></summary>
    public Nonterminal MapNameAbbreviationOmissionWords { get; private set; } = null!;

    /// <summary><c>&lt;traditional-class-number&gt;</c></summary>
    public Nonterminal TraditionalClassNumber { get; private set; } = null!;

    /// <summary><c>&lt;notable-rulebook-outcomes&gt;</c></summary>
    public Nonterminal NotableRulebookOutcomes { get; private set; } = null!;

    /// <summary><c>&lt;value-understood-variable-name&gt;</c></summary>
    public Nonterminal ValueUnderstoodVariableName { get; private set; } = null!;

    /// <summary><c>&lt;silently-modifier&gt;</c></summary>
    public Nonterminal SilentlyModifier { get; private set; } = null!;

    /// <summary><c>&lt;heading-with-parenthesis&gt;</c></summary>
    public Nonterminal HeadingWithParenthesis { get; private set; } = null!;

    /// <summary><c>&lt;heading-name-hyphenated&gt;</c></summary>
    public Nonterminal HeadingNameHyphenated { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in upstream's order.</summary>
    public void Register(Nonterminals nts)
    {
        MapNameAbbreviationOmissionWords = nts.RegisterNonterminal("<map-name-abbreviation-omission-words>", MapNameAbbreviationOmissionWordsC);
        TraditionalClassNumber = nts.RegisterNonterminal("<traditional-class-number>", TraditionalClassNumberC);
        NotableRulebookOutcomes = nts.RegisterNonterminal("<notable-rulebook-outcomes>", NotableRulebookOutcomesC);
        ValueUnderstoodVariableName = nts.RegisterNonterminal("<value-understood-variable-name>", ValueUnderstoodVariableNameC);
        SilentlyModifier = nts.RegisterNonterminal("<silently-modifier>", SilentlyModifierC);
        HeadingWithParenthesis = nts.RegisterNonterminal("<heading-with-parenthesis>", HeadingWithParenthesisC);
        HeadingNameHyphenated = nts.RegisterNonterminal("<heading-name-hyphenated>", HeadingNameHyphenatedC);
    }
}
