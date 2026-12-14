// Ported from Inform 7, inter/bytecode-module: Chapter 6/The Plug Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// The plug pseudo-construct (upstream's <c>PlugInstruction::</c>): it can be read from
/// textual Inter, but makes a plug symbol rather than an instruction.
/// </summary>
public static class PlugInstruction
{
    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.PlugIst, "plug");
        InterInstruction.SpecifySyntax(IC, "plug IDENTIFIER TOKENS");
        IC.Read = Read;
        IC.Verify = Verify;
        InterInstruction.AllowInDepthRange(IC, 0, 1);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E) =>
        E = Inode.Error(P, "PLUG_IST structures cannot exist", null);

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        var symbolText = ilp.Mr.Exp[0];
        var equateText = ilp.Mr.Exp[1];

        var I = InterBookmark.Tree(IBM)!;
        var T = InterBookmark.Scope(IBM);
        var plugS = TextualInter.NewSymbol(eloc, T, symbolText, out E);
        if (E is not null) return;
        InterSymbol.MakePlug(plugS!);

        TextStream? equateName;
        var toName = false;
        var mr = new MatchResults();
        if (Regexp.Match(mr, equateText, "~~> \"(%C+)\""))
        {
            equateName = mr.Exp[0];
            toName = true;
        }
        else if (Regexp.Match(mr, equateText, "~~> (%C+)"))
        {
            equateName = mr.Exp[0];
        }
        else
        {
            mr.DisposeOf();
            E = InterErrors.Plain(Str.Literal("bad plug syntax"), eloc);
            return;
        }

        if (toName)
        {
            Wiring.MakePlugWantingIdentifier(plugS!, equateName);
        }
        else
        {
            var eqS = InterSymbolsTable.UrlToSymbol(I, equateName);
            if (eqS is null) Wiring.WireToName(plugS, equateName);
            else Wiring.MakeSocketTo(plugS!, eqS);
        }
        mr.DisposeOf();
    }

    public static void WriteDeclaration(TextStream? OUT, InterSymbol S, int N)
    {
        var f = S.OwningTable.Module.Foundation;
        for (var L = 0; L < N; L++) Writers.WriteLiteral(OUT, "\t");
        switch (InterSymbol.GetType(S))
        {
            case InterSymbol.PlugIsymt: Writers.WriteLiteral(OUT, "plug"); break;
            case InterSymbol.SocketIsymt: Writers.WriteLiteral(OUT, "socket"); break;
            default: InternalErrorException.Raise("not a connector", "inter/bytecode-module/Chapter 6/The Plug Construct.w", 75); break;
        }
        f.WriteTo(OUT, " %S", InterSymbol.Identifier(S));
        if (Wiring.IsWiredToName(S))
        {
            f.WriteTo(OUT, " ~~> \"%S\"", Wiring.WiredToName(S));
        }
        else if (Wiring.IsWired(S))
        {
            Writers.WriteLiteral(OUT, " ~~> ");
            InterSymbolsTable.WriteSymbolUrl(OUT, Wiring.WiredTo(S)!);
        }
        else
        {
            Writers.WriteLiteral(OUT, " ?");
        }
    }
}
