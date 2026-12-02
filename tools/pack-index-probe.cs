#:property PublishAot=false

// Packs the records of the index probe (tests/Quiddity.Pipeline.Tests/Data/index/
// index-probe.c) into a Brotli archive, as IndexProbeTests reads them.
//
// Usage: dotnet run tools/pack-index-probe.cs -- STAGE OUTFILE
//
// STAGE holds one folder per group of records; every file in it becomes an entry
// FOLDER/FILE. The archive is a Brotli stream (quality 11, window 24) of the entries in
// ordinal order of name, each a line "NAME LENGTH" followed by that many bytes, or, for
// a file identical to one already stored, a line "NAME =OTHER".

using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

var stage = args[0];
var outFile = args[1];
var seen = new Dictionary<string, string>();
using var raw = new MemoryStream();
foreach (var dir in Directory.GetDirectories(stage).OrderBy(d => d, StringComparer.Ordinal))
    foreach (var file in Directory.GetFiles(dir).OrderBy(d => d, StringComparer.Ordinal))
    {
        var name = Path.GetFileName(dir) + "/" + Path.GetFileName(file);
        var bytes = File.ReadAllBytes(file);
        var hash = Convert.ToHexString(SHA256.HashData(bytes));
        if (seen.TryGetValue(hash, out var other))
        {
            raw.Write(Encoding.UTF8.GetBytes($"{name} ={other}\n"));
            continue;
        }
        seen[hash] = name;
        raw.Write(Encoding.UTF8.GetBytes($"{name} {bytes.Length}\n"));
        raw.Write(bytes);
    }
var input = raw.ToArray();
var output = new byte[BrotliEncoder.GetMaxCompressedLength(input.Length)];
if (!BrotliEncoder.TryCompress(input, output, out var written, 11, 24))
    throw new InvalidOperationException("compression failed");
File.WriteAllBytes(outFile, output[..written]);
Console.WriteLine($"{input.Length} bytes packed into {written}");
