// Ported from Inform 7, linguistics module: Chapter 2/Determiners and Quantifiers.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>A generalised quantifier, such as "for all" (upstream's <c>quantifier</c>).</summary>
public sealed class Quantifier : Allocated
{
    /// <summary>
    /// The Inter opcode to compare successes against the threshold (upstream's
    /// <c>operator_prim</c>, present only with <c>CORE_MODULE</c>), from
    /// <see cref="LinguisticsModule.QuantifierOperatorPrim"/>.
    /// </summary>
    public uint OperatorPrim;

    /// <summary>The comparison operator, as upstream writes it when creating the quantifier.</summary>
    public string Operator = "";

    public int TCoefficient;

    /// <summary>Tests the complement of the set, not the set of matches.</summary>
    public bool IsComplementary;

    /// <summary>Can be asserted true or false using "now".</summary>
    public bool CanBeUsedInNow;

    /// <summary>Can be used in assertion sentences.</summary>
    public bool CanBeUsedInAssertions;

    /// <summary>The logically converse determiner.</summary>
    public Quantifier? NegatedQuant;

    /// <summary>A format, to be used in the debugging log when logging propositions.</summary>
    public string LogText = "";
}

/// <summary>A determiner, such as "at least" (upstream's <c>determiner</c>).</summary>
public sealed class Determiner : Allocated
{
    /// <summary>Can the word "not" come before this?</summary>
    public bool AllowsPrefixedNot;

    /// <summary>Which is allowed to be empty.</summary>
    public WordAssemblage TextOfDet;

    /// <summary>Does a number follow? (for "at least N", for example)</summary>
    public bool TakesNumber;

    public Quantifier QuantifierMeant = null!;

    /// <summary>Used in the Phrasebook index lexicon.</summary>
    public string? IndexText;

    public LinguisticStockItem InStock = null!;
}

/// <summary>Determiners and quantifiers (upstream's <c>Quantifiers::</c>).</summary>
public static class Quantifiers
{
    public const int AllDetName = 0;
    public const int EachDetName = 1;
    public const int EveryDetName = 2;
    public const int NoDetName = 3;
    public const int NoneDetName = 4;
    public const int SomeDetName = 5;
    public const int AnyDetName = 6;
    public const int AllButDetName = 7;
    public const int AllExceptDetName = 8;
    public const int AlmostAllDetName = 9;
    public const int AlmostNoDetName = 10;
    public const int MostDetName = 11;
    public const int UnderHalfDetName = 12;
    public const int AtLeastDetName = 13;
    public const int AtMostDetName = 14;
    public const int ExactlyDetName = 15;
    public const int FewerThanDetName = 16;
    public const int LessThanDetName = 17;
    public const int MoreThanDetName = 18;
    public const int GreaterThanDetName = 19;
    public const int OtherThanDetName = 20;

    internal static void CreateCategory(LinguisticsModule m)
    {
        m.DeterminersCategory = Stock.NewCategory(m, Str.Literal("determiner"));
        m.DeterminersCategory.LogItem = (cat, data) =>
        {
            var d = (Determiner)data!;
            m.Foundation.Log("'%A' --> %s", d.TextOfDet, d.QuantifierMeant.LogText);
        };
    }

    public static Quantifier QuantNew(LinguisticsModule m, string op, int t, bool isComp, string text)
    {
        var quant = m.Foundation.Memory.Create<Quantifier>();
        quant.Operator = op;
        if (m.QuantifierOperatorPrim is not null)
        {
            if (op is not ("==" or "~=" or ">=" or ">" or "<=" or "<"))
                InternalErrorException.Raise("unfamiliar operator", "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w", 126);
            quant.OperatorPrim = m.QuantifierOperatorPrim(op);
        }
        quant.TCoefficient = t;
        quant.IsComplementary = isComp;
        quant.CanBeUsedInNow = false;
        quant.CanBeUsedInAssertions = false;
        quant.NegatedQuant = null;
        quant.LogText = text;
        return quant;
    }

    public static void QuantsNegateEachOther(Quantifier qx, Quantifier qy)
    {
        qx.NegatedQuant = qy;
        qy.NegatedQuant = qx;
    }

    public static Quantifier? GetNegation(Quantifier quant) => quant.NegatedQuant;

    public static void Log(LinguisticsModule m, TextStream? output, Quantifier? quant, int parameter)
    {
        if (quant is null)
        {
            m.Foundation.WriteTo(output, "<NULL-QUANTIFIER>");
            return;
        }
        m.Foundation.WriteTo(output, quant.LogText, parameter);
    }

    public static bool IsNowAssertable(Quantifier quant) => quant.CanBeUsedInNow;

    public static bool CanBeUsedInAssertions(Quantifier quant) => quant.CanBeUsedInAssertions;

    public static Determiner DetNew(LinguisticsModule m, bool not, int pr, bool num, Quantifier? quant, string? text)
    {
        WordAssemblage wa;
        if (pr < 0) wa = WordAssemblages.Lit0();
        else wa = PreformUtilities.WordingOf(m.Nonterminals.DeterminerNames, pr);
        var det = m.Foundation.Memory.Create<Determiner>();
        det.TextOfDet = wa;
        det.TakesNumber = num;
        det.AllowsPrefixedNot = not;
        det.QuantifierMeant = quant!;
        if (quant is null) InternalErrorException.Raise("created meaningless quantifier", "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w", 338);
        det.IndexText = text;
        det.InStock = Stock.New(m, m.DeterminersCategory, det);
        return det;
    }

    /// <summary>
    /// Looks for a determiner at the start of the text: returns the word number after it,
    /// setting the parameter and quantifier, or -1 if there is none.
    /// </summary>
    public static int ParseAgainstText(LinguisticsModule m, Wording wd, ref int whichP, ref Quantifier? whichQuant)
    {
        var preform = m.Words.Preform;
        var nts = m.Nonterminals;
        if (preform.ParseNtAgainstWordRange(nts.ExcludedFromDeterminers, wd) != 0) return -1;
        var notFlag = preform.ParseNtAgainstWordRange(nts.NegatedClause, wd) != 0;
        if (notFlag) wd = nts.NegatedClause.GetRW(1);
        whichP = -1;
        whichQuant = null;
        foreach (var det in m.Foundation.Memory.LoopBackwardsOver<Determiner>())
        {
            if (notFlag && !det.AllowsPrefixedNot) continue;
            var xw = DetParseAgainstText(m, wd, det, ref whichP);
            if (Wordings.Nonempty(xw))
            {
                if (notFlag) whichQuant = det.QuantifierMeant.NegatedQuant;
                else whichQuant = det.QuantifierMeant;
                return Wordings.FirstWn(xw);
            }
        }
        return -1;
    }

    public static Wording DetParseAgainstText(LinguisticsModule m, Wording wd, Determiner det, ref int whichP)
    {
        var parameter = -1;
        if (Wordings.Empty(wd)) return wd;
        var x = m.Words.WordAssemblages.ParseAsWeaklyInitialText(wd, det.TextOfDet, Wordings.EmptyWording, true, false);
        wd = Wordings.From(wd, x);
        if (Wordings.Empty(wd)) return wd;
        var preform = m.Words.Preform;
        if (det.TakesNumber)
        {
            if (preform.ParseNtAgainstWordRange(m.Nonterminals.CardinalNumber, Wordings.OneWord(x)) == 0 ||
                m.Words.Word.UnexpectedlyUpperCase(x)) return Wordings.EmptyWording;
            wd = Wordings.TrimFirstWord(wd);
            if (Wordings.Empty(wd)) return wd;
            parameter = m.Words.Nonterminals.MostRecentResult;
        }
        if (preform.ParseNtAgainstWordRange(m.Nonterminals.DeterminationOf, wd) != 0)
        {
            wd = m.Nonterminals.DeterminationOf.GetRW(1);
            whichP = parameter;
            wd = Articles.RemoveThe(m, wd);
        }
        else wd = Wordings.EmptyWording;
        return wd;
    }

    /// <summary>Creates the built-in quantifiers and their determiners.</summary>
    public static void MakeBuiltIn(LinguisticsModule m)
    {
        // Make traditional quantification determiners
        m.ForAllQuantifier = QuantNew(m, "==", 10, false, "ForAll");
        m.NotForAllQuantifier = QuantNew(m, "<", 10, false, "NotAll");
        m.ExistsQuantifier = QuantNew(m, ">", 0, false, "Exists");
        m.NotExistsQuantifier = QuantNew(m, "==", 0, false, "DoesNotExist");
        m.ForAllQuantifier.CanBeUsedInNow = true;
        m.ForAllQuantifier.CanBeUsedInAssertions = true;
        m.NotExistsQuantifier.CanBeUsedInNow = true;
        QuantsNegateEachOther(m.ForAllQuantifier, m.NotForAllQuantifier);
        QuantsNegateEachOther(m.ExistsQuantifier, m.NotExistsQuantifier);
        DetNew(m, true, AllDetName, false, m.ForAllQuantifier,
            "used in conditions: 'if all of the doors are open'");
        DetNew(m, false, EachDetName, false, m.ForAllQuantifier,
            "- see </i>all<i>");
        DetNew(m, true, EveryDetName, false, m.ForAllQuantifier,
            "- see </i>all<i>, and can also be used in generalisations such as " +
            "'A nose is part of every person.'");
        DetNew(m, false, NoDetName, false, m.NotExistsQuantifier,
            "opposite of 'all': 'if no door is open...'");
        DetNew(m, false, NoneDetName, false, m.NotExistsQuantifier,
            "opposite of 'all of': 'if none of the doors is open...'");
        DetNew(m, false, SomeDetName, false, m.ExistsQuantifier, null);
        DetNew(m, false, AnyDetName, false, m.ExistsQuantifier, null);

        // Make complementary quantification determiners
        m.AllButQuantifier = QuantNew(m, "==", -1, true, "AllBut%d");
        m.NotAllButQuantifier = QuantNew(m, "~=", -1, true, "NotAllBut%d");
        QuantsNegateEachOther(m.AllButQuantifier, m.NotAllButQuantifier);
        DetNew(m, false, AllButDetName, true, m.AllButQuantifier,
            "used to count things: 'all but three containers'");
        DetNew(m, false, AllExceptDetName, true, m.AllButQuantifier,
            "- see </i>all but<i>");

        // Make proportion determiners
        m.AlmostAllQuantifier = QuantNew(m, ">=", 8, false, "Proportion>=80%%");
        m.AlmostNoQuantifier = QuantNew(m, "<", 2, false, "Proportion<20%%");
        m.MostQuantifier = QuantNew(m, ">", 5, false, "Proportion>50%%");
        m.UnderHalfQuantifier = QuantNew(m, "<=", 5, false, "Proportion<=50%%");
        QuantsNegateEachOther(m.AlmostAllQuantifier, m.AlmostNoQuantifier);
        QuantsNegateEachOther(m.MostQuantifier, m.UnderHalfQuantifier);
        DetNew(m, false, AlmostAllDetName, false, m.AlmostAllQuantifier,
            "used in conditions: true if 80 percent or more possibilities work");
        DetNew(m, false, AlmostNoDetName, false, m.AlmostNoQuantifier,
            "used in conditions: true if fewer than 20 percent of possibilities work");
        DetNew(m, false, MostDetName, false, m.MostQuantifier,
            "used in conditions: true if a simple majority of possibilities work");
        DetNew(m, false, UnderHalfDetName, false, m.UnderHalfQuantifier,
            "used in conditions: true if fewer than half of possibilities work");

        // Make cardinality determiners
        m.AtLeastQuantifier = QuantNew(m, ">=", -1, false, "Card>=%d");
        m.AtMostQuantifier = QuantNew(m, "<=", -1, false, "Card<=%d");
        m.ExactlyQuantifier = QuantNew(m, "==", -1, false, "Card=%d");
        m.LessThanQuantifier = QuantNew(m, "<", -1, false, "Card<%d");
        m.MoreThanQuantifier = QuantNew(m, ">", -1, false, "Card>%d");
        m.OtherThanQuantifier = QuantNew(m, "~=", -1, false, "Card~=%d");
        m.AtLeastQuantifier.CanBeUsedInAssertions = true;
        QuantsNegateEachOther(m.AtLeastQuantifier, m.LessThanQuantifier);
        QuantsNegateEachOther(m.AtMostQuantifier, m.MoreThanQuantifier);
        QuantsNegateEachOther(m.ExactlyQuantifier, m.OtherThanQuantifier);
        DetNew(m, false, AtLeastDetName, true, m.AtLeastQuantifier,
            "used to count things: 'at least five doors'");
        DetNew(m, false, AtMostDetName, true, m.AtMostQuantifier,
            "- see </i>at least<i>");
        DetNew(m, false, ExactlyDetName, true, m.ExactlyQuantifier,
            "whereas 'if two doors are open' implicitly means 'if at least two " +
            "doors are open', 'if exactly two...' makes the count precise");
        DetNew(m, true, FewerThanDetName, true, m.LessThanQuantifier,
            "pedantic way to say </i>less than<i> when counting");
        DetNew(m, true, LessThanDetName, true, m.LessThanQuantifier,
            "- see </i>more than<i>");
        DetNew(m, true, MoreThanDetName, true, m.MoreThanQuantifier,
            "used to count things: 'more than three rooms'");
        DetNew(m, true, GreaterThanDetName, true, m.MoreThanQuantifier,
            "used to count things: 'greater than three rooms'");
        DetNew(m, false, OtherThanDetName, true, m.OtherThanQuantifier, null);
        DetNew(m, false, -1, true, m.AtLeastQuantifier, null);
    }

    public static bool QuantRequiresAtLeastOneTrueCase(LinguisticsModule m, Quantifier? quant, int parameter)
    {
        if (quant == m.ExistsQuantifier) return true;
        if ((quant == m.ExactlyQuantifier || quant == m.AtLeastQuantifier) && parameter > 0) return true;
        if (quant == m.MoreThanQuantifier && parameter >= 0) return true;
        if (quant == m.OtherThanQuantifier && parameter == 0) return true;
        return false;
    }
}

public sealed partial class LinguisticsModule
{
    internal GrammaticalCategory DeterminersCategory { get; set; } = null!;

    public Quantifier ForAllQuantifier { get; internal set; } = null!;
    public Quantifier NotForAllQuantifier { get; internal set; } = null!;
    public Quantifier ExistsQuantifier { get; internal set; } = null!;
    public Quantifier NotExistsQuantifier { get; internal set; } = null!;
    public Quantifier AllButQuantifier { get; internal set; } = null!;
    public Quantifier NotAllButQuantifier { get; internal set; } = null!;
    public Quantifier AlmostAllQuantifier { get; internal set; } = null!;
    public Quantifier AlmostNoQuantifier { get; internal set; } = null!;
    public Quantifier MostQuantifier { get; internal set; } = null!;
    public Quantifier UnderHalfQuantifier { get; internal set; } = null!;
    public Quantifier AtLeastQuantifier { get; internal set; } = null!;
    public Quantifier MoreThanQuantifier { get; internal set; } = null!;
    public Quantifier AtMostQuantifier { get; internal set; } = null!;
    public Quantifier LessThanQuantifier { get; internal set; } = null!;
    public Quantifier ExactlyQuantifier { get; internal set; } = null!;
    public Quantifier OtherThanQuantifier { get; internal set; } = null!;
}
