// Ported from inweb, foundation module: Chapter 3/Error Messages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// An internal error: a "can't happen" condition which upstream reports with
/// <c>internal_error</c> before halting. Here it is thrown, so that the tool's
/// entry point can report it and stop.
/// </summary>
public sealed class InternalErrorException(string message) : Exception(message)
{
    /// <summary>Throws an internal error. Declared to return a value so it can end an expression.</summary>
    public static T Raise<T>(string message) => throw Make(message);

    public static void Raise(string message) => throw Make(message);

    /// <summary>
    /// A debugging aid with no upstream equivalent: if the environment variable
    /// <c>QUIDDITY_STACK_ON_INTERNAL_ERROR</c> is set, the C# stack at the point of
    /// the error is written to standard error.
    /// </summary>
    private static InternalErrorException Make(string message)
    {
        if (Environment.GetEnvironmentVariable("QUIDDITY_STACK_ON_INTERNAL_ERROR") is not null)
            Console.Error.WriteLine("internal error: " + message + Environment.NewLine + Environment.StackTrace);
        return new InternalErrorException(message);
    }
}
