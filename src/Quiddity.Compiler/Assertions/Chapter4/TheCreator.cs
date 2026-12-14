// Ported from Inform 7, assertions module: Chapter 4/The Creator.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int MaxDuplicatesAtOnce = 100; // MAX_DUPLICATES_AT_ONCE

    public int ProblemCountWhenCreatorStarted; // problem_count_when_creator_started
    public Table? AllowTabularDefinitionsFrom; // allow_tabular_definitions_from
    public int NameStubsCount; // name_stubs_count
}

public sealed partial class AssertionsNonterminals
{
    private const string CreatorFile = "inform7/assertions-module/Chapter 4/The Creator.w";

    /// <summary><c>&lt;grammatical-gender-marker&gt;</c> ::= ... ( &lt;grammatical-gender-abbreviation&gt; )</summary>
    private int GrammaticalGenderMarkerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary><c>&lt;grammatical-gender-abbreviation&gt;</c> ::= n | m | f</summary>
    private int GrammaticalGenderAbbreviationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    /// <summary>
    /// <c>&lt;creation-problem-diagnosis&gt;</c>: the reasons to object to the name of a
    /// newly created object, each with its problem message.
    /// </summary>
    private int CreationProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_NameIsArticle", CreatorFile, 421),
                    "this seems to give something a name which consists only of an article",
                    "that is, 'a', 'an', 'the' or 'some'. This is not allowed since the " +
                    "potential for confusion is too high. (If you need, say, a room which " +
                    "the player sees as just 'A', you can get this effect with: 'A-Room is " +
                    "a room with printed name \"A\".')");
                break;
            case 1:
            case 2:
            case 3:
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, w);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_NameWithBrackets", CreatorFile, 431));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "The sentence %1 seems to give something the name '%2', but that name " +
                    "contains brackets '(' or ')', which is not allowed since the potential " +
                    "for confusion with other uses for brackets in Inform source text is too " +
                    "high. (If you need, say, a room which the player sees as 'Fillmore (West)', " +
                    "you can get this effect with: 'Fillmore West is a room with printed name " +
                    "\"Fillmore (West)\".')");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                break;
            case 4:
                CrashForTesting(cm, 1, "PM_Crash1", 452, "this uses the first secret hieroglyph of dreadful power");
                break;
            case 5:
                CrashForTesting(cm, 10, "PM_Crash10", 461, "this uses the second secret hieroglyph of dreadful power");
                break;
            case 6:
                CrashForTesting(cm, 11, "PM_Crash11", 470, "this uses the third secret hieroglyph of dreadful power");
                break;
            case 7:
                cm.Foundation.Log("$T\n", cm.Syntax.CurrentSentence);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_StartsWithComma", CreatorFile, 478),
                    "this seems to refer to something whose name begins with a comma",
                    "which is forbidden. Perhaps you used a comma in punctuating a sentence? " +
                    "Inform generally doesn't like this because it reserves commas for " +
                    "specific purposes such as dividing rules or 'if' phrases.");
                break;
            case 8:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_EndsWithComma", CreatorFile, 485),
                    "this seems to refer to something whose name ends with a comma",
                    "which is forbidden. Perhaps you used a comma in punctuating a sentence? " +
                    "Inform generally doesn't like this because it reserves commas for " +
                    "specific purposes such as dividing rules or 'if' phrases.");
                break;
            case 9:
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, w);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_ObjectIncWhen", CreatorFile, 494));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "The sentence %1 seems to be talking about a previously unknown room or " +
                    "thing called %2. Ordinarily, I would create this, but because the name " +
                    "contains the word 'when' or 'while' I'm going to say no. %P" +
                    "That's because this far more often happens by mistake than deliberately. " +
                    "For instance, people sometimes type lines like 'Jumping when the actor " +
                    "is on the trampoline is high-jumping.' But in fact although 'jumping' " +
                    "is an action, 'Jumping when...' is not - 'when' can't be used here " +
                    "(though it can be used in rule preambles). So the sentence is instead " +
                    "read as making an object 'jumping when the actor' and putting it on top " +
                    "of another one, 'trampoline is high-jumping'. This can lead to a lot of " +
                    "confusion. %P" +
                    "If you genuinely do want an object whose name contains the word 'when', " +
                    "try something like: 'In the box is a thing called When worlds collide.'");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                break;
            case 10:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_NameIsBackticked", CreatorFile, 442),
                    "this seems to give something a name which includes a backtick character `",
                    "which is not allowed since the backtick has a special meaning in text " +
                    "substitutions, so this would be ambiguous. (If you need, say, a room which " +
                    "the player sees as '`Tick`', you can get this effect with: 'Tick-Room is " +
                    "a room with printed name \"`Tick`\".')");
                break;
            case 11:
                UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                    new Sigil("PM_NameWithText", CreatorFile, 512),
                    "this seems to give something a name which contains " +
                    "double-quoted text",
                    "which is not allowed. If you do need quotes in a name, one option " +
                    "would be to write something like 'In the Saloon is 'Black' Jacques " +
                    "Bernoulli.'; but this problem message is often caused by an " +
                    "accident in punctuation, in which case you never intended to " +
                    "create an object - you thought that the text ended a sentence " +
                    "because it finished with sentence-ending punctuation, when in " +
                    "fact it didn't, so that I read the next words as following on.");
                break;
            case 12:
            case 13:
            case 14:
            case 15:
            case 16:
            case 17:
            case 18:
            case 19:
            case 20:
            case 21:
            case 22:
            case 23:
                UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                    new Sigil("PM_NameReserved", CreatorFile, 524),
                    "this seems to give something a name which is reserved for Inform's " +
                    "own internal use",
                    "so is not allowed. There are only a few of these - 'storage', " +
                    "'variable', 'condition', 'phrase' and 'action', for example. But " +
                    "whatever you were making here, you'll need to call it something " +
                    "else.");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>Upstream's paragraphs "Issue PM_Crash1 problem" and its two siblings.</summary>
    private static void CrashForTesting(CompilerModule cm, int code, string sigil, int line, string message)
    {
        cm.Foundation.WriteTo(cm.Foundation.StdErr, "*** Exit(%d) requested for testing purposes ***\n", code);
        Streams.Flush(cm.Foundation.StdErr);
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            new Sigil(sigil, CreatorFile, line),
            message,
            "which forces me to crash. (It's for testing the way I crash, in fact. " +
            "If this is a genuine inconvenience to you, get in touch with my authors.)");
        ProblemSigils.Exit(cm.Problems, code);
    }

    /// <summary><c>&lt;backticked-material&gt;</c>: text containing a backtick character.</summary>
    private int BacktickedMaterialR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        for (var wn = Wordings.FirstWn(w); (wn >= 0) && (wn <= Wordings.LastWn(w)); wn++)
        {
            var p = cm.Words.Lexer.WordRawText(wn);
            for (var j = 0; p[j] != 0; j++)
                if (p[j] == '`') return 1;
        }
        return 0;
    }

    /// <summary><c>&lt;text-ending-with-a-calling&gt;</c> ::= ... ( called the ... ) | ... ( called ... )</summary>
    private int TextEndingWithACallingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    /// <summary><c>&lt;text-including-a-calling&gt;</c> ::= ... ( called ... ) ***</summary>
    private int TextIncludingACallingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    /// <summary><c>&lt;unsuitable-name&gt;</c></summary>
    private int UnsuitableNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    /// <summary><c>&lt;unsuitable-name-for-locals&gt;</c></summary>
    private int UnsuitableNameForLocalsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    /// <summary><c>&lt;unfortunate-name&gt;</c></summary>
    private int UnfortunateNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

/// <summary>
/// The Creator: making the new objects, values, kinds and variables which assertion
/// sentences call into being (upstream's <c>Assertions::Creator::</c>).
/// </summary>
public static partial class AssertionsCreator
{
    private const string CreatorFile = "inform7/assertions-module/Chapter 4/The Creator.w";

    public static int ConsultTheCreator(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        cm.Assertions.ProblemCountWhenCreatorStarted = cm.Foundation.Errors.ProblemCount;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpExistential, Node.GetText(px)) != 0)
        {
            // Perform creation duties on a "There is..." sentence
            NounCreator(cm, py, null, null);
        }
        else
        {
            // Perform creation duties on a copular sentence
            PluginCalls.Creation(cm, px, py);
            ParseNode? govx = null, govy = null;
            Kind? kindx = null, kindy = null;
            {
                // Work out the kinds of the two sides
                var bp = BpOfSubtree(cm, py);
                if (bp is null) bp = BpOfSubtree(cm, px);
                if (bp is not null)
                {
                    kindx = Quiddity.Kinds.Kinds.Weaken(cm.Kinds, BinaryPredicates.TermKind(cm.Calculus, bp, 0), cm.Kinds.KObject);
                    kindy = Quiddity.Kinds.Kinds.Weaken(cm.Kinds, BinaryPredicates.TermKind(cm.Calculus, bp, 1), cm.Kinds.KObject);
                    if ((bp == cm.If.RContainment) ||
                        (BinaryPredicates.GetReversal(cm.Calculus, bp) == cm.If.RContainment)) { kindx = cm.Kinds.KObject; kindy = cm.Kinds.KObject; }
                }
                if ((kindx is null) || (kindy is null))
                {
                    kindx = KindOfSubtree(cm, px, ref govx);
                    kindy = KindOfSubtree(cm, py, ref govy);
                }
            }
            NounCreator(cm, px, kindy, govy);
            NounCreator(cm, py, kindx, govx);
        }
        if (cm.Foundation.Errors.ProblemCount > cm.Assertions.ProblemCountWhenCreatorStarted) return 0;
        return 1;
    }

    public static BinaryPredicate? BpOfSubtree(CompilerModule cm, ParseNode? p)
    {
        if ((p is not null) && (Node.GetType(p) == Diagrams.RelationshipNt))
            return (BinaryPredicate?)cm.Linguistics.Annot.Relationship.Get(p);
        return null;
    }

    public static Kind? KindOfSubtree(CompilerModule cm, ParseNode? p, ref ParseNode? governing)
    {
        if (p is null) return null;
        switch (Node.GetType(p))
        {
            case Diagrams.AndNt:
                {
                    // Recurse downwards, preferring the leftmost item in a list
                    var left = KindOfSubtree(cm, p.Down, ref governing);
                    var right = KindOfSubtree(cm, p.Down!.Next, ref governing);
                    if (left is not null) return left;
                    return right;
                }
            case Diagrams.WithNt: return KindOfSubtree(cm, p.Down, ref governing);
            case Diagrams.KindNt:
                // Kind of what
                governing = p;
                return KindSubjects.ToKind(cm, AssertionsNodeAnnotations.Subject.Get(p));
            default:
                {
                    var spec = AssertionsNodeAnnotations.Evaluation.Get(p);
                    // Some kind-like value
                    if ((Specifications.IsNewVariableLike(cm, spec) != 0) ||
                        (Specifications.IsKindLike(cm, spec) != 0))
                    {
                        var found = Specifications.ToKind(cm, spec);
                        if (Specifications.IsNewVariableLike(cm, spec) != 0)
                            found = cm.Kinds.KValue; // "the score is a number that varies"
                        else if (Specifications.IsKindLike(cm, spec) != 0) found = Specifications.ToKind(cm, spec);
                        if (found is not null)
                        {
                            governing = p;
                            if ((cm.Kinds.KAbstractObject is not null) &&
                                (Quiddity.Kinds.Kinds.ConformsTo(cm.Kinds, found, cm.Kinds.KAbstractObject)))
                                return cm.Kinds.KAbstractObject;
                            if (KindsBehaviour.IsObject(cm.Kinds, found)) return cm.Kinds.KObject;
                        }
                        return found;
                    }
                    // A constant or an always-variable, if the mood is certain
                    if ((cm.Knowledge.PrevailingMood == Certainty.InitiallyCe) || (cm.Knowledge.PrevailingMood == Certainty.CertainCe))
                    {
                        if ((Node.Is(spec, (uint)CoreModule.ConstantNt)) ||
                            (Lvalues.IsConstantNONLOCALVARIABLE(cm, spec) != 0))
                        {
                            governing = p;
                            return Quiddity.Kinds.Kinds.Weaken(cm.Kinds, Specifications.ToKind(cm, spec), cm.Kinds.KObject);
                        }
                    }
                    // A description
                    if (Specifications.IsDescription(cm, spec) != 0)
                    {
                        governing = p;
                        return Specifications.ToKind(cm, spec);
                    }
                    // A property whose name coincides with that of a kind
                    if (Rvalues.IsCONSTANTConstruction(cm, spec, cm.Kinds.ConProperty) != 0)
                    {
                        var prn = Rvalues.ToProperty(cm, spec);
                        if ((Properties.IsEitherOr(cm, prn) == 0) &&
                            (ValueProperties.CoincidesWithKind(cm, prn) != 0))
                            return ValueProperties.Kind(cm, prn);
                    }
                }
                break;
        }
        return null;
    }

    public static void TabularDefinitions(CompilerModule cm, Table? t) => cm.Assertions.AllowTabularDefinitionsFrom = t;

    /// <summary>Upstream's paragraph "Reject attempts to create things in a negative way".</summary>
    private static void RejectNegativeCreation(CompilerModule cm)
    {
        if ((cm.Knowledge.PrevailingMood == Certainty.ImpossibleCe) || (cm.Knowledge.PrevailingMood == Certainty.UnlikelyCe))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_NegativeCreation", CreatorFile, 248),
                "sentences are only allowed to say that things do exist",
                "not that they don't.");
        }
    }

    public static void NounCreator(CompilerModule cm, ParseNode? p, Kind? createAs, ParseNode? governor)
    {
        switch (Node.GetType(p))
        {
            case Diagrams.CalledNt:
                RejectNegativeCreation(cm);
                CreateCalled(cm, p!, createAs, governor);
                return;
            case (uint)CoreModule.CreatedNt:
                RejectNegativeCreation(cm);
                CreateCreated(cm, p!, createAs, governor);
                return;
        }
        for (var ch = p!.Down; ch is not null; ch = ch.Next) NounCreator(cm, ch, createAs, governor);
    }

    /// <summary>Upstream's paragraph "Perform creation duties on a CALLED node".</summary>
    private static void CreateCalled(CompilerModule cm, ParseNode p, Kind? createAs, ParseNode? governor)
    {
        var whatToMakeNode = p.Down; // e.g., "a container"
        var calledNameNode = p.Down!.Next; // e.g., "the flask"

        if ((Node.GetType(whatToMakeNode) != Diagrams.CommonNounNt) &&
            (Node.GetType(whatToMakeNode) != Diagrams.WithNt))
        {
            // Issue problem message for something called something without a kind
            cm.Foundation.Log("$T\n", whatToMakeNode);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_CalledWithoutKind", CreatorFile, 330),
                "I can only make 'a something called whatever' when the something is a kind I know",
                "possibly qualified with adjectives. For instance, 'an open door called the Marble " +
                "Door' is fine because 'door' is the name of a kind and 'open' is an adjective " +
                "which means something for doors. But 'a grand archway called the Great Gates' " +
                "would not normally mean anything to me, because 'archway' is not one of the " +
                "standard kinds in Inform. (Try consulting the Kinds index.)");
            // and recover from this problem by making the name a CREATED node only
            Node.SetType(p, (uint)CoreModule.CreatedNt);
            Node.SetText(p, Node.GetText(calledNameNode));
            p.Down = null;
            return;
        }

        ParseNode? localGovernor = null;
        var localCreateAs = KindOfSubtree(cm, whatToMakeNode, ref localGovernor);
        if (localCreateAs is null) { localCreateAs = createAs; localGovernor = governor; }
        NounCreator(cm, calledNameNode, localCreateAs, localGovernor);

        {
            // Replace the CALLED subtree with the new creation, mutatis mutandis
            var pSibling = p.Next;
            Node.Copy(p, calledNameNode!); p.Down = null; p.Next = pSibling;

            var newCreation = AssertionsNodeAnnotations.Subject.Get(p);
            var itsDomain = AssertionsNodeAnnotations.Subject.Get(whatToMakeNode);

            if ((newCreation is not null) && (itsDomain is not null))
                PropositionsAbstract.AssertKindOfSubject(cm, newCreation, itsDomain,
                    Specifications.ToProposition(cm, AssertionsNodeAnnotations.Evaluation.Get(whatToMakeNode)));

            if (Node.GetType(whatToMakeNode) == Diagrams.WithNt)
                AssertionsPropertyKnowledge.AssertPropertyList(cm, p, whatToMakeNode!.Down!.Next);
        }
        {
            // Note that a definite article in the name is significant, if the creation is an object
            if ((Node.GetType(calledNameNode) == Diagrams.ProperNounNt) &&
                (Articles.MayBeDefinite(cm.Linguistics, cm.Linguistics.Annot.Article.Get(calledNameNode))))
            {
                var subj = AssertionsNodeAnnotations.Subject.Get(p);
                if ((InferenceSubjects.IsAnObject(cm, subj) != 0) ||
                    (InferenceSubjects.IsAKindOfObject(cm, subj) != 0))
                    Naming.ObjectTakesDefiniteArticle(cm, subj);
            }
        }
    }

    /// <summary>Upstream's paragraph "Perform creation duties on a CREATED node".</summary>
    private static void CreateCreated(CompilerModule cm, ParseNode p, Kind? createAs, ParseNode? governor)
    {
        var W = Node.GetText(p);
        if (Wordings.Empty(W))
        {
            if (cm.Foundation.Errors.ProblemCount > 0) return; // to recover from earlier problems
            InternalErrorException.Raise("CREATED node without name", "inform7/assertions-module/Chapter 4/The Creator.w", 364);
        }
        var marker = cm.Assertions.Nonterminals.GrammaticalGenderMarker;
        if (cm.Words.Preform.ParseNtAgainstWordRange(marker, W) != 0)
        {
            W = marker.GetRW(1);
            Annotations.WriteInt(p, CoreModule.ExplicitGenderMarkerAnnot, cm.Words.Nonterminals.MostRecentResult + 1);
        }
        var XW = W; cm.Html.DocReferences.PositionOfSymbol(ref XW);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.CreationProblemDiagnosis, XW) != 0)
            W = Wordings.EmptyWording;
        Node.SetText(p, W);
        if (((createAs is null) || (KindsBehaviour.IsObject(cm.Kinds, createAs))) &&
            (cm.Knowledge.PrevailingMood != Certainty.InitiallyCe) &&
            (cm.Knowledge.PrevailingMood != Certainty.CertainCe))
        {
            Instance? recentCreation = null;
            if (Wordings.Nonempty(W)) recentCreation = CreateAnObject(cm, p, W, createAs, governor);
            if (recentCreation is not null)
            {
                Refiner.GiveSubjectToNoun(cm, p, Instances.AsSubject(cm, recentCreation));
                Annotations.WriteInt(p, CoreModule.CreationSiteAnnot, 1);
            }
        }
        else
        {
            ParseNode? val = null;
            if (Wordings.Nonempty(W)) val = CreateAValue(cm, p, W, createAs, governor);
            Refiner.GiveSpecToNoun(cm, p, val);
            if (val is not null) Annotations.WriteInt(p, CoreModule.CreationSiteAnnot, 1);
        }
    }

    /// <summary>Upstream's paragraph "Create an object or kind of object rather than a value".</summary>
    private static Instance? CreateAnObject(CompilerModule cm, ParseNode p, Wording W, Kind? createAs, ParseNode? governor)
    {
        Instance? recentCreation = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.InstanceOfObject, W) != 0)
        {
            recentCreation = (Instance?)cm.Words.Nonterminals.MostRecentResultP;
            var RW = Instances.GetName(cm, recentCreation, 0);
            if ((Wordings.Nonempty(RW)) && (!cm.Words.Wordings.Match(W, RW)))
                recentCreation = null;
        }

        if (recentCreation is null)
        {
            // Create a new object or kind of object
            var isAKind = false;
            if ((governor is not null) && (Node.GetType(governor) == Diagrams.KindNt)) isAKind = true;

            var K = cm.Kinds.KObject;
            if ((!isAKind) && (cm.Kinds.KAbstractObject is not null) &&
                (Quiddity.Kinds.Kinds.ConformsTo(cm.Kinds, createAs, cm.Kinds.KAbstractObject)))
                K = cm.Kinds.KAbstractObject;
            var prop = PropositionsAbstract.ToCreateSomething(cm, K, W);
            if (isAKind)
                prop = Propositions.Concatenate(cm.Calculus, prop, PropositionsAbstract.ToMakeAKind(cm, cm.Kinds.KObject));
            Assert.True(cm, prop, Certainty.CertainCe);

            if (!isAKind)
            {
                recentCreation = Instances.Latest(cm);
                var au = cm.Linguistics.Annot.Article.Get(p);
                if (au is null)
                    Naming.ObjectNowHasProperName(cm, recentCreation);
                else if (!Stock.UsageMightBeSingular(au.Usage))
                    Naming.ObjectNowHasPluralName(cm, recentCreation);
                int g = 0, genderCertainty = Certainty.UnknownCe;
                if (au is not null)
                {
                    g = Lcon.GetGender(Stock.FirstFormInUsage(au.Usage));
                    genderCertainty = Certainty.LikelyCe;
                }
                if (Annotations.ReadInt(p, CoreModule.ExplicitGenderMarkerAnnot) != 0)
                {
                    g = Annotations.ReadInt(p, CoreModule.ExplicitGenderMarkerAnnot);
                    genderCertainty = Certainty.CertainCe;
                }
                if ((g != 0) && (cm.Knowledge.PGrammaticalGender is not null))
                {
                    var GI = Instances.Grammatical(cm, g);
                    if (GI is not null)
                        ValueProperties.Assert(cm, cm.Knowledge.PGrammaticalGender,
                            Instances.AsSubject(cm, recentCreation),
                            Rvalues.FromInstance(cm, GI),
                            genderCertainty);
                }
            }
            else
            {
                var val = Specifications.FromKind(cm, cm.Kinds.LatestBaseKindOfValue);
                Refiner.GiveSpecToNoun(cm, p, val);
                Annotations.WriteInt(p, CoreModule.CreationSiteAnnot, 1);
            }
        }
        return recentCreation;
    }

    /// <summary>Upstream's paragraph "Create a value rather than an object".</summary>
    private static ParseNode? CreateAValue(CompilerModule cm, ParseNode p, Wording W, Kind? createAs, ParseNode? governor)
    {
        ParseNode? val = null;
        var governingSpec = AssertionsNodeAnnotations.Evaluation.Get(governor);
        if ((governor is not null) && (Node.GetType(governor) == Diagrams.KindNt))
        {
            // Create a new kind of value
            var prop = PropositionsAbstract.ToCreateSomething(cm, null, W);
            prop = Propositions.Concatenate(cm.Calculus, prop, PropositionsAbstract.ToMakeAKind(cm, cm.Kinds.KValue));
            Assert.True(cm, prop, cm.Knowledge.PrevailingMood);
            val = Specifications.FromKind(cm, cm.Kinds.LatestBaseKindOfValue);
        }
        else if ((Specifications.IsNewVariableLike(cm, governingSpec) != 0) ||
            (cm.Knowledge.PrevailingMood == Certainty.InitiallyCe) ||
            (cm.Knowledge.PrevailingMood == Certainty.CertainCe))
        {
            // Create a new variable
            var domain = AssertionsNodeAnnotations.KindOfValue.Get(governingSpec);
            if (domain is null)
                domain = Quiddity.Kinds.Kinds.Weaken(cm.Kinds, Specifications.ToKind(cm, governingSpec), cm.Kinds.KObject);
            if (Specifications.IsNewVariableLike(cm, governingSpec) != 0)
                domain = Specifications.KindOfNewVariableLike(cm, governingSpec);
            if ((cm.Kinds.KUnderstanding is not null) &&
                (Quiddity.Kinds.Kinds.Contains(domain, Quiddity.Kinds.Kinds.GetConstruct(cm.Kinds.KUnderstanding))))
            {
                // Issue a problem for topics that vary
                UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                    new Sigil("PM_NoTopicsThatVary", CreatorFile, 709),
                    "'topics that vary' are not allowed",
                    "that is, a variable is not allowed to have 'topic' as its kind of value. " +
                    "(This would cause too much ambiguity with text variables, whose values " +
                    "look exactly the same.)");
            }
            var prop = PropositionsAbstract.ToCreateSomething(cm, domain, W);
            if (cm.Knowledge.PrevailingMood == Certainty.CertainCe)
                prop = Propositions.Concatenate(cm.Calculus, prop, PropositionsAbstract.ToMakeAConst(cm));
            else
                prop = Propositions.Concatenate(cm.Calculus, prop, PropositionsAbstract.ToMakeAVar(cm));
            Assert.True(cm, prop, cm.Knowledge.PrevailingMood);
            if (NonlocalVariables.GetLatest(cm) is null) InternalErrorException.Raise("failed to create", "inform7/assertions-module/Chapter 4/The Creator.w", 670);
            val = Lvalues.NewActualNONLOCALVARIABLE(cm, NonlocalVariables.GetLatest(cm));
        }
        else if (Quiddity.Kinds.Kinds.GetConstruct(createAs) == cm.Kinds.ConRulebook)
        {
            // Create a new rulebook
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(createAs, out var basis, out var producing);
            if (Quiddity.Kinds.Kinds.Eq(basis, cm.Kinds.KValue)) basis = cm.If.KActionName;
            if (Quiddity.Kinds.Kinds.Eq(producing, cm.Kinds.KValue)) producing = cm.Kinds.KVoid;
            createAs = Quiddity.Kinds.Kinds.BinaryCon(cm.Kinds, cm.Kinds.ConRulebook!, basis, producing);
            if (governor is not null)
                AssertionsNodeAnnotations.Evaluation.Set(governor,
                    Specifications.FromKind(cm, createAs));
            var rb = Rulebooks.New(cm, createAs, W, null);

            val = Rvalues.FromRulebook(cm, rb);
            Annotations.WriteInt(cm.Syntax.CurrentSentence, CoreModule.ClearsPronounsAnnot, 1);
        }
        else if (Quiddity.Kinds.Kinds.GetConstruct(createAs) == cm.Kinds.ConActivity)
        {
            // Create a new activity
            var av = Activities.New(cm, createAs, W, 0);
            if (av is not null) val = Rvalues.FromActivity(cm, av);
            Annotations.WriteInt(cm.Syntax.CurrentSentence, CoreModule.ClearsPronounsAnnot, 1);
        }
        else if ((KindsBehaviour.Definite(cm.Kinds, createAs)) && (KindsBehaviour.IsQuasinumerical(cm.Kinds, createAs)))
        {
            // Issue a problem for trying to create an instance of a quasinumerical kind
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.EquationName, W) != 0)
            {
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, W);
                CoreProblems.QuoteKind(cm, 3, createAs);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_MixedConstantsEquation", CreatorFile, 720));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "The sentence %1 reads to me as if '%2' refers to something " +
                    "I should create as brand new - %3. But that can't be right, " +
                    "and I suspect this may be because you've tried to create an " +
                    "Equation but not given it a new paragraph.");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
            else
            {
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, W);
                CoreProblems.QuoteKind(cm, 3, createAs);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_MixedConstants", CreatorFile, 731));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "The sentence %1 reads to me as if '%2' refers to something " +
                    "I should create as brand new - %3. But that can't be right, " +
                    "because this is a kind of value where I can't simply invent " +
                    "new values. (Just as the numbers are ..., 1, 2, 3, ... and " +
                    "I can't invent a new one called 'Susan'.)");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
        }
        else if ((KindsBehaviour.Definite(cm.Kinds, createAs)) &&
            (RTTables.TableDefiningThis(cm, createAs) is not null) &&
            (RTTables.TableDefiningThis(cm, createAs) != cm.Assertions.AllowTabularDefinitionsFrom))
        {
            // Issue a problem for trying to create an instance of a table-defined kind
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, W);
            CoreProblems.QuoteKind(cm, 3, createAs);
            CoreProblems.QuoteTable(cm, 4, RTTables.TableDefiningThis(cm, createAs));
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TableOfExistingKind2", CreatorFile, 746));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "The sentence %1 reads to me as if '%2' refers to something " +
                "I should create as brand new - %3. That looks reasonable, since " +
                "this is a kind which does have named values, but it's not " +
                "allowed because this is a kind which is defined by the rows " +
                "of a table (%4), not in isolated sentences like this one.");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
        }
        else if ((KindsBehaviour.Definite(cm.Kinds, createAs)) && (KindsBehaviour.HasNamedConstantValues(cm.Kinds, createAs)))
        {
            // Create an instance of an enumerated kind
            if (KindsBehaviour.ForbidAssertionCreation(createAs))
            {
                // Issue a problem for certain forbidden kinds
                UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                    new Sigil("PM_InstancesExplicit", CreatorFile, 783),
                    "this kind of value cannot be made with direct sentences like this",
                    "because the instances of this kind are made by the compiler itself, " +
                    "using other notation in the source text to deduce them.");
            }
            var prop = PropositionsAbstract.ToCreateSomething(cm, createAs, W);
            var suchThat = AssertionsNodeAnnotations.CreationProposition.Get(governor);
            if (suchThat is not null) prop = Propositions.Concatenate(cm.Calculus, prop, suchThat);
            Assert.True(cm, prop, cm.Knowledge.PrevailingMood);
            val = Rvalues.FromInstance(cm, Instances.Latest(cm));
        }
        else
        {
            // Issue an unable-to-create problem message
            if (cm.Assertions.ProblemCountWhenCreatorStarted == cm.Foundation.Errors.ProblemCount)
            {
                cm.Foundation.Log("%W: %u\n$T\n", W, createAs, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, W);
                CoreProblems.QuoteKind(cm, 3, createAs);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_NoNewInstances", CreatorFile, 764));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "The sentence %1 reads to me as if '%2' refers to something " +
                    "I should create as brand new - %3. But that can't be right, " +
                    "because this is a kind of value where I can't simply invent " +
                    "new values. (Just as the numbers are ..., 1, 2, 3, ... and " +
                    "I can't invent a new one called 'Susan'.) %P" +
                    "Perhaps you wanted not to invent a constant but to make a " +
                    "variable - that is, to give a name for a value which will " +
                    "change during play. If so, try something like 'The bonus " +
                    "is a number which varies'. %P" +
                    "Or perhaps you wanted to create a name as an alias for a " +
                    "constant value. If so, try something like 'The lucky number " +
                    "is always 8.' But this only makes a new name for the existing " +
                    "number 8, it doesn't invent a new number.");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
        }
        cm.Html.DocReferences.PositionOfSymbol(ref W);
        Node.SetText(p, W);
        return val;
    }

    public static int VetName(CompilerModule cm, Wording W)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.CreationProblemDiagnosis, W) != 0) return 0;
        return 1;
    }

    public static void ConvertInstanceToNounphrase(CompilerModule cm, ParseNode? p, BinaryPredicate? hingeRelation)
    {
        RejectNegativeCreation(cm);
        var confectNameFlag = false;
        if ((hingeRelation is not null) && (BinaryPredicates.IsTheWrongWayRound(hingeRelation)))
            hingeRelation = BinaryPredicates.GetReversal(cm.Calculus, hingeRelation);
        if (hingeRelation == cm.If.RIncorporation) confectNameFlag = true;
        int instanceCount;
        var CW = Wordings.EmptyWording; // the calling
        var calling = cm.Assertions.Nonterminals.TextEndingWithACalling;
        if (cm.Words.Preform.ParseNtAgainstWordRange(calling, Node.GetText(p)) != 0)
        {
            Node.SetText(p, calling.GetRW(1)); // the text before the calling
            CW = calling.GetRW(2); // the calling
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.Article, CW) != 0)
            {
                // Issue a problem for calling something an article
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, CW);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_CalledArticle", CreatorFile, 865));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "The sentence %1 seems to be asking me to create something whose " +
                    "name, '%2', is just an article - this isn't allowed.");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                CW = Wordings.EmptyWording;
            }
        }
        var instanceKind = cm.Kinds.KObject;
        if (Specifications.IsKindLike(cm, AssertionsNodeAnnotations.Evaluation.Get(p)) != 0)
            instanceKind = Specifications.ToKind(cm, AssertionsNodeAnnotations.Evaluation.Get(p));
        if ((!KindsBehaviour.IsObject(cm.Kinds, instanceKind)) &&
            (!KindsBehaviour.HasNamedConstantValues(cm.Kinds, instanceKind)))
        {
            // Issue a problem for trying to create an implicit instance of an impossible kind
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            CoreProblems.QuoteKind(cm, 2, instanceKind);
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_CantCreateImplicitly", CreatorFile, 853));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "The sentence %1 seems to be asking me to create a new value (%2) " +
                "in order to be part of a relationship, but this isn't a kind of " +
                "value which I can just create new values for.");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            instanceKind = cm.Kinds.KObject;
            Annotations.WriteInt(p, CoreModule.MultiplicityAnnot, 1);
        }
        {
            // Determine the number of instances to create
            instanceCount = Annotations.ReadInt(p, CoreModule.MultiplicityAnnot);
            if (instanceCount < 1) instanceCount = 1;
            if (instanceCount > AssertionsModule.MaxDuplicatesAtOnce)
            {
                UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                    new Sigil("PM_TooManyDuplicates", CreatorFile, 883),
                    "at most 100 duplicates can be made at any one time",
                    "so '157 chairs are in the UN General Assembly' will not be allowed. The " +
                    "system for handling duplicates during play becomes too slow and awkward " +
                    "when there are so many.");
                instanceCount = AssertionsModule.MaxDuplicatesAtOnce;
            }
        }
        var listSubtree = Node.New(cm.Syntax, Diagrams.CommonNounNt);
        var originalNext = p!.Next;
        {
            // Construct a list subtree containing the right number of duplicates
            var attachTo = listSubtree;
            for (var i = 1; i <= instanceCount; i++)
            {
                var newInstance = CreateObjectInstance(cm, p, instanceKind, instanceCount, confectNameFlag, ref CW);
                if (i < instanceCount)
                {
                    Node.SetTypeAndClearAnnotations(attachTo, Diagrams.AndNt);
                    attachTo.Down = Node.New(cm.Syntax, Diagrams.ProperNounNt);
                    Refiner.GiveSubjectToNoun(cm, attachTo.Down, newInstance);
                    Annotations.WriteInt(attachTo.Down, CoreModule.CreationSiteAnnot, 1);
                    attachTo.Down.Next = Node.New(cm.Syntax, Diagrams.ProperNounNt);
                    attachTo = attachTo.Down.Next;
                }
                else
                {
                    Refiner.GiveSubjectToNoun(cm, attachTo, newInstance);
                    Annotations.WriteInt(attachTo, CoreModule.CreationSiteAnnot, 1);
                }
            }
        }
        Node.Copy(p, listSubtree);
        p.Next = originalNext;
    }

    /// <summary>Upstream's paragraph "Create an object instance".</summary>
    private static InferenceSubject? CreateObjectInstance(CompilerModule cm, ParseNode p, Kind? instanceKind,
        int instanceCount, bool confectNameFlag, ref Wording CW)
    {
        InferenceSubject? namedAfter = null;
        Wording NW = Wordings.EmptyWording, NAW = Wordings.EmptyWording;
        var propriety = 0;
        {
            // Confect a name for the new object, if that's the bright idea
            var owner = AssertionsNodeAnnotations.ImplicitInCreationOf.Get(cm.Syntax.CurrentSentence);
            if ((owner is not null) && (instanceCount == 1) &&
                ((confectNameFlag) ||
                (!KindsBehaviour.IsObject(cm.Kinds, instanceKind)) || (Wordings.Nonempty(CW))))
            {
                var OW = InferenceSubjects.GetNameText(cm, owner);

                var subjectHere = AssertionsNodeAnnotations.Subject.Get(p);
                if (subjectHere is not null)
                {
                    NW = InferenceSubjects.GetNameText(cm, subjectHere);
                }
                if ((Wordings.Nonempty(OW)) && (Wordings.Nonempty(NW)) && (Wordings.Empty(CW)))
                {
                    var id = cm.Words.Feeds.Begin();
                    cm.Words.Feeds.FeedCStringExpandingStrings(" its ");
                    cm.Words.Feeds.FeedWording(NW);
                    CW = cm.Words.Feeds.End(id);
                }
                if (Wordings.Nonempty(CW))
                {
                    namedAfter = owner;
                    NAW = NW;
                    var id = cm.Words.Feeds.Begin();
                    for (var j = Wordings.FirstWn(CW); (j >= 0) && (j <= Wordings.LastWn(CW)); j++)
                    {
                        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.PossessiveThirdPerson,
                            Wordings.OneWord(j)) != 0)
                        {
                            // Substitute the owner's name in the genitive
                            var genitiveForm = Str.New();
                            if (PluginCalls.IrregularGenitive(cm, owner, genitiveForm, ref propriety) == 0)
                            {
                                if (Wordings.Nonempty(OW))
                                {
                                    if (Wordings.Length(OW) > 1)
                                        cm.Words.Feeds.FeedWording(Wordings.TrimLastWord(OW));
                                    cm.Foundation.WriteTo(genitiveForm, "%+W's ", Wordings.OneWord(Wordings.LastWn(OW)));
                                }
                            }
                            cm.Words.Feeds.FeedTextExpandingStrings(genitiveForm);
                        }
                        else if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.AgentPronoun,
                            Wordings.OneWord(j)) != 0)
                        {
                            // Substitute the owner's name
                            cm.Words.Feeds.FeedWording(OW);
                        }
                        else cm.Words.Feeds.FeedWording(Wordings.OneWord(j));
                    }
                    NW = cm.Words.Feeds.End(id);
                    cm.Foundation.LogIf(AssertionsModule.NounResolutionDa, "Confecting the name: <%W>\n", NW);
                }
                else
                {
                    NW = Wordings.EmptyWording;
                }
            }
        }
        if (!KindsBehaviour.IsObject(cm.Kinds, instanceKind))
        {
            // Confect a name for a value instance which has none
            var SW = Wordings.EmptyWording;
            if (Wordings.Empty(NW))
                SW = InferenceSubjects.GetNameText(cm, KindSubjects.FromKind(cm, instanceKind));
            else if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SConstantValue, NW) != 0) SW = NW;
            if (Wordings.Nonempty(SW))
            {
                var textualCount = Str.New();
                cm.Foundation.WriteTo(textualCount, " %d ", ++cm.Assertions.NameStubsCount);
                var id = cm.Words.Feeds.Begin();
                cm.Words.Feeds.FeedWording(SW);
                cm.Words.Feeds.FeedTextExpandingStrings(textualCount);
                NW = cm.Words.Feeds.End(id);
            }
        }
        NW = Wordings.Truncate(NW, 32); // to prevent the names growing without limit
        var pz = Node.New(cm.Syntax, Diagrams.ProperNounNt);
        var prop = PropositionsAbstract.ToCreateSomething(cm, instanceKind, NW);
        Assert.True(cm, prop, cm.Knowledge.PrevailingMood);
        var newInstance = Instances.AsSubject(cm, Instances.Latest(cm));
        if (namedAfter is not null)
        {
            Naming.TransferDetails(cm, namedAfter, newInstance);
            AssertionsAssemblies.NameObjectAfter(cm, newInstance, namedAfter, NAW);
            if ((InferenceSubjects.IsAnObject(cm, namedAfter) == 0) &&
                (InferenceSubjects.IsAKindOfObject(cm, namedAfter) == 0)) propriety = 1;
        }
        if (propriety != 0) Naming.NowHasProperName(cm, newInstance);
        Refiner.GiveSubjectToNoun(cm, pz, newInstance);
        Annotations.WriteInt(pz, CoreModule.CreationSiteAnnot, 1);
        AssertionsAssertions.MakeCoupling(cm, pz, p);
        return newInstance;
    }

    public static int VetNameForNoun(CompilerModule cm, Wording W)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.UnfortunateName, W) != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_NameBestAvoided", CreatorFile, 1052),
                "this is a name which is best avoided",
                "because it would lead to confusion inside Inform. In general, try " +
                "to avoid punctuation, quotation marks, or the words 'with' or " +
                "'having' in names like this. (Hyphens are fine, so by all means " +
                "use a name like 'Church-with-Spire', if that will help.)");
            return 0;
        }
        return 1;
    }

    public static void StockNlKind(CompilerModule cm, Kind? K)
    {
        var E = (InformLanguage?)cm.Words.LoadPreform.PrimaryPreformLanguage;
        StockNlKindWithOne(cm, K, E);
        var LOP = Projects.GetLanguageOfPlay(Task.Project(cm));
        if (LOP != E) StockNlKindWithOne(cm, K, LOP);
    }

    public static void StockNlKindWithOne(CompilerModule cm, Kind? K, InformLanguage? L)
    {
        var prop = PropositionsAbstract.ToCreateSomething(cm, K, L!.InstanceName);
        Assert.True(cm, prop, Certainty.CertainCe);
        L.NlInstance = Instances.Latest(cm);
    }
}
