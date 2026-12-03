// Ported from Inform 7, calculus module: Chapter 1/Calculus Module.w, with the global
// variables of Chapter 2/Kind Predicates.w and Chapter 3/The Equality Relation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Kinds;
using Quiddity.Lexicon;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Calculus;

/// <summary>
/// The state of the calculus module for one run (upstream's globals in the calculus
/// module), created after the <see cref="KindsModule"/>. Constructing it does what
/// upstream's <c>CalculusModule::start</c> does.
/// </summary>
/// <remarks>
/// Where upstream compiles code only when a higher module is present (<c>CORE_MODULE</c>,
/// <c>IF_MODULE</c>) or relies on a function or callback which the tool defines
/// (<c>TERM_DOMAIN_*</c>, <c>VALUE_TO_*</c>, <c>NP_*</c>, <c>*_CALCULUS_CALLBACK</c>), this has
/// a nullable hook or a flag: see the parts of this class in each section's file.
/// </remarks>
public sealed partial class CalculusModule
{
    /// <summary>Upstream's <c>PREDICATE_CALCULUS_DA</c> in every tool which imports this module.</summary>
    public const int DefaultFirstDebugAspect = 18;

    /// <summary>
    /// Creates the module. <paramref name="subjectTermAnnot"/> is the number of upstream's
    /// <c>subject_term_ANNOT</c> (21 in <c>calculus-test</c>, 22 in <c>inform7</c>).
    /// </summary>
    public CalculusModule(KindsModule kinds, CalculusNonterminals nonterminals, int subjectTermAnnot,
        int firstDebugAspect = DefaultFirstDebugAspect, bool ifModulePresent = false)
    {
        IfModulePresent = ifModulePresent;
        Kinds = kinds;
        Linguistics = kinds.Linguistics;
        Lexicon = kinds.Lexicon;
        Inflections = kinds.Inflections;
        Syntax = kinds.Syntax;
        Words = kinds.Words;
        Foundation = kinds.Foundation;
        Nonterminals = nonterminals;
        nonterminals.Module = this;

        PredicateCalculusDA = firstDebugAspect;
        PredicateCalculusWorkingsDA = firstDebugAspect + 1;
        SubjectTermAnnot = subjectTermAnnot;
        SubjectTerm = new ObjectAnnotation<PcalcTermBox>(subjectTermAnnot);

        var writers = Foundation.Writers;
        writers.RegisterLogger('D', (stream, data) => Propositions.LogTo(this, stream, (PcalcProp?)data));
        writers.RegisterLogger('i', (stream, data) => Schemas.Write(Foundation, stream, (I6Schema?)data));
        writers.RegisterLogger('o', (stream, data) => Atoms.Write(this, stream, (PcalcProp?)data));
        writers.RegisterLogger('r', (stream, data) => UnaryPredicateFamilies.Log(this, stream, (UnaryPredicate)data!));
        writers.RegisterLogger('0', (stream, data) => Terms.Write(this, stream, data as PcalcTermBox));
        writers.RegisterLogger('2', (stream, data) => BinaryPredicates.Log(this, stream, (BinaryPredicate?)data));
        Foundation.DebuggingLog.DeclareAspect(PredicateCalculusDA, "predicate calculus", false, false);
        Foundation.DebuggingLog.DeclareAspect(PredicateCalculusWorkingsDA, "predicate calculus workings", false, false);
        Annotations.DeclareType(Syntax, SubjectTermAnnot, WriteSubjectTermAnnot);

        // The linguistics module's VERB_MEANING_* definitions, which upstream makes here.
        Linguistics.VerbMeaningReversal = r => BinaryPredicates.GetReversal(this, (BinaryPredicate)r);

        KindPredicates.Start(this);
        CalculusEquality.Start(this);
    }

    public FoundationModule Foundation { get; }

    public WordsModule Words { get; }

    public SyntaxModule Syntax { get; }

    public InflectionsModule Inflections { get; }

    public LexiconModule Lexicon { get; }

    public LinguisticsModule Linguistics { get; }

    public KindsModule Kinds { get; }

    public CalculusNonterminals Nonterminals { get; }

    /// <summary>Upstream's <c>PREDICATE_CALCULUS_DA</c>.</summary>
    public int PredicateCalculusDA { get; }

    /// <summary>Upstream's <c>PREDICATE_CALCULUS_WORKINGS_DA</c>.</summary>
    public int PredicateCalculusWorkingsDA { get; }

    /// <summary>Upstream's <c>subject_term_ANNOT</c>.</summary>
    public int SubjectTermAnnot { get; }

    /// <summary>
    /// Upstream's <c>Node::get_subject_term</c> and <c>Node::set_subject_term</c>: what the
    /// subject of the subtree was. Upstream stores a pointer to a term, so the annotation
    /// holds a <see cref="PcalcTermBox"/>.
    /// </summary>
    public ObjectAnnotation<PcalcTermBox> SubjectTerm { get; }

    private void WriteSubjectTermAnnot(TextStream? output, ParseNode p)
    {
        var st = SubjectTerm.Get(p);
        if (st is not null)
        {
            Foundation.WriteTo(output, " {term: ");
            Terms.Write(this, output, st);
            Foundation.WriteTo(output, "}");
        }
    }

    // ------------------------------------------------------------------------
    // The global variables of Kind Predicates and The Equality Relation

    /// <summary>Upstream's <c>kind_up_family</c>: the family of the <c>kind=K</c> predicates.</summary>
    public UpFamily KindUpFamily { get; internal set; } = null!;

    /// <summary>Upstream's <c>equality_bp_family</c>.</summary>
    public BpFamily EqualityBpFamily { get; internal set; } = null!;

    /// <summary>Upstream's <c>spatial_bp_family</c>.</summary>
    public BpFamily SpatialBpFamily { get; internal set; } = null!;

    /// <summary>Upstream's <c>dialogue_bp_family</c>.</summary>
    public BpFamily DialogueBpFamily { get; internal set; } = null!;

    /// <summary>Upstream's <c>empty_bp_family</c>.</summary>
    public BpFamily EmptyBpFamily { get; internal set; } = null!;

    private BinaryPredicate? rEquality;
    private BinaryPredicate? aHasBPredicate;

    /// <summary>
    /// Upstream's <c>R_equality</c>, which is also the linguistics module's
    /// <c>VERB_MEANING_EQUALITY</c>.
    /// </summary>
    public BinaryPredicate? REquality
    {
        get => rEquality;
        set
        {
            rEquality = value;
            Linguistics.VerbMeaningEquality = value;
        }
    }

    /// <summary>
    /// Upstream's <c>a_has_b_predicate</c>, which is also the linguistics module's
    /// <c>VERB_MEANING_POSSESSION</c>. The if module makes its own when present.
    /// </summary>
    public BinaryPredicate? AHasBPredicate
    {
        get => aHasBPredicate;
        set
        {
            aHasBPredicate = value;
            Linguistics.VerbMeaningPossession = value;
        }
    }

    /// <summary>Upstream's <c>R_empty</c>.</summary>
    public BinaryPredicate? REmpty { get; set; }

    // ------------------------------------------------------------------------
    // What the tool defines

    /// <summary>
    /// Upstream's <c>&lt;relation-names&gt;</c>, which the tool defines (the assertions module
    /// in <c>inform7</c>), with the production numbers <c>EQUALITY_RELATION_NAME</c>,
    /// <c>POSSESSION_RELATION_NAME</c> and <c>EMPTY_RELATION_NAME</c>: 0, 2 and 3 in
    /// <c>calculus-test</c>, 0, 17 and 3 in <c>inform7</c>.
    /// </summary>
    public Nonterminal? RelationNames { get; set; }

    public int EqualityRelationName { get; set; }

    public int PossessionRelationName { get; set; }

    public int EmptyRelationName { get; set; }

    /// <summary>
    /// Upstream's <c>TERM_DOMAIN_FROM_KIND_FUNCTION</c>: the term domain (upstream's
    /// <c>TERM_DOMAIN_CALCULUS_TYPE</c>, a kind in <c>calculus-test</c> and an inference
    /// subject in <c>inform7</c>) for a kind.
    /// </summary>
    public Func<Kind?, object?>? TermDomainFromKind { get; set; }

    /// <summary>Upstream's <c>TERM_DOMAIN_TO_KIND_FUNCTION</c>.</summary>
    public Func<object?, Kind?>? TermDomainToKind { get; set; }

    /// <summary>Upstream's <c>TERM_DOMAIN_WORDING_FUNCTION</c>.</summary>
    public Func<object?, Wording>? TermDomainWording { get; set; }

    /// <summary>Upstream's <c>VALUE_TO_KIND_FUNCTION</c>.</summary>
    public Func<ParseNode?, Kind?>? ValueToKind { get; set; }

    /// <summary>Upstream's <c>RVALUE_TO_KIND_FUNCTION</c>.</summary>
    public Func<ParseNode?, Kind?>? RvalueToKind { get; set; }

    /// <summary>Upstream's <c>VALUE_TO_RELATION_FUNCTION</c>.</summary>
    public Func<ParseNode?, BinaryPredicate?>? ValueToRelation { get; set; }

    /// <summary>Upstream's <c>NP_IS_DESCRIPTIVE</c>.</summary>
    public Func<ParseNode?, bool>? NpIsDescriptive { get; set; }

    /// <summary>Upstream's <c>NP_TO_PROPOSITION</c>.</summary>
    public Func<ParseNode?, PcalcProp?>? NpToProposition { get; set; }

    /// <summary>
    /// Upstream's <c>DETECT_NOTHING_CALCULUS_CALLBACK</c>, defined only in <c>inform7</c>:
    /// whether a constant is the <c>nothing</c> object.
    /// </summary>
    public Func<ParseNode?, bool>? DetectNothing { get; set; }

    /// <summary>Upstream's <c>PRODUCE_NOTHING_VALUE_CALCULUS_CALLBACK</c>, defined only in <c>inform7</c>.</summary>
    public Func<ParseNode>? ProduceNothingValue { get; set; }

    /// <summary>
    /// Upstream's <c>PROBLEM_CALCULUS_CALLBACK</c>: issues a type-checking problem. Without
    /// it, the problem is reported with foundation's <c>Errors::with_text</c>.
    /// </summary>
    public Action<int, ParseNode?, Wording, Kind?, Kind?, BinaryPredicate?, TcProblemKit>? ProblemCallback { get; set; }

    /// <summary>Upstream's <c>BINARY_PREDICATE_CREATED_CALCULUS_CALLBACK</c>.</summary>
    public Action<BinaryPredicate, WordAssemblage>? BinaryPredicateCreated { get; set; }

    /// <summary>Whether the core module is present (upstream's <c>CORE_MODULE</c>).</summary>
    public bool CoreModulePresent { get; set; }

    /// <summary>Whether the if module is present (upstream's <c>IF_MODULE</c>).</summary>
    public bool IfModulePresent { get; set; }
}

/// <summary>
/// A pointer to a term (upstream's <c>pcalc_term *</c> where it outlives the term's
/// container): the subject-term annotation, and the terms the test tool stashes.
/// </summary>
public sealed class PcalcTermBox(PcalcTerm term)
{
    public PcalcTerm Term = term;
}
