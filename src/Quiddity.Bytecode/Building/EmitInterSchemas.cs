// Ported from Inform 7, inter/building-module: Chapter 2/Emitting Inter Schemas.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>
/// Compiles a braced command such as <c>{-by-reference:X}</c> found in a schema
/// (upstream's <c>inline_command_handler</c> function pointer). <paramref name="L"/>
/// is the label text being built, when the command is part of a label name.
/// </summary>
public delegate void InlineCommandHandler(ValueHolster VH, InterSchemaToken t, object? opaqueState, int primCat,
    TextStream? L);

/// <summary>
/// Compiles Inform 7 source text placed between <c>(+</c> and <c>+)</c> in a schema
/// (upstream's <c>i7_source_handler</c> function pointer).
/// </summary>
public delegate void I7SourceHandler(ValueHolster VH, TextStream? S, object? opaqueState, int primCat);

/// <summary>Compiling Inter code from an inter schema (upstream's <c>EmitInterSchemas::</c>).</summary>
public static class EmitInterSchemas
{
    /// <summary>
    /// Compiles code from <paramref name="sch"/> at the current write position in
    /// <paramref name="I"/>, in void or value context as <paramref name="VH"/> says.
    /// Errors found are attached to the schema.
    /// </summary>
    public static void Emit(InterTree I, ValueHolster VH, InterSchema sch, IdentifierFinder finder,
        InlineCommandHandler? inlineCommandHandler, I7SourceHandler? i7SourceHandler, object? opaqueState)
    {
        // Reset the write position if we're in the middle of a switch statement.
        if (sch.MidCase) Produce.SetLevelToCurrentCodeBlockPlus(I, 4);

        // Recursively deal with conditional compilation.
        var again = true;
        while (again)
        {
            again = false;
            for (var node = sch.NodeTree; node is not null; node = node.NextNode)
                if (ProcessConditionals(I, node, finder))
                    again = true;
        }

        // Traverse the tree, compiling each node.
        var primCat = Primitives.CodePrimCat;
        if (VH.VhmodeWanted == Holsters.InterValVhmode) primCat = Primitives.ValPrimCat;
        else if (VH.VhmodeWanted != Holsters.InterVoidVhmode)
            throw new InternalErrorException("must emit schemas in INTER_VAL_VHMODE or INTER_VOID_VHMODE");

        for (var node = sch.NodeTree; node is not null; node = node.NextNode)
            EmitRecursively(I, node, VH, sch, opaqueState, primCat, finder, inlineCommandHandler, i7SourceHandler);
    }

    /// <summary>
    /// Resolves one innermost conditional-compilation directive, returning true if it
    /// did, so that it should be called again.
    /// </summary>
    public static bool ProcessConditionals(InterTree I, InterSchemaNode? dirNode, IdentifierFinder finder)
    {
        if (dirNode is null) return false;
        if (dirNode.BlockedByConditional) return false;
        if (dirNode.IsnType == InterSchemas.DirectiveIsnt &&
            (dirNode.DirClarifier == InterSchemas.IfdefI6rw ||
                dirNode.DirClarifier == InterSchemas.IfndefI6rw ||
                dirNode.DirClarifier == InterSchemas.IftrueI6rw ||
                dirNode.DirClarifier == InterSchemas.IffalseI6rw))
        {
            var b = BuildingModule.Of(I);
            var f = b.Foundation;
            f.LogIf(b.SchemaCompilationDA, "Conditional directive in schema!\n");
            InterSchemaNode? ifnotNode = null, endifNode = null;

            // Find the clauses of the conditional we will resolve: an innermost one.
            var at = dirNode.NextNode;
            while (at is not null)
            {
                if (!at.BlockedByConditional)
                {
                    if (at.DirClarifier == InterSchemas.IfdefI6rw) { dirNode = at; ifnotNode = null; }
                    if (at.DirClarifier == InterSchemas.IfndefI6rw) { dirNode = at; ifnotNode = null; }
                    if (at.DirClarifier == InterSchemas.IftrueI6rw) { dirNode = at; ifnotNode = null; }
                    if (at.DirClarifier == InterSchemas.IffalseI6rw) { dirNode = at; ifnotNode = null; }
                    if (at.DirClarifier == InterSchemas.IfnotI6rw) { ifnotNode = at; }
                    if (at.DirClarifier == InterSchemas.EndifI6rw) { endifNode = at; break; }
                }
                at = at.NextNode;
            }
            if (endifNode is null)
            {
                I6Errors.IssueAtNode(dirNode, "no matching '#endif'");
                return false;
            }

            // Work out what the condition is: only #ifdef SYMBOL; or #iftrue SYMBOL == N;
            // and the like are recognised.
            TextStream? symbolToCheck;
            TextStream? valueToCheck = null;
            uint operationToCheck = 0;
            if (dirNode.DirClarifier == InterSchemas.IfdefI6rw ||
                dirNode.DirClarifier == InterSchemas.IfndefI6rw)
            {
                if (dirNode.ChildNode is null ||
                    dirNode.ChildNode.ExpressionTokens is null)
                {
                    I6Errors.IssueAtNode(dirNode, "bare '#ifdef' or '#ifndef'");
                    return false;
                }
                symbolToCheck = dirNode.ChildNode.ExpressionTokens.Material;
            }
            else
            {
                var toEval = dirNode.ChildNode;
                while (toEval is not null && toEval.IsnType == InterSchemas.SubexpressionIsnt)
                    toEval = toEval.ChildNode;
                if (toEval is null || toEval.ChildNode is null ||
                    toEval.ChildNode.ExpressionTokens is null)
                {
                    I6Errors.IssueAtNode(dirNode, "malformed '#if...'");
                    return false;
                }
                symbolToCheck = toEval.ChildNode.ExpressionTokens.Material;
                operationToCheck = toEval.IsnClarifier;
                valueToCheck = toEval.ChildNode.NextNode!.ExpressionTokens!.Material;
            }
            f.LogIf(b.SchemaCompilationDA, "Means checking %S\n", symbolToCheck);
            if (valueToCheck is not null) f.LogIf(b.SchemaCompilationDA, "Against %S\n", valueToCheck);

            // Find out whether this symbol is defined, and if so, what its value is.
            int val = -1;
            var def = false;
            if (Str.Eq(symbolToCheck, Str.Literal("#version_number")))
            {
                val = 8;
                def = true;
            }
            else if (Str.Eq(symbolToCheck, Str.Literal("STRICT_MODE")))
            {
                def = true;
            }
            else
            {
                var globalFinder = finder.Copy();
                IdentifierFinders.NextPriority(ref globalFinder,
                    InterPackage.Scope(LargeScale.ArchitecturePackage(I)));
                var symb = IdentifierFinders.Find(I, symbolToCheck, globalFinder);
                symb = Wiring.CableEnd(symb);
                f.LogIf(b.SchemaCompilationDA, "Symb is $3\n", symb);
                if (InterSymbol.IsDefined(symb))
                {
                    def = true;
                    val = InterSymbol.EvaluateToInt(symb!);
                }
            }
            f.LogIf(b.SchemaCompilationDA, "Defined: %d, value: %d\n", def ? 1 : 0, val);

            // Decide whether the condition is met or not.
            var decision = true;
            if (dirNode.DirClarifier == InterSchemas.IfndefI6rw ||
                dirNode.DirClarifier == InterSchemas.IfdefI6rw) decision = def;
            else
            {
                var h = Str.Atoi(valueToCheck, 0);
                f.LogIf(b.SchemaCompilationDA, "Want value %d\n", h);
                if (operationToCheck == Primitives.EqBip) decision = val == h;
                if (operationToCheck == Primitives.NeBip) decision = val != h;
                if (operationToCheck == Primitives.GeBip) decision = val >= h;
                if (operationToCheck == Primitives.GtBip) decision = val > h;
                if (operationToCheck == Primitives.LeBip) decision = val <= h;
                if (operationToCheck == Primitives.LtBip) decision = val < h;
            }

            if (dirNode.DirClarifier == InterSchemas.IfndefI6rw) decision = !decision;
            if (dirNode.DirClarifier == InterSchemas.IffalseI6rw) decision = !decision;

            // Mark the three clause nodes as blocked.
            dirNode.BlockedByConditional = true;
            endifNode.BlockedByConditional = true;
            if (ifnotNode is not null) ifnotNode.BlockedByConditional = true;

            if (!decision)
            {
                // Mark the if body as blocked.
                InterSchemaNode? n = dirNode;
                while (n is not null && n != endifNode && n != ifnotNode)
                {
                    n.BlockedByConditional = true;
                    n = n.NextNode;
                }
            }
            else
            {
                // Mark the if-not body as blocked.
                var n = ifnotNode;
                while (n is not null && n != endifNode)
                {
                    n.BlockedByConditional = true;
                    n = n.NextNode;
                }
            }

            if (f.DebuggingLog.AspectSwitchedOn(b.SchemaCompilationDA))
            {
                f.Log("--- Resulting in: ---\n");
                for (var n = dirNode; n is not null; n = n.NextNode)
                    InterSchemas.LogJust(f, n, 0);
                f.Log("------\n");
            }
            return true;
        }
        for (dirNode = dirNode.ChildNode; dirNode is not null; dirNode = dirNode.NextNode)
            if (ProcessConditionals(I, dirNode, finder))
                return true;
        return false;
    }

    /// <summary>
    /// Compiles code for one node, recursing downwards only as each kind of node
    /// requires; no children of nodes blocked by conditional compilation are visited.
    /// </summary>
    public static void EmitRecursively(InterTree I, InterSchemaNode? node, ValueHolster VH, InterSchema sch,
        object? opaqueState, int primCat, IdentifierFinder finder,
        InlineCommandHandler? inlineCommandHandler, I7SourceHandler? i7SourceHandler)
    {
        if (node is null || node.BlockedByConditional) return;

        void Recurse(InterSchemaNode? n, int pc) =>
            EmitRecursively(I, n, VH, sch, opaqueState, pc, finder, inlineCommandHandler, i7SourceHandler);

        var b = BuildingModule.Of(I);
        switch (node.IsnType)
        {
            case InterSchemas.AssemblyIsnt:
                {
                    if (primCat != Primitives.CodePrimCat)
                    {
                        I6Errors.IssueAtNode(node, "assembly language unexpected here");
                        return;
                    }
                    var at = node.ChildNode;
                    if (at is not null)
                    {
                        TextStream? opcodeText = null;
                        if (at.IsnType == InterSchemas.ExpressionIsnt)
                        {
                            var tok = at.ExpressionTokens!;
                            if (tok.IstType == InterSchemas.OpcodeIstt && tok.Next is null)
                                opcodeText = tok.Material;
                        }
                        if (opcodeText is null)
                        {
                            I6Errors.IssueAtNode(node, "assembly language malformed here");
                            return;
                        }
                        Produce.InvAssembly(I, opcodeText);
                        Produce.Down(I);
                        for (at = at.NextNode; at is not null; at = at.NextNode)
                            Recurse(at, Primitives.ValPrimCat);
                        Produce.Up(I);
                    }
                    break;
                }
            case InterSchemas.CallIsnt:
                if (node.ChildNode is not null)
                {
                    InterSchemaToken? externalTok = null;
                    var at = node.ChildNode;
                    InterSymbol? toCall = null;
                    uint bipForBuiltinFn = 0;
                    if (at.IsnType == InterSchemas.ExpressionIsnt)
                    {
                        var tok = at.ExpressionTokens!;
                        if (tok.IstType == InterSchemas.IdentifierIstt && tok.Next is null)
                        {
                            // Work out what function or primitive to call or invoke.
                            if (Str.PrefixEq(tok.Material, Str.Literal("external__"), 10))
                            {
                                externalTok = tok;
                                bipForBuiltinFn = Primitives.ExternalcallBip;
                                externalTok.IstType = InterSchemas.DquotedIstt;
                            }
                            else if (Str.Eq(tok.Material, Str.Literal("random")))
                            {
                                bipForBuiltinFn = Primitives.RandomBip;
                                at = at.NextNode;
                            }
                            else if (Str.Eq(tok.Material, Str.Literal("child")))
                            {
                                bipForBuiltinFn = Primitives.ChildBip;
                                at = at.NextNode;
                            }
                            else if (Str.Eq(tok.Material, Str.Literal("children")))
                            {
                                bipForBuiltinFn = Primitives.ChildrenBip;
                                at = at.NextNode;
                            }
                            else if (Str.Eq(tok.Material, Str.Literal("parent")))
                            {
                                bipForBuiltinFn = Primitives.ParentBip;
                                at = at.NextNode;
                            }
                            else if (Str.Eq(tok.Material, Str.Literal("sibling")))
                            {
                                bipForBuiltinFn = Primitives.SiblingBip;
                                at = at.NextNode;
                            }
                            else if (Str.Eq(tok.Material, Str.Literal("metaclass")))
                            {
                                bipForBuiltinFn = Primitives.MetaclassBip;
                                at = at.NextNode;
                            }
                            else if (Str.Eq(tok.Material, Str.Literal("indirect")))
                            {
                                at = at.NextNode;
                            }
                            else if (Str.Eq(tok.Material, Str.Literal("glk")))
                            {
                                I6Errors.IssueAtNode(node, "the glk() function is now unsupported");
                                return;
                            }
                            else
                            {
                                toCall = IdentifierFinders.FindToken(I, tok, finder);
                                if (InterSymbol.IsLocal(toCall)) toCall = null;
                                if (toCall is not null)
                                {
                                    var D = toCall.DefinitionNode;
                                    if (Inode.Is(D, InterInstruction.VariableIst)) toCall = null;
                                }
                            }
                        }
                    }

                    // Compile the invocation.
                    if (bipForBuiltinFn > 0)
                    {
                        Produce.InvPrimitive(I, bipForBuiltinFn);
                    }
                    else if (toCall is not null)
                    {
                        Produce.InvCallSymbol(I, toCall);
                        at = at!.NextNode;
                    }
                    else
                    {
                        var argc = 0;
                        for (var n = node.ChildNode; n is not null; n = n.NextNode)
                        {
                            if (n.ExpressionTokens is not null &&
                                n.ExpressionTokens.InlineCommand == InterSchemas.CombineIsinc) argc++;
                            argc++;
                        }
                        var BIP = Primitives.BipForIndirectCallReturningValue(argc - 1);
                        Produce.InvPrimitive(I, BIP);
                    }
                    Produce.Down(I);
                    for (; at is not null; at = at.NextNode) Recurse(at, Primitives.ValPrimCat);
                    Produce.Up(I);
                    if (externalTok is not null) externalTok.IstType = InterSchemas.IdentifierIstt;
                }
                break;
            case InterSchemas.CallmessageIsnt:
                if (node.ChildNode is not null)
                {
                    var at = node.ChildNode;
                    var argc = 0;
                    for (var n = node.ChildNode; n is not null; n = n.NextNode) argc++;
                    if (argc > 4)
                    {
                        I6Errors.IssueAtNode(node, "too many arguments for call-message");
                        return;
                    }
                    var BIP = Primitives.BipForIndirectCallReturningValue(argc - 1);
                    Produce.InvPrimitive(I, BIP);
                    Produce.Down(I);
                    for (; at is not null; at = at.NextNode) Recurse(at, Primitives.ValPrimCat);
                    Produce.Up(I);
                }
                break;
            case InterSchemas.CodeIsnt:
                if (primCat != Primitives.CodePrimCat)
                {
                    I6Errors.IssueAtNode(node, "unexpected '{ ... }' code block");
                    return;
                }
                if (!node.Unopened)
                {
                    Produce.Code(I);
                    Produce.Down(I);
                }
                for (var at = node.ChildNode; at is not null; at = at.NextNode)
                    Recurse(at, Primitives.CodePrimCat);
                if (!node.Unclosed)
                {
                    Produce.Up(I);
                }
                if (node.Unopened) Produce.SetLevelToCurrentCodeBlockPlus(I, 0);
                break;
            case InterSchemas.DirectiveIsnt:
                // Conditional directives have already been taken care of: the only other
                // directive valid inside a function body is OrigSource.
                if (node.DirClarifier == InterSchemas.OrigsourceI6rw)
                {
                    TextStream? origfilename = null;
                    var origlinenum = 0;
                    if (node.ChildNode is not null)
                    {
                        origfilename = node.ChildNode.ExpressionTokens!.Material;
                        if (node.ChildNode.ExpressionTokens.Next is not null)
                            origlinenum = Str.Atoi(node.ChildNode.ExpressionTokens.Next.Material, 0);
                    }
                    Produce.Provenance(I, Bytecode.Provenance.AtFileAndLine(origfilename, origlinenum));
                }
                else
                {
                    I6Errors.IssueAtNode(node, "misplaced directive");
                    return;
                }
                break;
            case InterSchemas.EvalIsnt:
                if (primCat != Primitives.CodePrimCat && primCat != Primitives.ValPrimCat)
                {
                    I6Errors.IssueAtNode(node, "expression in unexpected place");
                    return;
                }
                if (node.ChildNode is null) Produce.Val(I, b.KValue, InterValuePairs.Number(1));
                else
                {
                    var d = 0;
                    for (var at = node.ChildNode; at is not null; at = at.NextNode)
                    {
                        if (at.NextNode is not null)
                        {
                            d++;
                            Produce.InvPrimitive(I, Primitives.SequentialBip);
                            Produce.Down(I);
                        }
                        Recurse(at, Primitives.ValPrimCat);
                    }
                    while (d > 0)
                    {
                        Produce.Up(I);
                        d--;
                    }
                }
                break;
            case InterSchemas.ExpressionIsnt:
                {
                    bool serialEvaluateUs = false, referenceMe = false, printRetMe = false;

                    // Decide whether exceptional expression modes apply: at most one can.
                    var evaluationsToPerform = 0;
                    for (var t = node.ExpressionTokens; t is not null; t = t.Next)
                        evaluationsToPerform++;
                    if (evaluationsToPerform > 1)
                    {
                        if (primCat == Primitives.ValPrimCat) serialEvaluateUs = true;
                    }
                    else if (evaluationsToPerform == 1)
                    {
                        if (primCat == Primitives.CodePrimCat &&
                            node.ExpressionTokens!.IstType == InterSchemas.DquotedIstt)
                            printRetMe = true;
                    }
                    if (primCat == Primitives.RefPrimCat) referenceMe = true;

                    if (serialEvaluateUs)
                    {
                        Produce.Evaluation(I);
                        Produce.Down(I);
                    }
                    if (referenceMe)
                    {
                        Produce.Reference(I);
                        Produce.Down(I);
                    }
                    if (printRetMe)
                    {
                        Produce.InvPrimitive(I, Primitives.PrintBip);
                        Produce.Down(I);
                    }

                    for (var t = node.ExpressionTokens; t is not null; t = t.Next)
                        if (!EvaluateThisToken(I, b, node, t, VH, opaqueState, primCat, finder,
                            inlineCommandHandler, i7SourceHandler)) return;

                    if (printRetMe)
                    {
                        Produce.Up(I);
                        Produce.InvPrimitive(I, Primitives.PrintnlBip);
                        Produce.Rtrue(I);
                    }
                    if (referenceMe) Produce.Up(I);
                    if (serialEvaluateUs) Produce.Up(I);
                    break;
                }
            case InterSchemas.LabelIsnt:
                {
                    if (primCat != Primitives.CodePrimCat)
                    {
                        I6Errors.IssueAtNode(node, "label in unexpected place");
                        return;
                    }
                    var L = Str.New();
                    Writers.WriteLiteral(L, ".");
                    for (var at = node.ChildNode; at is not null; at = at.NextNode)
                    {
                        for (var t = at.ExpressionTokens; t is not null; t = t.Next)
                        {
                            if (t.IstType == InterSchemas.IdentifierIstt)
                            {
                                b.Foundation.WriteTo(L, "%S", t.Material);
                            }
                            else if (t.IstType == InterSchemas.InlineIstt &&
                                (t.InlineCommand == InterSchemas.LabelIsinc ||
                                    t.InlineCommand == InterSchemas.CounterUpIsinc ||
                                    t.InlineCommand == InterSchemas.CounterDownIsinc))
                            {
                                var VN = Holsters.New(Holsters.InterDataVhmode);
                                inlineCommandHandler?.Invoke(VN, t, opaqueState, Primitives.ValPrimCat, L);
                            }
                            else
                            {
                                var msg = Str.New();
                                b.Foundation.WriteTo(msg, "expected label name but found '%S'", t.Material);
                                I6Errors.IssueAtNode(node, msg);
                                return;
                            }
                        }
                    }
                    Produce.PlaceLabel(I, Produce.ReserveLabel(I, L));
                    break;
                }
            case InterSchemas.MessageIsnt:
                {
                    var at = node.ChildNode;
                    if (at is not null)
                    {
                        var argc = 0;
                        for (var n = at; n is not null; n = n.NextNode) argc++;
                        var BIP = Primitives.BipForMessageSend(argc);
                        Produce.InvPrimitive(I, BIP);
                        Produce.Down(I);
                        for (; at is not null; at = at.NextNode) Recurse(at, Primitives.ValPrimCat);
                        Produce.Up(I);
                    }
                    break;
                }
            case InterSchemas.OperationIsnt:
                {
                    var op = node.IsnClarifier;
                    if (op == Tokenisation.HasXbip || op == Tokenisation.HasntXbip) op = Primitives.PropertyvalueBip;

                    bool referenceMe = false, negateMe = false, insertObjectTy = false, nopMe = false;
                    if (primCat == Primitives.RefPrimCat) referenceMe = true;
                    if (node.IsnClarifier == Tokenisation.HasntXbip) negateMe = true;
                    if (op == Primitives.PropertyexistsBip || op == Primitives.PropertyvalueBip ||
                        op == Primitives.PropertyarrayBip || op == Primitives.PropertylengthBip)
                    {
                        if (node.ChildNode!.IsnType != InterSchemas.OperationIsnt ||
                            node.ChildNode.IsnClarifier != Tokenisation.OwnerkindXbip)
                            insertObjectTy = true;
                    }
                    if (op == Tokenisation.OwnerkindXbip) nopMe = true;

                    if (referenceMe)
                    {
                        Produce.Reference(I);
                        Produce.Down(I);
                    }
                    if (negateMe)
                    {
                        Produce.InvPrimitive(I, Primitives.NotBip);
                        Produce.Down(I);
                    }
                    if (!nopMe)
                    {
                        Produce.InvPrimitive(I, op);
                        Produce.Down(I);
                    }

                    // Operands.
                    if (insertObjectTy)
                    {
                        var objectTyS = IdentifierFinders.Find(I, Str.Literal("OBJECT_TY"), finder);
                        Produce.ValSymbol(I, b.KValue, objectTyS);
                    }
                    var pc = Primitives.ValPrimCat;
                    if (Primitives.TermCategory(node.IsnClarifier, 0) == Primitives.RefPrimCat)
                        pc = Primitives.RefPrimCat;
                    Recurse(node.ChildNode, pc);
                    if (I6Operators.Arity(node.IsnClarifier) == 2)
                        Recurse(node.ChildNode!.NextNode, Primitives.ValPrimCat);

                    if (!nopMe) Produce.Up(I);
                    if (negateMe) Produce.Up(I);
                    if (referenceMe) Produce.Up(I);
                    break;
                }
            case InterSchemas.StatementIsnt:
                if (primCat != Primitives.CodePrimCat)
                {
                    I6Errors.IssueAtNode(node, "statement in unexpected place");
                    return;
                }
                if (node.IsnClarifier == Primitives.CaseBip) Produce.SetLevelToCurrentCodeBlockPlus(I, 2);
                if (node.IsnClarifier == Tokenisation.ReadXbip) Produce.InvAssembly(I, Str.Literal("@aread"));
                else Produce.InvPrimitive(I, node.IsnClarifier);
                if (node.IsnClarifier == Primitives.ObjectloopBip)
                {
                    HandleObjectloop(I, b, node, Recurse, finder);
                }
                else
                {
                    var arity = Primitives.TermCount(node.IsnClarifier);
                    if (arity > 0)
                    {
                        Produce.Down(I);
                        var at = node.ChildNode;
                        InterSchemaNode? last = null;
                        for (var i = 0; at is not null && i < arity; i++)
                        {
                            Recurse(at, Primitives.TermCategory(node.IsnClarifier, i));
                            last = at;
                            at = at.NextNode;
                        }
                        if (!(last is not null && last.Unclosed)) Produce.Up(I);
                    }
                }
                break;
            case InterSchemas.SubexpressionIsnt:
                {
                    var d = 0;
                    for (var at = node.ChildNode; at is not null; at = at.NextNode)
                    {
                        if (at.NextNode is not null)
                        {
                            d++;
                            Produce.InvPrimitive(I, Primitives.SequentialBip);
                            Produce.Down(I);
                        }
                        Recurse(at, primCat);
                    }
                    while (d > 0)
                    {
                        Produce.Up(I);
                        d--;
                    }
                    break;
                }
            default:
                throw new InternalErrorException("unknown schema node type");
        }
    }

    // Returns false where upstream returns from emit_recursively.
    private static bool EvaluateThisToken(InterTree I, BuildingModule b, InterSchemaNode node, InterSchemaToken t,
        ValueHolster VH, object? opaqueState, int primCat, IdentifierFinder finder,
        InlineCommandHandler? inlineCommandHandler, I7SourceHandler? i7SourceHandler)
    {
        switch (t.IstType)
        {
            case InterSchemas.IdentifierIstt:
                if (primCat == Primitives.LabPrimCat)
                    Produce.Lab(I, Produce.ReserveLabel(I, t.Material));
                else
                    Produce.ValSymbol(I, b.KValue, IdentifierFinders.FindToken(I, t, finder));
                break;
            case InterSchemas.AsmArrowIstt:
                Produce.AssemblyMarker(I, AssemblyInstruction.AsmArrowAsmmarker);
                break;
            case InterSchemas.AsmSpIstt:
                Produce.AssemblyMarker(I, AssemblyInstruction.AsmSpAsmmarker);
                break;
            case InterSchemas.AsmNegatedLabelIstt:
                if (Str.Eq(t.Material, Str.Literal("rtrue")))
                    Produce.AssemblyMarker(I, AssemblyInstruction.AsmNegRtrueAsmmarker);
                else if (Str.Eq(t.Material, Str.Literal("rfalse")))
                    Produce.AssemblyMarker(I, AssemblyInstruction.AsmNegRfalseAsmmarker);
                else
                {
                    Produce.AssemblyMarker(I, AssemblyInstruction.AsmNegAsmmarker);
                    Produce.Lab(I, Produce.ReserveLabel(I, t.Material));
                }
                break;
            case InterSchemas.AsmLabelIstt:
                if (Str.Eq(t.Material, Str.Literal("rtrue")))
                    Produce.AssemblyMarker(I, AssemblyInstruction.AsmRtrueAsmmarker);
                else if (Str.Eq(t.Material, Str.Literal("rfalse")))
                    Produce.AssemblyMarker(I, AssemblyInstruction.AsmRfalseAsmmarker);
                else
                    Produce.Lab(I, Produce.ReserveLabel(I, t.Material));
                break;
            case InterSchemas.NumberIstt:
            case InterSchemas.BinNumberIstt:
            case InterSchemas.HexNumberIstt:
                {
                    InterPair val;
                    if (t.ConstantNumber >= 0)
                    {
                        val = InterValuePairs.Number((uint)t.ConstantNumber);
                    }
                    else
                    {
                        val = InterValuePairs.NumberFromI6Notation(t.Material, out var overflow);
                        if (InterValuePairs.IsUndef(val))
                        {
                            var msg = Str.New();
                            if (overflow) b.Foundation.WriteTo(msg, "literal number '%S' too large", t.Material);
                            else b.Foundation.WriteTo(msg, "malformed literal number '%S'", t.Material);
                            I6Errors.IssueAtNode(node, msg);
                            return false;
                        }
                    }
                    Produce.Val(I, b.KValue, val);
                    break;
                }
            case InterSchemas.RealNumberIstt:
                Produce.ValRealFromText(I, t.Material);
                break;
            case InterSchemas.DquotedIstt:
                Produce.ValText(I, t.Material);
                break;
            case InterSchemas.SquotedIstt:
                if (Str.Len(t.Material) == 1)
                    Produce.ValChar(I, Str.GetAt(t.Material, 0));
                else
                    Produce.ValDword(I, t.Material);
                break;
            case InterSchemas.I7Istt:
                i7SourceHandler?.Invoke(VH, t.Material, opaqueState, primCat);
                break;
            case InterSchemas.InlineIstt:
                inlineCommandHandler?.Invoke(VH, t, opaqueState, primCat, null);
                break;
            default:
                {
                    var msg = Str.New();
                    b.Foundation.WriteTo(msg, "'%S' was unexpected in expression context", t.Material);
                    I6Errors.IssueAtNode(node, msg);
                    break;
                }
        }
        return true;
    }

    // The signature of OBJECTLOOP_BIP is ref val val code -> void, but the statement
    // arrives with two children, the condition and the code: the variable and class
    // must be found by probing the condition's subtree.
    private static void HandleObjectloop(InterTree I, BuildingModule b, InterSchemaNode node,
        Action<InterSchemaNode?, int> Recurse, IdentifierFinder finder)
    {
        Produce.Down(I);
        var ocNode = node.ChildNode;
        while (ocNode is not null &&
            (ocNode.IsnType != InterSchemas.OperationIsnt ||
            ocNode.IsnClarifier != Primitives.OfclassBip))
            ocNode = ocNode.ChildNode;
        if (ocNode is not null)
        {
            var varNode = ocNode.ChildNode;
            var clNode = varNode?.NextNode;
            if (varNode is not null && clNode is not null)
            {
                Recurse(varNode, Primitives.RefPrimCat);
                Recurse(clNode, Primitives.ValPrimCat);
            }
            else
            {
                I6Errors.IssueAtNode(node, "malformed 'objectloop' header");
                return;
            }
        }
        else
        {
            var varNode = node.ChildNode;
            while (varNode is not null && varNode.IsnType != InterSchemas.ExpressionIsnt)
                varNode = varNode.ChildNode;
            if (varNode is not null && varNode.ExpressionTokens is not null &&
                (varNode.ExpressionTokens.IstType == InterSchemas.IdentifierIstt ||
                    varNode.ExpressionTokens.IstType == InterSchemas.InlineIstt))
            {
                Recurse(varNode, Primitives.RefPrimCat);
                Produce.ValSymbol(I, b.KValue, IdentifierFinders.Find(I, Str.Literal("Object"), finder));
            }
            else
            {
                I6Errors.IssueAtNode(node, "'objectloop' without visible variable");
                return;
            }
        }
        var at = node.ChildNode;
        Recurse(at, Primitives.ValPrimCat);
        at = at!.NextNode;
        Recurse(at, Primitives.CodePrimCat);
        if (!at!.Unclosed) Produce.Up(I);
    }
}
