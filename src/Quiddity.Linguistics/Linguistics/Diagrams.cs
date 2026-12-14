// Ported from Inform 7, linguistics module: Chapter 1/Diagrams.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>
/// The module's annotations of parse nodes (upstream's <c>*_ANNOT</c> enumeration in this
/// module, with the functions made by <c>MAKE_ANNOTATION_FUNCTIONS</c>), numbered from the
/// tool's first.
/// </summary>
public sealed class DiagramAnnotations
{
    public DiagramAnnotations(int first)
    {
        VerbalCertaintyAnnot = first;
        SentenceIsExistentialAnnot = first + 1;
        LinguisticErrorHereAnnot = first + 2;
        VerbAnnot = first + 3;
        NounAnnot = first + 4;
        ArticleAnnot = first + 5;
        PronounAnnot = first + 6;
        PrepositionAnnot = first + 7;
        SecondPrepositionAnnot = first + 8;
        SpecialMeaningAnnot = first + 9;
        OccurrenceAnnot = first + 10;
        RelationshipAnnot = first + 11;
        Verb = new(VerbAnnot);
        Noun = new(NounAnnot);
        Pronoun = new(PronounAnnot);
        Article = new(ArticleAnnot);
        Preposition = new(PrepositionAnnot);
        SecondPreposition = new(SecondPrepositionAnnot);
        SpecialMeaning = new(SpecialMeaningAnnot);
        Occurrence = new(OccurrenceAnnot);
        Relationship = new(RelationshipAnnot);
    }

    /// <summary>The number of annotations the module defines.</summary>
    public const int Count = 12;

    /// <summary><c>int</c>: the certainty level, if known.</summary>
    public int VerbalCertaintyAnnot { get; }

    /// <summary><c>int</c>: such as "there is a man".</summary>
    public int SentenceIsExistentialAnnot { get; }

    /// <summary><c>int</c>: one of the errors occurred here.</summary>
    public int LinguisticErrorHereAnnot { get; }

    public int VerbAnnot { get; }

    public int NounAnnot { get; }

    public int ArticleAnnot { get; }

    public int PronounAnnot { get; }

    public int PrepositionAnnot { get; }

    public int SecondPrepositionAnnot { get; }

    public int SpecialMeaningAnnot { get; }

    public int OccurrenceAnnot { get; }

    public int RelationshipAnnot { get; }

    public ObjectAnnotation<VerbUsage> Verb { get; }

    public ObjectAnnotation<NounUsage> Noun { get; }

    public ObjectAnnotation<PronounUsage> Pronoun { get; }

    public ObjectAnnotation<ArticleUsage> Article { get; }

    public ObjectAnnotation<Preposition> Preposition { get; }

    public ObjectAnnotation<Preposition> SecondPreposition { get; }

    public ObjectAnnotation<SpecialMeaningHolder> SpecialMeaning { get; }

    public ObjectAnnotation<TimePeriod> Occurrence { get; }

    /// <summary>
    /// Upstream's <c>relationship_ANNOT</c>, whose functions the user of the module makes
    /// (as the type of a verb meaning is theirs).
    /// </summary>
    public ObjectAnnotation<IVerbMeaningRelation> Relationship { get; }
}

/// <summary>Sentence diagrams (upstream's <c>Diagrams::</c>).</summary>
public static class Diagrams
{
    /// <summary>The first of the module's node types in every tool.</summary>
    public const int FirstNodeType = 17;

    /// <summary>Upstream's <c>L3_NCAT</c>.</summary>
    public const int L3Ncat = 4;

    /// <summary>"is".</summary>
    public const uint VerbNt = NodeType.EnumeratedNtBase + 17;

    /// <summary>"arfle barfle gloop".</summary>
    public const uint UnparsedNounNt = NodeType.EnumeratedNtBase + 18;

    /// <summary>"them".</summary>
    public const uint PronounNt = NodeType.EnumeratedNtBase + 19;

    /// <summary>"there".</summary>
    public const uint DefectiveNounNt = NodeType.EnumeratedNtBase + 20;

    /// <summary>"a container".</summary>
    public const uint CommonNounNt = NodeType.EnumeratedNtBase + 21;

    /// <summary>"the red handkerchief".</summary>
    public const uint ProperNounNt = NodeType.EnumeratedNtBase + 22;

    /// <summary>"on".</summary>
    public const uint RelationshipNt = NodeType.EnumeratedNtBase + 23;

    /// <summary>"On the table is a container called the box".</summary>
    public const uint CalledNt = NodeType.EnumeratedNtBase + 24;

    /// <summary>"The footstool is a supporter with capacity 2".</summary>
    public const uint WithNt = NodeType.EnumeratedNtBase + 25;

    /// <summary>"whisky and soda".</summary>
    public const uint AndNt = NodeType.EnumeratedNtBase + 26;

    /// <summary>"A woman is a kind of person".</summary>
    public const uint KindNt = NodeType.EnumeratedNtBase + 27;

    /// <summary>"capacity 2".</summary>
    public const uint PropertyListNt = NodeType.EnumeratedNtBase + 28;

    /// <summary>"description of the painting".</summary>
    public const uint XOfYNt = NodeType.EnumeratedNtBase + 29;

    /// <summary>Upstream's <c>TwoLikelihoods_LINERROR</c>.</summary>
    public const int TwoLikelihoodsLinError = 1;

    internal static void DeclareAnnotations(LinguisticsModule m)
    {
        var s = m.Syntax;
        var a = m.Annot;
        var f = m.Foundation;
        Annotations.DeclareType(s, a.VerbalCertaintyAnnot, (o, p) =>
        {
            if (Annotations.ReadInt(p, a.VerbalCertaintyAnnot) != Certainty.UnknownCe)
            {
                f.WriteTo(o, " {certainty:");
                Certainty.Write(f, o, Annotations.ReadInt(p, a.VerbalCertaintyAnnot));
                f.WriteTo(o, "}");
            }
        });
        Annotations.DeclareType(s, a.SentenceIsExistentialAnnot, (o, p) =>
        {
            if (Annotations.ReadInt(p, a.SentenceIsExistentialAnnot) != 0) f.WriteTo(o, " {existential}");
        });
        Annotations.DeclareType(s, a.LinguisticErrorHereAnnot, (o, p) =>
        {
            f.WriteTo(o, " {error: ");
            switch (Annotations.ReadInt(p, a.LinguisticErrorHereAnnot))
            {
                case TwoLikelihoodsLinError: f.WriteTo(o, " two likelihoods"); break;
                default: f.WriteTo(o, "unknown"); break;
            }
            f.WriteTo(o, "}");
        });
        Annotations.DeclareType(s, a.VerbAnnot, (o, p) =>
        {
            var vu = a.Verb.Get(p);
            if (vu is not null) VerbUsages.WriteUsage(m, o, vu);
        });
        Annotations.DeclareType(s, a.NounAnnot, (o, p) =>
        {
            var nu = a.Noun.Get(p);
            if (nu is not null) Nouns.WriteUsage(m, o, nu);
        });
        Annotations.DeclareType(s, a.ArticleAnnot, (o, p) =>
        {
            var au = a.Article.Get(p);
            if (au is not null) Articles.WriteUsage(m, o, au);
        });
        Annotations.DeclareType(s, a.PronounAnnot, (o, p) =>
        {
            var pu = a.Pronoun.Get(p);
            if (pu is not null) Pronouns.WriteUsage(m, o, pu);
        });
        Annotations.DeclareType(s, a.PrepositionAnnot, (o, p) =>
        {
            var prep = a.Preposition.Get(p);
            if (prep is not null)
            {
                f.WriteTo(o, " {prep1: ");
                Prepositions.Log(m, o, prep);
                f.WriteTo(o, "}");
            }
        });
        Annotations.DeclareType(s, a.SecondPrepositionAnnot, (o, p) =>
        {
            var prep = a.SecondPreposition.Get(p);
            if (prep is not null)
            {
                f.WriteTo(o, " {prep2: ");
                Prepositions.Log(m, o, prep);
                f.WriteTo(o, "}");
            }
        });
        Annotations.DeclareType(s, a.SpecialMeaningAnnot, (o, p) =>
        {
            var sm = a.SpecialMeaning.Get(p);
            if (sm is not null) f.WriteTo(o, " {special meaning: %S}", SpecialMeanings.GetName(sm));
        });
        Annotations.DeclareType(s, a.OccurrenceAnnot, (o, p) =>
        {
            var tp = a.Occurrence.Get(p);
            if (tp is not null)
            {
                f.WriteTo(o, " {occurrence: ");
                Occurrence.Log(m, o, tp);
                f.WriteTo(o, "}");
            }
        });
        Annotations.DeclareType(s, a.RelationshipAnnot, (o, p) =>
        {
            var r = a.Relationship.Get(p);
            if (r is not null) f.WriteTo(o, " {meaning: %S}", r.DebuggingLogName);
        });
    }

    /// <summary>
    /// Creates the module's node types: upstream's <c>Diagrams::setup</c>, the syntax
    /// module's <c>EVEN_MORE_NODE_METADATA_SETUP_SYNTAX_CALLBACK</c>.
    /// </summary>
    public static void Setup(SyntaxModule m)
    {
        NodeType.New(m, VerbNt, Str.Literal("VERB_NT"), 0, 0, L3Ncat, 0);
        NodeType.New(m, RelationshipNt, Str.Literal("RELATIONSHIP_NT"), 0, 2, L3Ncat, NodeType.AssertNflag);
        NodeType.New(m, CalledNt, Str.Literal("CALLED_NT"), 2, 2, L3Ncat, 0);
        NodeType.New(m, WithNt, Str.Literal("WITH_NT"), 2, 2, L3Ncat, NodeType.AssertNflag);
        NodeType.New(m, AndNt, Str.Literal("AND_NT"), 2, 2, L3Ncat, NodeType.AssertNflag);
        NodeType.New(m, KindNt, Str.Literal("KIND_NT"), 0, 1, L3Ncat, NodeType.AssertNflag);
        NodeType.New(m, UnparsedNounNt, Str.Literal("UNPARSED_NOUN_NT"), 0, 0, L3Ncat, NodeType.AssertNflag);
        NodeType.New(m, PronounNt, Str.Literal("PRONOUN_NT"), 0, 0, L3Ncat, NodeType.AssertNflag);
        NodeType.New(m, DefectiveNounNt, Str.Literal("DEFECTIVE_NOUN_NT"), 0, 0, L3Ncat, NodeType.AssertNflag);
        NodeType.New(m, ProperNounNt, Str.Literal("PROPER_NOUN_NT"), 0, 0, L3Ncat, NodeType.AssertNflag);
        NodeType.New(m, CommonNounNt, Str.Literal("COMMON_NOUN_NT"), 0, NodeType.Infty, L3Ncat, NodeType.AssertNflag);
        NodeType.New(m, PropertyListNt, Str.Literal("PROPERTY_LIST_NT"), 0, NodeType.Infty, L3Ncat, NodeType.AssertNflag);
        NodeType.New(m, XOfYNt, Str.Literal("X_OF_Y_NT"), 2, 2, L3Ncat, NodeType.AssertNflag);
    }

    /// <summary>Upstream's <c>Diagrams::parentage_permission</c>, the <c>EVEN_MORE_PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK</c>.</summary>
    public static void ParentagePermission(SyntaxModule m)
    {
        NodeType.AllowParentageForCategories(m, NodeType.L2Ncat, L3Ncat);
        NodeType.AllowParentageForCategories(m, L3Ncat, L3Ncat);
    }

    /// <summary>
    /// Upstream's <c>Diagrams::permissions</c>, the <c>EVEN_MORE_ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK</c>,
    /// given the number of the module's first annotation in the tool.
    /// </summary>
    public static void Permissions(SyntaxModule m, int firstAnnotation)
    {
        var a = new DiagramAnnotations(firstAnnotation);
        Annotations.Allow(m, VerbNt, a.VerbalCertaintyAnnot);
        Annotations.Allow(m, VerbNt, a.SentenceIsExistentialAnnot);
        Annotations.Allow(m, VerbNt, a.VerbAnnot);
        Annotations.Allow(m, VerbNt, a.PrepositionAnnot);
        Annotations.Allow(m, VerbNt, a.SecondPrepositionAnnot);
        Annotations.Allow(m, VerbNt, a.SpecialMeaningAnnot);
        Annotations.Allow(m, VerbNt, a.OccurrenceAnnot);
        Annotations.Allow(m, UnparsedNounNt, a.NounAnnot);
        Annotations.Allow(m, PronounNt, a.PronounAnnot);
        Annotations.Allow(m, ProperNounNt, a.NounAnnot);
        Annotations.Allow(m, CommonNounNt, a.NounAnnot);
        Annotations.Allow(m, RelationshipNt, a.PrepositionAnnot);
        Annotations.Allow(m, RelationshipNt, a.RelationshipAnnot);
        Annotations.AllowForCategory(m, L3Ncat, a.LinguisticErrorHereAnnot);
        Annotations.AllowForCategory(m, L3Ncat, a.ArticleAnnot);
    }

    public static ParseNode NewArity0(LinguisticsModule m, uint t, Wording wd)
    {
        var p = Node.New(m.Syntax, t);
        Node.SetText(p, wd);
        return p;
    }

    public static ParseNode NewArity1(LinguisticsModule m, uint t, Wording wd, ParseNode? a)
    {
        var p = Node.New(m.Syntax, t);
        Node.SetText(p, wd);
        if (a is null) InternalErrorException.Raise("no child of arity-1 node", "services/linguistics-module/Chapter 1/Diagrams.w", 217);
        p.Down = a;
        return p;
    }

    public static ParseNode NewArity2(LinguisticsModule m, uint t, Wording wd, ParseNode? a, ParseNode? b)
    {
        var p = Node.New(m.Syntax, t);
        Node.SetText(p, wd);
        if (a is null) InternalErrorException.Raise("no first child of arity-2 node", "services/linguistics-module/Chapter 1/Diagrams.w", 225);
        if (b is null) InternalErrorException.Raise("no second child of arity-2 node", "services/linguistics-module/Chapter 1/Diagrams.w", 226);
        p.Down = a;
        p.Down!.Next = b;
        return p;
    }

    // The following return null in lookahead mode, so that no useless nodes are made.

    public static ParseNode? NewUnparsedNoun(LinguisticsModule m, Wording wd) =>
        m.PreformLookaheadMode ? null : NewArity0(m, UnparsedNounNt, wd);

    public static ParseNode? NewDefective(LinguisticsModule m, Wording wd) =>
        m.PreformLookaheadMode ? null : NewArity0(m, DefectiveNounNt, wd);

    public static ParseNode? NewProperNoun(LinguisticsModule m, Wording wd) =>
        m.PreformLookaheadMode ? null : NewArity0(m, ProperNounNt, wd);

    public static ParseNode? NewPropertyList(LinguisticsModule m, Wording wd) =>
        m.PreformLookaheadMode ? null : NewArity0(m, PropertyListNt, wd);

    public static ParseNode? NewPronoun(LinguisticsModule m, Wording wd, PronounUsage? pro)
    {
        if (m.PreformLookaheadMode) return null;
        var pn = NewArity0(m, PronounNt, wd);
        m.Annot.Pronoun.Set(pn, pro);
        return pn;
    }

    public static ParseNode? NewKind(LinguisticsModule m, Wording wd, ParseNode? o)
    {
        if (m.PreformLookaheadMode) return null;
        if (o is null) return NewArity0(m, KindNt, wd);
        return NewArity1(m, KindNt, wd, o);
    }

    public static ParseNode? NewRelationship(LinguisticsModule m, Wording wd, IVerbMeaningRelation? r, ParseNode? o)
    {
        if (m.PreformLookaheadMode) return null;
        var p = NewArity1(m, RelationshipNt, wd, o);
        m.Annot.Relationship.Set(p, r);
        return p;
    }

    public static bool IsPossessiveRelationship(LinguisticsModule m, ParseNode? py)
    {
        if (py is not null && Node.GetType(py) == RelationshipNt &&
            m.Annot.Relationship.Get(py) is not null &&
            VerbMeanings.ReverseVMT(m, m.Annot.Relationship.Get(py)) == m.VerbMeaningPossession)
            return true;
        return false;
    }

    public static ParseNode? NewImpliedRelationship(LinguisticsModule m, Wording wd, IVerbMeaningRelation? r)
    {
        if (m.PreformLookaheadMode) return null;
        return NewRelationship(m, wd, r, NewPronoun(m, wd, Pronouns.GetImplied(m)));
    }

    public static ParseNode? NewAnd(LinguisticsModule m, int wn, ParseNode? x, ParseNode? y) =>
        m.PreformLookaheadMode ? null : NewArity2(m, AndNt, Wordings.OneWord(wn), x, y);

    public static ParseNode? NewWith(LinguisticsModule m, int wn, ParseNode? x, ParseNode? y) =>
        m.PreformLookaheadMode ? null : NewArity2(m, WithNt, Wordings.OneWord(wn), x, y);

    public static ParseNode? NewCalled(LinguisticsModule m, Wording wd, ParseNode? x, ParseNode? y) =>
        m.PreformLookaheadMode ? null : NewArity2(m, CalledNt, wd, x, y);
}
