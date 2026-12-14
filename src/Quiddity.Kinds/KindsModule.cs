// Ported from Inform 7, kinds module: Chapter 1/Kinds Module.w, with the global kind
// variables of Chapter 2/Familiar Kinds.w and Chapter 2/The Lattice of Kinds.w.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Lexicon;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>
/// The state of the kinds module for one run (upstream's globals in the kinds module),
/// created after the <see cref="LinguisticsModule"/>. Constructing it does what upstream's
/// <c>KindsModule::start</c> does.
/// </summary>
/// <remarks>
/// Where upstream compiles code only when a higher module is present (<c>CORE_MODULE</c>,
/// <c>IF_MODULE</c>, <c>PIPELINE_MODULE</c>) or defines a callback (<c>*_KINDS_CALLBACK</c>),
/// this has a nullable hook or a flag; without it, the module behaves as in a tool which
/// lacks the higher module, such as <c>kinds-test</c>.
/// </remarks>
public sealed partial class KindsModule
{
    /// <summary>Upstream's <c>KIND_CHANGES_DA</c> in every tool which imports this module; the other three follow.</summary>
    public const int DefaultFirstDebugAspect = 14;

    // Upstream's *_KINDERROR values.
    public const int DimensionRedundantKindError = 1;
    public const int DimensionNotBaseKOVKindError = 2;
    public const int NonDimensionalKindError = 3;
    public const int ImproperSubtractionKindError = 4;
    public const int UnitSequenceOverflowKindError = 5;
    public const int DimensionsInconsistentKindError = 6;
    public const int KindUnalterableKindError = 7;
    public const int KindsCircularKindError = 8;
    public const int KindsCircular2KindError = 9;
    public const int LPCantScaleYetKindError = 10;
    public const int LPCantScaleTwiceKindError = 11;
    public const int NeptuneErrorKindError = 12;

    /// <summary>Upstream's <c>KIND_SLOW_MC</c>: names of kinds parsed as common nouns, such as <c>weight</c>.</summary>
    public const uint KindSlowMC = 0x00000008;

    /// <summary>Upstream's <c>KIND_FAST_MC</c>: names of kinds flagged on their single word, such as <c>number</c>.</summary>
    public const uint KindFastMC = 0x01000000;

    public KindsModule(LinguisticsModule linguistics, KindsNonterminals nonterminals,
        int firstDebugAspect = DefaultFirstDebugAspect)
    {
        Linguistics = linguistics;
        Lexicon = linguistics.Lexicon;
        Inflections = linguistics.Inflections;
        Syntax = linguistics.Syntax;
        Words = linguistics.Words;
        Foundation = linguistics.Foundation;
        Nonterminals = nonterminals;
        nonterminals.Module = this;

        KindChangesDA = firstDebugAspect;
        KindCheckingDA = firstDebugAspect + 1;
        KindCreationsDA = firstDebugAspect + 2;
        MatchingDA = firstDebugAspect + 3;

        // Upstream's lexicon calls this module whenever a vocabulary entry is made
        // (ExcerptMeanings::new_vocabulary_attachment); entries made before this module
        // started are flagged now.
        foreach (var ve in Foundation.Memory.LoopOver<VocabularyEntry>())
            NoticeNewVocabulary(ve);
        Lexicon.NewVocabularyAttachmentHook = NoticeNewVocabulary;

        Foundation.Writers.RegisterWriter('u', (stream, format, data) => KindsTextual.Write(this, stream, (Kind?)data));
        Foundation.Writers.RegisterLogger('Q', (stream, data) => KindsDimensions.Logger(this, stream, (UnitSequence?)data));
        Foundation.DebuggingLog.DeclareAspect(KindChangesDA, "kind changes", false, true);
        Foundation.DebuggingLog.DeclareAspect(KindCheckingDA, "kind checking", false, false);
        Foundation.DebuggingLog.DeclareAspect(KindCreationsDA, "kind creations", false, false);
        Foundation.DebuggingLog.DeclareAspect(MatchingDA, "matching", false, false);
        SetInternalNTIs();
    }

    public FoundationModule Foundation { get; }

    public WordsModule Words { get; }

    public SyntaxModule Syntax { get; }

    public InflectionsModule Inflections { get; }

    public LexiconModule Lexicon { get; }

    public LinguisticsModule Linguistics { get; }

    public KindsNonterminals Nonterminals { get; }

    /// <summary>Upstream's <c>KIND_CHANGES_DA</c>.</summary>
    public int KindChangesDA { get; }

    /// <summary>Upstream's <c>KIND_CHECKING_DA</c>.</summary>
    public int KindCheckingDA { get; }

    /// <summary>Upstream's <c>KIND_CREATIONS_DA</c>.</summary>
    public int KindCreationsDA { get; }

    /// <summary>Upstream's <c>MATCHING_DA</c>.</summary>
    public int MatchingDA { get; }

    /// <summary>
    /// The kinds module's part of upstream's <c>ExcerptMeanings::new_vocabulary_attachment</c>:
    /// the names of kind variables, such as <c>K</c> or <c>Ls</c>, are flagged for fast parsing.
    /// </summary>
    private void NoticeNewVocabulary(VocabularyEntry ve)
    {
        if (KindsTextual.ParseVariable(ve) != 0) ve.Flags |= KindFastMC;
    }

    /// <summary>A little Preform optimisation (upstream's <c>KindsModule::set_internal_NTIs</c>).</summary>
    private void SetInternalNTIs()
    {
        var nts = Nonterminals;
        foreach (var nt in new[] { nts.KKind, nts.KKindOfKind, nts.KBaseKind, nts.KKindConstruction,
            nts.KKindVariableTexts, nts.KKindVariable, nts.KFormalVariable, nts.KIrregularKindConstruction,
            nts.KVariableDefinition, nts.KSingleTerm, nts.KOptionalTerm, nts.KTupledTerm, nts.KTupleList })
            Nti.GiveNtReservedIncidenceBit(nt, Nti.CommonNounResNtBit);
    }

    // ------------------------------------------------------------------------
    // Global kind variables

    // The protocol-like kinds of kinds
    public Kind? KValue;
    public Kind? KStoredValue;
    public Kind? KPointerValue;
    public Kind? KSayableValue;
    public Kind? KUnderstandableValue;
    public Kind? KArithmeticValue;
    public Kind? KRealArithmeticValue;
    public Kind? KEnumeratedValue;

    // Punctuation-like special kinds
    public KindConstructor? ConTupleEntry;
    public Kind? KVoid;
    public KindConstructor? ConVoid;
    public Kind? KNil;
    public KindConstructor? ConNil;
    public Kind? KUnknown;
    public KindConstructor? ConUnknown;
    public KindConstructor? ConIntermediate;
    public KindConstructor? ConKindVariable;

    // Standard kinds
    public Kind? KEquation;
    public Kind? KGrammaticalGender;
    public Kind? KNaturalLanguage;
    public Kind? KNumber;
    public Kind? KObject;
    public Kind? KAbstractObject;
    public Kind? KRealNumber;
    public Kind? KResponse;
    public Kind? KSnippet;
    public Kind? KTable;
    public Kind? KText;
    public Kind? KTruthState;
    public Kind? KUnicodeCharacter;
    public Kind? KUseOption;
    public Kind? KVerb;
    public Kind? KVersionNumber;
    public Kind? KRulebookOutcome;
    public Kind? KUnderstanding;

    // Standard constructors
    public KindConstructor? ConListOf;
    public KindConstructor? ConDescription;
    public KindConstructor? ConRelation;
    public KindConstructor? ConRule;
    public KindConstructor? ConRulebook;
    public KindConstructor? ConActivity;
    public KindConstructor? ConPhrase;
    public KindConstructor? ConProperty;
    public KindConstructor? ConTableColumn;
    public KindConstructor? ConCombination;
    public KindConstructor? ConVariable;

    /// <summary>Upstream's <c>latest_base_kind_of_value</c>.</summary>
    public Kind? LatestBaseKindOfValue;

    /// <summary>Upstream's <c>values_of_kind_variables</c>, indexed 1 (A) to 26 (Z).</summary>
    public Kind?[] ValuesOfKindVariables { get; } = new Kind?[Latticework.MaxKindVariables];

    /// <summary>Upstream's <c>kind_checker_mode</c>, one of the <c>Latticework.MatchKindVariables*</c> values.</summary>
    public int KindCheckerMode { get; set; } = Latticework.MatchKindVariablesAsSymbols;

    /// <summary>Upstream's <c>kind_parsing_mode</c>.</summary>
    public int KindParsingMode { get; set; } = KindsTextual.NormalKindParsing;

    // Statistics kept for tracking memory usage
    public int NoBaseKindsCreated;
    public int NoIntermediateKindsCreated;
    public int NoConstructedKindsCreated;

    // State of the Neptune interpreter
    internal KindConstructor? ConstructorDescribed;
    internal AdditionalPropertySet? AdditionalPropertySetDescribed;
    internal KindMacroDefinition? CurrentKm;
    internal KindTemplateDefinition? CurrentKindTemplate;
    internal TextStream? KindRecording;

    // ------------------------------------------------------------------------
    // Hooks for client tools and higher modules

    /// <summary>
    /// Upstream's <c>PROBLEM_KINDS_CALLBACK</c>: called with the error number, the node,
    /// the error text and two kinds, in place of printing an error at the command line.
    /// </summary>
    public Action<int, ParseNode?, TextStream?, Kind?, Kind?>? ProblemKindsCallback { get; set; }

    /// <summary>Upstream's <c>HIERARCHY_GET_SUPER_KINDS_CALLBACK</c>: the superkind of a kind, if the client knows it.</summary>
    public Func<Kind, Kind?>? HierarchyGetSuperKindsCallback { get; set; }

    /// <summary>
    /// Upstream's <c>HIERARCHY_ALLOWS_SOMETIMES_MATCH_KINDS_CALLBACK</c>: whether a kind can
    /// contain sometimes-matching subkind instances. Without it, every kind can.
    /// </summary>
    public Func<Kind, bool>? HierarchyAllowsSometimesMatchKindsCallback { get; set; }

    /// <summary>Upstream's <c>HIERARCHY_MOVE_KINDS_CALLBACK</c>: makes the first kind a subkind of the second.</summary>
    public Action<Kind, Kind?>? HierarchyMoveKindsCallback { get; set; }

    /// <summary>Upstream's <c>HIERARCHY_VETO_MOVE_KINDS_CALLBACK</c>: whether to veto making the first kind a subkind of the second.</summary>
    public Func<Kind, Kind?, bool>? HierarchyVetoMoveKindsCallback { get; set; }

    /// <summary>
    /// Upstream's <c>NEW_BASE_KINDS_CALLBACK</c>: called with the new base kind, its superkind,
    /// its identifier and its name whenever a new arity-0 constructor is made.
    /// </summary>
    public Action<Kind, Kind?, TextStream?, Wording>? NewBaseKindsCallback { get; set; }

    /// <summary>Upstream's <c>NOTIFY_NATURAL_LANGUAGE_KINDS_CALLBACK</c>: called when the kind "natural language" is made.</summary>
    public Action<Kind>? NotifyNaturalLanguageKindsCallback { get; set; }

    /// <summary>
    /// Upstream's <c>REGISTER_NOUN_KINDS_CALLBACK</c>: registers the common noun for a new base
    /// kind with its superkind, name and constructor. Without it, the kinds module makes the
    /// noun itself.
    /// </summary>
    public Func<Kind, Kind?, Wording, KindConstructor, Noun?>? RegisterNounKindsCallback { get; set; }

    /// <summary>Upstream's <c>DETERMINE_SCALE_FACTOR_KINDS_CALLBACK</c>: the scale factor of a kind. Without it, 1.</summary>
    public Func<Kind, int>? DetermineScaleFactorKindsCallback { get; set; }

    /// <summary>Upstream's <c>KIND_VARIABLE_FROM_CONTEXT</c>: the current value of kind variable 1 (A) to 26 (Z), if any.</summary>
    public Func<int, Kind?>? KindVariableFromContext { get; set; }

    /// <summary>Upstream's <c>PROTECTED_MODEL_PROCEDURE</c>, run before the hierarchy of kinds is changed.</summary>
    public Action? ProtectedModelProcedure { get; set; }

    /// <summary>Whether the core module is present (upstream's <c>CORE_MODULE</c>).</summary>
    public bool CoreModulePresent { get; set; }

    /// <summary>
    /// In the core module's presence, called when a constructor is created, to give it its
    /// compilation data and its inference subject (upstream's
    /// <c>RTKindConstructors::new_compilation_data</c> and <c>KindSubjects::new</c>).
    /// </summary>
    public Action<KindConstructor>? NewConstructorHook { get; set; }

    /// <summary>In the core module's presence, whether the "parsing" feature is inactive (upstream's <c>FEATURE_INACTIVE(parsing)</c>).</summary>
    public Func<bool>? ParsingFeatureInactive { get; set; }

    /// <summary>In the core module's presence, the natural language of the source text (upstream's <c>Task::language_of_syntax</c>).</summary>
    public Func<object?>? LanguageOfSyntax { get; set; }

    /// <summary>Whether the if module is present (upstream's <c>IF_MODULE</c>), which supplies the next two kinds.</summary>
    public bool IfModulePresent { get; set; }

    /// <summary>The if module's <c>K_stored_action</c>.</summary>
    public Kind? KStoredAction { get; set; }

    /// <summary>The if module's <c>K_action_name</c>.</summary>
    public Kind? KActionName { get; set; }

    /// <summary>Whether the pipeline module is present (upstream's <c>PIPELINE_MODULE</c>): units are then indexed in HTML.</summary>
    public bool PipelineModulePresent { get; set; }

    // ------------------------------------------------------------------------
    // Problems

    /// <summary>
    /// Upstream's <c>KindsModule::problem_handler</c>: issues an error, or passes it to the
    /// <see cref="ProblemKindsCallback"/> if there is one.
    /// </summary>
    public void ProblemHandler(int errNo, ParseNode? pn, TextStream? e, Kind? k1, Kind? k2)
    {
        if (ProblemKindsCallback is not null)
        {
            ProblemKindsCallback(errNo, pn, e, k1, k2);
            return;
        }
        var f = Foundation;
        var text = Str.New();
        if (pn is not null) f.WriteTo(text, "%+W", Node.GetText(pn));
        if (e is not null) f.WriteTo(text, "%S", e);
        switch (errNo)
        {
            case DimensionRedundantKindError:
                f.Errors.WithText("multiplication rule given twice: %S", text);
                break;
            case DimensionNotBaseKOVKindError:
                f.Errors.WithText("multiplication rule too complex: %S", text);
                break;
            case NonDimensionalKindError:
                f.Errors.WithText("multiplication rule quotes non-numerical kinds: %S", text);
                break;
            case ImproperSubtractionKindError:
                f.Errors.WithText("subtraction rules can only subtract a dimensionless kind from itself", text);
                break;
            case UnitSequenceOverflowKindError:
                f.Errors.WithText("multiplication rule far too complex: %S", text);
                break;
            case DimensionsInconsistentKindError:
                f.Errors.WithText("multiplication rule creates inconsistency: %S", text);
                break;
            case KindUnalterableKindError:
                f.Errors.WithText("making this subkind would lead to a contradiction: %S", text);
                break;
            case KindsCircularKindError:
                f.Errors.WithText("making this subkind would lead to a circularity: %S", text);
                break;
            case KindsCircular2KindError:
                f.Errors.WithText("making this subkind would a kind being its own subkind: %S", text);
                break;
            case LPCantScaleYetKindError:
                f.Errors.WithText("tries to scale a value with no point of reference: %S", text);
                break;
            case LPCantScaleTwiceKindError:
                f.Errors.WithText("tries to scale a value which has already been scaled: %S", text);
                break;
            case NeptuneErrorKindError:
                f.Errors.WithText("error in Neptune file: %S", text);
                break;
            default:
                InternalErrorException.Raise("unimplemented problem message", "services/kinds-module/Chapter 1/Kinds Module.w", 115);
                break;
        }
    }
}
