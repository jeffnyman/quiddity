// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using Quiddity.Ephemeris.Glk;
using Quiddity.Ephemeris.ZMachine.Execution;

namespace Quiddity;

/// <summary>How a <see cref="PlaySession"/> plays a story. Every member has a default.</summary>
public sealed record PlayOptions
{
    /// <summary>
    /// The time the story is told it is, in seconds since 1970-01-01 00:00:00 UTC, which
    /// stays fixed for the whole session, so that a story reading the clock plays the same
    /// way every time. By default, the computer's clock. (Only Glulx stories can read the
    /// clock: the Z-machine has none.)
    /// </summary>
    public long? FixedTime { get; init; }

    /// <summary>The time zone the story's local time is in. By default, the computer's.</summary>
    public TimeZoneInfo? TimeZone { get; init; }

    /// <summary>
    /// Seeds the story's random numbers, so that a session given the same seed and the
    /// same input plays the same way every time. By default, the session chooses a seed
    /// unpredictably, which its <see cref="PlaySession.Options"/> then show, so that a
    /// snapshot of it replays the same way (see <see cref="PlaySession.Snapshot"/>); except
    /// that a Glulx story given <see cref="FixedTime"/> has its random numbers seeded from
    /// it, as Glulxe does from the clock. A story may still ask for a predictable
    /// sequence of its own. (For Glulx, seeds 0 and 1 are the same.)
    /// </summary>
    public int? RandomSeed { get; init; }

    /// <summary>The width of the screen, in characters: 80 by default.</summary>
    public int Width { get; init; } = 80;

    /// <summary>The height of the screen, in lines: 24 by default.</summary>
    public int Height { get; init; } = 24;

    /// <summary>
    /// For a Glulx story, the width of a character cell in pixels, which graphics windows,
    /// and pictures among text, are measured in: 1 by default, so that a pixel is a
    /// character. A host that draws gives its own font's size.
    /// </summary>
    public int CellWidth { get; init; } = 1;

    /// <summary>For a Glulx story, the height of a character cell (a line) in pixels: 1 by default.</summary>
    public int CellHeight { get; init; } = 1;

    /// <summary>
    /// The directory in which the story's files (saved games, transcripts, data files) are
    /// read and written. By default, the process's current directory, read when the
    /// session opens.
    /// </summary>
    public string? WorkingDirectory { get; init; }

    /// <summary>
    /// The most instructions the story may carry out between two inputs: a story that runs
    /// on for longer, as one caught in an endless loop does, pauses with
    /// <see cref="PauseReason.BudgetExceeded"/>, and may then be let run for another budget
    /// or be disposed of. By default, there is no limit.
    /// </summary>
    public long? InstructionBudget { get; init; }

    /// <summary>Changes the options a Z-machine story is run with (for the tests).</summary>
    internal Func<InterpreterOptions, InterpreterOptions>? ZMachineOptions { get; init; }

    /// <summary>Prepares the Glk library a Glulx story is run on, and adds to Glulxe's arguments (for the tests).</summary>
    internal Action<GlkLibrary, List<string>>? GlulxSetup { get; init; }
}
