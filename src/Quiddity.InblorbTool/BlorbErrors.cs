// Ported from Inform 7, inblorb: Chapter 1/Blorb Errors.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>
/// Error messages, which are written to standard error and also spooled into HTML for
/// the status page (upstream's <c>BlorbErrors::</c>).
/// </summary>
public sealed partial class InblorbTool
{
    private TextFilePosition? errorPosition;

    private void SetErrorPosition(TextFilePosition? tfp) => errorPosition = tfp;

    private void DescribeFilePosition(TextStream OUT)
    {
        if (errorPosition is not null)
            f.WriteTo(OUT, "%S, line %d: ",
                Filenames.GetLeafname(errorPosition.TextFileFilename), errorPosition.LineCount);
    }

    /// <summary>A fatal error: the report is made, and the run ends with exit code 1.</summary>
    private void BlorbFatal(string erm)
    {
        var ERM = Str.New();
        DescribeFilePosition(ERM);
        f.WriteTo(ERM, "Fatal error: %s\n", erm);
        SpoolError(ERM);
        PrintReport();
        throw new FatalErrorException(1);
    }

    private void BlorbFatalFs(string erm, Filename? fn)
    {
        var ERM = Str.New();
        DescribeFilePosition(ERM);
        f.WriteTo(ERM, "Fatal error: %s: filename '%f'\n", erm, fn);
        SpoolError(ERM);
        PrintReport();
        throw new FatalErrorException(1);
    }

    private void BlorbError(string erm)
    {
        var ERM = Str.New();
        DescribeFilePosition(ERM);
        f.WriteTo(ERM, "Error: %s\n", erm);
        SpoolError(ERM);
    }

    private void BlorbError1(string erm, string s)
    {
        var ERM = Str.New();
        DescribeFilePosition(ERM);
        f.WriteTo(ERM, "Error: %s: '%s'\n", erm, s);
        SpoolError(ERM);
    }

    private void BlorbError1S(string erm, TextStream? s)
    {
        var ERM = Str.New();
        DescribeFilePosition(ERM);
        f.WriteTo(ERM, "Error: %s: '%S'\n", erm, s);
        SpoolError(ERM);
    }

    private void BlorbError1F(string erm, Filename? F)
    {
        var ERM = Str.New();
        DescribeFilePosition(ERM);
        f.WriteTo(ERM, "Error: %s: '%f'\n", erm, F);
        SpoolError(ERM);
    }

    private void BlorbError1P(string erm, Pathname? P)
    {
        var ERM = Str.New();
        DescribeFilePosition(ERM);
        f.WriteTo(ERM, "Error: %s: '%p'\n", erm, P);
        SpoolError(ERM);
    }

    private void BlorbErrorF1S(string erm, TextStream? s1)
    {
        var ERM = Str.New();
        f.WriteTo(ERM, erm, s1);
        SpoolError(ERM);
    }

    private void BlorbErrorF2S(string erm, TextStream? s1, TextStream? s2)
    {
        var ERM = Str.New();
        f.WriteTo(ERM, erm, s1, s2);
        SpoolError(ERM);
    }

    private void BlorbWarningS(string s)
    {
        var ERM = Str.New();
        f.WriteTo(ERM, s);
        BlorbWarning(ERM);
    }

    private void BlorbWarning(TextStream? S)
    {
        PlaceholdersAppendTo(Str.Literal("CBLORBWARNINGS"), Str.Literal("<li>"));
        PlaceholdersAppendTo(Str.Literal("CBLORBWARNINGS"), S);
        PlaceholdersAppendTo(Str.Literal("CBLORBWARNINGS"), Str.Literal("</li>"));
        f.WriteTo(f.StdErr, "Warning: %S\n", S);
        warningCount++;
    }

    /// <summary>Errors are spooled to a placeholder, for the benefit of the report.</summary>
    private void SpoolError(TextStream? S)
    {
        PlaceholdersAppendTo(Str.Literal("CBLORBERRORS"), Str.Literal("<li>"));
        PlaceholdersAppendTo(Str.Literal("CBLORBERRORS"), S);
        PlaceholdersAppendTo(Str.Literal("CBLORBERRORS"), Str.Literal("</li>"));
        Streams.Copy(f.StdErr, S);
        errorCount++;
    }
}
