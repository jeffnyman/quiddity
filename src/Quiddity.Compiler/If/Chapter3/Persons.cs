// Ported from Inform 7, if module: Chapter 3/Persons.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public static partial class PLPersons
{
    public static void Start(CompilerModule cm) =>
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug, (Func<CompilerModule, int, int>)IFCompleteModel);

    public static int IFCompleteModel(CompilerModule cm, int stage)
    {
        if ((stage == KnowledgeModule.WorldStageIii) && (cm.If.KPerson is not null))
        {
            var pAnimate = EitherOrProperties.NewNameless(cm, Str.Literal("animate"));
            var pBefore = ValueProperties.NewNameless(cm, Str.Literal("before"), cm.Kinds.KValue);
            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
                if (Instances.OfKind(cm, I, cm.If.KPerson) != 0)
                {
                    EitherOrProperties.Assert(cm,
                        pAnimate, Instances.AsSubject(cm, I), 1, Certainty.CertainCe);
                    ValueProperties.Assert(cm, pBefore, Instances.AsSubject(cm, I),
                        Rvalues.FromIname(cm, Hierarchy.Find(cm, RuntimeModule.NullHl)), Certainty.CertainCe);
                }
        }
        return 0;
    }
}
