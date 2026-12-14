// Ported from Inform 7, assertions module: Chapter 8/The Creation Predicates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public UpFamily? CallingUpFamily; // calling_up_family
    public UpFamily? IsAVarUpFamily; // is_a_var_up_family
    public UpFamily? IsAConstUpFamily; // is_a_const_up_family
    public UpFamily? IsAKindUpFamily; // is_a_kind_up_family
    public UnaryPredicate? IsAVarUp; // is_a_var_up
    public UnaryPredicate? IsAConstUp; // is_a_const_up
}

/// <summary>
/// The unary predicates which create things: "called", "is a variable", "is a constant"
/// and "is a kind" (upstream's <c>CreationPredicates::</c>).
/// </summary>
public static partial class CreationPredicates
{
    public static void Start(CompilerModule cm)
    {
        var calling = UnaryPredicateFamilies.New(cm.Calculus);
        cm.Assertions.CallingUpFamily = calling;
        calling.Methods.Add(UnaryPredicateFamilies.LogUpfMtid, (UpfLog)((self, o, up) => LogCalling(cm, self, o, up)));
        calling.Methods.Add(UnaryPredicateFamilies.TypecheckUpfMtid,
            (UpfTypecheck)((self, up, prop, vta, tck) => TypecheckCalling(cm, self, up, prop, vta, tck)));
        calling.Methods.Add(UnaryPredicateFamilies.SchemaUpfMtid,
            (UpfSchema)((self, task, up, asch, k) => SchemaCalling(cm, self, task, up, asch, k)));
        var isAVar = UnaryPredicateFamilies.New(cm.Calculus);
        cm.Assertions.IsAVarUpFamily = isAVar;
        isAVar.Methods.Add(UnaryPredicateFamilies.StockUpfMtid, (UpfStock)((self, n) => StockIsAVar(cm, self, n)));
        isAVar.Methods.Add(UnaryPredicateFamilies.LogUpfMtid, (UpfLog)((self, o, up) => LogIsAVar(cm, self, o, up)));
        var isAConst = UnaryPredicateFamilies.New(cm.Calculus);
        cm.Assertions.IsAConstUpFamily = isAConst;
        isAConst.Methods.Add(UnaryPredicateFamilies.StockUpfMtid, (UpfStock)((self, n) => StockIsAConst(cm, self, n)));
        isAConst.Methods.Add(UnaryPredicateFamilies.LogUpfMtid, (UpfLog)((self, o, up) => LogIsAConst(cm, self, o, up)));
        var isAKind = UnaryPredicateFamilies.New(cm.Calculus);
        cm.Assertions.IsAKindUpFamily = isAKind;
        isAKind.Methods.Add(UnaryPredicateFamilies.LogUpfMtid, (UpfLog)((self, o, up) => LogIsAKind(cm, self, o, up)));
        isAVar.Methods.Add(UnaryPredicateFamilies.TypecheckUpfMtid,
            (UpfTypecheck)((self, up, prop, vta, tck) => TypecheckIsAVar(cm, self, up, prop, vta, tck)));
        isAConst.Methods.Add(UnaryPredicateFamilies.TypecheckUpfMtid,
            (UpfTypecheck)((self, up, prop, vta, tck) => TypecheckIsAConst(cm, self, up, prop, vta, tck)));
        isAKind.Methods.Add(UnaryPredicateFamilies.TypecheckUpfMtid,
            (UpfTypecheck)((self, up, prop, vta, tck) => TypecheckIsAKind(cm, self, up, prop, vta, tck)));
    }

    public static int IsCallingUpAtom(CompilerModule cm, PcalcProp? prop)
    {
        if ((prop!.Element == Atoms.PredicateAtom) && (prop.Arity == 1))
        {
            var up = (UnaryPredicate)prop.Predicate!;
            if (up.Family == cm.Assertions.CallingUpFamily) return 1;
        }
        return 0;
    }

    public static Kind? WhatKindOfCalling(CompilerModule cm, PcalcProp? prop)
    {
        if ((prop is not null) && (prop.Element == Atoms.PredicateAtom) && (prop.Arity == 1))
        {
            var up = (UnaryPredicate)prop.Predicate!;
            if (up.Family == cm.Assertions.CallingUpFamily) return up.AssertKind;
        }
        return null;
    }

    public static PcalcProp? CallingUp(CompilerModule cm, Wording W, PcalcTerm t, Kind? K)
    {
        var up = UnaryPredicates.New(cm.Assertions.CallingUpFamily!);
        up.CallingName = W;
        up.AssertKind = K;
        return Atoms.UnaryPredicateNew(up, t);
    }

    public static Wording GetCallingName(CompilerModule cm, PcalcProp? prop)
    {
        if ((prop!.Element == Atoms.PredicateAtom) && (prop.Arity == 1))
        {
            var up = (UnaryPredicate)prop.Predicate!;
            if (up.Family == cm.Assertions.CallingUpFamily) return up.CallingName;
        }
        return Wordings.EmptyWording;
    }

    public static void StockIsAVar(CompilerModule cm, UpFamily? self, int n)
    {
        if (n == 1) cm.Assertions.IsAVarUp = UnaryPredicates.New(cm.Assertions.IsAVarUpFamily!);
    }

    public static void StockIsAConst(CompilerModule cm, UpFamily? self, int n)
    {
        if (n == 1) cm.Assertions.IsAConstUp = UnaryPredicates.New(cm.Assertions.IsAConstUpFamily!);
    }

    public static PcalcProp? IsAVarUp(CompilerModule cm, PcalcTerm t) =>
        Atoms.UnaryPredicateNew(cm.Assertions.IsAVarUp, t);

    public static PcalcProp? IsAConstUp(CompilerModule cm, PcalcTerm t) =>
        Atoms.UnaryPredicateNew(cm.Assertions.IsAConstUp, t);

    public static PcalcProp? IsAKindUp(CompilerModule cm, PcalcTerm t, Kind? K)
    {
        var up = UnaryPredicates.New(cm.Assertions.IsAKindUpFamily!);
        up.AssertKind = K;
        return Atoms.UnaryPredicateNew(up, t);
    }

    public static Kind? WhatKind(CompilerModule cm, PcalcProp? prop)
    {
        if ((prop is not null) && (prop.Element == Atoms.PredicateAtom) && (prop.Arity == 1))
        {
            var up = (UnaryPredicate)prop.Predicate!;
            if (up.Family == cm.Assertions.IsAKindUpFamily) return up.AssertKind;
        }
        return null;
    }

    public static int TypecheckCalling(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop,
        VariableTypeAssignment? vta, TcProblemKit? tck) => Quiddity.Kinds.Kinds.AlwaysMatch;

    public static int TypecheckIsAVar(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop,
        VariableTypeAssignment? vta, TcProblemKit? tck) => Quiddity.Kinds.Kinds.AlwaysMatch;

    public static int TypecheckIsAConst(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop,
        VariableTypeAssignment? vta, TcProblemKit? tck) => Quiddity.Kinds.Kinds.AlwaysMatch;

    public static int TypecheckIsAKind(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop,
        VariableTypeAssignment? vta, TcProblemKit? tck)
    {
        var actuallyFind = TypecheckPropositions.KindOfTerm(cm.Calculus, ref prop!.Terms[0], vta!, tck!);
        if (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, actuallyFind, cm.Kinds.KObject) == Quiddity.Kinds.Kinds.NeverMatch)
            InternalErrorException.Raise("is_a_kind predicate misapplied", "inform7/assertions-module/Chapter 8/The Creation Predicates.w", 146);
        return Quiddity.Kinds.Kinds.AlwaysMatch;
    }

    public static void SchemaCalling(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up,
        AnnotatedI6Schema? asch, Kind? K)
    {
        switch (task)
        {
            case BinaryPredicateFamilies.TestAtomTask:
                Schemas.Modify(cm.Calculus, asch!.Schema!, "(%L=(*1), true)",
                    LocalVariables.EnsureCalling(cm, up!.CallingName, up.AssertKind));
                break;
            default:
                asch!.Schema = null;
                break;
        }
    }

    public static void LogCalling(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up)
    {
        cm.Foundation.WriteTo(OUT, "called='%W'", up!.CallingName);
        if (up.AssertKind is not null) cm.Foundation.WriteTo(OUT, ":%u", up.AssertKind);
    }

    public static void LogIsAVar(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        cm.Foundation.WriteTo(OUT, "is-a-var");

    public static void LogIsAConst(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        cm.Foundation.WriteTo(OUT, "is-a-const");

    public static void LogIsAKind(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up)
    {
        cm.Foundation.WriteTo(OUT, "is-a-kind");
        if (up!.AssertKind is not null) cm.Foundation.WriteTo(OUT, "=%u", up.AssertKind);
    }

    public static int ContainsCallings(CompilerModule cm, PcalcProp? prop)
    {
        for (var p = prop; p is not null; p = p.Next)
            if (IsCallingUpAtom(cm, p) != 0)
                return 1;
        return 0;
    }
}
