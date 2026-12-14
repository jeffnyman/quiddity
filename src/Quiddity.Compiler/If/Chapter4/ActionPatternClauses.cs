// Ported from Inform 7, if module: Chapter 4/Action Pattern Clauses.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>ap_clause</c>.</summary>
public sealed class ApClause
{
    public int ClauseID;
    public SharedVariable? StvToMatch;
    public ParseNode? ClauseSpec;
    public int ClauseOptions;
    public ApClause? Next;
}

public sealed partial class IFModule
{
    public const int ParametricApClause = 0; // PARAMETRIC_AP_CLAUSE
    public const int ActorApClause = 1; // ACTOR_AP_CLAUSE
    public const int NounApClause = 2; // NOUN_AP_CLAUSE
    public const int SecondApClause = 3; // SECOND_AP_CLAUSE
    public const int InApClause = 4; // IN_AP_CLAUSE
    public const int InThePresenceOfApClause = 5; // IN_THE_PRESENCE_OF_AP_CLAUSE
    public const int WhenApClause = 6; // WHEN_AP_CLAUSE
    public const int TailApClause = 7; // TAIL_AP_CLAUSE
    public const int AllowRegionAsRoomApcopt = 1; // ALLOW_REGION_AS_ROOM_APCOPT
    public const int ActorIsNotPlayerApcopt = 2; // ACTOR_IS_NOT_PLAYER_APCOPT
    public const int RequestApcopt = 4; // REQUEST_APCOPT
    public const int ParametricApca = 0; // PARAMETRIC_APCA
    public const int PrimaryApca = 1; // PRIMARY_APCA
    public const int InApca = 2; // IN_APCA
    public const int PresenceApca = 3; // PRESENCE_APCA
    public const int WhenApca = 4; // WHEN_APCA
    public const int TailApca = 5; // TAIL_APCA
    public const int MiscApca = 6; // MISC_APCA
}

public static partial class APClauses
{
    public static int ClauseIDForActionVariable(CompilerModule cm, SharedVariable? stv)
    {
        var D = -1;
        PluginCalls.DivertAPClauseID(cm, stv, ref D);
        if (D >= 0) return D;
        var oid = 1 + stv!.Owner!.AllocationId;
        var off = SharedVariables.GetIndex(cm, stv);
        return 1000 * oid + off;
    }

    public static void WriteClauseID(CompilerModule cm, TextStream? OUT, int C, SharedVariable? stv)
    {
        switch (C)
        {
            case IFModule.ParametricApClause: cm.Foundation.WriteTo(OUT, "parameter"); break;
            case IFModule.ActorApClause: cm.Foundation.WriteTo(OUT, "actor"); break;
            case IFModule.NounApClause: cm.Foundation.WriteTo(OUT, "noun"); break;
            case IFModule.SecondApClause: cm.Foundation.WriteTo(OUT, "second"); break;
            case IFModule.InApClause: cm.Foundation.WriteTo(OUT, "in"); break;
            case IFModule.InThePresenceOfApClause: cm.Foundation.WriteTo(OUT, "in-presence"); break;
            case IFModule.WhenApClause: cm.Foundation.WriteTo(OUT, "when"); break;
            case IFModule.TailApClause: cm.Foundation.WriteTo(OUT, "tail"); break;
        }
        PluginCalls.WriteAPClauseID(cm, OUT, C);
        if (stv is not null)
        {
            cm.Foundation.WriteTo(OUT, "{");
            NonlocalVariables.Write(cm, OUT, SharedVariables.GetVariable(cm, stv));
            cm.Foundation.WriteTo(OUT, "}");
        }
    }

    public static ApClause? FindClause(CompilerModule cm, ActionPattern? ap, int C, int make)
    {
        if (ap is not null)
        {
            ApClause? last = null;
            for (var apoc = ap.ApClauses; apoc is not null; apoc = apoc.Next)
            {
                if (apoc.ClauseID == C) return apoc;
                if (apoc.ClauseID > C)
                {
                    if (make != 0) return MakeClause(ap, C, last, apoc);
                    return null;
                }
                last = apoc;
            }
            if (make != 0) return MakeClause(ap, C, last, null);
        }
        else
        {
            if (make != 0) InternalErrorException.Raise("cannot make clause in null AP", "inform7/if-module/Chapter 4/Action Pattern Clauses.w", 99);
        }
        return null;
    }

    private static ApClause MakeClause(ActionPattern ap, int C, ApClause? last, ApClause? apoc)
    {
        var newApoc = new ApClause
        {
            ClauseID = C,
            StvToMatch = null,
            ClauseSpec = null,
            ClauseOptions = 0,
        };
        if (last is null) ap.ApClauses = newApoc; else last.Next = newApoc;
        newApoc.Next = apoc;
        return newApoc;
    }

    public static ApClause? Clause(CompilerModule cm, ActionPattern? ap, int C) => FindClause(cm, ap, C, 0);

    public static ApClause? EnsureClause(CompilerModule cm, ActionPattern? ap, int C) => FindClause(cm, ap, C, 1);

    public static ParseNode? Spec(CompilerModule cm, ActionPattern? ap, int C) => Clause(cm, ap, C)?.ClauseSpec;

    public static void SetSpec(CompilerModule cm, ActionPattern? ap, int C, ParseNode? val)
    {
        if (val is null)
        {
            var apoc = Clause(cm, ap, C);
            if (apoc is not null) apoc.ClauseSpec = val;
        }
        else
        {
            var apoc = EnsureClause(cm, ap, C);
            apoc!.ClauseSpec = val;
        }
    }

    public static int Validate(CompilerModule cm, ApClause? apoc, Kind? K)
    {
        if (apoc is not null && Dash.ValidateParameter(cm, apoc.ClauseSpec, K) == 0)
            return 0;
        return 1;
    }

    public static int Opt(CompilerModule cm, ApClause? apoc, int opt)
    {
        if (apoc is null) return 0;
        if ((apoc.ClauseOptions & opt) != 0) return 1;
        return 0;
    }

    public static void SetOpt(CompilerModule cm, ApClause? apoc, int opt)
    {
        if (apoc is null) InternalErrorException.Raise("no such apoc", "inform7/if-module/Chapter 4/Action Pattern Clauses.w", 171);
        if ((apoc!.ClauseOptions & opt) == 0) apoc.ClauseOptions += opt;
    }

    public static void ClearOpt(CompilerModule cm, ApClause? apoc, int opt)
    {
        if (apoc is null) InternalErrorException.Raise("no such apoc", "inform7/if-module/Chapter 4/Action Pattern Clauses.w", 176);
        if ((apoc!.ClauseOptions & opt) != 0) apoc.ClauseOptions -= opt;
    }

    public static void Write(CompilerModule cm, TextStream? OUT, ActionPattern? ap)
    {
        var c = 0;
        for (var apoc = ap?.ApClauses; apoc is not null; apoc = apoc.Next)
        {
            if (c++ > 0) cm.Foundation.WriteTo(OUT, " ");
            WriteClauseID(cm, OUT, apoc.ClauseID, apoc.StvToMatch);
            cm.Foundation.WriteTo(OUT, ": ");
            var I = Specifications.ObjectExactlyDescribedIfAny(cm, apoc.ClauseSpec);
            if (I is not null)
            {
                Instances.Write(cm, OUT, I);
            }
            else if (Specifications.IsDescription(cm, apoc.ClauseSpec) != 0)
            {
                var prop = Specifications.ToProposition(cm, apoc.ClauseSpec);
                Propositions.Write(cm.Calculus, OUT, prop);
            }
            else
            {
                cm.Foundation.WriteTo(OUT, "%P", apoc.ClauseSpec);
            }
            if (Opt(cm, apoc, IFModule.AllowRegionAsRoomApcopt) != 0) cm.Foundation.WriteTo(OUT, "[allow-region]");
            if (Opt(cm, apoc, IFModule.ActorIsNotPlayerApcopt) != 0) cm.Foundation.WriteTo(OUT, "[not-player]");
            if (Opt(cm, apoc, IFModule.RequestApcopt) != 0) cm.Foundation.WriteTo(OUT, "[request]");
        }
    }

    public static void MakeActorAnyoneExceptPlayer(CompilerModule cm, ActionPattern? ap)
    {
        var apoc = EnsureClause(cm, ap, IFModule.ActorApClause);
        SetOpt(cm, apoc, IFModule.ActorIsNotPlayerApcopt);
    }

    public static int ActorIsAnyoneExceptPlayer(CompilerModule cm, ActionPattern? ap)
    {
        var apoc = Clause(cm, ap, IFModule.ActorApClause);
        if (Opt(cm, apoc, IFModule.ActorIsNotPlayerApcopt) != 0) return 1;
        return 0;
    }

    public static void SetRequest(CompilerModule cm, ActionPattern? ap)
    {
        var apoc = EnsureClause(cm, ap, IFModule.ActorApClause);
        SetOpt(cm, apoc, IFModule.RequestApcopt);
    }

    public static void ClearRequest(CompilerModule cm, ActionPattern? ap)
    {
        var apoc = EnsureClause(cm, ap, IFModule.ActorApClause);
        ClearOpt(cm, apoc, IFModule.RequestApcopt);
    }

    public static int IsRequest(CompilerModule cm, ActionPattern? ap)
    {
        var apoc = Clause(cm, ap, IFModule.ActorApClause);
        if (Opt(cm, apoc, IFModule.RequestApcopt) != 0) return 1;
        return 0;
    }

    public static void SetActionVariableSpec(CompilerModule cm, ActionPattern? ap, SharedVariable? stv, ParseNode? spec)
    {
        if (stv is null) InternalErrorException.Raise("no shared variable for apoc", "inform7/if-module/Chapter 4/Action Pattern Clauses.w", 254);
        var C = ClauseIDForActionVariable(cm, stv);
        var apoc = EnsureClause(cm, ap, C)!;
        apoc.StvToMatch = stv;
        apoc.ClauseSpec = spec;
        PluginCalls.NewActionVariableClause(cm, ap, apoc);
    }

    public static ApClause? AdvanceToNextAvClause(CompilerModule cm, ApClause? apoc)
    {
        while (apoc is not null && apoc.StvToMatch is null) apoc = apoc.Next;
        return apoc;
    }

    public static int HasActionVariableClauses(CompilerModule cm, ActionPattern? ap)
    {
        if (ap is not null && AdvanceToNextAvClause(cm, ap.ApClauses) is not null) return 1;
        return 0;
    }

    public static int CountActionVariableClauses(CompilerModule cm, ActionPattern? ap)
    {
        var n = 0;
        if (ap is not null)
            for (var apoc = AdvanceToNextAvClause(cm, ap.ApClauses); apoc is not null;
                apoc = AdvanceToNextAvClause(cm, apoc.Next))
                n++;
        return n;
    }

    public static int CompareSpecificityOfAvClauses(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2)
    {
        var rct1 = CountActionVariableClauses(cm, ap1);
        var rct2 = CountActionVariableClauses(cm, ap2);
        if (rct1 > rct2) return 1;
        if (rct1 < rct2) return -1;
        if (rct1 == 0) return 0;
        var apoc1 = AdvanceToNextAvClause(cm, ap1!.ApClauses);
        var apoc2 = AdvanceToNextAvClause(cm, ap2!.ApClauses);
        while (apoc1 is not null && apoc2 is not null)
        {
            var off1 = SharedVariables.GetIndex(cm, apoc1.StvToMatch);
            var off2 = SharedVariables.GetIndex(cm, apoc2.StvToMatch);
            if (off1 == off2)
            {
                var rv = Specifications.CompareSpecificity(cm, apoc1.ClauseSpec, apoc2.ClauseSpec);
                if (rv != 0) return rv;
                apoc1 = AdvanceToNextAvClause(cm, apoc1.Next);
                apoc2 = AdvanceToNextAvClause(cm, apoc2.Next);
            }
            // Upstream goes on to test the offsets again here, with the clauses as
            // they now are; this is kept, since it decides which clauses are compared.
            if (off1 < off2) apoc1 = AdvanceToNextAvClause(cm, apoc1!.Next);
            if (off1 > off2) apoc2 = AdvanceToNextAvClause(cm, apoc2!.Next);
        }
        return 0;
    }

    public static int Aspect(CompilerModule cm, ApClause? apoc)
    {
        switch (apoc!.ClauseID)
        {
            case IFModule.ParametricApClause: return IFModule.ParametricApca;
            case IFModule.ActorApClause: return IFModule.PrimaryApca;
            case IFModule.NounApClause: return IFModule.PrimaryApca;
            case IFModule.SecondApClause: return IFModule.PrimaryApca;
            case IFModule.InApClause: return IFModule.InApca;
            case IFModule.InThePresenceOfApClause: return IFModule.PresenceApca;
            case IFModule.WhenApClause: return IFModule.WhenApca;
            case IFModule.TailApClause: return IFModule.TailApca;
        }
        var rv = -1;
        PluginCalls.AspectOfAPClauseID(cm, apoc.ClauseID, ref rv);
        if (rv >= 0) return rv;
        return IFModule.MiscApca;
    }

    public static int NumberWithAspect(CompilerModule cm, ActionPattern? ap, int A)
    {
        var c = 0;
        for (var apoc = ap?.ApClauses; apoc is not null; apoc = apoc.Next)
            if (Aspect(cm, apoc) == A)
                c++;
        return c;
    }

    public static int CountAspects(CompilerModule cm, ActionPattern? ap)
    {
        var asps = new bool[IFModule.NoDefinedApcaValues];
        for (var apoc = ap?.ApClauses; apoc is not null; apoc = apoc.Next) asps[Aspect(cm, apoc)] = true;
        if (ap is not null && ap.Duration is not null) asps[IFModule.WhenApca] = true;
        var c = 0;
        for (var a = 0; a < IFModule.NoDefinedApcaValues; a++) if (asps[a]) c++;
        return c;
    }

    public static int ViableInPastTense(CompilerModule cm, ActionPattern? ap)
    {
        if (ExplicitActions.ApOverspecific(cm, ap) != 0) return 0;
        for (var apoc = ap?.ApClauses; apoc is not null; apoc = apoc.Next)
            if (Aspect(cm, apoc) == IFModule.PrimaryApca)
                if (PtaAcceptable(cm, apoc.ClauseSpec) == 0)
                    return 0;
        return 1;
    }

    public static int PtaAcceptable(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) return 1;
        if (Specifications.IsDescription(cm, spec) == 0) return 1;
        if (Specifications.ObjectExactlyDescribedIfAny(cm, spec) is not null) return 1;
        return 0;
    }

    public static int CompareSpecificity(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2)
    {
        Specifications.Law(cm, Str.Literal("III.1 - Object To Which Rule Applies"));
        var rv = CmpClause(cm, IFModule.ParametricApClause, ap1, ap2); if (rv != 0) return rv;
        var ignoreIn = 0;
        rv = 0; PluginCalls.CompareAPSpecificity(cm, ap1, ap2, ref rv, ref ignoreIn);
        if (rv != 0) return rv;
        if (ignoreIn == 0)
        {
            Specifications.Law(cm, Str.Literal("III.2.2 - Action/Where/Room Where Action Takes Place"));
            rv = CmpClause(cm, IFModule.InApClause, ap1, ap2); if (rv != 0) return rv;
        }
        Specifications.Law(cm, Str.Literal("III.2.3 - Action/Where/In The Presence Of"));
        rv = CmpClause(cm, IFModule.InThePresenceOfApClause, ap1, ap2); if (rv != 0) return rv;
        rv = CompareSpecificityOfAvClauses(cm, ap1, ap2);
        if (rv != 0) return rv;
        Specifications.Law(cm, Str.Literal("III.3.1 - Action/What/Second Thing Acted On"));
        rv = CmpClause(cm, IFModule.SecondApClause, ap1, ap2); if (rv != 0) return rv;
        Specifications.Law(cm, Str.Literal("III.3.2 - Action/What/Thing Acted On"));
        rv = CmpClause(cm, IFModule.NounApClause, ap1, ap2); if (rv != 0) return rv;
        Specifications.Law(cm, Str.Literal("III.3.3 - Action/What/Actor Performing Action"));
        rv = CmpClause(cm, IFModule.ActorApClause, ap1, ap2); if (rv != 0) return rv;
        return 0;
    }

    public static int CmpClause(CompilerModule cm, int C, ActionPattern? ap1, ActionPattern? ap2) =>
        CmpClauses(cm, C, ap1, C, ap2);

    public static int CmpClauses(CompilerModule cm, int C1, ActionPattern? ap1, int C2, ActionPattern? ap2) =>
        Specifications.CompareSpecificity(cm, Spec(cm, ap1, C1), Spec(cm, ap2, C2));
}
