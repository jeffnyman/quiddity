// Ported from Inform 7, runtime module: Chapter 7/Noun Filter Tokens.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>noun_filter_token</c>.</summary>
public sealed class NounFilterToken : Allocated
{
    public ParseNode? TheFilter;
    public ParseNode? NftCreatedAt;
    public int ChangeScope;
    public int ChangeScopeToAnyThings;
    public PackageRequest? NftPackage;
    public InterName? NftIname;
}

public sealed partial class RuntimeModule
{
    public const int ViaGprNftimp = 1; // VIA_GPR_NFTIMP
    public const int ViaScopeFilterNftimp = 2; // VIA_SCOPE_FILTER_NFTIMP
    public const int ViaNounFilterNftimp = 3; // VIA_NOUN_FILTER_NFTIMP
    public const int NoDefinedNftimpValues = 3; // NO_DEFINED_NFTIMP_VALUES
}

public static partial class NounFilterTokens
{
    public static NounFilterToken? New(CompilerModule cm, ParseNode? spec, int changeScope, int anyThings) =>
        throw Seam.NotPorted("NounFilterTokens__new");

    public static PackageRequest? Package(CompilerModule cm, NounFilterToken? nft) =>
        throw Seam.NotPorted("NounFilterTokens__package");

    public static InterName? FilterFnIname(CompilerModule cm, NounFilterToken? nft) =>
        throw Seam.NotPorted("NounFilterTokens__filter_fn_iname");

    public static int Implementation(CompilerModule cm, NounFilterToken? nft) =>
        throw Seam.NotPorted("NounFilterTokens__implementation");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("NounFilterTokens__compilation_agent");

    public static void FunctionAndFilter(CompilerModule cm, NounFilterToken? nft) =>
        throw Seam.NotPorted("NounFilterTokens__function_and_filter");

    public static void ArrayEntry(CompilerModule cm, NounFilterToken? nft) =>
        throw Seam.NotPorted("NounFilterTokens__array_entry");
}
