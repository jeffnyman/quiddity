// Ported from Inform 7, if module: Chapter 4/Explicit Actions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>explicit_action</c>.</summary>
public sealed class ExplicitAction
{
    public int Request;
    public ActionName? Action;
    public ParseNode? Actor;
    public ParseNode? FirstNoun;
    public ParseNode? SecondNoun;
    public ActionPattern? AsDescribed;
}

public sealed partial class IFModule
{
    public const int UnderspecificEaFailure = 1; // UNDERSPECIFIC_EA_FAILURE
    public const int OverspecificEaFailure = 2; // OVERSPECIFIC_EA_FAILURE
}

public static partial class ExplicitActions
{
    public static ExplicitAction? FromActionPattern(CompilerModule cm, ActionPattern? ap, ref int reason)
    {
        if (ApUnderspecific(cm, ap) != 0) { reason = IFModule.UnderspecificEaFailure; return null; }
        if (ApOverspecific(cm, ap) != 0) { reason = IFModule.OverspecificEaFailure; return null; }
        reason = 0;
        var ea = new ExplicitAction
        {
            Action = ActionNameLists.GetTheOneTrueAction(cm, ap!.ActionList),
            Request = APClauses.IsRequest(cm, ap),
            Actor = APClauses.Spec(cm, ap, IFModule.ActorApClause),
            FirstNoun = APClauses.Spec(cm, ap, IFModule.NounApClause),
            SecondNoun = APClauses.Spec(cm, ap, IFModule.SecondApClause),
            AsDescribed = ap,
        };
        return ea;
    }

    public static int ApUnderspecific(CompilerModule cm, ActionPattern? ap)
    {
        var an = ActionPatterns.SinglePositiveAction(cm, ap);
        if (an is null) return 1;
        if (IfActionSemantics.MustHaveNoun(cm, an) != 0 &&
            APClauses.Spec(cm, ap, IFModule.NounApClause) is null) return 1;
        if (IfActionSemantics.MustHaveSecond(cm, an) != 0 &&
            APClauses.Spec(cm, ap, IFModule.SecondApClause) is null) return 1;
        if (IfActionSemantics.CanHaveNoun(cm, an) != 0 &&
            ClauseUnspecific(cm, ap, IFModule.NounApClause) != 0) return 1;
        if (IfActionSemantics.CanHaveSecond(cm, an) != 0 &&
            ClauseUnspecific(cm, ap, IFModule.SecondApClause) != 0) return 1;
        if (ClauseUnspecific(cm, ap, IFModule.ActorApClause) != 0) return 1;
        if (APClauses.ActorIsAnyoneExceptPlayer(cm, ap) != 0) return 1;
        return 0;
    }

    public static int ClauseUnspecific(CompilerModule cm, ActionPattern? ap, int C)
    {
        var spec = APClauses.Spec(cm, ap, C);
        if (spec is null) return 0;
        if (Specifications.IsDescription(cm, spec) == 0) return 0;
        return 1;
    }

    public static int ApOverspecific(CompilerModule cm, ActionPattern? ap)
    {
        for (var apoc = ap?.ApClauses; apoc is not null; apoc = apoc.Next)
            if (APClauses.Aspect(cm, apoc) != IFModule.PrimaryApca && apoc.ClauseSpec is not null)
                return 1;
        if (ap!.Duration is not null) return 1;
        return 0;
    }
}
