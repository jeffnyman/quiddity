// Derived from Rezrov: src/Rezrov.Glulx/Glk/GlkFileReference.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.Dispatch;
using static Quiddity.Ephemeris.Glk.GlkConst;

namespace Quiddity.Ephemeris.Glk;

/// <summary>
/// A file reference: the name of a file a stream can be opened on, with its usage and
/// whether it is text or binary.
/// </summary>
/// <remarks>
/// A reference need not be to a file that exists; it is the name that is kept, and the file
/// is made when a stream is opened on it for writing. The name is what the library's
/// <see cref="IGlkFileSystem"/> knows the file by.
/// </remarks>
internal sealed class LibraryFileRef(uint rock, uint usage, string name) : GlkFileRef
{
    public uint Rock { get; } = rock;

    /// <summary>The <c>fileusage_</c> value the reference was made with.</summary>
    public uint Usage { get; } = usage;

    /// <summary>The name the file system knows the file by.</summary>
    public string Name { get; } = name;

    /// <summary>Whether the file is text.</summary>
    public bool IsText => (Usage & fileusage_TextMode) != 0;
}

/// <summary>File references, and streams on their files.</summary>
public sealed partial class GlkLibrary
{
    // The characters Glk recommends deleting from a file name, plus whatever the platform adds.
    private static readonly char[] Illegal = [.. "/\\<>:\"|?*", .. Path.GetInvalidFileNameChars()];

    /// <summary>
    /// The suffix Glk recommends for a usage: .glksave for a saved game, .txt for a
    /// transcript or a record of commands, and .glkdata for anything else.
    /// </summary>
    internal static string Suffix(uint usage) => (usage & fileusage_TypeMask) switch
    {
        fileusage_SavedGame => ".glksave",
        fileusage_Transcript or fileusage_InputRecord => ".txt",
        _ => ".glkdata",
    };

    /// <summary>
    /// The file name Glk recommends for a name the story gave: illegal characters deleted,
    /// the name cut at its first period, "null" if nothing is left, and the usage's suffix
    /// appended.
    /// </summary>
    internal static string SafeName(string name, uint usage)
    {
        var period = name.IndexOf('.', StringComparison.Ordinal);
        var stem = period < 0 ? name : name[..period];
        var kept = new string([.. stem.Where(c => Array.IndexOf(Illegal, c) < 0)]);
        return (kept.Length == 0 ? "null" : kept) + Suffix(usage);
    }

    /// <summary>A name the player chose, with the usage's suffix added if it has no extension of its own.</summary>
    internal static string WithSuffix(string chosen, uint usage)
    {
        var lastSeparator = chosen.LastIndexOfAny(['/', '\\']);
        var file = lastSeparator < 0 ? chosen : chosen[(lastSeparator + 1)..];
        return file.Contains('.', StringComparison.Ordinal) ? chosen : chosen + Suffix(usage);
    }

    private LibraryFileRef? LiveFileRef(GlkFileRef? fref, string function)
    {
        if (fref is LibraryFileRef fileref && filerefs.Contains(fileref))
            return fileref;
        Warn(function + ": invalid ref");
        return null;
    }

    private LibraryFileRef NewFileRef(uint usage, string name, uint rock)
    {
        var fref = new LibraryFileRef(rock, usage, name);
        filerefs.Add(fref);
        Register(fref, GiDispatch.gidisp_Class_Fileref);
        return fref;
    }

    public override GlkFileRef? FilerefCreateTemp(uint usage, uint rock) => NewFileRef(usage, Files.TemporaryName(), rock);

    public override GlkFileRef? FilerefCreateByName(uint usage, Ptr<byte> name, uint rock) =>
        NewFileRef(usage, SafeName(name.IsNull ? "" : Latin1String(name), usage), rock);

    /// <summary>
    /// A reference to a file the player chose through the host, or null if the player
    /// declined or, for reading, chose a file that does not exist.
    /// </summary>
    public override GlkFileRef? FilerefCreateByPrompt(uint usage, uint fmode, uint rock)
    {
        if (fmode is not (filemode_Read or filemode_Write or filemode_ReadWrite or filemode_WriteAppend))
        {
            Warn("fileref_create_by_prompt: bad file mode " + fmode + ".");
            return null;
        }

        var chosen = Host.PromptForFile(usage, fmode)?.Trim();
        if (string.IsNullOrEmpty(chosen))
            return null;

        var name = WithSuffix(chosen, usage);
        if (fmode == filemode_Read && !Files.Exists(name))
            return null;
        return NewFileRef(usage, name, rock);
    }

    /// <summary>
    /// A reference to the same file with another usage: the name is kept, suffix and all.
    /// </summary>
    public override GlkFileRef? FilerefCreateFromFileref(uint usage, GlkFileRef? fref, uint rock) =>
        LiveFileRef(fref, "fileref_create_from_fileref") is { } old ? NewFileRef(usage, old.Name, rock) : null;

    public override void FilerefDestroy(GlkFileRef? fref)
    {
        if (LiveFileRef(fref, "fileref_destroy") is not { } fileref)
            return;
        Unregister(fileref, GiDispatch.gidisp_Class_Fileref);
        filerefs.Remove(fileref);
    }

    public override GlkFileRef? FilerefIterate(GlkFileRef? fref, Ptr<uint> rockptr) =>
        Iterate(filerefs, fref as LibraryFileRef, rockptr, f => f.Rock, "fileref_iterate");

    public override uint FilerefGetRock(GlkFileRef? fref) => LiveFileRef(fref, "fileref_get_rock")?.Rock ?? 0;

    public override void FilerefDeleteFile(GlkFileRef? fref)
    {
        if (LiveFileRef(fref, "fileref_delete_file") is { } fileref)
            Files.Delete(fileref.Name);
    }

    public override uint FilerefDoesFileExist(GlkFileRef? fref) =>
        LiveFileRef(fref, "fileref_does_file_exist") is { } fileref && Files.Exists(fileref.Name) ? 1u : 0u;

    public override GlkStream? StreamOpenFile(GlkFileRef? fileref, uint fmode, uint rock) =>
        OpenFile(fileref, false, fmode, rock, "stream_open_file");

    public override GlkStream? StreamOpenFileUni(GlkFileRef? fileref, uint fmode, uint rock) =>
        OpenFile(fileref, true, fmode, rock, "stream_open_file_uni");

    /// <summary>
    /// A stream on a reference's file, or null for a bad mode or a file that cannot be opened
    /// so: for reading, one that does not exist.
    /// </summary>
    private FileRefStream? OpenFile(GlkFileRef? fref, bool uni, uint fmode, uint rock, string function)
    {
        if (LiveFileRef(fref, function) is not { } fileref)
            return null;
        if (fmode is not (filemode_Read or filemode_Write or filemode_ReadWrite or filemode_WriteAppend))
        {
            Warn(function + ": illegal filemode");
            return null;
        }

        if (Files.Open(fileref.Name, fmode) is not { } file)
        {
            if (fmode != filemode_Read)
                Warn(function + ": unable to open file (" + fileref.Name + ")");
            return null;
        }

        var str = new FileRefStream(file, fileref.Name, uni, fileref.IsText, fmode, rock);
        AddStream(str);
        return str;
    }
}
