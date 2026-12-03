// Ported from Inform 7, imperative module: Chapter 3/Local Parking.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>local_parking_lot</c>.</summary>
public sealed class LocalParkingLot : Allocated
{
    public int Capacity;
    public InterName? StorageIname;
}

public sealed partial class ImperativeModule
{
    public LocalParkingLot? SharedParking; // shared_parking
}

public static partial class LocalParking
{
    public static int Park(CompilerModule cm, StackFrame? frame, LocalParkingLot? lot) =>
        throw Seam.NotPorted("LocalParking__park");

    public static int ParkWithPrivateLot(CompilerModule cm, StackFrame? frame, Rule? R, int marker) =>
        throw Seam.NotPorted("LocalParking__park_with_private_lot");

    public static void Retrieve(CompilerModule cm, StackFrame? frame, LocalParkingLot? lot) =>
        throw Seam.NotPorted("LocalParking__retrieve");

    public static LocalParkingLot? NewLot(CompilerModule cm, InterName? iname) =>
        throw Seam.NotPorted("LocalParking__new_lot");

    public static InterName? Array(CompilerModule cm, int N, LocalParkingLot? lot) =>
        throw Seam.NotPorted("LocalParking__array");

    public static InterName? Callings(CompilerModule cm) =>
        throw Seam.NotPorted("LocalParking__callings");

    public static void CompileArray(CompilerModule cm) =>
        throw Seam.NotPorted("LocalParking__compile_array");
}
