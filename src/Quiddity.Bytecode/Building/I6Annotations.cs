// Ported from Inform 7, inter/building-module: Chapter 2/Inform 6 Annotations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>A parsed annotation such as <c>+replacing(from BasicInformKit)</c> (upstream's <c>I6_annotation</c>).</summary>
public sealed class I6Annotation
{
    public TextStream Identifier = Str.New();
    public List<I6AnnotationTerm>? Terms;
    public I6Annotation? Next;
}

/// <summary>A term in an annotation (upstream's <c>I6_annotation_term</c>).</summary>
public sealed class I6AnnotationTerm
{
    public TextStream? Key;
    public TextStream? Value;
}

/// <summary>Parsing Inform 6-syntax annotation markers (upstream's <c>I6Annotations::</c>).</summary>
public static class I6Annotations
{
    private const int NonplussedI6astate = 0;
    private const int BeforeI6astate = 1;
    private const int NameI6astate = 2;
    private const int AfterI6astate = 3;
    private const int QuotedI6astate = 4;

    public static I6Annotation New() => new();

    /// <summary>
    /// The position after a syntactically valid (perhaps empty) set of annotations at
    /// the start of the text, or -1 if a purported annotation is malformed.
    /// </summary>
    public static int Check(TextStream? A) => Unpack(A, null, true);

    /// <summary>Parses a complete annotation, or returns null on a syntax error.</summary>
    public static I6Annotation? Parse(TextStream? A)
    {
        var IA = New();
        if (Unpack(A, IA, false) == -1) return null;
        return IA;
    }

    public static int Unpack(TextStream? A, I6Annotation? IA, bool allowTail)
    {
        bool malformed = false;
        int state = NonplussedI6astate;
        int i = 0, nameLength = 0;
        for (; i < Str.Len(A); i++)
        {
            var c = Str.GetAt(A, i);
            if (Characters.IsWhitespace(c))
            {
                if (state == BeforeI6astate) malformed = true;
                if (state == NameI6astate) state = AfterI6astate;
            }
            else if (c == '+')
            {
                if (state == NonplussedI6astate) state = BeforeI6astate;
                else if (state == BeforeI6astate) malformed = true;
                else if (IA is not null)
                {
                    IA.Next = New();
                    IA = IA.Next;
                }
                state = BeforeI6astate;
                nameLength = 0;
            }
            else if (c == '(')
            {
                if (state != NameI6astate && state != AfterI6astate) malformed = true;
                state = AfterI6astate;
                var bl = 1;
                i++;
                var term = Str.New();
                while (i < Str.Len(A))
                {
                    var d = Str.GetAt(A, i);
                    if (state == QuotedI6astate)
                    {
                        if (d == '\\')
                        {
                            i++;
                            d = Str.GetAt(A, i);
                        }
                        else if (d == '\'')
                        {
                            var n = Str.GetAt(A, i + 1);
                            if (!Characters.IsWhitespace(n) && n != ',' && n != ')')
                                malformed = true;
                            state = AfterI6astate;
                            i++;
                            continue;
                        }
                        Streams.PutC(d, term);
                    }
                    else
                    {
                        if (d == '\'')
                        {
                            var p = Str.GetAt(A, i - 1);
                            if (!Characters.IsWhitespace(p) && p != ',' && p != '(')
                                malformed = true;
                            state = QuotedI6astate;
                            i++;
                            continue;
                        }
                        if (d == '(') bl++;
                        if (d == ')') bl--;
                        if (bl == 1 && d == ',') ParseTerm(term, IA, ref malformed);
                        else if (bl > 0) Streams.PutC(d, term);
                    }
                    if (bl == 0)
                    {
                        ParseTerm(term, IA, ref malformed);
                        break;
                    }
                    i++;
                }
                if (state == QuotedI6astate) malformed = true;
                if (bl != 0) malformed = true;
            }
            else
            {
                if (state == NonplussedI6astate) break;
                if (state == AfterI6astate) break;
                state = NameI6astate;
                if (nameLength++ == 0)
                {
                    if (c != '_' && !Characters.IsAlpha(c)) malformed = true;
                }
                else
                {
                    if (c != '_' && !Characters.IsAlnum(c)) malformed = true;
                }
                if (IA is not null) Streams.PutC(c, IA.Identifier);
            }
        }
        if (malformed) return -1;
        while (Characters.IsWhitespace(Str.GetAt(A, i))) i++;
        if (!allowTail && Str.GetAt(A, i) != 0) return -1;
        if (!allowTail && state == NonplussedI6astate) return -1;
        return i;
    }

    private static void ParseTerm(TextStream term, I6Annotation? IA, ref bool malformed)
    {
        if (Str.Len(term) > 0)
        {
            var K = Str.New();
            var V = Str.New();
            if (IA is not null)
            {
                IA.Terms ??= [];
                IA.Terms.Add(new I6AnnotationTerm { Key = K, Value = V });
            }
            for (int k = 0, inKey = 1; k < Str.Len(term); k++)
            {
                var c = Str.GetAt(term, k);
                if (Characters.IsWhitespace(c))
                {
                    if (inKey != 0)
                    {
                        if (Str.Len(K) == 0) continue;
                        inKey = 0;
                    }
                    if (Str.Len(V) == 0) continue;
                }
                else if (!Characters.IsAlnum(c))
                {
                    inKey = 0;
                }
                if (inKey != 0) Streams.PutC(c, K);
                else Streams.PutC(c, V);
            }
            Str.Clear(term);
            if (Str.Len(K) == 0) malformed = true;
            if (Str.Len(V) == 0)
            {
                Str.Copy(V, K);
                Str.Clear(K);
                Writers.WriteLiteral(K, "_");
            }
            for (var k = 0; k < Str.Len(K); k++)
            {
                var c = Str.GetAt(K, k);
                if (k == 0)
                {
                    if (c != '_' && !Characters.IsAlpha(c)) malformed = true;
                }
                else
                {
                    if (c != '_' && !Characters.IsAlnum(c)) malformed = true;
                }
            }
        }
    }
}
