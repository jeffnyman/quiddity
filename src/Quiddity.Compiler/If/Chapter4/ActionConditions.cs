// Ported from Inform 7, if module: Chapter 4/Action Conditions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

using NA = Quiddity.Compiler.Assertions.AssertionsNodeAnnotations;

public static partial class AConditions
{
    public static ParseNode? NewActionTESTVALUE(CompilerModule cm, ActionPattern? ap, Wording W)
    {
        if (ap is null) InternalErrorException.Raise("null action pattern", "inform7/if-module/Chapter 4/Action Conditions.w", 24);
        var spec = Node.NewWithWords(cm.Syntax, (uint)CoreModule.TestValueNt, W);
        spec.Down = ARvalues.FromActionPattern(cm, ap);
        Node.SetText(spec.Down, W);
        return spec;
    }

    public static ParseNode? NewPastActionTESTVALUE(CompilerModule cm, ActionPattern? ap, Wording W)
    {
        var spec = NewActionTESTVALUE(cm, ap, W);
        if (ActionPatterns.MakesCallings(cm, ap) != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                ActionsSigils.P("PM_PastActionCalled", "Action Conditions.w", 34),
                "a description of an action cannot both refer to past history and also " +
                "use '(called ...)'",
                "because that would require Inform in general to remember too much " +
                "information about past events.");
        }
        else
        {
            spec = Conditions.AttachTense(cm, spec, Lcon.HasbeenTense);
        }
        return spec;
    }

    public static int IsActionTESTVALUE(CompilerModule cm, ParseNode? spec)
    {
        if (Node.Is(spec, (uint)CoreModule.TestValueNt) &&
            (ARvalues.ToActionPattern(cm, spec!.Down) is not null ||
             ARvalues.ToExplicitAction(cm, spec.Down) is not null)) return 1;
        return 0;
    }

    public static ParseNode? GerundFromTESTVALUE(CompilerModule cm, ParseNode? spec)
    {
        if (IsActionTESTVALUE(cm, spec) == 0)
            InternalErrorException.Raise("gerund improperly extracted", "inform7/if-module/Chapter 4/Action Conditions.w", 58);
        return spec!.Down;
    }

    public static ActionPattern? PatternFromActionTESTVALUE(CompilerModule cm, ParseNode? spec)
    {
        if (IsActionTESTVALUE(cm, spec) != 0)
        {
            var gerund = GerundFromTESTVALUE(cm, spec);
            var ap = ARvalues.ToActionPattern(cm, gerund);
            if (ap is null)
            {
                var ea = NA.ConstantExplicitAction.Get(gerund);
                if (ea is not null) ap = ea.AsDescribed;
            }
            return ap;
        }
        return null;
    }

    public static int CompileCondition(CompilerModule cm, ValueHolster? VH, ParseNode? spec)
    {
        if (IsActionTESTVALUE(cm, spec) != 0)
        {
            var ap = PatternFromActionTESTVALUE(cm, spec);
            RTActionPatterns.CompilePatternMatch(cm, ap);
            return 1;
        }
        return 0;
    }
}
