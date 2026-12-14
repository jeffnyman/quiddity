// Ported from Inform 7, runtime module: Chapter 5/Rulebooks.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

/// <summary>Upstream's <c>rulebook_compilation_data</c>.</summary>
public sealed class RulebookCompilationData
{
    public int Translated;
    public TextStream? TranslatedName;
    public PackageRequest? RbPackage;
    public InterName? RbIdIname;
    public InterName? RbTranslatedIname;
    public InterName? VarsCreatorFnIname;
    public List<ParseNode>? PlacementList;
    public ParseNode? WhereDeclared;
}

/// <summary>Upstream's <c>nro_compilation_data</c>.</summary>
public sealed class NroCompilationData
{
    public PackageRequest? NroPackage;
    public InterName? NroIname;
    public int EquatedHl;
    public ParseNode? WhereDeclared;
}

public sealed partial class RuntimeNonterminals
{
    // <notable-rulebook-outcomes> ::= it is very likely | it is likely | it is possible |
    //     it is unlikely | it is very unlikely
    private int NotableRulebookOutcomesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = RuntimeModule.Rbno4InameHl; break;
            case 1: x = RuntimeModule.Rbno3InameHl; break;
            case 2: x = RuntimeModule.Rbno2InameHl; break;
            case 3: x = RuntimeModule.Rbno1InameHl; break;
            case 4: x = RuntimeModule.Rbno0InameHl; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

/// <summary>To compile the rulebooks submodule (upstream's <c>RTRulebooks::</c>).</summary>
public static partial class RTRulebooks
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Rulebooks.w";

    public static RulebookCompilationData? NewCompilationData(CompilerModule cm, Rulebook? B, PackageRequest? P) =>
        new()
        {
            Translated = 0,
            TranslatedName = null,
            RbPackage = P,
            VarsCreatorFnIname = null,
            RbIdIname = null,
            RbTranslatedIname = null,
            PlacementList = new List<ParseNode>(),
            WhereDeclared = cm.Syntax.CurrentSentence,
        };

    public static PackageRequest? Package(CompilerModule cm, Rulebook? B)
    {
        B!.CompilationData.RbPackage ??=
            Hierarchy.LocalPackageTo(cm, RulebooksHap, B.CompilationData.WhereDeclared);
        return B.CompilationData.RbPackage;
    }

    public static InterName? IdIname(CompilerModule cm, Rulebook? B)
    {
        B!.CompilationData.RbIdIname ??= Hierarchy.MakeInameIn(cm, RulebookIdHl, Package(cm, B));
        return B.CompilationData.RbIdIname;
    }

    public static InterName? IdTranslated(CompilerModule cm, Rulebook? B)
    {
        if (Str.Len(B!.CompilationData.TranslatedName) == 0) return null;
        if (B.CompilationData.RbTranslatedIname is null)
        {
            B.CompilationData.RbTranslatedIname = InterNames.ExplicitlyNamed(
                B.CompilationData.TranslatedName, Package(cm, B));
            Hierarchy.MakeAvailable(cm, B.CompilationData.RbTranslatedIname);
        }
        return B.CompilationData.RbTranslatedIname;
    }

    public static InterName? GetVarsCreatorIname(CompilerModule cm, Rulebook? B)
    {
        B!.CompilationData.VarsCreatorFnIname ??=
            Hierarchy.MakeInameIn(cm, RulebookStvCreatorFnHl, Package(cm, B));
        return B.CompilationData.VarsCreatorFnIname;
    }

    public static void AffectedByPlacement(CompilerModule cm, Rulebook? rb, ParseNode? where) =>
        rb!.CompilationData.PlacementList!.Add(where!);

    public static void Translate(CompilerModule cm, Rulebook? rb, Wording W)
    {
        if (rb!.CompilationData.Translated != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TranslatesRulebookAlready", SectionFile, 87),
                "this rulebook has already been translated",
                "so there must be some duplication somewhere.");
            return;
        }
        rb.CompilationData.Translated = 1;
        rb.CompilationData.TranslatedName = Str.New();
        cm.Foundation.WriteTo(rb.CompilationData.TranslatedName, "%N", Wordings.FirstWn(W));
    }

    public static void Compile(CompilerModule cm)
    {
        foreach (var B in cm.Foundation.Memory.LoopOver<Rulebook>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "compile rulebook '%W'", B.PrimaryName);
            Sequence.Queue(cm, CompilationAgent, B, desc);
        }
    }

    private static IEnumerable<Booking> Bookings(BookingList? L)
    {
        for (var br = L?.ListHead!.NextBooking; br is not null; br = br.NextBooking)
            yield return br;
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var B = (Rulebook)t!.Data!;
        var P = Package(cm, B);

        var runFnIname = Hierarchy.MakeInameIn(cm, RunFnHl, P);
        InterName? varsCreatorIname = null;
        if (SharedVariables.SetEmpty(cm, Rulebooks.Variables(cm, B)) == 0)
            varsCreatorIname = GetVarsCreatorIname(cm, B);
        CompileMetadata(cm, B, P, runFnIname, varsCreatorIname);
        // Compile rulebook ID constant
        Emit.NumericConstant(cm, IdIname(cm, B), 0);
        var translated = IdTranslated(cm, B);
        if (translated is not null) Emit.InameConstant(cm, translated, cm.Kinds.KValue, IdIname(cm, B));
        CompileRunFunction(cm, B, runFnIname);
        if (varsCreatorIname is not null)
            RTSharedVariables.CompileCreatorFn(cm, Rulebooks.Variables(cm, B), varsCreatorIname);
    }

    private static void CompileMetadata(CompilerModule cm, Rulebook B, PackageRequest? P,
        InterName? runFnIname, InterName? varsCreatorIname)
    {
        var f = cm.Foundation;
        Hierarchy.ApplyMetadataFromWording(cm, P, RulebookNameMdHl, B.PrimaryName);
        var PN = Str.New();
        f.WriteTo(PN, "%+W rulebook", B.PrimaryName);
        Hierarchy.ApplyMetadata(cm, P, RulebookPnameMdHl, PN);
        Hierarchy.ApplyMetadataFromIname(cm, P, RulebookRunFnMdHl, runFnIname);
        if (varsCreatorIname is not null)
            Hierarchy.ApplyMetadataFromIname(cm, P, RulebookVarcMdHl, varsCreatorIname);
        var marker = B.CompilationData.TranslatedName;
        if (Str.Len(marker) > 0) Hierarchy.ApplyMetadata(cm, P, RulebookIndexIdMdHl, marker);
        var FOCUS = Str.New();
        if ((Rulebooks.GetFocusKind(cm, B) is not null) &&
            (Quiddity.Kinds.Kinds.Eq(Rulebooks.GetFocusKind(cm, B), cm.If.KActionName) == false))
        {
            KindsTextual.WriteArticled(cm.Kinds, FOCUS, Rulebooks.GetFocusKind(cm, B));
            f.WriteTo(FOCUS, " based ");
        }
        f.WriteTo(FOCUS, "rulebook");
        // Upstream applies PN here, not FOCUS (and PN still holds its text)
        Hierarchy.ApplyMetadata(cm, P, RulebookFocusMdHl, PN);
        Hierarchy.ApplyMetadataFromNumber(cm, P, RulebookAtMdHl,
            (uint)Wordings.FirstWn(B.PrimaryName));
        Hierarchy.ApplyMetadataFromNumber(cm, P, RulebookAutomaticMdHl,
            (uint)B.AutomaticallyGenerated);
        foreach (var br in Bookings(B.Contents))
        {
            var EP = Hierarchy.PackageWithin(cm, RulebookEntriesHap, P);
            Hierarchy.ApplyMetadataFromIname(cm, EP, RuleEntryMdHl,
                RTRules.AnchorIname(cm, RuleBookings.GetRule(cm, br)));
            Hierarchy.ApplyMetadata(cm, EP, TooltipTextMdHl, br.Commentary.TooltipText);
            Hierarchy.ApplyMetadataFromNumber(cm, EP, NextRuleSpecificityMdHl,
                (uint)(br.Commentary.NextRuleSpecificity + 1));
            Hierarchy.ApplyMetadata(cm, EP, LawAppliedMdHl, br.Commentary.LawApplied);
            var R = RuleBookings.GetRule(cm, br)!;
            Hierarchy.ApplyMetadataFromRawWording(cm, EP, BruleNameMdHl, R.Name);
            Hierarchy.ApplyMetadataFromRawWording(cm, EP, RuleIndexNameMdHl,
                R.CompilationData.ItalicisedText);
            if (R.DefnAsI7Source is not null)
            {
                var pn = R.DefnAsI7Source.At!.Down!.Down;
                if ((pn is not null) && (Wordings.Nonempty(Node.GetText(pn))))
                {
                    var OUT = Str.New();
                    f.WriteTo(OUT, "%+W", Node.GetText(pn));
                    if (pn.Next is not null) f.WriteTo(OUT, "; ...");
                    Hierarchy.ApplyMetadata(cm, EP, RuleFirstLineMdHl, OUT);
                }
                if (cm.Core.GlobalCompilationSettings.NumberRulesInIndex != 0)
                    Hierarchy.ApplyMetadataFromNumber(cm, EP, RuleIndexNumberMdHl,
                        (uint)(2 + R.DefnAsI7Source.AllocationId));
                var apn = R.DefnAsI7Source.At;
                if ((apn is not null) && (Wordings.Nonempty(Node.GetText(apn))))
                    Hierarchy.ApplyMetadataFromNumber(cm, EP, BruleAtMdHl,
                        (uint)Wordings.FirstWn(Node.GetText(apn)));
            }
            else
            {
                if (cm.Core.GlobalCompilationSettings.NumberRulesInIndex != 0)
                    Hierarchy.ApplyMetadataFromNumber(cm, EP, RuleIndexNumberMdHl, 1);
            }
            var id = Rules.GetImperativeDefinition(cm, R);
            if (id is not null)
            {
                var idb = id.BodyOfDefn!;
                var phrcd = idb.RuntimeContextData;
                var duringScene = Scenes.RcdScene(cm, phrcd);
                if (duringScene is not null) Hierarchy.ApplyMetadataFromIname(cm, EP, RuleDuringMdHl,
                    RTInstances.ValueIname(cm, duringScene.AsInstance));
                var W = Scenes.DuringWording(cm, phrcd);
                if (Wordings.Nonempty(W))
                    Hierarchy.ApplyMetadataFromRawWording(cm, EP, RuleDuringTextMdHl, W);
                foreach (var an in cm.Foundation.Memory.LoopOver<ActionName>())
                {
                    if (ActionRules.WithinActionContext(cm, phrcd, an) != 0)
                    {
                        var RP = Hierarchy.PackageWithin(cm, RuleActionRelevancesHap, EP);
                        Hierarchy.ApplyMetadataFromIname(cm, RP, RuleActionRelevanceMdHl,
                            RTActions.DoubleSharp(cm, an));
                    }
                }
            }
        }
        foreach (var sentence in B.CompilationData.PlacementList!)
        {
            var EP = Hierarchy.PackageWithin(cm, RulebookPlacementsHap, P);
            Hierarchy.ApplyMetadataFromRawWording(cm, EP, PlacementTextMdHl, Node.GetText(sentence));
            Hierarchy.ApplyMetadataFromNumber(cm, EP, PlacementAtMdHl,
                (uint)Wordings.FirstWn(Node.GetText(sentence)));
        }
        var outs = B.MyOutcomes;
        foreach (var ro in outs.NamedOutcomes!)
        {
            var rbno = ro.OutcomeName!;
            var EP = Hierarchy.PackageWithin(cm, RulebookOutcomesHap, P);
            Hierarchy.ApplyMetadataFromRawWording(cm, EP, OutcomeTextMdHl,
                Nouns.NominativeSingular(cm.Linguistics, rbno.Name));
            if (outs.DefaultNamedOutcome == ro)
                Hierarchy.ApplyMetadataFromNumber(cm, EP, OutcomeIsDefaultMdHl, 1);
            if (ro.KindOfOutcome == AssertionsModule.SuccessOutcome)
                Hierarchy.ApplyMetadataFromNumber(cm, EP, OutcomeSucceedsMdHl, 1);
            if (ro.KindOfOutcome == AssertionsModule.FailureOutcome)
                Hierarchy.ApplyMetadataFromNumber(cm, EP, OutcomeFailsMdHl, 1);
        }
        if ((outs.DefaultNamedOutcome is null) &&
            (outs.DefaultRuleOutcome != AssertionsModule.NoOutcome))
        {
            if (outs.DefaultRuleOutcome == AssertionsModule.SuccessOutcome)
                Hierarchy.ApplyMetadataFromNumber(cm, P, RulebookDefaultSucceedsMdHl, 1);
            else
                Hierarchy.ApplyMetadataFromNumber(cm, P, RulebookDefaultFailsMdHl, 1);
        }
    }

    private static void ParBreak(CompilerModule cm, int entryCount, InterSymbol? forbidBreaksS)
    {
        if (entryCount > 0)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, Say_PHl));
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, RulebookparbreakHl));
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, forbidBreaksS);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    private static void EndActionGroup(CompilerModule cm, ref int actionGroupOpen, int entryCount, InterSymbol? forbidBreaksS)
    {
        if (actionGroupOpen != 0)
        {
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            ParBreak(cm, entryCount, forbidBreaksS);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            actionGroupOpen = 0;
        }
    }

    private static void CompileRunFunction(CompilerModule cm, Rulebook B, InterName? runFnIname)
    {
        var actionBased = 0;
        if (Rulebooks.ActionFocus(cm, B) != 0) actionBased = 1;
        if (B.AutomaticallyGenerated != 0) actionBased = 0;
        var parameterBased = 0;
        if (Rulebooks.ActionFocus(cm, B) == 0) parameterBased = 1;
        var L = B.Contents;
        cm.Foundation.LogIf(KnowledgeModule.RulebookCompilationDa, "Compiling rulebook: %W = %n\n",
            B.PrimaryName, runFnIname);

        var countup = BookingLists.Length(cm, L);
        if (countup == 0)
        {
            Emit.InameConstant(cm, runFnIname, cm.Kinds.KValue,
                Hierarchy.Find(cm, EmptyRulebookInameHl));
            return;
        }

        var grouping = 1;
        if (actionBased == 0) grouping = 0;

        InterSymbol? forbidBreaksS, rvS, originalDeadflagS = null, pS = null;

        var saveArray = ImperativeFunctions.Begin(cm, runFnIname);
        forbidBreaksS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("forbid_breaks"));
        rvS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("rv"), Str.Literal("return value"));
        if (countup > 1)
            originalDeadflagS =
                LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("original_deadflag"), Str.Literal("saved state"));
        if (parameterBased != 0)
            pS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("p"), Str.Literal("rulebook parameter"));

        RuleBookings.ListJudgeOrdering(cm, L);
        if (BookingLists.IsEmptyOfI7Rules(cm, L) == 0)
            Commentary(cm, L);

        if (countup > 1)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, cm.Kinds.KValue, originalDeadflagS);
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, DeadflagHl));
            EmitCode.Up(cm);
        }
        if (parameterBased != 0)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, cm.Kinds.KValue, pS);
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, ParameterValueHl));
            EmitCode.Up(cm);
        }

        int groupSize = 0, groupStarted = 0, entryCount = 0, actionGroupOpen = 0;
        foreach (var br in Bookings(L))
        {
            var spec = Rvalues.FromRule(cm, RuleBookings.GetRule(cm, br));
            if (grouping != 0)
            {
                if (groupSize == 0)
                {
                    if (groupStarted != 0) EndActionGroup(cm, ref actionGroupOpen, entryCount, forbidBreaksS);
                    var an = ActionRules.RequiredActionForBooking(cm, br);
                    var brg = br;
                    while ((brg is not null) && (an == ActionRules.RequiredActionForBooking(cm, brg)))
                    {
                        groupSize++;
                        brg = brg.NextBooking;
                    }
                    groupStarted = 1;
                    if (an is not null)
                    {
                        EmitCode.Inv(cm, Primitives.IfelseBip);
                        EmitCode.Down(cm);
                        EmitCode.Inv(cm, Primitives.EqBip);
                        EmitCode.Down(cm);
                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, ActionHl));
                        EmitCode.ValIname(cm, cm.Kinds.KValue, RTActions.DoubleSharp(cm, an));
                        EmitCode.Up(cm);
                        EmitCode.Code(cm);
                        EmitCode.Down(cm);
                        actionGroupOpen = 1;
                    }
                }
                groupSize--;
            }
            CompileEntry(cm, br, spec, entryCount, originalDeadflagS, forbidBreaksS, parameterBased, pS, rvS);
            entryCount++;
        }
        if (groupStarted != 0) EndActionGroup(cm, ref actionGroupOpen, entryCount, forbidBreaksS);

        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, saveArray);
    }

    private static void CompileEntry(CompilerModule cm, Booking br, ParseNode? spec, int entryCount,
        InterSymbol? originalDeadflagS, InterSymbol? forbidBreaksS, int parameterBased, InterSymbol? pS,
        InterSymbol? rvS)
    {
        if (entryCount > 0)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.NeBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, originalDeadflagS);
            EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, DeadflagHl));
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        ParBreak(cm, entryCount, forbidBreaksS);
        if (parameterBased != 0)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, ParameterValueHl));
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, pS);
            EmitCode.Up(cm);
        }

        if (RTRules.IsForeign(cm, RuleBookings.GetRule(cm, br)) != 0)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, DebugRulesHl));
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, DbRuleHl));
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, spec);
            EmitCode.ValNumber(cm, 0);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }

        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, cm.Kinds.KValue, rvS);
        EmitCode.Inv(cm, Primitives.Indirect0Bip);
        EmitCode.Down(cm);
        CompileValues.ToCodeVal(cm, spec);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, rvS);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, rvS);
        EmitCode.ValNumber(cm, 2);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, ReasonTheActionFailedHl));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        CompileValues.ToCodeVal(cm, spec);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.Reference(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.LookupBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, LatestRuleResultHl));
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
    }

    public static void Commentary(CompilerModule cm, BookingList? L)
    {
        var t = BookingLists.Length(cm, L);
        var s = 0;
        foreach (var br in Bookings(L))
        {
            s++;
            RuleComment(cm, RuleBookings.GetRule(cm, br), s, t);
            if (br.NextBooking is not null)
            {
                var C = Str.New();
                if (br.Placement != br.NextBooking.Placement)
                {
                    cm.Foundation.WriteTo(C, "--- now the ");
                    switch (br.NextBooking.Placement)
                    {
                        case AssertionsModule.VeryFirstPlacement: cm.Foundation.WriteTo(C, "very first rule"); break;
                        case AssertionsModule.FirstPlacement: cm.Foundation.WriteTo(C, "first-placed rules"); break;
                        case AssertionsModule.MiddlePlacement: cm.Foundation.WriteTo(C, "mid-placed rules"); break;
                        case AssertionsModule.LastPlacement: cm.Foundation.WriteTo(C, "last-placed rules"); break;
                        case AssertionsModule.VeryLastPlacement: cm.Foundation.WriteTo(C, "very last rule"); break;
                    }
                    cm.Foundation.WriteTo(C, " ---");
                    EmitCode.Comment(cm, C);
                }
                else
                {
                    RuleBookings.Comment(cm, C, br);
                    if (Str.Len(C) > 0) EmitCode.Comment(cm, C);
                }
            }
        }
    }

    public static void RuleComment(CompilerModule cm, Rule? R, int index, int from)
    {
        var C = Str.New();
        cm.Foundation.WriteTo(C, "Rule %d/%d", index, from);
        if (R!.DefnAsI7Source is null)
            cm.Foundation.WriteTo(C, ": %n", RTRules.Iname(cm, R));
        EmitCode.Comment(cm, C);
        if (R.DefnAsI7Source is not null)
        {
            var C2 = Str.New();
            cm.Foundation.WriteTo(C2, "%~W:", R.DefnAsI7Source.LogText);
            EmitCode.Comment(cm, C2);
        }
    }

    public static NroCompilationData? NewNroCompilationData(CompilerModule cm, NamedRulebookOutcome? nro)
    {
        var nrocd = new NroCompilationData { NroPackage = null, NroIname = null };
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Runtime.Nonterminals.NotableRulebookOutcomes,
            Nouns.NominativeSingular(cm.Linguistics, nro!.Name)) != 0)
            nrocd.EquatedHl = cm.Words.Nonterminals.MostRecentResult;
        else nrocd.EquatedHl = -1;
        nrocd.WhereDeclared = cm.Syntax.CurrentSentence;
        return nrocd;
    }

    public static PackageRequest? NroPackage(CompilerModule cm, NamedRulebookOutcome? nro)
    {
        nro!.CompilationData.NroPackage ??=
            Hierarchy.LocalPackageTo(cm, OutcomesHap, nro.CompilationData.WhereDeclared);
        return nro.CompilationData.NroPackage;
    }

    public static InterName? NroIname(CompilerModule cm, NamedRulebookOutcome? nro)
    {
        nro!.CompilationData.NroIname ??=
            Hierarchy.MakeInameWithMemo(cm, OutcomeHl,
                NroPackage(cm, nro), Nouns.NominativeSingular(cm.Linguistics, nro.Name));
        return nro.CompilationData.NroIname;
    }

    public static void CompileNros(CompilerModule cm)
    {
        foreach (var nro in cm.Foundation.Memory.LoopOver<NamedRulebookOutcome>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "named rulebook outcome '%W'",
                Nouns.NominativeSingular(cm.Linguistics, nro.Name));
            Sequence.Queue(cm, NroCompilationAgent, nro, desc);
        }
    }

    public static void NroCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var nro = (NamedRulebookOutcome)t!.Data!;
        var P = NroPackage(cm, nro);
        Hierarchy.ApplyMetadataFromWording(cm, P, OutcomeNameMdHl,
            Nouns.NominativeSingular(cm.Linguistics, nro.Name));
        var RV = Str.New();
        cm.Foundation.WriteTo(RV, "%+W", Nouns.NominativeSingular(cm.Linguistics, nro.Name));
        Emit.TextConstant(cm, NroIname(cm, nro), RV);
        if (nro.CompilationData.EquatedHl >= 0)
        {
            var equatedIname = Hierarchy.MakeInameIn(cm, nro.CompilationData.EquatedHl, P);
            Hierarchy.MakeAvailable(cm, equatedIname);
            Emit.InameConstant(cm, equatedIname, cm.Kinds.KValue, NroIname(cm, nro));
        }
    }

    public static InterName? DefaultOutcomeIname(CompilerModule cm)
    {
        foreach (var nro in cm.Foundation.Memory.LoopOver<NamedRulebookOutcome>())
            return NroIname(cm, nro);
        return null;
    }

    private static void CallWithOutcome(CompilerModule cm, int hl, InterName? nroIname)
    {
        EmitCode.Call(cm, Hierarchy.Find(cm, hl));
        EmitCode.Down(cm);
        RTKindIDs.EmitWeakIDAsVal(cm, cm.Kinds.KRulebookOutcome);
        EmitCode.ValIname(cm, cm.Kinds.KValue, nroIname);
        EmitCode.Up(cm);
    }

    private static void CallWithZeros(CompilerModule cm, int hl)
    {
        EmitCode.Call(cm, Hierarchy.Find(cm, hl));
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, 0);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
    }

    public static void CompileDefaultOutcome(CompilerModule cm, Outcomes? outs)
    {
        var rtrue = false;
        var rbo = outs!.DefaultNamedOutcome;
        if (rbo is not null)
        {
            switch (rbo.KindOfOutcome)
            {
                case AssertionsModule.SuccessOutcome:
                    CallWithOutcome(cm, RulebooksucceedsHl, NroIname(cm, rbo.OutcomeName));
                    rtrue = true;
                    break;
                case AssertionsModule.FailureOutcome:
                    CallWithOutcome(cm, RulebookfailsHl, NroIname(cm, rbo.OutcomeName));
                    rtrue = true;
                    break;
            }
        }
        else
        {
            switch (outs.DefaultRuleOutcome)
            {
                case AssertionsModule.SuccessOutcome:
                    CallWithZeros(cm, RulebooksucceedsHl);
                    rtrue = true;
                    break;
                case AssertionsModule.FailureOutcome:
                    CallWithZeros(cm, RulebookfailsHl);
                    rtrue = true;
                    break;
            }
        }
        if (rtrue) EmitCode.Rtrue(cm);
    }

    public static void CompileOutcome(CompilerModule cm, NamedRulebookOutcome? nro)
    {
        var idb = ImperativeFunctions.DefnBeingCompiled(cm);
        var rbo = FocusAndOutcome.RboFromContext(cm, nro, idb);
        if (rbo is null)
        {
            foreach (var B in cm.Foundation.Memory.LoopOver<Rulebook>())
            {
                var outs = Rulebooks.GetOutcomes(cm, B);
                foreach (var ro in outs!.NamedOutcomes!)
                    if (ro.OutcomeName == nro)
                    {
                        rbo = ro;
                        break;
                    }
            }
            if (rbo is null) InternalErrorException.Raise("nro with no rb context", "inform7/runtime-module/Chapter 5/Rulebooks.w", 686);
        }
        switch (rbo!.KindOfOutcome)
        {
            case AssertionsModule.SuccessOutcome:
                CallWithOutcome(cm, RulebooksucceedsHl, NroIname(cm, nro));
                EmitCode.Rtrue(cm);
                break;
            case AssertionsModule.FailureOutcome:
                CallWithOutcome(cm, RulebookfailsHl, NroIname(cm, nro));
                EmitCode.Rtrue(cm);
                break;
            case AssertionsModule.NoOutcome:
                EmitCode.Rfalse(cm);
                break;
            default:
                InternalErrorException.Raise("bad RBO outcome kind", "inform7/runtime-module/Chapter 5/Rulebooks.w", 713);
                break;
        }
    }

    public static void RulebookOutcomePrintingRule(CompilerModule cm)
    {
    }
}
