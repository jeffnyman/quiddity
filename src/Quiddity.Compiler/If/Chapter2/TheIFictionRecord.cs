// Ported from Inform 7, if module: Chapter 2/The iFiction Record.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public static partial class IFiction
{
    public static void WriteIfictionRecord(CompilerModule cm, TextStream? OUT, ReleaseInstructions? rel) =>
        throw Seam.NotPorted("iFiction__write_ifiction_record");

    public static int WriteVarToXML(CompilerModule cm, TextStream? OUT, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("iFiction__write_var_to_XML");
}
