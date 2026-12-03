// Ported from Inform 7, if module: Chapter 6/Dialogue Relations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public BinaryPredicate? RDialogueContainment; // R_dialogue_containment
}

public static partial class DialogueRelations
{
    public static void Start(CompilerModule cm)
    {
        var f = cm.Calculus.DialogueBpFamily;
        f.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => Stock(cm, self, n)));
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, terms, kot, kr, tck) => Typecheck(cm, self, bp, terms, kot, kr, tck)));
        f.Methods.Add(BinaryPredicateFamilies.AssertBpfMtid,
            (BpfAssert)((self, bp, i0, s0, i1, s1) =>
                Assert(cm, self, bp, (InferenceSubject?)i0, s0, (InferenceSubject?)i1, s1)));
        f.Methods.Add(BinaryPredicateFamilies.DescribeForIndexBpfMtid,
            (BpfDescribeForIndex)((self, OUT, bp) => DescribeForIndex(cm, self, OUT, bp)));
    }

    public static void Stock(CompilerModule cm, BpFamily? self, int n)
    {
        if (n == 1)
        {
            var c = cm.Calculus;
            // Upstream makes this pair in the spatial family, not the dialogue one.
            cm.If.RDialogueContainment =
                BinaryPredicates.MakePair(c, c.SpatialBpFamily,
                    BPTerms.New(KindSubjects.FromKind(cm, cm.If.KDialogueBeat)),
                    BPTerms.New(KindSubjects.FromKind(cm, cm.Kinds.KValue)),
                    Str.Literal("dialogue-contains"), Str.Literal("in-dialogue"),
                    null, Quiddity.Calculus.Schemas.New(c, "DirectorTestContainment(*2,*1,*#2,*#1)"),
                    PreformUtilities.WordingOf(cm.Assertions.Nonterminals.RelationNames,
                        AssertionsModule.DialogueContainmentRelationName));
            BinaryPredicates.SetIndexDetails(cm.If.RDialogueContainment, null, "dialogue line");
        }
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms,
        Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck)
    {
        var m = cm.If;
        if (m.KDialogueBeat is not null &&
            Quiddity.Kinds.Kinds.Compatible(cm.Kinds, kindsOfTerms[1], m.KDialogueBeat) == Quiddity.Kinds.Kinds.NeverMatch)
        {
            cm.Foundation.Log("Term 0 is %u not %u\n", kindsOfTerms[1], m.KDialogueBeat);
            TypecheckPropositions.IssueBpTypecheckError(cm.Calculus, bp,
                kindsOfTerms[0], kindsOfTerms[1], tck!);
            return Quiddity.Kinds.Kinds.NeverMatch;
        }
        if ((m.KDialogueLine is not null || m.KDialogueChoice is not null) &&
            Quiddity.Kinds.Kinds.Compatible(cm.Kinds, kindsOfTerms[0], m.KDialogueLine) == Quiddity.Kinds.Kinds.NeverMatch &&
            Quiddity.Kinds.Kinds.Compatible(cm.Kinds, kindsOfTerms[0], m.KDialogueChoice) == Quiddity.Kinds.Kinds.NeverMatch)
        {
            cm.Foundation.Log("Term 0 is %u not %u\n", kindsOfTerms[0], kindsRequired[0]);
            TypecheckPropositions.IssueBpTypecheckError(cm.Calculus, bp,
                kindsOfTerms[0], kindsOfTerms[1], tck!);
            return Quiddity.Kinds.Kinds.NeverMatch;
        }
        return Quiddity.Kinds.Kinds.AlwaysMatch;
    }

    public static int Assert(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, InferenceSubject? infs0, ParseNode? spec0, InferenceSubject? infs1, ParseNode? spec1)
    {
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            new Sigil("PM_AssertedDialogueContainment", "inform7/if-module/Chapter 6/Dialogue Relations.w", 67),
            "this asks to specify how dialogue is structured",
            "but that has to be done by writing a script in which the structure " +
            "is implicit.");
        return 1;
    }

    public static void DescribeForIndex(CompilerModule cm, BpFamily? self, TextStream? OUT, BinaryPredicate? bp) =>
        cm.Foundation.WriteTo(OUT, "dialogue");
}
