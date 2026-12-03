// Part of Quiddity: the sigils of the if module's problem messages about actions.
// Licensed under the Artistic License 2.0.

namespace Quiddity.Compiler.If;

/// <summary>
/// Upstream's <c>_p_(X)</c> in the if module's Chapter 4: the sigil <c>X</c>, with the
/// <c>.w</c> file and line which upstream's <c>__FILE__</c> and <c>__LINE__</c> give.
/// </summary>
internal static class ActionsSigils
{
    public static Sigil P(string name, string section, int line) =>
        new(name, "inform7/if-module/Chapter 4/" + section, line);
}
