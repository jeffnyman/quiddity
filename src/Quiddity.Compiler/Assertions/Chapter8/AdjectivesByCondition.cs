// Ported from Inform 7, assertions module: Chapter 8/Adjectives by Condition.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public AdjectiveMeaningFamily? ConditionAmf; // condition_amf
}

/// <summary>
/// Adjectives defined by an Inform 7 condition, such as "Definition: a container is
/// roomy if its carrying capacity is greater than 10" (upstream's <c>AdjectivesByCondition::</c>).
/// </summary>
public static partial class AdjectivesByCondition
{
    public static void Start(CompilerModule cm)
    {
        var f = AdjectiveMeanings.NewFamily(cm, 7)!;
        cm.Assertions.ConditionAmf = f;
        f.Methods!.Add(AssertionsModule.GenerateInSupportFunctionAdjmMtid,
            (AdjmGenerateInSupportFunction)RTAdjectives.SupportForI7Condition);
        f.Methods.Add(AssertionsModule.ClaimDefinitionSentenceAdjmMtid, (AdjmClaimDefinition)ClaimDefinition);
    }

    public static int ClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result,
        ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW)
    {
        if (sense == 0) return 0;
        var def = AdjectivalDefinitionFamily.NewDefinition(cm, q)!;
        var am = AdjectiveMeanings.New(cm, cm.Assertions.ConditionAmf, def, Node.GetText(q));
        def.ConditionToMatch = CONW;
        def.Format = sense;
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
