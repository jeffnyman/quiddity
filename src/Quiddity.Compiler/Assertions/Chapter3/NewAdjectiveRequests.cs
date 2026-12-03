// Ported from Inform 7, assertions module: Chapter 3/New Adjective Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int NewAdjectiveSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NewAdjectiveSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = null; break;
            case 1: x = 1; xp = rp[2]; break;
            case 2: x = 1; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AdjectiveDefinitionSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 1; xp = rp[1]; break;
            case 1: x = 1; xp = Quiddity.Supervisor.Projects.GetLanguageOfPlay(Task.Project(cm)); break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class NewAdjectiveRequests
{
    public static int NewAdjectiveSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var nts = cm.Assertions.Nonterminals;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(nts.NewAdjectiveSentenceObject, OW) != 0)
                {
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    if (O is null)
                    {
                        cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, OW);
                        O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    }
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
                {
                    var W = Node.GetText(V!.Next);
                    cm.Words.Preform.ParseNtAgainstWordRange(nts.AdjectiveDefinitionSubject, W);
                    var nl = cm.Words.Nonterminals.MostRecentResultP;
                    W = nts.AdjectiveDefinitionSubject.GetRW(1);
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.AdaptiveAdjective, W) == 0)
                        Quiddity.Linguistics.Adjectives.Declare(cm.Linguistics, W, nl);
                    break;
                }
        }
        return 0;
    }
}
