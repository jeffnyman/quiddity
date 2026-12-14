// Ported from Inform 7, assertions module: Chapter 2/Booting Verbs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int EqualityRelationName = 0; // EQUALITY_RELATION_NAME
    public const int UniversalRelationName = 1; // UNIVERSAL_RELATION_NAME
    public const int MeaningRelationName = 2; // MEANING_RELATION_NAME
    public const int EmptyRelationName = 3; // EMPTY_RELATION_NAME
    public const int ProvisionRelationName = 4; // PROVISION_RELATION_NAME
    public const int GeRelationName = 5; // GE_RELATION_NAME
    public const int GtRelationName = 6; // GT_RELATION_NAME
    public const int LeRelationName = 7; // LE_RELATION_NAME
    public const int LtRelationName = 8; // LT_RELATION_NAME
    public const int AdjacencyRelationName = 9; // ADJACENCY_RELATION_NAME
    public const int RegionalContainmentRelationName = 10; // REGIONAL_CONTAINMENT_RELATION_NAME
    public const int ContainmentRelationName = 11; // CONTAINMENT_RELATION_NAME
    public const int SupportRelationName = 12; // SUPPORT_RELATION_NAME
    public const int IncorporationRelationName = 13; // INCORPORATION_RELATION_NAME
    public const int CarryingRelationName = 14; // CARRYING_RELATION_NAME
    public const int HoldingRelationName = 15; // HOLDING_RELATION_NAME
    public const int WearingRelationName = 16; // WEARING_RELATION_NAME
    public const int PossessionRelationName = 17; // POSSESSION_RELATION_NAME
    public const int VisibilityRelationName = 18; // VISIBILITY_RELATION_NAME
    public const int AudibilityRelationName = 19; // AUDIBILITY_RELATION_NAME
    public const int TouchabilityRelationName = 20; // TOUCHABILITY_RELATION_NAME
    public const int ConcealmentRelationName = 21; // CONCEALMENT_RELATION_NAME
    public const int EnclosureRelationName = 22; // ENCLOSURE_RELATION_NAME
    public const int RoomContainmentRelationName = 23; // ROOM_CONTAINMENT_RELATION_NAME
    public const int DialogueContainmentRelationName = 24; // DIALOGUE_CONTAINMENT_RELATION_NAME

    /// <summary>The special meaning functions handed to the linguistics module, one per method.</summary>
    internal Dictionary<System.Reflection.MethodInfo, SpecialMeaningFn> SmfDelegates { get; } = [];
}

/// <summary>The shape of the compiler's special meaning functions (upstream's <c>*_SMF</c>).</summary>
public delegate int CompilerSmf(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs);

public sealed partial class AssertionsNonterminals
{
    private int BootstrapVerbC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int RelationNamesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class BootVerbs
{
    /// <summary>
    /// The linguistics module's form of a special meaning function. Upstream compares
    /// these by address (<c>SpecialMeanings::is</c>), so each function of the compiler
    /// is given exactly one delegate, made the first time it is asked for.
    /// </summary>
    public static SpecialMeaningFn Smf(CompilerModule cm, CompilerSmf f)
    {
        var d = cm.Assertions.SmfDelegates;
        if (!d.TryGetValue(f.Method, out var fn))
        {
            fn = (task, v, nps) => f(cm, task, v, nps);
            d[f.Method] = fn;
        }
        return fn;
    }

    /// <summary>Upstream's <c>SpecialMeanings::declare</c> with a function of the compiler.</summary>
    public static SpecialMeaningHolder Declare(CompilerModule cm, CompilerSmf f, string name, int p) =>
        SpecialMeanings.Declare(cm.Linguistics, Smf(cm, f), Str.Literal(name), p);

    public static void MakeBuiltIn(CompilerModule cm)
    {
        Verb toMean;
        SpecialMeaningHolder meaningOfMean;
        // Declare the special meanings
        Declare(cm, RelationRequests.NewRelationSMF, "new-relation", 1);
        Declare(cm, RulePlacement.SubstitutesForSMF, "rule-substitutes-for", 1);
        Declare(cm, RulePlacement.DoesNothingSMF, "rule-does-nothing", 1);
        Declare(cm, RulePlacement.DoesNothingIfSMF, "rule-does-nothing-if", 1);
        Declare(cm, RulePlacement.DoesNothingUnlessSMF, "rule-does-nothing-unless", 1);
        Declare(cm, Translations.TranslatesIntoUnicodeAsSMF, "translates-into-unicode", 1);
        Declare(cm, Translations.TranslatesIntoInterAsSMF, "translates-into-i6", 1);
        Declare(cm, Translations.DefinedByInterAsSMF, "defined-by-inter", 1);
        Declare(cm, Translations.AccessibleToInterAsSMF, "accessible-to-inter", 1);
        Declare(cm, Translations.TranslatesIntoLanguageAsSMF, "translates-into-language", 1);

        Declare(cm, TestRequests.TestWithSMF, "test-with", 1);

        Declare(cm, NewVerbRequests.NewVerbSMF, "new-verb", 2);
        Declare(cm, Plurals.PluralSMF, "new-plural", 2);
        Declare(cm, ActivityRequests.NewActivitySMF, "new-activity", 2);
        Declare(cm, NewAdjectiveRequests.NewAdjectiveSMF, "new-adjective", 2);
        Declare(cm, NewPropertyRequests.EitherSMF, "new-either-or", 2);
        Declare(cm, DefineByTable.DefinedBySMF, "defined-by-table", 2);
        Declare(cm, RulePlacement.ListedInSMF, "rule-listed-in", 2);
        Declare(cm, NewPropertyRequests.OptionalEitherSMF, "can-be", 2);

        meaningOfMean = Declare(cm, NewVerbRequests.VerbMeansSMF, "verb-means", 3);

        Declare(cm, LPRequests.SpecifiesSMF, "specifies-notation", 4);
        Declare(cm, NewUseOptions.UseTranslatesAsSMF, "use-translates", 4);
        Declare(cm, UseOptions.UseSMF, "use", 4);
        Declare(cm, SentencesDLRs.IncludeInSMF, "include-in", 4);
        Declare(cm, SentencesDLRs.OmitFromSMF, "omit-from", 4);
        Declare(cm, LicenceDeclaration.LicenceSMF, "declares-licence", 4);

        PluginCalls.MakeSpecialMeanings(cm);

        // Create the verbs to be and to mean
        var nt = cm.Assertions.Nonterminals.BootstrapVerb;
        var infinitive = PreformUtilities.WordingOf(nt, 0);
        var vc = Conjugation.Conjugate(cm.Inflections, infinitive, DefaultLanguage.Get(cm.Inflections, null));
        var toBe = Verbs.NewVerb(cm.Linguistics, vc, true);
        vc.VcConjugates = toBe;
        VerbUsages.RegisterAllUsagesOfVerb(cm.Linguistics, toBe, false, 2, null);

        infinitive = PreformUtilities.WordingOf(nt, 1);
        vc = Conjugation.Conjugate(cm.Inflections, infinitive, DefaultLanguage.Get(cm.Inflections, null));
        toMean = Verbs.NewVerb(cm.Linguistics, vc, false);
        vc.VcConjugates = toMean;
        VerbUsages.RegisterAllUsagesOfVerb(cm.Linguistics, toMean, false, 3, null);

        // Give the verb to mean its special meaning
        if (toMean is null || meaningOfMean is null) InternalErrorException.Raise("could not make to mean", "inform7/assertions-module/Chapter 2/Booting Verbs.w", 146);
        Verbs.AddForm(cm.Linguistics, toMean, null, null, VerbMeanings.Special(cm.Linguistics, meaningOfMean), Verbs.SvoFsBit);
    }
}
