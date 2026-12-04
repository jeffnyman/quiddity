// Ported from Inform 7, inblorb: Chapter 3/Links and Auxiliary Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.InblorbTool;

/// <summary>Auxiliary files released for the player, and links to them (upstream's <c>Links::</c>).</summary>
public sealed partial class InblorbTool
{
    private sealed class AuxiliaryFile
    {
        public Filename? FullFilename;
        public TextStream AuxLeafname = null!;
        public TextStream AuxSubfolder = null!;
        public TextStream Description = null!;
        public TextStream Format = null!;
    }

    private readonly List<AuxiliaryFile> auxiliaryFiles = [];

    /// <summary>
    /// Registers an auxiliary file. Its format is its lower-cased extension; a name with no
    /// extension is a mini-website in a subfolder, whose format is <c>link</c>.
    /// </summary>
    private void CreateAuxiliaryFile(TextStream fn, TextStream description, TextStream subfolder)
    {
        var aux = new AuxiliaryFile
        {
            Description = Str.Duplicate(description),
            AuxSubfolder = Str.Duplicate(subfolder),
        };
        auxiliaryFiles.Add(aux);
        var ext = Str.New();
        GetExtensionFromTextualFilename(ext, fn);
        var leaf = Str.New();
        GetLeafnameFromTextualFilename(leaf, fn);
        if (Str.GetFirstChar(ext) == '.')
        {
            aux.FullFilename = Filenames.FromText(fn);
            aux.Format = Str.Duplicate(ext);
            Str.DeleteFirstCharacter(aux.Format);
            for (var i = 0; i < Str.Len(aux.Format); i++)
                Str.PutAt(aux.Format, i, Characters.ToLower(Str.GetAt(aux.Format, i)));
        }
        else
        {
            aux.FullFilename = null;
            aux.Format = Str.Literal("link");
        }
        aux.AuxLeafname = Str.Duplicate(leaf);

        f.Print("! Auxiliary file: <%S> = <%S>\n", fn, description);
    }

    private static void GetExtensionFromTextualFilename(TextStream OUT, TextStream filename)
    {
        var i = Str.Len(filename) - 1;
        while (i >= 0 && (Str.GetAt(filename, i) == '.' || Str.GetAt(filename, i) == ' ')) i--;
        while (i >= 0 && Str.GetAt(filename, i) != '.' && !Platform.IsFolderSeparator(Str.GetAt(filename, i))) i--;
        if (i < 0 || Platform.IsFolderSeparator(Str.GetAt(filename, i))) return;
        Str.CopyTail(OUT, filename, i);
    }

    private static void GetLeafnameFromTextualFilename(TextStream OUT, TextStream filename)
    {
        var i = Str.Len(filename) - 1;
        while (i >= 0 && !Platform.IsFolderSeparator(Str.GetAt(filename, i))) i--;
        Str.CopyTail(OUT, filename, i + 1);
    }

    /// <summary>What [AUXILIARY] becomes: links to the auxiliary files and released resources.</summary>
    private void ExpandAuxiliaryVariable(TextStream? OUT)
    {
        foreach (var aux in auxiliaryFiles)
        {
            if (!Str.EqWideString(aux.Description, "--"))
            {
                f.WriteTo(OUT, "<li>");
                DownloadLink(OUT, aux.Description, aux.FullFilename, aux.AuxLeafname, aux.Format);
                f.WriteTo(OUT, "</li>");
            }
        }
        AddLinksToRequestedResources(OUT);
    }

    /// <summary>What [DOWNLOAD] becomes: a link to the story file.</summary>
    private void ExpandDownloadVariable(TextStream? OUT)
    {
        var eventualBlorbLocation = Filenames.In(releaseFolder, PlaceholdersRead(Str.Literal("STORYFILE")));
        DownloadLink(OUT, Str.Literal("Story File"), eventualBlorbLocation,
            PlaceholdersRead(Str.Literal("STORYFILE")), Str.Literal("Blorb"));
    }

    private void DownloadLink(TextStream? OUT, TextStream? desc, Filename? F, TextStream? relativeUrl, TextStream? form)
    {
        var sizeUp = true;
        if (Str.EqWideString(form, "link")) sizeUp = false;
        f.WriteTo(OUT, "<a href=\"%S\">%S</a> ", relativeUrl, desc);
        OpenStyle(OUT, "filetype");
        f.WriteTo(OUT, "(%S", form);
        if (sizeUp)
        {
            long size;
            if (Str.EqWideString(desc, "Story File")) size = blorbFileSize;
            else size = F is null ? -1 : BinaryFiles.Size(f, F);
            if (size != -1L)
            {
                // Round down to the nearest KB, MB, GB, TB or byte, as appropriate
                var units = Str.Literal("&nbsp;bytes");
                long remainder = 0;
                if (size > 1024L) { remainder = size % 1024L; size /= 1024L; units = Str.Literal("KB"); }
                if (size > 1024L) { remainder = size % 1024L; size /= 1024L; units = Str.Literal("MB"); }
                if (size > 1024L) { remainder = size % 1024L; size /= 1024L; units = Str.Literal("GB"); }
                if (size > 1024L) { remainder = size % 1024L; size /= 1024L; units = Str.Literal("TB"); }
                f.WriteTo(OUT, ",&nbsp;%d", (int)size);
                if (size < 100L && remainder >= 103L) f.WriteTo(OUT, ".%d", (int)(remainder / 103L));
                f.WriteTo(OUT, "%S", units);
            }
        }
        f.WriteTo(OUT, ")");
        CloseStyle(OUT, "filetype");
    }

    /// <summary>What [COVER] becomes: the thumbnail cover image, linked to the full-size one.</summary>
    private void ExpandCoverVariable(TextStream? OUT)
    {
        if (coverExists)
        {
            var format = coverIsInJpegFormat ? "jpg" : "png";
            var altText = Str.New();
            var alt = AltTextFor(1);
            if (alt is not null) f.WriteTo(altText, "%s", alt);
            if (Str.Len(altText) == 0) f.WriteTo(altText, "Cover art");
            f.WriteTo(OUT, "<a href=\"Cover.%s\"><img src=\"Small Cover.%s\" alt=\"%S\" border=\"1\" width=\"120px\"></a>",
                format, format, altText);
        }
    }

    /// <summary>Asks for the auxiliary files (but not mini-websites) to be copied into the release.</summary>
    private void RequestCopyOfAuxiliaries()
    {
        foreach (var aux in auxiliaryFiles)
        {
            if (Str.Ne(aux.Format, Str.Literal("link")))
            {
                if (verboseMode)
                    f.Print("! COPY <%f> as <%S>\n", aux.FullFilename, aux.AuxLeafname);
                var asText = Str.New();
                f.WriteTo(asText, "%f", aux.FullFilename);
                RequestCopy(asText, aux.AuxLeafname, aux.AuxSubfolder);
            }
        }
    }
}
