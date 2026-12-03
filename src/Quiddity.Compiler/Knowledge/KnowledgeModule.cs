// Ported from Inform 7, knowledge module: its state.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>
/// The state of the knowledge module for one run: upstream's globals and constants for
/// the module, declared in the files of its sections, which add to this class.
/// </summary>
public sealed partial class KnowledgeModule
{
    public KnowledgeNonterminals Nonterminals { get; } = new();
}
