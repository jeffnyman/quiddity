// Ported from Inform 7, assertions module: Chapter 4/Relation Knowledge.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>
/// Assertions that two things are in a relationship (upstream's
/// <c>Assertions::Relational::</c>).
/// </summary>
public static partial class AssertionsRelational
{
    public static void AssertSubtreeInRelationship(CompilerModule cm, ParseNode? value, ParseNode? relationshipSubtree)
    {
        if ((value is null) || (relationshipSubtree is null))
            InternalErrorException.Raise("assert relation between null subtrees", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 16);
        if (Node.GetType(relationshipSubtree) != Diagrams.RelationshipNt)
            InternalErrorException.Raise("asserted malformed relationship subtree", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 18);
        if (Node.GetType(value) == Diagrams.AndNt)
        {
            AssertSubtreeInRelationship(cm, value!.Down, relationshipSubtree);
            AssertSubtreeInRelationship(cm, value.Down!.Next, relationshipSubtree);
            return;
        }
        if (MapRelations.GetMappingRelationship(cm, relationshipSubtree) is not null)
        {
            // Make assertion about map
            {
                // Check that the source and direction are given straightforwardly
                if ((relationshipSubtree!.Down is null) ||
                    (relationshipSubtree.Down.Next is null) ||
                    (relationshipSubtree.Down.Next.Next is not null))
                    InternalErrorException.Raise("malformed DIRECTION", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 95);
                if (Node.GetType(relationshipSubtree.Down) != Diagrams.ProperNounNt)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 97),
                        "this is not straightforward in saying which room (or door) leads away from",
                        "and should just name the source.");
                    return;
                }
                if (Node.GetType(relationshipSubtree.Down!.Next) != Diagrams.ProperNounNt)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("BelievedImpossible", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 103),
                        "this is not straightforward in saying which direction the room (or door) lies in",
                        "and should just name the direction.");
                    return;
                }
            }
            SubstituteAtNode(cm, relationshipSubtree.Down);
            SubstituteAtNode(cm, relationshipSubtree.Down!.Next);
            var iy = AssertionsNodeAnnotations.Subject.Get(relationshipSubtree.Down);
            var id = AssertionsNodeAnnotations.Subject.Get(relationshipSubtree.Down.Next);
            if (iy is null)
            {
                if (Rvalues.IsNothingObjectConstant(cm,
                    AssertionsNodeAnnotations.Evaluation.Get(relationshipSubtree.Down)) != 0)
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_MapFromNowhere", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 65),
                        "the source of a map connection can't be nowhere",
                        "so sentences like 'The pink door is south of nowhere.' are not " +
                        "allowed.");
                else
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_MapFromNonroom2", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 70),
                        "the source of a map connection has to be a room or door",
                        "so sentences like 'The pink door is south of 0.' are not " +
                        "allowed.");
                return;
            }
            if ((iy is null) || (id is null))
                InternalErrorException.Raise("malformed directional subtree", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 77);
            if (Rvalues.IsNothingObjectConstant(cm, value) != 0)
                Map.Connect(cm, iy, null, id);
            else if (Rvalues.IsObject(cm, AssertionsNodeAnnotations.Evaluation.Get(value)) != 0)
                Map.Connect(cm, iy, AssertionsNodeAnnotations.Subject.Get(value), id);
            else
            {
                cm.Foundation.Log("Val is $P\n", value);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_MapToNonobject", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 84),
                    "the destination of a map connection has to be either a room, " +
                    "a door or 'nowhere'",
                    "but here the destination doesn't even seem to be an object.");
            }
            return;
        }
        var pro = cm.Linguistics.Annot.Pronoun.Get(relationshipSubtree!.Down);
        if ((pro is not null) && (pro.PronounUsed == cm.Linguistics.HerePronoun))
        {
            // Make assertion that something is "here"
            if (AssertionsNodeAnnotations.Subject.Get(value) is null)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_HereFailedOnNothing", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 44),
                    "that is an assertion which puts nothing 'here'",
                    "which looks as if it might be trying to give me negative rather " +
                    "than positive information. There's no need to tell me something " +
                    "like 'Here is nothing.': just don't put anything there.");
            }
            else
            {
                Assert.TrueAbout(cm,
                    PropositionsAbstract.ToPutHere(cm),
                    AssertionsNodeAnnotations.Subject.Get(value), cm.Knowledge.PrevailingMood);
            }
            return;
        }

        {
            // Make assertion about the relation
            var bp = BinaryPredicates.GetReversal(cm.Calculus,
                (BinaryPredicate?)cm.Linguistics.Annot.Relationship.Get(relationshipSubtree));
            if (bp is null) InternalErrorException.Raise("asserted bp-less relationship subtree", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 37);
            SettingPropertyRelations.FixPropertyBp(cm, bp);
            AssertRelationBetweenSubtrees(cm, value, bp, relationshipSubtree.Down);
        }
    }

    public static void SubstituteAtNode(CompilerModule cm, ParseNode? p)
    {
        var spec = AssertionsNodeAnnotations.Evaluation.Get(p);
        spec = NonlocalVariables.SubstituteConstants(cm, spec);
        Refiner.GiveSpecToNoun(cm, p, spec);
    }

    public static void AssertRelationBetweenSubtrees(CompilerModule cm, ParseNode? px, BinaryPredicate? bp, ParseNode? py)
    {
        if (Node.GetType(py) == Diagrams.AndNt)
        {
            AssertRelationBetweenSubtrees(cm, px, bp, py!.Down);
            AssertRelationBetweenSubtrees(cm, px, bp, py.Down!.Next);
            return;
        }
        if (Node.GetType(py) == Diagrams.WithNt)
        {
            AssertRelationBetweenSubtrees(cm, px, bp, py!.Down);
            return;
        }
        if (Node.GetType(py) == (uint)CoreModule.EveryNt)
        {
            // Issue the problem for "every" on the wrong side
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_EveryWrongSide", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 179),
                "'every' can only be used on the other side of the verb",
                "because of limitations in Inform (but also to avoid certain possible " +
                "ambiguities). In general, 'every' should be applied to the subject of an " +
                "assertion sentence and not the object. Thus 'Sir Francis prefers every " +
                "blonde' is not allowed, but 'Every blonde is preferred by Sir Francis' is. " +
                "(It would be different if, instead of Sir Francis who's just one man, " +
                "the name of a kind appeared: 'A vehicle is in every room' is fine, for " +
                "example, because 'vehicle' is a kind.)");
            return;
        }

        // Normalise the two noun leaves
        if (BinaryPredicates.IsTheWrongWayRound(bp))
        {
            (px, py) = (py, px);
            bp = BinaryPredicates.GetReversal(cm.Calculus, bp);
        }

        {
            // Detect use of adjectives instead of nouns
            Refiner.NominaliseAdjective(cm, px); Refiner.TurnPlayerToYourself(cm, px);
            Refiner.NominaliseAdjective(cm, py); Refiner.TurnPlayerToYourself(cm, py);

            if (((Node.GetType(px) != Diagrams.ProperNounNt) && (Node.GetType(px) != Diagrams.CommonNounNt)) ||
                ((Node.GetType(py) != Diagrams.ProperNounNt) && (Node.GetType(py) != Diagrams.CommonNounNt)))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_BadRelation", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 155),
                    "this description of a relationship makes no sense to me",
                    "and should be something like 'X is in Y' (or 'on' or 'part of Y'); " +
                    "or else 'X is here' or 'X is east of Y'.");
                return;
            }
        }
        {
            // Reject non-assertable relationships between kinds and values
            var sx = AssertionsNodeAnnotations.Subject.Get(px);
            var sy = AssertionsNodeAnnotations.Subject.Get(py);
            if ((ExplicitRelations.RelatesValuesNotObjects(cm, bp) != 0) &&
                (((sx is not null) && (KindSubjects.ToKind(cm, sx) is not null)) ||
                ((sy is not null) && (KindSubjects.ToKind(cm, sy) is not null))))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_KindRelatedToValue", "inform7/assertions-module/Chapter 4/Relation Knowledge.w", 168),
                    "relations between objects and values have to be made one " +
                    "object at a time",
                    "not using kinds of object to make multiple relationships in " +
                    "a single sentence. (Sorry for this restriction. It's sometimes " +
                    "possible to get around it using words like 'every': for example, " +
                    "'Every person is in the Ballroom.' is allowed.)");
                return;
            }
        }

        Assert.True(cm,
            PropositionsAbstract.ToSetRelation(cm, bp, AssertionsNodeAnnotations.Subject.Get(px),
                AssertionsNodeAnnotations.Evaluation.Get(px), AssertionsNodeAnnotations.Subject.Get(py),
                AssertionsNodeAnnotations.Evaluation.Get(py)),
            cm.Knowledge.PrevailingMood);
    }
}
