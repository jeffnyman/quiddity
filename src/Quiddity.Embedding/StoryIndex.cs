// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Quiddity;

/// <summary>
/// The Index as data: what the story's Index shows about its kinds, instances, actions,
/// rules, phrases, scenes, tables, variables, properties, relations and lexicon, each
/// with the place where it was made (see <see cref="CompilationResult.IndexData"/>).
/// </summary>
/// <remarks>
/// It is read from the <c>index.json</c> the compiler writes beside the Index's pages.
/// These records are experimental, and may change in later versions: using them gives
/// the warning <c>QUIDDITY001</c>.
/// </remarks>
[Experimental(StoryIndex.Diagnostic)]
public sealed record StoryIndex(
    int Version,
    IReadOnlyList<IndexedKind> Kinds,
    IReadOnlyList<IndexedInstance> Instances,
    IReadOnlyList<IndexedAction> Actions,
    IReadOnlyList<IndexedRulebook> Rulebooks,
    IReadOnlyList<IndexedRule> Rules,
    IReadOnlyList<IndexedPhrase> Phrases,
    IReadOnlyList<IndexedScene> Scenes,
    IReadOnlyList<IndexedTable> Tables,
    IReadOnlyList<IndexedVariable> Variables,
    IReadOnlyList<IndexedProperty> Properties,
    IReadOnlyList<IndexedRelation> Relations,
    IReadOnlyList<IndexedTerm> Lexicon)
{
    /// <summary>The diagnostic given for using these experimental records.</summary>
    public const string Diagnostic = "QUIDDITY001";

    /// <summary>
    /// Everything named, of every category but the rulebooks' copies of their rules, for a
    /// caller which wants only what is defined where.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<IIndexedItem> Items =>
        Kinds.Concat<IIndexedItem>(Instances).Concat(Actions).Concat(Rulebooks).Concat(Rules).Concat(Phrases)
            .Concat(Scenes).Concat(Tables).Concat(Variables).Concat(Properties).Concat(Relations).Concat(Lexicon);

    /// <summary>Reads the data from the text of an <c>index.json</c>; null if it is not of a form this version reads.</summary>
    public static StoryIndex? Parse(string json)
    {
        try
        {
            var index = JsonSerializer.Deserialize(json, StoryIndexJson.Default.StoryIndex);
            return index is { Version: 1 } ? index : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

/// <summary>Something in the Index: its name and where it was made.</summary>
[Experimental(StoryIndex.Diagnostic)]
public interface IIndexedItem
{
    /// <summary>Its name, as the Index gives it; null for a rule with none.</summary>
    string? Name { get; }

    /// <summary>Where it was made; null if it was made by Inform's own extensions, or by no source text.</summary>
    IndexedPlace? Place { get; }
}

/// <summary>A place in the source: a file's full path, and a line, counting from 1.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedPlace(string File, int Line);

/// <summary>A kind, such as <c>container</c>, and the kind it is a kind of, if any.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedKind(string Name, string? Plural, string? Superkind, IndexedPlace? Place) : IIndexedItem;

/// <summary>An instance: a thing, room or other object, or a value such as a colour, with its kind and what holds it.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedInstance(string Name, string? Kind, string? Within, IndexedPlace? Place) : IIndexedItem;

/// <summary>An action, such as <c>taking</c>.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedAction(string Name, bool OutOfWorld, IndexedPlace? Place) : IIndexedItem;

/// <summary>A rulebook, with its rules in the order they are followed.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedRulebook(string Name, IReadOnlyList<IndexedRule> Rules, IndexedPlace? Place) : IIndexedItem;

/// <summary>A rule: its name, if it has one, and the preamble it was written with.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedRule(string? Name, string? Preamble, IndexedPlace? Place) : IIndexedItem;

/// <summary>A phrase, as the Phrasebook shows it (<c>polish (thing) carefully</c>), under its heading there.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedPhrase(string Name, string? Heading, IndexedPlace? Place) : IIndexedItem;

/// <summary>A scene, with its named ends (other than plain beginning and ending).</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedScene(string Name, IReadOnlyList<IndexedSceneEnd> Ends, IndexedPlace? Place) : IIndexedItem;

/// <summary>A named way for a scene to end, with the place where its condition was given.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedSceneEnd(string Name, IndexedPlace? Place) : IIndexedItem;

/// <summary>A table, with its rows and the names of its columns.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedTable(string Name, int Rows, IReadOnlyList<string?> Columns, IndexedPlace? Place) : IIndexedItem;

/// <summary>A global variable, with what it holds as the Index describes it (<c>number</c>).</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedVariable(string Name, string? Contents, IndexedPlace? Place) : IIndexedItem;

/// <summary>A property. The Index gives no place for one.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedProperty(string Name, IndexedPlace? Place) : IIndexedItem;

/// <summary>A relation, with how it relates (<c>various-to-various</c>).</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedRelation(string Name, string? Description, IndexedPlace? Place) : IIndexedItem;

/// <summary>
/// An entry in the Index's lexicon, in its alphabetical order. Its part of speech is
/// <c>kind</c>, <c>object</c>, <c>value</c>, <c>adjective</c>, <c>verb</c> or <c>meaningless verb</c>.
/// </summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record IndexedTerm(string Name, string PartOfSpeech, IndexedPlace? Place) : IIndexedItem;

/// <summary>The JSON of <c>index.json</c>: properties in camel case.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(StoryIndex))]
internal sealed partial class StoryIndexJson : JsonSerializerContext;
