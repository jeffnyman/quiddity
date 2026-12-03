// Ported from Inform 7, if module: Chapter 3/Devices.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public Kind? KDevice; // K_device
}

public sealed partial class IFNonterminals
{
    private int NotableDeviceKindsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("notable_device_kinds_NTMC");
}

public static partial class PLDevices
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("PL__Devices__start");

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W) =>
        throw Seam.NotPorted("PL__Devices__new_base_kind_notify");

    public static int IFCompleteModel(CompilerModule cm, int stage) =>
        throw Seam.NotPorted("PL__Devices__IF_complete_model");
}
