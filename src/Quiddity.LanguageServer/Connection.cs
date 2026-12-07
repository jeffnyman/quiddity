// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;

namespace Quiddity.LanguageServer;

/// <summary>
/// The Language Server Protocol's base protocol over a pair of streams: JSON-RPC messages,
/// each preceded by a <c>Content-Length</c> header and a blank line. Messages are read one
/// at a time; they may be written from several threads at once.
/// </summary>
internal sealed class Connection(Stream input, Stream output)
{
    private readonly Lock writing = new();

    /// <summary>The next message, or null when the input has ended.</summary>
    /// <exception cref="InvalidDataException">The input is not framed as the protocol says.</exception>
    public JsonObject? Read()
    {
        int? length = null;
        while (true)
        {
            var line = ReadHeaderLine();
            if (line is null) return null;
            if (line.Length == 0) break;
            var colon = line.IndexOf(':', StringComparison.Ordinal);
            if (colon < 0) throw new InvalidDataException($"A header without a colon: '{line}'.");
            if (line[..colon].Trim().Equals("Content-Length", StringComparison.OrdinalIgnoreCase))
                length = int.Parse(line[(colon + 1)..].Trim(), NumberStyles.None, CultureInfo.InvariantCulture);
        }
        if (length is not { } count) throw new InvalidDataException("A message without a Content-Length header.");
        var body = new byte[count];
        input.ReadExactly(body);
        return JsonNode.Parse(body) as JsonObject ?? throw new InvalidDataException("A message which is not a JSON object.");
    }

    /// <summary>A line of the header, without its line break; null if the input ends before one begins.</summary>
    private string? ReadHeaderLine()
    {
        var line = new StringBuilder();
        while (true)
        {
            var b = input.ReadByte();
            if (b < 0)
            {
                if (line.Length == 0) return null;
                throw new EndOfStreamException("The input ended within a header.");
            }
            if (b == '\n') return line.ToString().TrimEnd('\r');
            line.Append((char)b);
        }
    }

    /// <summary>Writes a message.</summary>
    public void Write(JsonObject message)
    {
        var body = Encoding.UTF8.GetBytes(message.ToJsonString());
        var header = Encoding.ASCII.GetBytes($"Content-Length: {body.Length.ToString(CultureInfo.InvariantCulture)}\r\n\r\n");
        lock (writing)
        {
            output.Write(header);
            output.Write(body);
            output.Flush();
        }
    }

    /// <summary>Answers a request.</summary>
    public void Respond(JsonNode? id, JsonNode? result) =>
        Write(new JsonObject { ["jsonrpc"] = "2.0", ["id"] = id?.DeepClone(), ["result"] = result });

    /// <summary>Answers a request with an error.</summary>
    public void RespondWithError(JsonNode? id, int code, string message) =>
        Write(new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = id?.DeepClone(),
            ["error"] = new JsonObject { ["code"] = code, ["message"] = message },
        });

    /// <summary>Sends a notification.</summary>
    public void Notify(string method, JsonNode? parameters) =>
        Write(new JsonObject { ["jsonrpc"] = "2.0", ["method"] = method, ["params"] = parameters });
}
