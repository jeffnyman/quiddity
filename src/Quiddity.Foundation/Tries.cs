// Ported from inweb, foundation module: Chapter 4/Tries and Avinues.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// A node of a trie (upstream's <c>match_trie</c>): a head (the root, matching from
/// the start or the end of a text), a choice (a character, a group of characters, or
/// the wildcard), or a terminal holding an outcome. Choices at one position form a
/// list joined by <see cref="Next"/>.
/// </summary>
public sealed class MatchTrie
{
    public int MatchCharacter;

    /// <summary>The characters of a group, zero-terminated (upstream allows 26, plus the terminator).</summary>
    public uint[] GroupCharacters = new uint[Tries.MaxTrieGroupSize + 2];

    public string? MatchOutcome;
    public MatchTrie? OnSuccess;
    public MatchTrie? Next;
}

/// <summary>A chain of tries, tried in turn until one matches (upstream's <c>match_avinue</c>).</summary>
public sealed class MatchAvinue
{
    public MatchTrie? TheTrie;
    public MatchAvinue? Next;
}

/// <summary>
/// Tries and avinues, for examining the heads and tails of text to see how it may
/// inflect. Outcomes are wide strings, which upstream compares by identity.
/// </summary>
public static class Tries
{
    /// <summary>Head: the root of a trie parsing forwards from the start.</summary>
    public const int TrieStart = -1;

    /// <summary>Head: the root of a trie parsing backwards from the end.</summary>
    public const int TrieEnd = -2;

    /// <summary>Choice: match any text here.</summary>
    public const int TrieAnything = 10003;

    /// <summary>Choice: match any character from this group.</summary>
    public const int TrieAnyGroup = 10001;

    /// <summary>Choice: match any character not in this group.</summary>
    public const int TrieNotGroup = 10002;

    /// <summary>Terminal: here's the outcome.</summary>
    public const int TrieStop = -3;

    public const int MaxTrieGroupSize = 26;

    public const int MaxTrieRewind = 10;

    /// <summary>
    /// Finds the outcome to which text <paramref name="p"/> leads in the trie; or, if
    /// <paramref name="addOutcome"/> is given, extends the trie so that the text leads
    /// somewhere, returning the outcome already established if there was one.
    /// </summary>
    public static string? Search(MatchTrie? t, TextStream? p, string? addOutcome)
    {
        if (t is null) InternalErrorException.Raise("no trie to search", "inweb/foundation-module/Chapter 4/Tries and Avinues.w", 78);

        int start = 0, endpoint = Str.Len(p), delta = 1;
        if (t!.MatchCharacter == TrieEnd) { start = Str.Len(p) - 1; endpoint = -1; delta = -1; }

        MatchTrie? prev = null, pos = t;
        Accept(ref prev, ref pos);

        var rewindSp = 0;
        var rewindPoints = new int[MaxTrieRewind];
        var rewindPositions = new MatchTrie?[MaxTrieRewind];
        var rewindPrevPositions = new MatchTrie?[MaxTrieRewind];

        for (var i = start; i != endpoint + delta; i += delta)
        {
            // Upstream's group buffer has 27 entries; a group of exactly 27 would write
            // its terminator one past the end, which here simply has room.
            var group = new uint[MaxTrieGroupSize + 2];
            var g = 0; // size of group
            var c = i < 0 ? 0 : Str.GetAt(p, i); // i.e., zero at the two ends of the text
            if (c >= 0x20 && c <= 0x7f) c = Characters.ToLower(c); // normalise it within ASCII
            if (c == 0x20) { c = 0; i = endpoint - delta; } // force any space to be equivalent to the final 0
            if (addOutcome is not null)
            {
                uint pairc = 0;
                if (c == '<') pairc = '>';
                if (c == '>') pairc = '<';
                if (pairc != 0)
                {
                    int j;
                    for (j = i + delta; j != endpoint; j += delta)
                    {
                        var ch = j < 0 ? 0 : Str.GetAt(p, j);
                        if (ch == pairc) break;
                        if (g > MaxTrieGroupSize) { g = 0; break; }
                        group[g++] = ch;
                    }
                    group[g] = 0;
                    if (g > 0) i = j;
                }
            }
            if (c == '*') endpoint -= delta;

        RewindHere:
            // Look through the possible exits from this position and move on if any match.
            int ambig = 0, unambig = 0;
            for (var point = pos; point is not null; point = point.Next)
                if (IsAmbiguous(point)) ambig++;
                else unambig++;

        FauxWhileLoop:
            if (pos is not null)
            {
                if (addOutcome is null || !IsAmbiguous(pos))
                    if (Matches(pos, c))
                    {
                        if (pos.MatchCharacter == TrieAnything) break;
                        if (addOutcome is null && ambig > 0 && ambig + unambig > 1 && rewindSp < MaxTrieRewind)
                        {
                            rewindPoints[rewindSp] = i;
                            rewindPositions[rewindSp] = pos.Next;
                            rewindPrevPositions[rewindSp] = prev;
                            rewindSp++;
                        }
                        Accept(ref prev, ref pos);
                        continue;
                    }
                pos = pos.Next;
                goto FauxWhileLoop;
            }

            if (addOutcome is null)
            {
                if (rewindSp > 0)
                {
                    i = rewindPoints[rewindSp - 1];
                    pos = rewindPositions[rewindSp - 1];
                    prev = rewindPrevPositions[rewindSp - 1];
                    rewindSp--;
                    goto RewindHere;
                }
                return null; // failure!
            }

            // We have run out of trie and must create a new exit to continue.
            MatchTrie newPos;
            if (g > 0)
            {
                var nt = TrieAnyGroup;
                var from = 0;
                if (group[0] == '!') { from++; nt = TrieNotGroup; }
                var len = WideLen(group, 0);
                if (len > 0 && group[len - 1] == '!')
                {
                    group[len - 1] = 0; nt = TrieNotGroup;
                }
                newPos = New(nt);
                var k = 0;
                for (; group[from + k] != 0; k++) newPos.GroupCharacters[k] = group[from + k];
                newPos.GroupCharacters[k] = 0;
            }
            else if (c == '*') newPos = New(TrieAnything);
            else newPos = New((int)c);

            if (prev!.OnSuccess is null) prev.OnSuccess = newPos;
            else
            {
                MatchTrie? ppoint = null;
                for (var point = prev.OnSuccess; point is not null; ppoint = point, point = point.Next)
                {
                    if (newPos.MatchCharacter < point.MatchCharacter)
                    {
                        if (ppoint is null)
                        {
                            newPos.Next = prev.OnSuccess;
                            prev.OnSuccess = newPos;
                        }
                        else
                        {
                            ppoint.Next = newPos;
                            newPos.Next = point;
                        }
                        break;
                    }
                    if (point.Next is null)
                    {
                        point.Next = newPos;
                        break;
                    }
                }
            }

            pos = newPos;
            Accept(ref prev, ref pos);
        }
        if (pos is not null && pos.MatchCharacter == TrieAnything) Accept(ref prev, ref pos);
        if (pos?.MatchOutcome is not null) return pos.MatchOutcome; // success!
        if (addOutcome is null) return null; // failure!

        // Whether we ran out of trie or finished at a non-terminal node, we add a
        // terminal node in place of whatever follows.
        prev!.OnSuccess = New(TrieStop);
        prev.OnSuccess.MatchOutcome = addOutcome;
        return addOutcome;
    }

    private static void Accept(ref MatchTrie? prev, ref MatchTrie? pos)
    {
        if (pos is null) InternalErrorException.Raise("trie invariant broken", "inweb/foundation-module/Chapter 4/Tries and Avinues.w", 217);
        prev = pos;
        pos = prev!.OnSuccess;
    }

    private static int WideLen(uint[] text, int from)
    {
        var n = 0;
        while (text[from + n] != 0) n++;
        return n;
    }

    /// <summary>Whether a single node matches a character.</summary>
    public static bool Matches(MatchTrie pos, uint c)
    {
        if (pos.MatchCharacter == TrieAnything) return true;
        if (pos.MatchCharacter == TrieAnyGroup)
        {
            for (var k = 0; pos.GroupCharacters[k] != 0; k++)
                if (c == pos.GroupCharacters[k])
                    return true;
            return false;
        }
        if (pos.MatchCharacter == TrieNotGroup)
        {
            for (var k = 0; pos.GroupCharacters[k] != 0; k++)
                if (c == pos.GroupCharacters[k])
                    return false;
            return true;
        }
        return pos.MatchCharacter == (int)c;
    }

    public static bool IsAmbiguous(MatchTrie pos) =>
        pos.MatchCharacter is TrieAnything or TrieAnyGroup or TrieNotGroup;

    public static MatchTrie New(int mc) => new() { MatchCharacter = mc };

    /// <summary>An avinue of one trie, with just a head node (<see cref="TrieStart"/> or <see cref="TrieEnd"/>).</summary>
    public static MatchAvinue NewAvinue(int fromStart) => new() { TheTrie = New(fromStart) };

    public static void AddToAvinue(MatchAvinue? mt, TextStream? from, string to)
    {
        if (mt?.TheTrie is null) InternalErrorException.Raise("null trie", "inweb/foundation-module/Chapter 4/Tries and Avinues.w", 301);
        Search(mt!.TheTrie, from, to);
    }

    /// <summary>Duplicates an avinue, pointing to the same sequence of tries.</summary>
    public static MatchAvinue? DuplicateAvinue(MatchAvinue? a)
    {
        MatchAvinue? first = null, last = null;
        while (a is not null)
        {
            var fn = new MatchAvinue { TheTrie = a.TheTrie };
            a = a.Next;
            if (last is not null) last.Next = fn;
            first ??= fn;
            last = fn;
        }
        return first;
    }

    /// <summary>Searches each trie in turn until one matches.</summary>
    public static string? SearchAvinue(MatchAvinue? t, TextStream? p)
    {
        string? result = null;
        while (t is not null && result is null)
        {
            result = Search(t.TheTrie, p, null);
            t = t.Next;
        }
        return result;
    }

    /// <summary>The <c>$a</c> logger.</summary>
    public static void LogAvinue(FoundationModule f, TextStream? output, MatchAvinue? a)
    {
        f.WriteTo(output, "Avinue:\n"); Streams.Indent(output);
        var n = 1;
        while (a is not null)
        {
            f.WriteTo(output, "Trie %d:\n", n++); Streams.Indent(output);
            Log(f, output, a.TheTrie);
            Streams.Outdent(output);
            a = a.Next;
        }
        Streams.Outdent(output);
    }

    public static void Log(FoundationModule f, TextStream? output, MatchTrie? t)
    {
        for (; t is not null; t = t.Next)
        {
            switch (t.MatchCharacter)
            {
                case TrieStart: f.WriteTo(output, "Start"); break;
                case TrieEnd: f.WriteTo(output, "End"); break;
                case TrieAnything: f.WriteTo(output, "Anything"); break;
                case TrieAnyGroup: f.WriteTo(output, "Group <%w>", t.GroupCharacters); break;
                case TrieNotGroup: f.WriteTo(output, "Negated group <%w>", t.GroupCharacters); break;
                case TrieStop: f.WriteTo(output, "Stop"); break;
                case 0: f.WriteTo(output, "00"); break;
                default: f.WriteTo(output, "%c", t.MatchCharacter); break;
            }
            if (t.MatchOutcome is not null) f.WriteTo(output, " --> %s", OutcomeAsNarrowBytes(t.MatchOutcome));
            f.WriteTo(output, "\n");
            if (t.OnSuccess is not null)
            {
                Streams.Indent(output); Log(f, output, t.OnSuccess); Streams.Outdent(output);
            }
        }
    }

    /// <summary>
    /// Upstream logs an outcome, a wide string, with <c>%s</c>, which reads its memory as
    /// a narrow string: the bytes of its little-endian 32-bit code points up to the first
    /// zero byte. For ASCII text that is just the first character.
    /// </summary>
    private static byte[] OutcomeAsNarrowBytes(string outcome)
    {
        var bytes = new List<byte>();
        foreach (var c in Wide.CodePoints(outcome))
            for (var shift = 0; shift < 32; shift += 8)
            {
                var b = (byte)(c >> shift);
                if (b == 0) return [.. bytes];
                bytes.Add(b);
            }
        return [.. bytes];
    }
}
