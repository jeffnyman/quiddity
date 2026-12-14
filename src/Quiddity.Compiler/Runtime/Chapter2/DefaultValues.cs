// Ported from Inform 7, runtime module: Chapter 2/Default Values.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>
/// The default values of kinds: what a variable or property of a given kind holds
/// before anything else is put there (upstream's <c>DefaultValues::</c>).
/// </summary>
public static partial class DefaultValues
{
    private const string SectionFile = "inform7/runtime-module/Chapter 2/Default Values.w";
    private const int NotApplicable = 2; // NOT_APPLICABLE

    public static int ArrayEntry(CompilerModule cm, Kind? K, Wording W, string? storageName)
    {
        var VH = Holsters.New(Holsters.InterDataVhmode);
        var rv = ToHolster(cm, VH, K, W, storageName, 0);
        var val = Holsters.UnholsterToPair(VH);
        EmitArrays.GenericEntry(cm, val);
        return rv;
    }

    public static int Val(CompilerModule cm, Kind? K, Wording W, string? storageName)
    {
        var VH = Holsters.New(Holsters.InterDataVhmode);
        var rv = ToHolster(cm, VH, K, W, storageName, 0);
        Holsters.UnholsterToCodeVal(Emit.Tree(cm), VH);
        return rv;
    }

    public static int ValAllowingNothing(CompilerModule cm, Kind? K, Wording W, string? storageName)
    {
        var VH = Holsters.New(Holsters.InterDataVhmode);
        var rv = ToHolster(cm, VH, K, W, storageName, 1);
        Holsters.UnholsterToCodeVal(Emit.Tree(cm), VH);
        return rv;
    }

    public static int ToHolster(CompilerModule cm, ValueHolster? VH, Kind? K, Wording W, string? storageName,
        int allowNothingObjectAsDefault)
    {
        var pm = cm.Problems;
        if (Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KValue))
        {
            Quiddity.Problems.Problems.QuoteWordingAsSource(pm, 1, W);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("BelievedImpossible", SectionFile, 85));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "I am unable to start %1 off with any value, because the instructions do not tell " +
                "me what kind of value it should be (a number, a time, some text perhaps?).");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return NotApplicable;
        }
        if (!KindsBehaviour.Definite(cm.Kinds, K))
        {
            if (Wordings.Nonempty(W))
            {
                Quiddity.Problems.Problems.QuoteWordingAsSource(pm, 1, W);
                CoreProblems.QuoteKind(cm, 2, K);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("BelievedImpossible", SectionFile, 93));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "I am unable to create %1 with the kind of value '%2', because this is a kind " +
                    "of value which is not allowed as something to be stored in properties, " +
                    "variables and the like.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            else
            {
                CoreProblems.QuoteKind(cm, 1, K);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("BelievedImpossible", SectionFile, 104));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "I am unable to create a value of the kind '%1' because this is a kind of value " +
                    "which is not allowed as something to be stored in properties, variables and the " +
                    "like.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            return NotApplicable;
        }
        var defVal = ToValuePair(cm, K);
        if (!InterValuePairs.IsUndef(defVal))
        {
            if (Holsters.ValuePairAllowed(VH))
            {
                Holsters.HolsterPair(VH, defVal);
                return 1;
            }
            InternalErrorException.Raise("thwarted on gdv inter", "inform7/runtime-module/Chapter 2/Default Values.w", 48);
        }
        if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
        {
            if (allowNothingObjectAsDefault != 0)
            {
                Holsters.HolsterPair(VH, ToValuePair(cm, cm.Kinds.KObject));
                return 1;
            }
            else if (Wordings.Nonempty(W))
            {
                Quiddity.Problems.Problems.QuoteWordingAsSource(pm, 1, W);
                CoreProblems.QuoteKind(cm, 2, K);
                Quiddity.Problems.Problems.QuoteText(pm, 3, storageName);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_EmptyKind2", SectionFile, 63));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "I am unable to put any value into the %3 %1, which needs to be %2, because the " +
                    "world does not contain %2.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            else
            {
                CoreProblems.QuoteKind(cm, 2, K);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_EmptyKind", SectionFile, 70));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "I am unable to find %2 to use here, because the world does not contain %2.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            return NotApplicable;
        }
        return 0;
    }

    public static InterPair ToValuePair(CompilerModule cm, Kind? K)
    {
        if (K is null) return InterValuePairs.Undef();
        var km = cm.Kinds;
        var con = Quiddity.Kinds.Kinds.GetConstruct(K);

        if (con == km.ConRelation)
            return Emit.ToValuePair(cm, RelationLiterals.Default(cm, K));
        if (con == km.ConListOf)
        {
            var rks = RTKindIDs.GetRks(cm, K)!;
            var dv = RTKindIDs.DefaultValueFromRks(cm, rks);
            if (rks.DefaultCreated == 0)
            {
                rks.DefaultCreated = 1;
                ListLiterals.DefaultLargeBlock(cm, dv, K);
            }
            return Emit.ToValuePair(cm, ListLiterals.SmallBlock(cm, dv));
        }
        if (con == km.ConPhrase)
        {
            var rks = RTKindIDs.GetRks(cm, K)!;
            var dv = RTKindIDs.DefaultValueFromRks(cm, rks);
            if (rks.DefaultCreated == 0)
            {
                rks.DefaultCreated = 1;
                Closures.CompileDefaultClosure(cm, dv, K);
            }
            return Emit.ToValuePair(cm, dv);
        }

        if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KStoredAction))
            return Emit.ToValuePair(cm, StoredActionLiterals.Default(cm));
        if (Quiddity.Kinds.Kinds.Eq(K, km.KVersionNumber))
            return Emit.ToValuePair(cm, VersionNumberLiterals.Default(cm));
        if (Quiddity.Kinds.Kinds.Eq(K, km.KText))
            return Emit.ToValuePair(cm, TextLiterals.DefaultText(cm));

        if (Quiddity.Kinds.Kinds.Eq(K, km.KObject))
            return InterValuePairs.Number(0);

        foreach (var I in cm.Foundation.Memory.LoopOver<Instance>())
            if (Instances.OfKind(cm, I, K) != 0)
            {
                var N = RTInstances.ValueIname(cm, I);
                return Emit.ToValuePair(cm, N);
            }
        if (KindsBehaviour.IsAnEnumeration(km, K))
            return InterValuePairs.Undef();

        if (KindsBehaviour.IsSubkindOfObject(km, K))
        {
            if (Task.WrapsExistingStoryfile(cm) != 0)
                return InterValuePairs.Number(0);
            return InterValuePairs.Undef();
        }

        if (Quiddity.Kinds.Kinds.Eq(K, km.KRulebookOutcome))
            return Emit.ToValuePair(cm, RTRulebooks.DefaultOutcomeIname(cm));

        if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KActionName))
        {
            var wait = RTActions.DoubleSharp(cm, ActionsPlugin.DefaultActionName(cm));
            return Emit.ToValuePair(cm, wait);
        }

        var textualDescription = K.Construct.DefaultValue;
        if (KindsBehaviour.UsesBlockValues(km, K))
        {
            var smallBlock = Enclosures.NewSmallBlockForConstant(cm);
            var save = EmitArrays.BeginUnchecked(cm, smallBlock);
            var extent = KindsBehaviour.GetShortBlockSize(K);
            var longExtent = KindsBehaviour.GetLongBlockSize(K);
            if (longExtent == 0)
                TheHeap.EmitShortBlockOnlyValueHeader(cm, K);
            else
                TheHeap.EmitBlockValueHeader(cm, K, 0, extent);
            if (Str.Len(textualDescription) == 0)
            {
                for (var i = 0; i < extent; i++)
                    EmitArrays.NumericEntry(cm, 0);
            }
            else
            {
                bool err = false;
                var count = 0;
                var term = Str.New();
                void CompileTerm()
                {
                    if (Str.Len(term) > 0)
                    {
                        var val = FromNeptuneTerm(cm, term, K);
                        if (InterValuePairs.IsUndef(val))
                        {
                            err = true;
                            EmitArrays.NumericEntry(cm, 0);
                        }
                        else
                        {
                            EmitArrays.GenericEntry(cm, val);
                        }
                        Str.Clear(term);
                        count++;
                    }
                }
                for (int i = 0, state = 1; i < Str.Len(textualDescription); i++)
                {
                    var c = Str.GetAt(textualDescription, i);
                    switch (state)
                    {
                        case 1:
                            if (c == ' ') break;
                            if (c == ',') { err = true; break; }
                            Streams.PutC(c, term); state = 2;
                            break;
                        case 2:
                            if (c == ' ') { CompileTerm(); state = 3; break; }
                            if (c == ',') { CompileTerm(); state = 1; break; }
                            Streams.PutC(c, term);
                            break;
                        case 3:
                            if (c == ' ') break;
                            if (c == ',') { state = 1; break; }
                            err = true; Streams.PutC(c, term); state = 2;
                            break;
                    }
                }
                CompileTerm();
                if (count != extent) err = true;
                if (err)
                {
                    var pm = cm.Problems;
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("Untestable", SectionFile, 294));
                    CoreProblems.QuoteKind(cm, 1, K);
                    Quiddity.Problems.Problems.QuoteStream(pm, 2, textualDescription);
                    Quiddity.Problems.Problems.QuoteNumber(pm, 3, extent);
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "I am unable to create default values for the kind %1, because the " +
                        "the default value given in its Neptune definition, '%2', is not a " +
                        "comma-separated list of the right number of values for its short " +
                        "block extent (i.e., %3), with all of those being numbers or symbol names.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
            }
            EmitArrays.End(cm, save);
            return Emit.ToValuePair(cm, smallBlock);
        }
        if (Str.Len(textualDescription) > 0)
            return FromNeptuneTerm(cm, textualDescription, K);
        return InterValuePairs.Undef();
    }

    public static InterPair FromNeptuneTerm(CompilerModule cm, TextStream? textualDescription, Kind? K)
    {
        var val = InterValuePairs.NumberFromI6Notation(textualDescription, out _);
        if (!InterValuePairs.IsUndef(val)) return val;

        if (Str.Eq(textualDescription, Str.Literal("true"))) return InterValuePairs.Number(1);
        if (Str.Eq(textualDescription, Str.Literal("false"))) return InterValuePairs.Number(0);

        var hl = Hierarchy.KindDefault(cm, Quiddity.Kinds.Kinds.GetConstruct(K), textualDescription);
        return Emit.ToValuePair(cm, Hierarchy.Find(cm, hl));
    }
}
