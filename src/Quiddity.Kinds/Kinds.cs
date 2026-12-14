// Ported from Inform 7, kinds module: Chapter 2/Kinds.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Lexicon;
using Quiddity.Linguistics;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>
/// A node in a tree representing a kind (upstream's <c>kind</c>): a construction made by
/// applying a <see cref="KindConstructor"/> to up to two other kinds. Kinds are never
/// changed once made, and two different objects can represent the same kind, so they are
/// compared with <see cref="Kinds.Eq"/>.
/// </summary>
public sealed class Kind
{
    /// <summary>Which constructor made this; never null once the kind is made.</summary>
    public KindConstructor Construct = null!;

    /// <summary>Used only if <see cref="Construct"/> is <c>CON_KIND_VARIABLE</c>: 1 (A) to 26 (Z).</summary>
    public int KindVariableNumber;

    /// <summary>Used only if <see cref="Construct"/> is <c>CON_INTERMEDIATE</c>.</summary>
    public UnitSequence? IntermediateResult;

    /// <summary>Used if the arity is positive, or for <c>CON_KIND_VARIABLE</c> (its declaration).</summary>
    public readonly Kind?[] KcArgs = new Kind?[KindConstructors.MaxKindConstructionArity];
}

/// <summary>Building and comparing kinds (upstream's <c>Kinds::</c>).</summary>
public static class Kinds
{
    /// <summary>Upstream's <c>ALWAYS_MATCH</c>: provably correct at compile time.</summary>
    public const int AlwaysMatch = 2;

    /// <summary>Upstream's <c>SOMETIMES_MATCH</c>: provably reduced to a check feasible at run-time.</summary>
    public const int SometimesMatch = 1;

    /// <summary>Upstream's <c>NEVER_MATCH</c>: provably incorrect at compile time.</summary>
    public const int NeverMatch = 0;

    // ------------------------------------------------------------------------
    // Construction

    /// <summary>A construction with arity 0, cached with the constructor.</summary>
    public static Kind BaseConstruction(KindsModule m, KindConstructor? con)
    {
        if (con is null) InternalErrorException.Raise("impossible construction", "services/kinds-module/Chapter 2/Kinds.w", 82);
        if (con == m.ConKindVariable || con == m.ConIntermediate)
            InternalErrorException.Raise("forbidden construction", "services/kinds-module/Chapter 2/Kinds.w", 84);
        switch (KindConstructors.Arity(con))
        {
            case 1:
                if (con == m.ConListOf) return UnaryCon(m, con!, null);
                return UnaryCon(m, con!, m.KValue);
            case 2:
                return BinaryCon(m, con!, m.KValue, m.KValue);
        }
        if (con!.CachedKind is not null) return con.CachedKind;
        var k = NewRaw();
        k.Construct = con;
        con.CachedKind = k;
        m.NoBaseKindsCreated++;
        return k;
    }

    /// <summary>A construction for the intermediate result of a calculation, never cached.</summary>
    public static Kind IntermediateConstruction(KindsModule m, UnitSequence? ik)
    {
        if (ik is null) InternalErrorException.Raise("made unknown as Kinds__intermediate_construction", "services/kinds-module/Chapter 2/Kinds.w", 112);
        var k = NewRaw();
        k.Construct = m.ConIntermediate!;
        k.IntermediateResult = ik!.Copy();
        m.NoIntermediateKindsCreated++;
        return k;
    }

    /// <summary>A formal variable: a placeholder for the kind stored in variable <paramref name="n"/>.</summary>
    public static Kind VarConstruction(KindsModule m, int n, Kind? declaration)
    {
        if (n == 0 || n > Latticework.MaxKindVariables) InternalErrorException.Raise("bad kind variable", "services/kinds-module/Chapter 2/Kinds.w", 127);
        var k = NewRaw();
        k.Construct = m.ConKindVariable!;
        k.KindVariableNumber = n;
        k.KcArgs[0] = declaration;
        return k;
    }

    public static Kind UnaryCon(KindsModule m, KindConstructor con, Kind? x)
    {
        if (KindConstructors.Arity(con) != 1) InternalErrorException.Raise("bad unary construction", "services/kinds-module/Chapter 2/Kinds.w", 151);
        var k = NewRaw();
        k.Construct = con;
        k.KcArgs[0] = x;
        m.NoConstructedKindsCreated++;
        return k;
    }

    public static Kind BinaryCon(KindsModule m, KindConstructor con, Kind? x, Kind? y)
    {
        if (KindConstructors.Arity(con) != 2) InternalErrorException.Raise("bad binary construction", "services/kinds-module/Chapter 2/Kinds.w", 160);
        var k = NewRaw();
        k.Construct = con;
        k.KcArgs[0] = x;
        k.KcArgs[1] = y;
        m.NoConstructedKindsCreated++;
        if (con == m.ConPhrase)
        {
            if (x is null || y is null) InternalErrorException.Raise("bad function kind", "services/kinds-module/Chapter 2/Kinds.w", 165);
            if (y!.Construct == m.ConTupleEntry) InternalErrorException.Raise("bizarre", "services/kinds-module/Chapter 2/Kinds.w", 166);
        }
        return k;
    }

    private static Kind NewRaw() => new();

    // ------------------------------------------------------------------------
    // Constructing kinds for functions and pairs

    /// <summary>The kind of a function from the given arguments to <paramref name="returnK"/> (or to nothing).</summary>
    public static Kind FunctionKind(KindsModule m, int noArgs, Kind?[] args, Kind? returnK)
    {
        var argumentsK = m.KVoid;
        for (var i = noArgs - 1; i >= 0; i--)
            argumentsK = BinaryCon(m, m.ConTupleEntry!, args[i], argumentsK);
        returnK ??= m.KNil;
        return BinaryCon(m, m.ConPhrase!, argumentsK, returnK);
    }

    public static Kind PairKind(KindsModule m, Kind? x, Kind? y) => BinaryCon(m, m.ConCombination!, x, y);

    // ------------------------------------------------------------------------
    // Iterating through kinds

    /// <summary>
    /// Upstream's <c>LOOP_OVER_BASE_KINDS</c>: a base construction for every constructor
    /// except the formal variable and intermediate ones, in creation order.
    /// </summary>
    public static IEnumerable<Kind> LoopOverBaseKinds(KindsModule m)
    {
        for (var k = FirstBaseK(m); k is not null; k = NextBaseK(m, k))
            yield return k;
    }

    public static Kind? FirstBaseK(KindsModule m)
    {
        foreach (var con in m.Foundation.Memory.LoopOver<KindConstructor>())
            if (con != m.ConKindVariable && con != m.ConIntermediate)
                return BaseConstruction(m, con);
        return null;
    }

    public static Kind? NextBaseK(KindsModule m, Kind? k)
    {
        if (k is null) return null;
        KindConstructor? con = k.Construct;
        do
        {
            con = Memory.Next(con!);
        } while (con is not null && (con == m.ConKindVariable || con == m.ConIntermediate));
        if (con is null) return null;
        return BaseConstruction(m, con);
    }

    // ------------------------------------------------------------------------
    // Annotations of kinds

    public static KindConstructor? GetConstruct(Kind? k) => k?.Construct;

    public static bool IsIntermediate(KindsModule m, Kind? k) => k is not null && k.Construct == m.ConIntermediate;

    public static int GetVariableNumber(KindsModule m, Kind? k) =>
        k is not null && k.Construct == m.ConKindVariable ? k.KindVariableNumber : -1;

    public static Kind? GetVariableStipulation(KindsModule m, Kind? k) =>
        k is not null && k.Construct == m.ConKindVariable ? k.KcArgs[0] : null;

    public static bool IsProperConstructor(Kind? k) => ArityOfConstructor(k) > 0;

    public static int ArityOfConstructor(Kind? k) => k is null ? 0 : KindConstructors.Arity(k.Construct);

    /// <summary>Given, say, <c>list of numbers</c>, returns <c>number</c>.</summary>
    public static Kind? UnaryConstructionMaterial(Kind? k)
    {
        if (ArityOfConstructor(k) != 1) return null;
        return k!.KcArgs[0];
    }

    public static void BinaryConstructionMaterial(Kind? k, out Kind? x, out Kind? y)
    {
        if (ArityOfConstructor(k) != 2)
        {
            x = null;
            y = null;
        }
        else
        {
            x = k!.KcArgs[0];
            y = k.KcArgs[1];
        }
    }

    // ------------------------------------------------------------------------
    // Traversing the tree

    /// <summary>Whether <paramref name="con"/> is used at any node of the tree.</summary>
    public static bool Contains(Kind? k, KindConstructor? con)
    {
        if (k is null) return false;
        if (k.Construct == con) return true;
        for (var i = 0; i < KindConstructors.MaxKindConstructionArity; i++)
            if (Contains(k.KcArgs[i], con))
                return true;
        return false;
    }

    // ------------------------------------------------------------------------
    // Kind variable substitution

    /// <summary>
    /// Substitutes the kind variables in <paramref name="k"/> with <paramref name="meanings"/>
    /// (indexed 1 to 26), or the current values of the variables if that is null;
    /// <paramref name="changed"/> is set if anything changed, and left alone otherwise.
    /// </summary>
    public static Kind? Substitute(KindsModule m, Kind? k, Kind?[]? meanings, ref bool changed, bool contra) =>
        SubstituteInner(m, k, meanings, ref changed, contra, Latticework.Covariant);

    public static Kind? SubstituteInner(KindsModule m, Kind? k, Kind?[]? meanings, ref bool changed, bool contra,
        int wayIn)
    {
        meanings ??= m.ValuesOfKindVariables;
        var n = GetVariableNumber(m, k);
        if (n > 0)
        {
            changed = true;
            if (contra && wayIn == Latticework.Contravariant && Eq(meanings[n], m.KValue))
                return m.KNil;
            return meanings[n];
        }
        if (IsProperConstructor(k))
        {
            bool tx = false, ty = false;
            var a = ArityOfConstructor(k);
            if (a == 1)
            {
                var x = UnaryConstructionMaterial(k);
                var xAfter = SubstituteInner(m, x, meanings, ref tx, contra,
                    KindConstructors.Variance(GetConstruct(k)!, 0));
                if (tx)
                {
                    changed = true;
                    return UnaryCon(m, k!.Construct, xAfter);
                }
            }
            else
            {
                BinaryConstructionMaterial(k, out var x, out var y);
                var vx = KindConstructors.Variance(GetConstruct(k)!, 0);
                var vy = KindConstructors.Variance(GetConstruct(k)!, 1);
                if (GetConstruct(k) == m.ConTupleEntry)
                {
                    vx = wayIn;
                    vy = wayIn;
                }
                var xAfter = SubstituteInner(m, x, meanings, ref tx, contra, vx);
                var yAfter = SubstituteInner(m, y, meanings, ref ty, contra, vy);
                if (tx || ty)
                {
                    changed = true;
                    return BinaryCon(m, k!.Construct, xAfter, yAfter);
                }
            }
        }
        return k;
    }

    // ------------------------------------------------------------------------
    // Weakening

    /// <summary>Rounds a kind up to <paramref name="w"/>: any subkind of <paramref name="w"/> becomes <paramref name="w"/>, respecting variance.</summary>
    public static Kind? Weaken(KindsModule m, Kind? k, Kind? w)
    {
        if (IsProperConstructor(k))
        {
            var a = ArityOfConstructor(k);
            if (a == 1)
            {
                var x = UnaryConstructionMaterial(k);
                var wx = x;
                if (KindConstructors.Variance(k!.Construct, 0) == Latticework.Covariant) wx = Weaken(m, x, w);
                return UnaryCon(m, k.Construct, wx);
            }
            else
            {
                BinaryConstructionMaterial(k, out var x, out var y);
                Kind? wx = x, wy = y;
                if (KindConstructors.Variance(k!.Construct, 0) == Latticework.Covariant) wx = Weaken(m, x, w);
                if (KindConstructors.Variance(k.Construct, 1) == Latticework.Covariant) wy = Weaken(m, y, w);
                return BinaryCon(m, k.Construct, wx, wy);
            }
        }
        else
        {
            if (k is not null && ConformsTo(m, k, w) && !Eq(k, m.KNil) && !Eq(k, m.KVoid)) return w;
        }
        return k;
    }

    // ------------------------------------------------------------------------
    // Property dereferencing

    public static Kind? DereferenceProperties(KindsModule m, Kind? k)
    {
        if (k is not null && k.Construct == m.ConProperty)
            return UnaryConstructionMaterial(k);
        if (IsProperConstructor(k))
        {
            var a = ArityOfConstructor(k);
            if (a == 1)
            {
                var x = UnaryConstructionMaterial(k);
                return UnaryCon(m, k!.Construct, DereferenceProperties(m, x));
            }
            else
            {
                BinaryConstructionMaterial(k, out var x, out var y);
                // Upstream evaluates the arguments left to right.
                var dx = DereferenceProperties(m, x);
                var dy = DereferenceProperties(m, y);
                return BinaryCon(m, k!.Construct, dx, dy);
            }
        }
        return k;
    }

    // ------------------------------------------------------------------------
    // Creating new base kind constructors

    /// <summary>
    /// Makes a new base kind called <paramref name="w"/> with superkind <paramref name="super"/>,
    /// in response to sentences like "Texture is a kind of value."
    /// </summary>
    public static Kind NewBase(KindsModule m, Wording w, Kind? super)
    {
        m.ProtectedModelProcedure?.Invoke();

        var k = BaseConstruction(m,
            KindConstructors.New(m, GetConstruct(super), null, Str.Literal("#NEW"), KindConstructors.BaseConstructorGrp));

        // Use the source-text name to attach a noun to the constructor
        Noun? nt;
        if (m.RegisterNounKindsCallback is not null)
            nt = m.RegisterNounKindsCallback(k, super, w, k.Construct);
        else
            nt = Nouns.NewCommonNoun(m.Linguistics, w, Lcon.NeuterGender,
                Nouns.AddToLexiconNtopt + Nouns.WithPluralFormsNtopt,
                KindsModule.KindSlowMC, k.Construct, null);
        KindConstructors.AttachNoun(k.Construct, nt);

        FamiliarKinds.NoticeNewKind(m, k, w);
        m.NewBaseKindsCallback?.Invoke(k, super, KindsBehaviour.GetIdentifier(k), w);

        MakeSubkindInner(m, k, super);

        m.LatestBaseKindOfValue = k;
        m.Foundation.LogIf(m.KindCreationsDA, "Created base kind %u\n", k);
        return k;
    }

    // ------------------------------------------------------------------------
    // Making subkinds

    public static void MakeSubkind(KindsModule m, Kind? sub, Kind? super)
    {
        m.ProtectedModelProcedure?.Invoke();
        if (sub is null)
        {
            m.Foundation.Log("Tried to set kind to %u\n", super);
            InternalErrorException.Raise("Tried to set the kind of a null kind", "services/kinds-module/Chapter 2/Kinds.w", 501);
        }
        if (m.HierarchyVetoMoveKindsCallback is not null && m.HierarchyVetoMoveKindsCallback(sub!, super)) return;
        var existing = Latticework.Super(m, sub);
        switch (Compatible(m, existing, super))
        {
            case NeverMatch:
                m.Foundation.Log("Tried to make %u a kind of %u\n", sub, super);
                if (m.Foundation.Errors.ProblemCount == 0)
                    m.ProblemHandler(KindsModule.KindUnalterableKindError,
                        KindsBehaviour.GetSuperkindSetAt(sub), null, super, existing);
                break;
            case SometimesMatch:
                MakeSubkindInner(m, sub!, super);
                break;
        }
    }

    public static void MakeSubkindInner(KindsModule m, Kind sub, Kind? super)
    {
        if (Eq(super, sub))
        {
            if (m.Foundation.Errors.ProblemCount == 0)
                m.ProblemHandler(KindsModule.KindsCircular2KindError,
                    KindsBehaviour.GetSuperkindSetAt(sub), null, super, sub);
            return;
        }
        var k = super;
        while (k is not null)
        {
            if (Eq(k, sub))
            {
                if (m.Foundation.Errors.ProblemCount == 0)
                    m.ProblemHandler(KindsModule.KindsCircularKindError,
                        KindsBehaviour.GetSuperkindSetAt(super), null, super,
                        Latticework.Super(m, sub));
                return;
            }
            k = Latticework.Super(m, k);
        }
        m.HierarchyMoveKindsCallback?.Invoke(sub, super);
        KindsBehaviour.SetSuperkindSetAt(sub, m.Syntax.CurrentSentence);
        m.Foundation.LogIf(m.KindChangesDA, "Making %u a subkind of %u\n", sub, super);
    }

    // ------------------------------------------------------------------------
    // Annotating vocabulary

    public static Kind? ReadKindMarkingFromVocabulary(VocabularyEntry? ve) =>
        ve is null ? null : (Kind?)VocabularyLexiconData.Of(ve).OneWordKind;

    public static void MarkVocabularyAsKind(KindsModule m, VocabularyEntry ve, Kind? k)
    {
        VocabularyLexiconData.Of(ve).OneWordKind = k;
        Vocabulary.SetFlags(ve, KindsModule.KindFastMC);
        m.Words.Nti.MarkVocabulary(ve, m.Nonterminals.KKind);
    }

    // ------------------------------------------------------------------------
    // From context

    /// <summary>The current value of kind variable <paramref name="v"/> (1 to 26), if the client knows one.</summary>
    public static Kind? VariableFromContext(KindsModule m, int v) => m.KindVariableFromContext?.Invoke(v);

    // ------------------------------------------------------------------------
    // Equality

    /// <summary>
    /// Whether two kind trees represent the same kind. (Upstream compares the kinds'
    /// variable numbers with <c>Kinds::get_variable_number</c>; once the constructors are
    /// known to be the same, comparing the fields is equivalent, since only formal
    /// variables have a nonzero number.)
    /// </summary>
    public static bool Eq(Kind? k1, Kind? k2)
    {
        if (k1 is null) return k2 is null;
        if (k2 is null) return false;
        if (k1.Construct != k2.Construct) return false;
        if (k1.IntermediateResult is not null && k2.IntermediateResult is null) return false;
        if (k1.IntermediateResult is null && k2.IntermediateResult is not null) return false;
        if (k1.IntermediateResult is not null &&
            !KindsDimensions.CompareUnitSequences(k1.IntermediateResult, k2.IntermediateResult)) return false;
        if (k1.KindVariableNumber != k2.KindVariableNumber)
            return false;
        for (var i = 0; i < KindConstructors.MaxKindConstructionArity; i++)
            if (!Eq(k1.KcArgs[i], k2.KcArgs[i]))
                return false;
        return true;
    }

    public static bool Ne(Kind? k1, Kind? k2) => !Eq(k1, k2);

    // ------------------------------------------------------------------------
    // Conformance and compatibility

    public static bool ConformsTo(KindsModule m, Kind? from, Kind? to) =>
        Latticework.OrderRelation(m, from, to, false) == AlwaysMatch;

    public static int Compatible(KindsModule m, Kind? from, Kind? to)
    {
        if (Eq(from, to)) return AlwaysMatch;

        m.Foundation.LogIf(m.KindCheckingDA, "(Is the kind %u compatible with %u?", from, to);
        switch (Latticework.OrderRelation(m, from, to, true))
        {
            case NeverMatch: m.Foundation.LogIf(m.KindCheckingDA, " No)\n"); return NeverMatch;
            case AlwaysMatch: m.Foundation.LogIf(m.KindCheckingDA, " Yes)\n"); return AlwaysMatch;
            case SometimesMatch: m.Foundation.LogIf(m.KindCheckingDA, " Sometimes)\n"); return SometimesMatch;
        }

        InternalErrorException.Raise("bad return value from Kinds__compatible", "services/kinds-module/Chapter 2/Kinds.w", 644);
        return NeverMatch;
    }
}
