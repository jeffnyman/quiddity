// Ported from Inform 7, assertions module: Chapter 7/Equations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>equation</c>.</summary>
public sealed class Equation : Allocated
{
    public Wording EquationText;
    public Wording EquationNoText;
    public Wording EquationNameText;
    public Wording WhereText;
    public Wording UsageText;
    public ParseNode? EquationCreatedAt;
    public int ExaminedAlready;
    public EquationNode? ParsedEquation;
    public EquationSymbol? SymbolList;
    public EquationCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>equation_symbol</c>.</summary>
public sealed class EquationSymbol : Allocated
{
    public Wording Name;
    public Kind? VarKind;
    public IdBody? FunctionNotated;
    public ParseNode? VarConst;
    public int TempConstant;
    public EquationSymbol? Next;
    public LocalVariable? LocalMap;
    public int PromoteLocalToReal;
}

/// <summary>Upstream's <c>equation_node</c>.</summary>
public sealed class EquationNode : Allocated
{
    public int EqnType;
    public int EqnOperation;
    public int EnodeArity;
    public EquationNode?[] EnodeOperands = new EquationNode?[2];
    public ParseNode? LeafConstant;
    public EquationSymbol? LeafSymbol;
    public GeneralisedKind GKBefore;
    public GeneralisedKind GKAfter;
    public int EnodePromotion;
    public int RationalN;
    public int RationalM;
}

public sealed partial class AssertionsModule
{
    public const int ConstantEqn = 1; // CONSTANT_EQN
    public const int SymbolEqn = 2; // SYMBOL_EQN
    public const int OperationEqn = 3; // OPERATION_EQN
    public const int OpenBracketEqn = 4; // OPEN_BRACKET_EQN
    public const int CloseBracketEqn = 5; // CLOSE_BRACKET_EQN
    public const int EndEqn = 6; // END_EQN
    public const int ImplicitTimesOperation = 100; // IMPLICIT_TIMES_OPERATION
    public const int ImplicitApplicationOperation = 101; // IMPLICIT_APPLICATION_OPERATION
    public const int MaxEqnArity = 2; // MAX_EQN_ARITY
    public const int EqwIdentifiesKind = 1; // EQW_IDENTIFIES_KIND
    public const int EqwIdentifiesValue = 2; // EQW_IDENTIFIES_VALUE
    public const int EqwIdentifiesNothing = 3; // EQW_IDENTIFIES_NOTHING
    public const int EqwIdentifiesProblem = 4; // EQW_IDENTIFIES_PROBLEM
    public const int MaxEnodesInExpression = 100; // MAX_ENODES_IN_EXPRESSION

    public EquationSymbol? StandardEquationSymbols; // standard_equation_symbols
    public Equation? EquationBeingDeclared; // equation_being_declared
    public int EquationDeclaredTemporarily; // equation_declared_temporarily
    public int EqSymbolWn = -1; // eq_symbol_wn
    public int SrSp; // SR_sp
    public EquationNode?[] SrStack = new EquationNode?[102]; // SR_stack
    public int EmitterSp; // emitter_sp
    public EquationNode?[] EmitterStack = new EquationNode?[102]; // emitter_stack
    public int FloatTerminalNodes; // float_terminal_nodes
}

public sealed partial class AssertionsNonterminals
{
    private int EquationNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("equation_name_NTMC");

    private int TextEndingInCommaC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("text_ending_in_comma_NTMC");

    private int EquationNamesConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("equation_names_construction_NTMC");

    private int EquationWhereC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("equation_where_NTMC");

    private int EquationWhereListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("equation_where_list_NTMC");

    private int EquationWhereTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("equation_where_tail_NTMC");

    private int EquationWhereSettingEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("equation_where_setting_entry_NTMC");

    private int EquationWhereSettingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("equation_where_setting_NTMC");

    private int EquationSymbolC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("equation_symbol_NTMC");

    private int ValidEquationSymbolR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("valid_equation_symbol_NTMR");
}

public static partial class Equations
{
    public static Equation? NewAt(CompilerModule cm, ParseNode? p, int anonymous) =>
        throw Seam.NotPorted("Equations__new_at");

    public static Equation? New(CompilerModule cm, Wording W, int anonymous) =>
        throw Seam.NotPorted("Equations__new");

    public static void SetWherewithal(CompilerModule cm, Equation? eqn, Wording W) =>
        throw Seam.NotPorted("Equations__set_wherewithal");

    public static void TraverseToStock(CompilerModule cm) =>
        throw Seam.NotPorted("Equations__traverse_to_stock");

    public static void Examine(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("Equations__examine");

    public static int EqnDeclareSymbols(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("Equations__eqn_declare_symbols");

    public static int EqnDeclareVariablesInner(CompilerModule cm, Equation? eqn, Wording W, int temp) =>
        throw Seam.NotPorted("Equations__eqn_declare_variables_inner");

    public static int EqnDecVar(CompilerModule cm, Equation? eqn, Wording W, int X, object? XP) =>
        throw Seam.NotPorted("Equations__eqn_dec_var");

    public static void EqnRemoveTempVariables(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("Equations__eqn_remove_temp_variables");

    public static void DeclareLocalVariables(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("Equations__declare_local_variables");

    public static void DeclareLocal(CompilerModule cm, Equation? eqn, Wording W, Kind? K) =>
        throw Seam.NotPorted("Equations__declare_local");

    public static void EqnDeclareStandardSymbols(CompilerModule cm) =>
        throw Seam.NotPorted("Equations__eqn_declare_standard_symbols");

    public static EquationSymbol? EqnAddSymbol(CompilerModule cm, Equation? eqn, Wording W, Kind? K, ParseNode? spec) =>
        throw Seam.NotPorted("Equations__eqn_add_symbol");

    public static int EquationSymbolLegal(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Equations__equation_symbol_legal");

    public static EquationNode? EnodeNew(CompilerModule cm, int t) =>
        throw Seam.NotPorted("Equations__enode_new");

    public static EquationNode? EnodeNewOp(CompilerModule cm, int op) =>
        throw Seam.NotPorted("Equations__enode_new_op");

    public static EquationNode? EnodeNewSymbol(CompilerModule cm, EquationSymbol? ev) =>
        throw Seam.NotPorted("Equations__enode_new_symbol");

    public static EquationNode? EnodeNewConstant(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Equations__enode_new_constant");

    public static void LogEquationNode(CompilerModule cm, EquationNode? tok) =>
        throw Seam.NotPorted("Equations__log_equation_node");

    public static void LogEquationNodeInner(CompilerModule cm, EquationNode? tok, int d) =>
        throw Seam.NotPorted("Equations__log_equation_node_inner");

    public static EquationNode? EqnParse(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("Equations__eqn_parse");

    public static int MultiplicationIsImplied(CompilerModule cm, EquationNode? previousToken, EquationNode? token) =>
        throw Seam.NotPorted("Equations__multiplication_is_implied");

    public static int ApplicationIsImplied(CompilerModule cm, EquationNode? previousToken, EquationNode? token) =>
        throw Seam.NotPorted("Equations__application_is_implied");

    public static void LogSrStacks(CompilerModule cm) =>
        throw Seam.NotPorted("Equations__log_sr_stacks");

    public static void EnodeSrStart(CompilerModule cm) =>
        throw Seam.NotPorted("Equations__enode_sr_start");

    public static EquationNode? EnodeSrResult(CompilerModule cm) =>
        throw Seam.NotPorted("Equations__enode_sr_result");

    public static int EnodeSrToken(CompilerModule cm, Equation? eqn, EquationNode? tok) =>
        throw Seam.NotPorted("Equations__enode_sr_token");

    public static int EnodeEmit(CompilerModule cm, EquationNode? tok) =>
        throw Seam.NotPorted("Equations__enode_emit");

    public static int EnodeLt(CompilerModule cm, EquationNode? tok1, EquationNode? tok2) =>
        throw Seam.NotPorted("Equations__enode_lt");

    public static int EnodeEq(CompilerModule cm, EquationNode? tok1, EquationNode? tok2) =>
        throw Seam.NotPorted("Equations__enode_eq");

    public static int EnodeGt(CompilerModule cm, EquationNode? tok1, EquationNode? tok2) =>
        throw Seam.NotPorted("Equations__enode_gt");

    public static int FFunction(CompilerModule cm, EquationNode? tok) =>
        throw Seam.NotPorted("Equations__f_function");

    public static int GFunction(CompilerModule cm, EquationNode? tok) =>
        throw Seam.NotPorted("Equations__g_function");

    public static int EqnTypecheck(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("Equations__eqn_typecheck");

    public static int EnodeCountEquals(CompilerModule cm, EquationNode? tok) =>
        throw Seam.NotPorted("Equations__enode_count_equals");

    public static int EnodeIsEquals(CompilerModule cm, EquationNode? tok) =>
        throw Seam.NotPorted("Equations__enode_is_equals");

    public static int EnodeTypecheck(CompilerModule cm, Equation? eqn, EquationNode? tok) =>
        throw Seam.NotPorted("Equations__enode_typecheck");

    public static void PromoteSubequation(CompilerModule cm, Equation? eqn, EquationNode? tok, int deeply) =>
        throw Seam.NotPorted("Equations__promote_subequation");

    public static void DemoteSubequation(CompilerModule cm, Equation? eqn, EquationNode? tok) =>
        throw Seam.NotPorted("Equations__demote_subequation");

    public static int EqnRearrange(CompilerModule cm, Equation? eqn, EquationSymbol? toSolve) =>
        throw Seam.NotPorted("Equations__eqn_rearrange");

    public static int EnodeCountVar(CompilerModule cm, EquationNode? tok, EquationSymbol? toSolve) =>
        throw Seam.NotPorted("Equations__enode_count_var");

    public static void PerformEquationInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        throw Seam.NotPorted("Equations__perform_equation_internal_test");

    public static void Log(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("Equations__log");

    public static void LogEquationParsed(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("Equations__log_equation_parsed");
}
