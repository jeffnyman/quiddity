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
    public static int Park(CompilerModule cm, StackFrame? frame, LocalParkingLot? lot)
    {
        var locals = frame!.LocalVariables.LocalVariableAllocation!;
        int NC = locals.Count;
        if (NC > 0)
        {
            var park = Array(cm, NC, lot);
            uint j = 0;
            foreach (var lvar in locals)
            {
                EmitCode.Inv(cm, Primitives.SequentialBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.Reference(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.LookupBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, cm.Kinds.KValue, park);
                EmitCode.ValNumber(cm, j++);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                var lvarS = LocalVariables.Declare(cm, lvar);
                EmitCode.ValSymbol(cm, cm.Kinds.KValue, lvarS);
                EmitCode.Up(cm);
            }
        }
        return NC;
    }

    public static int ParkWithPrivateLot(CompilerModule cm, StackFrame? frame, Rule? R, int marker)
    {
        int NC = frame!.LocalVariables.LocalVariableAllocation!.Count;
        if (NC > 0)
        {
            var lot = Responses.EnablePrivateParking(cm, R, marker);
            Array(cm, NC, lot);
            return Park(cm, frame, lot);
        }
        return 0;
    }

    public static void Retrieve(CompilerModule cm, StackFrame? frame, LocalParkingLot? lot)
    {
        var park = Array(cm, 0, lot);
        uint j = 0;
        foreach (var lvar in frame!.LocalVariables.LocalVariableAllocation!)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, cm.Kinds.KValue, LocalVariables.Declare(cm, lvar));
            EmitCode.Inv(cm, Primitives.LookupBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KValue, park);
            EmitCode.ValNumber(cm, j++);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    public static LocalParkingLot? NewLot(CompilerModule cm, InterName? iname)
    {
        var lot = cm.Foundation.Memory.Create<LocalParkingLot>();
        lot.Capacity = 2;
        lot.StorageIname = iname;
        return lot;
    }

    public static InterName? Array(CompilerModule cm, int N, LocalParkingLot? lot)
    {
        if (lot is null)
        {
            if (cm.Imperative.SharedParking is null)
                cm.Imperative.SharedParking = NewLot(cm, Hierarchy.Find(cm, RuntimeModule.LocalparkingHl));
            lot = cm.Imperative.SharedParking;
        }
        if (N > lot!.Capacity) lot.Capacity = N;
        return lot.StorageIname;
    }

    public static InterName? Callings(CompilerModule cm) => Array(cm, 27, null);

    public static void CompileArray(CompilerModule cm)
    {
        foreach (var lot in cm.Foundation.Memory.LoopOver<LocalParkingLot>())
        {
            var save = EmitArrays.BeginWord(cm, lot.StorageIname, cm.Kinds.KValue);
            for (int i = 0; i < lot.Capacity; i++) EmitArrays.NumericEntry(cm, 0);
            EmitArrays.End(cm, save);
        }
    }
}
