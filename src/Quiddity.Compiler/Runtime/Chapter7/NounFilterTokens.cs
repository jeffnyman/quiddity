// Ported from Inform 7, runtime module: Chapter 7/Noun Filter Tokens.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KH = Quiddity.Pipeline.KitHierarchy;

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
    public static NounFilterToken? New(CompilerModule cm, ParseNode? spec, int changeScope, int anyThings)
    {
        var nft = cm.Foundation.Memory.Create<NounFilterToken>();
        nft.TheFilter = spec;
        nft.ChangeScope = changeScope;
        nft.ChangeScopeToAnyThings = anyThings;
        nft.NftCreatedAt = cm.Syntax.CurrentSentence;
        nft.NftPackage = null;
        nft.NftIname = null;
        return nft;
    }

    public static PackageRequest? Package(CompilerModule cm, NounFilterToken? nft)
    {
        if (nft!.NftPackage is null)
        {
            if (nft.ChangeScope != 0)
            {
                nft.NftPackage = Hierarchy.LocalPackage(cm, RuntimeModule.ScopeFiltersHap);
            }
            else
            {
                nft.NftPackage = Hierarchy.LocalPackage(cm, RuntimeModule.NounFiltersHap);
            }
        }
        return nft.NftPackage;
    }

    public static InterName? FilterFnIname(CompilerModule cm, NounFilterToken? nft)
    {
        if (nft!.NftIname is null)
        {
            if (nft.ChangeScope != 0)
            {
                nft.NftIname =
                    Hierarchy.MakeInameIn(cm, RuntimeModule.ScopeFilterFnHl, Package(cm, nft));
            }
            else
            {
                nft.NftIname =
                    Hierarchy.MakeInameIn(cm, RuntimeModule.NounFilterFnHl, Package(cm, nft));
            }
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "noun filter token %d", nft.AllocationId);
            Sequence.Queue(cm, CompilationAgent, nft, desc);
        }
        return nft.NftIname;
    }

    public static int Implementation(CompilerModule cm, NounFilterToken? nft)
    {
        var K = Specifications.ToKind(cm, nft!.TheFilter);
        if (!KindsBehaviour.IsObject(cm.Kinds, K)) return RuntimeModule.ViaGprNftimp;
        if (nft.ChangeScope != 0) return RuntimeModule.ViaScopeFilterNftimp;
        return RuntimeModule.ViaNounFilterNftimp;
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var KV = cm.Kinds.KValue;
        var KO = cm.Kinds.KObject;
        var saveK = NonlocalVariables.Kind(cm, cm.If.InterNounVar);

        var nft = (NounFilterToken)t!.Data!;
        var K = Specifications.ToKind(cm, nft.TheFilter);
        NonlocalVariables.SetKind(cm, cm.If.InterNounVar, K);

        var nounVar = Lvalues.NewActualNONLOCALVARIABLE(cm, cm.If.InterNounVar);

        var save = ImperativeFunctions.Begin(cm, FilterFnIname(cm, nft));
        switch (Implementation(cm, nft))
        {
            case RuntimeModule.ViaGprNftimp:
                {
                    var vS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("v"), Str.Literal("value parsed"));
                    var nS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("n"), Str.Literal("saved value of noun"));

                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KV, vS);
                    EmitCode.Call(cm, RTKindConstructors.GPRIname(cm, K, 1));
                    EmitCode.Up(cm);

                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KV, vS);
                    EmitCode.ValIname(cm, KO, Hierarchy.Find(cm, KH.GprNumberHl));
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KV, nS);
                    EmitCode.ValIname(cm, KO, Hierarchy.Find(cm, KH.NounHl));
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KO, Hierarchy.Find(cm, KH.NounHl));
                    EmitCode.ValIname(cm, KO, Hierarchy.Find(cm, KH.ParsedNumberHl));
                    EmitCode.Up(cm);

                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.NotBip);
                    EmitCode.Down(cm);
                    CompilePropositions.ToTestIfVariableMatches(cm, nounVar, nft.TheFilter);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KV, vS);
                    EmitCode.ValIname(cm, KO, Hierarchy.Find(cm, KH.GprFailHl));
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);

                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KO, Hierarchy.Find(cm, KH.NounHl));
                    EmitCode.ValSymbol(cm, KV, nS);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);

                    EmitCode.Inv(cm, Primitives.ReturnBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KV, vS);
                    EmitCode.Up(cm);
                    break;
                }
            case RuntimeModule.ViaScopeFilterNftimp:
                {
                    var objS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("obj"), Str.Literal("object loop variable"));
                    var o2S = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("o2"), Str.Literal("saved value of noun"));

                    EmitCode.Inv(cm, Primitives.SwitchBip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KO, Hierarchy.Find(cm, KH.ScopeStageHl));
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.CaseBip);
                    EmitCode.Down(cm);
                    EmitCode.ValNumber(cm, 1);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    if (nft.ChangeScopeToAnyThings != 0) EmitCode.Rtrue(cm);
                    else EmitCode.Rfalse(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.CaseBip);
                    EmitCode.Down(cm);
                    EmitCode.ValNumber(cm, 2);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KV, objS);
                    EmitCode.ValIname(cm, KO, Hierarchy.Find(cm, KH.NounHl));
                    EmitCode.Up(cm);

                    EmitCode.Inv(cm, Primitives.ObjectloopBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KO, Hierarchy.Find(cm, KH.NounHl));
                    EmitCode.ValIname(cm, KV, RTKindDeclarations.Iname(cm, KO));
                    CompilePropositions.ToTestIfVariableMatches(cm, nounVar, nft.TheFilter);

                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KV, o2S);
                    EmitCode.ValIname(cm, KO, Hierarchy.Find(cm, KH.NounHl));
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KO, Hierarchy.Find(cm, KH.NounHl));
                    EmitCode.ValSymbol(cm, KV, objS);
                    EmitCode.Up(cm);

                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KO, Hierarchy.Find(cm, KH.SuppressScopeLoopsHl));
                    EmitCode.ValTrue(cm);
                    EmitCode.Up(cm);

                    EmitCode.Call(cm, Hierarchy.Find(cm, KH.PlaceinscopeHl));
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KV, o2S);
                    EmitCode.ValTrue(cm);
                    EmitCode.Up(cm);

                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KO, Hierarchy.Find(cm, KH.SuppressScopeLoopsHl));
                    EmitCode.ValFalse(cm);
                    EmitCode.Up(cm);

                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KO, Hierarchy.Find(cm, KH.NounHl));
                    EmitCode.ValSymbol(cm, KV, o2S);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);

                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KO, Hierarchy.Find(cm, KH.NounHl));
                    EmitCode.ValSymbol(cm, KV, objS);
                    EmitCode.Up(cm);

                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.CaseBip);
                    EmitCode.Down(cm);
                    EmitCode.ValNumber(cm, 3);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KO, Hierarchy.Find(cm, KH.NextbestEtypeHl));
                    EmitCode.ValIname(cm, KO, Hierarchy.Find(cm, KH.NotincontextpeHl));
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.ReturnBip);
                    EmitCode.Down(cm);
                    EmitCode.ValNumber(cm, unchecked((uint)-1));
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    break;
                }
            case RuntimeModule.ViaNounFilterNftimp:
                {
                    var xS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("x"), Str.Literal("saved value of noun"));
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KV, xS);
                    EmitCode.ValIname(cm, KO, Hierarchy.Find(cm, KH.NounHl));
                    EmitCode.Up(cm);

                    EmitCode.Inv(cm, Primitives.ReturnBip);
                    EmitCode.Down(cm);
                    if (Specifications.ToProposition(cm, nft.TheFilter) is not null)
                    {
                        TypecheckPropositions.TypeCheck(cm.Calculus, Specifications.ToProposition(cm, nft.TheFilter),
                            TypecheckPropositions.TcNoProblemReporting());
                        CompilePropositions.ToTestAsCondition(cm,
                            nounVar, Specifications.ToProposition(cm, nft.TheFilter));
                    }
                    else
                    {
                        CompilePropositions.ToTestIfVariableMatches(cm, nounVar, nft.TheFilter);
                    }
                    EmitCode.Up(cm);
                    break;
                }
        }
        ImperativeFunctions.End(cm, save);
        NonlocalVariables.SetKind(cm, cm.If.InterNounVar, saveK);
    }

    public static void FunctionAndFilter(CompilerModule cm, NounFilterToken? nft)
    {
        var iname = FilterFnIname(cm, nft);
        EmitCode.Call(cm, Hierarchy.Find(cm, KH.ParsetokenstoppedHl));
        EmitCode.Down(cm);
        InterName? f = null;
        switch (Implementation(cm, nft))
        {
            case RuntimeModule.ViaGprNftimp: f = Hierarchy.Find(cm, KH.GprTtHl); break;
            case RuntimeModule.ViaScopeFilterNftimp: f = Hierarchy.Find(cm, KH.ScopeTtHl); break;
            case RuntimeModule.ViaNounFilterNftimp: f = Hierarchy.Find(cm, KH.RoutinefilterTtHl); break;
        }
        EmitCode.ValIname(cm, cm.Kinds.KValue, f);
        EmitCode.ValIname(cm, cm.Kinds.KValue, iname);
        EmitCode.Up(cm);
    }

    public static void ArrayEntry(CompilerModule cm, NounFilterToken? nft)
    {
        var iname = FilterFnIname(cm, nft);
        if (nft is not null)
        {
            switch (Implementation(cm, nft))
            {
                case RuntimeModule.ViaGprNftimp: break;
                case RuntimeModule.ViaScopeFilterNftimp:
                    EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RuntimeModule.VerbDirectiveScopeFilterHl));
                    break;
                case RuntimeModule.ViaNounFilterNftimp:
                    EmitArrays.InameEntry(cm, Hierarchy.Find(cm, RuntimeModule.VerbDirectiveNounFilterHl));
                    break;
            }
            EmitArrays.InameEntry(cm, iname);
        }
    }
}
