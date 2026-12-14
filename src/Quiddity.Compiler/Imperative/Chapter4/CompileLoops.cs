// Ported from Inform 7, imperative module: Chapter 4/Compile Loops.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;
using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int MaxLoopDomainSchemaLength = 1000; // MAX_LOOP_DOMAIN_SCHEMA_LENGTH
}

public static partial class CompileLoops
{
    private const string W = "inform7/imperative-module/Chapter 4/Compile Loops.w";

    public static void ThroughMatches(CompilerModule cm, ParseNode? spec, LocalVariable? v1)
    {
        var DK = Specifications.ToKind(cm, spec);
        if (QKinds.GetConstruct(DK) != cm.Kinds.ConDescription)
            InternalErrorException.Raise("repeat through non-description", "inform7/imperative-module/Chapter 4/Compile Loops.w", 15);
        var K = QKinds.UnaryConstructionMaterial(DK);
        CodeBlocks.SetScopeToBlockAboutToOpen(cm, v1);
        var v2 = LocalVariables.NewLetValue(cm, Wordings.EmptyWording, K);
        CodeBlocks.SetScopeToBlockAboutToOpen(cm, v2);
        var KValue = cm.Kinds.KValue;
        if (KindsBehaviour.IsObject(cm.Kinds, K))
        {
            // Compile a loop through instances of an object kind
            var valVarS = LocalVariables.Declare(cm, v1);
            var auxVarS = LocalVariables.Declare(cm, v2);
            if (Deferrals.SpecIsVariableOfKindDescription(cm, spec) == 0)
            {
                var domainProp = SentencePropositions.FromSpec(cm.Calculus, spec);
                if (CreationPredicates.ContainsCallings(cm, domainProp) != 0)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_CalledInRepeat", W, 154),
                        "this tries to use '(called ...)' to give names to values " +
                        "arising in the course of working out what to repeat through",
                        "but this is not allowed. (Sorry: it's too hard to get right.)");
                }
            }
            EmitCode.Inv(cm, Primitives.ForBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.SequentialBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KValue, valVarS);
            Iterate(cm, spec, null);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KValue, auxVarS);
            Iterate(cm, spec, v1);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.ValSymbol(cm, KValue, valVarS);
            EmitCode.Inv(cm, Primitives.SequentialBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KValue, valVarS);
            EmitCode.ValSymbol(cm, KValue, auxVarS);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KValue, auxVarS);
            Iterate(cm, spec, v2);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
        }
        else
        {
            var loopSchema = new I6Schema();
            if (Schema(cm, loopSchema, K) != 0)
            {
                // Compile a loop through values of a kind with a loop schema
                CompileSchemas.FromLocalVariablesInVoidContext(cm, loopSchema, v1, v2);
                if (Lvalues.IsLvalue(cm, spec) == 0)
                {
                    if (Specifications.IsKindLike(cm, spec) == 0)
                    {
                        var prop = Specifications.ToProposition(cm, spec);
                        if (prop is not null)
                        {
                            EmitCode.Inv(cm, Primitives.IfBip);
                            EmitCode.Down(cm);
                            CompilePropositions.ToTestAsCondition(cm,
                                Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, v1), prop);
                            EmitCode.Code(cm);
                            EmitCode.Down(cm);
                        }
                    }
                }
                else
                {
                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.Indirect2Bip);
                    EmitCode.Down(cm);
                    CompileValues.ToCodeVal(cm, spec);
                    EmitCode.ValNumber(cm, unchecked((uint)ImperativeModule.ConditionDusage));
                    CompileValues.ToCodeVal(cm,
                        Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, v1));
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                }
            }
            else
            {
                // Issue bad repeat domain problem
                var pm = cm.Problems;
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteKind(cm, 2, K);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_BadRepeatDomain", W, 162));
                PM.IssueProblemSegment(pm,
                    "In %1, you seem to want to repeat through all possible values which have " +
                    "the kind '%2', and there are just too many of those. " +
                    "For instance, you can 'repeat with D running through doors' because " +
                    "there are only a small number of doors, but you can't 'repeat with N " +
                    "running through numbers' because numbers are without end.");
                PM.IssueProblemEnd(pm);
            }
        }
    }

    public static void Iterate(CompilerModule cm, ParseNode? spec, LocalVariable? fromv)
    {
        var KValue = cm.Kinds.KValue;
        if (Deferrals.SpecIsVariableOfKindDescription(cm, spec) != 0)
        {
            EmitCode.Inv(cm, Primitives.Indirect2Bip);
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, spec);
            EmitCode.ValNumber(cm, unchecked((uint)ImperativeModule.LoopDomainDusage));
            if (fromv is not null)
            {
                var fromvS = LocalVariables.Declare(cm, fromv);
                EmitCode.ValSymbol(cm, KValue, fromvS);
            }
            else
            {
                EmitCode.ValNumber(cm, 0);
            }
            EmitCode.Up(cm);
        }
        else
        {
            var prop = SentencePropositions.FromSpec(cm.Calculus, spec);
            var pdef = Deferrals.DeferLoopDomain(cm, prop);
            var arity = Cinders.Count(cm, prop, pdef) + 1;
            switch (arity)
            {
                case 0: EmitCode.Inv(cm, Primitives.Indirect0Bip); break;
                case 1: EmitCode.Inv(cm, Primitives.Indirect1Bip); break;
                case 2: EmitCode.Inv(cm, Primitives.Indirect2Bip); break;
                case 3: EmitCode.Inv(cm, Primitives.Indirect3Bip); break;
                case 4: EmitCode.Inv(cm, Primitives.Indirect4Bip); break;
                default: InternalErrorException.Raise("indirect function call with too many arguments", "inform7/imperative-module/Chapter 4/Compile Loops.w", 200); break;
            }
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, pdef!.PpdIname);
            Cinders.CompileCinderedValues(cm, prop, pdef);
            if (fromv is not null)
            {
                var fromvS = LocalVariables.Declare(cm, fromv);
                EmitCode.ValSymbol(cm, KValue, fromvS);
            }
            else
            {
                EmitCode.ValNumber(cm, 0);
            }
            EmitCode.Up(cm);
        }
    }

    public static int Schema(CompilerModule cm, I6Schema? sch, Kind? K)
    {
        if (K is null) return 0;
        var km = cm.Kinds;
        if (KindsBehaviour.IsSubkindOfObject(km, K))
        {
            if (InstanceCounting.OptimiseLoop(cm, sch, K) == 0)
                Quiddity.Calculus.Schemas.Modify(cm.Calculus, sch!, "objectloop (*1 ofclass %n)",
                    RTKindDeclarations.Iname(cm, K));
            return 1;
        }
        if (QKinds.Eq(K, km.KObject))
        {
            Quiddity.Calculus.Schemas.Modify(cm.Calculus, sch!, "objectloop (*1 ofclass Object)");
            return 1;
        }
        if (KindsBehaviour.IsAnEnumeration(km, K))
        {
            if (RTKindConstructors.IsNonstandardEnumeration(cm, K) != 0)
            {
                var lname = RTKindConstructors.InstancesArrayIname(cm, K);
                Quiddity.Calculus.Schemas.Modify(cm.Calculus, sch!,
                    "for (*2=1, *1=%n-->*2: *2<=%d: *2++, *1=%n-->*2)",
                    lname, RTKindConstructors.EnumerationSize(cm, K), lname);
            }
            else
            {
                Quiddity.Calculus.Schemas.Modify(cm.Calculus, sch!,
                    "for (*1=1: *1<=%d: *1++)", RTKindConstructors.EnumerationSize(cm, K));
            }
            return 1;
        }
        var p = K.Construct!.LoopDomainSchema;
        if (p is not null)
        {
            Quiddity.Calculus.Schemas.Modify(cm.Calculus, sch!, "%S", p);
            return 1;
        }
        var N = LiteralPatterns.FiniteExtent(cm, K);
        if (N > 0)
        {
            Quiddity.Calculus.Schemas.Modify(cm.Calculus, sch!, "for (*1=0: *1<%d: *1++)", N);
            return 1;
        }
        return 0;
    }

    public static void ThroughList(CompilerModule cm, ParseNode? spec, LocalVariable? valVar)
    {
        var km = cm.Kinds;
        var KValue = km.KValue;
        var indexVar = LocalVariables.NewLetValue(cm, Wordings.EmptyWording, km.KNumber);
        var copyVar = LocalVariables.NewLetValue(cm, Wordings.EmptyWording, km.KNumber);
        var K = Specifications.ToKind(cm, spec);
        var CK = QKinds.UnaryConstructionMaterial(K);
        var pointery = false;
        if (KindsBehaviour.UsesBlockValues(km, CK))
        {
            pointery = true;
            LocalVariableSlates.FreeAtEndOfScope(cm, valVar);
        }
        CodeBlocks.SetScopeToBlockAboutToOpen(cm, valVar);
        LocalVariables.SetKind(cm, valVar, CK);
        CodeBlocks.SetScopeToBlockAboutToOpen(cm, indexVar);
        var valVarS = LocalVariables.Declare(cm, valVar);
        var indexVarS = LocalVariables.Declare(cm, indexVar);
        var copyVarS = LocalVariables.Declare(cm, copyVar);
        EmitCode.Inv(cm, Primitives.ForBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.SequentialBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, copyVarS);
        CompileValues.ToCodeVal(cm, spec);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.SequentialBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, indexVarS);
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
        if (pointery)
        {
            EmitCode.Inv(cm, Primitives.SequentialBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KValue, valVarS);
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.CreatepvHl));
            EmitCode.Down(cm);
            RTKindIDs.EmitStrongIDAsVal(cm, CK);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.CopypvifexistsHl));
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, valVarS);
            GetItem(cm, copyVarS, indexVarS);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KValue, valVarS);
            GetItem(cm, copyVarS, indexVarS);
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.LeBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, indexVarS);
        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ListOfTyGetlengthHl));
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, copyVarS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.SequentialBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.PostincrementBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, indexVarS);
        EmitCode.Up(cm);
        if (pointery)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.CopypvifexistsHl));
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, valVarS);
            GetItem(cm, copyVarS, indexVarS);
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KValue, valVarS);
            GetItem(cm, copyVarS, indexVarS);
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
    }

    // The call LIST_OF_TY_GetItem(copy, index, true), which upstream writes out in full each time.
    private static void GetItem(CompilerModule cm, InterSymbol? copyVarS, InterSymbol? indexVarS)
    {
        var KValue = cm.Kinds.KValue;
        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ListOfTyGetitemHl));
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, copyVarS);
        EmitCode.ValSymbol(cm, KValue, indexVarS);
        EmitCode.ValTrue(cm);
        EmitCode.Up(cm);
    }
}
