// Ported from CheapGlk 1.0.6: glkstart.c
// Copyright (c) 1998-2016 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;

namespace Quiddity.Ephemeris.CheapGlk;

public sealed partial class CheapGlk
{
    /// <summary>
    /// glkstart.c: Unix-specific startup code, a sample for the simplest possible kind of
    /// Glk program: no command-line arguments; no startup files; no nothing. (In the C, a
    /// program copies this file and modifies it to its needs; it is not part of the
    /// library itself. Glulxe has its own.) The program's <c>glk_main</c> is given to the
    /// constructor, since glkstart.c does not define one.
    /// </summary>
    public sealed class GlkStartSample(Action glkMain) : IGlkUnixProgram
    {
        /// <summary><c>glkunix_arguments</c>: none.</summary>
        public IReadOnlyList<GlkunixArgument> Arguments { get; } = [];

        /// <summary><c>glkunix_startup_code</c>.</summary>
        public bool StartupCode(GlkunixStartup data) => true;

        public void GlkMain() => glkMain();
    }
}
