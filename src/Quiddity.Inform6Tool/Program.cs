// Ported from Inform 6.45: inform.c (main)
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Inform6;

namespace Quiddity.Inform6Tool;

/// <summary>
/// The <c>inform6</c> program: runs one Inform 6 compiler on the console's standard
/// output and error, returning its exit code.
/// </summary>
public static class Program
{
    public static int Main(string[] args)
    {
        using var stdout = Console.OpenStandardOutput();
        using var stderr = Console.OpenStandardError();
        var compiler = new Inform6Compiler(new BufferedStream(stdout), new BufferedStream(stderr));
        var code = compiler.Run(args);
        return code;
    }
}
