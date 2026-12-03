// Ported from Inform 7, imperative module: Chapter 5/Compile Invocations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>tokens_packet</c>.</summary>
public sealed class TokensPacket
{
    public int TokensCount;
    public ParseNode?[] TokenVals = new ParseNode?[10];
    public Kind?[] TokenKinds = new Kind?[10];
    public Kind? FnKind;
}

public static partial class CompileInvocations
{
    public static void List(CompilerModule cm, ValueHolster? VH, ParseNode? invl, Wording W, int allowImpliedNewlines) =>
        throw Seam.NotPorted("CompileInvocations__list");

    public static void Single(CompilerModule cm, ValueHolster? VH, ParseNode? inv, ref SourceLocation whereFrom, TokensPacket? tokens, int allowImpliedNewlines) =>
        throw Seam.NotPorted("CompileInvocations__single");

    public static TokensPacket? NewTokensPacket(CompilerModule cm, ParseNode? inv) =>
        throw Seam.NotPorted("CompileInvocations__new_tokens_packet");
}
