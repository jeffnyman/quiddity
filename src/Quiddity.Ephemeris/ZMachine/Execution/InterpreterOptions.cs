using Quiddity.Ephemeris.ZMachine.Sound;
using Quiddity.Ephemeris.ZMachine.Streams;

namespace Quiddity.Ephemeris.ZMachine.Execution;

/// <summary>
/// The parts of an <see cref="Interpreter"/> a host may supply beyond its
/// screen and keyboard, each with a default.
/// </summary>
public sealed class InterpreterOptions
{
    /// <summary>
    /// [zm 2.4] The source of random numbers. A fresh
    /// <see cref="RandomGenerator"/> when not given.
    /// </summary>
    public IRandomGenerator? Random { get; init; }

    /// <summary>
    /// [zm 7.6] How the host chooses files for saves, transcripts, and
    /// recorded commands. None are offered when not given.
    /// </summary>
    public IFileChooser? Files { get; init; }

    /// <summary>[zm 9.2] Where bleeps go. Nowhere when not given.</summary>
    public ISound? Sound { get; init; }

    /// <summary>
    /// [zm 11.1.3] The machine the game is told it is running on, written
    /// to header byte $1E.
    /// </summary>
    public InterpreterNumber InterpreterNumber { get; init; } = InterpreterNumber.IbmPc;

    /// <summary>
    /// [zm 11.1.3.1] The interpreter version written to header byte $1F,
    /// which by convention is a capital letter.
    /// </summary>
    public byte InterpreterVersion { get; init; } = (byte)'E';

    /// <summary>
    /// [zm A] What to make of a story doing something the standard leaves
    /// undefined.
    /// </summary>
    public ErrorLevel ErrorLevel { get; init; } = ErrorLevel.ReportOnce;

    /// <summary>
    /// Called each time the interpreter has written its own fields into
    /// the header, at the start, after a restart, and after a restore, so
    /// that the host can change any of them: the screen's dimensions in
    /// lines and units, the font size, the default colors, the standard
    /// revision. Whatever this writes is what the game reads.
    /// </summary>
    public Action<StoryHeader>? AdjustHeader { get; init; }

    /// <summary>
    /// [zm op:save_undo] How many states the undo cache keeps before it
    /// drops the oldest. <see cref="Saves.UndoHistory.MaxStates"/> when
    /// not given.
    /// </summary>
    public int UndoLevels { get; init; } = Saves.UndoHistory.MaxStates;

    /// <summary>
    /// [zm op:read] Whether the read opcode holds the game to its
    /// buffers, as the standard asks: a halt when either buffer cannot
    /// hold a single character or word, and a command cut to the length
    /// byte 0 of the text buffer allows. An interpreter that checks
    /// neither, handing over the whole line it was given, is reproduced
    /// by turning this off.
    /// </summary>
    public bool ChecksInputBuffers { get; init; } = true;

    /// <summary>
    /// [zm op:print_obj] Whether printing object 0 reads a short name
    /// from where object 0's entry would be, just below object 1's, as
    /// an interpreter that does not check the object number does. By
    /// default object 0 prints nothing.
    /// </summary>
    public bool PrintsObjectZeroUnchecked { get; init; }

    /// <summary>
    /// [zm op:print_obj] Whether an object whose short name is empty is
    /// printed as "object#" and its number, as the interpreter upstream's
    /// tests use prints it, on the status line too. By default it prints
    /// nothing.
    /// </summary>
    public bool NamesUnnamedObjects { get; init; }

    /// <summary>
    /// [zm 7.4] Whether a transcript bit already set in Flags 2 when the
    /// story starts turns the transcript on, as the game setting it
    /// does. An interpreter that notices only the game setting the bit
    /// is reproduced by turning this off.
    /// </summary>
    public bool TranscriptFromStoryFile { get; init; } = true;
}
