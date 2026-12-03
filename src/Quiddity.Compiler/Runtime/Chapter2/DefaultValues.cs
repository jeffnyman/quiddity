// Ported from Inform 7, runtime module: Chapter 2/Default Values.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class DefaultValues
{
    public static int ArrayEntry(CompilerModule cm, Kind? K, Wording W, string? storageName) =>
        throw Seam.NotPorted("DefaultValues__array_entry");

    public static int Val(CompilerModule cm, Kind? K, Wording W, string? storageName) =>
        throw Seam.NotPorted("DefaultValues__val");

    public static int ValAllowingNothing(CompilerModule cm, Kind? K, Wording W, string? storageName) =>
        throw Seam.NotPorted("DefaultValues__val_allowing_nothing");

    public static int ToHolster(CompilerModule cm, ValueHolster? VH, Kind? K, Wording W, string? storageName, int allowNothingObjectAsDefault) =>
        throw Seam.NotPorted("DefaultValues__to_holster");

    public static InterPair ToValuePair(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("DefaultValues__to_value_pair");

    public static InterPair FromNeptuneTerm(CompilerModule cm, TextStream? textualDescription, Kind? K) =>
        throw Seam.NotPorted("DefaultValues__from_Neptune_term");
}
