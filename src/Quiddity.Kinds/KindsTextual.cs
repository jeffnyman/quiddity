// Ported from Inform 7, kinds module: Chapter 2/Describing Kinds.w (apart from its
// nonterminals, which are in KindsNonterminals.cs)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>Translating kinds to and from textual descriptions (upstream's <c>Kinds::Textual::</c>).</summary>
public static class KindsTextual
{
    public const int NormalKindParsing = 1;
    public const int PhraseTokenKindParsing = 2;

    // ------------------------------------------------------------------------
    // Parsing constructor names

    /// <summary>
    /// Looks for text making a construction with <paramref name="con"/>: if it finds one, it
    /// sets <paramref name="kw"/> and <paramref name="lw"/> to the kinds being constructed on
    /// and returns true. For instance, given "list of marbles", it sets <paramref name="kw"/>
    /// to "marbles".
    /// </summary>
    public static bool ParseConstructorName(KindsModule m, KindConstructor con, ref Wording kw, ref Wording lw)
    {
        var lexer = m.Words.Lexer;
        var load = m.Words.LoadPreform;
        var strokeV = m.Words.Vocabulary.StrokeV;
        var w = kw;
        for (var pass = 1; pass <= 2; pass++)
        {
            var nw = KindConstructors.GetName(m, con, pass != 1);
            if (Wordings.Nonempty(nw))
            {
                var fullLength = Wordings.Length(nw);
                var k1 = Wordings.FirstWn(nw);
                kw = Wordings.EmptyWording;
                lw = Wordings.EmptyWording;
                // Try this as a constructor name
                var @base = 0;
                int length;
                for (var k = 0; k < fullLength; k++)
                    if (lexer.Word(k1 + k) == strokeV)
                    {
                        length = k - @base;
                        if (length > 0 && TryOption(@base, length, ref kw, ref lw)) return true;
                        @base = k + 1;
                    }
                length = fullLength - @base;
                if (length > 0 && TryOption(@base, length, ref kw, ref lw)) return true;

                // Try one option among the constructor's names
                bool TryOption(int b, int len, ref Wording kw2, ref Wording lw2)
                {
                    if (Wordings.Length(w) >= len)
                    {
                        int i, p;
                        var failed = false;
                        for (i = 0, p = Wordings.FirstWn(w); i < len; i++)
                        {
                            var ve = lexer.Word(k1 + b + i);
                            if (ve == load.CapitalKV || ve == load.CapitalLV)
                            {
                                var from = p;
                                if (i == len - 1) p = Wordings.LastWn(w) + 1;
                                else
                                {
                                    var bl = 0;
                                    while (p <= Wordings.LastWn(w))
                                    {
                                        var nwd = lexer.Word(p);
                                        if (nwd == m.Words.Vocabulary.OpenBracketV) bl++;
                                        else if (nwd == m.Words.Vocabulary.CloseBracketV) bl--;
                                        else if (bl == 0)
                                        {
                                            if (nwd == lexer.Word(k1 + b + i + 1)) break;
                                        }
                                        p++;
                                    }
                                    if (p > Wordings.LastWn(w))
                                    {
                                        failed = true;
                                        break;
                                    }
                                }
                                if (ve == load.CapitalKV) kw2 = Wordings.New(from, p - 1);
                                else lw2 = Wordings.New(from, p - 1);
                            }
                            else
                            {
                                if (ve != lexer.Word(p++))
                                {
                                    failed = true;
                                    break;
                                }
                            }
                        }
                        if (p != Wordings.LastWn(w) + 1) failed = true;
                        if (!failed) return true;
                    }
                    return false;
                }
            }
        }
        kw = Wordings.EmptyWording;
        lw = Wordings.EmptyWording;
        return false;
    }

    // ------------------------------------------------------------------------
    // Parsing kind variables

    public static int ParseVariable(VocabularyEntry? ve)
    {
        if (ve is null) return 0;
        return ParseKindVariableName(Vocabulary.GetExemplar(ve, true), true);
    }

    /// <summary>The number 1 to 26 of a variable name A to Z (or As to Zs), or 0.</summary>
    public static int ParseKindVariableName(WideText p, bool allowLower)
    {
        if (p.IsNull) return 0;
        if (p[1] == 0 || (p[1] == 's' && p[2] == 0))
        {
            if (p[0] >= 'A' && p[0] <= 'Z') return (int)(p[0] - 'A' + 1);
            if (allowLower && p[0] >= 'a' && p[0] <= 'z') return (int)(p[0] - 'a' + 1);
        }
        return 0;
    }

    public static int ParseKindVariableNameSingular(WideText p)
    {
        if (!p.IsNull && p[1] == 0 && p[0] >= 'A' && p[0] <= 'Z')
            return (int)(p[0] - 'A' + 1);
        return 0;
    }

    // ------------------------------------------------------------------------
    // Textual descriptions

    public static void Log(KindsModule m, Kind? k) => Write(m, m.Foundation.DebugLog, k);

    public static void Write(KindsModule m, TextStream? output, Kind? k) => WriteInner(m, output, k, false, false);

    public static void WritePlural(KindsModule m, TextStream? output, Kind? k) => WriteInner(m, output, k, true, false);

    /// <summary>Writes the kind's name prefaced by an article.</summary>
    public static void WriteArticled(KindsModule m, TextStream? output, Kind? k)
    {
        var temp = Str.New();
        WriteInner(m, temp, k, false, true);
        ArticleInflection.PrefaceByArticle(m.Inflections, output, temp, DefaultLanguage.Get(m.Inflections, null));
    }

    public static void WriteInner(KindsModule m, TextStream? output, Kind? k, bool pluralForm, bool substituting)
    {
        var f = m.Foundation;
        if (k is null)
        {
            f.WriteTo(output, "nothing");
            return;
        }
        if (k == m.KNil)
        {
            f.WriteTo(output, "nothing");
            return;
        }
        if (k == m.KVoid)
        {
            f.WriteTo(output, "nothing");
            return;
        }
        KindConstructor? con = null;
        if (Kinds.IsProperConstructor(k)) con = Kinds.GetConstruct(k);

        // Write punctuation kinds out to the stream
        var pcon = Kinds.GetConstruct(k);
        if (pcon == m.ConVoid)
        {
            f.WriteTo(output, "void");
            return;
        }
        if (pcon == m.ConNil)
        {
            f.WriteTo(output, "nil");
            return;
        }
        if (pcon == m.ConTupleEntry)
        {
            // Describe a continuing tuple
            Kinds.BinaryConstructionMaterial(k, out var head, out var tail);
            WriteInner(m, output, head, false, substituting);
            if (Kinds.GetConstruct(tail) != m.ConVoid)
            {
                f.WriteTo(output, ", ");
                WriteInner(m, output, tail, false, substituting);
            }
            return;
        }
        if (pcon == m.ConKindVariable)
        {
            // Describe a kind variable, either by name or by value
            var vn = Kinds.GetVariableNumber(m, k);
            if (substituting && vn > 0)
            {
                var subst = Kinds.VariableFromContext(m, vn);
                if (subst is not null)
                {
                    WriteInner(m, output, subst, pluralForm, true);
                    return;
                }
            }
            f.WriteTo(output, "%c", 'A' + vn - 1);
            if (pluralForm) f.WriteTo(output, "s");
            var s = Kinds.GetVariableStipulation(m, k);
            if (s is not null && !Kinds.Eq(s, m.KValue))
            {
                f.WriteTo(output, " [");
                Write(m, output, s);
                f.WriteTo(output, "]");
            }
            return;
        }
        if (pcon == m.ConIntermediate)
        {
            if (output == f.DebugLog)
                f.Log("$Q", KindsBehaviour.GetDimensionalForm(m, k));
            else
                KindsDimensions.IndexUnitSequence(m, output, KindsBehaviour.GetDimensionalForm(m, k), false);
            return;
        }

        if (con is not null)
        {
            // Write constructor kinds out to the stream
            Kind? firstBase = null, secondBase = null;
            if (KindConstructors.Arity(con) == 1)
                firstBase = Kinds.UnaryConstructionMaterial(k);
            else
                Kinds.BinaryConstructionMaterial(k, out firstBase, out secondBase);
            // Make a special case for either/or properties
            if (con == m.ConProperty && Kinds.Eq(firstBase, m.KTruthState))
            {
                f.WriteTo(output, "either/or property");
                return;
            }
            var kw = KindsBehaviour.GetName(m, k, pluralForm);
            var k1 = Wordings.FirstWn(kw);
            var fullLength = Wordings.Length(kw);
            var lexer = m.Words.Lexer;
            var load = m.Words.LoadPreform;
            var strokeV = m.Words.Vocabulary.StrokeV;

            // Choose which form of the constructor to use when writing this out
            int kPresent, lPresent;
            var choiceFrom = new int[2, 2];
            var choiceTo = new int[2, 2];
            {
                // Determine the possible forms for writing this constructor
                int i, from;
                choiceFrom[0, 0] = -1;
                choiceFrom[0, 1] = -1;
                choiceFrom[1, 0] = -1;
                choiceFrom[1, 1] = -1;
                kPresent = 0;
                lPresent = 0;
                for (i = 0, from = -1; i < fullLength; i++)
                {
                    if (from == -1)
                    {
                        from = i;
                        kPresent = 0;
                        lPresent = 0;
                    }
                    if (lexer.Word(k1 + i) == load.CapitalKV) kPresent = 1;
                    if (lexer.Word(k1 + i) == load.CapitalLV) lPresent = 1;
                    if (lexer.Word(k1 + i) == strokeV)
                    {
                        choiceFrom[kPresent, lPresent] = from;
                        choiceTo[kPresent, lPresent] = i - 1;
                        from = -1;
                    }
                }
                choiceFrom[kPresent, lPresent] = from;
                choiceTo[kPresent, lPresent] = i - 1;
            }
            kPresent = 1;
            lPresent = 1;
            if (con == m.ConRule || con == m.ConRulebook)
            {
                if (m.IfModulePresent && Kinds.Eq(firstBase, m.KActionName)) kPresent = 0;
            }
            else
            {
                if (Kinds.Eq(firstBase, m.KNil)) kPresent = 0;
                if (Kinds.Eq(firstBase, m.KVoid)) kPresent = 0;
            }
            if (con == m.ConProperty && Kinds.Eq(firstBase, m.KValue)) kPresent = 0;
            if (con == m.ConTableColumn && Kinds.Eq(firstBase, m.KValue)) kPresent = 0;
            if (con == m.ConRelation && Kinds.Eq(firstBase, secondBase)) lPresent = 0;
            if (KindConstructors.Arity(con) == 1) lPresent = 0;
            else if (Kinds.Eq(secondBase, m.KNil)) lPresent = 0;
            else if (Kinds.Eq(secondBase, m.KVoid)) lPresent = 0;
            if (choiceFrom[kPresent, lPresent] == -1)
            {
                if (kPresent == 0 && choiceFrom[1, lPresent] >= 0) kPresent++;
                else if (lPresent == 0 && choiceFrom[kPresent, 1] >= 0) lPresent++;
                else if (kPresent == 0 && lPresent == 0 && choiceFrom[1, 1] >= 0)
                {
                    kPresent++;
                    lPresent++;
                }
            }
            var fromC = choiceFrom[kPresent, lPresent];
            var to = choiceTo[kPresent, lPresent];
            if (fromC < 0 || fromC >= fullLength || to < 0 || to >= fullLength || to < fromC)
            {
                f.Log("%W: %d, %d, %d\n", kw, fromC, to, fullLength);
                InternalErrorException.Raise("constructor form choice failed", "services/kinds-module/Chapter 2/Describing Kinds.w", 665);
            }

            // Actually write out the chosen form of the constructor
            for (var i = fromC; i <= to; i++)
            {
                if (i > fromC) f.WriteTo(output, " ");
                if (lexer.Word(k1 + i) == load.CapitalKV)
                    DescBase(m, output, con, 0, firstBase, substituting);
                else if (lexer.Word(k1 + i) == load.CapitalLV)
                    DescBase(m, output, con, 1, secondBase, substituting);
                else f.WriteTo(output, "%V", lexer.Word(k1 + i));
            }
        }
        else
        {
            // Write base kinds out to the stream
            if (Kinds.Eq(k, m.KPointerValue)) f.WriteTo(output, "pointer value");
            else if (Kinds.Eq(k, m.KStoredValue)) f.WriteTo(output, "stored value");
            else f.WriteTo(output, "%W", KindsBehaviour.GetName(m, k, pluralForm));
        }
    }

    public static void DescBase(KindsModule m, TextStream? output, KindConstructor con, int b, Kind? k, bool substituting)
    {
        var f = m.Foundation;
        if (k is null)
        {
            f.WriteTo(output, "nothing");
            return;
        }
        if (k == m.KNil)
        {
            f.WriteTo(output, "nothing");
            return;
        }
        if (k == m.KVoid)
        {
            f.WriteTo(output, "nothing");
            return;
        }
        var pluralised = true;
        var tupled = KindConstructors.Tupling(con, b);
        var bracketed = false;
        if (tupled > 1 && Kinds.GetConstruct(k) == m.ConTupleEntry)
        {
            Kinds.BinaryConstructionMaterial(k, out _, out var secondBase);
            if (secondBase is not null && Kinds.GetConstruct(secondBase) == m.ConTupleEntry)
                bracketed = true;
        }
        if (b == 1 && con == m.ConPhrase && Kinds.GetConstruct(k) == m.ConPhrase)
            bracketed = true;
        if (bracketed) f.WriteTo(output, "(");
        if (tupled > 1 || con == m.ConPhrase) pluralised = false;
        WriteInner(m, output, k, pluralised, substituting);
        if (bracketed) f.WriteTo(output, ")");
    }

    // ------------------------------------------------------------------------
    // HTML

    /// <summary>Used in indexing, for example.</summary>
    public static void WriteAsHtml(KindsModule m, TextStream? output, Kind? k)
    {
        if (k is null) return;
        var f = m.Foundation;
        var w = KindsBehaviour.GetName(m, k, false);
        if (Wordings.Nonempty(w))
        {
            if (Kinds.IsProperConstructor(k))
            {
                // Index the constructor text
                var lexer = m.Words.Lexer;
                var load = m.Words.LoadPreform;
                var strokeV = m.Words.Vocabulary.StrokeV;
                int length = Wordings.Length(w), w1 = Wordings.FirstWn(w);
                var tinted = true;
                int firstStroke = -1, lastStroke = -1;
                for (var i = 0; i < length; i++)
                {
                    if (lexer.Word(w1 + i) == strokeV)
                    {
                        if (firstStroke == -1) firstStroke = i;
                        lastStroke = i;
                    }
                }
                int from = 0, to = length - 1;
                if (lastStroke >= 0) from = lastStroke + 1;
                else tinted = false;
                if (tinted) f.Html.BeginSpan(output, Str.Literal("indexgrey"));
                for (var i = from; i <= to; i++)
                {
                    var untinted = false;
                    for (var j = 0; j < firstStroke; j++)
                        if (lexer.Word(w1 + j) == lexer.Word(w1 + i))
                            untinted = true;
                    if (untinted) f.Html.EndSpan(output);
                    if (i > from) f.WriteTo(output, " ");
                    if (lexer.Word(w1 + i) == load.CapitalKV) f.WriteTo(output, "K");
                    else if (lexer.Word(w1 + i) == load.CapitalLV) f.WriteTo(output, "L");
                    else f.WriteTo(output, "%V", lexer.Word(w1 + i));
                    if (untinted) f.Html.BeginSpan(output, Str.Literal("indexgrey"));
                }
                if (tinted) f.Html.EndSpan(output);
            }
            else
            {
                f.WriteTo(output, "%W", w);
            }
        }
    }
}
