// Ported from Inform 7, inter/building-module: Chapter 2/Ramification.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>
/// Turning the run of tokens made by <see cref="Tokenisation"/> into a tree, by a
/// series of transformations (upstream's <c>Ramification::</c>).
/// </summary>
public static class Ramification
{
    private const int False = 0;
    private const int True = 1;
    private const int NotApplicable = 2;

    private delegate int Transformation(InterSchemaNode? par, InterSchemaNode? at);

    public static void Go(InterSchema sch)
    {
        RepeatedlyApply(sch, DetectMismatchedBraces, "Ramification__detect_mismatched_braces");
        RepeatedlyApply(sch, ImpliedBraces, "Ramification__implied_braces");
        RepeatedlyApply(sch, UnbraceSchema, "Ramification__unbrace_schema");
        RepeatedlyApply(sch, DivideSchema, "Ramification__divide_schema");
        RepeatedlyApply(sch, UndivideSchema, "Ramification__undivide_schema");
        RepeatedlyApply(sch, ResolveHalfopenBlocks, "Ramification__resolve_halfopen_blocks");
        RepeatedlyApply(sch, BreakEarlyBracings, "Ramification__break_early_bracings");
        RepeatedlyApply(sch, StripLeadingWhiteSpace, "Ramification__strip_leading_white_space");
        RepeatedlyApply(sch, SplitSwitchesIntoCases, "Ramification__split_switches_into_cases");
        RepeatedlyApply(sch, StripLeadingWhiteSpace, "Ramification__strip_leading_white_space");
        RepeatedlyApply(sch, SplitPrintStatements, "Ramification__split_print_statements");
        RepeatedlyApply(sch, RemoveRedundantBraces, "Ramification__remove_redundant_braces");
        RepeatedlyApply(sch, IdentifyConstructs, "Ramification__identify_constructs");
        RepeatedlyApply(sch, BreakForStatements, "Ramification__break_for_statements");
        RepeatedlyApply(sch, AddMissingBodies, "Ramification__add_missing_bodies");
        RepeatedlyApply(sch, RemoveEmpties, "Ramification__remove_empties");
        RepeatedlyApply(sch, OuterSubexpressions, "Ramification__outer_subexpressions");
        RepeatedlyApply(sch, TopLevelCommas, "Ramification__top_level_commas");
        RepeatedlyApply(sch, MultipleCaseValues, "Ramification__multiple_case_values");
        RepeatedlyApply(sch, StripAllWhiteSpace, "Ramification__strip_all_white_space");
        RepeatedlyApply(sch, Debracket, "Ramification__debracket");
        RepeatedlyApply(sch, ImpliedReturnValues, "Ramification__implied_return_values");
        RepeatedlyApply(sch, MessageCalls, "Ramification__message_calls");
        RepeatedlyApply(sch, SanityCheck, "Ramification__sanity_check");
    }

    // Upstream's REPEATEDLY_APPLY macro (which logs the tangled C name of the
    // transformation): apply until the transformation returns FALSE,
    // or NOT_APPLICABLE to say that it did something but should not be called again.
    private static void RepeatedlyApply(InterSchema sch, Transformation X, string name)
    {
        var f = sch.Owner.Foundation;
        Unmark(sch.NodeTree);
        while (sch.ParsingErrors is null)
        {
            var rv = X(null, sch.NodeTree);
            if (rv == False) break;
            f.LogIf(sch.Owner.SchemaCompilationDetailsDA, "After round of " + name + ":\n$1\n", sch);
            if (rv == NotApplicable) break;
        }
    }

    public static void Unmark(InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            isn.NodeMarked = false;
            for (var t = isn.ExpressionTokens; t is not null; t = t.Next)
            {
                t.Preinsert = 0;
                t.Postinsert = 0;
            }
            Unmark(isn.ChildNode);
        }
    }

    private static int B(bool b) => b ? True : False;

    // ------------------------------------------------------------------------

    public static int DetectMismatchedBraces(InterSchemaNode? par, InterSchemaNode? at)
    {
        for (var isn = at; isn is not null; isn = isn.NextNode)
        {
            int bl = 0;
            var mismatch = false;
            for (var t = isn.ExpressionTokens; t is not null; t = t.Next)
            {
                if (t.IstType == InterSchemas.OpenBraceIstt) bl++;
                if (t.IstType == InterSchemas.CloseBraceIstt) bl--;
                if (bl < 0) mismatch = true;
            }
            if (bl != 0) mismatch = true;
            if (mismatch)
                I6Errors.IssueAtNode(isn, "braces '{' ... '}' are mismatched near here");
        }
        return False;
    }

    public static int ImpliedBraces(InterSchemaNode? par, InterSchemaNode? at)
    {
        for (var isn = at; isn is not null; isn = isn.NextNode)
        {
            for (var t = isn.ExpressionTokens; t is not null; t = t.Next)
            {
                if (t.IstType == InterSchemas.ReservedIstt &&
                    (t.ReservedWord == InterSchemas.IfI6rw ||
                        t.ReservedWord == InterSchemas.WhileI6rw ||
                        t.ReservedWord == InterSchemas.ForI6rw ||
                        t.ReservedWord == InterSchemas.SwitchI6rw ||
                        t.ReservedWord == InterSchemas.ObjectloopI6rw))
                {
                    var n = t.Next;
                    var bl = 0;
                    while (n is not null)
                    {
                        if (n.IstType == InterSchemas.OpenRoundIstt) bl++;
                        if (n.IstType == InterSchemas.CloseRoundIstt)
                        {
                            bl--;
                            if (bl == 0)
                            {
                                n = n.Next;
                                break;
                            }
                        }
                        n = n.Next;
                    }
                    if (n is not null && n.IstType == InterSchemas.WhiteSpaceIstt) n = n.Next;
                    if (n is not null && n.IstType != InterSchemas.OpenBraceIstt)
                        MakePreAndPostMarkersFromHere(n);
                }
                if (t.IstType == InterSchemas.ReservedIstt &&
                    t.ReservedWord == InterSchemas.ElseI6rw)
                {
                    var n = t.Next;
                    if (n is not null && n.IstType == InterSchemas.WhiteSpaceIstt) n = n.Next;
                    if (n is not null && n.IstType != InterSchemas.OpenBraceIstt)
                        MakePreAndPostMarkersFromHere(n);
                }
            }
        }

        bool changed = true;
        int rounds = 0;
        while (changed)
        {
            changed = false;
            rounds++;
            for (var isn = at; isn is not null; isn = isn.NextNode)
            {
                for (InterSchemaToken? t = isn.ExpressionTokens, prev = null; t is not null; prev = t, t = t.Next)
                {
                    if (prev is not null && t.Preinsert > 0)
                    {
                        t.Preinsert--;
                        var openB = InterSchemas.NewToken(InterSchemas.OpenBraceIstt, Str.Literal("{"), 0, 0, -1, t.LineOffset);
                        InterSchemas.AddTokenAfter(openB, prev);
                        changed = true;
                    }
                    if (t.Postinsert > 0)
                    {
                        t.Postinsert--;
                        var closeB = InterSchemas.NewToken(InterSchemas.CloseBraceIstt, Str.Literal("}"), 0, 0, -1, t.LineOffset);
                        InterSchemas.AddTokenAfter(closeB, t);
                        changed = true;
                    }
                }
            }
        }
        if (rounds > 1) return NotApplicable;
        return False;
    }

    private static void MakePreAndPostMarkersFromHere(InterSchemaToken? n)
    {
        n!.Preinsert++;
        bool foundIf = false, posted = false, upped = false;
        int brl = 0;
        var lastN = n;
        while (n is not null)
        {
            if (n.IstType == InterSchemas.OpenBraceIstt)
            {
                brl++;
                upped = true;
            }
            if (n.IstType == InterSchemas.CloseBraceIstt) brl--;
            if (n.IstType == InterSchemas.OpenRoundIstt) brl++;
            if (n.IstType == InterSchemas.CloseRoundIstt) brl--;
            if (brl == 0 && n.IstType == InterSchemas.ReservedIstt && n.ReservedWord == InterSchemas.IfI6rw)
                foundIf = true;
            if (brl == 0 &&
                (n.IstType == InterSchemas.DividerIstt ||
                    (upped && n.IstType == InterSchemas.CloseBraceIstt)))
            {
                var m = n.Next;
                while (m is not null && m.IstType == InterSchemas.WhiteSpaceIstt) m = m.Next;
                if (!foundIf || m is null || m.IstType != InterSchemas.ReservedIstt ||
                    m.ReservedWord != InterSchemas.ElseI6rw)
                {
                    n.Postinsert++;
                    posted = true;
                    break;
                }
            }
            lastN = n;
            n = n.Next;
        }
        if (!posted)
        {
            lastN.Postinsert++;
        }
    }

    public static int UnbraceSchema(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            for (InterSchemaToken? t = isn.ExpressionTokens, prev = null; t is not null; prev = t, t = t.Next)
            {
                if (t.IstType == InterSchemas.OpenBraceIstt)
                {
                    if (prev is not null) prev.Next = null; else isn.ExpressionTokens = null;
                    var codeIsn = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.CodeIsnt, t);
                    isn.ChildNode = codeIsn;
                    codeIsn.ParentNode = isn;

                    var newIsn = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, t);
                    codeIsn.ChildNode = newIsn;
                    newIsn.ParentNode = codeIsn;

                    prev = t;
                    t = t.Next;
                    while (t is not null && t.IstType == InterSchemas.WhiteSpaceIstt)
                    {
                        prev = t;
                        t = t.Next;
                    }

                    newIsn.ExpressionTokens = t;
                    InterSchemaToken? n = newIsn.ExpressionTokens, pn = null;
                    var brl = 1;
                    while (n is not null)
                    {
                        if (n.IstType == InterSchemas.OpenBraceIstt) brl++;
                        if (n.IstType == InterSchemas.CloseBraceIstt) brl--;
                        if (n.IstType == InterSchemas.OpenRoundIstt) brl++;
                        if (n.IstType == InterSchemas.CloseRoundIstt) brl--;
                        n.Owner = newIsn;
                        if (brl == 0)
                        {
                            if (pn is null) newIsn.ExpressionTokens = null;
                            else pn.Next = null;
                            break;
                        }
                        pn = n;
                        n = n.Next;
                    }
                    if (n is not null)
                    {
                        var resumed = n.Next;
                        n.Next = null;
                        while (resumed is not null && resumed.IstType == InterSchemas.WhiteSpaceIstt)
                            resumed = resumed.Next;
                        if (resumed is not null)
                        {
                            var newIsn2 = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, t);
                            newIsn2.ExpressionTokens = resumed;
                            newIsn2.ParentNode = isn.ParentNode;
                            InterSchemas.ChangedTokensOn(newIsn2);
                            var saved = isn.NextNode;
                            isn.NextNode = newIsn2;
                            newIsn2.NextNode = saved;
                        }
                    }
                    return True;
                }
            }
            if (UnbraceSchema(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int DivideSchema(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            var bl = 0;
            for (var t = isn.ExpressionTokens; t is not null; t = t.Next)
            {
                if (t.IstType == InterSchemas.OpenRoundIstt) bl++;
                if (t.IstType == InterSchemas.CloseRoundIstt) bl--;
                if (bl == 0 && t.IstType == InterSchemas.DividerIstt && t.Next is not null)
                {
                    var newIsn = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, t);
                    newIsn.ExpressionTokens = t.Next;
                    newIsn.ParentNode = isn.ParentNode;
                    if (isn.ChildNode is not null)
                    {
                        newIsn.ChildNode = isn.ChildNode;
                        newIsn.ChildNode.ParentNode = newIsn;
                        isn.ChildNode = null;
                    }
                    InterSchemas.ChangedTokensOn(newIsn);
                    var saved = isn.NextNode;
                    isn.NextNode = newIsn;
                    newIsn.NextNode = saved;
                    t.Next = null;
                    return True;
                }
            }
            if (DivideSchema(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int UndivideSchema(InterSchemaNode? par, InterSchemaNode? isn)
    {
        var rv = False;
        for (; isn is not null; isn = isn.NextNode)
        {
            var t = isn.ExpressionTokens;
            if (t is not null && t.IstType == InterSchemas.DividerIstt)
            {
                isn.ExpressionTokens = null;
                isn.SemicolonTerminated = true;
                rv = True;
            }
            else
            {
                while (t is not null && t.Next is not null)
                {
                    if (t.Next.IstType == InterSchemas.DividerIstt)
                    {
                        t.Next = null;
                        isn.SemicolonTerminated = true;
                        rv = True;
                        break;
                    }
                    t = t.Next;
                }
            }
            if (UndivideSchema(isn, isn.ChildNode) != False) rv = True;
        }
        return rv;
    }

    public static int ResolveHalfopenBlocks(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            var t = isn.ExpressionTokens;
            while (t is not null && t.IstType == InterSchemas.WhiteSpaceIstt) t = t.Next;
            if (t is not null && t.IstType == InterSchemas.InlineIstt && t.InlineCommand == InterSchemas.OpenBraceIsinc)
            {
                InterSchemas.MarkUnclosed(isn);
                t.IstType = InterSchemas.WhiteSpaceIstt;
                t.Material = Str.Literal(" ");
                return True;
            }
            if (t is not null && t.IstType == InterSchemas.InlineIstt && t.InlineCommand == InterSchemas.CloseBraceIsinc)
            {
                InterSchemas.MarkUnopened(isn);
                t.IstType = InterSchemas.WhiteSpaceIstt;
                t.Material = Str.Literal(" ");
                if (t.Next is not null)
                {
                    var newIsn = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, t);
                    newIsn.ExpressionTokens = t.Next;
                    newIsn.ParentNode = isn.ParentNode;
                    if (isn.ChildNode is not null)
                    {
                        newIsn.ChildNode = isn.ChildNode;
                        newIsn.ChildNode.ParentNode = newIsn;
                        isn.ChildNode = null;
                    }
                    InterSchemas.ChangedTokensOn(newIsn);
                    var saved = isn.NextNode;
                    isn.NextNode = newIsn;
                    newIsn.NextNode = saved;
                    t.Next = null;
                }
                return True;
            }
            if (ResolveHalfopenBlocks(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int BreakEarlyBracings(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            var n = isn.ExpressionTokens;
            if (n is not null)
            {
                InterSchemaToken? m = null;
                while (PermittedEarly(n))
                {
                    m = n;
                    n = n!.Next;
                }
                if (m is not null && n is not null && n.IstType == InterSchemas.ReservedIstt)
                {
                    var newIsn = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, n);
                    newIsn.ExpressionTokens = n;
                    newIsn.ParentNode = isn.ParentNode;
                    if (isn.ChildNode is not null)
                    {
                        newIsn.ChildNode = isn.ChildNode;
                        newIsn.ChildNode.ParentNode = newIsn;
                        isn.ChildNode = null;
                    }
                    InterSchemas.ChangedTokensOn(newIsn);
                    var saved = isn.NextNode;
                    isn.NextNode = newIsn;
                    newIsn.NextNode = saved;
                    m.Next = null;
                    return True;
                }
            }
            if (BreakEarlyBracings(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static bool PermittedEarly(InterSchemaToken? n)
    {
        if (n is not null && n.IstType == InterSchemas.InlineIstt) return true;
        if (n is not null && n.IstType == InterSchemas.WhiteSpaceIstt) return true;
        return false;
    }

    public static int StripLeadingWhiteSpace(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            var t = isn.ExpressionTokens;
            if (t is not null && t.IstType == InterSchemas.WhiteSpaceIstt)
            {
                isn.ExpressionTokens = t.Next;
                return True;
            }
            if (StripLeadingWhiteSpace(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int SplitSwitchesIntoCases(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.ExpressionTokens is not null)
            {
                InterSchemaToken? n = isn.ExpressionTokens, prev = isn.ExpressionTokens;
                var bl = 0;
                while (n is not null)
                {
                    if (n.IstType == InterSchemas.OpenRoundIstt) bl++;
                    if (n.IstType == InterSchemas.CloseRoundIstt) bl--;
                    if (n.IstType == InterSchemas.ColonIstt && bl == 0)
                    {
                        var originalChild = isn.ChildNode;

                        var defaulter = false;
                        if (isn.ExpressionTokens is not null &&
                            isn.ExpressionTokens.IstType == InterSchemas.ReservedIstt &&
                            isn.ExpressionTokens.ReservedWord == InterSchemas.DefaultI6rw) defaulter = true;

                        InterSchemaNode? swVal = null;
                        InterSchemaNode? swCode;
                        if (defaulter)
                        {
                            swCode = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.CodeIsnt, n);
                            isn.ChildNode = swCode;
                            swCode.ParentNode = isn;
                        }
                        else
                        {
                            swVal = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, n);
                            swCode = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.CodeIsnt, n);
                            swVal.NextNode = swCode;
                            swVal.ParentNode = isn;
                            isn.ChildNode = swVal;
                            swCode.ParentNode = isn;
                        }

                        var switchBegins = false;
                        var switchEnds = false;
                        var pn = isn.ParentNode;
                        while (pn is not null)
                        {
                            if (pn.ExpressionTokens is not null &&
                                pn.ExpressionTokens.IstType == InterSchemas.ReservedIstt &&
                                pn.ExpressionTokens.ReservedWord == InterSchemas.SwitchI6rw)
                            {
                                switchBegins = true;
                                InterSchemaNode? pn2 = isn;
                                while (pn2 is not null)
                                {
                                    if (pn2.NextNode is not null)
                                    {
                                        switchEnds = true;
                                        break;
                                    }
                                    pn2 = pn2.ParentNode;
                                }
                                break;
                            }
                            pn = pn.ParentNode;
                        }
                        if (!switchEnds) InterSchemas.MarkUnclosed(swCode);
                        if (!switchBegins) InterSchemas.MarkCaseClosed(isn);
                        if (swVal is not null) swVal.ExpressionTokens = isn.ExpressionTokens;
                        prev!.Next = null;
                        isn.ExpressionTokens = null;
                        isn.IsnType = InterSchemas.StatementIsnt;
                        if (defaulter)
                            isn.IsnClarifier = Primitives.DefaultBip;
                        else
                            isn.IsnClarifier = Primitives.CaseBip;

                        var swCodeExp = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, n);
                        swCodeExp.ExpressionTokens = n.Next;

                        swCode.ChildNode = swCodeExp;
                        swCodeExp.ParentNode = swCode;

                        InterSchemas.ChangedTokensOn(swVal);
                        InterSchemas.ChangedTokensOn(swCodeExp);

                        swCodeExp.ChildNode = originalChild;

                        var at = isn.NextNode;
                        var attach = swCodeExp;
                        while (at is not null && !Casey(at))
                        {
                            var nextAt = at.NextNode;
                            at.NextNode = null;
                            at.ParentNode = swCode;
                            attach.NextNode = at;
                            attach = at;
                            isn.NextNode = nextAt;
                            at = nextAt;
                        }

                        return True;
                    }
                    prev = n;
                    n = n.Next;
                }
            }
            if (SplitSwitchesIntoCases(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static bool Casey(InterSchemaNode? isn)
    {
        if (isn is null) return false;
        if (isn.ExpressionTokens is not null)
        {
            var n = isn.ExpressionTokens;
            var bl = 0;
            while (n is not null)
            {
                if (n.IstType == InterSchemas.OpenRoundIstt) bl++;
                if (n.IstType == InterSchemas.CloseRoundIstt) bl--;
                if (n.IstType == InterSchemas.ColonIstt && bl == 0) return true;
                n = n.Next;
            }
        }
        return false;
    }

    public static int SplitPrintStatements(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.ExpressionTokens is not null)
            {
                if (isn.ExpressionTokens.IstType == InterSchemas.ReservedIstt &&
                    (isn.ExpressionTokens.ReservedWord == InterSchemas.PrintI6rw ||
                        isn.ExpressionTokens.ReservedWord == InterSchemas.PrintretI6rw))
                {
                    InterSchemaToken? n = isn.ExpressionTokens.Next, prev = isn.ExpressionTokens;
                    var bl = 0;
                    while (n is not null)
                    {
                        if (n.IstType == InterSchemas.OpenRoundIstt) bl++;
                        if (n.IstType == InterSchemas.CloseRoundIstt) bl--;
                        if (n.IstType == InterSchemas.CommaIstt && bl == 0)
                        {
                            prev!.Next = null;
                            n.IstType = InterSchemas.ReservedIstt;
                            n.ReservedWord = isn.ExpressionTokens.ReservedWord;
                            isn.ExpressionTokens.ReservedWord = InterSchemas.PrintI6rw;
                            isn.ExpressionTokens.Material = Str.Literal("print");
                            if (n.ReservedWord == InterSchemas.PrintI6rw) n.Material = Str.Literal("print");
                            else n.Material = Str.Literal("print_ret");
                            var newIsn = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, n);
                            newIsn.ExpressionTokens = n;
                            newIsn.ParentNode = isn.ParentNode;
                            InterSchemas.ChangedTokensOn(newIsn);
                            var saved = isn.NextNode;
                            isn.NextNode = newIsn;
                            newIsn.NextNode = saved;
                            newIsn.SemicolonTerminated = isn.SemicolonTerminated;
                            return True;
                        }
                        prev = n;
                        n = n.Next;
                    }
                }
            }
            if (SplitPrintStatements(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int RemoveRedundantBraces(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            var first = InterSchemas.FirstDarkToken(isn);
            if (first is null && isn.IsnType == InterSchemas.ExpressionIsnt && isn.ChildNode is not null &&
                isn.ChildNode.IsnType == InterSchemas.CodeIsnt)
            {
                var content = isn.ChildNode.ChildNode ?? throw new InternalErrorException("misplaced CODE node");
                isn.ChildNode = isn.ChildNode.NextNode;
                var last = content;
                while (last is not null && last.NextNode is not null) last = last.NextNode;
                last!.NextNode = isn.NextNode;
                isn.NextNode = content;
                for (var n = content; n is not null; n = n.NextNode)
                    n.ParentNode = isn.ParentNode;
                return True;
            }
            if (RemoveRedundantBraces(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    // ------------------------------------------------------------------------
    // The identify constructs ramification

    public static int IdentifyConstructs(InterSchemaNode? par, InterSchemaNode? cons)
    {
        for (; cons is not null; cons = cons.NextNode)
        {
            var first = InterSchemas.FirstDarkToken(cons);
            if (first is not null)
            {
                uint whichStatement = 0;
                var dangleNumber = -1;
                TextStream? dangleText = null;
                InterSchemaToken? operand1 = null, operand2 = null;
                InterSchemaNode? operand2Node = null;
                switch (first.IstType)
                {
                    case InterSchemas.ReservedIstt:
                        if (!ReservedWordStatement(cons, ref whichStatement, ref dangleNumber, ref dangleText,
                            ref operand1, ref operand2, ref operand2Node)) return False;
                        break;
                    case InterSchemas.DirectiveIstt:
                        cons.IsnType = InterSchemas.DirectiveIsnt;
                        cons.DirClarifier = InterSchemas.OpeningDirectiveWord(cons);
                        if (InterSchemas.SecondDarkToken(cons) is not null)
                        {
                            var newIsn = InterSchemas.NewNode(cons.ParentSchema, InterSchemas.ExpressionIsnt, first);
                            cons.ChildNode = newIsn;
                            newIsn.ParentNode = cons;
                            newIsn.ExpressionTokens = InterSchemas.SecondDarkToken(cons);
                            InterSchemas.ChangedTokensOn(newIsn);
                        }
                        cons.ExpressionTokens = null;
                        break;
                    case InterSchemas.OpcodeIstt:
                        AssemblyLine(cons, ref whichStatement);
                        break;
                }

                if (whichStatement != 0)
                {
                    MakeThisAStatementNode(cons, first, whichStatement, dangleNumber, dangleText,
                        operand1, operand2, operand2Node);
                    return True;
                }
            }
            if (cons.IsnType != InterSchemas.AssemblyIsnt && cons.IsnType != InterSchemas.DirectiveIsnt)
                if (IdentifyConstructs(cons, cons.ChildNode) != False) return True;
        }
        return False;
    }

    // Returns false where upstream's code returns FALSE from the ramification.
    private static bool ReservedWordStatement(InterSchemaNode cons, ref uint whichStatement, ref int dangleNumber,
        ref TextStream? dangleText, ref InterSchemaToken? operand1, ref InterSchemaToken? operand2,
        ref InterSchemaNode? operand2Node)
    {
        switch (InterSchemas.OpeningReservedWord(cons))
        {
            case InterSchemas.BreakI6rw: whichStatement = Primitives.BreakBip; break;
            case InterSchemas.ContinueI6rw: whichStatement = Primitives.ContinueBip; break;
            case InterSchemas.DoI6rw:
                {
                    var untilNode = cons.NextNode;
                    if (InterSchemas.OpeningReservedWord(untilNode) == InterSchemas.UntilI6rw)
                    {
                        whichStatement = Primitives.DoBip;
                        operand1 = InterSchemas.SecondDarkToken(untilNode);
                        cons.NextNode = untilNode!.NextNode;
                    }
                    else
                    {
                        I6Errors.IssueAtNode(cons, "do without until");
                        return false;
                    }
                    break;
                }
            case InterSchemas.FontI6rw:
                {
                    whichStatement = Primitives.FontBip;
                    var n = InterSchemas.SecondDarkToken(cons);
                    if (n is not null && Str.Eq(n.Material, Str.Literal("on"))) dangleNumber = 1;
                    else if (n is not null && Str.Eq(n.Material, Str.Literal("off"))) dangleNumber = 0;
                    else
                    {
                        var msg = Str.New();
                        cons.ParentSchema!.Owner.Foundation.WriteTo(msg,
                            "expected 'on' or 'off' after 'font', not '%S'", n!.Material);
                        I6Errors.IssueAtNode(cons, msg);
                        return false;
                    }
                    break;
                }
            case InterSchemas.ForI6rw: whichStatement = Primitives.ForBip; break;
            case InterSchemas.GiveI6rw:
                {
                    operand1 = InterSchemas.SecondDarkToken(cons);
                    var n = InterSchemas.NextDarkToken(operand1);
                    if (n is not null && n.IstType == InterSchemas.OperatorIstt &&
                        n.OperationPrimitive == Primitives.BitwisenotBip)
                    {
                        whichStatement = Primitives.StoreBip;
                        dangleNumber = 0;
                        operand2 = InterSchemas.NextDarkToken(n);
                    }
                    else
                    {
                        whichStatement = Primitives.StoreBip;
                        dangleNumber = 1;
                        operand2 = n;
                    }
                    break;
                }
            case InterSchemas.IfI6rw:
                {
                    whichStatement = Primitives.IfBip;
                    operand1 = InterSchemas.SecondDarkToken(cons);
                    var elseNode = cons.NextNode;
                    if (InterSchemas.OpeningReservedWord(elseNode) == InterSchemas.ElseI6rw &&
                        elseNode!.ChildNode is not null)
                    {
                        operand2 = InterSchemas.FirstDarkToken(elseNode.ChildNode.ChildNode);
                        if (operand2 is not null)
                        {
                            whichStatement = Primitives.IfelseBip;
                            operand2Node = elseNode.ChildNode;
                        }
                        cons.NextNode = elseNode.NextNode;
                    }
                    break;
                }
            case InterSchemas.InversionI6rw:
                whichStatement = Primitives.PrintBip;
                dangleText = Str.Literal("v6");
                break;
            case InterSchemas.JumpI6rw: whichStatement = Primitives.JumpBip; break;
            case InterSchemas.MoveI6rw:
                {
                    operand1 = InterSchemas.SecondDarkToken(cons);
                    var to = operand1;
                    while (to is not null)
                    {
                        if (Str.Eq(to.Material, Str.Literal("to"))) break;
                        to = InterSchemas.NextDarkToken(to);
                    }
                    if (to is null)
                    {
                        I6Errors.IssueAtNode(cons, "move without to");
                        return false;
                    }
                    operand2 = InterSchemas.NextDarkToken(to);
                    to.IstType = InterSchemas.WhiteSpaceIstt;
                    to.Material = Str.Literal(" ");
                    to.Next = null;
                    if (operand1 is not null && operand2 is not null) whichStatement = Primitives.MoveBip;
                    break;
                }
            case InterSchemas.NewlineI6rw:
                whichStatement = Primitives.PrintBip;
                dangleText = Str.Literal("\n");
                break;
            case InterSchemas.ObjectloopI6rw: whichStatement = Primitives.ObjectloopBip; break;
            case InterSchemas.PrintI6rw:
            case InterSchemas.PrintretI6rw:
                ThisIsAPrintStatement(cons, ref whichStatement, ref operand1);
                break;
            case InterSchemas.QuitI6rw: whichStatement = Primitives.QuitBip; break;
            case InterSchemas.ReadI6rw:
                // The 16-bit vs 32-bit difference is worried about only later.
                operand1 = InterSchemas.SecondDarkToken(cons);
                operand2 = InterSchemas.NextDarkToken(operand1);
                operand1!.Next = null;
                operand2!.Next = null;
                if (operand1 is not null && operand2 is not null) whichStatement = Tokenisation.ReadXbip;
                break;
            case InterSchemas.RemoveI6rw: whichStatement = Primitives.RemoveBip; break;
            case InterSchemas.RestoreI6rw: whichStatement = Primitives.RestoreBip; break;
            case InterSchemas.ReturnI6rw: whichStatement = Primitives.ReturnBip; break;
            case InterSchemas.RfalseI6rw:
                whichStatement = Primitives.ReturnBip;
                dangleNumber = 0;
                break;
            case InterSchemas.RtrueI6rw:
                whichStatement = Primitives.ReturnBip;
                dangleNumber = 1;
                break;
            case InterSchemas.SpacesI6rw: whichStatement = Primitives.SpacesBip; break;
            case InterSchemas.StyleI6rw:
                {
                    var n = InterSchemas.SecondDarkToken(cons);
                    if (n is not null)
                    {
                        whichStatement = Primitives.StyleBip;
                        if (Str.Eq(n.Material, Str.Literal("roman"))) dangleNumber = 0;
                        if (Str.Eq(n.Material, Str.Literal("bold"))) dangleNumber = 1;
                        if (Str.Eq(n.Material, Str.Literal("underline"))) dangleNumber = 2;
                        if (Str.Eq(n.Material, Str.Literal("reverse"))) dangleNumber = 3;
                    }
                    break;
                }
            case InterSchemas.SwitchI6rw: whichStatement = Primitives.SwitchBip; break;
            case InterSchemas.WhileI6rw: whichStatement = Primitives.WhileBip; break;
        }
        return true;
    }

    // Composite prints have already been broken up, so this is print N, print "Text"
    // or print (rule) value, or the same with print_ret.
    private static void ThisIsAPrintStatement(InterSchemaNode cons, ref uint whichStatement,
        ref InterSchemaToken? operand1)
    {
        var usesPrintingRuleInBracketsNotation = false;
        whichStatement = Primitives.PrintnumberBip;
        var n = InterSchemas.SecondDarkToken(cons);
        if (n is not null && n.IstType == InterSchemas.OpenRoundIstt)
        {
            n = InterSchemas.NextDarkToken(n);
            var printingRule = n;
            if (printingRule is not null)
            {
                n = InterSchemas.NextDarkToken(n);
                if (n is not null && n.IstType == InterSchemas.CloseRoundIstt)
                {
                    n = InterSchemas.NextDarkToken(n);
                    usesPrintingRuleInBracketsNotation = true;
                    if (Str.Eq(printingRule.Material, Str.Literal("address")))
                    {
                        whichStatement = Primitives.PrintdwordBip;
                        operand1 = n;
                    }
                    else if (Str.Eq(printingRule.Material, Str.Literal("char")))
                    {
                        whichStatement = Primitives.PrintcharBip;
                        operand1 = n;
                    }
                    else if (Str.Eq(printingRule.Material, Str.Literal("string")))
                    {
                        whichStatement = Primitives.PrintstringBip;
                        operand1 = n;
                    }
                    else if (Str.Eq(printingRule.Material, Str.Literal("object")))
                    {
                        whichStatement = Primitives.PrintobjBip;
                        operand1 = n;
                    }
                    else
                    {
                        // Convert this to a function call.
                        var fn = printingRule.Material;
                        if (Str.Eq(fn, Str.Literal("the"))) fn = Str.Literal("DefArt");
                        if (Str.Eq(fn, Str.Literal("The"))) fn = Str.Literal("CDefArt");
                        if (Str.Eq(fn, Str.Literal("a")) || Str.Eq(fn, Str.Literal("an"))) fn = Str.Literal("IndefArt");
                        if (Str.Eq(fn, Str.Literal("A")) || Str.Eq(fn, Str.Literal("An"))) fn = Str.Literal("CIndefArt");
                        if (Str.Eq(fn, Str.Literal("number"))) fn = Str.Literal("LanguageNumber");
                        if (Str.Eq(fn, Str.Literal("name"))) fn = Str.Literal("PrintShortName");
                        if (Str.Eq(fn, Str.Literal("property"))) fn = Str.Literal("DebugProperty");
                        printingRule.Material = fn;

                        cons.ExpressionTokens = printingRule;
                        var openB = InterSchemas.NewToken(InterSchemas.OpenRoundIstt, Str.Literal("("), 0, 0, -1,
                            printingRule.LineOffset);
                        InterSchemas.AddTokenAfter(openB, cons.ExpressionTokens);
                        openB.Next = n;
                        n = openB;
                        while (n is not null && n.Next is not null) n = n.Next;
                        var closeB = InterSchemas.NewToken(InterSchemas.CloseRoundIstt, Str.Literal(")"), 0, 0, -1,
                            printingRule.LineOffset);
                        InterSchemas.AddTokenAfter(closeB, n);
                        whichStatement = 0;
                        operand1 = null;
                    }
                }
            }
        }
        if (!usesPrintingRuleInBracketsNotation)
        {
            var n2 = InterSchemas.SecondDarkToken(cons);
            if (n2 is not null && n2.IstType == InterSchemas.DquotedIstt)
                whichStatement = Primitives.PrintBip;
        }
        if (InterSchemas.OpeningReservedWord(cons) == InterSchemas.PrintretI6rw)
        {
            // Add printing a newline and returning true to the schema.
            var saveNext = cons.NextNode;

            cons.NextNode = InterSchemas.NewNode(cons.ParentSchema, InterSchemas.StatementIsnt, n);
            cons.NextNode.ParentNode = cons.ParentNode;
            cons.NextNode.IsnClarifier = Primitives.PrintBip;
            cons.NextNode.ChildNode = InterSchemas.NewNode(cons.ParentSchema, InterSchemas.ExpressionIsnt, n);
            cons.NextNode.ChildNode.ParentNode = cons.NextNode;
            InterSchemas.AddTokenToNode(cons.NextNode.ChildNode,
                InterSchemas.NewToken(InterSchemas.DquotedIstt, Str.Literal("\n"), 0, 0, -1, 0));

            cons.NextNode.NextNode = InterSchemas.NewNode(cons.ParentSchema, InterSchemas.StatementIsnt, n);
            cons.NextNode.NextNode.ParentNode = cons.ParentNode;
            cons.NextNode.NextNode.IsnClarifier = Primitives.ReturnBip;

            cons.NextNode.NextNode.NextNode = saveNext;
        }
    }

    // Assembly language: @push and @pull become statements; otherwise each operand
    // becomes an expression node, with care over unary minus, sp, -> and ?label.
    private static void AssemblyLine(InterSchemaNode cons, ref uint whichStatement)
    {
        var f = InterSchemas.FirstDarkToken(cons)!;
        if (Str.Eq(f.Material, Str.Literal("@push"))) whichStatement = Primitives.PushBip;
        else if (Str.Eq(f.Material, Str.Literal("@pull"))) whichStatement = Primitives.PullBip;
        else
        {
            cons.IsnType = InterSchemas.AssemblyIsnt;
            InterSchemaNode? prevNode = null;
            for (InterSchemaToken? l = f, n = l?.Next; l is not null; l = n, n = n?.Next)
            {
                if (n is not null && Str.Eq(l.Material, Str.Literal("("))) continue;
                if (n is not null && Str.Eq(l.Material, Str.Literal(")"))) continue;
                if (l.IstType != InterSchemas.WhiteSpaceIstt)
                {
                    var newIsn = InterSchemas.NewNode(cons.ParentSchema, InterSchemas.ExpressionIsnt, n);
                    newIsn.ExpressionTokens = l;
                    l.Next = null;
                    l.Owner = newIsn;
                    if (l.OperationPrimitive != 0)
                    {
                        l.IstType = InterSchemas.IdentifierIstt;
                        l.OperationPrimitive = 0;
                    }
                    if (n is not null && Str.Eq(l.Material, Str.Literal("-")))
                    {
                        l.Material = Str.New();
                        cons.ParentSchema!.Owner.Foundation.WriteTo(l.Material, "-%S", n.Material);
                        l.IstType = InterSchemas.NumberIstt;
                        n = n.Next;
                    }
                    if (Str.Eq(l.Material, Str.Literal("->"))) l.IstType = InterSchemas.AsmArrowIstt;
                    if (Str.Eq(l.Material, Str.Literal("sp"))) l.IstType = InterSchemas.AsmSpIstt;
                    if (Str.Eq(l.Material, Str.Literal("?")) && n is not null)
                    {
                        l.IstType = InterSchemas.AsmLabelIstt;
                        l.Material = n.Material;
                        n = n.Next;
                        if (Str.Eq(l.Material, Str.Literal("~")))
                        {
                            l.IstType = InterSchemas.AsmNegatedLabelIstt;
                            l.Material = n!.Material;
                            n = n.Next;
                        }
                    }
                    if (cons.ChildNode is null) cons.ChildNode = newIsn;
                    else if (prevNode is not null) prevNode.NextNode = newIsn;
                    newIsn.ParentNode = cons;
                    prevNode = newIsn;
                }
            }
            cons.ExpressionTokens = null;
        }
    }

    private static void MakeThisAStatementNode(InterSchemaNode cons, InterSchemaToken first, uint whichStatement,
        int dangleNumber, TextStream? dangleText, InterSchemaToken? operand1, InterSchemaToken? operand2,
        InterSchemaNode? operand2Node)
    {
        var f = cons.ParentSchema!.Owner.Foundation;
        cons.IsnClarifier = whichStatement;
        cons.IsnType = InterSchemas.StatementIsnt;

        // Make the first child.
        var firstChild = InterSchemas.NewNode(cons.ParentSchema, InterSchemas.ExpressionIsnt, first);
        operand1 ??= InterSchemas.SecondDarkToken(cons);
        firstChild.ExpressionTokens = operand1;
        InterSchemas.ChangedTokensOn(firstChild);
        firstChild.NextNode = cons.ChildNode;
        cons.ChildNode = firstChild;
        firstChild.ParentNode = cons;
        cons.ExpressionTokens = null;

        if (whichStatement != Primitives.StoreBip)
        {
            // Dangle the number or text.
            if (dangleNumber >= 0)
            {
                var T = Str.New();
                f.WriteTo(T, "%d", dangleNumber);
                firstChild.ExpressionTokens = InterSchemas.NewToken(InterSchemas.NumberIstt, T, 0, 0, -1, 0);
                firstChild.ExpressionTokens.Owner = firstChild;
            }
            if (Str.Len(dangleText) > 0)
            {
                firstChild.ExpressionTokens = InterSchemas.NewToken(InterSchemas.DquotedIstt, dangleText, 0, 0, -1, 0);
                firstChild.ExpressionTokens.Owner = firstChild;
            }
        }

        // Make the second child.
        if (operand2 is not null)
        {
            var secondChild = InterSchemas.NewNode(cons.ParentSchema, InterSchemas.ExpressionIsnt, first);
            if (whichStatement == Primitives.IfelseBip)
            {
                secondChild.SemicolonTerminated = true;
                secondChild.NextNode = firstChild.NextNode!.NextNode;
                firstChild.NextNode.NextNode = secondChild;
            }
            else
            {
                secondChild.NextNode = firstChild.NextNode;
                firstChild.NextNode = secondChild;
            }
            secondChild.ParentNode = cons;
            secondChild.ExpressionTokens = operand2;
            InterSchemas.ChangedTokensOn(secondChild);
        }
        if (operand2Node is not null)
        {
            operand2Node.NextNode = null;
            firstChild.NextNode!.NextNode = operand2Node;
            operand2Node.ParentNode = cons;
            InterSchemas.ChangedTokensOn(operand2Node.ChildNode);
        }

        if (whichStatement == Primitives.StoreBip)
        {
            // The special case of giving an attribute: this becomes O.P = 1 or 0.
            cons.IsnClarifier = 0;
            cons.IsnType = InterSchemas.ExpressionIsnt;
            var A = cons.ChildNode!;
            var Bn = cons.ChildNode!.NextNode!;
            cons.ChildNode = null;
            cons.ExpressionTokens = A.ExpressionTokens;
            cons.ExpressionTokens!.Next =
                InterSchemas.NewToken(InterSchemas.OperatorIstt, Str.Literal("."), Primitives.PropertyvalueBip, 0, -1, 0);
            cons.ExpressionTokens.Next.Next = Bn.ExpressionTokens;
            cons.ExpressionTokens.Next.Next!.Next =
                InterSchemas.NewToken(InterSchemas.OperatorIstt, Str.Literal("="), Primitives.StoreBip, 0, -1, 0);
            var T = Str.New();
            f.WriteTo(T, "%d", dangleNumber);
            cons.ExpressionTokens.Next.Next.Next.Next = InterSchemas.NewToken(InterSchemas.NumberIstt, T, 0, 0, -1, 0);
            InterSchemas.ChangedTokensOn(cons);
        }
    }

    // ------------------------------------------------------------------------

    public static int BreakForStatements(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.IsnType == InterSchemas.StatementIsnt &&
                isn.IsnClarifier == Primitives.ForBip &&
                !isn.NodeMarked)
            {
                var predicates = isn.ChildNode;
                if (predicates is null || predicates.IsnType != InterSchemas.ExpressionIsnt)
                {
                    I6Errors.IssueAtNode(isn, "malformed 'for' loop");
                    return False;
                }
                var n = predicates.ExpressionTokens;
                var nearbyToken = n;
                var codeNode = predicates.NextNode;
                int bl = 0, cw = 0;
                var from = new InterSchemaToken?[3];
                var to = new InterSchemaToken?[3];
                while (n is not null)
                {
                    if (n.IstType == InterSchemas.OpenRoundIstt)
                    {
                        // (Upstream writes one past the end of its arrays here when a header
                        // has a fourth clause, which is then reported as an error.)
                        if (bl > 0 && cw < 3 && from[cw] is null) from[cw] = n;
                        bl++;
                    }
                    else if (n.IstType == InterSchemas.CloseRoundIstt)
                    {
                        bl--;
                        if (bl == 0)
                            if (!EndAForLoopHeaderClause(isn, n, from, to, ref cw)) return False;
                    }
                    else if (bl == 1)
                    {
                        if (n.IstType == InterSchemas.ColonIstt)
                        {
                            if (!EndAForLoopHeaderClause(isn, n, from, to, ref cw)) return False;
                        }
                        else if (n.IstType == InterSchemas.DcolonIstt)
                        {
                            if (!EndAForLoopHeaderClause(isn, n, from, to, ref cw)) return False;
                            if (!EndAForLoopHeaderClause(isn, n, from, to, ref cw)) return False;
                        }
                        else
                        {
                            if (cw < 3 && from[cw] is null) from[cw] = n;
                        }
                    }
                    n = n.Next;
                }
                if (cw != 3)
                {
                    I6Errors.IssueAtNode(isn, "'for' header with too few clauses");
                    return False;
                }
                for (var i = 0; i < 3; i++)
                {
                    var evalIsn = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.EvalIsnt, nearbyToken);
                    if (i == 0) isn.ChildNode = evalIsn;
                    if (i == 1) isn.ChildNode!.NextNode = evalIsn;
                    if (i == 2)
                    {
                        isn.ChildNode!.NextNode!.NextNode = evalIsn;
                        evalIsn.NextNode = codeNode;
                    }
                    evalIsn.ParentNode = isn;

                    var exprIsn = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, nearbyToken);
                    evalIsn.ChildNode = exprIsn;
                    exprIsn.ParentNode = evalIsn;

                    var m = from[i];
                    while (m is not null && m.IstType == InterSchemas.WhiteSpaceIstt) m = m.Next;
                    exprIsn.ExpressionTokens = m;
                    if (m == to[i]) exprIsn.ExpressionTokens = null;
                    else
                    {
                        while (m is not null)
                        {
                            m.Owner = exprIsn;
                            if (m.Next == to[i]) m.Next = null;
                            m = m.Next;
                        }
                    }
                }
                isn.NodeMarked = true;
                return True;
            }
            if (BreakForStatements(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    private static bool EndAForLoopHeaderClause(InterSchemaNode isn, InterSchemaToken n,
        InterSchemaToken?[] from, InterSchemaToken?[] to, ref int cw)
    {
        if (cw >= 3)
        {
            I6Errors.IssueAtNode(isn, "'for' header with too many clauses");
            return false;
        }
        if (from[cw] is null) to[cw] = null;
        else to[cw] = n;
        if (from[cw] == to[cw])
        {
            from[cw] = null;
            to[cw] = null;
        }
        cw++;
        return true;
    }

    public static int AddMissingBodies(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            var req = 0;
            if (isn.IsnType == InterSchemas.StatementIsnt && isn.IsnClarifier == Primitives.IfBip) req = 2;
            if (isn.IsnType == InterSchemas.StatementIsnt && isn.IsnClarifier == Primitives.IfelseBip) req = 3;
            if (isn.IsnType == InterSchemas.StatementIsnt && isn.IsnClarifier == Primitives.ForBip) req = 4;
            if (isn.IsnType == InterSchemas.StatementIsnt && isn.IsnClarifier == Primitives.WhileBip) req = 2;
            if (isn.IsnType == InterSchemas.StatementIsnt && isn.IsnClarifier == Primitives.ObjectloopBip) req = 2;
            if (req > 0 && !isn.NodeMarked)
            {
                var actual = 0;
                for (var ch = isn.ChildNode; ch is not null; ch = ch.NextNode) actual++;
                if (actual < req - 1 || actual > req)
                {
                    I6Errors.IssueAtNode(isn, "malformed statement");
                    return False;
                }
                if (actual == req - 1)
                {
                    var codeIsn = InterSchemas.NewNodeNearNode(isn.ParentSchema, InterSchemas.CodeIsnt, isn);
                    codeIsn.ParentNode = isn;

                    var ch = isn.ChildNode;
                    while (ch is not null && ch.NextNode is not null) ch = ch.NextNode;
                    ch!.NextNode = codeIsn;

                    InterSchemas.MarkUnclosed(codeIsn);
                    isn.NodeMarked = true;
                    return True;
                }
            }
            if (AddMissingBodies(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int RemoveEmpties(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (InterSchemaNode? prev = null; isn is not null; prev = isn, isn = isn.NextNode)
        {
            if (isn.IsnType == InterSchemas.ExpressionIsnt && isn.ExpressionTokens is null)
            {
                if (prev is not null) prev.NextNode = isn.NextNode;
                else if (par is not null) par.ChildNode = isn.NextNode;
                else isn.ParentSchema!.NodeTree = isn.NextNode;
                return True;
            }
            if (RemoveEmpties(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int OuterSubexpressions(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.IsnType == InterSchemas.ExpressionIsnt)
            {
                var n = InterSchemas.FirstDarkToken(isn);
                if (n is not null && n.IstType == InterSchemas.OpenRoundIstt)
                {
                    var bl = 1;
                    var fails = false;
                    n = InterSchemas.NextDarkToken(n);
                    InterSchemaToken? from = n, to = null;
                    while (n is not null)
                    {
                        if (bl == 0) fails = true;
                        if (n.IstType == InterSchemas.OpenRoundIstt) bl++;
                        else if (n.IstType == InterSchemas.CloseRoundIstt)
                        {
                            bl--;
                            if (bl == 0) to = n;
                        }
                        n = InterSchemas.NextDarkToken(n);
                    }
                    if (!fails && from is not null && to is not null && from != to)
                    {
                        // This expression is entirely in a matching pair of round brackets.
                        var subNode = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, from);
                        subNode.ExpressionTokens = from;
                        for (var l = subNode.ExpressionTokens; l is not null; l = l.Next)
                            if (l.Next == to)
                                l.Next = null;
                        InterSchemas.ChangedTokensOn(subNode);
                        isn.IsnType = InterSchemas.SubexpressionIsnt;
                        isn.ExpressionTokens = null;

                        isn.ChildNode = subNode;
                        subNode.ParentNode = isn;
                        return True;
                    }
                }
            }
            if (OuterSubexpressions(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int TopLevelCommas(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.IsnType == InterSchemas.ExpressionIsnt)
            {
                InterSchemaToken? n = isn.ExpressionTokens, prev = null;
                var bl = 0;
                while (n is not null)
                {
                    if (n.IstType == InterSchemas.OpenRoundIstt) bl++;
                    if (n.IstType == InterSchemas.CloseRoundIstt) bl--;
                    if (n.IstType == InterSchemas.CommaIstt && bl == 0 && prev is not null)
                    {
                        prev.Next = null;
                        prev = n;
                        n = n.Next;
                        while (n is not null && n.IstType == InterSchemas.WhiteSpaceIstt)
                        {
                            prev = n;
                            n = n.Next;
                        }
                        var newIsn = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, n);
                        newIsn.ExpressionTokens = n;
                        newIsn.ParentNode = isn.ParentNode;
                        InterSchemas.ChangedTokensOn(newIsn);
                        var saved = isn.NextNode;
                        isn.NextNode = newIsn;
                        newIsn.NextNode = saved;
                        newIsn.SemicolonTerminated = isn.SemicolonTerminated;
                        return True;
                    }
                    prev = n;
                    n = n.Next;
                }
            }
            if (TopLevelCommas(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int MultipleCaseValues(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.IsnClarifier == Primitives.CaseBip && isn.ChildNode is not null)
            {
                var A = isn.ChildNode;
                var Bn = isn.ChildNode.NextNode;
                if (Bn is not null && Bn.NextNode is not null)
                {
                    var C = InterSchemas.NewNodeNearNode(isn.ParentSchema, InterSchemas.OperationIsnt, A);
                    C.IsnClarifier = Primitives.AlternativecaseBip;
                    C.ChildNode = A;
                    A.ParentNode = C;
                    Bn.ParentNode = C;
                    isn.ChildNode = C;
                    C.NextNode = Bn.NextNode;
                    Bn.NextNode = null;
                    C.ParentNode = isn;
                    return True;
                }
            }
            if (MultipleCaseValues(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int StripAllWhiteSpace(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.ExpressionTokens is not null && isn.ExpressionTokens.IstType == InterSchemas.WhiteSpaceIstt)
            {
                isn.ExpressionTokens = isn.ExpressionTokens.Next;
                return True;
            }
            var d = 0;
            var prev = isn.ExpressionTokens;
            if (prev is not null)
            {
                var n = prev.Next;
                while (n is not null)
                {
                    if (n.IstType == InterSchemas.WhiteSpaceIstt)
                    {
                        prev.Next = n.Next;
                        d++;
                    }
                    prev = n;
                    n = n.Next;
                }
            }
            if (d > 0) return True;
            if (StripAllWhiteSpace(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    // ------------------------------------------------------------------------
    // The debracket ramification

    public static int Debracket(InterSchemaNode? par, InterSchemaNode? isn)
    {
        if (OuterSubexpressions(par, isn) != False) return True;
        if (OpSubexpressions(par, isn) != False) return True;
        if (PlaceCalls(par, isn) != False) return True;
        return False;
    }

    public static int OpSubexpressions(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (!isn.NodeMarked && isn.IsnType == InterSchemas.ExpressionIsnt)
            {
                isn.NodeMarked = true;
                InterSchemaToken? n;
                uint finalOperation = 0;
                InterSchemaToken? finalOpToken = null;

                // Find the lowest-precedence top level operator, if any; "in" counts
                // as an operator only when used infix.
                var bl = 0;
                var f = InterSchemas.FirstDarkToken(isn);
                for (n = f; n is not null; n = InterSchemas.NextDarkToken(n))
                {
                    if (n.IstType == InterSchemas.OpenRoundIstt) bl++;
                    if (n.IstType == InterSchemas.CloseRoundIstt) bl--;
                    if (bl == 0 && n.IstType == InterSchemas.OperatorIstt)
                    {
                        var thisOperator = n.OperationPrimitive;
                        if (thisOperator == Primitives.InBip &&
                            (n == f || InterSchemas.NextDarkToken(n) is null))
                        {
                            n.IstType = InterSchemas.IdentifierIstt;
                            n.OperationPrimitive = 0;
                        }
                        else
                        {
                            if (PreferOver(thisOperator, finalOperation))
                            {
                                finalOpToken = n;
                                finalOperation = thisOperator;
                            }
                        }
                    }
                }

                if (finalOpToken is not null)
                {
                    InterSchemaToken? from = InterSchemas.FirstDarkToken(isn), to = finalOpToken;
                    bool hasLeftOperand = false, hasRightOperand = false;
                    if (from != to)
                    {
                        var leftOperandNode = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, from);
                        leftOperandNode.ExpressionTokens = from;
                        for (var l = leftOperandNode.ExpressionTokens; l is not null; l = l.Next)
                            if (l.Next == to)
                                l.Next = null;
                        InterSchemas.ChangedTokensOn(leftOperandNode);
                        isn.ChildNode = leftOperandNode;
                        leftOperandNode.ParentNode = isn;
                        hasLeftOperand = true;
                    }
                    from = InterSchemas.NextDarkToken(finalOpToken);
                    if (from is not null)
                    {
                        var rightOperandNode = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, from);
                        rightOperandNode.ExpressionTokens = from;
                        InterSchemas.ChangedTokensOn(rightOperandNode);
                        if (isn.ChildNode is null)
                            isn.ChildNode = rightOperandNode;
                        else
                            isn.ChildNode.NextNode = rightOperandNode;
                        rightOperandNode.ParentNode = isn;
                        hasRightOperand = true;
                    }

                    // Work out which operation is implied by the operator.
                    isn.IsnType = InterSchemas.OperationIsnt;
                    isn.ExpressionTokens = null;
                    isn.IsnClarifier = finalOperation;
                    if (finalOperation == Primitives.MinusBip && !hasLeftOperand)
                        isn.IsnClarifier = Primitives.UnaryminusBip;
                    if (finalOperation == Primitives.PostincrementBip && !hasLeftOperand)
                        isn.IsnClarifier = Primitives.PreincrementBip;
                    if (finalOperation == Primitives.PostdecrementBip && !hasLeftOperand)
                        isn.IsnClarifier = Primitives.PredecrementBip;
                    if (finalOperation == Primitives.PropertyvalueBip && !hasLeftOperand)
                    {
                        isn.IsnType = InterSchemas.LabelIsnt;
                        isn.IsnClarifier = 0;
                    }
                    else
                    {
                        var a = 0;
                        if (hasLeftOperand) a++;
                        if (hasRightOperand) a++;
                        if (a != I6Operators.Arity(isn.IsnClarifier))
                        {
                            var msg = Str.New();
                            isn.ParentSchema!.Owner.Foundation.WriteTo(msg, "operator '%S' used with %d not %d operand(s)",
                                I6Operators.I6NotationFor(isn.IsnClarifier),
                                a, I6Operators.Arity(isn.IsnClarifier));
                            I6Errors.IssueAtNode(isn, msg);
                            return False;
                        }
                    }
                    return True;
                }
            }
            if (OpSubexpressions(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    /// <summary>Left versus right associativity between least-precedence operators.</summary>
    public static bool PreferOver(uint p, uint existing)
    {
        if (existing == 0) return true;
        if (I6Operators.Precedence(p) < I6Operators.Precedence(existing)) return true;
        if (I6Operators.Precedence(p) == I6Operators.Precedence(existing) &&
            I6Operators.RightAssociative(p) &&
            I6Operators.Arity(p) == 2 &&
            I6Operators.Arity(existing) == 2) return true;
        return false;
    }

    public static int PlaceCalls(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.IsnType == InterSchemas.ExpressionIsnt)
            {
                if (isn.ExpressionTokens is not null &&
                    isn.ExpressionTokens.IstType == InterSchemas.OpenRoundIstt)
                {
                    // Maybe the function is itself a bracketed term, as in (array->2)(7).
                    int bl = 0, termCount = 0, tops = 0;
                    InterSchemaToken? opener = null, closer = null;
                    for (var n = isn.ExpressionTokens; n is not null; n = n.Next)
                    {
                        if (n.IstType == InterSchemas.OpenRoundIstt)
                        {
                            bl++;
                            if (bl == 1)
                            {
                                opener = n;
                                closer = null;
                                termCount++;
                            }
                        }
                        else if (n.IstType == InterSchemas.CloseRoundIstt)
                        {
                            bl--;
                            if (bl == 0) closer = n;
                        }
                        else if (bl == 0) tops++;
                    }
                    if (termCount == 2 && tops == 0 && opener is not null && closer is not null)
                    {
                        CallBracketsFound(isn, opener, closer);
                        return True;
                    }
                }
                {
                    // Or maybe the function is not bracketed.
                    var n = isn.ExpressionTokens;
                    InterSchemaToken? opener = null, closer = null;
                    int preCount = 0, preBracings = 0, postCount = 0, bl = 0;
                    var veto = false;
                    while (n is not null)
                    {
                        if (n.IstType == InterSchemas.OpenRoundIstt)
                        {
                            bl++;
                            if (bl == 1)
                            {
                                if (opener is null) opener = n;
                                else veto = true;
                            }
                        }
                        else if (n.IstType == InterSchemas.CloseRoundIstt)
                        {
                            bl--;
                            if (bl == 0 && closer is null) closer = n;
                        }
                        else if (bl == 0 && n.IstType != InterSchemas.InlineIstt)
                        {
                            if (opener is null) preCount++;
                            if (opener is not null && closer is not null) postCount++;
                        }
                        else if (bl == 0)
                        {
                            if (opener is null) preBracings++;
                        }
                        n = n.Next;
                    }
                    if ((preCount == 1 || (preCount == 0 && preBracings > 0)) &&
                        postCount == 0 && opener is not null && closer is not null && !veto)
                    {
                        CallBracketsFound(isn, opener, closer);
                        return True;
                    }
                }
            }
            if (PlaceCalls(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    private static void CallBracketsFound(InterSchemaNode isn, InterSchemaToken opener, InterSchemaToken closer)
    {
        InterSchemaToken? from = isn.ExpressionTokens, to = opener, resume = opener.Next;
        RelegateNode(isn, from, to);
        var n = resume;
        from = n;
        var bl = 0;
        while (n != closer && n is not null)
        {
            if (n.IstType == InterSchemas.OpenRoundIstt) bl++;
            if (n.IstType == InterSchemas.CloseRoundIstt) bl--;
            if (bl == 0 && n.IstType == InterSchemas.CommaIstt)
            {
                to = n;
                resume = n.Next;
                RelegateNode(isn, from, to);
                from = resume;
                n = from;
            }
            else
            {
                n = n.Next;
            }
        }
        to = closer;
        RelegateNode(isn, from, to);

        isn.ExpressionTokens = null;
        isn.IsnType = InterSchemas.CallIsnt;
    }

    private static void RelegateNode(InterSchemaNode isn, InterSchemaToken? from, InterSchemaToken? to)
    {
        if (from is not null && to is not null && from != to)
        {
            var newIsn = InterSchemas.NewNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, from);
            newIsn.ExpressionTokens = from;
            for (var l = newIsn.ExpressionTokens; l is not null; l = l.Next)
                if (l.Next == to)
                    l.Next = null;
            InterSchemas.ChangedTokensOn(newIsn);
            if (isn.ChildNode is null)
            {
                isn.ChildNode = newIsn;
            }
            else
            {
                var xisn = isn.ChildNode;
                while (xisn is not null && xisn.NextNode is not null) xisn = xisn.NextNode;
                xisn!.NextNode = newIsn;
            }
            newIsn.ParentNode = isn;
        }
    }

    public static int ImpliedReturnValues(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (InterSchemaNode? prev = null; isn is not null; prev = isn, isn = isn.NextNode)
        {
            if (isn.IsnType == InterSchemas.StatementIsnt &&
                isn.IsnClarifier == Primitives.ReturnBip && isn.ChildNode is null)
            {
                var one = InterSchemas.NewNodeNearNode(isn.ParentSchema, InterSchemas.ExpressionIsnt, isn);
                one.ExpressionTokens = InterSchemas.NewToken(InterSchemas.NumberIstt, Str.Literal("1"), 0, 0, -1, 0);
                one.ExpressionTokens.Owner = one;
                isn.ChildNode = one;
                one.ParentNode = isn;
                return True;
            }
            if (ImpliedReturnValues(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int MessageCalls(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (InterSchemaNode? prev = null; isn is not null; prev = isn, isn = isn.NextNode)
        {
            if (isn.IsnType == InterSchemas.OperationIsnt &&
                isn.IsnClarifier == Primitives.PropertyvalueBip &&
                isn.ChildNode is not null && isn.ChildNode.NextNode is not null &&
                isn.ChildNode.NextNode.IsnType == InterSchemas.CallIsnt)
            {
                var obj = isn.ChildNode;
                var message = isn.ChildNode.NextNode.ChildNode!;
                var args = isn.ChildNode.NextNode.ChildNode!.NextNode;
                isn.IsnType = InterSchemas.MessageIsnt;
                isn.IsnClarifier = 0;
                obj.NextNode = message;
                message.ParentNode = isn;
                message.NextNode = args;
                if (message.IsnType == InterSchemas.ExpressionIsnt)
                {
                    var n = message.ExpressionTokens;
                    if (n is not null && Str.Eq(n.Material, Str.Literal("call")))
                    {
                        obj.NextNode = args;
                        isn.IsnType = InterSchemas.CallmessageIsnt;
                    }
                }
                while (args is not null)
                {
                    args.ParentNode = isn;
                    args = args.NextNode;
                }
                return True;
            }
            if (MessageCalls(isn, isn.ChildNode) != False) return True;
        }
        return False;
    }

    public static int SanityCheck(InterSchemaNode? par, InterSchemaNode? isn)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.IsnType == InterSchemas.ExpressionIsnt)
            {
                var asm = false;
                for (var t = isn.ExpressionTokens; t is not null; t = t.Next)
                {
                    switch (t.IstType)
                    {
                        case InterSchemas.OpcodeIstt: asm = true; break;
                        case InterSchemas.RawIstt: I6Errors.IssueAtNode(isn, "malformed expression"); break;
                        case InterSchemas.OpenBraceIstt: I6Errors.IssueAtNode(isn, "unexpected '{'"); break;
                        case InterSchemas.CloseBraceIstt: I6Errors.IssueAtNode(isn, "unexpected '}'"); break;
                        case InterSchemas.OpenRoundIstt: I6Errors.IssueAtNode(isn, "unexpected '('"); break;
                        case InterSchemas.CloseRoundIstt: I6Errors.IssueAtNode(isn, "unexpected ')'"); break;
                        case InterSchemas.CommaIstt: I6Errors.IssueAtNode(isn, "unexpected ','"); break;
                        case InterSchemas.DividerIstt: I6Errors.IssueAtNode(isn, "malformed expression"); break;
                        case InterSchemas.ReservedIstt:
                            {
                                var msg = Str.New();
                                isn.ParentSchema!.Owner.Foundation.WriteTo(msg,
                                    "unexpected use of reserved word '%S'", t.Material);
                                I6Errors.IssueAtNode(isn, msg);
                                break;
                            }
                        case InterSchemas.ColonIstt: I6Errors.IssueAtNode(isn, "unexpected ':'"); break;
                        case InterSchemas.DcolonIstt:
                            I6Errors.IssueAtNode(isn, "the Inform 6 '::' operator is unsupported");
                            break;
                        case InterSchemas.OperatorIstt: I6Errors.IssueAtNode(isn, "unexpected operator"); break;
                    }
                    if (t.IstType == InterSchemas.NumberIstt && t.Next is not null &&
                        t.Next.IstType == InterSchemas.NumberIstt && !asm)
                        I6Errors.IssueAtNode(isn, "two consecutive numbers");
                }
                if (isn.ChildNode is not null) I6Errors.IssueAtNode(isn, "malformed expression");
            }
            else
            {
                if (isn.ExpressionTokens is not null) I6Errors.IssueAtNode(isn, "syntax error");
            }
            if (isn.IsnType == InterSchemas.StatementIsnt && isn.IsnClarifier == Primitives.CaseBip)
            {
                if (isn.ChildNode is not null && isn.ChildNode.IsnType == InterSchemas.ExpressionIsnt)
                    CheckForTo(isn, isn.ChildNode);
            }
            if (isn.IsnType == InterSchemas.OperationIsnt && isn.IsnClarifier == Primitives.AlternativecaseBip)
            {
                if (isn.ChildNode is not null && isn.ChildNode.IsnType == InterSchemas.ExpressionIsnt)
                    CheckForTo(isn, isn.ChildNode);
                if (isn.ChildNode is not null && isn.ChildNode.NextNode is not null &&
                    isn.ChildNode.NextNode.IsnType == InterSchemas.ExpressionIsnt)
                    CheckForTo(isn, isn.ChildNode.NextNode);
            }
            SanityCheck(isn, isn.ChildNode);
        }
        return False;
    }

    public static void CheckForTo(InterSchemaNode par, InterSchemaNode isn)
    {
        for (var t = isn.ExpressionTokens; t is not null; t = t.Next)
            if (t.IstType == InterSchemas.IdentifierIstt && Str.Eq(t.Material, Str.Literal("to")))
                I6Errors.IssueAtNode(isn, "'to' ranges are unsupported in switch cases");
    }
}
