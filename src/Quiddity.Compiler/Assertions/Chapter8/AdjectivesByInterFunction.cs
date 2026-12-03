// Ported from Inform 7, assertions module: Chapter 8/Adjectives by Inter Function.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public AdjectiveMeaningFamily? InterRoutineAmf; // inter_routine_amf
}

public sealed partial class AssertionsNonterminals
{
    /// <summary>
    /// <c>&lt;inform6-routine-adjective-definition&gt;</c> ::=
    /// i6/inter routine/function {&lt;quoted-text-without-subs&gt;} says so ( ... ) |
    /// i6/inter routine/function {&lt;quoted-text-without-subs&gt;} makes it so ( ... )
    /// </summary>
    private int Inform6RoutineAdjectiveDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; break;
            case 1: x = 1; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

/// <summary>
/// Adjectives defined by a raw Inter (or Inform 6) function (upstream's
/// <c>AdjectivesByInterFunction::</c>).
/// </summary>
public static partial class AdjectivesByInterFunction
{
    public static void Start(CompilerModule cm)
    {
        var f = AdjectiveMeanings.NewFamily(cm, 5)!;
        cm.Assertions.InterRoutineAmf = f;
        f.Methods!.Add(AssertionsModule.ClaimDefinitionSentenceAdjmMtid, (AdjmClaimDefinition)ClaimDefinition);
    }

    public static int IsByInterFunction(CompilerModule cm, AdjectiveMeaning? am)
    {
        if ((am is not null) && (am.Family == cm.Assertions.InterRoutineAmf)) return 1;
        return 0;
    }

    public static int ClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result,
        ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW)
    {
        int setting;
        Wording EW, RW;
        var nt = cm.Assertions.Nonterminals.Inform6RoutineAdjectiveDefinition;
        if (cm.Words.Preform.ParseNtAgainstWordRange(nt, CONW) != 0)
        {
            setting = cm.Words.Nonterminals.MostRecentResult;
            RW = nt.GetRW(1);
            EW = nt.GetRW(2);
        }
        else return 0;

        if (sense != 1) return 0;
        if (Wordings.Nonempty(CALLW)) return 0;

        var def = AdjectivalDefinitionFamily.NewDefinition(cm, q)!;
        var am = AdjectiveMeanings.New(cm, cm.Assertions.InterRoutineAmf, def, EW);
        def.AmOfDef = am;
        var adj = Adjectives.Declare(cm.Linguistics, AW, null);
        AdjectiveAmbiguity.AddMeaningToAdjective(cm, am, adj);
        AdjectiveMeaningDomains.SetFromText(cm, am, DNW);
        RTAdjectives.SetSchemasForRawInterFunction(cm, am, RW, setting);
        result = am;
        return 1;
    }
}
