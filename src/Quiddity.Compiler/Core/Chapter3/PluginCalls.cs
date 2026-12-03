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
        if (code > CoreModule.NoDefinedPlugValues) InternalErrorException.Raise("not a plugin call");
        cm.Core.PluginRulebooks[code]!.Add(R!);
    }

    /// <summary>
    /// Upstream's <c>PLUGINS_CALL</c>: tries each plugged function in turn, returning the
    /// first nonzero result, or 0. Arguments passed by reference are updated in
    /// <paramref name="args"/> after each function.
    /// </summary>
    private static int CallWith(CompilerModule cm, int code, object?[] args)
    {
        foreach (var R in cm.Core.PluginRulebooks[code]!)
        {
            int rv;
            try
            {
                rv = (int)((Delegate)R).DynamicInvoke(args)!;
            }
            catch (System.Reflection.TargetInvocationException e) when (e.InnerException is not null)
            {
                // A plugged function which ends the run (a fatal problem, say) must end it
                // as if called directly.
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
                throw;
            }
            if (rv != 0) return rv;
        }
        return 0;
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? timer)
    {
        return CallWith(cm, CoreModule.ProductionLinePlug, [cm, stage, debugging, timer]);
    }

    public static int ActOnSpecialNPs(CompilerModule cm, ParseNode? p)
    {
        return CallWith(cm, CoreModule.ActOnSpecialNpsPlug, [cm, p]);
    }

    public static int DetectBodysnatching(CompilerModule cm, InferenceSubject? body, ref int snatcher, ref InferenceSubject? counterpart)
    {
        object?[] args = [cm, body, snatcher, counterpart];
        var result = CallWith(cm, CoreModule.DetectBodysnatchingPlug, args);
        snatcher = (int)args[2]!;
        counterpart = (InferenceSubject?)args[3];
        return result;
    }

    public static int InterveneInAssertion(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        return CallWith(cm, CoreModule.InterveneInAssertionPlug, [cm, px, py]);
    }

    public static int Creation(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        return CallWith(cm, CoreModule.CreationPlug, [cm, px, py]);
    }

    public static int UnusualPropertyValue(CompilerModule cm, ParseNode? py)
    {
        return CallWith(cm, CoreModule.UnusualPropertyValuePlug, [cm, py]);
    }

    public static int IrregularGenitive(CompilerModule cm, InferenceSubject? owner, TextStream? genitive, ref int propriety)
    {
        object?[] args = [cm, owner, genitive, propriety];
        var result = CallWith(cm, CoreModule.IrregularGenitiveInAssemblyPlug, args);
        propriety = (int)args[3]!;
        return result;
    }

    public static int MakeSpecialMeanings(CompilerModule cm)
    {
        return CallWith(cm, CoreModule.MakeSpecialMeaningsPlug, [cm]);
    }

    public static int OfferedProperty(CompilerModule cm, Kind? K, ParseNode? owner, ParseNode? what)
    {
        return CallWith(cm, CoreModule.OfferedPropertyPlug, [cm, K, owner, what]);
    }

    public static int OfferedSpecification(CompilerModule cm, ParseNode? owner, Wording W)
    {
        return CallWith(cm, CoreModule.OfferedSpecificationPlug, [cm, owner, W]);
    }

    public static int RefineImplicitNoun(CompilerModule cm, ParseNode? p)
    {
        return CallWith(cm, CoreModule.RefineImplicitNounPlug, [cm, p]);
    }

    public static int NewAssertionNotify(CompilerModule cm, ParseNode? p)
    {
        return CallWith(cm, CoreModule.NewAssertionNotifyPlug, [cm, p]);
    }

    public static int TypecheckEquality(CompilerModule cm, Kind? K1, Kind? K2)
    {
        return CallWith(cm, CoreModule.TypecheckEqualityPlug, [cm, K1, K2]);
    }

    public static int VariableSetWarning(CompilerModule cm, NonlocalVariable? q, ParseNode? val)
    {
        return CallWith(cm, CoreModule.VariableValueNotifyPlug, [cm, q, val]);
    }

    public static int NewRuleDefnNotify(CompilerModule cm, ImperativeDefn? id, RuleFamilyData? rfd)
    {
        return CallWith(cm, CoreModule.NewRuleDefnNotifyPlug, [cm, id, rfd]);
    }

    public static int NewRcdNotify(CompilerModule cm, IdRuntimeContextData? rcd)
    {
        return CallWith(cm, CoreModule.NewRcdNotifyPlug, [cm, rcd]);
    }

    public static int CompareConstant(CompilerModule cm, ParseNode? c1, ParseNode? c2, ref int rv)
    {
        object?[] args = [cm, c1, c2, rv];
        var result = CallWith(cm, CoreModule.CompareConstantPlug, args);
        rv = (int)args[3]!;
        return result;
    }

    public static int CompileConstant(CompilerModule cm, ValueHolster? VH, Kind? K, ParseNode? spec)
    {
        return CallWith(cm, CoreModule.CompileConstantPlug, [cm, VH, K, spec]);
    }

    public static int CompileCondition(CompilerModule cm, ValueHolster? VH, ParseNode? spec)
    {
        return CallWith(cm, CoreModule.CompileConditionPlug, [cm, VH, spec]);
    }

    public static int MoreSpecific(CompilerModule cm, Instance? I1, Instance? I2)
    {
        return CallWith(cm, CoreModule.MoreSpecificPlug, [cm, I1, I2]);
    }

    public static int ParseCompositeNQs(CompilerModule cm, ref Wording W, ref Wording DW, ref Quantifier? quantifierUsed, ref Kind? someKind)
    {
        object?[] args = [cm, W, DW, quantifierUsed, someKind];
        var result = CallWith(cm, CoreModule.ParseCompositeNqsPlug, args);
        W = (Wording)args[1]!;
        DW = (Wording)args[2]!;
        quantifierUsed = (Quantifier?)args[3];
        someKind = (Kind?)args[4];
        return result;
    }

    public static int CompleteModel(CompilerModule cm, int stage)
    {
        return CallWith(cm, CoreModule.CompleteModelPlug, [cm, stage]);
    }

    public static int CreateInferenceSubjects(CompilerModule cm)
    {
        return CallWith(cm, CoreModule.CreateInferenceSubjectsPlug, [cm]);
    }

    public static int DefaultAppearance(CompilerModule cm, InferenceSubject? infs, ParseNode? txt)
    {
        return CallWith(cm, CoreModule.DefaultAppearancePlug, [cm, infs, txt]);
    }

    public static int InferenceDrawn(CompilerModule cm, Inference? I, InferenceSubject? subj)
    {
        return CallWith(cm, CoreModule.InferenceDrawnNotifyPlug, [cm, I, subj]);
    }

    public static int NameToEarlyInfs(CompilerModule cm, Wording W, ref InferenceSubject? infs)
    {
        object?[] args = [cm, W, infs];
        var result = CallWith(cm, CoreModule.NameToEarlyInfsPlug, args);
        infs = (InferenceSubject?)args[2];
        return result;
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? K, Kind? super, TextStream? d, Wording W)
    {
        return CallWith(cm, CoreModule.NewBaseKindNotifyPlug, [cm, K, d, W]);
    }

    public static int NewNamedInstanceNotify(CompilerModule cm, Instance? nc)
    {
        return CallWith(cm, CoreModule.NewInstanceNotifyPlug, [cm, nc]);
    }

    public static int NewPermissionNotify(CompilerModule cm, PropertyPermission? pp)
    {
        return CallWith(cm, CoreModule.NewPermissionNotifyPlug, [cm, pp]);
    }

    public static int NewActivityNotify(CompilerModule cm, Activity? act)
    {
        return CallWith(cm, CoreModule.NewActivityNotifyPlug, [cm, act]);
    }

    public static int NewPropertyNotify(CompilerModule cm, Property? prn)
    {
        return CallWith(cm, CoreModule.NewPropertyNotifyPlug, [cm, prn]);
    }

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj)
    {
        return CallWith(cm, CoreModule.NewSubjectNotifyPlug, [cm, subj]);
    }

    public static int NewVariableNotify(CompilerModule cm, NonlocalVariable? q)
    {
        return CallWith(cm, CoreModule.NewVariableNotifyPlug, [cm, q]);
    }

    public static int SetKindNotify(CompilerModule cm, Instance? I, Kind? k)
    {
        return CallWith(cm, CoreModule.SetKindNotifyPlug, [cm, I, k]);
    }

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super)
    {
        return CallWith(cm, CoreModule.SetSubkindNotifyPlug, [cm, sub, super]);
    }

    public static int PlaceRule(CompilerModule cm, Rule? R, Rulebook? originalOwner, ref Rulebook? newOwner)
    {
        object?[] args = [cm, R, originalOwner, newOwner];
        var result = CallWith(cm, CoreModule.PlaceRulePlug, args);
        newOwner = (Rulebook?)args[3];
        return result;
    }

    public static int RulePlacementNotify(CompilerModule cm, Rule? R, Rulebook? originalOwner, int side, Rule? refRule)
    {
        return CallWith(cm, CoreModule.RulePlacementNotifyPlug, [cm, R, originalOwner, side, refRule]);
    }

    public static int CompileTestHead(CompilerModule cm, IdBody? idb, Rule? R, ref int tests)
    {
        object?[] args = [cm, idb, R, tests];
        var result = CallWith(cm, CoreModule.CompileTestHeadPlug, args);
        tests = (int)args[3]!;
        return result;
    }

    public static int CompileTestTail(CompilerModule cm, IdBody? idb, Rule? R)
    {
        return CallWith(cm, CoreModule.CompileTestTailPlug, [cm, idb, R]);
    }

    public static int NonstandardInlineAnnotation(CompilerModule cm, int annot, ParseNode? supplied)
    {
        return CallWith(cm, CoreModule.InlineAnnotationPlug, [cm, annot, supplied]);
    }

    public static int NewActionNotify(CompilerModule cm, ActionName? an)
    {
        return CallWith(cm, CoreModule.NewActionNotifyPlug, [cm, an]);
    }

    public static int DivertAPClauseID(CompilerModule cm, SharedVariable? stv, ref int id)
    {
        id = -1;
        object?[] args = [cm, stv, id];
        var result = CallWith(cm, CoreModule.DivertApClausePlug, args);
        id = (int)args[2]!;
        return result;
    }

    public static int WriteAPClauseID(CompilerModule cm, TextStream? OUT, int C)
    {
        return CallWith(cm, CoreModule.WriteApClauseIdPlug, [cm, OUT, C]);
    }

    public static int AspectOfAPClauseID(CompilerModule cm, int C, ref int A)
    {
        object?[] args = [cm, C, A];
        var result = CallWith(cm, CoreModule.AspectOfApClauseIdPlug, args);
        A = (int)args[2]!;
        return result;
    }

    public static int CompareAPSpecificity(CompilerModule cm, ActionPattern? ap1, ActionPattern? ap2, ref int rv, ref int ignoreIn)
    {
        object?[] args = [cm, ap1, ap2, rv, ignoreIn];
        var result = CallWith(cm, CoreModule.CompareApSpecificityPlug, args);
        rv = (int)args[3]!;
        ignoreIn = (int)args[4]!;
        return result;
    }

    public static int NewActionVariableClause(CompilerModule cm, ActionPattern? ap, ApClause? apoc)
    {
        return CallWith(cm, CoreModule.NewApClausePlug, [cm, ap, apoc]);
    }

    public static int ParseAPClause(CompilerModule cm, ActionName? an, AnlClause? c, ref int bits)
    {
        object?[] args = [cm, an, c, bits];
        var result = CallWith(cm, CoreModule.ParseApClausePlug, args);
        bits = (int)args[3]!;
        return result;
    }

    public static int ValidateAPClause(CompilerModule cm, ActionName? an, AnlClause? c, ref int outcome)
    {
        object?[] args = [cm, an, c, outcome];
        var result = CallWith(cm, CoreModule.ValidateApClausePlug, args);
        outcome = (int)args[3]!;
        return result;
    }

    public static int ActOnANLEntryOptions(CompilerModule cm, AnlEntry? entry, int entryOptions, ref int fail)
    {
        object?[] args = [cm, entry, entryOptions, fail];
        var result = CallWith(cm, CoreModule.ActOnAnlEntryOptionsPlug, args);
        fail = (int)args[3]!;
        return result;
    }

    public static int SetPatternMatchRequirements(CompilerModule cm, ActionPattern? ap, ref int cpm, int[] needed, ApClause?[] neededApoc)
    {
        object?[] args = [cm, ap, cpm, needed, neededApoc];
        var result = CallWith(cm, CoreModule.SetPatternMatchRequirementsPlug, args);
        cpm = (int)args[2]!;
        return result;
    }

    public static int CompilePatternMatchClause(CompilerModule cm, ActionPattern? ap, int cpmc)
    {
        return CallWith(cm, CoreModule.CompilePatternMatchClausePlug, [cm, ap, cpmc]);
    }
}
