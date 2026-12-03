// Ported from Inform 7, if module: Chapter 4/Going.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int GoingFromApClause = 8; // GOING_FROM_AP_CLAUSE
    public const int GoingToApClause = 9; // GOING_TO_AP_CLAUSE
    public const int GoingThroughApClause = 10; // GOING_THROUGH_AP_CLAUSE
    public const int GoingByApClause = 11; // GOING_BY_AP_CLAUSE
    public const int PushingApClause = 12; // PUSHING_AP_CLAUSE
    public const int GoingApca = 7; // GOING_APCA
    public const int NowhereApClauseOption = 1; // NOWHERE_AP_CLAUSE_OPTION
    public const int SomewhereApClauseOption = 2; // SOMEWHERE_AP_CLAUSE_OPTION
    public const int NoDefinedClauseValues = 13; // NO_DEFINED_CLAUSE_VALUES
    public const int NoDefinedApcaValues = 8; // NO_DEFINED_APCA_VALUES

    public ActionName? GoingAction; // going_action
    public ParseNode? PmGoingWrongKindIssuedAt; // PM_GoingWrongKind_issued_at
    public ParseNode? PmGoingWithoutObjectIssuedAt; // PM_GoingWithoutObject_issued_at
}

public sealed partial class IFNonterminals
{
    private int GoingActionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int GoingActionIrregularOperandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = IFModule.NowhereApClauseOption; break;
            case 1: x = IFModule.SomewhereApClauseOption; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class GoingPlugin
{
    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.NewActionNotifyPlug, (Func<CompilerModule, ActionName?, int>)NewActionNotify);
        PluginCalls.Plug(cm, CoreModule.WriteApClauseIdPlug, (Func<CompilerModule, TextStream?, int, int>)WriteClauseID);
        PluginCalls.Plug(cm, CoreModule.AspectOfApClauseIdPlug, (ActionPlugs.AspectOfAPClauseID)Aspect);
        PluginCalls.Plug(cm, CoreModule.DivertApClausePlug, (ActionPlugs.DivertAPClauseID)DivertClauseID);
        PluginCalls.Plug(cm, CoreModule.ParseApClausePlug, (ActionPlugs.APClauseOutcome)ParseClause);
        PluginCalls.Plug(cm, CoreModule.ValidateApClausePlug, (ActionPlugs.APClauseOutcome)Validate);
        PluginCalls.Plug(cm, CoreModule.NewApClausePlug, (Func<CompilerModule, ActionPattern?, ApClause?, int>)NewClause);
        PluginCalls.Plug(cm, CoreModule.ActOnAnlEntryOptionsPlug, (ActionPlugs.ActOnANLEntryOptions)ActOnOptions);
        PluginCalls.Plug(cm, CoreModule.CompareApSpecificityPlug, (ActionPlugs.CompareAPSpecificity)CompareSpecificity);
        PluginCalls.Plug(cm, CoreModule.SetPatternMatchRequirementsPlug,
            (ActionPlugs.SetPatternMatchRequirements)RTGoing.SetPatternMatchRequirements);
        PluginCalls.Plug(cm, CoreModule.CompilePatternMatchClausePlug,
            (Func<CompilerModule, ActionPattern?, int, int>)RTGoing.CompilePatternMatchClause);
    }

    public static int NewActionNotify(CompilerModule cm, ActionName? an)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.GoingAction, ActionNameNames.Tensed(cm, an, Lcon.IsTense)) != 0)
            cm.If.GoingAction = an;
        return 0;
    }

    public static InterName? Id(CompilerModule cm)
    {
        if (cm.If.GoingAction is null) return null;
        return cm.If.GoingAction.CompilationData.VariablesId;
    }

    public static int WriteClauseID(CompilerModule cm, TextStream? OUT, int C)
    {
        switch (C)
        {
            case IFModule.GoingFromApClause: cm.Foundation.WriteTo(OUT, "going-from"); return 1;
            case IFModule.GoingToApClause: cm.Foundation.WriteTo(OUT, "going-to"); return 1;
            case IFModule.GoingThroughApClause: cm.Foundation.WriteTo(OUT, "going-through"); return 1;
            case IFModule.GoingByApClause: cm.Foundation.WriteTo(OUT, "going-by"); return 1;
            case IFModule.PushingApClause: cm.Foundation.WriteTo(OUT, "pushing"); return 1;
        }
        return 0;
    }

    public static int Aspect(CompilerModule cm, int C, ref int A)
    {
        switch (C)
        {
            case IFModule.GoingFromApClause: A = IFModule.InApca; return 1;
            case IFModule.GoingToApClause: A = IFModule.InApca; return 1;
            case IFModule.GoingThroughApClause: A = IFModule.GoingApca; return 1;
            case IFModule.GoingByApClause: A = IFModule.GoingApca; return 1;
            case IFModule.PushingApClause: A = IFModule.GoingApca; return 1;
        }
        return 0;
    }

    public static int DivertClauseID(CompilerModule cm, SharedVariable? stv, ref int id)
    {
        var oin = SharedVariables.GetOwnerIname(cm, stv);
        var off = SharedVariables.GetIndex(cm, stv);
        if (cm.If.GoingAction is not null && oin == Id(cm))
        {
            switch (off)
            {
                case 0: id = IFModule.GoingFromApClause; return 1;
                case 1: id = IFModule.GoingToApClause; return 1;
                case 2: id = IFModule.GoingThroughApClause; return 1;
                case 3: id = IFModule.GoingByApClause; return 1;
                case 4: id = IFModule.PushingApClause; return 1;
            }
        }
        return 0;
    }

    public static int NewClause(CompilerModule cm, ActionPattern? ap, ApClause? apoc)
    {
        if (apoc!.ClauseID == IFModule.GoingFromApClause || apoc.ClauseID == IFModule.GoingToApClause)
            APClauses.SetOpt(cm, apoc, IFModule.AllowRegionAsRoomApcopt);
        return 0;
    }

    public static void GoNowhere(CompilerModule cm, ActionPattern? ap) =>
        APClauses.SetSpec(cm, ap, IFModule.GoingToApClause, Rvalues.NewNothingObjectConstant(cm));

    public static int GoingNowhere(CompilerModule cm, ActionPattern? ap) =>
        Rvalues.IsNothingObjectConstant(cm, APClauses.Spec(cm, ap, IFModule.GoingToApClause)) != 0 ? 1 : 0;

    public static void GoSomewhere(CompilerModule cm, ActionPattern? ap) =>
        APClauses.SetSpec(cm, ap, IFModule.GoingToApClause, Descriptions.FromKind(cm, cm.If.KRoom, 0));

    public static int GoingSomewhere(CompilerModule cm, ActionPattern? ap)
    {
        var val = APClauses.Spec(cm, ap, IFModule.GoingToApClause);
        if (Descriptions.IsKindLike(cm, val) != 0 &&
            Quiddity.Kinds.Kinds.Eq(Descriptions.ExplicitKind(cm, val), cm.If.KRoom))
            return 1;
        return 0;
    }

    public static int ParseClause(CompilerModule cm, ActionName? an, AnlClause? c, ref int bits)
    {
        if (c!.ClauseID == IFModule.NounApClause && an is not null && an == cm.If.GoingAction &&
            cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.GoingActionIrregularOperand, c.ClauseText) != 0)
            bits |= cm.Words.Nonterminals.MostRecentResult;
        return 0;
    }

    public static int ActOnOptions(CompilerModule cm, AnlEntry? entry, int entryOptions, ref int fail)
    {
        if ((entryOptions & IFModule.NowhereApClauseOption) != 0)
        {
            var W = ActionNameLists.GetClauseWording(cm, entry, IFModule.NounApClause);
            ActionNameLists.TruncateClause(cm, entry, IFModule.NounApClause, 0);
            if (ActionNameLists.HasClause(cm, entry, IFModule.GoingToApClause) != 0) fail = 1;
            else
            {
                ActionNameLists.SetClauseWording(cm, entry, IFModule.GoingToApClause, W);
                var c = ActionNameLists.GetClause(cm, entry, IFModule.GoingToApClause)!;
                c.Evaluation = Rvalues.NewNothingObjectConstant(cm);
            }
        }
        if ((entryOptions & IFModule.SomewhereApClauseOption) != 0)
        {
            var W = ActionNameLists.GetClauseWording(cm, entry, IFModule.NounApClause);
            ActionNameLists.TruncateClause(cm, entry, IFModule.NounApClause, 0);
            if (ActionNameLists.HasClause(cm, entry, IFModule.GoingToApClause) != 0) fail = 1;
            else
            {
                ActionNameLists.SetClauseWording(cm, entry, IFModule.GoingToApClause, W);
                var c = ActionNameLists.GetClause(cm, entry, IFModule.GoingToApClause)!;
                c.Evaluation = Descriptions.FromKind(cm, cm.If.KRoom, 0);
            }
        }
        return 0;
    }

    public static int Validate(CompilerModule cm, ActionName? an, AnlClause? c, ref int outcome)
    {
        string? keyword = null;
        Kind? ka = null, kb = null;
        switch (c!.ClauseID)
        {
            case IFModule.GoingFromApClause: keyword = "from"; ka = cm.If.KRoom; kb = cm.If.KRegion; break;
            case IFModule.GoingToApClause: keyword = "to"; ka = cm.If.KRoom; kb = cm.If.KRegion; break;
            case IFModule.GoingByApClause: keyword = "by"; ka = cm.If.KThing; kb = null; break;
            case IFModule.GoingThroughApClause: keyword = "through"; ka = cm.If.KDoor; kb = null; break;
            case IFModule.PushingApClause: keyword = "with"; ka = cm.If.KThing; kb = null; break;
        }
        if (keyword is null) return 0;
        outcome = CheckClause(cm, c.Evaluation, keyword, ka, kb);
        return 1;
    }

    public static int CheckClause(CompilerModule cm, ParseNode? spec, string? keyword, Kind? ka, Kind? kb)
    {
        if (spec is null) return 1;
        if (Rvalues.IsNothingObjectConstant(cm, spec) != 0) return 1;
        var pm = cm.Problems;
        var current = cm.Syntax.CurrentSentence;
        if (Specifications.IsDescriptionLike(cm, spec) != 0)
        {
            var oref = Specifications.ObjectExactlyDescribedIfAny(cm, spec);
            if (oref is null || ka is null || Instances.OfKind(cm, oref, ka) != 0 ||
                (kb is not null && Instances.OfKind(cm, oref, kb) != 0)) return 1;
            if (cm.If.PmGoingWrongKindIssuedAt == current) return 1;
            cm.If.PmGoingWrongKindIssuedAt = current;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, current);
            CoreProblems.QuoteObject(cm, 2, oref);
            Quiddity.Problems.Problems.QuoteText(pm, 3, keyword);
            CoreProblems.QuoteKind(cm, 4, ka);
            CoreProblems.QuoteKind(cm, 5, Instances.ToKind(cm, oref));
            if (kb is not null) CoreProblems.QuoteKind(cm, 6, kb);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), ActionsSigils.P("PM_GoingWrongKind", "Going.w", 240));
            if (kb is not null)
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "In the sentence %1, %2 seems to be intended as something the " +
                    "player might be going %3, but this has the wrong kind: %5 " +
                    "rather than %4 or %6.");
            else
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "In the sentence %1, %2 seems to be intended as something the player " +
                    "might be going %3, but this has the wrong kind: %5 rather than %4.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return 1;
        }
        if (cm.If.PmGoingWithoutObjectIssuedAt == current) return 1;
        cm.If.PmGoingWithoutObjectIssuedAt = current;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, current);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, Node.GetText(spec));
        Quiddity.Problems.Problems.QuoteText(pm, 3, keyword);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), ActionsSigils.P("PM_GoingWithoutObject", "Going.w", 258));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "In the sentence %1, '%2' seems to be intended as something the player " +
            "might be going %3, but it doesn't make sense in that context.");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
        return 0;
    }

    public static int NeedToCheckDestinationExists(CompilerModule cm, ActionPattern? ap)
    {
        if (APClauses.Spec(cm, ap, IFModule.GoingToApClause) is null &&
            (APClauses.Spec(cm, ap, IFModule.GoingFromApClause) is not null ||
             APClauses.Spec(cm, ap, IFModule.GoingByApClause) is not null ||
             APClauses.Spec(cm, ap, IFModule.GoingThroughApClause) is not null ||
             APClauses.Spec(cm, ap, IFModule.PushingApClause) is not null))
            return 1;
        return 0;
    }

    public static int CompareSpecificity(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2, ref int rv, ref int ignoreIn)
    {
        rv = 0;
        Specifications.Law(cm, Str.Literal("III.2.4 - Action/Where/Other Optional Clauses"));
        var rct1 = APClauses.NumberWithAspect(cm, ap1, IFModule.GoingApca);
        var rct2 = APClauses.NumberWithAspect(cm, ap2, IFModule.GoingApca);
        if (rct1 > rct2) { rv = 1; return 1; }
        if (rct1 < rct2) { rv = -1; return 1; }
        ignoreIn = 1;
        rv = APClauses.CmpClause(cm, IFModule.PushingApClause, ap1, ap2); if (rv != 0) return 1;
        rv = APClauses.CmpClause(cm, IFModule.GoingByApClause, ap1, ap2); if (rv != 0) return 1;
        rv = APClauses.CmpClause(cm, IFModule.GoingThroughApClause, ap1, ap2); if (rv != 0) return 1;
        Specifications.Law(cm, Str.Literal("III.2.2 - Action/Where/Room Where Action Takes Place"));
        rct1 = APClauses.NumberWithAspect(cm, ap1, IFModule.InApca);
        rct2 = APClauses.NumberWithAspect(cm, ap2, IFModule.InApca);
        if (rct1 > rct2) { rv = 1; return 1; }
        if (rct1 < rct2) { rv = -1; return 1; }
        var suspendUsualFromAndRoom = false;
        if (APClauses.Spec(cm, ap1, IFModule.GoingFromApClause) is not null &&
            APClauses.Spec(cm, ap1, IFModule.InApClause) is null &&
            APClauses.Spec(cm, ap2, IFModule.InApClause) is not null &&
            APClauses.Spec(cm, ap2, IFModule.GoingFromApClause) is null)
        {
            rv = APClauses.CmpClauses(cm, IFModule.GoingFromApClause, ap1, IFModule.InApClause, ap2);
            if (rv != 0) return 1;
            suspendUsualFromAndRoom = true;
        }
        if (APClauses.Spec(cm, ap2, IFModule.GoingFromApClause) is not null &&
            APClauses.Spec(cm, ap2, IFModule.InApClause) is null &&
            APClauses.Spec(cm, ap1, IFModule.InApClause) is not null &&
            APClauses.Spec(cm, ap1, IFModule.GoingFromApClause) is null)
        {
            rv = APClauses.CmpClauses(cm, IFModule.InApClause, ap1, IFModule.GoingFromApClause, ap2);
            if (rv != 0) return 1;
            suspendUsualFromAndRoom = true;
        }
        if (!suspendUsualFromAndRoom)
        {
            rv = APClauses.CmpClause(cm, IFModule.GoingFromApClause, ap1, ap2); if (rv != 0) return 1;
            rv = APClauses.CmpClause(cm, IFModule.InApClause, ap1, ap2); if (rv != 0) return 1;
        }
        rv = APClauses.CmpClause(cm, IFModule.GoingToApClause, ap1, ap2); if (rv != 0) return 1;
        return 0;
    }
}
