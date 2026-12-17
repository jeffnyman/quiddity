namespace Quiddity.Ephemeris.ZMachine.Streams;

/// <summary>
/// A transcript that needs to know where the player's input begins, as one that wraps its
/// lines does: what is printed before the input is then complete.
/// </summary>
internal interface ITranscriptInput
{
    /// <summary>Called before the player's input is echoed to the transcript.</summary>
    void BeginInput();
}
