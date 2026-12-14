// Ported from Inform 7, inter/bytecode-module: Chapter 3/Inter Errors.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// Where an error arose: a line of a text file, or a position in a binary file
/// (upstream's <c>inter_error_location</c>). Upstream copies these by value; here a
/// copy is taken with <see cref="Clone"/>. The text-file position is shared, not
/// copied, as upstream's pointer to it is.
/// </summary>
public sealed class InterErrorLocation
{
    public TextFilePosition? ErrorTfp { get; set; }
    public TextStream? ErrorLine { get; set; }
    public Filename? ErrorInterb { get; set; }
    public long ErrorOffset { get; set; }

    public InterErrorLocation Clone() => (InterErrorLocation)MemberwiseClone();
}

/// <summary>An error found in Inter code (upstream's <c>inter_error_message</c>).</summary>
public sealed class InterErrorMessage
{
    public InterErrorLocation ErrorAt { get; set; } = new();
    public TextStream? ErrorBody { get; set; }
    public TextStream? ErrorQuote { get; set; }
}

/// <summary>Reporting errors in Inter code (upstream's <c>InterErrors::</c>).</summary>
public static class InterErrors
{
    public static InterErrorLocation FileLocation(TextStream? line, TextFilePosition? tfp) =>
        new() { ErrorTfp = tfp, ErrorLine = line, ErrorInterb = null, ErrorOffset = 0 };

    public static InterErrorLocation InterbLocation(Filename? F, long at) =>
        new() { ErrorTfp = null, ErrorLine = null, ErrorInterb = F, ErrorOffset = at };

    public static InterErrorMessage Quoted(TextStream? err, TextStream? quote, InterErrorLocation? eloc)
    {
        var iem = Plain(err, eloc);
        iem.ErrorQuote = Str.Duplicate(quote);
        return iem;
    }

    public static InterErrorMessage Plain(TextStream? err, InterErrorLocation? eloc)
    {
        var iem = new InterErrorMessage { ErrorBody = Str.Duplicate(err), ErrorQuote = null };
        if (eloc is not null) iem.ErrorAt = eloc.Clone();
        return iem;
    }

    public static void Issue(BytecodeModule m, InterErrorMessage? iem)
    {
        if (iem is null) InternalErrorException.Raise("no error to issue", "inter/bytecode-module/Chapter 3/Inter Errors.w", 74);
        var f = m.Foundation;
        IssueTo(m, f.StdErr, iem!);
        if (m.CoreModulePresent)
        {
            m.Log("Inter error:\n");
            IssueTo(m, f.DebugLog, iem!);
        }
    }

    public static void IssueTo(BytecodeModule m, TextStream? OUT, InterErrorMessage iem)
    {
        var f = m.Foundation;
        var E = Str.New();
        f.WriteTo(E, "%S", iem.ErrorBody);
        if (iem.ErrorQuote is not null) f.WriteTo(E, ": '%S'", iem.ErrorQuote);
        var eloc = iem.ErrorAt;
        if (eloc.ErrorInterb is not null)
            f.WriteTo(OUT, "%f, position %08x: ", eloc.ErrorInterb, unchecked((uint)eloc.ErrorOffset));
        f.Errors.InTextFileS(E, eloc.ErrorTfp);
        if (eloc.ErrorLine is not null) f.WriteTo(OUT, ">--> %S\n", eloc.ErrorLine);
    }

    public static void Backtrace(TextStream? OUT, InterTreeNode F)
    {
        var f = F.Tree.Module.Foundation;
        if (InterTree.Parent(F) is null)
        {
            f.WriteTo(OUT, "No backtrace possible because problem node has no parent:\n");
            InterInstruction.WriteConstructTextAllowingNop(OUT, F);
            return;
        }
        f.WriteTo(OUT, "Backtrace of Inter code ('**' marks the problem node):\n");
        var X = F;
        var n = 0;
        while (true)
        {
            X = InterTree.Parent(X);
            if (X is null) break;
            n++;
        }
        for (var i = n; i >= 0; i--)
        {
            var Xi = F;
            var m = 0;
            while (true)
            {
                var Y = InterTree.Parent(Xi);
                if (Y is null) break;
                if (m == i)
                {
                    if (i == 0) f.WriteTo(OUT, "%2d. ** ", n);
                    else f.WriteTo(OUT, "%2d.    ", n - i);
                    InterInstruction.WriteConstructTextAllowingNop(OUT, Xi);
                    break;
                }
                Xi = Y;
                m++;
            }
        }
        foreach (var C in InterTree.Children(F))
        {
            f.WriteTo(OUT, "%2d.    ", n + 1);
            InterInstruction.WriteConstructTextAllowingNop(OUT, C);
        }
    }
}
