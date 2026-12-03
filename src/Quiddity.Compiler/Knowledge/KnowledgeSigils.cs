// Part of Quiddity: the sigils of the knowledge module's problem messages.
// Licensed under the Artistic License 2.0.

namespace Quiddity.Compiler.Knowledge;

/// <summary>
/// Upstream's <c>_p_(X)</c> in the knowledge module: the sigil <c>X</c>, with the
/// <c>.w</c> file and line which upstream's <c>__FILE__</c> and <c>__LINE__</c> give.
/// </summary>
internal static class KnowledgeSigils
{
    public static Sigil P(string name, string section, int line) =>
        new(name, "inform7/knowledge-module/" + section, line);
}
