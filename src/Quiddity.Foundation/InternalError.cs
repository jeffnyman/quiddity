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
    public static T Raise<T>(string message) => throw new InternalErrorException(message);

    public static void Raise(string message) => throw new InternalErrorException(message);
}
