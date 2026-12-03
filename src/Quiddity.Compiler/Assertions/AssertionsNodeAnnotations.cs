// Accessors for the parse-node annotations which the core and if modules define
// (upstream's MAKE_ANNOTATION_FUNCTIONS), as the assertions module uses them.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>
/// Upstream's <c>Node::get_X</c> and <c>Node::set_X</c> for the object annotations of
/// the core and if modules: each is an <see cref="ObjectAnnotation{T}"/>, which holds
/// nothing but the annotation's ID.
/// </summary>
public static class AssertionsNodeAnnotations
{
    public static readonly ObjectAnnotation<CompilationUnit> Unit = new(CoreModule.UnitAnnot);
    public static readonly ObjectAnnotation<DialogueBeat> BeatDefinedHere = new(CoreModule.BeatDefinedHereAnnot);
    public static readonly ObjectAnnotation<ImperativeDefn> Impdef = new(CoreModule.ImpdefAnnot);
    public static readonly ObjectAnnotation<InferenceSubject> ImplicitInCreationOf = new(CoreModule.ImplicitInCreationOfAnnot);
    public static readonly ObjectAnnotation<InferenceSubject> InterpretationOfSubject = new(CoreModule.InterpretationOfSubjectAnnot);
    public static readonly ObjectAnnotation<Kind> CorrespondingKind = new(CoreModule.CorrespondingKindAnnot);
    public static readonly ObjectAnnotation<PcalcProp> CreationProposition = new(CoreModule.CreationPropositionAnnot);
    public static readonly ObjectAnnotation<InformLanguage> DefnLanguage = new(CoreModule.DefnLanguageAnnot);
    public static readonly ObjectAnnotation<ParseNode> Evaluation = new(CoreModule.EvaluationAnnot);
    public static readonly ObjectAnnotation<BinaryPredicate> NewRelationHere = new(CoreModule.NewRelationHereAnnot);
    public static readonly ObjectAnnotation<UnaryPredicate> Predicate = new(CoreModule.PredicateAnnot);
    public static readonly ObjectAnnotation<Quantifier> Quant = new(CoreModule.QuantAnnot);
    public static readonly ObjectAnnotation<InferenceSubject> Subject = new(CoreModule.SubjectAnnot);
    public static readonly ObjectAnnotation<ControlStructurePhrase> ControlStructureUsed = new(CoreModule.ControlStructureUsedAnnot);
    public static readonly ObjectAnnotation<ControlStructurePhrase> EndControlStructureUsed = new(CoreModule.EndControlStructureUsedAnnot);
    public static readonly ObjectAnnotation<Kind> KindOfNewVariable = new(CoreModule.KindOfNewVariableAnnot);
    public static readonly ObjectAnnotation<Kind> KindRequiredByContext = new(CoreModule.KindRequiredByContextAnnot);
    public static readonly ObjectAnnotation<Kind> KindResulting = new(CoreModule.KindResultingAnnot);
    public static readonly ObjectAnnotation<KindVariableDeclaration> KindVariableDeclarations = new(CoreModule.KindVariableDeclarationsAnnot);
    public static readonly ObjectAnnotation<VerbConjugation> ModalVerb = new(CoreModule.ModalVerbAnnot);
    public static readonly ObjectAnnotation<IdBody> PhraseInvoked = new(CoreModule.PhraseInvokedAnnot);
    public static readonly ObjectAnnotation<InvocationOptions> PhraseOptionsInvoked = new(CoreModule.PhraseOptionsInvokedAnnot);
    public static readonly ObjectAnnotation<Adjective> SayAdjective = new(CoreModule.SayAdjectiveAnnot);
    public static readonly ObjectAnnotation<VerbConjugation> SayVerb = new(CoreModule.SayVerbAnnot);
    public static readonly ObjectAnnotation<ParseNode> TokenAsParsed = new(CoreModule.TokenAsParsedAnnot);
    public static readonly ObjectAnnotation<ParseNode> TokenCheckToDo = new(CoreModule.TokenCheckToDoAnnot);
    public static readonly ObjectAnnotation<ParseNode> TokenToBeParsedAgainst = new(CoreModule.TokenToBeParsedAgainstAnnot);
    public static readonly ObjectAnnotation<Activity> ConstantActivity = new(CoreModule.ConstantActivityAnnot);
    public static readonly ObjectAnnotation<BinaryPredicate> ConstantBinaryPredicate = new(CoreModule.ConstantBinaryPredicateAnnot);
    public static readonly ObjectAnnotation<ConstantPhrase> ConstantConstantPhrase = new(CoreModule.ConstantConstantPhraseAnnot);
    public static readonly ObjectAnnotation<Equation> ConstantEquation = new(CoreModule.ConstantEquationAnnot);
    public static readonly ObjectAnnotation<Instance> ConstantInstance = new(CoreModule.ConstantInstanceAnnot);
    public static readonly ObjectAnnotation<LocalVariable> ConstantLocalVariable = new(CoreModule.ConstantLocalVariableAnnot);
    public static readonly ObjectAnnotation<NamedRulebookOutcome> ConstantNamedRulebookOutcome = new(CoreModule.ConstantNamedRulebookOutcomeAnnot);
    public static readonly ObjectAnnotation<NonlocalVariable> ConstantNonlocalVariable = new(CoreModule.ConstantNonlocalVariableAnnot);
    public static readonly ObjectAnnotation<Property> ConstantProperty = new(CoreModule.ConstantPropertyAnnot);
    public static readonly ObjectAnnotation<Rule> ConstantRule = new(CoreModule.ConstantRuleAnnot);
    public static readonly ObjectAnnotation<Rulebook> ConstantRulebook = new(CoreModule.ConstantRulebookAnnot);
    public static readonly ObjectAnnotation<TableColumn> ConstantTableColumn = new(CoreModule.ConstantTableColumnAnnot);
    public static readonly ObjectAnnotation<Table> ConstantTable = new(CoreModule.ConstantTableAnnot);
    public static readonly ObjectAnnotation<TextStream> ConstantText = new(CoreModule.ConstantTextAnnot);
    public static readonly ObjectAnnotation<UseOption> ConstantUseOption = new(CoreModule.ConstantUseOptionAnnot);
    public static readonly ObjectAnnotation<VerbForm> ConstantVerbForm = new(CoreModule.ConstantVerbFormAnnot);
    public static readonly ObjectAnnotation<SemanticVersionNumberHolder> ConstantVersionNumber = new(CoreModule.ConstantVersionNumberAnnot);
    public static readonly ObjectAnnotation<TimePeriod> ConditionTense = new(CoreModule.ConditionTenseAnnot);
    public static readonly ObjectAnnotation<Kind> KindOfValue = new(CoreModule.KindOfValueAnnot);
    public static readonly ObjectAnnotation<PcalcProp> Proposition = new(CoreModule.PropositionAnnot);
    public static readonly ObjectAnnotation<GrammaticalUsage> TenseMarker = new(CoreModule.TenseMarkerAnnot);
    public static readonly ObjectAnnotation<Scene> ConstantScene = new(IFModule.ConstantSceneAnnot);
    public static readonly ObjectAnnotation<ActionPattern> ActionMeaning = new(IFModule.ActionMeaningAnnot);
    public static readonly ObjectAnnotation<ActionName> ConstantActionName = new(IFModule.ConstantActionNameAnnot);
    public static readonly ObjectAnnotation<ActionPattern> ConstantActionPattern = new(IFModule.ConstantActionPatternAnnot);
    public static readonly ObjectAnnotation<ExplicitAction> ConstantExplicitAction = new(IFModule.ConstantExplicitActionAnnot);
    public static readonly ObjectAnnotation<NamedActionPattern> ConstantNamedActionPattern = new(IFModule.ConstantNamedActionPatternAnnot);
    public static readonly ObjectAnnotation<CommandGrammar> ConstantCommandGrammar = new(IFModule.ConstantCommandGrammarAnnot);
    public static readonly ObjectAnnotation<DialogueBeat> ConstantDialogueBeat = new(IFModule.ConstantDialogueBeatAnnot);
    public static readonly ObjectAnnotation<DialogueLine> ConstantDialogueLine = new(IFModule.ConstantDialogueLineAnnot);
    public static readonly ObjectAnnotation<DialogueChoice> ConstantDialogueChoice = new(IFModule.ConstantDialogueChoiceAnnot);
    public static readonly ObjectAnnotation<PerformanceStyle> ConstantPerformanceStyle = new(IFModule.ConstantPerformanceStyleAnnot);
}
