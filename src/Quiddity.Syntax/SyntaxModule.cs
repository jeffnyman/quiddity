// Ported from Inform 7, syntax module: Chapter 1/Syntax Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Syntax;

/// <summary>
/// What a tool tells the syntax module when starting it: how many node types,
/// categories and annotation types its modules enumerate between them, and the
/// higher modules' functions which upstream's <c>SyntaxModule::start</c> calls back to
/// create their node types and grant their permissions (upstream's
/// <c>*_SYNTAX_CALLBACK</c> functions of those kinds). The defaults are those of a tool
/// with no module above syntax, such as <c>syntax-test</c>.
/// </summary>
public sealed class SyntaxSetup
{
    /// <summary>Upstream's <c>NO_DEFINED_NT_VALUES</c> in the tool: 17 here, 23 in <c>inbuild</c>, 70 in <c>inform7</c>.</summary>
    public int NoDefinedNtValues { get; init; } = NodeType.SyntaxNtValues;

    /// <summary>Upstream's <c>NO_DEFINED_NCAT_VALUES</c> in the tool: 4 here and in <c>inbuild</c>, 9 in <c>inform7</c>.</summary>
    public int NoDefinedNcatValues { get; init; } = NodeType.SyntaxNcatValues;

    /// <summary>Upstream's <c>NO_DEFINED_ANNOT_VALUES</c> in the tool: 7 here, 9 in <c>inbuild</c>, 131 in <c>inform7</c>.</summary>
    public int NoDefinedAnnotValues { get; init; } = Annotations.SyntaxAnnotValues;

    /// <summary>Upstream's <c>NODE_METADATA_SETUP_SYNTAX_CALLBACK</c>.</summary>
    public Action<SyntaxModule>? NodeMetadataSetup { get; init; }

    /// <summary>Upstream's <c>MORE_NODE_METADATA_SETUP_SYNTAX_CALLBACK</c>.</summary>
    public Action<SyntaxModule>? MoreNodeMetadataSetup { get; init; }

    /// <summary>Upstream's <c>EVEN_MORE_NODE_METADATA_SETUP_SYNTAX_CALLBACK</c>.</summary>
    public Action<SyntaxModule>? EvenMoreNodeMetadataSetup { get; init; }

    /// <summary>Upstream's <c>PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK</c>.</summary>
    public Action<SyntaxModule>? ParentagePermissions { get; init; }

    /// <summary>Upstream's <c>MORE_PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK</c>.</summary>
    public Action<SyntaxModule>? MoreParentagePermissions { get; init; }

    /// <summary>Upstream's <c>EVEN_MORE_PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK</c>.</summary>
    public Action<SyntaxModule>? EvenMoreParentagePermissions { get; init; }

    /// <summary>Upstream's <c>ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK</c>.</summary>
    public Action<SyntaxModule>? AnnotationPermissions { get; init; }

    /// <summary>Upstream's <c>MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK</c>.</summary>
    public Action<SyntaxModule>? MoreAnnotationPermissions { get; init; }

    /// <summary>Upstream's <c>EVEN_MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK</c>.</summary>
    public Action<SyntaxModule>? EvenMoreAnnotationPermissions { get; init; }

    /// <summary>Upstream's <c>STILL_MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK</c>.</summary>
    public Action<SyntaxModule>? StillMoreAnnotationPermissions { get; init; }
}

/// <summary>
/// The nonterminals the syntax module defines, which are registered with the words
/// module (upstream registers them in <c>WordsModule::start</c>): pass
/// <see cref="Register"/> to the <see cref="WordsModule"/> constructor, after any
/// module below syntax and before any above, then give this object to the
/// <see cref="SyntaxModule"/>.
/// </summary>
public sealed class SyntaxNonterminals
{
    /// <summary>The syntax module, which exists only once the nonterminals are registered.</summary>
    public SyntaxModule? Module { get; internal set; }

    /// <summary><c>&lt;if-start-of-source-text&gt;</c>.</summary>
    public Nonterminal IfStartOfSourceText { get; private set; } = null!;

    /// <summary><c>&lt;list-or-division&gt;</c>.</summary>
    public Nonterminal ListOrDivision { get; private set; } = null!;

    public void Register(Nonterminals nts)
    {
        IfStartOfSourceText = nts.InternalNonterminal("<if-start-of-source-text>", IfStartOfSourceTextR, 0, 0);
        ListOrDivision = nts.RegisterNonterminal("<list-or-division>", BasicNonterminals.PassProductionNumber);
    }

    private int IfStartOfSourceTextR(Wording wd, ref int x, ref object? xp)
    {
        var m = Module!;
        var lexer = m.Words.Lexer;
        var w1 = Wordings.FirstWn(wd);
        while (w1 >= 0)
        {
            if (w1 == m.Sfsm.MainSourceStartWn) return 1;
            // Upstream reads the word before word 0 here, outside the lexer's array,
            // when the main source does not start at word 0: that word is never a
            // paragraph break.
            if (w1 == 0 || !lexer.CompareWord(w1 - 1, m.Words.Vocabulary.ParBreakV)) return 0;
            w1--;
        }
        return 0;
    }
}

/// <summary>
/// The state of the syntax module for one run (upstream's globals in the syntax
/// module), created after the <see cref="WordsModule"/>. Constructing it does what
/// upstream's <c>SyntaxModule::start</c> does.
/// </summary>
/// <remarks>
/// Where upstream compiles code only when a higher module defines a callback or
/// constant (<c>*_SYNTAX_CALLBACK</c>, <c>list_node_type</c>, <c>IMPERATIVE_NT</c>,
/// <c>CORE_MODULE</c>, <c>SUPERVISOR_MODULE</c>), this has a nullable hook which the
/// higher module installs; without it, the module behaves as in a tool which lacks
/// the higher module. The callbacks which upstream makes during the start are given
/// in a <see cref="SyntaxSetup"/>.
/// </remarks>
public sealed class SyntaxModule
{
    public SyntaxModule(WordsModule words, SyntaxNonterminals nonterminals, SyntaxSetup? setup = null)
    {
        Words = words;
        Foundation = words.Foundation;
        Nonterminals = nonterminals;
        nonterminals.Module = this;
        Setup = setup ?? new SyntaxSetup();
        NoDefinedNtValues = Setup.NoDefinedNtValues;
        MaxAnnotNumber = Setup.NoDefinedAnnotValues + 1;
        ParentageAllowed = new bool[Setup.NoDefinedNcatValues, Setup.NoDefinedNcatValues];
        NodeTypeMetadatas = new NodeTypeMetadata?[NoDefinedNtValues];
        AnnotationAllowed = new bool[NoDefinedNtValues, MaxAnnotNumber + 1];
        KnownAnnotationTypes = new ParseNodeAnnotationType?[MaxAnnotNumber];
        for (var i = 0; i < PreformCache.NumberOfCachedNonterminals; i++) ContextualCache[i] = new ExpressionCache();

        var nts = words.Nonterminals;
        DividingSentence = nts.Find(words.Vocabulary.EntryForText("<dividing-sentence>"));
        StructuralSentence = nts.Find(words.Vocabulary.EntryForText("<structural-sentence>"));
        LanguageModifyingSentence = nts.Find(words.Vocabulary.EntryForText("<language-modifying-sentence>"));
        CommaDivisibleSentence = nts.Find(words.Vocabulary.EntryForText("<comma-divisible-sentence>"));

        NodeType.MakeParentageAllowedTable(this);
        NodeType.MetadataSetup(this);
        Annotations.MakeAnnotationAllowedTable(this);
        var writers = Foundation.Writers;
        writers.RegisterWriter('P', (stream, format, data) => Node.WriteNode(this, stream, (ParseNode?)data));
        writers.RegisterLogger('m', (stream, data) => Node.LogTree(this, stream, (ParseNode?)data));
        writers.RegisterLogger('N', (stream, data) => NodeType.Log(this, stream, NodeTypeArgument(data)));
        writers.RegisterLogger('P', (stream, data) => Node.LogNode(this, stream, (ParseNode?)data));
        writers.RegisterLogger('T', (stream, data) => Node.LogSubtree(this, stream, (ParseNode?)data));
        Annotations.Begin(this);
    }

    // Upstream's $N takes an int, which callers often cast from a node type.
    private static uint NodeTypeArgument(object? data) => data switch
    {
        uint u => u,
        int i => unchecked((uint)i),
        _ => InternalErrorException.Raise<uint>("$N needs a node type"),
    };

    public FoundationModule Foundation { get; }

    public WordsModule Words { get; }

    /// <summary>The syntax module's own nonterminals.</summary>
    public SyntaxNonterminals Nonterminals { get; }

    /// <summary>What the tool gave when starting the module.</summary>
    public SyntaxSetup Setup { get; }

    /// <summary>Upstream's <c>NO_DEFINED_NT_VALUES</c>.</summary>
    public int NoDefinedNtValues { get; }

    /// <summary>Upstream's <c>MAX_ANNOT_NUMBER</c>.</summary>
    public int MaxAnnotNumber { get; }

    // ------------------------------------------------------------------------
    // Nonterminals which the client defines (or a test driver), found by name.

    /// <summary><c>&lt;dividing-sentence&gt;</c>: a heading level 1 to 7, -1 for "begins here", -2 for "ends here".</summary>
    public Nonterminal DividingSentence { get; }

    /// <summary><c>&lt;structural-sentence&gt;</c>, whose compositor sets <see cref="SyntaxFsmState.Nt"/>.</summary>
    public Nonterminal StructuralSentence { get; }

    /// <summary><c>&lt;language-modifying-sentence&gt;</c>.</summary>
    public Nonterminal LanguageModifyingSentence { get; }

    /// <summary><c>&lt;comma-divisible-sentence&gt;</c>.</summary>
    public Nonterminal CommaDivisibleSentence { get; }

    // ------------------------------------------------------------------------
    // Upstream's globals.

    internal bool[,] ParentageAllowed { get; }

    internal NodeTypeMetadata?[] NodeTypeMetadatas { get; }

    internal bool[,] AnnotationAllowed { get; }

    internal ParseNodeAnnotationType?[] KnownAnnotationTypes { get; }

    /// <summary>
    /// The sentence being looked at during a traverse (upstream's <c>current_sentence</c>):
    /// always a child of the tree root, and usually a SENTENCE node.
    /// </summary>
    public ParseNode? CurrentSentence { get; set; }

    /// <summary>The state of sentence breaking (upstream's <c>sfsm</c>).</summary>
    public SyntaxFsmState Sfsm { get; } = new();

    /// <summary>The caches of <see cref="PreformCache"/> (upstream's <c>contextual_cache</c>).</summary>
    public ExpressionCache[] ContextualCache { get; } = new ExpressionCache[PreformCache.NumberOfCachedNonterminals];

    internal bool ExpressionCacheHasBeenUsed { get; set; }

    internal int PnLogToken { get; set; }

    /// <summary>The statistics gathered by <see cref="VerifyTree.VerifyIntegrity"/> (upstream's <c>tree_stats_*</c>).</summary>
    public int TreeStatsSize { get; internal set; }

    public int TreeStatsDepth { get; internal set; }

    public int TreeStatsWidth { get; internal set; }

    // ------------------------------------------------------------------------
    // Hooks for higher modules.

    /// <summary>Logs a node type which is not enumerated (upstream's <c>LOG_UNENUMERATED_NODE_TYPES_SYNTAX_CALLBACK</c>).</summary>
    public Action<TextStream?, uint>? LogUnenumeratedNodeTypes { get; set; }

    /// <summary>Whether nodes of a type are sentences (upstream's <c>IS_SENTENCE_NODE_SYNTAX_CALLBACK</c>).</summary>
    public Func<uint, bool>? IsSentenceNode { get; set; }

    /// <summary>
    /// Extra parentage permissions, given the parent's type and category and the child's
    /// (upstream's <c>PARENTAGE_EXCEPTIONS_SYNTAX_CALLBACK</c>).
    /// </summary>
    public Func<uint, int, uint, int, bool>? ParentageExceptions { get; set; }

    /// <summary>Whether nodes of a type may not change type (upstream's <c>IMMUTABLE_NODE</c>).</summary>
    public Func<uint, bool>? ImmutableNode { get; set; }

    /// <summary>Deep-copies the data in an annotation, given the copy and the original (upstream's <c>ANNOTATION_COPY_SYNTAX_CALLBACK</c>).</summary>
    public Action<ParseNodeAnnotation, ParseNodeAnnotation>? AnnotationCopy { get; set; }

    /// <summary>The result of a Preform parse which fails (upstream's <c>UNKNOWN_PREFORM_RESULT_SYNTAX_CALLBACK</c>).</summary>
    public Func<Wording, ParseNode?>? UnknownPreformResult { get; set; }

    /// <summary>
    /// Offered each new reading about to join an existing one, returning true if it has
    /// dealt with it (upstream's <c>AMBIGUITY_JOIN_SYNTAX_CALLBACK</c>).
    /// </summary>
    public Func<ParseNode, ParseNode?, bool>? AmbiguityJoin { get; set; }

    /// <summary>Makes the heading tree of a new syntax tree (upstream's <c>NEW_HEADING_TREE_SYNTAX_CALLBACK</c>).</summary>
    public Func<ParseNodeTree, object?>? NewHeadingTree { get; set; }

    /// <summary>
    /// Told of each new HEADING node, with the project reference, and returning false if
    /// the material under it is to be skipped (upstream's <c>NEW_HEADING_SYNTAX_CALLBACK</c>).
    /// </summary>
    public Func<ParseNodeTree, ParseNode, object?, bool>? NewHeading { get; set; }

    /// <summary>The node type of rule bodies, whose contents a summary omits (upstream's <c>IMPERATIVE_NT</c>).</summary>
    public uint? ImperativeNt { get; set; }

    /// <summary>The node type given to rule preambles (upstream's <c>list_node_type</c>); without it there is no rule mode.</summary>
    public uint? ListNodeType { get; set; }

    /// <summary>The node type given to the phrases of a rule (upstream's <c>list_entry_node_type</c>).</summary>
    public uint? ListEntryNodeType { get; set; }

    /// <summary>Whether a phrase introduces a block, such as "if ...:" (upstream's <c>ControlStructures::detect</c>).</summary>
    public Func<Wording, bool>? DetectControlStructure { get; set; }

    /// <summary>The core module's <c>colon_block_command_ANNOT</c>, given to such phrases when present.</summary>
    public int? ColonBlockCommandAnnot { get; set; }

    /// <summary>The supervisor module's <c>&lt;heading&gt;</c>, whose second range is the scene of a dialogue section.</summary>
    public Nonterminal? HeadingNonterminal { get; set; }

    /// <summary>Whether a colon at a word divides a sentence (upstream's <c>DIVIDE_AT_COLON_SYNTAX_CALLBACK</c>).</summary>
    public Func<int, bool>? DivideAtColon { get; set; }

    /// <summary>
    /// Reports a syntax error, given its number, text, problem reference and word
    /// (upstream's <c>PROBLEM_SYNTAX_CALLBACK</c>); without it, errors go to
    /// <see cref="FoundationModule.Errors"/>.
    /// </summary>
    public Action<int, Wording, object?, int>? SyntaxProblem { get; set; }

    /// <summary>Told of each BEGINHERE or ENDHERE node (upstream's <c>BEGIN_OR_END_HERE_SYNTAX_CALLBACK</c>).</summary>
    public Action<ParseNode, object?>? BeginOrEndHere { get; set; }

    /// <summary>Told when a tree first contains dialogue (upstream's <c>DIALOGUE_WARNING_SYNTAX_CALLBACK</c>).</summary>
    public Action? DialogueWarning { get; set; }

    /// <summary>Told of each language element sentence (upstream's <c>LANGUAGE_ELEMENT_SYNTAX_CALLBACK</c>).</summary>
    public Action<Wording>? LanguageElement { get; set; }

    /// <summary>Told of each new nonstructural SENTENCE node (upstream's <c>NEW_NONSTRUCTURAL_SENTENCE_SYNTAX_CALLBACK</c>).</summary>
    public Action<ParseNode>? NewNonstructuralSentence { get; set; }
}
