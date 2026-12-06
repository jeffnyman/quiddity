// Ported from Inform 6.45: header.h (its function-like macros) and the C runtime state.
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Diagnostics.CodeAnalysis;

namespace Quiddity.Inform6;

/// <summary>
/// The Inform 6 compiler. Upstream is a C program whose state is in globals spread over
/// its source files; here it is one class, split into one part per upstream file
/// (<c>Arrays.cs</c> for <c>arrays.c</c>, and so on), with the globals as instance fields,
/// so that compilations are independent of each other. See porting-conventions.md.
/// </summary>
public sealed partial class Inform6Compiler
{
    /// <summary>Standard output and standard error, written as bytes.</summary>
    public CFile Stdout { get; }

    public CFile Stderr { get; }

    /// <summary>The directory relative file names are taken from (the C program's current directory).</summary>
    public string WorkingDirectory { get; set; } = Directory.GetCurrentDirectory();

    /// <summary>
    /// Quiddity's own: the token which cancels the run, checked before each top-level
    /// directive. A cancelled run throws <see cref="OperationCanceledException"/>.
    /// </summary>
    public CancellationToken Cancellation { get; set; }

    /// <summary>
    /// The time, in seconds since 1970, that C's <c>time(0)</c> returns: it sets the story's
    /// serial number. Fixed by tests to match the reference.
    /// </summary>
    public Func<long> Time { get; set; } = () => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    /// <summary>
    /// The offset from UTC applied by C's <c>localtime</c>, in seconds. The reference build
    /// runs in UTC.
    /// </summary>
    public Func<long, long> LocalOffset { get; set; } = t => (long)TimeZoneInfo.Local.GetUtcOffset(DateTimeOffset.FromUnixTimeSeconds(t)).TotalSeconds;

    public Inform6Compiler(Stream stdout, Stream stderr)
    {
        Stdout = new CFile(stdout, owned: false);
        Stderr = new CFile(stderr, owned: false);
    }

    /// <summary>C's <c>printf</c>, to standard output.</summary>
    internal int Printf(CStr format, params object?[] args) => Stdout.Printf(format, args);

    /// <summary>C's <c>fopen</c>, relative to <see cref="WorkingDirectory"/>.</summary>
    internal CFile? Fopen(CStr path, CStr mode)
    {
        var file = CFile.Open(WorkingDirectory, path, mode);
        if (file is not null) opened.Add(file);
        return file;
    }

    /// <summary>
    /// Every file the run has opened: a C program's are closed when it exits, so a run which
    /// ends early (by <c>exit</c>, or by being cancelled) closes those still open.
    /// </summary>
    private readonly List<CFile> opened = [];

    private void CloseOpenedFiles()
    {
        foreach (var file in opened) file.Close();
        opened.Clear();
    }

    /// <summary>
    /// A new array of <paramref name="n"/> elements, as C's <c>calloc</c> would give: for a
    /// class type (see porting-conventions.md), each element is a new object.
    /// </summary>
    internal static T[] NewArray<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(int n)
    {
        var a = new T[n];
        if (!typeof(T).IsValueType && typeof(T) != typeof(object) && typeof(T) != typeof(string) && !typeof(T).IsArray)
            for (var i = 0; i < n; i++) a[i] = Activator.CreateInstance<T>();
        return a;
    }

    /// <summary>A C two-dimensional array <c>T x[n][m]</c>.</summary>
    internal static T[][] NewArray2<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(int n, int m)
    {
        var a = new T[n][];
        for (var i = 0; i < n; i++) a[i] = NewArray<T>(m);
        return a;
    }

    // ---- The function-like macros of header.h

    /// <summary>C: <c>ReadInt32(ptr)</c>.</summary>
    internal static uint ReadInt32(CStr p) => ((uint)p[0] << 24) | ((uint)p[1] << 16) | ((uint)p[2] << 8) | p[3];

    internal static uint ReadInt32(byte[] a, int i) => ReadInt32(new CStr(a, i));

    /// <summary>C: <c>ReadInt16(ptr)</c>.</summary>
    internal static uint ReadInt16(CStr p) => ((uint)p[0] << 8) | p[1];

    internal static uint ReadInt16(byte[] a, int i) => ReadInt16(new CStr(a, i));

    /// <summary>C: <c>WriteInt32(ptr, val)</c>.</summary>
    internal static void WriteInt32(CStr p, int val)
    {
        p[0] = (byte)(val >> 24);
        p[1] = (byte)(val >> 16);
        p[2] = (byte)(val >> 8);
        p[3] = (byte)val;
    }

    internal static void WriteInt32(byte[] a, int i, int val) => WriteInt32(new CStr(a, i), val);

    /// <summary>C: <c>WriteInt16(ptr, val)</c>.</summary>
    internal static void WriteInt16(CStr p, int val)
    {
        p[0] = (byte)(val >> 8);
        p[1] = (byte)val;
    }

    internal static void WriteInt16(byte[] a, int i, int val) => WriteInt16(new CStr(a, i), val);

    /// <summary>C: <c>INITAOTV(aop, typ, val)</c>.</summary>
    internal static void INITAOTV(ref AssemblyOperand aop, int typ, int val)
    {
        aop.Type = typ;
        aop.Value = val;
        aop.Marker = 0;
        aop.Symindex = -1;
    }

    /// <summary>C: <c>INITAOT(aop, typ)</c>.</summary>
    internal static void INITAOT(ref AssemblyOperand aop, int typ) => INITAOTV(ref aop, typ, 0);

    /// <summary>C: <c>INITAO(aop)</c>.</summary>
    internal static void INITAO(ref AssemblyOperand aop) => INITAOTV(ref aop, 0, 0);

    /// <summary>C: <c>describe_current_token()</c>.</summary>
    internal void DescribeCurrentToken() => DescribeTokenTriple(TokenText, TokenValue, TokenType);

    /// <summary>C: <c>describe_token(t)</c>, for a token.</summary>
    internal void DescribeToken(in TokenData t) => DescribeTokenTriple(t.Text, t.Value, t.Type);

    /// <summary>C: <c>describe_token(t)</c>, for a lexeme.</summary>
    internal void DescribeToken(in LexemeData t) => DescribeTokenTriple(t.Text, t.Value, t.Type);

    internal int GOBJFIELD_CHAIN() => 1 + NUM_ATTR_BYTES / 4;
    internal int GOBJFIELD_NAME() => 2 + NUM_ATTR_BYTES / 4;
    internal int GOBJFIELD_PROPTAB() => 3 + NUM_ATTR_BYTES / 4;
    internal int GOBJFIELD_PARENT() => 4 + NUM_ATTR_BYTES / 4;
    internal int GOBJFIELD_SIBLING() => 5 + NUM_ATTR_BYTES / 4;
    internal int GOBJFIELD_CHILD() => 6 + NUM_ATTR_BYTES / 4;

    internal int VENEER_CONSTRAINT_ON_CLASSES => GlulxMode != 0 ? VENEER_CONSTRAINT_ON_CLASSES_G : VENEER_CONSTRAINT_ON_CLASSES_Z;

    internal int VENEER_CONSTRAINT_ON_IP_TABLE_SIZE => GlulxMode != 0 ? VENEER_CONSTRAINT_ON_IP_TABLE_SIZE_G : VENEER_CONSTRAINT_ON_IP_TABLE_SIZE_Z;
}
