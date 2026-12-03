// Ported from Inform 7, assertions module: Chapter 8/Adjectives by Phrase.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public AdjectiveMeaningFamily? PhraseAmf; // phrase_amf
}

/// <summary>
/// Adjectives defined by an Inform 7 phrase, as in "Definition: a container is roomy:
/// ..." (upstream's <c>AdjectivesByPhrase::</c>).
/// </summary>
public static partial class AdjectivesByPhrase
{
    public static void Start(CompilerModule cm)
    {
        var f = AdjectiveMeanings.NewFamily(cm, 6)!;
        cm.Assertions.PhraseAmf = f;
        f.Methods!.Add(AssertionsModule.ClaimDefinitionSentenceAdjmMtid, (AdjmClaimDefinition)ClaimDefinition);
    }

    public static int IsDefinedByPhrase(CompilerModule cm, AdjectiveMeaning? am)
    {
        if ((am is not null) && (am.Family == cm.Assertions.PhraseAmf)) return 1;
        return 0;
    }

    public static void DefineAdjectiveByPhrase(CompilerModule cm, ParseNode? p, IdBody? idb, ref Wording CW, ref Kind? K)
    {
        CW = Wordings.EmptyWording; K = cm.Kinds.KObject;
        if (idb is null) return;
        if (Node.Is(p!.Next, (uint)CoreModule.DefnContNt)) p = p.Next;
        foreach (var def in cm.Foundation.Memory.LoopOver<Definition>())
            if ((def.Node == p) &&
                (IsDefinedByPhrase(cm, def.AmOfDef) != 0))
            {
                RTAdjectives.SetSchemasForI7Phrase(cm, def.AmOfDef, idb);
                CW = def.DomainCalling;
                AdjectiveMeaningDomains.DetermineIfPossible(cm, def.AmOfDef);
                K = AdjectiveMeaningDomains.GetKind(cm, def.AmOfDef);
                if ((K is null) || (KindsBehaviour.IsObject(cm.Kinds, K))) K = cm.Kinds.KObject;
                return;
            }
    }

    public static int ClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result,
        ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW)
    {
        if (sense != 0) return 0;
        var def = AdjectivalDefinitionFamily.NewDefinition(cm, q)!;
        var am = AdjectiveMeanings.New(cm, cm.Assertions.PhraseAmf, def, Node.GetText(q));
        def.DomainCalling = CALLW;
        def.AmOfDef = am;
        var adj = Adjectives.Declare(cm.Linguistics, AW, null);
        AdjectiveAmbiguity.AddMeaningToAdjective(cm, am, adj);
        AdjectiveMeanings.PerformTaskViaFunction(cm, am, BinaryPredicateFamilies.TestAtomTask);
        AdjectiveMeaningDomains.SetFromText(cm, am, DNW);
        result = am;
        return 1;
    }
}
