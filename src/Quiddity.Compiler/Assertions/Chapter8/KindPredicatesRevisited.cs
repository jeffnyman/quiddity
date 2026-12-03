// Ported from Inform 7, assertions module: Chapter 8/Kind Predicates Revisited.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public int SuppressC14CantChangeKind; // suppress_C14CantChangeKind
}

/// <summary>
/// The parts of the behavior of kind predicates which the calculus module cannot
/// supply for itself (upstream's <c>KindPredicatesRevisited::</c>).
/// </summary>
public static partial class KindPredicatesRevisited
{
    public static void Start(CompilerModule cm)
    {
        var f = cm.Calculus.KindUpFamily;
        f.Methods.Add(UnaryPredicateFamilies.TypecheckUpfMtid,
            (UpfTypecheck)((self, up, prop, vta, tck) => Typecheck(cm, self, up, prop, vta, tck)));
        f.Methods.Add(UnaryPredicateFamilies.AssertUpfMtid,
            (UpfAssert)((self, up, nowNegated, pl) => Assert(cm, self, up, nowNegated, pl)));
        f.Methods.Add(UnaryPredicateFamilies.SchemaUpfMtid,
            (UpfSchema)((self, task, up, asch, k) => GetSchema(cm, self, task, up, asch, k)));
    }

    public static int Typecheck(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop,
        VariableTypeAssignment? vta, TcProblemKit? tck)
    {
        var needToFind = up!.AssertKind;
        if (KindsBehaviour.IsObject(cm.Kinds, needToFind)) needToFind = cm.Kinds.KObject;
        var actuallyFind = TypecheckPropositions.KindOfTerm(cm.Calculus, ref prop!.Terms[0], vta!, tck!);
        if (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, actuallyFind, needToFind) == Quiddity.Kinds.Kinds.NeverMatch)
        {
            if (tck!.LogToI6Text)
                cm.Foundation.Log("Term $0 is %u not %u\n", new PcalcTermBox(prop.Terms[0]), actuallyFind, needToFind);
            TypecheckPropositions.IssueKindTypecheckError(cm.Calculus, actuallyFind, needToFind, tck, prop);
            return Quiddity.Kinds.Kinds.NeverMatch;
        }
        return Quiddity.Kinds.Kinds.AlwaysMatch;
    }

    public static void Assert(CompilerModule cm, UpFamily? self, UnaryPredicate? up, int nowNegated, PcalcProp? pl)
    {
        if (nowNegated != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_CantAssertNonKind", "inform7/assertions-module/Chapter 8/Kind Predicates Revisited.w", 59),
                "that seems to say what kind something doesn't have",
                "which is too vague. You must say what kind it does have.");
            return;
        }
        var subj = Quiddity.Compiler.Knowledge.Assert.SubjectOfTerm(cm, pl!.Terms[0]);
        var ox = InstanceSubjects.ToObjectInstance(cm, subj);
        if (ox is not null) Instances.SetKind(cm, ox, up!.AssertKind);
        else
        {
            var K = KindSubjects.ToKind(cm, subj);
            if (K is not null) Quiddity.Kinds.Kinds.MakeSubkind(cm.Kinds, K, up!.AssertKind);
        }
    }

    public static void GetSchema(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up,
        AnnotatedI6Schema? asch, Kind? K)
    {
        switch (task)
        {
            case BinaryPredicateFamilies.TestAtomTask:
                if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, up!.AssertKind))
                    Schemas.Modify(cm.Calculus, asch!.Schema!, "*1 ofclass %n",
                        RTKindDeclarations.Iname(cm, up.AssertKind));
                else
                {
                    if ((Quiddity.Kinds.Kinds.GetConstruct(up.AssertKind) == cm.Kinds.ConListOf) &&
                        (cm.Foundation.Errors.ProblemCount == 0))
                    {
                        var EK = Quiddity.Kinds.Kinds.UnaryConstructionMaterial(up.AssertKind);
                        if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, EK))
                        {
                            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                            CoreProblems.QuoteKind(cm, 2, up.AssertKind);
                            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                                new Sigil("PM_CantCheckListContents", "inform7/assertions-module/Chapter 8/Kind Predicates Revisited.w", 98));
                            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                                "In %1, you use a list which might or might not match a " +
                                "definition requiring %2. But there's no efficient way to " +
                                "tell during play whether the list actually contains that, " +
                                "without laboriously checking every entry. Because " +
                                "in general this would be a bad idea, this usage is " +
                                "not allowed.");
                            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                        }
                    }
                    Schemas.Modify(cm.Calculus, asch!.Schema!, "true");
                }
                break;
            case BinaryPredicateFamilies.NowAtomTrueTask:
            case BinaryPredicateFamilies.NowAtomFalseTask:
                if (cm.Assertions.SuppressC14CantChangeKind == 0)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_CantChangeKind", "inform7/assertions-module/Chapter 8/Kind Predicates Revisited.w", 116),
                        "the kind of something is fixed",
                        "and cannot be changed during play with a 'now'.");
                    asch!.Schema = null;
                }
                else Schemas.Modify(cm.Calculus, asch!.Schema!, " ");
                break;
        }
    }
}
