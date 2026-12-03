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
    public static SharedVariable? New(CompilerModule cm, SharedVariableSet? set, Wording W, Kind? K, int isActor) =>
        throw Seam.NotPorted("SharedVariables__new");

    public static InterName? GetOwnerIname(CompilerModule cm, SharedVariable? shv) =>
        throw Seam.NotPorted("SharedVariables__get_owner_iname");

    public static int GetIndex(CompilerModule cm, SharedVariable? shv) =>
        throw Seam.NotPorted("SharedVariables__get_index");

    public static Kind? GetKind(CompilerModule cm, SharedVariable? shv) =>
        throw Seam.NotPorted("SharedVariables__get_kind");

    public static NonlocalVariable? GetVariable(CompilerModule cm, SharedVariable? shv) =>
        throw Seam.NotPorted("SharedVariables__get_variable");

    public static int IsActor(CompilerModule cm, SharedVariable? shv) =>
        throw Seam.NotPorted("SharedVariables__is_actor");

    public static void SetMatchingText(CompilerModule cm, SharedVariable? shv, Wording W) =>
        throw Seam.NotPorted("SharedVariables__set_matching_text");

    public static Wording GetMatchingText(CompilerModule cm, SharedVariable? shv) =>
        throw Seam.NotPorted("SharedVariables__get_matching_text");

    public static SharedVariableSet? NewSet(CompilerModule cm, InterName? iname) =>
        throw Seam.NotPorted("SharedVariables__new_set");

    public static int SetEmpty(CompilerModule cm, SharedVariableSet? set) =>
        throw Seam.NotPorted("SharedVariables__set_empty");

    public static void AddToSet(CompilerModule cm, SharedVariable? shv, SharedVariableSet? set) =>
        throw Seam.NotPorted("SharedVariables__add_to_set");

    public static int SizeOfLargestSet(CompilerModule cm) =>
        throw Seam.NotPorted("SharedVariables__size_of_largest_set");

    public static SharedVariable? ParseMatchClause(CompilerModule cm, SharedVariableSet? set, Wording W) =>
        throw Seam.NotPorted("SharedVariables__parse_match_clause");

    public static SharedVariableAccessList? NewAccessList(CompilerModule cm) =>
        throw Seam.NotPorted("SharedVariables__new_access_list");

    public static void AddSetToAccessList(CompilerModule cm, SharedVariableAccessList? access, SharedVariableSet? set) =>
        throw Seam.NotPorted("SharedVariables__add_set_to_access_list");

    public static void AppendAccessList(CompilerModule cm, SharedVariableAccessList? access, SharedVariableAccessList? extras) =>
        throw Seam.NotPorted("SharedVariables__append_access_list");

    public static SharedVariable? ParseFromAccessList(CompilerModule cm, SharedVariableAccessList? access, Wording W) =>
        throw Seam.NotPorted("SharedVariables__parse_from_access_list");

    public static void LogAccessList(CompilerModule cm, SharedVariableAccessList? list) =>
        throw Seam.NotPorted("SharedVariables__log_access_list");

    public static void LogSet(CompilerModule cm, SharedVariableSet? set) =>
        throw Seam.NotPorted("SharedVariables__log_set");
}
