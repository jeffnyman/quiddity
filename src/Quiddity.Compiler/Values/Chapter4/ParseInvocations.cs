// Ported from Inform 7, values module: Chapter 4/Parse Invocations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public IdBody? LastPhraseWithProblemOnPrototype; // last_phrase_with_problem_on_prototype
}

public static partial class ParseInvocations
{
    public static void RegisterExcerpt(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("ParseInvocations__register_excerpt");

    public static void RegisterPhrasal(CompilerModule cm, uint phraseMc, IdBody? idb, Wording W) =>
        throw Seam.NotPorted("ParseInvocations__register_phrasal");

    public static ParseNode? ResultsAsInvocation(CompilerModule cm, IdBody? idb, ParseNode? p) =>
        throw Seam.NotPorted("ParseInvocations__results_as_invocation");

    public static void ParseWithinInv(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("ParseInvocations__parse_within_inv");
}
