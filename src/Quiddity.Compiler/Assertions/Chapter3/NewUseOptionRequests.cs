// Ported from Inform 7, assertions module: Chapter 3/New Use Option Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>use_option</c>.</summary>
public sealed class UseOption : Allocated
{
    public Wording Name;
    public Wording Expansion;
    public int DefinitionForm;
    public TextStream? SymbolName;
    public TextStream? KitName;
    public ParseNode? WhereCreated;
    public int SourceFileScoped;
    public ParsedUseOptionSetting? DefaultValue;
    public List<ParsedUseOptionSetting>? SettingsMade;
    public int IsExplicitlyNumerical;
    public int IsExplicitlyTextual;
    public int NotableOptionCode;
    public int Urgent;
    public UseOptionCompilationData CompilationData = new();
    public int NoInterPresence;
}

/// <summary>Upstream's <c>target_pragma_setting</c>.</summary>
public sealed class TargetPragmaSetting : Allocated
{
    public TextStream? Target;
    public TextStream? Content;
}

/// <summary>Upstream's <c>i6_memory_setting</c>.</summary>
public sealed class I6MemorySetting : Allocated
{
    public TextStream? ICLIdentifier;
    public int Number;
}

public sealed partial class AssertionsModule
{
    public const int NoUtas = 0; // NO_UTAS
    public const int InlineUtas = 1; // INLINE_UTAS
    public const int ConfigNamelessFlagUtas = 2; // CONFIG_NAMELESS_FLAG_UTAS
    public const int ConfigFlagUtas = 3; // CONFIG_FLAG_UTAS
    public const int ConfigFlagInUtas = 4; // CONFIG_FLAG_IN_UTAS
    public const int ConfigNamelessValueUtas = 5; // CONFIG_NAMELESS_VALUE_UTAS
    public const int ConfigValueUtas = 6; // CONFIG_VALUE_UTAS
    public const int ConfigValueEqUtas = 7; // CONFIG_VALUE_EQ_UTAS
    public const int ConfigValueInUtas = 8; // CONFIG_VALUE_IN_UTAS
    public const int ConfigValueInEqUtas = 9; // CONFIG_VALUE_IN_EQ_UTAS
    public const int CompilerUtas = 10; // COMPILER_UTAS
    public const int NoDefinedUtasValues = 11; // NO_DEFINED_UTAS_VALUES
}

public sealed partial class AssertionsNonterminals
{
    private int UseTranslatesAsSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UseTranslatesAsSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.InlineUtas; break;
            case 1: x = r[1]; break;
            case 2: x = r[2]; break;
            case 3: x = AssertionsModule.CompilerUtas; break;
            case 4:
                NewUseOptions.UseTranslatesNotI6Problem(Module!);
                x = AssertionsModule.NoUtas;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UseTranslatesAsConfigurationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.ConfigNamelessFlagUtas; break;
            case 2: x = AssertionsModule.ConfigFlagUtas; break;
            case 5: x = AssertionsModule.ConfigFlagInUtas; break;
            case 7: x = AssertionsModule.ConfigNamelessValueUtas; break;
            case 9: x = AssertionsModule.ConfigValueUtas; break;
            case 10: x = AssertionsModule.ConfigValueEqUtas; break;
            case 12: x = AssertionsModule.ConfigValueInUtas; break;
            case 13: x = AssertionsModule.ConfigValueInEqUtas; break;
            case 1:
            case 3:
            case 4:
            case 6:
            case 8:
            case 11:
                NewUseOptions.UseTranslatesNotI6Problem(Module!);
                x = AssertionsModule.NoUtas;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class NewUseOptions
{
    private const string SourceFile = "inform7/assertions-module/Chapter 3/New Use Option Requests.w";

    private const int NotApplicable = 2;

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    internal static void UseTranslatesNotI6Problem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_UseTranslatesNotI6", 63),
            "that translates into something I don't recognise",
            "which should be 'configuration flag/value NAME', " +
            "'configuration flag/value NAME in KIT', or an inline I6-syntax code " +
            "inclusion in '(-' and '-)' markers, although the latter is best avoided.");

    public static int UseTranslatesAsSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var nts = cm.Assertions.Nonterminals;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(nts.UseTranslatesAsSentenceObject, OW) != 0 &&
                    cm.Words.Preform.ParseNtAgainstWordRange(nts.UseTranslatesAsSentenceSubject, SW) != 0)
                {
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, OW);
                    V.Next!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
                CreateUseOption(cm, V!);
                break;
        }
        return 0;
    }

    private static void CreateUseOption(CompilerModule cm, ParseNode V)
    {
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        var nts = cm.Assertions.Nonterminals;
        var f = cm.Foundation;
        var SP = Node.GetText(V.Next);
        var OP = Node.GetText(V.Next!.Next);
        var puos = UseOptions.ParseSetting(cm, SP)!;
        var N = puos.Value;
        if (puos.AtLeast == 1 && N < 0) N = -1;
        var UOW = puos.TextualOption;
        if (puos.ResolvedOption is not null)
        {
            // Issue a problem for a use option already defined
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(pm, 2, UOW);
            Quiddity.Problems.Problems.QuoteSource(pm, 3, puos.ResolvedOption.WhereCreated);
            StandardProblems.HandmadeProblem(pm, tree, P("PM_UODuplicate", 132));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "In %1, you define a use option '%2', but that has already been " +
                "defined: %3.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return;
        }
        cm.Words.Preform.ParseNtAgainstWordRange(nts.UseTranslatesAsSentenceObject, OP);
        var form = cm.Words.Nonterminals.MostRecentResult;
        // Make sure the dotted name is valid
        if (Wordings.Length(UOW) == 1 && puos.AtLeast != NotApplicable)
            StandardProblems.SentenceProblem(pm, tree, P("PM_UOValueOneWord", 213),
                "use options which take numerical values have to be more than " +
                "a single word long",
                "to prevent ambiguities which would otherwise be a nuisance.");
        if (N >= 0 && (form == AssertionsModule.ConfigFlagUtas || form == AssertionsModule.ConfigFlagInUtas))
            StandardProblems.SentenceProblem(pm, tree, P("PM_UOFlagWithValue", 221),
                "this is a configuration flag not a value",
                "so it cannot be 'at least' some minimum number.");

        // Create a new use option
        var uo = f.Memory.Create<UseOption>();
        puos.ResolvedOption = uo;
        uo.Name = UOW;
        uo.Expansion = Wordings.EmptyWording;
        uo.DefinitionForm = form;
        if (uo.DefinitionForm == AssertionsModule.InlineUtas)
        {
            // Make the inline expansion
            uo.Expansion = OP;
            var UO = Str.New();
            f.WriteTo(UO, "%W", Wordings.From(OP, Wordings.FirstWn(OP) + 1));
            if (RTUseOptions.CheckDeprecatedDefinition(cm, UO) == 0)
            {
                StandardProblems.HandmadeProblem(pm, tree, P("PM_UONotationWithdrawn", 196));
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteStream(pm, 2, UO);
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "In %1, you set up a use option, but you use the deprecated notation " +
                    "'(- %2 -)' to say what to do if this option is set. For now, that " +
                    "still works if a simple form is used, such as '(- Constant X; -)' or " +
                    "'(- Constant Y = {N}; -)' or even '(- Constant Z = 2*{N}; -)', but the " +
                    "ability to write arbitrary Inform 6-syntax code here has been withdrawn.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
        }
        uo.SymbolName = null;
        uo.KitName = null;
        uo.IsExplicitlyNumerical = 0;
        uo.IsExplicitlyTextual = 0;
        if (puos.AtLeast != NotApplicable) uo.IsExplicitlyNumerical = 1;
        if (uo.DefinitionForm == AssertionsModule.ConfigValueUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigNamelessValueUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigValueInUtas)
        {
            uo.IsExplicitlyNumerical = 1;
        }
        uo.DefaultValue = puos;
        var conf = nts.UseTranslatesAsConfiguration;
        // Deal with the equals sign, if present
        if (uo.DefinitionForm == AssertionsModule.ConfigValueEqUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigValueInEqUtas)
        {
            int M = 0;
            if (N >= 0)
                StandardProblems.SentenceProblem(pm, tree, P("PM_UOValueExact", 230),
                    "this is a value which is definitely set by the option",
                    "so it cannot be 'at least' some minimum number.");
            var MW = conf.GetRW(2);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.CardinalNumberUnlimited, MW) != 0)
                M = cm.Words.Nonterminals.MostRecentResult;
            else
                StandardProblems.SentenceProblem(pm, tree, P("PM_UOValueNotDecimal", 236),
                    "the value after '=' must be written as a decimal number",
                    "0, 1, 2, ...");
            puos.AtLeast = 0;
            puos.Value = M;
        }
        // Make sure the symbol name is valid
        if (uo.DefinitionForm == AssertionsModule.ConfigFlagUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigValueUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigFlagInUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigValueInUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigValueEqUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigValueInEqUtas)
        {
            var SYMW = conf.GetRW(1);
            uo.SymbolName = Str.New();
            f.WriteTo(uo.SymbolName, "%+W", SYMW);
            var invalid = false;
            if (Str.Len(uo.SymbolName) > 20) invalid = true;
            if (!Characters.IsUpper(Str.GetAt(uo.SymbolName, 0)))
                invalid = true;
            for (var i = 0; i < Str.Len(uo.SymbolName); i++)
            {
                var c = Str.GetAt(uo.SymbolName, i);
                if (!Characters.IsUpper(c) && !Characters.IsDigit(c) && c != '_')
                    invalid = true;
            }
            if (invalid)
                StandardProblems.SentenceProblem(pm, tree, P("PM_UOSymbolBad", 266),
                    "the name of that configuration flag or value is invalid",
                    "and must be 20 characters or fewer in length, must begin " +
                    "with an upper-case letter A to Z, and can contain only " +
                    "upper-case letters, digits and underscores '_'.");
        }
        uo.NoInterPresence = 0;
        if (uo.DefinitionForm == AssertionsModule.ConfigNamelessFlagUtas)
        {
            uo.DefinitionForm = AssertionsModule.ConfigFlagUtas;
            uo.NoInterPresence = 1;
        }
        if (uo.DefinitionForm == AssertionsModule.ConfigNamelessValueUtas)
        {
            uo.DefinitionForm = AssertionsModule.ConfigValueUtas;
            uo.NoInterPresence = 1;
        }
        if (uo.DefinitionForm == AssertionsModule.CompilerUtas)
        {
            uo.NoInterPresence = 1;
        }
        // Make sure the kit name is valid
        if (uo.DefinitionForm == AssertionsModule.ConfigFlagInUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigValueInUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigValueInEqUtas)
        {
            var pos = 2;
            if (uo.DefinitionForm == AssertionsModule.ConfigValueInEqUtas) pos = 3;
            var KW = conf.GetRW(pos);
            uo.KitName = Str.New();
            f.WriteTo(uo.KitName, "%+W", KW);
            var invalid = false;
            if (!Characters.IsUpper(Str.GetAt(uo.KitName, 0)))
                invalid = true;
            for (var i = 0; i < Str.Len(uo.KitName); i++)
            {
                var c = Str.GetAt(uo.KitName, i);
                if (!Characters.IsUpper(c) && !Characters.IsLower(c) && !Characters.IsDigit(c))
                    invalid = true;
            }
            if (!Str.SuffixEq(uo.KitName, Str.Literal("Kit"), 3)) invalid = true;
            if (invalid)
                StandardProblems.SentenceProblem(pm, tree, P("PM_UOKitNameBad", 295),
                    "the name of that kit is invalid",
                    "and must begin with an upper-case letter A to Z, must end " +
                    "with 'Kit', and must contain only letters and digits.");
        }
        uo.SettingsMade = [];
        uo.SourceFileScoped = 0;
        uo.NotableOptionCode = -1;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Core.Nonterminals.NotableUseOptionName, uo.Name) != 0)
            uo.NotableOptionCode = cm.Words.Nonterminals.MostRecentResult;
        if (uo.NotableOptionCode == CoreModule.AuthorialModestyUo) uo.SourceFileScoped = 1;
        if (uo.NotableOptionCode == CoreModule.ProjectUuidUo) uo.IsExplicitlyTextual = 1;
        uo.Urgent = 0;
        if (uo.NotableOptionCode == CoreModule.UnabbreviatedObjectNamesUo) uo.Urgent = 1;
        uo.WhereCreated = cm.Syntax.CurrentSentence;
        uo.CompilationData = RTUseOptions.NewCompilationData(cm, uo)!;
        Nouns.NewProperNoun(cm.Linguistics, uo.Name, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
            LexiconModule.MiscellaneousMC, Rvalues.FromUseOption(cm, uo), Task.LanguageOfSyntax(cm));
    }

    public static UseOption? ParseUo(CompilerModule cm, Wording OW)
    {
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, LexiconModule.MiscellaneousMC, OW);
        if (Rvalues.IsCONSTANTOfKind(cm, p, cm.Kinds.KUseOption) != 0) return Rvalues.ToUseOption(cm, p);
        return null;
    }

    public static UseOption? FindUo(CompilerModule cm, int notableCode)
    {
        foreach (var uo in cm.Foundation.Memory.LoopOver<UseOption>())
            if (uo.NotableOptionCode == notableCode)
                return uo;
        return null;
    }

    public static void Set(CompilerModule cm, ParsedUseOptionSetting? puos)
    {
        var uo = puos!.ResolvedOption;
        if (uo is null) InternalErrorException.Raise("tried to set null UO", "inform7/assertions-module/Chapter 3/New Use Option Requests.w", 324);
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        if (uo!.IsExplicitlyTextual != 0 && Str.Len(puos.TextualValue) == 0)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_UONotTextual", 326),
                "that 'Use' option needs a textual setting",
                "placed in double-quotes.");
        }
        else if (uo.IsExplicitlyTextual == 0 && Str.Len(puos.TextualValue) > 0)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_UOTextual", 330),
                "that 'Use' option does not have a textual setting",
                "so the quoted value here makes no sense.");
        }
        else if (uo.IsExplicitlyNumerical == 0 && puos.AtLeast != NotApplicable)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_UONotNumerical", 334),
                "that 'Use' option does not have a numerical setting",
                "but is either used or not used.");
        }
        else if (uo.IsExplicitlyNumerical != 0 && puos.AtLeast == NotApplicable)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_UONumerical", 338),
                "that 'Use' option has to have a numerical setting",
                "and you do not give one.");
        }
        else
        {
            uo.SettingsMade!.Add(puos);
        }
        SourceFile? from = null;
        if (Wordings.Nonempty(puos.TextualOption))
            from = cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(puos.TextualOption));
        if (uo.SourceFileScoped != 0)
        {
            var E = Quiddity.Supervisor.Extensions.CorrespondingTo(from);
            if (E is not null) puos.MadeAt = null;
        }
        CoreCompilationSettings.Set(cm, uo.NotableOptionCode, puos.Value, puos.TextualValue, from);
    }

    public static void PragmaSetting(CompilerModule cm, ParsedUseOptionSetting? puos)
    {
        var target = Str.New();
        for (var i = 0; i < Str.Len(puos!.LanguageForPragma); i++)
            if (!Characters.IsWhitespace(Str.GetAt(puos.LanguageForPragma, i)))
                Streams.PutC(Str.GetAt(puos.LanguageForPragma, i), target);
        if (Str.EqInsensitive(target, Str.Literal("Inform6")))
        {
            var mr = new MatchResults();
            if (Regexp.Match(mr, puos.ContentOfPragma, " *$(%C+)=(%d+);* *"))
            {
                var val = Str.Atoi(mr.Exp[1], 0);
                MemorySetting(cm, mr.Exp[0], val);
            }
            else
            {
                AddTargetPragmaSetting(cm, target, puos);
            }
        }
        else
        {
            AddTargetPragmaSetting(cm, target, puos);
        }
    }

    private static void AddTargetPragmaSetting(CompilerModule cm, TextStream target, ParsedUseOptionSetting puos)
    {
        var alreadyDone = false;
        foreach (var t in cm.Foundation.Memory.LoopOver<TargetPragmaSetting>())
            if (Str.EqInsensitive(t.Target, target) &&
                Str.Eq(t.Content, puos.ContentOfPragma))
                alreadyDone = true;
        if (!alreadyDone)
        {
            var tps = cm.Foundation.Memory.Create<TargetPragmaSetting>();
            tps.Target = Str.Duplicate(target);
            tps.Content = Str.Duplicate(puos.ContentOfPragma);
        }
    }

    public static void MemorySetting(CompilerModule cm, TextStream? identifier, int n)
    {
        for (var i = 0; i < Str.Len(identifier); i++)
            Str.PutAt(identifier, i, Characters.ToUpper(Str.GetAt(identifier, i)));
        if (Str.Len(identifier) > 63)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_BadICLIdentifier", 424),
                "that is too long to be an ICL identifier",
                "so can't be the name of any I6 memory setting.");
        }
        if (Str.Eq(identifier, Str.Literal("DICT_WORD_SIZE")))
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_DoNotUseDICTWORDSIZE", 430),
                "the Inform 6 memory setting 'DICT_WORD_SIZE' should no longer be used",
                "and instead you should write 'Use dictionary resolution of N' to set " +
                "the number of letters recognised in a word typed in a command during play.");
        foreach (var existing in cm.Foundation.Memory.LoopOver<I6MemorySetting>())
            if (Str.Eq(identifier, existing.ICLIdentifier))
            {
                if (existing.Number < n) existing.Number = n;
                return;
            }
        var ms = cm.Foundation.Memory.Create<I6MemorySetting>();
        ms.ICLIdentifier = Str.Duplicate(identifier);
        ms.Number = n;
    }
}
