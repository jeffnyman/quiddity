// Ported from inweb, foundation module: Chapter 1/POSIX Platforms.w and Chapter 1/Windows Platform.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// The host operating system, as upstream's <c>Platform::</c> functions see it.
/// File operations use .NET's file system APIs on every platform, where upstream
/// shells out to <c>cp</c>, <c>rm</c> and <c>rsync</c> on POSIX systems.
/// </summary>
/// <remarks>
/// Quiddity writes paths with <c>/</c> on every platform, as the reference (Linux)
/// build does, so that its output does not depend on the host. On Windows it also
/// accepts <c>\</c> as a folder separator when reading paths, as upstream's Windows
/// build does.
/// </remarks>
public static class Platform
{
    /// <summary>The character written between folder names (upstream's <c>FOLDER_SEPARATOR</c>).</summary>
    public const char FolderSeparator = '/';

    /// <summary>
    /// The host's name in upstream's terms: <c>linux</c>, <c>macos</c>, <c>windows</c>
    /// or <c>unix</c> (upstream's <c>PLATFORM_STRING</c>). This is only the default for
    /// <see cref="FoundationModule.PlatformName"/>, which can be overridden.
    /// </summary>
    public static string HostName { get; } =
        OperatingSystem.IsWindows() ? "windows" :
        OperatingSystem.IsMacOS() ? "macos" :
        OperatingSystem.IsLinux() ? "linux" : "unix";

    /// <summary>Where the Inform folder lives relative to the home folder (upstream's <c>INFORM_FOLDER_RELATIVE_TO_HOME</c>).</summary>
    public static string InformFolderRelativeToHome { get; } = OperatingSystem.IsMacOS() ? "Library" : "";

    private static readonly bool BackslashIsSeparator = OperatingSystem.IsWindows();

    public static bool IsFolderSeparator(uint c) => c == '/' || (BackslashIsSeparator && c == '\\');

    /// <summary>
    /// An environment variable, or null. As upstream's Windows build, on Windows an unset
    /// <c>HOME</c> means the Documents folder, and an unset <c>PWD</c> the current directory.
    /// </summary>
    public static string? GetEnv(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        if (value is null && OperatingSystem.IsWindows())
        {
            if (name == "PWD") value = Environment.CurrentDirectory;
            else if (name == "HOME") value = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (string.IsNullOrEmpty(value)) value = null;
        }
        return value;
    }

    /// <summary>The full path of the running executable, or null if it cannot be found.</summary>
    public static string? WhereAmI() => Environment.ProcessPath;

    /// <summary>
    /// Creates one directory (not its parents), succeeding if anything already exists
    /// at that path, as POSIX <c>mkdir</c> with <c>EEXIST</c> does.
    /// </summary>
    public static bool Mkdir(string path)
    {
        try
        {
            if (File.Exists(path) || Directory.Exists(path)) return true;
            var parent = Path.GetDirectoryName(Path.GetFullPath(path));
            if (parent is not null && !Directory.Exists(parent)) return false;
            Directory.CreateDirectory(path);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return false;
        }
    }

    /// <summary>
    /// The entries of a directory, in the order the host lists them, with directory
    /// names suffixed by <c>/</c> (upstream's <c>Platform::readdir</c>); or null if the
    /// directory cannot be opened.
    /// </summary>
    public static List<string>? ReadDirectory(string path)
    {
        try
        {
            var entries = new List<string>();
            foreach (var entry in new DirectoryInfo(path).EnumerateFileSystemInfos())
                entries.Add(entry is DirectoryInfo ? entry.Name + "/" : entry.Name);
            return entries;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    public static bool DirectoryExists(string path) => Directory.Exists(path);

    public static bool RenameFile(string from, string to) => Attempt(() => File.Move(from, to));

    public static bool RenameDirectory(string from, string to) => Attempt(() => Directory.Move(from, to));

    /// <summary>Deletes a file, as <c>rm -f</c> does: a missing file is not an error. Returns 0 on success.</summary>
    public static int DeleteFile(string path) => Attempt(() => File.Delete(path)) ? 0 : 1;

    /// <summary>Copies a file, overwriting any existing copy.</summary>
    public static void CopyFile(string from, string to) => Attempt(() => File.Copy(from, to, overwrite: true));

    /// <summary>A file's modification time in seconds since 1970, or 0 (the "never" time) if it cannot be read.</summary>
    public static long Timestamp(string path) =>
        File.Exists(path) ? new DateTimeOffset(File.GetLastWriteTimeUtc(path)).ToUnixTimeSeconds() : NeverTime;

    /// <summary>A time earlier than any file's timestamp.</summary>
    public const long NeverTime = 0;

    /// <summary>A file's size in bytes, or 0 if it cannot be read.</summary>
    public static long Size(string path) => File.Exists(path) ? new FileInfo(path).Length : 0;

    /// <summary>
    /// Makes <paramref name="dest"/> an exact copy of <paramref name="source"/>, deleting
    /// anything else in it (upstream's <c>rsync -a --delete</c>). Returns 0 on success.
    /// </summary>
    public static int Rsync(string source, string dest) => Attempt(() => Mirror(new DirectoryInfo(source), dest)) ? 0 : 1;

    private static void Mirror(DirectoryInfo source, string dest)
    {
        Directory.CreateDirectory(dest);
        var wanted = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in source.EnumerateFileSystemInfos())
        {
            wanted.Add(entry.Name);
            var target = Path.Combine(dest, entry.Name);
            if (entry is DirectoryInfo sub)
            {
                if (File.Exists(target)) File.Delete(target);
                Mirror(sub, target);
            }
            else
            {
                if (Directory.Exists(target)) Directory.Delete(target, recursive: true);
                var file = (FileInfo)entry;
                var existing = new FileInfo(target);
                if (!existing.Exists || existing.Length != file.Length || existing.LastWriteTimeUtc != file.LastWriteTimeUtc)
                {
                    file.CopyTo(target, overwrite: true);
                    File.SetLastWriteTimeUtc(target, file.LastWriteTimeUtc);
                }
            }
        }
        foreach (var entry in new DirectoryInfo(dest).EnumerateFileSystemInfos())
        {
            if (wanted.Contains(entry.Name)) continue;
            if (entry is DirectoryInfo d) d.Delete(recursive: true);
            else entry.Delete();
        }
    }

    public static void Sleep(int seconds) => Thread.Sleep(TimeSpan.FromSeconds(seconds));

    private static bool Attempt(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return false;
        }
    }
}
