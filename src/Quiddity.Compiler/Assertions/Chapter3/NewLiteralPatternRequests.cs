// Ported from Inform 7, assertions module: Chapter 3/New Literal Pattern Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>lp_specification</c>.</summary>
public sealed class LpSpecification
{
    public Wording NotationWording;
    public Kind? KindSpecified;
    public int ScaledDir;
    public int ScaleFactor;
    public double ScaleFactorAsDouble;
    public ParseNode? EquivalentValue;
    public double EquivalentValueAsDouble;
    public ParseNode? OffsetValue;
    public double OffsetValueAsDouble;
    public int NumberBase;
    public int UsesRealArithmetic;
    public int NotationOptions;
    public LiteralPatternName? NotationGroups;
    public ParseNode? PartNpList;
}

public sealed partial class AssertionsModule
{
    public const int SingularLpn = 1; // SINGULAR_LPN
    public const int PluralLpn = 2; // PLURAL_LPN
    public const int AbandonLpn = 4; // ABANDON_LPN
    public const int PartsLpc = 1; // PARTS_LPC
    public const int ScalingLpc = 2; // SCALING_LPC
    public const int OffsetLpc = 3; // OFFSET_LPC
    public const int EquivalentLpc = 4; // EQUIVALENT_LPC
    public const int OptionalLso = 1; // OPTIONAL_LSO
    public const int PreambleOptionalLso = 2; // PREAMBLE_OPTIONAL_LSO
    public const int WithLeadingZerosLso = 4; // WITH_LEADING_ZEROS_LSO
    public const int WithoutLeadingZerosLso = 8; // WITHOUT_LEADING_ZEROS_LSO
    public const int MaximumLso = 16; // MAXIMUM_LSO
    public const int MinimumLso = 32; // MINIMUM_LSO
    public const int DigitsTextLso = 64; // DIGITS_TEXT_LSO
    public const int ValuesTextLso = 128; // VALUES_TEXT_LSO
    public const int KindLso = 256; // KIND_LSO
    public const int BaseLso = 512; // BASE_LSO
    public const int BaseMaskLso = 65024; // BASE_MASK_LSO
    public const int MinDigitsLso = 65536; // MIN_DIGITS_LSO
    public const int MinDigitsMaskLso = 8323072; // MIN_DIGITS_MASK_LSO
    public const int MaxDigitsLso = 16777216; // MAX_DIGITS_LSO
    public const int MaxDigitsMaskLso = 2130706432; // MAX_DIGITS_MASK_LSO

    public LpSpecification Glps = new(); // glps
}

public static partial class LPRequests
{
    private const string SourceFile = "inform7/assertions-module/Chapter 3/New Literal Pattern Requests.w";

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static int SpecifiesSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft: // "10'23 specifies a running time."
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpAlternativeList, SW) != 0)
                {
                    var S = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, OW) != 0)
                    {
                        var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                        V!.Next = S;
                        V.Next!.Next = O;
                        return 1;
                    }
                }
                break;
            case AssertionsModule.Pass1Smft:
                NewList(cm, V!.Next, V.Next!.Next, null);
                break;
        }
        return 0;
    }

    public static void Initialise(CompilerModule cm, LpSpecification? lps)
    {
        lps!.ScaledDir = KindsScalings.LpScaledUp;
        lps.ScaleFactor = 1;
        lps.ScaleFactorAsDouble = 1.0;
        lps.EquivalentValueAsDouble = 0.0;
        lps.EquivalentValue = null;
        lps.OffsetValueAsDouble = 0.0;
        lps.OffsetValue = null;
        lps.NumberBase = 10;
        lps.UsesRealArithmetic = 0;
        lps.NotationOptions = 0;
        lps.NotationGroups = null;
        lps.NotationWording = Wordings.EmptyWording;
        lps.PartNpList = null;
    }

    public static LiteralPattern? NewList(CompilerModule cm, ParseNode? p, ParseNode? q, LiteralPattern? m)
    {
        if (Node.GetType(p) == Diagrams.AndNt)
        {
            m = NewList(cm, p!.Down, q, m);
            return NewList(cm, p.Down!.Next, q, m);
        }
        var glps = cm.Assertions.Glps;
        var nts = cm.Assertions.Nonterminals;
        Initialise(cm, glps);
        // Parse the object noun phrase of the specifies sentence
        glps.OffsetValue = null;
        cm.Words.Preform.ParseNtAgainstWordRange(nts.SpecifiesSentenceObject, Node.GetText(q));
        switch (cm.Words.Nonterminals.MostRecentResult)
        {
            case AssertionsModule.PartsLpc: glps.PartNpList = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP; break;
            case AssertionsModule.ScalingLpc: break;
        }
        if (glps.KindSpecified is null) return m;
        // Parse the subject noun phrase of the specifies sentence
        cm.Words.Preform.ParseNtAgainstWordRange(nts.SpecifiesSentenceSubject, Node.GetText(p));
        glps.NotationWording = nts.SpecifiesSentenceSubject.GetRW(1);
        glps.NotationOptions = cm.Words.Nonterminals.MostRecentResult;
        glps.NotationGroups = (LiteralPatternName?)cm.Words.Nonterminals.MostRecentResultP;
        if ((glps.NotationOptions & AssertionsModule.AbandonLpn) != 0) return m;
        return LiteralPatterns.NewLiteralSpecificationInner(cm, glps, p, q, m);
    }

    public static LiteralPatternName? Compose(CompilerModule cm, LiteralPatternName? A, LiteralPatternName? B)
    {
        if (A is null) return B;
        A.NextWithRp = B;
        return A;
    }

    public static ParseNode? Mark(CompilerModule cm, ParseNode? A, int N, Kind? K, int MI, int MA, int DT, int VT)
    {
        if (A is not null)
        {
            Annotations.WriteInt(A, CoreModule.LpeOptionsAnnot, N);
            if ((N & AssertionsModule.KindLso) != 0) Annotations.WriteObject(A, CoreModule.CorrespondingKindAnnot, K);
            if ((N & AssertionsModule.MinimumLso) != 0) Annotations.WriteInt(A, CoreModule.LpeMinAnnot, MI);
            if ((N & AssertionsModule.MaximumLso) != 0) Annotations.WriteInt(A, CoreModule.LpeMaxAnnot, MA);
            if ((N & AssertionsModule.DigitsTextLso) != 0) Annotations.WriteInt(A, CoreModule.LpeDigitsAnnot, DT);
            if ((N & AssertionsModule.ValuesTextLso) != 0) Annotations.WriteInt(A, CoreModule.LpeValuesAnnot, VT);
        }
        return A;
    }
}

public sealed partial class AssertionsNonterminals
{
    /// <summary>Upstream's Preform variable <c>&lt;&lt;kind:corresponding&gt;&gt;</c>.</summary>
    public Kind? KindCorresponding;

    /// <summary>Upstream's Preform variable <c>&lt;&lt;min_part_val&gt;&gt;</c>.</summary>
    public int MinPartVal;

    /// <summary>Upstream's Preform variable <c>&lt;&lt;max_part_val&gt;&gt;</c>.</summary>
    public int MaxPartVal;

    /// <summary>Upstream's Preform variable <c>&lt;&lt;digits_wd_val&gt;&gt;</c>.</summary>
    public int DigitsWdVal;

    /// <summary>Upstream's Preform variable <c>&lt;&lt;values_wd_val&gt;&gt;</c>.</summary>
    public int ValuesWdVal;

    private bool Lookahead => Module!.Words.Preform.PreformLookaheadMode;

    private void MultiplyingNonKOVsProblem()
    {
        var cm = Module!;
        if (!Lookahead)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), LPRequests.P("PM_MultiplyingNonKOVs", 181),
                "only kinds of value can be multiplied or subtracted here",
                "and only in a sentence like 'A length times a length specifies an area.'");
    }

    private int SpecifiesSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var glps = cm.Assertions.Glps;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1:
                KindsDimensions.DimSetMultiplication(cm.Kinds, (Kind?)rp[1], (Kind?)rp[2], glps.KindSpecified);
                x = AssertionsModule.AbandonLpn;
                break;
            case 2:
            case 4:
                MultiplyingNonKOVsProblem();
                x = AssertionsModule.AbandonLpn;
                xp = null;
                break;
            case 3:
                KindsDimensions.DimSetSubtraction(cm.Kinds, (Kind?)rp[1], (Kind?)rp[2], glps.KindSpecified);
                x = AssertionsModule.AbandonLpn;
                break;
            case 5: x = 0; xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LpGroupListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1] | r[2]; xp = LPRequests.Compose(Module!, (LiteralPatternName?)rp[1], (LiteralPatternName?)rp[2]); break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LpGroupTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LpGroupC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = AssertionsModule.SingularLpn; xp = null; break;
            case 1: x = AssertionsModule.PluralLpn; xp = null; break;
            case 2: x = 0; xp = LiteralPatterns.NewLpn(cm, Wordings.EmptyWording, (LiteralPatternName?)rp[1]); break;
            case 3: x = 0; xp = LiteralPatterns.NewLpn(cm, w, null); break;
            case 4:
                if (!Lookahead)
                {
                    var pm = cm.Problems;
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(pm, 2, w);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), LPRequests.P("PM_BadLPNameOption", 190));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "In the specification %1, I was expecting that '%2' would be an optional " +
                        "note about one of the notations: it should have been one of 'singular', " +
                        "'plural' or 'in ...'.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
                x = AssertionsModule.AbandonLpn;
                xp = null;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SpecifiesSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = 0; xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int KindSpecifiedWithBaseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var glps = cm.Assertions.Glps;
        switch (r[0])
        {
            case 0: x = 0; xp = null; glps.NumberBase = r[2]; glps.KindSpecified = (Kind?)rp[1]; break;
            case 1: x = 0; xp = null; glps.KindSpecified = (Kind?)rp[1]; break;
            case 2:
                if (!Lookahead)
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), LPRequests.P("PM_LPNotKOV", 273),
                        "you can only specify ways to write kinds of value",
                        "as created with sentences like 'A weight is a kind of value.'");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NumberBaseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 2; xp = null; break;
            case 1: x = 8; xp = null; break;
            case 2: x = 10; xp = null; break;
            case 3: x = 16; xp = null; break;
            case 4: x = r[1]; xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LpSpecificationTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var glps = cm.Assertions.Glps;
        switch (r[0])
        {
            case 0: x = AssertionsModule.PartsLpc; xp = rp[1]; break;
            case 1: x = AssertionsModule.ScalingLpc; break;
            case 2:
                glps.OffsetValueAsDouble = LiteralPatterns.GetLatestReal(cm);
                glps.OffsetValue = (ParseNode?)rp[2];
                x = AssertionsModule.ScalingLpc;
                break;
            case 3:
                glps.OffsetValueAsDouble = LiteralPatterns.GetLatestReal(cm);
                glps.OffsetValue = (ParseNode?)rp[1];
                x = AssertionsModule.OffsetLpc;
                break;
            case 4:
                glps.EquivalentValueAsDouble = LiteralPatterns.GetLatestReal(cm);
                glps.EquivalentValue = (ParseNode?)rp[1];
                x = AssertionsModule.EquivalentLpc;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ScalingInstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var glps = Module!.Assertions.Glps;
        switch (r[0])
        {
            case 0: x = AssertionsModule.ScalingLpc; glps.ScaledDir = KindsScalings.LpScaledUp; break;
            case 1: x = AssertionsModule.ScalingLpc; glps.ScaledDir = KindsScalings.LpScaledDown; break;
            case 2: x = AssertionsModule.ScalingLpc; glps.ScaledDir = KindsScalings.LpScaledAt; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ScalingAmountC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var glps = cm.Assertions.Glps;
        switch (r[0])
        {
            case 0:
                glps.ScaleFactor = r[1];
                glps.ScaleFactorAsDouble = r[1];
                break;
            case 1:
                glps.ScaleFactor = 1;
                glps.ScaleFactorAsDouble = LiteralPatterns.GetLatestReal(cm);
                glps.UsesRealArithmetic = 1;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LpPartListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
            case 1:
            case 2: x = 0; xp = Node.Compose((ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 3: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LpPartC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
                x = 0;
                xp = LPRequests.Mark(Module!, (ParseNode?)rp[1], r[2], KindCorresponding, MinPartVal, MaxPartVal, DigitsWdVal, ValuesWdVal);
                break;
            case 1: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LpPartOptionListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1] | r[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int LpPartOptionTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private void DigitCountProblem(int line)
    {
        var cm = Module!;
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), LPRequests.P("...", line),
            "the digit count in a named part has to be at least 1",
            "for obvious reasons.");
    }

    private int LpPartOptionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = AssertionsModule.OptionalLso; break;
            case 1: x = AssertionsModule.PreambleOptionalLso; break;
            case 2: x = AssertionsModule.WithLeadingZerosLso; break;
            case 3: x = AssertionsModule.WithoutLeadingZerosLso; break;
            case 4: x = AssertionsModule.BaseLso * r[1]; break;
            case 5:
                x = MinPartVal = r[1];
                MaxPartVal = r[2];
                if (r[1] > r[2])
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), LPRequests.P("...", 323),
                        "the minimum value for a named part cannot be greater than the maximum",
                        "or it would be impossible for any value of this kind to exist.");
                x = AssertionsModule.MinimumLso + AssertionsModule.MaximumLso;
                break;
            case 6:
                if (r[1] < 1) DigitCountProblem(344);
                x = AssertionsModule.MaxDigitsLso * r[1] + AssertionsModule.BaseLso * r[2];
                break;
            case 7:
                if (r[1] < 1) DigitCountProblem(330);
                x = AssertionsModule.MaxDigitsLso * r[1];
                break;
            case 8:
                if (r[1] < 1) DigitCountProblem(351);
                x = AssertionsModule.MaxDigitsLso * r[1] + AssertionsModule.MinDigitsLso * r[1] +
                    AssertionsModule.BaseLso * r[2] + AssertionsModule.WithLeadingZerosLso;
                break;
            case 9:
                if (r[1] < 1) DigitCountProblem(337);
                x = AssertionsModule.MaxDigitsLso * r[1] + AssertionsModule.MinDigitsLso * r[1] +
                    AssertionsModule.WithLeadingZerosLso;
                break;
            case 10:
                x = DigitsWdVal = Wordings.FirstWn(LpPartOption.RangeResult[1]);
                x = AssertionsModule.DigitsTextLso;
                break;
            case 11:
                x = ValuesWdVal = Wordings.FirstWn(LpPartOption.RangeResult[1]);
                x = AssertionsModule.ValuesTextLso;
                break;
            case 12: x = AssertionsModule.KindLso; xp = KindCorresponding = (Kind?)rp[1]; break;
            case 13: x = AssertionsModule.KindLso; xp = KindCorresponding = (Kind?)rp[2]; break;
            case 14:
                if (!Lookahead)
                {
                    var pm = cm.Problems;
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(pm, 2, w);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), LPRequests.P("PM_BadLPPartOption", 360));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "In the specification %1, I was expecting that '%2' would be an optional " +
                        "note about one of the parts: it should have been one of 'optional', " +
                        "'preamble optional' or 'without leading zeros'.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}
