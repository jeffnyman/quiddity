// Ported from Inform 7, values module: Chapter 1/Meaning Codes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public const int VoidPhraseMc = 16; // VOID_PHRASE_MC
    public const int ValuePhraseMc = 32; // VALUE_PHRASE_MC
    public const int CondPhraseMc = 64; // COND_PHRASE_MC
    public const int PropertyMc = 128; // PROPERTY_MC
    public const int NamedConstantMc = 256; // NAMED_CONSTANT_MC
    public const int TableMc = 512; // TABLE_MC
    public const int TableColumnMc = 1024; // TABLE_COLUMN_MC
    public const int RuleMc = 2048; // RULE_MC
    public const int RulebookMc = 4096; // RULEBOOK_MC
    public const int ActivityMc = 8192; // ACTIVITY_MC
    public const int EquationMc = 16384; // EQUATION_MC
    public const int VariableMc = 32768; // VARIABLE_MC
    public const int NamedApMc = 65536; // NAMED_AP_MC
    public const int SayPhraseMc = 131072; // SAY_PHRASE_MC
    public const int PhraseConstantMc = 262144; // PHRASE_CONSTANT_MC
    public const int ActionParticipleMc = 33554432; // ACTION_PARTICIPLE_MC
    public const int ExactParsingBitmap = 917389; // EXACT_PARSING_BITMAP
    public const int SubsetParsingBitmap = 2; // SUBSET_PARSING_BITMAP
    public const int ParametrisedParsingBitmap = 131184; // PARAMETRISED_PARSING_BITMAP
}

public static partial class MeaningCodes
{
    private const string SourceFile = "inform7/values-module/Chapter 1/Meaning Codes.w";

    public static int CaseSensitivity(CompilerModule cm, uint mc)
    {
        if (mc == ValuesModule.SayPhraseMc) return 1;
        return 0;
    }

    public static int AllowBlank(CompilerModule cm, uint mc)
    {
        if (mc == ValuesModule.SayPhraseMc) return 1;
        return 0;
    }

    public static int IgnoreDefiniteArticle(CompilerModule cm, uint mc)
    {
        if ((mc & ValuesModule.SayPhraseMc) == 0) return 1;
        return 0;
    }

    public static void LinguisticsProblemHandler(CompilerModule cm, int errNo, Wording W, object? @ref, int k)
    {
        switch (errNo)
        {
            case LexiconModule.TooLongNameLexiconError:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), new Sigil("PM_TooLongName", SourceFile, 74),
                    "that seems to involve far too long a name",
                    "since in general names are limited to a maximum of 32 words.");
                break;
            default:
                InternalErrorException.Raise("unimplemented problem message", "inform7/values-module/Chapter 1/Meaning Codes.w", 78);
                break;
        }
    }

    public static void LogMeaningCode(CompilerModule cm, TextStream? OUT, uint mc)
    {
        var f = cm.Foundation;
        var first = false;
        uint j = 1;
        for (var i = 0; i < 31; i++, j *= 2)
        {
            if ((mc & j) == 0) continue;
            // Upstream writes the separator to the debugging log, not to OUT.
            if (first) f.Log(" + ");
            first = true;
            var name = j switch
            {
                ValuesModule.ActionParticipleMc => "ACTION_PARTICIPLE_MC",
                ValuesModule.ActivityMc => "ACTIVITY_MC",
                LexiconModule.AdjectiveMC => "ADJECTIVE_MC",
                ValuesModule.CondPhraseMc => "COND_PHRASE_MC",
                ValuesModule.EquationMc => "EQUATION_MC",
                Vocabulary.I6MC => "I6_MC",
                Vocabulary.IngMC => "ING_MC",
                KindsModule.KindFastMC => "KIND_FAST_MC",
                KindsModule.KindSlowMC => "KIND_SLOW_MC",
                LexiconModule.MiscellaneousMC => "MISCELLANEOUS_MC",
                ValuesModule.NamedApMc => "NAMED_AP_MC",
                ValuesModule.NamedConstantMc => "NAMED_CONSTANT_MC",
                LexiconModule.NounMC => "NOUN_MC",
                LexiconModule.ExactNounMC => "EXACT_NOUN_MC",
                Vocabulary.NumberMC => "NUMBER_MC",
                Vocabulary.OrdinalMC => "ORDINAL_MC",
                ValuesModule.PhraseConstantMc => "PHRASE_CONSTANT_MC",
                LinguisticsModule.PrepositionMC => "PREPOSITION_MC",
                ValuesModule.PropertyMc => "PROPERTY_MC",
                ValuesModule.RuleMc => "RULE_MC",
                ValuesModule.RulebookMc => "RULEBOOK_MC",
                ValuesModule.SayPhraseMc => "SAY_PHRASE_MC",
                ValuesModule.TableColumnMc => "TABLE_COLUMN_MC",
                ValuesModule.TableMc => "TABLE_MC",
                Vocabulary.TextMC => "TEXT_MC",
                Vocabulary.TextWithSubsMC => "TEXTWITHSUBS_MC",
                ValuesModule.ValuePhraseMc => "VALUE_PHRASE_MC",
                ValuesModule.VariableMc => "VARIABLE_MC",
                ValuesModule.VoidPhraseMc => "VOID_PHRASE_MC",
                _ => "<unknown-mc>",
            };
            f.WriteTo(OUT, "%s", name);
        }
    }
}
