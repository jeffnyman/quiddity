// Part of Quiddity: typed access to the annotations of specification nodes, as used by
// the values module (upstream's Node::get_X and Node::set_X, made by MAKE_ANNOTATION_FUNCTIONS
// in the core module's Inform-Only Nodes and Annotations).
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

/// <summary>
/// The pointer annotations which the values module reads and writes on specification
/// nodes, each an <see cref="ObjectAnnotation{T}"/> with the annotation number of the
/// <c>inform7</c> tool. These hold no state: they only name the annotation and its type.
/// </summary>
internal static class SpecAnnot
{
    public static readonly ObjectAnnotation<Kind> KindOfValue = new(CoreModule.KindOfValueAnnot);
    public static readonly ObjectAnnotation<PcalcProp> Proposition = new(CoreModule.PropositionAnnot);
    public static readonly ObjectAnnotation<Instance> ConstantInstance = new(CoreModule.ConstantInstanceAnnot);
    public static readonly ObjectAnnotation<Activity> ConstantActivity = new(CoreModule.ConstantActivityAnnot);
    public static readonly ObjectAnnotation<BinaryPredicate> ConstantBinaryPredicate = new(CoreModule.ConstantBinaryPredicateAnnot);
    public static readonly ObjectAnnotation<ConstantPhrase> ConstantConstantPhrase = new(CoreModule.ConstantConstantPhraseAnnot);
    public static readonly ObjectAnnotation<Equation> ConstantEquation = new(CoreModule.ConstantEquationAnnot);
    public static readonly ObjectAnnotation<LocalVariable> ConstantLocalVariable = new(CoreModule.ConstantLocalVariableAnnot);
    public static readonly ObjectAnnotation<NamedRulebookOutcome> ConstantNamedRulebookOutcome = new(CoreModule.ConstantNamedRulebookOutcomeAnnot);
    public static readonly ObjectAnnotation<NonlocalVariable> ConstantNonlocalVariable = new(CoreModule.ConstantNonlocalVariableAnnot);
    public static readonly ObjectAnnotation<Property> ConstantProperty = new(CoreModule.ConstantPropertyAnnot);
    public static readonly ObjectAnnotation<Rule> ConstantRule = new(CoreModule.ConstantRuleAnnot);
    public static readonly ObjectAnnotation<Rulebook> ConstantRulebook = new(CoreModule.ConstantRulebookAnnot);
    public static readonly ObjectAnnotation<Table> ConstantTable = new(CoreModule.ConstantTableAnnot);
    public static readonly ObjectAnnotation<TableColumn> ConstantTableColumn = new(CoreModule.ConstantTableColumnAnnot);
    public static readonly ObjectAnnotation<UseOption> ConstantUseOption = new(CoreModule.ConstantUseOptionAnnot);
    public static readonly ObjectAnnotation<VerbForm> ConstantVerbForm = new(CoreModule.ConstantVerbFormAnnot);
    public static readonly ObjectAnnotation<SemanticVersionNumberHolder> ConstantVersionNumber = new(CoreModule.ConstantVersionNumberAnnot);
    public static readonly ObjectAnnotation<InterName> ExplicitIname = new(CoreModule.ExplicitInameAnnot);
    public static readonly ObjectAnnotation<TimePeriod> ConditionTense = new(CoreModule.ConditionTenseAnnot);
    public static readonly ObjectAnnotation<GrammaticalUsage> TenseMarker = new(CoreModule.TenseMarkerAnnot);
    public static readonly ObjectAnnotation<IdBody> PhraseInvoked = new(CoreModule.PhraseInvokedAnnot);
    public static readonly ObjectAnnotation<Kind> KindResulting = new(CoreModule.KindResultingAnnot);

    // Node types of the specification grammar, as the unsigned values the syntax module uses.
    public const uint ConstantNt = (uint)CoreModule.ConstantNt;
    public const uint PhraseToDecideValueNt = (uint)CoreModule.PhraseToDecideValueNt;
    public const uint LocalVariableNt = (uint)CoreModule.LocalVariableNt;
    public const uint NonlocalVariableNt = (uint)CoreModule.NonlocalVariableNt;
    public const uint PropertyValueNt = (uint)CoreModule.PropertyValueNt;
    public const uint TableEntryNt = (uint)CoreModule.TableEntryNt;
    public const uint ListEntryNt = (uint)CoreModule.ListEntryNt;
    public const uint LogicalNotNt = (uint)CoreModule.LogicalNotNt;
    public const uint LogicalTenseNt = (uint)CoreModule.LogicalTenseNt;
    public const uint LogicalAndNt = (uint)CoreModule.LogicalAndNt;
    public const uint LogicalOrNt = (uint)CoreModule.LogicalOrNt;
    public const uint TestPropositionNt = (uint)CoreModule.TestPropositionNt;
    public const uint TestPhraseOptionNt = (uint)CoreModule.TestPhraseOptionNt;
    public const uint TestValueNt = (uint)CoreModule.TestValueNt;
}
