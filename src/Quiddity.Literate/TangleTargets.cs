// Ported from inweb, literate module: Chapter 4/Tangle Targets.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>A program tangled from (part of) a web (upstream's <c>tangle_target</c>).</summary>
public sealed class TangleTarget
{
    /// <summary>The language common to the entire contents.</summary>
    public ProgrammingLanguage? TangleLanguage;

    /// <summary>A table of identifiable names in this program.</summary>
    public HashTable Symbols = new();
}

/// <summary>
/// Tangle targets (upstream's <c>TangleTargets::</c>): most webs tangle to just one program,
/// but sections can be marked as independent targets in other languages. The iterators
/// stand in for upstream's <c>LOOP_OVER_TARGET_SECTIONS</c> and related macros.
/// </summary>
public static class TangleTargets
{
    public static TangleTarget Add(LsWeb w, ProgrammingLanguage? language)
    {
        var tt = new TangleTarget { TangleLanguage = language };
        ReservedWords.InitialiseHashTable(tt.Symbols);
        w.TangleTargets.Add(tt);
        return tt;
    }

    /// <summary>The first target in a web, which is always the one for the main program.</summary>
    public static TangleTarget PrimaryTarget(LsWeb? w)
    {
        if (w is null) throw new InternalErrorException("no such web");
        if (w.TangleTargets.Count == 0) Add(w, WebStructure.WebLanguage(w));
        return w.TangleTargets[0];
    }

    public static TangleTarget AdHocTarget(ProgrammingLanguage? language)
    {
        var tt = new TangleTarget { TangleLanguage = language };
        ReservedWords.InitialiseHashTable(tt.Symbols);
        return tt;
    }

    public static TangleTarget OfSection(LsSection s)
    {
        if (s.SectTarget is null)
        {
            var w = s.OwningChapter.OwningWeb;
            if (s.IsIndependentTarget)
                s.SectTarget = Add(w, WebStructure.SectionLanguage(s));
            else
                s.SectTarget = PrimaryTarget(w);
        }
        return s.SectTarget;
    }

    /// <summary>Upstream's <c>LOOP_OVER_TARGET_SECTIONS</c>: every section in the target, or in the web if it is null.</summary>
    public static IEnumerable<(LsChapter C, LsSection S)> TargetSections(LsWeb w, TangleTarget? t)
    {
        foreach (var c in w.Chapters)
            foreach (var s in c.Sections)
                if ((t is null) || (OfSection(s) == t))
                    yield return (c, s);
    }

    /// <summary>Upstream's <c>LOOP_OVER_TARGET_CHUNKS</c>.</summary>
    public static IEnumerable<(LsSection S, LsParagraph Par, LsChunk Chunk)> TargetChunks(LsWeb w, TangleTarget? t)
    {
        foreach (var (_, s) in TargetSections(w, t))
            for (var par = s.LiterateSource.FirstPar; par is not null; par = par.NextPar)
                for (var chunk = par.FirstChunk; chunk is not null; chunk = chunk.NextChunk)
                    yield return (s, par, chunk);
    }

    /// <summary>Upstream's <c>LOOP_WITHIN_CODE</c>: every line of code, except in file holons.</summary>
    public static IEnumerable<(LsSection S, LsParagraph Par, LsChunk Chunk, LsLine Lst)> WithinCode(LsWeb w, TangleTarget? t)
    {
        foreach (var (s, par, chunk) in TargetChunks(w, t))
            if (LiterateSource.IsCodeChunk(chunk) && ((chunk.Holon is null) || (chunk.Holon.FileForm == false)))
                for (var lst = chunk.FirstLine; lst is not null; lst = lst.NextLine)
                    yield return (s, par, chunk, lst);
    }

    /// <summary>Upstream's <c>LOOP_WITHIN_CODE_AND_DEFINITIONS</c>.</summary>
    public static IEnumerable<(LsSection S, LsParagraph Par, LsChunk Chunk, LsLine Lst)> WithinCodeAndDefinitions(LsWeb w,
        TangleTarget? t)
    {
        foreach (var (s, par, chunk) in TargetChunks(w, t))
            if ((LiterateSource.IsCodeChunk(chunk) && ((chunk.Holon is null) || (chunk.Holon.FileForm == false))) ||
                (chunk.ChunkType == LiterateSource.DefinitionChunk))
                for (var lst = chunk.FirstLine; lst is not null; lst = lst.NextLine)
                    yield return (s, par, chunk, lst);
    }
}
