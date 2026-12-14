// Ported from Inform 7, runtime module: Chapter 5/Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using PM = Quiddity.Problems.Problems;
using static RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

/// <summary>
/// Upstream's <c>nonlocal_variable_emission</c>, a structure upstream passes by value.
/// Once made, one is never changed, so Quiddity shares them where upstream copies them.
/// </summary>
public sealed class NonlocalVariableEmission
{
    public InterName? InameForm;
    public int NothingForm;
    public InterName? ShvSetID;
    public int ShvIndex;
    public int AllowAccessEvenIfDoesNotExist;
    public int UseOwnIname;
}

/// <summary>Upstream's <c>variable_compilation_data</c>.</summary>
public sealed class VariableCompilationData
{
    public PackageRequest? NlvPackage;
    public InterName? NlvIname;
    public int HierarchyLocationId;
    public int NlvNameTranslated;
    public NonlocalVariableEmission RvalueNve = new();
    public NonlocalVariableEmission LvalueNve = new();
    public TextStream? NlvWriteSchema;
    public int VarIsInitialisableAnyway;
}

public sealed partial class RuntimeNonterminals
{
    // <value-understood-variable-name> ::= understood
    private int ValueUnderstoodVariableNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

/// <summary>To compile the variables submodule (upstream's <c>RTVariables::</c>).</summary>
public static partial class RTVariables
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Variables.w";

    public static NonlocalVariableEmission? DefaultNve(CompilerModule cm) =>
        new()
        {
            InameForm = null,
            NothingForm = 0,
            ShvSetID = null,
            ShvIndex = -1,
            AllowAccessEvenIfDoesNotExist = 0,
            UseOwnIname = 0,
        };

    public static NonlocalVariableEmission? NveFromNothing(CompilerModule cm)
    {
        var nve = DefaultNve(cm)!;
        nve.NothingForm = 1;
        return nve;
    }

    public static NonlocalVariableEmission? NveFromIname(CompilerModule cm, InterName? iname)
    {
        var nve = DefaultNve(cm)!;
        nve.InameForm = iname;
        return nve;
    }

    public static NonlocalVariableEmission? NveFromMstack(CompilerModule cm, InterName? iname, int index, int allowAccessEvenIfDoesNotExist)
    {
        var nve = DefaultNve(cm)!;
        nve.ShvSetID = iname;
        nve.ShvIndex = index;
        nve.AllowAccessEvenIfDoesNotExist = allowAccessEvenIfDoesNotExist;
        return nve;
    }

    public static NonlocalVariableEmission? NveFromOwnIname(CompilerModule cm)
    {
        var nve = DefaultNve(cm)!;
        nve.UseOwnIname = 1;
        return nve;
    }

    public static void SetNVE(CompilerModule cm, NonlocalVariable? nlv, NonlocalVariableEmission? nve)
    {
        if (nlv is null) InternalErrorException.Raise("null nlv", "inform7/runtime-module/Chapter 5/Variables.w", 91);
        nlv!.CompilationData.LvalueNve = nve!;
        nlv.CompilationData.RvalueNve = nve!;
    }

    public static void StoreInThisIname(CompilerModule cm, NonlocalVariable? nlv, InterName? iname) =>
        SetNVE(cm, nlv, NveFromIname(cm, iname));

    public static void UnderstoodVariable(CompilerModule cm, NonlocalVariable? nlv) =>
        StoreInThisIname(cm, nlv, Hierarchy.Find(cm, ParsedNumberHl));

    public static void IdentifierTranslates(CompilerModule cm, NonlocalVariable? nlv, TextStream? name)
    {
        if (nlv!.CompilationData.NlvNameTranslated != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_QuantityTranslatedAlready", SectionFile, 115),
                "this variable has already been translated",
                "so there must be some duplication somewhere.");
        }
        nlv.CompilationData.NlvNameTranslated = 1;
        if (Str.Eq(name, Str.Literal("nothing")))
        {
            SetNVE(cm, nlv, NveFromNothing(cm));
        }
        else
        {
            var asIname = HierarchyLocations.FindByName(Emit.Tree(cm), name);
            StoreInThisIname(cm, nlv, asIname);
        }
    }

    public static void SetNVEFromExisting(CompilerModule cm, NonlocalVariable? nlv, NonlocalVariable? other)
    {
        if (nlv is null) InternalErrorException.Raise("null nlv", "inform7/runtime-module/Chapter 5/Variables.w", 129);
        if (other is null) InternalErrorException.Raise("null other", "inform7/runtime-module/Chapter 5/Variables.w", 130);
        SetNVE(cm, nlv, other!.CompilationData.RvalueNve);
    }

    public static void TieNLVToSharedVariable(CompilerModule cm, NonlocalVariable? nlv, SharedVariable? shv)
    {
        if (nlv is null) InternalErrorException.Raise("null nlv", "inform7/runtime-module/Chapter 5/Variables.w", 142);
        if (SharedVariables.IsActor(cm, shv) != 0)
        {
            StoreInThisIname(cm, nlv, Hierarchy.Find(cm, ActorHl));
        }
        else
        {
            nlv!.CompilationData.LvalueNve =
                NveFromMstack(cm, SharedVariables.GetOwnerIname(cm, shv),
                    SharedVariables.GetIndex(cm, shv), 0)!;
            nlv.CompilationData.RvalueNve =
                NveFromMstack(cm, SharedVariables.GetOwnerIname(cm, shv),
                    SharedVariables.GetIndex(cm, shv), 1)!;
        }
    }

    public static void CompileNVEAsVal(CompilerModule cm, NonlocalVariable? nlv, NonlocalVariableEmission? nve)
    {
        if (nve!.InameForm is not null)
        {
            EmitCode.ValIname(cm, cm.Kinds.KValue, nve.InameForm);
        }
        else if (nve.ShvSetID is not null)
        {
            EmitCode.Inv(cm, Primitives.LookupBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, MstackHl));
            var ex = MstvoHl;
            if (nve.AllowAccessEvenIfDoesNotExist != 0) ex = MstvonHl;
            EmitCode.Call(cm, Hierarchy.Find(cm, ex));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KValue, nve.ShvSetID);
            EmitCode.ValNumber(cm, (uint)nve.ShvIndex);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else if (nve.UseOwnIname != 0)
        {
            EmitCode.ValIname(cm, cm.Kinds.KValue, Iname(cm, nlv));
        }
        else if (nve.NothingForm != 0)
        {
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, NothingHl));
        }
        else
        {
            InternalErrorException.Raise("improperly formed nve", "inform7/runtime-module/Chapter 5/Variables.w", 178);
        }
    }

    public static void SetWriteSchema(CompilerModule cm, NonlocalVariable? nlv, TextStream? sch) =>
        nlv!.CompilationData.NlvWriteSchema = Str.Duplicate(sch);

    public static TextStream? GetWriteSchema(CompilerModule cm, NonlocalVariable? nlv)
    {
        if (nlv is null) return null;
        return nlv.CompilationData.NlvWriteSchema;
    }

    public static VariableCompilationData? NewCompilationData(CompilerModule cm) =>
        new()
        {
            NlvPackage = null,
            HierarchyLocationId = -1,
            NlvIname = null,
            NlvNameTranslated = 0,
            RvalueNve = NveFromOwnIname(cm)!,
            LvalueNve = NveFromOwnIname(cm)!,
            NlvWriteSchema = null,
            VarIsInitialisableAnyway = 0,
        };

    public static void SetHierarchyLocation(CompilerModule cm, NonlocalVariable? nlv, int hl) =>
        nlv!.CompilationData.HierarchyLocationId = hl;

    public static PackageRequest? Package(CompilerModule cm, NonlocalVariable? nlv)
    {
        nlv!.CompilationData.NlvPackage ??= Hierarchy.LocalPackageTo(cm, VariablesHap, nlv.NlvCreatedAt);
        return nlv.CompilationData.NlvPackage;
    }

    public static InterName? Iname(CompilerModule cm, NonlocalVariable? nlv)
    {
        var cd = nlv!.CompilationData;
        if (cd.NlvIname is null)
        {
            if (cd.HierarchyLocationId >= 0)
                cd.NlvIname = Hierarchy.Find(cm, cd.HierarchyLocationId);
            else
                cd.NlvIname = Hierarchy.MakeInameWithMemo(cm, VariableHl, Package(cm, nlv), nlv.Name);
        }
        return cd.NlvIname;
    }

    public static void MakeInitialisable(CompilerModule cm, NonlocalVariable? nlv) =>
        nlv!.CompilationData.VarIsInitialisableAnyway = 1;

    public static int StoredInOwnIname(CompilerModule cm, NonlocalVariable? nlv) =>
        nlv!.CompilationData.LvalueNve.UseOwnIname != 0 ? 1 : 0;

    public static int IsInitialisable(CompilerModule cm, NonlocalVariable? nlv)
    {
        if (StoredInOwnIname(cm, nlv) != 0) return 1;
        if (nlv!.CompilationData.VarIsInitialisableAnyway != 0) return 1;
        return 0;
    }

    public static int Compile(CompilerModule cm, InferenceSubjectFamily? f, int ignored)
    {
        foreach (var nlv in cm.Foundation.Memory.LoopOver<NonlocalVariable>())
        {
            var pack = Package(cm, nlv);
            Hierarchy.ApplyMetadataFromWording(cm, pack, VariableNameMdHl, nlv.Name);
            if ((Wordings.FirstWn(nlv.Name) >= 0) && (NonlocalVariables.IsGlobal(cm, nlv) != 0))
            {
                Hierarchy.ApplyMetadataFromNumber(cm, pack, VariableAtMdHl,
                    (uint)Wordings.FirstWn(nlv.Name));
                var h = Headings.OfWording(cm.Supervisor, nlv.Name);
                if (CompletionModule.HasHeadingId(cm, h) != 0)
                    Hierarchy.ApplyMetadataFromHeading(cm, pack, VariableHeadingMdHl, h);
                Hierarchy.ApplyMetadataFromNumber(cm, pack, VariableIndexableMdHl,
                    ((h is not null) && (h.IndexDefinitionsMadeUnderThis)) ? 1u : 0u);
                if (cm.Words.Preform.ParseNtAgainstWordRange(
                    cm.Runtime.Nonterminals.ValueUnderstoodVariableName, nlv.Name) != 0)
                    Hierarchy.ApplyMetadataFromNumber(cm, pack, VariableUnderstoodMdHl, 1);
                if (Wordings.Nonempty(nlv.VarDocumentationSymbol))
                    Hierarchy.ApplyMetadataFromRawWording(cm, pack, VariableDocumentationMdHl,
                        Wordings.OneWord(Wordings.FirstWn(nlv.VarDocumentationSymbol)));
                var contents = Str.New();
                KindsTextual.Write(cm.Kinds, contents, nlv.NlvKind);
                Hierarchy.ApplyMetadata(cm, pack, VariableContentsMdHl, contents);
            }
            if ((StoredInOwnIname(cm, nlv) != 0) || (nlv.ConstantAtRunTime == 0))
            {
                var iname = Iname(cm, nlv);
                if (nlv.CompilationData.NlvNameTranslated == 0)
                {
                    var val = InitialValueAsPair(cm, iname, nlv);
                    Emit.Variable(cm, iname, nlv.NlvKind, val);
                }
                else
                {
                    if (nlv.CompilationData.LvalueNve.InameForm is not null)
                    {
                        var S = InterNames.ToSymbol(iname!);
                        var H = InterNames.ToSymbol(nlv.CompilationData.LvalueNve.InameForm);
                        Wiring.WireTo(S, H);
                        Hierarchy.ApplyMetadataFromIname(cm, pack, VariableCounterpartMdHl,
                            nlv.CompilationData.LvalueNve.InameForm);
                    }
                }
                if (nlv == NonlocalVariables.CommandPromptVariable(cm))
                {
                    var iname2 = Iname(cm, nlv);
                    var cptIname = Hierarchy.MakeInameIn(cm, CommandprompttextHl, InterNames.Location(iname2));
                    var save = ImperativeFunctions.Begin(cm, cptIname);
                    EmitCode.Inv(cm, Primitives.ReturnBip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, cm.Kinds.KText, iname2);
                    EmitCode.Up(cm);
                    ImperativeFunctions.End(cm, save);
                    Hierarchy.MakeAvailable(cm, cptIname);
                }
            }
            if (nlv == cm.If.MaxScoreVar)
            {
                var iname = Hierarchy.MakeInameIn(cm, InitialMaxScoreHl, pack);
                Hierarchy.MakeAvailable(cm, iname);
                if (VariableSubjects.HasInitialValueSet(cm, cm.If.MaxScoreVar) != 0)
                    Emit.InitialValueAsConstant(cm, iname, cm.If.MaxScoreVar);
                else
                    Emit.NumericConstant(cm, iname, 0);
            }
        }
        return 1;
    }

    public static void InitialValueAsArrayEntry(CompilerModule cm, NonlocalVariable? nlv)
    {
        var VH = Holsters.New(Holsters.InterDataVhmode);
        HolsterInitialValue(cm, VH, nlv);
        var val = Holsters.UnholsterToPair(VH);
        EmitArrays.GenericEntry(cm, val);
    }

    public static void InitialValueAsVal(CompilerModule cm, NonlocalVariable? nlv)
    {
        var VH = Holsters.New(Holsters.InterValVhmode);
        HolsterInitialValue(cm, VH, nlv);
        Holsters.UnholsterToCodeVal(Emit.Tree(cm), VH);
    }

    public static InterPair InitialValueAsPair(CompilerModule cm, InterName? iname, NonlocalVariable? nlv)
    {
        var VH = Holsters.New(Holsters.InterDataVhmode);
        var save = Packaging.EnterHomeOf(iname);
        HolsterInitialValue(cm, VH, nlv);
        var val = Holsters.UnholsterToPair(VH);
        Packaging.Exit(Emit.Tree(cm), save);
        return val;
    }

    public static void HolsterInitialValue(CompilerModule cm, ValueHolster? VH, NonlocalVariable? nlv)
    {
        var val = NonlocalVariables.SubstituteConstants(cm,
            VariableSubjects.GetInitialValue(cm, nlv));
        if (Node.Is(val, NodeType.UnknownNt))
        {
            cm.Syntax.CurrentSentence = nlv!.NlvCreatedAt;
            if (DefaultValues.ToHolster(cm, VH, nlv.NlvKind, nlv.Name, "variable", 0) == 0)
            {
                if (nlv.VarIsAllowedToBeZero != 0)
                {
                    Holsters.HolsterPair(VH, InterValuePairs.Number(0));
                }
                else
                {
                    var W = KindsBehaviour.GetName(cm.Kinds, nlv.NlvKind, false);
                    PM.QuoteWording(cm.Problems, 1, nlv.Name);
                    PM.QuoteWording(cm.Problems, 2, W);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_EmptyDataType", SectionFile, 446));
                    PM.IssueProblemSegment(cm.Problems,
                        "I am unable to put any value into the variable '%1', because " +
                        "%2 is a kind of value with no actual values.");
                    PM.IssueProblemEnd(cm.Problems);
                }
            }
        }
        else
        {
            cm.Syntax.CurrentSentence = VariableSubjects.OriginOfInitialValue(cm, nlv);
            if (Lvalues.GetStorageForm(cm, val) == (uint)CoreModule.NonlocalVariableNt)
            {
                var theOther = AssertionsNodeAnnotations.ConstantNonlocalVariable.Get(val);
                if (theOther is null) InternalErrorException.Raise(
                    "Tried to compile initial value of variable as null variable", "inform7/runtime-module/Chapter 5/Variables.w", 456);
                if (theOther == nlv)
                {
                    PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    PM.QuoteWording(cm.Problems, 2, nlv!.Name);
                    CoreProblems.QuoteKind(cm, 3, nlv.NlvKind);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_InitialiseQ2", SectionFile, 462));
                    PM.IssueProblemSegment(cm.Problems,
                        "The sentence %1 tells me that '%2', which should be %3 " +
                        "that varies, is to have an initial value equal to itself - " +
                        "this is such an odd thing to say that I think I must have " +
                        "misunderstood.");
                    PM.IssueProblemEnd(cm.Problems);
                }
                else
                {
                    PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    PM.QuoteWording(cm.Problems, 2, nlv!.Name);
                    CoreProblems.QuoteKind(cm, 3, nlv.NlvKind);
                    PM.QuoteWording(cm.Problems, 4, theOther!.Name);
                    CoreProblems.QuoteKind(cm, 5, theOther.NlvKind);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_InitialiseQ1", SectionFile, 475));
                    PM.IssueProblemSegment(cm.Problems,
                        "The sentence %1 tells me that '%2', which should be %3 " +
                        "that varies, is to have an initial value equal to '%4', " +
                        "which in turn is %5 that varies. At the start of play, " +
                        "variable values have to be set equal to definite constants, " +
                        "so this is not allowed.");
                    PM.IssueProblemEnd(cm.Problems);
                }
            }
            else CompileValues.ConstantToHolster(cm, VH, val, nlv!.NlvKind);
        }
    }
}
