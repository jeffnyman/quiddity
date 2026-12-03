// Ported from Inform 7, assertions module: Chapter 6/Shared Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>shared_variable</c>.</summary>
public sealed class SharedVariable
{
    public SharedVariableSet? Owner;
    public int IndexInOwner;
    public Wording Name;
    public ParseNode? AssignedAt;
    public NonlocalVariable? UnderlyingVar;
    public Wording MatchWordingText;
    public int IsActor;
}

/// <summary>Upstream's <c>shared_variable_set</c>.</summary>
public sealed class SharedVariableSet : Allocated
{
    public InterName? RecognitionIname;
    public List<SharedVariable>? Variables;
}

/// <summary>Upstream's <c>shared_variable_access_list</c>.</summary>
public sealed class SharedVariableAccessList
{
    public List<SharedVariableSet>? Sets;
}

public sealed partial class AssertionsModule
{
    public int SizeOfLargestSet; // size_of_largest_set
}

public static partial class SharedVariables
{
    public static SharedVariable? New(CompilerModule cm, SharedVariableSet? set, Wording W, Kind? K, int isActor)
    {
        var shv = new SharedVariable();
        W = Articles.RemoveThe(cm.Linguistics, W);
        shv.Name = W;
        shv.Owner = set;
        shv.IndexInOwner = set!.Variables!.Count;
        shv.AssignedAt = cm.Syntax.CurrentSentence;
        shv.MatchWordingText = Wordings.EmptyWording;
        var nlv = NonlocalVariables.New(cm, W, K, shv);
        shv.UnderlyingVar = nlv;
        shv.IsActor = isActor;
        RTVariables.TieNLVToSharedVariable(cm, nlv, shv);
        AddToSet(cm, shv, set);
        return shv;
    }

    public static InterName? GetOwnerIname(CompilerModule cm, SharedVariable? shv) => shv!.Owner!.RecognitionIname;

    public static int GetIndex(CompilerModule cm, SharedVariable? shv) => shv!.IndexInOwner;

    public static Kind? GetKind(CompilerModule cm, SharedVariable? shv)
    {
        var nlv = GetVariable(cm, shv);
        return NonlocalVariables.Kind(cm, nlv);
    }

    public static NonlocalVariable? GetVariable(CompilerModule cm, SharedVariable? shv)
    {
        if (shv is null) return null;
        return shv.UnderlyingVar;
    }

    public static int IsActor(CompilerModule cm, SharedVariable? shv)
    {
        if (shv is null) return 0;
        return shv.IsActor;
    }

    public static void SetMatchingText(CompilerModule cm, SharedVariable? shv, Wording W) => shv!.MatchWordingText = W;

    public static Wording GetMatchingText(CompilerModule cm, SharedVariable? shv) => shv!.MatchWordingText;

    public static SharedVariableSet? NewSet(CompilerModule cm, InterName? iname)
    {
        var set = cm.Foundation.Memory.Create<SharedVariableSet>();
        set.RecognitionIname = iname;
        set.Variables = [];
        return set;
    }

    public static int SetEmpty(CompilerModule cm, SharedVariableSet? set)
    {
        if (set is null) return 1;
        if (set.Variables!.Count == 0) return 1;
        return 0;
    }

    public static void AddToSet(CompilerModule cm, SharedVariable? shv, SharedVariableSet? set)
    {
        set!.Variables!.Add(shv!);
        if (set.Variables.Count > cm.Assertions.SizeOfLargestSet)
            cm.Assertions.SizeOfLargestSet = set.Variables.Count;
    }

    public static int SizeOfLargestSet(CompilerModule cm) => cm.Assertions.SizeOfLargestSet;

    public static SharedVariable? ParseMatchClause(CompilerModule cm, SharedVariableSet? set, Wording W)
    {
        foreach (var shv in set!.Variables!)
            if (cm.Words.Wordings.StartsWith(W, shv.MatchWordingText))
                return shv;
        return null;
    }

    public static SharedVariableAccessList? NewAccessList(CompilerModule cm) => new() { Sets = [] };

    public static void AddSetToAccessList(CompilerModule cm, SharedVariableAccessList? access, SharedVariableSet? set)
    {
        if (access is not null)
        {
            foreach (var existing in access.Sets!)
                if (existing == set)
                    return;
            access.Sets!.Add(set!);
        }
    }

    public static void AppendAccessList(CompilerModule cm, SharedVariableAccessList? access, SharedVariableAccessList? extras)
    {
        if ((extras is not null) && (access is not null))
            foreach (var set in extras.Sets!.ToList())
                AddSetToAccessList(cm, access, set);
    }

    public static SharedVariable? ParseFromAccessList(CompilerModule cm, SharedVariableAccessList? access, Wording W)
    {
        if (Wordings.Empty(W)) return null;
        W = Articles.RemoveThe(cm.Linguistics, W);
        if (access is not null)
            foreach (var set in access.Sets!)
            {
                foreach (var shv in set.Variables!)
                    if (cm.Words.Wordings.Match(shv.Name, W))
                        return shv;
            }
        return null;
    }

    public static void LogAccessList(CompilerModule cm, SharedVariableAccessList? list)
    {
        var f = cm.Foundation;
        if (list is not null)
        {
            f.Log("Shared access list = { ");
            var n = 1;
            foreach (var set in list.Sets!)
            {
                if (n++ > 1) f.Log(", ");
                LogSet(cm, set);
            }
            f.Log(" }\n");
        }
        else
        {
            f.Log("No access list\n");
        }
    }

    public static void LogSet(CompilerModule cm, SharedVariableSet? set)
    {
        var f = cm.Foundation;
        if (set is not null)
        {
            f.Log("{ ");
            var n = 1;
            foreach (var shv in set.Variables!)
            {
                if (n++ > 1) f.Log(", ");
                f.Log("%W", shv.Name);
            }
            f.Log(" }");
        }
        else
        {
            f.Log("null");
        }
    }
}
