// Ported from Inform 7, imperative module: Chapter 4/Compile Atoms.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public static partial class CompileAtoms
{
    private const string W = "inform7/imperative-module/Chapter 4/Compile Atoms.w";

    public static void CodeToPerform(CompilerModule cm, int task, PcalcProp? atom)
    {
        var f = cm.Foundation;
        var da = cm.Calculus.PredicateCalculusWorkingsDA;
        switch (task)
        {
            case BinaryPredicateFamilies.TestAtomTask:
                f.LogIf(da, "Compiling condition: $o\n", atom); break;
            case BinaryPredicateFamilies.NowAtomTrueTask:
                f.LogIf(da, "Compiling 'now': $o\n", atom); break;
            case BinaryPredicateFamilies.NowAtomFalseTask:
                f.LogIf(da, "Compiling 'now' false: $o\n", atom); break;
            default: InternalErrorException.Raise("unknown compile task", "inform7/imperative-module/Chapter 4/Compile Atoms.w", 18); break;
        }
        // Reject this if it refers to action variables in a past tense
        var usesAv = false;
        for (var i = 0; i < atom!.Arity; i++)
        {
            var operand = Terms.ConstantUnderlying(in atom.Terms[i]);
            if (IsAnActionVariable(cm, operand) != 0) usesAv = true;
        }
        if (usesAv && Frames.UsedForPastTense(cm) != 0 && f.Errors.ProblemCount == 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_ActionVarsPastTense", W, 37),
                "it is misleading to talk about the noun, the second noun or the person " +
                "asked to do something in past tenses",
                "because in the past, those were different things and people, or may have " +
                "been nothing at all. Writing 'if the noun has been unlocked' tends not to " +
                "do what we might hope because the value of 'noun' changes every turn. " +
                "So such conditions are not allowed, although to get around this we can " +
                "instead write 'if we have unlocked the noun', which uses a special " +
                "mechanism to remember everything which has happened to every object.");
            return;
        }
        var asch = Quiddity.Calculus.Schemas.BlankAsch(cm.Calculus);
        if (AnnotateSchema(cm, asch, atom, task) != 0)
        {
            CompileSchemas.FromAnnotatedSchema(cm, asch);
        }
        else
        {
            if (f.Errors.ProblemCount == 0)
            {
                // Issue a problem message for inability to perform
                f.Log("Failed on task: $o\n", atom);
                if (task == BinaryPredicateFamilies.TestAtomTask)
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("BelievedImpossible", W, 52),
                        "this is not a condition I am able to test",
                        "or at any rate not during play.");
                else
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_CantForceRelation", W, 56),
                        "this is not something I can make true with 'now'",
                        "because it is too vague about the underlying cause which would " +
                        "need to be arranged.");
            }
        }
    }

    public static int AnnotateSchema(CompilerModule cm, AnnotatedI6Schema? asch, PcalcProp? atom, int task)
    {
        var f = cm.Foundation;
        var da = cm.Calculus.PredicateCalculusWorkingsDA;
        asch!.Pt0 = atom!.Terms[0]; asch.Pt1 = atom.Terms[1];
        if (atom.Element == Atoms.PredicateAtom)
        {
            switch (atom.Arity)
            {
                case 1:
                    {
                        // Make an annotated schema for a unary predicate
                        if (atom.Terms[0].Constant is not null && atom.Terms[0].TermCheckedAsKind is null)
                            atom.Terms[0].TermCheckedAsKind = Specifications.ToKind(cm, atom.Terms[0].Constant);
                        f.LogIf(da, "Unary predicate: $o, on: %u\n",
                            atom, atom.Terms[0].TermCheckedAsKind);
                        var tr = (UnaryPredicate)atom.Predicate!;
                        UnaryPredicateFamilies.GetSchema(task, tr, asch, atom.Terms[0].TermCheckedAsKind);
                        if (asch.Schema is not null) return 1;
                        return 0;
                    }
                case 2:
                    {
                        // Make an annotated schema for a binary predicate
                        if (atom.Terms[0].Constant is not null && atom.Terms[0].TermCheckedAsKind is null)
                            atom.Terms[0].TermCheckedAsKind = Specifications.ToKind(cm, atom.Terms[0].Constant);
                        if (atom.Terms[1].Constant is not null && atom.Terms[1].TermCheckedAsKind is null)
                            atom.Terms[1].TermCheckedAsKind = Specifications.ToKind(cm, atom.Terms[1].Constant);
                        f.LogIf(da, "Binary predicate: $o, on: %u, %u\n",
                            atom, atom.Terms[0].TermCheckedAsKind, atom.Terms[1].TermCheckedAsKind);
                        var bp = (BinaryPredicate)atom.Predicate!;
                        BinaryPredicate? bpToAssert = null;
                        // Undo any functional simplification of the relation
                        var rEquality = cm.Calculus.REquality;
                        if (task != BinaryPredicateFamilies.TestAtomTask && bp == rEquality)
                        {
                            if (atom.Terms[0].Function is not null)
                            {
                                bpToAssert = atom.Terms[0].Function!.Bp;
                                asch.Pt0 = atom.Terms[0].Function!.FnOf;
                            }
                            else if (atom.Terms[1].Function is not null)
                            {
                                bpToAssert = atom.Terms[1].Function!.Bp;
                                asch.Pt1 = atom.Terms[1].Function!.FnOf;
                            }
                            if (bpToAssert == rEquality)
                                InternalErrorException.Raise("contraction of predicate applied to equality", "inform7/imperative-module/Chapter 4/Compile Atoms.w", 118);
                        }
                        bpToAssert ??= bp;
                        asch.Schema = BinaryPredicateFamilies.GetSchema(task, bpToAssert, asch);
                        if (asch.Schema is not null) return 1;
                        return 0;
                    }
            }
        }
        return 0;
    }

    public static int IsAnActionVariable(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) return 0;
        if (Lvalues.GetStorageForm(cm, spec) != (uint)CoreModule.NonlocalVariableNt) return 0;
        var nlv = AssertionsNodeAnnotations.ConstantNonlocalVariable.Get(spec);
        if (nlv == cm.If.InterNounVar) return 1;
        if (nlv == cm.If.InterSecondNounVar) return 1;
        if (nlv == cm.If.InterActorVar) return 1;
        return 0;
    }
}
