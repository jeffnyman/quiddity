// Ported from Inform 7, runtime module: Chapter 3/Use Options.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>use_option_compilation_data</c>.</summary>
public sealed class UseOptionCompilationData
{
    public PackageRequest? UoPackage;
    public InterName? UoValue;
    public int ValueToUse;
    public ParseNode? ValueDeterminedAt;
}

/// <summary>
/// Use options: deciding their values and compiling them as configuration
/// constants for the kits (upstream's <c>RTUseOptions::</c>).
/// </summary>
public static partial class RTUseOptions
{
    private const string SectionFile = "inform7/runtime-module/Chapter 3/Use Options.w";
    private const int UseOptionsDa = RuntimeModule.UseOptionsDa;

    public static UseOptionCompilationData NewCompilationData(CompilerModule cm, UseOption? uo)
    {
        var uocd = new UseOptionCompilationData();
        uocd.UoPackage = Hierarchy.LocalPackageTo(cm, RuntimeModule.UseOptionsHap, uo!.WhereCreated);
        uocd.UoValue = Hierarchy.MakeInameIn(cm, RuntimeModule.UseOptionIdHl, uocd.UoPackage);
        uocd.ValueToUse = 0;
        uocd.ValueDeterminedAt = null;
        return uocd;
    }

    public static InterName? UoIname(CompilerModule cm, UseOption? uo) => uo!.CompilationData.UoValue;

    public static void Compile(CompilerModule cm)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        var settings = cm.Core.GlobalCompilationSettings;
        var mem = f.Memory;

        if (settings.NoDeprecatedFeatures != 0)
        {
            foreach (var uo in mem.LoopOver<UseOption>())
                if (uo.DefinitionForm == AssertionsModule.InlineUtas)
                {
                    cm.Syntax.CurrentSentence = uo.WhereCreated;
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_UONotationDeprecated", SectionFile, 49));
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "In %1, you set up a use option, but you use the deprecated notation " +
                        "'(- ... -)' to say what to do if this option is set. Since you " +
                        "also have 'Use no deprecated features' set, I'm issuing a problem " +
                        "message. (For now, though, this would have worked if it hadn't been " +
                        "for 'Use no deprecated features'.)");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
        }

        foreach (var uo in mem.LoopOver<UseOption>())
            DetermineValue(cm, uo);

        foreach (var uo in mem.LoopOver<UseOption>())
        {
            var R = uo.CompilationData.UoPackage;
            var setIname = Hierarchy.MakeInameIn(cm, RuntimeModule.UseOptionOnMdHl, R);
            uint set = 0;
            if (Used(cm, uo) != 0) set = 1;
            Emit.NumericConstant(cm, setIname, set);
            Emit.NumericConstant(cm, uo.CompilationData.UoValue, 0);
            Hierarchy.ApplyMetadataFromRawWording(cm, R, RuntimeModule.UseOptionMdHl, uo.Name);
            var N = Str.New();
            f.WriteTo(N, "%W option", uo.Name);
            Hierarchy.ApplyMetadata(cm, R, RuntimeModule.UseOptionPnameMdHl, N);
            Hierarchy.ApplyMetadataFromNumber(cm, R, RuntimeModule.SourceFileScopedMdHl,
                unchecked((uint)uo.SourceFileScoped));
            if (uo.CompilationData.ValueDeterminedAt is not null)
                Hierarchy.ApplyMetadataFromNumber(cm, R, RuntimeModule.UseOptionUsedAtMdHl,
                    unchecked((uint)Wordings.FirstWn(Node.GetText(uo.CompilationData.ValueDeterminedAt))));
            var sf = uo.CompilationData.ValueDeterminedAt is not null ?
                cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(Node.GetText(uo.CompilationData.ValueDeterminedAt))) : null;
            var efo = sf is not null ? Quiddity.Supervisor.Extensions.CorrespondingTo(sf) : null;
            if (sf is not null && efo is null)
                Hierarchy.ApplyMetadataFromNumber(cm, R, RuntimeModule.UsedInSourceTextMdHl, 1);
            else if (sf is null)
                Hierarchy.ApplyMetadataFromNumber(cm, R, RuntimeModule.UsedInOptionsMdHl, 1);
            else if (efo is not null)
                Hierarchy.ApplyMetadataFromIname(cm, R, RuntimeModule.UsedInExtensionMdHl,
                    CompilationUnits.ExtensionId(cm, efo));
            Hierarchy.ApplyMetadataFromNumber(cm, R, RuntimeModule.UseOptionCvMdHl,
                unchecked((uint)uo.CompilationData.ValueToUse));
        }

        foreach (var tps in mem.LoopOver<TargetPragmaSetting>())
            Emit.Pragma(cm, tps.Target, tps.Content);
        foreach (var ms in mem.LoopOver<I6MemorySetting>())
            if (TargetVMs.AllowMemorySetting(Task.Vm(cm), ms.ICLIdentifier))
            {
                var prag = Str.New();
                f.WriteTo(prag, "$%S=%d", ms.ICLIdentifier, ms.Number);
                Emit.Pragma(cm, Str.Literal("Inform6"), prag);
            }
        if (!TargetVMs.Is16Bit(Task.Vm(cm)))
        {
            var prag = Str.New();
            f.WriteTo(prag, "$DICT_WORD_SIZE=%d", settings.DictionaryResolution);
            Emit.Pragma(cm, Str.Literal("Inform6"), prag);
        }

        DefineConfigConstant(cm, Str.Literal("WorldModelKit`NO_VERB_VERB_EXISTS"),
            settings.NoVerbVerbExists != 0 ? 1u : 0u);
        DefineConfigConstant(cm, Str.Literal("WorldModelKit`STORY_AUTHOR_GIVEN"),
            RTBibliographicData.StoryAuthorGiven(cm) != 0 ? 1u : 0u);
        DefineConfigConstant(cm, Str.Literal("WorldModelKit`RANKING_TABLE_GIVEN"),
            settings.RankingTableGiven != 0 ? 1u : 0u);

        var D = Dictionaries.New(32, false);
        f.LogIf(UseOptionsDa, "Active use options (those set by explicit sentences)\n");
        foreach (var uo in mem.LoopOver<UseOption>())
        {
            if (Used(cm, uo) != 0 && uo.NoInterPresence == 0)
            {
                f.LogIf(UseOptionsDa, "use option '%W': ", uo.Name);
                cm.Syntax.CurrentSentence = uo.CompilationData.ValueDeterminedAt;
                CompileOption(cm, D, uo, true);
            }
        }
        f.LogIf(UseOptionsDa, "\nInactive use options (those not set by explicit sentences)\n");
        foreach (var uo in mem.LoopOver<UseOption>())
        {
            if (Used(cm, uo) == 0 && uo.NoInterPresence == 0)
            {
                f.LogIf(UseOptionsDa, "use option '%W': ", uo.Name);
                cm.Syntax.CurrentSentence = uo.CompilationData.ValueDeterminedAt;
                CompileOption(cm, D, uo, false);
            }
        }
        f.LogIf(UseOptionsDa, "\n");
        cm.Syntax.CurrentSentence = null;

        var L = Projects.ListOfKitConfigurations(Task.Project(cm)!);
        foreach (var kc in L)
        {
            var UO = Str.New();
            UoIdentifier(cm, UO, kc.Owner.AsCopy.Edition.Work.Title, kc.SymbolName, kc.IsFlag ? 1 : 0);
            if (Dictionaries.Find(D, UO) is null)
            {
                f.LogIf(UseOptionsDa, "Kit default needed: defining %S = 0\n", UO);
                Dictionaries.Create(D, UO);
                Dictionaries.WriteValue(D, UO, kc);
                DefineConfigConstant(cm, UO, 0);
            }
        }
    }

    private static void DetermineValue(CompilerModule cm, UseOption uo)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        var cd = uo.CompilationData;
        if (uo.DefinitionForm == AssertionsModule.ConfigFlagUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigFlagInUtas ||
            uo.DefinitionForm == AssertionsModule.CompilerUtas)
        {
            if (Used(cm, uo) != 0)
            {
                cd.ValueToUse = 1;
                var puos = uo.SettingsMade is { Count: > 0 } ? uo.SettingsMade[0] : null;
                if (puos is not null) cd.ValueDeterminedAt = puos.MadeAt;
                else cd.ValueDeterminedAt = uo.DefaultValue!.MadeAt;
            }
            else
            {
                cd.ValueToUse = 0;
                cd.ValueDeterminedAt = uo.DefaultValue!.MadeAt;
            }
        }
        else
        {
            var explicits = 0;
            cd.ValueDeterminedAt = uo.DefaultValue!.MadeAt;
            ParsedUseOptionSetting? @explicit = null, minimumPuos = null;
            var minimum = -1;
            if (uo.DefaultValue.AtLeast == 1)
            {
                minimum = uo.DefaultValue.Value;
                minimumPuos = uo.DefaultValue;
            }
            f.LogIf(UseOptionsDa, "Default for %W: ", uo.Name);
            LogPuos(cm, uo.DefaultValue);
            f.LogIf(UseOptionsDa, "\n");
            foreach (var puos in uo.SettingsMade!)
            {
                f.LogIf(UseOptionsDa, "Setting: ");
                LogPuos(cm, puos);
                f.LogIf(UseOptionsDa, "\n");
                if (puos.AtLeast == 0)
                {
                    explicits++;
                    if (explicits == 1) @explicit = puos;
                    else if (puos.Value != @explicit!.Value)
                    {
                        cm.Syntax.CurrentSentence = puos.MadeAt;
                        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        Quiddity.Problems.Problems.QuoteSource(pm, 2, @explicit.MadeAt);
                        Quiddity.Problems.Problems.QuoteWording(pm, 3, puos.TextualOption);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_UOValueConflicts", SectionFile, 138));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "In %1, you set a use option '%3', but that conflicts with the " +
                            "earlier setting %2.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    }
                }
                else if (puos.AtLeast == 1)
                {
                    if (minimum < puos.Value) { minimum = puos.Value; minimumPuos = puos; }
                }
            }
            if (@explicit is not null && minimumPuos is not null)
            {
                if (minimum < @explicit.Value) minimum = @explicit.Value;
                if (minimum > @explicit.Value)
                {
                    cm.Syntax.CurrentSentence = minimumPuos.MadeAt;
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, minimumPuos.MadeAt);
                    Quiddity.Problems.Problems.QuoteSource(pm, 2, @explicit.MadeAt);
                    Quiddity.Problems.Problems.QuoteWording(pm, 3, minimumPuos.TextualOption);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_UOExplicitValueTooSmall", SectionFile, 113));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "In %1, you set a use option '%3', but that conflicts with the " +
                        "earlier setting %2.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
            }
            if (minimum >= 0)
            {
                cd.ValueToUse = minimum;
                cd.ValueDeterminedAt = minimumPuos!.MadeAt;
            }
            else if (@explicit is not null)
            {
                cd.ValueToUse = @explicit.Value;
                cd.ValueDeterminedAt = @explicit.MadeAt;
            }
            else
            {
                cd.ValueToUse = uo.DefaultValue.Value;
                cd.ValueDeterminedAt = uo.DefaultValue.MadeAt;
            }
        }
        f.LogIf(UseOptionsDa, "Determined value of %W = %d\n", uo.Name, cd.ValueToUse);
    }

    private static void CompileOption(CompilerModule cm, Dict D, UseOption uo, bool active)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        if (uo.DefinitionForm == AssertionsModule.InlineUtas)
        {
            var UOI = Str.New();
            f.WriteTo(UOI, "%W", Wordings.From(uo.Expansion, Wordings.FirstWn(uo.Expansion) + 1));
            cm.Syntax.CurrentSentence = uo.WhereCreated;
            HandleDeprecatedDefinition(cm, UOI, active ? 1 : 0, uo.CompilationData.ValueToUse);
            return;
        }
        var val = unchecked((uint)uo.CompilationData.ValueToUse);
        if (Str.Len(uo.KitName) > 0)
        {
            var proj = Task.Project(cm)!;
            var kit = Projects.GetLinkedKit(proj, uo.KitName);
            if (kit is null)
            {
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_UOForMissingKit", SectionFile, 335));
                Quiddity.Problems.Problems.QuoteSource(pm, 1, uo.WhereCreated);
                Quiddity.Problems.Problems.QuoteStream(pm, 2, uo.KitName);
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "In %1, you set up a use option used to configure the kit '%2', " +
                    "but that kit is not part of the current project.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            else
            {
                var flag = Kits.ConfigurationIsAFlag(kit, uo.SymbolName);
                if (flag is null)
                {
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_UONotInKit", SectionFile, 345));
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, uo.WhereCreated);
                    Quiddity.Problems.Problems.QuoteStream(pm, 2, uo.KitName);
                    Quiddity.Problems.Problems.QuoteStream(pm, 3, uo.SymbolName);
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "In %1, you set up a use option used to configure the kit '%2' " +
                        "by setting the value of '%3', but that kit (though part of the " +
                        "current project) has no such configuration value. These are set " +
                        "for a kit in its JSON metadata file.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
                else if (flag == true && val != 0 && val != 1)
                {
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        new Sigil("PM_UOFlagSaysKit", SectionFile, 356));
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, uo.WhereCreated);
                    Quiddity.Problems.Problems.QuoteStream(pm, 2, uo.KitName);
                    Quiddity.Problems.Problems.QuoteStream(pm, 3, uo.SymbolName);
                    var valSigned = unchecked((int)val);
                    Quiddity.Problems.Problems.QuoteNumber(pm, 4, valSigned);
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "In %1, you set up a use option used to configure the kit '%2' " +
                        "by setting the value of '%3', but the JSON metadata for that kit " +
                        "says that %3 is a flag, and here we seem to want to set it to " +
                        "the value %4, which is clearly not 0 or 1.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
            }
        }
        var UO = Str.New();
        if (uo.DefinitionForm == AssertionsModule.ConfigFlagUtas ||
            uo.DefinitionForm == AssertionsModule.ConfigFlagInUtas)
            UoIdentifier(cm, UO, uo.KitName, uo.SymbolName, 1);
        else
            UoIdentifier(cm, UO, uo.KitName, uo.SymbolName, 0);
        var de = Dictionaries.Find(D, UO);
        if (de is not null)
        {
            var at = (UseOption)Dictionaries.ValueForEntry(de)!;
            if (Used(cm, uo) != 0 && Used(cm, at) != 0 &&
                at.CompilationData.ValueToUse != uo.CompilationData.ValueToUse)
            {
                f.LogIf(UseOptionsDa, "would set %S = %d but it's already %d\n",
                    UO, unchecked((int)val), at.CompilationData.ValueToUse);
                cm.Syntax.CurrentSentence = uo.CompilationData.ValueDeterminedAt;
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSource(pm, 2, at.CompilationData.ValueDeterminedAt);
                Quiddity.Problems.Problems.QuoteWording(pm, 3, uo.Name);
                Quiddity.Problems.Problems.QuoteWording(pm, 4, at.Name);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_UOsMutuallyExclusive", SectionFile, 324));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "In %1, you set a use option '%3', but that conflicts with the " +
                    "earlier setting %2 of '%4', because these are names for two " +
                    "different possible values of the same parameter.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            else
            {
                f.LogIf(UseOptionsDa, "doing nothing as %S already set to %d\n",
                    UO, at.CompilationData.ValueToUse);
            }
        }
        else
        {
            f.LogIf(UseOptionsDa, "defining %S = %d\n", UO, unchecked((int)val));
            Dictionaries.Create(D, UO);
            Dictionaries.WriteValue(D, UO, uo);
            DefineConfigConstant(cm, UO, val);
        }
    }

    public static void UoIdentifier(CompilerModule cm, TextStream? OUT, TextStream? kitName, TextStream? symbolName, int flag)
    {
        var f = cm.Foundation;
        if (Str.Len(kitName) > 0) f.WriteTo(OUT, "%S`", kitName);
        f.WriteTo(OUT, "%S", symbolName);
        f.WriteTo(OUT, "_CFG");
        if (flag != 0) f.WriteTo(OUT, "F");
        else f.WriteTo(OUT, "V");
    }

    public static void DefineConfigConstant(CompilerModule cm, TextStream? UO, uint val)
    {
        var R = LargeScale.CompletionSubmodule(Emit.Tree(cm),
            LargeScale.RegisterSubmoduleIdentity(cm.Building, Str.Literal("configuration")));
        var iname = InterNames.ExplicitlyNamed(UO, R);
        Emit.NumericConstant(cm, iname, val);
        Hierarchy.MakeAvailable(cm, iname);
    }

    public static int Used(CompilerModule cm, UseOption? uo)
    {
        if (uo is null) return 0;
        if (uo.SettingsMade is { Count: > 0 }) return 1;
        return 0;
    }

    public static void LogPuos(CompilerModule cm, ParsedUseOptionSetting? puos)
    {
        var f = cm.Foundation;
        if (puos is null) { f.LogIf(UseOptionsDa, "<none>"); return; }
        f.LogIf(UseOptionsDa, "{%W", puos.TextualOption);
        if (puos.AtLeast == 1) f.LogIf(UseOptionsDa, " >= %d", puos.Value);
        if (puos.AtLeast == 0) f.LogIf(UseOptionsDa, " == %d", puos.Value);
        f.LogIf(UseOptionsDa, "}");
    }

    public static int CheckDeprecatedDefinition(CompilerModule cm, TextStream? UO) =>
        HandleDeprecatedDefinition(cm, UO, 0, 0);

    public static int HandleDeprecatedDefinition(CompilerModule cm, TextStream? UO, int active, int N)
    {
        var f = cm.Foundation;
        var rv = 0;
        uint val = 0;
        TextStream? identifier = null;
        var mr = new MatchResults();
        if (Regexp.Match(mr, UO, " *Constant (%C+) *; *"))
        {
            identifier = mr.Exp[0];
        }
        else if (Regexp.Match(mr, UO, " *Constant (%C+) *= *(%d+) *; *"))
        {
            identifier = mr.Exp[0]; val = unchecked((uint)Str.Atoi(mr.Exp[1], 0));
        }
        else if (Regexp.Match(mr, UO, " *Constant (%C+) *= *{N} *; *"))
        {
            identifier = mr.Exp[0]; val = unchecked((uint)N);
        }
        else if (Regexp.Match(mr, UO, " *Constant (%C+) *= *{N} *%+ *(%d+) *; *"))
        {
            identifier = mr.Exp[0];
            val = unchecked((uint)(N + Str.Atoi(mr.Exp[1], 0)));
        }
        else if (Regexp.Match(mr, UO, " *Constant (%C+) *= *{N} *%* *(%d+) *; *") ||
                 Regexp.Match(mr, UO, " *Constant (%C+) *= *(%d+) *%* *{N} *; *"))
        {
            identifier = mr.Exp[0];
            val = unchecked((uint)(N * Str.Atoi(mr.Exp[1], 0)));
        }
        if (Str.Len(identifier) > 0)
        {
            if (active == 0) f.LogIf(UseOptionsDa, "not ");
            f.LogIf(UseOptionsDa, "deducing %S = %d from (- %S -).\n", identifier, unchecked((int)val), UO);
            if (active != 0) DefineConfigConstant(cm, identifier, val);
            rv = 1;
        }
        return rv;
    }
}
