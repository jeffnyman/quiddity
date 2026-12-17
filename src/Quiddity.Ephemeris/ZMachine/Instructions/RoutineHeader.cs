// Derived from Rezrov: src/Rezrov.ZMachine/Instructions/RoutineHeader.cs
// Copyright (c) Jeff Nyman. Used in Quiddity under the Artistic License 2.0.

namespace Quiddity.Ephemeris.ZMachine.Instructions;

/// <summary>
/// The bytes at the start of a routine, before its first instruction.
/// </summary>
/// <remarks>
/// [zm 5.2] A routine begins with a byte giving how many local variables
/// it has, 0 to 15. [zm 5.2.1] In Versions 1 to 4 that many words of
/// initial values follow; from Version 5 the locals start at zero and
/// there is nothing more. [zm 5.3] Execution begins at the byte after
/// that, and there is no end marker: a routine ends when it returns.
/// </remarks>
/// <param name="Address">Where the routine begins.</param>
/// <param name="LocalCount">How many local variables the routine has.</param>
/// <param name="CodeAddress">Where the first instruction begins.</param>
/// <param name="HasInitialValues">
/// Whether the local count is followed by a word of initial value for
/// each local, as in Version 3.
/// </param>
public readonly record struct RoutineHeader(int Address, int LocalCount, int CodeAddress, bool HasInitialValues = false)
{
    /// <summary>[zm 5.2] The most locals a routine can have.</summary>
    public const int MaxLocals = 15;

    /// <summary>
    /// Reads the header of the routine at <paramref name="address"/>.
    /// </summary>
    /// <param name="memory">The story's memory.</param>
    /// <param name="address">Where the routine begins.</param>
    /// <param name="initialValues">
    /// True for Version 3, where [zm 5.2.1] the local count is followed by
    /// an initial value for each local.
    /// </param>
    /// <exception cref="InvalidDataException">
    /// The local count is more than 15, which usually means the address
    /// is not a routine at all.
    /// </exception>
    public static RoutineHeader Read(ZMemory memory, int address, bool initialValues = false)
    {
        ArgumentNullException.ThrowIfNull(memory);

        int count = memory.ReadByte(address);
        if (count > MaxLocals)
        {
            throw new InvalidDataException(
                $"The routine at {address:X4} claims {count} locals, and a routine can have at most {MaxLocals}.");
        }

        // [zm 5.2.1] From Version 5 there are no initial values to skip.
        return initialValues
            ? new RoutineHeader(address, count, address + 1 + (2 * count), true)
            : new RoutineHeader(address, count, address + 1);
    }

    /// <summary>
    /// The initial value of local <paramref name="index"/>, counting from
    /// 0: [zm 5.2.1] a word after the local count in Version 3, and 0 from
    /// Version 5.
    /// </summary>
    public ushort InitialValue(ZMemory memory, int index)
    {
        ArgumentNullException.ThrowIfNull(memory);
        return HasInitialValues ? memory.ReadWord(Address + 1 + (2 * index)) : (ushort)0;
    }
}
