// Derived from Rezrov: src/Rezrov.Glulx/Glk/IGlkFileSystem.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// Where <see cref="GlkLibrary"/>'s files are: names for temporary files, and files by name.
/// </summary>
/// <remarks>
/// A file reference holds the platform's idea of where a file is, which is exactly what the
/// library should not know about, so the library keeps to names and the file system keeps
/// the files. A name is either one the library built from what the story asked for (a bare
/// file name with a suffix), one the host gave back from a prompt, or one this gave for a
/// temporary file; the program's startup code may also open a file by the name it was given.
/// </remarks>
public interface IGlkFileSystem
{
    /// <summary>A name for a new temporary file.</summary>
    string TemporaryName();

    /// <summary>Whether the file exists.</summary>
    bool Exists(string name);

    /// <summary>Deletes the file, if it exists.</summary>
    void Delete(string name);

    /// <summary>
    /// Opens the file in a mode (a <c>filemode_</c> value): for reading, which needs the file
    /// to exist; for writing, which empties or makes it; for both, which makes it if it is
    /// missing and begins at the start; or for appending, which makes it if it is missing and
    /// begins at the end. Null when the file cannot be opened so.
    /// </summary>
    Stream? Open(string name, uint fmode);
}

/// <summary>
/// A file system kept in memory: files are byte arrays by name. A story can save and restore
/// within a run without touching the disk, and a test can read what a file holds.
/// </summary>
public sealed class MemoryGlkFileSystem : IGlkFileSystem
{
    private readonly Dictionary<string, byte[]> files = new(StringComparer.Ordinal);
    private int temporaries;

    /// <summary>The files, by name, as they were when last flushed or closed.</summary>
    public IReadOnlyDictionary<string, byte[]> Files => files;

    /// <summary>Puts a file in place, replacing any of the name.</summary>
    public void Put(string name, byte[] contents)
    {
        ArgumentNullException.ThrowIfNull(contents);
        files[name] = contents;
    }

    /// <inheritdoc/>
    public string TemporaryName() => "temporary" + ++temporaries;

    /// <inheritdoc/>
    public bool Exists(string name) => files.ContainsKey(name);

    /// <inheritdoc/>
    public void Delete(string name) => files.Remove(name);

    /// <inheritdoc/>
    public Stream? Open(string name, uint fmode)
    {
        var exists = files.TryGetValue(name, out var contents);
        if (fmode == GlkConst.filemode_Read && !exists)
            return null;
        if (fmode is not (GlkConst.filemode_Read or GlkConst.filemode_Write or GlkConst.filemode_ReadWrite or GlkConst.filemode_WriteAppend))
            return null;

        var file = new FileImage(this, name);
        if (fmode != GlkConst.filemode_Write && exists)
        {
            file.Write(contents);
            file.Position = fmode == GlkConst.filemode_WriteAppend ? file.Length : 0;
        }

        // Opening for anything but reading makes the file, as it does on a disk.
        if (fmode != GlkConst.filemode_Read)
            file.Flush();
        return file;
    }

    // A memory stream that puts its contents back under its name whenever it is flushed or
    // closed.
    private sealed class FileImage(MemoryGlkFileSystem owner, string name) : MemoryStream
    {
        public override void Flush()
        {
            base.Flush();
            owner.files[name] = ToArray();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && CanWrite)
                owner.files[name] = ToArray();
            base.Dispose(disposing);
        }
    }
}
