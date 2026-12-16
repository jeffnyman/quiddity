// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Inform6;

/// <summary>What kind of thing a name in an Inform 6 program is.</summary>
public enum Inform6SymbolKind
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
/// A name an Inform 6 program defines, and where: the file (as a full path) and line of its
/// definition, or, for an action, where it was first named.
/// </summary>
/// <param name="Name">The name, as first written (Inform 6's names are the same in any case); an action's without its <c>__A</c>.</param>
/// <param name="Kind">What kind of thing it is.</param>
/// <param name="File">The full path of the file it was defined in.</param>
/// <param name="Line">The line it was defined on, counting from 1.</param>
/// <param name="Value">A constant's value, if it is a number known when it was defined; otherwise null.</param>
public sealed record Inform6Symbol(string Name, Inform6SymbolKind Kind, string File, int Line, int? Value);

public sealed partial class Inform6Compiler
{
    /// <summary>
    /// Quiddity's own: called, once the program has been compiled (or the compiler stopped by
    /// a fatal error), with the names the program and the files it includes define, in the
    /// order they were first written, and the full paths of the source files it read: for an
    /// editor, which can then go to where each was defined. The compiler's own names, and
    /// names used but never defined, are left out.
    /// </summary>
    public Action<IReadOnlyList<Inform6Symbol>, IReadOnlyList<string>>? SymbolsDefined { get; set; }

    private bool symbolsReported;

    /// <summary>Tells <see cref="SymbolsDefined"/> of the names defined, while the compiler still has them.</summary>
    private void ReportSymbols()
    {
        if (SymbolsDefined is not { } defined || symbolsReported || Symbols is null || InputFiles is null) return;
        symbolsReported = true;
        var found = new List<Inform6Symbol>();
        for (var i = 0; i < NoSymbols; i++)
        {
            ref var s = ref Symbols[i];
            if ((s.Flags & (UNKNOWN_SFLAG | SYSTEM_SFLAG)) != 0) continue;
            var j = s.Line.FileIndex;
            if (j <= 0 || j > TotalFiles || FullPathOf(InputFiles[j - 1].Filename) is not { } file) continue;
            var name = Utf8(s.Name);
            Inform6SymbolKind? kind = (s.Flags & ACTION_SFLAG) != 0 ? Inform6SymbolKind.Action : s.Type switch
            {
                ROUTINE_T => Inform6SymbolKind.Routine,
                GLOBAL_VARIABLE_T => Inform6SymbolKind.GlobalVariable,
                ARRAY_T => Inform6SymbolKind.Array,
                STATIC_ARRAY_T => Inform6SymbolKind.StaticArray,
                CONSTANT_T => Inform6SymbolKind.Constant,
                ATTRIBUTE_T => Inform6SymbolKind.Attribute,
                PROPERTY_T => Inform6SymbolKind.Property,
                INDIVIDUAL_PROPERTY_T => Inform6SymbolKind.IndividualProperty,
                OBJECT_T => Inform6SymbolKind.Object,
                CLASS_T => Inform6SymbolKind.Class,
                FAKE_ACTION_T => Inform6SymbolKind.FakeAction,
                _ => null,
            };
            if (kind is not { } k) continue;
            if (k is Inform6SymbolKind.Action or Inform6SymbolKind.FakeAction && name.EndsWith("__A", StringComparison.Ordinal))
                name = name[..^3];
            int? value = k == Inform6SymbolKind.Constant && s.Marker == 0 ? s.Value : null;
            found.Add(new Inform6Symbol(name, k, file, s.Line.LineNumber, value));
        }
        var files = new List<string>();
        for (var j = 0; j < TotalFiles; j++)
            if (InputFiles[j].IsInput != 0 && FullPathOf(InputFiles[j].Filename) is { } file && !files.Contains(file))
                files.Add(file);
        defined(found, files);
    }
}
