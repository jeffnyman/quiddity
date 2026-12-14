// Ported from Inform 7, calculus module: Chapter 4/Propositions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Kinds;
using Quiddity.Linguistics;
using Quiddity.Syntax;

namespace Quiddity.Calculus;

/// <summary>
/// Upstream's <c>TRAVERSE_PROPOSITION</c> and <c>PROPOSITION_EDITED</c> macros, for walking
/// along a proposition with a marker <c>p</c> and the atom before it, <c>pPrev</c>:
/// <code>
/// PcalcProp? p, pPrev; var pRepeat = false;
/// for (p = prop, pPrev = null; p is not null; Traverse.Advance(ref p, ref pPrev, ref pRepeat)) ...
/// </code>
/// </summary>
public static class Traverse
{
    /// <summary>Moves on to the next atom, unless the current one is to be repeated.</summary>
    public static void Advance(ref PcalcProp? p, ref PcalcProp? pPrev, ref bool pRepeat)
    {
        if (!pRepeat)
        {
            pPrev = p;
            p = p?.Next;
        }
        pRepeat = false;
    }

    /// <summary>
    /// Restores the marker after an edit at or beyond it (upstream's <c>PROPOSITION_EDITED</c>),
    /// and records that a change has been made.
    /// </summary>
    public static void Edited(ref PcalcProp? p, PcalcProp? pPrev, PcalcProp? prop, ref bool changed)
    {
        p = pPrev is null ? prop : pPrev.Next;
        changed = true;
    }

    /// <summary>
    /// As <see cref="Edited"/>, but the atom now at the marker is not skipped over
    /// (upstream's <c>PROPOSITION_EDITED_REPEATING_CURRENT</c>).
    /// </summary>
    public static void EditedRepeatingCurrent(ref PcalcProp? p, PcalcProp? pPrev, PcalcProp? prop, ref bool changed,
        ref bool pRepeat)
    {
        Edited(ref p, pPrev, prop, ref changed);
        pRepeat = true;
    }
}

/// <summary>
/// One position of a pattern for <see cref="Propositions.Match"/>: an element (or
/// <see cref="Propositions.AnyAtomHere"/>, <see cref="Propositions.EndPropHere"/>) and, for a
/// predicate atom, an optional family which it must be a unary predicate of.
/// </summary>
public readonly record struct AtomPattern(int Element, UpFamily? Family = null);

/// <summary>Upstream's <c>Propositions::</c>.</summary>
public static class Propositions
{
    /// <summary>Match any atom, but don't match beyond the end of the proposition.</summary>
    public const int AnyAtomHere = 0;

    /// <summary>A sentinel meaning "the proposition must end at this point".</summary>
    public const int EndPropHere = -1;

    /// <summary>Upstream's <c>MAX_PROPOSITION_GROUP_NESTING</c>.</summary>
    public const int MaxPropositionGroupNesting = 100;

    /// <summary>Whether <c>P1 --&gt; P2</c> should be understood as a conjunction.</summary>
    public static bool ImpliedConjunctionBetween(PcalcProp? p1, PcalcProp? p2)
    {
        if (p1 is null || p2 is null) return false;
        if (Atoms.IsOpener(p1.Element)) return false;
        if (Atoms.IsCloser(p2.Element)) return false;
        if (p1.Element == Atoms.QuantifierAtom) return false;
        if (p1.Element == Atoms.DomainCloseAtom) return false;
        return true;
    }

    /// <summary>
    /// The punctuation printed between atoms, chosen to look like standard mathematical
    /// notation. <paramref name="dl"/> is upstream's <c>DL</c> at the time.
    /// </summary>
    public static string DebuggingLogTextBetween(PcalcProp? p1, PcalcProp? p2, TextStream? dl)
    {
        if (p1 is null || p2 is null) return "";
        if (p1.Element == Atoms.QuantifierAtom)
        {
            if (p2.Element == Atoms.DomainOpenAtom) return "";
            return ":";
        }
        if (p1.Element == Atoms.DomainCloseAtom) return ":";
        if (ImpliedConjunctionBetween(p1, p2))
        {
            if (Streams.I6EscapesEnabled(dl))
                return "&"; // since ^ in Inter strings means newline
            return "^";
        }
        return "";
    }

    public static void Log(CalculusModule m, PcalcProp? prop) => Write(m, m.Foundation.DebugLog, prop);

    /// <summary>Upstream's <c>Propositions::write</c>. Note that the always-true proposition is <c>&lt;&lt; &gt;&gt;</c>.</summary>
    public static void Write(CalculusModule m, TextStream? output, PcalcProp? prop) =>
        WriteInner(m, output, prop, m.Foundation.DebugLog);

    /// <summary>The <c>$D</c> logger, for which upstream's <c>DL</c> is the stream written to.</summary>
    internal static void LogTo(CalculusModule m, TextStream? output, PcalcProp? prop) => WriteInner(m, output, prop, output);

    private static void WriteInner(CalculusModule m, TextStream? output, PcalcProp? prop, TextStream? dl)
    {
        var f = m.Foundation;
        f.WriteTo(output, "<< ");
        PcalcProp? p, pPrev;
        var pRepeat = false;
        for (p = prop, pPrev = null; p is not null; Traverse.Advance(ref p, ref pPrev, ref pRepeat))
        {
            var bridge = DebuggingLogTextBetween(pPrev, p, dl);
            if (bridge.Length > 0) f.WriteTo(output, "%s ", bridge);
            Atoms.Write(m, output, p);
            f.WriteTo(output, " ");
        }
        f.WriteTo(output, ">>");
    }

    // ------------------------------------------------------------------------
    // Validity

    /// <summary>
    /// Whether the proposition is syntactically valid: properly built atoms, matched
    /// brackets, and quantifiers other than "exists" followed by domains.
    /// </summary>
    public static bool IsSyntacticallyValid(CalculusModule m, PcalcProp? prop, TextStream? err)
    {
        var f = m.Foundation;
        var groupsStack = new int[MaxPropositionGroupNesting];
        var groupSp = 0;
        PcalcProp? p, pPrev;
        var pRepeat = false;
        for (p = prop, pPrev = null; p is not null; Traverse.Advance(ref p, ref pPrev, ref pRepeat))
        {
            // (1) each individual atom has to be properly built:
            var vErr = Atoms.Validate(p);
            if (vErr is not null)
            {
                // Upstream writes the stream err itself with %s, which the reference build
                // prints as an empty string.
                f.WriteTo(err, "atom error: ");
                return false;
            }
            // (2) every open bracket must be matched by a close bracket of the same kind:
            if (Atoms.IsOpener(p.Element))
            {
                if (groupSp >= MaxPropositionGroupNesting)
                {
                    f.WriteTo(err, "group nesting too deep");
                    return false;
                }
                groupsStack[groupSp++] = p.Element;
            }
            if (Atoms.IsCloser(p.Element))
            {
                if (groupSp <= 0) { f.WriteTo(err, "too many close groups"); return false; }
                if (Atoms.Counterpart(groupsStack[--groupSp]) != p.Element)
                {
                    f.WriteTo(err, "group open/close doesn't match");
                    return false;
                }
            }
            // (3) every quantifier except "exists" must be followed by domain brackets:
            if (Atoms.IsQuantifier(pPrev) && !Atoms.IsExistenceQuantifier(m, pPrev))
            {
                if (p.Element != Atoms.DomainOpenAtom)
                {
                    f.WriteTo(err, "quantifier without domain");
                    return false;
                }
            }
            else
            {
                if (p.Element == Atoms.DomainOpenAtom)
                {
                    f.WriteTo(err, "domain without quantifier");
                    return false;
                }
            }
            if (p.Next is null && Atoms.IsQuantifier(p) && !Atoms.IsExistenceQuantifier(m, p))
            {
                f.WriteTo(err, "nonexistential quantifier without domain");
                return false;
            }
        }
        // (4) a proposition must end with all its brackets closed:
        if (groupSp != 0) { f.WriteTo(err, "%d group(s) open", groupSp); return false; }
        return true;
    }

    // ------------------------------------------------------------------------
    // Complexity

    /// <summary>
    /// Whether the proposition is complex: simple ones contain only unary predicates, or
    /// equality giving <c>x</c> a constant value.
    /// </summary>
    public static bool IsComplex(CalculusModule m, PcalcProp? prop)
    {
        for (var p = prop; p is not null; p = p.Next)
        {
            if (p.Element == Atoms.QuantifierAtom) return true;
            if (p.Element == Atoms.NegationOpenAtom) return true;
            if (p.Element == Atoms.NegationCloseAtom) return true;
            if (p.Element == Atoms.DomainOpenAtom) return true;
            if (p.Element == Atoms.DomainCloseAtom) return true;
            if (p.Element == Atoms.PredicateAtom && p.Arity == 2)
            {
                if (!Atoms.IsEqualityPredicate(m, p)) return true;
                if (!((p.Terms[0].Variable == 0 && p.Terms[1].Constant is not null) ||
                    (p.Terms[1].Variable == 0 && p.Terms[0].Constant is not null))) return true;
            }
        }
        return false;
    }

    // ------------------------------------------------------------------------
    // Primitive operations

    /// <summary>Copies the atom and all subsequent ones.</summary>
    public static PcalcProp? Copy(CalculusModule m, PcalcProp? original)
    {
        PcalcProp? first = null, last = null;
        var prop = original;
        while (prop is not null)
        {
            var copiedAtom = prop.ShallowCopy();
            for (var j = 0; j < prop.Arity; j++)
                copiedAtom.Terms[j] = Terms.Copy(m, prop.Terms[j]);
            copiedAtom.Next = null;
            if (first is not null) last!.Next = copiedAtom;
            else first = copiedAtom;
            last = copiedAtom;
            prop = prop.Next;
        }
        return first;
    }

    public static PcalcProp? Concatenate(CalculusModule m, PcalcProp? existingBody, PcalcProp? tail)
    {
        var end = existingBody;
        if (end is null) return tail;
        var sc = 0;
        while (end is not null && end.Next is not null)
        {
            if (sc++ == 100000) m.Foundation.Errors.InternalError("malformed proposition", "services/calculus-module/Chapter 4/Propositions.w", 325);
            end = end.Next;
        }
        end!.Next = tail;
        return existingBody;
    }

    /// <summary>A conjunction, renumbering bound variables in the tail to avoid clashes.</summary>
    public static PcalcProp? Conjoin(CalculusModule m, PcalcProp? existingBody, PcalcProp? tail)
    {
        PcalcProp? p, pPrev;
        var pRepeat = false;
        for (p = existingBody, pPrev = null; p is not null; Traverse.Advance(ref p, ref pPrev, ref pRepeat))
            if (p == tail)
            {
                ReportConjoinFailure(m, existingBody, tail);
                m.Foundation.Errors.InternalError("conjoin proposition to a subset of itself", "services/calculus-module/Chapter 4/Propositions.w", 340);
            }
        for (p = tail, pPrev = null; p is not null; Traverse.Advance(ref p, ref pPrev, ref pRepeat))
            if (p == existingBody)
            {
                ReportConjoinFailure(m, existingBody, tail);
                m.Foundation.Errors.InternalError("conjoin proposition to a superset of itself", "services/calculus-module/Chapter 4/Propositions.w", 345);
            }

        Binding.RenumberBound(m, tail, existingBody, -1);
        existingBody = Concatenate(m, existingBody, tail);
        return existingBody;
    }

    private static void ReportConjoinFailure(CalculusModule m, PcalcProp? existingBody, PcalcProp? tail)
    {
        var f = m.Foundation;
        f.Log("Seriously misguided attempt to conjoin propositions:\n");
        f.Log("Existing body: $D\n", existingBody);
        f.Log("Tail:          $D\n", tail);
    }

    public static PcalcProp? Negate(CalculusModule m, PcalcProp? prop) =>
        Concatenate(m, Atoms.New(Atoms.NegationOpenAtom),
            Concatenate(m, prop, Atoms.New(Atoms.NegationCloseAtom)));

    public static PcalcProp? Quantify(CalculusModule m, Quantifier? quant, int v, int parameter, PcalcProp? domain,
        PcalcProp? prop)
    {
        var q = Atoms.QuantifierNew(m, quant, v, parameter);
        return QuantifyUsing(m, q, domain, prop);
    }

    public static PcalcProp? QuantifyUsing(CalculusModule m, PcalcProp? q, PcalcProp? domain, PcalcProp? prop)
    {
        if (domain is not null)
            q = Concatenate(m, q,
                Concatenate(m, Atoms.New(Atoms.DomainOpenAtom),
                    Concatenate(m, domain, Atoms.New(Atoms.DomainCloseAtom))));
        return Concatenate(m, q, prop);
    }

    // ------------------------------------------------------------------------
    // Inserting and deleting atoms

    /// <summary>Inserts an atom after the given position, or at the front if it is null.</summary>
    public static PcalcProp? InsertAtom(CalculusModule m, PcalcProp? prop, PcalcProp? position, PcalcProp newAtom)
    {
        if (position is null)
        {
            newAtom.Next = prop;
            return newAtom;
        }
        if (prop is null) m.Foundation.Errors.InternalError("inserting atom nowhere", "services/calculus-module/Chapter 4/Propositions.w", 404);
        newAtom.Next = position.Next;
        position.Next = newAtom;
        return prop;
    }

    /// <summary>Deletes the atom after the given position, or the first if it is null.</summary>
    public static PcalcProp? DeleteAtom(CalculusModule m, PcalcProp? prop, PcalcProp? position)
    {
        if (position is null)
        {
            if (prop is null) m.Foundation.Errors.InternalError("deleting atom nowhere", "services/calculus-module/Chapter 4/Propositions.w", 416);
            return prop!.Next;
        }
        if (position.Next is null) m.Foundation.Errors.InternalError("deleting atom off end", "services/calculus-module/Chapter 4/Propositions.w", 419);
        position.Next = position.Next!.Next;
        return prop;
    }

    // ------------------------------------------------------------------------
    // Inspecting contents

    public static int Length(PcalcProp? prop)
    {
        var n = 0;
        for (var p = prop; p is not null; p = p.Next) n++;
        return n;
    }

    /// <summary>
    /// Whether the atoms starting at <paramref name="prop"/> match the pattern; if
    /// <paramref name="found"/> is given, its entries are set to the atoms at each
    /// position (whether or not the match succeeds, as upstream's pointers are).
    /// </summary>
    public static bool Match(PcalcProp? prop, PcalcProp?[]? found, params ReadOnlySpan<AtomPattern> pattern)
    {
        var outcome = true;
        for (var i = 0; i < pattern.Length; i++)
        {
            var a = pattern[i].Element;
            if (found is not null) found[i] = prop;
            var reqUp = a == Atoms.PredicateAtom ? pattern[i].Family : null;
            switch (a)
            {
                case AnyAtomHere: if (prop is null) outcome = false; break;
                case EndPropHere: if (prop is not null) outcome = false; break;
                default:
                    if (prop is null) outcome = false;
                    else if (prop.Element != a) outcome = false;
                    else if (reqUp is not null)
                    {
                        if (prop.Arity == 1)
                        {
                            var up = Atoms.ToUnaryPredicate(prop);
                            if (up.Family != reqUp) outcome = false;
                        }
                        else outcome = false;
                    }
                    break;
            }
            if (prop is not null) prop = prop.Next;
        }
        return outcome;
    }

    /// <summary>The first atom with the given element and arity (either may be -1 for any).</summary>
    public static PcalcProp? PropSeekAtom(PcalcProp? prop, int atomReq, int arityReq)
    {
        for (var p = prop; p is not null; p = p.Next)
            if ((atomReq < 0 || p.Element == atomReq) && (arityReq < 0 || p.Arity == arityReq))
                return p;
        return null;
    }

    public static PcalcProp? PropSeekUpFamily(PcalcProp? prop, UpFamily? f)
    {
        for (var p = prop; p is not null; p = p.Next)
            if (p.Element == Atoms.PredicateAtom && p.Arity == 1)
            {
                var up = Atoms.ToUnaryPredicate(p);
                if (up.Family == f) return p;
            }
        return null;
    }

    public static bool ContainsBinaryPredicate(PcalcProp? prop) => PropSeekAtom(prop, Atoms.PredicateAtom, 2) is not null;

    public static bool ContainsQuantifier(PcalcProp? prop) => PropSeekAtom(prop, Atoms.QuantifierAtom, -1) is not null;

    public static PcalcProp? CompositedKind(CalculusModule m, PcalcProp? prop)
    {
        var kAtom = PropSeekUpFamily(prop, m.KindUpFamily);
        if (!KindPredicates.IsCompositedAtom(m, kAtom)) kAtom = null;
        return kAtom;
    }

    public static bool ContainsNonexistenceQuantifier(CalculusModule m, PcalcProp? prop)
    {
        while ((prop = PropSeekAtom(prop, Atoms.QuantifierAtom, 1)) is not null)
        {
            if (prop.Quant != m.Linguistics.ExistsQuantifier) return true;
            prop = prop.Next;
        }
        return false;
    }

    /// <summary>The kind of variable 0, found without the full expense of type-checking.</summary>
    public static Kind? DescribesKind(CalculusModule m, PcalcProp? prop)
    {
        var p = prop;
        while ((p = PropSeekUpFamily(p, m.KindUpFamily)) is not null)
        {
            if (Terms.VariableUnderlying(p.Terms[0]) == 0)
                return KindPredicates.GetKind(m, p);
            p = p.Next;
        }
        var val = DescribesValue(m, prop);
        if (val is not null) return m.ValueToKind!(val);
        return null;
    }

    /// <summary>And, similarly, the actual value variable 0 must have.</summary>
    public static ParseNode? DescribesValue(CalculusModule m, PcalcProp? prop)
    {
        var bl = 0;
        for (var p = prop; p is not null; p = p.Next)
            switch (p.Element)
            {
                case Atoms.NegationOpenAtom: bl++; break;
                case Atoms.NegationCloseAtom: bl--; break;
                case Atoms.DomainOpenAtom: bl++; break;
                case Atoms.DomainCloseAtom: bl--; break;
                default:
                    if (bl == 0)
                    {
                        if (Atoms.IsEqualityPredicate(m, p))
                        {
                            if (p.Terms[0].Variable == 0 && p.Terms[1].Constant is not null)
                                return p.Terms[1].Constant;
                            if (p.Terms[1].Variable == 0 && p.Terms[0].Constant is not null)
                                return p.Terms[0].Constant;
                        }
                    }
                    break;
            }
        return null;
    }

    /// <summary>Whether there is an adjectival predicate (core only).</summary>
    public static bool ContainsAdjective(CalculusModule m, PcalcProp? prop)
    {
        for (var p = prop; p is not null; p = p.Next)
            if (p.Element == Atoms.PredicateAtom && p.Arity == 1)
            {
                var up = Atoms.ToUnaryPredicate(p);
                if (up.Family == m.AdjectivalUpFamily) return true;
            }
        return false;
    }

    /// <summary>The number of adjectival predicates on variable 0 (core only).</summary>
    public static int CountAdjectives(CalculusModule m, PcalcProp? prop)
    {
        var ac = 0;
        for (var p = prop; p is not null; p = p.Next)
            if (p.Element == Atoms.PredicateAtom && p.Arity == 1 && Terms.VariableUnderlying(p.Terms[0]) == 0)
            {
                var up = Atoms.ToUnaryPredicate(p);
                if (up.Family == m.AdjectivalUpFamily) ac++;
            }
        return ac;
    }

    /// <summary>The lexically earliest term in the proposition.</summary>
    public static PcalcTerm GetFirstCitedTerm(CalculusModule m, PcalcProp? prop)
    {
        for (var p = prop; p is not null; p = p.Next)
            if (p.Arity > 0)
                return p.Terms[0];
        m.Foundation.Errors.InternalError("Propositions__get_first_cited_term on termless proposition", "services/calculus-module/Chapter 4/Propositions.w", 629);
        return Terms.NewVariable(m, 0);
    }

    /// <summary>
    /// Reads a proposition <c>adjective(v)</c> or <c>Exists v: adjective(v)</c>, where the
    /// adjective can also be read as a noun, as a constant term for that noun; otherwise
    /// <c>x</c> (core only).
    /// </summary>
    public static PcalcTerm ConvertAdjToNoun(CalculusModule m, PcalcProp? prop)
    {
        var pct = Terms.NewVariable(m, 0);
        if (prop is null) return pct;
        if (Atoms.IsExistenceQuantifier(m, prop)) prop = prop.Next;
        if (prop is null) return pct;
        if (prop.Next is not null) return pct;
        if (prop.Element == Atoms.PredicateAtom && prop.Arity == 1)
        {
            var up = Atoms.ToUnaryPredicate(prop);
            if (up.Family == m.AdjectivalUpFamily)
                return Terms.AdjToNounConversion(m, up);
        }
        if (KindPredicates.IsKindAtom(m, prop))
        {
            var k = KindPredicates.GetKind(m, prop);
            var pname = m.PropertyWithSameNameAsKind?.Invoke(k);
            if (pname is not null) return Terms.NewConstant(pname);
        }
        return pct;
    }

    /// <summary>The first adjectival predicate, with its atom (core only).</summary>
    public static UnaryPredicate? FirstUnaryPredicate(CalculusModule m, PcalcProp? prop, out PcalcProp? ppp)
    {
        prop = PropSeekUpFamily(prop, m.AdjectivalUpFamily);
        ppp = prop;
        if (prop is null) return null;
        return Atoms.ToAdjectivalUsage(prop);
    }

    /// <summary>The next adjectival predicate after the atom <paramref name="ppp"/> (core only).</summary>
    public static UnaryPredicate? NextUnaryPredicate(CalculusModule m, ref PcalcProp? ppp)
    {
        var prop = PropSeekUpFamily(ppp!.Next, m.AdjectivalUpFamily);
        ppp = prop;
        if (prop is null) return null;
        return Atoms.ToAdjectivalUsage(prop);
    }

    // ------------------------------------------------------------------------
    // Bracketed groups

    /// <summary>Whether the entire proposition is a single bracketed group opened by <paramref name="governing"/>.</summary>
    public static bool IsAGroup(CalculusModule m, PcalcProp? prop, int governing)
    {
        var match = Atoms.Counterpart(governing);
        var level = 0;
        if (match == 0) m.Foundation.Errors.InternalError("Propositions__is_a_group called on unmatchable", "services/calculus-module/Chapter 4/Propositions.w", 696);
        if (prop is null || prop.Element != governing) return false;
        PcalcProp? p, pPrev;
        var pRepeat = false;
        for (p = prop, pPrev = null; p is not null; Traverse.Advance(ref p, ref pPrev, ref pRepeat))
        {
            if (Atoms.IsOpener(p.Element)) level++;
            if (Atoms.IsCloser(p.Element)) level--;
        }
        return pPrev!.Element == match && level == 0;
    }

    /// <summary>Removes matched parentheses around the whole proposition, leaving the interior.</summary>
    public static PcalcProp? RemoveTopmostGroup(CalculusModule m, PcalcProp? prop)
    {
        var f = m.Foundation;
        if (prop is null || !IsAGroup(m, prop, prop.Element))
            f.Errors.InternalError("tried to remove topmost group which wasn't there", "services/calculus-module/Chapter 4/Propositions.w", 713);
        f.LogIf(m.PredicateCalculusWorkingsDA, "ungrouping proposition: $D\n", prop);
        prop = prop!.Next;
        for (var p = prop; p is not null; p = p.Next)
            if (p.Next is not null && p.Next.Next is null) { p.Next = null; break; }
        f.LogIf(m.PredicateCalculusWorkingsDA, "to ungrouped result: $D\n", prop);
        return prop;
    }

    public static PcalcProp? Unnegate(CalculusModule m, PcalcProp? prop)
    {
        if (IsAGroup(m, prop, Atoms.NegationOpenAtom))
            return RemoveTopmostGroup(m, prop);
        return null;
    }

    /// <summary>
    /// Removes the matched parentheses opening after <paramref name="position"/>; the atom
    /// before the closing one is stored in <paramref name="last"/> (null for an empty group).
    /// </summary>
    public static PcalcProp? UngroupAfter(CalculusModule m, PcalcProp? prop, PcalcProp? position, out PcalcProp? last)
    {
        var f = m.Foundation;
        last = null;
        f.LogIf(m.PredicateCalculusWorkingsDA, "removing frontmost group from proposition: $D\n", prop);
        var from = position is null ? prop : position.Next;
        var opener = from!.Element;
        var closer = Atoms.Counterpart(opener);
        if (closer == 0) f.Errors.InternalError("tried to remove frontmost group which doesn't open", "services/calculus-module/Chapter 4/Propositions.w", 743);
        from = from.Next;
        prop = DeleteAtom(m, prop, position); // remove opening atom
        if (from!.Element == closer)
        {
            // the special case of an empty group
            prop = DeleteAtom(m, prop, position); // remove closing atom
        }
        else
        {
            var level = 0;
            PcalcProp? p, pPrev;
            var pRepeat = false;
            var ungrouped = false;
            for (p = from, pPrev = null; p is not null; Traverse.Advance(ref p, ref pPrev, ref pRepeat))
            {
                if (p.Element == opener) level++;
                if (p.Element == closer) level--;
                if (level < 0)
                {
                    last = pPrev;
                    prop = DeleteAtom(m, prop, pPrev); // remove closing atom
                    ungrouped = true;
                    break;
                }
            }
            if (!ungrouped) f.Errors.InternalError("tried to remove frontmost group which doesn't close", "services/calculus-module/Chapter 4/Propositions.w", 760);
        }
        f.LogIf(m.PredicateCalculusWorkingsDA, "to ungrouped result: $D\n", prop);
        return prop;
    }

    /// <summary>Strips away a "for all x", and the domain brackets which always follow it.</summary>
    public static PcalcProp? TrimUniversalQuantifier(CalculusModule m, PcalcProp? prop)
    {
        if (Atoms.IsForAllX(m, prop) &&
            Match(prop, null, new AtomPattern(Atoms.QuantifierAtom), new AtomPattern(Atoms.DomainOpenAtom)))
        {
            prop = UngroupAfter(m, prop, prop, out _);
            prop = DeleteAtom(m, prop, null);
            m.Foundation.LogIf(m.PredicateCalculusWorkingsDA, "Propositions__trim_universal_quantifier: $D\n", prop);
        }
        return prop;
    }

    /// <summary>Removes a final domain-close atom, if there is one.</summary>
    public static PcalcProp? RemoveFinalCloseDomain(CalculusModule m, PcalcProp? prop, out bool moveDomain)
    {
        moveDomain = false;
        PcalcProp? p, pPrev;
        var pRepeat = false;
        for (p = prop, pPrev = null; p is not null; Traverse.Advance(ref p, ref pPrev, ref pRepeat))
            if (p.Next is null && p.Element == Atoms.DomainCloseAtom)
            {
                moveDomain = true;
                return DeleteAtom(m, prop, pPrev);
            }
        return prop;
    }
}

public sealed partial class CalculusModule
{
    /// <summary>The core module's <c>adjectival_up_family</c>, the family of adjectival predicates.</summary>
    public UpFamily? AdjectivalUpFamily { get; set; }

    /// <summary>
    /// The core module's <c>Properties::property_with_same_name_as</c>, as a constant: the
    /// property named after the kind, as a value, or null.
    /// </summary>
    public Func<Kind?, ParseNode?>? PropertyWithSameNameAsKind { get; set; }
}
