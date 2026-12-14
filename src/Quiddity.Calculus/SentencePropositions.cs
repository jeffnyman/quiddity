// Ported from Inform 7, calculus module: Chapter 5/Sentence Conversions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Kinds;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;
using KindsApi = Quiddity.Kinds.Kinds;

namespace Quiddity.Calculus;

/// <summary>
/// Turning parse trees of English sentences into logical propositions (upstream's
/// <c>SentencePropositions::</c>).
/// </summary>
public static class SentencePropositions
{
    /// <summary>
    /// Converts an S-subtree: the subject phrase <paramref name="a"/> (null for a "there
    /// is/are" sentence) and the verb phrase <paramref name="b"/> beneath which is the object
    /// phrase. With <paramref name="svNotSn"/>, a whole sentence, giving a proposition with
    /// no free variables; otherwise a relative phrase, with free variable <c>x</c>. The
    /// subject term is copied to <paramref name="subjectOfSentence"/> if it is given.
    /// </summary>
    public static PcalcProp? SSubtree(CalculusModule m, bool svNotSn, Wording w, ParseNode? a, ParseNode? b,
        PcalcTermBox? subjectOfSentence, bool verbPhraseNegated)
    {
        var f = m.Foundation;
        var subjectPhraseTerm = Terms.NewConstant(null);
        var objectPhraseTerm = Terms.NewConstant(null);
        PcalcProp? sentenceProp;

        // Check the tree position makes sense, and tell the debugging log
        if (a is not null) SetPosition(m, a);
        if (m.ConvLogDepth == 0) f.LogIf(m.PredicateCalculusDA, "-----------\n");
        m.ConvLogDepth++;
        f.LogIf(m.PredicateCalculusDA, "[%d] Starting fs on: <%W>\n", m.ConvLogDepth, w);

        if (a is null)
        {
            // Handle a THERE subtree, used for "there is/are NP"
            if (!svNotSn) f.Errors.InternalError("THERE subtree misplaced", "services/calculus-module/Chapter 5/Sentence Conversions.w", 105);
            var spec = b!.Down;
            sentenceProp = FromSpec(m, spec);
            sentenceProp = Binding.BindExistential(m, sentenceProp, (PcalcTermBox?)null);
        }
        else
        {
            // Find meaning of the VP as a relation and a parity
            var subjectPhraseSubtree = a;
            var verbPhraseSubtree = b;
            if (verbPhraseSubtree is null) Error(m, "VP subtree null");
            if (verbPhraseSubtree!.Down is null) Error(m, "VP subtree broken");
            var objectPhraseSubtree = verbPhraseSubtree.Down;

            var annot = m.Linguistics.Annot;
            var vu = annot.Verb.Get(verbPhraseSubtree);
            if (vu is null) Error(m, "verb null");
            if (!svNotSn && VerbUsages.GetTenseUsed(vu!) != Lcon.IsTense)
            {
                // Disallow the past tenses in relative clauses
                if (m.CoreModulePresent) m.ThrowPastProblem?.Invoke();
            }

            var prep = annot.Preposition.Get(verbPhraseSubtree);
            var secondPrep = annot.SecondPreposition.Get(verbPhraseSubtree);

            var verbPhraseRelation = (BinaryPredicate?)VerbUsages.GetRegularMeaning(m.Linguistics, vu, prep, secondPrep);

            // Find meanings of the SP and OP as propositions and terms
            var subjectK = BinaryPredicates.TermKind(m, verbPhraseRelation, 0);
            if (KindsBehaviour.IsSubkindOfObject(m.Kinds, subjectK)) subjectK = null;
            var subjectPhraseProp = NpSubtree(m, ref subjectPhraseTerm, subjectPhraseSubtree, subjectK);

            var objectK = BinaryPredicates.TermKind(m, verbPhraseRelation, 1);
            if (KindsBehaviour.IsSubkindOfObject(m.Kinds, objectK)) objectK = null;
            var objectPhraseProp = NpSubtree(m, ref objectPhraseTerm, objectPhraseSubtree, objectK);

            f.LogIf(m.PredicateCalculusDA, "[%d] subject NP: $0 such that: $D\n",
                m.ConvLogDepth, new PcalcTermBox(subjectPhraseTerm), subjectPhraseProp);
            f.LogIf(m.PredicateCalculusDA, "[%d] object NP: $0 such that: $D\n",
                m.ConvLogDepth, new PcalcTermBox(objectPhraseTerm), objectPhraseProp);

            // Bind up any free variable in the OP and sometimes the SP, too
            if (svNotSn)
                subjectPhraseProp = Binding.BindExistential(m, subjectPhraseProp, ref subjectPhraseTerm);
            objectPhraseProp = Binding.BindExistential(m, objectPhraseProp, ref objectPhraseTerm);

            // Combine the SP, VP and OP meanings into a single proposition for the sentence
            var useCase2 = false;
            if (!svNotSn)
                subjectPhraseProp = Propositions.RemoveFinalCloseDomain(m, subjectPhraseProp, out useCase2);

            // Deal with the English irregularity concerning -where words
            if (m.IfModulePresent)
            {
                var w2 = m.CurrentWorldModel();
                var kAtom = Propositions.CompositedKind(m, objectPhraseProp);
                if (kAtom is not null && KindsApi.Eq(KindPredicates.GetKind(m, kAtom), w2.KRoom) &&
                    verbPhraseRelation == m.REquality && w2.RRoomContainment is not null)
                {
                    KindPredicates.SetComposited(m, kAtom, false);
                    verbPhraseRelation = BinaryPredicates.GetReversal(m, w2.RRoomContainment);
                    f.LogIf(m.PredicateCalculusDA, "[%d] Decompositing object: $D\n", m.ConvLogDepth, objectPhraseProp);
                }
            }

            f.LogIf(m.PredicateCalculusDA, "[%d] Before renumbering of OP: t = $0, phi = $D\n",
                m.ConvLogDepth, new PcalcTermBox(objectPhraseTerm), objectPhraseProp);
            objectPhraseTerm.Variable =
                Binding.RenumberBound(m, objectPhraseProp, subjectPhraseProp, objectPhraseTerm.Variable);
            if (objectPhraseTerm.Variable >= 26) f.Errors.InternalError("bad OP renumbering", "services/calculus-module/Chapter 5/Sentence Conversions.w", 353);
            f.LogIf(m.PredicateCalculusDA, "[%d] After renumbering of OP: t = $0, phi = $D\n",
                m.ConvLogDepth, new PcalcTermBox(objectPhraseTerm), objectPhraseProp);

            sentenceProp = subjectPhraseProp;
            if (verbPhraseNegated)
                sentenceProp = Propositions.Concatenate(m, sentenceProp, Atoms.New(Atoms.NegationOpenAtom));
            sentenceProp = Propositions.Concatenate(m, sentenceProp, objectPhraseProp);
            sentenceProp = Propositions.Concatenate(m, sentenceProp,
                Atoms.BinaryPredicateNew(verbPhraseRelation, subjectPhraseTerm, objectPhraseTerm));
            if (verbPhraseNegated)
                sentenceProp = Propositions.Concatenate(m, sentenceProp, Atoms.New(Atoms.NegationCloseAtom));

            if (useCase2)
                sentenceProp = Propositions.Concatenate(m, sentenceProp, Atoms.New(Atoms.DomainCloseAtom));

            f.LogIf(m.PredicateCalculusDA, "[%d] Initial meaning: $D\n", m.ConvLogDepth, sentenceProp);
        }

        // Simplify the resultant proposition
        if (!Binding.IsWellFormed(m, sentenceProp, null))
        {
            f.Log("Failed before simplification: $D", sentenceProp);
            f.Errors.InternalError("tried to simplify proposition which is not well-formed", "services/calculus-module/Chapter 5/Sentence Conversions.w", 438);
        }

        ApplySimp(m, ref sentenceProp, Simplifications.NothingConstant, "Simplifications__nothing_constant");
        if (m.CoreModulePresent)
            ApplySimp(m, ref sentenceProp, Simplifications.UseListedIn, "Simplifications__use_listed_in");
        ApplySimp(m, ref sentenceProp, Simplifications.NegatedDeterminersNonex, "Simplifications__negated_determiners_nonex");
        ApplySimp(m, ref sentenceProp, Simplifications.NegatedSatisfiable, "Simplifications__negated_satisfiable");
        ApplySimp(m, ref sentenceProp, Simplifications.MakeKindsOfValueExplicit, "Simplifications__make_kinds_of_value_explicit");
        ApplySimp(m, ref sentenceProp, Simplifications.RedundantKinds, "Simplifications__redundant_kinds");

        ApplySimp(m, ref sentenceProp, Simplifications.TurnRightWayRound, "Simplifications__turn_right_way_round");
        ApplySimp(m, ref sentenceProp, Simplifications.RegionContainment, "Simplifications__region_containment");
        ApplySimp(m, ref sentenceProp, Simplifications.EverywhereAndNowhere, "Simplifications__everywhere_and_nowhere");
        ApplySimp(m, ref sentenceProp, Simplifications.ReducePredicates, "Simplifications__reduce_predicates");
        ApplySimp(m, ref sentenceProp, Simplifications.EliminateRedundantVariables, "Simplifications__eliminate_redundant_variables");
        ApplySimp(m, ref sentenceProp, Simplifications.NotRelatedToSomething, "Simplifications__not_related_to_something");
        if (m.CoreModulePresent)
        {
            ApplySimp(m, ref sentenceProp, Simplifications.ConvertGerunds, "Simplifications__convert_gerunds");
            ApplySimp(m, ref sentenceProp, Simplifications.EliminateToHave, "Simplifications__eliminate_to_have");
        }
        ApplySimp(m, ref sentenceProp, Simplifications.IsAllRooms, "Simplifications__is_all_rooms");
        ApplySimp(m, ref sentenceProp, Simplifications.RedundantKinds, "Simplifications__redundant_kinds");

        Binding.Renumber(m, sentenceProp, (PcalcTermBox?)null); // just for the sake of tidiness

        // Tell the debugging log what the outcome of the sentence was
        f.LogIf(m.PredicateCalculusDA, "[%d] fs: %W --> $D\n", m.ConvLogDepth, w, sentenceProp);
        m.ConvLogDepth--;

        if (a is not null && subjectOfSentence is not null) subjectOfSentence.Term = subjectPhraseTerm;
        return sentenceProp;
    }

    /// <summary>
    /// Upstream's <c>APPLY_SIMP</c>, which logs the simplification by its name in the
    /// tangled C (such as <c>Simplifications__redundant_kinds</c>).
    /// </summary>
    private static void ApplySimp(CalculusModule m, ref PcalcProp? proposition, Simplification simp, string name)
    {
        var f = m.Foundation;
        var changed = false;
        var nf = Binding.NumberFree(m, proposition);
        if (proposition is not null) proposition = simp(m, proposition, ref changed);
        if (changed) f.LogIf(m.PredicateCalculusDA, "[%d] %s: $D\n", m.ConvLogDepth, name, proposition);
        if (!Binding.IsWellFormed(m, proposition, null) || nf != Binding.NumberFree(m, proposition))
        {
            f.Log("Failed after applying %s: $D", name, proposition);
            f.Errors.InternalError(name + " simplified proposition into one which is not well-formed");
        }
    }

    /// <summary>
    /// Translates a noun phrase into a term <paramref name="subjectOfNp"/> and a proposition:
    /// "t such that phi is true". <paramref name="k"/> is the kind the term must have, if a
    /// particular kind of value is needed; null otherwise.
    /// </summary>
    public static PcalcProp? NpSubtree(CalculusModule m, ref PcalcTerm subjectOfNp, ParseNode? p, Kind? k)
    {
        var f = m.Foundation;
        PcalcProp? npProp = null;

        // Tell the debugging log about the NP-subtree
        var w = Node.GetText(p);
        m.ConvLogDepth++;
        f.LogIf(m.PredicateCalculusDA, "[%d] Starting SentencePropositions__NP_subtree on: <%W>\n", m.ConvLogDepth, w);

        var st = m.SubjectTerm.Get(p);
        if (st is not null)
        {
            subjectOfNp = st.Term;
            npProp = Propositions.Copy(m, m.NpToProposition!(p));
        }
        else
        {
            if (m.NpIsDescriptive!(p))
            {
                // This NP was parsed as a description
                var spec = p;
                npProp = Propositions.Copy(m, FromSpec(m, spec));

                if (Propositions.Match(npProp, null, new AtomPattern(Atoms.PredicateAtom), new AtomPattern(Propositions.EndPropHere)))
                {
                    if (Atoms.IsXEquals(m, npProp)) { subjectOfNp = npProp!.Terms[1]; npProp = null; }
                }

                if (Propositions.Match(npProp, null, new AtomPattern(Atoms.PredicateAtom, m.KindUpFamily),
                        new AtomPattern(Propositions.EndPropHere)) &&
                    m.Words.Preform.ParseNtAgainstWordRange(m.Kinds.Nonterminals.KFormalVariableSingular, w) != 0)
                {
                    KindPredicates.SetUnarticled(m, npProp, true);
                }

                if (npProp is not null) subjectOfNp = Propositions.GetFirstCitedTerm(m, npProp);
            }
            else if (Node.GetType(p) == NodeType.UnknownNt)
            {
                // This NP is only a ghostly presence
                if (m.CoreModulePresent) subjectOfNp = Terms.NewConstant(m.NewSelfObjectConstant!());
            }
            else
            {
                // This NP was parsed as a value
                var spec = p;
                subjectOfNp = Terms.NewConstant(spec);
                if (m.CoreModulePresent && m.PropertyAsProposition is not null)
                {
                    var asProp = m.PropertyAsProposition(spec!);
                    if (asProp is not null)
                    {
                        subjectOfNp = Terms.NewVariable(m, 0);
                        npProp = asProp;
                    }
                }
            }
        }

        // If we have a single adjective which could also be a noun, and a value is required, convert it to a noun
        if (m.CoreModulePresent)
        {
            if ((m.IsPropertyNameUsedAsNoun is not null && m.IsPropertyNameUsedAsNoun(p)) || k is not null)
            {
                var pct = Propositions.ConvertAdjToNoun(m, npProp);
                if (pct.Constant is not null) { subjectOfNp = pct; npProp = null; }
            }
        }

        // If we have a constant qualified by a substantive proposition, rewrite in terms of variable
        if (subjectOfNp.Constant is not null && npProp is not null)
        {
            var y = Binding.FindUnused(m, npProp);
            f.LogIf(m.PredicateCalculusDA, "[%d] Rewriting qualified constant t = $0 (new var %d)\n",
                m.ConvLogDepth, new PcalcTermBox(subjectOfNp), y);
            npProp = Propositions.Concatenate(m,
                Atoms.BinaryPredicateNew(m.REquality, subjectOfNp, Terms.NewVariable(m, y)),
                npProp);
            subjectOfNp = Terms.NewVariable(m, y);
            npProp = Binding.BindExistential(m, npProp, ref subjectOfNp);
            f.LogIf(m.PredicateCalculusDA, "[%d] Rewriting qualified constant: <%W> --> t = $0, phi = $D\n",
                m.ConvLogDepth, w, new PcalcTermBox(subjectOfNp), npProp);
        }

        // Close any open domain group
        {
            var nq = 0;
            for (var q = npProp; q is not null; q = q.Next)
                switch (q.Element)
                {
                    case Atoms.DomainOpenAtom: nq++; break;
                    case Atoms.DomainCloseAtom: nq--; break;
                }
            if (nq < 0) f.Errors.InternalError("malformed proposition with too many domain ends", "services/calculus-module/Chapter 5/Sentence Conversions.w", 699);
            for (var i = 1; i <= nq; i++)
                npProp = Propositions.Concatenate(m, npProp, Atoms.New(Atoms.DomainCloseAtom));
        }

        // Verify that the output satisfies the First Rule, throwing internal errors if not
        if (!Binding.IsWellFormed(m, npProp, null))
            f.Errors.InternalError("malformed NP proposition", "services/calculus-module/Chapter 5/Sentence Conversions.w", 515);
        var nf = Binding.NumberFree(m, npProp);
        if (nf >= 2) f.Errors.InternalError("two or more free variables from NP", "services/calculus-module/Chapter 5/Sentence Conversions.w", 517);
        if (subjectOfNp.Constant is not null)
        {
            if (npProp is not null) f.Errors.InternalError("constant plus substantive prop from NP", "services/calculus-module/Chapter 5/Sentence Conversions.w", 519);
        }
        else if (nf == 1)
        {
            var v = Terms.VariableUnderlying(subjectOfNp);
            if (Binding.Status(m, npProp, v) != Binding.FreeVst)
                f.Errors.InternalError("free variable from NP but not the preferred term", "services/calculus-module/Chapter 5/Sentence Conversions.w", 523);
        }
        f.LogIf(m.PredicateCalculusDA, "[%d] SentencePropositions__NP_subtree: %W --> t = $0, phi = $D\n",
            m.ConvLogDepth, w, new PcalcTermBox(subjectOfNp), npProp);
        m.ConvLogDepth--;
        return npProp;
    }

    /// <summary>
    /// The best proposition, with a single unbound variable, to represent a subject phrase:
    /// <c>is(x, C)</c> for a constant C.
    /// </summary>
    public static PcalcProp? FromSpec(CalculusModule m, ParseNode? spec)
    {
        if (spec is null) return null; // the null description is universally true

        var prop = m.NpToProposition!(spec);
        if (prop is not null) return prop; // a propositional form is already made

        if (m.CoreModulePresent && m.AdjectivalFormOfSpec is not null)
        {
            // If this is an instance of a kind, but can be used adjectivally, convert it as such;
            // and if it's an either-or property name, it must be being used adjectivally
            prop = m.AdjectivalFormOfSpec(spec);
            if (prop is not null)
            {
                TypecheckPropositions.TypeCheck(m, prop, TypecheckPropositions.TcNoProblemReporting());
                return prop;
            }
        }
        // It must be an ordinary noun
        prop = Atoms.PropXIsConstant(m, Node.Duplicate(spec));
        TypecheckPropositions.TypeCheck(m, prop, TypecheckPropositions.TcNoProblemReporting());
        return prop;
    }

    /// <summary>Records the position for a failed assertion (core only).</summary>
    public static void SetPosition(CalculusModule m, ParseNode a)
    {
        if (m.CoreModulePresent) m.SubtreeErrorSetPosition?.Invoke(a);
    }

    /// <summary>
    /// A failed assertion, not for problem messages the user will ever see: reported by the
    /// core module as a problem, and otherwise an internal error.
    /// </summary>
    public static void Error(CalculusModule m, string plaint)
    {
        if (m.CoreModulePresent) m.SubtreeError?.Invoke(plaint);
        else m.Foundation.Errors.InternalError(plaint, "services/calculus-module/Chapter 5/Sentence Conversions.w", 780);
    }
}

public sealed partial class CalculusModule
{
    /// <summary>Upstream's <c>conv_log_depth</c>: the recursion depth, used only to clarify the debugging log.</summary>
    public int ConvLogDepth { get; set; }

    /// <summary>The core module's <c>SPVerb::throw_past_problem(FALSE)</c>.</summary>
    public Action? ThrowPastProblem { get; set; }

    /// <summary>
    /// For a noun phrase parsed as a value which is a constant property (core only): the
    /// proposition about <c>x</c> it stands for, if it is an either/or property (the
    /// adjective) or a value property coinciding with a kind (the kind); null otherwise.
    /// </summary>
    public Func<ParseNode, PcalcProp?>? PropertyAsProposition { get; set; }

    /// <summary>The core module's <c>Rvalues::new_self_object_constant</c>.</summary>
    public Func<ParseNode>? NewSelfObjectConstant { get; set; }

    /// <summary>
    /// Whether the node is a constant property whose name is used as a noun (upstream's
    /// <c>property_name_used_as_noun_ANNOT</c>, core only).
    /// </summary>
    public Func<ParseNode?, bool>? IsPropertyNameUsedAsNoun { get; set; }

    /// <summary>
    /// For <see cref="SentencePropositions.FromSpec"/> (core only): the adjectival proposition
    /// on <c>x</c> for an instance of a kind which has a property of the same name, or for an
    /// either/or property; null otherwise.
    /// </summary>
    public Func<ParseNode, PcalcProp?>? AdjectivalFormOfSpec { get; set; }

    /// <summary>The core module's <c>StandardProblems::s_subtree_error_set_position</c>.</summary>
    public Action<ParseNode>? SubtreeErrorSetPosition { get; set; }

    /// <summary>The core module's <c>StandardProblems::s_subtree_error</c>.</summary>
    public Action<string>? SubtreeError { get; set; }
}
