// Ported from Inform 7, assertions module: Chapter 3/Pluralisation Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int PluralSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class Plurals
{
    private const string SourceFile = "inform7/assertions-module/Chapter 3/Pluralisation Requests.w";

    public static int PluralSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.PluralSentenceSubject, SW) != 0)
                {
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, OW);
                    V.Next!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    var S = Node.GetText(V.Next);
                    var P = Node.GetText(V.Next.Next);
                    // Forbid plural declarations containing quoted text
                    for (var i = Wordings.FirstWn(S); i >= 0 && i <= Wordings.LastWn(S); i++)
                        if (cm.Words.Vocabulary.TestFlags(i, Vocabulary.TextMC + Vocabulary.TextWithSubsMC) != 0)
                        {
                            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                                new Sigil("PM_PluralOfQuoted", SourceFile, 52),
                                "declares a plural for a phrase containing quoted text",
                                "which is forbidden. Sentences like this are supposed to " +
                                "declare plurals without quotation marks: for instance, " +
                                "'The plural of attorney general is attorneys general.'");
                            return 1;
                        }
                    for (var i = Wordings.FirstWn(P); i >= 0 && i <= Wordings.LastWn(P); i++)
                        if (cm.Words.Vocabulary.TestFlags(i, Vocabulary.TextMC + Vocabulary.TextWithSubsMC) != 0)
                        {
                            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                                new Sigil("PM_PluralIsQuoted", SourceFile, 62),
                                "declares a plural for a phrase using quoted text",
                                "which is forbidden. Sentences like this are supposed to " +
                                "declare plurals without quotation marks: for instance, " +
                                "'The plural of procurator fiscal is procurators fiscal.'");
                            return 1;
                        }
                    if (AssertionsCreator.VetNameForNoun(cm, P) == 0) return 1;
                    Pluralisation.Register(cm.Inflections, S, P, DefaultLanguage.Get(cm.Inflections, null));
                    return 1;
                }
                break;
        }
        return 0;
    }
}
