// Ported from Inform 7, values module: Chapter 4/Invocation Lists.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

/// <summary>Upstream's <c>invocation_sort_block</c>.</summary>
public sealed class InvocationSortBlock
{
    public ParseNode? InvData;
    public int UnsortedPosition;
}

public sealed partial class ValuesModule
{
    public const int MaxInvocationsPerPhrase = 4096; // MAX_INVOCATIONS_PER_PHRASE

    public InvocationSortBlock[]? PigeonHoles; // pigeon_holes
    public int NumberOfPigeonHoles; // number_of_pigeon_holes
}

public static partial class InvocationLists
{
    public static ParseNode? New(CompilerModule cm, Wording W)
    {
        var L = Node.New(cm.Syntax, (uint)CoreModule.InvocationListNt);
        if (Wordings.Nonempty(W)) Node.SetText(L, W);
        CompilationUnits.AssignToSameUnit(cm, L, cm.Syntax.CurrentSentence);
        return L;
    }

    public static ParseNode? NewSingleton(CompilerModule cm, Wording W, ParseNode? inv)
    {
        var L = New(cm, W);
        L!.Down = inv;
        return L;
    }

    public static ParseNode? MakeIntoListNode(CompilerModule cm, ParseNode? p)
    {
        Node.SetType(p!, (uint)CoreModule.InvocationListNt);
        return p;
    }

    public static ParseNode? AddAlternative(CompilerModule cm, ParseNode? firstInv, ParseNode? inv)
    {
        if (firstInv is null) return inv;
        var p = firstInv;
        while (p.NextAlternative is not null) p = p.NextAlternative;
        p.NextAlternative = inv;
        return firstInv;
    }

    public static ParseNode? FirstReading(CompilerModule cm, ParseNode? firstInv) => firstInv;

    public static int Length(CompilerModule cm, ParseNode? firstInv)
    {
        var L = 0;
        for (var inv = firstInv; inv is not null; inv = inv.NextAlternative) L++;
        return L;
    }

    public static void Log(CompilerModule cm, ParseNode? firstInv)
    {
        var f = cm.Foundation;
        f.Log("Invocation list (%d):\n", Length(cm, firstInv));
        var n = 0;
        for (var inv = firstInv; inv is not null; inv = inv.NextAlternative)
            f.Log("P%d: $e\n", n++, inv);
    }

    public static void LogInDetail(CompilerModule cm, ParseNode? firstInv)
    {
        var f = cm.Foundation;
        int n = 1, L = Length(cm, firstInv);
        for (var inv = firstInv; inv is not null; inv = inv.NextAlternative)
        {
            f.Log("P%d/%d: $e\n", n++, L, inv);
            for (var j = 0; j < Invocations.GetNoTokens(cm, inv); j++)
            {
                var tok = Invocations.GetTokenAsParsed(cm, inv, j);
                f.Log("  %d: $P\n", j, tok);
                if (Node.Is(tok!.Down, (uint)CoreModule.InvocationListNt))
                {
                    Streams.Indent(f.DebugLog);
                    LogInDetail(cm, tok.Down!.Down);
                    Streams.Outdent(f.DebugLog);
                }
            }
        }
    }

    /// <summary>
    /// Sorts the list into increasing sequence count of the phrases invoked, which is
    /// to say, into order of preference; this is a stable sort, ties being broken by
    /// the original order.
    /// </summary>
    public static ParseNode? Sort(CompilerModule cm, ParseNode? firstInv)
    {
        var L = Length(cm, firstInv);
        if (L > 0)
        {
            // Make sure there are enough pigeonholes
            var v = cm.Values;
            if (L > v.NumberOfPigeonHoles)
            {
                v.NumberOfPigeonHoles = 2 * L;
                if (v.NumberOfPigeonHoles < 1000) v.NumberOfPigeonHoles = 1000;
                v.PigeonHoles = CArrays.New<InvocationSortBlock>(v.NumberOfPigeonHoles);
            }
            var holes = v.PigeonHoles!;
            // Copy the list into the pigeonholes
            var i = 0;
            for (var ent = firstInv; i < L && ent is not null; i++, ent = ent.NextAlternative)
            {
                holes[i].InvData = ent;
                holes[i].UnsortedPosition = i;
            }

            var block = new InvocationSortBlock[L];
            for (var k = 0; k < L; k++)
                block[k] = new InvocationSortBlock { InvData = holes[k].InvData, UnsortedPosition = holes[k].UnsortedPosition };
            QSort.Sort(block, (a, b) => SortCmp(cm, a, b));
            for (var k = 0; k < L; k++)
            {
                holes[k].InvData = block[k].InvData;
                holes[k].UnsortedPosition = block[k].UnsortedPosition;
            }

            // Copy the pigeonholes back into the list
            ParseNode? tail = null;
            firstInv = null;
            for (var k = 0; k < L; k++)
            {
                var iN = holes[k].InvData!;
                iN.NextAlternative = null;
                if (tail is not null) tail.NextAlternative = iN;
                else firstInv = iN;
                tail = iN;
            }
        }
        return firstInv;
    }

    public static int SortCmp(CompilerModule cm, object? i1, object? i2)
    {
        var isb1 = (InvocationSortBlock)i1!;
        var isb2 = (InvocationSortBlock)i2!;
        // Sort by sequence count
        var delta =
            ToPhraseFamily.SequenceCount(cm, (IdBody?)Annotations.ReadObject(isb1.InvData, CoreModule.PhraseInvokedAnnot)) -
            ToPhraseFamily.SequenceCount(cm, (IdBody?)Annotations.ReadObject(isb2.InvData, CoreModule.PhraseInvokedAnnot));
        if (delta != 0) return delta;
        // Sort by unsorted position, so that the sort is stable
        return isb1.UnsortedPosition - isb2.UnsortedPosition;
    }
}
