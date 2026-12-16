// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics.CodeAnalysis;

namespace Quiddity;

/// <summary>What kind of thing a name in an Inform 6 program is.</summary>
[Experimental(StoryIndex.Diagnostic)]
public enum Inform6DefinitionKind
{
    /// <summary>A routine: <c>[ Name ...;</c>.</summary>
    Routine,

    /// <summary>A global variable: <c>Global name;</c>.</summary>
    GlobalVariable,

    /// <summary>An array: <c>Array name ...;</c>.</summary>
    Array,

    /// <summary>A static array: <c>Array name static ...;</c>.</summary>
    StaticArray,

    /// <summary>A constant: <c>Constant name ...;</c>.</summary>
    Constant,

    /// <summary>An attribute: <c>Attribute name;</c>.</summary>
    Attribute,

    /// <summary>A common property: <c>Property name;</c>.</summary>
    Property,

    /// <summary>An individual property, made by giving it to an object or class.</summary>
    IndividualProperty,

    /// <summary>An object: <c>Object name ...;</c>, or an object of a class.</summary>
    Object,

    /// <summary>A class: <c>Class name ...;</c>.</summary>
    Class,

    /// <summary>An action, named by <c>##Name</c> or by a grammar line, whose routine is <c>NameSub</c>.</summary>
    Action,

    /// <summary>A fake action: <c>Fake_Action name;</c>.</summary>
    FakeAction,
}

/// <summary>
/// A name an Inform 6 program defines, and where: the file and line of its definition, or,
/// for an action, where it was first named.
/// </summary>
/// <param name="Name">The name, as first written (Inform 6's names are the same in any case); an action's without its <c>__A</c>.</param>
/// <param name="Kind">What kind of thing it is.</param>
/// <param name="Place">Where it was defined: the file's full path, and the line.</param>
/// <param name="Value">A constant's value, if it is a number known when it was defined; otherwise null.</param>
[Experimental(StoryIndex.Diagnostic)]
public sealed record Inform6Definition(string Name, Inform6DefinitionKind Kind, IndexedPlace Place, int? Value);

/// <summary>A name of an Inform 6 program at a place in a line: what it names, and where in the line it is, from <see cref="Start"/> up to <see cref="End"/>.</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record Inform6Name(Inform6Definition Definition, int Start, int End);

/// <summary>A name which might be written, for completion, and where in the line the part of it typed begins (it ends where completion was asked for).</summary>
[Experimental(StoryIndex.Diagnostic)]
public sealed record Inform6Completion(Inform6Definition Definition, int Start);

/// <summary>
/// What the names of an Inform 6 program are, and where they were defined, as Inform 6 found
/// them when it last compiled the program (see <see cref="CompilationContext.CheckInform6"/>):
/// for go to definition, hover and completion. Inform 6's names are single words, and the
/// same in any case.
/// </summary>
/// <remarks>
/// Like <see cref="StoryDefinitions"/>, this finds definitions, not references, and nothing
/// says which of a routine's local variables a name means: locals are not among the names.
/// It is experimental, and using it gives the warning <c>QUIDDITY001</c>.
/// </remarks>
[Experimental(StoryIndex.Diagnostic)]
public sealed class Inform6Definitions
{
    private readonly Dictionary<string, List<Inform6Definition>> named = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Learns the names of a program, and the files it was compiled from.</summary>
    public Inform6Definitions(IReadOnlyList<Inform6Definition> symbols, IReadOnlyList<string> files)
    {
        ArgumentNullException.ThrowIfNull(symbols);
        ArgumentNullException.ThrowIfNull(files);
        Symbols = symbols;
        Files = files;
        foreach (var s in symbols)
        {
            if (!named.TryGetValue(s.Name, out var list)) named[s.Name] = list = [];
            list.Add(s);
        }
    }

    /// <summary>The names the program and the files it includes define, in the order they were first written.</summary>
    public IReadOnlyList<Inform6Definition> Symbols { get; }

    /// <summary>The full paths of the source files the program was compiled from: itself and the files it includes.</summary>
    public IReadOnlyList<string> Files { get; }

    /// <summary>
    /// What is named at a character of a line of Inform 6 source, counting from 0: the name
    /// the character is in or just after, unless it is in a string or a comment. An action is
    /// found from <c>##Name</c>, and from its name after <c>-&gt;</c> in a grammar line.
    /// </summary>
    public IReadOnlyList<Inform6Name> At(string line, int character)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (character < 0 || character > line.Length || !IsCode(line, character)) return [];
        var start = character;
        while (start > 0 && IsNameCharacter(line[start - 1])) start--;
        var end = character;
        while (end < line.Length && IsNameCharacter(line[end])) end++;
        if (start == end || char.IsAsciiDigit(line[start])) return [];
        if (!named.TryGetValue(line[start..end], out var found)) return [];
        var action = IsActionAt(line, start);
        return [.. found.Where(s => (s.Kind is Inform6DefinitionKind.Action or Inform6DefinitionKind.FakeAction) == action)
            .Select(s => new Inform6Name(s, start, end))];
    }

    /// <summary>
    /// The names which begin with the part of a name typed before a character of a line,
    /// in the order of their names, unless it is in a string or a comment: actions after
    /// <c>##</c> or <c>-&gt;</c>, and others elsewhere.
    /// </summary>
    public IReadOnlyList<Inform6Completion> Complete(string line, int character)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (character < 0 || character > line.Length || !IsCode(line, character)) return [];
        var start = character;
        while (start > 0 && IsNameCharacter(line[start - 1])) start--;
        if (start < character && char.IsAsciiDigit(line[start])) return [];
        var typed = line[start..character];
        var action = IsActionAt(line, start);
        if (typed.Length == 0 && !action) return [];
        return [.. Symbols
            .Where(s => (s.Kind is Inform6DefinitionKind.Action or Inform6DefinitionKind.FakeAction) == action &&
                s.Name.StartsWith(typed, StringComparison.OrdinalIgnoreCase))
            .DistinctBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .Select(s => new Inform6Completion(s, start))];
    }

    /// <summary>What a name is, as a hover says it: "a routine", "a constant, 10", "an action (its routine is TakeSub)".</summary>
    public static string Describe(Inform6Definition symbol)
    {
        ArgumentNullException.ThrowIfNull(symbol);
        return symbol.Kind switch
        {
            Inform6DefinitionKind.Routine => "a routine",
            Inform6DefinitionKind.GlobalVariable => "a global variable",
            Inform6DefinitionKind.Array => "an array",
            Inform6DefinitionKind.StaticArray => "a static array",
            Inform6DefinitionKind.Constant => symbol.Value is { } value ? $"a constant, {value}" : "a constant",
            Inform6DefinitionKind.Attribute => "an attribute",
            Inform6DefinitionKind.Property => "a common property",
            Inform6DefinitionKind.IndividualProperty => "an individual property",
            Inform6DefinitionKind.Object => "an object",
            Inform6DefinitionKind.Class => "a class",
            Inform6DefinitionKind.Action => $"an action (its routine is {symbol.Name}Sub)",
            Inform6DefinitionKind.FakeAction => "a fake action",
            _ => "",
        };
    }

    private static bool IsNameCharacter(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';

    /// <summary>Whether the name beginning at a place is an action's: after <c>##</c>, or after <c>-&gt;</c> and spaces.</summary>
    private static bool IsActionAt(string line, int start)
    {
        if (start >= 2 && line[start - 1] == '#' && line[start - 2] == '#') return true;
        var i = start;
        while (i > 0 && line[i - 1] is ' ' or '\t') i--;
        return i >= 2 && line[i - 1] == '>' && line[i - 2] == '-';
    }

    /// <summary>Whether a place in a line is in code: not in a string ("..."), a dictionary word ('...') or a comment (! to the end of the line).</summary>
    private static bool IsCode(string line, int character)
    {
        var quote = '\0';
        for (var i = 0; i < character; i++)
        {
            var c = line[i];
            if (quote != '\0')
            {
                if (c == quote) quote = '\0';
            }
            else if (c is '"' or '\'') quote = c;
            else if (c == '!') return false;
        }
        return quote == '\0';
    }

    /// <summary>The library's record of a name Inform 6 reports.</summary>
    internal static Inform6Definition Of(Inform6.Inform6Symbol symbol) =>
        // The kinds are the same, in the same order
        new(symbol.Name, (Inform6DefinitionKind)(int)symbol.Kind, new IndexedPlace(symbol.File, symbol.Line), symbol.Value);
}
