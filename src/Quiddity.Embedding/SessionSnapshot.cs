// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity;

/// <summary>
/// A story as it was at a pause where it waited for input, taken by
/// <see cref="PlaySession.Snapshot"/>, from which <see cref="PlaySession.RestoreAsync"/>
/// opens a new session there. A snapshot does not change, and can be restored any number of
/// times, each time to an independent session.
/// </summary>
public sealed class SessionSnapshot
{
    internal SessionSnapshot(byte[] file, PlayOptions options, IReadOnlyList<SessionAnswer> answers, SessionPause pause)
    {
        File = file;
        Options = options;
        Answers = answers;
        Pause = pause;
    }

    /// <summary>The options the story was played with, including the seed its session was given.</summary>
    public PlayOptions Options { get; }

    /// <summary>The pause the story waited at when the snapshot was taken, with what it did since the pause before.</summary>
    public SessionPause Pause { get; }

    /// <summary>How many answers the story had been given: the turns it had played, counting resizes and the like.</summary>
    public int AnswerCount => Answers.Count;

    /// <summary>The story file the session was opened with.</summary>
    internal byte[] File { get; }

    /// <summary>Every answer the story had taken, in order.</summary>
    internal IReadOnlyList<SessionAnswer> Answers { get; }
}
