// Ported from Inform 7, assertions module: Chapter 6/Rules.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;
using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>rule_response</c>.</summary>
public sealed class RuleResponse
{
    public ResponseMessage? Message;
    public ParseNode? Used;
    public Wording Content;
}

/// <summary>Upstream's <c>rule</c>.</summary>
public sealed class Rule : Allocated
{
    public Wording Name;
    public Kind? KindOfRule;
    public Rulebook? KindOfRuleSetFrom;
    public ImperativeDefn? DefnAsI7Source;
    public SharedVariableAccessList? VariablesVisibleInDefinition;
    public TextStream? DefnAsInterFunction;
    public Booking? AutomaticBooking;
    public List<object>? ApplicabilityConstraints;
    public int AllowsResponses;
    public RuleResponse[] Responses = CArrays.New<RuleResponse>(26);
    public RuleCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>applicability_constraint</c>.</summary>
public sealed class ApplicabilityConstraint : Allocated
{
    public Wording TextOfCondition;
    public int SenseOfApplicability;
    public Rule? SubstitutedRule;
    public ParseNode? WhereImposed;
}

public sealed partial class AssertionsModule
{
    public int PmRuleWithCommaIssuedAt = -1; // PM_RuleWithComma_issued_at
    public SharedVariableAccessList? AllActionProcessingVars; // all_action_processing_vars
}

public sealed partial class AssertionsNonterminals
{
    private int RuleNameFormalC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int RuleNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        w = Articles.RemoveThe(cm.Linguistics, w);
        var R = Rules.ByName(cm, w);
        if (R is not null)
        {
            xp = R;
            return 1;
        }
        return 0;
    }
}

public static partial class Rules
{
    private const string SourceFile = "inform7/assertions-module/Chapter 6/Rules.w";

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static Rule? Obtain(CompilerModule cm, Wording W, int allowResponses)
    {
        if (Wordings.Nonempty(W))
        {
            W = Articles.RemoveThe(cm.Linguistics, W);
            var existing = ByName(cm, W);
            if (existing is not null) return existing;
        }
        var R = cm.Foundation.Memory.Create<Rule>();
        R.Name = Wordings.EmptyWording;

        R.KindOfRule = null;
        R.KindOfRuleSetFrom = null;

        R.DefnAsI7Source = null;
        R.VariablesVisibleInDefinition = SharedVariables.NewAccessList(cm);
        R.DefnAsInterFunction = null;

        R.AutomaticBooking = null;
        R.ApplicabilityConstraints = [];

        R.AllowsResponses = allowResponses;
        for (var l = 0; l < 26; l++) R.Responses[l] = NewRuleResponse(cm)!;

        R.CompilationData = RTRules.NewCompilationData(cm, R)!;

        if (Wordings.Nonempty(W) && (VetName(cm, W) != 0))
        {
            R.Name = W;
            RegisterName(cm, R);
        }
        return R;
    }

    public static int VetName(CompilerModule cm, Wording W)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.UnsuitableName, W) != 0)
        {
            if (cm.Assertions.PmRuleWithCommaIssuedAt != Wordings.FirstWn(W))
            {
                cm.Assertions.PmRuleWithCommaIssuedAt = Wordings.FirstWn(W);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_RuleWithComma", 109),
                    "a rule name is not allowed to contain punctuation, or to consist only " +
                    "of an article like 'a' or 'an', or to contain double-quoted text",
                    "because this leads to too much ambiguity later on.");
            }
            return 0;
        }
        return 1;
    }

    public static void RegisterName(CompilerModule cm, Rule? R)
    {
        uint mc = ValuesModule.RuleMc;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.RuleNameFormal, R!.Name) != 0)
            mc = LexiconModule.MiscellaneousMC;
        Nouns.NewProperNoun(cm.Linguistics, R.Name, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
            mc, Rvalues.FromRule(cm, R), Task.LanguageOfSyntax(cm));
    }

    public static Rule? ByName(CompilerModule cm, Wording W)
    {
        if (Wordings.Empty(W)) return null;
        W = Articles.RemoveThe(cm.Linguistics, W);
        uint mc = ValuesModule.RuleMc;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.RuleNameFormal, W) != 0)
            mc = LexiconModule.MiscellaneousMC;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, mc, W);
        if (Rvalues.IsCONSTANTConstruction(cm, p, cm.Kinds.ConRule) != 0)
            return Rvalues.ToRule(cm, p);
        return null;
    }

    public static void SetKindFrom(CompilerModule cm, Rule? R, Rulebook? RB)
    {
        var K = Rulebooks.ContainsKind(cm, RB);
        if (R!.KindOfRule is not null)
        {
            if (KindsOps.Compatible(cm.Kinds, R.KindOfRule, K) != KindsOps.AlwaysMatch)
            {
                KindsOps.BinaryConstructionMaterial(R.KindOfRule, out var B1, out var P1);
                KindsOps.BinaryConstructionMaterial(K, out var B2, out var P2);
                Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                Pb.QuoteWording(cm.Problems, 2, R.Name);
                CoreProblems.QuoteKind(cm, 3, B1);
                CoreProblems.QuoteKind(cm, 4, P1);
                CoreProblems.QuoteKind(cm, 5, B2);
                CoreProblems.QuoteKind(cm, 6, P2);
                Pb.QuoteWordingAsSource(cm.Problems, 7, R.KindOfRuleSetFrom!.PrimaryName);
                Pb.QuoteWordingAsSource(cm.Problems, 8, RB!.PrimaryName);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_RuleInIncompatibleRulebooks", 194));
                Pb.IssueProblemSegment(cm.Problems,
                    "You've asked to put the rule '%2' into the rulebook %8, which is based " +
                    "on %5 and produces %6; but it was originally written to go into a " +
                    "rulebook of a different kind, %7, which is based on %3 and produces %4. " +
                    "Because those kinds are different, '%2' can't go into %8.");
                Pb.IssueProblemEnd(cm.Problems);
            }
        }
        R.KindOfRule = K;
        R.KindOfRuleSetFrom = RB;
    }

    public static Kind? ToKind(CompilerModule cm, Rule? R)
    {
        var K = R!.KindOfRule;
        if (K is null)
        {
            if (Features.IsActive(cm.If.ActionsFeature!))
                K = KindsOps.BinaryCon(cm.Kinds, cm.Kinds.ConRule!, cm.If.KActionName, cm.Kinds.KVoid);
            else
                K = KindsOps.BinaryCon(cm.Kinds, cm.Kinds.ConRule!, cm.Kinds.KVoid, cm.Kinds.KVoid);
        }
        return K;
    }

    public static void SetImperativeDefinition(CompilerModule cm, Rule? R, ImperativeDefn? id)
    {
        R!.DefnAsI7Source = id;
        CompileImperativeDefn.SetIname(cm, id!.BodyOfDefn, RTRules.Iname(cm, R));
    }

    public static ImperativeDefn? GetImperativeDefinition(CompilerModule cm, Rule? R)
    {
        if (R is null) return null;
        return R.DefnAsI7Source;
    }

    public static void PutVariablesInScope(CompilerModule cm, Rule? R, SharedVariableAccessList? access) =>
        SharedVariables.AppendAccessList(cm, R!.VariablesVisibleInDefinition, access);

    public static void PutActionVariablesInScope(CompilerModule cm, Rule? R)
    {
        PutVariablesInScope(cm, R, cm.If.AllNonemptyStackedActionVars);
        if (AllActionProcessingVariables(cm) is not null)
            PutVariablesInScope(cm, R, AllActionProcessingVariables(cm));
    }

    public static SharedVariableAccessList? AllActionProcessingVariables(CompilerModule cm)
    {
        var a = cm.Assertions;
        if (a.AllActionProcessingVars is null)
        {
            a.AllActionProcessingVars = SharedVariables.NewAccessList(cm);
            var B = a.RbActionProcessing;
            if (B is not null) SharedVariables.AddSetToAccessList(cm, a.AllActionProcessingVars, Rulebooks.Variables(cm, B));
        }
        return a.AllActionProcessingVars;
    }

    public static void DeclareInterRule(CompilerModule cm, Wording W, Wording FW)
    {
        var R = Obtain(cm, W, 1)!;
        R.DefnAsInterFunction = Str.New();
        cm.Foundation.WriteTo(R.DefnAsInterFunction, "%W", FW);
    }

    public static void Log(CompilerModule cm, Rule? R)
    {
        var f = cm.Foundation;
        if (R is null) { f.Log("<null-rule>"); return; }
        if (Wordings.Nonempty(R.Name)) f.Log("['%W':", R.Name); else f.Log("[");
        if (R.DefnAsI7Source is not null)
            f.Log("$R]", R.DefnAsI7Source.BodyOfDefn);
        else if (Str.Len(R.DefnAsInterFunction) > 0)
            f.Log("%S]", R.DefnAsInterFunction);
        else
            f.Log("%d]", R.AllocationId);
    }

    public static int Eq(CompilerModule cm, Rule? R1, Rule? R2)
    {
        if ((Defined(cm, R1) != 0) || (Defined(cm, R2) != 0))
        {
            if (R2!.DefnAsI7Source != R1!.DefnAsI7Source) return 0;
            if (Str.Ne(R1.DefnAsInterFunction, R2.DefnAsInterFunction)) return 0;
            return 1;
        }
        else
        {
            if (R1 != R2) return 0;
            return 1;
        }
    }

    public static int Defined(CompilerModule cm, Rule? R)
    {
        if ((R!.DefnAsI7Source is not null) || (Str.Len(R.DefnAsInterFunction) > 0)) return 1;
        return 0;
    }

    public static int Cmp(CompilerModule cm, Rule? R1, Rule? R2, int logThis)
    {
        var f = cm.Foundation;
        ImperativeDefn? id1 = R1!.DefnAsI7Source, id2 = R2!.DefnAsI7Source;
        IdRuntimeContextData? phrcd1 = null, phrcd2 = null;
        if (id1 is not null) phrcd1 = id1.BodyOfDefn!.RuntimeContextData;
        if (id2 is not null) phrcd2 = id2.BodyOfDefn!.RuntimeContextData;
        var rv = RuntimeContextData.CompareSpecificity(cm, phrcd1, phrcd2);
        if (logThis != 0)
        {
            if (rv != 0) f.Log("Decided by Law %S that ", Specifications.LawApplied(cm));
            else f.Log("Decided that ");
            switch (rv)
            {
                case -1: f.Log("(2) is more specific than (1)\n"); break;
                case 0: f.Log("they are equally specific\n"); break;
                case 1: f.Log("(1) is more specific than (2)\n"); break;
            }
        }
        return rv;
    }

    public static void ImposeConstraint(CompilerModule cm, Rule? S, Rule? R, Wording W, int sense)
    {
        var ac = cm.Foundation.Memory.Create<ApplicabilityConstraint>();
        ac.TextOfCondition = W;
        ac.SenseOfApplicability = sense;
        ac.WhereImposed = cm.Syntax.CurrentSentence;
        ac.SubstitutedRule = S;
        R!.ApplicabilityConstraints!.Add(ac);
    }

    public static void CheckConstraintsAreTypesafe(CompilerModule cm, Rule? R)
    {
        var KR = R!.KindOfRule;
        foreach (var o in R.ApplicabilityConstraints!)
        {
            var ac = (ApplicabilityConstraint)o;
            if (ac.SubstitutedRule is not null)
            {
                var KS = ac.SubstitutedRule.KindOfRule;
                KindsOps.BinaryConstructionMaterial(KR, out var B1, out var P1);
                KindsOps.BinaryConstructionMaterial(KS, out var B2, out var P2);
                if (KindsOps.Eq(B1, null)) B1 = cm.Kinds.KVoid;
                if (KindsOps.Eq(B2, null)) B2 = cm.Kinds.KVoid;
                if (KindsOps.Eq(P1, null)) P1 = cm.Kinds.KVoid;
                if (KindsOps.Eq(P2, null)) P2 = cm.Kinds.KVoid;
                if (KindsOps.Eq(B2, cm.Kinds.KVoid)) B2 = B1;
                var K1 = KindsOps.BinaryCon(cm.Kinds, cm.Kinds.ConRule!, B1, P1);
                var K2 = KindsOps.BinaryCon(cm.Kinds, cm.Kinds.ConRule!, B2, P2);
                if (KindsOps.Compatible(cm.Kinds, K2, K1) != KindsOps.AlwaysMatch)
                {
                    cm.Syntax.CurrentSentence = ac.WhereImposed;
                    Pb.QuoteSource(cm.Problems, 1, ac.WhereImposed);
                    Pb.QuoteWording(cm.Problems, 2, ac.SubstitutedRule.Name);
                    Pb.QuoteWording(cm.Problems, 3, R.Name);
                    CoreProblems.QuoteKind(cm, 4, KR);
                    CoreProblems.QuoteKind(cm, 5, KS);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_RulesCantInterchange", 410));
                    Pb.IssueProblemSegment(cm.Problems,
                        "In the sentence %1 you've asked to use the rule '%2' in place of '%3', " +
                        "but one is based on %4 whereas the other is %5, and those aren't " +
                        "interchangeable.");
                    Pb.IssueProblemEnd(cm.Problems);
                    break;
                }
            }
        }
    }

    public static void RequestAutomaticPlacement(CompilerModule cm, Rule? R)
    {
        R!.AutomaticBooking ??= RuleBookings.New(cm, R);
        RuleBookings.RequestAutomaticPlacement(cm, R.AutomaticBooking);
    }

    public static void SetAlwaysTestActor(CompilerModule cm, Rule? R)
    {
        if (R!.DefnAsI7Source is not null)
            ActionRules.SetAlwaysTestActor(cm, RuntimeContextData.Of(cm, R.DefnAsI7Source));
    }

    public static void SetNeverTestActor(CompilerModule cm, Rule? R)
    {
        if (R!.DefnAsI7Source is not null)
            ActionRules.SetNeverTestActor(cm, RuntimeContextData.Of(cm, R.DefnAsI7Source));
    }

    public static void SetMarkedForAnyone(CompilerModule cm, Rule? R, int to)
    {
        if (R!.DefnAsI7Source is not null)
            ActionRules.SetMarkedForAnyone(cm, RuntimeContextData.Of(cm, R.DefnAsI7Source), to);
    }

    public static void SuppressActionTesting(CompilerModule cm, Rule? R)
    {
        if (R!.DefnAsI7Source is not null)
            ActionRules.SuppressActionTesting(cm, RuntimeContextData.Of(cm, R.DefnAsI7Source));
    }

    public static void CopyActorTestFlags(CompilerModule cm, Rule? rTo, Rule? rFrom)
    {
        if ((rFrom is null) || (rTo is null)) InternalErrorException.Raise("improper catf", "inform7/assertions-module/Chapter 6/Rules.w", 480);

        IdRuntimeContextData? rcdFrom = null;
        if (rFrom!.DefnAsI7Source is not null) rcdFrom = RuntimeContextData.Of(cm, rFrom.DefnAsI7Source);
        IdRuntimeContextData? rcdTo = null;
        if (rTo!.DefnAsI7Source is not null) rcdTo = RuntimeContextData.Of(cm, rTo.DefnAsI7Source);

        if (rcdTo is not null)
        {
            if ((rcdFrom is null) ||
                ((ActionRules.GetMarkedForAnyone(cm, rcdFrom) != 0) &&
                    (ActionRules.GetMarkedForAnyone(cm, rcdTo) == 0)))
            {
                ActionRules.ClearAlwaysTestActor(cm, rcdTo);
                ActionRules.SetNeverTestActor(cm, rcdTo);
            }
        }
    }

    public static int RuleAllowsResponses(CompilerModule cm, Rule? R)
    {
        if (R is null) return 0;
        return R.AllowsResponses;
    }

    public static RuleResponse? NewRuleResponse(CompilerModule cm) => new()
    {
        Message = null,
        Used = null,
        Content = Wordings.EmptyWording,
    };

    public static Wording GetResponseReplacementWording(CompilerModule cm, Rule? R, int code)
    {
        if (R is null) return Wordings.EmptyWording;
        if ((code < 0) || (code >= 26)) return Wordings.EmptyWording;
        return R.Responses[code].Content;
    }

    public static ParseNode? GetResponseSentence(CompilerModule cm, Rule? R, int code)
    {
        if (R is null) return null;
        if ((code < 0) || (code >= 26)) return null;
        return R.Responses[code].Used;
    }

    public static void SetResponse(CompilerModule cm, Rule? R, int code, ResponseMessage? resp)
    {
        if (R is null) InternalErrorException.Raise("null rule defines response", "inform7/assertions-module/Chapter 6/Rules.w", 542);
        if ((code < 0) || (code >= 26)) InternalErrorException.Raise("response out of range", "inform7/assertions-module/Chapter 6/Rules.w", 543);
        R!.Responses[code].Message = resp;
    }

    public static ResponseMessage? GetResponse(CompilerModule cm, Rule? R, int code)
    {
        if (R is null) return null;
        if ((code < 0) || (code >= 26)) return null;
        return R.Responses[code].Message;
    }

    public static void NowRuleNeedsResponse(CompilerModule cm, Rule? R, int code, Wording W)
    {
        if (R is null) InternalErrorException.Raise("null rule uses response", "inform7/assertions-module/Chapter 6/Rules.w", 558);
        if ((code < 0) || (code >= 26)) InternalErrorException.Raise("response out of range", "inform7/assertions-module/Chapter 6/Rules.w", 559);
        R!.Responses[code].Used = cm.Syntax.CurrentSentence;
        if (Wordings.Nonempty(W)) R.Responses[code].Content = W;
    }

    public static void CheckResponseUsages(CompilerModule cm)
    {
        var f = cm.Foundation;
        foreach (var R in f.Memory.LoopOver<Rule>())
            for (var l = 0; l < 26; l++)
                if ((R.Responses[l].Used is not null) && (R.Responses[l].Message is null))
                {
                    var offers = Str.New();
                    var c = 0;
                    for (var m = 0; m < 26; m++)
                        if (R.Responses[m].Message is not null)
                        {
                            if (c++ > 0) f.WriteTo(offers, ", ");
                            f.WriteTo(offers, "%c", (uint)('A' + m));
                        }
                    if (c == 0) f.WriteTo(offers, "no lettered responses at all");
                    var letter = Str.New();
                    Streams.PutC((uint)('A' + l), letter);
                    cm.Syntax.CurrentSentence = R.Responses[l].Used;
                    Pb.QuoteSource(cm.Problems, 1, R.Responses[l].Used);
                    Pb.QuoteWording(cm.Problems, 2, R.Name);
                    Pb.QuoteStream(cm.Problems, 3, letter);
                    Pb.QuoteStream(cm.Problems, 4, offers);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NoSuchResponse", 594));
                    Pb.IssueProblemSegment(cm.Problems,
                        "You wrote %1, but the '%2' doesn't have a response lettered '%3'. (It has %4.)");
                    Pb.IssueProblemEnd(cm.Problems);
                }
    }
}
