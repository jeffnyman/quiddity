// Part of Quiddity: the knowledge module's loops over inferences.
// Licensed under the Artistic License 2.0.

namespace Quiddity.Compiler.Knowledge;

public static partial class Inferences
{
    /// <summary>
    /// Upstream's <c>KNOWLEDGE_LOOP(inf, infs, type)</c>: the inferences about a subject
    /// (after any diversion) of the given family, in order.
    /// </summary>
    public static IEnumerable<Inference> KnowledgeLoop(CompilerModule cm, InferenceSubject? infs, InferenceFamily? type)
    {
        if (infs is null) yield break;
        var list = InferenceSubjects.GetInferences(cm, InferenceSubjects.Divert(cm, infs));
        if (list is null) yield break;
        for (var i = 0; i < list.Count; i++)
            if (list[i].Family == type) yield return list[i];
    }

    /// <summary>Upstream's <c>POSITIVE_KNOWLEDGE_LOOP</c>: as above, but only those with positive certainty.</summary>
    public static IEnumerable<Inference> PositiveKnowledgeLoop(CompilerModule cm, InferenceSubject? infs, InferenceFamily? type)
    {
        if (infs is null) yield break;
        var list = InferenceSubjects.GetInferences(cm, InferenceSubjects.Divert(cm, infs));
        if (list is null) yield break;
        for (var i = 0; i < list.Count; i++)
            if (list[i].Family == type && list[i].Certainty > 0) yield return list[i];
    }
}
