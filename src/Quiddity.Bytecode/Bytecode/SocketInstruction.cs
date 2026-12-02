// Ported from Inform 7, inter/bytecode-module: Chapter 6/The Socket Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// The socket pseudo-construct (upstream's <c>SocketInstruction::</c>): it can be read from textual Inter, but makes a socket symbol.
/// </summary>
public static class SocketInstruction
{
    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.SocketIst, "socket");
        InterInstruction.SpecifySyntax(IC, "socket IDENTIFIER TOKENS");
        IC.Read = Read;
        IC.Verify = Verify;
        InterInstruction.AllowInDepthRange(IC, 0, 1);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E) =>
        E = Inode.Error(P, "SOCKET_IST structures cannot exist", null);

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var symbolText = ilp.Mr.Exp[0];
        var equateText = ilp.Mr.Exp[1];

        var I = InterBookmark.Tree(IBM)!;
        var T = InterBookmark.Scope(IBM);
        var socketS = TextualInter.NewSymbol(eloc, T, symbolText, out E);
        if (E is not null) return;

        TextStream? equateName;
        var mr = new MatchResults();
        if (Regexp.Match(mr, equateText, "~~> \"(%C+)\""))
        {
            E = InterErrors.Plain(Str.Literal("a socket cannot wire to a name"), eloc);
            return;
        }
        else if (Regexp.Match(mr, equateText, "~~> (%C+)"))
        {
            equateName = mr.Exp[0];
        }
        else
        {
            mr.DisposeOf();
            E = InterErrors.Plain(Str.Literal("bad socket syntax"), eloc);
            return;
        }

        var eq = InterSymbolsTable.UrlToSymbol(I, equateName);
        if (eq is null)
        {
            InterSymbol.MakeSocket(socketS!);
            Wiring.WireToName(socketS, equateName);
        }
        else
        {
            Wiring.MakeSocketTo(socketS!, eq);
        }
        mr.DisposeOf();
    }
}
