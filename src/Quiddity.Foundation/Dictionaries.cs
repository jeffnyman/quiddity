// Ported from inweb, foundation module: Chapter 2/Dictionaries.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// A hash table from texts to values (upstream's <c>dictionary</c>). In a
/// textual dictionary every value is a <see cref="TextStream"/>.
/// </summary>
/// <remarks>
/// The hash function, the bucket layout, the order of entries within a bucket,
/// and the doubling policy are all upstream's, since anything which iterates over
/// a dictionary sees them.
/// </remarks>
public sealed class Dict
{
    internal Dict(int size, bool textual)
    {
        Textual = textual;
        HashTable = new DictEntry[size];
        for (var i = 0; i < size; i++) HashTable[i] = new DictEntry { Vacant = true };
    }

    /// <summary>Whether the values are texts.</summary>
    public bool Textual { get; }

    /// <summary>The number of key-value pairs currently stored.</summary>
    public int NoEntries { get; internal set; }

    /// <summary>The slots, each the head of a chain of entries.</summary>
    internal DictEntry[] HashTable { get; set; }

    public int HashTableSize => HashTable.Length;
}

/// <summary>One entry in a <see cref="Dict"/> chain; a vacant entry stores no pair.</summary>
public sealed class DictEntry
{
    public bool Vacant { get; internal set; }

    public TextStream? Key { get; internal set; }

    public object? Value { get; set; }

    internal DictEntry? NextInEntry { get; set; }
}

/// <summary>Operations on <see cref="Dict"/> dictionaries.</summary>
public static class Dictionaries
{
    public static Dict New(int size, bool textual)
    {
        if (size < 2) InternalErrorException.Raise("dictionary too small", "inweb/foundation-module/Chapter 2/Dictionaries.w", 33);
        return new Dict(size, textual);
    }

    /// <summary>Writes the slots and their entries.</summary>
    public static void Log(Writers writers, TextStream? output, Dict d)
    {
        writers.Printf(output, "Dictionary:\n");
        Streams.Indent(output);
        for (var i = 0; i < d.HashTableSize; i++)
        {
            writers.Printf(output, "Slot %02d:", i);
            for (var e = d.HashTable[i]; e is not null; e = e.NextInEntry)
            {
                if (e.Vacant) writers.Printf(output, " vacant");
                else if (d.Textual) writers.Printf(output, " %S='%S'", e.Key, e.Value);
                else writers.Printf(output, " %S=<binary>", e.Key);
            }
            writers.Printf(output, "\n");
        }
        Streams.Outdent(output);
    }

    /// <summary>The slot, from 0 to <paramref name="n"/> - 1, in which a key belongs.</summary>
    public static int Hash(TextStream? key, int n)
    {
        uint hash = 0;
        for (var i = 0; i < Str.Len(key); i++)
            hash = unchecked(16339 * hash + Str.GetAt(key, i));
        return (int)(hash % (uint)n);
    }

    public static DictEntry? Find(Dict? d, TextStream? key) => FindP(d, key, 0);

    public static DictEntry Create(Dict? d, TextStream? key) => FindP(d, key, 1)!;

    public static void Destroy(Dict? d, TextStream? key) => FindP(d, key, -1);

    public static DictEntry? FindLiteral(Dict? d, string literal) => Find(d, Str.NewFromWideString(literal));

    public static DictEntry CreateLiteral(Dict? d, string literal) => Create(d, Str.NewFromWideString(literal));

    public static void DestroyLiteral(Dict? d, string literal) => Destroy(d, Str.NewFromWideString(literal));

    /// <summary>Finds an entry (<paramref name="change"/> 0), creates it (+1), or deletes it (-1).</summary>
    private static DictEntry? FindP(Dict? d, TextStream? key, int change)
    {
        if (d is null)
        {
            if (change == 0) return null;
            InternalErrorException.Raise("tried to create or destroy in a null dictionary", "inweb/foundation-module/Chapter 2/Dictionaries.w", 134);
        }
        if (change == 1 && d!.NoEntries > d.HashTableSize)
        {
            // Double the table, re-adding the entries in slot order.
            var d2 = New(2 * d.HashTableSize, d.Textual);
            for (var i = 0; i < d.HashTableSize; i++)
                for (var e = d.HashTable[i]; e is not null; e = e.NextInEntry)
                    if (!e.Vacant)
                    {
                        var e2 = FindP(d2, e.Key, 1)!;
                        e2.Value = e.Value;
                    }
            d.HashTable = d2.HashTable;
        }

        DictEntry? last = null;
        for (var e = d!.HashTable[Hash(key, d.HashTableSize)]; e is not null; e = e.NextInEntry)
        {
            last = e;
            if (e.Vacant)
            {
                if (change == 1)
                {
                    MakeEntry(d, e, key);
                    return e;
                }
            }
            else if (Str.Eq(key, e.Key))
            {
                if (change == -1)
                {
                    e.Vacant = true;
                    d.NoEntries--;
                    if (d.Textual && e.Value is TextStream t) Str.DisposeOf(t);
                    e.Value = null;
                }
                return e;
            }
        }
        if (change == 1)
        {
            var e = new DictEntry();
            MakeEntry(d, e, key);
            last!.NextInEntry = e;
            return e;
        }
        return null;
    }

    private static void MakeEntry(Dict d, DictEntry e, TextStream? key)
    {
        e.Vacant = false;
        e.Value = d.Textual ? Str.New() : null;
        e.Key = Str.Duplicate(key);
        d.NoEntries++;
    }

    public static object? ValueForEntry(DictEntry? de) => de?.Value;

    public static object? ReadValue(Dict? d, TextStream? key)
    {
        if (d is null) return null;
        if (d.Textual) InternalErrorException.Raise("textual dictionary accessed as pointy", "inweb/foundation-module/Chapter 2/Dictionaries.w", 208);
        var e = Find(d, key);
        if (e is null) InternalErrorException.Raise("read null dictionary entry", "inweb/foundation-module/Chapter 2/Dictionaries.w", 210);
        if (e!.Vacant) InternalErrorException.Raise("read vacant dictionary entry", "inweb/foundation-module/Chapter 2/Dictionaries.w", 211);
        return e.Value;
    }

    public static object? ReadValueLiteral(Dict? d, string key) => ReadValue(d, Str.NewFromWideString(key));

    public static void WriteValue(Dict? d, TextStream? key, object? value)
    {
        if (d is null) InternalErrorException.Raise("wrote to null dictionary", "inweb/foundation-module/Chapter 2/Dictionaries.w", 224);
        if (d!.Textual) InternalErrorException.Raise("textual dictionary accessed as pointy", "inweb/foundation-module/Chapter 2/Dictionaries.w", 225);
        var e = Find(d, key);
        if (e is null) InternalErrorException.Raise("wrote null dictionary entry", "inweb/foundation-module/Chapter 2/Dictionaries.w", 227);
        if (e!.Vacant) InternalErrorException.Raise("wrote vacant dictionary entry", "inweb/foundation-module/Chapter 2/Dictionaries.w", 228);
        e.Value = value;
    }

    public static void WriteValueLiteral(Dict? d, string key, object? value) => WriteValue(d, Str.NewFromWideString(key), value);

    /// <summary>Creates an entry in a textual dictionary, returning its (empty) text value.</summary>
    public static TextStream CreateText(Dict? d, TextStream? key)
    {
        if (d is null) InternalErrorException.Raise("wrote to null dictionary", "inweb/foundation-module/Chapter 2/Dictionaries.w", 245);
        if (!d!.Textual) InternalErrorException.Raise("pointy dictionary accessed as textual", "inweb/foundation-module/Chapter 2/Dictionaries.w", 246);
        return (TextStream)Create(d, key).Value!;
    }

    public static TextStream CreateTextLiteral(Dict? d, string key) => CreateText(d, Str.NewFromWideString(key));

    /// <summary>The text value for a key, or null if there is no entry.</summary>
    public static TextStream? GetText(Dict? d, TextStream? key)
    {
        if (d is null) return null;
        if (!d.Textual) InternalErrorException.Raise("pointy dictionary accessed as textual", "inweb/foundation-module/Chapter 2/Dictionaries.w", 263);
        return (TextStream?)Find(d, key)?.Value;
    }

    public static TextStream? GetTextLiteral(Dict? d, string key) => GetText(d, Str.NewFromWideString(key));

    public static void DisposeOf(Dict d)
    {
        if (d.Textual)
            for (var i = 0; i < d.HashTableSize; i++)
                for (var e = d.HashTable[i]; e is not null; e = e.NextInEntry)
                    if (!e.Vacant && e.Value is TextStream t) Str.DisposeOf(t);
        d.HashTable = [];
    }
}
