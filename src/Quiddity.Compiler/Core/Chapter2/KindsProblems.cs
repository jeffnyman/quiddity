// Ported from Inform 7, core module: Chapter 2/Kinds Problems.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Core;

public static partial class KindsProblems
{
    private const string Section = "Chapter 2/Kinds Problems.w";

    private static Sigil P(string name, int line) => CoreSigil.P(name, Section, line);

    public static void KindsProblemHandler(CompilerModule cm, int errNo, ParseNode? pn, TextStream? E, Kind? K1, Kind? K2)
    {
        var m = cm.Problems;
        var T = Task.SyntaxTree(cm);
        switch (errNo)
        {
            case KindsModule.DimensionRedundantKindError:
                StandardProblems.SentenceProblem(m, T, P("PM_DimensionRedundant", 16),
                    "multiplication rules can only be given once",
                    "and this combination is already established.");
                break;
            case KindsModule.DimensionNotBaseKOVKindError:
                StandardProblems.SentenceProblem(m, T, P("PM_DimensionNotBaseKOV", 21),
                    "multiplication rules can only involve simple kinds of value",
                    "rather than complicated ones such as lists of other values.");
                break;
            case KindsModule.ImproperSubtractionKindError:
                StandardProblems.SentenceProblem(m, T, P("PM_ImproperSubtractionKOV", 26),
                    "we can only specify the result of one kind minus itself",
                    "and moreover it has to be a dimensionless kind.");
                break;
            case KindsModule.NonDimensionalKindError:
                StandardProblems.SentenceProblem(m, T, P("PM_NonDimensional", 31),
                    "multiplication rules can only be given between kinds of " +
                    "value which are known to be numerical",
                    "and not all of these are. Saying something like 'Pressure is a " +
                    "kind of value.' is not enough - you may think 'pressure' ought " +
                    "to be numerical, but Inform doesn't know that yet. You need " +
                    "to add something like '100 Pa specifies a pressure.' before " +
                    "Inform will realise.");
                break;
            case KindsModule.UnitSequenceOverflowKindError:
                StandardProblems.SentenceProblem(m, T, P("PM_UnitSequenceOverflow", 41),
                    "reading that sentence led me into calculating such a complicated " +
                    "kind of value that I ran out of memory",
                    "which my programmer really didn't expect to happen. I think you " +
                    "must have made an awful lot of numerical kinds of value, and " +
                    "then specified how they multiply so that one of them became " +
                    "weirdly tricky. Can you simplify?");
                break;
            case KindsModule.DimensionsInconsistentKindError:
                StandardProblems.SentenceProblem(m, T, P("PM_DimensionsInconsistent", 50),
                    "this is inconsistent with what is already known about those kinds of value",
                    "all three of which already have well-established relationships - see the " +
                    "Kinds index for more.");
                break;
            case KindsModule.KindUnalterableKindError:
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteSource(m, 2, pn);
                CoreProblems.QuoteKind(cm, 3, K1);
                CoreProblems.QuoteKind(cm, 4, K2);
                StandardProblems.HandmadeProblem(m, T, P("PM_KindUnalterable", 60));
                Pb.IssueProblemSegment(m,
                    "You wrote %1, but that seems to contradict %2, as %3 and %4 " +
                    "are incompatible. (If %3 were a kind of %4 or vice versa " +
                    "there'd be no problem, but they aren't.)");
                Pb.IssueProblemEnd(m);
                break;
            case KindsModule.KindsCircularKindError:
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteSource(m, 2, pn);
                CoreProblems.QuoteKind(cm, 3, K1);
                CoreProblems.QuoteKind(cm, 4, K2);
                StandardProblems.HandmadeProblem(m, T, P("PM_KindsCircular", 72));
                Pb.IssueProblemSegment(m,
                    "You wrote %1, but that seems to contradict %2, as it would " +
                    "make a circularity with %3 and %4 each being kinds of the " +
                    "other.");
                Pb.IssueProblemEnd(m);
                break;
            case KindsModule.KindsCircular2KindError:
                Pb.QuoteSource(m, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteSource(m, 2, pn);
                CoreProblems.QuoteKind(cm, 3, K1);
                CoreProblems.QuoteKind(cm, 4, K2);
                StandardProblems.HandmadeProblem(m, T, P("PM_KindsCircular2", 84));
                Pb.IssueProblemSegment(m,
                    "You wrote %1, but that seems to make %3 a kind of itself, which " +
                    "cannot make sense.");
                Pb.IssueProblemEnd(m);
                break;
            case KindsModule.LPCantScaleYetKindError:
                StandardProblems.SentenceProblem(m, T, P("PM_LPCantScaleYet", 91),
                    "this tries to scale up or down a value which so far has no point of " +
                    "reference to scale from",
                    "which is impossible.");
                break;
            case KindsModule.LPCantScaleTwiceKindError:
                StandardProblems.SentenceProblem(m, T, P("PM_LPCantScaleTwice", 97),
                    "this tries to specify the scaling for a kind of value whose " +
                    "scaling is already established",
                    "which is impossible.");
                break;
            case KindsModule.NeptuneErrorKindError:
                Pb.QuoteStream(m, 1, E);
                StandardProblems.HandmadeProblem(m, T, P("Untestable", 104));
                Pb.IssueProblemSegment(m,
                    "One of the so-called Neptune files used to configure the kinds of value " +
                    "built into Inform contained an error. Either there is something wrong with " +
                    "this installation of Inform, or new Neptune files are being tried out but " +
                    "do not yet work. Specifically: '%1'.");
                Pb.IssueProblemEnd(m);
                break;
            default:
                InternalErrorException.Raise("unimplemented problem message", "inform7/core-module/Chapter 2/Kinds Problems.w", 112);
                break;
        }
    }
}
