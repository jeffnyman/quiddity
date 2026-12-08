// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text.Json.Nodes;

namespace Quiddity.LanguageServer;

/// <summary>Comparing what a story printed with what is expected of it, as Inform's intest does.</summary>
internal sealed partial class Server
{
    /// <summary>
    /// <c>quiddity/matchTranscript</c>: compares a test's transcript, <c>actual</c>, with
    /// the transcript <c>expected</c> of it, turn by turn, as intest does. The result says
    /// whether they <c>match</c>, with intest's <c>report</c> of each turn which differs.
    /// </summary>
    private void MatchTranscript(JsonNode? id, JsonObject? parameters)
    {
        var actual = (string?)parameters?["actual"] ?? throw new InvalidDataException("No actual transcript.");
        var expected = (string?)parameters?["expected"] ?? throw new InvalidDataException("No expected transcript.");
        Answer(id, () =>
        {
            var match = TranscriptMatcher.Match(actual, expected);
            return new JsonObject { ["matches"] = match.Matches, ["report"] = match.Report };
        });
    }

    /// <summary>
    /// <c>quiddity/differences</c>: how a text, <c>actual</c>, differs from what was
    /// <c>expected</c>, a word at a time, as intest shows it: <c>pieces</c>, each with its
    /// <c>kind</c> (<c>same</c>, <c>removed</c> or <c>added</c>) and <c>text</c>; none at
    /// all if the two match.
    /// </summary>
    private void Differences(JsonNode? id, JsonObject? parameters)
    {
        var actual = (string?)parameters?["actual"] ?? throw new InvalidDataException("No actual text.");
        var expected = (string?)parameters?["expected"] ?? throw new InvalidDataException("No expected text.");
        Answer(id, () =>
        {
            var pieces = new JsonArray();
            foreach (var d in TranscriptMatcher.Differences(expected, actual))
                pieces.Add((JsonNode)new JsonObject
                {
                    ["kind"] = d.Kind switch
                    {
                        DifferenceKind.Removed => "removed",
                        DifferenceKind.Added => "added",
                        _ => "same",
                    },
                    ["text"] = d.Text,
                });
            return new JsonObject { ["pieces"] = pieces };
        });
    }

    /// <summary>Works out an answer away from the thread reading messages, which a long comparison would hold up.</summary>
    private void Answer(JsonNode? id, Func<JsonNode> work) =>
        _ = Task.Run(() =>
        {
            try
            {
                connection.Respond(id, work());
            }
            catch (Exception e) when (e is not OutOfMemoryException)
            {
                connection.RespondWithError(id, InternalError, e.Message);
            }
        });
}
