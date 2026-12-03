// Ported from Inform 7, core module: Chapter 2/Supplementary Issues.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Core;

/// <summary>
/// Upstream's <c>StandardProblems::*</c> functions for the compiler's own structures,
/// which the core module adds to those of the problems module.
/// </summary>
public static partial class CoreStandardProblems
{
    private static ParseNodeTree? Tree(CompilerModule cm) => Task.SyntaxTree(cm);

    public static void TwoSentencesProblem(CompilerModule cm, Sigil sigil, ParseNode? otherSentence, string? message, string? explanation)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        if (cm.Syntax.CurrentSentence == otherSentence)
        {
            StandardProblems.SentenceProblem(m, Tree(cm), sigil, message!, explanation!);
            return;
        }
        Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
        Pb.QuoteSource(m, 2, otherSentence);
        Pb.QuoteText(m, 3, message);
        Pb.QuoteText(m, 4, explanation);
        Pb.IssueProblemBegin(m, Tree(cm), explanation);
        Pb.IssueProblemSegment(m, "You wrote %1, but in another sentence %2: %Sagain, %3.%Lbut %3, %4");
        Pb.IssueProblemEnd(m);
    }

    public static void ContradictionProblem(CompilerModule cm, Sigil sigil, ParseNode? A, ParseNode? B, Instance? I, string? message, string? explanation)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteSource(m, 1, A);
        Pb.QuoteSource(m, 2, B);
        CoreProblems.QuoteObject(cm, 3, I);
        Pb.QuoteText(m, 4, message);
        Pb.QuoteText(m, 5, explanation);
        Pb.IssueProblemBegin(m, Tree(cm), explanation);
        if (!Wordings.Eq(Node.GetText(A), Node.GetText(B)))
            Pb.IssueProblemSegment(m, "You wrote %1, but in another sentence %2: ");
        else
            Pb.IssueProblemSegment(m, "You wrote %1: ");
        Pb.IssueProblemSegment(m, "%Sagain, %3 %4.%L%3 %4, %5");
        Pb.IssueProblemEnd(m);
    }

    public static void InfsContradictionProblem(CompilerModule cm, Sigil sigil, ParseNode? A, ParseNode? B, InferenceSubject? infs, string? message, string? explanation)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteSource(m, 1, A);
        Pb.QuoteSource(m, 2, B);
        CoreProblems.QuoteSubject(cm, 3, infs);
        Pb.QuoteText(m, 4, message);
        Pb.QuoteText(m, 5, explanation);
        Pb.IssueProblemBegin(m, Tree(cm), explanation);
        if (!Wordings.Eq(Node.GetText(A), Node.GetText(B)))
            Pb.IssueProblemSegment(m, "You wrote %1, but in another sentence %2: ");
        else Pb.IssueProblemSegment(m, "You wrote %1: ");
        Pb.IssueProblemSegment(m, "%Sagain, %3 %4.%L%3 %4, %5");
        Pb.IssueProblemEnd(m);
    }

    public static void TableProblem(CompilerModule cm, Sigil sigil, Table? t, TableColumn? tc, ParseNode? data, string? message)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        cm.Syntax.CurrentSentence = t!.HeadlineFragment;
        CoreProblems.QuoteTable(cm, 1, t);
        if (tc is not null) Pb.QuoteWording(m, 2, Nouns.NominativeSingular(cm.Linguistics, tc.Name));
        if (data is not null) Pb.QuoteSource(m, 3, data);
        Pb.IssueProblemBegin(m, Tree(cm), "");
        Pb.IssueProblemSegment(m, message!);
        Pb.IssueProblemEnd(m);
    }

    public static void EquationProblem(CompilerModule cm, Sigil sigil, Equation? eqn, string? p, string? text)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
        Pb.QuoteWording(m, 2, eqn!.EquationText);
        Pb.QuoteText(m, 3, p);
        Pb.IssueProblemBegin(m, Tree(cm), "");
        Pb.IssueProblemSegment(m, "In %1, you define an equation '%2': but ");
        Pb.IssueProblemSegment(m, text!);
        Pb.IssueProblemEnd(m);
    }

    public static void EquationProblemS(CompilerModule cm, Sigil sigil, Equation? eqn, TextStream? p, string? text)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
        Pb.QuoteWording(m, 2, eqn!.EquationText);
        Pb.QuoteStream(m, 3, p);
        Pb.IssueProblemBegin(m, Tree(cm), "");
        Pb.IssueProblemSegment(m, "In %1, you define an equation '%2': but ");
        Pb.IssueProblemSegment(m, text!);
        Pb.IssueProblemEnd(m);
    }

    public static void EquationSymbolProblem(CompilerModule cm, Sigil sigil, Equation? eqn, Wording W, string? text)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
        Pb.QuoteWording(m, 2, W);
        Pb.QuoteText(m, 3, text);
        Pb.IssueProblemBegin(m, Tree(cm), "");
        Pb.IssueProblemSegment(m, "In %1, you define an equation which mentions the symbol '%2': but %3");
        Pb.IssueProblemEnd(m);
    }

    public static void InlineProblem(CompilerModule cm, Sigil sigil, IdBody? idb, TextStream? definition, string? message)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
        Pb.QuoteStream(m, 2, definition);
        var XW = ToPhraseFamily.GetPrototypeText(cm, idb!.HeadOfDefn);
        Pb.QuoteWordingAsSource(m, 3, XW);
        Pb.IssueProblemBegin(m, Tree(cm), "");
        Pb.IssueProblemSegment(m,
            "You wrote %1, which I read as making use of the phrase %3. This in turn " +
            "has what's called an 'inline' definition, written in a technical notation " +
            "usually needed only by the Standard Rules or other low-level extensions. " +
            "The definition here is '%2' but it seems to be broken. ");
        Pb.IssueProblemSegment(m, message!);
        Pb.IssueProblemEnd(m);
    }

    public static void TcpProblem(CompilerModule cm, Sigil sigil, TcProblemKit? tck, string? prototype)
    {
        var m = cm.Problems;
        if (tck!.IssueError)
        {
            ProblemSigils.ActOnSigil(m, sigil);
            Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
            Pb.QuoteWording(m, 2, tck.EwText);
            Pb.QuoteText(m, 3, tck.Intention);
            Pb.IssueProblemBegin(m, Tree(cm), "");
            Pb.IssueProblemSegment(m, "In the sentence %1, it looks as if you intend '%2' to %3, but ");
            Pb.IssueProblemSegment(m, prototype!);
            Pb.IssueProblemEnd(m);
        }
        tck.FlagProblem = true;
    }

    public static void ObjectProblem(CompilerModule cm, Sigil sigil, Instance? I, string? message, string? explanation)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        CoreProblems.QuoteObject(cm, 1, I);
        Pb.QuoteText(m, 2, message);
        Pb.QuoteText(m, 3, explanation);
        Pb.IssueProblemBegin(m, Tree(cm), explanation);
        Pb.IssueProblemSegment(m, "The %1 %2%S.%L, %3");
        Pb.IssueProblemEnd(m);
    }

    public static void ObjectProblemAtSentence(CompilerModule cm, Sigil sigil, Instance? I, string? message, string? explanation)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
        Pb.QuoteText(m, 2, message);
        Pb.QuoteText(m, 3, explanation);
        CoreProblems.QuoteObject(cm, 4, I);
        Pb.IssueProblemBegin(m, Tree(cm), explanation);
        Pb.IssueProblemSegment(m, "You wrote %1, but the %4 %2%S.%L, %3");
        Pb.IssueProblemEnd(m);
    }

    public static void SubjectProblemAtSentence(CompilerModule cm, Sigil sigil, InferenceSubject? infs, string? message, string? explanation)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
        Pb.QuoteText(m, 2, message);
        Pb.QuoteText(m, 3, explanation);
        CoreProblems.QuoteSubject(cm, 4, infs);
        Pb.IssueProblemBegin(m, Tree(cm), explanation);
        Pb.IssueProblemSegment(m, "You wrote %1, but the %4 %2%S.%L, %3");
        Pb.IssueProblemEnd(m);
    }

    public static void SubjectCreationProblem(CompilerModule cm, Sigil sigil, InferenceSubject? subj, string? message, string? explanation)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        CoreProblems.QuoteSubject(cm, 1, subj);
        Pb.QuoteText(m, 2, message);
        Pb.QuoteText(m, 3, explanation);
        var W = InferenceSubjects.GetNameText(cm, subj);
        if (Wordings.Nonempty(W))
        {
            Pb.QuoteSource(m, 4, Diagrams.NewUnparsedNoun(cm.Linguistics, W));
            Pb.IssueProblemBegin(m, Tree(cm), explanation);
            Pb.IssueProblemSegment(m, "I've made something called %4 but it %2%S.%L, %3");
            Pb.IssueProblemEnd(m);
        }
        else
        {
            Pb.IssueProblemBegin(m, Tree(cm), explanation);
            Pb.IssueProblemSegment(m, "I've made something called '%1' but it %2%S.%L, %3");
            Pb.IssueProblemEnd(m);
        }
    }

    public static void InferenceProblem(CompilerModule cm, Sigil sigil, InferenceSubject? infs, Inference? inf, string? message, string? explanation)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        CoreProblems.QuoteSubject(cm, 1, infs);
        Pb.QuoteSource(m, 2, Inferences.WhereInferred(cm, inf));
        Pb.QuoteText(m, 3, message);
        Pb.QuoteText(m, 4, explanation);
        CoreProblems.QuoteProperty(cm, 5, PropertyInferences.GetProperty(cm, inf));
        Pb.IssueProblemBegin(m, Tree(cm), explanation);
        Pb.IssueProblemSegment(m, "You wrote %2: but the property %5 for the %1 %3%S.%L, %4");
        Pb.IssueProblemEnd(m);
    }

    public static void PropertyProblem(CompilerModule cm, Sigil sigil, Property? prn, string? message, string? explanation)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        CoreProblems.QuoteProperty(cm, 1, prn);
        Pb.QuoteText(m, 2, message);
        Pb.QuoteText(m, 3, explanation);
        Pb.IssueProblemBegin(m, Tree(cm), explanation);
        Pb.IssueProblemSegment(m, "The %1 %2%S.%L, %3");
        Pb.IssueProblemEnd(m);
    }

    public static void ExtensionProblem(CompilerModule cm, Sigil sigil, InformExtension? E, string? message)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        CoreProblems.QuoteExtension(cm, 1, E);
        Pb.QuoteText(m, 2, message);
        Pb.IssueProblemBegin(m, Tree(cm), message);
        Pb.IssueProblemSegment(m, "The extension %1, which your source text makes use of, %2.");
        Pb.IssueProblemEnd(m);
    }

    public static void ReleaseProblem(CompilerModule cm, Sigil sigil, string? message, Filename? name)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteText(m, 1, message);
        var fn = Str.New();
        cm.Foundation.WriteTo(fn, "%f", name);
        Pb.QuoteStream(m, 2, fn);
        Pb.IssueProblemBegin(m, Tree(cm), message);
        Pb.IssueProblemSegment(m, "A problem occurred with the 'Release along with...': " +
            "instructions: %1 (with the file '%2')");
        Pb.IssueProblemEnd(m);
    }

    public static void ReleaseProblemPath(CompilerModule cm, Sigil sigil, string? message, Pathname? path)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteText(m, 1, message);
        var pn = Str.New();
        cm.Foundation.WriteTo(pn, "%p", path);
        Pb.QuoteStream(m, 2, pn);
        Pb.IssueProblemBegin(m, Tree(cm), message);
        Pb.IssueProblemSegment(m, "A problem occurred with the 'Release along with...': " +
            "instructions: %1 (with the file '%2')");
        Pb.IssueProblemEnd(m);
    }

    public static void ReleaseProblemAtSentence(CompilerModule cm, Sigil sigil, string? message, Filename? name)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteText(m, 1, message);
        var fn = Str.New();
        cm.Foundation.WriteTo(fn, "%f", name);
        Pb.QuoteStream(m, 2, fn);
        Pb.QuoteSource(m, 3, cm.Syntax.CurrentSentence);
        Pb.IssueProblemBegin(m, Tree(cm), message);
        Pb.IssueProblemSegment(m, "A problem occurred with the 'Release along with...': " +
            "instructions (%3): %1 (with the file '%2')");
        Pb.IssueProblemEnd(m);
    }

    public static void MapProblem(CompilerModule cm, Sigil sigil, ParseNode? q, string? message)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteSource(m, 1, q);
        Pb.QuoteText(m, 2, message);
        Pb.IssueProblemBegin(m, Tree(cm), "");
        Pb.IssueProblemSegment(m, "You gave as a hint in map-making: %1. %2");
        Pb.IssueProblemEnd(m);
    }

    public static void MapProblemWantedBut(CompilerModule cm, Sigil sigil, ParseNode? q, string? iWantedA, int vw1)
    {
        var m = cm.Problems;
        ProblemSigils.ActOnSigil(m, sigil);
        Pb.QuoteSource(m, 1, q);
        Pb.QuoteText(m, 2, iWantedA);
        Pb.QuoteWording(m, 3, Wordings.OneWord(vw1));
        Pb.IssueProblemBegin(m, Tree(cm), "");
        Pb.IssueProblemSegment(m,
            "You gave as a hint in map-making: %1. But the value '%3' did not " +
            "fit - it should have been %2.");
        Pb.IssueProblemEnd(m);
    }
}
