// Ported from Inform 7, imperative module: Chapter 3/Jump Labels.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>label_namespace</c>.</summary>
public sealed class LabelNamespace : Allocated
{
    public TextStream? LabelPrefix;
    public int LabelCounter;
    public int MaxLabelCounter;
    public int AllocateStorage;
    public InterName? LabelStorageIname;
    public int StorageRequested;
    public int StorageCompiled;
}

public sealed partial class ImperativeModule
{
    public const int MaxNamespacePrefixLength = 20; // MAX_NAMESPACE_PREFIX_LENGTH
}

public static partial class JumpLabels
{
    private const string SourceFile = "inform7/imperative-module/Chapter 3/Jump Labels.w";

    public static void Write(CompilerModule cm, TextStream? OUT, TextStream? @namespace)
    {
        var lns = ObtainNamespace(cm, @namespace);
        cm.Foundation.WriteTo(OUT, "L_%S%d", lns!.LabelPrefix, lns.LabelCounter);
    }

    public static LabelNamespace? ObtainNamespace(CompilerModule cm, TextStream? name)
    {
        var namespaces = ImperativeFunctions.CurrentLabelNamespaces(cm);
        if (namespaces is null) InternalErrorException.Raise("labels are available only within functions", "inform7/imperative-module/Chapter 3/Jump Labels.w", 97);
        foreach (var existing in namespaces!)
            if (Str.Eq(name, existing.LabelPrefix))
                return existing;

        if (Str.Len(name) > ImperativeModule.MaxNamespacePrefixLength)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_LabelNamespaceTooLong", SourceFile, 105),
                "a label namespace prefix is too long",
                "and should be shortened to a few alphabetic characters.");
            Str.Truncate(name, ImperativeModule.MaxNamespacePrefixLength);
        }
        var lns = cm.Foundation.Memory.Create<LabelNamespace>();
        lns.LabelPrefix = Str.Duplicate(name);
        lns.LabelStorageIname = Enclosures.NewIname(cm, RuntimeModule.LabelStoragesHap, RuntimeModule.LabelAssociatedStorageHl);
        lns.LabelCounter = 0;
        lns.MaxLabelCounter = 0;
        lns.AllocateStorage = 0;
        lns.StorageCompiled = 0;
        lns.StorageRequested = 0;
        namespaces.Add(lns);
        return lns;
    }

    public static void RestartCounters(CompilerModule cm, IdBody? idb)
    {
        foreach (var lns in idb!.CompilationData.LabelNamespaces!)
            lns.LabelCounter = 0;
    }

    public static int ReadCounter(CompilerModule cm, TextStream? @namespace, int advanceBy)
    {
        var lns = ObtainNamespace(cm, @namespace)!;
        int c = lns.LabelCounter;
        lns.LabelCounter += advanceBy;
        if (lns.MaxLabelCounter < lns.LabelCounter)
            lns.MaxLabelCounter = lns.LabelCounter;
        if (lns.LabelCounter < 0) InternalErrorException.Raise("label counter negative", "inform7/imperative-module/Chapter 3/Jump Labels.w", 142);
        return c;
    }

    public static void AllocateStorage(CompilerModule cm, TextStream? @namespace, int multiplier)
    {
        var lns = ObtainNamespace(cm, @namespace)!;
        if (multiplier > lns.AllocateStorage) lns.AllocateStorage = multiplier;
        lns.StorageRequested = 1;
    }

    public static InterName? StorageIname(CompilerModule cm, TextStream? @namespace) =>
        ObtainNamespace(cm, @namespace)!.LabelStorageIname;

    public static void CompileNecessaryStorage(CompilerModule cm)
    {
        var namespaces = ImperativeFunctions.CurrentLabelNamespaces(cm);
        if (namespaces is null) return;
        foreach (var lns in namespaces)
            if (lns.StorageCompiled == 0 && lns.StorageRequested != 0)
            {
                int N = lns.AllocateStorage * (lns.MaxLabelCounter + 1);
                if (N > 0)
                {
                    var save = EmitArrays.BeginWord(cm, lns.LabelStorageIname, cm.Kinds.KValue);
                    for (int i = 0; i < N; i++) EmitArrays.NumericEntry(cm, 0);
                    if (N == 1) EmitArrays.NumericEntry(cm, 0);
                    EmitArrays.End(cm, save);
                    lns.StorageCompiled = 1;
                }
            }
    }
}
