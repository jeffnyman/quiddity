// Ported from Inform 7, assertions module: Chapter 4/New Property Assertions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>
/// Sentences which declare new properties, such as "A door has a number called street
/// address" (upstream's <c>NewPropertyAssertions::</c>).
/// </summary>
public static partial class NewPropertyAssertions
{
    public static Property? RecursivelyDeclare(CompilerModule cm, ParseNode? ownerRef, ParseNode? p)
    {
        switch (Node.GetType(p))
        {
            case Diagrams.AndNt:
                RecursivelyDeclare(cm, ownerRef, p!.Down);
                RecursivelyDeclare(cm, ownerRef, p.Down!.Next);
                break;
            case (uint)CoreModule.PropertycalledNt:
                {
                    // This is a property declaration with a kind
                    var kindRef = p!.Down;
                    var prnRef = p.Down!.Next;
                    RecursivelyCall(cm, ownerRef, kindRef, prnRef);
                    return null;
                }
            case Diagrams.UnparsedNounNt:
                {
                    // This is a property declaration without a kind
                    Kind? PK = null;
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, Node.GetText(p)) != 0)
                        PK = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
                    if ((PK == cm.Kinds.KNumber) || (PK == cm.Kinds.KText))
                    {
                        UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                            new Sigil("PM_BareProperty", "inform7/assertions-module/Chapter 4/New Property Assertions.w", 42),
                            "this would create a property called 'number' or 'text'",
                            "and although bare names of kinds are usually allowed as properties, " +
                            "these aren't. Instead, try '... has a number called position.' or " +
                            "something like that, to give the property a name.");
                    }
                    if (KindsBehaviour.IsObject(cm.Kinds, PK))
                    {
                        UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                            new Sigil("PM_BareObjectProperty", "inform7/assertions-module/Chapter 4/New Property Assertions.w", 49),
                            "this would create a property whose name is also the name of a kind of object",
                            "and although bare names of kinds are usually allowed as properties, those " +
                            "can't be names of kinds of object - that becomes too confusing when sentences " +
                            "involving 'to have' come up. (Suppose we allowed 'A person has a thing.' " +
                            "to create a new property, with no name, identified only by being a thing. " +
                            "What would a sentence like 'Dr Jones has a ray gun.' mean, then? Would it " +
                            "mean Jones has an actual ray gun, or only that his 'thing' property has " +
                            "the value 'ray gun'? That's too ambiguous. Instead 'A person has a thing " +
                            "called talisman. Professor Smith has the ray gun. The talisman of Dr Jones " +
                            "is the ray gun.' is much clearer.)");
                    }
                    var ownerInfs = AssertionsNodeAnnotations.Subject.Get(ownerRef);
                    var K = KindSubjects.ToKind(cm, ownerInfs);
                    KindsBehaviour.ConvertToEnumeration(cm.Kinds, K);
                    if ((K is not null) && (KindSubjects.HasProperties(cm, K) == 0))
                    {
                        // Issue a problem for a kind which cannot have properties
                        if ((Quiddity.Kinds.Kinds.Eq(K, cm.If.KActionName)) ||
                            (Quiddity.Kinds.Kinds.GetConstruct(K) == cm.Kinds.ConActivity) ||
                            (Quiddity.Kinds.Kinds.GetConstruct(K) == cm.Kinds.ConRulebook))
                            UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                                new Sigil("PM_ValueCantHaveVProperties2", "inform7/assertions-module/Chapter 4/New Property Assertions.w", 75),
                                "this is a kind of value which is not allowed to have properties of its own",
                                "because this would cause confusion with variables, which are more useful in " +
                                "most cases. (See the Kinds index for which kinds can have properties.)");
                        else
                            UsingProblems.AssertionProblem(cm, Task.SyntaxTree(cm),
                                new Sigil("PM_ValueCantHaveVProperties", "inform7/assertions-module/Chapter 4/New Property Assertions.w", 80),
                                "this is a kind of value which is not allowed to have properties of its own",
                                "because this would be impossible to store in any sensible way. For instance, " +
                                "'A scene has a number called difficulty.' is fine because there are not many " +
                                "scenes and I know them all, but 'A number has a text called French translation.' " +
                                "is not allowed, because storing something for every possible number takes an " +
                                "impossible amount of space. (See the Kinds index for which kinds can have " +
                                "properties.)");
                        ownerInfs = KindSubjects.FromKind(cm, cm.Kinds.KObject);
                    }
                    var prn = ValueProperties.Obtain(cm, Node.GetText(p));
                    Assert.TrueAbout(cm, PropositionsAbstract.ToProvideProperty(cm, prn),
                        ownerInfs, cm.Knowledge.PrevailingMood);
                    return prn;
                }
            default:
                InternalErrorException.Raise("NewPropertyAssertions__recursively_declare on a node of unknown type", "inform7/assertions-module/Chapter 4/New Property Assertions.w", 31);
                break;
        }
        return null;
    }

    public static void RecursivelyCall(CompilerModule cm, ParseNode? ownerRef, ParseNode? kindRef, ParseNode? prnRef)
    {
        switch (Node.GetType(prnRef))
        {
            case Diagrams.AndNt:
                RecursivelyCall(cm, ownerRef, kindRef, prnRef!.Down);
                RecursivelyCall(cm, ownerRef, kindRef, prnRef.Down!.Next);
                break;
            default:
                DeclareCalled(cm, ownerRef, kindRef, prnRef);
                break;
        }
    }

    /// <summary>Upstream's paragraph "Deal with a property called something".</summary>
    private static void DeclareCalled(CompilerModule cm, ParseNode? ownerRef, ParseNode? kindRef, ParseNode? prnRef)
    {
        var prn = RecursivelyDeclare(cm, ownerRef, prnRef);
        Kind? K;
        // Find the kind of the property
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, Node.GetText(kindRef)) != 0)
            K = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
        else
        {
            // Issue a problem for a property of no kind
            ParseNode? spec = null;
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, Node.GetText(kindRef)) != 0)
                spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            cm.Foundation.Log("Offending SP: $T", spec);
            if (Specifications.IsNewVariableLike(cm, spec) != 0)
            {
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(kindRef));
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_RedundantThatVaries", "inform7/assertions-module/Chapter 4/New Property Assertions.w", 136));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "You wrote %1, which I am reading as a request to make a new named property - " +
                    "a value associated with an object and which has a name. But you write this " +
                    "as if it were a variable, which is not allowed because it would confuse " +
                    "things. For example, 'A scene has a number that varies called the completion " +
                    "bonus.' is not allowed - it should just be 'A scene has a number called " +
                    "the completion bonus.', that is, without the 'that varies'.");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
            else if (Specifications.IsDescription(cm, spec) != 0)
            {
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(kindRef));
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_PropertyTooSpecific", "inform7/assertions-module/Chapter 4/New Property Assertions.w", 148));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "You wrote %1, which I am reading as a request to make a new named property - " +
                    "a value associated with an object and which has a name. The request seems to " +
                    "say that the value in question is '%2', but this is too specific a description. " +
                    "(Instead, a kind of value (such as 'number') or a kind of object (such as 'room' " +
                    "or 'thing') should be given. To get a property whose contents can be any kind " +
                    "of object, use 'object'.)");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
            else
            {
                Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(kindRef));
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_PropertyKindUnknown", "inform7/assertions-module/Chapter 4/New Property Assertions.w", 160));
                Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                    "You wrote %1, but '%2' is not the name of a kind of value which I know (such " +
                    "as 'number' or 'text').");
                Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            }
            return;
        }
        // Issue a problem for a property of vague kind
        if (Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KValue))
        {
            if (prn == cm.Knowledge.PVariableInitialValue) return;
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(kindRef));
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_PropertyKindVague", "inform7/assertions-module/Chapter 4/New Property Assertions.w", 173));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "You wrote %1, but saying that a property is a 'value' does not give me a clear " +
                "enough idea what it will hold. You need to say what kind of value: for instance, " +
                "'A door has a number called street address.' is allowed because 'number' is " +
                "specific about the kind of value.");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
            return;
        }
        var currentKind = ValueProperties.Kind(cm, prn);
        if (currentKind is null) ValueProperties.SetKind(cm, prn, K);
        else if (!Quiddity.Kinds.Kinds.Eq(currentKind, K))
        {
            // Issue a problem for a clash of property kinds
            Quiddity.Problems.Problems.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 2, Node.GetText(kindRef));
            CoreProblems.QuoteProperty(cm, 3, prn);
            CoreProblems.QuoteKind(cm, 4, currentKind);
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_PropertyKindClashes", "inform7/assertions-module/Chapter 4/New Property Assertions.w", 188));
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                "You wrote %1, but '%2' contradicts what I previously thought about the property " +
                "%3, which was that it was %4.");
            Quiddity.Problems.Problems.IssueProblemEnd(cm.Problems);
        }
    }
}
