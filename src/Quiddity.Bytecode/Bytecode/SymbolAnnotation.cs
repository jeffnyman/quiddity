// Ported from Inform 7, inter/bytecode-module: Chapter 2/Annotations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// A kind of annotation which symbols can carry (upstream's <c>inter_annotation_form</c>).
/// Forms are created through the foundation registry because upstream loops over them
/// in creation order.
/// </summary>
public sealed class InterAnnotationForm : Allocated
{
    public uint AnnotationId { get; internal set; }

    /// <summary>One of the <c>*Iatype</c> values in <see cref="SymbolAnnotation"/>.</summary>
    public int Iatype { get; internal set; }

    public TextStream AnnotationKeyword { get; internal set; } = null!;
}

/// <summary>An annotation: a form and a value (upstream's <c>inter_annotation</c>, held by value).</summary>
public struct InterAnnotation
{
    public InterAnnotationForm? Annot;
    public uint AnnotValue;
}

/// <summary>
/// The annotations on one symbol (upstream's <c>inter_annotation_set</c>): the
/// boolean ones as a bitmap, the others in a list in the order first set.
/// </summary>
public sealed class InterAnnotationSet
{
    public int BooleanAnnotations { get; internal set; }
    public List<InterAnnotation>? OtherAnnotations { get; internal set; }
}

/// <summary>Annotations on symbols (upstream's <c>SymbolAnnotation::</c>).</summary>
public static class SymbolAnnotation
{
    public const int BooleanIatype = 1;
    public const int IntegerIatype = 2;
    public const int TextualIatype = 3;

    /// <summary>Upstream's <c>MAX_IAFS</c>.</summary>
    public const int MaxIafs = 64;

    public const uint InvalidIann = 0;
    public const uint AssimilatedIann = 1;
    public const uint FakeActionIann = 2;
    public const uint ObjectIann = 3;
    public const uint PrivateIann = 4;
    public const uint KeepingIann = 5;
    public const uint CArrayAddressIann = 6;
    public const uint I6GlobalOffsetIann = 7;
    public const uint ObjectKindCounterIann = 8;
    public const uint AppendIann = 9;
    public const uint InnerPropertyNameIann = 10;
    public const uint TranslationIann = 11;
    public const uint ReplacingIann = 12;
    public const uint NamespaceIann = 13;

    public static bool Declare(BytecodeModule m, uint ID, TextStream? keyword, int iatype)
    {
        if (!m.IafsRegisteredInitialised)
        {
            for (var i = 0; i < MaxIafs; i++) m.IafsRegistered[i] = null;
            m.IafsRegisteredInitialised = true;
        }
        if (ID >= MaxIafs) InternalErrorException.Raise("ID out of range", "inter/bytecode-module/Chapter 2/Annotations.w", 45);
        if (m.IafsRegistered[ID] is { } existing)
            return Str.Eq(keyword, existing.AnnotationKeyword);
        var form = m.Foundation.Memory.Create<InterAnnotationForm>();
        form.AnnotationId = ID;
        form.AnnotationKeyword = Str.Duplicate(keyword);
        form.Iatype = iatype;
        m.IafsRegistered[ID] = form;
        if (ID == InvalidIann) m.InvalidIaf = form;
        return true;
    }

    public static void DeclareCanonicalAnnotations(BytecodeModule m)
    {
        Declare(m, InvalidIann, Str.Literal("__invalid"), IntegerIatype);

        Declare(m, AssimilatedIann, Str.Literal("__assimilated"), BooleanIatype);
        Declare(m, FakeActionIann, Str.Literal("__fake_action"), BooleanIatype);
        Declare(m, ObjectIann, Str.Literal("__object"), BooleanIatype);
        Declare(m, PrivateIann, Str.Literal("__private"), BooleanIatype);
        Declare(m, KeepingIann, Str.Literal("__keeping"), BooleanIatype);

        Declare(m, AppendIann, Str.Literal("__append"), TextualIatype);
        Declare(m, InnerPropertyNameIann, Str.Literal("__inner_property_name"), TextualIatype);
        Declare(m, TranslationIann, Str.Literal("__translation"), TextualIatype);
        Declare(m, ReplacingIann, Str.Literal("__replacing"), TextualIatype);
        Declare(m, NamespaceIann, Str.Literal("__my"), TextualIatype);

        Declare(m, CArrayAddressIann, Str.Literal("__array_address"), IntegerIatype);
        Declare(m, I6GlobalOffsetIann, Str.Literal("__global_offset"), IntegerIatype);
        Declare(m, ObjectKindCounterIann, Str.Literal("__object_kind_counter"), IntegerIatype);
    }

    public static void ShowAnnotations(BytecodeModule m, TextStream? OUT)
    {
        var f = m.Foundation;
        f.WriteTo(OUT, "  Code     Annotation              Type of value\n");
        for (var ID = 0; ID < MaxIafs; ID++)
        {
            var IC = m.IafsRegistered[ID];
            if (IC is not null && ID != InvalidIann)
            {
                f.WriteTo(OUT, "  %4x     %S", ID, IC.AnnotationKeyword);
                for (var j = Str.Len(IC.AnnotationKeyword); j < 24; j++) Streams.PutC(' ', OUT);
                f.WriteTo(OUT, IC.Iatype switch
                {
                    BooleanIatype => "none (boolean)\n",
                    IntegerIatype => "integer\n",
                    TextualIatype => "text\n",
                    _ => "unknown type\n",
                });
            }
        }
    }

    // ------------------------------------------------------------------------
    // Setting and reading annotations of symbols

    public static void SetB(InterSymbol S, uint annotId, uint n)
    {
        if (n != 0 && n != 1) InternalErrorException.Raise("non-boolean annotation value", "inter/bytecode-module/Chapter 2/Annotations.w", 127);
        Set(BooleanIatype, S, FromPair(S.OwningTable.Module, annotId, n));
    }

    public static void SetI(InterSymbol S, uint annotId, uint n) =>
        Set(IntegerIatype, S, FromPair(S.OwningTable.Module, annotId, n));

    public static void SetT(InterTree I, InterPackage? owner, InterSymbol S, uint annotId, TextStream? text)
    {
        var n = InterWarehouse.CreateText(InterTree.Warehouse(I), owner);
        Str.Copy(InterWarehouse.GetText(InterTree.Warehouse(I), n), text);
        Set(TextualIatype, S, FromPair(S.OwningTable.Module, annotId, n));
    }

    public static void Set(int iatype, InterSymbol? S, InterAnnotation IA)
    {
        if (S is null) InternalErrorException.Raise("annotated null symbol", "inter/bytecode-module/Chapter 2/Annotations.w", 146);
        if (iatype == -1) iatype = IA.Annot!.Iatype;
        WriteToSet(S!.OwningTable.Module, iatype, S.Annotations, IA);
    }

    public static bool GetB(InterSymbol S, uint ID)
    {
        var val = ReadFromSet(S.OwningTable.Module, BooleanIatype, S.Annotations, ID, out var found);
        return found && val != 0;
    }

    public static int GetI(InterSymbol S, uint ID)
    {
        var val = ReadFromSet(S.OwningTable.Module, IntegerIatype, S.Annotations, ID, out var found);
        return found ? unchecked((int)val) : -1;
    }

    public static TextStream? GetT(InterSymbol S, InterTree? I, uint ID)
    {
        var val = ReadFromSet(S.OwningTable.Module, TextualIatype, S.Annotations, ID, out var found);
        if (found) return InterWarehouse.GetText(InterTree.Warehouse(I!), val);
        return null;
    }

    // ------------------------------------------------------------------------
    // Annotations as values

    public static InterAnnotation ValueAnnotation(InterAnnotationForm? IAF, uint V) => new() { Annot = IAF, AnnotValue = V };

    public static InterAnnotation InvalidAnnotation(BytecodeModule m) => new() { Annot = m.InvalidIaf, AnnotValue = 0 };

    public static bool IsInvalid(InterAnnotation IA) => IA.Annot is null || IA.Annot.AnnotationId == InvalidIann;

    public static InterAnnotation FromPair(BytecodeModule m, uint c1, uint c2)
    {
        if (m.IafsRegisteredInitialised && c1 < MaxIafs && m.IafsRegistered[c1] is { } form)
            return new InterAnnotation { Annot = form, AnnotValue = c2 };
        return InvalidAnnotation(m);
    }

    public static void ToPair(InterAnnotation IA, out uint c1, out uint c2)
    {
        c1 = IA.Annot!.AnnotationId;
        c2 = IA.AnnotValue;
    }

    // ------------------------------------------------------------------------
    // Sets of annotations

    public static InterAnnotationSet NewAnnotationSet() => new() { BooleanAnnotations = 0, OtherAnnotations = null };

    public static bool Nonempty(InterAnnotationSet? set) =>
        set is not null && (set.BooleanAnnotations != 0 || (set.OtherAnnotations?.Count ?? 0) > 0);

    public static void WriteToSet(BytecodeModule m, int iatype, InterAnnotationSet set, InterAnnotation A)
    {
        if (A.Annot!.AnnotationId == InvalidIann) InternalErrorException.Raise("added invalid annotation", "inter/bytecode-module/Chapter 2/Annotations.w", 260);
        if (iatype != A.Annot.Iatype)
        {
            m.Foundation.WriteTo(m.Foundation.StdErr, "Annotation %S (%d) should have type %d but used %d\n",
                A.Annot.AnnotationKeyword, A.Annot.AnnotationId, A.Annot.Iatype, iatype);
            InternalErrorException.Raise("added annotation with wrong type", "inter/bytecode-module/Chapter 2/Annotations.w", 264);
        }
        if (iatype == BooleanIatype)
        {
            if (A.AnnotValue != 0) set.BooleanAnnotations |= 1 << (int)A.Annot.AnnotationId;
            else set.BooleanAnnotations &= ~(1 << (int)A.Annot.AnnotationId);
        }
        else
        {
            if (set.OtherAnnotations is not null)
            {
                for (var i = 0; i < set.OtherAnnotations.Count; i++)
                    if (set.OtherAnnotations[i].Annot == A.Annot)
                    {
                        set.OtherAnnotations[i] = new InterAnnotation { Annot = A.Annot, AnnotValue = A.AnnotValue };
                        return;
                    }
            }
            else set.OtherAnnotations = [];
            set.OtherAnnotations.Add(new InterAnnotation { Annot = A.Annot, AnnotValue = A.AnnotValue });
        }
    }

    public static uint ReadFromSet(BytecodeModule m, int iatype, InterAnnotationSet? set, uint ID, out bool found)
    {
        if (!m.IafsRegisteredInitialised || ID >= MaxIafs)
        {
            found = false;
            return 0;
        }
        var form = m.IafsRegistered[ID]!;
        if (iatype != form.Iatype)
        {
            m.Foundation.WriteTo(m.Foundation.StdErr, "Annotation %S (%d) should have type %d but sought %d\n",
                form.AnnotationKeyword, form.AnnotationId, form.Iatype, iatype);
            InternalErrorException.Raise("sought IAF of wrong type", "inter/bytecode-module/Chapter 2/Annotations.w", 302);
        }
        if (set is not null)
        {
            if (iatype == BooleanIatype)
            {
                found = true;
                return (set.BooleanAnnotations & (1 << (int)ID)) != 0 ? 1u : 0u;
            }
            if (set.OtherAnnotations is not null)
                foreach (var A in set.OtherAnnotations)
                    if (A.Annot!.AnnotationId == ID)
                    {
                        found = true;
                        return A.AnnotValue;
                    }
        }
        found = false;
        return 0;
    }

    public static void CopySetToSymbol(InterAnnotationSet? set, InterSymbol S)
    {
        if (set is not null)
        {
            S.Annotations.BooleanAnnotations |= set.BooleanAnnotations;
            if (set.OtherAnnotations is not null)
                foreach (var A in set.OtherAnnotations.ToArray())
                    Set(A.Annot!.Iatype, S, A);
        }
    }

    // ------------------------------------------------------------------------
    // Annotations in textual Inter

    public static void WriteAnnotations(TextStream? OUT, InterTreeNode F, InterSymbol? S)
    {
        if (S is not null) WriteSet(OUT, S.Annotations, F);
    }

    public static void WriteSet(TextStream? OUT, InterAnnotationSet? set, InterTreeNode F)
    {
        if (set is not null)
        {
            var m = F.Tree.Module;
            for (int b = 1, c = 0; c < 30; b *= 2, c++)
                if ((set.BooleanAnnotations & b) != 0)
                    WriteAnnotation(OUT, F, FromPair(m, (uint)c, 1));
            if (set.OtherAnnotations is not null)
                foreach (var A in set.OtherAnnotations)
                    WriteAnnotation(OUT, F, A);
        }
    }

    public static void WriteAnnotation(TextStream? OUT, InterTreeNode F, InterAnnotation IA)
    {
        var f = F.Tree.Module.Foundation;
        f.WriteTo(OUT, " %S", IA.Annot!.AnnotationKeyword);
        switch (IA.Annot.Iatype)
        {
            case TextualIatype:
                Writers.WriteLiteral(OUT, "=");
                TextualInter.WriteText(OUT, Inode.IdToText(F, IA.AnnotValue));
                break;
            case IntegerIatype:
                f.WriteTo(OUT, "=%d", IA.AnnotValue);
                break;
            case BooleanIatype:
                break;
        }
    }

    public static InterAnnotation ReadAnnotation(InterTree I, TextStream text, InterErrorLocation? eloc, out InterErrorMessage? E)
    {
        var m = I.Module;
        uint val = 1;
        var iatype = BooleanIatype;
        E = null;
        for (var i = 0; i < Str.Len(text); i++)
        {
            if (Str.GetAt(text, i) == '=')
            {
                if (Str.GetAt(text, i + 1) == '"')
                {
                    var parsedText = Str.New();
                    var EP = TextualInter.ParseLiteralText(parsedText, text, i + 2, Str.Len(text) - 2, null);
                    var warehouse = InterTree.Warehouse(I);
                    val = InterWarehouse.CreateText(warehouse, InterTree.RootPackageOf(I));
                    Str.Copy(InterWarehouse.GetText(warehouse, val), parsedText);
                    if (EP is not null) E = EP;
                    iatype = TextualIatype;
                }
                else
                {
                    val = unchecked((uint)Str.Atoi(text, i + 1));
                    iatype = IntegerIatype;
                }
                Str.Truncate(text, i);
            }
        }

        foreach (var IAF in m.Foundation.Memory.LoopOver<InterAnnotationForm>())
            if (Str.Eq(text, IAF.AnnotationKeyword))
            {
                if (IAF.Iatype != iatype)
                    E = InterErrors.Quoted(Str.Literal("wrong sort of value for annotation"), IAF.AnnotationKeyword, eloc);
                return new InterAnnotation { Annot = IAF, AnnotValue = val };
            }
        E = InterErrors.Quoted(Str.Literal("unrecognised annotation"), text, eloc);
        return InvalidAnnotation(m);
    }
}
