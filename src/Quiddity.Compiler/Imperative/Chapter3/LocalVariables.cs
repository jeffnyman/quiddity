// Ported from Inform 7, imperative module: Chapter 3/Local Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public int StackSelectionUsedRecently; // stack_selection_used_recently
    public Wording PmCalledWithDashWording = Wordings.EmptyWording; // PM_CalledWithDash_wording
    public Wording LastMncWording = Wordings.EmptyWording; // last_mnc_wording
}

public sealed partial class ImperativeNonterminals
{
    private int ExistingLocalNameR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("existing_local_name_NTMR");

    private int NewCallingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_calling_NTMC");

    private int NewCallingUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("new_calling_unarticled_NTMC");
}

public static partial class LocalVariables
{
    public static InterSymbol? Declare(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariables__declare");

    public static LocalVariable? NewCallParameter(CompilerModule cm, StackFrame? frame, Wording W, Kind? K) =>
        throw Seam.NotPorted("LocalVariables__new_call_parameter");

    public static int GetParameterNumber(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariables__get_parameter_number");

    public static LocalVariable? NewOtherParameter(CompilerModule cm, TextStream? identifier) =>
        throw Seam.NotPorted("LocalVariables__new_other_parameter");

    public static InterSymbol? NewOtherAsSymbol(CompilerModule cm, TextStream? identifier) =>
        throw Seam.NotPorted("LocalVariables__new_other_as_symbol");

    public static void OptionsParameterIsNeeded(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("LocalVariables__options_parameter_is_needed");

    public static LocalVariable? OptionsParameter(CompilerModule cm) =>
        throw Seam.NotPorted("LocalVariables__options_parameter");

    public static int IsParameter(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariables__is_parameter");

    public static LocalVariable? NewLetValue(CompilerModule cm, Wording W, Kind? K) =>
        throw Seam.NotPorted("LocalVariables__new_let_value");

    public static void Unprotect(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariables__unprotect");

    public static int Protected(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariables__protected");

    public static LocalVariable? NewInternal(CompilerModule cm, TextStream? identifier) =>
        throw Seam.NotPorted("LocalVariables__new_internal");

    public static InterSymbol? NewInternalAsSymbol(CompilerModule cm, TextStream? identifier) =>
        throw Seam.NotPorted("LocalVariables__new_internal_as_symbol");

    public static LocalVariable? NewInternalCommented(CompilerModule cm, TextStream? identifier, TextStream? comment) =>
        throw Seam.NotPorted("LocalVariables__new_internal_commented");

    public static InterSymbol? NewInternalCommentedAsSymbol(CompilerModule cm, TextStream? identifier, TextStream? comment) =>
        throw Seam.NotPorted("LocalVariables__new_internal_commented_as_symbol");

    public static void AddTableLookup(CompilerModule cm) =>
        throw Seam.NotPorted("LocalVariables__add_table_lookup");

    public static int AreWeUsingTableLookup(CompilerModule cm) =>
        throw Seam.NotPorted("LocalVariables__are_we_using_table_lookup");

    public static LocalVariable? AddSwitchValue(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("LocalVariables__add_switch_value");

    public static LocalVariable? FindInternal(CompilerModule cm, TextStream? identifier) =>
        throw Seam.NotPorted("LocalVariables__find_internal");

    public static LocalVariable? ByIdentifier(CompilerModule cm, TextStream? name) =>
        throw Seam.NotPorted("LocalVariables__by_identifier");

    public static LocalVariable? FindPcalcVar(CompilerModule cm, int v) =>
        throw Seam.NotPorted("LocalVariables__find_pcalc_var");

    public static LocalVariable? GetIthParameter(CompilerModule cm, StackFrame? frame, int i) =>
        throw Seam.NotPorted("LocalVariables__get_ith_parameter");

    public static LocalVariable? ItVariable(CompilerModule cm) =>
        throw Seam.NotPorted("LocalVariables__it_variable");

    public static LocalVariable? Parse(CompilerModule cm, StackFrame? frame, Wording W) =>
        throw Seam.NotPorted("LocalVariables__parse");

    public static LocalVariable? ParseInner(CompilerModule cm, StackFrame? frame, Wording W) =>
        throw Seam.NotPorted("LocalVariables__parse_inner");

    public static void MonitorLocalParsing(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("LocalVariables__monitor_local_parsing");

    public static void UsedCtLocals(CompilerModule cm) =>
        throw Seam.NotPorted("LocalVariables__used_ct_locals");

    public static int LocalParsedRecently(CompilerModule cm, StackFrame? frame) =>
        throw Seam.NotPorted("LocalVariables__local_parsed_recently");

    public static LocalVariable? EnsureCalling(CompilerModule cm, Wording W, Kind? K) =>
        throw Seam.NotPorted("LocalVariables__ensure_calling");

    public static void MakeNecessaryCallings(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("LocalVariables__make_necessary_callings");

    public static int PermitAsNewLocal(CompilerModule cm, ParseNode? found, int asCalling) =>
        throw Seam.NotPorted("LocalVariables__permit_as_new_local");

    public static Kind? Kind(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariables__kind");

    public static void SetKind(CompilerModule cm, LocalVariable? lvar, Kind? K) =>
        throw Seam.NotPorted("LocalVariables__set_kind");

    public static void Log(CompilerModule cm, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariables__log");

    public static void Writer(CompilerModule cm, TextStream? OUT, string? formatString, object? vL) =>
        throw Seam.NotPorted("LocalVariables__writer");

    public static void Write(CompilerModule cm, TextStream? OUT, LocalVariable? lvar) =>
        throw Seam.NotPorted("LocalVariables__write");
}
