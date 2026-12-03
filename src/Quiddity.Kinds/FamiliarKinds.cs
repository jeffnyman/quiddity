// Ported from Inform 7, kinds module: Chapter 2/Familiar Kinds.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>
/// Recognising certain kind names as familiar built-in ones (upstream's <c>FamiliarKinds::</c>).
/// The kinds and constructors themselves are fields of the <see cref="KindsModule"/>.
/// </summary>
public static class FamiliarKinds
{
    /// <summary>
    /// Upstream's <c>FamiliarKinds::known_con</c>, which returns the address of the global
    /// for the constructor with the given Inter identifier: here, a function setting that
    /// field of the module, or null if the identifier is not a familiar one.
    /// </summary>
    public static Action<KindConstructor>? KnownCon(KindsModule m, TextStream? sn)
    {
        if (sn is null) return null;
        switch (sn.ToString())
        {
            case "ACTIVITY_TY": return c => m.ConActivity = c;
            case "COMBINATION_TY": return c => m.ConCombination = c;
            case "DESCRIPTION_OF_TY": return c => m.ConDescription = c;
            case "INTERMEDIATE_TY": return c => m.ConIntermediate = c;
            case "KIND_VARIABLE_TY": return c => m.ConKindVariable = c;
            case "LIST_OF_TY": return c => m.ConListOf = c;
            case "PHRASE_TY": return c => m.ConPhrase = c;
            case "NIL_TY": return c => m.ConNil = c;
            case "VOID_TY": return c => m.ConVoid = c;
            case "PROPERTY_TY": return c => m.ConProperty = c;
            case "RELATION_TY": return c => m.ConRelation = c;
            case "RULE_TY": return c => m.ConRule = c;
            case "RULEBOOK_TY": return c => m.ConRulebook = c;
            case "TABLE_COLUMN_TY": return c => m.ConTableColumn = c;
            case "TUPLE_ENTRY_TY": return c => m.ConTupleEntry = c;
            case "UNKNOWN_TY": return c => m.ConUnknown = c;
            case "VARIABLE_TY": return c => m.ConVariable = c;
        }
        return null;
    }

    /// <summary>
    /// Upstream's <c>FamiliarKinds::known_kind</c>: a function setting the module's field
    /// for the kind with the given Inter identifier, or null if it is not a familiar one.
    /// </summary>
    public static Action<Kind>? KnownKind(KindsModule m, TextStream? sn)
    {
        if (sn is null) return null;
        switch (sn.ToString())
        {
            case "ARITHMETIC_VALUE_TY": return k => m.KArithmeticValue = k;
            case "ENUMERATED_VALUE_TY": return k => m.KEnumeratedValue = k;
            case "EQUATION_TY": return k => m.KEquation = k;
            case "TEXT_TY": return k => m.KText = k;
            case "NUMBER_TY": return k => m.KNumber = k;
            case "OBJECT_TY": return k => m.KObject = k;
            case "POINTER_VALUE_TY": return k => m.KPointerValue = k;
            case "STORED_VALUE_TY": return k => m.KStoredValue = k;
            case "REAL_ARITHMETIC_VALUE_TY": return k => m.KRealArithmeticValue = k;
            case "REAL_NUMBER_TY": return k => m.KRealNumber = k;
            case "RESPONSE_TY": return k => m.KResponse = k;
            case "RULEBOOK_OUTCOME_TY": return k => m.KRulebookOutcome = k;
            case "SAYABLE_VALUE_TY": return k => m.KSayableValue = k;
            case "UNDERSTANDABLE_VALUE_TY": return k => m.KUnderstandableValue = k;
            case "SNIPPET_TY": return k => m.KSnippet = k;
            case "TABLE_TY": return k => m.KTable = k;
            case "TRUTH_STATE_TY": return k => m.KTruthState = k;
            case "UNDERSTANDING_TY": return k => m.KUnderstanding = k;
            case "UNKNOWN_TY": return k => m.KUnknown = k;
            case "UNICODE_CHARACTER_TY": return k => m.KUnicodeCharacter = k;
            case "USE_OPTION_TY": return k => m.KUseOption = k;
            case "VALUE_TY": return k => m.KValue = k;
            case "VERB_TY": return k => m.KVerb = k;
            case "VERSION_NUMBER_TY": return k => m.KVersionNumber = k;
            case "NIL_TY": return k => m.KNil = k;
            case "VOID_TY": return k => m.KVoid = k;
        }
        return null;
    }

    public static bool IsKnown(KindsModule m, TextStream? sn) => KnownCon(m, sn) is not null || KnownKind(m, sn) is not null;

    /// <summary>Notices the kinds "natural language", "grammatical gender" and "abstract object" (and other linguistic kinds) as they are made.</summary>
    public static void NoticeNewKind(KindsModule m, Kind k, Wording w)
    {
        var nts = m.Words.Nonterminals;
        if (m.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableLinguisticKinds, w) != 0)
        {
            KindConstructors.MarkAsLinguistic(k.Construct);
            switch (nts.MostRecentResult)
            {
                case 0:
                    m.KNaturalLanguage = k;
                    m.NotifyNaturalLanguageKindsCallback?.Invoke(k);
                    break;
                case 1:
                    m.KGrammaticalGender = k;
                    break;
            }
        }
        if (m.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotableObjectKinds, w) != 0)
            m.KAbstractObject = k;
    }
}
