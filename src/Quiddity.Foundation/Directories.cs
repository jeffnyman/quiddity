// Ported from inweb, foundation module: Chapter 3/Directories.w and Chapter 3/Case-Insensitive Filenames.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>A directory being scanned (upstream's <c>scan_directory</c>).</summary>
public sealed class ScanDirectory
{
    internal ScanDirectory(List<string> entries) => this.entries = entries;

    private readonly List<string> entries;
    private int next;

    /// <summary>The next entry in host order, skipping names beginning with a dot; false at the end.</summary>
    public bool Next(TextStream leafname)
    {
        Str.Clear(leafname);
        while (next < entries.Count)
        {
            var entry = entries[next++];
            if (entry.StartsWith('.')) continue;
            Streams.WriteWideString(leafname, entry);
            return true;
        }
        return false;
    }
}

/// <summary>Scanning directories in the file system.</summary>
public static class Directories
{
    /// <summary>Opens a directory for scanning, or returns null if it cannot be opened.</summary>
    public static ScanDirectory? OpenFrom(TextStream? name)
    {
        var entries = Platform.ReadDirectory(name?.ToString() ?? "");
        return entries is null ? null : new ScanDirectory(entries);
    }

    public static ScanDirectory? Open(Pathname? p) => OpenFrom(Pathnames.ToText(p));

    /// <summary>Reads the next entry: directory names end in <c>/</c>, and dot-files are skipped.</summary>
    public static bool Next(ScanDirectory d, TextStream leafname) => d.Next(leafname);

    public static void Close(ScanDirectory d)
    {
    }

    public static bool Exists(Pathname? p) => Open(p) is not null;

    /// <summary>
    /// The contents of a directory, sorted alphabetically but case-insensitively, so
    /// that the order does not depend on the platform.
    /// </summary>
    /// <remarks>
    /// Upstream sorts with <c>qsort</c>, which leaves names differing only in case in an
    /// unspecified order; here such names are ordered by code point, so the result is
    /// always deterministic.
    /// </remarks>
    public static List<TextStream> Listing(Pathname? p)
    {
        var listing = new List<TextStream>();
        var d = Open(p);
        if (d is not null)
        {
            var entry = Str.New();
            while (Next(d, entry))
            {
                listing.Add(entry);
                entry = Str.New();
            }
        }
        listing.Sort(static (a, b) =>
        {
            var c = Str.CmpInsensitive(a, b);
            return c != 0 ? c : Str.Cmp(a, b);
        });
        return listing;
    }

    /// <summary>Renames a directory in place; on success the name of <paramref name="p"/> changes to match.</summary>
    public static bool Rename(Pathname p, TextStream newName)
    {
        var oldName = Pathnames.DirectoryName(p);
        if (Str.Eq(oldName, newName)) return true;
        var q = Pathnames.Down(Pathnames.Up(p), newName);
        var rv = Platform.RenameDirectory(p.ToString(), q.ToString());
        if (rv) Str.Copy(p.Intermediate, newName);
        return rv;
    }

    /// <summary>Deletes files with the given extension (or, if it is empty, any extension) from a directory.</summary>
    public static int DeleteContents(Pathname? p, TextStream? extension) => DeleteContentsInner(p, extension, false);

    public static int DeleteContentsRecursively(Pathname? p, TextStream? extension) => DeleteContentsInner(p, extension, true);

    private static int DeleteContentsInner(Pathname? p, TextStream? extension, bool recurse)
    {
        foreach (var entry in Listing(p))
        {
            if (Platform.IsFolderSeparator(Str.GetLastChar(entry)))
            {
                if (recurse)
                {
                    Str.DeleteLastCharacter(entry);
                    DeleteContentsInner(Pathnames.Down(p, entry), extension, recurse);
                }
            }
            else
            {
                var f = Filenames.In(p, entry);
                var ext = Streams.NewInMemory();
                Filenames.WriteExtension(ext, f);
                if ((Str.Len(extension) == 0 && Str.Len(ext) > 0) || Str.Eq(extension, ext))
                    Platform.DeleteFile(f.ToString());
            }
        }
        return 0;
    }
}

/// <summary>
/// Opening a file whose directory and leafname may be cased differently on disc,
/// such as <c>.../Extensions/Hillary Clinton/Health Care.i7x</c> (upstream's
/// <c>CIFilingSystem</c>).
/// </summary>
/// <remarks>
/// As upstream: the path above the extension's directory must be cased correctly;
/// each of the last two levels is tried as given, and otherwise matched if exactly
/// one entry agrees case-insensitively (in ASCII, as <c>strcasecmp</c> does in the
/// "C" locale). Upstream skips this on Windows, whose file systems are already
/// case-insensitive; doing it everywhere gives the same result there.
/// </remarks>
public static class CIFilingSystem
{
    public static FileStream? Open(string path)
    {
        var handle = TryOpen(path);
        if (handle is not null) return handle;
        if (path.Length < 1) return null;

        // Break the path into a correctly cased top directory, the extension
        // directory, and the leafname, exactly as upstream does (including its
        // treatment of paths with fewer than two separators).
        int extIndex = 0, extDirIndex = 0;
        var ciExtName = "";
        var p = LastSeparator(path, path.Length);
        if (p >= 0)
        {
            extIndex = p;
            ciExtName = path[(p + 1)..];
        }
        var q = LastSeparator(path, extIndex);
        var topDirPath = "";
        if (q >= 0)
        {
            extDirIndex = q;
            topDirPath = path[..q];
        }
        var dirLength = extIndex - extDirIndex;
        if (dirLength > 0) dirLength--;
        var ciExtDirPath = path.Substring(Math.Min(extDirIndex + 1, path.Length), dirLength);

        if (!Directory.Exists(topDirPath)) return null;
        var extDir = topDirPath + Platform.FolderSeparator + ciExtDirPath;
        if (!Directory.Exists(extDir))
        {
            var match = MatchInDirectory(topDirPath, ciExtDirPath);
            if (match is null) return null;
            extDir = topDirPath + Platform.FolderSeparator + match;
            if (!Directory.Exists(extDir)) return null;
        }
        handle = TryOpen(extDir + Platform.FolderSeparator + ciExtName);
        if (handle is not null) return handle;
        var leaf = MatchInDirectory(extDir, ciExtName);
        return leaf is null ? null : TryOpen(extDir + Platform.FolderSeparator + leaf);
    }

    private static int LastSeparator(string s, int length)
    {
        var q = -1;
        for (var i = 0; i < length; i++)
            if (Platform.IsFolderSeparator(s[i])) q = i;
        return q;
    }

    /// <summary>The unique entry matching <paramref name="name"/> case-insensitively, or null if none or several do.</summary>
    private static string? MatchInDirectory(string directory, string name)
    {
        string? last = null;
        var count = 0;
        try
        {
            foreach (var entry in new DirectoryInfo(directory).EnumerateFileSystemInfos())
                if (AsciiCaseEquals(entry.Name, name))
                {
                    count++;
                    last = entry.Name;
                }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
        return count == 1 ? last : null;
    }

    private static bool AsciiCaseEquals(string a, string b)
    {
        if (a.Length != b.Length) return false;
        for (var i = 0; i < a.Length; i++)
            if (Characters.ToLower(a[i]) != Characters.ToLower(b[i])) return false;
        return true;
    }

    private static FileStream? TryOpen(string path)
    {
        try
        {
            return File.Exists(path) ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read) : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }
}
