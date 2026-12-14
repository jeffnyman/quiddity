// Ported from Inform 7, assertions module: Chapter 3/Use Option Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>parsed_use_option_setting</c>.</summary>
public sealed class ParsedUseOptionSetting : Allocated
{
    public Wording TextualOption;
    public UseOption? ResolvedOption;
    public ParseNode? MadeAt;
    public int AtLeast;
    public int Value;
    public TextStream? TextualValue;
    public TextStream? LanguageForPragma;
    public TextStream? ContentOfPragma;
}

public sealed partial class AssertionsNonterminals
{
    private int UseInterPipelineC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UseIndexLanguageC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UseMemorySettingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var f = cm.Foundation;
        switch (r[0])
        {
            case 0:
                {
                    var val = r[1];
                    var puos = UseOptions.NewPuos(cm, Wordings.EmptyWording)!;
                    puos.AtLeast = 0;
                    puos.Value = val;
                    puos.LanguageForPragma = Str.New();
                    f.WriteTo(puos.LanguageForPragma, "%+W", UseMemorySetting.GetRW(1));
                    puos.ContentOfPragma = Str.New();
                    f.WriteTo(puos.ContentOfPragma, "%+W", UseMemorySetting.GetRW(2));
                    Str.DeleteFirstCharacter(puos.ContentOfPragma);
                    Str.DeleteLastCharacter(puos.ContentOfPragma);
                    x = -1;
                    xp = puos;
                    break;
                }
            case 1:
                {
                    var val = r[1];
                    var puos = UseOptions.NewPuos(cm, UseSetting.GetRW(1))!;
                    puos.AtLeast = 0;
                    puos.Value = val;
                    x = val;
                    xp = puos;
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UseSettingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var puos = UseOptions.NewPuos(cm, UseSetting.GetRW(1))!;
                    puos.TextualValue = Str.New();
                    cm.Foundation.WriteTo(puos.TextualValue, "%+W", UseSetting.GetRW(2));
                    Str.DeleteFirstCharacter(puos.TextualValue);
                    Str.DeleteLastCharacter(puos.TextualValue);
                    x = -1;
                    xp = puos;
                    break;
                }
            case 1:
                {
                    var val = r[1];
                    if (val < 0)
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                            new Sigil("PM_UseOptionAtLeastNegative", UseOptions.SourceFile, 123),
                            "the minimum possible value is not allowed to be negative",
                            "since it describes a quantity which must be 0 or more");
                        val = 0;
                    }
                    var puos = UseOptions.NewPuos(cm, UseSetting.GetRW(1))!;
                    puos.AtLeast = 1;
                    puos.Value = val;
                    x = val;
                    xp = puos;
                    break;
                }
            case 2:
                {
                    var val = r[1];
                    var puos = UseOptions.NewPuos(cm, UseSetting.GetRW(1))!;
                    puos.AtLeast = 0;
                    puos.Value = val;
                    x = val;
                    xp = puos;
                    break;
                }
            case 3:
            case 4:
                {
                    var puos = UseOptions.NewPuos(cm, UseSetting.GetRW(1))!;
                    x = -1;
                    xp = puos;
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class UseOptions
{
    internal const string SourceFile = "inform7/assertions-module/Chapter 3/Use Option Requests.w";

    private const int NotApplicable = 2;

    public static int UseSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticledList, OW);
                V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                return 1;
            case AssertionsModule.AllowInOptionsFileSmft:
                return 1;
            case AssertionsModule.Pass1Smft:
            case AssertionsModule.Pass2Smft:
                SetUseOptions(cm, V!.Next, task);
                break;
        }
        return 0;
    }

    public static void SetUseOptions(CompilerModule cm, ParseNode? p, int task)
    {
        if (Node.GetType(p) == Diagrams.AndNt)
        {
            SetUseOptions(cm, p!.Down, task);
            SetUseOptions(cm, p.Down!.Next, task);
            return;
        }
        // Set a single use option
        var f = cm.Foundation;
        var s = cm.Supervisor;
        var nts = cm.Assertions.Nonterminals;
        var gps = cm.Assertions.GlobalPassState;
        var S = Node.GetText(p);
        if (cm.Words.Preform.ParseNtAgainstWordRange(nts.UseInterPipeline, S) != 0)
        {
            // Set the pipeline given in this word range
            var CW = nts.UseInterPipeline.GetRW(1);
            if (gps.Pass == 1)
            {
                var t = Str.New();
                f.WriteTo(t, "%W", CW);
                Str.DeleteFirstCharacter(t);
                Str.DeleteLastCharacter(t);
                Quiddity.Supervisor.Supervisor.SetInterPipeline(s, t);
            }
        }
        else if (cm.Words.Preform.ParseNtAgainstWordRange(nts.UseIndexLanguage, S) != 0)
        {
            // Set index language
            var CW = nts.UseIndexLanguage.GetRW(1);
            var name = Str.New();
            f.WriteTo(name, "%+W", CW);
            var L = Quiddity.Supervisor.Languages.FindFor(s, name,
                Quiddity.Supervisor.Projects.NestList(s, Task.Project(cm)));
            if (L is not null) Quiddity.Supervisor.Projects.SetLanguageOfIndex(Task.Project(cm), L);
            else f.Log("Cannot find language %S: ignoring use option\n", name);
        }
        else if (cm.Words.Preform.ParseNtAgainstWordRange(nts.UseMemorySetting, S) != 0)
        {
            // Set a memory setting
            var puos = (ParsedUseOptionSetting)cm.Words.Nonterminals.MostRecentResultP!;
            if (Str.Len(puos.LanguageForPragma) > 0)
            {
                NewUseOptions.PragmaSetting(cm, puos);
            }
            else
            {
                int n = cm.Words.Nonterminals.MostRecentResult, w1 = Wordings.FirstWn(S);
                var iclIdentifier = Str.New();
                f.WriteTo(iclIdentifier, "%+W", Wordings.OneWord(w1));
                NewUseOptions.MemorySetting(cm, iclIdentifier, n);
            }
        }
        else
        {
            // Set the option given in this word range
            var puos = ParseSetting(cm, S)!;
            if (puos.ResolvedOption is not null && puos.ResolvedOption.Urgent != 0)
            {
                if (gps.Pass == 1)
                {
                    NewUseOptions.Set(cm, puos);
                }
            }
            else if (gps.Pass > 1)
            {
                if (puos.ResolvedOption is not null)
                {
                    NewUseOptions.Set(cm, puos);
                }
                else
                {
                    f.Log("Used: %W\n", S);
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_UnknownUseOption", SourceFile, 221),
                        "that isn't a 'Use' option known to me",
                        "and needs to be one of the ones listed in the documentation.");
                }
            }
        }
    }

    public static ParsedUseOptionSetting? NewPuos(CompilerModule cm, Wording W)
    {
        var puos = cm.Foundation.Memory.Create<ParsedUseOptionSetting>();
        puos.TextualOption = W;
        puos.ResolvedOption = null;
        puos.AtLeast = NotApplicable;
        puos.Value = -1;
        puos.TextualValue = null;
        puos.LanguageForPragma = null;
        puos.ContentOfPragma = null;
        return puos;
    }

    public static ParsedUseOptionSetting? ForceSetting(CompilerModule cm, int notableCode)
    {
        var uo = NewUseOptions.FindUo(cm, notableCode);
        if (uo is null) return null;
        var puos = NewPuos(cm, Wordings.EmptyWording)!;
        puos.ResolvedOption = uo;
        return puos;
    }

    public static ParsedUseOptionSetting? ParseSetting(CompilerModule cm, Wording W)
    {
        cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.UseSetting, W);
        var puos = (ParsedUseOptionSetting)cm.Words.Nonterminals.MostRecentResultP!;
        puos.MadeAt = cm.Syntax.CurrentSentence;
        if (Wordings.Empty(W)) InternalErrorException.Raise("cannot parse empty setting wording", "inform7/assertions-module/Chapter 3/Use Option Requests.w", 81);
        puos.ResolvedOption = NewUseOptions.ParseUo(cm, puos.TextualOption);
        return puos;
    }
}
