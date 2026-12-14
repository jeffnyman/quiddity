// Ported from Inform 7, assertions module: Chapter 4/Assertions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>matrix_entry</c>.</summary>
public sealed class MatrixEntry
{
    public uint RowNodeType;
    public int[] Cases = new int[12];
}

public sealed partial class AssertionsModule
{
    public const int AssertionMatrixDim = 12; // ASSERTION_MATRIX_DIM

    public MatrixEntry[] AssertionMatrix = // assertion_matrix
    [
        Row(Diagrams.AndNt,                    1,  2,  1,  1,  1,  1,  1,  1,  1, 16,  1,  1),
        Row(Diagrams.WithNt,                   3,  4,  3,  3,  3,  3,  3,  3, 14, 16,  3,  3),
        Row(Diagrams.XOfYNt,                   5,  2,  6,  7,  9,  7,  7,  7, 20, 16, 23,  7),
        Row(Diagrams.KindNt,                   5,  2,  8,  8,  9,  8,  8,  8,  8, 16,  8,  8),
        Row((uint)CoreModule.AllowedNt,        5,  2, 10, 10,  9, 10, 10, 10, 10, 25, 25, 25),
        Row(Diagrams.PropertyListNt,           5,  2, 11, 12,  9, 18, 22, 19, 20, 16, 18, 18),
        Row((uint)CoreModule.AdjectiveNt,      5,  2, 13, 12,  9, 22, 22, 24, 20, 16, 29, 29),
        Row((uint)IFModule.ActionNt,           5,  2, 11, 19,  9, 19, 19, 27, 20, 16, 32, 32),
        Row(Diagrams.RelationshipNt,           5, 15, 21, 20,  9, 20, 42, 20, 28, 31, 34, 36),
        Row((uint)CoreModule.EveryNt,         17, 17, 17, 17, 17, 17, 17, 17, 17, 33, 17, 17),
        Row(Diagrams.CommonNounNt,             5,  2, 11, 12,  9, 18, 30, 19, 35, 16, 38, 39),
        Row(Diagrams.ProperNounNt,             5,  2, 26, 12,  9, 18, 30, 19, 37, 16, 40, 41),
    ];

    private static MatrixEntry Row(uint t, params int[] cases) => new() { RowNodeType = t, Cases = cases };
}

public sealed partial class AssertionsNonterminals
{
    /// <summary><c>&lt;something-loose-diagnosis&gt;</c> ::= *** something ***</summary>
    private int SomethingLooseDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_EquatesSomethingToValue", "inform7/assertions-module/Chapter 4/Assertions.w", 1853),
                    "that seems to say that an object is the same as a value",
                    "which must be wrong. This can happen if the word 'something' is " +
                    "used loosely - I read it as 'some thing', so I think it has to " +
                    "refer to a thing, which is a kind of object. A sentence like " +
                    "'Something called mauve is a colour' trips me up because mauve " +
                    "is a value, so it isn't an object, and doesn't match 'something'.");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

/// <summary>
/// Making assertions: the matrix of cases which says what to do when one refined noun
/// phrase is said to be another (upstream's <c>Assertions::</c>).
/// </summary>
public static partial class AssertionsAssertions
{
    private const string AFile = "inform7/assertions-module/Chapter 4/Assertions.w";

    private static InferenceSubject? Subj(ParseNode? p) => AssertionsNodeAnnotations.Subject.Get(p);

    private static ParseNode? Eval(ParseNode? p) => AssertionsNodeAnnotations.Evaluation.Get(p);

    private static int ProblemCount(CompilerModule cm) => cm.Foundation.Errors.ProblemCount;

    private static int Pass(CompilerModule cm) => cm.Assertions.GlobalPassState.Pass;

    private static void AssertionProblem(CompilerModule cm, string sigil, int line, string message, string explanation) =>
        UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm), new Sigil(sigil, AFile, line), message, explanation);

    public static void MakeExistential(CompilerModule cm, ParseNode? py)
    {
        if (Pass(cm) == 1)
        {
            switch (Node.GetType(py))
            {
                case Diagrams.WithNt:
                    MakeExistential(cm, py!.Down);
                    break;
                case Diagrams.AndNt:
                    MakeExistential(cm, py!.Down);
                    MakeExistential(cm, py.Down!.Next);
                    break;
                case Diagrams.CommonNounNt:
                    if ((InferenceSubjects.IsAKindOfObject(cm, Subj(py)) != 0) ||
                        (Quiddity.Kinds.Kinds.Eq(cm.Kinds.KObject, KindSubjects.ToKind(cm, Subj(py)))))
                        AssertionsCreator.ConvertInstanceToNounphrase(cm, py, null);
                    else
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            new Sigil("PM_ThereIsVague", AFile, 27),
                            "'there is...' can only be used to create objects",
                            "and not instances of other kinds.'");
                    break;
            }
        }
    }

    public static void MakeAppearance(CompilerModule cm, ParseNode? p)
    {
        var wn = Wordings.FirstWn(Node.GetText(p));
        if (cm.Assertions.GlobalPassState.NearStartOfExtension >= 1)
        {
            // Set the rubric or extra credit for an extension
            var pos = cm.Words.Lexer.FileOfOrigin(wn);
            var E = Extensions.CorrespondingTo(pos);
            if (E is not null)
            {
                cm.Words.Word.Dequote(wn);
                var txt = Str.New();
                cm.Foundation.WriteTo(txt, "%W", Wordings.OneWord(wn));
                switch (cm.Assertions.GlobalPassState.NearStartOfExtension++)
                {
                    case 1: Extensions.SetRubric(E, txt); break;
                    case 2:
                        Extensions.SetExtraCredit(E, txt);
                        cm.Assertions.GlobalPassState.NearStartOfExtension = 0; break;
                }
            }
            return;
        }

        var infs = Anaphora.GetCurrentSubject(cm);
        if (infs is null)
        {
            // Issue a problem for appearance without object
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TextWithoutSubject", AFile, 81),
                "I'm not sure what you're referring to",
                "that is, I can't decide to what room or thing you intend that text to belong. " +
                "Perhaps you could rephrase this more explicitly? ('The description of the Inner " +
                "Sanctum is...')");
            return;
        }

        var spec = Rvalues.FromWording(cm, Wordings.OneWord(wn));
        PropertiesAppearance.Infer(cm, infs, spec);
    }

    public static int WhichAssertionCase(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        if (px is null) InternalErrorException.Raise("make assertion with px NULL", "inform7/assertions-module/Chapter 4/Assertions.w", 165);
        if (py is null) InternalErrorException.Raise("make assertion with py NULL", "inform7/assertions-module/Chapter 4/Assertions.w", 166);
        if ((AllowNodeType(cm, px) == 0) ||
            (AllowNodeType(cm, py) == 0))
        {
            cm.Foundation.Log("$T", px);
            cm.Foundation.Log("$T", py);
            InternalErrorException.Raise("make assertion with improper nodes", "inform7/assertions-module/Chapter 4/Assertions.w", 171);
        }
        int x = -1, y = -1;
        uint wx = Node.GetType(px), wy = Node.GetType(py);
        if (wx == Diagrams.PronounNt) wx = Diagrams.ProperNounNt;
        if (wy == Diagrams.PronounNt) wy = Diagrams.ProperNounNt;
        for (var i = 0; i < AssertionsModule.AssertionMatrixDim; i++)
        {
            if (cm.Assertions.AssertionMatrix[i].RowNodeType == wx) x = i;
            if (cm.Assertions.AssertionMatrix[i].RowNodeType == wy) y = i;
        }
        if ((x < 0) || (y < 0))
        {
            cm.Foundation.Log("$T", px);
            cm.Foundation.Log("$T", py);
            InternalErrorException.Raise("make assertion with node type not in matrix", "inform7/assertions-module/Chapter 4/Assertions.w", 184);
        }
        return cm.Assertions.AssertionMatrix[y].Cases[x];
    }

    public static int AllowNodeType(CompilerModule cm, ParseNode? p)
    {
        VerifyTree.VerifyStructureFrom(cm.Syntax, p);
        if (NodeType.HasFlag(cm.Syntax, Node.GetType(p), NodeType.AssertNflag)) return 1;
        return 0;
    }

    public static void MakeCoupling(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        Streams.Indent(cm.Foundation.DebugLog);
        MakeAssertionRecursiveInner(cm, px, py);
        Streams.Outdent(cm.Foundation.DebugLog);
    }

    public static void MakeAssertionRecursiveInner(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        {
            // Give feature plugins a chance to intervene
            var pc = ProblemCount(cm);
            if (PluginCalls.InterveneInAssertion(cm, px, py) != 0) return;
            if (ProblemCount(cm) > pc) return;
        }
        if (Pass(cm) == 2)
        {
            // Check for wrong uses of moods in assertions
            if ((cm.Knowledge.PrevailingMood == Certainty.InitiallyCe) &&
                ((Node.GetType(px) != Diagrams.ProperNounNt) ||
                    (Node.GetType(py) != Diagrams.ProperNounNt)))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_MisplacedInitially", AFile, 231),
                    "you can only say 'initially' when creating variables using 'is'",
                    "so 'The squirrel population is initially 0' is fine, but not " +
                    "'The acorn is initially carried by Mr Hedges.' - probably you " +
                    "only need to remove the word 'initially'.");
                return;
            }
            if ((cm.Knowledge.PrevailingMood != Certainty.UnknownCe) &&
                (Rvalues.IsCONSTANTConstruction(cm, Eval(px), cm.Kinds.ConProperty) == 0) &&
                (Lvalues.IsActualNONLOCALVARIABLE(cm, Eval(px)) == 0) &&
                (Node.GetType(px) == Diagrams.ProperNounNt))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_VagueAboutSpecific", AFile, 242),
                    "you can only equivocate with 'usually', 'rarely', " +
                    "'always' and the like when talking about kinds of thing",
                    "because when a specific thing is involved you should say " +
                    "definitely one way or another. 'A cave is usually dark' is " +
                    "fine, but not 'the Mystic Wood is usually dark'.");
                return;
            }
            if (((Node.GetType(px) == Diagrams.CommonNounNt)
                && (Eval(px) is not null) && (Annotations.ReadInt(px, CoreModule.MultiplicityAnnot) > 1)
                && (Node.GetType(py) != Diagrams.RelationshipNt)) ||
                ((Node.GetType(py) == Diagrams.CommonNounNt)
                && (Eval(py) is not null) && (Annotations.ReadInt(py, CoreModule.MultiplicityAnnot) > 1)
                && (Node.GetType(px) != Diagrams.RelationshipNt)))
            {
                if (AssertionsNodeAnnotations.ImplicitInCreationOf.Get(cm.Syntax.CurrentSentence) is null)
                {
                    cm.Foundation.Log("px = $T\npy=$T\n", px, py);
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_MultiplyVague", AFile, 258),
                        "multiple objects can only be put into relationships",
                        "by saying something like 'In the Drawing Room are two women.', " +
                        "and all other assertions with multiple objects are disallowed: " +
                        "so 'Three doors are open.' is rejected - I can't tell which three.");
                    return;
                }
            }
        }
        if (cm.Knowledge.PrevailingMood == Certainty.InitiallyCe) cm.Knowledge.PrevailingMood = Certainty.LikelyCe;

        var maCase = WhichAssertionCase(cm, px, py);

        cm.Foundation.LogIf(AssertionsModule.AssertionsDa, "[%W/$N] =%d [%W/$N]\n",
            Node.GetText(px), Node.GetType(px), maCase,
            Node.GetText(py), Node.GetType(py));

        MakeAssertionCase(cm, maCase, px!, py!);
    }

    /// <summary>Upstream's paragraph "Split into one of the 42 cases".</summary>
    private static void MakeAssertionCase(CompilerModule cm, int maCase, ParseNode px, ParseNode py)
    {
        switch (maCase)
        {
            case 1:
                {
                    // Case 1 - Split the right-hand AND subtree
                    var across = py.Down;
                    var np = ProblemCount(cm);
                    while (across is not null)
                    {
                        if (np == ProblemCount(cm)) MakeCoupling(cm, px, across);
                        across = across.Next;
                    }
                }
                return;
            case 2:
                {
                    // Case 2 - A WITH on the left
                    if ((Node.GetType(px.Down) == Diagrams.CommonNounNt) &&
                        (IsAdjlist(cm, px.Down!.Next) != 0) &&
                        (IsAdjlist(cm, py) != 0))
                    {
                        AssertionsImplications.New(cm, px, py);
                    }
                    else if ((Node.GetType(px.Down) == Diagrams.ProperNounNt) &&
                        (Node.GetType(px.Next) == Diagrams.CommonNounNt))
                    {
                        var np = ProblemCount(cm);
                        MakeCoupling(cm, px.Down, py); // "the wall is a container"
                        if (ProblemCount(cm) == np)
                            MakeCoupling(cm, px.Down, px.Down!.Next); // "the wall is open"
                    }
                    else
                    {
                        var np = ProblemCount(cm);
                        MakeCoupling(cm, px.Down, py); // "the wall is a container"
                        if (ProblemCount(cm) == np)
                            MakeCoupling(cm, px.Down!.Next, py); // "the wall is open"
                    }
                }
                return;
            case 3:
                {
                    // Case 3 - A WITH on the right
                    if ((Node.GetType(px) == Diagrams.ProperNounNt) &&
                        (Map.SubjectIsADirection(cm, Subj(px)) != 0) &&
                        (Node.GetType(py.Down) == Diagrams.ProperNounNt))
                    {
                        var np = ProblemCount(cm);
                        MakeCoupling(cm, px, py.Down); // "north is the Hall"
                        if (ProblemCount(cm) == np)
                            MakeCoupling(cm, py.Down, py.Down!.Next); // "the Hall is with..."
                    }
                    else
                    {
                        var np = ProblemCount(cm);
                        MakeCoupling(cm, px, py.Down); // "the wall is a container"
                        if (ProblemCount(cm) == np)
                            MakeCoupling(cm, px, py.Down!.Next); // "the wall is open"
                    }
                }
                return;
            case 4:
                AssertionProblem(cm, "PM_WithIsWith", 406,
                    "you can't say that one general description is another ",
                    "for instance by writing 'A container with carrying capacity 10 is a " +
                    "container with description \"Handy.\"'.");
                return;
            case 5:
                {
                    // Case 5 - Split the left-hand AND subtree
                    var across = px.Down;
                    var np = ProblemCount(cm);
                    while (across is not null)
                    {
                        if (np == ProblemCount(cm)) MakeCoupling(cm, across, py);
                        across = across.Next;
                    }
                }
                return;
            case 6:
                AssertionProblem(cm, "PM_XofYisZofW", 425,
                    "this seems to say two different properties are not simply equal " +
                    "but somehow the same thing",
                    "like saying that 'the printed name of the millpond is the " +
                    "printed name of the village pond'. This puts me in a quandary: " +
                    "which should be changed to match the other, and what if I am " +
                    "unable to work out the value of either one?");
                return;
            case 7:
                AssertionProblem(cm, "PM_BadXofY", 436,
                    "this is the wrong way around if you want to specify a property",
                    "like saying that '10 is the score of the platinum pyramid', " +
                    "which is poor style. (Though sweet are the uses of adversity.)");
                return;
            case 8:
                Case8(cm, px, py);
                return;
            case 9:
                InternalErrorException.Raise("Forbidden case 9 in make assertion has occurred.", "inform7/assertions-module/Chapter 4/Assertions.w", 568);
                return;
            case 10:
                if (Node.GetType(px) == Diagrams.KindNt)
                    AssertionProblem(cm, "PM_TooVagueForVariables", 861,
                        "this is too vague a description of the owner of the property",
                        "so that I don't know where to put this. Something like 'A person " +
                        "has a number called age' is fine, but 'A kind has a number called " +
                        "age' is not. Which kind?");
                else
                {
                    IssueHasNoVariables(cm);
                    return;
                }
                return;
            case 11:
                if (Node.GetType(py) == Diagrams.CommonNounNt)
                {
                    Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(py));
                    CoreProblems.QuoteKindOf(cm, 3, Eval(py));
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_PropertyObj2", AFile, 593));
                    Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                        "In %1 you give a value of a property as '%2', but it " +
                        "seems to be a general description of a value (%3) rather than " +
                        "nailing down exactly what the value should be.");
                    Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                    return;
                }
                if (PluginCalls.UnusualPropertyValue(cm, py) != 0)
                {
                    MakeCoupling(cm, px, py);
                    return;
                }
                AssertionProblem(cm, "PM_PeculiarProperty", 605,
                    "that is a very peculiar property value",
                    "and ought to be something more definite and explicit.");
                return;
            case 12:
                AssertionProblem(cm, "PM_KindOfIs", 612,
                    "that seems to say that a new kind is the same as something else",
                    "like saying 'A kind of container is a canister': which ought to be put the " +
                    "other way round, 'A canister is a kind of container'.");
                return;
            case 13:
                {
                    if (Pass(cm) == 1) return;
                    var pred = AssertionsNodeAnnotations.Predicate.Get(py);
                    if (AdjectiveAmbiguity.HasEnumerativeMeaning(cm, AdjectivalPredicates.ToAdjective(cm, pred)) is not null)
                    {
                        var prn = ValueProperties.Obtain(cm, Node.GetText(px.Down!.Next));
                        if (Node.GetType(px.Down) == Diagrams.WithNt)
                        {
                            AssertionProblem(cm, "PM_EOOwnerMutable", 625,
                                "either/or properties have to be given to clearly identifiable " +
                                "owners",
                                "rather than to a collection of owners which might vary during " +
                                "play. (It is possible to get around this using 'implications', " +
                                "but it's better to avoid the need.)");
                        }
                        else
                        {
                            Refiner.TurnPlayerToYourself(cm, px.Down);
                            AssertionsPropertyKnowledge.AssertPropertyValueFromPropertySubtreeInfs(cm, prn,
                                Subj(px.Down), py);
                        }
                    }
                    else
                    {
                        AssertionProblem(cm, "PM_NonAdjectivalProperty", 637,
                            "that property can't be used adjectivally as a value",
                            "since it is an adjective applying to a thing but is " +
                            "not a name from a range of possibilities.");
                    }
                }
                return;
            case 14:
                MakeCoupling(cm, px, py.Down);
                MakeCoupling(cm, py.Down, py.Down!.Next);
                return;
            case 15:
                MakeCoupling(cm, px.Down, py);
                MakeCoupling(cm, px.Down, px.Down!.Next);
                return;
            case 16:
                AssertionProblem(cm, "PM_BadEvery", 661,
                    "'every' (or 'always') can't be used in that way",
                    "and should be reserved for sentences like 'A coin is in every room'.");
                return;
            case 17:
                AssertionProblem(cm, "PM_BadEvery2", 671,
                    "'every' can't be used in that way",
                    "and should be reserved for sentences like 'A coin is in every room'.");
                return;
            case 18:
                if (Pass(cm) == 1) return;
                if ((Node.GetType(px) == Diagrams.ProperNounNt) &&
                    (Rvalues.IsCONSTANTConstruction(cm, Eval(px), cm.Kinds.ConRulebook) != 0))
                {
                    FocusAndOutcome.ParseProperties(cm, Rvalues.ToRulebook(cm, Eval(px)),
                        Wordings.New(Node.LeftEdgeOf(py), Node.RightEdgeOf(py)));
                    return;
                }
                if (Node.GetType(px) == Diagrams.PropertyListNt) AssertionsPropertyKnowledge.AssertPropertyList(cm, py, px);
                else AssertionsPropertyKnowledge.AssertPropertyList(cm, px, py);
                return;
            case 19:
                if (Subj(py) is not null)
                    AssertionProblem(cm, "PM_ActionEquated", 706,
                        "an action can't be the same as a thing",
                        "so my guess is that this is an attempt to categorise an action which went " +
                        "wrong because there was already something of that name in existence. For " +
                        "instance, 'Taking something is theft' would fail if 'theft' was already a " +
                        "value. (But it can also happen with a sentence which tries to set several " +
                        "actions at once to a named kind of action, like 'Taking and dropping are " +
                        "manipulation.' - only one can be named at a time.)");
                else
                    AssertionProblem(cm, "PM_ActionEquated2", 715,
                        "that means something else already",
                        "so it will only confuse things if we use it for a kind of action.");
                return;
            case 20:
                if (Refiner.TurnPlayerToYourself(cm, px) != 0) { MakeCoupling(cm, px, py); return; }
                if (Refiner.TurnPlayerToYourself(cm, py) != 0) { MakeCoupling(cm, px, py); return; }
                AssertionProblem(cm, "PM_IntangibleRelated", 727,
                    "this seems to give a worldly relationship to something intangible",
                    "like saying that 'in the box is a text'. Perhaps it came " +
                    "to this because you gave something physical a name which was " +
                    "accidentally something meaningful to me in another context? " +
                    "If so, you may be able to get around it by rewording ('In the " +
                    "box is a medieval text') or in extremis by using 'called' " +
                    "('In the box is a thing called text').");
                return;
            case 21:
                AssertionProblem(cm, "PM_XofYRelated", 741,
                    "this seems to say that a property of something is not simply equal " +
                    "to what happens at the moment to satisfy some relationship, but " +
                    "conceptually the same as that relationship",
                    "like saying 'the position of the weathervane is east of the " +
                    "church'. It would be fine to say 'the position of the weathervane " +
                    "is east' or 'the position of the weathervane is the meadow', " +
                    "because 'east' and 'meadow' are definite things.");
                return;
            case 22:
                Refiner.NominaliseAdjective(cm, px);
                if (Node.GetType(px) == Diagrams.ProperNounNt)
                {
                    MakeCoupling(cm, px, py);
                    return;
                }
                if (Pass(cm) == 2) AssertionsImplications.New(cm, px, py);
                return;
            case 23:
                AssertionProblem(cm, "PM_DescriptionIsOther", 773,
                    "this seems to say that a general description is something else",
                    "like saying that 'a door is 20'.");
                return;
            case 24:
                AssertionProblem(cm, "PM_ActionAdjective", 782,
                    "that is already the name of a property",
                    "so it will only confuse things if we use it for a kind of action.");
                return;
            case 25:
                Case25(cm, px, py);
                return;
            case 26:
                Case26(cm, px, py);
                return;
            case 27:
                {
                    if (Pass(cm) == 1) return;
                    var apx = AssertionsNodeAnnotations.ActionMeaning.Get(px);
                    var apy = AssertionsNodeAnnotations.ActionMeaning.Get(py);
                    if ((apy is not null) && (ActionPatterns.IsNamed(cm, apy) == 0))
                    {
                        cm.Foundation.Log("Actions: $A and $A\n", apx, apy);
                        AssertionProblem(cm, "PM_ActionsEquated", 1003,
                            "two actions are rather oddly equated here",
                            "which would only make sense if the second were a named pattern of actions " +
                            "like (say) 'unseemly behaviour'.");
                    }
                    else NamedActionPatterns.Characterise(cm, apx, Node.GetText(py));
                }
                return;
            case 28:
                if ((MapRelations.GetMappingRelationship(cm, px) is not null) &&
                    (MapRelations.GetMappingRelationship(cm, py) is not null))
                {
                    Map.EnterOneWayMode(cm);
                    MakeCoupling(cm, px, py.Down);
                    MakeCoupling(cm, px.Down, py);
                    Map.ExitOneWayMode(cm);
                    return;
                }

                AssertionProblem(cm, "PM_RelationsEquated", 1031,
                    "this says that two different relations are the same",
                    "like saying that 'in the box is on the table'. (Sometimes this " +
                    "happens if I misinterpret names of places like 'In Prison' or " +
                    "'East of Fissure'.)");
                return;
            case 29:
                if (Annotations.ReadInt(cm.Syntax.CurrentSentence!.Down, cm.Linguistics.Annot.SentenceIsExistentialAnnot) != 0)
                {
                    AssertionsCreator.ConvertInstanceToNounphrase(cm, px, null);
                    Annotations.WriteInt(cm.Syntax.CurrentSentence.Down, cm.Linguistics.Annot.SentenceIsExistentialAnnot, 0);
                }
                Refiner.TurnPlayerToYourself(cm, px);
                if ((Node.GetType(px) == Diagrams.ProperNounNt) &&
                    (Lvalues.GetNonlocalVariableIfAny(cm, Eval(px)) is not null))
                {
                    if (Refiner.NominaliseAdjective(cm, py) != 0)
                    {
                        MakeCoupling(cm, px, py);
                        return;
                    }
                }
                if (Pass(cm) == 2) AssertionsPropertyKnowledge.AssertPropertyList(cm, px, py);
                return;
            case 30:
                if (Subj(py) is not null)
                    AssertionProblem(cm, "PM_AdjectiveIsObject", 1063,
                        "that seems to say that an adjective is a noun",
                        "like saying 'Open are the doubled doors': which I'm picky about, preferring " +
                        "it written the other way about ('The doubled doors are open'). Less poetic, " +
                        "but clearer style.");
                else
                    AssertionProblem(cm, "PM_AdjectiveIsValue", 1069,
                        "that suggests that an adjective has some sort of value",
                        "like saying 'Open is a number' or 'Scenery is 5': but of course an adjective " +
                        "represents something which is either true or false.");
                return;
            case 31:
                if (HandlePossessive(cm, px, py)) return;
                if (Pass(cm) == 1) AssertionsAssemblies.MakeGeneralisation(cm, px, py);
                return;
            case 32:
                if ((Subj(px) is not null) && (KindSubjects.ToKind(cm, Subj(px)) is not null))
                {
                    Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteSource(cm.Problems, 2, py);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_KindIsAction", AFile, 1095));
                    Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                        "You wrote %1: unfortunately %2 is already the name of an action, " +
                        "and it would only confuse things if we used it for a value as well.");
                    Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                }
                else
                {
                    var v = cm.Syntax.CurrentSentence!.Down;
                    if ((Node.Is(v, Diagrams.VerbNt)) &&
                        (Annotations.ReadInt(v, cm.Linguistics.Annot.VerbalCertaintyAnnot) == Certainty.InitiallyCe))
                        AssertionProblem(cm, "PM_ObjectIsAction2", 1104,
                            "you need to add 'the action of' after 'initially'",
                            "in order to clarify that you mean this sentence to set a variable " +
                            "to an action (if in fact that's what you mean to do!).");
                    else
                        AssertionProblem(cm, "PM_ObjectIsAction", 1109,
                            "that is putting the definition back to front",
                            "since I need these categorisations of actions to take the form 'Kissing a " +
                            "woman is love', not 'Love is kissing a woman'. (This is really because it " +
                            "is better style: love might be many other things too, and we don't want to " +
                            "imply that the present definition is all-inclusive.)");
                }
                return;
            case 33:
                AssertionProblem(cm, "PM_EveryEquated", 1120,
                    "I can't do that", "Dave.");
                return;
            case 34:
                Case34(cm, px, py);
                return;
            case 35:
                if ((px.Down is not null) && (Node.GetType(px.Down) == (uint)CoreModule.EveryNt))
                {
                    if (Pass(cm) == 1) AssertionsAssemblies.MakeGeneralisation(cm, px, py);
                }
                else
                {
                    AssertionsCreator.ConvertInstanceToNounphrase(cm, py,
                        (BinaryPredicate?)cm.Linguistics.Annot.Relationship.Get(px));
                    MakeCoupling(cm, px, py);
                }
                return;
            case 36:
                if (Refiner.TurnPlayerToYourself(cm, px) != 0)
                {
                    MakeCoupling(cm, px, py); return;
                }
                if (HandlePossessive(cm, px, py)) return;
                InstantiateRelatedCommonNouns(cm, py);
                if (Pass(cm) == 2) AssertionsRelational.AssertSubtreeInRelationship(cm, px, py);
                return;
            case 37:
                if (Refiner.TurnPlayerToYourself(cm, py) != 0) { MakeCoupling(cm, px, py); return; }
                InstantiateRelatedCommonNouns(cm, px);
                if (Pass(cm) == 2) AssertionsRelational.AssertSubtreeInRelationship(cm, py, px);
                return;
            case 38:
                Case38(cm, px, py);
                return;
            case 39:
                Case39(cm, px, py);
                return;
            case 40:
                {
                    var spec = Eval(py);
                    // Allow the case of a description of an instance which is the instance itself
                    if (Rvalues.ToInstance(cm, spec) is not null)
                    {
                        var cKind = Instances.ToKind(cm, Rvalues.ToInstance(cm, spec));
                        var vKind = Specifications.ToKind(cm, Eval(px));
                        if ((vKind is null) || (Quiddity.Kinds.Kinds.Eq(cKind, vKind))) return;
                    }
                    if (KindsBehaviour.IsObject(cm.Kinds, Specifications.ToKind(cm, Eval(py))))
                        IssueValueEquationProblem(cm, py, px);
                    else AssertionProblem(cm, "PM_CommonIsProper", 1527,
                        "this seems to say that a general description is something else",
                        "like saying that 'a door is 20'.");
                }
                return;
            case 41:
                Case41(cm, px, py);
                return;
            case 42:
                if ((Refiner.NominaliseAdjective(cm, px) != 0) ||
                    (Refiner.NominaliseAdjective(cm, py.Down) != 0))
                {
                    MakeCoupling(cm, px, py);
                    return;
                }

                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("BelievedImpossible", AFile, 1876),
                    "that seems to relate an adjective to something",
                    "which must be wrong. (This can sometimes happen if the same word can " +
                    "be used both as an adjective and a noun, and I misunderstand.)");
                return;
            default:
                cm.Foundation.Log("Unimplemented assertion case %d\n", maCase);
                InternalErrorException.Raise("No implementation for make assertion case", "inform7/assertions-module/Chapter 4/Assertions.w", 317);
                break;
        }
    }

    /// <summary>Upstream's paragraph "Issue the PM_HasNoVariables problem".</summary>
    private static void IssueHasNoVariables(CompilerModule cm) =>
        AssertionProblem(cm, "PM_HasNoVariables", 868,
            "only an object, kind, rulebook, action or activity can be allowed to have " +
            "properties or variables",
            "so for instance 'A door has a colour' is fine but not 'A number has a length'.");

    /// <summary>Upstream's paragraph "Handle 'X has Y' as a possessive relation".</summary>
    private static bool HandlePossessive(CompilerModule cm, ParseNode px, ParseNode py)
    {
        if (Diagrams.IsPossessiveRelationship(cm.Linguistics, py))
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, Node.GetText(py.Down)) != 0)
            {
                Node.SetType(py, (uint)CoreModule.AllowedNt);
                Node.SetType(py.Down!, Diagrams.UnparsedNounNt);
                MakeCoupling(cm, px, py);
                return true;
            }
            MakeCoupling(cm, px, py.Down);
            return true;
        }
        return false;
    }

    /// <summary>Upstream's paragraph "Case 8 - Kind of something".</summary>
    private static void Case8(CompilerModule cm, ParseNode px, ParseNode py)
    {
        if (Pass(cm) == 2) return;
        if ((py.Down is not null) && (Node.GetType(py.Down) == Diagrams.KindNt))
        {
            AssertionProblem(cm, "PM_KindOfKindDisallowed", 543,
                "you aren't allowed to make new kinds of kinds",
                "only kinds of things which already exist. So 'A fox is a kind of animal' " +
                "is fine, but 'A tricky kind is a kind of kind' isn't allowed.");
            return;
        }
        if ((py.Down is not null) && (Node.GetType(py.Down) == (uint)CoreModule.EveryNt))
        {
            AssertionProblem(cm, "PM_KindOfEveryDisallowed", 550,
                "you aren't allowed to make a kind of everything",
                "or of everything matching a description. 'A badger is a kind of animal' " +
                "is fine, but 'A gene is a kind of every animal' isn't allowed. (Probably " +
                "you just need to get rid of the word 'every'.)");
            return;
        }
        if (cm.Knowledge.PrevailingMood != Certainty.UnknownCe)
        {
            AssertionProblem(cm, "PM_KindUncertainDisallowed", 558,
                "you aren't allowed to make a kind in a way expressing certainty or doubt",
                "so 'A badger is a kind of animal' is fine, but 'A fungus is usually a " +
                "kind of every animal' isn't allowed, and nor is 'A fern is never a kind " +
                "of animal'. When you tell me about kinds, you have to tell me certainly.");
            return;
        }

        var inst = Subj(px);
        var kindOfWhat = Subj(py);
        if (kindOfWhat is null) InternalErrorException.Raise("KIND node without subject", "inform7/assertions-module/Chapter 4/Assertions.w", 463);

        if ((InferenceSubjects.IsAnObject(cm, inst) != 0) ||
            (InferenceSubjects.IsAKindOfObject(cm, inst) != 0))
        {
            if ((KindSubjects.ToKind(cm, inst) is null) &&
                (InferenceSubjects.WhereCreated(cm, inst) != cm.Syntax.CurrentSentence))
            {
                // Issue a problem message for an instance being made into a kind
                CoreProblems.QuoteSubject(cm, 1, inst);
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 2, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 3, InferenceSubjects.WhereCreated(cm, inst));
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_InstanceNowKind", AFile, 490));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "You wrote '%2', but that seems to say that some " +
                    "room or thing already created ('%1', created by '%3') is now to " +
                    "become a kind. To prevent a variety of possible misunderstandings, " +
                    "this is not allowed: when a kind is created, the name given has " +
                    "to be a name not so far used. (Sometimes this happens due to " +
                    "confusion between names. For instance, if a room called 'Marble " +
                    "archway' exists, then Inform reads 'An archway is a kind of thing', " +
                    "Inform will read 'archway' as a reference to the existing room, " +
                    "not as a new name. To solve this, put the sentences the other way " +
                    "round.)");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                return;
            }

            PcalcProp? subjectTo = null;
            if (py.Down is not null)
            {
                if (Node.GetType(py.Down) == Diagrams.WithNt)
                    subjectTo = AssertionsNodeAnnotations.CreationProposition.Get(py.Down);
                else
                    subjectTo = Specifications.ToProposition(cm, Eval(py.Down));
            }

            PropositionsAbstract.AssertKindOfSubject(cm, inst, kindOfWhat, subjectTo);
            return;
        }

        // Issue a problem message for a property being made into a kind
        if (Node.GetType(px) == Diagrams.ProperNounNt)
        {
            var prn = Rvalues.ToProperty(cm, Eval(px));
            if (prn is not null)
            {
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteProperty(cm, 2, prn);
                Quiddity.Problems.Problems.QuoteWordingAsSource(cm.Problems, 3, prn.Name);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_KindAsProperty", AFile, 513));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "You wrote '%1', but that seems to say that a property " +
                    "(%3) has to be a kind as well. It is sometimes okay for a " +
                    "property to have the same name as a kind, but only when that " +
                    "kind is what it stores, and there shouldn't be a sentence " +
                    "like this one to declare the kind - it will be made when the " +
                    "property is made, and doesn't need to be made again.");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                return;
            }
        }
        // Issue a problem message for a value being made into a kind
        if (Node.GetType(px) == Diagrams.ProperNounNt)
        {
            var val = Eval(px);
            if (Node.Is(val, (uint)CoreModule.ConstantNt))
            {
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteKindOf(cm, 2, val);
                Quiddity.Problems.Problems.QuoteWordingAsSource(cm.Problems, 3, Node.GetText(px));
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_KindAsActualValue", AFile, 533));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "You wrote '%1', but that seems to say that a value already " +
                    "in existence (%3) has to be a kind as well. (It's %2.)");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                return;
            }
        }
    }

    /// <summary>Upstream's paragraph "Case 25 - Allowing a property or variable to something".</summary>
    private static void Case25(CompilerModule cm, ParseNode px, ParseNode py)
    {
        if (Refiner.TurnPlayerToYourself(cm, px) != 0)
        {
            MakeCoupling(cm, px, py); return;
        }
        var spec = Eval(px);
        if ((Subj(px) is null) &&
            (Rvalues.IsCONSTANTConstruction(cm, spec, cm.Kinds.ConProperty) != 0))
        {
            var prn = AssertionsNodeAnnotations.ConstantProperty.Get(spec);
            if ((prn is not null) && (ValueProperties.CoincidesWithKind(cm, prn) != 0))
            {
                var K = ValueProperties.Kind(cm, prn);
                Node.SetTypeAndClearAnnotations(px, Diagrams.CommonNounNt);
                AssertionsNodeAnnotations.Subject.Set(px, KindSubjects.FromKind(cm, K));
                AssertionsNodeAnnotations.Evaluation.Set(px, Specifications.FromKind(cm, K));
            }
        }

        if (Subj(px) is null)
        {
            var K = Specifications.ToKind(cm, spec);
            if (Node.Is(spec, (uint)CoreModule.ConstantNt))
            {
                if (PluginCalls.OfferedProperty(cm, K, spec, py.Down) != 0) return;
                if (Quiddity.Kinds.Kinds.GetConstruct(K) == cm.Kinds.ConActivity)
                {
                    // Assert that this activity has a variable
                    var av = Rvalues.ToActivity(cm, spec);
                    if (av is null) InternalErrorException.Raise("failed to extract activity structure", "inform7/assertions-module/Chapter 4/Assertions.w", 823);
                    if (Pass(cm) == 2)
                    {
                        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.ActivityNameFormal, Node.GetText(px)) != 0)
                            Activities.AddVariable(cm, av, py.Down);
                        else
                            AssertionProblem(cm, "PM_BadActivityRef", 828,
                                "an activity has to be formally referred to in a way making clear that " +
                                "it is indeed a rulebook when we give it named values",
                                "to reduce the risk of ambiguity. So 'The printing the banner text " +
                                "activity has a number called the accumulated vanity' is fine, but " +
                                "'Printing the banner text has a number called...' is not. (I'm " +
                                "insisting on the presence of the word 'activity' because the " +
                                "syntax is so close to that for giving properties to objects, and " +
                                "it's important to avoid mistakes here.)");
                    }
                    return;
                }
                if (Quiddity.Kinds.Kinds.GetConstruct(K) == cm.Kinds.ConRulebook)
                {
                    // Assert that this rulebook has a variable
                    var rb = Rvalues.ToRulebook(cm, spec);
                    if (rb is null) InternalErrorException.Raise("failed to extract rulebook structure", "inform7/assertions-module/Chapter 4/Assertions.w", 844);
                    if (Pass(cm) == 2)
                    {
                        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.RulebookNameFormal, Node.GetText(px)) != 0)
                            Rulebooks.AddVariable(cm, rb, py.Down);
                        else
                            AssertionProblem(cm, "PM_BadRulebookRef", 849,
                                "a rulebook has to be formally referred to in a way making clear that " +
                                "it is indeed a rulebook when we give it named values",
                                "to reduce the risk of ambiguity. So 'The every turn rulebook has a " +
                                "number called the accumulated bonus' is fine, but 'Every turn has a " +
                                "number called...' is not. (I'm insisting on the presence of the word " +
                                "'rulebook' because the syntax is so close to that for giving " +
                                "properties to objects, and it's important to avoid mistakes here.)");
                    }
                    return;
                }
            }
            IssueHasNoVariables(cm);
            return;
        }
        if (Pass(cm) == 1) NewPropertyAssertions.RecursivelyDeclare(cm, px, py.Down);
    }

    /// <summary>Upstream's paragraph "Case 26 - Setting a property".</summary>
    private static void Case26(CompilerModule cm, ParseNode px, ParseNode py)
    {
        if (Pass(cm) == 1) return;
        Refiner.TurnPlayerToYourself(cm, px.Down);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NegatedClause, Node.GetText(py)) != 0)
        {
            StandardProblems.NegativeSentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_NonValue", AFile, 889)); return;
        }

        var owner = Eval(px.Down);
        var prn = ValueProperties.Obtain(cm, Node.GetText(px.Down!.Next));
        if (prn == cm.Knowledge.PSpecification)
        {
            // Act on the special case of the specification property
            var W = Node.GetText(py);
            {
                // Check that the value is literal text, and dequote it
                if ((cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteral, W) != 0) &&
                    (Rvalues.IsCONSTANTOfKind(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP, cm.Kinds.KText) != 0))
                {
                    cm.Words.Word.Dequote(Wordings.FirstWn(W));
                }
                else
                {
                    AssertionProblem(cm, "PM_SpecNotText", 952,
                        "this tries to set a specification to something other than literal quoted text",
                        "which will not work. 'Specification' is a special property used only to " +
                        "annotate the Index, and specifically the Kinds index, so it makes no sense to " +
                        "set this property to anything other than text.");
                    return;
                }
            }
            if (Specifications.IsKindLike(cm, owner) != 0)
            {
                var K = Specifications.ToKind(cm, owner);
                if (!KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                {
                    var st = Str.New();
                    cm.Foundation.WriteTo(st, "%+W", Wordings.OneWord(Wordings.FirstWn(W)));
                    KindsBehaviour.SetSpecificationText(K, st);
                    return;
                }
            }
            else if (PluginCalls.OfferedSpecification(cm, owner, W) != 0)
            {
                return;
            }
            else if (Node.GetType(px.Down) != Diagrams.CommonNounNt)
            {
                cm.Foundation.Log("$T\n", cm.Syntax.CurrentSentence);
                AssertionProblem(cm, "PM_Unspecifiable", 940,
                    "this tries to set specification text for a particular value",
                    "rather than a kind of value. 'Specification' is a special property used " +
                    "only to annotate the Index, and it makes no sense to set this property for " +
                    "anything other than a kind of value, a kind of object or an action.");
                return;
            }
        }
        Refiner.NominaliseAdjective(cm, px.Down);

        if ((Node.GetType(px.Down) == Diagrams.ProperNounNt) ||
            (Node.GetType(px.Down) == Diagrams.CommonNounNt))
        {
            var ownerInfs = Subj(px.Down);
            if (ownerInfs is null)
            {
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, Node.GetText(px.Down)) != 0)
                    ownerInfs = KindSubjects.FromKind(cm, (Kind?)cm.Words.Nonterminals.MostRecentResultP);
            }
            if ((Specifications.IsDescription(cm, owner) != 0) &&
                (Specifications.IsKindLike(cm, owner) == 0))
                AssertionProblem(cm, "PM_OverspecifiedSpec", 961,
                    "this tries to set a property for something more complicated than a single thing " +
                    "named without qualifications",
                    "and that isn't allowed. For instance, 'The description of the Great Portal is " +
                    "\"It's open.\"' is fine, but 'The description of the Great Portal in the Palace " +
                    "is \"It's open.\"' is not allowed, because it tries to qualify 'Great Portal' " +
                    "with the extra clause 'in the Palace'. (If you need to make a description which " +
                    "changes based on where something is, or where it is seen from, try using text " +
                    "substitutions.)");
            else if (ownerInfs is not null)
                AssertionsPropertyKnowledge.AssertPropertyValueFromPropertySubtreeInfs(cm, prn, ownerInfs, py);
            else
                AssertionProblem(cm, "PM_BadInferenceSubject", 972,
                    "this tries to set a property for a value which can't have properties",
                    "and that isn't allowed. For instance, 'The description of the Great Portal is " +
                    "\"It's open.\"' would be fine, if Great Portal were a room, but 'The description " +
                    "of 6 is \"Sixish.\"' would not, because the number 6 isn't allowed to have " +
                    "properties.");
            return;
        }

        AssertionProblem(cm, "PM_GeneralitySpec", 980,
            "this tries to set a property for a complicated generality of items all at once",
            "which can lead to ambiguities. For instance, 'The description of an open door " +
            "is \"It's open.\"' is not allowed: if we followed Inform's normal conventions " +
            "strictly, that would be an instruction to create a new, nameless, open door and " +
            "give it the description. But this is very unlikely to be what the writer " +
            "intended, given the presence of the adjective to make it seem as if a particular " +
            "door is meant. So in fact we reject such sentences unless they refer only to a " +
            "kind, without adjectives: 'The description of a door is \"It's a door.\"' is " +
            "fine. (If the idea is actually to make the description change in play, we could " +
            "write a rule like 'Instead of examining an open door, say \"It's open.\"'; or " +
            "we could set the description of every door to \"[if open]It's open.[otherwise]It's " +
            "closed.\".)");
    }

    /// <summary>Upstream's paragraph "Case 34 - Description in a relationship".</summary>
    private static void Case34(CompilerModule cm, ParseNode px, ParseNode py)
    {
        if (HandlePossessive(cm, px, py)) return;
        // Handle a generalisation with "every" on the right
        if ((py.Down is not null) && (Node.GetType(py.Down) == (uint)CoreModule.EveryNt))
        {
            if (Pass(cm) == 1) AssertionsAssemblies.MakeGeneralisation(cm, py, px);
            return;
        }
        // Handle a multiple instance, as in "two doors are in the Hall"
        if (Annotations.ReadInt(px, CoreModule.MultiplicityAnnot) >= 1)
        {
            AssertionsCreator.ConvertInstanceToNounphrase(cm, px, null);
            MakeCoupling(cm, py, px);
            return;
        }
        {
            // Handle relationships which set properties or relate values
            var bp = (BinaryPredicate?)cm.Linguistics.Annot.Relationship.Get(py);
            if ((bp is not null) && ((SettingPropertyRelations.BpSetsAProperty(cm, bp) != 0) ||
                (ExplicitRelations.RelatesValuesNotObjects(cm, bp) != 0)))
            {
                if (Pass(cm) == 2) AssertionsRelational.AssertSubtreeInRelationship(cm, px, py);
                return;
            }
        }
        // Handle an existential sentence
        if (Annotations.ReadInt(cm.Syntax.CurrentSentence!.Down, cm.Linguistics.Annot.SentenceIsExistentialAnnot) != 0)
        {
            AssertionsCreator.ConvertInstanceToNounphrase(cm, px, null);
            MakeCoupling(cm, py, px);
            return;
        }

        if (cm.Knowledge.PrevailingMood == Certainty.CertainCe)
        {
            AssertionsNodeAnnotations.Subject.Set(px,
                KindSubjects.FromKind(cm,
                    Specifications.ToKind(cm,
                        Eval(px))));
            Node.SetType(px, (uint)CoreModule.EveryNt);
            MakeCoupling(cm, px, py);
            return;
        }

        if (KindsBehaviour.IsObject(cm.Kinds, Specifications.ToKind(cm, Eval(px))))
            AssertionProblem(cm, "PM_KindRelated", 1147,
                "something described only by its kind should not be given a " +
                "specific place or role in the world",
                "to avoid ambiguity. For instance, suppose 'car' is a kind. Then " +
                "we are not allowed to say 'a car is in the garage': there's too " +
                "much risk of confusion between whether an individual (but " +
                "nameless) car is referred to, or whether cars are generically to " +
                "be found there. Sentences of this form are therefore prohibited, " +
                "though more specific ones like 'a car called Genevieve is in the " +
                "garage' are fine, as is the reverse, 'In the garage is a car.'");
        else
            AssertionProblem(cm, "PM_KOVRelated", 1158,
                "this seems to give a worldly relationship to something intangible",
                "possibly due to an accidental clash of names between a kind of " +
                "value and something in the real world. " +
                "I sometimes read sentences like 'There is a number on the " +
                "door' or 'A text is in the prayer-box' literally - thinking " +
                "you mean a whole number or a piece of double-quoted text, and " +
                "not realising you intended to make a brass number-plate or " +
                "an old book. If that's the trouble, you can use 'called': " +
                "for instance, 'In the prayer-box is a thing called the text.'");
    }

    private const string NameDescriptionClashNote =
        "Sometimes this happens because I've read too much into a name - for instance, " +
        "'A dark room is a room' makes me read 'dark room' as 'dark' (an adjective I know) " +
        "plus 'room', but maybe the writer actually meant a photographer's workshop. " +
        "If you need to call something by a name which confuses me, one way is to use " +
        "'called': for instance, 'West is a room called the dark room.' Another way is " +
        "to call it something else here, and set the 'printed name' property to what you " +
        "want the player to see - for instance, 'The photo lab is a room. The printed name " +
        "of the photo lab is \"dark room\".'";

    /// <summary>Upstream's paragraph "Case 38 - Description is description".</summary>
    private static void Case38(CompilerModule cm, ParseNode px, ParseNode py)
    {
        if ((Specifications.IsNewVariableLike(cm, Eval(px)) != 0) &&
            (Specifications.IsNewVariableLike(cm, Eval(py)) != 0))
        {
            // Issue a problem for equating two variable descriptions
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(px));
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 3, Node.GetText(py));
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_VariablesEquated", AFile, 1321));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "The sentence %1 seems to tell me that '%2', which describes " +
                "a kind of variable, is the same as '%3', another description " +
                "of a kind of variable - but that doesn't make sense to me. " +
                "(Perhaps you intended one of these to be a specific variable, " +
                "but chose a wording which looked accidentally like a " +
                "general description?)");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            return;
        }
        if (Specifications.IsNewVariableLike(cm, Eval(py)) != 0)
        {
            // Issue a problem for a name clashing with a kind of variable
            AssertionProblem(cm, "PM_VarKOVClash", 1335,
                "the name supplied for this new variable is a piece of text " +
                "which is not available because it has a rival meaning already",
                "as a result of definitions made elsewhere. (Sometimes these " +
                "are indirect: for instance, defining a column in a table " +
                "called 'question' can make a name like 'container in question' " +
                "suddenly ambiguous and thus unsuitable to be a variable " +
                "name.) If you're getting this Problem message in the Standard " +
                "Rules or some other extension you need to use, then your " +
                "only option is to hunt through your own source text to see " +
                "what you have defined which might cause this clash.");
            return;
        }
        var leftObject = Subj(px);
        var rightKind = Subj(py);
        Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
        CoreProblems.QuoteSubject(cm, 2, leftObject);
        CoreProblems.QuoteSubject(cm, 3, rightKind);
        if (leftObject == rightKind)
        {
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_SameKindEquated", AFile, 1294));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "The sentence %1 seems to be telling me that two descriptions, " +
                "both forms of %2, are the same. That's a little puzzling - " +
                "like saying that 'An open container is a container.' %P" +
                NameDescriptionClashNote);
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
        }
        else
        {
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_DescriptionsEquated", AFile, 1302));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "The sentence %1 seems to be telling me that two descriptions, " +
                "one a form of %2 and the other of %3, are the same. That's a " +
                "little puzzling - like saying that 'An open door is a container.' %P" +
                NameDescriptionClashNote);
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
        }
    }

    /// <summary>Upstream's paragraph "Case 39 - Proper noun is description".</summary>
    private static void Case39(CompilerModule cm, ParseNode px, ParseNode py)
    {
        if ((InferenceSubjects.IsAnObject(cm, Subj(px)) != 0) ||
            (InferenceSubjects.IsAKindOfObject(cm, Subj(px)) != 0))
        {
            if ((Subj(py) != KindSubjects.FromKind(cm, cm.Kinds.KObject)) &&
                (InferenceSubjects.IsAKindOfObject(cm, Subj(py)) == 0))
                IssueValueEquationProblem(cm, px, py);
            else
            {
                // Assert that X is Y, where X is an object and Y a description
                var leftObject = Subj(px);
                var prop = AssertionsNodeAnnotations.CreationProposition.Get(py);
                if (prop is not null)
                {
                    if ((Binding.NumberFree(cm.Calculus, prop) == 0) && (leftObject is not null))
                    {
                        cm.Foundation.Log("Proposition is: $D\n", prop);
                        CoreStandardProblems.SubjectProblemAtSentence(cm,
                            new Sigil("PM_SubjectNotFree", AFile, 1503),
                            leftObject,
                            "seems to be set equal to something in a complicated relationship " +
                            "with something else again",
                            "which is too much for me. Perhaps you're trying to do two things " +
                            "at once, and it would be clearer to write it as two sentences?");
                        return;
                    }
                    Assert.TrueAbout(cm, prop, leftObject, cm.Knowledge.PrevailingMood);
                }
                else
                {
                    var K = Specifications.ToKind(cm, Eval(py));
                    if (K is not null)
                    {
                        var kprop = KindPredicates.NewAtom(cm.Calculus, K, Terms.NewVariable(cm.Calculus, 0));
                        Assert.TrueAbout(cm, kprop, leftObject, cm.Knowledge.PrevailingMood);
                    }
                }
            }
            return;
        }
        var gSpec = Eval(py);
        var aSpec = Eval(px);
        var gKind = Specifications.ToKind(cm, gSpec);
        if (Specifications.IsNewVariableLike(cm, gSpec) != 0)
            gKind = Specifications.KindOfNewVariableLike(cm, gSpec);
        var aKind = Specifications.ToKind(cm, aSpec);
        var varSet = false;
        if ((Rvalues.ToInstance(cm, aSpec) is not null) ||
            (Lvalues.GetStorageForm(cm, aSpec) == (uint)CoreModule.NonlocalVariableNt))
        {
            varSet = true;
            if (Specifications.IsNewVariableLike(cm, gSpec) != 0)
            {
                // Redeclare the kind of the variable, or issue a problem
                var nlv = AssertionsNodeAnnotations.ConstantNonlocalVariable.Get(Eval(px));
                var val = Eval(py);
                var kindAsDeclared = NonlocalVariables.Kind(cm, nlv);
                var constantKind = Specifications.ToKind(cm, val);
                if (Specifications.IsNewVariableLike(cm, val) != 0)
                    constantKind = Specifications.KindOfNewVariableLike(cm, val);
                if (!Quiddity.Kinds.Kinds.ConformsTo(cm.Kinds, constantKind, kindAsDeclared))
                {
                    cm.Foundation.Log("%u, %u\n", kindAsDeclared, constantKind);
                    Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    if (nlv is not null)
                        Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, nlv.Name);
                    else
                        Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(px));
                    CoreProblems.QuoteKind(cm, 3, constantKind);
                    if (nlv is not null)
                        CoreProblems.QuoteKind(cm, 4, kindAsDeclared);
                    else
                        CoreProblems.QuoteKind(cm, 4, Specifications.ToKind(cm, Eval(px)));
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_GlobalRedeclared", AFile, 1436));
                    Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                        "The sentence %1 seems to tell me that '%2', which has already been " +
                        "declared as %4, is instead %3 - but that would be a contradiction.");
                    Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                }
                else
                {
                    if (!Quiddity.Kinds.Kinds.Eq(kindAsDeclared, constantKind))
                        NonlocalVariables.SetKind(cm, nlv, constantKind);
                }
                return;
            }
        }

        if (((Specifications.IsKindLike(cm, gSpec) != 0) ||
                (Specifications.IsNewVariableLike(cm, gSpec) != 0) ||
                (Specifications.IsDescription(cm, gSpec) != 0))
            && (aKind is not null))
        {
            if (Quiddity.Kinds.Kinds.Eq(aKind, gKind))
            {
                // Issue a sarcastic problem for a tautology
                if ((!varSet) && (Quiddity.Kinds.Kinds.Eq(aKind, cm.Kinds.KNumber)))
                {
                    Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_Sarcasm1", AFile, 1455));
                    Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                        "%1: Grateful as I generally am for your guidance, " +
                        "I think perhaps I could manage without this sentence.");
                    Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                }
                return;
            }
            if (Quiddity.Kinds.Kinds.GetConstruct(aKind) == cm.Kinds.ConDescription)
            {
                // Issue a problem for a description used as a literal
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_DescAsLiteral", AFile, 1485));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems, "%1: this seems to be using a description " +
                    "as if it were a constant value, which isn't allowed. (Descriptions " +
                    "can only be used as values to a limited extent.)");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                return;
            }
        }
        if (!varSet)
        {
            // Issue a sarcastic problem for denying a literal its kind
            if (Quiddity.Kinds.Kinds.Eq(aKind, cm.Kinds.KNumber))
            {
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(px));
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_Sarcasm2", AFile, 1469));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems, "%1: That, sir, is a damnable lie. '%2' is a number.");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                return;
            }
            if (Quiddity.Kinds.Kinds.Eq(aKind, cm.Kinds.KText))
            {
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(px));
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_Sarcasm3", AFile, 1477));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems, "%1: And I am the King of Siam. '%2' is some text.");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
                return;
            }
        }

        Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(px));
        CoreProblems.QuoteKindOf(cm, 3, aSpec);
        StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
            new Sigil("PM_ChangedKind", AFile, 1403));
        Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
            "Before reading %1, I already knew that '%2' is %3, " +
            "and it is too late to change now.");
        Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
    }

    /// <summary>Upstream's paragraph "Case 41 - Proper noun is proper noun".</summary>
    private static void Case41(CompilerModule cm, ParseNode px, ParseNode py)
    {
        // Act on the case of a property being given a value of the current subject
        if (Rvalues.IsCONSTANTConstruction(cm, Eval(px), cm.Kinds.ConProperty) != 0)
        {
            var talkingAbout = Anaphora.GetCurrentSubject(cm);
            if (talkingAbout is null)
                AssertionProblem(cm, "PM_NothingDiscussed", 1744,
                    "nothing is under discussion which might have this property",
                    "so this is like starting with 'The description is \"Orange.\"': " +
                    "I can't tell what of.");
            else if (Pass(cm) == 2)
            {
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NegatedClause, Node.GetText(py)) != 0)
                    StandardProblems.NegativeSentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_NonValue2", AFile, 1750));
                else AssertionsPropertyKnowledge.AssertPropertyValueFromPropertySubtreeInfs(cm,
                    Rvalues.ToProperty(cm, Eval(px)), talkingAbout, py);
            }
            return;
        }
        {
            // Act on the case of an instance being given a value of a property of the same name as its kind
            var constant = Eval(px);
            if ((Rvalues.ToInstance(cm, constant) is not null) ||
                (Specifications.IsKindLike(cm, constant) != 0))
            {
                var q = Rvalues.ToInstance(cm, Eval(py));
                var pname = Properties.PropertyWithSameNameAs(cm, Instances.ToKind(cm, q));
                if (pname is not null)
                {
                    if (Pass(cm) == 2)
                        AssertionsPropertyKnowledge.AssertPropertyValueFromPropertySubtreeInfs(cm, pname, Instances.AsSubject(cm, q), py);
                    return;
                }
            }
        }
        {
            // Act on the case of a response being given a new text
            var constant = Eval(px);
            var val = Eval(py);
            if ((Rvalues.IsCONSTANTOfKind(cm, constant, cm.Kinds.KResponse) != 0) &&
                (Rvalues.IsCONSTANTOfKind(cm, val, cm.Kinds.KText) != 0))
            {
                var R = Rvalues.ToRule(cm, constant);
                var c = Annotations.ReadInt(constant, CoreModule.ResponseCodeAnnot);
                Rules.NowRuleNeedsResponse(cm, R, c, Node.GetText(val));
                return;
            }
        }
        {
            // Act on the case of a variable being given an initial value
            if (Lvalues.GetStorageForm(cm, Eval(px)) == (uint)CoreModule.NonlocalVariableNt)
            {
                var nlv = AssertionsNodeAnnotations.ConstantNonlocalVariable.Get(Eval(px));
                if (nlv is not null)
                {
                    var val = Eval(py);
                    if (val is not null) Node.SetText(val, Node.GetText(py));
                    val = NonlocalVariables.SubstituteConstants(cm, val);
                    if (Pass(cm) == 2)
                    {
                        AssertionsPropertyKnowledge.InitialiseGlobalVariable(cm, nlv, val);
                    }
                    else
                    {
                        if (Node.Is(val, (uint)CoreModule.ConstantNt))
                            if (PluginCalls.VariableSetWarning(cm, nlv, val) != 0)
                                AssertionsPropertyKnowledge.InitialiseGlobalVariable(cm, nlv, val);
                    }
                    return;
                }
            }
        }
        {
            // Act on the case of an object being equated to a property coinciding with a kind
            if (Rvalues.IsCONSTANTConstruction(cm, Eval(py), cm.Kinds.ConProperty) != 0)
            {
                var prn = Rvalues.ToProperty(cm, Eval(py));
                if ((Properties.IsEitherOr(cm, prn) == 0) &&
                    (ValueProperties.CoincidesWithKind(cm, prn) != 0))
                {
                    var PK = ValueProperties.Kind(cm, prn);
                    Node.SetTypeAndClearAnnotations(py, Diagrams.CommonNounNt);
                    AssertionsNodeAnnotations.Evaluation.Set(py, Specifications.FromKind(cm, PK));
                    MakeCoupling(cm, px, py);
                    return;
                }
            }
        }

        var K = Specifications.ToKind(cm, Eval(py));
        var pn = Properties.PropertyWithSameNameAs(cm, K);
        if (pn is not null)
        {
            if (Pass(cm) == 2)
                AssertionsPropertyKnowledge.AssertPropertyValueFromPropertySubtreeInfs(cm, pn, Subj(px), py);
            return;
        }

        if ((Map.SubjectIsADirection(cm, Subj(px)) != 0) ||
            (Map.SubjectIsADirection(cm, Subj(py)) != 0))
        {
            // Act on a map connection with an implied origin
            if (Anaphora.GetCurrentSubject(cm) is null)
            {
                AssertionProblem(cm, "PM_NoMapOrigin", 1600,
                    "no location is under discussion to be the origin of this map connection",
                    "so this is like starting with 'North is the Aviary': I can't tell where from.");
                return;
            }
            InferenceSubject? target = Subj(py), way = Subj(px);
            if (Map.SubjectIsADirection(cm, target) != 0)
            {
                target = Subj(px); way = Subj(py);
            }
            if (Pass(cm) == 2)
            {
                if (target is null)
                {
                    AssertionProblem(cm, "PM_MapNonObject", 1611,
                        "this seems to make a map connection to something which is " +
                        "not an object",
                        "like saying '20 is north'. This is an odd thing " +
                        "to say, and makes me think that I've misunderstood you.");
                }
                else
                {
                    Map.Connect(cm, Anaphora.GetCurrentSubject(cm), target, way);
                }
            }
        }
        else if (Rvalues.IsObject(cm, Eval(py)) != 0)
        {
            // Issue problem for equating an object to something else
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(px));
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 3, Node.GetText(py));

            if (Subj(px) == Subj(py))
                AssertionProblem(cm, "PM_ProperIsItself", 1627,
                    "this seems to say that something is itself",
                    "like saying 'the coin is the coin'. This is an odd thing " +
                    "to say, and makes me think that I've misunderstood you.");
            else if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Supervisor.Nonterminals.ControlStructurePhrase, Node.GetText(px)) != 0)
            {
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_IfInAssertion", AFile, 1632));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "I am reading the sentence %1 as a declaration of the initial " +
                    "state of the world, so I'm expecting that it will be definite. " +
                    "The only way I can construe it that way is by thinking that " +
                    "'%2' and '%3' are two different things, but that doesn't make " +
                    "sense, and the 'if' makes me think that perhaps you did not " +
                    "mean this as a definite statement after all. Although 'if...' " +
                    "is often used in rules and definitions of what to do in given " +
                    "circumstances, it shouldn't be used in a direct assertion.");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
            else if (Rvalues.IsObject(cm, Eval(px)) != 0)
            {
                // Issue the chalk-and-cheese problem
                {
                    // Choose a random antithesis
                    string P, Q, In;
                    var variant = 0;
                    if (Task.RngSeed(cm) == 0) variant = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() & 15);
                    switch (variant)
                    {
                        case 1: P = "the chalk"; Q = "the cheese"; In = "Dairy Products School"; break;
                        case 2: P = "St Peter"; Q = "St Paul"; In = "Pearly Gates"; break;
                        case 3: P = "Tom"; Q = "Jerry"; In = "Mouse-Hole"; break;
                        case 4: P = "Clark Kent"; Q = "Lex Luthor"; In = "Metropolis"; break;
                        case 5: P = "Ron"; Q = "Hermione"; In = "Hogsmeade"; break;
                        case 6: P = "Tarzan"; Q = "Jane"; In = "Treehouse"; break;
                        case 7: P = "Adam"; Q = "Eve"; In = "Land of Nod"; break;
                        case 8: P = "Laurel"; Q = "Hardy"; In = "Blue-Ridge Mountains"; break;
                        case 9: P = "Aeschylus"; Q = "Euripides"; In = "Underworld"; break;
                        case 10: P = "Choucas"; Q = "Hibou"; In = "The Hall"; break;
                        case 11: P = "John"; Q = "Paul"; In = "Abbey Road"; break;
                        case 12: P = "Poirot"; Q = "Hastings"; In = "St Mary Mead"; break;
                        case 13: P = "House"; Q = "Wilson"; In = "Princeton Plainsboro"; break;
                        case 14: P = "Adams"; Q = "Jefferson"; In = "Virginia"; break;
                        case 15: P = "Antony"; Q = "Cleopatra"; In = "Alexandria"; break;
                        case 16: P = "Emmet"; Q = "Wildstyle"; In = "Bricksburg"; break;
                        case 17: P = "Stanley"; Q = "Livingstone"; In = "Africa"; break;
                        case 18: P = "Jeeves"; Q = "Wooster"; In = "Totleigh Towers"; break;
                        case 19: P = "John"; Q = "Timus"; In = "The Lab"; break;
                        default: P = "the hawk"; Q = "the handsaw"; In = "Elsinore"; break;
                    }
                    Quiddity.Problems.Problems.QuoteText(cm.Problems, 4, P);
                    Quiddity.Problems.Problems.QuoteText(cm.Problems, 5, Q);
                    Quiddity.Problems.Problems.QuoteText(cm.Problems, 6, In);
                }
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_ChalkCheese", AFile, 1664));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "The sentence %1 appears to say two things are the same - I am reading '%2' " +
                    "and '%3' as two different things, and therefore it makes no sense to say " +
                    "that one is the other: it would be like saying that '%4 is %5'. It would " +
                    "be all right if the second thing were the name of a kind, perhaps with " +
                    "properties: for instance '%6 is a lighted room' says that something " +
                    "called %6 exists and that it is a 'room', which is a kind I know about, " +
                    "combined with a property called 'lighted' which I also know about.");
                UsingProblems.DiagnoseFurther(cm);
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
            else
            {
                // Issue the object-and-value-equated problem
                CoreProblems.QuoteKindOf(cm, 4, Eval(px));
                CoreProblems.QuoteKindOf(cm, 5, Eval(py));
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_ObjectAndValueEquated", AFile, 1651));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "The sentence %1 seems to say that '%2', which I think is %4, and " +
                    "'%3', which I think is %5, are the same. %P" +
                    "That can't be right, so I must have misunderstood. Perhaps you " +
                    "intended to make something new, but it accidentally had the same " +
                    "name as something already existing?");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
        }
        else if (Rvalues.IsCONSTANTConstruction(cm, Eval(py), cm.Kinds.ConProperty) != 0)
            AssertionProblem(cm, "PM_ObjectIsProperty", 1581,
                "that seems to say that some object is a property",
                "like saying 'The brick building is the description': if you want to specify " +
                "the description of the current object, try putting the sentence the other way " +
                "around ('The description is...').");
        else if (Subj(px) is not null)
        {
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(px));
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_ObjectIsValue", AFile, 1589));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "I am reading the sentence %1 as saying that a thing called " +
                "'%2' is a value, but this makes no sense to me - it would be " +
                "like saying 'the chair is 10'.");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
        }
        else
        {
            // Issue problem for equating two values
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(px));
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 3, Node.GetText(py));
            CoreProblems.QuoteKindOf(cm, 4, Eval(px));
            CoreProblems.QuoteKindOf(cm, 5, Eval(py));

            if (Quiddity.Kinds.Kinds.Eq(Specifications.ToKind(cm, Eval(px)),
                    Specifications.ToKind(cm, Eval(py))))
            {
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_SimilarValuesEquated", AFile, 1824));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "Before reading %1, I already knew that '%2' is %4 and " +
                    "'%3' likewise: so they are specific values, and saying " +
                    "that they are equal will not make it so.");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
            else
            {
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_DissimilarValuesEquated", AFile, 1831));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "Before reading %1, I already knew that '%2' is %4 and " +
                    "'%3' is %5: so they are specific values, and saying " +
                    "that they are equal will not make it so.");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
        }
    }

    public static void IssueValueEquationProblem(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        if ((cm.Syntax.CurrentSentence is not null) &&
            (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.SomethingLooseDiagnosis,
                Node.GetText(cm.Syntax.CurrentSentence)) != 0))
            return;

        if ((Node.GetType(px) != Diagrams.ProperNounNt) ||
            ((Node.GetType(py) != Diagrams.ProperNounNt) && (Node.GetType(py) != Diagrams.CommonNounNt)))
        {
            cm.Foundation.Log("$T", px); cm.Foundation.Log("$T", py);
            InternalErrorException.Raise("Assert PX of type PY on bad node types", "inform7/assertions-module/Chapter 4/Assertions.w", 1890);
        }
        cm.Foundation.Log("$T", px); cm.Foundation.Log("$T", py);

        if ((Subj(px) is not null) &&
            (InferenceSubjects.WhereCreated(cm, Subj(px)) != cm.Syntax.CurrentSentence))
        {
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 1, Node.GetText(px));
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 2, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 3, InferenceSubjects.WhereCreated(cm, Subj(px)));
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_CantUncreate", AFile, 1899));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "In order to act on %2, I seem to need to give " +
                "a new meaning to '%1', which currently means something created by the " +
                "earlier sentence %3. That must be wrong, so I'm guessing that there " +
                "is an accidental clash of names. This sometimes happens when " +
                "adjectives are being made after objects whose names include them: " +
                "for instance, defining 'big' as an adjective after having already " +
                "made a 'big top'. The simplest way to avoid this is to define " +
                "the adjectives in question first.");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            return;
        }

        if ((Node.GetType(px) == Diagrams.ProperNounNt) && (Node.GetType(py) == Diagrams.CommonNounNt))
        {
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(py));
            if (Wordings.Nonempty(Node.GetText(px))) Quiddity.Problems.Problems.QuoteWording(cm.Problems, 3, Node.GetText(px));
            else Quiddity.Problems.Problems.QuoteText(cm.Problems, 3, "(something not given an explicit name)");
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_IdentityUnclear", AFile, 1918));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "The sentence %1 seems to tell me that '%2' and '%3' have to be " +
                "the same, but it looks odd to me. '%2' is something generic - " +
                "not something definite; but '%3' is (presumably) something " +
                "specific. So it's as if you'd written 'A room is the Sydney " +
                "Opera House'. (Which room, exactly? You see the trouble.)");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            return;
        }

        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            new Sigil("BelievedImpossible", AFile, 1929),
            "that seems to say that an object is the same as a value",
            "which must be wrong.");
    }

    public static void InstantiateRelatedCommonNouns(CompilerModule cm, ParseNode? p) =>
        InstantiateRelatedCommonNounsR(cm, p, p!.Down);

    public static void InstantiateRelatedCommonNounsR(CompilerModule cm, ParseNode? from, ParseNode? at)
    {
        if (at is null) return;
        if (Node.GetType(at) == Diagrams.CommonNounNt)
            AssertionsCreator.ConvertInstanceToNounphrase(cm, at,
                (BinaryPredicate?)cm.Linguistics.Annot.Relationship.Get(from));
        if (Node.GetType(at) == Diagrams.AndNt)
        {
            InstantiateRelatedCommonNounsR(cm, from, at.Down);
            InstantiateRelatedCommonNounsR(cm, from, at.Down!.Next);
        }
        if (Node.GetType(at) == Diagrams.WithNt)
        {
            InstantiateRelatedCommonNounsR(cm, from, at.Down);
            AssertionsPropertyKnowledge.AssertPropertyList(cm, at.Down, at.Down!.Next);
        }
    }

    public static int IsAdjlist(CompilerModule cm, ParseNode? p)
    {
        if (p is null) return 0;
        switch (Node.GetType(p))
        {
            case (uint)CoreModule.AdjectiveNt: return 1;
            case Diagrams.AndNt: return ((IsAdjlist(cm, p.Down) != 0) && (IsAdjlist(cm, p.Down!.Next) != 0)) ? 1 : 0;
            default: return 0;
        }
    }
}
