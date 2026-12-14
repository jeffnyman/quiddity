// Ported from Inform 7, calculus module: Chapter 5/Simplifications.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Kinds;
using Quiddity.Syntax;
using KindsApi = Quiddity.Kinds.Kinds;

namespace Quiddity.Calculus;

/// <summary>
/// A simplification: it rewrites the proposition without changing its meaning, keeping it
/// syntactically correct and with the same number of free variables, and sets
/// <c>changed</c> if it changes something.
/// </summary>
public delegate PcalcProp? Simplification(CalculusModule m, PcalcProp? prop, ref bool changed);

/// <summary>Upstream's <c>Simplifications::</c>.</summary>
public static class Simplifications
{
    private const int NotBoundAtAll = 1;
    private const int BoundByExists = 2;
    private const int BoundBySomethingElse = 3;

    /// <summary>
    /// Simplifies the nothing constant (a fudge): in a predicate other than equality, the
    /// noun "nothing" is converted to the determiner. Only <c>inform7</c> detects the
    /// constant (upstream's <c>DETECT_NOTHING_CALCULUS_CALLBACK</c>).
    /// </summary>
    public static PcalcProp? NothingConstant(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        changed = false;
        if (m.DetectNothing is null) return prop;
        PcalcProp? pl, plPrev;
        var plRepeat = false;
        for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
            if (Atoms.IsBinaryPredicate(pl) is not null && !Atoms.IsEqualityPredicate(m, pl))
            {
                var bp = Atoms.ToBinaryPredicate(pl)!;
                for (var i = 0; i < 2; i++)
                {
                    var c = Terms.ConstantUnderlying(pl.Terms[i]);
                    if (m.DetectNothing(c))
                    {
                        // Substitute for the term and quantify with does-not-exist
                        var nv = Binding.FindUnused(m, prop);
                        var newVar = Terms.NewVariable(m, nv);
                        Binding.SubstituteNothingInTerm(m, ref pl.Terms[i], newVar);
                        PcalcProp? position = null; // at the front if nothing is the SP...
                        if (i == 1) position = plPrev; // ...but up close to the predicate if it's the OP
                        // insert four atoms, in reverse order, at this position:
                        prop = Propositions.InsertAtom(m, prop, position, Atoms.New(Atoms.DomainCloseAtom));
                        if (BinaryPredicates.TermKind(m, bp, i) is not null)
                            prop = Propositions.InsertAtom(m, prop, position,
                                KindPredicates.NewAtom(m, BinaryPredicates.TermKind(m, bp, i), newVar));
                        prop = Propositions.InsertAtom(m, prop, position, Atoms.New(Atoms.DomainOpenAtom));
                        prop = Propositions.InsertAtom(m, prop, position,
                            Atoms.QuantifierNew(m, m.Linguistics.NotExistsQuantifier, nv, 0));
                        Traverse.Edited(ref pl, plPrev, prop, ref changed);
                        break;
                    }
                }
            }
        return prop;
    }

    /// <summary>
    /// Uses listed-in predicates (a deduction, core only): a constant "a C listed in T"
    /// becomes a variable <c>v</c> with <c>Exists v: K(v) ^ listed_C(v, T)</c>.
    /// </summary>
    public static PcalcProp? UseListedIn(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        var km = m.Kinds;
        changed = false;
        var hooks = m.TableColumns!;
        PcalcProp? pl, plPrev;
        var plRepeat = false;
        for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
        {
            for (var j = 0; j < pl!.Arity; j++)
            {
                var spec = Terms.ConstantUnderlying(pl.Terms[j]);
                if (spec is null) continue;
                var entry = hooks.TableEntry(spec);
                if (entry is null) continue;
                var (listedIn, k, tab) = entry.Value;
                if (km.KUnderstanding is not null && KindsApi.Eq(k, km.KUnderstanding)) k = km.KSnippet;
                var nv = Binding.FindUnused(m, prop);
                var nvTerm = Terms.NewVariable(m, nv);
                prop = Propositions.InsertAtom(m, prop, plPrev,
                    Atoms.BinaryPredicateNew(listedIn, nvTerm, Terms.NewConstant(tab)));
                var newKind = KindPredicates.NewAtom(m, k, nvTerm);
                newKind.SavedBp = listedIn;
                prop = Propositions.InsertAtom(m, prop, plPrev, newKind);
                prop = Propositions.InsertAtom(m, prop, plPrev,
                    Atoms.QuantifierNew(m, m.Linguistics.ExistsQuantifier, nv, 0));
                Binding.SubstituteTermInTerm(ref pl.Terms[j], nvTerm);
                hooks.AddTableLookup();
                Traverse.Edited(ref pl, plPrev, prop, ref changed);
            }
        }
        return prop;
    }

    /// <summary>Simplifies negated determiners other than "exists" (a deduction).</summary>
    public static PcalcProp? NegatedDeterminersNonex(CalculusModule m, PcalcProp? prop, ref bool changed) =>
        NegatedDeterminers(m, prop, ref changed, false);

    /// <summary>
    /// Simplifies negated determiners (a deduction): <c>NOT&lt; Q v IN&lt; phi IN&gt; : psi NOT&gt;</c>
    /// becomes the same with the negation of <c>Q</c>.
    /// </summary>
    public static PcalcProp? NegatedDeterminers(CalculusModule m, PcalcProp? prop, ref bool changed, bool negateExistenceToo)
    {
        changed = false;
        var found = new PcalcProp?[2];
        PcalcProp? pl, plPrev;
        var plRepeat = false;
        for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
        {
            if (Propositions.Match(pl, found, new AtomPattern(Atoms.NegationOpenAtom), new AtomPattern(Atoms.QuantifierAtom)))
            {
                var quantAtom = found[1];
                if (negateExistenceToo || !Atoms.IsExistenceQuantifier(m, quantAtom))
                {
                    prop = PropUngroupAndNegateDeterminer(m, prop, plPrev, true);
                    Traverse.Edited(ref pl, plPrev, prop, ref changed);
                }
            }
        }
        return prop;
    }

    /// <summary>
    /// Removes the negation brackets after <paramref name="after"/> and negates the
    /// quantifier which follows; if that was "exists", the negated subproposition becomes
    /// its domain if <paramref name="addDomainBrackets"/>.
    /// </summary>
    public static PcalcProp? PropUngroupAndNegateDeterminer(CalculusModule m, PcalcProp? prop, PcalcProp? after,
        bool addDomainBrackets)
    {
        bool fnd;
        PcalcProp? quantAtom;
        if (after is null)
        {
            var found = new PcalcProp?[2];
            fnd = Propositions.Match(prop, found, new AtomPattern(Atoms.NegationOpenAtom), new AtomPattern(Atoms.QuantifierAtom));
            quantAtom = found[1];
        }
        else
        {
            var found = new PcalcProp?[3];
            fnd = Propositions.Match(after, found, new AtomPattern(Propositions.AnyAtomHere),
                new AtomPattern(Atoms.NegationOpenAtom), new AtomPattern(Atoms.QuantifierAtom));
            quantAtom = found[2];
        }
        if (fnd)
        {
            var quant = quantAtom!.Quant;
            var antiquant = Quiddity.Linguistics.Quantifiers.GetNegation(quant!);
            quantAtom.Quant = antiquant;
            prop = Propositions.UngroupAfter(m, prop, after, out var last); // remove negation brackets
            if (quant == m.Linguistics.ExistsQuantifier && addDomainBrackets)
            {
                prop = Propositions.InsertAtom(m, prop, quantAtom, Atoms.New(Atoms.DomainOpenAtom));
                prop = Propositions.InsertAtom(m, prop, last, Atoms.New(Atoms.DomainCloseAtom));
            }
            if (antiquant == m.Linguistics.ExistsQuantifier)
                prop = Propositions.UngroupAfter(m, prop, quantAtom, out _); // remove domain brackets
            m.Foundation.LogIf(m.PredicateCalculusWorkingsDA,
                "Simplifications__prop_ungroup_and_negate_determiner: $D\n", prop);
        }
        else m.Foundation.Errors.InternalError("not a negate-group-determiner", "services/calculus-module/Chapter 5/Simplifications.w", 279);
        return prop;
    }

    /// <summary>
    /// Simplifies negated satisfiability (a deduction): <c>NOT&lt; Exists v : K(v) ^ P NOT&gt;</c>
    /// becomes <c>DoesNotExist v IN&lt; K(v) IN&gt; : P</c>, for P any single predicate other than equality.
    /// </summary>
    public static PcalcProp? NegatedSatisfiable(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        changed = false;
        var found = new PcalcProp?[6];
        if (Propositions.Match(prop, found,
                new AtomPattern(Atoms.NegationOpenAtom),
                new AtomPattern(Atoms.QuantifierAtom),
                new AtomPattern(Atoms.PredicateAtom, m.KindUpFamily),
                new AtomPattern(Atoms.PredicateAtom),
                new AtomPattern(Atoms.NegationCloseAtom),
                new AtomPattern(Propositions.EndPropHere)) &&
            Atoms.IsExistenceQuantifier(m, found[1]) &&
            !Atoms.IsEqualityPredicate(m, found[3]) &&
            found[2]!.Terms[0].Variable == found[1]!.Terms[0].Variable)
        {
            var quantAtom = found[1];
            var kindAtom = found[2];
            prop = PropUngroupAndNegateDeterminer(m, prop, null, false);
            prop = Propositions.InsertAtom(m, prop, quantAtom, Atoms.New(Atoms.DomainOpenAtom));
            prop = Propositions.InsertAtom(m, prop, kindAtom, Atoms.New(Atoms.DomainCloseAtom));
            changed = true;
        }
        return prop;
    }

    /// <summary>
    /// Makes kind requirements explicit (a deduction): <c>R(v, t)</c> becomes
    /// <c>K1(v) ^ R(v, t)</c>, where K1 is the kind of the first term of R; similarly for the second.
    /// </summary>
    public static PcalcProp? MakeKindsOfValueExplicit(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        PcalcProp? pl, plPrev;
        var plRepeat = false;
        for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
            if (Atoms.IsBinaryPredicate(pl) is not null)
            {
                var bp = Atoms.ToBinaryPredicate(pl)!;
                for (var i = 1; i >= 0; i--)
                {
                    var v = pl.Terms[i].Variable;
                    if (v >= 0)
                    {
                        var k = BinaryPredicates.TermKind(m, bp, i);
                        if (k is not null)
                        {
                            var newKind = KindPredicates.NewAtom(m, k, Terms.NewVariable(m, v));
                            newKind.SavedBp = bp;
                            prop = Propositions.InsertAtom(m, prop, plPrev, newKind);
                        }
                        changed = true;
                    }
                }
            }
        return prop;
    }

    /// <summary>
    /// Removes redundant kind predicates (a deduction), and moves the survivors to their
    /// best positions. This is run twice, since each pass reverses the order of kinds.
    /// </summary>
    public static PcalcProp? RedundantKinds(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        var c1 = false;
        var c2 = false;
        prop = SimpRedundantKindsDash(m, prop, prop, 1, ref c1);
        prop = SimpRedundantKindsDash(m, prop, prop, 1, ref c2);
        changed = c1 || c2;
        return prop;
    }

    /// <summary>
    /// Works on the subexpression starting at <paramref name="startGroup"/>, with bracket
    /// level <paramref name="startLevel"/> there: 1 for the main proposition, 0 for a
    /// bracketed subexpression.
    /// </summary>
    public static PcalcProp? SimpRedundantKindsDash(CalculusModule m, PcalcProp? prop, PcalcProp? startGroup,
        int startLevel, ref bool changed)
    {
        var optimalKindPlacingsDomain = new PcalcProp?[26];
        var optimalKindPlacingsStatement = new PcalcProp?[26];

        // Recursively simplify all subexpressions first
        {
            PcalcProp? pl, plPrev;
            var plRepeat = false;
            var blevel = startLevel;
            for (pl = startGroup, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
            {
                if (Atoms.IsOpener(pl.Element))
                {
                    blevel++;
                    if (blevel == 2)
                        prop = SimpRedundantKindsDash(m, prop, pl, 0, ref changed);
                }
                if (Atoms.IsCloser(pl.Element)) blevel--;
                if (blevel == 0) break;
            }
        }

        // Find optimal positions for kind predicates
        {
            PcalcProp? pl, plPrev;
            var plRepeat = false;
            var bvsp = 0;
            var boundVarsStack = new int[26];
            var blevel = startLevel;

            for (var j = 0; j < 26; j++)
            {
                optimalKindPlacingsDomain[j] = startLevel == 1 ? null : startGroup;
                optimalKindPlacingsStatement[j] = optimalKindPlacingsDomain[j];
            }

            var found = new PcalcProp?[2];
            for (pl = startGroup, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
            {
                if (Atoms.IsOpener(pl.Element)) blevel++;
                if (Atoms.IsCloser(pl.Element)) blevel--;
                if (blevel == 0) break;
                if (Propositions.Match(pl, found, new AtomPattern(Atoms.QuantifierAtom), new AtomPattern(Atoms.DomainOpenAtom)))
                {
                    var dom = found[1];
                    if (Atoms.IsExistenceQuantifier(m, pl) || Atoms.IsNonexistenceQuantifier(m, pl))
                        boundVarsStack[bvsp++] = -1;
                    else
                        boundVarsStack[bvsp++] = pl.Terms[0].Variable;
                    optimalKindPlacingsDomain[pl.Terms[0].Variable] = dom;
                    optimalKindPlacingsStatement[pl.Terms[0].Variable] = dom;
                }
                else if (Atoms.IsExistenceQuantifier(m, pl))
                {
                    optimalKindPlacingsDomain[pl.Terms[0].Variable] = pl;
                    optimalKindPlacingsStatement[pl.Terms[0].Variable] = pl;
                }
                if (pl.Element == Atoms.DomainCloseAtom)
                {
                    var v = boundVarsStack[--bvsp];
                    if (v >= 0) optimalKindPlacingsStatement[v] = pl;
                }
            }
        }

        // Strike out redundant kind predicates applied to variables
        {
            PcalcProp? pl, plPrev;
            var plRepeat = false;
            var domainPassed = new bool[26];
            var blevel = startLevel;

            for (pl = startGroup, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
            {
                for (var j = 0; j < 26; j++)
                    if (pl == optimalKindPlacingsStatement[j])
                        domainPassed[j] = true;
                if (Atoms.IsOpener(pl.Element)) blevel++;
                if (Atoms.IsCloser(pl.Element)) blevel--;
                if (blevel == 1)
                {
                    if (KindPredicates.IsKindAtom(m, pl))
                    {
                        var earlyKind = KindPredicates.GetKind(m, pl);
                        var v = pl.Terms[0].Variable;
                        if (v >= 0 && earlyKind is not null)
                        {
                            // Strike out any subsequent but weaker kind predicate on the same variable
                            {
                                PcalcProp? gpl, gplPrev;
                                var gplRepeat = false;
                                var glevel = 1;
                                for (gpl = pl, gplPrev = null; gpl is not null; Traverse.Advance(ref gpl, ref gplPrev, ref gplRepeat))
                                {
                                    if (Atoms.IsOpener(gpl.Element)) glevel++;
                                    if (gpl.Element == Atoms.DomainCloseAtom)
                                    {
                                        if (glevel > 1) glevel--;
                                    }
                                    else if (Atoms.IsCloser(gpl.Element)) glevel--;
                                    if (glevel == 0) break;
                                    if (gpl != pl && KindPredicates.IsKindAtom(m, gpl) && v == gpl.Terms[0].Variable)
                                    {
                                        // gpl now points to a different kind atom on the same variable
                                        var laterKind = KindPredicates.GetKind(m, gpl);
                                        if (laterKind is not null && KindsApi.ConformsTo(m.Kinds, earlyKind, laterKind))
                                        {
                                            prop = Propositions.DeleteAtom(m, prop, gplPrev);
                                            Traverse.EditedRepeatingCurrent(ref gpl, gplPrev, prop, ref changed, ref gplRepeat);
                                        }
                                    }
                                }
                            }
                            // Move this predicate backwards to its optimal position
                            {
                                var bestPlace = optimalKindPlacingsDomain[v];
                                if (domainPassed[v]) bestPlace = optimalKindPlacingsStatement[v];
                                if (plPrev != bestPlace)
                                {
                                    var state = KindPredicates.IsUnarticledAtom(m, plPrev);
                                    prop = Propositions.DeleteAtom(m, prop, plPrev); // that is, delete the current K(v)
                                    var newK = KindPredicates.NewAtom(m, earlyKind, Terms.NewVariable(m, v));
                                    KindPredicates.SetUnarticled(m, newK, state);
                                    prop = Propositions.InsertAtom(m, prop, bestPlace, newK); // insert a new one
                                    Traverse.EditedRepeatingCurrent(ref pl, plPrev, prop, ref changed, ref plRepeat);
                                }
                            }
                        }
                    }
                }
                if (blevel == 0) break;
            }
        }

        // Strike out tautological kind predicates applied to constants
        {
            PcalcProp? pl, plPrev;
            var plRepeat = false;
            var blevel = startLevel;
            for (pl = startGroup, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
            {
                if (Atoms.IsOpener(pl.Element)) blevel++;
                if (Atoms.IsCloser(pl.Element)) blevel--;
                if (blevel == 1)
                {
                    if (KindPredicates.IsKindAtom(m, pl))
                    {
                        var earlyKind = KindPredicates.GetKind(m, pl);
                        var spec = pl.Terms[0].Constant;
                        var k = m.RvalueToKind!(spec);
                        if (k is not null && !KindsBehaviour.IsSubkindOfObject(m.Kinds, earlyKind) &&
                            KindsApi.ConformsTo(m.Kinds, earlyKind, k))
                        {
                            prop = Propositions.DeleteAtom(m, prop, plPrev);
                            Traverse.EditedRepeatingCurrent(ref pl, plPrev, prop, ref changed, ref plRepeat);
                        }
                    }
                }
            }
        }

        return prop;
    }

    /// <summary>
    /// Turns binary predicates the right way round (a deduction): <c>B(t1, t2)</c>, where B is
    /// the wrong way round, becomes <c>R(t2, t1)</c> with R its reversal.
    /// </summary>
    public static PcalcProp? TurnRightWayRound(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        changed = false;
        PcalcProp? pl, plPrev;
        var plRepeat = false;
        for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
        {
            var bp = Atoms.IsBinaryPredicate(pl);
            if (bp is not null && BinaryPredicates.IsTheWrongWayRound(bp))
            {
                (pl.Terms[0], pl.Terms[1]) = (pl.Terms[1], pl.Terms[0]);
                pl.Predicate = BinaryPredicates.GetReversal(m, bp);
                Traverse.Edited(ref pl, plPrev, prop, ref changed);
            }
        }
        return prop;
    }

    /// <summary>
    /// Simplifies region containment (a fudge, with the if module only): "in" a region is
    /// regional containment, and "in" a dialogue beat is dialogue containment.
    /// </summary>
    public static PcalcProp? RegionContainment(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        changed = false;
        if (!m.IfModulePresent) return prop;
        var w = m.CurrentWorldModel();
        var km = m.Kinds;
        PcalcProp? pl, plPrev;
        var plRepeat = false;
        for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
        {
            var bp = Atoms.IsBinaryPredicate(pl);
            if (bp == w.RContainment)
            {
                for (var j = 0; j < 2; j++)
                {
                    bool regionality = false, backdropping = false;
                    bool beaten = false, lined = false;
                    if (pl!.Terms[j].Constant is not null)
                    {
                        var kr = m.ValueToKind!(pl.Terms[j].Constant);
                        if (KindsBehaviour.IsObjectOfKind(km, kr, w.KRegion)) regionality = true;
                        if (w.KDialogueBeat is not null && KindsApi.Eq(kr, w.KDialogueBeat)) beaten = true;
                    }
                    if (pl.Terms[1 - j].Constant is not null)
                    {
                        var kb = m.ValueToKind!(pl.Terms[1 - j].Constant);
                        if (KindsBehaviour.IsObjectOfKind(km, kb, w.KBackdrop)) backdropping = true;
                        if (w.KDialogueBeat is not null && KindsApi.Eq(kb, w.KDialogueLine)) lined = true;
                        if (w.KDialogueChoice is not null && KindsApi.Eq(kb, w.KDialogueChoice)) lined = true;
                    }
                    if (regionality && !backdropping)
                    {
                        pl.Predicate = w.RRegionalContainment;
                        Traverse.Edited(ref pl, plPrev, prop, ref changed);
                    }
                    if (beaten || lined)
                    {
                        pl!.Predicate = w.RDialogueContainment;
                        Traverse.Edited(ref pl, plPrev, prop, ref changed);
                    }
                }
            }
        }
        return prop;
    }

    /// <summary>
    /// Reduces binary predicates (a deduction): <c>B(t1, t2)</c>, where B has a function
    /// <c>f_B</c> of one term giving the other, becomes <c>is(f_B(t1), t2)</c> or <c>is(t1, g_B(t2))</c>.
    /// </summary>
    public static PcalcProp? ReducePredicates(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        changed = false;
        PcalcProp? pl, plPrev;
        var plRepeat = false;
        for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
        {
            var bp = Atoms.IsBinaryPredicate(pl);
            if (bp is not null)
                for (var j = 0; j < 2; j++)
                    if (BinaryPredicates.GetTermAsFnOfOther(bp, j) is not null)
                    {
                        pl!.Terms[1 - j] = Terms.NewFunction(m, bp, pl.Terms[1 - j], 1 - j);
                        pl.Predicate = m.REquality;
                        Traverse.Edited(ref pl, plPrev, prop, ref changed);
                    }
        }
        return prop;
    }

    /// <summary>
    /// Eliminates determined variables (a deduction): where <c>is(v, t)</c> gives the value
    /// of a variable bound by "exists" at the same level, and it is safe to substitute,
    /// the variable is eliminated.
    /// </summary>
    public static PcalcProp? EliminateRedundantVariables(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        var f = m.Foundation;
        var bindingStatus = new int[26];
        var bindingLevel = new int[26];
        var bindingSequence = new int[26];
        var positionOfBinding = new PcalcProp?[26];

        changed = false;

    EliminateVariables:
        {
            // Find out where and how variables are bound
            var c = 0;
            var lvl = 0;
            for (var j = 0; j < 26; j++)
            {
                bindingStatus[j] = NotBoundAtAll;
                bindingLevel[j] = 0;
                bindingSequence[j] = 0;
                positionOfBinding[j] = null;
            }
            PcalcProp? q, qPrev;
            var qRepeat = false;
            for (q = prop, qPrev = null; q is not null; Traverse.Advance(ref q, ref qPrev, ref qRepeat))
            {
                if (Atoms.IsOpener(q.Element)) lvl++;
                if (Atoms.IsCloser(q.Element)) lvl--;
                if (Atoms.IsQuantifier(q))
                {
                    var v = q.Terms[0].Variable;
                    if (Atoms.IsExistenceQuantifier(m, q)) bindingStatus[v] = BoundByExists;
                    else bindingStatus[v] = BoundBySomethingElse;
                    bindingLevel[v] = lvl;
                    bindingSequence[v] = c;
                    positionOfBinding[v] = qPrev;
                }
                c++;
            }
        }
        {
            var level = 0;
            PcalcProp? pl, plPrev;
            var plRepeat = false;
            for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
            {
                if (Atoms.IsOpener(pl.Element)) level++;
                if (Atoms.IsCloser(pl.Element)) level--;
                if (Atoms.IsEqualityPredicate(m, pl))
                {
                    for (var j = 1; j >= 0; j--)
                    {
                        var varToSub = pl.Terms[j].Variable;
                        var varInOtherTerm = Terms.VariableUnderlying(pl.Terms[1 - j]);
                        bool varIsRedundant = false, valueCanBeSubbed = false;
                        // Decide if the variable is redundant, and if its value can safely be subbed
                        if (varToSub >= 0)
                        {
                            if (bindingStatus[varToSub] == BoundByExists && bindingLevel[varToSub] == level)
                                varIsRedundant = true;
                            if (varInOtherTerm < 0 ||
                                bindingStatus[varInOtherTerm] == NotBoundAtAll ||
                                bindingSequence[varInOtherTerm] < bindingSequence[varToSub])
                                valueCanBeSubbed = true;
                        }
                        if (varIsRedundant && valueCanBeSubbed)
                        {
                            var permitted = false;
                            Binding.SubstituteTerm(m, prop, varToSub, pl.Terms[1 - j], true, ref permitted, ref changed);
                            if (permitted)
                            {
                                f.LogIf(m.PredicateCalculusWorkingsDA, "Substituting %c <-- $0\n",
                                    (int)Terms.PcalcVars[varToSub], new PcalcTermBox(pl.Terms[1 - j]));
                                // first delete the is(v, t) predicate
                                prop = Propositions.DeleteAtom(m, prop, plPrev);
                                // then unbind the variable, by deleting its exists v quantifier
                                prop = Propositions.DeleteAtom(m, prop, positionOfBinding[varToSub]);
                                f.LogIf(m.PredicateCalculusWorkingsDA, "After deletion: $D\n", prop);
                                bindingStatus[varToSub] = NotBoundAtAll;
                                // then substitute for all other occurrences of v
                                var unused = false;
                                prop = Binding.SubstituteTerm(m, prop, varToSub, pl.Terms[1 - j], false, ref unused, ref changed);
                                changed = true;
                                // since the proposition is now shorter by 2 atoms, this loop terminates
                                goto EliminateVariables;
                            }
                        }
                    }
                }
            }
        }
        Binding.Renumber(m, prop, (PcalcTermBox?)null); // for the sake of tidiness
        return prop;
    }

    /// <summary>
    /// Simplifies non-relation (a deduction, in <c>inform7</c> only): <c>NOT&lt; K(f_B(t)) NOT&gt;</c>
    /// becomes <c>is(f_B(t), nothing)</c>.
    /// </summary>
    public static PcalcProp? NotRelatedToSomething(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        changed = false;
        if (m.ProduceNothingValue is null) return prop;
        var found = new PcalcProp?[3];
        PcalcProp? pl, plPrev;
        var plRepeat = false;
        for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
        {
            if (Propositions.Match(pl, found,
                    new AtomPattern(Atoms.NegationOpenAtom),
                    new AtomPattern(Atoms.PredicateAtom, m.KindUpFamily),
                    new AtomPattern(Atoms.NegationCloseAtom)))
            {
                var kindAtom = found[1]!;
                var k = KindPredicates.GetKind(m, kindAtom);
                if (KindsBehaviour.IsSubkindOfObject(m.Kinds, k))
                {
                    BinaryPredicate? bp = null;
                    var kindTerm = kindAtom.Terms[0];
                    if (kindTerm.Function is not null) bp = kindTerm.Function.Bp;
                    if (bp is not null && KindsApi.Eq(k, BinaryPredicates.TermKind(m, bp, 1)))
                    {
                        // remove negation grouping
                        prop = Propositions.UngroupAfter(m, prop, plPrev, out _);
                        prop = Propositions.DeleteAtom(m, prop, plPrev); // remove kind=K
                        // now insert equality predicate:
                        prop = Propositions.InsertAtom(m, prop, plPrev,
                            Atoms.BinaryPredicateNew(m.REquality, kindTerm, Terms.NewConstant(m.ProduceNothingValue())));
                        Traverse.Edited(ref pl, plPrev, prop, ref changed);
                    }
                }
            }
        }
        return prop;
    }

    /// <summary>
    /// Converts gerunds to nouns (a deduction, with the if module): an action pattern used
    /// as a term becomes the stored action it names.
    /// </summary>
    public static PcalcProp? ConvertGerunds(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        changed = false;
        var gerund = m.GerundFromTestValue;
        if (gerund is null) return prop;
        for (var pl = prop; pl is not null; pl = pl.Next)
            if (pl.Element == Atoms.PredicateAtom && pl.Arity == 2)
                for (var i = 0; i < 2; i++)
                {
                    var g = gerund(pl.Terms[i].Constant);
                    if (g is not null) pl.Terms[i].Constant = g;
                }
        return prop;
    }

    /// <summary>
    /// Eliminates "to have" meaning property ownership (a fudge, core only): in
    /// <c>is(B, f_H(P))</c>, where P is a property, other references to P become "the P of B".
    /// </summary>
    public static PcalcProp? EliminateToHave(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        changed = false;
        var hooks = m.PropertyConstants!;
        PcalcProp? pl, plPrev;
        var plRepeat = false;
        for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
        {
            if (Atoms.IsEqualityPredicate(m, pl))
            {
                for (var i = 0; i < 2; i++)
                    if (pl!.Terms[i].Function is not null &&
                        pl.Terms[i].Function!.Bp == m.AHasBPredicate &&
                        pl.Terms[i].Function!.FnOf.Constant is not null &&
                        pl.Terms[1 - i].Constant is not null)
                    {
                        var spec = pl.Terms[i].Function!.FnOf.Constant!;
                        var prn = hooks.PropertyOf(spec);
                        if (prn is not null)
                        {
                            // Found an indication of who owns a property
                            var poSpec = hooks.NewPropertyValue(spec, pl.Terms[1 - i].Constant!, prn);
                            prop = PropSubstitutePropCons(m, prop, prn, poSpec, out var noSubstitutionsMade, pl);
                            if (noSubstitutionsMade > 0)
                            {
                                prop = Propositions.DeleteAtom(m, prop, plPrev);
                                Traverse.EditedRepeatingCurrent(ref pl, plPrev, prop, ref changed, ref plRepeat);
                            }
                        }
                    }
            }
        }
        return prop;
    }

    /// <summary>
    /// Substitutes "the P of C" for every occurrence of the property P, except in the atom
    /// <paramref name="notThis"/>, counting the changes (core only).
    /// </summary>
    public static PcalcProp? PropSubstitutePropCons(CalculusModule m, PcalcProp? prop, object prn, ParseNode poSpec,
        out int count, PcalcProp? notThis)
    {
        var hooks = m.PropertyConstants!;
        var c = 0;
        for (var pl = prop; pl is not null; pl = pl.Next)
            if (pl != notThis)
                for (var j = 0; j < pl.Arity; j++)
                    SubstitutePropertyInTerm(hooks, ref pl.Terms[j], prn, poSpec, ref c);
        count = c;
        return prop;
    }

    private static void SubstitutePropertyInTerm(PropertyConstantHooks hooks, ref PcalcTerm pt, object prn,
        ParseNode poSpec, ref int c)
    {
        if (pt.Function is not null)
        {
            SubstitutePropertyInTerm(hooks, ref pt.Function.FnOf, prn, poSpec, ref c);
            return;
        }
        if (pt.Constant is null) return;
        var tprn = hooks.PropertyOf(pt.Constant);
        if (tprn is not null && tprn == prn)
        {
            pt.Constant = poSpec;
            c++;
        }
    }

    /// <summary>
    /// Turns all rooms to everywhere (a fudge). Upstream returns before doing anything, so
    /// this never changes the proposition.
    /// </summary>
    public static PcalcProp? IsAllRooms(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        changed = false;
        return prop;
    }

    /// <summary>
    /// Everywhere and nowhere (a fudge, with the if module only): quantifying over every
    /// room, or no room, as the location of something becomes "everywhere" or "nowhere".
    /// </summary>
    public static PcalcProp? EverywhereAndNowhere(CalculusModule m, PcalcProp? prop, ref bool changed)
    {
        changed = false;
        if (!m.IfModulePresent) return prop;
        var w = m.CurrentWorldModel();
        var found = new PcalcProp?[6];
        PcalcProp? pl, plPrev;
        var plRepeat = false;
        for (pl = prop, plPrev = null; pl is not null; Traverse.Advance(ref pl, ref plPrev, ref plRepeat))
        {
            if (Propositions.Match(pl, found,
                    new AtomPattern(Atoms.QuantifierAtom),
                    new AtomPattern(Atoms.DomainOpenAtom),
                    new AtomPattern(Atoms.PredicateAtom, m.KindUpFamily),
                    new AtomPattern(Atoms.DomainCloseAtom),
                    new AtomPattern(Atoms.PredicateAtom),
                    new AtomPattern(Propositions.EndPropHere)) &&
                (Atoms.IsForallQuantifier(m, found[0]) || Atoms.IsNotallQuantifier(m, found[0]) ||
                    Atoms.IsNonexistenceQuantifier(m, found[0])) &&
                KindsApi.Eq(KindPredicates.GetKind(m, found[2]), w.KRoom) &&
                found[4]!.Arity == 2)
            {
                var qAtom = found[0]!;
                var kAtom = found[2]!;
                var bpAtom = found[4]!;
                var bp = Atoms.ToBinaryPredicate(bpAtom);
                if ((!Atoms.IsNonexistenceQuantifier(m, qAtom) && bp == w.RContainment) || bp == w.RRoomContainment)
                {
                    var v = kAtom.Terms[0].Variable;
                    for (var j = 0; j < 2; j++)
                    {
                        if (bpAtom.Terms[1 - j].Variable == v && v >= 0)
                        {
                            prop = Propositions.DeleteAtom(m, prop, plPrev); // remove QUANTIFIER_ATOM
                            prop = Propositions.DeleteAtom(m, prop, plPrev); // remove DOMAIN_OPEN_ATOM
                            prop = Propositions.DeleteAtom(m, prop, plPrev); // remove kind=K
                            prop = Propositions.DeleteAtom(m, prop, plPrev); // remove DOMAIN_CLOSE_ATOM
                            prop = Propositions.DeleteAtom(m, prop, plPrev); // remove PREDICATE_ATOM
                            if (Atoms.IsNotallQuantifier(m, qAtom))
                                prop = Propositions.InsertAtom(m, prop, plPrev, Atoms.New(Atoms.NegationCloseAtom));
                            var newAtom = Atoms.IsNonexistenceQuantifier(m, qAtom)
                                ? w.NowhereUp(bpAtom.Terms[j])
                                : w.EverywhereUp(bpAtom.Terms[j]);
                            prop = Propositions.InsertAtom(m, prop, plPrev, newAtom);
                            if (Atoms.IsNotallQuantifier(m, qAtom))
                                prop = Propositions.InsertAtom(m, prop, plPrev, Atoms.New(Atoms.NegationOpenAtom));
                            Traverse.Edited(ref pl, plPrev, prop, ref changed);
                            break;
                        }
                    }
                }
            }
        }
        return prop;
    }
}

/// <summary>
/// The core module's table columns, for <see cref="Simplifications.UseListedIn"/>.
/// </summary>
/// <param name="TableEntry">
/// For a table-entry specification with two children (column and table), the column's
/// listed-in predicate, the kind of its entries, and the table; null for any other specification.
/// </param>
/// <param name="AddTableLookup">Upstream's <c>LocalVariables::add_table_lookup</c>.</param>
public sealed record TableColumnHooks(
    Func<ParseNode, (BinaryPredicate ListedIn, Kind? K, ParseNode Table)?> TableEntry,
    Action AddTableLookup);

/// <summary>
/// The core module's property constants, for <see cref="Simplifications.EliminateToHave"/>.
/// </summary>
/// <param name="PropertyOf">The property, if the specification is a constant property; otherwise null.</param>
/// <param name="NewPropertyValue">
/// "The P of C": upstream's <c>Lvalues::new_PROPERTY_VALUE</c>, with the text of the
/// property's name.
/// </param>
public sealed record PropertyConstantHooks(
    Func<ParseNode, object?> PropertyOf,
    Func<ParseNode, ParseNode, object, ParseNode> NewPropertyValue);

/// <summary>
/// The if module's relations, kinds and predicates which the calculus module uses with
/// <c>IF_MODULE</c>.
/// </summary>
public sealed class WorldModelHooks
{
    public BinaryPredicate? RContainment { get; init; }
    public BinaryPredicate? RRegionalContainment { get; init; }
    public BinaryPredicate? RDialogueContainment { get; init; }
    public BinaryPredicate? RRoomContainment { get; init; }
    public Kind? KRoom { get; init; }
    public Kind? KRegion { get; init; }
    public Kind? KBackdrop { get; init; }
    public Kind? KDialogueBeat { get; init; }
    public Kind? KDialogueLine { get; init; }
    public Kind? KDialogueChoice { get; init; }

    /// <summary>Upstream's <c>WherePredicates::everywhere_up</c>.</summary>
    public Func<PcalcTerm, PcalcProp> EverywhereUp { get; init; } = null!;

    /// <summary>Upstream's <c>WherePredicates::nowhere_up</c>.</summary>
    public Func<PcalcTerm, PcalcProp> NowhereUp { get; init; } = null!;
}

public sealed partial class CalculusModule
{
    /// <summary>The core module's table columns, for <see cref="Simplifications.UseListedIn"/>.</summary>
    public TableColumnHooks? TableColumns { get; set; }

    /// <summary>The core module's property constants, for <see cref="Simplifications.EliminateToHave"/>.</summary>
    public PropertyConstantHooks? PropertyConstants { get; set; }

    /// <summary>
    /// The if module's <c>AConditions::is_action_TEST_VALUE</c> and <c>gerund_from_TEST_VALUE</c>:
    /// the gerund for an action test value, or null for any other constant.
    /// </summary>
    public Func<ParseNode?, ParseNode?>? GerundFromTestValue { get; set; }

    /// <summary>The if module's relations, kinds and predicates (set with <see cref="IfModulePresent"/>).</summary>
    public WorldModelHooks? WorldModel { get; set; }

    /// <summary>
    /// Makes the if module's relations, kinds and predicates as they are now: upstream reads
    /// them from globals which are set as the source text is read. When set, this is used in
    /// preference to <see cref="WorldModel"/>.
    /// </summary>
    public Func<WorldModelHooks>? WorldModelProvider { get; set; }

    /// <summary>The if module's relations, kinds and predicates at this moment.</summary>
    public WorldModelHooks CurrentWorldModel() => WorldModelProvider?.Invoke() ?? WorldModel!;
}
