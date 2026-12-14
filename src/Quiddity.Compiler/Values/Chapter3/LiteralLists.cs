// Ported from Inform 7, values module: Chapter 3/Literal Lists.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Values;

/// <summary>Upstream's <c>literal_list</c>.</summary>
public sealed class LiteralList : Allocated
{
    public Wording UnbracedText;
    public ParseNode? ListText;
    public int ListedWithinCode;
    public Kind? EntryKind;
    public int KindsKnownToBeInconsistent;
    public int ExplicitlyCast;
    public LlistEntry? FirstLlistEntry;
    public PackageRequest? LlPackage;
    public InterName? LlIname;
}

/// <summary>Upstream's <c>llist_entry</c>.</summary>
public sealed class LlistEntry : Allocated
{
    public ParseNode? LlistEntryValue;
    public LlistEntry? NextLlistEntry;
}

public sealed partial class ValuesNonterminals
{
    private int SLiteralListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = Lists.At(cm, Lists.EmptyLiteral(cm, Wordings.LastWord(w)), w); break;
            case 1: xp = Lists.At(cm, (LiteralList?)rp[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ListContsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; xp = Lists.Add(cm, (ParseNode?)rp[1], (LiteralList?)rp[2], w, r[1]); break;
            case 1: x = 0; xp = Lists.Add(cm, (ParseNode?)rp[1], Lists.EmptyLiteral(cm, w), w, r[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ListEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; xp = rp[1]; break;
            case 1: x = 1; xp = Specifications.NewUNKNOWN(cm, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class Lists
{
    private const string SourceFile = "inform7/values-module/Chapter 3/Literal Lists.w";

    public static ParseNode? At(CompilerModule cm, LiteralList? L, Wording W) =>
        Rvalues.FromWordingOfList(cm, KindOfLl(cm, L, 0), W);

    public static LiteralList? EmptyLiteral(CompilerModule cm, Wording W)
    {
        var ll = FindLiteral(cm, Wordings.FirstWn(W)) ?? cm.Foundation.Memory.Create<LiteralList>();
        ll.UnbracedText = W;
        ll.EntryKind = cm.Kinds.KNil;
        ll.ListedWithinCode = 0;
        ll.KindsKnownToBeInconsistent = 0;
        ll.LlIname = null;
        ll.FirstLlistEntry = null;
        ll.ExplicitlyCast = 0;
        ll.ListText = null;
        ll.LlPackage = Emit.CurrentEnclosure(cm);
        TheHeap.EnsureBasicHeapPresent(cm);
        return ll;
    }

    public static LiteralList? FindLiteral(CompilerModule cm, int incipit)
    {
        foreach (var ll in cm.Foundation.Memory.LoopOver<LiteralList>())
            if (Wordings.FirstWn(ll.UnbracedText) == incipit)
                return ll;
        return null;
    }

    public static LiteralList? Add(CompilerModule cm, ParseNode? spec, LiteralList? ll, Wording W, int bad)
    {
        var lle = cm.Foundation.Memory.Create<LlistEntry>();
        lle.NextLlistEntry = ll!.FirstLlistEntry;
        ll.FirstLlistEntry = lle;
        lle.LlistEntryValue = spec;
        var ll2 = FindLiteral(cm, Wordings.FirstWn(W));
        if (ll2 is not null) ll = ll2;
        ll.UnbracedText = W;
        if (bad != 0) ll.KindsKnownToBeInconsistent = 1;
        return ll;
    }

    public static Kind? KindOfLl(CompilerModule cm, LiteralList? ll, int issueProblems)
    {
        var km = cm.Kinds;
        if (ll!.ExplicitlyCast != 0) return KindsOps.UnaryCon(km, km.ConListOf!, ll.EntryKind);
        var cs = cm.Syntax.CurrentSentence;
        if (issueProblems != 0)
        {
            ll.ListText ??= Diagrams.NewUnparsedNoun(cm.Linguistics, ll.UnbracedText);
            cm.Syntax.CurrentSentence = ll.ListText;
        }
        var K = km.KNil;
        for (var lle = ll.FirstLlistEntry; lle is not null; lle = lle.NextLlistEntry)
        {
            var spec = lle.LlistEntryValue;
            if (!Node.Is(spec, NodeType.UnknownNt))
            {
                if (AConditions.IsActionTESTVALUE(cm, spec) != 0)
                    Dash.CheckValueSilently(cm, spec, km.KStoredAction);
                else
                    Dash.CheckValueSilently(cm, spec, null);
            }
            spec = NonlocalVariables.SubstituteConstants(cm, spec);
            Kind? E = null;
            // Work out the entry kind E
            if (Node.Is(spec, NodeType.UnknownNt))
            {
                if (issueProblems != 0) IssueBadListEntryProblem(cm, spec);
                ll.KindsKnownToBeInconsistent = 1;
                E = K;
            }
            else if (!Node.Is(spec, SpecAnnot.ConstantNt) &&
                Lvalues.IsConstantNONLOCALVARIABLE(cm, spec) == 0)
            {
                if (issueProblems != 0)
                {
                    // Issue a nonconstant list entry problem
                    var pm = cm.Problems;
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    PM.QuoteWording(pm, 2, Node.GetText(spec));
                    CoreProblems.QuoteSpec(cm, 3, spec);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_NonconstantConstantListEntry", SourceFile, 208));
                    PM.IssueProblemSegment(pm,
                        "The constant list %1 contains an entry '%2' which does make sense, " +
                        "but isn't a constant (it's %3). Only constants can appear as entries in " +
                        "constant lists, i.e., in lists written in braces '{' and '}'.");
                    PM.IssueProblemEnd(pm);
                }
                ll.KindsKnownToBeInconsistent = 1;
                E = K;
            }
            else
            {
                E = Specifications.ToKind(cm, spec);
                if (E is null)
                {
                    if (issueProblems != 0) IssueBadListEntryProblem(cm, spec);
                    ll.KindsKnownToBeInconsistent = 1;
                }
            }
            if (KindsOps.Eq(K, km.KNil)) K = E;
            else
            {
                // Revise K in the light of E
                var previousK = K;
                K = Latticework.Join(km, E, K);
                if (KindsOps.GetConstruct(K) != km.ConPhrase)
                    if (!KindsBehaviour.Definite(km, K))
                    {
                        if (issueProblems != 0)
                        {
                            // Issue a list entry kind mismatch problem
                            var pm = cm.Problems;
                            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            PM.QuoteWording(pm, 2, Node.GetText(spec));
                            CoreProblems.QuoteKind(cm, 3, E);
                            CoreProblems.QuoteKind(cm, 4, previousK);
                            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                                new Sigil("PM_IncompatibleConstantListEntry", SourceFile, 221));
                            PM.IssueProblemSegment(pm,
                                "The constant list %1 contains an entry '%2' whose kind is '%3', but " +
                                "that's not compatible with the kind I had established from looking at " +
                                "earlier entries ('%4').");
                            PM.IssueProblemEnd(pm);
                        }
                        ll.KindsKnownToBeInconsistent = 1;
                        break;
                    }
            }
        }
        if (ll.KindsKnownToBeInconsistent != 0) K = km.KNil;
        ll.EntryKind = K;
        cm.Syntax.CurrentSentence = cs;
        return KindsOps.UnaryCon(km, km.ConListOf!, K);
    }

    private static void IssueBadListEntryProblem(CompilerModule cm, ParseNode? spec)
    {
        var pm = cm.Problems;
        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        PM.QuoteWording(pm, 2, Node.GetText(spec));
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_BadConstantListEntry", SourceFile, 194));
        PM.IssueProblemSegment(pm,
            "The constant list %1 contains an entry '%2' which isn't any " +
            "form of constant I'm able to read.");
        PM.IssueProblemSegment(pm,
            "%PNote that lists have to be written with spaces after commas, " +
            "so I like '{2, 4}' but not '{2,4}', for instance.");
        PM.IssueProblemEnd(pm);
    }

    public static Kind? KindOfListAt(CompilerModule cm, Wording W)
    {
        var incipit = Wordings.FirstWn(W);
        var ll = FindLiteral(cm, incipit + 1);
        if (ll is not null) return KindOfLl(cm, ll, 0);
        return null;
    }

    public static void CheckOne(CompilerModule cm, Wording W)
    {
        var incipit = Wordings.FirstWn(W);
        var ll = FindLiteral(cm, incipit + 1);
        if (ll is not null) KindOfLl(cm, ll, 1);
    }

    public static void SetKindOfListAt(CompilerModule cm, Wording W, Kind? K)
    {
        if (KindsOps.GetConstruct(K) != cm.Kinds.ConListOf) InternalErrorException.Raise("not a list kind", "inform7/values-module/Chapter 3/Literal Lists.w", 251);
        var incipit = Wordings.FirstWn(W);
        var ll = FindLiteral(cm, incipit + 1);
        if (ll is not null) ll.EntryKind = KindsOps.UnaryConstructionMaterial(K);
        else InternalErrorException.Raise("no list appears at this point", "inform7/values-module/Chapter 3/Literal Lists.w", 255);
        ll!.ExplicitlyCast = 1;
    }

    public static int LengthOfLl(CompilerModule cm, Wording W)
    {
        var incipit = Wordings.FirstWn(W);
        var ll = FindLiteral(cm, incipit + 1);
        if (ll is null) InternalErrorException.Raise("no list appears at this point", "inform7/values-module/Chapter 3/Literal Lists.w", 262);
        var count = 0;
        for (var lle = ll!.FirstLlistEntry; lle is not null; lle = lle.NextLlistEntry)
            count++;
        return count;
    }
}
