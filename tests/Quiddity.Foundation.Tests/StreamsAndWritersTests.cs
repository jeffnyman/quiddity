using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>Behaviors of streams and formatted output that upstream's test cases do not reach.</summary>
public sealed class StreamsAndWritersTests
{
    private readonly FoundationModule f = new(Streams.NewInMemory(), Streams.NewInMemory());

    private string Format(string format, params object?[] args)
    {
        var s = Streams.NewInMemory();
        f.WriteTo(s, format, args);
        return s.ToString();
    }

    [Fact]
    public void BuiltInEscapes()
    {
        Assert.Equal("7 -3 ff x 50% 1.5", Format("%d %i %x %c %d%% %g", 7, -3, 255, 'x', 50, 1.5));
        Assert.Equal("[  42|0042|2a  ]", Format("[%4d|%04d|%-4x]", 42, 42, 42));
        Assert.Equal("1 0", Format("%d %d", true, false));
    }

    [Fact]
    public void RegisteredWriterReceivesItsModifiers()
    {
        string? seen = null;
        f.Writers.RegisterWriter('W', (stream, formatString, data) =>
        {
            seen = formatString;
            Streams.WriteWideString(stream, (string)data!);
        });
        Assert.Equal("<abc>", Format("<%+W>", "abc"));
        Assert.Equal("+W", seen);
    }

    [Fact]
    public void ClashingEscapesAreAnInternalError()
    {
        Assert.Throws<InternalErrorException>(() => f.Writers.RegisterWriter('d', (_, _, _) => { }));
        Assert.Throws<InternalErrorException>(() => f.Writers.RegisterWriter('S', (_, _, _) => { }));
        Assert.Throws<InternalErrorException>(() => Format("%z", 1));
    }

    [Fact]
    public void DollarEscapesNeedADebuggingStream()
    {
        f.Writers.RegisterLogger('Q', (stream, data) => Streams.WriteWideString(stream, "logged"));
        var plain = Streams.NewInMemory();
        f.WriteTo(plain, "a$Qb", 1);
        Assert.Equal("a$Qb", plain.ToString());

        var log = Streams.NewInMemory();
        Streams.EnableDebugging(log);
        f.WriteTo(log, "a$Qb", 1);
        Assert.Equal("aloggedb", log.ToString());
    }

    [Fact]
    public void NonAsciiFormatTextIsWrittenAsItsUtf8Bytes()
    {
        // Upstream's formats are narrow C strings: "é" arrives as the two bytes C3 A9.
        var s = Streams.NewInMemory();
        f.WriteTo(s, "é%w", "é");
        Assert.Equal([0xC3, 0xA9, 0xE9], Str.ToWideString(s));
        var t = Streams.NewInMemory();
        f.WriteTo(t, "%s", "é");
        Assert.Equal([0xC3, 0xA9], Str.ToWideString(t));
    }

    [Fact]
    public void XmlAndInform6Escapes()
    {
        var xml = Streams.NewInMemory();
        Streams.EnableXmlEscapes(xml);
        f.WriteTo(xml, "a<b>&c%c", (int)Characters.NewlineInString);
        Assert.Equal("a&lt;b&gt;&amp;c<br>", xml.ToString());

        var i6 = Streams.NewInMemory();
        Streams.EnableI6Escapes(i6);
        f.WriteTo(i6, "say \"hi\" %S", Str.Literal("\"x\""));
        Assert.Equal("say ~hi~ \"x\"", i6.ToString());
    }

    [Fact]
    public void IndentationIsInsertedAtTheStartOfEachLine()
    {
        var s = Streams.NewInMemory();
        f.WriteTo(s, "a\n");
        Streams.Indent(s);
        f.WriteTo(s, "b\n\nc\n");
        Streams.Outdent(s);
        f.WriteTo(s, "d");
        Assert.Equal("a\n    b\n\n    c\nd", s.ToString());
        Assert.Throws<InternalErrorException>(() => Streams.Outdent(s));
        Streams.Outdent(s, errorsHaveOccurred: true);
    }

    [Fact]
    public void CombiningAccentsAreComposed()
    {
        var s = Streams.NewInMemory();
        Streams.WriteWideString(s, "éx́");
        Assert.Equal("éx́", s.ToString());
    }

    [Fact]
    public void LiteralsAreSharedAndReadOnly()
    {
        Assert.Same(Str.Literal("bananas"), Str.Literal("bananas"));
        Assert.Throws<InternalErrorException>(() => Streams.PutC('x', Str.Literal("bananas")));
    }

    [Fact]
    public void FileStreamsEncode()
    {
        var utf8 = new MemoryStream();
        var s = Streams.OpenToFile(utf8, TextEncoding.Utf8);
        Streams.WriteWideString(s, "aé€\U0001F600");
        Streams.Close(s);
        Assert.Equal(Encoding.UTF8.GetBytes("aé€\U0001F600"), utf8.ToArray());

        var iso = new MemoryStream();
        var t = Streams.OpenToFile(iso, TextEncoding.IsoLatin1);
        Streams.WriteWideString(t, "aé€");
        Streams.Close(t);
        Assert.Equal([(byte)'a', 0xE9, (byte)'?'], iso.ToArray());
    }

    [Fact]
    public void NullStreamDiscardsOutputAndReadsAsEmpty()
    {
        f.WriteTo(null, "anything %d", 1);
        Streams.PutC('x', null);
        Assert.Equal(0, Str.Len(null));
        Assert.Equal(0u, Str.GetAt(null, 0));
        Assert.True(Str.Eq(null, Str.New()));
    }
}

public sealed class TextFilesTests
{
    private static List<string> Lines(string contents)
    {
        var lines = new List<string>();
        TextFiles.Read(Encoding.UTF8.GetBytes(contents), false, (line, tfp, list) => list.Add(line.ToString()), null, lines);
        return lines;
    }

    // As upstream, a file ending with a line terminator yields a final empty line.
    [Theory]
    [InlineData("a\nb\n", new[] { "a", "b", "" })]
    [InlineData("a\r\nb\r\n", new[] { "a", "b", "" })]
    [InlineData("a\nb", new[] { "a", "b" })]
    [InlineData("a\rb", new[] { "a", "b" })]
    [InlineData("a\n\rb", new[] { "a", "b" })]
    [InlineData("a\n\nb", new[] { "a", "", "b" })]
    [InlineData("a\r\n\r\nb", new[] { "a", "", "b" })]
    public void LineTerminators(string contents, string[] expected) => Assert.Equal(expected, Lines(contents));

    [Fact]
    public void MalformedUtf8BecomesQuestionMarks()
    {
        var lines = new List<string>();
        TextFiles.Read([(byte)'a', 0x80, (byte)'b', 0xC3], false, (line, tfp, list) => list.Add(line.ToString()), null, lines);
        Assert.Equal(["a?b?"], lines);
    }

    [Fact]
    public void OddCharactersAreSimplifiedOnRequest()
    {
        var lines = new List<string>();
        TextFiles.Read(Encoding.UTF8.GetBytes("“quoted” — dash"), true,
            (line, tfp, list) => list.Add(line.ToString()), null, lines);
        Assert.Equal(["\"quoted\" - dash"], lines);
    }

    [Fact]
    public void LineNumbersCountFromOne()
    {
        var numbers = new List<int>();
        TextFiles.Read(Encoding.UTF8.GetBytes("x\ny\nz"), false, (line, tfp, list) => list.Add(tfp.LineCount), null, numbers);
        Assert.Equal([1, 2, 3], numbers);
    }
}

public sealed class MemoryTests
{
    private sealed class Widget : Allocated
    {
        public string Name { get; set; } = "";
    }

    [Fact]
    public void ObjectsAreKeptInCreationOrder()
    {
        var memory = new Memory();
        var a = memory.Create<Widget>(); a.Name = "a";
        var b = memory.Create<Widget>(); b.Name = "b";
        var c = memory.Create<Widget>(); c.Name = "c";
        Assert.Equal([0, 1, 2], memory.LoopOver<Widget>().Select(w => w.AllocationId));

        memory.Destroy(b);
        Assert.Equal(["a", "c"], memory.LoopOver<Widget>().Select(w => w.Name));
        Assert.Equal(2, memory.NumberCreated<Widget>());

        var d = memory.CreateBefore(c); d.Name = "d";
        Assert.Equal(["a", "d", "c"], memory.LoopOver<Widget>().Select(w => w.Name));
        Assert.Equal(["c", "d", "a"], memory.LoopBackwardsOver<Widget>().Select(w => w.Name));
        Assert.Equal(3, d.AllocationId);
    }
}
