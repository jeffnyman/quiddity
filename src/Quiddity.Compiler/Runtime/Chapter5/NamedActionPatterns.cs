// Ported from Inform 7, runtime module: Chapter 5/Named Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;

/// <summary>Upstream's <c>nap_compilation_data</c>.</summary>
public sealed class NapCompilationData
{
    public PackageRequest? NapPackage;
    public InterName? TestFnIname;
    public ParseNode? WhereCreated;
}

/// <summary>To compile the named action patterns submodule (upstream's <c>RTNamedActionPatterns::</c>).</summary>
public static partial class RTNamedActionPatterns
{
    public static NapCompilationData? New(CompilerModule cm, NamedActionPattern? nap) =>
        new() { NapPackage = null, TestFnIname = null, WhereCreated = cm.Syntax.CurrentSentence };

    public static PackageRequest? Package(CompilerModule cm, NamedActionPattern? nap)
    {
        nap!.CompilationData.NapPackage ??=
            Hierarchy.LocalPackageTo(cm, NamedActionPatternsHap, nap.CompilationData.WhereCreated);
        return nap.CompilationData.NapPackage;
    }

    public static InterName? TestFnIname(CompilerModule cm, NamedActionPattern? nap)
    {
        nap!.CompilationData.TestFnIname ??= Hierarchy.MakeInameIn(cm, NapFnHl, Package(cm, nap));
        return nap.CompilationData.TestFnIname;
    }

    public static void Compile(CompilerModule cm)
    {
        foreach (var nap in cm.Foundation.Memory.LoopOver<NamedActionPattern>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "named action pattern %W", nap.TextOfDeclaration);
            Sequence.Queue(cm, CompilationAgent, nap, desc);
        }
    }

    private static IEnumerable<NamedActionPatternEntry> Entries(NamedActionPattern nap)
    {
        if (nap.Patterns is null) yield break;
        foreach (var o in (System.Collections.IEnumerable)nap.Patterns)
            yield return (NamedActionPatternEntry)o;
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var nap = (NamedActionPattern)t!.Data!;
        var save = ImperativeFunctions.Begin(cm, TestFnIname(cm, nap));
        foreach (var nape in Entries(nap))
        {
            var ap = nape.Behaviour;
            cm.Syntax.CurrentSentence = nape.WhereDecided;
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            RTActionPatterns.CompilePatternMatchActorless(cm, ap);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Rtrue(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Rfalse(cm);
        ImperativeFunctions.End(cm, save);
        var T = Str.New();
        cm.Foundation.WriteTo(T, "%+W", Nouns.NominativeSingular(cm.Linguistics, nap.AsNoun));
        Hierarchy.ApplyMetadata(cm, Package(cm, nap), NapNameMdHl, T);
        Hierarchy.ApplyMetadataFromNumber(cm, Package(cm, nap),
            NapAtMdHl, (uint)Wordings.FirstWn(nap.TextOfDeclaration));
        foreach (var nape in Entries(nap))
        {
            var ap = nape.Behaviour;
            var R = Hierarchy.PackageWithin(cm, NamedActionEntriesHap, Package(cm, nap));
            var T2 = Str.New();
            cm.Foundation.WriteTo(T2, "%+W", ap!.TextOfPattern);
            Hierarchy.ApplyMetadata(cm, R, NapeTextMdHl, T2);
            Hierarchy.ApplyMetadataFromNumber(cm, R, NapeAtMdHl,
                (uint)Wordings.FirstWn(ap.TextOfPattern));
        }
    }
}
