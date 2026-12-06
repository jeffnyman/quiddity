// Ported from inweb, foundation module: Chapter 3/Filenames.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>The location of a file, real or hypothetical (upstream's <c>filename</c>): a leafname in a directory.</summary>
public sealed class Filename
{
    internal Filename(Pathname? location, TextStream leafname)
    {
        PathnameOfLocation = location;
        Leafname = leafname;
    }

    public Pathname? PathnameOfLocation { get; internal set; }

    public TextStream Leafname { get; }

    /// <summary>The filename as text, written with <c>/</c> separators.</summary>
    public override string ToString() => Filenames.ToText(this).ToString();
}

/// <summary>The formats a file might be in, guessed from its extension (upstream's <c>FORMAT_PERHAPS_*</c>).</summary>
public enum FileFormat
{
    Unrecognised = 0,
    Html = 1,
    Jpeg = 2,
    Png = 3,
    Ogg = 4,
    Aiff = 5,
    Midi = 6,
    Mod = 7,
    Glulx = 8,
    Zcode = 9,
    Svg = 10,
    Gif = 11,
    Mp3 = 12,
}

/// <summary>Operations on <see cref="Filename"/>s.</summary>
public static class Filenames
{
    public static Filename In(Pathname? p, TextStream? fileName) => Primitive(fileName, 0, Str.Len(fileName), p);

    /// <summary>A filename from part of a text; an empty leafname becomes <c>__empty_filename</c>.</summary>
    public static Filename Primitive(TextStream? s, int from, int to, Pathname? p)
    {
        TextStream leafname;
        if (to - from <= 0)
        {
            leafname = Str.Duplicate(Str.Literal("__empty_filename"));
        }
        else
        {
            leafname = Streams.NewInMemory();
            var pos = Str.At(s, from);
            for (var i = from; i < to; i++, pos = Str.Forward(pos)) Streams.PutC(Str.Get(pos), leafname);
        }
        return new Filename(p, leafname);
    }

    public static Filename FromText(TextStream? path)
    {
        int i = 0, pos = -1;
        for (var at = 0; at < Str.Len(path); at++)
        {
            if (Platform.IsFolderSeparator(Str.GetAt(path, at))) pos = i;
            i++;
        }
        Pathname? p = null;
        if (pos >= 0)
        {
            var pt = Streams.NewInMemory();
            Str.Substr(pt, Str.At(path, 0), Str.At(path, pos));
            p = Pathnames.FromText(pt);
        }
        return Primitive(path, pos + 1, Str.Len(path), p);
    }

    /// <summary>A filename for a text which, if relative, is relative to <paramref name="from"/>.</summary>
    public static Filename FromTextRelative(Pathname? from, TextStream? path)
    {
        var f = FromText(path);
        if (from is not null)
        {
            if (f.PathnameOfLocation is null)
            {
                f.PathnameOfLocation = from;
            }
            else
            {
                var p = f.PathnameOfLocation;
                while (p.PathnameOfParent is not null) p = p.PathnameOfParent;
                p.PathnameOfParent = from;
            }
        }
        return f;
    }

    /// <summary>Implements the <c>%f</c> escape.</summary>
    public static void Writer(TextStream stream, string formatString, object? data) => WriteTo(stream, (Filename?)data);

    public static void WriteTo(TextStream? output, Filename? f)
    {
        if (f is null)
        {
            Streams.Literal(output, "<no file>");
            return;
        }
        if (f.PathnameOfLocation is not null)
        {
            Pathnames.WriteTo(output, f.PathnameOfLocation);
            Streams.PutC(Platform.FolderSeparator, output);
        }
        Streams.Copy(output, f.Leafname);
    }

    /// <summary>The text of a filename, as written by <c>%f</c>.</summary>
    public static TextStream ToText(Filename? f)
    {
        var s = Streams.NewInMemory();
        WriteTo(s, f);
        return s;
    }

    /// <summary>Writes a filename relative to <paramref name="p"/>, climbing with <c>../</c> as needed.</summary>
    public static void ToTextRelative(TextStream? output, Filename? f, Pathname? p)
    {
        var ft = ToText(f);
        var pt = Pathnames.ToText(p);
        var n = Str.Len(pt);
        if (Str.PrefixEq(ft, pt, n) && Platform.IsFolderSeparator(Str.GetAt(ft, n)))
        {
            Str.DeleteNCharacters(ft, n + 1);
            Streams.Copy(output, ft);
        }
        else if (p is null)
        {
            Streams.Copy(output, ft);
        }
        else
        {
            Streams.Literal(output, "..");
            Streams.PutC(Platform.FolderSeparator, output);
            ToTextRelative(output, f, Pathnames.Up(p));
        }
    }

    public static Pathname? Up(Filename? f) => f?.PathnameOfLocation;

    public static Filename WithoutPath(Filename f) => In(null, f.Leafname);

    public static TextStream? GetLeafname(Filename? f) => f?.Leafname;

    /// <summary>Writes the leafname up to its first dot.</summary>
    public static void WriteUnextendedLeafname(TextStream? output, Filename f)
    {
        for (var i = 0; i < Str.Len(f.Leafname); i++)
        {
            var c = Str.GetAt(f.Leafname, i);
            if (c == '.') return;
            Streams.PutC(c, output);
        }
    }

    /// <summary>Writes everything from the first dot, ignoring trailing white space and dots.</summary>
    public static void WriteExtension(TextStream? output, Filename f)
    {
        var ext = Streams.NewInMemory();
        var on = false;
        for (var i = 0; i < Str.Len(f.Leafname); i++)
        {
            var c = Str.GetAt(f.Leafname, i);
            if (c == '.') on = true;
            if (on) Streams.PutC(c, ext);
        }
        while (Characters.IsUnicodeWhitespace(Str.GetLastChar(ext)) || Str.GetLastChar(ext) == '.')
            Str.DeleteLastCharacter(ext);
        Streams.Copy(output, ext);
    }

    /// <summary>The same filename with its extension replaced (or removed, if <paramref name="extension"/> is empty).</summary>
    public static Filename SetExtension(Filename f, TextStream? extension)
    {
        var newLeaf = Streams.NewInMemory();
        WriteUnextendedLeafname(newLeaf, f);
        if (Str.Len(extension) > 0)
        {
            if (Str.GetFirstChar(extension) != '.') Streams.PutC('.', newLeaf);
            Streams.Copy(newLeaf, extension);
        }
        return In(f.PathnameOfLocation, newLeaf);
    }

    /// <summary>Writes the last part of a multi-part extension: <c>.zip</c> for <c>.tar.zip</c>.</summary>
    public static void WriteFinalExtension(TextStream? output, Filename f)
    {
        var ext = Streams.NewInMemory();
        WriteExtension(ext, f);
        var (_, lastDot) = Dots(ext);
        if (lastDot >= 0)
            for (var i = lastDot; i < Str.Len(ext); i++) Streams.PutC(Str.GetAt(ext, i), output);
    }

    /// <summary>Writes the penultimate part of a multi-part extension: <c>.tar</c> for <c>.tar.zip</c>.</summary>
    public static void WritePenultimateExtension(TextStream? output, Filename f)
    {
        var ext = Streams.NewInMemory();
        WriteExtension(ext, f);
        var (penultimateDot, lastDot) = Dots(ext);
        if (penultimateDot >= 0)
            for (var i = penultimateDot; i < lastDot; i++) Streams.PutC(Str.GetAt(ext, i), output);
    }

    private static (int Penultimate, int Last) Dots(TextStream ext)
    {
        int penultimate = -1, last = -1;
        for (var i = 0; i < Str.Len(ext); i++)
            if (Str.GetAt(ext, i) == '.') { penultimate = last; last = i; }
        return (penultimate, last);
    }

    /// <summary>Guesses a file's format from its extension.</summary>
    public static FileFormat GuessFormat(Filename f)
    {
        var ext = Streams.NewInMemory();
        WriteExtension(ext, f);
        var normalised = Streams.NewInMemory();
        for (var i = 0; i < Str.Len(ext); i++)
        {
            var c = Str.GetAt(ext, i);
            if (c != ' ') Streams.PutC(Characters.ToLower(c), normalised);
        }
        var n = normalised.ToString();
        return n switch
        {
            ".html" or ".htm" => FileFormat.Html,
            ".jpg" or ".jpeg" => FileFormat.Jpeg,
            ".png" => FileFormat.Png,
            ".ogg" => FileFormat.Ogg,
            ".aiff" or ".aif" => FileFormat.Aiff,
            ".midi" or ".mid" => FileFormat.Midi,
            ".mod" => FileFormat.Mod,
            ".svg" => FileFormat.Svg,
            ".gif" => FileFormat.Gif,
            ".mp3" => FileFormat.Mp3,
            _ when Str.Len(normalised) == 3 && Str.GetAt(normalised, 0) == '.' && Str.GetAt(normalised, 1) == 'z'
                && Characters.IsDigit(Str.GetAt(normalised, 2)) => FileFormat.Zcode,
            _ when Str.Len(normalised) > 0 && Str.GetLastChar(normalised) == 'x' => FileFormat.Glulx,
            _ => FileFormat.Unrecognised,
        };
    }

    /// <summary>
    /// Opens a file for reading, or returns null if it cannot be opened. As with C's
    /// <c>fopen</c>, other handles on the file, for reading or writing, are allowed.
    /// </summary>
    public static FileStream? OpenForReading(FoundationModule foundation, Filename f)
    {
        try
        {
            return foundation.Opened(new FileStream(foundation.HostPath(f), FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>Opens a file for reading, matching the leafname and its directory case-insensitively if need be.</summary>
    public static FileStream? OpenForReadingCaseless(FoundationModule foundation, Filename f) => CIFilingSystem.Open(foundation, f.ToString());

    /// <summary>
    /// Opens a file for writing (truncating it), or for appending; null if it cannot be
    /// opened. As with C's <c>fopen</c>, other handles on the file are allowed: upstream
    /// relies on this, for instance when generating binary Inter to a file which the
    /// pipeline has also opened as a text stream.
    /// </summary>
    public static FileStream? OpenForWriting(FoundationModule foundation, Filename f, bool append = false)
    {
        try
        {
            return foundation.Opened(new FileStream(foundation.HostPath(f), append ? FileMode.Append : FileMode.Create, FileAccess.Write, FileShare.ReadWrite));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>Whether two filenames are written identically.</summary>
    public static bool Eq(Filename? f1, Filename? f2) => ReferenceEquals(f1, f2) || Str.Eq(ToText(f1), ToText(f2));

    public static bool EqInsensitive(Filename? f1, Filename? f2) =>
        ReferenceEquals(f1, f2) || Str.EqInsensitive(ToText(f1), ToText(f2));

    /// <summary>The modification time in seconds since 1970, or <see cref="Platform.NeverTime"/>.</summary>
    public static long Timestamp(FoundationModule foundation, Filename f) => Platform.Timestamp(foundation.HostPath(f));

    public static int Size(FoundationModule foundation, Filename f) => unchecked((int)Platform.Size(foundation.HostPath(f)));

    /// <summary>Renames a file in place; on success the leafname of <paramref name="f"/> changes to match.</summary>
    public static bool Rename(FoundationModule foundation, Filename f, TextStream newName)
    {
        if (Str.Eq(f.Leafname, newName)) return true;
        var g = In(Up(f), newName);
        var rv = Platform.RenameFile(foundation.HostPath(f), foundation.HostPath(g));
        if (rv) Str.Copy(f.Leafname, newName);
        return rv;
    }

    public static void CopyFile(FoundationModule foundation, Filename from, Filename to) =>
        Platform.CopyFile(foundation.HostPath(from), foundation.HostPath(to));

    public static bool MoveFile(FoundationModule foundation, Filename from, Filename to) =>
        Platform.RenameFile(foundation.HostPath(from), foundation.HostPath(to));
}
