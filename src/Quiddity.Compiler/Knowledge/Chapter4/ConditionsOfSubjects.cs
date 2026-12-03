// Ported from Inform 7, knowledge module: Chapter 4/Conditions of Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>condition_of_subject</c>.</summary>
public sealed class ConditionOfSubject : Allocated
{
    public InferenceSubject? ConditionOf;
    public int ConditionAnonymouslyNamed;
}

public static partial class ConditionsOfSubjects
{
    private const string Section = "Chapter 4/Conditions of Subjects.w";

    public static ConditionOfSubject? New(CompilerModule cm, InferenceSubject? subj, int anon)
    {
        var cos = cm.Foundation.Memory.Create<ConditionOfSubject>();
        cos.ConditionOf = subj;
        cos.ConditionAnonymouslyNamed = anon;
        return cos;
    }

    public static Property? Parse(CompilerModule cm, InferenceSubject? infs, Wording condW, ParseNode? set, ref int already)
    {
        var anon = 0;
        already = 0;
        if (Wordings.Empty(condW))
        {
            Kind? commonKind = null;
            Wording commonKindSettingOptW = Wordings.EmptyWording, wrongKindOptW = Wordings.EmptyWording;
            // Find the common kind of the options, if there is one
            for (var option = set; option is not null; option = option.Down?.Next)
            {
                Wording optW;
                if (Node.GetType(option) == Diagrams.AndNt)
                    optW = Node.GetText(option.Down);
                else
                    optW = Node.GetText(option);
                var adj = Adjectives.Parse(cm.Linguistics, optW);
                if (adj is not null)
                {
                    var I = AdjectiveAmbiguity.HasEnumerativeMeaning(cm, adj);
                    var K = I is not null ? Instances.ToKind(cm, I) : null;
                    if (commonKind is null)
                    {
                        commonKind = K;
                        commonKindSettingOptW = optW;
                    }
                    else if (!KindsK.Eq(K, commonKind))
                    {
                        wrongKindOptW = optW;
                    }
                }
                else
                {
                    wrongKindOptW = optW;
                }
            }
            if (commonKind is not null)
            {
                // Use the property with the same name as the common kind, if there is one
                var prn = Properties.PropertyWithSameNameAs(cm, commonKind);
                if (Wordings.Nonempty(wrongKindOptW))
                {
                    PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteKind(cm, 2, commonKind);
                    PM.QuoteWording(cm.Problems, 3, commonKindSettingOptW);
                    PM.QuoteWording(cm.Problems, 4, wrongKindOptW);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        KnowledgeSigils.P("PM_MixedExistingConstants", Section, 91));
                    PM.IssueProblemSegment(cm.Problems,
                        "In %1, one of the values you supply as a possibility is '%3', " +
                        "but this already has a meaning (as %2). This might be okay if " +
                        "every other possibility was also %2, but '%4' isn't.");
                    PM.IssueProblemEnd(cm.Problems);
                }
                else if (prn is null)
                {
                    PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteKind(cm, 2, commonKind);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        KnowledgeSigils.P("BelievedImpossible", Section, 101));
                    PM.IssueProblemSegment(cm.Problems,
                        "In %1, every value you supply as a possibility is %2. " +
                        "That would be okay if it were a property which is a condition " +
                        "of something, but it isn't.");
                    PM.IssueProblemEnd(cm.Problems);
                }
                else
                {
                    already = 1;
                    return prn;
                }
            }
            // Make up a name for the condition
            var ct = 0;
            foreach (var cos in cm.Foundation.Memory.LoopOver<ConditionOfSubject>())
                if (cos.ConditionOf == infs && cos.ConditionAnonymouslyNamed != 0)
                    ct++;
            var feeds = cm.Words.Feeds;
            var id = feeds.Begin();
            var W2 = InferenceSubjects.GetNameText(cm, infs);
            if (Wordings.Nonempty(W2)) feeds.FeedWording(W2);
            else feeds.FeedText(Str.Literal(" nameless "));
            feeds.FeedText(Str.Literal(" condition "));
            if (ct > 0)
            {
                var numb = Str.New();
                cm.Foundation.WriteTo(numb, " %d ", ct + 1);
                feeds.FeedText(numb);
            }
            condW = feeds.End(id);
            anon = 1;
        }
        // Create a property for the condition
        var prop = PropositionsAbstract.ToCreateSomething(cm, null, condW);
        prop = Propositions.Concatenate(cm.Calculus, prop, PropositionsAbstract.ToMakeAKind(cm, cm.Kinds.KValue));
        Assert.True(cm, prop, cm.Knowledge.PrevailingMood);

        var p = ValueProperties.Obtain(cm, condW);
        p!.ValueData!.AsConditionOfSubject = New(cm, infs, anon);
        return p;
    }

    public static InferenceSubject? OfWhat(CompilerModule cm, Property? prn)
    {
        if (prn is null || prn.EitherOrData is not null) return null;
        if (prn.ValueData!.AsConditionOfSubject is null) return null;
        return prn.ValueData.AsConditionOfSubject.ConditionOf;
    }
}
