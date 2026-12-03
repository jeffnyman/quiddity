// Ported from Inform 7, assertions module: Chapter 3/New Activity Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int BareActivitySentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class ActivityRequests
{
    public static int NewActivitySMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.BareActivitySentenceObject, OW) != 0)
                {
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, OW);
                    V.Next!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
                Activities.New(cm, Quiddity.Kinds.Kinds.UnaryCon(cm.Kinds, cm.Kinds.ConActivity!, cm.Kinds.KObject),
                    Node.GetText(V!.Next), 1);
                break;
        }
        return 0;
    }
}
