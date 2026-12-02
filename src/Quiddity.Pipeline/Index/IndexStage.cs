// Ported from Inform 7, inter/index-module: Chapter 1/Index Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>
/// The <c>index</c> stage, which generates the index of an Inform project (upstream's
/// <c>IndexStage::</c>). It needs the project, which only the supervisor module knows
/// about, so in the <c>inter</c> tool it does nothing.
/// </summary>
public static class IndexStage
{
    public const int IndexRequiredBit = 1;
    public const int ExtensionsIndexRequiredBit = 2;
    public const int EpsMapRequiredBit = 4;

    public static void CreatePipelineStage(PipelineModule m) =>
        ParsingPipelines.NewStage(m, "index", Run, ParsingPipelines.NoStageArg, false);

    public static bool Run(PipelineStep step)
    {
        step.Pipeline.Module.Index?.RunStage?.Invoke(step);
        return true;
    }

    /// <summary>
    /// Opens an indexing session for a project's tree, localised to the language of
    /// its index (upstream's <c>IndexStage::index_session_for</c>, which the supervisor
    /// module provides): the English localisation is read first, if that is a different
    /// language, so that it supplies any text the other lacks. The supervisor knows where
    /// the languages' <c>Index.txt</c> files are, so it passes them.
    /// </summary>
    public static IndexSession IndexSessionFor(IndexModule m, InterTree I, Filename? englishIndexText,
        Filename languageIndexText)
    {
        var session = Indexing.OpenSession(m, I);
        if (englishIndexText is not null) Indexing.Localise(session, englishIndexText);
        Indexing.Localise(session, languageIndexText);
        return session;
    }
}
