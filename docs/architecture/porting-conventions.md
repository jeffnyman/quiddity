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
