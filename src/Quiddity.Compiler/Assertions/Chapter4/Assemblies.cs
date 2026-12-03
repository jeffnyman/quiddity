// Ported from Inform 7, assertions module: Chapter 4/Assemblies.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>generalisation</c>.</summary>
public sealed class Generalisation : Allocated
{
    public ParseNode? LookFor;
    public ParseNode? WhatToMake;
    public ParseNode? SubstituteAt;
    public Generalisation? Next;
}

/// <summary>Upstream's <c>application</c>.</summary>
public sealed class Application
{
    public InferenceSubject? GeneralisationOwner;
    public Generalisation? LatestApplied;
    public Application? Next;
}

/// <summary>Upstream's <c>assemblies_data</c>.</summary>
public sealed class AssembliesData
{
    public Generalisation? GeneralisationList;
    public Application? ApplicationsSoFar;
    public InferenceSubject? NamedAfter;
    public Wording NamedAfterText;
}

public sealed partial class AssertionsModule
{
    public const int MaxAssemblySize = 500; // MAX_ASSEMBLY_SIZE

    public int ImplicitRecursionException; // implicit_recursion_exception
}

public static partial class AssertionsAssemblies
{
    public static void InitialiseAssembliesData(CompilerModule cm, AssembliesData? ad) =>
        throw Seam.NotPorted("Assertions__Assemblies__initialise_assemblies_data");

    public static void NameObjectAfter(CompilerModule cm, InferenceSubject? infs, InferenceSubject? after, Wording W) =>
        throw Seam.NotPorted("Assertions__Assemblies__name_object_after");

    public static InferenceSubject? WhatThisIsNamedAfter(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("Assertions__Assemblies__what_this_is_named_after");

    public static Wording GetNamedAfterText(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("Assertions__Assemblies__get_named_after_text");

    public static void MakeGeneralisation(CompilerModule cm, ParseNode? lookFor, ParseNode? whatToMake) =>
        throw Seam.NotPorted("Assertions__Assemblies__make_generalisation");

    public static int SubtreeMentionsKind(CompilerModule cm, ParseNode? subtree, InferenceSubject? k, int level) =>
        throw Seam.NotPorted("Assertions__Assemblies__subtree_mentions_kind");

    public static void EnsureAllGeneralisationsMade(CompilerModule cm, InferenceSubject? k) =>
        throw Seam.NotPorted("Assertions__Assemblies__ensure_all_generalisations_made");

    public static void SatisfiesGeneralisations(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("Assertions__Assemblies__satisfies_generalisations");

    public static void SatisfiesGeneralisation(CompilerModule cm, InferenceSubject? infs, Generalisation? g) =>
        throw Seam.NotPorted("Assertions__Assemblies__satisfies_generalisation");
}
