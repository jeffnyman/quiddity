// Derived from Rezrov: src/Rezrov.Glulx/Glk/DiskGlkFileSystem.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// The files of a program with a disk: a name without a directory is a file in the working
/// directory given, and a rooted name is the file it names.
/// </summary>
/// <remarks>
/// A file made by name is kept in a fixed place relevant to the program, which is the
/// working directory, usually the story's own. A name the player typed at a prompt, and the
/// story file the startup code opens, are relative to it too.
/// </remarks>
public sealed class DiskGlkFileSystem : IGlkFileSystem
{
    /// <param name="workingDirectory">Where files without a rooted path are.</param>
    public DiskGlkFileSystem(string workingDirectory)
    {
        ArgumentNullException.ThrowIfNull(workingDirectory);
        WorkingDirectory = workingDirectory;
    }

    /// <summary>Where files without a rooted path are.</summary>
    public string WorkingDirectory { get; }

    /// <inheritdoc/>
    public string TemporaryName() => Path.GetTempFileName();

    /// <inheritdoc/>
    public bool Exists(string name) => Resolve(name) is { } path && File.Exists(path);

    /// <inheritdoc/>
    public void Delete(string name)
    {
        if (Resolve(name) is not { } path)
            return;
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    /// <inheritdoc/>
    public Stream? Open(string name, uint fmode)
    {
        if (Resolve(name) is not { } path)
            return null;
        try
        {
            switch (fmode)
            {
                case GlkConst.filemode_Read:
                    return File.Exists(path) ? new FileStream(path, FileMode.Open, FileAccess.Read) : null;
                case GlkConst.filemode_Write:
                    return new FileStream(path, FileMode.Create, FileAccess.Write);
                case GlkConst.filemode_ReadWrite:
                    return new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                case GlkConst.filemode_WriteAppend:
                    {
                        var file = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                        file.Seek(0, SeekOrigin.End);
                        return file;
                    }
                default:
                    return null;
            }
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }

    private string? Resolve(string name)
    {
        if (name.Length == 0)
            return null;
        try
        {
            return Path.IsPathRooted(name) ? name : Path.Combine(WorkingDirectory, name);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
