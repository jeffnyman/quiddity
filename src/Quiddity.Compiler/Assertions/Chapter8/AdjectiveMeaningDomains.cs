// Ported from Inform 7, assertions module: Chapter 8/Adjective Meaning Domains.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>
/// Upstream's <c>adjective_domain_data</c>, which upstream holds by value: a domain is
/// replaced, never changed in place, except for the fields its determination fills in.
/// </summary>
public sealed class AdjectiveDomainData
{
    public Wording DomainText;
    public InferenceSubject? DomainInfs;
    public Kind? DomainKind;
    public int CurrentlyDetermining;
    public int ProblemsThrown;
}

/// <summary>
/// The domain of an adjective meaning: the range of values or objects it applies to
/// (upstream's <c>AdjectiveMeaningDomains::</c>).
/// </summary>
public static partial class AdjectiveMeaningDomains
{
    public static void Log(CompilerModule cm, AdjectiveDomainData? domain)
    {
        if (domain!.DomainInfs is null) cm.Foundation.Log("domain:'%W'?", domain.DomainText);
        else cm.Foundation.Log("domain:($j, %u)", domain.DomainInfs, domain.DomainKind);
    }

    public static void SetFromText(CompilerModule cm, AdjectiveMeaning? am, Wording W)
    {
        am!.Domain = NewFromText(cm, W)!;
        DetermineIfPossible(cm, am);
    }

    public static AdjectiveDomainData? NewFromText(CompilerModule cm, Wording W) => new()
    {
        DomainText = W,
        DomainInfs = null,
        DomainKind = null,
        CurrentlyDetermining = 0,
        ProblemsThrown = 0,
    };

    public static void SetFromKind(CompilerModule cm, AdjectiveMeaning? am, Kind? K) =>
        am!.Domain = NewFromKind(cm, K)!;

    public static AdjectiveDomainData? NewFromKind(CompilerModule cm, Kind? K)
    {
        var domain = NewFromText(cm, Wordings.EmptyWording)!;
        if ((K is null) || (KindsBehaviour.IsObject(cm.Kinds, K))) K = cm.Kinds.KObject;
        domain.DomainInfs = KindSubjects.FromKind(cm, K);
        domain.DomainKind = K;
        return domain;
    }

    public static void SetFromInstance(CompilerModule cm, AdjectiveMeaning? am, Instance? I) =>
        am!.Domain = NewFromInstance(cm, I)!;

    public static AdjectiveDomainData? NewFromInstance(CompilerModule cm, Instance? I)
    {
        var domain = NewFromText(cm, Wordings.EmptyWording)!;
        if (I is null) return NewFromKind(cm, cm.Kinds.KObject);
        domain.DomainInfs = Instances.AsSubject(cm, I);
        domain.DomainKind = Quiddity.Kinds.Kinds.Weaken(cm.Kinds, Instances.ToKind(cm, I), cm.Kinds.KObject);
        return domain;
    }

    public static void DetermineAll(CompilerModule cm)
    {
        foreach (var adj in cm.Foundation.Memory.LoopOver<Adjective>())
        {
            foreach (var am in AdjectiveAmbiguity.Data(adj).InDefnOrder!)
                Determine(cm, am);
            AdjectiveAmbiguity.Sort(cm, adj);
        }
    }

    public static void Determine(CompilerModule cm, AdjectiveMeaning? am) => DetermineInner(cm, am, 0);

    public static void DetermineIfPossible(CompilerModule cm, AdjectiveMeaning? am) => DetermineInner(cm, am, 1);

    public static int DetermineAvoidingCircularity(CompilerModule cm, AdjectiveMeaning? am)
    {
        if (am!.Domain.CurrentlyDetermining != 0)
        {
            // Issue a problem for a circularity
            if (cm.Foundation.Errors.ProblemCount == 0)
            {
                cm.Syntax.CurrentSentence = am.DefinedAt;
                StandardProblems.AdjectiveProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_AdjectiveCircular", "inform7/assertions-module/Chapter 8/Adjective Meaning Domains.w", 125),
                    am.IndexingText, am.Domain.DomainText,
                    "this doesn't really define an adjective",
                    "because it seems to be circular - it is involved in its own definition.");
            }
            return 0;
        }
        am.Domain.CurrentlyDetermining = 1;
        DetermineIfPossible(cm, am);
        am.Domain.CurrentlyDetermining = 0;
        return 1;
    }

    public static void DetermineInner(CompilerModule cm, AdjectiveMeaning? am, int suppressProblems)
    {
        if (am!.Domain.DomainInfs is not null) return; // as it is already determined

        cm.Syntax.CurrentSentence = am.DefinedAt;
        if (Wordings.Empty(am.Domain.DomainText))
            InternalErrorException.Raise("undeclared domain kind for AM", "inform7/assertions-module/Chapter 8/Adjective Meaning Domains.w", 139);
        ParseNode? supplied = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, am.Domain.DomainText) != 0)
            supplied = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        if (supplied is null)
        {
            IssueDomainUnknown(cm, am, suppressProblems);
            return;
        }
        // Reject domain as surreal if a constant other than an object
        if ((Node.Is(supplied, (uint)CoreModule.ConstantNt)) &&
            (Specifications.IsDescriptionLike(cm, supplied) == 0) &&
            (Rvalues.ToInstance(cm, supplied) is null))
        {
            if ((suppressProblems != 0) || (am.Domain.ProblemsThrown++ > 0)) return;
            cm.Syntax.CurrentSentence = am.DefinedAt;
            StandardProblems.AdjectiveProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_AdjDomainSurreal", "inform7/assertions-module/Chapter 8/Adjective Meaning Domains.w", 203),
                am.IndexingText, am.Domain.DomainText,
                "this isn't allowed as the domain of a definition",
                "since adjectives like this can be applied only to specific things, " +
                "kinds of things or kinds of values: so 'Definition: a door is ajar " +
                "if...' is fine, because a door is a kind of thing, and 'Definition: " +
                "a number is prime if ...' is fine too, but 'Definition: 5 is prime " +
                "if ...' is not allowed.");
            return;
        }
        Kind? K = null;
        if (Specifications.IsCondition(cm, supplied) != 0)
        {
            if (Specifications.ToKind(cm, supplied) is not null) K = Specifications.ToKind(cm, supplied);
            else K = cm.Kinds.KObject;
            // Reject domain of adjective if it is slippery
            if (Descriptions.IsQualified(cm, supplied) != 0)
            {
                if (am.Domain.ProblemsThrown++ > 0) return;
                cm.Syntax.CurrentSentence = am.DefinedAt;
                StandardProblems.AdjectiveProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_AdjDomainSlippery", "inform7/assertions-module/Chapter 8/Adjective Meaning Domains.w", 219),
                    am.IndexingText, am.Domain.DomainText,
                    "this is slippery",
                    "because it can change during play. Definitions can only be " +
                    "made in cases where it's clear for any given value or object " +
                    "what definition will apply. For instance, 'Definition: a " +
                    "door is shiny if ...' is fine, but 'Definition: an open " +
                    "door is shiny if ...' is not allowed - Inform wouldn't know " +
                    "whether or not to apply it to the Big Blue Door (say), since " +
                    "it would only apply some of the time.");
                return;
            }
        }
        else if (Rvalues.IsRvalue(cm, supplied) != 0)
            K = Rvalues.ToKind(cm, supplied);
        if (K is null)
        {
            IssueDomainUnknown(cm, am, suppressProblems);
            return;
        }
        if (KindsBehaviour.IsKindOfKind(K))
        {
            // Reject domain as vague
            if ((suppressProblems != 0) || (am.Domain.ProblemsThrown++ > 0)) return;
            cm.Syntax.CurrentSentence = am.DefinedAt;
            StandardProblems.AdjectiveProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_AdjDomainVague", "inform7/assertions-module/Chapter 8/Adjective Meaning Domains.w", 179),
                am.IndexingText, am.Domain.DomainText,
                "this isn't allowed as the domain of a definition",
                "since it potentially describes many different kinds, not just one.");
            return;
        }
        if ((cm.Kinds.KUnderstanding is not null) && (Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KUnderstanding)))
        {
            // Reject domain as topic
            if ((suppressProblems != 0) || (am.Domain.ProblemsThrown++ > 0)) return;
            cm.Syntax.CurrentSentence = am.DefinedAt;
            StandardProblems.AdjectiveProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_AdjDomainTopic", "inform7/assertions-module/Chapter 8/Adjective Meaning Domains.w", 189),
                am.IndexingText, am.Domain.DomainText,
                "this isn't allowed as the domain of a definition",
                "because 'topic' doesn't behave the way other kinds of value do when " +
                "it comes to making comparisons.");
            return;
        }
        var I = Rvalues.ToObjectInstance(cm, supplied);
        if (I is not null) supplied = Rvalues.FromInstance(cm, I);
        else if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
            supplied = Specifications.FromKind(cm, K);
        am.Domain.DomainInfs = InferenceSubjects.FromSpecification(cm, supplied);
        am.Domain.DomainKind = K;
    }

    /// <summary>Upstream's paragraph "Reject domain of adjective as unknown".</summary>
    private static void IssueDomainUnknown(CompilerModule cm, AdjectiveMeaning am, int suppressProblems)
    {
        if ((suppressProblems != 0) || (am.Domain.ProblemsThrown++ > 0)) return;
        cm.Syntax.CurrentSentence = am.DefinedAt;
        StandardProblems.AdjectiveProblem(cm.Problems, Task.SyntaxTree(cm),
            new Sigil("PM_AdjDomainUnknown", "inform7/assertions-module/Chapter 8/Adjective Meaning Domains.w", 169),
            am.IndexingText, am.Domain.DomainText,
            "this isn't a thing, a kind of thing or a kind of value",
            "and indeed doesn't have any meaning I can make sense of.");
    }

    public static Kind? GetKind(CompilerModule cm, AdjectiveMeaning? am)
    {
        if (am is null) return null;
        if (am.Domain.DomainInfs is null) return null;
        return am.Domain.DomainKind;
    }

    public static InferenceSubject? GetSubject(CompilerModule cm, AdjectiveMeaning? am)
    {
        if (am is null) return null;
        return am.Domain.DomainInfs;
    }

    public static int WeakMatch(CompilerModule cm, Kind? K1, AdjectiveMeaning? am)
    {
        var K2 = GetKind(cm, am);
        if (RTKindIDs.WeakIname(cm, K1) == RTKindIDs.WeakIname(cm, K2)) return 1;
        return 0;
    }

    public static int StrongMatch(CompilerModule cm, Kind? K1, InferenceSubject? infs, AdjectiveMeaning? am)
    {
        if (WeakMatch(cm, K1, am) != 0)
        {
            var I = InstanceSubjects.ToObjectInstance(cm, infs);
            if (I is null) return 1;
            while (infs is not null)
            {
                if (am!.Domain.DomainInfs == infs) return 1;
                infs = InferenceSubjects.NarrowestBroaderSubject(cm, infs);
            }
        }
        return 0;
    }

    public static int Cmp(CompilerModule cm, AdjectiveDomainData? domain1, AdjectiveDomainData? domain2)
    {
        if ((domain1!.DomainInfs is not null) && (domain2!.DomainInfs is null)) return 1;
        if ((domain1.DomainInfs is null) && (domain2!.DomainInfs is not null)) return -1;

        if (InferenceSubjects.IsStrictlyWithin(cm,
            domain1.DomainInfs, domain2!.DomainInfs) != 0) return 1;
        if (InferenceSubjects.IsStrictlyWithin(cm,
            domain2.DomainInfs, domain1.DomainInfs) != 0) return -1;

        var K1 = KindSubjects.ToNonobjectKind(cm, domain1.DomainInfs);
        var K2 = KindSubjects.ToNonobjectKind(cm, domain2.DomainInfs);
        if ((K1 is not null) && (K2 is not null))
        {
            var c1 = Quiddity.Kinds.Kinds.Compatible(cm.Kinds, K1, K2);
            var c2 = Quiddity.Kinds.Kinds.Compatible(cm.Kinds, K2, K1);
            if ((c1 == Quiddity.Kinds.Kinds.AlwaysMatch) && (c2 != Quiddity.Kinds.Kinds.AlwaysMatch)) return 1;
            if ((c1 != Quiddity.Kinds.Kinds.AlwaysMatch) && (c2 == Quiddity.Kinds.Kinds.AlwaysMatch)) return -1;
        }
        return 0;
    }
}
