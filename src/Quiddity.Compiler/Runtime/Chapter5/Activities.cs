// Ported from Inform 7, runtime module: Chapter 5/Activities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Compiler.Runtime.RuntimeModule;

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

/// <summary>Compiling activities (upstream's <c>RTActivities::</c>).</summary>
public static partial class RTActivities
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Activities.w";

    public static ActivityCompilationData? NewCompilationData(CompilerModule cm, Activity? av, Wording doc)
    {
        var acd = new ActivityCompilationData
        {
            Translated = 0,
            TranslatedName = null,
            AvPackage = Hierarchy.LocalPackage(cm, ActivitiesHap),
        };
        acd.ValueIname = Hierarchy.MakeInameWithMemo(cm, ActivityValueHl, acd.AvPackage, av!.Name);
        acd.TranslatedIname = null;
        acd.VariablesId = Hierarchy.MakeInameIn(cm, ActivityShvIdHl, acd.AvPackage);
        acd.AvDocumentationSymbol = doc;
        acd.CrossReferences = null;
        return acd;
    }

    public static InterName? Iname(CompilerModule cm, Activity? av) => av!.CompilationData.ValueIname;

    public static InterName? IdTranslated(CompilerModule cm, Activity? av)
    {
        var cd = av!.CompilationData;
        if (Str.Len(cd.TranslatedName) == 0) return null;
        if (cd.TranslatedIname is null)
        {
            cd.TranslatedIname = InterNames.ExplicitlyNamed(cd.TranslatedName, cd.AvPackage);
            Hierarchy.MakeAvailable(cm, cd.TranslatedIname);
        }
        return cd.TranslatedIname;
    }

    public static PackageRequest? RulebookPackage(CompilerModule cm, Activity? av, int N)
    {
        var pack = av!.CompilationData.AvPackage;
        switch (N)
        {
            case 0: return Hierarchy.MakePackageIn(cm, ActivityBeforeRbHl, pack);
            case 1: return Hierarchy.MakePackageIn(cm, ActivityForRbHl, pack);
            case 2: return Hierarchy.MakePackageIn(cm, ActivityAfterRbHl, pack);
        }
        InternalErrorException.Raise("bad activity rulebook", "inform7/runtime-module/Chapter 5/Activities.w", 69);
        return null;
    }

    public static void AnnotateListForCrossReferences(CompilerModule cm, ActivityList? avl, IdBody? idb)
    {
        for (; avl is not null; avl = avl.Next)
            if (avl.Activity is not null)
            {
                var av = avl.Activity;
                var acr = new ActivityCrossref
                {
                    Next = av.CompilationData.CrossReferences,
                };
                av.CompilationData.CrossReferences = acr;
                acr.RuleDependent = idb;
            }
    }

    public static void Translate(CompilerModule cm, Activity? av, Wording W)
    {
        var cd = av!.CompilationData;
        if (cd.Translated != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TranslatesActivityAlready", SectionFile, 89),
                "this activity has already been translated",
                "so there must be some duplication somewhere.");
            return;
        }
        cd.Translated = 1;
        cd.TranslatedName = Str.New();
        cm.Foundation.WriteTo(cd.TranslatedName, "%N", Wordings.FirstWn(W));
    }

    public static void Compile(CompilerModule cm)
    {
        foreach (var av in cm.Foundation.Memory.LoopOver<Activity>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "activity '%W'", av.Name);
            Sequence.Queue(cm, CompilationAgent, av, desc);
        }
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var av = (Activity)t!.Data!;
        var pack = av.CompilationData.AvPackage;
        var iname = Hierarchy.MakeInameIn(cm, ActivityIdHl, pack);
        Emit.NumericConstant(cm, iname, 0);
        var translated = IdTranslated(cm, av);
        if (translated is not null) Emit.InameConstant(cm, translated, cm.Kinds.KValue, iname);

        Emit.InameConstant(cm, av.CompilationData.ValueIname, cm.Kinds.KValue, iname);

        Hierarchy.ApplyMetadataFromWording(cm, pack, ActivityNameMdHl, av.Name);
        Hierarchy.ApplyMetadataFromNumber(cm, pack, ActivityAtMdHl, (uint)Wordings.FirstWn(av.Name));

        Hierarchy.ApplyMetadataFromIname(cm, pack, ActivityBeforeMdHl, RTRulebooks.IdIname(cm, av.BeforeRules));
        Hierarchy.ApplyMetadataFromIname(cm, pack, ActivityForMdHl, RTRulebooks.IdIname(cm, av.ForRules));
        Hierarchy.ApplyMetadataFromIname(cm, pack, ActivityAfterMdHl, RTRulebooks.IdIname(cm, av.AfterRules));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, ActivityUfaMdHl, (uint)Activities.UsedByFutureActions(cm, av));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, ActivityHidMdHl, (uint)Activities.HideInDebugging(cm, av));

        var empty = 1;
        if (Rulebooks.IsEmpty(cm, av.BeforeRules) == 0) empty = 0;
        if (Rulebooks.IsEmpty(cm, av.ForRules) == 0) empty = 0;
        if (Rulebooks.IsEmpty(cm, av.AfterRules) == 0) empty = 0;
        Hierarchy.ApplyMetadataFromNumber(cm, pack, ActivityEmptyMdHl, (uint)empty);
        if (Wordings.Nonempty(av.CompilationData.AvDocumentationSymbol))
            Hierarchy.ApplyMetadataFromRawWording(cm, pack, ActivityDocumentationMdHl,
                Wordings.OneWord(Wordings.FirstWn(av.CompilationData.AvDocumentationSymbol)));

        if (SharedVariables.SetEmpty(cm, av.ActivityVariables) == 0)
        {
            var fn = Hierarchy.MakeInameIn(cm, ActivityVarcFnHl, pack);
            RTSharedVariables.CompileCreatorFn(cm, av.ActivityVariables, fn);
            Hierarchy.ApplyMetadataFromIname(cm, pack, ActivityVarCreatorMdHl, fn);
        }
        Emit.NumericConstant(cm, av.CompilationData.VariablesId, 0);

        for (var acr = av.CompilationData.CrossReferences; acr is not null; acr = acr.Next)
        {
            var idb = acr.RuleDependent;
            var at = ImperativeDefinitions.BodyAt(cm, idb);
            if (at is not null && Wordings.Nonempty(Node.GetText(at)))
            {
                var EP = Hierarchy.PackageWithin(cm, ActivityXrefsHap, pack);
                Hierarchy.ApplyMetadataFromRawWording(cm, EP, XrefTextMdHl, Node.GetText(at));
                Hierarchy.ApplyMetadataFromNumber(cm, EP, XrefAtMdHl, (uint)Wordings.FirstWn(Node.GetText(at)));
            }
        }

        var marker = av.CompilationData.TranslatedName;
        if (Str.Len(marker) > 0) Hierarchy.ApplyMetadata(cm, pack, ActivityIndexIdMdHl, marker);
    }
}
