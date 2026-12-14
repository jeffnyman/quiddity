// Ported from Inform 7, assertions module: Chapter 3/Translation Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int TransKind = 1; // TRANS_KIND
    public const int TransInstance = 2; // TRANS_INSTANCE
    public const int TranslationDeprecatedForm = 1; // TRANSLATION_DEPRECATED_FORM
    public const int TranslationDefinedByForm = 2; // TRANSLATION_DEFINED_BY_FORM
    public const int TranslationAccessibleToForm = 3; // TRANSLATION_ACCESSIBLE_TO_FORM
    public const int InterNamingSmft = 4; // INTER_NAMING_SMFT
    public const int InvalidI6tr = -1; // INVALID_I6TR
    public const int PropertyI6tr = 0; // PROPERTY_I6TR
    public const int NounI6tr = 1; // NOUN_I6TR
    public const int RuleI6tr = 2; // RULE_I6TR
    public const int RulebookI6tr = 3; // RULEBOOK_I6TR
    public const int ActivityI6tr = 4; // ACTIVITY_I6TR
    public const int VariableI6tr = 5; // VARIABLE_I6TR
    public const int ActionI6tr = 6; // ACTION_I6TR
    public const int GrammarTokenI6tr = 7; // GRAMMAR_TOKEN_I6TR
    public const int TableI6tr = 8; // TABLE_I6TR
    public const int TableColumnI6tr = 9; // TABLE_COLUMN_I6TR
    public const int PhraseI6tr = 10; // PHRASE_I6TR
    public const int ValueI6tr = 11; // VALUE_I6TR

    public int PmUnicodeDeprecatedThrown; // PM_UnicodeDeprecated_thrown
}

public sealed partial class AssertionsNonterminals
{
    private int TranslationTargetLanguageC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TranslatesIntoLanguageSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.TransKind; xp = rp[1]; break;
            case 1: x = AssertionsModule.TransInstance; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TranslationTargetUnicodeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int TranslationTargetI6C(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int DefinedByInterSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int AccessibleToInterSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int TranslatesIntoI6SentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = AssertionsModule.PhraseI6tr; break;
            case 1: x = AssertionsModule.ValueI6tr; break;
            case 2: x = AssertionsModule.PropertyI6tr; break;
            case 3: x = AssertionsModule.NounI6tr; break;
            case 4: x = AssertionsModule.RuleI6tr; break;
            case 5: x = AssertionsModule.RulebookI6tr; break;
            case 6: x = AssertionsModule.ActivityI6tr; break;
            case 7: x = AssertionsModule.VariableI6tr; break;
            case 8: x = AssertionsModule.ActionI6tr; break;
            case 9: x = AssertionsModule.GrammarTokenI6tr; break;
            case 10: x = AssertionsModule.TableI6tr; break;
            case 11: x = AssertionsModule.TableColumnI6tr; break;
            case 12:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    Translations.P("PM_TranslatedUnknownCategory", 306),
                    "that isn't one of the things which can be translated to I6",
                    "and should be '... variable', '... property', '... object', " +
                    "'... kind', '... rule', or '... action'. For instance, 'The yourself " +
                    "object translates into I6 as \"selfobj\".'");
                x = AssertionsModule.InvalidI6tr;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TranslatesIntoI6SentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[2]; break;
            case 1: x = r[1]; xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ExtraResponseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class Translations
{
    private const string SourceFile = "inform7/assertions-module/Chapter 3/Translation Requests.w";

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    private static void ArticledSubjectAndObject(CompilerModule cm, ParseNode V, Wording SW, Wording OW)
    {
        cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticled, SW);
        V.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticled, OW);
        V.Next!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
    }

    public static int TranslatesIntoLanguageAsSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var O2W = NPs is not null ? NPs[2] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.TranslationTargetLanguage, O2W) != 0)
                {
                    var nl = cm.Words.Nonterminals.MostRecentResultP;
                    ArticledSubjectAndObject(cm, V!, SW, OW);
                    Annotations.WriteObject(V!.Next!.Next, CoreModule.DefnLanguageAnnot, nl);
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
                {
                    // Parse subject phrase and send the translation to the linguistics module
                    var pm = cm.Problems;
                    var tree = Task.SyntaxTree(cm);
                    var SP = Node.GetText(V!.Next);
                    var OP = Node.GetText(V.Next!.Next);
                    var L = Annotations.ReadObject(V.Next.Next, CoreModule.DefnLanguageAnnot);
                    var g = Annotations.ReadInt(V.Next.Next, CoreModule.ExplicitGenderMarkerAnnot);
                    if (L is null)
                    {
                        StandardProblems.SentenceProblem(pm, tree, P("PM_CantTranslateValue", 54),
                            "you can only translate into a language used by the current project",
                            "such as the language it is played, written or indexed in.");
                        return 0;
                    }
                    if (L == DefaultLanguage.Get(cm.Inflections, null))
                    {
                        StandardProblems.SentenceProblem(pm, tree, P("PM_CantTranslateIntoEnglish", 61),
                            "you can't translate from a language into itself",
                            "only from the current language to a different one.");
                        return 0;
                    }
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.TranslatesIntoLanguageSentenceSubject, SP) == 0)
                    {
                        StandardProblems.SentenceProblem(pm, tree, P("Untestable", 69),
                            "this isn't something which can be translated",
                            "that is, it isn't a kind or instance.");
                        return 0;
                    }
                    switch (cm.Words.Nonterminals.MostRecentResult)
                    {
                        case AssertionsModule.TransInstance:
                            {
                                var I = (Instance?)cm.Words.Nonterminals.MostRecentResultP;
                                var t = Instances.GetNoun(cm, I);
                                if (t is null) InternalErrorException.Raise("stuck on instance name", "inform7/assertions-module/Chapter 3/Translation Requests.w", 79);
                                Nouns.SupplyText(cm.Linguistics, t!, OP, L, g, Lcon.SingularNumber, Nouns.AddToLexiconNtopt);
                                break;
                            }
                        case AssertionsModule.TransKind:
                            {
                                var K = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
                                var KC = Quiddity.Kinds.Kinds.GetConstruct(K);
                                if (KC is null) InternalErrorException.Raise("stuck on kind name", "inform7/assertions-module/Chapter 3/Translation Requests.w", 86);
                                var t = KindConstructors.GetNoun(KC);
                                if (t is null) InternalErrorException.Raise("further stuck on kind name", "inform7/assertions-module/Chapter 3/Translation Requests.w", 88);
                                Nouns.SupplyText(cm.Linguistics, t!, OP, L, g, Lcon.SingularNumber,
                                    Nouns.AddToLexiconNtopt + Nouns.WithPluralFormsNtopt);
                                break;
                            }
                        default: InternalErrorException.Raise("bad translation category", "inform7/assertions-module/Chapter 3/Translation Requests.w", 93); break;
                    }
                    break;
                }
        }
        return 0;
    }

    public static int TranslatesIntoUnicodeAsSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var O2W = NPs is not null ? NPs[2] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.TranslationTargetUnicode, O2W) != 0)
                {
                    ArticledSubjectAndObject(cm, V!, SW, OW);
                    return 1;
                }
                break;
            case AssertionsModule.Pass2Smft:
                if (cm.Assertions.PmUnicodeDeprecatedThrown == 0)
                {
                    cm.Assertions.PmUnicodeDeprecatedThrown = 1;
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_UnicodeDeprecated", 130),
                        "the sentence 'X translates into Unicode as Y' has been removed " +
                        "from the Inform language",
                        "because it is now redundant. Inform already knows all the names " +
                        "in the Unicode standard. If you're getting this problem message " +
                        "because you included the extension 'Unicode Full Character Names' " +
                        "or 'Unicode Character Names', all you need do is to not include it.");
                }
                break;
        }
        return 0;
    }

    public static void TraverseForLateNamings(CompilerModule cm) =>
        Quiddity.Syntax.SyntaxTree.Traverse(Task.SyntaxTree(cm)!, p => VisitToName(cm, p));

    public static void VisitToName(CompilerModule cm, ParseNode? p)
    {
        if (Node.GetType(p) == NodeType.SentenceNt && p!.Down is not null)
            MajorNodes.TrySpecialMeaning(cm, AssertionsModule.InterNamingSmft, p.Down);
    }

    public static int TranslatesIntoInterAsSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var translatesIntoVerb = AssertionsModule.TranslationDeprecatedForm;
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var O2W = NPs is not null ? NPs[2] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.TranslationTargetI6, O2W) != 0)
                {
                    ArticledSubjectAndObject(cm, V!, SW, OW);
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
            case AssertionsModule.Pass2Smft:
                return ActOnInterTranslation(cm, V!, translatesIntoVerb);
            case AssertionsModule.InterNamingSmft:
                ActOnLateNaming(cm, V!, translatesIntoVerb);
                break;
        }
        return 0;
    }

    public static int DefinedByInterAsSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs) =>
        InterFormSMF(cm, task, V, NPs, AssertionsModule.TranslationDefinedByForm,
            cm.Assertions.Nonterminals.DefinedByInterSentenceObject);

    public static int AccessibleToInterAsSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs) =>
        InterFormSMF(cm, task, V, NPs, AssertionsModule.TranslationAccessibleToForm,
            cm.Assertions.Nonterminals.AccessibleToInterSentenceObject);

    private static int InterFormSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs,
        int translatesIntoVerb, Nonterminal objectNt)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(objectNt, OW) != 0)
                {
                    OW = objectNt.GetRW(1);
                    ArticledSubjectAndObject(cm, V!, SW, OW);
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
            case AssertionsModule.Pass2Smft:
                return ActOnInterTranslation(cm, V!, translatesIntoVerb);
            case AssertionsModule.InterNamingSmft:
                ActOnLateNaming(cm, V!, translatesIntoVerb);
                break;
        }
        return 0;
    }

    private static void RequireAccessibleTo(CompilerModule cm, int translatesIntoVerb)
    {
        if (translatesIntoVerb != AssertionsModule.TranslationAccessibleToForm)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("...", 443),
                "this is a language construct which cannot be defined in Inter code",
                "so although you can say 'X is accessible to Inter as Y' to give it " +
                "an Inter identifier, you cannot say 'X translates into Inter as Y' or " +
                "'X is defined by Inter as Y'.");
        }
    }

    private static void RequireDefinedBy(CompilerModule cm, int translatesIntoVerb)
    {
        if (translatesIntoVerb != AssertionsModule.TranslationDefinedByForm)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("...", 453),
                "this is a language construct which cannot be given an Inter name " +
                "except by defining it from Inter",
                "so although you can say 'X is defined by Inter as Y' to make " +
                "this available to source text, you cannot say 'X translates into " +
                "Inter as Y' or 'X is accessible to Inter as Y'.");
        }
    }

    /// <summary>Act on the Inter translation: returns what the SMF returns.</summary>
    private static int ActOnInterTranslation(CompilerModule cm, ParseNode V, int translatesIntoVerb)
    {
        var nts = cm.Assertions.Nonterminals;
        var gps = cm.Assertions.GlobalPassState;
        var p1 = V.Next;
        var p2 = V.Next!.Next!;
        ParseNode? responsesList = null;
        cm.Words.Preform.ParseNtAgainstWordRange(nts.TranslatesIntoI6SentenceSubject, Node.GetText(p1));
        var category = cm.Words.Nonterminals.MostRecentResult;
        if (category == AssertionsModule.InvalidI6tr) return 0;
        var W = nts.TranslatesIntoI6SentenceSubject.GetRW(1);
        if (gps.Pass == 1)
        {
            Annotations.WriteInt(V, CoreModule.CategoryOfI6TranslationAnnot, AssertionsModule.InvalidI6tr);
            // Ensure that we are translating to a quoted I6 identifier
            var valid = true;
            if (cm.Words.Preform.ParseNtAgainstWordRange(nts.TranslatesIntoI6SentenceObject, Node.GetText(p2)) == 0) valid = false;
            else responsesList = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            if (valid)
            {
                // Dequote it and see if it's valid
                var wn = Wordings.FirstWn(Node.GetText(p2));
                Node.SetText(p2, Wordings.OneWord(wn));
                cm.Words.Word.Dequote(wn);
                if (valid) valid = Identifiers.Valid(cm.Words.Lexer.WordText(wn));
            }
            if (!valid)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TranslatedToNonIdentifier", 350),
                    "Inform 7 constructions can only translate into quoted I6 identifiers",
                    "which must be strings of 1 to 31 characters drawn from 1, 2, ..., 9, " +
                    "a or A, b or B, ..., z or Z, or underscore '_', except that the " +
                    "first character is not allowed to be a digit.");
                return 0;
            }
            Annotations.WriteInt(V, CoreModule.CategoryOfI6TranslationAnnot, category);
            if (responsesList is not null) Quiddity.Syntax.SyntaxTree.Graft(Task.SyntaxTree(cm)!, responsesList, p2);
        }
        else category = Annotations.ReadInt(V, CoreModule.CategoryOfI6TranslationAnnot);
        // Take action in pass 1 or 2 where possible
        switch (category)
        {
            case AssertionsModule.PropertyI6tr:
                if (translatesIntoVerb == AssertionsModule.TranslationDeprecatedForm)
                    translatesIntoVerb = AssertionsModule.TranslationDefinedByForm;
                // Do not use the translates-into form
                if (translatesIntoVerb == AssertionsModule.TranslationDeprecatedForm)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("...", 464),
                        "the verb 'X translates into Inter as Y' (or '... into I6...') " +
                        "has been removed from Inform",
                        "and should either be 'X is defined by Inter as Y' if Y is something " +
                        "whose definition is given in Inter - for example, for a rule defined in " +
                        "a kit - or else 'X is accessible to Inter as Y', if you just want a " +
                        "a name you can use from Inter code to refer to an X created by Inform.");
                }
                if (translatesIntoVerb == AssertionsModule.TranslationAccessibleToForm)
                {
                    if (gps.Pass == 2) Properties.AccessibleAs(cm, W, p2);
                }
                else
                {
                    Properties.Translates(cm, W, p2);
                    Annotations.WriteInt(V, CoreModule.CategoryOfI6TranslationAnnot, AssertionsModule.InvalidI6tr);
                }
                break;
            case AssertionsModule.NounI6tr: break;
            case AssertionsModule.RuleI6tr:
                if (translatesIntoVerb == AssertionsModule.TranslationDeprecatedForm)
                    translatesIntoVerb = AssertionsModule.TranslationDefinedByForm;
                RequireDefinedBy(cm, translatesIntoVerb);
                if (gps.Pass == 1)
                    Rules.DeclareInterRule(cm, W, Node.GetText(p2));
                if (gps.Pass == 2 && p2.Down is not null &&
                    cm.Words.Preform.ParseNtAgainstWordRange(nts.RuleName, W) != 0)
                    PlusResponses(cm, p2.Down, (Rule?)cm.Words.Nonterminals.MostRecentResultP);
                break;
            case AssertionsModule.RulebookI6tr:
                RequireAccessibleTo(cm, translatesIntoVerb);
                if (gps.Pass == 2) Rulebooks.Translates(cm, W, p2);
                break;
            case AssertionsModule.PhraseI6tr:
                RequireAccessibleTo(cm, translatesIntoVerb);
                if (gps.Pass == 2) ToPhraseFamily.Translates(cm, W, p2);
                break;
            case AssertionsModule.ValueI6tr:
                RequireAccessibleTo(cm, translatesIntoVerb);
                if (gps.Pass == 2) Instances.Translates(cm, W, p2);
                break;
            case AssertionsModule.ActivityI6tr:
                RequireAccessibleTo(cm, translatesIntoVerb);
                if (gps.Pass == 2) Activities.Translates(cm, W, p2);
                break;
            case AssertionsModule.VariableI6tr:
                if (translatesIntoVerb == AssertionsModule.TranslationDeprecatedForm)
                    translatesIntoVerb = AssertionsModule.TranslationDefinedByForm;
                RequireDefinedBy(cm, translatesIntoVerb);
                if (gps.Pass == 2) NonlocalVariables.Translates(cm, W, p2);
                break;
            case AssertionsModule.ActionI6tr:
                if (translatesIntoVerb == AssertionsModule.TranslationDeprecatedForm)
                    translatesIntoVerb = AssertionsModule.TranslationAccessibleToForm;
                RequireAccessibleTo(cm, translatesIntoVerb);
                if (gps.Pass == 2) Actions.Translates(cm, W, p2);
                break;
            case AssertionsModule.GrammarTokenI6tr:
                if (translatesIntoVerb == AssertionsModule.TranslationDeprecatedForm)
                    translatesIntoVerb = AssertionsModule.TranslationDefinedByForm;
                RequireDefinedBy(cm, translatesIntoVerb);
                if (gps.Pass == 2) CommandGrammars.NewTranslatedToken(cm, W, p2);
                break;
            case AssertionsModule.TableI6tr:
                if (translatesIntoVerb == AssertionsModule.TranslationDeprecatedForm)
                    translatesIntoVerb = AssertionsModule.TranslationAccessibleToForm;
                RequireAccessibleTo(cm, translatesIntoVerb);
                if (gps.Pass == 2) Tables.Translates(cm, W, p2);
                break;
            case AssertionsModule.TableColumnI6tr:
                if (translatesIntoVerb == AssertionsModule.TranslationDeprecatedForm)
                    translatesIntoVerb = AssertionsModule.TranslationAccessibleToForm;
                RequireAccessibleTo(cm, translatesIntoVerb);
                if (gps.Pass == 2) TablesColumns.Translates(cm, W, p2);
                break;
        }
        return 0;
    }

    public static void PlusResponses(CompilerModule cm, ParseNode? p, Rule? R)
    {
        if (Node.GetType(p) == Diagrams.AndNt)
        {
            PlusResponses(cm, p!.Down, R);
            PlusResponses(cm, p.Down!.Next, R);
        }
        else
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.ExtraResponse, Node.GetText(p)) != 0)
            {
                var marker = cm.Words.Nonterminals.MostRecentResult;
                Responses.SetViaTranslation(cm, R, marker, Node.GetText(p));
            }
            else
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_I6ResponsesAwry", 490),
                    "additional information about I6 translation of a rule can " +
                    "only take the form of a list of responses",
                    "each quoted and followed by a bracketed letter.");
            }
        }
    }

    private static void ActOnLateNaming(CompilerModule cm, ParseNode V, int translatesIntoVerb)
    {
        var SP = Node.GetText(V.Next);
        var OP = Node.GetText(V.Next!.Next);
        var category = Annotations.ReadInt(V, CoreModule.CategoryOfI6TranslationAnnot);
        switch (category)
        {
            case AssertionsModule.NounI6tr:
                {
                    var W = Wordings.TrimLastWord(SP);
                    var res = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, LexiconModule.NounMC + LexiconModule.ExactNounMC, W);
                    if (res is not null)
                    {
                        if (translatesIntoVerb == AssertionsModule.TranslationDeprecatedForm)
                            translatesIntoVerb = AssertionsModule.TranslationAccessibleToForm;
                        RequireAccessibleTo(cm, translatesIntoVerb);
                        var nu = Nouns.Disambiguate(cm.Linguistics, res, false);
                        var nt = nu?.NounUsed;
                        if (nt is not null)
                        {
                            var i6r = Str.New();
                            cm.Foundation.WriteTo(i6r, "%N", Wordings.FirstWn(OP));
                            NounIdentifiers.NounSetTranslation(cm, nt, i6r);
                        }
                    }
                    else
                    {
                        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, W) != 0)
                        {
                            var K = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
                            // Translate a kind
                            RequireAccessibleTo(cm, translatesIntoVerb);
                            var i6r = Str.New();
                            cm.Foundation.WriteTo(i6r, "%N", Wordings.FirstWn(OP));
                            if (Str.GetFirstChar(i6r) == '"') Str.DeleteFirstCharacter(i6r);
                            if (Str.GetLastChar(i6r) == '"') Str.DeleteLastCharacter(i6r);
                            RTKindConstructors.SetAccessibilityName(cm, K, i6r);
                            var iname = RTKindDeclarations.Iname(cm, K);
                            if (iname is not null && KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                            {
                                InterNames.SetTranslation(iname, i6r);
                                InterNames.ClearFlag(iname, InterSymbol.MakeNameUniqueIsymf);
                                Hierarchy.MakeAvailable(cm, iname);
                            }
                        }
                        else
                        {
                            cm.Foundation.Log("So W = %W\n", W);
                            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_BadObjectTranslation", 527),
                                "there is no such object or kind of object",
                                "so its name will never be translated into an Inter " +
                                "identifier in any event.");
                        }
                    }
                    break;
                }
        }
    }
}
