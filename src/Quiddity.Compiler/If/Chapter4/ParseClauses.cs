// Ported from Inform 7, if module: Chapter 4/Parse Clauses.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

using NA = Quiddity.Compiler.Assertions.AssertionsNodeAnnotations;

public sealed partial class IFModule
{
    public int ApTestRegisterInitialised; // ap_test_register_initialised
    public ActionPattern?[] ApTestRegister = new ActionPattern?[5]; // ap_test_register
}

public sealed partial class IFNonterminals
{
    private int ActionOperandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; break;
            case 1: x = 0; break;
            case 2: x = 1; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandingActionIrregularOperandC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PerformApTestC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var f = cm.Foundation;
        switch (r[0])
        {
            case 0: ActionNameLists.TestList(cm, PerformApTest.RangeResult[1]); break;
            case 1: f.Log("%W: $A\n", w, rp[1]); break;
            case 2:
                {
                    var rv = ActionPatterns.CompareSpecificity(cm, (ActionPattern?)rp[1], (ActionPattern?)rp[2]);
                    var rvConverse = ActionPatterns.CompareSpecificity(cm, (ActionPattern?)rp[2], (ActionPattern?)rp[1]);
                    f.Log("%W: ", w);
                    if (rv > 0) f.Log("left is more specific\n");
                    if (rv < 0) f.Log("right is more specific\n");
                    if (rv == 0) f.Log("equally specific\n");
                    if (rvConverse != -1 * rv) f.Log("*** Not antisymmetric ***\n");
                    break;
                }
            case 3: f.Log("%W: failed to parse\n", w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TestApC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var W = TestAp.GetRW(1);
                    var nap = NamedActionPatterns.Add(cm, (ActionPattern?)rp[1], W);
                    var newAp = ActionPatterns.New(cm, W)!;
                    var entry = ActionNameLists.NewEntryAt(cm, W)!;
                    entry.Item.NapListed = nap;
                    newAp.ActionList = ActionNameLists.NewList(cm, entry, IFModule.AnlPositive);
                    xp = newAp;
                    break;
                }
            case 1: xp = ParseClauses.SetReg(cm, r[1], (ActionPattern?)rp[2]); break;
            case 2: x = r[1]; xp = rp[1]; break;
            case 3: xp = ParseClauses.ReadReg(cm, r[1]); break;
            case 4: xp = ParseClauses.ApSeven(cm, TestAp.RangeResult[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TestRegisterC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class ParseClauses
{
    public static ActionPattern? ApSeven(CompilerModule cm, Wording W)
    {
        var f = cm.Foundation;
        var m = cm.If;
        var dl = f.DebugLog;
        bool Logging() => f.DebuggingLog.AspectSwitchedOn(IFModule.ActionPatternParsingDa);
        f.LogIf(IFModule.ActionPatternParsingDa, "Level Seven on: %W\n", W);
        var unusedSense = 0;
        var list = ActionNameLists.Parse(cm, W, ParseActionPatterns.CurrentTense(cm), ref unusedSense);
        f.LogIf(IFModule.ActionPatternParsingDa, "Action name list for %W is:\n$L", W, list);
        if (ActionNameLists.Length(cm, list) == 0) return null;

        // Find the viable entries
        AnlEntry? viable = null;
        var at = -1;
        for (var entry = list!.Entries; entry is not null; entry = entry.NextEntry)
        {
            if (ActionNameLists.WordPosition(cm, entry) != at)
            {
                if (at >= 0 && viable is null) return null;
                at = ActionNameLists.WordPosition(cm, entry);
                viable = null;
            }
            else
            {
                if (viable is not null)
                {
                    ActionNameLists.MarkForDeletion(cm, entry);
                    continue;
                }
            }
            var an = ActionNameLists.Action(cm, entry);
            int fail = 0, entryOptions = 0;

            // Parse the clauses
            var savedPap = m.PapFailureReason;
            for (var c = entry.ParsingData.AnlClauses; c is not null; c = c.NextClause)
            {
                if (fail != 0) break;
                Streams.Indent(dl);
                if (Logging())
                {
                    f.Log("parsing "); ActionNameLists.LogClause(cm, c); f.Log(" - ");
                }
                if (Wordings.Nonempty(c.ClauseText))
                {
                    var opts = 0;
                    PluginCalls.ParseAPClause(cm, an, c, ref opts);
                    if (opts != 0)
                    {
                        entryOptions |= opts;
                    }
                    else if (c.ClauseID == IFModule.SecondApClause && an is not null && cm.Kinds.KUnderstanding is not null &&
                        Quiddity.Kinds.Kinds.Eq(IfActionSemantics.KindOfSecond(cm, an), cm.Kinds.KUnderstanding) &&
                        cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.UnderstandingActionIrregularOperand, c.ClauseText) != 0)
                    {
                        var val = ParsingPlugin.RvalueFromCommandGrammar(cm, null);
                        Node.SetText(val, c.ClauseText);
                        c.Evaluation = val;
                    }
                    else if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.ActionOperand, c.ClauseText) != 0)
                    {
                        if (cm.Words.Nonterminals.MostRecentResult != 0) c.Evaluation = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                        else c.Evaluation = Specifications.FromKind(cm, m.KThing);
                    }
                    else
                    {
                        fail = 1;
                    }
                    if (cm.Kinds.KUnderstanding is not null && Rvalues.IsCONSTANTOfKind(cm, c.Evaluation, cm.Kinds.KText) != 0)
                        NA.KindOfValue.Set(c.Evaluation!, cm.Kinds.KUnderstanding);
                }
                if (Logging())
                {
                    if (fail != 0) f.Log("fail\n");
                    else f.Log("$P\n", c.Evaluation);
                }
                Streams.Outdent(dl);
            }
            m.PapFailureReason = savedPap;

            if (fail != 0) { ActionNameLists.MarkForDeletion(cm, entry); continue; }
            PluginCalls.ActOnANLEntryOptions(cm, entry, entryOptions, ref fail);
            if (fail != 0) { ActionNameLists.MarkForDeletion(cm, entry); continue; }

            // Validate the clauses
            for (var c = entry.ParsingData.AnlClauses; c is not null; c = c.NextClause)
            {
                if (fail != 0) break;
                Streams.Indent(dl);
                if (Logging())
                {
                    f.Log("validating "); ActionNameLists.LogClause(cm, c); f.Log(" - ");
                }
                Kind? check = null;
                switch (c.ClauseID)
                {
                    case IFModule.NounApClause:
                        check = cm.Kinds.KObject;
                        if (an is not null) check = IfActionSemantics.KindOfNoun(cm, an);
                        break;
                    case IFModule.SecondApClause:
                        check = cm.Kinds.KObject;
                        if (an is not null) check = IfActionSemantics.KindOfSecond(cm, an);
                        break;
                    case IFModule.InApClause:
                        check = cm.Kinds.KObject;
                        break;
                    case IFModule.InThePresenceOfApClause:
                        check = cm.Kinds.KObject;
                        break;
                }
                if (c.StvToMatch is not null)
                {
                    var rv = 0;
                    if (PluginCalls.ValidateAPClause(cm, an, c, ref rv) != 0)
                    {
                        if (Logging())
                            f.Log("referred to feature - ");
                        if (rv == 0)
                        {
                            if (Logging())
                            {
                                f.Log("failed badly with problem\n");
                            }
                            Streams.Outdent(dl);
                            return null;
                        }
                    }
                    else
                    {
                        check = SharedVariables.GetKind(cm, c.StvToMatch);
                    }
                }
                if (Node.Is(c.Evaluation, NodeType.UnknownNt)) fail = 1;
                else
                {
                    if (Logging())
                        f.Log("using Dash with kind %u - ", check);
                    if (check is not null && Dash.ValidateParameter(cm, c.Evaluation, check) == 0)
                        fail = 1;
                }
                if (Logging())
                {
                    if (fail != 0) f.Log("fail\n"); else f.Log("pass\n");
                }
                Streams.Outdent(dl);
            }

            if (fail != 0) { ActionNameLists.MarkForDeletion(cm, entry); continue; }
            viable = entry;
        }
        if (viable is null) return null;
        ActionNameLists.RemoveEntriesMarkedForDeletion(cm, list);

        f.LogIf(IFModule.ActionPatternParsingDa, "Reduced to viability:\n$L", list);

        // Reject this if it mixes nouns
        var N = 0;
        for (var entry = list.Entries; entry is not null; entry = entry.NextEntry)
            if (entry.ParsingData.AnlClauses is not null)
                N++;
        if (N > 1)
        {
            m.PapFailureReason = IFModule.MixednounsPapf;
            f.LogIf(IFModule.ActionPatternParsingDa, "Rejecting with mixed nouns\n");
            return null;
        }

        // Reject this if it contains immiscible actions
        var immiscible = false;
        int noOow = 0, noIw = 0, noOfPars = 0;
        var kindsObservedInList = new Kind?[2];
        for (var entry = list.Entries; entry is not null; entry = entry.NextEntry)
            if (ActionNameLists.Nap(cm, entry) is null)
            {
                var nounsInEntry = ActionNameLists.NounCount(cm, entry);
                if (nounsInEntry > 0)
                {
                    if (noOfPars > 0) immiscible = true;
                    noOfPars = nounsInEntry;
                }
                var thisAn = ActionNameLists.Action(cm, entry);
                if (thisAn is not null)
                {
                    if (IfActionSemantics.IsOutOfWorld(cm, thisAn) != 0) noOow++; else noIw++;
                    if (nounsInEntry >= 1)
                    {
                        var K = IfActionSemantics.KindOfNoun(cm, thisAn);
                        var A = kindsObservedInList[0];
                        if (A is not null && K is not null && !Quiddity.Kinds.Kinds.Eq(A, K))
                            immiscible = true;
                        kindsObservedInList[0] = K;
                    }
                    if (nounsInEntry >= 2)
                    {
                        var K = IfActionSemantics.KindOfSecond(cm, thisAn);
                        var A = kindsObservedInList[1];
                        if (A is not null && K is not null && !Quiddity.Kinds.Kinds.Eq(A, K))
                            immiscible = true;
                        kindsObservedInList[1] = K;
                    }
                }
            }
        if (noOow > 0 && noIw > 0) immiscible = true;
        for (var entry = list.Entries; entry is not null; entry = entry.NextEntry)
        {
            var an = ActionNameLists.Action(cm, entry);
            if (an is not null)
            {
                if (noOfPars >= 1 && IfActionSemantics.CanHaveNoun(cm, an) == 0)
                    immiscible = true;
                if (noOfPars >= 2 && IfActionSemantics.CanHaveSecond(cm, an) == 0)
                    immiscible = true;
            }
        }
        if (immiscible)
        {
            m.PapFailureReason = IFModule.ImmisciblePapf;
            f.LogIf(IFModule.ActionPatternParsingDa, "Rejecting with immiscible actions\n");
            return null;
        }

        // Succeed with an action pattern
        var ap = ActionPatterns.New(cm, W)!;
        var first = ActionNameLists.FirstItem(cm, list);
        if (first is not null && (first.ActionListed is not null || first.NapListed is not null)) ap.ActionList = list;
        for (var entry = list.Entries; entry is not null; entry = entry.NextEntry)
            for (var c = entry.ParsingData.AnlClauses; c is not null; c = c.NextClause)
            {
                f.LogIf(IFModule.ActionPatternParsingDa,
                    "Succeeds with clause %d = '%W'\n", c.ClauseID, c.ClauseText);
                if (c.StvToMatch is not null)
                    APClauses.SetActionVariableSpec(cm, ap, c.StvToMatch, c.Evaluation);
                else
                    APClauses.SetSpec(cm, ap, c.ClauseID, c.Evaluation);
            }
        return ap;
    }

    public static void PerformPatternInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc)
    {
        var saved = ParseActionPatterns.EnterMode(cm, IFModule.PermitTryingOmission);
        cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.PerformApTest, itc!.TextSupplyingTheCase);
        ParseActionPatterns.RestoreMode(cm, saved);
    }

    public static ActionPattern? ReadReg(CompilerModule cm, int r)
    {
        var m = cm.If;
        if (r < 0 || r >= 5) InternalErrorException.Raise("bad AP register", "inform7/if-module/Chapter 4/Parse Clauses.w", 371);
        if (m.ApTestRegisterInitialised == 0)
        {
            m.ApTestRegisterInitialised = 1;
            for (var i = 0; i < 5; i++) m.ApTestRegister[i] = null;
        }
        return m.ApTestRegister[r];
    }

    public static ActionPattern? SetReg(CompilerModule cm, int r, ActionPattern? ap)
    {
        ReadReg(cm, r);
        cm.If.ApTestRegister[r] = ap;
        return ReadReg(cm, r);
    }
}
