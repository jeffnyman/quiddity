// Ported from Glulxe 0.6.1: gestalt.c and gestalt.h
// Copyright (c) 1999-2023 Andrew Plotkin. Licensed under the MIT License (see NOTICE).
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Ephemeris.Glulxe;

#pragma warning disable CA1707 // C names, kept for traceability
public sealed partial class Glulxe
{
    // gestalt.h: the list of gestalt selectors for Glulxe.

    internal const uint gestulx_GlulxVersion = 0;
    internal const uint gestulx_TerpVersion = 1;
    internal const uint gestulx_ResizeMem = 2;
    internal const uint gestulx_Undo = 3;
    internal const uint gestulx_IOSystem = 4;
    internal const uint gestulx_Unicode = 5;
    internal const uint gestulx_MemCopy = 6;
    internal const uint gestulx_MAlloc = 7;
    internal const uint gestulx_MAllocHeap = 8;
    internal const uint gestulx_Acceleration = 9;
    internal const uint gestulx_AccelFunc = 10;
    internal const uint gestulx_Float = 11;
    internal const uint gestulx_ExtUndo = 12;
    internal const uint gestulx_Double = 13;

    internal const uint gestulx_CPUTick = 100; // Added by GN

    /// <summary>
    /// <c>profile_opcount</c>: defined in profile.c (not ported), counted by exec.c's
    /// <c>profile_tick()</c> for every opcode, and read by the CPUTick selector below.
    /// </summary>
    internal uint ProfileOpcount;

    internal uint DoGestalt(uint val, uint val2)
    {
        switch (val)
        {
            case gestulx_GlulxVersion:
                return 0x00030103; // Glulx spec version 3.1.3

            case gestulx_TerpVersion:
                return 0x00000601; // Glulxe version 0.6.1

            case gestulx_ResizeMem:
                return 1; // We can handle setmemsize. (FIXED_MEMSIZE is not defined.)

            case gestulx_Undo:
                if (MaxUndoLevel > 0)
                    return 1; // We can handle saveundo and restoreundo.
                return 0; // Got "--undo 0", so nope.

            case gestulx_IOSystem:
                switch (val2)
                {
                    case 0:
                        return 1; // The "null" system always works.
                    case 1:
                        return 1; // The "filter" system always works.
                    case 2:
                        return 1; // A Glk library is hooked up.
                    default:
                        return 0;
                }

            case gestulx_Unicode:
                return 1; // We can handle Unicode.

            case gestulx_MemCopy:
                return 1; // We can do mcopy/mzero.

            case gestulx_MAlloc:
                return 1; // We can handle malloc/mfree.

            case gestulx_MAllocHeap:
                return HeapGetStart();

            case gestulx_Acceleration:
                return 1; // We can do accelfunc/accelparam.

            case gestulx_AccelFunc:
                if (AccelFindFunc(val2) is not null)
                    return 1; // We know this accelerated function.
                return 0;

            case gestulx_Float:
                return 1; // We can do floating-point operations.

            case gestulx_ExtUndo:
                return 1; // We can handle hasundo and discardundo.

            case gestulx_Double:
                return 1; // We can do double-precision operations.

            case gestulx_CPUTick:
                return ProfileOpcount; // Added by GN

            default:
                return 0;
        }
    }
}
#pragma warning restore CA1707
