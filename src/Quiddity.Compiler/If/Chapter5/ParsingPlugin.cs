// Ported from Inform 7, if module: Chapter 5/Parsing Plugin.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>parsing_data</c>.</summary>
public sealed class ParsingData : Allocated
{
    public CommandGrammar? UnderstandAsThisSubject;
    public ParsingCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int ConstantCommandGrammarAnnot = 127; // constant_command_grammar_ANNOT

    public NonlocalVariable? RealLocationVar; // real_location_VAR
    public NonlocalVariable? ActorLocationVar; // actor_location_VAR
    public NonlocalVariable? InterNounVar; // Inter_noun_VAR
    public NonlocalVariable? InterSecondNounVar; // Inter_second_noun_VAR
    public NonlocalVariable? InterActorVar; // Inter_actor_VAR
    public Property? PName; // P_name
}

public sealed partial class IFNonterminals
{
    private int NotableParsingVariablesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = rp[1]; break;
            case 1: x = 1; break;
            case 2: x = 2; break;
            case 3: x = 3; break;
            case 4: x = 4; break;
            case 5: x = 5; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class ParsingPlugin
{
    public static void Start(CompilerModule cm)
    {
        NodesAndAnnotations(cm);

        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
        PluginCalls.Plug(cm, CoreModule.MakeSpecialMeaningsPlug, (Func<CompilerModule, int>)Understand.MakeSpecialMeanings);
        PluginCalls.Plug(cm, CoreModule.CompareConstantPlug,
            (CompareConstantFn)CompareCONSTANT);
        PluginCalls.Plug(cm, CoreModule.NewVariableNotifyPlug,
            (Func<CompilerModule, NonlocalVariable?, int>)NewVariableNotify);
        PluginCalls.Plug(cm, CoreModule.NewSubjectNotifyPlug,
            (Func<CompilerModule, InferenceSubject?, int>)NewSubjectNotify);
        PluginCalls.Plug(cm, CoreModule.NewPermissionNotifyPlug,
            (Func<CompilerModule, PropertyPermission?, int>)Visibility.NewPermissionNotify);
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug, (Func<CompilerModule, int, int>)CompleteModel);

        RTLiteralPatterns.EnableParsing(cm);
        RTKindConstructors.EnableParsing(cm);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.TablesCseq)
        {
            Sequence.Bench(cm, sequenceTimer, "Understand__traverse", Understand.Traverse);
        }
        if (stage == CoreModule.Inter2Cseq)
        {
            Sequence.Bench(cm, sequenceTimer, "CommandGrammars__prepare", CommandGrammars.Prepare);
            Sequence.Bench(cm, sequenceTimer, "KindGPRs__number", KindGPRs.Number);
            Sequence.Bench(cm, sequenceTimer, "KindGPRs__truth_state", KindGPRs.TruthState);
            Sequence.Bench(cm, sequenceTimer, "KindGPRs__time", KindGPRs.Time);
            if (debugging != 0)
            {
                Sequence.Bench(cm, sequenceTimer, "RTTestCommand__compile", RTTestCommand.Compile);
            }
        }
        if (stage == CoreModule.Inter4Cseq)
        {
            Sequence.Bench(cm, sequenceTimer, "CommandGrammars__prepare", CommandGrammars.Prepare);
            Sequence.Bench(cm, sequenceTimer, "RTCommandGrammarLines__MistakeActionSub", RTCommandGrammarLines.MistakeActionSub);
            Sequence.Bench(cm, sequenceTimer, "RTCommandGrammars__compile_all", RTCommandGrammars.CompileAll);
        }
        return 0;
    }

    public static ParsingData? NewData(CompilerModule cm, InferenceSubject? subj)
    {
        var pd = cm.Foundation.Memory.Create<ParsingData>();
        pd.UnderstandAsThisSubject = null;
        pd.CompilationData = Name.NewCompilationData(cm, subj)!;
        return pd;
    }

    public static int NewSubjectNotify(CompilerModule cm, InferenceSubject? subj)
    {
        subj!.AdditionalDataForFeatures[cm.If.ParsingFeature!.AllocationId] = NewData(cm, subj);
        return 0;
    }

    // The shape of a COMPARE_CONSTANT_PLUG function, whose int * result is by reference.
    private delegate int CompareConstantFn(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv);

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv)
    {
        var K = AssertionsNodeAnnotations.KindOfValue.Get(spec1!);
        if (Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KUnderstanding))
        {
            if (RvalueToCommandGrammar(cm, spec1) == RvalueToCommandGrammar(cm, spec2))
            {
                rv = 1;
            }
            rv = 0;
            return 1;
        }
        return 0;
    }

    public static ParseNode? RvalueFromCommandGrammar(CompilerModule cm, CommandGrammar? val)
    {
        var spec = Node.New(cm.Syntax, (uint)CoreModule.ConstantNt);
        AssertionsNodeAnnotations.KindOfValue.Set(spec, cm.Kinds.KUnderstanding);
        AssertionsNodeAnnotations.ConstantCommandGrammar.Set(spec, val);
        return spec;
    }

    public static CommandGrammar? RvalueToCommandGrammar(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) return null;
        return AssertionsNodeAnnotations.ConstantCommandGrammar.Get(spec);
    }

    public static int NewVariableNotify(CompilerModule cm, NonlocalVariable? var)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableParsingVariables, var!.Name) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0:
                    if (Quiddity.Kinds.Kinds.Eq((Kind?)cm.Words.Nonterminals.MostRecentResultP,
                        NonlocalVariables.Kind(cm, var)))
                    {
                        RTVariables.UnderstoodVariable(cm, var);
                        NonlocalVariables.AllowToBeZero(cm, var);
                    }
                    break;
                case 1: cm.If.InterNounVar = var; break;
                case 2: cm.If.RealLocationVar = var; break;
                case 3: cm.If.ActorLocationVar = var; break;
                case 4: cm.If.InterSecondNounVar = var; break;
                case 5: cm.If.InterActorVar = var; break;
            }
        }
        return 0;
    }

    public static Property? NameProperty(CompilerModule cm)
    {
        if (cm.If.PName is null)
        {
            cm.If.PName = ValueProperties.NewNameless(cm, Str.Literal("name"), cm.Kinds.KText);
            Hierarchy.MakeAvailable(cm, RTProperties.Iname(cm, cm.If.PName));
        }
        return cm.If.PName;
    }

    public static int CompleteModel(CompilerModule cm, int stage)
    {
        if (stage == KnowledgeModule.WorldStageV)
        {
            var PParseName = ValueProperties.NewNameless(cm, Str.Literal("parse_name"), cm.Kinds.KValue);

            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
            {
                var subj = Instances.AsSubject(cm, I);
                // Assert the I6 name property
                if (Naming.ObjectIsPrivatelyNamed(cm, I) == 0)
                {
                    var fromKind = 0;
                    var K = Instances.ToKind(cm, I);
                    var W = Instances.GetNameInPlay(cm, I, 0);
                    if (Wordings.Empty(W))
                        W = KindsBehaviour.GetNameInPlay(cm.Kinds, K, false,
                            Quiddity.Supervisor.Projects.GetLanguageOfPlay(Task.Project(cm)));
                    var PW = Instances.GetNameInPlay(cm, I, 1);
                    if (Wordings.Empty(PW))
                    {
                        fromKind = 1;
                        PW = KindsBehaviour.GetNameInPlay(cm.Kinds, K, true,
                            Quiddity.Supervisor.Projects.GetLanguageOfPlay(Task.Project(cm)));
                    }
                    ValueProperties.Assert(cm, NameProperty(cm), Instances.AsSubject(cm, I),
                        Name.NamePropertyArray(cm, I, W, PW, fromKind), Certainty.CertainCe);
                }
                AssertParseName(cm, PParseName, subj);
            }

            foreach (var K in Quiddity.Kinds.Kinds.LoopOverBaseKinds(cm.Kinds))
                if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                {
                    var subj = KindSubjects.FromKind(cm, K);
                    AssertParseName(cm, PParseName, subj);
                }
        }
        return 0;
    }

    // Upstream's paragraph "Assert the I6 parse-name property".
    private static void AssertParseName(CompilerModule cm, Property? PParseName, InferenceSubject? subj)
    {
        var S = ParseName.CompileIfNeeded(cm, subj);
        if (S is not null)
            ValueProperties.Assert(cm, PParseName, subj, Rvalues.FromIname(cm, S), Certainty.CertainCe);
    }

    public static void NodesAndAnnotations(CompilerModule cm)
    {
        Annotations.DeclareType(cm.Syntax, IFModule.ConstantCommandGrammarAnnot,
            (output, p) => WriteConstantGrammarVerbANNOT(cm, output, p));
        Annotations.Allow(cm.Syntax, (uint)CoreModule.ConstantNt, IFModule.ConstantCommandGrammarAnnot);
    }

    public static void WriteConstantGrammarVerbANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var cg = AssertionsNodeAnnotations.ConstantCommandGrammar.Get(p!);
        if (cg is not null)
            cm.Foundation.WriteTo(OUT, " {command grammar: CG%d}", cg.AllocationId);
    }
}
