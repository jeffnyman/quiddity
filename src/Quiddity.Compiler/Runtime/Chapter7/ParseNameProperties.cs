// Ported from Inform 7, runtime module: Chapter 7/Parse Name Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KH = Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int UniquePvpCounter; // unique_pvp_counter
}

public static partial class ParseName
{
    // Upstream's PARSING_DATA_FOR_SUBJ.
    private static ParsingData? Data(CompilerModule cm, InferenceSubject? subj) =>
        (ParsingData?)subj!.AdditionalDataForFeatures[cm.If.ParsingFeature!.AllocationId];

    private static Kind? KV(CompilerModule cm) => cm.Kinds.KValue;

    private static InterName? H(CompilerModule cm, int id) => Hierarchy.Find(cm, id);

    public static InterName? CompileIfNeeded(CompilerModule cm, InferenceSubject? subj)
    {
        var iname = Name.GetParseNameFnIname(cm, subj);
        var cg = Data(cm, subj)!.UnderstandAsThisSubject;
        if (CommandGrammars.IsEmpty(cm, cg) == 0)
        {
            var desc = Str.New();
            var W = InferenceSubjects.GetNameText(cm, subj);
            cm.Foundation.WriteTo(desc, "grammar-parsing GPR for '%W'", W);
            Sequence.Queue(cm, ParserAgent, subj, desc);
            return iname;
        }
        if (Visibility.AnyPropertyVisibleToSubject(cm, subj, 0) != 0)
        {
            var desc = Str.New();
            var W = InferenceSubjects.GetNameText(cm, subj);
            cm.Foundation.WriteTo(desc, "distinguish-only GPR for '%W'", W);
            Sequence.Queue(cm, DistinguisherAgent, subj, desc);
            return iname;
        }
        return null;
    }

    public static void DistinguisherAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var subj = (InferenceSubject)t!.Data!;
        var kit = GPRs.NewKit(cm);
        var save = ImperativeFunctions.Begin(cm, Name.GetParseNameFnIname(cm, subj));
        CompileHead(cm, kit, subj, 0);
        CompileTail(cm, kit);
        ImperativeFunctions.End(cm, save);
    }

    public static void ParserAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var subj = (InferenceSubject)t!.Data!;
        var cg = Data(cm, subj)!.UnderstandAsThisSubject;
        var kit = GPRs.NewKit(cm);
        var save = ImperativeFunctions.Begin(cm, Name.GetParseNameFnIname(cm, subj));
        CompileHead(cm, kit, subj, 1);
        RTCommandGrammars.CompileForSubjectGPR(cm, kit, cg);
        CompileTail(cm, kit);
        ImperativeFunctions.End(cm, save);
    }

    // Print a trace message if parser tracing is at least the given level.
    private static void TraceText(CompilerModule cm, int level, Action body)
    {
        EmitCode.Inv(cm, Primitives.IfdebugBip);
        EmitCode.Down(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.GeBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV(cm), H(cm, KH.ParserTraceHl));
        EmitCode.ValNumber(cm, (uint)level);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        body();
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void PrintText(CompilerModule cm, string text)
    {
        EmitCode.Inv(cm, Primitives.PrintBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, Str.Literal(text));
        EmitCode.Up(cm);
    }

    private static void PrintNumberSymbol(CompilerModule cm, InterSymbol? s)
    {
        EmitCode.Inv(cm, Primitives.PrintnumberBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), s);
        EmitCode.Up(cm);
    }

    private static void PrintNumberIname(CompilerModule cm, InterName? n)
    {
        EmitCode.Inv(cm, Primitives.PrintnumberBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV(cm), n);
        EmitCode.Up(cm);
    }

    private static void StoreSymbolFromIname(CompilerModule cm, InterSymbol? s, InterName? n)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV(cm), s);
        EmitCode.ValIname(cm, KV(cm), n);
        EmitCode.Up(cm);
    }

    private static void StoreInameFromSymbol(CompilerModule cm, InterName? n, InterSymbol? s)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, KV(cm), n);
        EmitCode.ValSymbol(cm, KV(cm), s);
        EmitCode.Up(cm);
    }

    private static void StoreSymbolFromSymbol(CompilerModule cm, InterSymbol? s, InterSymbol? v)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV(cm), s);
        EmitCode.ValSymbol(cm, KV(cm), v);
        EmitCode.Up(cm);
    }

    private static void StoreSymbolTrue(CompilerModule cm, InterSymbol? s)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV(cm), s);
        EmitCode.ValTrue(cm);
        EmitCode.Up(cm);
    }

    private static void StoreSymbolFalse(CompilerModule cm, InterSymbol? s)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV(cm), s);
        EmitCode.ValFalse(cm);
        EmitCode.Up(cm);
    }

    private static void StoreSymbolNumber(CompilerModule cm, InterSymbol? s, uint n)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV(cm), s);
        EmitCode.ValNumber(cm, n);
        EmitCode.Up(cm);
    }

    // Upstream's "Return minus two".
    private static void ReturnMinusTwo(CompilerModule cm)
    {
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, unchecked((uint)-2));
        EmitCode.Up(cm);
    }

    // Upstream's "Skip any words in the name property, in pass 1 only".
    private static void SkipNameWordsInPass1(CompilerModule cm, GprKit kit)
    {
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.AndBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.NeBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV(cm), H(cm, KH.ParserActionHl));
        EmitCode.ValIname(cm, KV(cm), H(cm, KH.ThesameHl));
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.PassS);
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        WhileWordInNameProperty(cm, kit.FS, false);

        EmitCode.Inv(cm, Primitives.PostdecrementBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, KV(cm), H(cm, KH.WnHl));
        EmitCode.Up(cm);
        StoreSymbolFromIname(cm, kit.TryFromWnS, H(cm, KH.WnHl));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    // while (WordInProperty(NextWordStopped(), self, name)) f = true; (or n++)
    private static void WhileWordInNameProperty(CompilerModule cm, InterSymbol? s, bool increment)
    {
        EmitCode.Inv(cm, Primitives.WhileBip);
        EmitCode.Down(cm);
        EmitCode.Call(cm, H(cm, KH.WordinpropertyHl));
        EmitCode.Down(cm);
        EmitCode.Call(cm, H(cm, KH.NextwordstoppedHl));
        EmitCode.ValIname(cm, KV(cm), H(cm, RuntimeModule.SelfHl));
        EmitCode.ValIname(cm, KV(cm), RTProperties.Iname(cm, ParsingPlugin.NameProperty(cm)));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        if (increment)
        {
            EmitCode.Inv(cm, Primitives.PostincrementBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV(cm), s);
            EmitCode.Up(cm);
        }
        else StoreSymbolTrue(cm, s);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    public static void CompileHead(CompilerModule cm, GprKit? kit, InferenceSubject? subj, int thereIsGrammar)
    {
        var testDistinguishability = 0;
        if (KindSubjects.ToKind(cm, subj) is not null) testDistinguishability = 1;

        GPRs.AddParseNameVars(cm, kit);
        // Compile a trace message
        TraceText(cm, 3, () => PrintText(cm, "Parse_name called\n"));

        // Exit at once if this is a plural test for an unparsable object
        if (thereIsGrammar != 0 &&
            Visibility.AnyPropertyVisibleToSubject(cm, subj, 1) == 0)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV(cm), H(cm, KH.ParserActionHl));
            EmitCode.ValIname(cm, KV(cm), H(cm, KH.ThesameHl));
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

        // Save word number
        StoreSymbolFromIname(cm, kit!.OriginalWnS, H(cm, KH.WnHl));
        StoreSymbolNumber(cm, kit.PassS, 1);
        EmitCode.Inv(cm, Primitives.WhileBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.LeBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.PassS);
        EmitCode.ValNumber(cm, 3);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        // Reset word number
        StoreInameFromSymbol(cm, H(cm, KH.WnHl), kit.OriginalWnS);
        // Open the inner loop over the words of the command
        StoreSymbolFromIname(cm, kit.TryFromWnS, H(cm, KH.WnHl));
        StoreSymbolFalse(cm, kit.FS);
        StoreSymbolNumber(cm, kit.NS, 0);
        EmitCode.Inv(cm, Primitives.WhileBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, 1);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        // Match any visible properties, and words in the name property, before the grammar
        SkipNameWordsInPass1(cm, kit);

        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.OrBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.PassS);
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.PassS);
        EmitCode.ValNumber(cm, 2);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        ConsiderVisibleProperties(cm, kit, subj, testDistinguishability);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        SkipNameWordsInPass1(cm, kit);
    }

    public static void CompileResetCodeAfterFailedLine(CompilerModule cm, GprKit? kit, int pluralised)
    {
        if (pluralised != 0)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KV(cm), H(cm, KH.ParserActionHl));
            EmitCode.ValIname(cm, KV(cm), H(cm, KH.PluralfoundHl));
            EmitCode.Up(cm);
        }
        StoreSymbolFromIname(cm, kit!.TryFromWnS, H(cm, KH.WnHl));
        StoreSymbolTrue(cm, kit.FS);
        EmitCode.Inv(cm, Primitives.ContinueBip);

        EmitCode.PlaceLabel(cm, kit.FailLabel);
        StoreInameFromSymbol(cm, H(cm, KH.WnHl), kit.TryFromWnS);
    }

    public static void CompileTail(CompilerModule cm, GprKit? kit)
    {
        // Close the inner loop
        EmitCode.Inv(cm, Primitives.BreakBip);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        // Count words in the name property, and work out the score for this pass
        WhileWordInNameProperty(cm, kit!.NS, true);

        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.OrBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.FS);
        EmitCode.Inv(cm, Primitives.GtBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.NS);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV(cm), kit.NS);
        EmitCode.Inv(cm, Primitives.MinusBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.PlusBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.NS);
        EmitCode.ValSymbol(cm, KV(cm), kit.TryFromWnS);
        EmitCode.Up(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.OriginalWnS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        RecordPassScore(cm, kit, 1, kit.Pass1NS);
        RecordPassScore(cm, kit, 2, kit.Pass2NS);
        EmitCode.Inv(cm, Primitives.PostincrementBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV(cm), kit.PassS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        // Compile a trace message of the pass scores
        TraceText(cm, 3, () =>
        {
            PrintText(cm, "Pass 1: ");
            PrintNumberSymbol(cm, kit.Pass1NS);
            PrintText(cm, " Pass 2: ");
            PrintNumberSymbol(cm, kit.Pass2NS);
            PrintText(cm, " Pass 3: ");
            PrintNumberSymbol(cm, kit.NS);
            PrintText(cm, "\n");
        });
        // Take the best score
        TakeHigherScore(cm, kit, kit.Pass1NS);
        TakeHigherScore(cm, kit, kit.Pass2NS);
        // Set the word number to just after the best match
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, KV(cm), H(cm, KH.WnHl));
        EmitCode.Inv(cm, Primitives.PlusBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.OriginalWnS);
        EmitCode.ValSymbol(cm, KV(cm), kit.NS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        // Return the score, or -1 for no match
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.NS);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, unchecked((uint)-1));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Call(cm, H(cm, KH.DetectpluralwordHl));
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.OriginalWnS);
        EmitCode.ValSymbol(cm, KV(cm), kit.NS);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.NS);
        EmitCode.Up(cm);
    }

    private static void RecordPassScore(CompilerModule cm, GprKit kit, uint pass, InterSymbol? passNS)
    {
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.PassS);
        EmitCode.ValNumber(cm, pass);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        StoreSymbolFromSymbol(cm, passNS, kit.NS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void TakeHigherScore(CompilerModule cm, GprKit kit, InterSymbol? passNS)
    {
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.GtBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), passNS);
        EmitCode.ValSymbol(cm, KV(cm), kit.NS);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        StoreSymbolFromSymbol(cm, kit.NS, passNS);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    public static void ConsiderVisibleProperties(CompilerModule cm, GprKit? kit, InferenceSubject? subj, int testDistinguishability)
    {
        var phase = 2;
        if (testDistinguishability != 0) phase = 1;
        for (; phase <= 2; phase++)
        {
            var visiblePropertiesCodeWritten = false;
            foreach (var pr in cm.Foundation.Memory.LoopOver<Property>())
            {
                if (Properties.IsEitherOr(cm, pr) != 0 && RTProperties.StoredInNegation(cm, pr) != 0) continue;
                var pp = PropertyPermissions.Find(cm, subj, pr, 1);
                if (pp is not null && Visibility.GetLevel(cm, pp) > 0)
                {
                    // Consider this visible property
                    if (!visiblePropertiesCodeWritten)
                    {
                        visiblePropertiesCodeWritten = true;
                        if (phase == 1)
                            BeginDistinguishingVisibleProperties(cm, kit);
                        else
                            BeginParsingVisibleProperties(cm, kit);
                    }

                    var visibilityCondition = Visibility.GetCondition(cm, pp);
                    if (visibilityCondition is not null)
                    {
                        if (phase == 1)
                            TestDistinguishVisibleProperty(cm, kit, visibilityCondition);
                        else
                            TestParseVisibleProperty(cm, kit, visibilityCondition);
                    }

                    if (phase == 1)
                        DistinguishVisibleProperty(cm, kit, pr);
                    else
                        ParseVisibleProperty(cm, kit, subj, pr, Visibility.GetLevel(cm, pp));

                    if (visibilityCondition is not null)
                    {
                        EmitCode.Up(cm); EmitCode.Up(cm);
                    }
                }
            }
            if (visiblePropertiesCodeWritten)
            {
                if (phase == 1)
                    FinishDistinguishingVisibleProperties(cm, kit);
                else
                    FinishParsingVisibleProperties(cm, kit);
            }
        }
    }

    public static void BeginDistinguishingVisibleProperties(CompilerModule cm, GprKit? kit)
    {
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV(cm), H(cm, KH.ParserActionHl));
        EmitCode.ValIname(cm, KV(cm), H(cm, KH.ThesameHl));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        TraceText(cm, 4, () =>
        {
            PrintText(cm, "p1, p2 = ");
            PrintNumberIname(cm, H(cm, KH.ParserOneHl));
            PrintText(cm, ", ");
            PrintNumberIname(cm, H(cm, KH.ParserTwoHl));
            PrintText(cm, "\n");
        });
        StoreSymbolFromIname(cm, kit!.SsS, H(cm, RuntimeModule.SelfHl));
    }

    public static void TestDistinguishVisibleProperty(CompilerModule cm, GprKit? kit, ParseNode? spec)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, KV(cm), H(cm, RuntimeModule.SelfHl));
        EmitCode.ValIname(cm, KV(cm), H(cm, KH.ParserOneHl));
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV(cm), kit!.FS);
        CompileValues.ToCodeValOfKind(cm, spec, cm.Kinds.KTruthState);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, KV(cm), H(cm, RuntimeModule.SelfHl));
        EmitCode.ValIname(cm, KV(cm), H(cm, KH.ParserTwoHl));
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV(cm), kit.GS);
        CompileValues.ToCodeValOfKind(cm, spec, cm.Kinds.KTruthState);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.NeBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.FS);
        EmitCode.ValSymbol(cm, KV(cm), kit.GS);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        ReturnMinusTwo(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.FS);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
    }

    public static void DistinguishVisibleProperty(CompilerModule cm, GprKit? kit, Property? prn)
    {
        var C = Str.New();
        cm.Foundation.WriteTo(C, "Distinguishing property %n", RTProperties.Iname(cm, prn));
        EmitCode.Comment(cm, C);

        if (Properties.IsEitherOr(cm, prn) != 0)
        {
            DistinguishEitherOr(cm, prn, KH.ParserOneHl, KH.ParserTwoHl);
            DistinguishEitherOr(cm, prn, KH.ParserTwoHl, KH.ParserOneHl);
        }
        else
        {
            var K = ValueProperties.Kind(cm, prn);
            var distinguisher = RTKindConstructors.DistinguisherFunctionIname(cm, K);
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            if (distinguisher is not null)
            {
                EmitCode.Call(cm, distinguisher);
                EmitCode.Down(cm);
                PropertyValueOf(cm, H(cm, KH.ParserOneHl), prn);
                PropertyValueOf(cm, H(cm, KH.ParserTwoHl), prn);
                EmitCode.Up(cm);
            }
            else
            {
                EmitCode.Inv(cm, Primitives.NeBip);
                EmitCode.Down(cm);
                PropertyValueOf(cm, H(cm, KH.ParserOneHl), prn);
                PropertyValueOf(cm, H(cm, KH.ParserTwoHl), prn);
                EmitCode.Up(cm);
            }
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            ReturnMinusTwo(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    private static void DistinguishEitherOr(CompilerModule cm, Property? prn, int hasHl, int lacksHl)
    {
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.AndBip);
        EmitCode.Down(cm);
        EmitCode.TestIfInameHasProperty(cm, KV(cm), H(cm, hasHl), prn);
        EmitCode.Inv(cm, Primitives.NotBip);
        EmitCode.Down(cm);
        EmitCode.TestIfInameHasProperty(cm, KV(cm), H(cm, lacksHl), prn);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        ReturnMinusTwo(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void PropertyValueOf(CompilerModule cm, InterName? owner, Property? prn)
    {
        EmitCode.Inv(cm, Primitives.PropertyvalueBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV(cm), RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
        EmitCode.ValIname(cm, KV(cm), owner);
        EmitCode.ValIname(cm, KV(cm), RTProperties.Iname(cm, prn));
        EmitCode.Up(cm);
    }

    public static void FinishDistinguishingVisibleProperties(CompilerModule cm, GprKit? kit)
    {
        StoreInameFromSymbol(cm, H(cm, RuntimeModule.SelfHl), kit!.SsS);
        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    public static void BeginParsingVisibleProperties(CompilerModule cm, GprKit? kit)
    {
        EmitCode.Comment(cm, Str.Literal("Match any number of visible property values"));
        StoreSymbolFromIname(cm, kit!.TryFromWnS, H(cm, KH.WnHl));
        StoreSymbolTrue(cm, kit.GS);
        EmitCode.Inv(cm, Primitives.WhileBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV(cm), kit.GS);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        StoreSymbolFalse(cm, kit.GS);
    }

    public static void TestParseVisibleProperty(CompilerModule cm, GprKit? kit, ParseNode? spec)
    {
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        CompileValues.ToCodeValOfKind(cm, spec, cm.Kinds.KTruthState);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
    }

    public static void ParseVisibleProperty(CompilerModule cm, GprKit? kit, InferenceSubject? subj, Property? prn, int visibilityLevel)
    {
        var C = Str.New();
        cm.Foundation.WriteTo(C, "Parsing property %n", RTProperties.Iname(cm, prn));
        EmitCode.Comment(cm, C);

        if (Properties.IsEitherOr(cm, prn) != 0)
        {
            var L = Str.New();
            cm.Foundation.WriteTo(L, ".pvp_pass_L_%d", cm.Runtime.UniquePvpCounter++);
            var passLabel = EmitCode.ReserveLabel(cm, L);

            ParseVisibleEitherOr(cm, kit, prn, visibilityLevel, passLabel);
            var prnbar = EitherOrProperties.GetNegation(cm, prn);
            if (prnbar is not null)
                ParseVisibleEitherOr(cm, kit, prnbar, visibilityLevel, passLabel);

            EmitCode.PlaceLabel(cm, passLabel);
        }
        else
        {
            StoreInameFromSymbol(cm, H(cm, KH.WnHl), kit!.TryFromWnS);

            StoreSymbolFromIname(cm, kit.SpnS, H(cm, KH.ParsedNumberHl));
            StoreSymbolFromIname(cm, kit.SsS, H(cm, KH.EtypeHl));

            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            var K = ValueProperties.Kind(cm, prn);
            var recogGpr = RTKindConstructors.RecognitionOnlyGPRIname(cm, K);
            if (recogGpr is not null)
            {
                EmitCode.Inv(cm, Primitives.EqBip);
                EmitCode.Down(cm);
                EmitCode.Call(cm, recogGpr);
                EmitCode.Down(cm);
                PropertyValueOf(cm, H(cm, RuntimeModule.SelfHl), prn);
                EmitCode.Up(cm);
                EmitCode.ValIname(cm, KV(cm), H(cm, KH.GprPrepositionHl));
                EmitCode.Up(cm);
            }
            else if (KindsBehaviour.IsUnderstandable(cm.Kinds, K))
            {
                if (RTKindConstructors.GPRProvidedByKit(cm, K) != 0)
                {
                    GprMatchesPropertyValue(cm, K, prn);
                }
                else if (KindsBehaviour.IsAnEnumeration(cm.Kinds, K))
                {
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.Call(cm, RTKindConstructors.InstanceGPRIname(cm, K, 1));
                    EmitCode.Down(cm);
                    PropertyValueOf(cm, H(cm, RuntimeModule.SelfHl), prn);
                    EmitCode.Up(cm);
                    EmitCode.ValIname(cm, KV(cm), H(cm, KH.GprNumberHl));
                    EmitCode.Up(cm);
                }
                else
                {
                    GprMatchesPropertyValue(cm, K, prn);
                }
            }
            else InternalErrorException.Raise("Unable to recognise kind of value in parsing", "inform7/runtime-module/Chapter 7/Parse Name Properties.w", 1012);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            StoreSymbolFromIname(cm, kit.TryFromWnS, H(cm, KH.WnHl));
            StoreSymbolTrue(cm, kit.GS);
            if (visibilityLevel == 2)
            {
                StoreSymbolTrue(cm, kit.FS);
            }
            EmitCode.Up(cm);
            EmitCode.Up(cm);

            StoreInameFromSymbol(cm, H(cm, KH.ParsedNumberHl), kit.SpnS);
            StoreInameFromSymbol(cm, H(cm, KH.EtypeHl), kit.SsS);
        }
    }

    // (GPR() == GPR_NUMBER) && (self.prn == parsed_number)
    private static void GprMatchesPropertyValue(CompilerModule cm, Kind? K, Property? prn)
    {
        EmitCode.Inv(cm, Primitives.AndBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.Call(cm, RTKindConstructors.GPRIname(cm, K, 1));
        EmitCode.ValIname(cm, KV(cm), H(cm, KH.GprNumberHl));
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        PropertyValueOf(cm, H(cm, RuntimeModule.SelfHl), prn);
        EmitCode.ValIname(cm, KV(cm), H(cm, KH.ParsedNumberHl));
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    // Upstream's "Record a successful match of a visible property".
    private static void RecordSuccess(CompilerModule cm, GprKit kit, int visibilityLevel, InterSymbol? passL)
    {
        StoreSymbolFromIname(cm, kit.TryFromWnS, H(cm, KH.WnHl));
        StoreSymbolTrue(cm, kit.GS);
        if (visibilityLevel == 2)
        {
            StoreSymbolTrue(cm, kit.FS);
        }
        if (passL is not null)
        {
            EmitCode.Inv(cm, Primitives.JumpBip);
            EmitCode.Down(cm);
            EmitCode.Lab(cm, passL);
            EmitCode.Up(cm);
        }
    }

    public static void ParseVisibleEitherOr(CompilerModule cm, GprKit? kit, Property? prn, int visibilityLevel, InterSymbol? passL)
    {
        var cg = EitherOrProperties.GetParsingGrammar(cm, prn);
        StoreInameFromSymbol(cm, H(cm, KH.WnHl), kit!.TryFromWnS);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        var W = prn!.Name;
        var j = 0;
        for (var i = Wordings.FirstWn(W); i >= 0 && i <= Wordings.LastWn(W); i++) j++;
        var ands = 0;
        if (j > 0) { EmitCode.Inv(cm, Primitives.AndBip); EmitCode.Down(cm); ands++; }
        EmitCode.TestIfInameHasProperty(cm, KV(cm), H(cm, RuntimeModule.SelfHl), prn);
        var k = 0;
        for (var i = Wordings.FirstWn(W); i >= 0 && i <= Wordings.LastWn(W); i++)
        {
            if (k < j - 1) { EmitCode.Inv(cm, Primitives.AndBip); EmitCode.Down(cm); ands++; }
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, H(cm, KH.NextwordstoppedHl));
            var N = Str.New();
            cm.Foundation.WriteTo(N, "%N", i);
            EmitCode.ValDword(cm, N);
            EmitCode.Up(cm);
            k++;
        }

        for (var a = 0; a < ands; a++) EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        RecordSuccess(cm, kit, visibilityLevel, passL);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        if (cg is not null)
        {
            StoreInameFromSymbol(cm, H(cm, KH.WnHl), kit.TryFromWnS);
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.AndBip);
            EmitCode.Down(cm);
            EmitCode.TestIfInameHasProperty(cm, KV(cm), H(cm, RuntimeModule.SelfHl), prn);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, RTCommandGrammars.GetPropertyGPRFnIname(cm, cg));
            EmitCode.ValIname(cm, KV(cm), H(cm, KH.GprPrepositionHl));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            RecordSuccess(cm, kit, visibilityLevel, passL);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    public static void FinishParsingVisibleProperties(CompilerModule cm, GprKit? kit)
    {
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Comment(cm, Str.Literal("try_from_wn is now advanced past any visible property values"));
        StoreInameFromSymbol(cm, H(cm, KH.WnHl), kit!.TryFromWnS);
    }
}
