// Ported from Inform 7, core module: Chapter 3/Plugin Calls.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public sealed partial class CoreModule
{
    public const int ProductionLinePlug = 1; // PRODUCTION_LINE_PLUG
    public const int ActOnSpecialNpsPlug = 2; // ACT_ON_SPECIAL_NPS_PLUG
    public const int DetectBodysnatchingPlug = 3; // DETECT_BODYSNATCHING_PLUG
    public const int InterveneInAssertionPlug = 4; // INTERVENE_IN_ASSERTION_PLUG
    public const int CreationPlug = 5; // CREATION_PLUG
    public const int UnusualPropertyValuePlug = 6; // UNUSUAL_PROPERTY_VALUE_PLUG
    public const int IrregularGenitiveInAssemblyPlug = 7; // IRREGULAR_GENITIVE_IN_ASSEMBLY_PLUG
    public const int MakeSpecialMeaningsPlug = 8; // MAKE_SPECIAL_MEANINGS_PLUG
    public const int OfferedPropertyPlug = 9; // OFFERED_PROPERTY_PLUG
    public const int OfferedSpecificationPlug = 10; // OFFERED_SPECIFICATION_PLUG
    public const int RefineImplicitNounPlug = 11; // REFINE_IMPLICIT_NOUN_PLUG
    public const int NewAssertionNotifyPlug = 12; // NEW_ASSERTION_NOTIFY_PLUG
    public const int TypecheckEqualityPlug = 13; // TYPECHECK_EQUALITY_PLUG
    public const int VariableValueNotifyPlug = 14; // VARIABLE_VALUE_NOTIFY_PLUG
    public const int NewRuleDefnNotifyPlug = 15; // NEW_RULE_DEFN_NOTIFY_PLUG
    public const int NewRcdNotifyPlug = 16; // NEW_RCD_NOTIFY_PLUG
    public const int CompareConstantPlug = 17; // COMPARE_CONSTANT_PLUG
    public const int CompileConstantPlug = 18; // COMPILE_CONSTANT_PLUG
    public const int CompileConditionPlug = 19; // COMPILE_CONDITION_PLUG
    public const int MoreSpecificPlug = 20; // MORE_SPECIFIC_PLUG
    public const int ParseCompositeNqsPlug = 21; // PARSE_COMPOSITE_NQS_PLUG
    public const int CompleteModelPlug = 22; // COMPLETE_MODEL_PLUG
    public const int CreateInferenceSubjectsPlug = 23; // CREATE_INFERENCE_SUBJECTS_PLUG
    public const int DefaultAppearancePlug = 24; // DEFAULT_APPEARANCE_PLUG
    public const int InferenceDrawnNotifyPlug = 25; // INFERENCE_DRAWN_NOTIFY_PLUG
    public const int NameToEarlyInfsPlug = 26; // NAME_TO_EARLY_INFS_PLUG
    public const int NewBaseKindNotifyPlug = 27; // NEW_BASE_KIND_NOTIFY_PLUG
    public const int NewInstanceNotifyPlug = 28; // NEW_INSTANCE_NOTIFY_PLUG
    public const int NewPermissionNotifyPlug = 29; // NEW_PERMISSION_NOTIFY_PLUG
    public const int NewActivityNotifyPlug = 30; // NEW_ACTIVITY_NOTIFY_PLUG
    public const int NewPropertyNotifyPlug = 31; // NEW_PROPERTY_NOTIFY_PLUG
    public const int NewSubjectNotifyPlug = 32; // NEW_SUBJECT_NOTIFY_PLUG
    public const int NewVariableNotifyPlug = 33; // NEW_VARIABLE_NOTIFY_PLUG
    public const int SetKindNotifyPlug = 34; // SET_KIND_NOTIFY_PLUG
    public const int SetSubkindNotifyPlug = 35; // SET_SUBKIND_NOTIFY_PLUG
    public const int PlaceRulePlug = 36; // PLACE_RULE_PLUG
    public const int RulePlacementNotifyPlug = 37; // RULE_PLACEMENT_NOTIFY_PLUG
    public const int CompileTestHeadPlug = 38; // COMPILE_TEST_HEAD_PLUG
    public const int CompileTestTailPlug = 39; // COMPILE_TEST_TAIL_PLUG
    public const int InlineAnnotationPlug = 40; // INLINE_ANNOTATION_PLUG
    public const int NewActionNotifyPlug = 41; // NEW_ACTION_NOTIFY_PLUG
    public const int DivertApClausePlug = 42; // DIVERT_AP_CLAUSE_PLUG
    public const int WriteApClauseIdPlug = 43; // WRITE_AP_CLAUSE_ID_PLUG
    public const int AspectOfApClauseIdPlug = 44; // ASPECT_OF_AP_CLAUSE_ID_PLUG
    public const int CompareApSpecificityPlug = 45; // COMPARE_AP_SPECIFICITY_PLUG
    public const int NewApClausePlug = 46; // NEW_AP_CLAUSE_PLUG
    public const int ParseApClausePlug = 47; // PARSE_AP_CLAUSE_PLUG
    public const int ValidateApClausePlug = 48; // VALIDATE_AP_CLAUSE_PLUG
    public const int ActOnAnlEntryOptionsPlug = 49; // ACT_ON_ANL_ENTRY_OPTIONS_PLUG
    public const int SetPatternMatchRequirementsPlug = 50; // SET_PATTERN_MATCH_REQUIREMENTS_PLUG
    public const int CompilePatternMatchClausePlug = 51; // COMPILE_PATTERN_MATCH_CLAUSE_PLUG
    public const int NoDefinedPlugValues = 51; // NO_DEFINED_PLUG_VALUES

    public List<object>?[] PluginRulebooks = new List<object>?[52]; // plugin_rulebooks
}

public sealed partial class CoreNonterminals
{
    private int LanguageElementR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var T = Str.New();
        cm.Foundation.WriteTo(T, "%W", w);
        var F = cm.Arch.Features.FromName(T);
        if (F is not null)
        {
            x = F.Active ? 1 : 0;
            xp = F;
            return 1;
        }
        return 0;
    }
}

/// <summary>
/// Upstream's plugin calls: functions which compiler features can intercept. A
/// feature plugs a function into a call with <see cref="Plug"/>; its parameters are
/// the <see cref="CompilerModule"/> followed by the call's own, and it returns an
/// <c>int</c>, nonzero to stop the call there.
/// </summary>
public static partial class PluginCalls
{
    public static void Start(CompilerModule cm)
    {
        for (var i = 0; i <= CoreModule.NoDefinedPlugValues; i++)
            cm.Core.PluginRulebooks[i] = [];
    }

    public static void Plug(CompilerModule cm, int code, Delegate? R)
    {
        if (code > CoreModule.NoDefinedPlugValues) InternalErrorException.Raise("not a plugin call", "inform7/core-module/Chapter 3/Plugin Calls.w", 63);
        cm.Core.PluginRulebooks[code]!.Add(R!);
    }

    /// <summary>
    /// Upstream's <c>PLUGINS_CALL</c> tries each plugged function in turn, returning the
    /// first nonzero result, or 0. Each call below does so, calling the functions directly
    /// as the delegate types they are plugged in with, as upstream calls function pointers.
    /// </summary>
    private static int Unexpected(object plugged) =>
        InternalErrorException.Raise<int>("plugged function of an unexpected type: " + plugged.GetType());

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? timer)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.ProductionLinePlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, int, int, StopwatchTimer?, int> fn0:
                    pluginResult = fn0(cm, stage, debugging, timer);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int ActOnSpecialNPs(CompilerModule cm, ParseNode? p)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.ActOnSpecialNpsPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, p);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int DetectBodysnatching(CompilerModule cm, InferenceSubject? body, ref int snatcher, ref InferenceSubject? counterpart)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.DetectBodysnatchingPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case DetectBodysnatchingFn fn0:
                    pluginResult = fn0(cm, body, ref snatcher, ref counterpart);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.InterveneInAssertionPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ParseNode?, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, px, py);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int Creation(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.CreationPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ParseNode?, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, px, py);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int UnusualPropertyValue(CompilerModule cm, ParseNode? py)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.UnusualPropertyValuePlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, py);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int IrregularGenitive(CompilerModule cm, InferenceSubject? owner, TextStream? genitive, ref int propriety)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.IrregularGenitiveInAssemblyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case IrregularGenitiveFn fn0:
                    pluginResult = fn0(cm, owner, genitive, ref propriety);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int MakeSpecialMeanings(CompilerModule cm)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.MakeSpecialMeaningsPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, int> fn0:
                    pluginResult = fn0(cm);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int OfferedProperty(CompilerModule cm, Kind? K, ParseNode? owner, ParseNode? what)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.OfferedPropertyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Kind?, ParseNode?, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, K, owner, what);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int OfferedSpecification(CompilerModule cm, ParseNode? owner, Wording W)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.OfferedSpecificationPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ParseNode?, Wording, int> fn0:
                    pluginResult = fn0(cm, owner, W);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int RefineImplicitNoun(CompilerModule cm, ParseNode? p)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.RefineImplicitNounPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, p);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewAssertionNotify(CompilerModule cm, ParseNode? p)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewAssertionNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, p);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int TypecheckEquality(CompilerModule cm, Kind? K1, Kind? K2)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.TypecheckEqualityPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Kind?, Kind?, int> fn0:
                    pluginResult = fn0(cm, K1, K2);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int VariableSetWarning(CompilerModule cm, NonlocalVariable? q, ParseNode? val)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.VariableValueNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, NonlocalVariable?, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, q, val);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewRuleDefnNotify(CompilerModule cm, ImperativeDefn? id, RuleFamilyData? rfd)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewRuleDefnNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ImperativeDefn?, RuleFamilyData?, int> fn0:
                    pluginResult = fn0(cm, id, rfd);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewRcdNotify(CompilerModule cm, IdRuntimeContextData? rcd)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewRcdNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, IdRuntimeContextData?, int> fn0:
                    pluginResult = fn0(cm, rcd);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int CompareConstant(CompilerModule cm, ParseNode? c1, ParseNode? c2, ref int rv)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.CompareConstantPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case CompareConstantFn fn0:
                    pluginResult = fn0(cm, c1, c2, ref rv);
                    break;
                case ActionPlugs.CompareConstant fn1:
                    pluginResult = fn1(cm, c1, c2, ref rv);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int CompileConstant(CompilerModule cm, ValueHolster? VH, Kind? K, ParseNode? spec)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.CompileConstantPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ValueHolster?, Kind?, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, VH, K, spec);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int CompileCondition(CompilerModule cm, ValueHolster? VH, ParseNode? spec)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.CompileConditionPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ValueHolster?, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, VH, spec);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int MoreSpecific(CompilerModule cm, Instance? I1, Instance? I2)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.MoreSpecificPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Instance?, Instance?, int> fn0:
                    pluginResult = fn0(cm, I1, I2);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int ParseCompositeNQs(CompilerModule cm, ref Wording W, ref Wording DW, ref Quantifier? quantifierUsed, ref Kind? someKind)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.ParseCompositeNqsPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case ParseCompositeNQsFn fn0:
                    pluginResult = fn0(cm, ref W, ref DW, ref quantifierUsed, ref someKind);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int CompleteModel(CompilerModule cm, int stage)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.CompleteModelPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, int, int> fn0:
                    pluginResult = fn0(cm, stage);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int CreateInferenceSubjects(CompilerModule cm)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.CreateInferenceSubjectsPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, int> fn0:
                    pluginResult = fn0(cm);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int DefaultAppearance(CompilerModule cm, InferenceSubject? infs, ParseNode? txt)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.DefaultAppearancePlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, InferenceSubject?, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, infs, txt);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int InferenceDrawn(CompilerModule cm, Inference? I, InferenceSubject? subj)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.InferenceDrawnNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Inference?, InferenceSubject?, int> fn0:
                    pluginResult = fn0(cm, I, subj);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NameToEarlyInfs(CompilerModule cm, Wording W, ref InferenceSubject? infs)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NameToEarlyInfsPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case NameToEarlyInfsFn fn0:
                    pluginResult = fn0(cm, W, ref infs);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? K, Kind? super, TextStream? d, Wording W)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewBaseKindNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Kind?, TextStream?, Wording, int> fn0:
                    pluginResult = fn0(cm, K, d, W);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewNamedInstanceNotify(CompilerModule cm, Instance? nc)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewInstanceNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Instance?, int> fn0:
                    pluginResult = fn0(cm, nc);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewPermissionNotify(CompilerModule cm, PropertyPermission? pp)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewPermissionNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, PropertyPermission?, int> fn0:
                    pluginResult = fn0(cm, pp);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewActivityNotify(CompilerModule cm, Activity? act)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewActivityNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Activity?, int> fn0:
                    pluginResult = fn0(cm, act);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewPropertyNotify(CompilerModule cm, Property? prn)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewPropertyNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Property?, int> fn0:
                    pluginResult = fn0(cm, prn);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewSubjectNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, InferenceSubject?, int> fn0:
                    pluginResult = fn0(cm, subj);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewVariableNotify(CompilerModule cm, NonlocalVariable? q)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewVariableNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, NonlocalVariable?, int> fn0:
                    pluginResult = fn0(cm, q);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int SetKindNotify(CompilerModule cm, Instance? I, Kind? k)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.SetKindNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Instance?, Kind?, int> fn0:
                    pluginResult = fn0(cm, I, k);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.SetSubkindNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Kind?, Kind?, int> fn0:
                    pluginResult = fn0(cm, sub, super);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int PlaceRule(CompilerModule cm, Rule? R, Rulebook? originalOwner, ref Rulebook? newOwner)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.PlaceRulePlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case ActionPlugs.PlaceRule fn0:
                    pluginResult = fn0(cm, R, originalOwner, ref newOwner);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int RulePlacementNotify(CompilerModule cm, Rule? R, Rulebook? originalOwner, int side, Rule? refRule)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.RulePlacementNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, Rule?, Rulebook?, int, Rule?, int> fn0:
                    pluginResult = fn0(cm, R, originalOwner, side, refRule);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int CompileTestHead(CompilerModule cm, IdBody? idb, Rule? R, ref int tests)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.CompileTestHeadPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case ActionPlugs.CompileTestHead fn0:
                    pluginResult = fn0(cm, idb, R, ref tests);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int CompileTestTail(CompilerModule cm, IdBody? idb, Rule? R)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.CompileTestTailPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, IdBody?, Rule?, int> fn0:
                    pluginResult = fn0(cm, idb, R);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NonstandardInlineAnnotation(CompilerModule cm, int annot, ParseNode? supplied)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.InlineAnnotationPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, int, ParseNode?, int> fn0:
                    pluginResult = fn0(cm, annot, supplied);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewActionNotify(CompilerModule cm, ActionName? an)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewActionNotifyPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ActionName?, int> fn0:
                    pluginResult = fn0(cm, an);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int DivertAPClauseID(CompilerModule cm, SharedVariable? stv, ref int id)
    {
        id = -1;
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.DivertApClausePlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case ActionPlugs.DivertAPClauseID fn0:
                    pluginResult = fn0(cm, stv, ref id);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int WriteAPClauseID(CompilerModule cm, TextStream? OUT, int C)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.WriteApClauseIdPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, TextStream?, int, int> fn0:
                    pluginResult = fn0(cm, OUT, C);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int AspectOfAPClauseID(CompilerModule cm, int C, ref int A)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.AspectOfApClauseIdPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case ActionPlugs.AspectOfAPClauseID fn0:
                    pluginResult = fn0(cm, C, ref A);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int CompareAPSpecificity(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2, ref int rv, ref int ignoreIn)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.CompareApSpecificityPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case ActionPlugs.CompareAPSpecificity fn0:
                    pluginResult = fn0(cm, ap1, ap2, ref rv, ref ignoreIn);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int NewActionVariableClause(CompilerModule cm, ActionPattern? ap, ApClause? apoc)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.NewApClausePlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ActionPattern?, ApClause?, int> fn0:
                    pluginResult = fn0(cm, ap, apoc);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int ParseAPClause(CompilerModule cm, ActionName? an, AnlClause? c, ref int bits)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.ParseApClausePlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case ActionPlugs.APClauseOutcome fn0:
                    pluginResult = fn0(cm, an, c, ref bits);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int ValidateAPClause(CompilerModule cm, ActionName? an, AnlClause? c, ref int outcome)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.ValidateApClausePlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case ActionPlugs.APClauseOutcome fn0:
                    pluginResult = fn0(cm, an, c, ref outcome);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int ActOnANLEntryOptions(CompilerModule cm, AnlEntry? entry, int entryOptions, ref int fail)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.ActOnAnlEntryOptionsPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case ActionPlugs.ActOnANLEntryOptions fn0:
                    pluginResult = fn0(cm, entry, entryOptions, ref fail);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int SetPatternMatchRequirements(CompilerModule cm, ActionPattern? ap, ref int cpm, int[] needed, ApClause?[] neededApoc)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.SetPatternMatchRequirementsPlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case ActionPlugs.SetPatternMatchRequirements fn0:
                    pluginResult = fn0(cm, ap, ref cpm, needed, neededApoc);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }

    public static int CompilePatternMatchClause(CompilerModule cm, ActionPattern? ap, int cpmc)
    {
        foreach (var plugged in cm.Core.PluginRulebooks[CoreModule.CompilePatternMatchClausePlug]!)
        {
            int pluginResult;
            switch (plugged)
            {
                case Func<CompilerModule, ActionPattern?, int, int> fn0:
                    pluginResult = fn0(cm, ap, cpmc);
                    break;
                default:
                    return Unexpected(plugged);
            }
            if (pluginResult != 0) return pluginResult;
        }
        return 0;
    }
}
