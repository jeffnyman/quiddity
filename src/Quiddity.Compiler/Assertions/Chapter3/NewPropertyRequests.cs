// Ported from Inform 7, assertions module: Chapter 3/New Property Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int EitherSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ForbiddenPropertyOwnersC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_PropertyOfKind1", NewPropertyRequests.SourceFile, 70),
                    "this seems to give a property to all kinds, rather than to objects or " +
                    "values",
                    "which are the only things capable of having properties. For instance, " +
                    "'A vehicle has a number called maximum speed' is fine, but not 'A kind " +
                    "has a number called coolness rating'.");
                x = -1;
                break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_PropertyOfPronoun", NewPropertyRequests.SourceFile, 79),
                    "it's often a little ambiguous to declare properties for 'it' " +
                    "(or some similarly vague pronoun like 'him' or 'her')",
                    "so it seems best to spell this out by saying exactly what the " +
                    "property's owner or owners would be.");
                x = -1;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int CanBeSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = Node.Compose((ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 1: x = 0; xp = Node.Compose((ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 2: x = 1; xp = rp[1]; break;
            case 3: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ConditionNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = rp[1]; break;
            case 1: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ConditionNameInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = rp[2]; break;
            case 1: x = 0; xp = rp[2]; break;
            case 2: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ConditionNameInnermostC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = rp[1]; break;
            case 1: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class NewPropertyRequests
{
    internal const string SourceFile = "inform7/assertions-module/Chapter 3/New Property Requests.w";

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static int EitherSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.EitherSentenceObject, OW) != 0)
                {
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
                DeclarePropertyCanBe(cm, V);
                break;
        }
        return 0;
    }

    public static int OptionalEitherSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                {
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, OW);
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
            case AssertionsModule.Pass1Smft:
                DeclarePropertyCanBe(cm, V);
                break;
        }
        return 0;
    }

    public static void DeclarePropertyCanBe(CompilerModule cm, ParseNode? p)
    {
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        var nts = cm.Assertions.Nonterminals;
        var vnts = cm.Values.Nonterminals;
        var preform = cm.Words.Preform;
        var theOwner = p!.Next!;
        var theList = theOwner.Next!;
        preform.ParseNtAgainstWordRange(nts.CanBeSentenceObject, Node.GetText(theList));
        var eitherFlag = cm.Words.Nonterminals.MostRecentResult;
        theList.Down = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        theList = theList.Down!;
        var CNW = Wordings.EmptyWording;
        if (theList.Next is not null) CNW = Node.GetText(theList.Next);
        Refiner.Refine(cm, theOwner, AssertionsModule.ForbidCreation);
        // Possession must be time-independent
        if (Node.GetType(theOwner) == Diagrams.WithNt)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_QualifiedCanBe", 191),
                "only a room, a thing or a kind can have such adjectives applied to it",
                "and qualifications cannot be used. It makes no sense to say 'An open door " +
                "can be rickety or sturdy' because the door still has to have the property " +
                "even at times when it is not open: we must instead just say 'A door can be " +
                "rickety or sturdy'.");
            return;
        }
        var count = ListLength(cm, theList);
        // An optional condition name can only be given to a condition
        if (Wordings.Nonempty(CNW) && count < 3)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_ThisIsEitherOr", 178),
                "a name can only be supplied using '... (this is...)' when a new property " +
                "is being made with three or more named alternatives",
                "whereas here a simpler either/or property is being made with just one or " +
                "two possibilities - which means these named outcomes are the property names " +
                "themselves. For instance, 'A book can be mint or foxed' makes two either/or " +
                "properties, one called 'mint', the other called 'foxed'. So 'A book can " +
                "be mint or foxed (this is the cover state)' is not allowed.");
            return;
        }
        Wording FW;
        if (count == 1) FW = Node.GetText(theList);
        else FW = Node.GetText(theList.Down);
        // Allow the word "either" as syntactic sugar when there are two alternatives
        if (eitherFlag != 0 && count != 2)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_EitherOnThree", 213),
                "that looks like an attempt to use 'either' other than to lay out exactly " +
                "two possibilities",
                "which is not allowed. (Technically it ought to be legal to have a property " +
                "whose name actually starts with 'either' but the confusion would be just " +
                "too awful to contemplate.)");
            return;
        }
        var SW = Wordings.EmptyWording;
        if (count >= 2) SW = Node.GetText(theList.Down!.Next);
        if (preform.ParseNtAgainstWordRange(nts.ForbiddenPropertyOwners, Node.GetText(theOwner)) != 0) return;
        InferenceSubject? ownerInfs = null;
        // Determine the proud owner, and see if it's someone we consider worthy
        {
            var ownerSpec = Annotations.ReadObject(theOwner, CoreModule.EvaluationAnnot) as ParseNode;
            if (Lvalues.IsActualNONLOCALVARIABLE(cm, ownerSpec) != 0)
            {
                // Disallow this variable as a new owner of a property
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, Node.GetText(theOwner));
                StandardProblems.HandmadeProblem(pm, tree, P("PM_VariableCantHaveProperties", 257));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The sentence %1 looked to me as if it might be trying to create an either/or " +
                    "property which would be held by a variable ('%2'). But because '%2' can have " +
                    "different values at different times, it's not clear who or what should have " +
                    "the property. " +
                    "%PThe most common case of this is saying something like 'The player can " +
                    "be ambitious'. 'The player' is actually a variable, because the perspective " +
                    "of play can change. Instead either say 'A person can be ambitious' or, if " +
                    "you really only want the default player to be involved, 'Yourself can be " +
                    "ambitious'.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                return;
            }
            if (Descriptions.IsQualified(cm, ownerSpec) != 0)
            {
                // Disallow this as an owner not time-independent
                StandardProblems.SentenceProblem(pm, tree, P("PM_OwnerTimeDependent", 272),
                    "ownership of a property is something that has to be always true or " +
                    "always false",
                    "so that 'a room can be secret' is fine - a room is always a room - " +
                    "but 'a dark room can be secret' is not - a room might be dark some " +
                    "of the time, and lighted the rest of the time. You need to give a " +
                    "straightforward owner, and not qualify it with adjectives or " +
                    "other conditions.");
                return;
            }
            ownerInfs = Anaphora.NodeSubject(theOwner);
            if (ownerInfs is null)
            {
                if (preform.ParseNtAgainstWordRange(vnts.STypeExpression, Node.GetText(theOwner)) != 0)
                    ownerInfs = KindSubjects.FromKind(cm,
                        Specifications.ToKind(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP));
            }
            var K = KindSubjects.ToKind(cm, ownerInfs);
            if (K is not null && KindSubjects.HasProperties(cm, K) == 0)
            {
                // Disallow this kind as a new owner of an either/or or condition
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteKind(cm, 2, K);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_ValueCantHaveProperties", 241));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The sentence %1 looked to me as if it might be trying to create an either/or " +
                    "property which would be held by all of the values of a rather large kind " +
                    "(%2). But this is a kind which is not allowed to have properties, because " +
                    "the storage requirements would be too difficult. For instance, scenes can " +
                    "have properties like this, but numbers can't: that's because there are only " +
                    "a few, named scenes, but there is an almost unlimited range of numbers. (That " +
                    "doesn't mean you can't create adjectives using 'Definition: ...' - it's " +
                    "only when storage would be needed that this limitation kicks in.)");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                return;
            }
        }
        if (ownerInfs is null)
        {
            // Issue a problem message for an unworthy owner
            StandardProblems.SentenceProblem(pm, tree, P("PM_NonObjectCanBe", 283),
                "only a room, a thing or a kind can have such adjectives applied to it",
                "so that 'a dead end can be secret' is fine but 'taking can be secret' would " +
                "not be, since 'taking' is an action and not a room, thing or kind.");
            return;
        }
        if (count <= 2)
        {
            // Be very wary about nameclashes among either/or properties like these
            Property? already = null, alreadybar = null;
            string? errorText = null;
            var EW = FW;
            var propertyName = cm.Knowledge.Nonterminals.PropertyName;
            if (preform.ParseNtAgainstWordRange(propertyName, FW) != 0)
                already = (Property?)cm.Words.Nonterminals.MostRecentResultP;
            // See if the first option already means something incompatible with this
            if (already is not null)
            {
                if (Properties.IsEitherOr(cm, already) == 0)
                    errorText = "this already has a meaning as a value property";
            }
            else
            {
                if (preform.ParseNtAgainstWordRange(vnts.STypeExpressionOrValue, FW) != 0)
                {
                    var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    if (Specifications.IsDescription(cm, spec) == 0)
                        errorText = "this already has a meaning";
                }
            }
            if (count == 2 && errorText is null)
            {
                EW = SW;
                // See if the second option is "not" plus an existing property
                var negated = cm.Linguistics.Nonterminals.NegatedClause;
                if (preform.ParseNtAgainstWordRange(negated, EW) != 0)
                {
                    var EPW = negated.GetRW(1);
                    Property? notWhat = null;
                    if (preform.ParseNtAgainstWordRange(propertyName, EPW) != 0)
                        notWhat = (Property?)cm.Words.Nonterminals.MostRecentResultP;
                    if (notWhat is not null && notWhat != already)
                        errorText =
                            "this is 'not' compounded with an existing either/or " +
                            "property, which would cause horrible ambiguities";
                }
                if (preform.ParseNtAgainstWordRange(propertyName, EW) != 0)
                    alreadybar = (Property?)cm.Words.Nonterminals.MostRecentResultP;
                // See if the second option already means something incompatible with this
                if (alreadybar is not null)
                {
                    if (Properties.IsEitherOr(cm, alreadybar) == 0)
                        errorText = "this already has a meaning as a value property";
                    else if (already is not null &&
                        EitherOrProperties.GetNegation(cm, already) != alreadybar)
                        errorText = "this is not the same negation as the last " +
                            "time this either/or property was used";
                    else if (already is null ||
                        EitherOrProperties.GetNegation(cm, already) != alreadybar)
                        errorText =
                            "this already has a meaning as an either/or property";
                }
                else
                {
                    if (preform.ParseNtAgainstWordRange(vnts.STypeExpressionOrValue, EW) != 0)
                    {
                        var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                        if (Specifications.IsDescription(cm, spec) == 0)
                            errorText = "this already has a meaning";
                    }
                }
            }
            if (count == 1 && already is not null)
                EitherOrProperties.VetUseAsNonDefaultProperty(cm, already);
            if (errorText is not null)
            {
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, EW);
                Quiddity.Problems.Problems.QuoteText(pm, 3, errorText);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_MiscellaneousEOProblem", 316));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "In %1, you proposed the new either/or property '%2': but %3.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                return;
            }
        }
        Property? prn;
        var alreadyCreatedInstances = 0;
        // Create the property and have the new owner provide it
        if (count <= 2)
        {
            prn = EitherOrProperties.Obtain(cm, FW, ownerInfs);
            if (prn is null) return; // a problem was thrown
        }
        else prn = ConditionsOfSubjects.Parse(cm, ownerInfs, CNW, theList, ref alreadyCreatedInstances);
        Assert.TrueAbout(cm, PropositionsAbstract.ToProvideProperty(cm, prn), ownerInfs, cm.Knowledge.PrevailingMood);
        if (alreadyCreatedInstances == 0)
        {
            if (count == 2)
            {
                // Make the second option an either/or property which negates the first
                var prnbar = EitherOrProperties.Obtain(cm, SW, ownerInfs);
                if (prnbar is not null)
                {
                    Assert.TrueAbout(cm, PropositionsAbstract.ToProvideProperty(cm, prnbar),
                        ownerInfs, cm.Knowledge.PrevailingMood);
                    EitherOrProperties.MakePair(cm, prn, prnbar);
                }
            }
            if (count >= 3)
            {
                // Make the three or more options the range of possibilities for this new kind
                var cndKind = ValueProperties.Kind(cm, prn);
                for (var option = theList; option is not null; option = option.Down is not null ? option.Down.Next : null)
                {
                    Wording PW;
                    if (Node.GetType(option) == Diagrams.AndNt)
                        PW = Node.GetText(option.Down);
                    else
                        PW = Node.GetText(option);
                    // Disallow this option name if it clashes with something non-adjectival
                    if (preform.ParseNtAgainstWordRange(vnts.STypeExpressionOrValue, PW) != 0)
                    {
                        var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                        var exempt = false;
                        if (Specifications.IsDescription(cm, spec) != 0 &&
                            Descriptions.IsQualified(cm, spec) != 0) exempt = true;
                        if (Rvalues.IsCONSTANTConstruction(cm, spec, cm.Kinds.ConProperty) != 0) exempt = true;
                        if (!exempt)
                        {
                            cm.Foundation.Log("Already means: $P\n", spec);
                            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            Quiddity.Problems.Problems.QuoteWording(pm, 2, PW);
                            CoreProblems.QuoteSpec(cm, 3, spec);
                            StandardProblems.HandmadeProblem(pm, tree, P("PM_PropertyAlreadyKnown", 449));
                            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                                "In %1, one of the values you supply as a possibility is '%2', but this " +
                                "already has a meaning (as %3).");
                            Quiddity.Problems.Problems.IssueProblemEnd(pm);
                            return;
                        }
                    }
                    // Disallow this option name if it clashes with an either-or
                    {
                        Property? already = null;
                        if (preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.PropertyName, PW) != 0)
                            already = (Property?)cm.Words.Nonterminals.MostRecentResultP;
                        if (already is not null && Properties.IsEitherOr(cm, already) != 0)
                        {
                            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                            Quiddity.Problems.Problems.QuoteWording(pm, 2, PW);
                            StandardProblems.HandmadeProblem(pm, tree, P("PM_EOClashesWithCondition", 467));
                            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                                "In %1, one of the values you supply as a possibility is '%2', but this " +
                                "already has a meaning as an either-or property. The same adjective " +
                                "can't be used both ways, so you'll have to use a different word here.");
                            Quiddity.Problems.Problems.IssueProblemEnd(pm);
                            return;
                        }
                    }
                    var prop = PropositionsAbstract.ToCreateSomething(cm, cndKind, PW);
                    Assert.True(cm, prop, cm.Knowledge.PrevailingMood);
                }
            }
        }
    }

    public static int ListLength(CompilerModule cm, ParseNode? P)
    {
        if (P is null) InternalErrorException.Raise("Ooops", "inform7/assertions-module/Chapter 3/New Property Requests.w", 139);
        if (Node.GetType(P) == Diagrams.AndNt)
            return ListLength(cm, P!.Down) + ListLength(cm, P.Down!.Next);
        return 1;
    }
}
