// Ported from Inform 7, assertions module: Chapter 4/Refine Parse Tree.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int ForbidCreation = 0; // FORBID_CREATION
    public const int AllowCreation = 1; // ALLOW_CREATION
    public const int MandateCreation = 2; // MANDATE_CREATION

    public int ForbidNowhere; // forbid_nowhere
}

public sealed partial class AssertionsNonterminals
{
    /// <summary>
    /// <c>&lt;assertion-np-as-value&gt;</c> ::= variable | action of &lt;s-explicit-action&gt; |
    /// &lt;s-descriptive-type-expression&gt; | &lt;s-global-variable&gt;
    /// </summary>
    private int AssertionNpAsValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                // Issue PM_VagueVariable problem
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_VagueVariable", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 522),
                    "'variable' is too vague a description",
                    "because it doesn't say what kind of value should go into the variable. " +
                    "'number variable' or 'a number that varies' - whatever kind of value you " +
                    "need - would be much clearer.");
                x = 0;
                break;
            case 1: x = 1; xp = rp[1]; break;
            case 2: x = 1; xp = rp[1]; break;
            case 3: x = 1; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

/// <summary>
/// Refining the parse trees of assertion sentences, so that their noun phrases are
/// identified with the objects, values and kinds they refer to (upstream's <c>Refiner::</c>).
/// </summary>
public static partial class Refiner
{
    public static void GiveSubjectToNoun(CompilerModule cm, ParseNode? p, InferenceSubject? infs)
    {
        var eval = InferenceSubjects.AsConstant(cm, infs);
        MarkAsNoun(cm, p, infs, eval);
    }

    public static void GiveSpecToNoun(CompilerModule cm, ParseNode? p, ParseNode? eval)
    {
        var infs = Specifications.ToSubject(cm, eval);
        MarkAsNoun(cm, p, infs, eval);
    }

    /// <summary>Upstream's paragraph "Mark as noun".</summary>
    private static void MarkAsNoun(CompilerModule cm, ParseNode? p, InferenceSubject? infs, ParseNode? eval)
    {
        if (KindSubjects.ToKind(cm, infs) is not null) Node.SetType(p!, Diagrams.CommonNounNt);
        else Node.SetType(p!, Diagrams.ProperNounNt);
        ApplyDescription(cm, p, eval);
        AssertionsNodeAnnotations.Subject.Set(p!, infs);
        AssertionsNodeAnnotations.Evaluation.Set(p!, eval);
    }

    public static void ApplyDescription(CompilerModule cm, ParseNode? p, ParseNode? desc)
    {
        if (Specifications.IsDescription(cm, desc) != 0)
        {
            var prop = Descriptions.GetQuantifiedProp(cm, desc);
            AssertionsNodeAnnotations.CreationProposition.Set(p!, Propositions.Copy(cm.Calculus, prop));
            var N = Descriptions.GetQuantificationParameter(cm, desc);
            if (N > 0) Annotations.WriteInt(p, CoreModule.MultiplicityAnnot, N);
        }
    }

    public static void CopyNounDetails(CompilerModule cm, ParseNode? pTo, ParseNode? pFrom)
    {
        Node.SetType(pTo!, Node.GetType(pFrom));
        AssertionsNodeAnnotations.Evaluation.Set(pTo!, AssertionsNodeAnnotations.Evaluation.Get(pFrom));
        AssertionsNodeAnnotations.CreationProposition.Set(pTo!, AssertionsNodeAnnotations.CreationProposition.Get(pFrom));
        AssertionsNodeAnnotations.Subject.Set(pTo!, AssertionsNodeAnnotations.Subject.Get(pFrom));
        Annotations.WriteInt(pTo, CoreModule.MultiplicityAnnot,
            Annotations.ReadInt(pFrom, CoreModule.MultiplicityAnnot));
        Annotations.WriteInt(pTo, CoreModule.NowhereAnnot,
            Annotations.ReadInt(pFrom, CoreModule.NowhereAnnot));
        Annotations.WriteInt(pTo, CoreModule.CreationSiteAnnot,
            Annotations.ReadInt(pFrom, CoreModule.CreationSiteAnnot));
    }

    public static int TurnPlayerToYourself(CompilerModule cm, ParseNode? pn)
    {
        if ((Wordings.Nonempty(Node.GetText(pn))) &&
            (Node.GetType(pn) == Diagrams.ProperNounNt) &&
            (Annotations.ReadInt(pn, CoreModule.TurnedAlreadyAnnot) == 0))
        {
            var q = NonlocalVariables.ParseGlobal(cm, Node.GetText(pn));
            var diversion = NonlocalVariables.GetAlias(cm, q);
            if (diversion is not null)
            {
                GiveSubjectToNoun(cm, pn, diversion);
                Annotations.WriteInt(pn, CoreModule.TurnedAlreadyAnnot, 1);
                return 1;
            }
        }
        return 0;
    }

    public static void PnMakeAdjective(CompilerModule cm, ParseNode? p, UnaryPredicate? ale, ParseNode? spec)
    {
        Node.SetType(p!, (uint)CoreModule.AdjectiveNt);
        AssertionsNodeAnnotations.Predicate.Set(p!, ale);
        AssertionsNodeAnnotations.Evaluation.Set(p!, null);
        ApplyDescription(cm, p, spec);
    }

    public static int NominaliseAdjective(CompilerModule cm, ParseNode? p)
    {
        if ((p is not null) && (Node.GetType(p) == (uint)CoreModule.AdjectiveNt))
        {
            var pred = AssertionsNodeAnnotations.Predicate.Get(p);
            if (AdjectivalPredicates.Parity(cm, pred) == 1)
            {
                var q = AdjectiveAmbiguity.HasEnumerativeMeaning(cm,
                    AdjectivalPredicates.ToAdjective(cm, pred));
                if (q is not null) GiveSpecToNoun(cm, p, Rvalues.FromInstance(cm, q));
            }
        }
        if ((p is not null) && (Node.GetType(p) == Diagrams.ProperNounNt)) return 1;
        return 0;
    }

    public static void RefineFromSimpleDescription(CompilerModule cm, ParseNode? p, ParseNode? desc)
    {
        InferenceSubject? head = null;
        {
            // Find the head of the description, if there is one
            if (Descriptions.ToInstance(cm, desc) is not null)
            {
                head = Instances.AsSubject(cm, Descriptions.ToInstance(cm, desc));
                if (head is not null)
                {
                    GiveSubjectToNoun(cm, p, head);
                    ApplyDescription(cm, p, desc);
                }
            }
            else if (Descriptions.MakesKindExplicit(cm, desc) != 0)
            {
                var K = Specifications.ToKind(cm, desc);
                head = KindSubjects.FromKind(cm, K);
                GiveSubjectToNoun(cm, p, head);
                AssertionsNodeAnnotations.Evaluation.Set(p!, Specifications.FromKind(cm, K));
                ApplyDescription(cm, p, desc);
            }
        }
        if (Descriptions.NumberOfAdjectivesAppliedTo(cm, desc) > 0)
        {
            if (head is not null)
            {
                // Insert a WITH node joining adjective tree to the head
                var lowerCopy = Node.New(cm.Syntax, Diagrams.ProperNounNt);
                Node.Copy(lowerCopy, p!);
                Node.SetType(p!, Diagrams.WithNt);
                p!.Down = lowerCopy;
                lowerCopy.Next = Node.New(cm.Syntax, Diagrams.ProperNounNt);
                p = lowerCopy.Next;
            }
            {
                // Place a single adjective or an AND tree of adjectives
                var noAdjectives = Descriptions.NumberOfAdjectivesAppliedTo(cm, desc);
                if (noAdjectives == 1)
                {
                    PnMakeAdjective(cm, p,
                        Descriptions.FirstUnaryPredicate(cm, desc), desc);
                }
                else
                {
                    Node.SetTypeAndClearAnnotations(p!, Diagrams.AndNt);
                    var i = 0;
                    var andP = p!;
                    for (var ale = Propositions.FirstUnaryPredicate(cm.Calculus,
                            Descriptions.ToProposition(cm, desc), out var aleProp);
                        ale is not null;
                        ale = Propositions.NextUnaryPredicate(cm.Calculus, ref aleProp))
                    {
                        i++;
                        var p3 = Node.New(cm.Syntax, (uint)CoreModule.AdjectiveNt);
                        PnMakeAdjective(cm, p3, ale, desc);
                        if (i < noAdjectives)
                        {
                            andP.Down = p3;
                            if (i + 1 < noAdjectives)
                            {
                                p3.Next = Node.New(cm.Syntax, Diagrams.AndNt);
                                andP = p3.Next;
                            }
                        }
                        else
                        {
                            andP.Down!.Next = p3;
                        }
                    }
                }
            }
        }
    }

    public static int RefineCoupling(CompilerModule cm, ParseNode? px, ParseNode? py, int logging)
    {
        var pc = cm.Foundation.Errors.ProblemCount;
        UnWith(cm, px);
        UnWith(cm, py);
        Refine(cm, px, AssertionsModule.AllowCreation);
        Refine(cm, py, AssertionsModule.AllowCreation);
        if (cm.Foundation.Errors.ProblemCount > pc) return 0;
        if (logging != 0)
        {
            cm.Foundation.Log("Refined:\n"); Streams.Indent(cm.Foundation.DebugLog);
            cm.Foundation.Log("$T", px);
            cm.Foundation.Log("$T", py);
            Streams.Outdent(cm.Foundation.DebugLog);
        }
        if (AssertionsCreator.ConsultTheCreator(cm, px, py) == 0) return 0;
        return 1;
    }

    public static void Refine(CompilerModule cm, ParseNode? p, int creationRule)
    {
        if (p is null) InternalErrorException.Raise("Refine parse tree on null pn", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 263);
        if (Annotations.ReadInt(p, CoreModule.RefinedAnnot) != 0) return;
        Annotations.WriteInt(p, CoreModule.RefinedAnnot, 1);
        VerbPhrases.CorrectiveSurgery(cm.Linguistics, p);

        cm.Foundation.LogIf(AssertionsModule.NounResolutionDa, "Refine subtree (%s creation):\n$T",
            ((creationRule == AssertionsModule.ForbidCreation) ? "forbid" :
                ((creationRule == AssertionsModule.AllowCreation) ? "allow" : "mandate")), p);
        Streams.Indent(cm.Foundation.DebugLog);

        RefineParseTreeInner(cm, p, creationRule);

        Streams.Outdent(cm.Foundation.DebugLog);
        cm.Foundation.LogIf(AssertionsModule.NounResolutionDa, "Refined subtree is:\n$T", p);
    }

    public static void RefineParseTreeInner(CompilerModule cm, ParseNode? p, int creationRule)
    {
        switch (Node.GetType(p))
        {
            case Diagrams.XOfYNt:
                // Refine an X-of-Y subtree
                Refine(cm, p!.Down, creationRule);
                Refine(cm, p.Down!.Next, AssertionsModule.ForbidCreation);
                return;
            case Diagrams.WithNt:
                // Refine a WITH subtree
                Refine(cm, p!.Down, creationRule);
                PerformWithSurgery(cm, p);
                if (Node.GetType(p) == Diagrams.WithNt)
                {
                    var W = Wordings.New(Wordings.FirstWn(Node.GetText(p.Down)),
                        Wordings.LastWn(Node.GetText(p.Down!.Next)));
                    if (Wordings.Nonempty(W))
                    {
                        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ActionPattern, W) != 0)
                        {
                            ActionsNodes.ConvertToACTIONNode(cm, p, (ActionPattern?)cm.Words.Nonterminals.MostRecentResultP);
                            Node.SetText(p, W);
                        }
                    }
                }
                return;
            case Diagrams.AndNt:
                // Refine an AND subtree
                Refine(cm, p!.Down, creationRule);
                Refine(cm, p.Down!.Next, creationRule);
                PerformAndSurgery(cm, p);
                return;
            case Diagrams.RelationshipNt:
                // Refine a RELATIONSHIP subtree
                if (p!.Down is not null)
                {
                    Refine(cm, p.Down, creationRule);
                    var dir = MapRelations.GetMappingRelationship(cm, p);
                    if (dir is not null)
                    {
                        // Make the relationship a directional one
                        cm.Foundation.LogIf(AssertionsModule.NounResolutionDa, "Directional predicate with BP from $O\n", dir);
                        var DW = Instances.GetName(cm, dir, 0);
                        p.Down.Next = Diagrams.NewUnparsedNoun(cm.Linguistics, DW);
                        GiveSubjectToNoun(cm, p.Down.Next, Instances.AsSubject(cm, dir));
                        Annotations.WriteInt(p.Down.Next, CoreModule.RefinedAnnot, 1);
                    }
                    if (p.Down.Next is not null) Refine(cm, p.Down.Next, creationRule);
                }
                return;
            case Diagrams.CalledNt:
                // Refine a CALLED subtree
                Refine(cm, p!.Down, AssertionsModule.ForbidCreation);
                if (Annotations.ReadInt(p.Down, CoreModule.MultiplicityAnnot) > 1)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_MultipleCalled", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 347),
                        "I can only make a single 'called' thing at a time",
                        "or rather, the 'called' is only allowed to apply to one thing " +
                        "at a time. For instance, 'A thing called a vodka and tonic is " +
                        "on the table.' is allowed, but 'Two things called vodka and tonic' " +
                        "is not.");
                }
                cm.Assertions.ForbidNowhere = 1;
                if (creationRule == AssertionsModule.ForbidCreation)
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 356),
                        "'called' can't be used in this context",
                        "and is best reserved for full sentences.");
                else Refine(cm, p.Down!.Next, AssertionsModule.MandateCreation);
                cm.Assertions.ForbidNowhere = 0;
                return;
            case Diagrams.KindNt:
                RefineKind(cm, p!);
                return;
            case Diagrams.PronounNt:
                RefinePronoun(cm, p!);
                return;
            case Diagrams.ProperNounNt:
            case Diagrams.UnparsedNounNt:
                RefineNoun(cm, p!, creationRule);
                return;
        }
    }

    /// <summary>Upstream's paragraph "Refine a KIND subtree".</summary>
    private static void RefineKind(CompilerModule cm, ParseNode p)
    {
        var kindOfWhat = KindSubjects.FromKind(cm, cm.Kinds.KObject);
        if (p.Down is not null)
        {
            var what = p.Down;
            Refine(cm, what, AssertionsModule.ForbidCreation);
            kindOfWhat = AssertionsNodeAnnotations.Subject.Get(what);
        }
        if ((kindOfWhat is null) || (KindSubjects.ToKind(cm, kindOfWhat) is null))
        {
            // Issue an actual-value-or-instance problem
            if ((InferenceSubjects.IsAnObject(cm, kindOfWhat) != 0) ||
                (InferenceSubjects.IsAKindOfObject(cm, kindOfWhat) != 0))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_KindOfInstance", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 413),
                    "kinds can only be made from other kinds",
                    "so 'a kind of container' is allowed but 'a kind of Mona Lisa' (where " +
                    "Mona Lisa is a specific thing you've already made), wouldn't be " +
                    "allowed. There is only one Mona Lisa.");
                kindOfWhat = KindSubjects.FromKind(cm, cm.Kinds.KObject);
            }
            else
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_KindOfActualValue", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 420),
                    "I don't recognise that as a kind",
                    "such as 'room' or 'door': it would need to be straightforwardly the name " +
                    "of a kind, and not be qualified with adjectives like 'open'.");
                kindOfWhat = KindSubjects.FromKind(cm, cm.Kinds.KValue);
            }
        }
        if ((KindSubjects.ToNonobjectKind(cm, kindOfWhat) is not null) &&
            (kindOfWhat != KindSubjects.FromKind(cm, cm.Kinds.KValue)) &&
            (kindOfWhat != KindSubjects.FromKind(cm, cm.Kinds.KObject)))
        {
            // Issue a kind-of-exotica problem
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_KindOfExotica", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 428),
                "you are only allowed to create kinds of objects (things, rooms, and " +
                "so on) and kinds of 'value'",
                "so for example 'colour is a kind of value' is allowed but 'prime is " +
                "a kind of number' is not.");
            kindOfWhat = KindSubjects.FromKind(cm, cm.Kinds.KValue);
        }
        AssertionsNodeAnnotations.Subject.Set(p, kindOfWhat);
    }

    /// <summary>Upstream's paragraph "Refine a PRONOUN subtree".</summary>
    private static void RefinePronoun(CompilerModule cm, ParseNode p)
    {
        var pro = cm.Linguistics.Annot.Pronoun.Get(p);
        if (pro is not null)
        {
            if (pro.PronounUsed == cm.Linguistics.HerePronoun)
            {
                Node.SetType(p, Diagrams.RelationshipNt);
                p.Down = Diagrams.NewPronoun(cm.Linguistics, Node.GetText(p), pro);
                return;
            }
            if (pro.PronounUsed == cm.Linguistics.ImpliedPronoun)
            {
                PluginCalls.RefineImplicitNoun(cm, p);
                return;
            }
            Node.SetType(p, Diagrams.ProperNounNt);
            if ((!Stock.UsageMightBeSingular(pro.Usage)) &&
                (Anaphora.GetCurrentSubjectPlurality(cm) != 0))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_EnigmaticThey", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 452),
                    "I'm unable to handle 'they' here",
                    "since it looks as if it needs to refer to more than one " +
                    "object here, and that's something I can't manage.");
                return;
            }
            var referent = Anaphora.GetCurrentObject(cm);
            if (referent is not null) GiveSubjectToNoun(cm, p, referent);
            else
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_EnigmaticPronoun", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 461),
                    "I'm not sure what to make of the pronoun here",
                    "since it is unclear what previously mentioned thing " +
                    "is being referred to. In general, it's best only to use " +
                    "'it' where it's unambiguous, and it may be worth noting " +
                    "that 'they' is not allowed to stand for more than one " +
                    "object at a time.");
                return;
            }
            cm.Foundation.LogIf(AssertionsModule.PronounsDa, "Interpreting 'it' as $j\n$P", referent, cm.Syntax.CurrentSentence);
            return;
        }
        else InternalErrorException.Raise("misconstrued pronoun", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 472);
    }

    /// <summary>Upstream's paragraph "Refine a PROPER_NOUN or UNPARSED_NOUN subtree".</summary>
    private static void RefineNoun(CompilerModule cm, ParseNode p, int creationRule)
    {
        Node.SetType(p, Diagrams.ProperNounNt);
        if (cm.Assertions.ForbidNowhere == 0)
        {
            // Act on any special noun phrases significant to plugins
            if (PluginCalls.ActOnSpecialNPs(cm, p) != 0) return;
        }

        if (creationRule != AssertionsModule.MandateCreation)
        {
            // Interpret this as an existing noun if possible
            ParseNode? spec = null;
            // Parse the noun phrase as a value property name
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.ValuePropertyName, Node.GetText(p)) != 0)
                spec = Rvalues.FromProperty(cm, (Property?)cm.Words.Nonterminals.MostRecentResultP);
            if (spec is null)
            {
                // Parse the noun phrase as a value
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.AssertionNpAsValue, Node.GetText(p)) != 0)
                {
                    if (cm.Words.Nonterminals.MostRecentResult == 0) return;
                    spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                }
                else
                {
                    spec = Specifications.NewUNKNOWN(cm, Node.GetText(p));
                }
                if (Descriptions.GetQuantifier(cm, spec) is not null)
                {
                    // Check that this noun phrase is allowed a quantifier
                    if (!Quantifiers.CanBeUsedInAssertions(Descriptions.GetQuantifier(cm, spec)!))
                    {
                        cm.Foundation.Log("$T\nSo $D\n", cm.Syntax.CurrentSentence, Specifications.ToProposition(cm, spec));
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            new Sigil("PM_ComplexDeterminer", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 559),
                            "complicated determiners are not allowed in assertions",
                            "so for instance 'More than three people are in the Dining Room' " +
                            "or 'None of the containers is open' will be rejected. Only " +
                            "simple numbers will be allowed, as in examples like 'Three " +
                            "people are in the Dining Room.'");
                        return;
                    }
                    if (Descriptions.GetQuantifier(cm, spec) == cm.Linguistics.ForAllQuantifier)
                    {
                        var K = Specifications.ToKind(cm, spec);
                        if ((K is not null) &&
                            (Descriptions.ToInstance(cm, spec) is null) &&
                            (Descriptions.NumberOfAdjectivesAppliedTo(cm, spec) == 0))
                        {
                            AssertionsNodeAnnotations.Subject.Set(p, KindSubjects.FromKind(cm, K));
                            Node.SetType(p, (uint)CoreModule.EveryNt);
                            return;
                        }
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            new Sigil("PM_ComplexEvery", "inform7/assertions-module/Chapter 4/Refine Parse Tree.w", 576),
                            "in an assertion 'every' or 'all' can only be used with a kind",
                            "so for instance 'A coin is in every container' is all right, " +
                            "because 'container' is a kind, but not 'A coin is in every " +
                            "open container', because 'open container' is now a kind " +
                            "qualified by a property which may come or go during play. " +
                            "(This problem sometimes happens because a thing has been " +
                            "called something like an 'all in one survival kit' - if you " +
                            "need that sort of name, try using 'called' to set it.)");
                        return;
                    }
                }
                cm.Foundation.LogIf(AssertionsModule.NounResolutionDa, "Noun phrase %W parsed as value: $P\n", Node.GetText(p), spec);
            }
            if ((Node.Is(spec, (uint)CoreModule.NonlocalVariableNt)) ||
                (Node.Is(spec, (uint)CoreModule.ConstantNt)))
            {
                GiveSpecToNoun(cm, p, spec);
                return;
            }
            if (Specifications.IsDescription(cm, spec) != 0)
            {
                // Act on a description used as a noun phrase
                AssertionsNodeAnnotations.Subject.Set(p, null);
                if (Descriptions.IsComplex(cm, spec) != 0)
                {
                    GiveSpecToNoun(cm, p, spec);
                    return;
                }
                // Act on a simple description
                if (!((Descriptions.ToInstance(cm, spec) is not null) &&
                    ((Descriptions.NumberOfAdjectivesAppliedTo(cm, spec) > 0) ||
                        (!Articles.MayBeDefinite(cm.Linguistics, cm.Linguistics.Annot.Article.Get(p))))))
                {
                    RefineFromSimpleDescription(cm, p, spec);
                    return;
                }
            }
            {
                // Act on an action pattern used as a noun phrase
                if (cm.Linguistics.Annot.Article.Get(p) is null)
                {
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ActionPattern, Node.GetText(p)) != 0)
                    {
                        ActionsNodes.ConvertToACTIONNode(cm, p, (ActionPattern?)cm.Words.Nonterminals.MostRecentResultP);
                        return;
                    }
                }
            }
        }

        if (creationRule != AssertionsModule.ForbidCreation) Node.SetType(p, (uint)CoreModule.CreatedNt);
        else AssertionsNodeAnnotations.Subject.Set(p, null);
    }

    public static void PerformAndSurgery(CompilerModule cm, ParseNode? p)
    {
        if ((Node.GetType(p!.Down) == (uint)CoreModule.AdjectiveNt)
            && (Node.GetType(p.Down!.Next) == Diagrams.WithNt))
        {
            ParseNode aP = p, p1P = p.Down, wP = p.Down.Next!;
            ParseNode iP = wP.Down!, p2P = iP.Next!;

            Node.SetType(aP, Diagrams.WithNt);
            Node.SetTypeAndClearAnnotations(wP, Diagrams.AndNt);
            AssertionsNodeAnnotations.Subject.Set(aP, AssertionsNodeAnnotations.Subject.Get(wP));
            AssertionsNodeAnnotations.Subject.Set(wP, null);
            (aP, wP) = (wP, aP);

            wP.Down = iP;
            iP.Next = aP;
            aP.Down = p1P;
            aP.Down.Next = p2P;
        }
    }

    public static void PerformWithSurgery(CompilerModule cm, ParseNode? p)
    {
        if ((Node.GetType(p) == Diagrams.WithNt) && (Node.GetType(p!.Down) == Diagrams.WithNt))
        {
            var inst = p.Down!.Down;
            var prop1 = p.Down.Down!.Next;
            var prop2 = p.Down.Next;
            p.Down = inst;
            p.Down!.Next = Node.New(cm.Syntax, Diagrams.AndNt);
            p.Down.Next.Down = prop1;
            p.Down.Next.Down!.Next = prop2;
        }
    }

    public static void UnWith(CompilerModule cm, ParseNode? p)
    {
        if ((Node.GetType(p) == Diagrams.WithNt) && (p!.Down is not null) && (p.Down.Next is not null))
        {
            var W = Wordings.UpTo(Node.GetText(p.Down),
                Wordings.LastWn(Node.GetText(p.Down.Next)));
            var ap = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, LexiconModule.MiscellaneousMC, W);
            if (Rvalues.IsCONSTANTOfKind(cm, ap, cm.If.KActionName) != 0)
            {
                Node.SetTypeAndClearAnnotations(p, Diagrams.UnparsedNounNt);
                Node.SetText(p, W);
                p.Down = null;
            }
        }
    }
}
