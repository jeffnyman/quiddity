// Ported from Inform 7, the compiler group: the state of a compilation.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler;

/// <summary>
/// The state of the compiler group for one run: the module objects of the lower
/// modules it uses, and one state object for each of its own modules, holding
/// upstream's globals for that module. Every function of the group takes it first.
/// </summary>
public sealed partial class CompilerModule
{
    public FoundationModule Foundation { get; set; } = null!;
    public LiterateModule Literate { get; set; } = null!;
    public WordsModule Words { get; set; } = null!;
    public SyntaxModule Syntax { get; set; } = null!;
    public HtmlModule Html { get; set; } = null!;
    public ArchModule Arch { get; set; } = null!;
    public ProblemsModule Problems { get; set; } = null!;
    public InflectionsModule Inflections { get; set; } = null!;
    public LexiconModule Lexicon { get; set; } = null!;
    public LinguisticsModule Linguistics { get; set; } = null!;
    public KindsModule Kinds { get; set; } = null!;
    public CalculusModule Calculus { get; set; } = null!;
    public BytecodeModule Bytecode { get; set; } = null!;
    public BuildingModule Building { get; set; } = null!;
    public SupervisorModule Supervisor { get; set; } = null!;
    public PipelineModule Pipeline { get; set; } = null!;
    public FinalModule Final { get; set; } = null!;
    public IndexModule Index { get; set; } = null!;

    public CoreModule Core { get; } = new();
    public AssertionsModule Assertions { get; } = new();
    public ValuesModule Values { get; } = new();
    public KnowledgeModule Knowledge { get; } = new();
    public ImperativeModule Imperative { get; } = new();
    public RuntimeModule Runtime { get; } = new();
    public IFModule If { get; } = new();
    public MultimediaModule Multimedia { get; } = new();

    /// <summary>
    /// Quiddity's own: called with each problem or warning as it is issued (see
    /// <see cref="ProblemsModule.ProblemIssued"/>). Set it before the run starts.
    /// </summary>
    public Action<IssuedProblem>? ProblemIssued { get; set; }

    /// <summary>
    /// Quiddity's own: called as the compilation advances, with the percentage done and the
    /// name of the stage reached (as upstream's <c>-progress</c> prints them, but whether
    /// or not they are printed, and on every change of percentage). Set it before the run starts.
    /// </summary>
    public Action<int, string>? ProgressReported { get; set; }
    public MainModule Main { get; } = new();
}
