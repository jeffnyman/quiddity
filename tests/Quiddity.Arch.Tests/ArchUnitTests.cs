// Ported from Inform 7: services/arch-test/Chapter 1/Unit Tests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Foundation;

namespace Quiddity.Arch.Tests;

/// <summary>Upstream's <c>arch-test</c> driver: <c>-test-compatibility</c>.</summary>
internal sealed class ArchUnitTests(FoundationModule f, ArchModule arch)
{
    public void TestCompatibility(TextStream output)
    {
        foreach (var test in (ReadOnlySpan<string>)[
            "for all",
            "all",
            "not for all",
            "not all",
            "for none",
            "none",
            "not for none",
            "not none",
            "for 16-bit with debugging",
            "not for 32-bit",
            "for 16-bit with debugging or 32-bit with debugging",
            "not for 32-bit or 16-bit",
            "for 16-bit with debugging, 32-bit with debugging or 32-bit",
            "not for 16-bit with debugging, 32-bit with debugging or 32-bit",
            "for glulx",
            "for glulx or z-machine version 8",
            "for glulx without debugging",
            "for z-machine version 8",
            "for z-machine version 5 with debugging",
            "for z-machine version 8, or Glulx without debugging",
            "for z-machine version 5 or 8",
            "for C",
            "for Inform6 version 8",
        ])
            TestOne(output, Str.Literal(test));
    }

    private void TestOne(TextStream output, TextStream test)
    {
        f.WriteTo(output, "'%S': ", test);
        var c = arch.Compatibility.FromText(test);
        if (c is null)
        {
            f.WriteTo(output, "not a valid compatibility specification\n\n");
            return;
        }
        arch.Compatibility.Write(output, c);
        f.WriteTo(output, ":\n");
        Streams.Indent(output);
        foreach (var vm in arch.TargetVMs.All)
            if (Compatibility.Test(c, vm))
            {
                arch.TargetVMs.Write(output, vm);
                f.WriteTo(output, "\n");
            }
        Streams.Outdent(output);
        f.WriteTo(output, "\n");
    }
}
