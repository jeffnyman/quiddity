# Porting Conventions

How upstream's C (InC) constructs map to C# in Quiddity. These were settled while porting `foundation`, and every later module follows them. The faithful-first rule applies throughout: the first port of a module keeps upstream's structure and behavior, and idiomatic refactoring comes after parity.

## Solution Layout

- `src/Quiddity.<Module>/` holds one project per upstream module or group (see [module-graph.md](module-graph.md)). Namespaces follow projects: `Quiddity.Foundation`, `Quiddity.Words`, and so on.
- `tests/Quiddity.<Module>.Tests/` holds the tests for each project.
- `tests/GoldenMaster/` holds upstream's test cases and blessed outputs, copied byte for byte (see its README).
- `Directory.Build.props` sets the shared options: .NET 10, nullable reference types, warnings as errors, invariant globalization, and NativeAOT compatibility for everything under `src/`.

Every source file ported from upstream begins with a header naming the upstream section it comes from and preserving Graham Nelson's copyright under the Artistic License 2.0.

## Names

An upstream section's functions become a static class named after the section's prefix, with PascalCase methods: `Str::trim_white_space` is `Str.TrimWhiteSpace`, and `Regexp::match` is `Regexp.Match`. Upstream structures become classes or structs with PascalCase names (`text_stream` is `TextStream`, `semantic_version_number` is `SemanticVersionNumber`). Where an upstream name would clash with .NET, a short distinct name is used and documented on the type: for example, `dictionary` is `Dict`.

## Module State

Upstream keeps each module's state in C globals. In Quiddity, each module has one state class that owns what were its globals, and a `CompilationContext` owns one of each. For foundation that class is `FoundationModule`, which holds:

- `Writers`: the table of format escapes;
- `Memory`: the object registry;
- `StdOut`, `StdErr` and `DebugLog`: upstream's `STDOUT`, `STDERR` and `DL`.

Functions that need module state take the state object, or are instance methods on a class holding it. Functions that need none stay static. There are no mutable static fields, with one documented exception: the intern pool behind `Str.Literal`. Its entries are immutable and identical in every compilation, so sharing them cannot affect output.

## Text

- **Characters** are `uint` code points (upstream's `inchar32_t`).
- **Strings** are `TextStream`: a mutable buffer of code points, or a file being written. Lengths, positions and hashes are all in code points.
- **The null stream.** Upstream's `NULL` stream, which discards output and reads as empty, is C# `null`. The functions in `Streams` and `Str` accept it wherever upstream's do.
- **Wide-string literals** (`U"..."` in upstream) are .NET strings, converted to code points where they are used. **Text literals** (`I"..."`) are `Str.Literal("...")`, which returns the same read-only stream for the same text, so literals can be compared by reference as upstream does.
- **Wide-string pointers** (`inchar32_t *`) whose identity or in-place changes matter, such as the word texts the lexer keeps in its workspace, are `WideText`: a buffer and an offset, with pointer arithmetic and pointer equality. `%w` writes them. Elsewhere, wide strings are `ReadOnlySpan<uint>` or .NET strings.
- **Narrow C strings** (`char *`) are `ReadOnlySpan<byte>` where their bytes matter, and .NET strings where they are ASCII.
- **Character classes** follow the C library in the "C" locale, as the reference build does: `Characters.IsAlpha` and `Characters.ToLower` know only ASCII.

## Formatted Output

`WRITE`, `PRINT`, `WRITE_TO` and `LOG` become calls to `Writers.Printf`. The `FoundationModule` conveniences `WriteTo`, `Print` and `Log` all forward to it:

```csharp
f.WriteTo(OUT, "Slot %02d: %S\n", i, key);   // WRITE_TO(OUT, "Slot %02d: %S\n", i, key);
```

Arguments are passed as objects. `%d`, `%i`, `%x` and `%c` take any integer type, or a `bool`, which prints as 1 or 0 like upstream's `TRUE` and `FALSE`. `%S` takes a `TextStream`, `%w` a .NET string, `%s` a .NET string or byte array, and `%g` a `double`. Registered escapes receive their argument as an object.

Upstream's format strings are narrow C strings, so a non-ASCII character in a format is written as the bytes of its UTF-8 encoding, each read as a Latin-1 character. Quiddity reproduces this exactly, and `%s` does the same. Use `%w` or `%S` for text that should come out as written.

Numbers are formatted by `CLibrary`, which emulates glibc's `printf` (flags, width, precision, length modifiers, and `%g`) and `atoi`. Its results are tested against values recorded from glibc.

## Collections and Objects

| Upstream | C# |
|---|---|
| `linked_list` of `T` | `List<T>` |
| `lifo_stack` of `T` | `Stack<T>` |
| `dictionary` | `Dict` (ported, because its iteration order is observable) |
| `general_pointer` | `object`, with type tests in place of `RETRIEVE_POINTER_*` checks |
| `classdef` structures iterated with `LOOP_OVER`, or whose allocation IDs are observable | classes derived from `Allocated`, created through `Memory.Create<T>()` and iterated with `Memory.LoopOver<T>()` |
| other `classdef` structures | plain classes, left to the garbage collector |
| function pointers | delegates (`Func<...>`, `Action<...>`), with generic state parameters in place of `void *` |
| fixed-size arrays inside value structures | `[InlineArray]` structs, which copy by value as C arrays inside structures do |

`Allocated` is used only where creation order or allocation IDs can reach output. Foundation's own structures (streams, dictionaries, lists, filenames) never do: nothing in inform7, inter or inbuild loops over them or reads their IDs.

## Hooks for Higher Modules

Where upstream compiles code only when a higher module is present (`#ifdef LITERATE_MODULE`, `#ifdef SUPERVISOR_MODULE`, and so on), the lower module's C# port behaves as if that module were absent and offers a nullable delegate property in its place, for example `MdRenderer.RenderCodeBlock` or `MdInlineParser.NotifyImageUse`. When the higher module is ported, it installs the hook on the lower module's state at startup. The upstream test cases for a lower module reflect builds without the higher modules, so they test exactly the hook-less behavior.

## Preform Grammar

Upstream writes natural-language grammar in its literate source as `<name> ::=` definitions. inweb splits each definition in two: the productions go into a generated `Syntax.preform` file, which the tool reads at run time, and the code goes into C functions (a compositor for the actions after `==>`, or a matcher for an internal nonterminal written in code) plus a line in `Inweb_InC_register_nonterminals`, which registers every nonterminal in the program before anything else runs. The port keeps that split:

- **The grammar is data.** A tool's `Syntax.preform` is taken unchanged from the upstream snapshot and loaded at run time, as upstream does. Test drivers with grammar of their own use their own upstream file, copied into `tests/GoldenMaster/`.
- **The code is C#.** Each nonterminal becomes a `Nonterminal` held on its module's state, with a compositor delegate (the actions of every production, switching on the production number as upstream's compositor does) or, for an internal nonterminal, a matcher delegate and its length limits.
- **Registration order is upstream's.** Nonterminals are created, and their names entered into the vocabulary, in a fixed order that can be observed (incidence bits, vocabulary order, debugging output). Each module has a method that registers its nonterminals in the order its sections define them, and a tool calls these in its upstream import order, which is the order of `Inweb_InC_register_nonterminals` in the tool's tangled C. Nonterminals named only in `Syntax.preform` are created later, as upstream creates them, when the file is read.

In code:

- **Registering.** Upstream registers every nonterminal inside `WordsModule::start`, so the `WordsModule` constructor takes the registrars of the higher modules (`Action<Nonterminals>`, one per module, in import order) and calls them after registering its own. A module's registrar belongs to an object created before the `WordsModule` (it holds the module's `Nonterminal` properties and compositor methods, and is handed to the module's state when that is created). A registrar calls `RegisterNonterminal(name, compositor)` for upstream's `REGISTER_NONTERMINAL` and `InternalNonterminal(name, matcher, min, max, voracious)` for `INTERNAL_NONTERMINAL`.
- **Compositors** have the signature `int (ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)`: `r[0]` is the production number, `r[n]`/`rp[n]` the results of the production's nonterminals, `fw` the word ranges. A compositor without actions for a production uses upstream's default, `x = r[0]` (`BasicNonterminals.PassProductionNumber` when there are no actions at all). Internal matchers have the signature `int (Wording w, ref int x, ref object? xp)`.
- **Parsing.** Upstream's `<nt>(W)` is `Preform.ParseNtAgainstWordRange(nt, W)`, nonzero for a match; `<<r>>` and `<<rp>>` are `Nonterminals.MostRecentResult` and `MostRecentResultP`; `GET_RW(<nt>, n)` is `nt.GetRW(n)`.

## Syntax Trees

The syntax module (`Quiddity.Syntax`) defines the trees which every later module of the compiler builds on and annotates.

- **Starting the module.** `SyntaxNonterminals` registers the module's own nonterminals: pass its `Register` to the `WordsModule` constructor in import order, after words and before the modules above syntax. Then create `new SyntaxModule(words, syntaxNonterminals, setup)`. The `SyntaxSetup` gives the tool's enumeration counts (upstream's `NO_DEFINED_NT_VALUES`, `NO_DEFINED_NCAT_VALUES` and `NO_DEFINED_ANNOT_VALUES`), because the module's tables are sized by them:
  - a tool with only syntax (`syntax-test`): 17, 4 and 7, the defaults;
  - `inbuild`: 23, 4 and 9;
  - `inform7`: 70, 9 and 131.
  The `SyntaxSetup` also gives the callbacks that upstream's `SyntaxModule::start` makes to create node types and grant permissions: `NodeMetadataSetup`, `ParentagePermissions`, `AnnotationPermissions` and their `More`, `EvenMore` and `StillMore` variants. Each is an `Action<SyntaxModule>`, called during construction in upstream's order. Every other callback is a nullable hook on `SyntaxModule`, installed by the higher module once it exists (`SyntaxProblem`, `NewHeading`, `NewHeadingTree`, `IsSentenceNode`, `AmbiguityJoin`, and so on), along with the constants that upstream defines only when a higher module is present: `ListNodeType`, `ListEntryNodeType`, `ImperativeNt`, `ColonBlockCommandAnnot` and `HeadingNonterminal`.
- **Nonterminals the client defines.** `<dividing-sentence>`, `<structural-sentence>`, `<language-modifying-sentence>` and `<comma-divisible-sentence>` belong to the module above syntax (supervisor, or a test driver). They are found by name when the `SyntaxModule` is created, so they must be registered by then. A `<structural-sentence>` compositor sets the node type through `syntax.Sfsm.Nt`, as upstream's sets `sfsm->nt`.
- **Node types** are `uint`s, upstream's `node_type_t`. The syntax module's own types are constants on `NodeType` (`NodeType.SentenceNt`, `NodeType.HeadingNt`). A higher module numbers its own enumerated types as upstream does in the tool, `NodeType.EnumeratedNtBase` plus the tool's index, and creates them with `NodeType.New` in its metadata callback. Categories (`*Ncat`) and flags (`*Nflag`) are `int` constants. Functions that need the module's tables take it first: `NodeType.Category(m, t)`, `NodeType.ParentageAllowed(m, p, c)`.
- **Nodes.** `ParseNode` is upstream's `parse_node`. It is registered with the object registry, because diagnostics print allocation IDs, and it knows its module (`pn.Module`). Its links are the fields `Down`, `Next` and `NextAlternative`, and its type is `NodeTypeId`. Upstream's `Node::` functions are on the static class `Node`: `Node.New(m, t)`, `Node.GetText(pn)`, `Node.SetType(pn, t)`. A tree is a `ParseNodeTree`, built with the static `SyntaxTree` functions (`SyntaxTree.New(m)`, `GraftSentence`, `Traverse`). Upstream's `current_sentence` is `SyntaxModule.CurrentSentence`.
- **Annotations.** An annotation type is an `int` ID, numbered as upstream numbers `*_ANNOT` in the tool: the syntax module's seven, 1 to 7, are constants on `Annotations`, and each higher module's continue in the tool's order. A module declares its types with `Annotations.DeclareType(m, id, writer)` and grants them with `Annotations.Allow` in its permissions callback. Integer annotations use `Annotations.ReadInt` and `WriteInt`. For an object annotation, upstream's `MAKE_ANNOTATION_FUNCTIONS(name, type)` becomes an `ObjectAnnotation<T>` held by the module, so `Node::set_name(pn, x)` and `Node::get_name(pn)` are `Name.Set(pn, x)` and `Name.Get(pn)`. As with upstream's `RETRIEVE_POINTER_type`, retrieving an object of the wrong type is an internal error.
- **Logging.** The module registers `%P` and `$P` (a node), `$m` (a tree from a node), `$T` (a subtree) and `$N` (a node type, given as an `int` or a `uint`). Indentation goes to the debugging log, as upstream's `LOG_INDENT` does, whatever stream the tree is written to.

## Supervisor

The supervisor module (`Quiddity.Supervisor`) manages copies of works (extensions, kits, languages, pipelines, projects, templates), the nests that hold them, their build graphs, and incremental building. The `inbuild` tool is `Quiddity.InbuildTool`, whose executable is `quiddity-inbuild`.

- **Starting the module.** A tool starts the modules in upstream's import order: create the `SyntaxNonterminals`, `HtmlNonterminals` and `SupervisorNonterminals`, pass their `Register` methods to the `WordsModule` in that order, then create the `SyntaxModule`, the `HtmlModule`, the `ArchModule`, and finally `new SupervisorModule(f, words, syntax, html, arch, supervisorNonterminals, literate, pipelineVariables, firstDebugAspect, firstAnnotation)`. Numbers that differ between tools are parameters: the debugging-log aspects start at 6 in `inbuild` and 26 in `inform7`, and the two annotations at 8 and 23. The syntax module's setup must name the supervisor's callbacks: `NodeMetadataSetup = SourceText.NodeMetadata` and `StillMoreAnnotationPermissions = m => SupervisorModule.GrantAnnotationPermissions(m, firstAnnotation)`. `InbuildTool.SyntaxSetup` is `inbuild`'s complete setup. Only `inform7` passes `pipelineVariables`, made by `ParsingPipelines.BasicDictionary("output.ulx")`; without it, `-variable` is checked but ignored, as in `inbuild`.
- **Module state.** `SupervisorModule` is a `partial` class: each section keeps its globals in its own part, beside its functions (for example, `IncrementalBuild.cs` holds the trace flag and the generation count). Later chapters add their globals the same way. Inbuild Control's functions are the static class `Supervisor`, upstream's `Supervisor::`. Outside the namespace `Quiddity.Supervisor`, the name `Supervisor` means the namespace, so write `Supervisor.Supervisor.X`.
- **Phases and `SVEXPLAIN`.** `RUN_ONLY_IN_PHASE(P)` and its relatives are `Supervisor.RunOnlyInPhase(s, P)` and the like, which raise internal errors. `SVEXPLAIN(level, ...)` is `s.Explain(level, format, args)`. Unlike upstream's macro, it evaluates its arguments at every verbosity, so a call whose arguments can fail must be guarded by `s.SupervisorVerbosity >= level` (as `Supervisor.SetCurrentVM` is).
- **Objects.** `InbuildGenre`, `InbuildCopy` and `BuildVertex` derive from `Allocated`, because upstream loops over genres and copies and prints the allocation IDs of copies and vertices. Genres, copies, skills and registries know their module through `.Supervisor`. Works, editions, requirements, nests, search results, licences, copy errors, methodologies, scripts and steps are plain classes. A `general_pointer` is an `object`, as in `InbuildCopy.Metadata`.
- **Genres.** Each manager's `Start(SupervisorModule s)` creates its genre with `Genres.New(s, name, metadataTypeName, storedInNests)` and stores it in the module (`s.KitGenre` and the others), in upstream's order. Upstream's `METHOD_ADD(G, GENRE_X_MTID, f)` is `G.X = f`, a delegate property whose first parameter is the genre. The properties are `WriteWork`, `ClaimAsCopy`, `SearchNestFor`, `ReadSourceTextFor`, `ConstructGraph`, `BuildingSoon`, `CopyToNest`, `Document` and `Modernise`, of the delegate types `Genre*`. `inbuild_copy **C` and `build_vertex **V` are `ref` parameters, and `directory_status` is a `bool?`. A call is `G?.X?.Invoke(G, ...)`, since upstream's method calls do nothing for a null genre or a missing method.
- **Skills and shell commands.** A skill is made with `BuildSteps.NewSkill(s, name)`. Its `Command` and `Internal` properties stand for upstream's `BUILD_SKILL_COMMAND_MTID` and `BUILD_SKILL_INTERNAL_MTID`. Shell commands quote filenames with `Shell.QuoteFile(command, F, s.Quote)`, where `s.Quote` is the foundation's `Shell.CommandQuoteCharacter`, so tests can quote as the reference platform does. Commands run through `f.Shell.Run`, whose `Executor` can be replaced: a test can run `quiddity-inter` in-process, for instance.
- **Hooks for higher modules.** The pipeline and core modules install `SupervisorModule.BuildKitInternally` and `CodeGenerateInternally`, which upstream compiles only with `PIPELINE_MODULE`. The core module installs `CarryOutTask` (`Task::carry_out`) and sets `CoreModulePresent`, under which build steps neither echo shell commands nor report failures. `InterSkill.FilenameOfPipeline` is what the pipeline module's `FilenameOfPipeline` hook needs.
- **Nonterminals.** `SupervisorNonterminals.Register` registers all of the module's nonterminals, in the order of upstream's `Inweb_InC_register_nonterminals`. The class is `partial`: the section defining each nonterminal supplies its compositor, named `XC`, or its internal matcher, named `XM`.
- **Source text** (Chapter 6). The supervisor installs its callbacks in the words and syntax modules when it is created (`SourceText.cs`): the lexer's problem callback, the tangling of literate webs into source files, and the syntax module's hooks (`SyntaxProblem`, `NewHeadingTree`, `NewHeading`, `BeginOrEndHere`, `DialogueWarning`, `LanguageElement`, `DetectControlStructure`, `HeadingNonterminal`, and the rule-mode node types). Its node types are numbered from a tool's first (`firstNodeType`: 17 in `inbuild`, 30 in `inform7`); a tool whose numbering differs from `inbuild`'s creates them with `SourceText.NodeMetadataFrom(m, first)`. A syntax tree's `Headings` is a `HeadingTree`; `Heading` is registry-allocated, since upstream loops over headings and writes their allocation IDs. Code under `#ifdef CORE_MODULE` runs only if `CoreModulePresent`, with hooks for what core supplies (`SilenceIsGolden`, `NewHeadingCompilationData`, `IssueProblemsArising`, `FatalProblemOnFile`, `SetUseOptionImmediately`). Upstream's Preform variables `<<t1>>` and `<<t2>>`, used only here, are `SupervisorNonterminals.T1` and `T2`.
- **Genres and their services (Chapters 4 and 5).** Each manager is a static class (`KitManager`, `ExtensionBundleManager`, ...) whose `Start` sets the genre's methods, and whose `ClaimFolderAsCopy`/`ClaimFileAsCopy`, `PathWithinNest` and `FromCopy` keep upstream's names. The services are the static classes `Extensions`, `Kits`, `Languages`, `Projects`, `Pipelines` and `Templates`; `InformExtension`, `InformLanguage` and `InformProject` are `Allocated`, since upstream loops over them, and the other metadata classes (`InformKit`, `KitDependency`, `ElementActivation`, ...) are plain. The managers' copy caches, `repair_mode`, and the other globals of these chapters are on the module (`s.RepairMode`, `s.ForcibleBasicMode`, ...). Where upstream's function has no copy, edition or project to reach the module from, it takes the module first: so `Projects.NestList(s, proj)` gives the shared nests when there is no project, as upstream's `Projects::nest_list(NULL)` does. The words module's `LanguageFromName` hook (upstream's `PREFORM_LANGUAGE_FROM_NAME_WORDS_CALLBACK`) is installed when the module starts. Code which upstream compiles only with another module present is a hook on the module: `BinaryInterIsObsolete` (bytecode), `ReadNeptuneCommand`, `NeptuneFileUnopenable` and `DefaultLanguage` (core); `Projects.ListOfAttachmentInstructions` takes the pipeline module's `LoadBinaryKitsStage.NewRequirement` as a parameter.
- **Documentation and the installer (Chapter 7).** The supervisor installs foundation's Markdown hooks when it is created (`NotifyImageUse`, for the images a documentation set uses, and `HomeUrlAtVolumeItem`), as upstream's foundation calls this chapter whenever the supervisor module is present. A `CompiledDocumentation` knows its module (`cd.Supervisor`); the globals of these sections (the documentation page being written, the breadcrumbs of the extension website, the installer's report, the documentation being watched for images) are on the module. `IndexLemma` and `ExampleIndexData` are registry-allocated, since their allocation IDs reach the sort order and anchors of indexes. Code which upstream compiles only with the core or index module present runs only if `CoreModulePresent` or `IndexModulePresent`; the core module supplies `DocumentExtensionInDetail`. When a run ends with an error, the files this chapter has open are closed, as upstream's `exit` flushes them.

## Inflections

- **Starting the module.** `InflectionsNonterminals.Register` goes to the `WordsModule` in import order, then the tool creates `new InflectionsModule(words, nonterminals)`. Natural languages are opaque `object?` values, with `null` for the default language. Functions are static and take the module first. `lcon_ti` is `int`, and upstream's by-value `declension` is an immutable `Declension` class. `VerbConjugation` and `PluralDictionaryEntry` are registry-allocated; `VerbConjugation.VcConjugates` and `CompilationData` are slots for the linguistics and runtime modules.

## Problems

- **Sigils and messages.** `_p_(X)` is a `Sigil` record holding the sigil's name and the `.w` file and line where upstream writes it. Problem messages are written with the segment functions of `Problems` and `StandardProblems`, as upstream's are.
- **Hooks.** What the core and index modules supply is hooks on `ProblemsModule`: `DescribeSourceFile`, `DocumentationReference`, `EndingMessage`, `FirstProblems`, `FormatConsole`, `GlossExtensionSourceFile`, `InformationalAddenda`, `StartProblemFile`, `EndProblemFile`, `WordingForHeadingNode` and `HtmlEmitter` (foundation's `Html.Put` in `inform7`). The core module must also route foundation's internal errors to `StandardProblems.InternalErrorFn`.

## Lexicon and Linguistics

- **Starting the modules.** `LinguisticsNonterminals.Register` goes to the `WordsModule` in import order; then the tool creates `new LexiconModule(syntax, linguisticsNonterminals, meaningAnnotation, firstDebugAspect)` and `new LinguisticsModule(lexicon, inflections, linguisticsNonterminals, firstAnnotation, firstDebugAspect)`. `meaning_ANNOT` is 8 in the services' test tools and 9 in `inform7`, and the linguistics annotations follow it. The lexicon's debugging aspects start at 8 in `linguistics-test` and 6 in `kinds-test`, and linguistics's at 10. The syntax module's setup must name `EvenMoreNodeMetadataSetup = Diagrams.Setup`, `EvenMoreParentagePermissions = Diagrams.ParentagePermission` and `EvenMoreAnnotationPermissions = s => Diagrams.Permissions(s, firstAnnotation)`; the diagram node types are 17 to 29, and `L3_NCAT` is 4.
- **Hooks.** Static functions take the module first. Upstream's `*_LINGUISTICS_CALLBACK` and `*_LEXICON_CALLBACK` macros are nullable hooks on the modules, `CORE_MODULE` and `IF_MODULE` are `CoreModulePresent` and `IfModulePresent`, and the `VERB_MEANING_*` constants are properties set by calculus (whose binary predicates implement `IVerbMeaningRelation`). The kinds module sets `LexiconModule.NewVocabularyAttachmentHook` (for `KIND_FAST_MC`) and applies it to the vocabulary entries that already exist. Compilation and resolution data are `object?` fields.
- **Loggers.** `$M`, `$t`, `$p`, `$w`, `$y` and `$z` are registered as loggers, since upstream's `REGISTER_WRITER` makes a logger rather than a `%` writer.

## Inter

The bytecode and building modules form one project, `Quiddity.Bytecode`, with namespaces `Quiddity.Bytecode` and `Quiddity.Building`. Their representation of Inter follows upstream's exactly, because the numbers it allocates reach binary Inter files and debugging output:

- **Module state.** `BytecodeModule` holds upstream's globals: the single warehouse shared by all trees, the annotation forms, the constructs, and the transmigration count. Every `InterTree`, `InterWarehouse`, `InterSymbolsTable`, `InterPackage` and `InterConstruct` refers to it (`.Module`), so a function given a tree, node, symbol, package or bookmark reaches it from there; a function which upstream gives none of these takes the module as its first parameter (`SymbolAnnotation.FromPair(m, ...)`, `InterErrors.Issue(m, E)`). The debugging-log aspects are numbered per tool (`new BytecodeModule(f, firstDebugAspect)`).
- **Static functions on the data classes.** Upstream's `InterTree::`, `InterPackage::`, `InterSymbol::`, `InterSymbolsTable::`, `InterWarehouse::`, `InterBookmark::` and `InterNodeList::` functions are static methods of the classes of the same names (`InterSymbolsTable__symbol_from_name(T, n)` is `InterSymbolsTable.SymbolFromName(T, n)`); `Inode::` functions are on the static class `Inode`, since the node class is `InterTreeNode`. Where a field's upstream name is taken by a function, the field is renamed: `InterSymbol.IdentifierText`, `DefinitionNode`, `WiringInfo` and `TransmigrationInfo`, and `InterTree.RootPackageOf(I)` for `InterTree::root_package`.
- **Constants** (`*_IST`, `*_IFLD`, `*_IVAL`, `*_ITCONC`, `*_IANN`, `*_ISYMT`, `*_ISYMF`, `*_PACKAGE_FLAG`, `*_IRSRC`, `*_NODEPLACEMENT`, `*_ICUP`) are PascalCased in the class of the section defining them: `InterInstruction.PackageIst`, `Inode.DataIfld`, `InterValuePairs.SymbolicIval`, `InterTypes.Int32Itconc`, `SymbolAnnotation.TranslationIann`, `InterSymbol.SpeculativeIsymf`, `NodePlacement.AfterNodeplacement`. The `*_IST` values and `inter_ti` words are `uint`; filters for traversals are `int`, so `-PACKAGE_IST` is `-(int)InterInstruction.PackageIst`.
- **Bytecode.** Instructions are frames of `uint` words in the warehouse's rooms, laid out, numbered and grown exactly as upstream does. A node's frame is `node.W` (a `WarehouseFloorSpace`, a value copied as upstream copies it), and `P->W.instruction[i]` is `P.W.Instruction[i]`. Resource IDs, symbol IDs and package IDs are upstream's.
- **Creation order.** Trees, warehouses and their rooms, packages, symbols tables, annotation forms and constructs are created through the foundation registry, since upstream loops over them or logs their allocation IDs; nodes, symbols and error messages are plain objects.
- **Values copied by value.** `InterPair`, `InterType`, `InterAnnotation`, `WiringData`, `TransmigrationData` and `TextProvenance` are structs, as upstream's are. `InterBookmark` and `InterErrorLocation` are classes, because upstream also holds pointers to them which are moved through: where upstream copies one by value, the port copies it explicitly (`InterBookmark.Snapshot`, `InterErrorLocation.Clone`). Every function which upstream declares as returning an `inter_bookmark` returns a new object.
- **Iteration macros** become enumerations: `LOOP_THROUGH_INTER_CHILDREN` is `InterTree.Children(P)` (each next child is found after the body runs, as upstream), `PROTECTED_LOOP_THROUGH_INTER_CHILDREN` is `InterTree.ChildrenProtected(P)`, `LOOP_OVER_SYMBOLS_TABLE` is `InterSymbolsTable.Symbols(T)`, `LOOP_THROUGH_SUBPACKAGES` is `InterTree.Subpackages(pack, ptype)`, `LOOP_OVER_RESOURCE_IDS` is `InterWarehouse.ResourceIds(I)` and `LOOP_THROUGH_INTER_NODE_LIST` is `InterNodeList.Nodes(list)`.
- **Constructs.** Each construct is a static class (`PackageInstruction`, `ConstantInstruction`, ...) with a `DefineConstruct(BytecodeModule m)`, called in upstream's order by `InterInstruction.CreateLanguage`. It creates its `InterConstruct` with `InterInstruction.CreateConstruct(m, ID, name)` and the same calls upstream makes (`SpecifySyntax`, `DataExtentAlways`, `Permit`, `DefinesSymbolInFields`, `AllowInDepthRange`, ...). Upstream's `METHOD_ADD(IC, CONSTRUCT_X_MTID, f)` is `IC.X = f`, a delegate property (`Verify`, `VerifyChildren`, `Xref`, `Write`, `Read`, `Transpose`): no construct upstream adds two methods of one kind. The methods' `inter_error_message **E` is a `ref InterErrorMessage? E`.
- **Errors in Inter.** `InterErrors.Plain` and `Quoted` make messages; `InterErrors.Issue(m, E)` reports one. Where upstream then calls `exit(1)` (reading binary Inter), the port throws `FatalErrorException(1)`.

## Pipelines and Code Generation

The pipeline, final and index modules form one project, `Quiddity.Pipeline`, with namespaces `Quiddity.Pipeline`, `Quiddity.Final` and `Quiddity.Index`.

- **Module state.** `PipelineModule` (created with the `BuildingModule`, the `ArchModule` and, for reading kits, the `LiterateModule`) holds the architecture set at the command line, the stages, and the running step. `FinalModule` and `IndexModule` are created after it and attach themselves to it (`pipeline.Final`, `pipeline.Index`), so a step reaches them as `step.Pipeline.Module.Final`, and a generation reaches its module as `gen.Module`. Debugging-log aspects and class IDs which differ between tools are constructor parameters, with the `inter` tool's values as defaults.
- **Stages.** A stage is created with `ParsingPipelines.NewStage(m, name, run, arg, takesTree)`, where `run` is a `Func<PipelineStep, bool>` returning false to stop the pipeline, and `arg` one of the `ParsingPipelines.*StageArg` constants. Each stage section has a static class with `CreatePipelineStage(PipelineModule m)`, called in upstream's order by `ParsingPipelines.ParseStage`. A step's temporary data is `step.Ephemera` (its tree, the file or stream to read or write, the target VM, the package argument, and the cache of popular symbols read with `RunningPipelines.GetSymbol(step, RunningPipelines.*Rpsym)`); the pipeline's is `step.Pipeline.Ephemera`.
- **Kits and linking.** The supervisor module asks for kits to be linked with `LoadBinaryKitsStage.NewRequirement(location, attachmentPoint)`, passing the list to `RunningPipelines.Run`. Errors in kit source go through the building module's `I6Errors` (`building.Schemas.Errors`), as upstream's do. The resources in the standard kits which the tools refer to are hierarchy locations made by `KitHierarchy.Establish`, with upstream's `*_HL` numbers as constants on `KitHierarchy`.
- **Errors in pipelines.** `PipelineErrors.Syntax`, `SyntaxWith`, `Error` and `ErrorWith` take the module first. Without the core module they report against the pipeline file, or are fatal, as in the `inter` tool.
- **Code generators.** A `CodeGenerator` is made with `Generators.New(final, name)` in a `CreateGenerator(FinalModule m)` called by `Generators.MakeAll`. Upstream's `METHOD_ADD(gtr, X_MTID, f)` is `gtr.X = f`: each method is a nullable delegate property whose first parameter is the generator, as upstream's methods are; a missing method does nothing, and one returning a value then returns 0 or false. Vanilla calls them through the static wrappers in `Generators` (`Generators.ArrayEntry(gen, ...)`). A `segmentation_pos *saved`, which may be null, is a `StrongBox<SegmentationPos>?`: a generator writes `saved.Value = CodeGen.Select(gen, ...)` where upstream writes `*saved = ...`.
- **Generations and segments.** A `CodeGeneration` holds what upstream's `code_generation` does, with the generator's own data in `GeneratorPrivateData`. Segment IDs are `int`s as upstream numbers them (`no_I7CGS` is `CodeGen.NoI7cgs`, 0; there are `CodeGen.NoDefinedI7cgsValues`, 38): a generator defines constants for the IDs it uses, with upstream's values, and passes them to `CodeGen.CreateSegments(gen, data, codes)`. Writing goes to `CodeGen.Current(gen)`.
- **Sorting.** Upstream's `qsort` is `QSort.Sort` (in foundation), which makes the same comparisons in the same order as the reference platform's C library, so ties and inconsistent comparisons come out as they do there.
- **The synoptic module.** `MakeSynopticModuleStage.TakeInventory` makes a `TreeInventory` of a tree's packages by type (which the index also reads), and its comparisons (`ModuleOrder`, `CategoryOrder`) sort `InterNodeArray`s through `InterNodeList.ArraySort`, which uses `QSort`. Upstream's globals for the synoptic function or array being compiled, and the cached inventory, are a `SynopticState` on the pipeline module (`m.SynopticState`), passed to the `Synoptic` utilities.

## Errors

- `internal_error` throws `InternalErrorException`. It can be raised anywhere, including code that has no module state at hand.
- Fatal errors (`Errors::fatal` and friends) print their message through `FoundationModule.Errors` as upstream does, then throw `FatalErrorException` carrying the exit code. Nothing calls `exit` mid-run.
- A tool's entry point catches both and calls `FoundationModule.ExitCodeFor`, which reports an internal error as upstream does and returns the code to exit with.
- Upstream's behavior for undefined cases (out-of-range indexes, use after close) is not reproduced beyond what the port's own checks catch.

## Tools and Platforms

- **Tool identity.** `PROGRAM_NAME` and the `-version` text, which inweb writes into each tool, are a `ToolIdentity` passed to `FoundationModule`. The program name is what appears in messages: a Quiddity tool standing in for `inform7` uses the name `inform7` wherever that name reaches output, whatever its binary is called.
- **Host facts** that cannot change during a run (folder-separator rules, the environment, file operations) are in the static `Platform` class.
- **The platform name**, which selects platform-specific resources, is `FoundationModule.PlatformName`. It defaults to the host and parity tests set it to `linux`.
- **Paths are written with `/` on every platform.** See CHANGES-FROM-UPSTREAM.md.

## Verifying Against Upstream

Each module is verified at three levels:

- **Upstream's own test cases** (copied into `tests/GoldenMaster/`), run by a C# port of the upstream test driver, with output compared byte for byte against the blessed results.
- **C library emulation** compared against values recorded from glibc on the reference platform.
- **Probes against the oracle.** For behavior that upstream's tests do not cover, a small C program is compiled against `oracle/<tool>/` (with `SUPPRESS_MAIN` defined and the oracle's compile flags) and calls the upstream functions directly. Its output then becomes the expected values for the C# unit tests. Probes are compiled with clang, as the reference build is, because the order in which a compiler evaluates function arguments can reach the output (clang evaluates them left to right, as C# does; gcc usually right to left).
