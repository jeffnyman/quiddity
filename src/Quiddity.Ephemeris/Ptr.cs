// Part of Quiddity: a C pointer into an array, for the ports of Glulxe and CheapGlk.
// Licensed under the Artistic License 2.0.

namespace Quiddity.Ephemeris;

/// <summary>
/// A C pointer to an element of an array: <c>char *</c> is <c>Ptr&lt;byte&gt;</c>, and
/// <c>glui32 *</c> is <c>Ptr&lt;uint&gt;</c>. The default value is C's <c>NULL</c>.
/// Arithmetic moves the offset; the array is shared, so writes through one pointer are
/// seen through every other pointer into the same array, as in C.
/// </summary>
public readonly struct Ptr<T> : IEquatable<Ptr<T>>
{
    public readonly T[]? Array;
    public readonly int Offset;

    public Ptr(T[]? array, int offset = 0)
    {
        Array = array;
        Offset = offset;
    }

    public static readonly Ptr<T> Null;

    public bool IsNull => Array is null;

    /// <summary>A new zeroed array of the given length, as <c>calloc</c> would give.</summary>
    public static Ptr<T> Alloc(int length) => new(new T[length]);

    public ref T this[int i] => ref Array![Offset + i];

    /// <summary>The element pointed to: C's <c>*p</c>.</summary>
    public ref T Value => ref Array![Offset];

    public static Ptr<T> operator +(Ptr<T> p, int n) => new(p.Array, p.Offset + n);
    public static Ptr<T> operator -(Ptr<T> p, int n) => new(p.Array, p.Offset - n);
    public static Ptr<T> operator ++(Ptr<T> p) => new(p.Array, p.Offset + 1);
    public static Ptr<T> operator --(Ptr<T> p) => new(p.Array, p.Offset - 1);

    /// <summary>The difference of two pointers into the same array, in elements.</summary>
    public static int operator -(Ptr<T> a, Ptr<T> b) => a.Offset - b.Offset;

    public static bool operator ==(Ptr<T> a, Ptr<T> b) => ReferenceEquals(a.Array, b.Array) && (a.Array is null || a.Offset == b.Offset);
    public static bool operator !=(Ptr<T> a, Ptr<T> b) => !(a == b);
    public static bool operator <(Ptr<T> a, Ptr<T> b) => a.Offset < b.Offset;
    public static bool operator >(Ptr<T> a, Ptr<T> b) => a.Offset > b.Offset;
    public static bool operator <=(Ptr<T> a, Ptr<T> b) => a.Offset <= b.Offset;
    public static bool operator >=(Ptr<T> a, Ptr<T> b) => a.Offset >= b.Offset;

    /// <summary>The elements from this pointer on, for <paramref name="length"/> elements.</summary>
    public Span<T> AsSpan(int length) => Array.AsSpan(Offset, length);

    public bool Equals(Ptr<T> other) => this == other;
    public override bool Equals(object? obj) => obj is Ptr<T> p && this == p;
    public override int GetHashCode() =>
        HashCode.Combine(Array is null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Array), Offset);
}
