// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity;

/// <summary>
/// How far a run has got, as reported to an <see cref="IProgress{T}"/> given to
/// <see cref="CompilationContext.Compile"/> or <see cref="CompilationContext.Build"/>.
/// </summary>
/// <param name="Stage">
/// What the run is doing: one of the compiler's stages (<c>Reading text</c>, <c>Analysing
/// sentences</c>, <c>Drawing inferences</c>, <c>Binding rulebooks</c>, <c>Generating
/// code</c>, then <c>Finishing work</c>), as upstream's <c>-progress</c> prints them; or,
/// in a build, a tool beginning its work (<c>Compiling the kit WorldModelKit</c>,
/// <c>Translating the source text</c>, <c>Compiling the Inform 6 code</c>, <c>Binding
/// the Blorb</c>).
/// </param>
/// <param name="Percent">
/// How much of the translation of the source text is done, from 0 to 100, for the
/// compiler's stages; null for the other tools of a build, which do not measure it.
/// </param>
public sealed record CompilationProgress(string Stage, int? Percent);
