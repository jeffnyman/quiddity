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

/// <summary>
/// Generalisations such as "Every room contains a lamp", which make assemblies of
/// objects whenever a new instance of a kind is made (upstream's <c>Assertions::Assemblies::</c>).
/// </summary>
public static partial class AssertionsAssemblies
{
    public static void InitialiseAssembliesData(CompilerModule cm, AssembliesData? ad)
    {
        ad!.GeneralisationList = null;
        ad.ApplicationsSoFar = null;
        ad.NamedAfter = null;
        ad.NamedAfterText = Wordings.EmptyWording;
    }

    public static void NameObjectAfter(CompilerModule cm, InferenceSubject? infs, InferenceSubject? after, Wording W)
    {
        var ad = InferenceSubjects.GetAssembliesData(cm, infs)!;
        ad.NamedAfter = after;
        ad.NamedAfterText = W;
    }

    public static InferenceSubject? WhatThisIsNamedAfter(CompilerModule cm, InferenceSubject? infs) =>
        InferenceSubjects.GetAssembliesData(cm, infs)!.NamedAfter;

    public static Wording GetNamedAfterText(CompilerModule cm, InferenceSubject? infs) =>
        InferenceSubjects.GetAssembliesData(cm, infs)!.NamedAfterText;

    public static void MakeGeneralisation(CompilerModule cm, ParseNode? lookFor, ParseNode? whatToMake)
    {
        ParseNode? everyNode = null;
        if (Node.GetType(lookFor) == (uint)CoreModule.EveryNt) everyNode = lookFor;
        else if ((lookFor!.Down is not null) && (Node.GetType(lookFor.Down) == (uint)CoreModule.EveryNt))
            everyNode = lookFor.Down;
        else InternalErrorException.Raise("Generalisation without EVERY node", "inform7/assertions-module/Chapter 4/Assemblies.w", 112);
        var k = AssertionsNodeAnnotations.Subject.Get(everyNode);
        if (k is null) InternalErrorException.Raise("Malformed EVERY node", "inform7/assertions-module/Chapter 4/Assemblies.w", 114);

        if ((SubtreeMentionsKind(cm, lookFor, k, 0) != 0) ||
            (SubtreeMentionsKind(cm, whatToMake, k, 0) != 0))
        {
            // Issue an infinite regress of assemblies problem message
            cm.Foundation.Log("Generalisation:\n");
            cm.Foundation.Log("$T", lookFor);
            cm.Foundation.Log("$T", whatToMake);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_AssemblyRegress", "inform7/assertions-module/Chapter 4/Assemblies.w", 188),
                "this generalisation would be too dangerous",
                "because it would lead to infinite regress in the assembly process. Sometimes " +
                "this happens if you have set up matters with text like 'A container is in every " +
                "container.'.");
            return;
        }

        {
            // Forbid generalisations about kinds of value which are not objects or enumerations
            var instanceKind = KindSubjects.ToNonobjectKind(cm, k);
            if ((instanceKind is not null) &&
                (!KindsBehaviour.IsObject(cm.Kinds, instanceKind)) &&
                (!KindsBehaviour.HasNamedConstantValues(cm.Kinds, instanceKind)))
            {
                cm.Foundation.Log("$T", lookFor);
                cm.Foundation.Log("$T", whatToMake);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_AssemblyOnFixedKind", "inform7/assertions-module/Chapter 4/Assemblies.w", 148),
                    "this generalisation can't be made",
                    "because I only use generalisations to talk about values which can be " +
                    "created as needed, like things or scenes - not about those always " +
                    "existing in fixed ranges, like numbers or times.");
                return;
            }
        }
        {
            // Forbid generalisations with "every" on both sides
            if ((whatToMake is not null) && (Node.GetType(whatToMake.Down) == (uint)CoreModule.EveryNt))
            {
                cm.Foundation.Log("$T", lookFor);
                cm.Foundation.Log("$T", whatToMake);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_AssemblyOnBothSides", "inform7/assertions-module/Chapter 4/Assemblies.w", 160),
                    "this generalisation can't be made",
                    "because it uses 'every' or some similar generalisation on both sides, " +
                    "which is too rich for my taste.");
                return;
            }
        }
        {
            // If the thing to make is a description, refine it from that description
            var val = AssertionsNodeAnnotations.Evaluation.Get(whatToMake);
            if ((val is not null) && (Descriptions.IsAdjectivesPlusKind(cm, val) != 0))
                Refiner.RefineFromSimpleDescription(cm, whatToMake, Node.Duplicate(val));
        }

        Node.SetText(everyNode, Wordings.EmptyWording);

        var g = cm.Foundation.Memory.Create<Generalisation>();
        g.LookFor = lookFor;
        g.WhatToMake = whatToMake;
        g.SubstituteAt = everyNode;

        {
            // Add the generalisation to the end of the list for the kind
            var ad = InferenceSubjects.GetAssembliesData(cm, k)!;
            if (ad.GeneralisationList is null)
                ad.GeneralisationList = g;
            else
            {
                var g2 = ad.GeneralisationList;
                while (g2.Next is not null) g2 = g2.Next;
                g2.Next = g;
            }
            g.Next = null;
        }

        Annotations.WriteInt(cm.Syntax.CurrentSentence, CoreModule.YouCanIgnoreAnnot, 1);

        cm.Foundation.LogIf(AssertionsModule.AssembliesDa, "Assembly on $j:\n- - - -\nLook for: $T\nMake: $T- - - -\n\n",
            k, g.LookFor, g.WhatToMake);

        EnsureAllGeneralisationsMade(cm, k);
    }

    public static int SubtreeMentionsKind(CompilerModule cm, ParseNode? subtree, InferenceSubject? k, int level)
    {
        if ((Node.GetType(subtree) == Diagrams.CommonNounNt) &&
                (AssertionsNodeAnnotations.Subject.Get(subtree) == k)) return 1;
        if ((subtree!.Down is not null) && (SubtreeMentionsKind(cm, subtree.Down, k, level + 1) != 0))
            return 1;
        if ((level > 0) && (subtree.Next is not null) && (SubtreeMentionsKind(cm, subtree.Next, k, level) != 0))
            return 1;
        return 0;
    }

    public static void EnsureAllGeneralisationsMade(CompilerModule cm, InferenceSubject? k)
    {
        foreach (var infs in cm.Foundation.Memory.LoopOver<InferenceSubject>())
            if ((InferenceSubjects.IsWithin(cm, infs, k) != 0) && (KindSubjects.ToKind(cm, infs) is null))
                SatisfiesGeneralisations(cm, infs);
    }

    public static void SatisfiesGeneralisations(CompilerModule cm, InferenceSubject? infs)
    {
        if (KindSubjects.ToKind(cm, infs) is not null) return;
        for (var k = InferenceSubjects.NarrowestBroaderSubject(cm, infs); k is not null;
            k = InferenceSubjects.NarrowestBroaderSubject(cm, k))
        {
            Application? app;
            for (app = InferenceSubjects.GetAssembliesData(cm, infs)!.ApplicationsSoFar; app is not null; app = app.Next)
                if (app.GeneralisationOwner == k)
                    break;
            // Apply all generalisations about K not yet applied
            var ignoreUpTo = app?.LatestApplied;
            for (var g = InferenceSubjects.GetAssembliesData(cm, k)!.GeneralisationList; g is not null; g = g.Next)
            {
                if (ignoreUpTo is not null)
                {
                    if (g == ignoreUpTo) ignoreUpTo = null;
                    continue;
                }
                if (app is null)
                {
                    // Create a new application record
                    app = new Application
                    {
                        GeneralisationOwner = k,
                        Next = InferenceSubjects.GetAssembliesData(cm, infs)!.ApplicationsSoFar,
                    };
                    InferenceSubjects.GetAssembliesData(cm, infs)!.ApplicationsSoFar = app;
                }
                app.LatestApplied = g;
                SatisfiesGeneralisation(cm, infs, g);
            }
        }
    }

    public static void SatisfiesGeneralisation(CompilerModule cm, InferenceSubject? infs, Generalisation? g)
    {
        InferenceSubject? counterpart = null; var snatcher = 0;
        if (PluginCalls.DetectBodysnatching(cm, infs, ref snatcher, ref counterpart) != 0)
        {
            cm.Foundation.LogIf(AssertionsModule.AssembliesDa, "Body-snatcher found! Subj $j, snatcher %d, counterpart $j\n",
                infs, snatcher, counterpart);
            if (snatcher != 0) return;
        }
        var infsK = AssertionsNodeAnnotations.Subject.Get(g!.SubstituteAt);
        {
            // Throw a problem if the assembly is apparently infinite
            if (cm.Assertions.ImplicitRecursionException != 0) return;
            if (Annotations.ReadInt(cm.Syntax.CurrentSentence, CoreModule.ImplicitnessCountAnnot) >= AssertionsModule.MaxAssemblySize)
            {
                cm.Assertions.ImplicitRecursionException = 1;
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteSubject(cm, 2, infsK);
                var max = AssertionsModule.MaxAssemblySize;
                Quiddity.Problems.Problems.QuoteNumber(cm.Problems, 3, max);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_AssemblyLoop", "inform7/assertions-module/Chapter 4/Assemblies.w", 354));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "Making a new %2 seems to result in an assembly which can never end, " +
                    "or which at any rate led to some %3 further constructions " +
                    "before I panicked. This problem tends to occur if instructions " +
                    "are given which cause kinds to create each other forever: " +
                    "for instance, 'Every device is on a supporter. Every supporter " +
                    "is in a container. Every container is part of a device.'");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                return;
            }
        }

        var newSentence = Node.New(cm.Syntax, NodeType.SentenceNt);

        // Mark the new sentence as implicit and with the text of the current one
        AssertionsNodeAnnotations.ImplicitInCreationOf.Set(newSentence, infs);
        Annotations.WriteInt(newSentence, CoreModule.ImplicitnessCountAnnot,
            Annotations.ReadInt(cm.Syntax.CurrentSentence, CoreModule.ImplicitnessCountAnnot) + 1);
        Node.SetText(newSentence, Node.GetText(cm.Syntax.CurrentSentence));

        // Temporarily give the EVERY node the subject of the instance
        Refiner.GiveSubjectToNoun(cm, g.SubstituteAt, infs);

        // Copy the two subtrees into the new sentence
        newSentence.Down = Node.New(cm.Syntax, Diagrams.VerbNt);
        newSentence.Down.Next = Node.New(cm.Syntax, (uint)CoreModule.CreatedNt);
        Node.CopySubtree(g.LookFor, newSentence.Down.Next, 0);
        newSentence.Down.Next.Next = Node.New(cm.Syntax, (uint)CoreModule.CreatedNt);
        Node.CopySubtree(g.WhatToMake, newSentence.Down.Next.Next, 0);
        newSentence.Down.Next.Next.Next = null;

        // Restore the EVERY node
        Node.SetType(g.SubstituteAt!, (uint)CoreModule.EveryNt);
        AssertionsNodeAnnotations.Subject.Set(g.SubstituteAt!, infsK);

        // Insert the new sentence after the current assembly position
        var gps = cm.Assertions.GlobalPassState;
        newSentence.Next = gps.AssemblyPosition!.Next;
        gps.AssemblyPosition.Next = newSentence;
        gps.AssemblyPosition = newSentence;

        cm.Foundation.LogIf(AssertionsModule.AssembliesDa,
            "Subject $j satisfies generalisation %d (from $j), making sentence:\n$T\n",
            infs, g.AllocationId, infsK, newSentence);
    }
}
