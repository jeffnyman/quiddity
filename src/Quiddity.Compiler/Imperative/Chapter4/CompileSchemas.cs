// Ported from Inform 7, imperative module: Chapter 4/Compile Schemas.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Imperative;

/// <summary>
/// Upstream's <c>i6s_emission_state</c>. Upstream holds pointers to the two terms,
/// either of which can be null; here they are boxes, which the callers fill from
/// their own terms and copy back afterwards (see <see cref="CompileSchemas"/>).
/// </summary>
public sealed class I6sEmissionState
{
    public PcalcTermBox?[] OpsTermwise = new PcalcTermBox?[2];
    public object?[] OpsTermwiseOpaque = new object?[2];
    public Action<CompilerModule, object?>? OpaqueTermCompiler;
    public int ByRef;
}

public sealed partial class ImperativeModule
{
    public Rule? RuleToWhichThisIsAResponse; // rule_to_which_this_is_a_response
    public int ResponseMarkerWithinThatRule = -1; // response_marker_within_that_rule
}

/// <summary>
/// Upstream's <c>CompileSchemas::</c>. Upstream passes the terms as pointers, any of
/// which may be null, and writes the kind found in type-checking back through them.
/// The primary forms here take <see cref="PcalcTermBox"/>es (null for upstream's
/// null pointer); the <c>ref</c> forms box two terms, compile, and copy the boxes
/// back, as upstream's write through the pointers would.
/// </summary>
public static partial class CompileSchemas
{
    public static void FromTermsInVoidContext(CompilerModule cm, I6Schema? sch, PcalcTermBox? pt1, PcalcTermBox? pt2) =>
        SchEmitInner(cm, sch, pt1, pt2, null, null, null, 1);

    public static void FromTermsInValContext(CompilerModule cm, I6Schema? sch, PcalcTermBox? pt1, PcalcTermBox? pt2) =>
        SchEmitInner(cm, sch, pt1, pt2, null, null, null, 0);

    public static void FromTermsInVoidContext(CompilerModule cm, I6Schema? sch, ref PcalcTerm pt1, ref PcalcTerm pt2)
    {
        var b1 = new PcalcTermBox(pt1);
        var b2 = new PcalcTermBox(pt2);
        FromTermsInVoidContext(cm, sch, b1, b2);
        pt1 = b1.Term;
        pt2 = b2.Term;
    }

    public static void FromTermsInValContext(CompilerModule cm, I6Schema? sch, ref PcalcTerm pt1, ref PcalcTerm pt2)
    {
        var b1 = new PcalcTermBox(pt1);
        var b2 = new PcalcTermBox(pt2);
        FromTermsInValContext(cm, sch, b1, b2);
        pt1 = b1.Term;
        pt2 = b2.Term;
    }

    public static void WithCallbacksInValContext(CompilerModule cm, I6Schema? sch, object? opaque1, object? opaque2,
        Action<CompilerModule, object?>? f) =>
        SchEmitInner(cm, sch, null, null, opaque1, opaque2, f, 0);

    public static void FromLocalVariablesInVoidContext(CompilerModule cm, I6Schema? sch, LocalVariable? v1, LocalVariable? v2)
    {
        var pt1 = Terms.NewConstant(Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, v1));
        var pt2 = Terms.NewConstant(Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, v2));
        FromTermsInVoidContext(cm, sch, ref pt1, ref pt2);
    }

    public static void FromLocalVariablesInValContext(CompilerModule cm, I6Schema? sch, LocalVariable? v1, LocalVariable? v2)
    {
        var pt1 = Terms.NewConstant(Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, v1));
        var pt2 = Terms.NewConstant(Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, v2));
        FromTermsInValContext(cm, sch, ref pt1, ref pt2);
    }

    public static void FromAnnotatedSchema(CompilerModule cm, AnnotatedI6Schema? asch)
    {
        if (asch!.NegateSchema)
        {
            EmitCode.Inv(cm, Primitives.NotBip);
            EmitCode.Down(cm);
        }
        FromTermsInVoidContext(cm, asch.Schema, ref asch.Pt0, ref asch.Pt1);
        if (asch.NegateSchema)
            EmitCode.Up(cm);
    }

    public static void SchEmitInner(CompilerModule cm, I6Schema? sch, PcalcTermBox? pt1, PcalcTermBox? pt2,
        object? opaque1, object? opaque2, Action<CompilerModule, object?>? f, int voidContext)
    {
        var ems = new I6sEmissionState();
        if (pt1 is not null && pt1.Term.Constant is not null && pt1.Term.TermCheckedAsKind is null)
            pt1.Term.TermCheckedAsKind = Specifications.ToKind(cm, pt1.Term.Constant);
        if (pt2 is not null && pt2.Term.Constant is not null && pt2.Term.TermCheckedAsKind is null)
            pt2.Term.TermCheckedAsKind = Specifications.ToKind(cm, pt2.Term.Constant);
        ems.OpsTermwise[0] = pt1;
        ems.OpsTermwise[1] = pt2;
        ems.OpsTermwiseOpaque[0] = opaque1;
        ems.OpsTermwiseOpaque[1] = opaque2;
        ems.OpaqueTermCompiler = f;
        var compiled = (InterSchema)sch!.Compiled!;
        ems.ByRef = compiled.DereferenceMode ? 1 : 0;
        var VH = Holsters.New(voidContext != 0 ? Holsters.InterVoidVhmode : Holsters.InterValVhmode);
        EmitInterSchemas.Emit(Emit.Tree(cm), VH, compiled, IdentifierFinders.CommonNamesOnly(),
            (vh, t, s, primCat, argL) => FromSchemaToken(cm, vh, t, s, primCat, argL), null, ems);
        cm.Building.Schemas.Errors.InternalErrorOnSchemaErrors(compiled);
    }

    /// <summary>Compiles a <c>*1</c>, <c>*2</c> or <c>*&amp;</c> token.</summary>
    public static void FromSchemaToken(CompilerModule cm, ValueHolster? VH, InterSchemaToken? t, object? emsS, int primCat,
        TextStream? argL)
    {
        var ems = (I6sEmissionState)emsS!;
        var m = t!.InlineModifiers;
        var byReference = (m & Tokenisation.ByReferenceIssbm) != 0 ? 1 : ems.ByRef;
        if (t.InlineCommand == InterSchemas.SubstituteIsinc)
        {
            // Substitute a term
            var N = t.ConstantNumber;
            if (N < 0 || N >= 2) InternalErrorException.Raise("schemas are currently limited to *1 and *2", "inform7/imperative-module/Chapter 4/Compile Schemas.w", 126);
            var self = ems.OpsTermwise[N];
            var other = ems.OpsTermwise[1 - N];
            var im = cm.Imperative;
            var R = im.RuleToWhichThisIsAResponse;
            var M = im.ResponseMarkerWithinThatRule;
            if (other is not null &&
                (m & Tokenisation.AdoptLocalStackFrameIssbm) != 0 &&
                Rvalues.IsCONSTANTOfKind(cm, other.Term.Constant, cm.Kinds.KResponse) != 0)
            {
                im.RuleToWhichThisIsAResponse = Rvalues.ToRule(cm, other.Term.Constant);
                im.ResponseMarkerWithinThatRule = Rvalues.ToResponseMarker(cm, other.Term.Constant);
            }
            Kind? K = null;
            if (other is not null && (m & Tokenisation.CastToKindOfOtherTermIssbm) != 0)
                K = other.Term.TermCheckedAsKind;
            if (ems.OpaqueTermCompiler is not null)
                ems.OpaqueTermCompiler(cm, ems.OpsTermwiseOpaque[N]);
            else
                CompileTermOfToken(cm, self, m, K, byReference);
            im.RuleToWhichThisIsAResponse = R;
            im.ResponseMarkerWithinThatRule = M;
        }
        else if (t.InlineCommand == InterSchemas.CombineIsinc)
        {
            // Combine terms
            if (ems.OpaqueTermCompiler is not null) InternalErrorException.Raise("'*&' can't be compiled opaquely", "inform7/imperative-module/Chapter 4/Compile Schemas.w", 150);
            var emitWithoutCombination = true;
            var pt0 = ems.OpsTermwise[0];
            var pt1 = ems.OpsTermwise[1];
            if (pt0 is not null && pt1 is not null)
            {
                var relnK = pt0.Term.TermCheckedAsKind;
                var combK = pt1.Term.TermCheckedAsKind;
                if (QKinds.GetConstruct(relnK) == cm.Kinds.ConRelation &&
                    QKinds.GetConstruct(combK) == cm.Kinds.ConCombination)
                {
                    QKinds.BinaryConstructionMaterial(relnK, out var reqA, out var reqB);
                    ParseNode? specA = null, specB = null;
                    Rvalues.ToPair(cm, pt1.Term.Constant, ref specA, ref specB);
                    if (ems.ByRef != 0) CompileValues.ToCodeValOfKind(cm, specA, reqA);
                    else CompileValues.ToFreshCodeValOfKind(cm, specA, reqA);
                    if (ems.ByRef != 0) CompileValues.ToCodeValOfKind(cm, specB, reqB);
                    else CompileValues.ToFreshCodeValOfKind(cm, specB, reqB);
                    emitWithoutCombination = false;
                }
            }
            if (emitWithoutCombination)
            {
                CompileTermOfToken(cm, pt1, m, null, byReference);
                EmitCode.ValNumber(cm, 0);
            }
        }
        else InternalErrorException.Raise("unimplemented command in schema", "inform7/imperative-module/Chapter 4/Compile Schemas.w", 117);
    }

    public static void CompileTermOfToken(CompilerModule cm, PcalcTermBox? pt, int m, Kind? castTo, int byReference)
    {
        if (pt is null) InternalErrorException.Raise("no term", "inform7/imperative-module/Chapter 4/Compile Schemas.w", 182);
        if ((m & Tokenisation.GiveKindIdIssbm) != 0)
        {
            RTKindIDs.EmitWeakIDAsVal(cm, pt!.Term.TermCheckedAsKind);
            return;
        }
        if ((m & Tokenisation.GiveComparisonRoutineIssbm) != 0)
        {
            InterName? cr;
            if (pt!.Term.TermCheckedAsKind is not null)
                cr = RTKindConstructors.ComparisonFnIname(cm, pt.Term.TermCheckedAsKind);
            else
                cr = Hierarchy.Find(cm, KitHierarchy.SignedcompareHl);
            EmitCode.ValIname(cm, cm.Kinds.KValue, cr);
            return;
        }
        var storageMode = ImperativeModule.CompileLvalueAsRvalue;
        if ((m & Tokenisation.LvalueContextIssbm) != 0) storageMode = ImperativeModule.CompileLvalueAsLvalue;
        if ((m & Tokenisation.StorageAsFunctionIssbm) != 0) storageMode = ImperativeModule.CompileLvalueAsFunction;
        var cpt = pt!.Term;
        if ((m & Tokenisation.DereferencePropertyIssbm) != 0 &&
            Node.Is(cpt.Constant, (uint)CoreModule.ConstantNt) &&
            QKinds.GetConstruct(Specifications.ToKind(cm, cpt.Constant)) == cm.Kinds.ConProperty)
            cpt = Terms.NewConstant(
                Lvalues.NewPROPERTYVALUE(cm,
                    Node.Duplicate(cpt.Constant!), Rvalues.NewSelfObjectConstant(cm)));
        if (storageMode != ImperativeModule.CompileLvalueAsRvalue &&
            cpt.Constant is not null && Lvalues.IsLvalue(cm, cpt.Constant) != 0)
        {
            var VH = Holsters.New(Holsters.InterValVhmode);
            CompileLvalues.CompileInMode(cm, VH, cpt.Constant, storageMode);
        }
        else
        {
            CompileTerm(cm, cpt, castTo, byReference);
        }
    }

    public static void CompileTerm(CompilerModule cm, PcalcTerm pt, Kind? K, int byReference)
    {
        if (pt.Variable >= 0)
        {
            var lvar = LocalVariables.FindPcalcVar(cm, pt.Variable);
            if (lvar is null)
            {
                cm.Foundation.Log("var is %d\n", pt.Variable);
                InternalErrorException.Raise("no local exists which corresponds to calculus variable", "inform7/imperative-module/Chapter 4/Compile Schemas.w", 240);
            }
            var lvarS = LocalVariables.Declare(cm, lvar);
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, lvarS);
            return;
        }
        if (pt.Constant is not null)
        {
            if (pt.Cinder >= 0)
            {
                var lvar = Cinders.FindCinderVar(cm, pt.Cinder);
                if (lvar is null) InternalErrorException.Raise("absent calculus variable", "inform7/imperative-module/Chapter 4/Compile Schemas.w", 257);
                var lvarS = LocalVariables.Declare(cm, lvar);
                EmitCode.ValSymbol(cm, cm.Kinds.KValue, lvarS);
            }
            else
            {
                if (Specifications.IsPhrasal(cm, pt.Constant) != 0) Dash.CheckValue(cm, pt.Constant, null);
                if (byReference != 0) CompileValues.ToCodeValOfKind(cm, pt.Constant, K);
                else CompileValues.ToFreshCodeValOfKind(cm, pt.Constant, K);
            }
            return;
        }
        if (pt.Function is not null)
        {
            var bp = pt.Function.Bp;
            var fn = BinaryPredicates.GetTermAsFnOfOther(bp, 1 - pt.Function.FromTerm);
            if (fn is null) InternalErrorException.Raise("function of non-functional predicate", "inform7/imperative-module/Chapter 4/Compile Schemas.w", 273);
            var box = new PcalcTermBox(pt.Function.FnOf);
            FromTermsInValContext(cm, fn, box, null);
            pt.Function.FnOf = box.Term;
            return;
        }
        InternalErrorException.Raise("Broken pcalc term", "inform7/imperative-module/Chapter 4/Compile Schemas.w", 230);
    }
}
