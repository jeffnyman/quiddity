// Ported from Inform 7, knowledge module: Chapter 3/Either-Or Property Adjectives.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public AdjectiveMeaningFamily? EitherOrPropertyAmf; // either_or_property_amf
}

public static partial class EitherOrPropertyAdjectives
{
    public static void Start(CompilerModule cm)
    {
        var f = AdjectiveMeanings.NewFamily(cm, 1)!;
        cm.Knowledge.EitherOrPropertyAmf = f;
        f.Methods!.Add(AssertionsModule.AssertAdjmMtid, (AdjmAssert)Assert);
        f.Methods.Add(AssertionsModule.PrepareSchemasAdjmMtid, (AdjmPrepareSchemas)PrepareSchemas);
        f.Methods.Add(AssertionsModule.IndexAdjmMtid, (AdjmIndex)Index);
    }

    public static int Is(CompilerModule cm, AdjectiveMeaning? am) =>
        am is not null && am.Family == cm.Knowledge.EitherOrPropertyAmf ? 1 : 0;

    public static void CreateForProperty(CompilerModule cm, Property? prn, Wording W, Kind? K)
    {
        if (prn is null || prn.EitherOrData is null) InternalErrorException.Raise("not either-or", "inform7/knowledge-module/Chapter 3/Either-Or Property Adjectives.w", 36);
        var adj = EitherOrProperties.AsAdjective(cm, prn);
        if (adj is not null)
        {
            if (AdjectiveAmbiguity.CanBeAppliedTo(cm, adj, K) != 0) return;
        }
        else
        {
            adj = Adjectives.Declare(cm.Linguistics, W, null);
            prn!.EitherOrData!.AsAdjective = adj;
        }
        var am = AdjectiveMeanings.New(cm, cm.Knowledge.EitherOrPropertyAmf, prn, W);
        AdjectiveAmbiguity.AddMeaningToAdjective(cm, am, adj);
        AdjectiveMeaningDomains.SetFromKind(cm, am, K);
    }

    public static int Assert(CompilerModule cm, AdjectiveMeaningFamily? f, AdjectiveMeaning? am, InferenceSubject? infsToAssertOn, int parity)
    {
        var prn = (Property?)am!.FamilySpecificData;
        if (parity == 0) PropertyInferences.DrawNegated(cm, infsToAssertOn, prn, null);
        else PropertyInferences.Draw(cm, infsToAssertOn, prn, null);
        return 1;
    }

    public static void PrepareSchemas(CompilerModule cm, AdjectiveMeaningFamily? family, AdjectiveMeaning? am, int T)
    {
        var prn = (Property?)am!.FamilySpecificData;
        if (am.SchemasPrepared == 0)
            RTProperties.WriteEitherOrSchemas(cm, am, prn, T);
    }

    public static int Index(CompilerModule cm, AdjectiveMeaningFamily? f, TextStream? OUT, AdjectiveMeaning? am)
    {
        var prn = (Property?)am!.FamilySpecificData;
        RTInferences.IndexEitherOr(cm, OUT, prn);
        return 1;
    }
}
