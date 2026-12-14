// Ported from Inform 7, runtime module: Chapter 5/Adjectives.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Building.Primitives;
using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;
using static Quiddity.Calculus.BinaryPredicateFamilies;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>adjective_compilation_data</c>.</summary>
public sealed class AdjectiveCompilationData
{
    public InterName? AdaptivePrintingFnIname;
    public PackageRequest? AphPackage;
    public List<AdjectiveInameHolder>?[] HeldInames = new List<AdjectiveInameHolder>?[4];
    public Wording IndexWording;
}

/// <summary>Upstream's <c>measurement_compilation_data</c>.</summary>
public sealed class MeasurementCompilationData
{
    public InterName? MdefIname;
    public int PropertySchemaWritten;
}

/// <summary>Upstream's <c>adjective_iname_holder</c>.</summary>
public sealed class AdjectiveInameHolder : Allocated
{
    public Kind? WeakenedDomain;
    public InterName? TaskFnIname;
}

/// <summary>Compiling adjectives (upstream's <c>RTAdjectives::</c>).</summary>
public static partial class RTAdjectives
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Adjectives.w";

    /// <summary>Upstream's <c>adj->adjective_compilation</c>.</summary>
    private static AdjectiveCompilationData Data(Adjective? adj) =>
        (AdjectiveCompilationData)adj!.AdjectiveCompilation!;

    public static void InitialiseCompilationData(CompilerModule cm, Adjective? adj, Wording W)
    {
        var acd = adj!.AdjectiveCompilation as AdjectiveCompilationData ?? new AdjectiveCompilationData();
        adj.AdjectiveCompilation = acd;
        acd.AphPackage = Hierarchy.LocalPackage(cm, AdjectivesHap);
        acd.AdaptivePrintingFnIname = Hierarchy.MakeInameIn(cm, AdjectiveHl, acd.AphPackage);
        for (var i = 1; i <= NoAtomTasks; i++)
            acd.HeldInames[i] = [];
        acd.IndexWording = W;
    }

    public static InterName? TaskFnIname(CompilerModule cm, Adjective? adj, int task, Kind? K)
    {
        var weakK = Quiddity.Kinds.Kinds.Weaken(cm.Kinds, K, cm.Kinds.KObject);
        var held = Data(adj).HeldInames[task]!;
        foreach (var h in held)
            if (Quiddity.Kinds.Kinds.Eq(weakK, h.WeakenedDomain))
                return h.TaskFnIname;
        var aih = cm.Foundation.Memory.Create<AdjectiveInameHolder>();
        aih.WeakenedDomain = weakK;
        var PR = Hierarchy.PackageWithin(cm, AdjectiveTasksHap, Data(adj).AphPackage);
        aih.TaskFnIname = Hierarchy.MakeInameIn(cm, TaskFnHl, PR);
        held.Add(aih);
        return aih.TaskFnIname;
    }

    public static InterName? GuessATestFunction(CompilerModule cm, Adjective? adj)
    {
        if (AdjectiveAmbiguity.SchemaForTask(cm, adj, null, TestAtomTask) is null)
        {
            var am = AdjectiveAmbiguity.FirstMeaning(cm, adj);
            if (am is null) return null;
            var amKind = AdjectiveMeaningDomains.GetKind(cm, am);
            if (amKind is null) return null;
            return TaskFnIname(cm, adj, TestAtomTask, amKind);
        }
        return TaskFnIname(cm, adj, TestAtomTask, cm.Kinds.KObject);
    }

    public static void Compile(CompilerModule cm)
    {
        AdjectiveMeaningDomains.DetermineAll(cm);
        foreach (var adj in cm.Foundation.Memory.LoopOver<Adjective>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "adjective ");
            Adjectives.Write(cm.Linguistics, desc, adj);
            Sequence.Queue(cm, CompilationAgent, adj, desc);
        }
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var adj = (Adjective)t!.Data!;
        var meanings = AdjectiveAmbiguity.Data(adj);
        for (var T = 1; T <= NoAtomTasks; T++)
        {
            foreach (var am in meanings.InDefnOrder!)
                am.HasBeenCompiledInSupportFunction = 0;
            foreach (var am in meanings.InDefnOrder!)
            {
                if (am.HasBeenCompiledInSupportFunction != 0 ||
                    AdjectiveMeanings.CanGenerateInSupportFunction(cm, am, T) == 0)
                    continue;
                var K = AdjectiveMeaningDomains.GetKind(cm, am);
                if (K is not null) CompileSupportFunction(cm, adj, T, K);
            }
        }
        CompileAdaptivePrintingFn(cm, adj);
        Hierarchy.ApplyMetadataFromRawWording(cm, Data(adj).AphPackage, AdjectiveTextMdHl, Data(adj).IndexWording);
        var ENTRY = Str.New();
        var ac = meanings.InPrecedenceOrder!.Count;
        var nc = ac;
        foreach (var am in meanings.InPrecedenceOrder!)
        {
            ac--;
            if (nc > 1) cm.Foundation.WriteTo(ENTRY, "%d. ", nc - ac);
            Print(cm, ENTRY, am);
            if (ac >= 1) cm.Foundation.WriteTo(ENTRY, "; ");
        }
        Hierarchy.ApplyMetadata(cm, Data(adj).AphPackage, AdjectiveIndexMdHl, ENTRY);
    }

    private static void CompileSupportFunction(CompilerModule cm, Adjective adj, int T, Kind K)
    {
        var f = cm.Foundation;
        var W = Adjectives.GetNominativeSingular(cm.Linguistics, adj);
        f.LogIf(ValuesModule.VariableCreationsDa,
            "Compiling support code for %W applying to %u, task %d\n", W, K, T);

        var iname = TaskFnIname(cm, adj, T, K);
        var save = ImperativeFunctions.Begin(cm, iname);
        var meanings = AdjectiveAmbiguity.Data(adj);
        {
            var addK = cm.Kinds.KNumber;
            foreach (var am in meanings.InPrecedenceOrder!)
                if (AdjectivesByInterFunction.IsByInterFunction(cm, am) == 0 &&
                    AdjectiveMeaningDomains.WeakMatch(cm, K, am) != 0)
                    addK = K;

            var frame0 = Frames.CurrentStackFrame(cm);
            Frames.EnableIt(cm, frame0, Wordings.EmptyWording, addK);
            Frames.EnableIts(cm, frame0);
        }

        var C = Str.New();
        f.WriteTo(C, "meaning of \"");
        if (Wordings.Nonempty(W)) f.WriteTo(C, "%~W", W);
        else f.WriteTo(C, "<nameless>");
        f.WriteTo(C, "\"");
        EmitCode.Comment(cm, C);

        if (f.Errors.ProblemCount == 0)
        {
            var itLv = LocalVariables.ItVariable(cm);
            var it_s = LocalVariables.Declare(cm, itLv);
            var frame = Frames.CurrentStackFrame(cm);
            foreach (var am in meanings.InPrecedenceOrder!)
                if (AdjectiveMeanings.CanGenerateInSupportFunction(cm, am, T) != 0 &&
                    AdjectiveMeaningDomains.WeakMatch(cm, K, am) != 0)
                {
                    cm.Syntax.CurrentSentence = am.DefinedAt;
                    EmitCode.Inv(cm, IfBip);
                    EmitCode.Down(cm);
                    InferenceSubjects.EmitElementOfCondition(cm, AdjectiveMeaningDomains.GetSubject(cm, am), it_s);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, ReturnBip);
                    EmitCode.Down(cm);
                    if (am.NegatedFrom is not null && T == TestAtomTask)
                    {
                        EmitCode.Inv(cm, NotBip);
                        EmitCode.Down(cm);
                    }
                    AdjectiveMeanings.GenerateInSupportFunction(cm, am, T, frame);
                    if (am.NegatedFrom is not null && T == TestAtomTask)
                        EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
        }
        EmitCode.Rfalse(cm);

        ImperativeFunctions.End(cm, save);
    }

    public static void Print(CompilerModule cm, TextStream? OUT, AdjectiveMeaning? am)
    {
        var f = cm.Foundation;
        if (am!.Domain.DomainInfs is not null)
            f.WriteTo(OUT, "(of </i>%+W<i>) ", InferenceSubjects.GetNameText(cm, am.Domain.DomainInfs));
        if (am.NegatedFrom is not null)
        {
            var W = Adjectives.GetNominativeSingular(cm.Linguistics, am.NegatedFrom.OwningAdjective!);
            f.WriteTo(OUT, " opposite of </i>%+W<i>", W);
        }
        else
        {
            if (AdjectiveMeanings.NonstandardIndexEntry(cm, OUT, am) == 0 &&
                Wordings.Nonempty(am.IndexingText))
                f.WriteTo(OUT, "%+W", am.IndexingText);
        }
        if (Wordings.Nonempty(am.IndexingText))
            IndexLink(cm, OUT, Wordings.FirstWn(am.IndexingText));
    }

    /// <summary>
    /// Upstream's <c>IndexUtilities::link</c>, as the index module carries it out
    /// inside <c>inform7</c>: a link to the source text of a word.
    /// </summary>
    internal static void IndexLink(CompilerModule cm, TextStream? OUT, int wn)
    {
        var sl = cm.Words.Lexer.WordLocation(wn);
        var E = cm.Index.ExtensionOfSource?.Invoke(sl.FileOfOrigin);
        if (E is not null)
        {
            if (E.IsStandard == false)
            {
                cm.Foundation.WriteTo(OUT, "&nbsp;");
                E.BeginLink(OUT);
                cm.Foundation.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/Revealext.png");
                E.EndLink(OUT);
            }
            return;
        }
        cm.Html.SourceLinks.Link(OUT, sl, true);
    }

    public static void CompileAdaptivePrintingFn(CompilerModule cm, Adjective? adj)
    {
        var lop = Projects.GetLanguageOfPlay(Task.Project(cm));
        if (lop == DefaultLanguage.Get(cm.Inflections, null)) return;
        var PW = Clusters.GetFormGeneral(cm.Inflections, adj!.AdjectiveNames, lop, 1, -1);
        if (Wordings.Empty(PW)) return;

        var KValue = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, Data(adj).AdaptivePrintingFnIname);
        var o_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("o"));
        var force_plural_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("force_plural"));
        var gna_s = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("gna"));

        EmitCode.Inv(cm, IfelseBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, o_s);
        EmitCode.ValNothing(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, gna_s);
        EmitCode.ValNumber(cm, 6);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, gna_s);
        EmitCode.Call(cm, Hierarchy.Find(cm, GetgnaofobjectHl));
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, o_s);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, force_plural_s);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, IfelseBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, NeBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, PriorNamedListGenderHl));
        EmitCode.ValNumber(cm, unchecked((uint)-1));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, gna_s);
        EmitCode.Inv(cm, PlusBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, 3);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, PriorNamedListGenderHl));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, gna_s);
        EmitCode.ValNumber(cm, 3);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, gna_s);
        EmitCode.Inv(cm, ModuloBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, gna_s);
        EmitCode.ValNumber(cm, 6);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, SwitchBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, gna_s);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        for (var gna = 0; gna < 6; gna++)
        {
            EmitCode.Inv(cm, CaseBip);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, (uint)gna);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, PrintBip);
            EmitCode.Down(cm);
            var T = Str.New();
            int numberSought = 1, genderSought = Lcon.NeuterGender;
            if (gna % 3 == 0) genderSought = Lcon.MasculineGender;
            if (gna % 3 == 1) genderSought = Lcon.FeminineGender;
            if (gna >= 3) numberSought = 2;
            var AW = Clusters.GetFormGeneral(cm.Inflections, adj.AdjectiveNames, lop, numberSought, genderSought);
            if (Wordings.Nonempty(AW)) cm.Foundation.WriteTo(T, "%W", AW);
            else cm.Foundation.WriteTo(T, "%W", PW);
            EmitCode.ValText(cm, T);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        ImperativeFunctions.End(cm, save);
    }

    public static void Invoke(CompilerModule cm, Adjective? adj)
    {
        var KValue = cm.Kinds.KValue;
        EmitCode.Call(cm, Data(adj).AdaptivePrintingFnIname);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, PriorNamedNounHl));
        EmitCode.Inv(cm, GeBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, PriorNamedListHl));
        EmitCode.ValNumber(cm, 2);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, Say_PHl));
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
    }

    public static void MakeAdjectivePhrasePackage(CompilerModule cm, IdBody? idb)
    {
        if (CompileImperativeDefn.Iname(cm, idb) is null)
        {
            var R = Hierarchy.LocalPackageTo(cm, AdjectivePhrasesHap, idb!.HeadOfDefn!.At);
            CompileImperativeDefn.SetIname(cm, idb, Hierarchy.MakeInameIn(cm, DefinitionFnHl, R));
        }
    }

    public static void SetSchemasForRawInterCondition(CompilerModule cm, AdjectiveMeaning? am, int wn)
    {
        var sch = AdjectiveMeanings.MakeSchema(cm, am, TestAtomTask);
        cm.Words.Word.Dequote(wn);
        Schemas.Modify(cm.Calculus, sch!, "(%N)", wn);
    }

    public static void SetSchemasForRawInterFunction(CompilerModule cm, AdjectiveMeaning? am, Wording RW, int setting)
    {
        var wn = Wordings.FirstWn(RW);
        cm.Words.Word.Dequote(wn);
        if (setting != 0)
        {
            var sch = AdjectiveMeanings.MakeSchema(cm, am, TestAtomTask);
            Schemas.Modify(cm.Calculus, sch!, "*=-(%N(*1, -1))", wn);
            AdjectiveMeanings.PerformTaskViaFunction(cm, am, TestAtomTask);
            sch = AdjectiveMeanings.MakeSchema(cm, am, NowAtomTrueTask);
            Schemas.Modify(cm.Calculus, sch!, "*=-(%N(*1, true))", wn);
            AdjectiveMeanings.PerformTaskViaFunction(cm, am, NowAtomTrueTask);
            sch = AdjectiveMeanings.MakeSchema(cm, am, NowAtomFalseTask);
            Schemas.Modify(cm.Calculus, sch!, "*=-(%N(*1, false))", wn);
            AdjectiveMeanings.PerformTaskViaFunction(cm, am, NowAtomFalseTask);
        }
        else
        {
            var sch = AdjectiveMeanings.MakeSchema(cm, am, TestAtomTask);
            Schemas.Modify(cm.Calculus, sch!, "*=-(%N(*1))", wn);
            AdjectiveMeanings.PerformTaskViaFunction(cm, am, TestAtomTask);
        }
    }

    public static void SetSchemasForI7Phrase(CompilerModule cm, AdjectiveMeaning? am, IdBody? idb)
    {
        MakeAdjectivePhrasePackage(cm, idb);
        var sch = AdjectiveMeanings.MakeSchema(cm, am, TestAtomTask);
        Schemas.Modify(cm.Calculus, sch!, "(%n(*1))", CompileImperativeDefn.Iname(cm, idb));
    }

    public static int SupportForI7Condition(CompilerModule cm, AdjectiveMeaningFamily? family, AdjectiveMeaning? am, int T, int emitFlag, StackFrame? frame)
    {
        var def = (Definition)am!.FamilySpecificData!;
        switch (T)
        {
            case TestAtomTask:
                if (emitFlag != 0)
                {
                    Frames.AliasIt(cm, frame, def.DomainCalling);

                    if (Wordings.Nonempty(def.ConditionToMatch))
                    {
                        cm.Syntax.CurrentSentence = def.Node;
                        ParseNode? spec = null;
                        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SCondition, def.ConditionToMatch) != 0)
                            spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                        if (spec is null || Dash.ValidateConditionalClause(cm, spec) == 0)
                        {
                            cm.Foundation.Log("Error on: %W = $T", def.ConditionToMatch, spec);
                            StandardProblems.DefinitionProblem(cm.Problems, Task.SyntaxTree(cm),
                                new Sigil("PM_DefinitionBadCondition", SectionFile, 496),
                                def.Node,
                                "that condition makes no sense to me",
                                "although the preamble to the definition was properly " +
                                "written. There must be something wrong after 'if'.");
                        }
                        else
                        {
                            if (def.Format == -1)
                            {
                                EmitCode.Inv(cm, NotBip);
                                EmitCode.Down(cm);
                            }
                            CompileValues.ToCodeValOfKind(cm, spec, cm.Kinds.KNumber);
                            if (def.Format == -1)
                                EmitCode.Up(cm);
                        }
                    }

                    Frames.AliasIt(cm, frame, Wordings.EmptyWording);
                }
                return 1;
        }
        return 0;
    }

    public static MeasurementCompilationData? NewMeasurementCompilationData(CompilerModule cm, MeasurementDefinition? mdef)
    {
        var P = Hierarchy.LocalPackage(cm, MeasurementsHap);
        return new MeasurementCompilationData
        {
            MdefIname = Hierarchy.MakeInameIn(cm, MeasurementFnHl, P),
            PropertySchemaWritten = 0,
        };
    }

    public static void MakeMdefTestSchema(CompilerModule cm, MeasurementDefinition? mdef, int T)
    {
        if (mdef!.CompilationData.PropertySchemaWritten == 0 && T == TestAtomTask)
        {
            var sch = AdjectiveMeanings.MakeSchema(cm, mdef.HeadwordAsAdjective, TestAtomTask);
            Schemas.Modify(cm.Calculus, sch!, "%n(*1)", mdef.CompilationData.MdefIname);
            mdef.CompilationData.PropertySchemaWritten = 1;
        }
    }

    public static void CompileMdefTestFunctions(CompilerModule cm)
    {
        foreach (var mdef in cm.Foundation.Memory.LoopOver<MeasurementDefinition>())
            if (mdef.CompilationData.PropertySchemaWritten != 0)
            {
                var desc = Str.New();
                cm.Foundation.WriteTo(desc, "measurement definition for '%W'", mdef.Headword);
                Sequence.Queue(cm, MdefCompilationAgent, mdef, desc);
            }
    }

    public static void MdefCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var mdef = (MeasurementDefinition)t!.Data!;
        var save = ImperativeFunctions.Begin(cm, mdef.CompilationData.MdefIname);
        var lv = LocalVariables.NewCallParameter(cm, Frames.CurrentStackFrame(cm), Wordings.EmptyWording,
            AdjectiveMeaningDomains.GetKind(cm, mdef.HeadwordAsAdjective));
        var var = Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, lv);
        var evaluatedProp = Lvalues.NewPROPERTYVALUE(cm, Rvalues.FromProperty(cm, mdef.Prop), var);
        ParseNode? val = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SLiteral, mdef.RegionThresholdText) != 0)
            val = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        else InternalErrorException.Raise("literal unreadable", "inform7/runtime-module/Chapter 5/Adjectives.w", 572);
        var prop = Atoms.BinaryPredicateNew(
            Measurements.WeakComparisonBp(cm, mdef.RegionShape),
            Terms.NewConstant(evaluatedProp),
            Terms.NewConstant(val));
        if (TypecheckPropositions.TypeCheck(cm.Calculus, prop,
                TypecheckPropositions.TcProblemReporting(mdef.RegionThresholdText,
                    "be giving the boundary of the definition")) == Quiddity.Kinds.Kinds.AlwaysMatch)
        {
            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            CompilePropositions.ToTestAsCondition(cm, null, prop);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Rtrue(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Rfalse(cm);
        ImperativeFunctions.End(cm, save);
    }
}
