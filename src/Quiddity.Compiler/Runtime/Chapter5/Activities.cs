// Ported from Inform 7, runtime module: Chapter 5/Activities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>activity_compilation_data</c>.</summary>
public sealed class ActivityCompilationData
{
    public int Translated;
    public TextStream? TranslatedName;
    public PackageRequest? AvPackage;
    public InterName? ValueIname;
    public InterName? TranslatedIname;
    public InterName? VariablesId;
    public Wording AvDocumentationSymbol;
    public ActivityCrossref? CrossReferences;
}

/// <summary>Upstream's <c>activity_crossref</c>.</summary>
public sealed class ActivityCrossref
{
    public IdBody? RuleDependent;
    public ActivityCrossref? Next;
}

public static partial class RTActivities
{
    public static ActivityCompilationData? NewCompilationData(CompilerModule cm, Activity? av, Wording doc) =>
        throw Seam.NotPorted("RTActivities__new_compilation_data");

    public static InterName? Iname(CompilerModule cm, Activity? av) =>
        throw Seam.NotPorted("RTActivities__iname");

    public static InterName? IdTranslated(CompilerModule cm, Activity? av) =>
        throw Seam.NotPorted("RTActivities__id_translated");

    public static PackageRequest? RulebookPackage(CompilerModule cm, Activity? av, int N) =>
        throw Seam.NotPorted("RTActivities__rulebook_package");

    public static void AnnotateListForCrossReferences(CompilerModule cm, ActivityList? avl, IdBody? idb) =>
        throw Seam.NotPorted("RTActivities__annotate_list_for_cross_references");

    public static void Translate(CompilerModule cm, Activity? av, Wording W) =>
        throw Seam.NotPorted("RTActivities__translate");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTActivities__compile");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTActivities__compilation_agent");
}
