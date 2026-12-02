// Ported from inweb, foundation module: Chapter 2/Methods.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// A set of methods attached to an object: functions registered under method IDs
/// (upstream's <c>method_set</c>). Each ID has its own delegate type.
/// </summary>
public sealed class MethodSet
{
    private readonly List<(int Id, Delegate Function)> methods = [];

    /// <summary>Adds a method, after any already registered (upstream's <c>METHOD_ADD</c>).</summary>
    public void Add(int id, Delegate function) => methods.Add((id, function));

    public bool Provided(int id) => methods.Any(m => m.Id == id);

    /// <summary>
    /// Calls the methods with this ID in turn until one returns a nonzero value, which
    /// is the result; 0 if none does (upstream's <c>INT_METHOD_CALL</c>).
    /// </summary>
    public int IntCall<TDelegate>(int id, Func<TDelegate, int> call) where TDelegate : Delegate
    {
        foreach (var (mid, function) in methods)
            if (mid == id)
            {
                var rv = call((TDelegate)function);
                if (rv != 0) return rv;
            }
        return 0;
    }

    /// <summary>Calls every method with this ID (upstream's <c>VOID_METHOD_CALL</c>).</summary>
    public void VoidCall<TDelegate>(int id, Action<TDelegate> call) where TDelegate : Delegate
    {
        foreach (var (mid, function) in methods)
            if (mid == id) call((TDelegate)function);
    }
}
