// Ported from Inform 7, inter/index-module: Chapter 3/Figures Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>
/// The Figures element (Fi) of the index: figures, and also sounds and files
/// (upstream's <c>FiguresElement::</c>).
/// </summary>
public static class FiguresElement
{
    public const int ThumbnailWidth = 80;

    public const uint ExternalTextFileNfsmf = 0;
    public const uint ExternalBinaryFileNfsmf = 1;
    public const uint InternalTextFileNfsmf = 2;
    public const uint InternalBinaryFileNfsmf = 3;

    public static void Render(TextStream? OUT, IndexSession session)
    {
        var LD = Indexing.GetLocalisation(session);
        var I = Indexing.GetTree(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.FigureNodes, MakeSynopticModuleStage.ModuleOrder);
        InterNodeList.ArraySort(inv.SoundNodes, MakeSynopticModuleStage.ModuleOrder);
        InterNodeList.ArraySort(inv.FileNodes, MakeSynopticModuleStage.ModuleOrder);
        IndexFigures(OUT, I, inv, LD, session);
        IndexSounds(OUT, inv, LD, session);
        IndexInternalFiles(OUT, inv, LD, session);
        IndexFiles(OUT, inv, LD, session);
    }

    // ------------------------------------------------------------------------
    // Figures

    private static void IndexFigures(TextStream? OUT, InterTree I, TreeInventory inv,
        LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        if (InterNodeList.ArrayLen(inv.FigureNodes) <= 1)
        {
            // cover art always creates 1
            html.Open(OUT, "p");
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.Fi.NoFigures"));
            html.Close(OUT, "p");
            return;
        }
        html.Open(OUT, "p");
        loc.Bold(OUT, LD, Str.Literal("Index.Elements.Fi.ListOfFigures"));
        html.Close(OUT, "p");

        // Tabulate the figures
        var settings = InterPackage.FromUrl(I, Str.Literal("/main/completion/basics"));
        var maxIndexedFigures = unchecked((int)Metadata.ReadOptionalNumeric(settings, Str.Literal("^max_indexed_figures")));
        html.BeginHtmlTable(OUT, null, true, 0, 0, 0, 0, 0);
        var countOfDisplayedFigures = 0;
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.FigureNodes))
        {
            var id = Metadata.ReadNumeric(pack, Str.Literal("^resource_id"));
            if (id > 1)
            {
                var filenameAsText = Metadata.RequiredTextual(pack, Str.Literal("^filename"));
                var F = Filenames.FromText(filenameAsText);
                var description = Str.New();
                uint width = 0, height = 0;
                var formatFound = false;

                // Find image format and dimensions
                var figureFile = BinaryFiles.TryToOpenForReading(session.Module.Foundation, F);
                if (figureFile is not null)
                {
                    var realFormat = Str.Literal("JPEG");
                    formatFound = ImageFiles.GetJpegDimensions(figureFile, out width, out height);
                    BinaryFiles.Close(figureFile);
                    if (formatFound == false)
                    {
                        figureFile = BinaryFiles.TryToOpenForReading(session.Module.Foundation, F);
                        if (figureFile is not null)
                        {
                            realFormat = Str.Literal("PNG");
                            formatFound = ImageFiles.GetPngDimensions(figureFile, out width, out height);
                            BinaryFiles.Close(figureFile);
                        }
                    }
                    if (formatFound == false)
                    {
                        loc.Italic(description, LD, Str.Literal("Index.Elements.Fi.UnknownFormat"));
                    }
                    else
                    {
                        loc.RomanT(description, LD, Str.Literal("Index.Elements.Fi.Format"), realFormat);
                        f.WriteTo(description, ": ");
                        loc.RomanII(description, LD, Str.Literal("Index.Elements.Fi.Dimensions"),
                            unchecked((int)width), unchecked((int)height));
                    }
                }
                else
                {
                    loc.Italic(description, LD, Str.Literal("Index.Elements.Fi.Missing"));
                }

                // Render a table row for the image
                html.FirstHtmlColumn(OUT, ThumbnailWidth + 10);
                if (formatFound == false)
                {
                    html.TagWith(OUT, "img", "border=\"0\" src=\"inform:/doc_images/image_problem.png\"");
                    f.WriteTo(OUT, "&nbsp;");
                }
                else if (countOfDisplayedFigures++ < maxIndexedFigures)
                {
                    html.TagWith(OUT, "img", "border=\"1\" src=\"file://%f\" width=\"%d\" height=\"%d\"",
                        F, ThumbnailWidth, unchecked((int)(ThumbnailWidth * height / width)));
                    f.WriteTo(OUT, "&nbsp;");
                }
                else
                {
                    html.OpenWith(OUT, "div",
                        "class=\"figureindexbox\" style=\"width:%dpx; height:%dpx; border:1px solid;\"",
                        ThumbnailWidth, unchecked((int)(ThumbnailWidth * height / width)));
                    f.WriteTo(OUT, "&nbsp;");
                    html.Close(OUT, "div");
                }

                html.NextHtmlColumn(OUT, 0);
                f.WriteTo(OUT, "%S", Metadata.RequiredTextual(pack, Str.Literal("^name")));
                IndexUtilities.LinkPackage(OUT, pack, session);
                html.Tag(OUT, "br");
                if (Str.Len(description) > 0)
                {
                    f.WriteTo(OUT, "%S", description);
                    html.Tag(OUT, "br");
                }
                loc.RomanTI(description, LD, Str.Literal("Index.Elements.Fi.Resource"),
                    Filenames.GetLeafname(F), unchecked((int)id));
                html.EndHtmlRow(OUT);
            }
        }
        html.EndHtmlTable(OUT);
        if (countOfDisplayedFigures > maxIndexedFigures)
        {
            html.Open(OUT, "p");
            f.WriteTo(OUT, "(");
            loc.RomanII(OUT, LD, Str.Literal("Index.Elements.Fi.ThumbnailLimit"),
                maxIndexedFigures, 10 * maxIndexedFigures);
            f.WriteTo(OUT, ")");
            html.Close(OUT, "p");
        }
    }

    // ------------------------------------------------------------------------
    // Sounds

    private static void IndexSounds(TextStream? OUT, TreeInventory inv, LocalisationDictionary LD,
        IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        html.Open(OUT, "p");
        loc.Bold(OUT, LD, Str.Literal("Index.Elements.Fi.ListOfSounds"));
        html.Close(OUT, "p");
        if (InterNodeList.ArrayLen(inv.SoundNodes) == 0)
        {
            html.Open(OUT, "p");
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.Fi.NoSounds"));
            html.Close(OUT, "p");
            return;
        }

        // Tabulate the sounds
        html.BeginHtmlTable(OUT, null, true, 0, 0, 0, 0, 0);
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.SoundNodes))
        {
            var id = Metadata.ReadNumeric(pack, Str.Literal("^resource_id"));
            var filenameAsText = Metadata.RequiredTextual(pack, Str.Literal("^filename"));
            var F = Filenames.FromText(filenameAsText);
            uint duration = 0, pBitsPerSecond = 0, pChannels = 0, pSampleRate = 0, fsize = 0,
                midiVersion = 0, noTracks = 0;
            bool preview = true, waveformStyle = true;
            var description = Str.New();
            var formatFound = false;

            // Find sound format and duration
            var soundFile = BinaryFiles.TryToOpenForReading(session.Module.Foundation, F);
            if (soundFile is not null)
            {
                var realFormat = Str.Literal("AIFF");
                formatFound = SoundFiles.GetAiffDuration(soundFile, out duration, out pBitsPerSecond,
                    out pChannels, out pSampleRate);
                soundFile.Seek(0, SeekOrigin.End);
                fsize = unchecked((uint)soundFile.Tell());
                BinaryFiles.Close(soundFile);
                if (formatFound == false)
                {
                    soundFile = BinaryFiles.TryToOpenForReading(session.Module.Foundation, F);
                    if (soundFile is not null)
                    {
                        realFormat = Str.Literal("Ogg Vorbis");
                        preview = false;
                        formatFound = SoundFiles.GetOggVorbisDuration(soundFile, out duration,
                            out pBitsPerSecond, out pChannels, out pSampleRate);
                        BinaryFiles.Close(soundFile);
                    }
                }
                if (formatFound == false)
                {
                    soundFile = BinaryFiles.TryToOpenForReading(session.Module.Foundation, F);
                    if (soundFile is not null)
                    {
                        waveformStyle = false;
                        realFormat = Str.Literal("MIDI");
                        preview = true;
                        formatFound = SoundFiles.GetMidiInformation(soundFile, out midiVersion, out noTracks);
                        BinaryFiles.Close(soundFile);
                    }
                }
                if (formatFound == false)
                {
                    loc.Italic(description, LD, Str.Literal("Index.Elements.Fi.UnknownSoundFormat"));
                }
                else if (waveformStyle == false)
                {
                    // Describe sound in MIDI format
                    if (noTracks == 1)
                        loc.RomanIT(description, LD, Str.Literal("Index.Elements.Fi.SoundFormatOneTrack"),
                            unchecked((int)midiVersion), realFormat);
                    else
                        loc.WriteITI(description, LD, Str.Literal("Index.Elements.Fi.SoundFormatMultiTrack"),
                            unchecked((int)midiVersion), realFormat, unchecked((int)noTracks));
                    f.WriteTo(description, " - ");
                    loc.Italic(description, LD, Str.Literal("Index.Elements.Fi.SoundUnsupported"));
                }
                else
                {
                    DescribeWaveform(OUT, description, realFormat, duration, pBitsPerSecond, pChannels,
                        pSampleRate, fsize, LD, session);
                }
            }
            else
            {
                loc.Italic(description, LD, Str.Literal("Index.Elements.Fi.MissingSound"));
            }

            // Render a table row for the sound
            html.FirstHtmlColumn(OUT, ThumbnailWidth + 10);
            if (formatFound == false)
            {
                html.TagWith(OUT, "img", "border=\"0\" src=\"inform:/doc_images/image_problem.png\"");
            }
            else if (preview)
            {
                html.OpenWith(OUT, "embed",
                    "src=\"file://%f\" width=\"%d\" height=\"64\" " +
                    "autostart=\"false\" volume=\"50%%\" mastersound",
                    F, ThumbnailWidth);
                html.Close(OUT, "embed");
            }
            else
            {
                html.TagWith(OUT, "img", "border=\"0\" src=\"inform:/doc_images/sound_okay.png\"");
            }
            f.WriteTo(OUT, "&nbsp;");
            html.NextHtmlColumn(OUT, 0);
            f.WriteTo(OUT, "%S", Metadata.RequiredTextual(pack, Str.Literal("^name")));
            IndexUtilities.LinkPackage(OUT, pack, session);
            html.Tag(OUT, "br");
            if (Str.Len(description) > 0)
            {
                f.WriteTo(OUT, "%S", description);
                html.Tag(OUT, "br");
            }
            loc.RomanTI(description, LD, Str.Literal("Index.Elements.Fi.Resource"),
                Filenames.GetLeafname(F), unchecked((int)id));
            html.EndHtmlRow(OUT);
        }
        html.EndHtmlTable(OUT);
    }

    private static void DescribeWaveform(TextStream? OUT, TextStream description, TextStream realFormat,
        uint duration, uint pBitsPerSecond, uint pChannels, uint pSampleRate, uint fsize,
        LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var loc = session.HtmlModule.Localisation;
        var size = Str.New();
        f.WriteTo(size, "%d.%01dKB", fsize / 1024, (fsize % 1024) / 102);
        loc.RomanTT(description, LD, Str.Literal("Index.Elements.Fi.SoundFile"), size, realFormat);
        int min = unchecked((int)(duration / 6000)), sec = unchecked((int)((duration % 6000) / 100)),
            centisec = unchecked((int)(duration % 100));
        f.WriteTo(description, ": ");
        var seconds = Str.New();
        if (centisec == 0) f.WriteTo(seconds, "%d", sec);
        else f.WriteTo(seconds, "%d.%02d", sec, centisec);
        if (min > 0)
        {
            if (sec > 0 || centisec > 0)
                loc.RomanIT(description, LD, Str.Literal("Index.Elements.Fi.DurationMS"), min, seconds);
            else
                loc.RomanI(description, LD, Str.Literal("Index.Elements.Fi.DurationM"), min);
        }
        else
        {
            loc.RomanT(description, LD, Str.Literal("Index.Elements.Fi.DurationS"), seconds);
        }
        f.WriteTo(description, "<br>");
        var sample = Str.New();
        f.WriteTo(sample, "%d.%01dkHz", pSampleRate / 1000, (pSampleRate % 1000) / 100);
        loc.RomanT(description, LD, Str.Literal("Index.Elements.Fi.Sampled"), sample);
        f.WriteTo(description, " ");
        // Upstream writes "mono" to the page, not to the description
        if (pChannels == 1) loc.Roman(OUT, LD, Str.Literal("Index.Elements.Fi.Mono"));
        else loc.Roman(description, LD, Str.Literal("Index.Elements.Fi.Stereo"));
        f.WriteTo(description, " (");
        var bitrate = Str.New();
        f.WriteTo(bitrate, "%d.%01d", pBitsPerSecond / 1000, (pSampleRate % 1000) / 100);
        loc.RomanT(description, LD, Str.Literal("Index.Elements.Fi.BitRate"), bitrate);
        f.WriteTo(description, ")");
    }

    // ------------------------------------------------------------------------
    // Internal files

    private static void IndexInternalFiles(TextStream? OUT, TreeInventory inv, LocalisationDictionary LD,
        IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        html.Open(OUT, "p");
        loc.Bold(OUT, LD, Str.Literal("Index.Elements.Fi.ListOfInternalFiles"));
        html.Close(OUT, "p");
        if (InterNodeList.ArrayLen(inv.InternalFileNodes) == 0)
        {
            html.Open(OUT, "p");
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.Fi.NoInternalFiles"));
            html.Close(OUT, "p");
            return;
        }

        // Tabulate the internal files
        html.BeginHtmlTable(OUT, null, true, 0, 0, 0, 0, 0);
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.InternalFileNodes))
        {
            var id = Metadata.ReadNumeric(pack, Str.Literal("^resource_id"));
            var filenameAsText = Metadata.RequiredTextual(pack, Str.Literal("^leafname"));
            var F = Filenames.FromText(filenameAsText);
            var format = Metadata.ReadNumeric(pack, Str.Literal("^internal_file_format"));
            var description = Str.New();
            var preview = Str.New();

            // Find internal file preview
            var internalFile = BinaryFiles.TryToOpenForReading(session.Module.Foundation, F);
            if (internalFile is not null)
            {
                switch (format)
                {
                    case InternalTextFileNfsmf:
                        f.WriteTo(description, "%S", filenameAsText);
                        TextualPreview(internalFile, preview, session);
                        break;
                    case InternalBinaryFileNfsmf:
                        f.WriteTo(description, "%S", filenameAsText);
                        BinaryPreview(internalFile, preview, session);
                        break;
                }
                // Upstream never closes this file
                BinaryFiles.Close(internalFile);
            }
            else
            {
                loc.Italic(description, LD, Str.Literal("Index.Elements.Fi.MissingInternalFile"));
            }

            // Render a table row for the internal file
            html.FirstHtmlColumn(OUT, ThumbnailWidth + 10);
            if (Str.Len(description) == 0)
                html.TagWith(OUT, "img", "border=\"0\" src=\"inform:/doc_images/image_problem.png\"");
            else
                html.TagWith(OUT, "img", "border=\"0\" src=\"inform:/doc_images/data.png\"");
            f.WriteTo(OUT, "&nbsp;");
            html.NextHtmlColumn(OUT, 0);
            html.OpenWith(OUT, "p", "class=\"hang\"");
            switch (format)
            {
                case InternalTextFileNfsmf: f.WriteTo(OUT, "(text) "); break;
                case InternalBinaryFileNfsmf: f.WriteTo(OUT, "(binary) "); break;
            }
            f.WriteTo(OUT, "%S", Metadata.RequiredTextual(pack, Str.Literal("^name")));
            IndexUtilities.LinkPackage(OUT, pack, session);
            if (Str.Len(description) > 0)
            {
                html.Tag(OUT, "br");
                f.WriteTo(OUT, "%S", description);
            }
            html.Close(OUT, "p");
            if (Str.Len(preview) > 0)
            {
                html.Open(OUT, "pre");
                var N = Streams.GetIndentation(OUT);
                Streams.SetIndentation(OUT, 0);
                f.WriteTo(OUT, "\n%S", preview);
                Streams.SetIndentation(OUT, N);
                html.Close(OUT, "pre");
                f.WriteTo(OUT, "\n");
            }
            html.Open(OUT, "p");
            loc.RomanTI(description, LD, Str.Literal("Index.Elements.Fi.Resource"),
                Filenames.GetLeafname(F), unchecked((int)id));
            html.Close(OUT, "p");
            html.EndHtmlRow(OUT);
        }
        html.EndHtmlTable(OUT);
    }

    private static void TextualPreview(BinaryFile internalFile, TextStream preview, IndexSession session)
    {
        var f = session.F;
        for (var row = 0; row < 6;)
        {
            var col = 0;
            var lineEnded = false;
            while (BinaryFiles.ReadInt8(internalFile, out var B))
            {
                if (B == 10 || B == 13) { lineEnded = true; break; }
                if (col++ >= 80) { f.WriteTo(preview, "[...]"); lineEnded = true; break; }
                if (B >= 0x20 && B <= 0x7E) f.WriteTo(preview, "%c", B);
                else f.WriteTo(preview, "?");
            }
            if (lineEnded == false) break;
            if (col > 0) row++;
            f.WriteTo(preview, "\n");
        }
    }

    private static void BinaryPreview(BinaryFile internalFile, TextStream preview, IndexSession session)
    {
        var f = session.F;
        for (var row = 0; row < 6; row++)
        {
            var bytes = new uint[16];
            for (var col = 0; col < 16; col++)
            {
                if (!BinaryFiles.ReadInt8(internalFile, out bytes[col]))
                {
                    for (; col < 16; col++) bytes[col] = 256;
                    row = 6; break;
                }
            }
            for (var col = 0; col < 16; col++)
            {
                if (bytes[col] < 256) f.WriteTo(preview, "%02x ", bytes[col]);
                else f.WriteTo(preview, ".. ");
            }
            for (var col = 0; col < 16; col++)
            {
                if (bytes[col] >= 0x20 && bytes[col] <= 0x7E) f.WriteTo(preview, "%c", bytes[col]);
                else f.WriteTo(preview, ".");
            }
            f.WriteTo(preview, "\n");
        }
    }

    // ------------------------------------------------------------------------
    // Files

    private static void IndexFiles(TextStream? OUT, TreeInventory inv, LocalisationDictionary LD,
        IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        html.Open(OUT, "p");
        loc.Bold(OUT, LD, Str.Literal("Index.Elements.Fi.ListOfFiles"));
        html.Close(OUT, "p");
        if (InterNodeList.ArrayLen(inv.FileNodes) == 0)
        {
            html.Open(OUT, "p");
            loc.Roman(OUT, LD, Str.Literal("Index.Elements.Fi.NoFiles"));
            html.Close(OUT, "p");
            return;
        }

        // Tabulate the files
        html.BeginHtmlTable(OUT, null, true, 0, 0, 0, 0, 0);
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.FileNodes))
        {
            html.FirstHtmlColumn(OUT, ThumbnailWidth + 10);
            var isBinary = Metadata.ReadOptionalNumeric(pack, Str.Literal("^is_binary")) != 0;
            if (isBinary)
                html.TagWith(OUT, "img", "border=\"0\" src=\"inform:/doc_images/exf_binary.png\"");
            else
                html.TagWith(OUT, "img", "border=\"0\" src=\"inform:/doc_images/exf_text.png\"");
            f.WriteTo(OUT, "&nbsp;");
            html.NextHtmlColumn(OUT, 0);
            f.WriteTo(OUT, "%S", Metadata.RequiredTextual(pack, Str.Literal("^name")));
            IndexUtilities.LinkPackage(OUT, pack, session);
            html.Tag(OUT, "br");
            if (isBinary)
                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Fi.BinaryFile"),
                    Metadata.RequiredTextual(pack, Str.Literal("^leafname")));
            else
                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Fi.TextFile"),
                    Metadata.RequiredTextual(pack, Str.Literal("^leafname")));
            f.WriteTo(OUT, " - ");
            if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^file_owned")) != 0)
                loc.Roman(OUT, LD, Str.Literal("Index.Elements.Fi.FileOwnedByThis"));
            else if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^file_owned_by_other")) != 0)
                loc.Roman(OUT, LD, Str.Literal("Index.Elements.Fi.FileOwnedByOther"));
            else
                loc.RomanT(OUT, LD, Str.Literal("Index.Elements.Fi.FileOwnedBy"),
                    Metadata.RequiredTextual(pack, Str.Literal("^file_owner")));
            html.EndHtmlRow(OUT);
        }
        html.EndHtmlTable(OUT);
    }
}
