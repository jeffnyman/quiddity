using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>
/// Paths, filenames, error messages and help text, compared with the results of
/// the same calls made to upstream's foundation in the oracle build
/// (<c>Data/foundation-system-probe.c</c>, output in <c>Data/foundation-system-oracle.tsv</c>).
/// </summary>
public sealed class FoundationSystemTests
{
    private static readonly string[][] Rows = File.ReadAllLines(
            Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Foundation.Tests", "Data", "foundation-system-oracle.tsv"))
        .Select(line => line.Split('\t').Select(Unescape).ToArray())
        .ToArray();

    private static string Unescape(string field)
    {
        var sb = new StringBuilder(field.Length);
        for (var i = 0; i < field.Length; i++)
        {
            if (field[i] == '\\' && i + 1 < field.Length)
            {
                i++;
                sb.Append(field[i] switch { 't' => '\t', 'n' => '\n', _ => field[i] });
            }
            else
            {
                sb.Append(field[i]);
            }
        }
        return sb.ToString();
    }

    private static IEnumerable<string[]> Tagged(string tag) => Rows.Where(r => r[0] == tag);

    private static TextStream T(string s) => Str.NewFromWideString(s);

    private static string Written(Action<TextStream> write)
    {
        var s = Streams.NewInMemory();
        write(s);
        return s.ToString();
    }

    [Fact]
    public void PathnamesFromText()
    {
        Assert.NotEmpty(Tagged("P"));
        foreach (var r in Tagged("P"))
            Assert.Equal(r[2], Written(s => Pathnames.WriteTo(s, Pathnames.FromText(T(r[1])))));
    }

    [Fact]
    public void FilenamesFromText()
    {
        Assert.NotEmpty(Tagged("F"));
        foreach (var r in Tagged("F"))
        {
            var f = Filenames.FromText(T(r[1]));
            string[] actual =
            [
                Written(s => Filenames.WriteTo(s, f)),
                f.Leafname.ToString(),
                Written(s => Filenames.WriteExtension(s, f)),
                Written(s => Filenames.WriteUnextendedLeafname(s, f)),
                Written(s => Filenames.WriteFinalExtension(s, f)),
                Written(s => Filenames.WritePenultimateExtension(s, f)),
                ((int)Filenames.GuessFormat(f)).ToString(System.Globalization.CultureInfo.InvariantCulture),
                Written(s => Pathnames.WriteTo(s, Filenames.Up(f))),
                Written(s => Filenames.WriteTo(s, Filenames.SetExtension(f, T(".html")))),
            ];
            Assert.Equal(r[2..], actual);
        }
    }

    [Fact]
    public void FilenamesRelativeToPathnames()
    {
        Assert.NotEmpty(Tagged("R"));
        foreach (var r in Tagged("R"))
            Assert.Equal(r[3], Written(s => Filenames.ToTextRelative(s, Filenames.FromText(T(r[1])), Pathnames.FromText(T(r[2])))));
    }

    [Fact]
    public void RelativeUrls()
    {
        Assert.NotEmpty(Tagged("U"));
        foreach (var r in Tagged("U"))
            Assert.Equal(r.Length > 3 ? r[3] : "",
                Written(s => Pathnames.RelativeUrl(s, Pathnames.FromText(T(r[1])), Pathnames.FromText(T(r[2])))));
    }

    [Fact]
    public void ErrorMessages()
    {
        var f = new FoundationModule(Streams.NewInMemory(), Streams.NewInMemory(), new ToolIdentity("inform7", "inform7", "", "", ""));
        var messages = new List<string>();
        f.Errors.Handler = (message, fatal) =>
        {
            messages.Add(message.ToString());
            return false;
        };
        f.Errors.WithFile("cannot open", Filenames.FromText(T("/a/b.txt")));
        f.Errors.AtPosition("bad line", Filenames.FromText(T("x/y.txt")), 17);
        f.Errors.AtPosition("no file", null, 3);
        f.Errors.WithText("bad thing: %S", T("frog"));
        f.Errors.Nowhere("nowhere message");
        Assert.Equal(Tagged("E").Select(r => r[1]), messages);
        Assert.Equal(5, f.Errors.ProblemCount);
        Assert.Equal("", f.StdErr.ToString());
    }

    [Fact]
    public void HelpText()
    {
        const int InbuildInformClsg = 2;
        const int InformTestingClsg = 5;
        var f = new FoundationModule(Streams.NewInMemory(), Streams.NewInMemory(), new ToolIdentity("inform7", "inform7", "", "", ""));
        var cl = f.CommandLine;
        cl.DeclareHeading("probe: a tool for testing help output\n");
        cl.DeclareSwitch(1001, "alpha", 1, "switch alpha");
        cl.DeclareBooleanSwitch(1002, "beta", 1, "use beta", false);
        cl.DeclareBooleanSwitch(1003, "gamma-ray", 1, "use gamma rays", true);
        cl.DeclareNumericalSwitch(1004, "count", 1, "count to N");
        cl.DeclareTextualSwitch(1005, "name", 1, "set the name");
        cl.BeginGroup(InbuildInformClsg, T("Group two"));
        cl.DeclareSwitch(1006, "zeta", 2, "zeta takes X");
        cl.DeclareSwitch(1007, "Epsilon", 1, "mixed case");
        cl.EndGroup();
        cl.BeginGroup(InformTestingClsg, T("Group five"));
        cl.DeclareSwitch(1008, "omega", 1, "last group");
        cl.EndGroup();
        Assert.Equal(Tagged("H").Single()[1], Written(s => cl.WriteHelp(s, null)));
    }
}
