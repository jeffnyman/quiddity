// Ported from Inform 7, values module: Chapter 3/Literal Version Numbers.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesNonterminals
{
    private int SLiteralVersionNumberR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        if (Wordings.Length(w) != 1) return 0;
        var p = cm.Words.Lexer.WordRawText(Wordings.FirstWn(w));
        if (!p.IsNull && p[0] == 'v')
        {
            var segments = new int[3];
            int segmentCount = 0, digits = 0;

            var i = 1;
            while (p[i] != 0)
            {
                if (Characters.IsDigit(p[i]))
                {
                    segments[segmentCount] = unchecked(10 * segments[segmentCount] + ((int)p[i] - '0'));
                    digits++;
                    if (digits > 9) return 0;
                }
                else if (p[i] == '.' && segmentCount < 2 && digits > 0)
                {
                    digits = 0;
                    segmentCount++;
                }
                else
                {
                    return 0;
                }
                i++;
            }
            if (digits > 0 && segmentCount > 0)
            {
                var vtext = Str.New();
                cm.Foundation.WriteTo(vtext, "%d", segments[0]);
                if (segmentCount >= 1) cm.Foundation.WriteTo(vtext, ".%d", segments[1]);
                if (segmentCount >= 2) cm.Foundation.WriteTo(vtext, ".%d", segments[2]);
                var V = VersionNumbers.FromText(vtext);
                xp = Rvalues.FromVersion(cm, V, w);
                return 1;
            }
        }
        return 0;
    }
}
