// Ported from intest: Chapter 2/The Extractor.w (the example format, and the source action).
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Extracts the source text of an Inform documentation example, as upstream's
/// <c>intest</c> does for its recipes' <c>extract</c> command (and for <c>-source</c>): the
/// lines pasted after the first <c>{*}</c> marker (and any later <c>{**}</c> ones), less
/// one tab stop, stopping at each line which begins in column 1. An example whose
/// <c>For:</c> is <c>Untestable</c> extracts nothing. Also gives the metadata pairs
/// seen before the first paste, as the test case's key-value pairs.
/// </summary>
public static class ExampleExtractor
{
    private const int MaxMetadataPairs = 10; // intest's MAX_METADATA_PAIRS

    private sealed class State
    {
        public readonly TextStream Dest = Streams.NewInMemory();
        public bool IsCase;
        public int ExamplesFound;
        public bool NowExtracting;
        public int ExtractionLineCount;
        public bool SkipNext;
        public int NoKvPairs;
        public readonly TextStream?[] Keys = new TextStream?[MaxMetadataPairs];
        public readonly TextStream?[] Values = new TextStream?[MaxMetadataPairs];
        public TextStream? Stars;
        public TextStream? Title;
        public readonly List<(string Key, string Value)> Pairs = [];
    }

    /// <summary>
    /// The extracted source text, in UTF-8 as <c>intest</c> writes it, and the test
    /// case's key-value pairs (or null if the example is not a test case).
    /// </summary>
    public static (byte[] Source, List<(string Key, string Value)>? Pairs) Extract(byte[] contents)
    {
        var es = new State();
        TextFiles.Read(contents, false, Fan, null, es);
        return (Streams.AsUtf8String(es.Dest), es.IsCase ? es.Pairs : null);
    }

    private static void Fan(TextStream line, TextFilePosition tfp, State es)
    {
        ConsiderEnteringExtraction(line, es);
        if (es.NowExtracting)
        {
            // Extract the line
            if (Str.GetFirstChar(line) == '\t')
            {
                var rl = Str.New();
                Str.Copy(rl, line);
                Str.DeleteFirstCharacter(rl);
                LineOut(rl, es);
            }
            else if (Regexp.StringIsWhiteSpace(line)) LineOut(null, es);
            // Consider leaving extraction mode
            if (Str.Len(line) > 0 && !Regexp.WhiteSpace(Str.GetFirstChar(line)))
                es.NowExtracting = false;
        }
    }

    private static void ConsiderEnteringExtraction(TextStream line, State es)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, line, "(%C+) *: *(%c*) *"))
        {
            var key = mr.Exp[0];
            var value = mr.Exp[1];
            if (Str.EqWideString(key, "Example"))
            {
                es.NoKvPairs = 0;
                es.SkipNext = false;
                var mr2 = new MatchResults();
                if (Regexp.Match(mr2, line, "(%C+) *: *(%*+) *(%c*) *"))
                {
                    es.Stars = Str.Duplicate(mr2.Exp[1]);
                    es.Title = Str.Duplicate(mr2.Exp[2]);
                }
            }
            else if (Str.EqWideString(key, "For") && Str.EqWideString(value, "Untestable"))
            {
                es.SkipNext = true;
            }
            else if (es.NoKvPairs < MaxMetadataPairs - 1)
            {
                es.Keys[es.NoKvPairs] = Str.Duplicate(key);
                es.Values[es.NoKvPairs] = Str.Duplicate(value);
                es.NoKvPairs++;
            }
        }
        var lineContent = Str.New();
        if (Str.BeginsWithWideString(line, "\t{*}") && !es.SkipNext)
        {
            Str.CopyTail(lineContent, line, 4);
            if (es.ExamplesFound++ == 0)
            {
                Str.Clear(line);
                Streams.PutC('\t', line);
                Streams.Copy(line, lineContent);
                var mr3 = new MatchResults();
                if (Regexp.Match(mr3, line, "%t\"(%c*?)\" *") || Regexp.Match(mr3, line, "%t\"(%c*?)\" *by *%c*"))
                {
                    es.IsCase = true;
                    if (Str.Len(es.Stars) > 0) AddKvPair(es, "Stars", Text(es.Stars));
                    for (var i = 0; i < es.NoKvPairs; i++) AddKvPair(es, Text(es.Keys[i]), Text(es.Values[i]));
                }
                es.NowExtracting = true;
            }
            else
            {
                es.NowExtracting = false;
            }
        }
        if (es.ExtractionLineCount > 0 && Str.BeginsWithWideString(line, "\t{**}"))
        {
            Str.CopyTail(lineContent, line, 5);
            if (es.ExamplesFound == 1)
            {
                Str.Clear(line);
                Streams.PutC('\t', line);
                Streams.Copy(line, lineContent);
                es.NowExtracting = true;
            }
        }
    }

    /// <summary>intest's <c>RecipeFiles::AddKVPair</c>, which keeps at most nine pairs.</summary>
    private static void AddKvPair(State es, string key, string value)
    {
        if (es.Pairs.Count < MaxMetadataPairs - 1) es.Pairs.Add((key, value));
    }

    private static void LineOut(TextStream? text, State es)
    {
        es.ExtractionLineCount++;
        if (text is not null) Streams.Copy(es.Dest, text);
        Streams.PutC('\n', es.Dest);
    }

    private static string Text(TextStream? s) => System.Text.Encoding.UTF8.GetString(Streams.AsUtf8String(s));
}
