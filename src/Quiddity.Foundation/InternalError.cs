// Ported from inweb, foundation module: Chapter 3/Error Messages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// An internal error: a "can't happen" condition which upstream reports with
/// <c>internal_error</c> before halting. Here it is thrown, so that the tool's
/// entry point can report it and stop.
/// </summary>
/// <remarks>
/// Upstream's macro also passes <c>__FILE__</c> and <c>__LINE__</c>, the place in the
/// literate source where the check is made, and <c>inform7</c>'s problem message quotes
/// them. Here they are given as data: <paramref name="file"/> is the web file, as the
/// tangled C names it, and <paramref name="line"/> the line in it (empty and 0 where
/// there is no single upstream place, as for checks inside upstream's macros).
/// </remarks>
public sealed class InternalErrorException(string message, string file = "", int line = 0) : Exception(message)
{
    /// <summary>The upstream web file in which the error is detected, or empty.</summary>
    public string File { get; } = file;

    /// <summary>The line in <see cref="File"/>, or 0.</summary>
    public int Line { get; } = line;

    /// <summary>Throws an internal error. Declared to return a value so it can end an expression.</summary>
    public static T Raise<T>(string message, string file = "", int line = 0) => throw Make(message, file, line);

    public static void Raise(string message, string file = "", int line = 0) => throw Make(message, file, line);

    /// <summary>
    /// A debugging aid with no upstream equivalent: if the environment variable
    /// <c>QUIDDITY_STACK_ON_INTERNAL_ERROR</c> is set, the C# stack at the point of
    /// the error is written to standard error.
    /// </summary>
    private static InternalErrorException Make(string message, string file, int line)
    {
        if (Environment.GetEnvironmentVariable("QUIDDITY_STACK_ON_INTERNAL_ERROR") is not null)
            Console.Error.WriteLine("internal error: " + message + Environment.NewLine + Environment.StackTrace);
        return new InternalErrorException(message, file, line);
    }
}
