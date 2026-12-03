// Ported from Inform 7, assertions module: Chapter 2/Property Sentences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private const string PropertySentencesW = "inform7/assertions-module/Chapter 2/Property Sentences.w";

    private int ProhibitedPropertyOwnersC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ActionNameFormalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ActivityNameFormalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int RulebookNameFormalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int HasPropertiesCalledSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int HasPropertyNameTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int HasPropertyNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_PropertyCalledArticle", PropertySentencesW, 109),
                    "a property name cannot consist only of an article",
                    "which this one seems to. It would lead to awful ambiguities. " +
                    "More likely, the end of the sentence has been lost somehow?");
                x = 0;
                break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_PropertyCalledPresence", PropertySentencesW, 116),
                    "a property name cannot consist only of the word 'presence'",
                    "because this would lead to ambiguities with the rule clause " +
                    "'...in the presence of...' (For instance, when writing something " +
                    "like 'Instead of eating in the presence of the Queen: ...') " +
                    "The best way to fix this is probably to add another word or " +
                    "two to the property name: 'stage presence', say, would be fine.");
                x = 0;
                break;
            case 2:
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_PropertyNameForbidden", PropertySentencesW, 126),
                    "a property name cannot contain quoted text or a comma",
                    "which this one seems to. I think I must be misunderstanding: " +
                    "possibly you've added a subordinate clause which I can't " +
                    "make sense of?");
                x = 0;
                break;
            case 4:
                x = 0;
                xp = ValueProperties.Obtain(cm, w);
                break;
            default:
                x = r[0];
                break;
        }
        return 1;
    }
}

public static partial class PropertySentences
{
    public static void LookForPropertyCreation(CompilerModule cm, ParseNode? pn)
    {
        pn = pn!.Down;
        if (Node.GetType(pn) == Diagrams.VerbNt
            && cm.Linguistics.Annot.SpecialMeaning.Get(pn) is null
            && pn!.Next is not null
            && pn.Next.Next is not null
            && Diagrams.IsPossessiveRelationship(cm.Linguistics, pn.Next.Next)
            && Node.GetType(pn.Next.Next.Down) == Diagrams.CalledNt
            && pn.Next.Next.Down!.Down is not null
            && pn.Next.Next.Down.Down.Next is not null)
        {
            var apparentSubject = pn.Next;
            var SW = Node.GetText(apparentSubject);
            if (Node.GetType(apparentSubject) == Diagrams.WithNt)
                if (apparentSubject.Down is not null)
                {
                    var s1 = Wordings.FirstWn(Node.GetText(apparentSubject.Down));
                    var C = apparentSubject.Down.Next;
                    if (C is not null)
                        SW = Wordings.New(s1, Wordings.LastWn(Node.GetText(C)));
                    else
                        SW = Wordings.New(s1, Wordings.LastWn(SW));
                }
            var PW = Node.GetText(pn.Next.Next.Down.Down.Next);
            var nts = cm.Assertions.Nonterminals;
            if (cm.Words.Preform.ParseNtAgainstWordRange(nts.ProhibitedPropertyOwners, SW) == 0)
                cm.Words.Preform.ParseNtAgainstWordRange(nts.HasPropertiesCalledSentenceObject, PW);
        }
    }
}
