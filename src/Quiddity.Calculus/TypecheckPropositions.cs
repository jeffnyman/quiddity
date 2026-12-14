// Ported from Inform 7, calculus module: Chapter 4/Type Check Propositions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Kinds;
using Quiddity.Syntax;
using Quiddity.Words;
using KindsApi = Quiddity.Kinds.Kinds;

namespace Quiddity.Calculus;

/// <summary>
/// How type-checking problems are to be reported (upstream's <c>tc_problem_kit</c>, which is
/// passed by value to <see cref="TypecheckPropositions.TypeCheck"/> and then by pointer).
/// </summary>
public sealed class TcProblemKit
{
    public bool IssueError;
    public Wording EwText;
    public string Intention = "";
    public bool LogToI6Text;
    public bool FlagProblem;

    public TcProblemKit Clone() => (TcProblemKit)MemberwiseClone();
}

/// <summary>Upstream's <c>TypecheckPropositions::</c>.</summary>
public static class TypecheckPropositions
{
    /// <summary>Not one of the three legal <c>*_MATCH</c> values.</summary>
    public const int DeclineToMatch = 1000;

    /// <summary>Not one of the three legal <c>*_MATCH</c> values.</summary>
    public const int NeverMatchSayingWhyNot = 1001;

    public const int BareKindVariableCalcError = 1;
    public const int ConstantFailedCalcError = 2;
    public const int UnaryMisappliedCalcError = 3;
    public const int ComparisonFailedCalcError = 4;
    public const int BadUniversal1CalcError = 5;
    public const int BadUniversal2CalcError = 6;
    public const int BinaryMisapplied1CalcError = 7;
    public const int BinaryMisapplied2CalcError = 8;
    public const int KindMismatchCalcError = 9;

    public static TcProblemKit TcNoProblemReporting() => new()
    {
        IssueError = false,
        EwText = Wordings.EmptyWording,
        Intention = "be silent checking",
        LogToI6Text = false,
        FlagProblem = false,
    };

    public static TcProblemKit TcProblemReporting(Wording w, string intent)
    {
        var tck = TcNoProblemReporting();
        tck.IssueError = true;
        tck.EwText = w;
        tck.Intention = intent;
        return tck;
    }

    /// <summary>For the internal testing mode, when the outcome is printed into the debugging log.</summary>
    public static TcProblemKit TcProblemLogging()
    {
        var tck = TcNoProblemReporting();
        tck.Intention = "be internal testing";
        tck.LogToI6Text = true;
        return tck;
    }

    /// <summary>
    /// Type-checks a proposition, determining the kinds of all variables and checking that
    /// every predicate has terms which match at least one possible reading of it. If it can
    /// make sense of the proposition by changing it, it does so.
    /// </summary>
    public static int TypeCheck(CalculusModule m, PcalcProp? prop, TcProblemKit tckS)
    {
        var f = m.Foundation;
        var km = m.Kinds;
        var vta = new VariableTypeAssignment();
        var tck = tckS.Clone();

        f.LogIf(km.MatchingDA, "Type-checking proposition: $D\n", prop);

        if (prop is null) return KindsApi.AlwaysMatch;
        if (!Binding.IsWellFormed(m, prop, null))
            f.Errors.InternalError("type-checking malformed proposition", "services/calculus-module/Chapter 4/Type Check Propositions.w", 73);

        // First make sure any constants in the proposition have themselves been typechecked
        for (var pl = prop; pl is not null; pl = pl.Next)
            for (var j = 0; j < pl.Arity; j++)
            {
                var spec = Terms.ConstantUnderlying(pl.Terms[j]);
                if (spec is not null)
                {
                    var rv = KindsApi.AlwaysMatch;
                    if (m.CoreModulePresent)
                    {
                        rv = KindsApi.NeverMatch;
                        if (!Node.Is(spec, NodeType.UnknownNt)) rv = m.CheckConstant!(spec, tck.IssueError);
                    }
                    if (rv == KindsApi.NeverMatch)
                    {
                        // Recover from problem in S-parser by not issuing problem
                        if (f.Errors.ProblemCount == 0)
                        {
                            if (tck.LogToI6Text) f.Log("Atom $o contains failed constant\n", pl);
                            if (!tck.IssueError) return KindsApi.NeverMatch;
                            Problem(m, ConstantFailedCalcError, spec, Wordings.EmptyWording, null, null, null, tck);
                        }
                        return KindsApi.NeverMatch;
                    }
                }
            }

        for (var j = 0; j < 26; j++) vta.AssignedKinds[j] = null;

        // Look at KIND atoms to see what kinds of value are asserted for the variables
        for (var pl = prop; pl is not null; pl = pl.Next)
            if (KindPredicates.IsKindAtom(m, pl))
            {
                var v = pl.Terms[0].Variable;
                if (v >= 0)
                {
                    var newKind = KindPredicates.GetKind(m, pl);
                    if (KindsBehaviour.IsObject(km, newKind)) newKind = km.KObject;
                    var oldKind = vta.AssignedKinds[v];
                    if (oldKind is not null)
                    {
                        if (KindsApi.Compatible(km, oldKind, newKind) == KindsApi.NeverMatch)
                        {
                            if (tck.LogToI6Text)
                                f.Log("%c is both %u and %u\n", (int)Terms.PcalcVars[v], oldKind, newKind);
                            IssueKindTypecheckError(m, oldKind, newKind, tck, pl);
                            return KindsApi.NeverMatch;
                        }
                        if (!KindsBehaviour.Definite(km, newKind)) newKind = oldKind;
                    }
                    vta.AssignedKinds[v] = newKind;
                }
            }

        // Look at KIND atoms to reject unarticled shockers
        for (var pl = prop; pl is not null; pl = pl.Next)
            if (KindPredicates.IsUnarticledAtom(m, pl))
            {
                if (tck.LogToI6Text) f.Log("Rejecting as unarticled\n");
                if (!tck.IssueError) return KindsApi.NeverMatch;
                Problem(m, BareKindVariableCalcError, null, Wordings.EmptyWording, null, null, null, tck);
                return KindsApi.NeverMatch;
            }

        // Assume any still-unfathomable variables represent objects
        for (var j = 0; j < 26; j++)
            vta.AssignedKinds[j] ??= km.KObject;

        for (var pl = prop; pl is not null; pl = pl.Next)
        {
            for (var j = 0; j < pl.Arity; j++) KindOfTerm(m, ref pl.Terms[j], vta, tck);
            if (tck.FlagProblem) return KindsApi.NeverMatch;
            if (pl.Element == Atoms.PredicateAtom && pl.Arity == 2)
            {
                // A binary predicate is required to apply to terms of the right kinds
                var bp = Atoms.ToBinaryPredicate(pl);
                if (BinaryPredicates.IsTheWrongWayRound(bp)) f.Errors.InternalError("BP wrong way round", "services/calculus-module/Chapter 4/Type Check Propositions.w", 237);
                if (TypeCheckBinaryPredicate(m, pl, vta, tck) == KindsApi.NeverMatch)
                {
                    if (bp == m.REquality)
                    {
                        var alt = Terms.NounToAdjConversion(m, pl.Terms[1]);
                        if (alt is not null)
                        {
                            var testUnary = pl.ShallowCopy();
                            testUnary.Arity = 1;
                            testUnary.Predicate = alt;
                            if (TypeCheckUnaryPredicate(testUnary, vta, tck) == KindsApi.NeverMatch)
                                return BpFails(m, pl, tck);
                            pl.Arity = 1;
                            pl.Predicate = alt;
                        }
                        else return BpFails(m, pl, tck);
                    }
                    else return BpFails(m, pl, tck);
                }
            }
            if (pl.Element == Atoms.PredicateAtom && pl.Arity == 1)
            {
                // A unary predicate is required to have an interpretation matching the kind of its term
                var up = Atoms.ToUnaryPredicate(pl);
                if (UnaryPredicateFamilies.Typecheck(up, pl, vta, tck) == KindsApi.NeverMatch)
                {
                    if (tck.LogToI6Text) f.Log("UP $o cannot be applied\n", pl);
                    return KindsApi.NeverMatch;
                }
            }
        }

        if (tck.LogToI6Text)
        {
            // Show the variable assignment in the debugging log
            var varStates = new int[26];
            var c = 0;
            Binding.DetermineStatus(m, prop, varStates, null);
            for (var j = 0; j < 26; j++)
                if (varStates[j] != Binding.UnusedVst)
                {
                    f.Log("%c%s - %u. ", (int)Terms.PcalcVars[j], varStates[j] == Binding.FreeVst ? " (free)" : "",
                        vta.AssignedKinds[j]);
                    c++;
                }
            if (c > 0) f.Log("\n");
        }
        return KindsApi.AlwaysMatch;
    }

    private static int BpFails(CalculusModule m, PcalcProp pl, TcProblemKit tck)
    {
        if (tck.LogToI6Text) m.Foundation.Log("BP $o cannot be applied\n", pl);
        return KindsApi.NeverMatch;
    }

    /// <summary>The kind of value stored in a term, which is cached in the term.</summary>
    public static Kind? KindOfTerm(CalculusModule m, ref PcalcTerm pt, VariableTypeAssignment vta, TcProblemKit tck)
    {
        var k = KindOfTermInner(m, ref pt, vta, tck);
        pt.TermCheckedAsKind = k;
        if (k is null)
        {
            m.Foundation.LogIf(m.Kinds.MatchingDA, "No kind for term $0 = $T\n", new PcalcTermBox(pt), pt.Constant);
            tck.FlagProblem = true;
        }
        return k;
    }

    /// <summary>
    /// For a term <c>f_B(s)</c>, checks that <c>f_B</c> can validly be applied to the kind
    /// of <c>s</c>.
    /// </summary>
    public static Kind? KindOfTermInner(CalculusModule m, ref PcalcTerm pt, VariableTypeAssignment vta, TcProblemKit tck)
    {
        if (pt.Constant is not null) return m.ValueToKind!(pt.Constant);
        if (pt.Variable >= 0) return vta.AssignedKinds[pt.Variable];
        if (pt.Function is not null)
        {
            var bp = pt.Function.Bp!;
            var kindFound = KindOfTerm(m, ref pt.Function.FnOf, vta, tck);
            var kindFrom = ApproximateArgumentKind(m, bp, pt.Function.FromTerm);
            var kindTo = ApproximateArgumentKind(m, bp, 1 - pt.Function.FromTerm);
            if (kindFrom is not null && KindsApi.Compatible(m.Kinds, kindFound, kindFrom) == KindsApi.NeverMatch)
            {
                if (tck.LogToI6Text)
                    m.Foundation.Log("Term $0 applies function to %u not %u\n", new PcalcTermBox(pt), kindFound, kindFrom);
                IssueBpTypecheckError(m, bp, kindFound, kindTo, tck);
                kindFound = kindFrom; // the better to recover
            }
            if (kindTo is not null) return kindTo;
            return kindFound;
        }
        return null;
    }

    /// <summary>The kind of a term of a relation, where any kind of object is as good as any other.</summary>
    public static Kind? ApproximateArgumentKind(CalculusModule m, BinaryPredicate bp, int i)
    {
        var k = BinaryPredicates.TermKind(m, bp, i);
        if (k is null) return m.Kinds.KObject;
        return KindsApi.Weaken(m.Kinds, k, m.Kinds.KObject);
    }

    public static int TypeCheckUnaryPredicate(PcalcProp pl, VariableTypeAssignment vta, TcProblemKit tck)
    {
        var tr = Atoms.ToUnaryPredicate(pl);
        if (UnaryPredicateFamilies.Typecheck(tr, pl, vta, tck) == KindsApi.NeverMatch)
            return KindsApi.NeverMatch;
        return KindsApi.AlwaysMatch;
    }

    public static int TypeCheckBinaryPredicate(CalculusModule m, PcalcProp pl, VariableTypeAssignment vta, TcProblemKit tck)
    {
        var km = m.Kinds;
        var bp = Atoms.ToBinaryPredicate(pl)!;
        var kindsOfTerms = new Kind?[2];
        var kindsRequired = new Kind?[2];

        // Work out what kinds we find
        for (var i = 0; i < 2; i++)
            kindsOfTerms[i] = KindOfTerm(m, ref pl.Terms[i], vta, tck);

        var universal = m.Linguistics.VerbMeaningUniversal;
        if (universal is not null && bp == universal())
        {
            // Adapt to the universal relation
            if (KindsApi.GetConstruct(kindsOfTerms[0]) != km.ConRelation)
            {
                Problem(m, BadUniversal1CalcError, null, Wordings.EmptyWording, kindsOfTerms[0], null, null, tck);
                return KindsApi.NeverMatch;
            }
            if (KindsApi.GetConstruct(kindsOfTerms[1]) != km.ConCombination)
            {
                Problem(m, BadUniversal2CalcError, null, Wordings.EmptyWording, kindsOfTerms[1], null, null, tck);
                return KindsApi.NeverMatch;
            }
            var left = pl.Terms[0].Constant;
            if (Node.Is(left, m.ConstantNt))
            {
                bp = m.ValueToRelation!(left)!;
                KindsApi.BinaryConstructionMaterial(kindsOfTerms[1], out var cleft, out var cright);
                kindsOfTerms[0] = cleft;
                kindsOfTerms[1] = cright;
            }
        }

        // Work out what kinds we should have found
        for (var i = 0; i < 2; i++)
        {
            var k = KindsApi.Weaken(km, BinaryPredicates.TermKind(m, bp, i), km.KObject) ?? km.KObject;
            kindsRequired[i] = k;
        }

        var result = BinaryPredicateFamilies.Typecheck(bp, pl.Terms, kindsOfTerms, kindsRequired, tck);
        if (result == NeverMatchSayingWhyNot)
        {
            var kindsDereferencingProperties = new Kind?[2];
            kindsDereferencingProperties[0] = KindsApi.DereferenceProperties(km, kindsOfTerms[0]);
            kindsDereferencingProperties[1] = kindsOfTerms[1];
            var r2 = BinaryPredicateFamilies.Typecheck(bp, pl.Terms, kindsDereferencingProperties, kindsRequired, tck);
            if (r2 == KindsApi.AlwaysMatch || r2 == KindsApi.SometimesMatch) result = r2;
        }

        if (result != DeclineToMatch)
        {
            if (result == NeverMatchSayingWhyNot)
            {
                if (!tck.IssueError) return KindsApi.NeverMatch;
                if (pl.Terms[0].Function is not null)
                    IssueBpTypecheckError(m, pl.Terms[0].Function!.Bp,
                        KindOfTerm(m, ref pl.Terms[0].Function!.FnOf, vta, tck), kindsOfTerms[1], tck);
                else if (pl.Terms[1].Function is not null)
                    IssueBpTypecheckError(m, pl.Terms[1].Function!.Bp, kindsOfTerms[0],
                        KindOfTerm(m, ref pl.Terms[1].Function!.FnOf, vta, tck), tck);
                else
                {
                    m.Foundation.Log("(%u, %u) failed in $2\n", kindsOfTerms[0], kindsOfTerms[1], bp);
                    Problem(m, ComparisonFailedCalcError, null, Wordings.EmptyWording, kindsOfTerms[0], kindsOfTerms[1],
                        null, tck);
                }
                return KindsApi.NeverMatch;
            }
            return result;
        }

        // Apply default rule applying to most binary predicates
        for (var i = 0; i < 2; i++)
            if (kindsRequired[i] is not null)
                if (KindsApi.Compatible(km, kindsOfTerms[i], kindsRequired[i]) == KindsApi.NeverMatch)
                {
                    if (tck.LogToI6Text)
                        m.Foundation.Log("Term %d is %u not %u\n", i, kindsOfTerms[i], kindsRequired[i]);
                    IssueBpTypecheckError(m, bp, kindsOfTerms[0], kindsOfTerms[1], tck);
                    return KindsApi.NeverMatch;
                }

        return KindsApi.AlwaysMatch;
    }

    public static void IssueBpTypecheckError(CalculusModule m, BinaryPredicate? bp, Kind? t0, Kind? t1, TcProblemKit tck) =>
        Problem(m, BinaryMisapplied2CalcError, null, Wordings.EmptyWording, t0, t1, bp, tck);

    public static void IssueKindTypecheckError(CalculusModule m, Kind? actuallyFind, Kind? needToFind, TcProblemKit tck,
        PcalcProp? ka)
    {
        var bp = ka?.SavedBp;
        if (bp is not null)
            Problem(m, BinaryMisapplied1CalcError, null, Wordings.EmptyWording, actuallyFind, needToFind, bp, tck);
        else
            Problem(m, KindMismatchCalcError, null, Wordings.EmptyWording, actuallyFind, needToFind, bp, tck);
    }

    /// <summary>
    /// Reports a type-checking problem: through the tool's <see cref="CalculusModule.ProblemCallback"/>
    /// if it has one, and otherwise as a simple error message on the command line.
    /// </summary>
    public static void Problem(CalculusModule m, int errNo, ParseNode? spec, Wording w, Kind? k1, Kind? k2,
        BinaryPredicate? bp, TcProblemKit tck)
    {
        if (m.ProblemCallback is not null)
        {
            m.ProblemCallback(errNo, spec, w, k1, k2, bp, tck);
            return;
        }
        var f = m.Foundation;
        var text = Str.New();
        f.WriteTo(text, "%+W", Node.GetText(m.Syntax.CurrentSentence));
        switch (errNo)
        {
            case BareKindVariableCalcError: f.Errors.WithText("letter variable used where noun expected: %S", text); break;
            case ConstantFailedCalcError: f.Errors.WithText("constant made no sense: %S", text); break;
            case UnaryMisappliedCalcError: f.Errors.WithText("unary predicate misapplied: %S", text); break;
            case ComparisonFailedCalcError: f.Errors.WithText("compared incomparable values: %S", text); break;
            case BadUniversal1CalcError: f.Errors.WithText("not a relation: %S", text); break;
            case BadUniversal2CalcError: f.Errors.WithText("not a combination: %S", text); break;
            case BinaryMisapplied1CalcError: f.Errors.WithText("binary predicate misapplied: %S", text); break;
            case BinaryMisapplied2CalcError: f.Errors.WithText("binary predicate misapplied: %S", text); break;
            case KindMismatchCalcError: f.Errors.WithText("kind mismatch: %S", text); break;
        }
    }
}

public sealed partial class CalculusModule
{
    /// <summary>
    /// The core module's <c>Dash::check_value</c> (when problems are issued) or
    /// <c>Dash::check_value_silently</c>, type-checking a constant in a proposition.
    /// </summary>
    public Func<ParseNode, bool, int>? CheckConstant { get; set; }

    /// <summary>The core module's node type <c>CONSTANT_NT</c>, used with the universal relation.</summary>
    public uint ConstantNt { get; set; }
}
