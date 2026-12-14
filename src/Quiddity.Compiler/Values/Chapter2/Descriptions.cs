// Ported from Inform 7, values module: Chapter 2/Descriptions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Values;

public static partial class Descriptions
{
    public static ParseNode? FromProposition(CompilerModule cm, PcalcProp? prop, Wording W)
    {
        var spec = Node.NewWithWords(cm.Syntax, SpecAnnot.TestValueNt, W);
        spec.Down = Rvalues.ConstantDescription(cm, prop, W);
        return spec;
    }

    public static PcalcProp? ToProposition(CompilerModule cm, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0 || Node.Is(spec, SpecAnnot.TestValueNt))
        {
            spec = spec!.Down;
        }
        else
        {
            cm.Foundation.Log("Spec: $T\n", spec);
            InternalErrorException.Raise("tried to extract proposition from non-description", "inform7/values-module/Chapter 2/Descriptions.w", 23);
        }
        if (Rvalues.IsCONSTANTConstruction(cm, spec, cm.Kinds.ConDescription) != 0)
            return Specifications.ToProposition(cm, spec);
        return null;
    }

    public static PcalcProp? ToUnboundProposition(CompilerModule cm, ParseNode? spec)
    {
        var prop = ToProposition(cm, spec);
        if (prop is not null) prop = Binding.Unbind(cm.Calculus, prop);
        return prop;
    }

    public static void SetProposition(CompilerModule cm, ParseNode? spec, PcalcProp? prop)
    {
        if (Specifications.IsDescription(cm, spec) != 0) spec = spec!.Down;
        else InternalErrorException.Raise("tried to set proposition for non-description", "inform7/values-module/Chapter 2/Descriptions.w", 41);
        if (Rvalues.IsCONSTANTConstruction(cm, spec, cm.Kinds.ConDescription) != 0)
            Rvalues.SetConstantDescriptionProposition(cm, spec, prop);
        else InternalErrorException.Raise("set domain proposition wrongly", "inform7/values-module/Chapter 2/Descriptions.w", 44);
    }

    public static ParseNode? FromKind(CompilerModule cm, Kind? K, int composited)
    {
        var spec = FromProposition(cm, null, Wordings.EmptyWording);
        if (K is not null)
        {
            PcalcProp prop;
            if (composited != 0)
                prop = KindPredicates.NewCompositedAtom(cm.Calculus, K, Terms.NewVariable(cm.Calculus, 0));
            else
                prop = KindPredicates.NewAtom(cm.Calculus, K, Terms.NewVariable(cm.Calculus, 0));
            TypecheckPropositions.TypeCheck(cm.Calculus, prop, TypecheckPropositions.TcNoProblemReporting());
            SetProposition(cm, spec, prop);
        }
        return spec;
    }

    public static Kind? ToKind(CompilerModule cm, ParseNode? spec) =>
        Binding.InferKindOfVariable0(cm.Calculus, ToProposition(cm, spec));

    public static int MakesKindExplicit(CompilerModule cm, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0 && ExplicitKind(cm, spec) is not null) return 1;
        return 0;
    }

    public static Kind? ExplicitKind(CompilerModule cm, ParseNode? spec) =>
        Propositions.DescribesKind(cm.Calculus, ToProposition(cm, spec));

    public static ParseNode? FromInstance(CompilerModule cm, Instance? I, Wording W)
    {
        if (I is null) InternalErrorException.Raise("description of null instance", "inform7/values-module/Chapter 2/Descriptions.w", 93);
        var val = Rvalues.FromInstance(cm, I);
        var prop = Atoms.PropXIsConstant(cm.Calculus, val);
        TypecheckPropositions.TypeCheck(cm.Calculus, prop, TypecheckPropositions.TcNoProblemReporting());
        return FromProposition(cm, prop, W);
    }

    public static Instance? ToInstance(CompilerModule cm, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0)
        {
            var prop = ToProposition(cm, spec);
            var val = Propositions.DescribesValue(cm.Calculus, prop);
            if (val is null) return null;
            return Rvalues.ToInstance(cm, val);
        }
        return null;
    }

    public static ParseNode? ToRvalue(CompilerModule cm, ParseNode? spec)
    {
        if (Rvalues.IsCONSTANTConstruction(cm, spec, cm.Kinds.ConDescription) != 0) return spec;
        if (Specifications.IsDescription(cm, spec) == 0)
        {
            cm.Foundation.Log("$T\n", spec);
            InternalErrorException.Raise("not a description", "inform7/values-module/Chapter 2/Descriptions.w", 122);
        }
        var prop = Propositions.Copy(cm.Calculus, ToProposition(cm, spec));
        if (prop is not null)
        {
            prop = Propositions.TrimUniversalQuantifier(cm.Calculus, prop);
            if (Binding.NumberFree(cm.Calculus, prop) != 1)
                return null;
        }

        var con = Node.New(cm.Syntax, SpecAnnot.ConstantNt);
        SpecAnnot.KindOfValue.Set(con, KindsOps.UnaryCon(cm.Kinds, cm.Kinds.ConDescription!,
            Binding.InferKindOfVariable0(cm.Calculus, prop)));
        SpecAnnot.Proposition.Set(con, prop);
        Node.SetText(con, Node.GetText(spec));
        return con;
    }

    public static int IsQualified(CompilerModule cm, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0 &&
            (IsComplex(cm, spec) != 0 || NumberOfAdjectivesAppliedTo(cm, spec) > 0))
            return 1;
        return 0;
    }

    public static int IsKindLike(CompilerModule cm, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0 &&
            Propositions.Length(ToProposition(cm, spec)) == 1 &&
            ExplicitKind(cm, spec) is not null)
            return 1;
        return 0;
    }

    public static int IsComplex(CompilerModule cm, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0)
            return Propositions.IsComplex(cm.Calculus, ToProposition(cm, spec)) ? 1 : 0;
        return 0;
    }

    public static int IsAdjectivesPlusKind(CompilerModule cm, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0)
        {
            if (NumberOfAdjectivesAppliedTo(cm, spec) == 0) return 0;
            var K = ExplicitKind(cm, spec);
            if (K is not null) return 1;
        }
        return 0;
    }

    public static int NumberOfAdjectivesAppliedTo(CompilerModule cm, ParseNode? spec) =>
        Propositions.CountAdjectives(cm.Calculus, ToProposition(cm, spec));

    public static UnaryPredicate? FirstUnaryPredicate(CompilerModule cm, ParseNode? spec) =>
        Propositions.FirstUnaryPredicate(cm.Calculus, ToProposition(cm, spec), out _);

    public static void AddToAdjectiveList(CompilerModule cm, UnaryPredicate? au, ParseNode? spec)
    {
        var prop = ToProposition(cm, spec);
        var aph = AdjectivalPredicates.ToAdjective(cm, au);
        var negated = 0;
        if (AdjectivalPredicates.Parity(cm, au) == 0) negated = 1;
        prop = Propositions.Concatenate(cm.Calculus, prop, AdjectivalPredicates.NewAtomOnX(cm, aph, negated));
        TypecheckPropositions.TypeCheck(cm.Calculus, prop, TypecheckPropositions.TcNoProblemReporting());
        SetProposition(cm, spec, prop);
    }

    public static void AddToAdjectiveListW(CompilerModule cm, UnaryPredicate? au, ParseNode? spec)
    {
        var Q = GetQuantifier(cm, spec);
        var N = GetQuantificationParameter(cm, spec);
        var prop = GetInnerProp(cm, spec);
        var aph = AdjectivalPredicates.ToAdjective(cm, au);
        var negated = 0;
        if (AdjectivalPredicates.Parity(cm, au) == 0) negated = 1;
        prop = Propositions.Concatenate(cm.Calculus, prop, AdjectivalPredicates.NewAtomOnX(cm, aph, negated));
        TypecheckPropositions.TypeCheck(cm.Calculus, prop, TypecheckPropositions.TcNoProblemReporting());
        SetProposition(cm, spec, prop);
        if (Q is not null) Quantify(cm, spec, Q, N);
    }

    public static void Quantify(CompilerModule cm, ParseNode? spec, Quantifier? q, int par)
    {
        var c = cm.Calculus;
        var prop = ToProposition(cm, spec);
        if (q != cm.Linguistics.ExistsQuantifier)
            prop = Propositions.Concatenate(c, Atoms.New(Atoms.DomainOpenAtom), prop);
        prop = Propositions.Concatenate(c, Atoms.QuantifierNew(c, q, 0, par), prop);
        if (q != cm.Linguistics.ExistsQuantifier)
            prop = Propositions.Concatenate(c, prop, Atoms.New(Atoms.DomainCloseAtom));
        SetProposition(cm, spec, prop);
        TypecheckPropositions.TypeCheck(c, prop, TypecheckPropositions.TcNoProblemReporting());
    }

    public static PcalcProp? GetInnerProp(CompilerModule cm, ParseNode? spec)
    {
        var prop = ToProposition(cm, spec);
        if (prop is not null && Atoms.GetQuantifier(prop) is not null)
        {
            prop = Propositions.Copy(cm.Calculus, prop);
            prop = Propositions.UngroupAfter(cm.Calculus, prop, prop, out _);
            return prop!.Next;
        }
        return SentencePropositions.FromSpec(cm.Calculus, spec);
    }

    public static PcalcProp? GetQuantifiedProp(CompilerModule cm, ParseNode? spec)
    {
        var prop = ToProposition(cm, spec);
        if (prop is not null && Atoms.GetQuantifier(prop) is not null &&
            Atoms.GetQuantificationParameter(prop) > 0)
        {
            prop = Propositions.Copy(cm.Calculus, prop);
            prop = Propositions.UngroupAfter(cm.Calculus, prop, prop, out _);
            return prop!.Next;
        }
        return SentencePropositions.FromSpec(cm.Calculus, spec);
    }

    public static Quantifier? GetQuantifier(CompilerModule cm, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0)
            return Atoms.GetQuantifier(ToProposition(cm, spec));
        return null;
    }

    public static int GetQuantificationParameter(CompilerModule cm, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0)
            return Atoms.GetQuantificationParameter(ToProposition(cm, spec));
        return 0;
    }

    public static void AttachCalling(CompilerModule cm, ParseNode? spec, Wording C)
    {
        var K = ExplicitKind(cm, spec);
        var prop = ToProposition(cm, spec);
        prop = Propositions.Concatenate(cm.Calculus, prop,
            CreationPredicates.CallingUp(cm, C, Terms.NewVariable(cm.Calculus, 0), K));
        TypecheckPropositions.TypeCheck(cm.Calculus, prop, TypecheckPropositions.TcNoProblemReporting());
        SetProposition(cm, spec, prop);
    }

    public static Wording GetCalling(CompilerModule cm, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0)
            for (var pp = ToProposition(cm, spec); pp is not null; pp = pp.Next)
                if (CreationPredicates.IsCallingUpAtom(cm, pp) != 0)
                    return CreationPredicates.GetCallingName(cm, pp);
        return Wordings.EmptyWording;
    }

    public static void ClearCalling(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) return;
        PcalcProp? prevPp = null;
        for (var pp = ToProposition(cm, spec); pp is not null; prevPp = pp, pp = pp.Next)
            if (CreationPredicates.IsCallingUpAtom(cm, pp) != 0)
            {
                SetProposition(cm, spec, Propositions.DeleteAtom(cm.Calculus, ToProposition(cm, spec), prevPp));
                return;
            }
    }

    public static int MakesCallings(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) return 0;
        if (Specifications.IsDescription(cm, spec) != 0)
        {
            if (CreationPredicates.ContainsCallings(cm, ToProposition(cm, spec)) != 0)
                return 1;
            var C = GetCalling(cm, spec);
            if (Wordings.Nonempty(C)) return 1;
        }
        return 0;
    }

    public static void WriteOutInEnglish(CompilerModule cm, TextStream? OUT, ParseNode? spec)
    {
        var K = Specifications.ToKind(cm, spec);
        cm.Foundation.WriteTo(OUT, "a description");
        if (K is not null)
        {
            var KW = KindsBehaviour.GetName(cm.Kinds, K, true);
            if (Wordings.Nonempty(KW)) cm.Foundation.WriteTo(OUT, " of %+W", KW);
        }
    }

    public static int CompareSpecificity(CompilerModule cm, ParseNode? spec1, ParseNode? spec2)
    {
        // Law of Description (i): more complex propositions are more specific
        {
            var comp1 = IsComplex(cm, spec1);
            var comp2 = IsComplex(cm, spec2);
            if (comp1 != 0 || comp2 != 0)
            {
                if (comp2 == 0) return 1;
                if (comp1 == 0) return -1;
                var len1 = Propositions.Length(ToProposition(cm, spec1));
                var len2 = Propositions.Length(ToProposition(cm, spec2));
                if (len1 > 0 || len2 > 0)
                {
                    cm.Foundation.LogIf(ValuesModule.SpecificitiesDa,
                        "Test %d: Comparing specificity of props:\n(%d) $D\n(%d) $D\n",
                        cm.Values.Cco, len1, ToProposition(cm, spec1), len2, ToProposition(cm, spec2));
                }
                if (len1 > len2) return 1;
                if (len1 < len2) return -1;
            }
        }
        // Law of Description (ii): compatibility
        if (Dash.CompatibleWithDescription(cm, spec1, spec2) == KindsOps.AlwaysMatch)
        {
            if (Dash.CompatibleWithDescription(cm, spec2, spec1) != KindsOps.AlwaysMatch) return 1;
        }
        else
        {
            if (Dash.CompatibleWithDescription(cm, spec2, spec1) == KindsOps.AlwaysMatch) return -1;
        }
        // Law of Description (iii): more adjectives are more specific
        {
            var count1 = NumberOfAdjectivesAppliedTo(cm, spec1);
            var count2 = NumberOfAdjectivesAppliedTo(cm, spec2);
            if (count1 > count2) return 1;
            if (count1 < count2) return -1;
        }
        // Law of Description (iv): narrower kinds are more specific
        {
            var k1 = ExplicitKind(cm, spec1);
            var k2 = ExplicitKind(cm, spec2);
            if (k1 is not null && k2 is not null)
            {
                if (KindsOps.Ne(k1, k2))
                {
                    if (KindsOps.ConformsTo(cm.Kinds, k1, k2)) return 1;
                    if (KindsOps.ConformsTo(cm.Kinds, k2, k1)) return -1;
                }
            }
        }
        return 0;
    }
}
