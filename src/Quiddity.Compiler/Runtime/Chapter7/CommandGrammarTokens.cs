// Ported from Inform 7, runtime module: Chapter 7/Command Grammar Tokens.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int OlLoopCounter; // ol_loop_counter
}

public static partial class RTCommandGrammarTokens
{
    public static void Compile(CompilerModule cm, GprKit? kit, CgToken? cgt, int codeMode, InterSymbol? failureLabel, int consultMode) =>
        throw Seam.NotPorted("RTCommandGrammarTokens__compile");
}
