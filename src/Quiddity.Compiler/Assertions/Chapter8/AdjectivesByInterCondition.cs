// Ported from Inform 7, assertions module: Chapter 8/Adjectives by Inter Condition.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public AdjectiveMeaningFamily? InterConditionAmf; // inter_condition_amf
}

public sealed partial class AssertionsNonterminals
{
    /// <summary>
    /// <c>&lt;inform6-condition-adjective-definition&gt;</c> ::=
    /// i6/inter condition &lt;quoted-text-without-subs&gt; says so ( ... )
    /// </summary>
    private int Inform6ConditionAdjectiveDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

/// <summary>
/// Adjectives defined by a raw Inter (or Inform 6) condition (upstream's
/// <c>AdjectivesByInterCondition::</c>).
/// </summary>
public static partial class AdjectivesByInterCondition
{
    public static void Start(CompilerModule cm)
    {
        var f = AdjectiveMeanings.NewFamily(cm, 4)!;
        cm.Assertions.InterConditionAmf = f;
        f.Methods!.Add(AssertionsModule.ClaimDefinitionSentenceAdjmMtid, (AdjmClaimDefinition)ClaimDefinition);
    }

    public static int ClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result,
        ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW)
    {
        if (sense != 1) return 0;
        if (Wordings.Nonempty(CALLW)) return 0;
        var nt = cm.Assertions.Nonterminals.Inform6ConditionAdjectiveDefinition;
        if (cm.Words.Preform.ParseNtAgainstWordRange(nt, CONW) == 0) return 0;
        var textWn = cm.Words.Nonterminals.MostRecentResult;
        var IN = nt.GetRW(1);

        var def = AdjectivalDefinitionFamily.NewDefinition(cm, q)!;
        var am = AdjectiveMeanings.New(cm, cm.Assertions.InterConditionAmf, def, IN);
        def.AmOfDef = am;
        var adj = Adjectives.Declare(cm.Linguistics, AW, null);
        AdjectiveAmbiguity.AddMeaningToAdjective(cm, am, adj);
        AdjectiveMeaningDomains.SetFromText(cm, am, DNW);
        RTAdjectives.SetSchemasForRawInterCondition(cm, am, textWn);
        result = am;
        return 1;
    }
}
