// Ported from Inform 7, runtime module: Chapter 5/Rules.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using PM = Quiddity.Problems.Problems;
using static RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

/// <summary>Upstream's <c>rule_compilation_data</c>.</summary>
public sealed class RuleCompilationData
{
    public PackageRequest? RulePackage;
    public InterName? AnchorIname;
    public InterName? LocalIname;
    public InterName? ForeignIname;
    public InterName? ForeignResponseHandlerIname;
    public InterName? ShellFnAroundForeignIname;
    public Wording ItalicisedText;
    public ParseNode? WhereDeclared;
}

public sealed partial class RuntimeModule
{
    public Rule? RuleBeingCompiled; // rule_being_compiled
}

/// <summary>To compile the rules submodule (upstream's <c>RTRules::</c>).</summary>
public static partial class RTRules
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Rules.w";

    public static RuleCompilationData? NewCompilationData(CompilerModule cm, Rule? R) =>
        new()
        {
            AnchorIname = null,
            LocalIname = null,
            ForeignIname = null,
            ForeignResponseHandlerIname = null,
            ShellFnAroundForeignIname = null,
            RulePackage = null,
            ItalicisedText = Wordings.EmptyWording,
            WhereDeclared = cm.Syntax.CurrentSentence,
        };

    public static PackageRequest? Package(CompilerModule cm, Rule? R)
    {
        R!.CompilationData.RulePackage ??= Hierarchy.LocalPackageTo(cm, RulesHap,
            R.CompilationData.WhereDeclared);
        return R.CompilationData.RulePackage;
    }

    public static InterName? AnchorIname(CompilerModule cm, Rule? R)
    {
        R!.CompilationData.AnchorIname ??= Hierarchy.MakeInameIn(cm, RuleAnchorHl, Package(cm, R));
        return R.CompilationData.AnchorIname;
    }

    public static int IsLocal(CompilerModule cm, Rule? R) =>
        R!.DefnAsI7Source is not null ? 1 : 0;

    public static int IsForeign(CompilerModule cm, Rule? R) =>
        Str.Len(R!.DefnAsInterFunction) > 0 ? 1 : 0;

    public static InterName? LocalIname(CompilerModule cm, Rule? R)
    {
        if ((R!.CompilationData.LocalIname is null) && (IsLocal(cm, R) != 0))
            R.CompilationData.LocalIname = Hierarchy.MakeInameIn(cm, RuleFnHl, Package(cm, R));
        return R.CompilationData.LocalIname;
    }

    public static InterName? ForeignIname(CompilerModule cm, Rule? R)
    {
        if ((R!.CompilationData.ForeignIname is null) && (IsForeign(cm, R) != 0))
            R.CompilationData.ForeignIname =
                HierarchyLocations.FindByName(Emit.Tree(cm), R.DefnAsInterFunction);
        return R.CompilationData.ForeignIname;
    }

    public static InterName? ShellIname(CompilerModule cm, Rule? R)
    {
        if ((R!.CompilationData.ShellFnAroundForeignIname is null) && (IsForeign(cm, R) != 0))
            R.CompilationData.ShellFnAroundForeignIname =
                Hierarchy.MakeInameIn(cm, ShellFnHl, Package(cm, R));
        return R.CompilationData.ShellFnAroundForeignIname;
    }

    public static InterName? ResponseHandlerIname(CompilerModule cm, Rule? R)
    {
        if ((R!.CompilationData.ForeignResponseHandlerIname is null) && (IsForeign(cm, R) != 0))
        {
            R.CompilationData.ForeignResponseHandlerIname =
                Hierarchy.DeriveInameIn(cm, ResponderFnHl, ForeignIname(cm, R), Package(cm, R));
            Hierarchy.MakeAvailable(cm, R.CompilationData.ForeignResponseHandlerIname);
        }
        return R.CompilationData.ForeignResponseHandlerIname;
    }

    public static InterName? Iname(CompilerModule cm, Rule? R)
    {
        if (IsLocal(cm, R) != 0)
            return LocalIname(cm, R);
        if (IsForeign(cm, R) != 0)
        {
            if ((R!.ApplicabilityConstraints?.Count ?? 0) > 0)
                return ShellIname(cm, R);
            else
                return ForeignIname(cm, R);
        }
        InternalErrorException.Raise("rule is undefined and has no iname", "inform7/runtime-module/Chapter 5/Rules.w", 173);
        return null;
    }

    public static void SetItalicisedIndexText(CompilerModule cm, Rule? R, Wording W) =>
        R!.CompilationData.ItalicisedText = W;

    public static void Compile(CompilerModule cm)
    {
        foreach (var R in cm.Foundation.Memory.LoopOver<Rule>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "compile rule '%W'", R.Name);
            Sequence.Queue(cm, CompilationAgent, R, desc);
        }
    }

    public static Rule? RuleCurrentlyBeingCompiled(CompilerModule cm) => cm.Runtime.RuleBeingCompiled;

    private static IEnumerable<ApplicabilityConstraint> Constraints(Rule R)
    {
        if (R.ApplicabilityConstraints is null) yield break;
        foreach (var o in (System.Collections.IEnumerable)R.ApplicabilityConstraints)
            yield return (ApplicabilityConstraint)o;
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var R = (Rule)t!.Data!;
        cm.Runtime.RuleBeingCompiled = R;
        var P = Package(cm, R);

        // Compile the naming metadata
        {
            var W = Wordings.EmptyWording;
            var PN = Str.New();
            if (Wordings.Nonempty(R.Name))
            {
                W = R.Name;
                TranscodeText.FromText(cm, PN, W);
            }
            else if (IsLocal(cm, R) != 0)
            {
                W = Articles.RemoveThe(cm.Linguistics, Node.GetText(R.DefnAsI7Source!.At));
                TranscodeText.FromText(cm, PN, W);
            }
            else
            {
                cm.Foundation.WriteTo(PN, "%n", Iname(cm, R));
            }
            if (Wordings.Nonempty(W))
                Hierarchy.ApplyMetadataFromWording(cm, P, RuleNameMdHl, W);
            Hierarchy.ApplyMetadata(cm, P, RulePnameMdHl, PN);
            if ((R.DefnAsI7Source is not null) &&
                (Wordings.Nonempty(Node.GetText(R.DefnAsI7Source.At))))
                Hierarchy.ApplyMetadataFromNumber(cm, P, RuleAtMdHl,
                    (uint)Wordings.FirstWn(Node.GetText(R.DefnAsI7Source.At)));
            if ((R.DefnAsI7Source is not null) &&
                (Wordings.Nonempty(R.DefnAsI7Source.LogText)))
                Hierarchy.ApplyMetadataFromRawWording(cm, P, RulePreambleMdHl,
                    R.DefnAsI7Source.LogText);
        }
        // Compile the value metadata
        {
            Emit.NumericConstant(cm, AnchorIname(cm, R), 1105);
            Hierarchy.ApplyMetadataFromIname(cm, P, RuleValueMdHl, Iname(cm, R));
            foreach (var acl in Constraints(R))
            {
                var EP = Hierarchy.PackageWithin(cm, RuleApplicabilityConditionsHap, P);
                Hierarchy.ApplyMetadataFromRawWording(cm, EP, AcTextMdHl,
                    Node.GetText(acl.WhereImposed));
                Hierarchy.ApplyMetadataFromNumber(cm, EP, AcAtMdHl,
                    (uint)Wordings.FirstWn(Node.GetText(acl.WhereImposed)));
            }
        }

        if (IsLocal(cm, R) != 0)
        {
            var id = R.DefnAsI7Source!;
            var rfd = (RuleFamilyData)id.FamilySpecificData!;
            if (Wordings.Empty(rfd.ConstantName))
                Hierarchy.ApplyMetadataFromWording(cm, P, RuleNameMdHl, Node.GetText(id.At));
            R.DefnAsI7Source!.BodyOfDefn!.CompilationData.AtLeastOneCompiledFormNeeded = 1;
            cm.Syntax.CurrentSentence = R.DefnAsI7Source.At;
            var compiled = cm.Assertions.TotalPhrasesCompiled;
            CompileImperativeDefn.NotFromPhrase(cm,
                R.DefnAsI7Source.BodyOfDefn,
                ref compiled, cm.Assertions.TotalPhrasesToCompile,
                R.VariablesVisibleInDefinition, R);
            cm.Assertions.TotalPhrasesCompiled = compiled;
            R.DefnAsI7Source.BodyOfDefn.CompilationData.AtLeastOneCompiledFormNeeded = 0;

            var tm = TimedRules.GetTimingOfEvent(cm, id);
            if (tm != IFModule.NotATimedEvent)
            {
                Hierarchy.ApplyMetadataFromNumber(cm, Package(cm, R), RuleTimedMdHl, 1);
                if (tm != IFModule.NoFixedTime)
                    Hierarchy.ApplyMetadataFromNumber(cm, Package(cm, R), RuleTimedForMdHl, (uint)tm);
            }
        }
        if (IsForeign(cm, R) != 0)
        {
            if ((R.ApplicabilityConstraints?.Count ?? 0) > 0)
            {
                var shellIname = ShellIname(cm, R);
                var save = ImperativeFunctions.Begin(cm, shellIname);
                if (CompileConstraint(cm, R) == 0)
                {
                    EmitCode.Inv(cm, Primitives.ReturnBip);
                    EmitCode.Down(cm);
                    EmitCode.Call(cm, ForeignIname(cm, R));
                    EmitCode.Up(cm);
                }
                ImperativeFunctions.End(cm, save);
            }
        }

        cm.Runtime.RuleBeingCompiled = null;
    }

    public static void AnnotateTimedRulesWithUsage(CompilerModule cm)
    {
        foreach (var R in cm.Foundation.Memory.LoopOver<Rule>())
        {
            var id = R.DefnAsI7Source;
            if (id is not null)
            {
                var tm = TimedRules.GetTimingOfEvent(cm, id);
                if (tm != IFModule.NotATimedEvent)
                {
                    var L = TimedRules.GetUsesAsEvent(cm, id);
                    if (L is null) continue;
                    foreach (var o in (System.Collections.IEnumerable)L)
                    {
                        var p = (ParseNode)o;
                        var TP = Hierarchy.PackageWithin(cm, TimedRuleTriggerHap, Package(cm, R));
                        Hierarchy.ApplyMetadataFromNumber(cm, TP, RuleUsedAtMdHl,
                            (uint)Wordings.FirstWn(Node.GetText(p)));
                    }
                }
            }
        }
    }

    public static int CompileConstraint(CompilerModule cm, Rule? R)
    {
        if (R is not null)
        {
            foreach (var acl in Constraints(R))
            {
                cm.Syntax.CurrentSentence = acl.WhereImposed;
                if (Wordings.Nonempty(acl.TextOfCondition))
                {
                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    if (acl.SenseOfApplicability != 0)
                    {
                        EmitCode.Inv(cm, Primitives.NotBip);
                        EmitCode.Down(cm);
                    }
                    if (Wordings.Nonempty(acl.TextOfCondition) == false)
                    {
                        EmitCode.ValTrue(cm);
                    }
                    else
                    {
                        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SCondition, acl.TextOfCondition) != 0)
                        {
                            var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                            Dash.CheckCondition(cm, spec);
                            CompileValues.ToCodeValOfKind(cm, spec, cm.Kinds.KTruthState);
                        }
                        else
                        {
                            PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                            PM.QuoteWording(cm.Problems, 2, acl.TextOfCondition);
                            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                                new Sigil("PM_BadRuleConstraint", SectionFile, 372));
                            PM.IssueProblemSegment(cm.Problems,
                                "In %1, you placed a constraint '%2' on a rule, but this isn't " +
                                "a condition I can understand.");
                            PM.IssueProblemEnd(cm.Problems);
                            EmitCode.ValNumber(cm, 1);
                        }
                    }
                    if (acl.SenseOfApplicability != 0)
                    {
                        EmitCode.Up(cm);
                    }
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                }
                EmitCode.Inv(cm, Primitives.ReturnBip);
                EmitCode.Down(cm);
                if (acl.SubstitutedRule is not null)
                {
                    var subbed = Iname(cm, acl.SubstitutedRule);
                    EmitCode.Call(cm, subbed);
                }
                else
                {
                    EmitCode.ValNumber(cm, 0);
                }
                EmitCode.Up(cm);
                if (Wordings.Nonempty(acl.TextOfCondition))
                {
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
                else
                {
                    return 1;
                }
            }
        }
        return 0;
    }

    private static void ActionTestHead(CompilerModule cm, IdRuntimeContextData phrcd, ref int tests, bool actorless)
    {
        EmitCode.Inv(cm, Primitives.IfelseBip);
        EmitCode.Down(cm);
        if (actorless)
            RTActionPatterns.CompilePatternMatchActorless(cm, ActionRules.GetAp(cm, phrcd));
        else
            RTActionPatterns.CompilePatternMatch(cm, ActionRules.GetAp(cm, phrcd));
        EmitCode.Code(cm);
        EmitCode.Down(cm);

        tests++;
        if (ActionPatterns.InvolvesActions(cm, ActionRules.GetAp(cm, phrcd)) != 0)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, SelfHl));
            EmitCode.ValIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, NounHl));
            EmitCode.Up(cm);
        }
    }

    public static int CompileTestHead(CompilerModule cm, IdBody? idb, Rule? R)
    {
        var identifier = CompileImperativeDefn.Iname(cm, idb);
        var phrcd = idb!.RuntimeContextData;

        if (CompileConstraint(cm, R) == 1) return 1;

        var tests = 0;

        if (PluginCalls.CompileTestHead(cm, idb, R, ref tests) == 0)
        {
            if (ActionRules.GetAp(cm, phrcd) is not null)
                ActionTestHead(cm, phrcd, ref tests, true);
        }
        if (Wordings.Nonempty(phrcd.ActivityContext))
        {
            EmitCode.Inv(cm, Primitives.IfelseBip);
            EmitCode.Down(cm);
            var avl = phrcd.Avl;
            if (avl is not null)
            {
                int negateMe = 0, downs = 0;
                if (avl.ACLParity == 0) negateMe = 1;
                if (negateMe != 0) { EmitCode.Inv(cm, Primitives.NotBip); EmitCode.Down(cm); downs++; }

                var cl = 0;
                for (var k = avl; k is not null; k = k.Next) cl++;

                var ncl = 0;
                while (avl is not null)
                {
                    if (++ncl < cl)
                    {
                        EmitCode.Inv(cm, Primitives.OrBip);
                        EmitCode.Down(cm);
                        downs++;
                    }
                    if (avl.Activity is not null)
                    {
                        EmitCode.Call(cm, Hierarchy.Find(cm, TestactivityHl));
                        EmitCode.Down(cm);
                        EmitCode.ValIname(cm, cm.Kinds.KValue, avl.Activity.CompilationData.ValueIname);
                        if (avl.ActingOn is not null)
                        {
                            if (Specifications.IsDescription(cm, avl.ActingOn) != 0)
                            {
                                EmitCode.ValIname(cm, cm.Kinds.KValue,
                                    Deferrals.FunctionToTestDescription(cm, avl.ActingOn));
                            }
                            else
                            {
                                EmitCode.ValNumber(cm, 0);
                                CompileValues.ToCodeVal(cm, avl.ActingOn);
                            }
                        }
                        EmitCode.Up(cm);
                    }
                    else
                    {
                        CompileValues.ToCodeVal(cm, avl.OnlyWhen);
                    }
                    avl = avl.Next;
                }

                while (downs > 0) { EmitCode.Up(cm); downs--; }
            }
            else
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_BadWhenWhile", SectionFile, 572),
                    "I don't understand the 'when/while' clause",
                    "which should name activities or conditions.");
                EmitCode.ValFalse(cm);
            }
            EmitCode.Code(cm);
            EmitCode.Down(cm);

            RTActivities.AnnotateListForCrossReferences(cm, avl, idb);
            tests++;
        }

        if ((tests > 0) || (idb.CompilationData.CompileWithRunTimeDebugging != 0))
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, DebugRulesHl));
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, DbRuleHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KValue, identifier);
            EmitCode.ValNumber(cm, (uint)idb.AllocationId);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        return 0;
    }

    private static void FailureTail(CompilerModule cm, InterName? identifier, IdBody idb, uint failureCode)
    {
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.GtBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, DebugRulesHl));
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Call(cm, Hierarchy.Find(cm, DbRuleHl));
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, identifier);
        EmitCode.ValNumber(cm, (uint)idb.AllocationId);
        EmitCode.ValNumber(cm, failureCode);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    public static void CompileTestTail(CompilerModule cm, IdBody? idb, Rule? R)
    {
        var identifier = CompileImperativeDefn.Iname(cm, idb);
        var phrcd = idb!.RuntimeContextData;
        var rb = RuleFamily.GetRulebook(cm, idb.HeadOfDefn);
        if (rb is not null) RTRulebooks.CompileDefaultOutcome(cm, Rulebooks.GetOutcomes(cm, rb));
        if (Wordings.Nonempty(phrcd.ActivityContext))
            FailureTail(cm, identifier, idb, 4);
        if (PluginCalls.CompileTestTail(cm, idb, R) == 0)
        {
            if (ActionRules.GetAp(cm, phrcd) is not null)
                FailureTail(cm, identifier, idb, 2);
        }
    }

    public static int ActionsCompileTestHead(CompilerModule cm, IdBody? idb, Rule? R, ref int tests)
    {
        var phrcd = idb!.RuntimeContextData;
        if (Scenes.GetRcdSpec(cm, phrcd) is not null)
        {
            EmitCode.Inv(cm, Primitives.IfelseBip);
            EmitCode.Down(cm);
            RTScenes.CompileDuringClause(cm, Scenes.GetRcdSpec(cm, phrcd));
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            tests++;
        }
        if (ActionRules.GetAp(cm, phrcd) is not null)
        {
            ActionTestHead(cm, phrcd, ref tests, ActionRules.GetNeverTestActor(cm, phrcd) != 0);
        }
        else if (ActionRules.GetAlwaysTestActor(cm, phrcd) != 0)
        {
            EmitCode.Inv(cm, Primitives.IfelseBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, ActorHl));
            EmitCode.ValIname(cm, cm.Kinds.KObject, Hierarchy.Find(cm, PlayerHl));
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            tests++;
        }
        return 1;
    }

    public static int ActionsCompileTestTail(CompilerModule cm, IdBody? idb, Rule? R)
    {
        var identifier = CompileImperativeDefn.Iname(cm, idb);
        var phrcd = idb!.RuntimeContextData;
        if (ActionRules.GetAp(cm, phrcd) is not null)
            FailureTail(cm, identifier, idb, 2);
        else if (ActionRules.GetAlwaysTestActor(cm, phrcd) != 0)
            FailureTail(cm, identifier, idb, 3);
        if (Scenes.GetRcdSpec(cm, phrcd) is not null)
            FailureTail(cm, identifier, idb, 1);
        return 1;
    }
}
