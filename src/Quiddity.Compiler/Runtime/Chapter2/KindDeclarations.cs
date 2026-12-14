// Ported from Inform 7, runtime module: Chapter 2/Kind Declarations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>cached_kind_declaration</c>.</summary>
public sealed class CachedKindDeclaration : Allocated
{
    public Kind? NotedKind;
    public InterName? NotedIname;
}

public sealed partial class RuntimeModule
{
    public int NoKindsOfObject = 1; // no_kinds_of_object
}

/// <summary>
/// Declaring kinds in the Inter hierarchy, as typenames (upstream's
/// <c>RTKindDeclarations::</c>).
/// </summary>
public static partial class RTKindDeclarations
{
    public static int BaseRepresentedInInter(CompilerModule cm, Kind? K)
    {
        if (!KindsBehaviour.IsKindOfKind(K) &&
            !Quiddity.Kinds.Kinds.IsProperConstructor(K) &&
            K != cm.Kinds.KVoid &&
            K != cm.Kinds.KUnknown &&
            K != cm.Kinds.KNil) return 1;
        return 0;
    }

    public static Noun? Register(CompilerModule cm, Kind? K, Kind? super, Wording W, object? data)
    {
        var nt = Nouns.NewCommonNoun(cm.Linguistics, W, Lcon.NeuterGender,
            Nouns.AddToLexiconNtopt + Nouns.WithPluralFormsNtopt,
            KindsModule.KindSlowMC, data, Task.LanguageOfSyntax(cm));
        NameResolution.Initialise(cm, nt);
        if (KindsBehaviour.IsObject(cm.Kinds, super))
            KindsBehaviour.SetRangeNumber(K, cm.Runtime.NoKindsOfObject++);
        return nt;
    }

    public static InterName? Iname(CompilerModule cm, Kind? K)
    {
        if (BaseRepresentedInInter(cm, K) != 0)
        {
            var nt = KindsBehaviour.GetNoun(K);
            if (nt is not null && NounIdentifiers.InameSet(cm, nt) == 0)
                NounIdentifiers.SetIname(cm, nt, CreateIname(cm, K));
            return NounIdentifiers.Iname(cm, nt);
        }
        if (!Quiddity.Kinds.Kinds.IsProperConstructor(K)) InternalErrorException.Raise("bad kind", "inform7/runtime-module/Chapter 2/Kind Declarations.w", 75);
        foreach (var d in cm.Foundation.Memory.LoopOver<CachedKindDeclaration>())
            if (Quiddity.Kinds.Kinds.Eq(K, d.NotedKind))
                return d.NotedIname;
        var dec = cm.Foundation.Memory.Create<CachedKindDeclaration>();
        dec.NotedKind = K;
        dec.NotedIname = CreateIname(cm, K);
        DeclareConstructedKind(cm, dec);
        return dec.NotedIname;
    }

    public static InterName? CreateIname(CompilerModule cm, Kind? K)
    {
        var R = RTKindConstructors.Package(cm, K!.Construct);
        var KT = Str.New();
        KindsTextual.Write(cm.Kinds, KT, K);
        var W = cm.Words.Feeds.FeedText(KT);
        var v = -2;
        if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
        {
            var tcn = RTKindConstructors.TraditionalClassNumber(cm, K);
            if (tcn >= 0) v = tcn;
        }
        var iname = Hierarchy.MakeInameWithMemoAndValue(cm, RuntimeModule.KindClassHl, R, W, v);
        if (!Quiddity.Kinds.Kinds.IsProperConstructor(K)) Hierarchy.MakeAvailable(cm, iname);
        return iname;
    }

    public static void DeclareBaseKinds(CompilerModule cm)
    {
        uint c = 0;
        foreach (var K in Quiddity.Kinds.Kinds.LoopOverBaseKinds(cm.Kinds))
            if (BaseRepresentedInInter(cm, K) != 0)
            {
                DeclareBaseKind(cm, K);
                var iname = Iname(cm, K);
                var req = InterNames.Location(iname);
                Hierarchy.ApplyMetadataFromNumber(cm, req, RuntimeModule.KindSourceOrderMdHl, c++);
            }
    }

    public static void DeclareBaseKind(CompilerModule cm, Kind? K)
    {
        if (K is null) InternalErrorException.Raise("tried to emit null kind", "inform7/runtime-module/Chapter 2/Kind Declarations.w", 138);
        if (InterNames.IsDefined(Iname(cm, K))) return;
        var km = cm.Kinds;
        var dt = InterTypes.Int32Itconc;
        if (K == km.KObject) dt = InterTypes.EnumItconc;
        if (KindsBehaviour.IsAnEnumeration(km, K)) dt = InterTypes.EnumItconc;
        if (K == km.KTruthState) dt = InterTypes.Int2Itconc;
        if (K == km.KText) dt = InterTypes.TextItconc;
        if (K == km.KTable) dt = InterTypes.TableItconc;
        var S = Latticework.Super(km, K);
        if (S is not null && !Quiddity.Kinds.Kinds.ConformsTo(km, S, km.KObject)) S = null;
        if (S is not null)
        {
            DeclareBaseKind(cm, S);
            dt = InterTypes.EnumItconc;
        }
        Emit.Kind(cm, Iname(cm, K), S is not null ? Iname(cm, S) : null, dt, 0, null);
        if (BaseRepresentedInInter(cm, K) != 0)
        {
            TextStream? trans = null;
            if (K == km.KObject) trans = Str.Literal("K0_kind");
            if (Str.Len(trans) > 0)
            {
                var iname = Iname(cm, K)!;
                InterNames.SetTranslation(iname, trans);
                InterNames.ClearFlag(iname, InterSymbol.MakeNameUniqueIsymf);
                Hierarchy.MakeAvailable(cm, iname);
            }
        }
    }

    public static void DeclareConstructedKind(CompilerModule cm, CachedKindDeclaration? dec)
    {
        var km = cm.Kinds;
        var K = dec!.NotedKind;
        var arity = 0;
        var operands = new Kind?[RuntimeModule.MaxKindArity];
        uint icon = 0;
        var kc = Quiddity.Kinds.Kinds.GetConstruct(K);
        if (kc == km.ConDescription)
        {
            arity = 1;
            operands[0] = Quiddity.Kinds.Kinds.UnaryConstructionMaterial(K);
            icon = InterTypes.DescriptionItconc;
        }
        else if (kc == km.ConListOf)
        {
            arity = 1;
            operands[0] = Quiddity.Kinds.Kinds.UnaryConstructionMaterial(K);
            icon = InterTypes.ListItconc;
        }
        else if (kc == km.ConPhrase)
        {
            icon = InterTypes.FunctionItconc;
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(K, out var X, out var result);
            while (Quiddity.Kinds.Kinds.GetConstruct(X) == km.ConTupleEntry)
            {
                Quiddity.Kinds.Kinds.BinaryConstructionMaterial(X, out var A, out X);
                operands[arity++] = A;
            }
            if (arity == 0) operands[arity++] = null;
            operands[arity++] = result;
        }
        else if (kc == km.ConRule)
        {
            arity = 2;
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(K, out operands[0], out operands[1]);
            icon = InterTypes.RuleItconc;
        }
        else if (kc == km.ConRulebook)
        {
            arity = 1;
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(K, out var X, out var Y);
            operands[0] = Quiddity.Kinds.Kinds.BinaryCon(km, km.ConPhrase!, X, Y);
            icon = InterTypes.RulebookItconc;
        }
        else if (kc == km.ConTableColumn)
        {
            arity = 1;
            operands[0] = Quiddity.Kinds.Kinds.UnaryConstructionMaterial(K);
            icon = InterTypes.ColumnItconc;
        }
        else if (kc == km.ConRelation)
        {
            arity = 2;
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(K, out operands[0], out operands[1]);
            icon = InterTypes.RelationItconc;
        }
        else if (kc == km.ConActivity)
        {
            arity = 1;
            operands[0] = Quiddity.Kinds.Kinds.UnaryConstructionMaterial(K);
            icon = InterTypes.ActivityItconc;
        }
        else if (KindConstructors.Arity(kc) == 1 && KindConstructors.Variance(kc!, 0) == Latticework.Covariant)
        {
            arity = 1;
            operands[0] = Quiddity.Kinds.Kinds.UnaryConstructionMaterial(K);
            icon = InterTypes.UnaryCovItconc;
        }
        else if (KindConstructors.Arity(kc) == 1 && KindConstructors.Variance(kc!, 0) == Latticework.Contravariant)
        {
            arity = 1;
            operands[0] = Quiddity.Kinds.Kinds.UnaryConstructionMaterial(K);
            icon = InterTypes.UnaryConItconc;
        }
        else if (KindConstructors.Arity(kc) == 2 && KindConstructors.Variance(kc!, 0) == Latticework.Covariant &&
                 KindConstructors.Variance(kc!, 1) == Latticework.Covariant)
        {
            arity = 2;
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(K, out operands[0], out operands[1]);
            icon = InterTypes.BinaryCovCovItconc;
        }
        else if (KindConstructors.Arity(kc) == 2 && KindConstructors.Variance(kc!, 0) == Latticework.Covariant &&
                 KindConstructors.Variance(kc!, 1) == Latticework.Contravariant)
        {
            arity = 2;
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(K, out operands[0], out operands[1]);
            icon = InterTypes.BinaryCovConItconc;
        }
        else if (KindConstructors.Arity(kc) == 2 && KindConstructors.Variance(kc!, 0) == Latticework.Contravariant &&
                 KindConstructors.Variance(kc!, 1) == Latticework.Covariant)
        {
            arity = 2;
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(K, out operands[0], out operands[1]);
            icon = InterTypes.BinaryConCovItconc;
        }
        else if (KindConstructors.Arity(kc) == 2 && KindConstructors.Variance(kc!, 0) == Latticework.Contravariant &&
                 KindConstructors.Variance(kc!, 1) == Latticework.Contravariant)
        {
            arity = 2;
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(K, out operands[0], out operands[1]);
            icon = InterTypes.BinaryConConItconc;
        }
        else
        {
            cm.Foundation.Log("Unfortunate kind is: %u\n", K);
            InternalErrorException.Raise("unable to represent kind in inter", "inform7/runtime-module/Chapter 2/Kind Declarations.w", 208);
        }
        if (icon == 0) InternalErrorException.Raise("icon unset", "inform7/runtime-module/Chapter 2/Kind Declarations.w", 210);
        Emit.Kind(cm, dec.NotedIname, null, icon, arity, operands);
    }
}
