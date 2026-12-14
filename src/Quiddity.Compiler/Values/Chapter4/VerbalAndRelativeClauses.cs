// Ported from Inform 7, values module: Chapter 4/Verbal and Relative Clauses.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public int ForceAllSpNounPhrasesToBePhysical; // force_all_SP_noun_phrases_to_be_physical
    public ParseNode? PmDescLocalPastLocation; // PM_DescLocalPast_location
}

public sealed partial class ValuesNonterminals
{
    private int SSentenceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var op = (ParseNode?)rp[2];
                    var test = op!.Down;
                    if (Node.Is(test, NodeType.AmbiguityNt)) test = test!.Down;
                    if (Specifications.IsDescriptionLike(cm, test) == 0) return Preform.FailNonterminal;
                    xp = SPVerb.ToSpecification(cm, 1, w, null, op);
                    break;
                }
            case 1:
                SPVerb.CorrectForAdjectives(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]);
                xp = SPVerb.ToSpecification(cm, 1, w, (ParseNode?)rp[1], (ParseNode?)rp[2]);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SExistentialVerbTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: xp = SPVerb.Marker(Module!, (VerbUsage?)rp[1], null, (ParseNode?)rp[2]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SGeneralVerbTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = SPVerb.Marker(cm, (VerbUsage?)rp[1], null, (ParseNode?)rp[2]); break;
            case 1: xp = SPVerb.Marker(cm, (VerbUsage?)rp[1], (Preposition?)rp[2], (ParseNode?)rp[3]); break;
            case 2: xp = SPVerb.Marker(cm, (VerbUsage?)rp[1], null, (ParseNode?)rp[2]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SUniversalTermC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = SPType.Val(cm, Rvalues.FromPair(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]), w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SNpWithRelativeClauseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
            case 1:
                cm.Foundation.LogIf(cm.Kinds.MatchingDA, "So uncorrectedly RP[1] = $T\n", rp[1]);
                cm.Foundation.LogIf(cm.Kinds.MatchingDA, "and uncorrectedly RP[2] = $T\n", rp[2]);
                SPVerb.CorrectForAdjectives(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]);
                xp = SPVerb.ToSpecification(cm, 0, w, (ParseNode?)rp[1], (ParseNode?)rp[2]);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SImpliedRelativeVerbTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = SPVerb.Marker(cm, cm.Linguistics.RegularToBe, (Preposition?)rp[1], (ParseNode?)rp[2]); break;
            case 1: xp = SPVerb.Marker(cm, cm.Linguistics.NegatedToBe, (Preposition?)rp[1], (ParseNode?)rp[2]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SRelativeVerbTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = SPVerb.Marker(cm, (VerbUsage?)rp[2], null, (ParseNode?)rp[3]); break;
            case 1: xp = SPVerb.Marker(cm, (VerbUsage?)rp[2], (Preposition?)rp[3], (ParseNode?)rp[4]); break;
            case 2: xp = SPVerb.Marker(cm, (VerbUsage?)rp[2], null, (ParseNode?)rp[3]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SPurelyPhysicalDescriptionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var s = cm.Values.ForceAllSpNounPhrasesToBePhysical;
        cm.Values.ForceAllSpNounPhrasesToBePhysical = 1;
        ParseNode? p = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(SDescription, w) != 0)
            p = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        cm.Values.ForceAllSpNounPhrasesToBePhysical = s;
        if (p is not null)
        {
            xp = p;
            return 1;
        }
        return 0;
    }

    private int IfForcedPhysicalR(Wording w, ref int x, ref object? xp) =>
        Module!.Values.ForceAllSpNounPhrasesToBePhysical != 0 ? 1 : 0;

    private static int SNounPhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
            case 1:
            case 2:
                x = r[2]; xp = rp[2]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int SNounPhraseNounlessC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
            case 1:
            case 2:
                x = r[2]; xp = rp[2]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SDescriptiveNpC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: return Preform.FailNonterminal;
            case 2:
            case 3:
                {
                    var sn = (ParseNode?)rp[1];
                    if (Annotations.ReadInt(sn, CoreModule.ConvertedSnAnnot) != 0)
                        xp = sn;
                    else
                        xp = SPVerb.ToSpecification(cm, 0, w, (ParseNode?)rp[1], null);
                    var pn = (ParseNode?)xp;
                    Node.SetText(pn, w);
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class SPVerb
{
    private const string VerbalW = "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w";

    /// <summary>A verb phrase marker: an unknown node annotated with the verb usage and preposition, the noun phrase below it.</summary>
    public static ParseNode? Marker(CompilerModule cm, VerbUsage? vu, Preposition? prep, ParseNode? np)
    {
        var vpPart = Node.New(cm.Syntax, NodeType.UnknownNt);
        cm.Linguistics.Annot.Verb.Set(vpPart, vu);
        cm.Linguistics.Annot.Preposition.Set(vpPart, prep);
        vpPart.Down = np;
        return vpPart;
    }

    /// <summary>
    /// Where the object phrase is an instance which is also an adjective (as a colour
    /// might be), and the subject is description-like, the object is reinterpreted as
    /// the adjective.
    /// </summary>
    public static void CorrectForAdjectives(CompilerModule cm, ParseNode? A, ParseNode? B)
    {
        if (A is null) InternalErrorException.Raise("SV childless", "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w", 148);
        var subjectPhraseSubtree = A;
        var verbPhraseSubtree = B;
        if (verbPhraseSubtree!.Down is null)
            InternalErrorException.Raise("SV childless", "inform7/values-module/Chapter 4/Verbal and Relative Clauses.w", 154);
        var objectPhraseSubtree = verbPhraseSubtree.Down;

        if (Rvalues.ToInstance(cm, objectPhraseSubtree) is not null &&
            subjectPhraseSubtree is not null &&
            Specifications.IsDescriptionLike(cm, subjectPhraseSubtree) != 0)
        {
            var adjq = objectPhraseSubtree;
            var I = Rvalues.ToInstance(cm, adjq);
            if (Instances.AsAdjective(cm, I) is not null)
            {
                var ale = AdjectivalPredicates.NewUp(cm, Instances.AsAdjective(cm, I), 1);
                var spec = Descriptions.FromProposition(cm, null, Node.GetText(adjq));
                Descriptions.AddToAdjectiveList(cm, ale, spec);
                verbPhraseSubtree.Down = spec;
            }
        }
    }

    public static ParseNode? ToSpecification(CompilerModule cm, int svNotSn, Wording W, ParseNode? A, ParseNode? B)
    {
        var R = ToSpecificationInner(cm, svNotSn, W, A, B);
        return R;
    }

    public static ParseNode? ToSpecificationInner(CompilerModule cm, int svNotSn, Wording W, ParseNode? A, ParseNode? B)
    {
        ParseNode? spec;
        ParseNode? verbPhrase;
        VerbUsage? vu;
        int verbPhraseNegated;

        if (Node.Is(A, NodeType.AmbiguityNt))
        {
            ParseNode? amb = null;
            for (var poss = A!.Down; poss is not null; poss = poss.NextAlternative)
            {
                var one = Node.Duplicate(poss);
                one.NextAlternative = null;
                var newPoss = ToSpecification(cm, svNotSn, W, one, B);
                if (!Node.Is(newPoss, NodeType.UnknownNt))
                    amb = SyntaxTree.AddReading(amb, newPoss, W);
            }
            amb ??= Specifications.NewUNKNOWN(cm, W);
            return amb;
        }
        if (B is not null && B.Down is not null && Node.Is(B.Down, NodeType.AmbiguityNt))
        {
            ParseNode? amb = null;
            for (var poss = B.Down.Down; poss is not null; poss = poss.NextAlternative)
            {
                var hmm = Node.Duplicate(B);
                hmm.Down = Node.Duplicate(poss);
                hmm.Down.NextAlternative = null;
                var newPoss = ToSpecification(cm, svNotSn, W, A, hmm);
                if (!Node.Is(newPoss, NodeType.UnknownNt))
                    amb = SyntaxTree.AddReading(amb, newPoss, W);
            }
            amb ??= Specifications.NewUNKNOWN(cm, W);
            return amb;
        }

        // Convert an SN subtree into an SV subtree
        if (A is not null && B is null)
        {
            B = Marker(cm, cm.Linguistics.RegularToBe, null, A);
            A = Node.New(cm.Syntax, NodeType.UnknownNt);
            svNotSn = 1;
            CorrectForAdjectives(cm, A, B);
        }

        // Check the noun and verb phrases for consistency
        verbPhrase = B;
        if (verbPhrase!.Down is null)
            StandardProblems.SSubtreeError(cm.Problems, Task.SyntaxTree(cm), "VP childless");
        if (Node.GetType(verbPhrase) != NodeType.UnknownNt)
            StandardProblems.SSubtreeError(cm.Problems, Task.SyntaxTree(cm), "VP not a VP");
        vu = cm.Linguistics.Annot.Verb.Get(verbPhrase);
        if (vu is null) StandardProblems.SSubtreeError(cm.Problems, Task.SyntaxTree(cm), "verb null");
        verbPhraseNegated = VerbUsages.IsUsedNegatively(vu!) ? 1 : 0;

        var subj = new PcalcTermBox(Terms.NewConstant(null));

        if (svNotSn != 0)
        {
            // Convert an SV subtree
            var pass = verbPhraseNegated;
            var explicitNegation = 0;
            if (VerbUsages.IsUsedNegatively(vu!) && VerbUsages.GetTenseUsed(vu!) != Lcon.IsTense)
            {
                explicitNegation = 1;
                pass = 0;
            }
            spec = Conditions.NewTESTPROPOSITION(cm,
                SentencePropositions.SSubtree(cm.Calculus, true, W, A, B, subj, pass != 0));
            cm.Calculus.SubjectTerm.Set(spec!, subj);
            if (Wordings.Nonempty(W)) Node.SetText(spec, W);
            if (VerbUsages.GetTenseUsed(vu!) != Lcon.IsTense)
            {
                ParseNode? example = null;
                if (Binding.DetectLocals(cm.Calculus, Specifications.ToProposition(cm, spec), ref example) > 0)
                {
                    // Issue a problem for a past-tense reference to a temporary value
                    if (cm.Values.PmDescLocalPastLocation != cm.Syntax.CurrentSentence)
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            new Sigil("PM_DescLocalPast", VerbalW, 375),
                            "conditions written in the past tense cannot refer to " +
                            "temporary values",
                            "because they have no past. For instance, the name given in a " +
                            "'repeat...' can't be talked about as having existed before, and " +
                            "similarly the pronoun 'it' changes its meaning often, so we can't " +
                            "safely talk about 'it' in the past.");
                    cm.Values.PmDescLocalPastLocation = cm.Syntax.CurrentSentence;
                }
                spec = Conditions.AttachTense(cm, spec, VerbUsages.GetTenseUsed(vu!));
            }
            if (explicitNegation != 0)
                spec = Conditions.Negate(cm, spec);
        }
        else
        {
            // Convert an SN subtree
            spec = Descriptions.FromProposition(cm,
                SentencePropositions.SSubtree(cm.Calculus, false, W, A, B, subj, verbPhraseNegated != 0), W);
            cm.Calculus.SubjectTerm.Set(spec!, subj);
            Annotations.WriteInt(spec, CoreModule.ConvertedSnAnnot, 1);
            if (A is not null)
            {
                // Check that the subject is something a description can be about
                if (!(Node.Is(A, (uint)CoreModule.ConstantNt) ||
                      Specifications.IsDescription(cm, A) != 0 ||
                      Lvalues.GetStorageForm(cm, A) == (uint)CoreModule.LocalVariableNt ||
                      Lvalues.GetStorageForm(cm, A) == (uint)CoreModule.NonlocalVariableNt))
                    return Specifications.NewUNKNOWN(cm, W);
            }
            if (VerbUsages.GetTenseUsed(vu!) != Lcon.IsTense) ThrowPastProblem(cm, 1);
        }

        return spec;
    }

    public static void ThrowPastProblem(CompilerModule cm, int desc)
    {
        if (cm.Values.PmPastSubordinateIssuedAt != cm.Syntax.CurrentSentence)
        {
            cm.Values.PmPastSubordinateIssuedAt = cm.Syntax.CurrentSentence;
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_PastSubordinate", VerbalW, 410),
                "subordinate clauses have to be in the present tense",
                "so 'the Black Door was open' is fine, but not 'something which " +
                "was open'. Only the main verb can be in the past tense.");
        }
    }

    public static void PerformSentenceInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        PerformInternalTest(cm, itc!, true);

    public static void PerformDescriptionInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        PerformInternalTest(cm, itc!, false);

    /// <summary>Upstream's paragraph "Perform an internal test of the sentence converter".</summary>
    private static void PerformInternalTest(CompilerModule cm, InternalTestCase itc, bool svNotSn)
    {
        ParseNode? p = null;
        PcalcProp? prop = null;
        var tc = 0;
        var nts = cm.Values.Nonterminals;
        if (svNotSn)
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(nts.SSentence, itc.TextSupplyingTheCase) != 0)
                p = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        }
        else
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(nts.SDescriptiveNp, itc.TextSupplyingTheCase) != 0)
                p = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        }
        if (p is not null)
        {
            prop = Specifications.ToProposition(cm, p);
            tc = TypecheckPropositions.TypeCheck(cm.Calculus, prop,
                TypecheckPropositions.TcNoProblemReporting());
        }
        if (p is null) cm.Foundation.Log("Failed: not a condition");
        else
        {
            cm.Foundation.Log("$D\n", prop);
            if (tc == 0) cm.Foundation.Log("Failed: proposition would not type-check\n");
            TypecheckPropositions.TypeCheck(cm.Calculus, prop,
                TypecheckPropositions.TcProblemLogging());
        }
    }
}
