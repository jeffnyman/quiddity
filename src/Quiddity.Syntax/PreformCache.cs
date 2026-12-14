// Ported from Inform 7, syntax module: Chapter 2/Simple Preform Cache.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Syntax;

/// <summary>One remembered parse (upstream's <c>expression_cache_entry</c>).</summary>
public struct ExpressionCacheEntry
{
    /// <summary>The word range whose parsing this is.</summary>
    public Wording CachedQuery;

    /// <summary>The result (quite possibly an UNKNOWN node).</summary>
    public ParseNode? CachedResult;
}

/// <summary>A ring buffer of remembered parses for one context (upstream's <c>expression_cache</c>).</summary>
public sealed class ExpressionCache
{
    public ExpressionCacheEntry[] PeCache { get; } = new ExpressionCacheEntry[PreformCache.MaximumCacheSize];

    /// <summary>The number of entries used, 0 to <see cref="PreformCache.MaximumCacheSize"/>.</summary>
    public int PeCacheSize;

    /// <summary>The next write position, 0 to <see cref="PeCacheSize"/> minus 1.</summary>
    public int PeCachePosn;
}

/// <summary>
/// A cache for repeated Preform parses of the same text by nonterminals whose results
/// are parse nodes (upstream's <c>PreformCache::</c>). Its state is on the module
/// (<see cref="SyntaxModule.ContextualCache"/>).
/// </summary>
public static class PreformCache
{
    /// <summary>Upstream's <c>MAXIMUM_CACHE_SIZE</c>.</summary>
    public const int MaximumCacheSize = 20;

    /// <summary>Upstream's <c>NUMBER_OF_CACHED_NONTERMINALS</c>.</summary>
    public const int NumberOfCachedNonterminals = 5;

    /// <summary>Parses <paramref name="wd"/> with <paramref name="nt"/> in one of the cached contexts.</summary>
    public static ParseNode? Parse(SyntaxModule m, Wording wd, int context, Nonterminal nt)
    {
        if (Wordings.Empty(wd)) return NotFound(m, wd);
        if (context < 0 || context >= NumberOfCachedNonterminals)
            InternalErrorException.Raise("bad expression parsing context", "services/syntax-module/Chapter 2/Simple Preform Cache.w", 35);

        var ec = m.ContextualCache[context];
        if (!m.ExpressionCacheHasBeenUsed)
        {
            WarnOfChanges(m);
            m.ExpressionCacheHasBeenUsed = true;
        }
        for (var i = 0; i < ec.PeCacheSize; i++)
            if (Wordings.Eq(wd, ec.PeCache[i].CachedQuery))
                return ec.PeCache[i].CachedResult;

        var unwanted = 0;
        object? result = null;
        ParseNode? spec;
        var preform = m.Words.Preform;
        var plm = preform.PreformLookaheadMode;
        preform.PreformLookaheadMode = false;
        if (preform.ParseNtAgainstWordRange(nt, wd, ref unwanted, ref result) != 0)
        {
            spec = (ParseNode?)result;
            if (Wordings.Empty(Node.GetText(spec))) Node.SetText(spec, wd);
        }
        else spec = NotFound(m, wd);
        preform.PreformLookaheadMode = plm;

        ec.PeCache[ec.PeCachePosn].CachedQuery = wd;
        ec.PeCache[ec.PeCachePosn].CachedResult = spec;
        ec.PeCachePosn++;
        if (ec.PeCacheSize < MaximumCacheSize) ec.PeCacheSize++;
        if (ec.PeCachePosn == MaximumCacheSize) ec.PeCachePosn = 0;

        VerifyTree.VerifyStructureFrom(m, spec);

        return spec;
    }

    /// <summary>The result of a failed parse: in Inform, an UNKNOWN specification (upstream's <c>UNKNOWN_PREFORM_RESULT_SYNTAX_CALLBACK</c>).</summary>
    public static ParseNode? NotFound(SyntaxModule m, Wording wd) => m.UnknownPreformResult?.Invoke(wd);

    /// <summary>Empties every cache: called whenever names are defined or undefined.</summary>
    public static void WarnOfChanges(SyntaxModule m)
    {
        for (var i = 0; i < NumberOfCachedNonterminals; i++)
        {
            m.ContextualCache[i].PeCacheSize = 0;
            m.ContextualCache[i].PeCachePosn = 0;
        }
    }
}
