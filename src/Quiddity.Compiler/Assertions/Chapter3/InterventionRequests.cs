// Ported from Inform 7, assertions module: Chapter 3/Intervention Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>source_text_intervention</c>.</summary>
public sealed class SourceTextIntervention : Allocated
{
    public int Stage;
    public TextStream? Segment;
    public TextStream? Part;
    public TextStream? Seg;
    public InferenceSubject? InfsToIncludeWith;
    public TextStream? Matter;
    public ParseNode? WhereMade;
    public TextStream? Replacing;
}

public sealed partial class AssertionsModule
{
    public const int SegmentLevelInc = 1; // SEGMENT_LEVEL_INC
    public const int SectionLevelInc = 2; // SECTION_LEVEL_INC
    public const int WhenDefiningInc = 3; // WHEN_DEFINING_INC
    public const int AsPreformInc = 4; // AS_PREFORM_INC
    public const int ReplacingInc = 5; // REPLACING_INC
    public const int BeforeLinkStage = 1; // BEFORE_LINK_STAGE
    public const int InsteadLinkStage = 2; // INSTEAD_LINK_STAGE
    public const int AfterLinkStage = 3; // AFTER_LINK_STAGE
    public const int EarlyLinkStage = 4; // EARLY_LINK_STAGE

    public int InclusionSide; // inclusion_side
    public int SectionInclusionWn; // section_inclusion_wn
    public int SegmentInclusionWn; // segment_inclusion_wn
}

public sealed partial class AssertionsNonterminals
{
    private const string InterventionW = "inform7/assertions-module/Chapter 3/Intervention Requests.w";

    private int Inform6InclusionLocationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var a = cm.Assertions;
        switch (r[0])
        {
            case 0:
                a.InclusionSide = r[1];
                a.SegmentInclusionWn = r[2];
                x = AssertionsModule.SegmentLevelInc;
                xp = null;
                break;
            case 1:
                a.InclusionSide = r[1];
                a.SectionInclusionWn = r[2];
                a.SegmentInclusionWn = r[3];
                x = AssertionsModule.SegmentLevelInc;
                xp = null;
                break;
            case 2: x = AssertionsModule.WhenDefiningInc; xp = rp[1]; break;
            case 3: x = AssertionsModule.ReplacingInc; break;
            case 4:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_WhenDefiningUnknown", InterventionW, 63),
                    "I do not understand what definition you're referring to",
                    "so I can't make an Inter inclusion there.");
                x = AssertionsModule.SegmentLevelInc;
                xp = null;
                break;
            case 5:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_BeforeTheLibrary", InterventionW, 77),
                    "this syntax was withdrawn in January 2008",
                    "but the effect you want can probably be achieved by just deleting the " +
                    "words 'before the library.'");
                x = AssertionsModule.SegmentLevelInc;
                xp = null;
                break;
            case 6: x = AssertionsModule.AsPreformInc; xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int InclusionSideC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = AssertionsModule.BeforeLinkStage; break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_IncludeInsteadOf", InterventionW, 69),
                    "this syntax was withdrawn in April 2022",
                    "in favour of a more finely controlled inclusion command. See the manual, " +
                    "but you can probably get what you want using 'replacing \"SomeFunctionName\".' " +
                    "rather than 'instead of ...'.");
                x = AssertionsModule.SegmentLevelInc;
                xp = null;
                break;
            case 2: x = AssertionsModule.AfterLinkStage; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class InterventionRequests
{
    public static void Make(CompilerModule cm, ParseNode? PN)
    {
        var a = cm.Assertions;
        var f = cm.Foundation;
        cm.Syntax.CurrentSentence = PN;
        var IW = Node.GetText(PN);
        IW = Wordings.TrimFirstWord(Wordings.TrimFirstWord(Wordings.TrimFirstWord(IW)));
        if (Wordings.Empty(IW))
        {
            // Make a plain inclusion
            Remember(cm, AssertionsModule.AfterLinkStage, null, null, PN, null, null);
        }
        else
        {
            var problem = true;
            var nt = a.Nonterminals.Inform6InclusionLocation;
            if (cm.Words.Preform.ParseNtAgainstWordRange(nt, IW) != 0)
            {
                problem = false;
                switch (cm.Words.Nonterminals.MostRecentResult)
                {
                    case AssertionsModule.SegmentLevelInc:
                        {
                            cm.Words.Word.Dequote(a.SegmentInclusionWn);
                            var seg = Str.New();
                            f.WriteTo(seg, "%W", Wordings.OneWord(a.SegmentInclusionWn));
                            Remember(cm, a.InclusionSide, seg, null, PN, null, null);
                            break;
                        }
                    case AssertionsModule.SectionLevelInc:
                        {
                            cm.Words.Word.Dequote(a.SectionInclusionWn);
                            cm.Words.Word.Dequote(a.SegmentInclusionWn);
                            var sec = Str.New();
                            var seg = Str.New();
                            f.WriteTo(sec, "%W", Wordings.OneWord(a.SectionInclusionWn));
                            f.WriteTo(seg, "%W", Wordings.OneWord(a.SegmentInclusionWn));
                            Remember(cm, a.InclusionSide, seg, sec, PN, null, null);
                            break;
                        }
                    case AssertionsModule.WhenDefiningInc:
                        {
                            var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                            var infs = InferenceSubjects.FromSpecification(cm, spec);
                            if (infs is not null) RememberForSubject(cm, PN, infs);
                            else problem = true;
                            break;
                        }
                    case AssertionsModule.ReplacingInc:
                        {
                            var W = nt.GetRW(1);
                            var wn = Wordings.FirstWn(W);
                            cm.Words.Word.Dequote(wn);
                            var X = Str.New();
                            f.WriteTo(X, "%W", W);
                            Remember(cm, AssertionsModule.AfterLinkStage, null, null, PN, null, X);
                            break;
                        }
                    case AssertionsModule.AsPreformInc: return;
                }
            }
            if (problem)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_BadI6Inclusion", "inform7/assertions-module/Chapter 3/Intervention Requests.w", 160),
                    "this is not a form of Inter code inclusion I recognise",
                    "because the clause at the end telling me where to put the code excerpt is not " +
                    "one of the possibilities I know.");
            }
        }
    }

    public static SourceTextIntervention? NewSti(CompilerModule cm, ParseNode? p)
    {
        var sti = cm.Foundation.Memory.Create<SourceTextIntervention>();
        sti.WhereMade = cm.Syntax.CurrentSentence;
        sti.Stage = AssertionsModule.AfterLinkStage;
        sti.Segment = null;
        sti.Part = null;
        var sf = cm.Words.Lexer.WordRawText(Wordings.FirstWn(Node.GetText(p)) + 2);
        sti.Matter = Str.New();
        cm.Foundation.WriteTo(sti.Matter, "%w", sf);
        sti.Seg = null;
        sti.Replacing = null;
        return sti;
    }

    public static void RememberForSubject(CompilerModule cm, ParseNode? p, InferenceSubject? infs)
    {
        var sti = NewSti(cm, p)!;
        sti.InfsToIncludeWith = infs;
    }

    public static void Remember(CompilerModule cm, int stage, TextStream? segment, TextStream? part, ParseNode? p, TextStream? seg, TextStream? rep)
    {
        var sti = NewSti(cm, p)!;
        sti.Stage = stage;
        sti.Segment = Str.Duplicate(segment);
        sti.Part = Str.Duplicate(part);
        sti.Seg = Str.Duplicate(seg);
        sti.Replacing = Str.Duplicate(rep);
    }
}
