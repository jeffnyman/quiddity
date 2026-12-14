// Ported from Inform 7, inter/building-module: Chapter 3/Value Holsters.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>
/// Upstream's <c>value_holster</c>: holds a value compiled either as a pair of Inter
/// data words or as Inter code. Upstream passes pointers to these, so it is a class.
/// </summary>
public sealed class ValueHolster
{
    public int VhmodeWanted;
    public int VhmodeProvided;
    public InterPair Val;
}

/// <summary>Upstream's <c>Holsters::</c>.</summary>
public static class Holsters
{
    public const int InterDataVhmode = 1;
    public const int InterValVhmode = 2;
    public const int InterVoidVhmode = 3;
    public const int NoVhmode = 4;

    public static ValueHolster New(int vhm)
    {
        var vh = new ValueHolster
        {
            Val = InterValuePairs.Undef(),
            VhmodeWanted = vhm,
            VhmodeProvided = NoVhmode,
        };
        if (vhm == NoVhmode) InternalErrorException.Raise("can't want NO_VHMODE", "inter/building-module/Chapter 3/Value Holsters.w", 52);
        return vh;
    }

    public static bool ValuePairAllowed(ValueHolster? vh)
    {
        if (vh is null) InternalErrorException.Raise("no VH", "inter/building-module/Chapter 3/Value Holsters.w", 62);
        return vh!.VhmodeWanted == InterDataVhmode || vh.VhmodeWanted == InterValVhmode;
    }

    public static void HolsterPair(ValueHolster? vh, InterPair val)
    {
        if (vh is null) InternalErrorException.Raise("no VH", "inter/building-module/Chapter 3/Value Holsters.w", 72);
        vh!.Val = val;
        vh.VhmodeProvided = InterDataVhmode;
    }

    public static InterPair UnholsterToPair(ValueHolster? vh)
    {
        if (vh is null) InternalErrorException.Raise("no VH", "inter/building-module/Chapter 3/Value Holsters.w", 90);
        switch (vh!.VhmodeProvided)
        {
            case InterDataVhmode:
                break;
            case InterValVhmode:
                InternalErrorException.Raise("impossible to unholster pair for compiled val code", "inter/building-module/Chapter 3/Value Holsters.w", 95);
                break;
            case InterVoidVhmode:
                InternalErrorException.Raise("impossible to unholster pair for compiled void code", "inter/building-module/Chapter 3/Value Holsters.w", 98);
                break;
            case NoVhmode:
                vh.VhmodeProvided = InterDataVhmode;
                vh.Val = InterValuePairs.Number(0);
                break;
        }
        return vh.Val;
    }

    public static void UnholsterToCodeVal(InterTree I, ValueHolster? vh)
    {
        if (vh is null) InternalErrorException.Raise("no VH", "inter/building-module/Chapter 3/Value Holsters.w", 119);
        switch (vh!.VhmodeProvided)
        {
            case InterDataVhmode:
            case NoVhmode:
                {
                    var val = UnholsterToPair(vh);
                    Produce.Val(I, BuildingModule.Of(I).KValue, val);
                    vh.VhmodeProvided = InterValVhmode;
                    break;
                }
            case InterValVhmode:
                break;
            case InterVoidVhmode:
                InternalErrorException.Raise("impossible to use void Inter code in val context", "inter/building-module/Chapter 3/Value Holsters.w", 131);
                break;
        }
    }
}
