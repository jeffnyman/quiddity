// Ported from Inform 7, assertions module: Chapter 8/Adjective Ambiguity.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>adjective_meaning_data</c>.</summary>
public sealed class AdjectiveMeaningData
{
    public List<AdjectiveMeaning>? InDefnOrder;
    public List<AdjectiveMeaning>? InPrecedenceOrder;
}

/// <summary>
/// The meanings of an adjective, which may be several, and how one is chosen
/// (upstream's <c>AdjectiveAmbiguity::</c>).
/// </summary>
public static partial class AdjectiveAmbiguity
{
    /// <summary>
    /// The meanings of an adjective: upstream holds these by value in the adjective,
    /// as its <c>ADJECTIVE_MEANING_LINGUISTICS_TYPE</c>.
    /// </summary>
    public static AdjectiveMeaningData Data(Adjective adj) => (AdjectiveMeaningData)adj.AdjectiveMeanings!;

    public static void NewSet(CompilerModule cm, Adjective? adj)
    {
        adj!.AdjectiveMeanings = new AdjectiveMeaningData
        {
            InDefnOrder = [],
            InPrecedenceOrder = [],
        };
    }

    public static Adjective? AddMeaningToAdjective(CompilerModule cm, AdjectiveMeaning? am, Adjective? adj)
    {
        Data(adj!).InDefnOrder!.Add(am!);
        am!.OwningAdjective = adj;
        return adj;
    }

    public static void Log(CompilerModule cm, Adjective? adj)
    {
        if (adj is null) { cm.Foundation.Log("<null-APH>\n"); return; }
        var n = 1;
        foreach (var am in Data(adj).InDefnOrder!)
        {
            cm.Foundation.Log("%d: %W ", n, am.IndexingText);
            AdjectiveMeaningDomains.Log(cm, am.Domain);
            n++;
        }
    }

    public static int CanBeAppliedTo(CompilerModule cm, Adjective? adj, Kind? K)
    {
        if (adj is not null)
        {
            foreach (var am in Data(adj).InDefnOrder!)
            {
                if (AdjectiveMeaningDomains.DetermineAvoidingCircularity(cm, am) == 0)
                    return 0;
                var amKind = AdjectiveMeaningDomains.GetKind(cm, am);
                if (KindsBehaviour.IsObject(cm.Kinds, amKind))
                {
                    if (K is null) return 1;
                    if (KindsBehaviour.IsObject(cm.Kinds, K)) return 1;
                }
                else
                {
                    if ((K is not null) && (!KindsBehaviour.IsObject(cm.Kinds, K)) &&
                        (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, K, amKind) == Quiddity.Kinds.Kinds.AlwaysMatch))
                        return 1;
                }
            }
        }
        return 0;
    }

    public static Instance? HasEnumerativeMeaning(CompilerModule cm, Adjective? adj)
    {
        foreach (var am in Data(adj!).InDefnOrder!)
            if (InstanceAdjectives.IsEnumerative(cm, am) != 0)
                return (Instance?)am.FamilySpecificData;
        return null;
    }

    /// <summary>
    /// Whether the adjective has a meaning as an either/or property, which is returned;
    /// if so, <paramref name="sense"/> is set to 0 for a negated meaning and 1 otherwise.
    /// </summary>
    public static Property? HasEitherOrPropertyMeaning(CompilerModule cm, Adjective? adj, ref int sense)
    {
        var holder = new int[] { sense };
        var prn = HasEitherOrPropertyMeaning(cm, adj, holder);
        sense = holder[0];
        return prn;
    }

    /// <summary>The same, for upstream's calls which pass no sense to set (as <c>null</c>).</summary>
    public static Property? HasEitherOrPropertyMeaning(CompilerModule cm, Adjective? adj, int[]? sense)
    {
        if (adj is not null)
            foreach (var am in Data(adj).InDefnOrder!)
                if (EitherOrPropertyAdjectives.Is(cm, am) != 0)
                {
                    if (sense is not null)
                    {
                        if (am.NegatedFrom is not null) sense[0] = 0;
                        else sense[0] = 1;
                    }
                    return (Property?)am.FamilySpecificData;
                }
        return null;
    }

    public static AdjectiveMeaning? FirstMeaning(CompilerModule cm, Adjective? adj)
    {
        if (adj is null) return null;
        var list = Data(adj).InDefnOrder!;
        return list.Count > 0 ? list[0] : null;
    }

    /// <summary>
    /// Sorts the meanings into order of precedence, by insertion: each meaning goes in
    /// front of the first already placed which it takes precedence over.
    /// </summary>
    public static void Sort(CompilerModule cm, Adjective? adj)
    {
        if (adj is null) InternalErrorException.Raise("tried to sort meanings for null adjective", "inform7/assertions-module/Chapter 8/Adjective Ambiguity.w", 161);
        var data = Data(adj!);
        foreach (var am in data.InDefnOrder!)
            AdjectiveMeaningDomains.DetermineIfPossible(cm, am);
        // Upstream empties the linked list, which leaves the old items, and their links, as
        // they were: a loop already walking the list (as compiling a support function does
        // when it sorts the meanings again) carries on through the old order. So the list
        // is replaced rather than cleared.
        data.InPrecedenceOrder = [];
        foreach (var am in data.InDefnOrder!)
        {
            var pos = 0;
            foreach (var am2 in data.InPrecedenceOrder)
            {
                if (Cmp(cm, am, am2) == 1) break;
                pos++;
            }
            data.InPrecedenceOrder.Insert(pos, am);
        }
    }

    public static int Cmp(CompilerModule cm, AdjectiveMeaning? am1, AdjectiveMeaning? am2)
    {
        if (am1 == am2) return 0;
        var d = AdjectiveMeaningDomains.Cmp(cm, am1!.Domain, am2!.Domain);
        if (d != 0) return d;
        if (am1.Domain.DomainInfs == am2.Domain.DomainInfs)
        {
            // Rank the meanings by which file they are defined in
            if ((Wordings.Nonempty(Node.GetText(am1.DefinedAt))) &&
                (Wordings.Nonempty(Node.GetText(am2.DefinedAt))) &&
                (InstanceAdjectives.IsEnumerative(cm, am1) == 0) &&
                (InstanceAdjectives.IsEnumerative(cm, am2) == 0))
            {
                var ef1 = Extensions.CorrespondingTo(
                    cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(Node.GetText(am1.DefinedAt))));
                var ef2 = Extensions.CorrespondingTo(
                    cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(Node.GetText(am2.DefinedAt))));
                if ((ef1 == ef2) || ((ef1 is not null) && (ef2 is not null)))
                {
                    cm.Syntax.CurrentSentence = am1.DefinedAt;
                    Quiddity.Problems.Problems.QuoteWordingAsSource(cm.Problems, 1, am1.IndexingText);
                    Quiddity.Problems.Problems.QuoteWordingAsSource(cm.Problems, 2, am2.IndexingText);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_AdjDomainDuplicated", "inform7/assertions-module/Chapter 8/Adjective Ambiguity.w", 209));
                    Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                        "The definitions %1 and %2 both try to cover the same situation: " +
                        "the same adjective applied to the exact same range. %P" +
                        "It's okay to override a definition in an extension with another " +
                        "one in the main source text, but it's not okay to define the same " +
                        "adjective twice over the same domain in the same file.");
                    Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                }
                if (ef1 is null) return 1;
                if (ef2 is null) return -1;
            }
        }
        return am2.AllocationId - am1.AllocationId;
    }

    public static int Assert(CompilerModule cm, Adjective? adj, Kind? kindDomain, InferenceSubject? infsToAssertOn,
        ParseNode? valToAssertOn, int parity)
    {
        Sort(cm, adj);
        foreach (var am in Data(adj!).InPrecedenceOrder!)
            if (AdjectiveMeaningDomains.StrongMatch(cm, kindDomain, infsToAssertOn, am) != 0)
                if (AdjectiveMeanings.Assert(cm, am, infsToAssertOn, parity) != 0)
                    return 1;
        return 0;
    }

    public static I6Schema? SchemaForTask(CompilerModule cm, Adjective? adj, Kind? kindDomain, int T)
    {
        if (kindDomain is null) kindDomain = cm.Kinds.KObject;
        Sort(cm, adj);
        foreach (var am in Data(adj!).InPrecedenceOrder!)
        {
            AdjectiveMeaningDomains.Determine(cm, am);
            if (AdjectiveMeaningDomains.WeakMatch(cm, kindDomain, am) == 0) continue;
            var i6s = AdjectiveMeanings.GetSchema(cm, am, T);
            if (i6s is not null) return i6s;
        }
        return null;
    }
}
