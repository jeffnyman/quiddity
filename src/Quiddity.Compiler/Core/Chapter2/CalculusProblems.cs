// Ported from Inform 7, core module: Chapter 2/Calculus Problems.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Core;

public static partial class CalculusProblems
{
    private const string Section = "Chapter 2/Calculus Problems.w";

    private static Sigil P(string name, int line) => CoreSigil.P(name, Section, line);

    public static void IssueProblem(CompilerModule cm, int errNo, ParseNode? spec, Wording W, Kind? K1, Kind? K2, BinaryPredicate? bp, TcProblemKit? tck)
    {
        var m = cm.Problems;
        var T = Task.SyntaxTree(cm);
        switch (errNo)
        {
            case TypecheckPropositions.BareKindVariableCalcError:
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(m, T, P("PM_BareKindVariable", 17));
                Pb.IssueProblemSegment(m,
                    "The sentence %1 seems to use a kind variable by its letter " +
                    "alone in the context of a noun, which Inform doesn't allow. " +
                    "It's fine to say 'if the noun is a K', for example, but " +
                    "not 'if K is number'. By putting 'a' or 'an' in front of the " +
                    "kind variable, you make clear that I'm supposed to perform " +
                    "matching against a description.");
                Pb.IssueProblemEnd(m);
                break;
            case TypecheckPropositions.ConstantFailedCalcError:
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteWording(m, 2, Node.GetText(spec));
                StandardProblems.HandmadeProblem(m, T, P("BelievedImpossible", 30));
                Pb.IssueProblemSegment(m,
                    "The sentence %1 seems to contain a value '%2' which I can't make " +
                    "any sense of.");
                Pb.IssueProblemEnd(m);
                break;
            case TypecheckPropositions.UnaryMisappliedCalcError:
                Pb.QuoteWording(m, 4, W);
                CoreProblems.QuoteKind(cm, 5, K1);
                CoreStandardProblems.TcpProblem(cm, P("PM_AdjectiveMisapplied", 39), tck,
                    "that seems to involve applying the adjective '%4' to %5 - and I " +
                    "have no definition of it which would apply in that situation. " +
                    "(Try looking it up in the Lexicon part of the Phrasebook index " +
                    "to see what definition(s) '%4' has.)");
                break;
            case TypecheckPropositions.ComparisonFailedCalcError:
                {
                    CoreProblems.QuoteKind(cm, 4, K1);
                    CoreProblems.QuoteKind(cm, 5, K2);
                    string msg;
                    var vm = cm.Values;
                    if ((Quiddity.Kinds.Kinds.Eq(K1, vm.KTime) && Quiddity.Kinds.Kinds.Eq(K2, vm.KTimePeriod)) ||
                        (Quiddity.Kinds.Kinds.Eq(K2, vm.KTime) && Quiddity.Kinds.Kinds.Eq(K1, vm.KTimePeriod)))
                        msg = "that would mean comparing two kinds of value which cannot mix - " +
                            "%4 and %5 - so this must be incorrect. Note that 'time period', " +
                            "introduced in Inform in 2024, holds values like '10 minutes', " +
                            "and is not the same kind as 'time', which is for times of day " +
                            "like '6:12 PM'. (Before 2024, the same kind was used for both.)";
                    else
                        msg = "that would mean comparing two kinds of value which cannot mix - " +
                            "%4 and %5 - so this must be incorrect.";
                    CoreStandardProblems.TcpProblem(cm, P("PM_ComparisonFailed", 59), tck, msg);
                    break;
                }
            case TypecheckPropositions.BadUniversal1CalcError:
                CoreProblems.QuoteKind(cm, 4, K1);
                CoreStandardProblems.TcpProblem(cm, P("PM_BadUniversal1", 63), tck,
                    "that asks whether something relates something, and in Inform 'to relate' " +
                    "means that a particular relation applies between two things. Here, though, " +
                    "we have %4 rather than the name of a relation.");
                break;
            case TypecheckPropositions.BadUniversal2CalcError:
                CoreProblems.QuoteKind(cm, 4, K1);
                CoreStandardProblems.TcpProblem(cm, P("BelievedImpossible", 70), tck,
                    "that asks whether something relates something, and in Inform 'to relate' " +
                    "means that a particular relation applies between two things. Here, though, " +
                    "we have %4 rather than the combination of the two things.");
                break;
            case TypecheckPropositions.BinaryMisapplied1CalcError:
                CoreProblems.QuoteKind(cm, 4, K1);
                CoreProblems.QuoteKind(cm, 5, K2);
                CoreProblems.QuoteRelation(cm, 6, bp);
                CoreStandardProblems.TcpProblem(cm, P("PM_TypeCheckBP2a", 79), tck,
                    "that doesn't work because you use %6 with %4 instead of %5.");
                break;
            case TypecheckPropositions.BinaryMisapplied2CalcError:
                CoreProblems.QuoteKind(cm, 4, K1);
                CoreProblems.QuoteKind(cm, 5, K2);
                CoreProblems.QuoteRelation(cm, 6, bp);
                CoreStandardProblems.TcpProblem(cm, P("PM_TypeCheckBP2", 86), tck,
                    "that would mean applying %6 to kinds of value which do not " +
                    "fit - %4 and %5 - so this must be incorrect.");
                break;
            case TypecheckPropositions.KindMismatchCalcError:
                CoreProblems.QuoteKind(cm, 4, K1);
                CoreProblems.QuoteKind(cm, 5, K2);
                CoreStandardProblems.TcpProblem(cm, P("PM_TypeCheckKind", 93), tck,
                    "%4 cannot be %5, so this must be incorrect.");
                break;
            default:
                InternalErrorException.Raise("unknown calculus error", "inform7/core-module/Chapter 2/Calculus Problems.w", 97);
                break;
        }
    }
}
