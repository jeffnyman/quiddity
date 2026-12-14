// Ported from inweb, foundation module: Chapter 3/Pathnames.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// The location of a directory, real or hypothetical (upstream's <c>pathname</c>):
/// one level of a path, linked to its parent. The root of the file system is null,
/// and the outermost level of an absolute path begins with <c>/</c>.
/// </summary>
public sealed class Pathname
{
    internal Pathname(TextStream intermediate, Pathname? parent)
    {
        Intermediate = intermediate;
        PathnameOfParent = parent;
    }

    /// <summary>The name of this level.</summary>
    public TextStream Intermediate { get; }

    public Pathname? PathnameOfParent { get; internal set; }

    /// <summary>Whether this directory is known to exist in the file system.</summary>
    public bool KnownToExist { get; set; }

    /// <summary>The path as text, written with <c>/</c> separators.</summary>
    public override string ToString()
    {
        var s = Streams.NewInMemory();
        Pathnames.WriteTo(s, this);
        return s.ToString();
    }
}

/// <summary>Operations on <see cref="Pathname"/>s.</summary>
public static class Pathnames
{
    /// <summary>The subdirectory <paramref name="dirName"/> of <paramref name="p"/> (or of the root, if null).</summary>
    public static Pathname Down(Pathname? p, TextStream? dirName) => Primitive(dirName, 0, Str.Len(dirName), p);

    public static Pathname Primitive(TextStream? str, int from, int to, Pathname? parent)
    {
        if (to - from <= 0) InternalErrorException.Raise("empty intermediate pathname", "inweb/foundation-module/Chapter 3/Pathnames.w", 158);
        var intermediate = Streams.NewInMemory();
        if (str is not null)
            for (var i = from; i < to; i++) Streams.PutC(Str.Get(Str.At(str, i)), intermediate);
        return new Pathname(intermediate, parent);
    }

    /// <summary>
    /// The pathname for a text such as <c>paris/roubaix</c>. Empty levels are ignored,
    /// except that a leading separator marks an absolute path.
    /// </summary>
    public static Pathname? FromText(TextStream? path) => FromTextRelative(null, path);

    public static Pathname? FromTextRelative(Pathname? p, TextStream? path)
    {
        var at = p;
        int i = 0, pos = 0;
        if (Str.Get(Str.Start(path)) != 0 && p is null) i++;
        for (; i < Str.Len(path); i++)
            if (Platform.IsFolderSeparator(Str.Get(Str.At(path, i))))
            {
                if (i > pos) at = Primitive(path, pos, i, at);
                pos = i + 1;
            }
        if (i > pos) at = Primitive(path, pos, i, at);
        return at;
    }

    /// <summary>Implements the <c>%p</c> escape.</summary>
    public static void Writer(TextStream stream, string formatString, object? data) => WriteTo(stream, (Pathname?)data);

    /// <summary>Writes a pathname, or <c>.</c> for the root.</summary>
    public static void WriteTo(TextStream? output, Pathname? p)
    {
        if (p is not null) WriteR(output, p);
        else Streams.PutC('.', output);
    }

    private static void WriteR(TextStream? output, Pathname p)
    {
        if (p.PathnameOfParent is not null)
        {
            WriteR(output, p.PathnameOfParent);
            Streams.PutC(Platform.FolderSeparator, output);
        }
        Streams.Copy(output, p.Intermediate);
    }

    /// <summary>The text of a pathname, as written by <c>%p</c>.</summary>
    public static TextStream ToText(Pathname? p)
    {
        var s = Streams.NewInMemory();
        WriteTo(s, p);
        return s;
    }

    /// <summary>Writes <paramref name="r"/> relative to <paramref name="p"/>, which must contain it.</summary>
    public static void ToTextRelative(TextStream? output, Pathname? p, Pathname? r)
    {
        var rt = ToText(r);
        var pt = ToText(p);
        var n = Str.Len(pt);
        if (Str.PrefixEq(rt, pt, n) && Platform.IsFolderSeparator(Str.GetAt(rt, n)))
        {
            Str.DeleteNCharacters(rt, n + 1);
            Streams.Copy(output, rt);
        }
        else if (!Str.Eq(rt, pt))
        {
            InternalErrorException.Raise("pathname not relative to pathname", "inweb/foundation-module/Chapter 3/Pathnames.w", 248);
        }
    }

    /// <summary>As <see cref="ToTextRelative"/>; Quiddity always writes forward slashes.</summary>
    public static void ToTextRelativeForwardSlashed(TextStream? output, Pathname? p, Pathname? r)
    {
        var rt = ToText(r);
        var pt = ToText(p);
        var n = Str.Len(pt);
        if (Str.PrefixEq(rt, pt, n) && Str.GetAt(rt, n) == '/')
        {
            Str.DeleteNCharacters(rt, n + 1);
            Streams.Copy(output, rt);
        }
        else if (!Str.Eq(rt, pt))
        {
            InternalErrorException.Raise("pathname not relative to pathname", "inweb/foundation-module/Chapter 3/Pathnames.w", 263);
        }
    }

    public static Pathname? Up(Pathname? p)
    {
        if (p is null) InternalErrorException.Raise("can't go up from root directory", "inweb/foundation-module/Chapter 3/Pathnames.w", 269);
        return p!.PathnameOfParent;
    }

    public static TextStream? DirectoryName(Pathname? p) => p?.Intermediate;

    /// <summary>Whether two pathnames are written identically.</summary>
    public static bool Resemble(Pathname? p1, Pathname? p2) => Str.Eq(ToText(p1), ToText(p2));

    /// <summary>A minimal relative URL from a page in <paramref name="from"/> to the directory <paramref name="to"/>.</summary>
    public static void RelativeUrl(TextStream? output, Pathname? from, Pathname? to)
    {
        var url = Streams.NewInMemory();
        var found = false;
        for (var p = to; p is not null && !found; p = Up(p))
        {
            var pt = ToText(p);
            var qUpCount = 0;
            for (var q = from; q is not null && !found; q = Up(q))
            {
                if (Str.Eq(pt, ToText(q)))
                {
                    for (var i = 0; i < qUpCount; i++) Streams.Literal(url, "../");
                    var fpt = ToText(to);
                    Str.Substr(url, Str.At(fpt, Str.Len(pt) + 1), Str.End(fpt));
                    found = true;
                }
                qUpCount++;
            }
        }
        if (!found)
        {
            for (var q = from; q is not null; q = Up(q)) Streams.Literal(url, "../");
            WriteTo(url, to);
        }
        Streams.Copy(output, url);
        if (Str.Len(url) > 0 && Str.GetLastChar(url) != '/') Streams.PutC('/', output);
    }

    /// <summary>Creates the directory (but not its parents) if need be; true if it now exists.</summary>
    public static bool CreateInFileSystem(FoundationModule foundation, Pathname? p)
    {
        if (p is null) return true;
        if (p.KnownToExist) return true;
        p.KnownToExist = Platform.Mkdir(foundation.HostPath(p));
        return p.KnownToExist;
    }

    public static bool CreateInFileSystemRecursively(FoundationModule foundation, Pathname? p)
    {
        if (p?.PathnameOfParent is not null && !CreateInFileSystemRecursively(foundation, p.PathnameOfParent)) return false;
        return CreateInFileSystem(foundation, p);
    }

    /// <summary>Makes <paramref name="dest"/> an exact copy of <paramref name="source"/>; 0 on success.</summary>
    public static int Rsync(FoundationModule foundation, Pathname? source, Pathname? dest) =>
        Platform.Rsync(foundation.HostPath(source), foundation.HostPath(dest));

    public static bool MoveDirectory(FoundationModule foundation, Pathname? from, Pathname? to) =>
        Platform.RenameDirectory(foundation.HostPath(from), foundation.HostPath(to));
}
