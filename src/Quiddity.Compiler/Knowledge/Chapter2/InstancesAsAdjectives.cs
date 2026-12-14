// Ported from Inform 7, knowledge module: Chapter 2/Instances as Adjectives.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public AdjectiveMeaningFamily? EnumerativeAmf; // enumerative_amf
}

public static partial class InstanceAdjectives
{
    public static void Start(CompilerModule cm)
    {
        var f = AdjectiveMeanings.NewFamily(cm, 2)!;
        cm.Knowledge.EnumerativeAmf = f;
        f.Methods!.Add(AssertionsModule.AssertAdjmMtid, (AdjmAssert)Assert);
    }

    public static int IsEnumerative(CompilerModule cm, AdjectiveMeaning? am) =>
        am is not null && am.Family == cm.Knowledge.EnumerativeAmf ? 1 : 0;

    public static void MakeAdjectival(CompilerModule cm, Instance? I, Property? P, Kind? set, Instance? singleton)
    {
        Kind? D = null;
        // Find the domain of the adjective
        if (singleton is not null) D = Instances.ToKind(cm, singleton);
        else if (set is not null) D = set;
        if (D is null) InternalErrorException.Raise("No adjectival constant domain", "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w", 60);
        AdjectiveMeaning? am;
        // Create the adjective meaning for this use of the instance
        {
            var NW = Instances.GetName(cm, I, 0);
            var adj = Adjectives.Declare(cm.Linguistics, NW, null);
            am = AdjectiveMeanings.New(cm, cm.Knowledge.EnumerativeAmf, I, NW);
            I!.AsAdjective = AdjectiveAmbiguity.AddMeaningToAdjective(cm, am, adj);
            if (singleton is not null) AdjectiveMeaningDomains.SetFromInstance(cm, am, singleton);
            else if (set is not null) AdjectiveMeaningDomains.SetFromKind(cm, am, set);
        }
        // Write I6 schemas for asserting and testing this use of the instance
        {
            var sch = AdjectiveMeanings.MakeSchema(cm, am, BinaryPredicateFamilies.TestAtomTask)!;
            Schemas.Modify(cm.Calculus, sch, "%k >> *1 . %n == %d",
                D, RTProperties.Iname(cm, P), I!.EnumerationIndex);
            sch = AdjectiveMeanings.MakeSchema(cm, am, BinaryPredicateFamilies.NowAtomTrueTask)!;
            Schemas.Modify(cm.Calculus, sch, "WriteGProperty(%k, *1, %n, %d)",
                D, RTProperties.Iname(cm, P), I.EnumerationIndex);
        }
    }

    public static int Assert(CompilerModule cm, AdjectiveMeaningFamily? f, AdjectiveMeaning? am, InferenceSubject? infsToAssertOn, int parity)
    {
        if (parity == 0) return 0;
        var I = (Instance?)am!.FamilySpecificData;
        var P = Properties.PropertyWithSameNameAs(cm, Instances.ToKind(cm, I));
        if (P is null) InternalErrorException.Raise("enumerative adjective on non-property", "inform7/knowledge-module/Chapter 2/Instances as Adjectives.w", 93);
        PropertyInferences.Draw(cm, infsToAssertOn, P, Rvalues.FromInstance(cm, I));
        return 1;
    }
}
