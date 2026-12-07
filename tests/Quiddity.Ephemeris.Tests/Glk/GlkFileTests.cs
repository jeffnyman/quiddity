// Derived from Rezrov: tests/Rezrov.Tests/GlkFileTests.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

using Quiddity.Ephemeris.Glk;
using static Quiddity.Ephemeris.Glk.GlkConst;
using static Quiddity.Ephemeris.Tests.Glk.GlkTesting;

namespace Quiddity.Ephemeris.Tests.Glk;

/// <summary>File references, and streams on files in their four encodings.</summary>
public class GlkFileTests
{
    [Theory]
    [InlineData("save", fileusage_SavedGame, "save.glksave")]
    [InlineData("notes.txt", fileusage_Data, "notes.glkdata")]
    [InlineData("a/b\\c<d>e:f\"g|h?i*j", fileusage_Transcript, "abcdefghij.txt")]
    [InlineData("...", fileusage_InputRecord, "null.txt")]
    public void ANamedFileGetsTheRecommendedName(string given, uint usage, string expected)
    {
        var files = new MemoryGlkFileSystem();
        var (glk, _) = Library(files: files);
        var fref = glk.FilerefCreateByName(usage, C(given), 0);

        glk.StreamClose(glk.StreamOpenFile(fref, filemode_Write, 0), null);

        Assert.True(files.Exists(expected));
        Assert.Equal(1u, glk.FilerefDoesFileExist(fref));
    }

    [Fact]
    public void ABinaryByteFileReadsBackWhatWasWritten()
    {
        var files = new MemoryGlkFileSystem();
        var (glk, _) = Library(files: files);
        var fref = glk.FilerefCreateByName(fileusage_Data | fileusage_BinaryMode, C("data"), 3);

        var str = glk.StreamOpenFile(fref, filemode_Write, 0);
        glk.PutBufferStream(str, new Ptr<byte>([1, 2, 0xFF]), 3);
        glk.PutCharStreamUni(str, 0x263A);
        glk.StreamClose(str, null);
        Assert.Equal(new byte[] { 1, 2, 0xFF, (byte)'?' }, files.Files["data.glkdata"]);

        str = glk.StreamOpenFile(fref, filemode_Read, 0);
        var buffer = new Ptr<byte>(new byte[8]);
        Assert.Equal(4u, glk.GetBufferStream(str, buffer, 8));
        Assert.Equal(-1, glk.GetCharStream(str));
        var result = new StreamResult();
        glk.StreamClose(str, result);
        Assert.Equal(4u, result.ReadCount);
    }

    [Fact]
    public void AUnicodeFileIsUtf8InTextModeAndBigEndianWordsInBinary()
    {
        var files = new MemoryGlkFileSystem();
        var (glk, _) = Library(files: files);
        var text = glk.FilerefCreateByName(fileusage_Data | fileusage_TextMode, C("text"), 0);
        var binary = glk.FilerefCreateFromFileref(fileusage_Data | fileusage_BinaryMode, text, 0);

        var str = glk.StreamOpenFileUni(text, filemode_Write, 0);
        glk.PutStringStreamUni(str, U("é☺"));
        glk.StreamClose(str, null);
        Assert.Equal("é☺"u8.ToArray(), files.Files["text.glkdata"]);

        str = glk.StreamOpenFileUni(binary, filemode_Write, 0);
        glk.PutCharStreamUni(str, 0x263A);
        Assert.Equal(1u, glk.StreamGetPosition(str));
        glk.StreamClose(str, null);
        Assert.Equal(new byte[] { 0, 0, 0x26, 0x3A }, files.Files["text.glkdata"]);

        str = glk.StreamOpenFileUni(binary, filemode_Read, 0);
        Assert.Equal(0x263A, glk.GetCharStreamUni(str));
    }

    [Fact]
    public void AppendingAddsToTheEndAndReadingAMissingFileFails()
    {
        var files = new MemoryGlkFileSystem();
        files.Put("log.txt", "one\n"u8.ToArray());
        var (glk, _) = Library(files: files);
        var fref = glk.FilerefCreateByName(fileusage_Transcript | fileusage_TextMode, C("log"), 0);

        var str = glk.StreamOpenFile(fref, filemode_WriteAppend, 0);
        glk.PutStringStream(str, C("two\n"));
        glk.StreamClose(str, null);

        Assert.Equal("one\ntwo\n"u8.ToArray(), files.Files["log.txt"]);
        glk.FilerefDeleteFile(fref);
        Assert.Equal(0u, glk.FilerefDoesFileExist(fref));
        Assert.Null(glk.StreamOpenFile(fref, filemode_Read, 0));
    }

    [Fact]
    public void APromptIsAnsweredByTheHostWithASuffixAdded()
    {
        var files = new MemoryGlkFileSystem();
        files.Put("game.glksave", [1]);
        var (glk, host) = Library(files: files);
        host.Files.Enqueue("game");
        host.Files.Enqueue("missing");
        host.Files.Enqueue(null);
        host.Files.Enqueue("notes.dat");

        var save = glk.FilerefCreateByPrompt(fileusage_SavedGame, filemode_Read, 0);
        var missing = glk.FilerefCreateByPrompt(fileusage_SavedGame, filemode_Read, 0);
        var declined = glk.FilerefCreateByPrompt(fileusage_SavedGame, filemode_Write, 0);
        var data = glk.FilerefCreateByPrompt(fileusage_Data, filemode_Write, 0);

        Assert.NotNull(save);
        Assert.Null(missing);
        Assert.Null(declined);
        glk.StreamClose(glk.StreamOpenFile(data, filemode_Write, 0), null);
        Assert.True(files.Exists("notes.dat"));
        Assert.Equal("prompt usage 1 mode 2", host.Log[0]);
    }

    [Fact]
    public void FileReferencesIterateWithTheirRocksAndCanBeDestroyed()
    {
        var (glk, host) = Library();
        var a = glk.FilerefCreateTemp(fileusage_Data, 1);
        var b = glk.FilerefCreateByName(fileusage_Data, C("b"), 2);
        var rock = new Ptr<uint>(new uint[1]);

        Assert.Same(a, glk.FilerefIterate(null, rock));
        Assert.Equal(1u, rock.Value);
        Assert.Same(b, glk.FilerefIterate(a, rock));
        Assert.Equal(2u, glk.FilerefGetRock(b));

        glk.FilerefDestroy(a);
        Assert.Same(b, glk.FilerefIterate(null, rock));
        glk.FilerefDestroy(a);
        Assert.Single(host.Warnings);
    }

    [Fact]
    public void TheDiskFileSystemKeepsFilesInItsWorkingDirectory()
    {
        var directory = Directory.CreateTempSubdirectory("glk-files-").FullName;
        try
        {
            var host = new RecordingHost();
            var glk = new GlkLibrary(host, new DiskGlkFileSystem(directory));
            var fref = glk.FilerefCreateByName(fileusage_Data | fileusage_TextMode, C("disk"), 0);

            var str = glk.StreamOpenFile(fref, filemode_Write, 0);
            glk.PutStringStream(str, C("on disk"));
            glk.StreamClose(str, null);

            Assert.Equal("on disk", File.ReadAllText(Path.Combine(directory, "disk.glkdata")));
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }
}
