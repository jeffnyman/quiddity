// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;
using System.Text.RegularExpressions;

namespace Quiddity.LanguageServer;

/// <summary>Something named at a place in a line of source text: what it is, and where in the line its name is.</summary>
internal sealed record Found(IIndexedItem Item, int Start, int End);

/// <summary>
/// What the words of the source text name, from the Index as data: for go to definition
/// and hover. Inform's names are several words long ("the old oak tree"), so a name is
/// found as the longest run of words around a place in a line which names something, not
/// as a single identifier. A phrase written in the project's source is found by its fixed
/// words, the parts of it which are not values: "polish (thing) carefully" is found in
/// "polish the red beaker carefully" from "polish" or "carefully".
/// </summary>
/// <remarks>
/// This finds definitions, not references: the text is matched with the names, and nothing
/// says that a particular "it" means the beaker.
/// </remarks>
internal sealed partial class Definitions
{
    /// <summary>The most words a name is looked for in.</summary>
    private const int LongestName = 10;

    private readonly Dictionary<string, List<IIndexedItem>> named = new(StringComparer.Ordinal);
    private readonly List<(IndexedPhrase Phrase, Regex Pattern)> phrases = [];

    public Definitions(StoryIndex index)
    {
        Index = index;
        foreach (var item in index.Items)
        {
            if (item is IndexedPhrase phrase)
            {
                if (phrase.Place is not null && PatternOf(phrase.Name) is { } pattern) phrases.Add((phrase, pattern));
                continue;
            }
            if (item.Name is not { } name || Key(name) is not { Length: > 0 } key) continue;
            // A rule with no name of its own is listed under its preamble, which names nothing
            if (item is IndexedRule && !key.EndsWith(" rule", StringComparison.Ordinal)) continue;
            if (!named.TryGetValue(key, out var list)) named[key] = list = [];
            list.Add(item);
        }
        // A lexicon entry repeats what is named otherwise, where it is
        foreach (var list in named.Values)
            if (list.Any(i => i is not IndexedTerm)) list.RemoveAll(i => i is IndexedTerm);
    }

    public StoryIndex Index { get; }

    /// <summary>What is named at a character of a line: the longest name there, and the phrases whose fixed words are there.</summary>
    public IReadOnlyList<Found> At(string line, int character)
    {
        var found = new List<Found>();
        var words = WordPattern().Matches(line).ToList();
        var k = words.FindIndex(w => character >= w.Index && character <= w.Index + w.Length);
        if (k >= 0)
            for (var length = Math.Min(LongestName, words.Count); length >= 1 && found.Count == 0; length--)
                for (var first = Math.Max(0, k - length + 1); first <= k && first + length <= words.Count; first++)
                {
                    var key = string.Join(' ', words.Skip(first).Take(length).Select(w => w.Value.ToLowerInvariant()));
                    if (!named.TryGetValue(key, out var items)) continue;
                    var last = words[first + length - 1];
                    found.AddRange(items.Select(i => new Found(i, words[first].Index, last.Index + last.Length)));
                }
        foreach (var (phrase, pattern) in phrases)
            foreach (Match m in pattern.Matches(line))
                foreach (var g in m.Groups.Cast<Group>().Skip(1))
                    if (g.Success && character >= g.Index && character <= g.Index + g.Length)
                        found.Add(new Found(phrase, m.Index, m.Index + m.Length));
        return found;
    }

    /// <summary>A name as it is looked for: its words, in lower case, one space apart.</summary>
    private static string Key(string name) =>
        string.Join(' ', WordPattern().Matches(name).Select(w => w.Value.ToLowerInvariant()));

    /// <summary>
    /// The pattern of a phrase, as the Phrasebook writes it: its fixed words, each a group of
    /// its own, with any number of words for each value in brackets, and alternatives such as
    /// "a/an"; without what it decides, after "...". Null if it has no fixed words.
    /// </summary>
    private static Regex? PatternOf(string phrase)
    {
        var decides = phrase.IndexOf(" ... ", StringComparison.Ordinal);
        if (decides >= 0) phrase = phrase[..decides];
        var parts = new List<string>();
        var fixedWords = 0;
        var tokens = PhraseToken().Matches(phrase);
        foreach (Match token in tokens)
        {
            // A value is some words: up to the next fixed word, or, last, to the end of the clause
            if (token.Value.StartsWith('('))
                parts.Add(token == tokens[^1] ? @"[^;:.,""\[\]]*[^\s;:.,""\[\]]" : @"\S(?:.*?\S)?");
            else
            {
                var choices = token.Value.Split('/', StringSplitOptions.RemoveEmptyEntries).Select(Regex.Escape);
                parts.Add("(" + string.Join('|', choices) + ")");
                if (token.Value.Any(char.IsLetter)) fixedWords++;
            }
        }
        if (fixedWords == 0) return null;
        var pattern = new StringBuilder(@"(?<![\p{L}\p{N}])");
        pattern.AppendJoin(@"\s+", parts);
        pattern.Append(@"(?![\p{L}\p{N}])");
        return new Regex(pattern.ToString(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
    }

    /// <summary>What an item is, in a few words, for a hover: "a beaker, in the Lab".</summary>
    public static string Describe(IIndexedItem item) => item switch
    {
        IndexedKind k => k.Superkind is { } super ? $"a kind of {super}" : "a kind",
        IndexedInstance i => (i.Kind is { } kind ? Article(kind) : "an instance") + (i.Within is { } within ? $", in {within}" : ""),
        IndexedAction a => a.OutOfWorld ? "an action out of world" : "an action",
        IndexedRulebook b => b.Rules.Count == 1 ? "a rulebook of 1 rule" : $"a rulebook of {b.Rules.Count} rules",
        IndexedRule r => r.Preamble is { } preamble && r.Name is not null &&
            !preamble.Equals(r.Name, StringComparison.OrdinalIgnoreCase) ? $"a rule: {preamble}" : "a rule",
        IndexedPhrase p => p.Heading is { } heading ? $"a phrase ({heading})" : "a phrase",
        IndexedScene => "a scene",
        IndexedSceneEnd => "a way for a scene to end",
        IndexedTable t => $"a table of {t.Rows} {(t.Rows == 1 ? "row" : "rows")}" +
            (t.Columns.Count > 0 ? ", with columns " + string.Join(", ", t.Columns.OfType<string>()) : ""),
        IndexedVariable v => v.Contents is { } contents ? $"a variable: {contents}" : "a variable",
        IndexedProperty => "a property",
        IndexedRelation r => r.Description is { } description ? $"a relation, {description}" : "a relation",
        IndexedTerm t => Article(t.PartOfSpeech),
        _ => "",
    };

    private static string Article(string noun) =>
        ("aeiou".Contains(char.ToLowerInvariant(noun[0])) ? "an " : "a ") + noun;

    [GeneratedRegex(@"[\p{L}\p{N}_](?:[\p{L}\p{N}_'-]*[\p{L}\p{N}_])?")]
    private static partial Regex WordPattern();

    [GeneratedRegex(@"\([^)]*\)|[^\s()]+")]
    private static partial Regex PhraseToken();
}
