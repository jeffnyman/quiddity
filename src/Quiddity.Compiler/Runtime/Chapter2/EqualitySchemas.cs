// Ported from Inform 7, runtime module: Chapter 2/Equality Schemas.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>How values of two kinds are compared for equality (upstream's <c>EqualitySchemas::</c>).</summary>
public static partial class EqualitySchemas
{
    public static TextStream? InterpretEquality(CompilerModule cm, Kind? left, Kind? right)
    {
        cm.Foundation.LogIf(cm.Kinds.KindCheckingDA, "Interpreting equality test of kinds %u, %u\n", left, right);

        if (Quiddity.Kinds.Kinds.Eq(left, cm.Kinds.KTruthState) || Quiddity.Kinds.Kinds.Eq(right, cm.Kinds.KTruthState))
            return Str.Literal("(*1 && true) == (*2 && true)");

        KindConstructor? L = null, R = null;
        if (left is not null && right is not null) { L = left.Construct; R = right.Construct; }

        for (var dtcs = L!.FirstComparisonSchema; dtcs is not null; dtcs = dtcs.NextComparisonSchema)
        {
            if (Str.Len(dtcs.ComparatorUnparsed) > 0)
            {
                dtcs.Comparator = KindConstructors.Parse(cm.Kinds, dtcs.ComparatorUnparsed);
                Str.Clear(dtcs.ComparatorUnparsed);
            }
            if (R == dtcs.Comparator) return dtcs.ComparisonSchema;
        }

        if (KindConstructors.UsesBlockValues(cm.Kinds, L))
        {
            if (KindConstructors.AllowWordAsPointer(cm.Kinds, L, R))
            {
                var pall = Frames.AllocateLocalBlockValue(cm, Quiddity.Kinds.Kinds.BaseConstruction(cm.Kinds, L));
                var promotion = Str.New();
                cm.Foundation.WriteTo(promotion, "*=-ComparePV(*1, CastPV(%S, *#2, *2))==0",
                    pall!.ToRefer!.Prototype);
                return promotion;
            }
        }

        var cr = KindsBehaviour.GetComparisonRoutine(cm.Kinds, left);
        if (Str.Len(cr) == 0 ||
            Str.EqWideString(cr, "signed") ||
            Str.EqWideString(cr, "UnsignedCompare")) return Str.Literal("*=-*1 == *2");
        return Str.Literal("*=- *_1(*1, *2) == 0");
    }
}
