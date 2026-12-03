// Ported from Inform 7, kinds module: the nonterminals of Chapter 2/Familiar Kinds.w and
// Chapter 2/Describing Kinds.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Lexicon;
using Quiddity.Linguistics;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>
/// The nonterminals the kinds module defines (the K-grammar, whose names begin <c>k-</c>,
/// and two more), registered with the words module as upstream registers them in
/// <c>WordsModule::start</c>: pass <see cref="Register"/> to the <see cref="WordsModule"/>
/// constructor in import order, then give this object to the <see cref="KindsModule"/>.
/// Their grammar (English's) comes from the tool's <c>Syntax.preform</c>; the compositors
/// and internal definitions are upstream's.
/// </summary>
/// <remarks>
/// As in upstream's compositors, <c>==&gt; { -, K }</c> sets only the pointer result,
/// leaving the integer result as it was.
/// </remarks>
public sealed class KindsNonterminals
{
    /// <summary>The kinds module, which exists only once the nonterminals are registered.</summary>
    public KindsModule? Module { get; internal set; }

    private KindsModule M => Module!;

    public Nonterminal NotableLinguisticKinds { get; private set; } = null!;
    public Nonterminal NotableObjectKinds { get; private set; } = null!;
    public Nonterminal IfParsingPhraseTokens { get; private set; } = null!;
    public Nonterminal KKindPrototype { get; private set; } = null!;
    public Nonterminal KKindAsNameToken { get; private set; } = null!;
    public Nonterminal KKindAbbreviating { get; private set; } = null!;
    public Nonterminal KKind { get; private set; } = null!;
    public Nonterminal KKindArticled { get; private set; } = null!;
    public Nonterminal KVariableDefinition { get; private set; } = null!;
    public Nonterminal KBaseKind { get; private set; } = null!;
    public Nonterminal KIrregularKindConstruction { get; private set; } = null!;
    public Nonterminal KKindConstruction { get; private set; } = null!;
    public Nonterminal KSingleTerm { get; private set; } = null!;
    public Nonterminal KOptionalTerm { get; private set; } = null!;
    public Nonterminal KTupledTerm { get; private set; } = null!;
    public Nonterminal KTupleList { get; private set; } = null!;
    public Nonterminal KKindOfKind { get; private set; } = null!;
    public Nonterminal KKindVariable { get; private set; } = null!;
    public Nonterminal KFormalVariable { get; private set; } = null!;
    public Nonterminal KFormalVariableSingular { get; private set; } = null!;
    public Nonterminal KKindVariableTexts { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in the order of upstream's <c>Inweb_InC_register_nonterminals</c>.</summary>
    public void Register(Nonterminals nts)
    {
        const int Inf = LengthExtremes.InfiniteWordCount;
        CompositorFunction pass = BasicNonterminals.PassProductionNumber;
        NotableLinguisticKinds = nts.RegisterNonterminal("<notable-linguistic-kinds>", pass);
        NotableObjectKinds = nts.RegisterNonterminal("<notable-object-kinds>", pass);
        IfParsingPhraseTokens = nts.InternalNonterminal("<if-parsing-phrase-tokens>", IfParsingPhraseTokensR, 0, 0);
        KKindPrototype = nts.InternalNonterminal("<k-kind-prototype>", KKindPrototypeR, 1, Inf);
        KKindAsNameToken = nts.RegisterNonterminal("<k-kind-as-name-token>", KKindAsNameTokenC);
        KKindAbbreviating = nts.RegisterNonterminal("<k-kind-abbreviating>", KKindAbbreviatingC);
        KKind = nts.RegisterNonterminal("<k-kind>", KKindC);
        KKindArticled = nts.RegisterNonterminal("<k-kind-articled>", KKindArticledC);
        KVariableDefinition = nts.RegisterNonterminal("<k-variable-definition>", KVariableDefinitionC);
        KBaseKind = nts.InternalNonterminal("<k-base-kind>", KBaseKindR, 1, Inf);
        KIrregularKindConstruction = nts.RegisterNonterminal("<k-irregular-kind-construction>", KIrregularKindConstructionC);
        KKindConstruction = nts.InternalNonterminal("<k-kind-construction>", KKindConstructionR, 1, Inf);
        KSingleTerm = nts.RegisterNonterminal("<k-single-term>", KSingleTermC);
        KOptionalTerm = nts.RegisterNonterminal("<k-optional-term>", KOptionalTermC);
        KTupledTerm = nts.RegisterNonterminal("<k-tupled-term>", KTupledTermC);
        KTupleList = nts.RegisterNonterminal("<k-tuple-list>", KTupleListC);
        KKindOfKind = nts.RegisterNonterminal("<k-kind-of-kind>", KKindOfKindC);
        KKindVariable = nts.InternalNonterminal("<k-kind-variable>", KKindVariableR, 1, 1);
        KFormalVariable = nts.InternalNonterminal("<k-formal-variable>", KFormalVariableR, 1, 1);
        KFormalVariableSingular = nts.InternalNonterminal("<k-formal-variable-singular>", KFormalVariableSingularR, 1, 1);
        KKindVariableTexts = nts.RegisterNonterminal("<k-kind-variable-texts>", pass);
    }

    // ------------------------------------------------------------------------
    // Parsing modes

    /// <summary>Consumes no words, and succeeds only in phrase-token mode.</summary>
    private int IfParsingPhraseTokensR(Wording w, ref int x, ref object? xp) =>
        M.KindParsingMode != KindsTextual.NormalKindParsing ? 1 : 0;

    /// <summary>Upstream's <c>&lt;k-kind&gt;</c> in phrase-token mode.</summary>
    private int KKindPrototypeR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        var s = m.KindParsingMode;
        m.KindParsingMode = KindsTextual.PhraseTokenKindParsing;
        var t = m.Words.Preform.ParseNtAgainstWordRange(KKind, w);
        m.KindParsingMode = s;
        if (t != 0)
        {
            xp = m.Words.Nonterminals.MostRecentResultP;
            return 1;
        }
        return 0;
    }

    private static int KKindAsNameTokenC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
            case 1:
            case 2:
                x = r[1];
                xp = rp[1];
                break;
            case 3:
            case 4:
                xp = null;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int KKindAbbreviatingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = Kinds.VarConstruction(M, r[2], (Kind?)rp[1]); break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int KKindC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[2]; xp = rp[2]; break;
            case 2: x = r[2]; xp = rp[2]; break;
            case 3:
            case 4:
            case 5:
                x = r[1];
                xp = rp[1];
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int KKindArticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int KVariableDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = Kinds.VarConstruction(M, r[2], (Kind?)rp[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    // ------------------------------------------------------------------------
    // Base kinds

    private int KBaseKindR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        Kind? k = null;
        if (Wordings.Empty(w)) return 0;
        if (Wordings.Length(w) == 1)
            k = Kinds.ReadKindMarkingFromVocabulary(m.Words.Lexer.Word(Wordings.FirstWn(w)));
        if (k is null)
        {
            if (m.Words.Preform.ParseNtAgainstWordRange(m.Linguistics.Nonterminals.DefiniteArticle, Wordings.FirstWord(w)) != 0)
                return 0;
            var p = Quiddity.Lexicon.Lexicon.Retrieve(m.Lexicon, KindsModule.KindSlowMC, w);
            if (p is not null)
            {
                var em = m.Lexicon.Meaning.Get(p);
                var data = Quiddity.Lexicon.Lexicon.GetData(em!);
                if (data is NounUsage nu) data = nu.NounUsed.Meaning;
                k = Kinds.BaseConstruction(m, RetrieveKindConstructor(data));
            }
            else
            {
                p = Quiddity.Lexicon.Lexicon.Retrieve(m.Lexicon, LexiconModule.NounMC + LexiconModule.ExactNounMC, w);
                if (p is not null)
                {
                    var nu = Nouns.Disambiguate(m.Linguistics, p, true);
                    var nt = nu?.NounUsed;
                    if (nt is not null) k = Kinds.BaseConstruction(m, RetrieveKindConstructor(Nouns.Meaning(nt)));
                }
            }
        }
        if (k is not null)
        {
            xp = k;
            return 1;
        }
        return 0;
    }

    /// <summary>
    /// Upstream's <c>RETRIEVE_POINTER_kind_constructor</c>, which reports an internal error if
    /// the pointer is not to a constructor.
    /// </summary>
    private static KindConstructor RetrieveKindConstructor(object? data)
    {
        if (data is not KindConstructor con)
        {
            Foundation.InternalErrorException.Raise("attempt to retrieve wrong pointer type as kind_constructor");
            return null!;
        }
        return con;
    }

    private int KIrregularKindConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var m = M;
        switch (r[0])
        {
            case 0:
            case 1:
                xp = m.KText;
                break;
            case 2:
            case 3:
                // Stored action
                if (!m.IfModulePresent) return 0;
                if (m.KStoredAction is null) return 0;
                xp = m.KStoredAction;
                break;
            case 4: xp = Kinds.BinaryCon(m, m.ConRulebook!, m.KObject, (Kind?)rp[2]); break;
            case 5: xp = Kinds.BinaryCon(m, m.ConRulebook!, m.KObject, (Kind?)rp[1]); break;
            case 6: xp = Kinds.BinaryCon(m, m.ConRulebook!, m.KObject, m.KVoid); break;
            case 7:
                // Action rulebook
                if (!m.IfModulePresent) return 0;
                if (m.KActionName is null) return 0;
                xp = Kinds.BinaryCon(m, m.ConRulebook!, m.KActionName, m.KVoid);
                break;
            case 8: xp = Kinds.BinaryCon(m, m.ConRule!, m.KObject, (Kind?)rp[2]); break;
            case 9: xp = Kinds.BinaryCon(m, m.ConRule!, m.KObject, (Kind?)rp[1]); break;
            case 10: xp = Kinds.BinaryCon(m, m.ConRule!, m.KObject, m.KVoid); break;
            case 11:
                // Action rule
                if (!m.IfModulePresent) return 0;
                if (m.KActionName is null) return 0;
                xp = Kinds.BinaryCon(m, m.ConRule!, m.KActionName, m.KVoid);
                break;
            case 12: xp = Kinds.UnaryCon(m, m.ConProperty!, m.KTruthState); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    // ------------------------------------------------------------------------
    // Constructions

    /// <summary>Tries every proper constructor in turn (there are only about ten).</summary>
    private int KKindConstructionR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        var preform = m.Words.Preform;
        var nts = m.Words.Nonterminals;
        foreach (var con in m.Foundation.Memory.LoopOver<KindConstructor>())
            if (KindConstructors.Arity(con) > 0)
            {
                var xw = w;
                var yw = Wordings.EmptyWording;
                if (KindsTextual.ParseConstructorName(m, con, ref xw, ref yw))
                {
                    // See if this partial kind-constructor match works out
                    Kind? kx = m.KValue, ky = m.KValue;
                    if (con.Variance[0] == Latticework.Contravariant)
                        kx = m.KNil;
                    if (KindConstructors.Arity(con) == 2 && con.Variance[1] == Latticework.Contravariant)
                        ky = m.KNil;
                    // The rule and rulebook constructors default to actions for X
                    if (con == m.ConRule || con == m.ConRulebook)
                    {
                        if (m.IfModulePresent) kx = m.KActionName is not null ? m.KActionName : m.KVoid;
                        else kx = m.KVoid;
                        ky = m.KVoid;
                    }
                    if (Wordings.Nonempty(xw))
                    {
                        var tupling = KindConstructors.Tupling(con, 0);
                        if (tupling == 0 && preform.ParseNtAgainstWordRange(KSingleTerm, xw) != 0) kx = (Kind?)nts.MostRecentResultP;
                        else if (tupling == 1 && preform.ParseNtAgainstWordRange(KOptionalTerm, xw) != 0) kx = (Kind?)nts.MostRecentResultP;
                        else if (tupling >= 2 && preform.ParseNtAgainstWordRange(KTupledTerm, xw) != 0) kx = (Kind?)nts.MostRecentResultP;
                        else kx = null;
                    }
                    if (Wordings.Nonempty(yw))
                    {
                        var tupling = KindConstructors.Tupling(con, 1);
                        if (tupling == 0 && preform.ParseNtAgainstWordRange(KSingleTerm, yw) != 0) ky = (Kind?)nts.MostRecentResultP;
                        else if (tupling == 1 && preform.ParseNtAgainstWordRange(KOptionalTerm, yw) != 0) ky = (Kind?)nts.MostRecentResultP;
                        else if (tupling >= 2 && preform.ParseNtAgainstWordRange(KTupledTerm, yw) != 0) ky = (Kind?)nts.MostRecentResultP;
                        else ky = null;
                    }
                    // The relation constructor defaults to Y matching X, if X is specified
                    if (con == m.ConRelation && Wordings.Empty(yw)) ky = kx;

                    if (KindConstructors.Arity(con) == 1 && kx is not null)
                    {
                        xp = Kinds.UnaryCon(m, con, kx);
                        return 1;
                    }
                    if (KindConstructors.Arity(con) == 2 && kx is not null && ky is not null)
                    {
                        xp = Kinds.BinaryCon(m, con, kx, ky);
                        return 1;
                    }
                }
            }
        return 0;
    }

    private static int KSingleTermC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[2]; xp = rp[2]; break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int KOptionalTermC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var m = M;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[2]; xp = rp[2]; break;
            case 2: xp = m.KNil; break;
            case 3:
                // The action term
                if (!m.IfModulePresent) return 0;
                xp = m.KActionName;
                break;
            case 4: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int KTupledTermC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var m = M;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = m.KVoid; break;
            case 2: xp = Kinds.BinaryCon(m, m.ConTupleEntry!, (Kind?)rp[1], m.KVoid); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int KTupleListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var m = M;
        switch (r[0])
        {
            case 0: xp = Kinds.BinaryCon(m, m.ConTupleEntry!, (Kind?)rp[1], (Kind?)rp[2]); break;
            case 1: xp = Kinds.BinaryCon(m, m.ConTupleEntry!, (Kind?)rp[1], m.KVoid); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    // ------------------------------------------------------------------------
    // Kinds of kind

    private static int KKindOfKindC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
                x = r[1];
                xp = rp[1];
                if (!KindsBehaviour.IsKindOfKind((Kind?)rp[1])) return 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    // ------------------------------------------------------------------------
    // Kind variables

    /// <summary>Matches only kind variables whose values are set, and returns those values.</summary>
    private int KKindVariableR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        var k = KindsTextual.ParseKindVariableName(m.Words.Lexer.WordRawText(Wordings.FirstWn(w)), false);
        if (k != 0)
        {
            var kind = Kinds.VariableFromContext(m, k);
            if (kind is not null)
            {
                x = k;
                xp = kind;
                return 1;
            }
        }
        return 0;
    }

    /// <summary>Parses A to Z as their own abstract identities, whatever their values.</summary>
    private int KFormalVariableR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        var k = KindsTextual.ParseKindVariableName(m.Words.Lexer.WordRawText(Wordings.FirstWn(w)), false);
        if (k != 0)
        {
            x = k;
            xp = Kinds.VarConstruction(m, k, null);
            return 1;
        }
        return 0;
    }

    private int KFormalVariableSingularR(Wording w, ref int x, ref object? xp)
    {
        var m = M;
        var k = KindsTextual.ParseKindVariableNameSingular(m.Words.Lexer.WordRawText(Wordings.FirstWn(w)));
        if (k != 0)
        {
            x = k;
            xp = Kinds.VarConstruction(m, k, null);
            return 1;
        }
        return 0;
    }
}
