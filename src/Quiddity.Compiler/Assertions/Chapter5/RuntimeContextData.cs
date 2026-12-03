// Ported from Inform 7, assertions module: Chapter 5/Runtime Context Data.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>id_runtime_context_data</c>.</summary>
public sealed class IdRuntimeContextData
{
    public Wording ActivityContext;
    public ActivityList? Avl;
    public ActionPattern? Ap;
    public object?[] FeatureRcd = new object?[32];
}

/// <summary>Upstream's <c>activity_list</c>.</summary>
public sealed class ActivityList
{
    public Activity? Activity;
    public ParseNode? ActingOn;
    public ParseNode? OnlyWhen;
    public int ACLParity;
    public ActivityList? Next;
}

public sealed partial class AssertionsModule
{
    public int ParsingAlConditions = 1; // parsing_al_conditions
}

public sealed partial class AssertionsNonterminals
{
    private int RunTimeContextC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
                x = 0; xp = rp[1];
                for (var al = (ActivityList?)xp; al is not null; al = al.Next)
                    al.ACLParity = (al.ACLParity != 0) ? 0 : 1;
                break;
            case 1: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActivityListUnnegatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return Module!.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1:
                {
                    var al1 = (ActivityList)rp[1]!;
                    var al2 = (ActivityList?)rp[2];
                    al1.Next = al2;
                    xp = al1;
                    break;
                }
            case 2: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActivityTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = rp[1]; break;
            case 1: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static ActivityList NewActivityList() => new()
    {
        ActingOn = null,
        OnlyWhen = null,
        Next = null,
        ACLParity = 1,
        Activity = null,
    };

    private int ActivityListEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var al = NewActivityList();
                    xp = al;
                    al.Activity = (Activity?)rp[1];
                    break;
                }
            case 1:
            case 2:
                {
                    var an = (Activity)rp[1]!;
                    if (an.ActivityOnWhatKind is null) return 0;
                    if ((r[2] != 0) && (Dash.ValidateParameter(cm, (ParseNode?)rp[2], an.ActivityOnWhatKind) == 0))
                        return 0;
                    var al = NewActivityList();
                    xp = al;
                    al.Activity = an;
                    al.ActingOn = (ParseNode?)rp[2];
                    break;
                }
            case 3:
                {
                    var cond = Specifications.NewUNKNOWN(cm, Wordings.EmptyWording);
                    var al = NewActivityList();
                    xp = al;
                    al.OnlyWhen = cond;
                    break;
                }
            case 4:
                {
                    var cond = (ParseNode?)rp[2];
                    if (Dash.ValidateConditionalClause(cm, cond) == 0) return 0;
                    var al = NewActivityList();
                    xp = al;
                    al.OnlyWhen = cond;
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActivityOperandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; xp = Specifications.NewUNKNOWN(cm, w); break;
            case 1: x = 0; xp = Specifications.NewUNKNOWN(cm, w); break;
            case 2: x = 1; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int IfParsingAlConditionsR(Wording w, ref int x, ref object? xp)
    {
        if (Module!.Assertions.ParsingAlConditions != 0) return 1;
        return 0;
    }
}

public static partial class RuntimeContextData
{
    public static IdRuntimeContextData? New(CompilerModule cm)
    {
        var phrcd = new IdRuntimeContextData
        {
            ActivityContext = Wordings.EmptyWording,
            Avl = null,
            Ap = null,
        };
        for (var i = 0; i < phrcd.FeatureRcd.Length; i++) phrcd.FeatureRcd[i] = null;
        PluginCalls.NewRcdNotify(cm, phrcd);
        return phrcd;
    }

    public static IdRuntimeContextData? Of(CompilerModule cm, ImperativeDefn? id)
    {
        if (id is null) return null;
        return id.BodyOfDefn!.RuntimeContextData;
    }

    public static int CompareSpecificity(CompilerModule cm, IdRuntimeContextData? rcd1, IdRuntimeContextData? rcd2)
    {
        ActionPattern? ap1 = null, ap2 = null;
        ParseNode? sc1 = null, sc2 = null;
        Wording AL1W = Wordings.EmptyWording, AL2W = Wordings.EmptyWording;
        if (rcd1 is not null)
        {
            sc1 = Scenes.GetRcdSpec(cm, rcd1); ap1 = ActionRules.GetAp(cm, rcd1);
            AL1W = rcd1.ActivityContext;
        }
        if (rcd2 is not null)
        {
            sc2 = Scenes.GetRcdSpec(cm, rcd2); ap2 = ActionRules.GetAp(cm, rcd2);
            AL2W = rcd2.ActivityContext;
        }
        {
            Specifications.Law(cm, Str.Literal("I - Number of aspects constrained"));
            var rct1 = APClauses.CountAspects(cm, ap1);
            var rct2 = APClauses.CountAspects(cm, ap2);
            if (sc1 is not null) rct1++;
            if (sc2 is not null) rct2++;
            if (Wordings.Nonempty(AL1W)) rct1++;
            if (Wordings.Nonempty(AL2W)) rct2++;
            if (rct1 > rct2) return 1;
            if (rct1 < rct2) return -1;
        }
        if ((sc1 is not null) && (sc2 is not null))
        {
            var rv = Specifications.CompareSpecificity(cm, sc1, sc2);
            if (rv != 0) return rv;
        }
        {
            Specifications.Law(cm, Str.Literal("III - When/while requirement"));
            if (Wordings.Nonempty(AL1W) && Wordings.Empty(AL2W)) return 1;
            if (Wordings.Empty(AL1W) && Wordings.Nonempty(AL2W)) return -1;
            if (Wordings.Nonempty(AL1W))
            {
                var n1 = ActivityListCount(cm, rcd1!.Avl);
                var n2 = ActivityListCount(cm, rcd2!.Avl);
                if (n1 > n2) return 1;
                if (n2 > n1) return -1;
            }
        }
        {
            Specifications.Law(cm, Str.Literal("IV - Action requirement"));
            var rv = ActionPatterns.CompareSpecificity(cm, ap1, ap2);
            if (rv != 0) return rv;
        }
        {
            Specifications.Law(cm, Str.Literal("V - Scene requirement"));
            if ((sc1 is not null) && (sc2 is null)) return 1;
            if ((sc1 is null) && (sc2 is not null)) return -1;
        }
        return 0;
    }

    public static int ActivityListCount(CompilerModule cm, ActivityList? avl)
    {
        var n = 0;
        while (avl is not null)
        {
            n += 10;
            if (avl.OnlyWhen is not null) n += Conditions.Count(cm, avl.OnlyWhen);
            avl = avl.Next;
        }
        return n;
    }

    public static void EnsureAvl(CompilerModule cm, Rule? R)
    {
        var id = Rules.GetImperativeDefinition(cm, R);
        if (id is not null)
        {
            var idb = id.BodyOfDefn!;
            var rcd = idb.RuntimeContextData;
            if (Wordings.Nonempty(rcd.ActivityContext))
            {
                var saveCs = cm.Syntax.CurrentSentence;
                cm.Syntax.CurrentSentence = id.At;

                var phsf = idb.CompilationData.IdStackFrame;
                Frames.MakeCurrent(cm, phsf);

                Frames.SetSharedVariableAccessList(cm, phsf, R!.VariablesVisibleInDefinition);
                rcd.Avl = ParseAvl(cm, rcd.ActivityContext);
                cm.Syntax.CurrentSentence = saveCs;
            }
        }
    }

    public static ActivityList? ParseAvl(CompilerModule cm, Wording W)
    {
        var savePac = cm.Assertions.ParsingAlConditions;
        cm.Assertions.ParsingAlConditions = 1;
        var rv = cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.RunTimeContext, W);
        cm.Assertions.ParsingAlConditions = savePac;
        if (rv != 0) return (ActivityList?)cm.Words.Nonterminals.MostRecentResultP;
        return null;
    }
}
