// Ported from Inform 7, imperative module: Chapter 4/Compile Deferred Propositions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>r_stack_data</c>.</summary>
public sealed class RStackData
{
    public int Reason;
    public int Parity;
}

/// <summary>Upstream's <c>q_stack_data</c>.</summary>
public sealed class QStackData
{
    public Quantifier? Quant;
    public int Parameter;
    public int CStackLevel;
    public int LStackLevel;
    public int Existential;
}

/// <summary>Upstream's <c>c_stack_data</c>.</summary>
public sealed class CStackData
{
    public PcalcTerm Term;
    public int StashIndex;
}

/// <summary>Upstream's <c>l_stack_data</c>.</summary>
public sealed class LStackData
{
    public int Level;
}

public sealed partial class ImperativeModule
{
    public const int MaxQcVariables = 100; // MAX_QC_VARIABLES
    public const int RStackCapacity = 27; // R_STACK_CAPACITY
    public const int QStackCapacity = 27; // Q_STACK_CAPACITY
    public const int CStackCapacity = 27; // C_STACK_CAPACITY
    public const int LStackCapacity = 27; // L_STACK_CAPACITY
    public const int FilterDefer = 10000; // FILTER_DEFER

    public I6Schema? LoopSchema; // loop_schema
}

public static partial class DeferredPropositions
{
    private const string W = "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w";

    public static void CompileCommentAboutDeferralReason(CompilerModule cm, int reason)
    {
        switch (reason)
        {
            case ImperativeModule.ConditionDefer:
                EmitCode.Comment(cm, Str.Literal("True or false?")); break;
            case ImperativeModule.NowAssertionDefer:
                EmitCode.Comment(cm, Str.Literal("Force this to be true via 'now':")); break;
            case ImperativeModule.ExtremalDefer:
                EmitCode.Comment(cm, Str.Literal("Find the extremal x satisfying:")); break;
            case ImperativeModule.LoopDomainDefer:
                EmitCode.Comment(cm, Str.Literal("Find next x satisfying:")); break;
            case ImperativeModule.ListOfDefer:
                EmitCode.Comment(cm, Str.Literal("Construct a list of x satisfying:")); break;
            case ImperativeModule.NumberOfDefer:
                EmitCode.Comment(cm, Str.Literal("How many x satisfy this?")); break;
            case ImperativeModule.TotalDefer:
                EmitCode.Comment(cm, Str.Literal("Find a total property value over all x satisfying:")); break;
            case ImperativeModule.TotalRealDefer:
                EmitCode.Comment(cm, Str.Literal("Find a total real property value over all x satisfying:")); break;
            case ImperativeModule.RandomOfDefer:
                EmitCode.Comment(cm, Str.Literal("Find a random x satisfying:")); break;
            case ImperativeModule.MultipurposeDefer:
                EmitCode.Comment(cm, Str.Literal("Abstraction for set of x such that:")); break;
            default: InternalErrorException.Raise("Unknown proposition deferral reason", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 32); break;
        }
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var pdef = (PcalcPropDeferral)t!.Data!;
        var im = cm.Imperative;
        var saveCurrentPdef = im.CurrentPdef;
        im.CurrentPdef = pdef;
        Compile(cm, pdef);
        im.CurrentPdef = saveCurrentPdef;
    }

    /// <summary>
    /// Compiles the function for a deferred proposition. Upstream's paragraphs of code
    /// share the local variables of this function, and some are used in several
    /// places; here they are local functions named after them.
    /// </summary>
    public static void Compile(CompilerModule cm, PcalcPropDeferral? pdef)
    {
        var km = cm.Kinds;
        var KValue = km.KValue;
        var f = cm.Foundation;
        bool ctLocalsProblemThrown = false, negatedQuantifierFound = false;
        cm.Syntax.CurrentSentence = pdef!.DeferredFrom;
        var proposition = Propositions.Copy(cm.Calculus, pdef.PropositionToDefer);
        var multipurposeFunction = pdef.Reason == ImperativeModule.MultipurposeDefer;
        var reason = ImperativeModule.ConditionDefer; // redundant assignment to appease compilers

        InterSymbol? reasonS = null;
        var varS = new InterSymbol?[26];
        var varIxS = new InterSymbol?[26];
        var varIxLv = new LocalVariable?[26];
        var qcyS = new InterSymbol?[ImperativeModule.MaxQcVariables];
        var qcnS = new InterSymbol?[ImperativeModule.MaxQcVariables];

        InterSymbol? bestS = null;
        InterSymbol? bestWithS = null;
        InterSymbol? counterS = null;
        InterSymbol? listS = null;
        InterSymbol? selectionS = null;
        InterSymbol? strongKindS = null;
        InterSymbol? totalS = null;
        var extremalDomain = new Kind?[] { km.KObject };

        var nextOuterLoopLabels = new InterSymbol?[ImperativeModule.MultipurposeDefer + 1];

        // Simplify the proposition by flipping negated quantifiers, if possible
        var changed = false;
        proposition = Simplifications.NegatedDeterminers(cm.Calculus, proposition, ref changed, true);
        if (changed)
            f.LogIf(cm.Calculus.PredicateCalculusDA, "Simplifications::negated_determiners: $D\n", proposition);

        f.LogIf(cm.Calculus.PredicateCalculusDA, "Compiling %n as deferred proposition: %d: reason %d: $D\n",
            pdef.PpdIname, pdef.AllocationId, pdef.Reason, proposition);

        var save = ImperativeFunctions.Begin(cm, pdef.PpdIname);

        // Declare the Inter local variables which will be needed by this deferral function
        if (multipurposeFunction)
            reasonS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("reason")); // no cinders exist here
        else
            Cinders.Declare(cm, proposition, pdef); // no reason code needed, function does one thing
        // Declare the Inter call parameters needed by adaptations to particular deferral cases
        if (!multipurposeFunction && pdef.Reason == ImperativeModule.ListOfDefer)
        {
            listS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("list"));
            strongKindS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("strong_kind"));
        }
        // Declare locals corresponding to predicate calculus variables
        var varStates = new int[26];
        Binding.DetermineStatus(cm.Calculus, proposition, varStates, null);
        for (var j = 0; j < 26; j++)
            if (varStates[j] != Binding.UnusedVst)
            {
                var letterVar = Str.New();
                Streams.PutC(Terms.PcalcVars[j], letterVar);
                varS[j] = LocalVariables.NewInternalAsSymbol(cm, letterVar);
                f.WriteTo(letterVar, "_ix");
                varIxLv[j] = LocalVariables.NewInternal(cm, letterVar);
                varIxS[j] = LocalVariables.Declare(cm, varIxLv[j]);
            }
            else
            {
                varS[j] = null;
                varIxS[j] = null;
                varIxLv[j] = null;
            }
        // Declare one pair of locals for each quantifier
        var noExtras = 0;
        for (var pl = proposition; pl is not null; pl = pl.Next)
            if (pl.Element == Atoms.DomainOpenAtom)
            {
                if (noExtras >= ImperativeModule.MaxQcVariables) break;
                var qVar = Str.New();
                f.WriteTo(qVar, "qcy_%d", noExtras);
                qcyS[noExtras] = LocalVariables.NewInternalAsSymbol(cm, qVar);
                Str.Clear(qVar);
                f.WriteTo(qVar, "qcn_%d", noExtras);
                qcnS[noExtras] = LocalVariables.NewInternalAsSymbol(cm, qVar);
                noExtras++;
            }
        // Declare the Inter locals needed by adaptations to particular deferral cases
        if (multipurposeFunction)
        {
            totalS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("total"));
            counterS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("counter"));
            selectionS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("selection"));
            bestS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("best"));
            bestWithS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("best_with"));
        }
        else
        {
            switch (pdef.Reason)
            {
                case ImperativeModule.NumberOfDefer:
                    counterS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("counter"));
                    break;
                case ImperativeModule.RandomOfDefer:
                    counterS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("counter"));
                    selectionS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("selection"));
                    break;
                case ImperativeModule.TotalDefer:
                    totalS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("total"));
                    break;
                case ImperativeModule.TotalRealDefer:
                    totalS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("total"));
                    break;
                case ImperativeModule.ListOfDefer:
                    counterS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("counter"));
                    totalS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("total"));
                    break;
                case ImperativeModule.ExtremalDefer:
                    bestS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("best"));
                    bestWithS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("best_with"));
                    break;
            }
        }

        // Compile the code inside this deferral function
        if (multipurposeFunction)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.GeBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, reasonS);
            EmitCode.ValNumber(cm, 0);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KValue, varS[0]);
            EmitCode.ValSymbol(cm, KValue, reasonS);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KValue, reasonS);
            EmitCode.ValNumber(cm, unchecked((uint)ImperativeModule.ConditionDusage));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, Primitives.SwitchBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, reasonS);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            var safetyCopy = Propositions.Copy(cm.Calculus, proposition);
            for (var use = ImperativeModule.ExtremalDusage; use <= ImperativeModule.ConditionDusage; use++)
            {
                if (use > ImperativeModule.ExtremalDusage) proposition = Propositions.Copy(cm.Calculus, safetyCopy);
                switch (use)
                {
                    case ImperativeModule.ConditionDusage: reason = ImperativeModule.ConditionDefer; break;
                    case ImperativeModule.LoopDomainDusage: reason = ImperativeModule.LoopDomainDefer; break;
                    case ImperativeModule.ListOfDusage: reason = ImperativeModule.ListOfDefer; break;
                    case ImperativeModule.NumberOfDusage: reason = ImperativeModule.NumberOfDefer; break;
                    case ImperativeModule.RandomOfDusage: reason = ImperativeModule.RandomOfDefer; break;
                    case ImperativeModule.TotalDusage: reason = ImperativeModule.TotalDefer; break;
                    case ImperativeModule.TotalRealDusage: reason = ImperativeModule.TotalRealDefer; break;
                    case ImperativeModule.ExtremalDusage: reason = ImperativeModule.ExtremalDefer; break;
                }
                if (use == ImperativeModule.TotalRealDusage &&
                    !TargetVMs.SupportsFloatingPoint(Task.Vm(cm)))
                    continue;
                EmitCode.Inv(cm, Primitives.CaseBip);
                EmitCode.Down(cm);
                EmitCode.ValNumber(cm, unchecked((uint)use));
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                CompileCommentAboutDeferralReason(cm, reason);
                CompileBody();
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            reason = pdef.Reason;
            CompileBody();
        }

        // Issue a problem message if the table-lookup locals were needed
        if (LocalVariables.AreWeUsingTableLookup(cm) != 0 && !ctLocalsProblemThrown)
        {
            ctLocalsProblemThrown = true;
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_CantLookUpTableInDeferred", W, 136),
                "I am not able to look up table entries in this complicated condition",
                "which seems to involve making a potentially large number of checks in " +
                "rather few words (and may perhaps result from a misunderstanding such as " +
                "writing the name of a kind where an individual object is intended?).");
        }
        // Issue a problem message if a negated quantifier was needed
        if (negatedQuantifierFound)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("BelievedImpossible", W, 149),
                "this involves a very complicated negative thought",
                "which I'm not able to untangle. Perhaps you could rephrase this more simply, " +
                "or split it into more than one sentence?");

        ImperativeFunctions.End(cm, save);

        if (pdef.RtpIname is not null)
        {
            // Compile the constant origin text for run-time problem use
            var COTT = Str.New();
            if (pdef.DeferredFrom is not null)
                f.WriteTo(COTT, "%~W", Node.GetText(pdef.DeferredFrom));
            else
                f.WriteTo(COTT, "not sure where this came from");
            Emit.TextConstant(cm, pdef.RtpIname, COTT);
        }
        return;

        // Compile body of deferred proposition for the given reason
        void CompileBody()
        {
            Property? prn = null;
            Property? defPrn = null;
            var defPrnSign = 0;
            var OL = EmitCode.Level(cm);

            switch (reason)
            {
                case ImperativeModule.NowAssertionDefer: break;
                case ImperativeModule.ConditionDefer: break; // no initialisation before a CONDITION search
                case ImperativeModule.ExtremalDefer: InitialisationBeforeExtremal(); break;
                case ImperativeModule.LoopDomainDefer: InitialisationBeforeLoop(); break;
                case ImperativeModule.NumberOfDefer:
                    proposition = CompileLoopHeader(cm, 0, varIxLv[0], proposition, 0, 0, pdef, null);
                    break;
                case ImperativeModule.ListOfDefer: InitialisationBeforeList(); break;
                case ImperativeModule.TotalDefer:
                case ImperativeModule.TotalRealDefer:
                    proposition = CompileLoopHeader(cm, 0, varIxLv[0], proposition, 0, 0, pdef, extremalDomain);
                    break;
                case ImperativeModule.RandomOfDefer: InitialisationBeforeRandom(); break;
            }
            CompileSearch();

            if (reason != ImperativeModule.NowAssertionDefer && reason != ImperativeModule.ConditionDefer)
            {
                PlaceNextOuterLoopLabel();
                while (EmitCode.Level(cm) > OL) EmitCode.Up(cm);
            }

            switch (reason)
            {
                case ImperativeModule.NowAssertionDefer: break;
                case ImperativeModule.ConditionDefer: EmitCode.Rfalse(cm); break;
                case ImperativeModule.ExtremalDefer: ReturnSymbol(bestWithS); break;
                case ImperativeModule.LoopDomainDefer:
                    EmitCode.Inv(cm, Primitives.ReturnBip);
                    EmitCode.Down(cm);
                    EmitCode.ValNothing(cm);
                    EmitCode.Up(cm);
                    break;
                case ImperativeModule.NumberOfDefer: ReturnSymbol(counterS); break;
                case ImperativeModule.ListOfDefer:
                    EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ListOfTySetlengthHl));
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KValue, listS);
                    EmitCode.ValSymbol(cm, KValue, counterS);
                    EmitCode.Up(cm);
                    ReturnSymbol(listS);
                    break;
                case ImperativeModule.TotalDefer: ReturnSymbol(totalS); break;
                case ImperativeModule.TotalRealDefer: ReturnSymbol(totalS); break;
                case ImperativeModule.RandomOfDefer: WindingUpAfterRandom(); break;
            }
            return;

            // Compile code to search for valid combinations of variables
            void CompileSearch()
            {
                var RStack = new RStackData[ImperativeModule.RStackCapacity];
                var QStack = new QStackData[ImperativeModule.QStackCapacity];
                var CStack = new CStackData[ImperativeModule.CStackCapacity];
                var LStack = new LStackData[ImperativeModule.LStackCapacity];
                for (var k = 0; k < RStack.Length; k++) RStack[k] = new RStackData();
                for (var k = 0; k < QStack.Length; k++) QStack[k] = new QStackData();
                for (var k = 0; k < CStack.Length; k++) CStack[k] = new CStackData();
                for (var k = 0; k < LStack.Length; k++) LStack[k] = new LStackData();
                int RSp = 0, QSp = 0, CSp = 0, LSp = 0;

                // Push initial reason onto the R-stack
                if (RSp >= ImperativeModule.RStackCapacity) InternalErrorException.Raise("R-stack overflow", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 460);
                RStack[RSp].Reason = reason;
                RStack[RSp].Parity = 1;
                RSp++;
                // we now begin compiling the search code
                CompilePropositionIntoSearch();
                while (QSp > 0) PopQStack();
                while (CSp > 0) PopCStack();
                // we are now at the magic match point M in the search code
                PopRStack();
                while (LSp > 0) PopLStack();
                // we have now finished compiling the search code

                if (RSp != 0) InternalErrorException.Raise("R-stack failure", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 447);
                if (QSp != 0) InternalErrorException.Raise("Q-stack failure", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 448);
                if (CSp != 0) InternalErrorException.Raise("C-stack failure", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 449);
                if (LSp != 0) InternalErrorException.Raise("L-stack failure", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 450);
                return;

                void PopRStack()
                {
                    if (RSp <= 0) InternalErrorException.Raise("R stack underflow", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 487);
                    RSp--;
                    switch (RStack[RSp].Reason)
                    {
                        case ImperativeModule.FilterDefer:
                            EmitCode.Inv(cm, Primitives.PostincrementBip);
                            EmitCode.Down(cm);
                            if (QSp <= 0) InternalErrorException.Raise("Q stack underflow", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 494);
                            EmitCode.RefSymbol(cm, KValue, qcnS[QSp - 1]);
                            EmitCode.Up(cm);
                            break;
                        case ImperativeModule.NowAssertionDefer: break;
                        case ImperativeModule.ConditionDefer: EmitCode.Rtrue(cm); break;
                        case ImperativeModule.ExtremalDefer: ActOnExtremalMatch(); break;
                        case ImperativeModule.LoopDomainDefer: ReturnSymbol(varS[0]); break;
                        case ImperativeModule.NumberOfDefer:
                            PostIncrement(counterS);
                            JumpToNextOuterLoop();
                            break;
                        case ImperativeModule.ListOfDefer: ActOnListMatch(); break;
                        case ImperativeModule.TotalDefer: ActOnTotalMatch(false); break;
                        case ImperativeModule.TotalRealDefer: ActOnTotalMatch(true); break;
                        case ImperativeModule.RandomOfDefer: ActOnRandomMatch(); break;
                    }
                }

                // Compile the proposition into a search algorithm
                void CompilePropositionIntoSearch()
                {
                    var runOfConditions = 0;
                    var noDeferredCallings = 0; // how many callings found to date
                    for (var pl = proposition; pl is not null; pl = pl.Next)
                    {
                        switch (pl.Element)
                        {
                            case Atoms.NegationOpenAtom:
                            case Atoms.NegationCloseAtom:
                                EndRunOfConditions();
                                RStack[RSp - 1].Parity = RStack[RSp - 1].Parity != 0 ? 0 : 1; // reverse parity
                                break;
                            case Atoms.QuantifierAtom:
                                {
                                    EndRunOfConditions();
                                    if (RStack[RSp - 1].Parity == 0) negatedQuantifierFound = true;
                                    var quant = pl.Quant;
                                    var param = Atoms.GetQuantificationParameter(pl);
                                    if (quant == cm.Linguistics.ExistsQuantifier)
                                    {
                                        // Mark the Q-stack to show an inner existential quantifier is in play
                                        if (QSp > 0) QStack[QSp - 1].Existential = 1;
                                    }
                                    else
                                    {
                                        // Push the Q-stack
                                        if (RStack[RSp - 1].Reason == ImperativeModule.NowAssertionDefer)
                                        {
                                            // Handle "not exists" as "for all not"
                                            if (quant == cm.Linguistics.NotExistsQuantifier)
                                            {
                                                RStack[RSp - 1].Parity = RStack[RSp - 1].Parity != 0 ? 0 : 1;
                                                quant = cm.Linguistics.ForAllQuantifier;
                                            }
                                        }
                                        QStack[QSp].Quant = quant;
                                        QStack[QSp].Parameter = param;
                                        QStack[QSp].LStackLevel = LSp;
                                        QStack[QSp].CStackLevel = CSp;
                                        QStack[QSp].Existential = 0;
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, KValue, qcyS[QSp]);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        EmitCode.Inv(cm, Primitives.StoreBip);
                                        EmitCode.Down(cm);
                                        EmitCode.RefSymbol(cm, KValue, qcnS[QSp]);
                                        EmitCode.ValNumber(cm, 0);
                                        EmitCode.Up(cm);
                                        QSp++;
                                    }
                                    // Compile a loop through possible values of the variable quantified
                                    var levelBackTo = EmitCode.Level(cm);
                                    pl = CompileLoopHeader(cm,
                                        pl.Terms[0].Variable, varIxLv[pl.Terms[0].Variable],
                                        pl,
                                        RStack[RSp - 1].Reason == ImperativeModule.NowAssertionDefer ? 1 : 0,
                                        quant != cm.Linguistics.ExistsQuantifier ? 1 : 0, pdef, null)!;
                                    // Open a block in the Inter code compiled to perform the search
                                    if (LSp >= ImperativeModule.LStackCapacity) InternalErrorException.Raise("L-stack overflow", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 904);
                                    LStack[LSp].Level = levelBackTo;
                                    LSp++;
                                    break;
                                }
                            case Atoms.DomainOpenAtom:
                                EndRunOfConditions();
                                // Push domain-opening onto the R-stack
                                if (RSp >= ImperativeModule.RStackCapacity) InternalErrorException.Raise("R-stack overflow", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 473);
                                RStack[RSp].Reason = ImperativeModule.FilterDefer;
                                RStack[RSp].Parity = 1;
                                RSp++;
                                break;
                            case Atoms.DomainCloseAtom:
                                EndRunOfConditions();
                                PopRStack();
                                break;
                            default:
                                {
                                    if (CreationPredicates.IsCallingUpAtom(cm, pl) != 0)
                                    {
                                        // Push the C-stack
                                        if (CSp >= ImperativeModule.CStackCapacity) InternalErrorException.Raise("C-stack overflow", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 849);
                                        CStack[CSp].Term = pl.Terms[0];
                                        CStack[CSp].StashIndex = noDeferredCallings++;
                                        CSp++;
                                    }
                                    else if (RStack[RSp - 1].Reason == ImperativeModule.NowAssertionDefer)
                                    {
                                        // Compile code to force the atom
                                        CompileAtoms.CodeToPerform(cm,
                                            RStack[RSp - 1].Parity != 0
                                                ? BinaryPredicateFamilies.NowAtomTrueTask
                                                : BinaryPredicateFamilies.NowAtomFalseTask, pl);
                                    }
                                    else
                                    {
                                        bool lastInRun = true, firstInRun = true;
                                        if (runOfConditions++ > 0) firstInRun = false;
                                        var ex = pl.Next;
                                        while (ex is not null && CreationPredicates.IsCallingUpAtom(cm, ex) != 0) ex = ex.Next;
                                        if (ex is not null)
                                        {
                                            switch (ex.Element)
                                            {
                                                case Atoms.NegationOpenAtom:
                                                case Atoms.NegationCloseAtom:
                                                case Atoms.QuantifierAtom:
                                                case Atoms.DomainOpenAtom:
                                                case Atoms.DomainCloseAtom:
                                                    lastInRun = true;
                                                    break;
                                                default:
                                                    lastInRun = false;
                                                    break;
                                            }
                                        }
                                        // Compile code to test the atom
                                        if (firstInRun)
                                        {
                                            EmitCode.Inv(cm, Primitives.IfBip);
                                            EmitCode.Down(cm);
                                            if (RStack[RSp - 1].Parity == 0)
                                            {
                                                EmitCode.Inv(cm, Primitives.NotBip);
                                                EmitCode.Down(cm);
                                            }
                                        }
                                        if (!lastInRun)
                                        {
                                            EmitCode.Inv(cm, Primitives.AndBip);
                                            EmitCode.Down(cm);
                                        }
                                        CompileAtoms.CodeToPerform(cm, BinaryPredicateFamilies.TestAtomTask, pl);
                                    }
                                    break;
                                }
                        }
                    }
                    EndRunOfConditions();
                    return;

                    // End a run of predicate-like conditions, if one is under way
                    void EndRunOfConditions()
                    {
                        if (runOfConditions > 0)
                        {
                            while (runOfConditions > 1) { EmitCode.Up(cm); runOfConditions--; }
                            if (RStack[RSp - 1].Parity == 0) { EmitCode.Up(cm); }
                            runOfConditions = 0;
                            OpenBlockIfVariant();
                        }
                    }
                }

                void PopQStack()
                {
                    if (QSp <= 0) InternalErrorException.Raise("Q stack underflow", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 808);
                    QSp--;
                    // Count this as a success
                    EmitCode.Inv(cm, Primitives.PostincrementBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KValue, qcyS[QSp]);
                    EmitCode.Up(cm);
                    if (QStack[QSp].Existential != 0)
                        EmitCode.Inv(cm, Primitives.BreakBip);

                    while (CSp > QStack[QSp].CStackLevel)
                        PopCStack();

                    while (LSp > QStack[QSp].LStackLevel)
                        PopLStack();

                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitQuantifierTest(cm, QStack[QSp].Quant, QStack[QSp].Parameter, qcyS[QSp], qcnS[QSp]);
                    OpenBlockIfVariant();
                }

                void PopCStack()
                {
                    if (CSp <= 0) InternalErrorException.Raise("C stack underflow", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 886);
                    CSp--;
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.Reference(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.LookupBip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KValue, LocalParking.Callings(cm));
                    EmitCode.ValNumber(cm, (uint)CStack[CSp].StashIndex);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    CompileSchemas.CompileTerm(cm, CStack[CSp].Term, KValue, 1);
                    EmitCode.Up(cm);
                }

                // Open a block in the Inter code compiled to perform the search, if variant
                void OpenBlockIfVariant()
                {
                    if (LSp >= ImperativeModule.LStackCapacity) InternalErrorException.Raise("L-stack overflow", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 911);
                    LStack[LSp].Level = EmitCode.Level(cm) - 1;
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    LSp++;
                }

                void PopLStack()
                {
                    if (LSp <= 0) InternalErrorException.Raise("L-stack underflow", "inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w", 920);
                    while (EmitCode.Level(cm) > LStack[LSp - 1].Level) EmitCode.Up(cm);
                    LSp--;
                }
            }

            void InitialisationBeforeList()
            {
                EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.WritepvfieldHl));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, listS);
                EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.ListItemKovFHl));
                EmitCode.ValSymbol(cm, KValue, strongKindS);
                EmitCode.Up(cm);

                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, totalS);
                EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ListOfTyGetlengthHl));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, listS);
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                proposition = CompileLoopHeader(cm, 0, varIxLv[0], proposition, 0, 0, pdef, null);
            }

            void ActOnListMatch()
            {
                PostIncrement(counterS);

                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.GtBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, counterS);
                EmitCode.ValSymbol(cm, KValue, totalS);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, totalS);
                EmitCode.Inv(cm, Primitives.PlusBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.TimesBip);
                EmitCode.Down(cm);
                EmitCode.ValNumber(cm, 3);
                EmitCode.Inv(cm, Primitives.DivideBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, totalS);
                EmitCode.ValNumber(cm, 2);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.ValNumber(cm, 8);
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ListOfTySetlengthHl));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, listS);
                EmitCode.ValSymbol(cm, KValue, totalS);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.WritepvfieldHl));
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, listS);
                EmitCode.Inv(cm, Primitives.MinusBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.PlusBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, counterS);
                EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.ListItemBaseHl));
                EmitCode.Up(cm);
                EmitCode.ValNumber(cm, 1);
                EmitCode.Up(cm);
                EmitCode.ValSymbol(cm, KValue, varS[0]);
                EmitCode.Up(cm);

                JumpToNextOuterLoop();
            }

            void InitialisationBeforeRandom()
            {
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, selectionS);
                EmitCode.ValNumber(cm, unchecked((uint)-1));
                EmitCode.Up(cm);

                EmitCode.Inv(cm, Primitives.WhileBip);
                EmitCode.Down(cm);
                EmitCode.ValTrue(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);

                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, counterS);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);

                proposition = CompileLoopHeader(cm, 0, varIxLv[0], proposition, 0, 0, pdef, null);
            }

            void ActOnRandomMatch()
            {
                PostIncrement(counterS);

                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, counterS);
                EmitCode.ValSymbol(cm, KValue, selectionS);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                ReturnSymbol(varS[0]);
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                JumpToNextOuterLoop();
            }

            void WindingUpAfterRandom()
            {
                EmitCode.Down(cm);
                EmitCode.Down(cm);

                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.OrBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, counterS);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
                EmitCode.Inv(cm, Primitives.GeBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, selectionS);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.ReturnBip);
                EmitCode.Down(cm);
                EmitCode.ValNothing(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, selectionS);
                EmitCode.Inv(cm, Primitives.RandomBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, counterS);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }

            void ActOnTotalMatch(bool real)
            {
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, totalS);
                if (real) EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.RealNumberTyPlusHl));
                else EmitCode.Inv(cm, Primitives.PlusBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, totalS);
                EmitCode.Inv(cm, Primitives.PropertyvalueBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KValue, RTKindIDs.WeakIname(cm, extremalDomain[0]));
                EmitCode.ValSymbol(cm, KValue, varS[0]);
                if (multipurposeFunction)
                {
                    EmitCode.ValIname(cm, KValue,
                        Hierarchy.Find(cm, KitHierarchy.PropertyToBeTotalledHl));
                }
                else
                {
                    prn = (Property?)pdef.DefnRef;
                    EmitCode.ValIname(cm, KValue, RTProperties.Iname(cm, prn));
                }
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                JumpToNextOuterLoop();
            }

            void InitialisationBeforeExtremal()
            {
                if (multipurposeFunction)
                {
                    EmitCode.Inv(cm, Primitives.IfelseBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.GtBip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.PropertyLoopSignHl));
                    EmitCode.ValNumber(cm, 0);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    StoreBest(RuntimeModule.MinNegativeNumberHl);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    StoreBest(RuntimeModule.MaxPositiveNumberHl);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
                else
                {
                    var mdef = (MeasurementDefinition?)pdef.DefnRef;
                    Measurements.ReadPropertyDetails(cm, mdef, ref defPrn, ref defPrnSign);
                    if (defPrnSign == 1) StoreBest(RuntimeModule.MinNegativeNumberHl);
                    else StoreBest(RuntimeModule.MaxPositiveNumberHl);
                }
                proposition = CompileLoopHeader(cm, 0, varIxLv[0], proposition, 0, 0, pdef, extremalDomain);
            }

            void StoreBest(int hl)
            {
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, bestS);
                EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, hl));
                EmitCode.Up(cm);
            }

            void ActOnExtremalMatch()
            {
                if (multipurposeFunction)
                {
                    EmitCode.Inv(cm, Primitives.IfelseBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.GtBip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.PropertyLoopSignHl));
                    EmitCode.ValNumber(cm, 0);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    ExtremalComparison(Primitives.GeBip);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    ExtremalComparison(Primitives.LeBip);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
                else
                {
                    ExtremalComparison(defPrnSign == 1 ? Primitives.GeBip : Primitives.LeBip);
                }
            }

            void ExtremalComparison(uint comparison)
            {
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, comparison);
                EmitCode.Down(cm);
                EmitPropertyLookup();
                EmitCode.ValSymbol(cm, KValue, bestS);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, bestS);
                EmitPropertyLookup();
                EmitCode.Up(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, bestWithS);
                EmitCode.ValSymbol(cm, KValue, varS[0]);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }

            // Emit code for a property lookup
            void EmitPropertyLookup()
            {
                EmitCode.Inv(cm, Primitives.PropertyvalueBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KValue, RTKindIDs.WeakIname(cm, extremalDomain[0]));
                EmitCode.ValSymbol(cm, KValue, varS[0]);
                if (multipurposeFunction)
                    EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.PropertyToBeTotalledHl));
                else
                    EmitCode.ValIname(cm, KValue, RTProperties.Iname(cm, defPrn));
                EmitCode.Up(cm);
            }

            void InitialisationBeforeLoop()
            {
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.GtBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, varIxS[0]);
                EmitCode.ValNumber(cm, 0);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.PostdecrementBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KValue, varIxS[0]);
                EmitCode.Up(cm);
                JumpToNextOuterLoop();
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KValue, varS[0]);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                JumpToNextOuterLoop();
                EmitCode.Up(cm);
                EmitCode.Up(cm);

                proposition = CompileLoopHeader(cm, 0, varIxLv[0], proposition, 0, 0, pdef, null);
            }
        }

        // Jump to next outer loop for this reason
        void JumpToNextOuterLoop()
        {
            EnsureNextOuterLoopLabel();
            EmitCode.Inv(cm, Primitives.JumpBip);
            EmitCode.Down(cm);
            EmitCode.Lab(cm, nextOuterLoopLabels[reason]);
            EmitCode.Up(cm);
        }

        // Place next outer loop label
        void PlaceNextOuterLoopLabel()
        {
            EnsureNextOuterLoopLabel();
            EmitCode.PlaceLabel(cm, nextOuterLoopLabels[reason]);
        }

        void EnsureNextOuterLoopLabel()
        {
            if (nextOuterLoopLabels[reason] is null)
            {
                var L = Str.New();
                f.WriteTo(L, ".NextOuterLoop_%d", reason);
                nextOuterLoopLabels[reason] = EmitCode.ReserveLabel(cm, L);
            }
        }

        void PostIncrement(InterSymbol? s)
        {
            EmitCode.Inv(cm, Primitives.PostincrementBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KValue, s);
            EmitCode.Up(cm);
        }

        void ReturnSymbol(InterSymbol? s)
        {
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, s);
            EmitCode.Up(cm);
        }
    }

    /// <summary>
    /// Compiles the header of a loop of variable <paramref name="var"/> through its domain.
    /// <paramref name="domainK"/>, when not null, is a one-element array standing for
    /// upstream's <c>kind **domain_K</c>, which receives the domain's kind.
    /// </summary>
    public static PcalcProp? CompileLoopHeader(CompilerModule cm, int var, LocalVariable? indexVar, PcalcProp? proposition,
        int avoidParentOptimisation, int grouped, PcalcPropDeferral? pdef, Kind?[]? domainK)
    {
        var km = cm.Kinds;
        var im = cm.Imperative;
        Kind? K = null;
        PcalcProp? kindPosition = null;
        var varTerm = Terms.NewVariable(cm.Calculus, var);
        var secondTerm = Terms.NewConstant(Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, indexVar));

        var parentOptimised = false;

        im.LoopSchema ??= new I6Schema();
        var loopSchema = im.LoopSchema;
        // the default, if we are unable to provide either kind or parent optimisation
        Quiddity.Calculus.Schemas.Modify(cm.Calculus, loopSchema, "objectloop (*1 ofclass Object)");

        // Scan the proposition to find the domain of the loop, and look for opportunities
        var bl = 0;
        var enabled = false;
        PcalcProp? plPrev = null;
        for (var pl = proposition; pl is not null; plPrev = pl, pl = pl.Next)
        {
            if (Atoms.IsOpener(pl.Element)) bl++;
            if (Atoms.IsCloser(pl.Element)) bl--;
            if (grouped != 0)
            {
                if (pl.Element == Atoms.DomainOpenAtom) enabled = true;
                if (pl.Element == Atoms.DomainCloseAtom) enabled = false;
                if (bl < 0) break;
                if (!enabled) continue;
                if (bl != 1) continue;
            }
            else
            {
                if (bl < 0) break;
                if (bl > 0) continue;
            }
            // Scan the part of the proposition establishing the domain
            if (KindPredicates.IsKindAtom(cm.Calculus, pl) && pl.Terms[0].Variable == var)
            {
                K = KindPredicates.GetKind(cm.Calculus, pl);
                kindPosition = plPrev;
            }

            if (avoidParentOptimisation == 0 &&
                pl.Element == Atoms.PredicateAtom && pl.Arity == 2)
            {
                // Consider parent optimisation on this binary predicate
                var bp = (BinaryPredicate?)pl.Predicate;
                if (bp == cm.Calculus.REquality)
                {
                    for (var chk = 0; chk <= 1; chk++)
                    {
                        var pf = pl.Terms[chk].Function;
                        if (pf is not null && pf.FnOf.Variable == var &&
                            BinaryPredicates.WriteOptimisedLoopSchema(cm.Calculus, loopSchema, pf.Bp))
                        {
                            secondTerm = pl.Terms[1 - chk];
                            parentOptimised = true;
                            proposition = Propositions.DeleteAtom(cm.Calculus, proposition, plPrev);
                            break;
                        }
                    }
                }
                else if (pl.Terms[0].Variable == var &&
                    BinaryPredicates.WriteOptimisedLoopSchema(cm.Calculus, loopSchema, bp))
                {
                    secondTerm = pl.Terms[1];
                    parentOptimised = true;
                    proposition = Propositions.DeleteAtom(cm.Calculus, proposition, plPrev);
                }
            }
        }

        if (K is not null && !parentOptimised)
        {
            // parent optimisation is stronger, so we prefer that
            if (CompileLoops.Schema(cm, loopSchema, K) == 0)
            {
                pdef!.RtpIname ??= Hierarchy.MakeInameIn(cm, RuntimeModule.RtpHl, InterNames.Location(pdef.PpdIname));
                Quiddity.Calculus.Schemas.Modify(cm.Calculus, loopSchema, "if (IssueIterationRTP(%n))",
                    pdef.RtpIname);
            }
            proposition = Propositions.DeleteAtom(cm.Calculus, proposition, kindPosition);
        }

        CompileSchemas.FromTermsInVoidContext(cm, loopSchema, ref varTerm, ref secondTerm);
        if (domainK is not null)
        {
            K ??= km.KObject;
            domainK[0] = Quiddity.Kinds.Kinds.Weaken(km, K, km.KObject);
        }
        return proposition;
    }

    /// <summary>
    /// Upstream's <c>Quantifiers::emit_test</c>, part of the linguistics module which
    /// <c>inform7</c> compiles only with the core module present: it compiles the test
    /// of the counts <paramref name="qcy"/> and <paramref name="qcn"/> against a quantifier.
    /// </summary>
    private static void EmitQuantifierTest(CompilerModule cm, Quantifier? quant, int quantificationParameter,
        InterSymbol? qcy, InterSymbol? qcn)
    {
        var KValue = cm.Kinds.KValue;
        EmitCode.Inv(cm, quant!.OperatorPrim);
        EmitCode.Down(cm);

        var TC = quant.TCoefficient;
        switch (TC)
        {
            case -1:
                if (quant.IsComplementary)
                {
                    EmitCode.ValSymbol(cm, KValue, qcy);
                    EmitCode.Inv(cm, Primitives.MinusBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KValue, qcn);
                    EmitCode.ValNumber(cm, unchecked((uint)quantificationParameter));
                    EmitCode.Up(cm);
                }
                else
                {
                    EmitCode.ValSymbol(cm, KValue, qcy);
                    EmitCode.ValNumber(cm, unchecked((uint)quantificationParameter));
                }
                break;
            case 10:
                EmitCode.ValSymbol(cm, KValue, qcy);
                EmitCode.ValSymbol(cm, KValue, qcn);
                break;
            case 0:
                EmitCode.ValSymbol(cm, KValue, qcy);
                EmitCode.ValNumber(cm, 0);
                break;
            default:
                if (quant.OperatorPrim != Primitives.EqBip)
                {
                    EmitCode.Inv(cm, Primitives.TimesBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KValue, qcy);
                    EmitCode.ValNumber(cm, 10);
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.TimesBip);
                    EmitCode.Down(cm);
                    EmitCode.ValNumber(cm, unchecked((uint)TC));
                    EmitCode.ValSymbol(cm, KValue, qcn);
                    EmitCode.Up(cm);
                }
                else
                {
                    EmitCode.ValSymbol(cm, KValue, qcy);
                    EmitCode.Inv(cm, Primitives.DivideBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.TimesBip);
                    EmitCode.Down(cm);
                    EmitCode.ValNumber(cm, unchecked((uint)TC));
                    EmitCode.ValSymbol(cm, KValue, qcn);
                    EmitCode.Up(cm);
                    EmitCode.ValNumber(cm, 10);
                    EmitCode.Up(cm);
                }
                break;
        }
        EmitCode.Up(cm);
    }
}
