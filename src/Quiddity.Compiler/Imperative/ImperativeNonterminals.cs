// Ported from Inform 7, imperative module: the registration of its nonterminals.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>
/// The nonterminals the imperative module defines, registered with the words module as
/// upstream registers them (in the order of <c>Inweb_InC_register_nonterminals</c>).
/// The compositors (<c>XC</c>) and internal definitions (<c>XR</c>) are in the files of
/// the sections defining them.
/// </summary>
public sealed partial class ImperativeNonterminals
{
    /// <summary>The compilation the nonterminals belong to, once it exists.</summary>
    public CompilerModule? Module { get; set; }

    /// <summary><c>&lt;inline-bracing-source-text&gt;</c></summary>
    public Nonterminal InlineBracingSourceText { get; private set; } = null!;

    /// <summary><c>&lt;name-local-to-inline-stack-frame&gt;</c></summary>
    public Nonterminal NameLocalToInlineStackFrame { get; private set; } = null!;

    /// <summary><c>&lt;existing-local-name&gt;</c></summary>
    public Nonterminal ExistingLocalName { get; private set; } = null!;

    /// <summary><c>&lt;new-calling&gt;</c></summary>
    public Nonterminal NewCalling { get; private set; } = null!;

    /// <summary><c>&lt;new-calling-unarticled&gt;</c></summary>
    public Nonterminal NewCallingUnarticled { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in upstream's order.</summary>
    public void Register(Nonterminals nts)
    {
        const int Inf = LengthExtremes.InfiniteWordCount;
        InlineBracingSourceText = nts.RegisterNonterminal("<inline-bracing-source-text>", InlineBracingSourceTextC);
        NameLocalToInlineStackFrame = nts.InternalNonterminal("<name-local-to-inline-stack-frame>", NameLocalToInlineStackFrameR, 1, Inf);
        ExistingLocalName = nts.InternalNonterminal("<existing-local-name>", ExistingLocalNameR, 1, Inf);
        NewCalling = nts.RegisterNonterminal("<new-calling>", NewCallingC);
        NewCallingUnarticled = nts.RegisterNonterminal("<new-calling-unarticled>", NewCallingUnarticledC);
    }
}
