// Ported from Inform 7, inflections module: Chapter 2/Tries and Inflections.w,
// Article Inflection.w, Grading Adjectives.w, Past Participles.w and Pluralisation.w.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Inflections;

/// <summary>Using tries to inflect word endings (upstream's <c>Inflect::</c>).</summary>
public static class Inflect
{
    /// <summary>Inflects the ending of <paramref name="from"/> by the avinue <paramref name="t"/>; false if nothing in it matched.</summary>
    public static bool Suffix(TextStream? output, MatchAvinue? t, TextStream? from)
    {
        var result = Tries.SearchAvinue(t, from);
        return FollowSuffixInstruction(output, from, result);
    }

    /// <summary>
    /// Applies a suffix instruction: an initial digit removes that many letters (and
    /// a following <c>+</c> repeats the last one left) before the rest is added; with
    /// no digit, the instruction replaces the text. A null instruction changes nothing,
    /// and gives false. In the output, plus signs become spaces.
    /// </summary>
    public static bool FollowSuffixInstruction(TextStream? output, TextStream? from, string? instruction) =>
        FollowSuffixInstruction(output, from, instruction is null ? default : WideText.FromString(instruction));

    /// <summary>As above, for an instruction which is a wide string (a null pointer changes nothing).</summary>
    public static bool FollowSuffixInstruction(TextStream? output, TextStream? from, WideText instruction)
    {
        var success = true;
        if (instruction.IsNull) { success = false; instruction = WideText.FromString("0"); }
        var ins = instruction;
        var outcome = Str.New();

        var back = (int)ins[0] - '0';
        if (back < 0 || back > 9)
        {
            foreach (var c in ins.AsSpan())
            {
                if (c == 0) break;
                Streams.PutC(c, outcome);
            }
        }
        else
        {
            for (int i = 0, len = Str.Len(from); i < len - back; i++)
                Streams.PutC(Str.GetAt(from, i), outcome);
            var j = 1;
            if (ins[j] == '+')
            {
                var last = Str.GetLastChar(outcome);
                Streams.PutC(last, outcome);
                j++;
            }
            for (; ins[j] != 0; j++) Streams.PutC(ins[j], outcome);
        }

        for (var i = 0; i < Str.Len(outcome); i++)
        {
            var c = Str.GetAt(outcome, i);
            Streams.PutC(c == '+' ? ' ' : c, output);
        }
        return success;
    }

    /// <summary>
    /// Inflects the first word of an assemblage alone, keeping the rest: "make the
    /// tea" might become "making the tea". Plus signs in the result divide words.
    /// </summary>
    public static WordAssemblage FirstWord(InflectionsModule m, WordAssemblage wa, MatchAvinue? t)
    {
        var words = WordAssemblages.AsArray(wa, out var noWords);
        if (noWords == 0) return wa;

        var f = m.Foundation;
        var unsuffixed = Str.New();
        var suffixed = Str.New();
        f.WriteTo(unsuffixed, "%V", words[0]);
        var s = Suffix(suffixed, t, unsuffixed);
        if (!s)
        {
            for (var i = 0; i < Str.Len(unsuffixed); i++)
            {
                var c = Str.GetAt(unsuffixed, i);
                Streams.PutC(c == '+' ? ' ' : c, suffixed);
            }
        }
        var wd = m.Words.Feeds.FeedText(suffixed);
        WordAssemblages.Truncate(ref wa, 1);
        return WordAssemblages.Join(m.Words.WordAssemblages.FromWording(wd), wa);
    }
}

/// <summary>To inflect "a" into "an", and so forth (upstream's <c>ArticleInflection::</c>).</summary>
public static class ArticleInflection
{
    /// <summary>Writes the text with its indefinite article: "a UNESCO document", "an hour".</summary>
    public static void PrefaceByArticle(InflectionsModule m, TextStream? output, TextStream? initialText, object? nl)
    {
        m.IndefTrie ??= m.Words.PreformUtilities.DefineTrie(
            m.Nonterminals.SingularNounToItsIndefiniteArticle, Tries.TrieStart, DefaultLanguage.Get(m, null));
        var result = Tries.SearchAvinue(m.IndefTrie, initialText) ?? "a";
        m.Foundation.WriteTo(output, "%w %S", result, initialText);
    }
}

/// <summary>To inflect adjectives into comparative and superlative forms (upstream's <c>Grading::</c>).</summary>
public static class Grading
{
    /// <summary>The comparative: "big" to "bigger than".</summary>
    public static Wording MakeComparative(InflectionsModule m, Wording wd, object? nl)
    {
        var pw = Transform(m, wd, nl, m.Nonterminals.AdjectiveToComparative);
        var merged = PreformUtilities.Merge(m.Nonterminals.ComparativeConstruction, 0, m.Words.WordAssemblages.FromWording(pw));
        pw = m.Words.WordAssemblages.ToWording(merged);
        m.Foundation.LogIf(m.ConstructedPluralsDA, "[Comparative of %W is %W]\n", wd, pw);
        return pw;
    }

    /// <summary>The superlative: "big" to "biggest".</summary>
    public static Wording MakeSuperlative(InflectionsModule m, Wording wd, object? nl)
    {
        var pw = Transform(m, wd, nl, m.Nonterminals.AdjectiveToSuperlative);
        m.Foundation.LogIf(m.ConstructedPluralsDA, "[Superlative of %W is %W]\n", wd, pw);
        return pw;
    }

    /// <summary>The property which the adjective compares: "tall" to "tallness".</summary>
    public static Wording MakeQuiddity(InflectionsModule m, Wording wd, object? nl)
    {
        var pw = Transform(m, wd, nl, m.Nonterminals.AdjectiveToQuiddity);
        m.Foundation.LogIf(m.ConstructedPluralsDA, "[Quiddity of %W is %W]\n", wd, pw);
        return pw;
    }

    private static Wording Transform(InflectionsModule m, Wording wd, object? nl, Nonterminal trie)
    {
        var comprised = Str.New();
        var transformed = Str.New();
        if (m.Words.Lexer.WordText(Wordings.FirstWn(wd))[0] == '"')
            m.Foundation.WriteTo(comprised, "some-long-text");
        else
            m.Foundation.WriteTo(comprised, "%N", Wordings.FirstWn(wd));
        nl = DefaultLanguage.Get(m, nl);
        var compTrie = m.Words.PreformUtilities.DefineTrie(trie, Tries.TrieEnd, DefaultLanguage.Get(m, nl));
        Inflect.Suffix(transformed, compTrie, comprised);
        return m.Words.Feeds.FeedText(transformed);
    }
}

/// <summary>To inflect present into past participles (upstream's <c>PastParticiples::</c>).</summary>
public static class PastParticiples
{
    /// <summary>
    /// The wording with its first present participle made past: "turning away" to
    /// "turned away". If no word is recognized as a present participle, nothing is
    /// fed to the lexer and the result is empty.
    /// </summary>
    public static Wording PasturiseWording(InflectionsModule m, Wording wd)
    {
        var f = m.Foundation;
        var feeds = m.Words.Feeds;
        var pasturised = Str.New();
        var from = Str.New();
        var id = feeds.Begin();
        foreach (var i in wd.WordNumbers())
        {
            f.WriteTo(from, "%W", Wordings.OneWord(i));
            if (Str.GetFirstChar(from) == '"') f.WriteTo(pasturised, "some-long-text");
            else if (PasturiseText(m, pasturised, from))
            {
                if (i > Wordings.FirstWn(wd)) feeds.FeedWording(Wordings.UpTo(wd, i - 1));
                feeds.FeedText(pasturised);
                if (i < Wordings.LastWn(wd)) feeds.FeedWording(Wordings.From(wd, i + 1));
                break;
            }
        }
        var plw = feeds.End(id);
        f.LogIf(m.ConstructedPastParticiplesDA, "[Past participle of %W is %W]\n", wd, plw);
        return plw;
    }

    /// <summary>Turns a present participle into a past one: false if it is not recognized as one.</summary>
    public static bool PasturiseText(InflectionsModule m, TextStream? output, TextStream? from)
    {
        var pastTrie = m.Words.PreformUtilities.DefineTrie(m.Nonterminals.PasturiseParticiple, Tries.TrieStart,
            DefaultLanguage.Get(m, null));
        return Inflect.Suffix(output, pastTrie, from);
    }
}

/// <summary>An entry in the dictionary of plurals (upstream's <c>plural_dictionary_entry</c>).</summary>
public sealed class PluralDictionaryEntry : Allocated
{
    public object? DefinedIn { get; set; }

    public Wording SingularForm { get; set; }

    public Wording PluralForm { get; set; }
}

/// <summary>To form plurals of nouns (upstream's <c>Pluralisation::</c>).</summary>
public static class Pluralisation
{
    /// <summary>Records a plural better than the one which would be made; a phrase may have several.</summary>
    public static void Register(InflectionsModule m, Wording s, Wording p, object? nl)
    {
        var pde = m.Foundation.Memory.Create<PluralDictionaryEntry>();
        pde.SingularForm = s;
        pde.PluralForm = p;
        pde.DefinedIn = nl;
        m.Foundation.LogIf(m.ConstructedPluralsDA, "[Registering plural of %W as %W]\n", s, p);
    }

    /// <summary>
    /// The next plural of <paramref name="wd"/> after the dictionary entry
    /// <paramref name="searchFrom"/> (null to start): the entry giving it, or null
    /// when the plural is the last, one made by the trie rather than found.
    /// </summary>
    public static PluralDictionaryEntry? Make(InflectionsModule m, Wording wd, out Wording pw,
        PluralDictionaryEntry? searchFrom, object? nl)
    {
        nl = DefaultLanguage.Get(m, nl);
        var f = m.Foundation;

        if (Wordings.Empty(wd)) { pw = Wordings.EmptyWording; return null; }

        searchFrom = searchFrom is null ? f.Memory.First<PluralDictionaryEntry>() : Memory.Next(searchFrom);

        for (var pde = searchFrom; pde is not null; pde = Memory.Next(pde))
            if (pde.DefinedIn is null || pde.DefinedIn == nl)
                if (m.Words.Wordings.Match(wd, pde.SingularForm))
                {
                    pw = pde.PluralForm;
                    return pde;
                }

        var feeds = m.Words.Feeds;
        var id = feeds.Begin();
        if (Wordings.Length(wd) > 1) feeds.FeedWording(Wordings.TrimLastWord(wd));
        var lastWn = Wordings.LastWn(wd);
        var original = Str.New();
        var pluralised = Str.New();
        f.WriteTo(original, "%+W", Wordings.OneWord(lastWn));
        if (m.Words.Lexer.WordText(lastWn)[0] == '"') f.WriteTo(pluralised, "some-long-text");
        else Regular(m, pluralised, original, nl);
        feeds.FeedText(pluralised);
        pw = feeds.End(id);
        f.LogIf(m.ConstructedPluralsDA, "[Constructing plural of %W as %W]\n", wd, pw);
        return null;
    }

    /// <summary>Writes the plural of a single noun, made by the language's trie.</summary>
    public static bool Regular(InflectionsModule m, TextStream? output, TextStream? from, object? nl)
    {
        nl = DefaultLanguage.Get(m, nl);
        var pluralTrie = m.Words.PreformUtilities.DefineTrie(m.Nonterminals.SingularNounToItsPlural, Tries.TrieEnd,
            DefaultLanguage.Get(m, nl));
        return Inflect.Suffix(output, pluralTrie, from);
    }
}
