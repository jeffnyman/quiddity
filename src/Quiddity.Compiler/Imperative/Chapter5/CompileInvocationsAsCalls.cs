// Ported from Inform 7, imperative module: Chapter 5/Compile Invocations As Calls.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public static partial class CallingFunctions
{
    public static void CsiByCall(CompilerModule cm, ValueHolster? VH, ParseNode? inv, ref SourceLocation whereFrom, TokensPacket? tokens) =>
        throw Seam.NotPorted("CallingFunctions__csi_by_call");

    public static void DirectFunctionCall(CompilerModule cm, TokensPacket? tokens, InterName? identifier, int phraseOptions) =>
        throw Seam.NotPorted("CallingFunctions__direct_function_call");

    public static void IndirectFunctionCall(CompilerModule cm, TokensPacket? tokens, ParseNode? indirectSpec, int lookupFlag) =>
        throw Seam.NotPorted("CallingFunctions__indirect_function_call");
}
