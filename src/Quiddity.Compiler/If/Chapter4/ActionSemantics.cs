// Ported from Inform 7, if module: Chapter 4/Action Semantics.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>action_semantics</c>.</summary>
public sealed class ActionSemantics
{
    public int OutOfWorld;
    public int RequiresLight;
    public int MinParameters;
    public int MaxParameters;
    public int NounAccess;
    public int SecondAccess;
    public Kind? NounKind;
    public Kind? SecondKind;
}

public static partial class IfActionSemantics
{
    // Upstream's access codes, defined in the pipeline module's Chapter 5/Actions.w.
    public const int UnrestrictedAccess = 1; // UNRESTRICTED_ACCESS
    public const int DoesntRequireAccess = 2; // DOESNT_REQUIRE_ACCESS
    public const int RequiresAccess = 3; // REQUIRES_ACCESS
    public const int RequiresPossession = 4; // REQUIRES_POSSESSION

    public static ActionSemantics? Default(CompilerModule cm) =>
        new ActionSemantics
        {
            OutOfWorld = 0,
            RequiresLight = 0,
            MinParameters = 0,
            MaxParameters = 0,
            NounKind = cm.Kinds.KObject,
            NounAccess = UnrestrictedAccess,
            SecondKind = cm.Kinds.KObject,
            SecondAccess = UnrestrictedAccess,
        };

    public static void GiveActionAnOptionalNoun(CompilerModule cm, ActionName? an, int acc, Kind? K)
    {
        an!.Semantics.MinParameters = 0;
        an.Semantics.MaxParameters = 1;
        an.Semantics.NounAccess = acc;
        an.Semantics.NounKind = K;
    }

    public static void GiveActionOneNoun(CompilerModule cm, ActionName? an, int acc, Kind? K)
    {
        an!.Semantics.MinParameters = 1;
        an.Semantics.MaxParameters = 1;
        an.Semantics.NounAccess = acc;
        an.Semantics.NounKind = K;
    }

    public static void GiveActionTwoNouns(CompilerModule cm, ActionName? an, int acc1, Kind? K1, int acc2, Kind? K2)
    {
        an!.Semantics.MinParameters = 2;
        an.Semantics.MaxParameters = 2;
        an.Semantics.NounAccess = acc1;
        an.Semantics.NounKind = K1;
        an.Semantics.SecondAccess = acc2;
        an.Semantics.SecondKind = K2;
        if (!KindsBehaviour.IsObject(cm.Kinds, K1) && !KindsBehaviour.IsObject(cm.Kinds, K2))
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                ActionsSigils.P("PM_ActionBothValues", "Action Semantics.w", 72),
                "this action definition asks to have a single action apply " +
                "to two different things which are not objects",
                "and unfortunately a fundamental restriction is that an " +
                "action can apply to two objects, or one object and one " +
                "value, but not to two values. Sorry about that.");
    }

    public static void MakeActionOutOfWorld(CompilerModule cm, ActionName? an) => an!.Semantics.OutOfWorld = 1;

    public static void MakeActionRequireLight(CompilerModule cm, ActionName? an) => an!.Semantics.RequiresLight = 1;

    public static int CanHaveNoun(CompilerModule cm, ActionName? an) => an!.Semantics.MaxParameters >= 1 ? 1 : 0;

    public static int CanHaveSecond(CompilerModule cm, ActionName? an) => an!.Semantics.MaxParameters >= 2 ? 1 : 0;

    public static int MustHaveNoun(CompilerModule cm, ActionName? an) => an!.Semantics.MinParameters >= 1 ? 1 : 0;

    public static int MustHaveSecond(CompilerModule cm, ActionName? an) => an!.Semantics.MinParameters >= 2 ? 1 : 0;

    public static int MaxParameters(CompilerModule cm, ActionName? an) => an!.Semantics.MaxParameters;

    public static int RequiresLight(CompilerModule cm, ActionName? an) => an!.Semantics.RequiresLight != 0 ? 1 : 0;

    public static int IsOutOfWorld(CompilerModule cm, ActionName? an) => an!.Semantics.OutOfWorld != 0 ? 1 : 0;

    public static int NounAccess(CompilerModule cm, ActionName? an) => an!.Semantics.NounAccess;

    public static int SecondAccess(CompilerModule cm, ActionName? an) => an!.Semantics.SecondAccess;

    public static Kind? KindOfNoun(CompilerModule cm, ActionName? an) => an!.Semantics.NounKind;

    public static Kind? KindOfSecond(CompilerModule cm, ActionName? an) => an!.Semantics.SecondKind;

    public static void CheckValidApplication(CompilerModule cm, ActionName? an, int nounsSupplied, Kind?[] nounKinds)
    {
        var possible = an!.Semantics.MaxParameters;
        if (nounsSupplied > possible)
        {
            string failedOn;
            switch (possible)
            {
                case 0:
                    failedOn =
                        "this action applies to nothing, but you have provided " +
                        "material in square brackets which expands to something";
                    break;
                case 1:
                    failedOn =
                        "this action applies to just one thing, but you have " +
                        "put more than one thing in square brackets";
                    break;
                default:
                    failedOn =
                        "this action applies to two things, the maximum possible, " +
                        "but you have put more than two in square brackets";
                    break;
            }
            ActionProblem(cm, an, failedOn);
            return;
        }
        if (nounsSupplied >= 1)
        {
            switch (NounAccess(cm, an))
            {
                case UnrestrictedAccess:
                    {
                        var suppliedKind = nounKinds[0];
                        var desiredKind = KindOfNoun(cm, an);
                        if (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, suppliedKind, desiredKind)
                            != Quiddity.Kinds.Kinds.AlwaysMatch)
                        {
                            ActionProblem(cm, an,
                                "the thing you suggest this action should act on " +
                                "has the wrong kind of value");
                            return;
                        }
                        break;
                    }
                case RequiresAccess:
                case RequiresPossession:
                case DoesntRequireAccess:
                    if (!KindsBehaviour.IsObject(cm.Kinds, nounKinds[0]))
                    {
                        ActionProblem(cm, an,
                            "the thing you suggest this action should act on " +
                            "is not an object at all");
                        return;
                    }
                    break;
            }
        }
        if (nounsSupplied >= 2)
        {
            switch (SecondAccess(cm, an))
            {
                case UnrestrictedAccess:
                    {
                        var suppliedKind = nounKinds[1];
                        var desiredKind = KindOfSecond(cm, an);
                        if (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, suppliedKind, desiredKind)
                            != Quiddity.Kinds.Kinds.AlwaysMatch)
                        {
                            ActionProblem(cm, an,
                                "the second thing you suggest this action should act on " +
                                "has the wrong kind of value");
                            return;
                        }
                        break;
                    }
                case RequiresAccess:
                case RequiresPossession:
                case DoesntRequireAccess:
                    if (!KindsBehaviour.IsObject(cm.Kinds, nounKinds[1]))
                    {
                        ActionProblem(cm, an,
                            "the second thing you suggest this action should act on " +
                            "is not an object at all");
                        return;
                    }
                    break;
            }
        }
    }

    // Upstream's "Produce the action mismatch problem".
    private static void ActionProblem(CompilerModule cm, ActionName an, string failedOn)
    {
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        if (an.CompilationData.DesignersSpecification is null)
            Quiddity.Problems.Problems.QuoteText(pm, 2, "<none given>");
        else
            Quiddity.Problems.Problems.QuoteWording(pm, 2,
                Node.GetText(an.CompilationData.DesignersSpecification));
        Quiddity.Problems.Problems.QuoteWording(pm, 3, ActionNameNames.Tensed(cm, an, Lcon.IsTense));
        Quiddity.Problems.Problems.QuoteText(pm, 4, failedOn);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
            ActionsSigils.P("PM_GrammarMismatchesAction", "Action Semantics.w", 234));
        Quiddity.Problems.Problems.IssueProblemSegment(pm, "The grammar you give in %1 is not compatible " +
            "with the %3 action (defined as '%2') - %4.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }

    public static int CanBeCompiledInPastTense(CompilerModule cm, ActionName? an)
    {
        if (CanHaveSecond(cm, an) != 0) return 0;
        if (CanHaveNoun(cm, an) != 0 &&
            !KindsBehaviour.IsObject(cm.Kinds, KindOfNoun(cm, an)))
            return 0;
        return 1;
    }
}
