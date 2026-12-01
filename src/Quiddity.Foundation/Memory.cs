// Ported from inweb, foundation module: Chapter 2/Memory.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// Base class for objects whose creation order is observable: upstream's
/// classes declared with <c>CLASS_DEFINITION</c>, which <c>LOOP_OVER</c> walks in
/// order of creation and whose allocation IDs can reach generated code.
/// </summary>
public abstract class Allocated
{
    /// <summary>The number of objects of this class created before this one (including destroyed ones).</summary>
    public int AllocationId { get; internal set; }

    internal Allocated? next;
    internal Allocated? prev;
}

/// <summary>
/// Creates objects and keeps, for each class, the list of its live objects in
/// creation order (upstream's <c>CREATE</c>, <c>DESTROY</c>, <c>LOOP_OVER</c> and
/// friends). Memory itself is left to the .NET garbage collector.
/// </summary>
/// <remarks>
/// Objects are registered under their exact runtime type, as upstream's classes are
/// distinct C structures: a class and a subclass of it have separate lists.
/// </remarks>
public sealed class Memory
{
    private sealed class ClassStatus
    {
        public Allocated? First;
        public Allocated? Last;
        public int ObjectsAllocated;
        public int ObjectsCount;
    }

    private readonly Dictionary<Type, ClassStatus> classes = [];

    private ClassStatus StatusOf(Type t)
    {
        if (!classes.TryGetValue(t, out var status)) classes[t] = status = new ClassStatus();
        return status;
    }

    /// <summary>Creates a new object, last in its class's order (upstream's <c>CREATE</c>).</summary>
    public T Create<T>() where T : Allocated, new() => Register(new T());

    /// <summary>Registers an object constructed by the caller, last in its class's order.</summary>
    public T Register<T>(T obj) where T : Allocated
    {
        var status = StatusOf(obj.GetType());
        obj.AllocationId = status.ObjectsAllocated++;
        obj.next = null;
        obj.prev = status.Last;
        if (status.Last is not null) status.Last.next = obj;
        else status.First = obj;
        status.Last = obj;
        status.ObjectsCount++;
        return obj;
    }

    /// <summary>Creates a new object placed immediately before <paramref name="existing"/> in creation order.</summary>
    public T CreateBefore<T>(T existing) where T : Allocated, new()
    {
        var obj = Create<T>();
        Unlink(obj);
        var status = StatusOf(obj.GetType());
        obj.prev = existing.prev;
        if (existing.prev is not null) existing.prev.next = obj;
        else status.First = obj;
        obj.next = existing;
        existing.prev = obj;
        status.ObjectsCount++;
        return obj;
    }

    /// <summary>Removes an object from its class's order (upstream's <c>DESTROY</c>).</summary>
    public void Destroy(Allocated obj) => Unlink(obj);

    private void Unlink(Allocated obj)
    {
        var status = StatusOf(obj.GetType());
        if (obj.prev is null) status.First = obj.next;
        else obj.prev.next = obj.next;
        if (obj.next is null) status.Last = obj.prev;
        else obj.next.prev = obj.prev;
        status.ObjectsCount--;
    }

    /// <summary>The live objects of a class, in creation order (upstream's <c>LOOP_OVER</c>).</summary>
    public IEnumerable<T> LoopOver<T>() where T : Allocated
    {
        for (var x = First<T>(); x is not null; x = Next(x)) yield return x;
    }

    /// <summary>The live objects of a class, latest first (upstream's <c>LOOP_BACKWARDS_OVER</c>).</summary>
    public IEnumerable<T> LoopBackwardsOver<T>() where T : Allocated
    {
        for (var x = Last<T>(); x is not null; x = Prev(x)) yield return x;
    }

    public T? First<T>() where T : Allocated => (T?)StatusOf(typeof(T)).First;

    public T? Last<T>() where T : Allocated => (T?)StatusOf(typeof(T)).Last;

    public static T? Next<T>(T obj) where T : Allocated => (T?)obj.next;

    public static T? Prev<T>(T obj) where T : Allocated => (T?)obj.prev;

    /// <summary>The number of live objects of a class (upstream's <c>NUMBER_CREATED</c>).</summary>
    public int NumberCreated<T>() where T : Allocated => StatusOf(typeof(T)).ObjectsCount;
}
