// Ported from Inform 7, inblorb: Chapter 3/Resource Map.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>
/// The pictures and sounds, for copying out of the Blorb as separate files and for the
/// JSON map describing them (upstream's <c>ResourceMap::</c>).
/// </summary>
public sealed partial class InblorbTool
{
    private sealed class ResourceMapEntry
    {
        public bool IsPicture;
        public int ResourceId;
        public Filename CurrentlyAt = null!;
        public TextStream AltText = null!;
    }

    private readonly List<ResourceMapEntry> resourceMapEntries = [];

    private void RegisterResource(bool isPicture, int n, Filename fn, TextStream? alt) =>
        resourceMapEntries.Add(new ResourceMapEntry
        {
            IsPicture = isPicture,
            ResourceId = n,
            CurrentlyAt = fn,
            AltText = Str.Duplicate(alt),
        });

    private void RegisterPicture(int n, Filename fn, TextStream? alt) => RegisterResource(true, n, fn, alt);

    private void RegisterSound(int n, Filename fn, TextStream? alt) => RegisterResource(false, n, fn, alt);

    private int TransferResource(bool isPictures, Pathname? destination)
    {
        bool ensured = false;
        var N = 0;
        foreach (var entry in resourceMapEntries)
        {
            var from = entry.CurrentlyAt;
            var to = Filenames.In(destination, Filenames.GetLeafname(entry.CurrentlyAt));
            if (entry.IsPicture == isPictures)
            {
                if (!ensured)
                {
                    if (!Pathnames.CreateInFileSystem(f, destination))
                    {
                        BlorbError1P("You asked to copy resources to a directory which does not exist",
                            destination);
                        return 0;
                    }
                    ensured = true;
                }
                if (BinaryFiles.Copy(f, from, to, true) == -1)
                    BlorbError1F("You asked to copy a resource to a file I can't create", to);
                else
                    N++;
            }
        }
        return N;
    }

    private void TransferPictures(Pathname? destination)
    {
        var N = TransferResource(true, destination);
        f.Print("Copied %d picture%s to %p\n", N, N != 1 ? "s" : "", destination);
    }

    private void TransferSounds(Pathname? destination)
    {
        var N = TransferResource(false, destination);
        f.Print("Copied %d sound%s to %p\n", N, N != 1 ? "s" : "", destination);
    }

    /// <summary>
    /// Writes the resource map, a JSON array, and keeps its encoding as [ENCODEDRESOURCEMAP].
    /// URLs in it are relative to <c>play.html</c>, written with <c>/</c>.
    /// </summary>
    private void ResourceMapWrite(Filename mapFilename)
    {
        var map = Json.NewArray();
        foreach (var entry in resourceMapEntries)
        {
            var je = Json.NewObject();
            Json.AddToObject(je, Str.Literal("id"), Json.NewNumber(entry.ResourceId));
            var url = Str.New();
            if (entry.IsPicture)
                f.WriteTo(url, "Figures/%S", Filenames.GetLeafname(entry.CurrentlyAt));
            else
                f.WriteTo(url, "Sounds/%S", Filenames.GetLeafname(entry.CurrentlyAt));
            Json.AddToObject(je, Str.Literal("url"), Json.NewString(url));
            Json.AddToObject(je, Str.Literal("alttext"), Json.NewString(entry.AltText));
            var F = entry.CurrentlyAt;
            var realFormat = Str.Literal("unknown");
            var formatFound = false;
            if (entry.IsPicture)
            {
                uint width = 0, height = 0;
                var figureFile = BinaryFiles.TryToOpenForReading(f, F);
                if (figureFile is not null)
                {
                    realFormat = Str.Literal("JPEG");
                    using (figureFile) formatFound = ImageFiles.GetJpegDimensions(figureFile, out width, out height);
                    if (!formatFound)
                    {
                        figureFile = BinaryFiles.TryToOpenForReading(f, F);
                        if (figureFile is not null)
                        {
                            realFormat = Str.Literal("PNG");
                            using (figureFile) formatFound = ImageFiles.GetPngDimensions(figureFile, out width, out height);
                        }
                    }
                }
                Json.AddToObject(je, Str.Literal("format"), Json.NewString(realFormat));
                Json.AddToObject(je, Str.Literal("width"), Json.NewNumber((int)width));
                Json.AddToObject(je, Str.Literal("height"), Json.NewNumber((int)height));
            }
            else
            {
                uint duration = 0, bitsPerSecond = 0, channels = 0, sampleRate = 0, midiVersion = 0, noTracks = 0;
                var soundFile = BinaryFiles.TryToOpenForReading(f, F);
                if (soundFile is not null)
                {
                    realFormat = Str.Literal("AIFF");
                    using (soundFile)
                        formatFound = SoundFiles.GetAiffDuration(soundFile, out duration, out bitsPerSecond,
                            out channels, out sampleRate);
                    if (!formatFound)
                    {
                        soundFile = BinaryFiles.TryToOpenForReading(f, F);
                        if (soundFile is not null)
                        {
                            realFormat = Str.Literal("Ogg Vorbis");
                            using (soundFile)
                                formatFound = SoundFiles.GetOggVorbisDuration(soundFile, out duration,
                                    out bitsPerSecond, out channels, out sampleRate);
                        }
                    }
                    if (!formatFound)
                    {
                        soundFile = BinaryFiles.TryToOpenForReading(f, F);
                        if (soundFile is not null)
                        {
                            realFormat = Str.Literal("MIDI");
                            using (soundFile)
                                formatFound = SoundFiles.GetMidiInformation(soundFile, out midiVersion, out noTracks);
                        }
                    }
                    if (!formatFound) realFormat = Str.Literal("unknown");
                }
                if (Str.Eq(realFormat, Str.Literal("unknown"))
                    && Filenames.GuessFormat(F) == FileFormat.Mp3) realFormat = Str.Literal("MP3");
                Json.AddToObject(je, Str.Literal("format"), Json.NewString(realFormat));
                if (Str.Eq(realFormat, Str.Literal("MIDI")))
                {
                    Json.AddToObject(je, Str.Literal("version"), Json.NewNumber((int)midiVersion));
                    Json.AddToObject(je, Str.Literal("tracks"), Json.NewNumber((int)noTracks));
                }
                if (Str.Eq(realFormat, Str.Literal("AIFF")) || Str.Eq(realFormat, Str.Literal("Ogg Vorbis")))
                {
                    Json.AddToObject(je, Str.Literal("duration"), Json.NewNumber((int)duration));
                    Json.AddToObject(je, Str.Literal("bps"), Json.NewNumber((int)bitsPerSecond));
                    Json.AddToObject(je, Str.Literal("channels"), Json.NewNumber((int)channels));
                    Json.AddToObject(je, Str.Literal("samplerate"), Json.NewNumber((int)sampleRate));
                }
            }
            Json.AddToArray(map, je);
        }
        var RM = Streams.OpenToFile(f, mapFilename, TextEncoding.Utf8);
        if (RM is null)
        {
            BlorbFatalFs("can't open resource map for output", mapFilename);
            return;
        }
        Json.Encode(RM, map);
        Streams.Close(RM);
        var encoded = Str.New();
        Json.Encode(encoded, map);
        PlaceholdersSetTo(Str.Literal("ENCODEDRESOURCEMAP"), encoded, 0);
    }
}
