// Ported from Inform 7, values module: Chapter 2/Specifications.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public int Cco; // cco
    public TextStream? CSStageLaw; // c_s_stage_law
}

public static partial class Specifications
{
    public static ParseNode? FromKind(CompilerModule cm, Kind? K) =>
        Descriptions.FromKind(cm, K, 0);

    public static Kind? ToKind(CompilerModule cm, ParseNode? spec)
    {
        if (Node.Is(spec, NodeType.AmbiguityNt)) spec = spec!.Down;
        if (IsDescription(cm, spec) != 0)
            return Descriptions.ToKind(cm, spec);
        if (Lvalues.IsLvalue(cm, spec) != 0) return Lvalues.ToKind(cm, spec);
        else if (Rvalues.IsRvalue(cm, spec) != 0) return Rvalues.ToKind(cm, spec);
        return null;
    }

    public static Kind? RvalueToKind(CompilerModule cm, ParseNode? spec)
    {
        if (Rvalues.IsRvalue(cm, spec) != 0)
            return Rvalues.ToKind(cm, spec);
        return null;
    }

    public static Kind? ToTrueKind(CompilerModule cm, ParseNode? spec)
    {
        if (Lvalues.IsLvalue(cm, spec) != 0) return Lvalues.ToKind(cm, spec);
        else if (Rvalues.IsRvalue(cm, spec) != 0) return Rvalues.ToKind(cm, spec);
        return null;
    }

    public static Kind? ToTrueKindDisambiguated(CompilerModule cm, ParseNode? spec)
    {
        if (Node.Is(spec, NodeType.AmbiguityNt)) spec = spec!.Down;
        if (Node.Is(spec, SpecAnnot.TestValueNt)) spec = spec!.Down;
        if (Lvalues.IsLvalue(cm, spec) != 0) return Lvalues.ToKind(cm, spec);
        else if (Rvalues.IsRvalue(cm, spec) != 0) return Rvalues.ToKind(cm, spec);
        return null;
    }

    public static int IsValue(CompilerModule cm, ParseNode? spec)
    {
        var metadata = NodeType.GetMetadata(cm.Syntax, Node.GetType(spec));
        if (metadata is not null &&
            (metadata.Category == CoreModule.LvalueNcat || metadata.Category == CoreModule.RvalueNcat))
            return 1;
        return 0;
    }

    public static int IsCondition(CompilerModule cm, ParseNode? spec)
    {
        var metadata = NodeType.GetMetadata(cm.Syntax, Node.GetType(spec));
        if (metadata is not null && metadata.Category == CoreModule.CondNcat) return 1;
        return 0;
    }

    public static int IsPhrasal(CompilerModule cm, ParseNode? spec)
    {
        if (NodeType.HasFlag(cm.Syntax, Node.GetType(spec), NodeType.PhrasalNflag)) return 1;
        return 0;
    }

    public static int IsKindLike(CompilerModule cm, ParseNode? spec)
    {
        if (Descriptions.IsKindLike(cm, spec) != 0) return 1;
        return 0;
    }

    public static int IsDescriptionLike(CompilerModule cm, ParseNode? p)
    {
        var g = 0;
        if (IsDescription(cm, p) != 0) g = 1;
        if (Rvalues.IsObject(cm, p) != 0) g = 1;
        if (Rvalues.IsNothingObjectConstant(cm, p) != 0) g = 0;
        return g;
    }

    public static int IsDescription(CompilerModule cm, ParseNode? p)
    {
        if (Node.Is(p, SpecAnnot.TestValueNt) &&
            Rvalues.IsCONSTANTConstruction(cm, p!.Down, cm.Kinds.ConDescription) != 0) return 1;
        return 0;
    }

    public static PcalcProp? ToProposition(CompilerModule cm, ParseNode? p)
    {
        if (p is null) return null;
        if (IsDescription(cm, p) != 0)
            return Descriptions.ToProposition(cm, p);
        return SpecAnnot.Proposition.Get(p);
    }

    public static InferenceSubject? ToSubject(CompilerModule cm, ParseNode? spec)
    {
        InferenceSubject? infs;
        var prop = ToProposition(cm, spec);
        if (prop is not null)
        {
            var val = Propositions.DescribesValue(cm.Calculus, prop);
            if (val is not null)
            {
                infs = InferenceSubjects.FromSpecification(cm, val);
            }
            else
            {
                var K = Binding.KindOfVariable0(cm.Calculus, prop);
                if (!KindsBehaviour.IsSubkindOfObject(cm.Kinds, K)) K = cm.Kinds.KObject;
                infs = KindSubjects.FromKind(cm, K);
            }
        }
        else infs = InferenceSubjects.FromSpecification(cm, spec);
        return infs;
    }

    public static Instance? ObjectExactlyDescribedIfAny(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) return null;
        if (IsDescription(cm, spec) != 0)
            return Descriptions.ToInstance(cm, spec);
        if (Rvalues.IsObject(cm, spec) != 0)
        {
            if (Rvalues.IsNothingObjectConstant(cm, spec) != 0) return null;
            return Rvalues.ToInstance(cm, spec);
        }
        return null;
    }

    public static ParseNode? NewNewVariableLike(CompilerModule cm, Kind? K)
    {
        K = KindsOps.UnaryCon(cm.Kinds, cm.Kinds.ConVariable!, K);
        var spec = FromKind(cm, K);
        return spec;
    }

    public static Kind? KindOfNewVariableLike(CompilerModule cm, ParseNode? S)
    {
        var K = ToKind(cm, S);
        return KindsOps.UnaryConstructionMaterial(K);
    }

    public static int IsNewVariableLike(CompilerModule cm, ParseNode? spec)
    {
        if (IsKindLike(cm, spec) != 0 &&
            KindsOps.GetConstruct(ToKind(cm, spec)) == cm.Kinds.ConVariable)
            return 1;
        return 0;
    }

    public static void WriteOutInEnglish(CompilerModule cm, TextStream? OUT, ParseNode? spec)
    {
        if (spec is null) cm.Foundation.WriteTo(OUT, "something unknown");
        else if (Lvalues.IsLvalue(cm, spec) != 0) Lvalues.WriteOutInEnglish(cm, OUT, spec);
        else if (Rvalues.IsRvalue(cm, spec) != 0) Rvalues.WriteOutInEnglish(cm, OUT, spec);
        else if (IsCondition(cm, spec) != 0) Conditions.WriteOutInEnglish(cm, OUT, spec);
        else if (Node.Is(spec, NodeType.AmbiguityNt)) WriteOutInEnglish(cm, OUT, spec.Down);
        else cm.Foundation.WriteTo(OUT, "something unrecognised");
    }

    public static void Law(CompilerModule cm, TextStream? L) => cm.Values.CSStageLaw = L;

    public static TextStream? LawApplied(CompilerModule cm) => cm.Values.CSStageLaw;

    /// <summary>Upstream's <c>Specifications::compare_specificity(spec1, spec2, NULL)</c>.</summary>
    public static int CompareSpecificity(CompilerModule cm, ParseNode? spec1, ParseNode? spec2)
    {
        var unused = 0;
        return CompareSpecificityInner(cm, spec1, spec2, ref unused, false);
    }

    public static int CompareSpecificity(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int wontMix) =>
        CompareSpecificityInner(cm, spec1, spec2, ref wontMix, true);

    private static int CompareSpecificityInner(CompilerModule cm, ParseNode? spec1, ParseNode? spec2,
        ref int wontMix, bool haveWontMix)
    {
        var vm = cm.Values;
        cm.Foundation.LogIf(ValuesModule.SpecificitiesDa, "Law %S (test %d): comparing $P with $P\n",
            LawApplied(cm), vm.Cco++, spec1, spec2);

        // Handle comparisons involving null
        if (spec1 is null && spec2 is not null) return -1;
        if (spec1 is not null && spec2 is null) return 1;
        if (spec1 is null && spec2 is null) return 0;

        var a = IsDescription(cm, spec1);
        var b = IsDescription(cm, spec2);
        var I1 = ObjectExactlyDescribedIfAny(cm, spec1);
        var I2 = ObjectExactlyDescribedIfAny(cm, spec2);

        // Law I: anything which is not an abstract description beats one which is
        {
            var aa = true;
            if (a != 0 && I1 is null) aa = false;
            var ba = true;
            if (b != 0 && I2 is null) ba = false;
            if (aa && !ba) return 1;
            if (!aa && ba) return -1;
        }

        // Law II: a specific object beats anything else
        if (I1 is not null && I2 is null) return 1;
        if (I1 is null && I2 is not null) return -1;

        if (I1 is not null)
        {
            // Law III: compare the specificity of two objects
            cm.Foundation.LogIf(ValuesModule.SpecificitiesDa, "Test %d: Comparing specificity of instances $O and $O\n",
                vm.Cco, I1, I2);
            var pref = PluginCalls.MoreSpecific(cm, I1, I2);
            if (pref != 0) return pref;
        }

        if (haveWontMix)
        {
            // Law IV: compare descriptions which are compatible
            var ev1 = a != 0 || IsValue(cm, spec1) != 0;
            var ev2 = b != 0 || IsValue(cm, spec2) != 0;
            if (Lvalues.GetStorageForm(cm, spec1) == SpecAnnot.PropertyValueNt) ev1 = false;
            if (Lvalues.GetStorageForm(cm, spec2) == SpecAnnot.PropertyValueNt) ev2 = false;
            if (ev1 && ev2)
            {
                var x = Dash.CompatibleWithDescription(cm, spec1, spec2);
                var y = Dash.CompatibleWithDescription(cm, spec2, spec1);
                if (x == KindsOps.AlwaysMatch)
                {
                    if (y == KindsOps.AlwaysMatch) return 0;
                    else return 1;
                }
                if (y == KindsOps.AlwaysMatch)
                {
                    if (x == KindsOps.AlwaysMatch) return 0;
                    else return -1;
                }
                wontMix = 1;
            }
        }

        if (a == 1 && b == 1)
        {
            return Descriptions.CompareSpecificity(cm, spec1, spec2);
        }
        else if (a == 0 && b == 0)
        {
            // Law VI: a table entry beats any other value
            var t1 = Node.Is(spec1, SpecAnnot.TableEntryNt);
            var t2 = Node.Is(spec2, SpecAnnot.TableEntryNt);
            if (t1 && !t2) return 1;
            if (!t1 && t2) return -1;
        }
        else
        {
            // Law VII: a description beats a value only if it is an object
            if (I1 is not null) { if (a == 1) return 1; else return -1; }
            else { if (a == 1) return -1; else return 1; }
        }
        return 0;
    }

    public static ParseNode? Nothing(CompilerModule cm) =>
        Lvalues.NewActualNONLOCALVARIABLE(cm, NonlocalVariables.NothingPseudoVariable(cm));

    public static ParseNode? NewUNKNOWN(CompilerModule cm, Wording W) =>
        Node.NewWithWords(cm.Syntax, NodeType.UnknownNt, W);

    public static void PerformEvaluationInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc)
    {
        ParseNode? spec;
        var r = 0;
        object? rp = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, itc!.TextSupplyingTheCase, ref r, ref rp) != 0)
            spec = (ParseNode?)rp;
        else spec = NewUNKNOWN(cm, itc.TextSupplyingTheCase);
        Dash.CheckValue(cm, spec, null);
        var K = ToKind(cm, spec);
        cm.Foundation.WriteTo(OUT, "Kind of value: %u", K);
        if (KindsBehaviour.IsQuasinumerical(cm.Kinds, K))
            cm.Foundation.WriteTo(OUT, " scaled at k=%d", KindsBehaviour.ScaleFactor(cm.Kinds, K));
        cm.Foundation.WriteTo(OUT, "\n");
    }
}
