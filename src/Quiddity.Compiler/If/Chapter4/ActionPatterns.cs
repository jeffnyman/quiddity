// Ported from Inform 7, if module: Chapter 4/Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>action_pattern</c>.</summary>
public sealed class ActionPattern
{
    public Wording TextOfPattern;
    public ActionNameList? ActionList;
    public Kind? ParameterKind;
    public ApClause? ApClauses;
    public TimePeriod? Duration;
}

public static partial class ActionPatterns
{
    public static ActionPattern? New(CompilerModule cm, Wording W) =>
        new ActionPattern
        {
            ApClauses = null,
            TextOfPattern = W,
            ActionList = null,
            ParameterKind = null,
            Duration = null,
        };

    public static void Log(CompilerModule cm, ActionPattern? ap) => Write(cm, cm.Foundation.DebugLog, ap);

    public static void Write(CompilerModule cm, TextStream? OUT, ActionPattern? ap)
    {
        if (ap is null) cm.Foundation.WriteTo(OUT, "<null-ap>");
        else if (ap.ParameterKind is not null)
        {
            cm.Foundation.WriteTo(OUT, "<parametric: ");
            APClauses.Write(cm, OUT, ap);
            cm.Foundation.WriteTo(OUT, ">");
        }
        else
        {
            cm.Foundation.WriteTo(OUT, "<action-based: ");
            if (ap.ActionList is null) cm.Foundation.WriteTo(OUT, "unspecified");
            // Upstream writes the list to the debugging log, not to OUT.
            else ActionNameLists.LogBriefly(cm, ap.ActionList);
            if (ap.ApClauses is not null) { cm.Foundation.WriteTo(OUT, " * "); APClauses.Write(cm, OUT, ap); }
            if (ap.Duration is not null) { cm.Foundation.WriteTo(OUT, " * duration: "); Occurrence.Log(cm.Linguistics, OUT, ap.Duration); }
            cm.Foundation.WriteTo(OUT, ">");
        }
    }

    public static ActionPattern? ParseActionBased(CompilerModule cm, Wording W)
    {
        ActionPattern? ap = null;
        var saved = ParseActionPatterns.EnterMode(cm, IFModule.PermitTryingOmission);
        if (Rules.AllActionProcessingVariables(cm) is not null)
            Frames.SetSharedVariableAccessList(cm,
                Frames.CurrentStackFrame(cm), Rules.AllActionProcessingVariables(cm));
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ActionPattern, W) != 0)
            ap = (ActionPattern?)cm.Words.Nonterminals.MostRecentResultP;
        Frames.RemoveNonphraseStackFrame(cm);
        ParseActionPatterns.RestoreMode(cm, saved);
        return ap;
    }

    public static ActionPattern? ParseParametric(CompilerModule cm, Wording W, Kind? K)
    {
        ParseNode? spec;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.SApParameter, W) != 0)
            spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        else spec = Specifications.NewUNKNOWN(cm, W);
        if (Dash.ValidateParameter(cm, spec, K) == 0) return null;
        var ap = New(cm, W)!;
        ap.ParameterKind = K;
        APClauses.SetSpec(cm, ap, IFModule.ParametricApClause, spec);
        return ap;
    }

    public static int InvolvesActions(CompilerModule cm, ActionPattern? ap)
    {
        if (ap is not null && ActionNameLists.Nonempty(cm, ap.ActionList) != 0) return 1;
        return 0;
    }

    public static int CoversAction(CompilerModule cm, ActionPattern? ap, ActionName? an)
    {
        if (ap is null) return 1;
        return ActionNameLists.CoversAction(cm, ap.ActionList, an);
    }

    public static ActionName? SinglePositiveAction(CompilerModule cm, ActionPattern? ap) =>
        ap is not null ? ActionNameLists.SinglePositiveAction(cm, ap.ActionList) : null;

    public static int IsNamed(CompilerModule cm, ActionPattern? ap)
    {
        if (ap is not null) return ActionNameLists.IsSingleNAP(cm, ap.ActionList) is not null ? 1 : 0;
        return 0;
    }

    public static void SuppressActionTesting(CompilerModule cm, ActionPattern? ap)
    {
        if (ap!.Duration is null && ap.ActionList is not null)
            ActionNameLists.SuppressActionTesting(cm, ap.ActionList);
    }

    public static int RefersToPast(CompilerModule cm, ActionPattern? ap) => ap!.Duration is not null ? 1 : 0;

    public static void ConvertToPresentTense(CompilerModule cm, ActionPattern? ap) => ap!.Duration = null;

    public static int MakesCallings(CompilerModule cm, ActionPattern? ap)
    {
        for (var apoc = ap?.ApClauses; apoc is not null; apoc = apoc.Next)
            if (Descriptions.MakesCallings(cm, apoc.ClauseSpec) != 0)
                return 1;
        return 0;
    }

    public static int CompareSpecificity(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2)
    {
        if (ap1 is null && ap2 is not null) return -1;
        if (ap1 is not null && ap2 is null) return 1;
        if (ap1 is null && ap2 is null) return 0;
        cm.Foundation.LogIf(ValuesModule.SpecificitiesDa,
            "Comparing specificity of action patterns:\n(1) $A\n(2) $A\n", ap1, ap2);
        var rv = APClauses.CompareSpecificity(cm, ap1, ap2);
        if (rv != 0) return rv;
        Specifications.Law(cm, Str.Literal("III.4.1 - Action/How/What Happens"));
        rv = ActionNameLists.CompareSpecificity(cm, ap1!.ActionList, ap2!.ActionList);
        if (rv != 0) return rv;
        Specifications.Law(cm, Str.Literal("III.5.1 - Action/When/Duration"));
        rv = Occurrence.CompareSpecificity(ap1.Duration, ap2.Duration);
        if (rv != 0) return rv;
        Specifications.Law(cm, Str.Literal("III.5.2 - Action/When/Circumstances"));
        rv = Conditions.CompareSpecificityOfCONDITIONs(cm,
            APClauses.Spec(cm, ap1, IFModule.WhenApClause), APClauses.Spec(cm, ap2, IFModule.WhenApClause));
        if (rv != 0) return rv;
        Specifications.Law(cm, Str.Literal("III.6.1 - Action/Name/Is This Named"));
        if (IsNamed(cm, ap1) != 0 && IsNamed(cm, ap2) == 0)
            return 1;
        if (IsNamed(cm, ap1) == 0 && IsNamed(cm, ap2) != 0)
            return -1;
        return 0;
    }
}
