// Ported from Inform 7, calculus module: the nonterminal of Chapter 3/Binary Predicates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Words;

namespace Quiddity.Calculus;

/// <summary>
/// The nonterminal the calculus module defines, registered with the words module as
/// upstream registers it: pass <see cref="Register"/> to the <see cref="WordsModule"/>
/// constructor in import order, then give this object to the <see cref="CalculusModule"/>.
/// </summary>
public sealed class CalculusNonterminals
{
    /// <summary>The calculus module, which exists only once the nonterminals are registered.</summary>
    public CalculusModule? Module { get; internal set; }

    /// <summary>
    /// Upstream's <c>&lt;relation-name&gt;</c>: the name of a relation, such as "adjacency" (not
    /// "adjacency relation"). It runs relatively slowly.
    /// </summary>
    public Nonterminal RelationName { get; private set; } = null!;

    /// <summary>Registers the nonterminal, in the order of upstream's <c>Inweb_InC_register_nonterminals</c>.</summary>
    public void Register(Nonterminals nts)
    {
        RelationName = nts.InternalNonterminal("<relation-name>", RelationNameR, 1, LengthExtremes.InfiniteWordCount);
    }

    private int RelationNameR(Wording w, ref int x, ref object? xp)
    {
        var m = Module!;
        foreach (var bp in m.Foundation.Memory.LoopOver<BinaryPredicate>())
            if (m.Words.WordAssemblages.CompareWithWording(bp.RelationName, w))
            {
                xp = bp;
                return 1;
            }
        return 0;
    }
}
