// Ported from Inform 7, words module: Chapter 3/Identifiers.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Words;

/// <summary>Making identifiers for generated code from source text (upstream's <c>Identifiers::</c>).</summary>
public sealed class Identifiers(WordsModule w)
{
    /// <summary>Whether a text is a valid identifier: 1 to 31 letters, digits or underscores, not starting with a digit.</summary>
    public static bool Valid(WideText p)
    {
        var len = p.Length;
        if (len == 0 || len > 31) return false;
        for (var i = 0; p[i] != 0; i++)
            if (!Characters.IsDigit(p[i]) && !Characters.IsAlpha(p[i]) && p[i] != '_')
                return false;
        if (Characters.IsDigit(p[0])) return false;
        return true;
    }

    /// <summary>Replaces every character which cannot occur in an identifier with an underscore.</summary>
    public static void Purify(TextStream identifier)
    {
        for (var pos = Str.Start(identifier); pos.Index < Str.Len(identifier); pos = Str.Forward(pos))
        {
            var x = Str.Get(pos);
            if (!((x >= '0' && x <= '9') || (x >= 'a' && x <= 'z') || (x >= 'A' && x <= 'Z') || x == '_'))
                Str.Put(pos, '_');
        }
    }

    /// <summary>Composes an identifier from a nature character, a number, and some words of source.</summary>
    public void Compose(TextStream identifier, int natureCharacter, int idNumber, Wording wd)
    {
        Str.Clear(identifier);
        w.Foundation.WriteTo(identifier, "%c%d", natureCharacter, idNumber);
        AppendWords(identifier, wd);
    }

    /// <summary>Composes an identifier from a prefix and some words of source.</summary>
    public void ComposeNumberless(TextStream identifier, TextStream? prefix, Wording wd)
    {
        Str.Copy(identifier, prefix);
        AppendWords(identifier, wd);
    }

    private void AppendWords(TextStream identifier, Wording wd)
    {
        if (Wordings.Nonempty(wd))
        {
            foreach (var j in wd.WordNumbers())
            {
                // Long words would make the identifier unwieldy
                if (w.Lexer.WordText(j).Length > 30) w.Foundation.WriteTo(identifier, " etc");
                else w.Foundation.WriteTo(identifier, " %N", j);
                if (Str.Len(identifier) > 32) break;
            }
        }
        Str.Truncate(identifier, 28);
        Purify(identifier);
    }
}
