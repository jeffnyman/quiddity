// Ported from Inform 7, calculus module: Chapter 4/Binding and Substitution.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Kinds;
using Quiddity.Syntax;

namespace Quiddity.Calculus;

/// <summary>Upstream's <c>Binding::</c>.</summary>
public static class Binding
{
    public const int UnusedVst = 1;
    public const int FreeVst = 2;
    public const int BoundVst = 3;

    /// <summary>
    /// Sets each of the 26 entries of <paramref name="varStates"/> to whether the variable
    /// is unused, free or bound, and returns true if all variables are used properly,
    /// otherwise writing the reason why not to <paramref name="err"/>.
    /// </summary>
    public static bool DetermineStatus(CalculusModule m, PcalcProp? prop, int[] varStates, TextStream? err)
    {
        var f = m.Foundation;
        var unavailable = new int[26];
        int blevel = 0;
        var valid = true;
        for (var j = 0; j < 26; j++) { varStates[j] = UnusedVst; unavailable[j] = 0; }
        for (var p = prop; p is not null; p = p.Next)
        {
            if (Atoms.IsOpener(p.Element)) blevel++;
            if (Atoms.IsCloser(p.Element))
            {
                blevel--;
                for (var j = 0; j < 26; j++) if (unavailable[j] > blevel) unavailable[j] = -1;
            }
            for (var j = 0; j < p.Arity; j++)
            {
                var v = Terms.VariableUnderlying(p.Terms[j]);
                if (v >= 26)
                {
                    f.WriteTo(err, "corrupted variable term");
                    valid = false;
                }
                else if (v >= 0)
                {
                    if (unavailable[v] == -1)
                    {
                        valid = false;
                        f.WriteTo(err, "%c unavailable", (int)Terms.PcalcVars[v]);
                    }
                    if (p.Element == Atoms.QuantifierAtom)
                    {
                        if (varStates[v] != UnusedVst)
                        {
                            valid = false;
                            f.WriteTo(err, "%c used outside its binding", (int)Terms.PcalcVars[v]);
                        }
                        varStates[v] = BoundVst;
                        unavailable[v] = blevel;
                    }
                    else
                    {
                        if (varStates[v] == UnusedVst) varStates[v] = FreeVst;
                    }
                }
            }
        }
        return valid;
    }

    /// <summary>The test of well-formedness: syntactically valid, with variables used properly.</summary>
    public static bool IsWellFormed(CalculusModule m, PcalcProp? prop, TextStream? err)
    {
        var varStates = new int[26];
        if (!Propositions.IsSyntacticallyValid(m, prop, err)) return false;
        return DetermineStatus(m, prop, varStates, err);
    }

    public static int Status(CalculusModule m, PcalcProp? prop, int v)
    {
        var varStates = new int[26];
        if (v == -1) return UnusedVst;
        DetermineStatus(m, prop, varStates, null);
        return varStates[v];
    }

    public static int NumberFree(CalculusModule m, PcalcProp? prop)
    {
        var varStates = new int[26];
        DetermineStatus(m, prop, varStates, null);
        var c = 0;
        for (var j = 0; j < 26; j++) if (varStates[j] == FreeVst) c++;
        m.Foundation.LogIf(m.PredicateCalculusWorkingsDA, "There %s %d free variable%s in $D\n",
            c == 1 ? "is" : "are", c, c == 1 ? "" : "s", prop);
        return c;
    }

    /// <summary>A variable which can safely be added to the proposition.</summary>
    public static int FindUnused(CalculusModule m, PcalcProp? prop)
    {
        var varStates = new int[26];
        DetermineStatus(m, prop, varStates, null);
        for (var j = 0; j < 26; j++) if (varStates[j] == UnusedVst) return j;
        return 25; // the best we can do: it avoids crashes, at least...
    }

    /// <summary>
    /// Renumbers variables throughout the proposition (and in <paramref name="preserving"/>)
    /// according to the map: -1 means no change.
    /// </summary>
    public static PcalcProp? VarsMap(CalculusModule m, PcalcProp? prop, int[] renumberMap, PcalcTermBox? preserving)
    {
        for (var p = prop; p is not null; p = p.Next)
            for (var j = 0; j < p.Arity; j++)
                TermMap(m, ref p.Terms[j], renumberMap);
        if (preserving is not null) TermMap(m, ref preserving.Term, renumberMap);
        return prop;
    }

    public static void TermMap(CalculusModule m, ref PcalcTerm pt, int[] renumberMap)
    {
        if (pt.Function is not null)
        {
            TermMap(m, ref pt.Function.FnOf, renumberMap);
            return;
        }
        if (pt.Variable >= 0)
        {
            var nv = renumberMap[pt.Variable];
            if (nv >= 0)
            {
                if (nv >= 26) m.Foundation.Errors.InternalError("malformed renumbering map", "services/calculus-module/Chapter 4/Binding and Substitution.w", 153);
                pt.Variable = nv;
            }
        }
    }

    /// <summary>
    /// Renumbers the variables to the lowest-numbered ones, introduced in numerical order:
    /// the first mentioned will be <c>x</c>, then <c>y</c>, and so on.
    /// </summary>
    public static PcalcProp? Renumber(CalculusModule m, PcalcProp? prop, PcalcTermBox? preserving)
    {
        var renumberMap = new int[26];
        for (var j = 0; j < 26; j++) renumberMap[j] = -1;
        var k = 0;
        for (var p = prop; p is not null; p = p.Next)
            for (var j = 0; j < p.Arity; j++)
            {
                var v = Terms.VariableUnderlying(p.Terms[j]);
                if (v >= 0 && renumberMap[v] == -1) renumberMap[v] = k++;
            }
        return VarsMap(m, prop, renumberMap, preserving);
    }

    /// <summary>As <see cref="Renumber(CalculusModule, PcalcProp?, PcalcTermBox?)"/>, preserving a term held by the caller.</summary>
    public static PcalcProp? Renumber(CalculusModule m, PcalcProp? prop, ref PcalcTerm preserving)
    {
        var box = new PcalcTermBox(preserving);
        prop = Renumber(m, prop, box);
        preserving = box.Term;
        return prop;
    }

    /// <summary>
    /// Renumbers bound variables in <paramref name="prop"/> so that none coincides with a
    /// variable used in <paramref name="notToOverlap"/>; returns the new identity of the
    /// variable <paramref name="query"/>, if it is not -1.
    /// </summary>
    public static int RenumberBound(CalculusModule m, PcalcProp? prop, PcalcProp? notToOverlap, int query)
    {
        var propVstates = new int[26];
        var ntoVstates = new int[26];
        var renumberMap = new int[26];
        DetermineStatus(m, prop, propVstates, null);
        DetermineStatus(m, notToOverlap, ntoVstates, null);

        var nextUnused = 0;
        for (var j = 0; j < 26; j++)
            if (propVstates[j] == BoundVst && ntoVstates[j] != UnusedVst)
            {
                // advance to the next variable not used in either proposition
                int k;
                for (k = nextUnused; k < 26 && !(propVstates[k] == UnusedVst && ntoVstates[k] == UnusedVst); k++) { }
                if (k == 26) nextUnused = 25; else nextUnused = k;
                renumberMap[j] = nextUnused++;
            }
            else renumberMap[j] = -1;

        VarsMap(m, prop, renumberMap, null);
        if (query == -1) return -1;
        if (renumberMap[query] == -1) return query;
        return renumberMap[query];
    }

    /// <summary>Binds every free variable with an existential quantifier at the front.</summary>
    public static PcalcProp? BindExistential(CalculusModule m, PcalcProp? prop, PcalcTermBox? preserving)
    {
        var varStates = new int[26];

        Renumber(m, prop, preserving);
        DetermineStatus(m, prop, varStates, null);

        for (var j = 25; j >= 0; j--)
            if (varStates[j] == FreeVst)
                prop = Propositions.InsertAtom(m, prop, null,
                    Atoms.QuantifierNew(m, m.Linguistics.ExistsQuantifier, j, 0));

        return prop;
    }

    /// <summary>As <see cref="BindExistential(CalculusModule, PcalcProp?, PcalcTermBox?)"/>, preserving a term held by the caller.</summary>
    public static PcalcProp? BindExistential(CalculusModule m, PcalcProp? prop, ref PcalcTerm preserving)
    {
        var box = new PcalcTermBox(preserving);
        prop = BindExistential(m, prop, box);
        preserving = box.Term;
        return prop;
    }

    public static bool SubstituteVInTerm(ref PcalcTerm pt, int v, in PcalcTerm t)
    {
        if (pt.Variable == v) { pt = t; return true; }
        if (pt.Function is not null) return SubstituteVInTerm(ref pt.Function.FnOf, v, t);
        return false;
    }

    public static void SubstituteNothingInTerm(CalculusModule m, ref PcalcTerm pt, in PcalcTerm t)
    {
        if (m.DetectNothing is null) return;
        if (pt.Constant is not null && m.DetectNothing(pt.Constant)) { pt = t; return; }
        if (pt.Function is not null) SubstituteNothingInTerm(m, ref pt.Function.FnOf, t);
    }

    public static void SubstituteTermInTerm(ref PcalcTerm pt, in PcalcTerm t)
    {
        if (pt.Constant is not null) { pt = t; return; }
        if (pt.Function is not null) SubstituteTermInTerm(ref pt.Function.FnOf, t);
    }

    /// <summary>
    /// Substitutes the term <paramref name="t"/> for the variable <paramref name="v"/>. With
    /// <paramref name="verifyOnly"/>, this only sets <paramref name="allowed"/> to whether
    /// the substitution would be valid; otherwise an invalid one is an internal error.
    /// </summary>
    public static PcalcProp? SubstituteTerm(CalculusModule m, PcalcProp? prop, int v, PcalcTerm t, bool verifyOnly,
        ref bool allowed, ref bool changed)
    {
        var f = m.Foundation;
        if (verifyOnly) allowed = true;
        if (v < 0 || v >= 26)
            return Disallow(m, prop, verifyOnly, ref allowed, "variable substitution out of range");
        if (!IsWellFormed(m, prop, null))
            return Disallow(m, prop, verifyOnly, ref allowed, "substituting into malformed prop");

        // Make sure the substitution would not fail because of a circularity
        if (!verifyOnly && Status(m, prop, v) == BoundVst)
            return Disallow(m, prop, verifyOnly, ref allowed, "substituting bound variable");
        var vut = Terms.VariableUnderlying(t);
        if (vut >= 0)
        {
            var vHasBeenSeen = false;
            if (v == vut) return Disallow(m, prop, verifyOnly, ref allowed, "resubstituting same variable");
            for (var p = prop; p is not null; p = p.Next)
            {
                if (!vHasBeenSeen)
                {
                    for (var i = 0; i < p.Arity; i++)
                        if (Terms.VariableUnderlying(p.Terms[i]) == v)
                            vHasBeenSeen = true;
                }
                if (p.Element == Atoms.QuantifierAtom && p.Terms[0].Variable == vut && vHasBeenSeen)
                    return Disallow(m, prop, verifyOnly, ref allowed, "substituted value may be circular");
            }
        }
        if (verifyOnly) return prop;

        f.LogIf(m.PredicateCalculusWorkingsDA, "Substituting %c = $0 in: $D\n", (int)Terms.PcalcVars[v],
            new PcalcTermBox(t), prop);

        for (var p = prop; p is not null; p = p.Next)
            for (var i = 0; i < p.Arity; i++)
                if (SubstituteVInTerm(ref p.Terms[i], v, t))
                    changed = true;

        if (!IsWellFormed(m, prop, null))
            f.Errors.InternalError("substitution made malformed prop", "services/calculus-module/Chapter 4/Binding and Substitution.w", 328);
        return prop;
    }

    private static PcalcProp? Disallow(CalculusModule m, PcalcProp? prop, bool verifyOnly, ref bool allowed, string msg)
    {
        if (verifyOnly) { allowed = false; return prop; }
        m.Foundation.Errors.InternalError(msg);
        return prop;
    }

    /// <summary>
    /// The kind of variable 0, if a kind atom says so; null otherwise (and the caller must
    /// then assume it is an object).
    /// </summary>
    public static Kind? KindOfVariable0(CalculusModule m, PcalcProp? prop)
    {
        for (var p = prop; p is not null; p = p.Next)
            if (KindPredicates.IsKindAtom(m, p) && p.Terms[0].Variable == 0)
                return KindPredicates.GetKind(m, p);
        return null;
    }

    public static PcalcProp? SubstituteVar0In(CalculusModule m, PcalcProp? prop, ParseNode? spec)
    {
        var allowed = false;
        var bogus = false;
        return SubstituteTerm(m, prop, 0, Terms.NewConstant(spec), false, ref allowed, ref bogus);
    }

    public static Kind? InferKindOfVariable0(CalculusModule m, PcalcProp? prop)
    {
        for (var p = prop; p is not null; p = p.Next)
            if (p.Element == Atoms.PredicateAtom && p.Arity == 1 && p.Terms[0].Variable == 0)
            {
                var up = Atoms.ToUnaryPredicate(p);
                var k = UnaryPredicateFamilies.InferKind(up);
                if (k is not null) return k;
            }
        return null;
    }

    public static PcalcProp? Unbind(CalculusModule m, PcalcProp? prop)
    {
        if (prop is not null && NumberFree(m, prop) == 0 && Atoms.IsExistenceQuantifier(m, prop))
            prop = prop.Next;
        return prop;
    }

    /// <summary>
    /// Counts the terms involving a local variable, setting <paramref name="example"/> to the
    /// first found (core only: <see cref="CalculusModule.LocalVariableSpecs"/> is the core
    /// module's analysis of a specification).
    /// </summary>
    public static int DetectLocals(CalculusModule m, PcalcProp? prop, ref ParseNode? example)
    {
        var localsCount = 0;
        for (var pl = prop; pl is not null; pl = pl.Next)
            for (var i = 0; i < pl.Arity; i++)
                localsCount = DetectLocalInTerm(m, pl.Terms[i], localsCount, ref example);
        return localsCount;
    }

    public static int DetectLocalInTerm(CalculusModule m, in PcalcTerm pt, int localsCount, ref ParseNode? example)
    {
        if (pt.Function is not null)
            localsCount += DetectLocalInTerm(m, pt.Function.FnOf, localsCount, ref example);
        if (pt.Constant is not null)
            localsCount += DetectLocalInSpec(m, pt.Constant, localsCount, ref example);
        return localsCount;
    }

    public static int DetectLocalInSpec(CalculusModule m, ParseNode? spec, int localsCount, ref ParseNode? example)
    {
        if (spec is null) return localsCount;
        var hooks = m.LocalVariableSpecs!;
        if (hooks.IsLocalVariable(spec))
        {
            example ??= spec;
            return ++localsCount;
        }
        if (hooks.IsNonGlobalVariable(spec))
        {
            example ??= spec;
            return ++localsCount;
        }
        var tokens = hooks.PhrasalTokens(spec);
        if (tokens is not null)
            foreach (var param in tokens)
                localsCount += DetectLocalInSpec(m, param, localsCount, ref example);
        for (var p = spec.Down; p is not null; p = p.Next)
            localsCount += DetectLocalInSpec(m, p, localsCount, ref example);
        return localsCount;
    }
}

/// <summary>
/// The core module's analysis of specifications for <see cref="Binding.DetectLocals"/>.
/// </summary>
/// <param name="IsLocalVariable">Whether the storage form is a local variable.</param>
/// <param name="IsNonGlobalVariable">Whether it is a nonlocal variable which is not global.</param>
/// <param name="PhrasalTokens">
/// For a phrasal specification, the tokens of each invocation in its invocation list,
/// in order; null otherwise.
/// </param>
public sealed record LocalVariableSpecHooks(
    Func<ParseNode, bool> IsLocalVariable,
    Func<ParseNode, bool> IsNonGlobalVariable,
    Func<ParseNode, IEnumerable<ParseNode?>?> PhrasalTokens);

public sealed partial class CalculusModule
{
    /// <summary>The core module's analysis of specifications for <see cref="Binding.DetectLocals"/>.</summary>
    public LocalVariableSpecHooks? LocalVariableSpecs { get; set; }
}
