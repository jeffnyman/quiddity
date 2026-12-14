// Ported from Inform 7, runtime module: Chapter 5/Actions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Building.Primitives;
using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>action_compilation_data</c>.</summary>
public sealed class ActionCompilationData
{
    public Wording MetadataName;
    public int Translated;
    public TextStream? TranslatedName;
    public PackageRequest? AnPackage;
    public InterName? AnBaseIname;
    public InterName? AnDoubleSharpIname;
    public InterName? AnProcessingFnIname;
    public InterName? VariablesId;
    public ParseNode? WhereCreated;
    public int AnSpecificationTextWord;
    public ParseNode? DesignersSpecification;
}

/// <summary>Compiling actions (upstream's <c>RTActions::</c>).</summary>
public static partial class RTActions
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Actions.w";

    public static ActionCompilationData? NewData(CompilerModule cm, Wording W) =>
        new()
        {
            MetadataName = W,
            Translated = 0,
            TranslatedName = null,
            AnDoubleSharpIname = null,
            AnBaseIname = null,
            AnProcessingFnIname = null,
            AnPackage = null,
            VariablesId = null,
            WhereCreated = cm.Syntax.CurrentSentence,
            DesignersSpecification = null,
            AnSpecificationTextWord = -1,
        };

    public static PackageRequest? Package(CompilerModule cm, ActionName? an)
    {
        var cd = an!.CompilationData;
        cd.AnPackage ??= Hierarchy.LocalPackageTo(cm, ActionsHap, cd.WhereCreated);
        return cd.AnPackage;
    }

    public static InterName? VariablesId(CompilerModule cm, ActionName? an)
    {
        var cd = an!.CompilationData;
        cd.VariablesId ??= Hierarchy.MakeInameIn(cm, ActionShvIdHl, Package(cm, an));
        return cd.VariablesId;
    }

    public static InterName? BaseIname(CompilerModule cm, ActionName? an)
    {
        var cd = an!.CompilationData;
        if (cd.AnBaseIname is null)
        {
            if (cm.If.WaitingAction == an)
                cd.AnBaseIname = Hierarchy.MakeInameIn(cm, WaitHl, Package(cm, an));
            else if (Str.Len(cd.TranslatedName) > 0)
                cd.AnBaseIname = Hierarchy.MakeInameWithSpecificTranslation(cm, TranslatedBaseNameHl,
                    cd.TranslatedName, Package(cm, an));
            else
                cd.AnBaseIname = Hierarchy.MakeInameWithShorterMemoAndValue(cm, ActionBaseNameHl,
                    Package(cm, an), ActionNameNames.Tensed(cm, an, Lcon.IsTense), an.AllocationId);
        }
        return cd.AnBaseIname;
    }

    public static void Translate(CompilerModule cm, ActionName? an, Wording W)
    {
        var cd = an!.CompilationData;
        if (cd.Translated != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TranslatesActionAlready", SectionFile, 90),
                "this action has already been translated",
                "so there must be some duplication somewhere.");
            return;
        }
        if (cd.AnBaseIname is not null)
            InternalErrorException.Raise("too late for action base name translation", "inform7/runtime-module/Chapter 5/Actions.w", 96);
        cd.Translated = 1;
        cd.TranslatedName = Str.New();
        cm.Foundation.WriteTo(cd.TranslatedName, "%N", Wordings.FirstWn(W));
        cm.Foundation.LogIf(IFModule.ActionCreationsDa, "Translated action: $l as %W\n", an, W);
    }

    public static TextStream? Identifier(CompilerModule cm, ActionName? an) =>
        InterNames.ToText(BaseIname(cm, an));

    public static InterName? DoubleSharp(CompilerModule cm, ActionName? an)
    {
        var cd = an!.CompilationData;
        cd.AnDoubleSharpIname ??= Hierarchy.DeriveInameIn(cm, DoubleSharpNameHl, BaseIname(cm, an), Package(cm, an));
        return cd.AnDoubleSharpIname;
    }

    public static InterName? Sub(CompilerModule cm, ActionName? an)
    {
        var cd = an!.CompilationData;
        if (cd.AnProcessingFnIname is null)
        {
            cd.AnProcessingFnIname = Hierarchy.DeriveInameIn(cm, PerformFnHl, BaseIname(cm, an), Package(cm, an));
            Hierarchy.MakeAvailable(cm, cd.AnProcessingFnIname);
        }
        return cd.AnProcessingFnIname;
    }

    public static void ActionsSetSpecificationText(CompilerModule cm, ActionName? an, int wn) =>
        an!.CompilationData.AnSpecificationTextWord = wn;

    public static void Compile(CompilerModule cm)
    {
        foreach (var an in cm.Foundation.Memory.LoopOver<ActionName>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "action %W", an.CompilationData.MetadataName);
            Sequence.Queue(cm, CompilationAgent, an, desc);
        }
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var f = cm.Foundation;
        var KValue = cm.Kinds.KValue;
        var an = (ActionName)t!.Data!;
        var pack = Package(cm, an);

        Emit.NumericConstant(cm, Hierarchy.MakeInameIn(cm, ActionIdHl, pack), 0);

        var dsIname = DoubleSharp(cm, an);
        Emit.UncheckedNumericConstant(cm, dsIname, (uint)an.AllocationId);
        Hierarchy.MakeAvailable(cm, dsIname);

        Hierarchy.ApplyMetadataFromWording(cm, pack, ActionNameMdHl, an.CompilationData.MetadataName);
        Hierarchy.ApplyMetadataFromRawWording(cm, pack, ActionPastNameMdHl, an.NamingData.PastName);
        Hierarchy.ApplyMetadataFromNumber(cm, pack, ActionAtMdHl,
            (uint)Wordings.FirstWn(an.CompilationData.MetadataName));
        Emit.NumericConstant(cm, VariablesId(cm, an), 0);
        if (Str.GetFirstChar(Identifier(cm, an)) == '_')
            Hierarchy.ApplyMetadataFromNumber(cm, pack, NoCodingMdHl, 1);
        var dsc = Hierarchy.MakeInameIn(cm, ActionDsharpMdHl, pack);
        Emit.InameConstant(cm, dsc, KValue, DoubleSharp(cm, an));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, OutOfWorldMdHl, (uint)IfActionSemantics.IsOutOfWorld(cm, an));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, RequiresLightMdHl, (uint)IfActionSemantics.RequiresLight(cm, an));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, CanHaveNounMdHl, (uint)IfActionSemantics.CanHaveNoun(cm, an));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, CanHaveSecondMdHl, (uint)IfActionSemantics.CanHaveSecond(cm, an));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, NounAccessMdHl, (uint)IfActionSemantics.NounAccess(cm, an));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, SecondAccessMdHl, (uint)IfActionSemantics.SecondAccess(cm, an));
        var knIname = Hierarchy.MakeInameIn(cm, NounKindMdHl, pack);
        RTKindIDs.DefineConstantAsStrongId(cm, knIname, IfActionSemantics.KindOfNoun(cm, an));
        var ksIname = Hierarchy.MakeInameIn(cm, SecondKindMdHl, pack);
        RTKindIDs.DefineConstantAsStrongId(cm, ksIname, IfActionSemantics.KindOfSecond(cm, an));
        var SW = Node.GetText(an.CompilationData.DesignersSpecification);
        if (Wordings.Nonempty(SW))
            Hierarchy.ApplyMetadataFromWording(cm, pack, ActionSpecificationMdHl, SW);
        if (an.CompilationData.AnSpecificationTextWord >= 0)
            Hierarchy.ApplyMetadataFromWording(cm, pack, ActionDescriptionMdHl,
                Wordings.OneWord(an.CompilationData.AnSpecificationTextWord));

        var definitionArea = Headings.OfWording(cm.Supervisor, ActionNameNames.Tensed(cm, an, Lcon.IsTense));
        var thisExtension = Headings.GetExtensionContaining(definitionArea);
        if (thisExtension is null)
            Hierarchy.ApplyMetadata(cm, pack, ActionIndexHeadingMdHl, Str.Literal("Defined in the source"));
        else if (Extensions.IsStandard(thisExtension))
        {
            var credit = Str.New();
            f.WriteTo(credit, "From the extension ");
            Extensions.WriteNameToFile(thisExtension, credit);
            Hierarchy.ApplyMetadata(cm, pack, ActionIndexHeadingMdHl, credit);
        }
        else
        {
            var credit = Str.New();
            f.WriteTo(credit, "From the extension ");
            Extensions.WriteNameToFile(thisExtension, credit);
            f.WriteTo(credit, " by ");
            Extensions.WriteAuthorToFile(thisExtension, credit);
            Hierarchy.ApplyMetadata(cm, pack, ActionIndexHeadingMdHl, credit);
        }
        var subh = Str.New();
        var W = Headings.GetText(definitionArea);
        if (thisExtension is not null && !Extensions.IsStandard(thisExtension))
            f.WriteTo(subh, "Miscellaneous");
        else if (Wordings.Nonempty(W))
            RTPhrasebook.IndexDefinitionArea(cm, subh, W, 1);
        else
            f.WriteTo(subh, "New actions");
        Hierarchy.ApplyMetadata(cm, pack, ActionIndexSubheadingMdHl, subh);

        var objectPronoun = cm.Linguistics.Nonterminals.ObjectPronoun;
        var disp = Str.New();
        var tensed = ActionNameNames.Tensed(cm, an, Lcon.IsTense);
        var j = Wordings.FirstWn(tensed);
        var somethings = 0;
        while (j <= Wordings.LastWn(tensed))
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(objectPronoun, Wordings.OneWord(j)) != 0)
                PrintSomething(cm, disp, an, somethings++);
            else
                f.WriteTo(disp, "%+W ", Wordings.OneWord(j));
            j++;
        }
        if (somethings < IfActionSemantics.MaxParameters(cm, an))
            PrintSomething(cm, disp, an, somethings++);
        Hierarchy.ApplyMetadata(cm, pack, ActionDisplayNameMdHl, disp);

        WriteSharedVariableMetadata(cm, pack, an.ActionVariables);

        Hierarchy.ApplyMetadataFromIname(cm, pack, ActionCheckMdHl, RTRulebooks.IdIname(cm, an.CheckRules));
        Hierarchy.ApplyMetadataFromIname(cm, pack, ActionCarryOutMdHl, RTRulebooks.IdIname(cm, an.CarryOutRules));
        Hierarchy.ApplyMetadataFromIname(cm, pack, ActionReportMdHl, RTRulebooks.IdIname(cm, an.ReportRules));

        if (SharedVariables.SetEmpty(cm, an.ActionVariables) == 0)
        {
            var iname = Hierarchy.MakeInameIn(cm, ActionStvCreatorFnHl, pack);
            RTSharedVariables.CompileCreatorFn(cm, an.ActionVariables, iname);
            var vc = Hierarchy.MakeInameIn(cm, ActionVarcMdHl, pack);
            Emit.InameConstant(cm, vc, KValue, iname);
        }

        var save = ImperativeFunctions.Begin(cm, Sub(cm, an));
        EmitCode.Inv(cm, ReturnBip);
        EmitCode.Down(cm);
        EmitCode.Call(cm, Hierarchy.Find(cm, GenericverbsubHl));
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, RTRulebooks.IdIname(cm, an.CheckRules));
        EmitCode.ValIname(cm, KValue, RTRulebooks.IdIname(cm, an.CarryOutRules));
        EmitCode.ValIname(cm, KValue, RTRulebooks.IdIname(cm, an.ReportRules));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);

        CompileDebugActionFn(cm, an, pack);
    }

    private static void CompileDebugActionFn(CompilerModule cm, ActionName an, PackageRequest? pack)
    {
        var KValue = cm.Kinds.KValue;
        var iname = Hierarchy.DeriveInameIn(cm, DebugActionFnHl, BaseIname(cm, an), pack);
        Hierarchy.ApplyMetadataFromIname(cm, pack, DebugActionMdHl, iname);
        var save = ImperativeFunctions.Begin(cm, iname);
        var n_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("n"));
        var s_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("s"));
        var for_say_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("for_say"));

        var objectPronoun = cm.Linguistics.Nonterminals.ObjectPronoun;
        var tensed = ActionNameNames.Tensed(cm, an, Lcon.IsTense);
        int j = Wordings.FirstWn(tensed), j0 = -1, somethings = 0, clc = 0;
        while (j <= Wordings.LastWn(tensed))
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(objectPronoun, Wordings.OneWord(j)) != 0)
            {
                if (j0 >= 0)
                {
                    PrintSpaceIfNeeded(cm, ref clc);
                    var AT = Str.New();
                    PrintActionTextTo(cm, Wordings.New(j0, j - 1), Wordings.FirstWn(tensed), AT);
                    EmitCode.Inv(cm, PrintBip);
                    EmitCode.Down(cm);
                    EmitCode.ValText(cm, AT);
                    EmitCode.Up(cm);
                    j0 = -1;
                }
                PrintSpaceIfNeeded(cm, ref clc);
                EmitCode.Inv(cm, IfelseBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, EqBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, for_say_s);
                EmitCode.ValNumber(cm, 2);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, PrintBip);
                EmitCode.Down(cm);
                EmitCode.ValText(cm, Str.Literal("it"));
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                PrintNounOrSecond(cm, an, somethings++, n_s, s_s);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            else
            {
                if (j0 < 0) j0 = j;
            }
            j++;
        }
        if (j0 >= 0)
        {
            PrintSpaceIfNeeded(cm, ref clc);
            var AT = Str.New();
            PrintActionTextTo(cm, Wordings.New(j0, j - 1), Wordings.FirstWn(tensed), AT);
            EmitCode.Inv(cm, PrintBip);
            EmitCode.Down(cm);
            EmitCode.ValText(cm, AT);
            EmitCode.Up(cm);
        }
        if (somethings < IfActionSemantics.MaxParameters(cm, an))
        {
            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, NeBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, for_say_s);
            EmitCode.ValNumber(cm, 2);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            PrintSpaceIfNeeded(cm, ref clc);
            PrintNounOrSecond(cm, an, somethings++, n_s, s_s);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);
    }

    private static void PrintSpaceIfNeeded(CompilerModule cm, ref int clc)
    {
        if (clc++ > 0)
        {
            EmitCode.Inv(cm, PrintBip);
            EmitCode.Down(cm);
            EmitCode.ValText(cm, Str.Literal(" "));
            EmitCode.Up(cm);
        }
    }

    public static void PrintActionTextTo(CompilerModule cm, Wording W, int start, TextStream? OUT)
    {
        if (Wordings.FirstWn(W) == start)
        {
            cm.Foundation.WriteTo(OUT, "%W", Wordings.FirstWord(W));
            W = Wordings.TrimFirstWord(W);
            if (Wordings.Empty(W)) return;
            cm.Foundation.WriteTo(OUT, " ");
        }
        cm.Foundation.WriteTo(OUT, "%+W", W);
    }

    public static void PrintNounOrSecond(CompilerModule cm, ActionName? an, int n, InterSymbol? nS, InterSymbol? sS)
    {
        var km = cm.Kinds;
        var K = n == 0 ? IfActionSemantics.KindOfNoun(cm, an) : IfActionSemantics.KindOfSecond(cm, an);
        var var = n == 0 ? nS : sS;
        var pfn = RTKindConstructors.PrintingFnIname(cm, K);
        if (KindsBehaviour.IsObject(km, K))
            pfn = Hierarchy.Find(cm, DaNameHl);
        else
            var = InterNames.ToSymbol(Hierarchy.Find(cm, ParsedNumberHl)!);
        EmitCode.Inv(cm, Indirect1vBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, km.KValue, pfn);
        if (km.KUnderstanding is not null && Quiddity.Kinds.Kinds.Eq(K, km.KUnderstanding))
        {
            EmitCode.Inv(cm, PlusBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, TimesBip);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, 100);
            EmitCode.ValIname(cm, km.KNumber, Hierarchy.Find(cm, ConsultFromHl));
            EmitCode.Up(cm);
            EmitCode.ValIname(cm, km.KNumber, Hierarchy.Find(cm, ConsultWordsHl));
            EmitCode.Up(cm);
        }
        else
            EmitCode.ValSymbol(cm, km.KValue, var);
        EmitCode.Up(cm);
    }

    public static void PrintSomething(CompilerModule cm, TextStream? OUT, ActionName? an, int argc)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        Kind? K = null;
        f.Html.BeginSpan(OUT, Str.Literal("indexdullblue"));
        if (argc == 0) K = IfActionSemantics.KindOfNoun(cm, an);
        if (argc == 1) K = IfActionSemantics.KindOfSecond(cm, an);
        if (KindsBehaviour.IsObject(km, K)) f.WriteTo(OUT, "something");
        else if (km.KUnderstanding is not null && Quiddity.Kinds.Kinds.Eq(K, km.KUnderstanding)) f.WriteTo(OUT, "some text");
        else KindsTextual.Write(km, OUT, K);
        f.Html.EndSpan(OUT);
        f.WriteTo(OUT, " ");
    }

    public static void WriteSharedVariableMetadata(CompilerModule cm, PackageRequest? R, SharedVariableSet? set)
    {
        var f = cm.Foundation;
        foreach (var shv in set!.Variables!)
        {
            var nlv = SharedVariables.GetVariable(cm, shv)!;
            var sv = Hierarchy.PackageWithin(cm, ActionVariablesHap, R);

            Hierarchy.ApplyMetadataFromRawWording(cm, sv, ActionVarNameMdHl, nlv.Name);
            Hierarchy.ApplyMetadataFromNumber(cm, sv, ActionVarAtMdHl, (uint)Wordings.FirstWn(nlv.Name));
            if (Wordings.Nonempty(nlv.VarDocumentationSymbol))
            {
                var ixt = Str.New();
                f.WriteTo(ixt, "%+W", Wordings.OneWord(Wordings.FirstWn(nlv.VarDocumentationSymbol)));
                Hierarchy.ApplyMetadata(cm, sv, ActionVarDocumentationMdHl, ixt);
            }
            var vk = Str.New();
            KindsTextual.Write(cm.Kinds, vk, nlv.NlvKind);
            Hierarchy.ApplyMetadata(cm, sv, ActionVarKindMdHl, vk);
        }
    }
}
