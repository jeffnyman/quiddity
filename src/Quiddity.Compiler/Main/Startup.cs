// Ported from Inform 7, inform7: Chapter 1/Main.w (starting up the modules)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Main;

/// <summary>
/// Starting up every module of <c>inform7</c>, in upstream's order, with the numbering
/// of debugging-log aspects, annotations and node types which <c>inform7</c> gives them,
/// and installing in the lower modules each callback which upstream's <c>inform7</c>
/// build defines (its <c>*_CALLBACK</c> macros and the code it compiles under
/// <c>#ifdef CORE_MODULE</c> and similar).
/// </summary>
public static class Startup
{
    // inform7's numbering, from its tangled header.
    public const int NoDefinedNtValues = 70;
    public const int NoDefinedNcatValues = 9;
    public const int NoDefinedAnnotValues = 131;
    public const int FirstSupervisorNodeType = 30;

    /// <summary>The supervisor's IMPERATIVE_NT in inform7, which the core module's permissions need before the supervisor starts.</summary>
    public const uint ImperativeNt = NodeType.EnumeratedNtBase + FirstSupervisorNodeType + 1;
    public const int ProblemFallsUnderAnnot = 8;
    public const int MeaningAnnot = 9;
    public const int VerbalCertaintyAnnot = 10;
    public const int VerbAnnot = 13;
    public const int PrepositionAnnot = 17;
    public const int SubjectTermAnnot = 22;
    public const int EmbodyingHeadingAnnot = 23;
    public const int SupervisorFirstDebugAspect = 26;
    public const int BytecodeFirstDebugAspect = 20;
    public const int PipelineFirstDebugAspect = 59;
    public const int PropertyAllocationDA = 63;
    public const int BuildingFirstDebugAspect = 66;
    public const int IndexFirstDebugAspect = 76;
    public const int VanillaFunctionClass = 413;

    /// <summary>Upstream's "Start up the modules", as far as the foundation, which is already started.</summary>
    public static void StartModules(CompilerModule cm)
    {
        var f = cm.Foundation;
        cm.Literate = new LiterateModule(f);

        // The words module registers every module's nonterminals, in upstream's order.
        var syntaxNts = new SyntaxNonterminals();
        var htmlNts = new HtmlNonterminals();
        var inflectionsNts = new InflectionsNonterminals();
        var linguisticsNts = new LinguisticsNonterminals();
        var kindsNts = new KindsNonterminals();
        var calculusNts = new CalculusNonterminals();
        var supervisorNts = new SupervisorNonterminals();
        cm.Words = new WordsModule(f,
            syntaxNts.Register, htmlNts.Register, inflectionsNts.Register, linguisticsNts.Register,
            kindsNts.Register, calculusNts.Register, supervisorNts.Register,
            cm.Core.Nonterminals.Register, cm.Assertions.Nonterminals.Register, cm.Values.Nonterminals.Register,
            cm.Knowledge.Nonterminals.Register, cm.Imperative.Nonterminals.Register,
            cm.Runtime.Nonterminals.Register, cm.If.Nonterminals.Register, cm.Multimedia.Nonterminals.Register);
        cm.Core.Nonterminals.Module = cm;
        cm.Assertions.Nonterminals.Module = cm;
        cm.Values.Nonterminals.Module = cm;
        cm.Knowledge.Nonterminals.Module = cm;
        cm.Imperative.Nonterminals.Module = cm;
        cm.Runtime.Nonterminals.Module = cm;
        cm.If.Nonterminals.Module = cm;
        cm.Multimedia.Nonterminals.Module = cm;

        cm.Inflections = new InflectionsModule(cm.Words, inflectionsNts);
        cm.Syntax = new SyntaxModule(cm.Words, syntaxNts, SyntaxSetup(cm));
        cm.Lexicon = new LexiconModule(cm.Syntax, linguisticsNts, MeaningAnnot);
        cm.Linguistics = new LinguisticsModule(cm.Lexicon, cm.Inflections, linguisticsNts, VerbalCertaintyAnnot);
        cm.Kinds = new KindsModule(cm.Linguistics, kindsNts);
        cm.Calculus = new CalculusModule(cm.Kinds, calculusNts, SubjectTermAnnot, ifModulePresent: true);
        cm.Problems = new ProblemsModule(cm.Words, cm.Syntax, ProblemFallsUnderAnnot) { ProblemIssued = cm.ProblemIssued };
        // The arch module holds the compiler features, which the core module starts with.
        cm.Arch = new ArchModule(f);
        // Upstream's dialogue feature is activated by Dialogue::start when the if module is present.
        cm.Arch.Features.DialogueStart = () => Dialogue.Start(cm);

        CoreModule.Start(cm);
        AssertionsModule.Start(cm);
        KnowledgeModule.Start(cm);
        ImperativeModule.Start(cm);
        RuntimeModule.Start(cm);
        ValuesModule.Start(cm);
        IFModule.Start(cm);
        MultimediaModule.Start(cm);

        cm.Html = new HtmlModule(f, cm.Words, htmlNts);
        cm.Bytecode = new BytecodeModule(f, BytecodeFirstDebugAspect);
        cm.Building = new BuildingModule(cm.Bytecode, cm.Words, BuildingFirstDebugAspect,
            RuntimeModule.NoDefinedHlValues, RuntimeModule.NoDefinedHapValues);
        cm.Pipeline = new PipelineModule(cm.Building, cm.Arch, cm.Literate, PipelineFirstDebugAspect);
        cm.Final = new FinalModule(cm.Pipeline, PropertyAllocationDA, VanillaFunctionClass);
        cm.Index = new IndexModule(cm.Pipeline, IndexFirstDebugAspect);
        cm.Supervisor = new SupervisorModule(f, cm.Words, cm.Syntax, cm.Html, cm.Arch, supervisorNts, cm.Literate,
            ParsingPipelines.BasicDictionary(Str.Literal("output.ulx")),
            SupervisorFirstDebugAspect, EmbodyingHeadingAnnot, FirstSupervisorNodeType);

        InstallHooks(cm);
    }

    /// <summary>
    /// The syntax module's setup in <c>inform7</c>: its numbers of node types, categories
    /// and annotations, and the callbacks its start makes. The callbacks run while the
    /// syntax module is being made, so each first records it in the compilation.
    /// </summary>
    public static SyntaxSetup SyntaxSetup(CompilerModule cm) => new()
    {
        NoDefinedNtValues = NoDefinedNtValues,
        NoDefinedNcatValues = NoDefinedNcatValues,
        NoDefinedAnnotValues = NoDefinedAnnotValues,
        NodeMetadataSetup = m => SourceText.NodeMetadataFrom(m, FirstSupervisorNodeType),
        MoreNodeMetadataSetup = m =>
        {
            cm.Syntax = m;
            CoreSyntax.CreateNodeTypes(cm);
        },
        EvenMoreNodeMetadataSetup = Diagrams.Setup,
        ParentagePermissions = m =>
        {
            cm.Syntax = m;
            CoreSyntax.GrantParentagePermissions(cm);
        },
        EvenMoreParentagePermissions = Diagrams.ParentagePermission,
        AnnotationPermissions = m =>
        {
            cm.Syntax = m;
            CoreSyntax.GrantAnnotationPermissions(cm);
        },
        EvenMoreAnnotationPermissions = m => Diagrams.Permissions(m, VerbalCertaintyAnnot),
        StillMoreAnnotationPermissions = m => SupervisorModule.GrantAnnotationPermissions(m, EmbodyingHeadingAnnot),
    };

    /// <summary>Installs the callbacks which upstream's <c>inform7</c> defines for the lower modules.</summary>
    public static void InstallHooks(CompilerModule cm)
    {
        var f = cm.Foundation;

        // foundation
        f.Errors.InternalHandler = (message, file, line) =>
            StandardProblems.InternalErrorFn(cm.Problems, Task.SyntaxTree(cm), message, file, line);

        // words
        cm.Words.PreformUtilities.PreformErrorCallback = (wa, nt, pr, message) =>
            CorePreform.PreformError(cm, wa, nt, pr, message);
        cm.Words.Nti.MorePreformOptimiser = () => CorePreform.SetCoreInternalRequirements(cm);

        // inflections
        cm.Inflections.PreformErrorCallback = (nt, nl, err) =>
            CorePreform.InflectionsProblem(cm, nt, nl as InformLanguage, err);
        cm.Inflections.VcCompilationCallback = vc => RTVerbs.InitialiseVc(cm, vc);

        // syntax
        var sx = cm.Syntax;
        sx.IsSentenceNode = t => CoreSyntax.SecondLevel(cm, t) != 0;
        sx.ParentageExceptions = (tp, cp, tc, cc) => CoreSyntax.ParentageExceptions(cm, tp, cp, tc, cc) != 0;
        sx.ImmutableNode = t => CoreSyntax.Immutable(cm, t) != 0;
        sx.AnnotationCopy = (to, from) => CoreSyntax.CopyAnnotations(cm, to, from);
        sx.UnknownPreformResult = W => Specifications.NewUNKNOWN(cm, W);
        sx.AmbiguityJoin = (existing, reading) => Dash.AmbiguityJoin(cm, existing, reading) != 0;
        sx.LogUnenumeratedNodeTypes = (OUT, mc) => MeaningCodes.LogMeaningCode(cm, OUT, mc);
        sx.NewNonstructuralSentence = p => MajorNodes.ExtraSentence(cm, p);
        sx.ColonBlockCommandAnnot = CoreModule.ColonBlockCommandAnnot;

        // problems
        var pm = cm.Problems;
        pm.HtmlEmitter = (OUT, c) => f.Html.Put(OUT, c);
        pm.DocumentationReference = (OUT, sigil) => cm.Html.DocReferences.ShowXrefInProblem(OUT, sigil);
        pm.DescribeSourceFile = (OUT, sf, path) => SourceText.DescribeSourceFile(cm.Supervisor, OUT, sf, path);
        pm.GlossExtensionSourceFile = (OUT, sf) => SourceText.GlossExtension(cm.Supervisor, OUT, sf);
        pm.WordingForHeadingNode = pn => Headings.WordingForHeadingNode(cm.Supervisor, pn);
        pm.EndingMessage = () => TextSubstitutions.AppendTextSubstitutionProviso(cm);
        pm.FirstProblems = OUT => UsingProblems.HtmlOutcomeFailed(cm, OUT);
        pm.FormatConsole = (ref bool sigMode, ref int breakWidth, ref Filename? fallback) =>
        {
            var sm = sigMode ? 1 : 0;
            UsingProblems.ConsoleFormat(cm, ref sm, ref breakWidth, ref fallback);
            sigMode = sm != 0;
        };
        pm.InformationalAddenda = (disaster, count) => UsingProblems.FinalReport(cm, disaster ? 1 : 0, count);
        pm.StartProblemFile = F => UsingProblems.OpenProblemsReport(cm, F);
        pm.EndProblemFile = OUT => UsingProblems.EndProblemsReport(cm, OUT);

        // lexicon
        var lex = cm.Lexicon;
        lex.CoreModulePresent = true;
        lex.ProblemCallback = (errNo, W, r, k) => MeaningCodes.LinguisticsProblemHandler(cm, errNo, W, r, k);
        lex.AllowBlankTest = mc => MeaningCodes.AllowBlank(cm, mc) != 0;
        lex.CaseSensitivityTest = mc => MeaningCodes.CaseSensitivity(cm, mc) != 0;
        lex.IgnoreDefiniteArticleTest = mc => MeaningCodes.IgnoreDefiniteArticle(cm, mc) != 0;

        // linguistics
        var ling = cm.Linguistics;
        ling.CoreModulePresent = true;
        ling.IfModulePresent = true;
        ling.VetoNumber = X => Task.VetoNumber(cm, X) != 0;
        ling.AdjectiveMeaningCallback = adj => AdjectiveAmbiguity.NewSet(cm, adj);
        ling.AdjectiveCompilationCallback = (adj, W) => RTAdjectives.InitialiseCompilationData(cm, adj, W);
        ling.AdjectiveNameVetting = W => AdjectivalDefinitionFamily.VetName(cm, W) != 0;
        ling.NounCompilationCallback = n => NounIdentifiers.InitialiseNounCompilation(cm, n);
        ling.NounDisambiguationCallback = (p, commonOnly) =>
            NameResolution.ChooseHighestScoringNoun(cm, p, commonOnly ? 1 : 0);
        ling.VerbCompilationCallback = V => RTVerbs.InitialiseVerb(cm, V);
        ling.VerbFormCompilationCallback = VF => RTVerbs.InitialiseVerbForm(cm, VF);
        ling.AdaptivePersonCallback = L => Naming.AdaptivePerson(cm, L as InformLanguage);
        ling.AdaptiveNumberCallback = L => Naming.AdaptiveNumber(cm, L as InformLanguage);
        ling.TracingCallback = A => MajorNodes.TraceParsing(cm, A) != 0;
        ling.AllowOfCallback = (XW, YW) => Classifying.AllowOf(cm, XW, YW) != 0;
        // Upstream's VERB_MEANING_UNIVERSAL_CALCULUS_RELATION.
        ling.VerbMeaningUniversal = () => cm.Assertions.RUniversal;

        // kinds
        var km = cm.Kinds;
        km.CoreModulePresent = true;
        km.IfModulePresent = true;
        km.PipelineModulePresent = true;
        km.ProblemKindsCallback = (errNo, pn, E, K1, K2) => KindsProblems.KindsProblemHandler(cm, errNo, pn, E, K1, K2);
        km.HierarchyGetSuperKindsCallback = K => KindSubjects.Super(cm, K);
        km.HierarchyAllowsSometimesMatchKindsCallback = K => KindSubjects.AllowSometimes(cm, K) != 0;
        km.HierarchyMoveKindsCallback = (sub, super) => KindSubjects.MoveWithin(cm, sub, super);
        km.HierarchyVetoMoveKindsCallback = (sub, super) => KindSubjects.SetSubkindNotify(cm, sub, super) != 0;
        km.NewBaseKindsCallback = (K, super, d, W) => KindSubjects.NewBaseKindNotify(cm, K, super, d, W);
        km.NotifyNaturalLanguageKindsCallback = K => AssertionsCreator.StockNlKind(cm, K);
        km.RegisterNounKindsCallback = (K, super, W, con) => RTKindDeclarations.Register(cm, K, super, W, con);
        km.DetermineScaleFactorKindsCallback = K => LiteralPatterns.ScaleFactor(cm, K);
        km.LanguageOfSyntax = () => Task.LanguageOfSyntax(cm);

        // calculus
        var calc = cm.Calculus;
        calc.CoreModulePresent = true;
        calc.ProblemCallback = (errNo, spec, W, K1, K2, bp, tck) =>
            CalculusProblems.IssueProblem(cm, errNo, spec, W, K1, K2, bp, tck);
        calc.BinaryPredicateCreated = (bp, wa) => RelationRequests.RegisterName(cm, bp, wa);
        calc.DetectNothing = spec => Rvalues.IsNothingObjectConstant(cm, spec) != 0;
        calc.ProduceNothingValue = () => Specifications.Nothing(cm)!;
        calc.NewRelationSubject = bp => RelationSubjects.New(cm, bp);
        calc.RelationNames = cm.Assertions.Nonterminals.RelationNames;
        calc.EqualityRelationName = 0;
        calc.PossessionRelationName = 17;
        calc.EmptyRelationName = 3;

        // building
        cm.Building.KValueProvider = () => km.KValue;
        cm.Building.ExoticPackage = x => Hierarchy.ExoticPackage(cm, x);
        // Upstream's Produce::kind_to_symbol, as compiled with the core module.
        cm.Building.KindToSymbol = k =>
        {
            var K = (Kind?)k;
            if (K is null || K == km.KValue || K.Construct == km.ConIntermediate) return null;
            return InterNames.ToSymbol(RTKindDeclarations.Iname(cm, K)!);
        };

        // supervisor
        var s = cm.Supervisor;
        s.CoreModulePresent = true;
        s.CarryOutTask = S => Task.CarryOut(cm, S) != 0;
        s.SilenceIsGolden = () => MainMain.SilenceIsGolden(cm) != 0;
        s.IssueProblemsArising = C => SourceProblems.IssueProblemsArising(cm, C);
        s.FatalProblemOnFile = (message, F) => Quiddity.Problems.Problems.FatalOnFile(cm.Problems, message, F);
        s.NewHeadingCompilationData = h => CompletionModule.NewCompilationData(cm, h);
        s.ReadNeptuneCommand = (text, tfp) => NeptuneFiles.ReadCommand(km, text, tfp);
        s.DefaultLanguage = () => (InformLanguage?)DefaultLanguage.Get(cm.Inflections, null);
        s.BuildKitInternally = (S, BM, searchList) => BuildKitInternally(cm, S, searchList);

        CompilerHooks.Install(cm);
    }

    /// <summary>
    /// Upstream's <c>InterSkill::build_kit_internally</c>, as compiled with the pipeline and
    /// core modules: builds a kit by running the <c>build-kit</c> pipeline in this process.
    /// </summary>
    public static bool BuildKitInternally(CompilerModule cm, BuildStep S, List<InbuildNest>? searchList)
    {
        var f = cm.Foundation;
        var A = S.ForArch;
        if (A is null) InternalErrorException.Raise("no architecture given", "inbuild/supervisor-module/Chapter 3/Inter Skill.w", 60);

        var kitPath = S.AssociatedCopy!.LocationIfPath;
        var pipelineVars = ParsingPipelines.BasicDictionary(null);
        var pipelineAsFile = InterSkill.FilenameOfPipeline(cm.Supervisor, Str.Literal("build-kit"), searchList ?? []);
        if (pipelineAsFile is null)
        {
            f.Errors.Nowhere("build-kit pipeline could not be found");
            return false;
        }

        var assim = Architectures.CanonicalBinary(f, kitPath, A);
        var assimT = Architectures.CanonicalTextual(f, kitPath, A);
        var fullname = Str.New();
        f.WriteTo(fullname, "%f", assim);
        Str.Copy(Dictionaries.CreateText(pipelineVars, Str.Literal("*out")), fullname);
        Str.Clear(fullname);
        f.WriteTo(fullname, "%f", assimT);
        Str.Copy(Dictionaries.CreateText(pipelineVars, Str.Literal("*outt")), fullname);
        Str.Copy(Dictionaries.CreateText(pipelineVars, Str.Literal("*kit")), Pathnames.DirectoryName(kitPath));

        var SS = ParsingPipelines.FromFile(cm.Pipeline, pipelineAsFile, pipelineVars, searchList);
        if (SS is not null)
        {
            var savedA = cm.Pipeline.GetArchitecture();
            cm.Pipeline.SetArchitectureTo(A);
            if (cm.Supervisor.EchoKitBuilding)
                f.WriteTo(f.StdOut, "(Building %S for architecture %S)\n",
                    S.AssociatedCopy.Edition.Work.Title, Architectures.ToCodename(A));
            SourceProblems.KitNotification(cm, S.AssociatedCopy.Edition.Work.Title, Architectures.ToCodename(A));
            var requirementsList = new List<AttachmentInstruction>();
            cm.Building.Schemas.Errors.ResetCount();
            RunningPipelines.Run(null, SS, null, S.AssociatedCopy.LocationIfPath, requirementsList, S.ForVM, false);
            cm.Pipeline.SetArchitectureTo(savedA);
            SourceProblems.KitNotification(cm, null, null);
            return !cm.Building.Schemas.Errors.ErrorsOccurred();
        }
        f.Errors.Nowhere("build-kit pipeline could not be parsed");
        return false;
    }
}
