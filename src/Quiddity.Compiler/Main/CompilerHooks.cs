// Ported from Inform 7: the code which the lower modules compile only when the compiler's
// own modules are present (#ifdef CORE_MODULE, IF_MODULE and the tool-defined macros such
// as TERM_DOMAIN_FROM_KIND_FUNCTION), supplied to them as hooks.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;
using SupervisorExtensions = Quiddity.Supervisor.Extensions;

namespace Quiddity.Compiler.Main;

/// <summary>
/// The hooks which supply the lower modules with what upstream compiles into them only in
/// <c>inform7</c>: code under <c>#ifdef CORE_MODULE</c> or <c>IF_MODULE</c>, and the
/// functions which <c>inform7</c> names in its tool-defined macros.
/// </summary>
public static class CompilerHooks
{
    public static void Install(CompilerModule cm)
    {
        InstallWordsAndHtmlHooks(cm);
        InstallLexiconHooks(cm);
        InstallLinguisticsHooks(cm);
        InstallKindsHooks(cm);
        InstallCalculusHooks(cm);
        InstallBuildingHooks(cm);
        InstallPipelineHooks(cm);
        InstallSupervisorHooks(cm);
    }

    private static void InstallWordsAndHtmlHooks(CompilerModule cm)
    {
        // Under CORE_MODULE, Preform accumulates the readings of a multiplicitous nonterminal.
        cm.Words.Preform.AddReading = (existing, reading, W) =>
            SyntaxTree.AddReading((ParseNode?)existing, (ParseNode?)reading, W);

        // The problems and words modules are both present in inform7.
        cm.Foundation.Html.ProblemsModulePresent = true;
        cm.Foundation.Html.WordsModulePresent = true;
        // DocReferences::doc_mark_used, under CORE_MODULE.
        cm.Html.ExtensionIsStandard = sf =>
        {
            var E = SupervisorExtensions.CorrespondingTo(sf);
            if (E is null) return null;
            return SupervisorExtensions.IsStandard(E);
        };
    }

    private static void InstallBuildingHooks(CompilerModule cm)
    {
        cm.Bytecode.CoreModulePresent = true;
        var schemas = cm.Building.Schemas;
        schemas.CoreModulePresent = true;
        schemas.ExtremalPropertyParser = pname =>
        {
            var W = cm.Words.Feeds.FeedText(pname);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.PropertyName, W) != 0)
                return cm.Words.Nonterminals.MostRecentResultP;
            return null;
        };
        schemas.LocalVariableSymbol = identifier =>
        {
            var lvar = LocalVariables.ByIdentifier(cm, identifier);
            return lvar is null ? null : LocalVariables.Declare(cm, lvar);
        };
        schemas.Errors.I6LevelError = (message, quote, at) => SourceProblems.I6LevelError(cm, message, quote, at);
        schemas.Errors.InterSchemaErrors = sch => SourceProblems.InterSchemaErrors(cm, sch);
    }

    private static void InstallPipelineHooks(CompilerModule cm)
    {
        var pipeline = cm.Pipeline;
        var pm = cm.Problems;
        pipeline.FilenameOfPipeline = (name, searchList) =>
            InterSkill.FilenameOfPipeline(cm.Supervisor, name, (List<InbuildNest>?)searchList ?? []);
        pipeline.SyntaxProblem = (tfp, syntax, erm, full) =>
        {
            PipelineSyntaxPreamble(cm, erm);
            pm.DoNotLocateProblems = true;
            PM.IssueProblemBegin(pm, Task.SyntaxTree(cm), "****");
            PM.QuoteNumber(pm, 1, tfp?.LineCount ?? 0);
            PM.QuoteStream(pm, 2, syntax);
            PM.QuoteStreamTintedRed(pm, 3, full);
            PM.IssueProblemBegin(pm, Task.SyntaxTree(cm), "****");
            PM.IssueProblemSegment(pm, "Line %1 '%2': %3");
            PM.IssueProblemEnd(pm);
            pm.DoNotLocateProblems = false;
        };
        pipeline.ExecutionProblem = (step, erm, full) =>
        {
            pm.DoNotLocateProblems = true;
            PM.IssueProblemBegin(pm, null, erm);
            PM.IssueProblemSegment(pm,
                "Something went wrong late in compilation, when working through the " +
                "'pipeline' of code-generation steps. (This should not normally happen " +
                "unless your source text is making use of '(-' and '-)' and getting " +
                "that wrong, or unless you are experimenting with non-standard pipelines.) " +
                "The pipeline looks like so:");
            PM.IssueProblemEnd(pm);
            PM.QuoteStream(pm, 1, full);
            if (step is not null)
            {
                var N = 1;
                foreach (var someStep in step.Pipeline.Steps)
                {
                    var description = Str.New();
                    ParsingPipelines.WriteStep(cm.Foundation, description, someStep);
                    PM.IssueProblemBegin(pm, Task.SyntaxTree(cm), "****");
                    PM.QuoteNumber(pm, 1, N);
                    if (someStep == step) PM.QuoteStreamTintedRed(pm, 2, description);
                    else PM.QuoteStreamTintedGreen(pm, 2, description);
                    PM.IssueProblemSegment(pm, "%1. %2");
                    PM.IssueProblemEnd(pm);
                    if (someStep == step)
                    {
                        PM.IssueProblemBegin(pm, Task.SyntaxTree(cm), "****");
                        PM.QuoteStream(pm, 1, full);
                        PM.IssueProblemSegment(pm, "Problem: %1");
                        PM.IssueProblemEnd(pm);
                    }
                    N++;
                }
            }
            pm.DoNotLocateProblems = false;
            if (cm.Foundation.DebuggingLog.AspectSwitchedOn(CoreModule.InterDa))
                TextualInter.Write(cm.Foundation.DebugLog, Emit.Tree(cm), null);
        };

        // Final: the long-words warning and fatal problems, as compiled with the core module.
        cm.Final.LongWordsWarning = (gen, S, previous) =>
        {
            PM.QuoteStream(pm, 1, S);
            PM.QuoteStream(pm, 2, previous);
            PM.QuoteNumber(pm, 3, gen.DictionaryResolution);
            StandardProblems.HandmadeWarning(pm, Task.SyntaxTree(cm),
                new Sigil("WM_LongWords", "inter/final-module/Chapter 2/Code Generators.w", 451));
            PM.IssueProblemSegment(pm,
                "This project places two words '%1' and '%2' into the dictionary " +
                "used for reading player commands. But because they differ only " +
                "after %3 characters, which is the current setting for " +
                "'Use dictionary resolution', this might cause confusion.");
            PM.IssueWarningEnd(pm);
        };
        cm.Final.FatalProblem = message => PM.Fatal(pm, message);
        cm.Final.FatalProblemOnFile = (message, F) => PM.FatalOnFile(pm, message, F);

        // Index.
        var index = cm.Index;
        index.Html = cm.Html;
        index.IfModulePresent = true;
        index.PathIndex = () => Task.IndexPath(cm);
        index.FatalOnFile = (message, F) => PM.FatalOnFile(pm, message, F);
        index.ExtensionOfSource = sf =>
        {
            var E = SupervisorExtensions.CorrespondingTo(sf);
            if (E is null) return null;
            var work = E.AsCopy.Edition.Work;
            return new IndexedExtension(SupervisorExtensions.IsStandard(E),
                OUT => Works.BeginExtensionLink(cm.Foundation, OUT, work, null),
                OUT => Works.EndExtensionLink(cm.Foundation, OUT, work))
            {
                BuiltIn = Nests.GetTag(Copies.Origin(E.AsCopy)) == Nests.InternalNestTag,
            };
        };
        index.RunStage = step => RunIndexStage(cm, step);
    }

    /// <summary>The first problem of a syntax error in a pipeline, as upstream's Pipeline Errors write it.</summary>
    private static void PipelineSyntaxPreamble(CompilerModule cm, string erm)
    {
        var pm = cm.Problems;
        pm.DoNotLocateProblems = true;
        PM.IssueProblemBegin(pm, null, erm);
        PM.IssueProblemSegment(pm,
            "I was nearly done, and about to run through the 'pipeline' of " +
            "code-generation steps, but it turned out to have a syntax error. " +
            "(The built-in pipelines do not have syntax errors, so this must be " +
            "because you are experimenting with a non-standard pipeline,) " +
            "Specifically:");
        PM.IssueProblemEnd(pm);
    }

    /// <summary>Upstream's <c>IndexStage::run</c>, as compiled with the supervisor and core modules.</summary>
    private static void RunIndexStage(CompilerModule cm, PipelineStep step)
    {
        var I = step.Ephemera.Tree;
        var req = Task.GetIndexRequirements(cm);
        var project = InterSkill.GetAssociatedProject(cm.Supervisor);
        if (project is null) return;
        if ((req & IndexStage.IndexRequiredBit) != 0 || (req & IndexStage.EpsMapRequiredBit) != 0 ||
            (req & IndexStage.ExtensionsIndexRequiredBit) != 0)
        {
            var E = Quiddity.Supervisor.Languages.FindFor(cm.Supervisor, Str.Literal("English"), Projects.NestList(project));
            var L = Projects.GetLanguageOfIndex(project);
            Filename? englishText = null;
            if (E != L) englishText = Filenames.In(Quiddity.Supervisor.Languages.PathToBundle(E!), Str.Literal("Index.txt"));
            var session = IndexStage.IndexSessionFor(cm.Index, I!, englishText,
                Filenames.In(Quiddity.Supervisor.Languages.PathToBundle(L!), Str.Literal("Index.txt")));
            if ((req & IndexStage.IndexRequiredBit) != 0)
                Indexing.GenerateIndexWebsite(session, Projects.IndexStructure(project));
            if ((req & IndexStage.ExtensionsIndexRequiredBit) != 0)
                ExtensionWebsite.Update(project);
            if ((req & IndexStage.EpsMapRequiredBit) != 0)
                Indexing.GenerateEpsMap(session, Task.EpsmapFile(cm), null);
            // Quiddity's: the Index as data, read after everything else, so that it cannot change them
            if ((req & IndexStage.IndexRequiredBit) != 0) IndexData.Write(session, IndexDeclarations(cm));
            Indexing.CloseSession(session);
        }
    }

    /// <summary>
    /// Quiddity's: the sections for the Index as data which the directory extensions the
    /// story includes declare, in <c>Materials/Data/index-sections.json</c>, in the order they were read.
    /// </summary>
    private static List<IndexDeclaration> IndexDeclarations(CompilerModule cm)
    {
        var found = new List<IndexDeclaration>();
        foreach (var E in cm.Foundation.Memory.LoopOver<InformExtension>())
        {
            if (E.ReadIntoFile is null || E.AsCopy.LocationIfPath is not { } P) continue;
            var folder = cm.Foundation.HostPath(P);
            var file = Path.Combine(folder, "Materials", "Data", "index-sections.json");
            if (!File.Exists(file)) continue;
            var work = E.AsCopy.Edition.Work;
            found.Add(new IndexDeclaration($"{work.Title} by {work.AuthorName}", Path.GetFullPath(folder), Path.GetFullPath(file)));
        }
        return found;
    }

    private static void InstallSupervisorHooks(CompilerModule cm)
    {
        var s = cm.Supervisor;
        s.IndexModulePresent = true;
        s.SetUseOptionImmediately = r => CoreCompilationSettings.Set(cm, r, -1, null, null);
        s.NeptuneFileUnopenable = () => StandardProblems.UnlocatedProblem(cm.Problems, Task.SyntaxTree(cm),
            new Sigil("BelievedImpossible", "inbuild/supervisor-module/Chapter 5/Kit Services.w", 343),
            "I couldn't open a Neptune file for defining built-in kinds.");
        s.DocumentExtensionInDetail = (OUT, E) => IndexExtensions.DocumentInDetail(cm, OUT, E);
        s.BinaryInterIsObsolete = F =>
        {
            var V = BinaryInter.TestFileVersion(cm.Foundation, F);
            if (!VersionNumbers.IsNull(V) && !InterVersion.CheckReadable(V))
            {
                var currentVersion = InterVersion.Current();
                cm.Foundation.Log("Forcing rebuild of '%f' because it uses Inter v%v, and we want %v\n",
                    F, V, currentVersion);
                return true;
            }
            return false;
        };
        s.CodeGenerateInternally = (S, BM, searchList) => CodeGenerateInternally(cm, S, searchList);
    }

    /// <summary>Upstream's <c>InterSkill::code_generate_internally</c>, as compiled with the pipeline and core modules.</summary>
    private static bool CodeGenerateInternally(CompilerModule cm, BuildStep S, List<InbuildNest>? searchList)
    {
        var s = cm.Supervisor;
        var f = cm.Foundation;
        var project = Projects.FromCopy(S.AssociatedCopy)!;
        var backEnd = System.Diagnostics.Stopwatch.StartNew();
        s.InterskillAssociatedProject = project;
        cm.Pipeline.SetArchitecture(Architectures.ToCodename(TargetVMs.GetArchitecture(S.ForVM)));
        var pipelineVars = s.PipelineVars!;
        Str.Copy(Dictionaries.CreateText(pipelineVars, Str.Literal("*in")), Str.Literal("*memory"));
        Str.Copy(Dictionaries.CreateText(pipelineVars, Str.Literal("*out")),
            Filenames.GetLeafname(S.Vertex!.AsFile));
        if (s.InterskillDebuggingFlag)
            Str.Copy(Dictionaries.CreateText(pipelineVars, Str.Literal("*tout")), Str.Literal("*log"));

        var F = s.InterPipelineFile;
        if (F is null)
        {
            var req = Requirements.AnyVersionOf(Works.New(s.PipelineGenre, s.InterPipelineName, null));
            var R = Nests.SearchForBest(s, req, searchList ?? []);
            if (R is null)
            {
                f.Errors.WithText("inter pipeline '%S' could not be found", s.InterPipelineName);
                return false;
            }
            F = R.Copy.LocationIfFile;
        }
        var pipeline = ParsingPipelines.FromFile(cm.Pipeline, F!, pipelineVars, searchList);
        if (pipeline is null)
        {
            f.Errors.Nowhere("inter pipeline file could not be parsed");
            return false;
        }
        RunningPipelines.Run(Filenames.Up(S.Vertex.AsFile), pipeline, Emit.Tree(cm), null,
            Projects.ListOfAttachmentInstructions(project, LoadBinaryKitsStage.NewRequirement), S.ForVM, false);

        f.Log("Back end elapsed time: %dcs\n", (int)(backEnd.ElapsedMilliseconds / 10));
        Hierarchy.Log(cm);
        return true;
    }

    private static void InstallLexiconHooks(CompilerModule cm)
    {
        var lex = cm.Lexicon;
        // inform7 redefines these bitmaps in the values module (Meaning Codes).
        lex.ExactParsingBitmap = (uint)ValuesModule.ExactParsingBitmap;
        lex.ParametrisedParsingBitmap = (uint)ValuesModule.ParametrisedParsingBitmap;
        // Under CORE_MODULE, registering a noun or kind marks its words for the
        // nonterminals which recognise them.
        lex.RegistrationMarker = (mc, W) =>
        {
            if (mc == LexiconModule.NounMC || mc == LexiconModule.ExactNounMC)
                for (var i = Wordings.FirstWn(W); i <= Wordings.LastWn(W); i++)
                    cm.Words.Nti.MarkWord(i, cm.Knowledge.Nonterminals.SObjectInstance);
            if (mc == KindsModule.KindSlowMC)
                for (var i = Wordings.FirstWn(W); i <= Wordings.LastWn(W); i++)
                    cm.Words.Nti.MarkWord(i, cm.Kinds.Nonterminals.KKind);
        };
        lex.PhraseAllowsOptions = em =>
            PhraseOptions.AllowsOptions(cm, ToPhraseFamily.MeaningAsPhrase(cm, em)) != 0;
        lex.IsPhraseOptionAnnot = CoreModule.IsPhraseOptionAnnot;
    }

    private static void InstallLinguisticsHooks(CompilerModule cm)
    {
        // Under CORE_MODULE, a quantifier's operator is also an Inter primitive.
        cm.Linguistics.QuantifierOperatorPrim = op => op switch
        {
            "==" => Primitives.EqBip,
            "~=" => Primitives.NeBip,
            ">=" => Primitives.GeBip,
            ">" => Primitives.GtBip,
            "<=" => Primitives.LeBip,
            "<" => Primitives.LtBip,
            _ => InternalErrorException.Raise<uint>("unfamiliar operator", "services/linguistics-module/Chapter 2/Determiners and Quantifiers.w", 126),
        };
    }

    private static void InstallKindsHooks(CompilerModule cm)
    {
        var km = cm.Kinds;
        km.NewConstructorHook = con =>
        {
            con.CompilationData = RTKindConstructors.NewCompilationData(cm, con);
            KindSubjects.New(cm, con);
        };
        km.ParsingFeatureInactive = () => !Features.IsActive(cm.If.ParsingFeature!);
        km.KindVariableFromContext = v => Frames.GetKindVariable(cm, v);
        km.ProtectedModelProcedure = () =>
        {
            if (cm.Knowledge.AssertRecursionDepth == 0)
                InternalErrorException.Raise("protected model-affecting procedure used outside proposition assert");
        };
    }

    private static void InstallCalculusHooks(CompilerModule cm)
    {
        var calc = cm.Calculus;
        var km = cm.Kinds;

        // The tool-defined functions of inform7.
        calc.TermDomainFromKind = K => KindSubjects.FromKind(cm, K);
        calc.TermDomainToKind = d => KindSubjects.ToKind(cm, (InferenceSubject?)d);
        calc.TermDomainWording = d => InferenceSubjects.GetNameText(cm, (InferenceSubject?)d);
        calc.ValueToKind = spec => Specifications.ToKind(cm, spec);
        calc.RvalueToKind = spec => Specifications.RvalueToKind(cm, spec);
        calc.ValueToRelation = spec => Rvalues.ToBinaryPredicate(cm, spec);
        calc.NpIsDescriptive = spec => Specifications.IsDescriptionLike(cm, spec) != 0;
        calc.NpToProposition = spec => Specifications.ToProposition(cm, spec);
        calc.ConstantNt = (uint)CoreModule.ConstantNt;

        // Binary predicates.
        calc.NewBpCompilationData = bp => RTRelations.NewCompilationData(cm, bp);
        calc.ExplicitRelationFormToText = bp => ExplicitRelations.FormToText(cm, bp);

        // Schemas.
        calc.CompileSchema = sch =>
            cm.Building.Schemas.FromI6s(sch.Prototype, sch.NoQuotedInames, sch.QuotedInames);
        calc.WriteWeakKindIdentifier = (OUT, K) => RTKindIDs.WriteWeakIdentifier(cm, OUT, K);
        calc.WriteLocalVariable = (OUT, lv) => LocalVariables.Writer(cm, OUT, "~L", lv);

        // Terms.
        calc.AdjToNounConstant = up =>
        {
            var aph = AdjectivalPredicates.ToAdjective(cm, up);
            var I = AdjectiveAmbiguity.HasEnumerativeMeaning(cm, aph);
            if (I is not null) return Rvalues.FromInstance(cm, I);
            var prn = AdjectiveAmbiguity.HasEitherOrPropertyMeaning(cm, aph, (int[]?)null);
            if (prn is not null) return Rvalues.FromProperty(cm, prn);
            return null;
        };
        calc.NounToAdjConversionHook = pt =>
        {
            var C = pt.Constant;
            if (!Node.Is(C, (uint)CoreModule.ConstantNt)) return null;
            var K = AssertionsNodeAnnotations.KindOfValue.Get(C);
            if (Properties.PropertyWithSameNameAs(cm, K) is null) return null;
            if (KindsBehaviour.IsAnEnumeration(km, K))
            {
                var I = AssertionsNodeAnnotations.ConstantInstance.Get(C);
                return AdjectivalPredicates.NewUp(cm, Instances.AsAdjective(cm, I), 1);
            }
            return null;
        };
        calc.WriteConstantInstance = (OUT, C) =>
        {
            if (!Node.Is(C, (uint)CoreModule.ConstantNt)) return false;
            var I = Rvalues.ToObjectInstance(cm, C);
            if (I is null) return false;
            Instances.Write(cm, OUT, I);
            return true;
        };

        // Propositions.
        calc.AdjectivalUpFamily = cm.Assertions.AdjectivalUpFamily;
        calc.PropertyWithSameNameAsKind = K =>
        {
            var pname = Properties.PropertyWithSameNameAs(cm, K);
            return pname is null ? null : Rvalues.FromProperty(cm, pname);
        };

        // Type-checking.
        calc.CheckConstant = (spec, issueError) =>
            issueError ? Dash.CheckValue(cm, spec, null) : Dash.CheckValueSilently(cm, spec, null);

        // Binding.
        calc.LocalVariableSpecs = new LocalVariableSpecHooks(
            IsLocalVariable: spec => Lvalues.GetStorageForm(cm, spec) == (uint)CoreModule.LocalVariableNt,
            IsNonGlobalVariable: spec =>
                Lvalues.GetStorageForm(cm, spec) == (uint)CoreModule.NonlocalVariableNt &&
                NonlocalVariables.IsGlobal(cm, AssertionsNodeAnnotations.ConstantNonlocalVariable.Get(spec)) == 0,
            PhrasalTokens: spec => Specifications.IsPhrasal(cm, spec) != 0 ? PhrasalTokens(cm, spec) : null);

        // Sentence conversions.
        calc.ThrowPastProblem = () => SPVerb.ThrowPastProblem(cm, 0);
        calc.NewSelfObjectConstant = () => Rvalues.NewSelfObjectConstant(cm)!;
        calc.PropertyAsProposition = spec =>
        {
            if (Rvalues.IsCONSTANTConstruction(cm, spec, km.ConProperty) == 0) return null;
            var prn = Rvalues.ToProperty(cm, spec);
            if (Properties.IsEitherOr(cm, prn) != 0)
                return AdjectivalPredicates.NewAtomOnX(cm, EitherOrProperties.AsAdjective(cm, prn), 0);
            if (ValueProperties.CoincidesWithKind(cm, prn) != 0)
                return KindPredicates.NewAtom(calc, ValueProperties.Kind(cm, prn), Terms.NewVariable(calc, 0));
            return null;
        };
        calc.IsPropertyNameUsedAsNoun = p =>
            Rvalues.IsCONSTANTConstruction(cm, p, km.ConProperty) != 0 &&
            Annotations.ReadInt(p!, CoreModule.PropertyNameUsedAsNounAnnot) != 0;
        calc.AdjectivalFormOfSpec = spec =>
        {
            var I = Rvalues.ToInstance(cm, spec);
            if (I is not null)
            {
                var pname = Properties.PropertyWithSameNameAs(cm, Instances.ToKind(cm, I));
                if (pname is not null)
                    return AdjectivalPredicates.NewAtomOnX(cm, Instances.AsAdjective(cm, I), 0);
            }
            if (Rvalues.IsCONSTANTConstruction(cm, spec, km.ConProperty) != 0)
            {
                var prn = Rvalues.ToProperty(cm, spec);
                if (Properties.IsEitherOr(cm, prn) != 0)
                    return AdjectivalPredicates.NewAtomOnX(cm, EitherOrProperties.AsAdjective(cm, prn), 0);
            }
            return null;
        };
        calc.SubtreeErrorSetPosition = A =>
            StandardProblems.SSubtreeErrorSetPosition(cm.Problems, Task.SyntaxTree(cm), A);
        calc.SubtreeError = plaint => StandardProblems.SSubtreeError(cm.Problems, Task.SyntaxTree(cm), plaint);

        // Simplifications.
        calc.TableColumns = new TableColumnHooks(
            TableEntry: spec =>
            {
                if (Lvalues.GetStorageForm(cm, spec) != (uint)CoreModule.TableEntryNt ||
                    Node.NoChildren(spec) != 2) return null;
                var col = spec.Down;
                var tab = spec.Down!.Next!;
                var tc = Rvalues.ToTableColumn(cm, col);
                return (TablesColumns.GetListedInPredicate(cm, tc)!, TablesColumns.GetKind(cm, tc), tab);
            },
            AddTableLookup: () => LocalVariables.AddTableLookup(cm));
        calc.PropertyConstants = new PropertyConstantHooks(
            PropertyOf: spec =>
                Rvalues.IsCONSTANTConstruction(cm, spec, km.ConProperty) != 0 ? Rvalues.ToProperty(cm, spec) : null,
            NewPropertyValue: (spec, owner, prn) =>
            {
                var poSpec = Lvalues.NewPROPERTYVALUE(cm, spec, owner)!;
                Node.SetText(poSpec, ((Property)prn).Name);
                return poSpec;
            });
        calc.GerundFromTestValue = c =>
            AConditions.IsActionTESTVALUE(cm, c) != 0 ? AConditions.GerundFromTESTVALUE(cm, c) : null;
    }

    /// <summary>The tokens of each invocation in a phrasal specification's list, as parsed.</summary>
    private static IEnumerable<ParseNode?> PhrasalTokens(CompilerModule cm, ParseNode spec)
    {
        for (var inv = spec.Down!.Down; inv is not null; inv = inv.NextAlternative)
        {
            var tc = Invocations.GetNoTokens(cm, inv);
            for (var i = 0; i < tc; i++) yield return Invocations.GetTokenAsParsed(cm, inv, i);
        }
    }
}
