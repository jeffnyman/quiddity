// Ported from Inform 7, runtime module: Chapter 6/Property Values.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int PropertyTraverseCount; // property_traverse_count
}

public static partial class RTPropertyValues
{
    private const string W_ = "inform7/runtime-module/Chapter 6/Property Values.w";

    public static void CompileValuesForInstance(CompilerModule cm, Instance? I) =>
        EmitSubject(cm, Instances.AsSubject(cm, I));

    public static void CompileValuesForKind(CompilerModule cm, Kind? K)
    {
        EmitSubject(cm, KindSubjects.FromKind(cm, K));
        CheckKindCanHaveProperty(cm, K);
    }

    public static void EmitSubject(CompilerModule cm, InferenceSubject? subj)
    {
        var f = cm.Foundation;
        f.LogIf(KnowledgeModule.ObjectCompilationDa, "Compiling properties for $j\n", subj);
        cm.Syntax.CurrentSentence = subj!.InfsCreatedAt;
        var save = Packaging.Enter(RTPropertyPermissions.Home(cm, subj));
        {
            // Create the property-value-holding package for this subject
            var iname = RTPropertyPermissions.Owner(cm, subj);
            if (iname is null) InternalErrorException.Raise("unsupported subject for emission", "inform7/runtime-module/Chapter 6/Property Values.w", 43);
            Interventions.MakeForSubject(cm, iname, subj);
        }
        BeginTraverse(cm);
        {
            // Emit the actual definitions of the property values
            foreach (var inf in Inferences.KnowledgeLoop(cm, subj, cm.Knowledge.PropertyInf))
            {
                var prn = PropertyInferences.GetProperty(cm, inf);
                cm.Syntax.CurrentSentence = Inferences.WhereInferred(cm, inf);
                f.LogIf(KnowledgeModule.ObjectCompilationDa, "Compiling property $Y\n", prn);
                CompilePropertyValue(prn);
            }
        }
        {
            // Emit default values for any remaining permitted properties
            for (var infs = subj; infs is not null; infs =
                InferenceSubjects.NarrowestBroaderSubject(cm, infs))
            {
                var perms = InferenceSubjects.GetPermissions(cm, infs);
                if (perms is null) continue;
                foreach (var pp in perms)
                {
                    var prn = PropertyPermissions.GetProperty(cm, pp);
                    if (infs == subj ||
                        KindsBehaviour.UsesBlockValues(cm.Kinds, ValueProperties.Kind(cm, prn)))
                        CompilePropertyValue(prn);
                }
            }
        }
        Packaging.Exit(Emit.Tree(cm), save);
        f.LogIf(KnowledgeModule.ObjectCompilationDa, "Compilation of $j complete\n", subj);

        // Compile the value of this property
        void CompilePropertyValue(Property? prn)
        {
            if (VisitedInTraverse(cm, prn) == 0 &&
                RTProperties.CanBeCompiled(cm, prn) != 0)
            {
                if (Properties.IsEitherOr(cm, prn) != 0 &&
                    RTProperties.StoredInNegation(cm, prn) != 0)
                    prn = EitherOrProperties.GetNegation(cm, prn);
                var save2 = Packaging.Enter(RTPropertyPermissions.Home(cm, subj));
                var VH = Holsters.New(Holsters.InterDataVhmode);
                Properties.CompileInferredValue(cm, VH, subj, prn);
                var val = Holsters.UnholsterToPair(VH);
                Emit.Propertyvalue(cm, prn, RTPropertyPermissions.Owner(cm, subj), val);
                Packaging.Exit(Emit.Tree(cm), save2);
            }
        }
    }

    public static void BeginTraverse(CompilerModule cm) => cm.Runtime.PropertyTraverseCount++;

    public static int VisitedInTraverse(CompilerModule cm, Property? prn)
    {
        var count = cm.Runtime.PropertyTraverseCount;
        if (prn!.CompilationData.VisitedOnTraverse == count) return 1;
        prn.CompilationData.VisitedOnTraverse = count;
        if (Properties.IsEitherOr(cm, prn) != 0)
        {
            var prnbar = EitherOrProperties.GetNegation(cm, prn);
            if (prnbar is not null) prnbar.CompilationData.VisitedOnTraverse = count;
        }
        return 0;
    }

    public static void CheckKindCanHaveProperty(CompilerModule cm, Kind? K)
    {
        var km = cm.Kinds;
        if (KindsBehaviour.IsObject(km, K)) return;
        if (!KindsBehaviour.Definite(km, K)) return;
        var pm = cm.Problems;
        foreach (var IOf in Instances.LoopOverInstances(cm, K))
            for (var infs = Instances.AsSubject(cm, IOf); infs is not null;
                infs = InferenceSubjects.NarrowestBroaderSubject(cm, infs))
            {
                var perms = InferenceSubjects.GetPermissions(cm, infs);
                if (perms is null) continue;
                foreach (var pp in perms)
                {
                    Property? prn;
                    if ((prn = PropertyPermissions.GetProperty(cm, pp)) is not null &&
                        RTProperties.CanBeCompiled(cm, prn) != 0 &&
                        cm.Foundation.Errors.ProblemCount == 0 &&
                        RTProperties.HasBeenTranslated(cm, prn) != 0 &&
                        Properties.IsEitherOr(cm, prn) != 0)
                    {
                        // Bitch about our implementation woes, like it's not our fault
                        cm.Syntax.CurrentSentence = PropertyPermissions.WhereGranted(cm, pp);
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        CoreProblems.QuoteProperty(cm, 2, prn);
                        CoreProblems.QuoteKind(cm, 3, K);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_AnomalousProperty", W_, 148));
                        PM.IssueProblemSegment(pm,
                            "Sorry, but I'm going to have to disallow the sentence %1, even " +
                            "though it asks for something reasonable. A very small number " +
                            "of either-or properties with meanings special to Inform, like '%2', " +
                            "are restricted so that only kinds of object can have them. Since " +
                            "%3 isn't a kind of object, it can't be said to be %2. %P" +
                            "Probably you only need to call the property something else. The " +
                            "built-in meaning would only make sense if it were a kind of object " +
                            "in any case, so nothing is lost. Sorry for the inconvenience, all " +
                            "the same; there are good implementation reasons.");
                        PM.IssueProblemEnd(pm);
                    }
                }
            }
    }
}
