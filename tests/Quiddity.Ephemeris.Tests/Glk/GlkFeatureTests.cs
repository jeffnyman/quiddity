using System.Buffers.Binary;
using System.Text;
using Quiddity.Ephemeris.Dispatch;
using Quiddity.Ephemeris.Glk;
using static Quiddity.Ephemeris.Glk.GlkConst;
using static Quiddity.Ephemeris.Tests.Glk.GlkTesting;

namespace Quiddity.Ephemeris.Tests.Glk;

/// <summary>
/// The gestalt answers, style hints, the dispatch layer's registry, and the Blorb resources:
/// pictures, sounds and data.
/// </summary>
public class GlkFeatureTests
{
    [Fact]
    public void TheGestaltAnswersFollowWhatTheHostCanDo()
    {
        var (plain, _) = Library();
        var (capable, _) = Library(capable: true);

        Assert.Equal(0x00000705u, plain.Gestalt(gestalt_Version, 0));
        foreach (var sel in new[] { gestalt_Timer, gestalt_Graphics, gestalt_Sound, gestalt_Sound2, gestalt_DateTime })
            Assert.Equal(0u, plain.Gestalt(sel, 0));
        Assert.Equal(0u, plain.Gestalt(gestalt_MouseInput, wintype_TextGrid));
        Assert.Equal(0u, plain.Gestalt(gestalt_HyperlinkInput, wintype_TextBuffer));
        Assert.Equal(0u, plain.Gestalt(gestalt_CharInput, keycode_Left));
        Assert.Equal(1u, plain.Gestalt(gestalt_CharInput, keycode_Return));
        foreach (var sel in new[] { gestalt_Unicode, gestalt_UnicodeNorm, gestalt_Hyperlinks, gestalt_LineInputEcho, gestalt_LineTerminators, gestalt_ResourceStream })
            Assert.Equal(1u, plain.Gestalt(sel, 0));

        foreach (var sel in new[] { gestalt_Timer, gestalt_Graphics, gestalt_Sound, gestalt_Sound2, gestalt_SoundNotify })
            Assert.Equal(1u, capable.Gestalt(sel, 0));
        Assert.Equal(1u, capable.Gestalt(gestalt_DrawImage, wintype_Graphics));
        Assert.Equal(0u, capable.Gestalt(gestalt_DrawImage, wintype_TextGrid));
        Assert.Equal(1u, capable.Gestalt(gestalt_CharInput, keycode_Left));
        Assert.Equal(1u, capable.Gestalt(gestalt_LineTerminatorKey, keycode_Escape));

        // Printable characters print exactly, one glyph each; control characters cannot.
        var glyphs = new Ptr<uint>(new uint[1]);
        Assert.Equal(gestalt_CharOutput_ExactPrint, plain.GestaltExt(gestalt_CharOutput, 0x263A, glyphs, 1));
        Assert.Equal(1u, glyphs.Value);
        Assert.Equal(gestalt_CharOutput_CannotPrint, plain.GestaltExt(gestalt_CharOutput, 7, glyphs, 1));
        Assert.Equal(0u, glyphs.Value);
    }

    [Fact]
    public void StyleHintsInForceWhenAWindowOpensAreItsAlone()
    {
        var (glk, host) = Library();
        glk.StylehintSet(wintype_AllTypes, style_Header, stylehint_Weight, 1);
        glk.StylehintSet(wintype_TextBuffer, style_Header, stylehint_Weight, 2);
        glk.StylehintSet(wintype_TextGrid, style_Header, stylehint_Size, 3);
        var story = glk.OpenMain();
        glk.StylehintClear(wintype_TextBuffer, style_Header, stylehint_Weight);
        var other = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 1, wintype_TextBuffer, 0)!;

        Assert.Equal([new GlkStyleHint(style_Header, stylehint_Weight, 2)], host.Window(Id(story)).StyleHints);
        Assert.Equal([new GlkStyleHint(style_Header, stylehint_Weight, 1)], host.Window(Id(other)).StyleHints);
    }

    [Fact]
    public void StylesAreMeasuredAndToldApartByTheHost()
    {
        var (glk, host) = Library();
        var story = glk.OpenMain();
        var result = new Ptr<uint>(new uint[1]);

        Assert.Equal(0u, glk.StyleMeasure(story, style_Normal, stylehint_Weight, result));
        Assert.Equal(0u, glk.StyleDistinguish(story, style_Normal, style_Emphasized));

        host.Appearances = style => new GlkAppearance(0, 0, stylehint_just_LeftFlush, 12, style == style_Emphasized ? 1 : 0, false, true, 0, 0xFFFFFF, false);
        Assert.Equal(1u, glk.StyleMeasure(story, style_Emphasized, stylehint_Weight, result));
        Assert.Equal(1u, result.Value);
        Assert.Equal(1u, glk.StyleDistinguish(story, style_Normal, style_Emphasized));
        Assert.Equal(0u, glk.StyleDistinguish(story, style_Normal, style_Header));
    }

    [Fact]
    public void ObjectsAreRegisteredWithTheDispatchLayerAsTheyComeAndGo()
    {
        var (glk, _) = Library(capable: true);
        var log = new List<string>();
        glk.GliRegisterObj = (obj, objclass) =>
        {
            log.Add("register " + objclass);
            return new DispatchRock { Num = (uint)log.Count };
        };
        glk.GliUnregisterObj = (obj, objclass, rock) => log.Add("unregister " + objclass + " " + rock.Num);

        var story = glk.OpenMain();
        var status = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 1, wintype_TextGrid, 0);
        var fref = glk.FilerefCreateTemp(fileusage_Data, 0);
        var channel = glk.SchannelCreate(0);
        glk.WindowClose(status, null);
        glk.FilerefDestroy(fref);
        glk.SchannelDestroy(channel);

        // A window's stream is registered before it, and the new pair after the new window.
        Assert.Equal(
            [
                "register 1", "register 0",
                "register 1", "register 0", "register 1", "register 0",
                "register 2", "register 3",
                "unregister 0 4", "unregister 1 3", "unregister 0 6", "unregister 1 5",
                "unregister 2 7", "unregister 3 8",
            ],
            log);
    }

    [Fact]
    public void PicturesComeFromTheBlorbFileAndAreDrawnByTheHost()
    {
        var (glk, host) = Library(capable: true);
        LoadBlorb(glk);
        var story = glk.OpenMain();
        var canvas = glk.WindowOpen(story, winmethod_Above | winmethod_Fixed, 4, wintype_Graphics, 0)!;
        var width = new Ptr<uint>(new uint[1]);
        var height = new Ptr<uint>(new uint[1]);

        Assert.Equal(1u, glk.ImageGetInfo(1, width, height));
        Assert.Equal((20u, 10u), (width.Value, height.Value));
        Assert.Equal(0u, glk.ImageGetInfo(9, width, height));

        Assert.Equal(1u, glk.ImageDraw(canvas, 1, 5, 6));
        Assert.Equal(1u, glk.ImageDrawScaled(canvas, 1, 0, 0, 40, 20));
        Assert.Equal(1u, glk.ImageDraw(story, 1, (int)imagealign_MarginLeft, 0));
        Assert.Equal(0u, glk.ImageDraw(canvas, 9, 0, 0));
        glk.WindowSetBackgroundColor(canvas, 0xFF123456);
        glk.WindowFillRect(canvas, 0x00FF00, 1, 2, 3, 4);
        glk.WindowEraseRect(canvas, 0, 0, 5, 5);
        glk.WindowFlowBreak(story);
        glk.WindowFlowBreak(canvas);

        Assert.Equal(
            [
                "image 1 (PNG 20x10) in 2 at 5,6 size 20x10",
                "image 1 (PNG 20x10) in 2 at 0,0 size 40x20",
                "inline image 1 in 1 align 4 size 20x10 link 0",
                "background 2 123456",
                "fill 2 00FF00 1,2 3x4",
                "erase 2 0,0 5x5",
                "flow break 1",
            ],
            host.Log.Where(l => !l.StartsWith("open", StringComparison.Ordinal) && !l.StartsWith("arranged", StringComparison.Ordinal)));

        // A host that cannot draw knows of no pictures.
        var (plain, _) = Library();
        LoadBlorb(plain);
        Assert.Equal(0u, plain.ImageGetInfo(1, width, height));
    }

    [Fact]
    public void SoundsArePlayedByTheHostAndTheirEndsBecomeEvents()
    {
        var (glk, host) = Library(capable: true);
        LoadBlorb(glk);
        var channel = glk.SchannelCreateExt(5, 0x8000)!;

        Assert.Equal(1u, glk.SchannelPlayExt(channel, 2, 3, 77));
        Assert.Equal(0u, glk.SchannelPlay(channel, 9));
        Assert.Equal(1u, glk.SchannelPlayExt(channel, 2, 1, 78));
        Assert.Equal(1u, glk.SchannelPlayExt(channel, 2, 1, 0));
        Assert.Equal(1u, glk.SchannelPlayExt(channel, 2, 1, 78));
        glk.SchannelPause(channel);
        glk.SchannelUnpause(channel);
        glk.SchannelSetVolumeExt(channel, 0x4000, 0, 5);
        glk.SchannelSetVolumeExt(channel, 0x2000, 1000, 6);

        // A finished volume change made at once is ready first; then the host's reports.
        host.Events.Enqueue(GlkHostEvent.SoundEnded(1));
        host.Events.Enqueue(GlkHostEvent.VolumeChanged(1));
        var first = glk.Select();
        var second = glk.Select();
        var third = glk.Select();

        Assert.Equal((evtype_VolumeNotify, 0u, 5u), (first.Type, first.Val1, first.Val2));
        Assert.Equal((evtype_SoundNotify, 2u, 78u), (second.Type, second.Val1, second.Val2));
        Assert.Equal((evtype_VolumeNotify, 0u, 6u), (third.Type, third.Val1, third.Val2));
        Assert.Equal(
            [
                "channel 1 volume 8000",
                "play 2 (OGGV) on 1 repeats 3",
                "stop 1",
                "play 2 (OGGV) on 1 repeats 1",
                "stop 1",
                "play 2 (OGGV) on 1 repeats 1",
                "stop 1",
                "play 2 (OGGV) on 1 repeats 1",
                "pause 1 True",
                "pause 1 False",
                "volume 1 4000 over 0",
                "volume 1 2000 over 1000",
            ],
            host.Log);

        // The host is told which sounds, and which changes of volume over a time, the story
        // wants to hear the end of
        Assert.Equal(
            ["play 2 True", "play 2 True", "play 2 False", "play 2 True", "volume 4000 False", "volume 2000 True"],
            host.Notified);

        // Without sound, there are no channels.
        var (plain, _) = Library();
        Assert.Null(plain.SchannelCreate(0));
    }

    [Fact]
    public void DataResourcesAreReadFromTheBlorbFileOrGivenOutright()
    {
        var (glk, _) = Library();
        LoadBlorb(glk);
        glk.AddDataResource(4, [0, 0, 0, 0x41], binary: true);

        var text = glk.StreamOpenResource(3, 0);
        var line = new Ptr<byte>(new byte[20]);
        Assert.Equal(6u, glk.GetLineStream(text, line, 20));
        Assert.Equal("hello\n", Encoding.Latin1.GetString(line.AsSpan(6)));

        var unicode = glk.StreamOpenResourceUni(3, 0);
        Assert.Equal('h', glk.GetCharStreamUni(unicode));

        var binary = glk.StreamOpenResourceUni(4, 0);
        Assert.Equal('A', glk.GetCharStreamUni(binary));
        Assert.Equal(-1, glk.GetCharStreamUni(binary));

        // A picture is not a data resource.
        Assert.Null(glk.StreamOpenResource(1, 0));
        Assert.Null(glk.StreamOpenResource(8, 0));
    }

    [Fact]
    public void UnicodeCaseAndNormalizationWork()
    {
        var (glk, _) = Library();
        var buffer = new Ptr<uint>(['s', 't', 'r', 0xDF, 'e', 0, 0]);

        Assert.Equal(6u, glk.BufferToUpperCaseUni(buffer, 7, 5));
        Assert.Equal(new uint[] { 'S', 'T', 'R', 'S', 'S', 'E' }, buffer.AsSpan(6).ToArray());

        var decomposed = new Ptr<uint>([0xE9, 0]);
        Assert.Equal(2u, glk.BufferCanonDecomposeUni(decomposed, 2, 1));
        Assert.Equal(new uint[] { 'e', 0x301 }, decomposed.AsSpan(2).ToArray());
        Assert.Equal(1u, glk.BufferCanonNormalizeUni(decomposed, 2, 2));
        Assert.Equal(0xE9u, decomposed[0]);
        Assert.Equal((byte)0xE9, glk.CharToLower(0xC9));
        Assert.Equal((byte)0xD7, glk.CharToLower(0xD7));
    }

    /// <summary>
    /// Sets a Blorb resource map holding picture 1 (a PNG of 20 by 10), sound 2 (Ogg) and
    /// data 3 (the text "hello\n"), read through a memory stream.
    /// </summary>
    private static void LoadBlorb(GlkLibrary glk)
    {
        var png = new byte[33];
        new byte[] { 0x89, (byte)'P', (byte)'N', (byte)'G', 13, 10, 26, 10 }.CopyTo(png, 0);
        BinaryPrimitives.WriteUInt32BigEndian(png.AsSpan(8), 13);
        "IHDR"u8.CopyTo(png.AsSpan(12));
        BinaryPrimitives.WriteUInt32BigEndian(png.AsSpan(16), 20);
        BinaryPrimitives.WriteUInt32BigEndian(png.AsSpan(20), 10);

        var chunks = new (string Usage, uint Number, string Type, byte[] Data)[]
        {
            ("Pict", 1, "PNG ", png),
            ("Snd ", 2, "OGGV", "OggS"u8.ToArray()),
            ("Data", 3, "TEXT", "hello\n"u8.ToArray()),
        };

        var index = 12 + 8 + 4 + (12 * chunks.Length);
        var body = new MemoryStream();
        var entries = new MemoryStream();
        var at = index;
        foreach (var (usage, number, type, data) in chunks)
        {
            entries.Write(Encoding.ASCII.GetBytes(usage));
            entries.Write(BigEndian(number));
            entries.Write(BigEndian((uint)at));
            body.Write(Encoding.ASCII.GetBytes(type));
            body.Write(BigEndian((uint)data.Length));
            body.Write(data);
            at += 8 + data.Length;
            if (data.Length % 2 == 1)
            {
                body.WriteByte(0);
                at++;
            }
        }

        var file = new MemoryStream();
        file.Write("FORM"u8);
        file.Write(BigEndian((uint)(at - 8)));
        file.Write("IFRS"u8);
        file.Write("RIdx"u8);
        file.Write(BigEndian((uint)(4 + (12 * chunks.Length))));
        file.Write(BigEndian((uint)chunks.Length));
        file.Write(entries.ToArray());
        file.Write(body.ToArray());
        var bytes = file.ToArray();

        var str = glk.StreamOpenMemory(new Ptr<byte>(bytes), (uint)bytes.Length, filemode_Read, 0);
        Assert.Equal(GiBlorb.giblorb_err_None, glk.GiblorbSetResourceMap(str));
    }

    private static byte[] BigEndian(uint value)
    {
        var bytes = new byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(bytes, value);
        return bytes;
    }
}
