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
    public static void Write(CompilerModule cm, TextStream? OUT, TextStream? @namespace) =>
        throw Seam.NotPorted("JumpLabels__write");

    public static LabelNamespace? ObtainNamespace(CompilerModule cm, TextStream? name) =>
        throw Seam.NotPorted("JumpLabels__obtain_namespace");

    public static void RestartCounters(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("JumpLabels__restart_counters");

    public static int ReadCounter(CompilerModule cm, TextStream? @namespace, int advanceBy) =>
        throw Seam.NotPorted("JumpLabels__read_counter");

    public static void AllocateStorage(CompilerModule cm, TextStream? @namespace, int multiplier) =>
        throw Seam.NotPorted("JumpLabels__allocate_storage");

    public static InterName? StorageIname(CompilerModule cm, TextStream? @namespace) =>
        throw Seam.NotPorted("JumpLabels__storage_iname");

    public static void CompileNecessaryStorage(CompilerModule cm) =>
        throw Seam.NotPorted("JumpLabels__compile_necessary_storage");
}
