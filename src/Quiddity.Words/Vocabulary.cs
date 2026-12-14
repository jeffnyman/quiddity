// Ported from Inform 7, words module: Chapter 2/Vocabulary.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>
/// A distinct word of the vocabulary (upstream's <c>vocabulary_entry</c>). Every
/// word read by the lexer is identified with one of these, so that comparing words
/// means comparing references.
/// </summary>
public sealed class VocabularyEntry : Allocated
{
    /// <summary>A bitmap of meaning codes (the <c>*MC</c> constants of <see cref="Vocabulary"/>, and higher modules').</summary>
    public uint Flags { get; set; }

    /// <summary>Its value as a literal number, if any.</summary>
    public int LiteralNumberValue { get; set; }

    /// <summary>The text of one instance of the word, normalized to lower case.</summary>
    public WideText Exemplar { get; set; }

    /// <summary>The text of one instance in its raw untreated form.</summary>
    public WideText RawExemplar { get; set; }

    /// <summary>The hash code derived from the text.</summary>
    public int Hash { get; set; }

    /// <summary>The next entry with the same hash code.</summary>
    public VocabularyEntry? NextInVocabHash { get; set; }

    /// <summary>For a case-sensitive form, the case-insensitive one it came from.</summary>
    public VocabularyEntry? LowerCaseForm { get; set; }

    /// <summary>The case-sensitive form, if one has been made.</summary>
    public VocabularyEntry? UpperCaseForm { get; set; }

    /// <summary>A bitmap hashing which Preform nonterminals the word occurs in.</summary>
    public int NtIncidence { get; set; }

    /// <summary>
    /// The meaning a higher module attaches (upstream's <c>means</c>, present when
    /// <c>VOCABULARY_MEANING_INITIALISER_WORDS_CALLBACK</c> is defined).
    /// </summary>
    public object? Means { get; set; }
}

/// <summary>The vocabulary: the hash table of distinct words (upstream's <c>Vocabulary::</c>).</summary>
public sealed class Vocabulary(WordsModule w)
{
    /// <summary>Upstream's <c>*_MC</c> meaning codes: the top six bits, which the words module uses.</summary>
    public const uint IngMC = 0x04000000;
    public const uint NumberMC = 0x08000000;
    public const uint I6MC = 0x10000000;
    public const uint TextWithSubsMC = 0x20000000;
    public const uint TextMC = 0x40000000;
    public const uint OrdinalMC = 0x80000000;

    public const int HashTabSize = 1000;
    public const int NumberHash = 0;
    public const int TextHash = 1;
    public const int I6Hash = 2;

    /// <summary>The text of the paragraph-break word (upstream's <c>PARAGRAPH_BREAK</c>).</summary>
    public const string ParagraphBreak = "|__";

    public VocabularyEntry CloseBraceV { get; private set; } = null!;
    public VocabularyEntry CloseBracketV { get; private set; } = null!;
    public VocabularyEntry ColonV { get; private set; } = null!;
    public VocabularyEntry CommaV { get; private set; } = null!;
    public VocabularyEntry DocumentationV { get; private set; } = null!;
    public VocabularyEntry DoubleDashV { get; private set; } = null!;
    public VocabularyEntry ForwardSlashV { get; private set; } = null!;
    public VocabularyEntry FullStopV { get; private set; } = null!;
    public VocabularyEntry LeftArrowV { get; private set; } = null!;
    public VocabularyEntry OpenBraceV { get; private set; } = null!;
    public VocabularyEntry OpenBracketV { get; private set; } = null!;
    public VocabularyEntry OpenI6V { get; private set; } = null!;
    public VocabularyEntry ParBreakV { get; private set; } = null!;
    public VocabularyEntry PlusV { get; private set; } = null!;
    public VocabularyEntry QuadrupleDashV { get; private set; } = null!;
    public VocabularyEntry RightArrowV { get; private set; } = null!;
    public VocabularyEntry SemicolonV { get; private set; } = null!;
    public VocabularyEntry StrokeV { get; private set; } = null!;

    /// <summary>
    /// Makes a vocabulary entry for each piece of punctuation and the other words the
    /// module refers to directly. As upstream, the order of creation is fixed.
    /// </summary>
    public void CreatePunctuation()
    {
        CloseBraceV = EntryForText("}");
        CloseBracketV = EntryForText(")");
        ColonV = EntryForText(":");
        CommaV = EntryForText(",");
        DocumentationV = EntryForText("documentation");
        DoubleDashV = EntryForText("--");
        ForwardSlashV = EntryForText("/");
        FullStopV = EntryForText(".");
        LeftArrowV = EntryForText("<-");
        OpenBraceV = EntryForText("{");
        OpenBracketV = EntryForText("(");
        OpenI6V = EntryForText("(-");
        ParBreakV = EntryForText(ParagraphBreak);
        PlusV = EntryForText("+");
        QuadrupleDashV = EntryForText("----");
        RightArrowV = EntryForText("->");
        SemicolonV = EntryForText(";");
        StrokeV = EntryForText("|");
    }

    /// <summary>
    /// Set by a higher module to give each new entry its meaning (upstream's
    /// <c>VOCABULARY_MEANING_INITIALISER_WORDS_CALLBACK</c>).
    /// </summary>
    public Func<VocabularyEntry, object?>? MeaningInitialiser { get; set; }

    /// <summary>Identifies word <paramref name="wn"/> with its vocabulary entry.</summary>
    public void IdentifyWord(int wn)
    {
        var ve = EntryForText(w.Lexer.WordText(wn));
        ve.RawExemplar = w.Lexer.WordRawText(wn);
        w.Lexer.SetWord(wn, ve);
    }

    public void IdentifyWordRange(Wording wd)
    {
        foreach (var i in wd.WordNumbers()) IdentifyWord(i);
    }

    /// <summary>Changes the text of a word, and re-identifies it.</summary>
    public void ChangeTextOfWord(int wn, WideText newText)
    {
        w.Lexer.SetWordText(wn, newText);
        w.Lexer.SetWordRawText(wn, newText);
        IdentifyWord(wn);
    }

    public VocabularyEntry VocabEntryNew(WideText text, int hashCode, uint flags, int val)
    {
        var ve = w.Foundation.Memory.Create<VocabularyEntry>();
        ve.Exemplar = text;
        ve.RawExemplar = text;
        ve.NextInVocabHash = null;
        ve.LowerCaseForm = null;
        ve.UpperCaseForm = null;
        ve.Hash = hashCode;
        ve.NtIncidence = 0;
        ve.Flags = flags;
        var l = text.Length;
        if (l > 3 && text[l - 3] == 'i' && text[l - 2] == 'n' && text[l - 1] == 'g')
            ve.Flags |= IngMC;
        ve.LiteralNumberValue = val;
        if (MeaningInitialiser is not null) ve.Means = MeaningInitialiser(ve);
        return ve;
    }

    /// <summary>The <c>$v</c> logger.</summary>
    public void Log(TextStream output, object? data)
    {
        var ve = data as VocabularyEntry;
        if (ve is null) { w.Foundation.WriteTo(output, "NULL"); return; }
        if (ve.Exemplar.IsNull) { w.Foundation.WriteTo(output, "NULL-EXEMPLAR"); return; }
        w.Foundation.WriteTo(output, "%08x-%w-%08x", ve.Hash, ve.RawExemplar, unchecked((int)ve.Flags));
    }

    public void SetRawExemplarToText(int wn) => w.Lexer.Word(wn)!.RawExemplar = w.Lexer.WordText(wn);

    public static WideText GetExemplar(VocabularyEntry ve, bool raw) => raw ? ve.RawExemplar : ve.Exemplar;

    /// <summary>The <c>%V</c> writer: <c>%V</c> for the normalized text, <c>%+V</c> for the raw text.</summary>
    public void Writer(TextStream output, string formatString, object? data)
    {
        if (data is not VocabularyEntry ve)
        {
            InternalErrorException.Raise("tried to write null vocabulary", "services/words-module/Chapter 2/Vocabulary.w", 200);
            return;
        }
        switch (formatString[0])
        {
            case '+': w.Foundation.WriteTo(output, "%w", ve.RawExemplar); break;
            case 'V': w.Foundation.WriteTo(output, "%w", ve.Exemplar); break;
            default: InternalErrorException.Raise("bad %V extension", "services/words-module/Chapter 2/Vocabulary.w", 204); break;
        }
    }

    public static int GetLiteralNumberValue(VocabularyEntry ve) => ve.LiteralNumberValue;

    public static void SetLiteralNumberValue(VocabularyEntry ve, int val) => ve.LiteralNumberValue = val;

    public static bool UsedCaseSensitively(VocabularyEntry ve) => ve.UpperCaseForm is not null || ve.LowerCaseForm is not null;

    public static VocabularyEntry? GetLowerCaseForm(VocabularyEntry ve) => ve.LowerCaseForm;

    /// <summary>The case-sensitive form of an entry, made on first request.</summary>
    public VocabularyEntry MakeCaseSensitive(VocabularyEntry ve)
    {
        if (ve.UpperCaseForm is not null) return ve.UpperCaseForm;
        ve.UpperCaseForm = VocabEntryNew(ve.Exemplar, ve.Hash, ve.Flags, ve.LiteralNumberValue);
        ve.UpperCaseForm.LowerCaseForm = ve;
        return ve.UpperCaseForm;
    }

    public static void SetFlags(VocabularyEntry ve, uint t) => ve.Flags |= t;

    public static uint TestVFlags(VocabularyEntry ve, uint t) => ve.Flags & t;

    public uint TestFlags(int wn, uint t) => w.Lexer.Word(wn)!.Flags & t;

    public uint DisjunctionOfFlags(Wording wd)
    {
        uint d = 0;
        foreach (var i in wd.WordNumbers()) d |= w.Lexer.Word(i)!.Flags;
        return d;
    }

    public static void SetNti(VocabularyEntry ve, int r) => ve.NtIncidence = r;

    public static int GetNti(VocabularyEntry ve) => ve.NtIncidence;

    /// <summary>
    /// The hash code of a word: <see cref="NumberHash"/> for a decimal number,
    /// <see cref="TextHash"/> for quoted text, <see cref="I6Hash"/> for an Inform 6
    /// inclusion, and otherwise a value from 3 upwards computed from the text.
    /// </summary>
    public static int HashCodeFromWord(WideText text)
    {
        var p = 0;
        var c0 = text[0];
        var tryText = false;
        switch (c0)
        {
            case '-':
                if (text[1] == 0) break;
                goto case '0';
            case '0':
                if (text[0] == '0' && text[1] != 0) break;
                goto case '1';
            case '1':
            case '2':
            case '3':
            case '4':
            case '5':
            case '6':
            case '7':
            case '8':
            case '9':
                for (p++; text[p] != 0; p++)
                    if (!Characters.IsDigit(text[p])) { tryText = true; break; }
                if (!tryText) return NumberHash;
                break;
            case ' ': return I6Hash;
            case '(':
                if (text[1] == '-') return I6Hash;
                break;
            case '"': return TextHash;
        }
        uint hashCode = 0;
        for (p = 0; text[p] != 0; p++) hashCode = unchecked(hashCode * 30011 + text[p]);
        return (int)(3 + hashCode % (HashTabSize - 3));
    }

    private readonly VocabularyEntry?[] listOfVocabWithHash = new VocabularyEntry?[HashTabSize];

    public void StartHashTable()
    {
        for (var i = 0; i < HashTabSize; i++) listOfVocabWithHash[i] = null;
    }

    /// <summary>Prints the hash table, for debugging. As upstream, this goes to standard output.</summary>
    public void WriteHashTable(TextStream? output)
    {
        for (var i = 0; i < HashTabSize; i++)
        {
            var c = 0;
            for (var entry = listOfVocabWithHash[i]; entry is not null; entry = entry.NextInVocabHash)
            {
                if (c++ == 0) w.Foundation.Print("%d:", i);
                w.Foundation.Print(" %w", entry.Exemplar);
            }
            if (c > 0) w.Foundation.Print("\n");
        }
    }

    private int noVocabularyEntries;

    /// <summary>The vocabulary entry for a C# string, as for an upstream wide-string literal.</summary>
    public VocabularyEntry EntryForText(string text) => EntryForText(WideText.FromString(text));

    /// <summary>
    /// The vocabulary entry for a text, which is created if it does not yet exist.
    /// The text must be normalized already, and must not change afterwards.
    /// </summary>
    public VocabularyEntry EntryForText(WideText text)
    {
        var hashCode = HashCodeFromWord(text);
        var val = 0;
        uint f = 0;
        switch (hashCode)
        {
            case NumberHash:
                f = NumberMC;
                val = Wide.Atoi(text.AsSpan());
                break;
            case TextHash:
                // Upstream's switch on the three-valued result gives TEXT_MC unless substitutions are perhaps present.
                f = Word.PerhapsIllFormedTextRoutine(text) ? TextWithSubsMC : TextMC;
                break;
            case I6Hash:
                f = I6MC;
                break;
            default:
                val = AnOrdinalNumber(text);
                if (val >= 0) f = NumberMC + OrdinalMC;
                break;
        }
        VocabularyEntry newEntry;
        if (listOfVocabWithHash[hashCode] is null)
        {
            newEntry = VocabEntryNew(text, hashCode, f, val);
            if (hashCode != TextHash) listOfVocabWithHash[hashCode] = newEntry;
            w.Foundation.LogIf(WordsModule.VocabularyDA, "Word %d <%w> is first vocabulary with hash %d\n",
                noVocabularyEntries++, text, hashCode);
            return newEntry;
        }
        VocabularyEntry? oldEntry = null;
        int n;
        for (n = 0, newEntry = listOfVocabWithHash[hashCode]!;
            newEntry is not null;
            n++, oldEntry = newEntry, newEntry = newEntry.NextInVocabHash!)
            if (Wide.Cmp(newEntry.Exemplar.AsSpan(), text.AsSpan()) == 0)
                return newEntry;
        newEntry = VocabEntryNew(text, hashCode, f, val);
        oldEntry!.NextInVocabHash = newEntry;
        w.Foundation.LogIf(WordsModule.VocabularyDA, "Word %d <%w> is vocabulary entry no. %d with hash %d\n",
            noVocabularyEntries++, text, n, hashCode);
        return newEntry;
    }

    /// <summary>The vocabulary entry for the first word of characters <paramref name="from"/> to <paramref name="to"/> of a text, or null.</summary>
    public VocabularyEntry? EntryForPartialText(WideText str, int from, int to)
    {
        var temp = Str.New();
        for (var i = from; i <= to; i++) Streams.PutC(str[i], temp);
        Streams.PutC(0, temp);
        var wd = w.Feeds.FeedText(temp);
        if (Wordings.Empty(wd)) return null;
        return w.Lexer.Word(Wordings.FirstWn(wd));
    }

    /// <summary>The value of an ordinal such as <c>21st</c>, or -1 if the text is not one.</summary>
    public static int AnOrdinalNumber(WideText fw)
    {
        for (var i = 0; fw[i] != 0; i++)
            if (!Characters.IsDigit(fw[i]))
            {
                if (i > 0 &&
                    ((fw[i] == 's' && fw[i + 1] == 't' && fw[i + 2] == 0) ||
                    (fw[i] == 'n' && fw[i + 1] == 'd' && fw[i + 2] == 0) ||
                    (fw[i] == 'r' && fw[i + 1] == 'd' && fw[i + 2] == 0) ||
                    (fw[i] == 't' && fw[i + 1] == 'h' && fw[i + 2] == 0)))
                    return Wide.Atoi(fw.AsSpan());
                break;
            }
        return -1;
    }
}
