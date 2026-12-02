using System.Text;
using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>
/// JSON decoding, encoding, requirements and validation, compared with the results
/// of the same calls made to upstream's foundation in the oracle build
/// (<c>Data/json-probe.c</c>, output in <c>Data/json-oracle.tsv</c>). These cover
/// the error paths which upstream's <c>json</c> test case does not reach.
/// </summary>
public sealed class JsonTests
{
    private static readonly string[][] Rows = File.ReadAllLines(
            Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Foundation.Tests", "Data", "json-oracle.tsv"), Encoding.UTF8)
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

    private static string Cell(string[] row, int i) => i < row.Length ? row[i] : "";

    [Fact]
    public void DecodingAndEncodingValues()
    {
        Assert.True(Tagged("V").Count() > 50);
        foreach (var r in Tagged("V"))
        {
            var v = Json.Decode(Str.NewFromWideString(r[1]), null);
            var output = Streams.NewInMemory();
            if (v.JsonType == JsonType.Error)
            {
                Writers.WriteLiteral(output, "ERROR ");
                Streams.Copy(output, v.IfError);
            }
            else
            {
                Json.Encode(output, v);
            }
            Assert.True(Cell(r, 2) == output.ToString(), $"value <{r[1]}>: expected <{Cell(r, 2)}>, got <{output}>");
        }
    }

    [Fact]
    public void DecodingAndEncodingRequirements()
    {
        Assert.True(Tagged("R").Count() > 15);
        foreach (var r in Tagged("R"))
        {
            var req = Json.DecodeReq(Str.NewFromWideString(r[1]), null);
            var output = Streams.NewInMemory();
            var errors = false;
            foreach (var sing in req.Alternatives)
            {
                if (sing?.ThisType is { JsonType: JsonType.Error } type)
                {
                    Writers.WriteLiteral(output, "ERROR ");
                    Streams.Copy(output, type.IfError);
                    Writers.WriteLiteral(output, ";");
                    errors = true;
                }
            }
            if (!errors) Json.EncodeReq(output, req);
            Assert.True(Cell(r, 2) == output.ToString(), $"requirement <{r[1]}>: expected <{Cell(r, 2)}>, got <{output}>");
        }
    }

    [Fact]
    public void Validation()
    {
        Assert.True(Tagged("C").Count() > 10);
        foreach (var r in Tagged("C"))
        {
            var req = Json.DecodeReq(Str.NewFromWideString(r[1]), null);
            var value = Json.Decode(Str.NewFromWideString(r[2]), null);
            var errs = new List<TextStream>();
            var verdict = Json.Validate(value, req, errs) ? "VERIFIES" : "FAILS";
            var actual = verdict + string.Concat(errs.Select(e => ";" + e));
            Assert.True(Cell(r, 3) == actual, $"<{r[2]}> against <{r[1]}>: expected <{Cell(r, 3)}>, got <{actual}>");
        }
    }
}
