# Module Dependency Graph

This document fixes the order in which Quiddity ports the upstream modules and how they map to C# projects. It is derived from the modular C oracle, not from upstream's `Import:` lists, which give a load order rather than a dependency order.

The full generated reports, one per tool, are in [`module-graph/`](module-graph/):
[inform7](module-graph/inform7.md), [inter](module-graph/inter.md), [inbuild](module-graph/inbuild.md), [inblorb](module-graph/inblorb.md).

## How the Graph Is Derived

`oracle/modgraph.cs` reads one tool's split (`oracle/<tool>/`) and gives every symbol an owning module:

- functions and global variables by the module file that defines them;
- macros, types, and structures by the `#line` path in force in the header;
- each class (`T_CLASS`, `DECLARE_CLASS(T)`) by the module that defines struct `T`, since inweb emits all class declarations under foundation's memory manager;
- the small typedefs inweb gathers after the structures with no `#line` by the first module to use them.

It then scans each module's code for identifiers owned by another module, skipping struct members, locals and parameters that shadow globals, and type names used as variable names. Each reference is classified:

| Edge | Meaning | Constrains order? |
|---|---|---|
| **Hard** | An unconditional call, variable access, constant, or use of a type's contents. | Yes. |
| **Grammar** | A reference to a Preform nonterminal (`structural_sentence_NTM` is `<structural-sentence>`) defined by another module's grammar. | No: the port can resolve nonterminals by name at run time. |
| **Opaque** | `struct T *` used as a handle, without access to `T`'s contents. | No, but the C# port needs a type to hold it (see below). |
| **Hook** | A reference inside a conditional on another module's symbol (`#ifdef CORE_MODULE`, `#ifdef PROBLEM_WORDS_CALLBACK`), or to a macro that a higher module defines to configure a lower one (`*_CALLBACK`, `*_TYPE`, a macro that only names a function or variable, `PROGRAM_NAME`). | No: this is upstream's inversion of control. |

Layers are computed from hard edges only. A module's layer is one more than the highest layer it depends on; modules that depend on each other form a group.

To regenerate after the oracle changes:

```sh
for t in inform7 inter inbuild inblorb; do
  dotnet run oracle/modgraph.cs -- oracle/$t $t docs/architecture/module-graph/$t.md
done
```

The analysis is lexical, not a C parser, so small counts deserve a look at the symbols before they are trusted. The reports list them.

## Layers (inform7)

| Layer | Modules |
|---|---|
| 0 | foundation |
| 1 | arch, literate, words |
| 2 | html, inflections, syntax |
| 3 | lexicon + linguistics, problems, supervisor |
| 4 | kinds |
| 5 | building + bytecode |
| 6 | final + index + pipeline |
| 7 | assertions + calculus + core + if + imperative + knowledge + main + multimedia + runtime + values |

The smaller tools agree with this ordering. `inter` uses foundation, arch, literate, words, html, and the Inter modules; `inbuild` uses foundation, arch, literate, words, html, syntax, and supervisor; `inblorb` uses only foundation.

### Corrections to the Generated Layers

- **calculus belongs at layer 5, alongside the Inter modules and below the compiler group.** Its only hard upward edge is three production-number constants (`EQUALITY_RELATION_NAME`, `POSSESSION_RELATION_NAME`, `EMPTY_RELATION_NAME`) used with the `<relation-names>` nonterminal from assertions. That is a grammar reference that the tool cannot recognize as one. Everything else calculus needs from the compiler modules is a hook, which is why upstream can build `calculus-test` without them.
- **building's edge to kinds is a stand-in.** building uses only `K_value` and `kind` from kinds, and the `inter` tool supplies its own `K_value` instead of importing kinds. The Inter modules do not need the linguistic services.

## Groups of Mutually Dependent Modules

C# projects cannot reference each other in a cycle, and faithful-first porting rules out redesigning these dependencies before parity. Each group therefore becomes **one project**, with one namespace per upstream module inside it, so the mapping stays traceable.

| Group | Project | Why the modules are tied |
|---|---|---|
| lexicon + linguistics | `Quiddity.Linguistics` | lexicon calls four article and cardinal functions in linguistics; linguistics registers and retrieves nouns and adjectives through the lexicon. |
| building + bytecode | `Quiddity.Bytecode` | building constructs bytecode; bytecode calls back into building for the large-scale tree layout (`LargeScale__*`), primitives, and origins. |
| final + index + pipeline | `Quiddity.Pipeline` | pipeline creates the code-generation and index stages; final and index call pipeline to define stages and read pipeline symbols. |
| assertions, core, if, imperative, knowledge, main, multimedia, runtime, values | `Quiddity.Compiler` | These are the compiler proper: hundreds of hard references run in every direction among them. |

Every other module is its own project: `Quiddity.Foundation`, `Quiddity.Arch`, `Quiddity.Literate`, `Quiddity.Words`, `Quiddity.Html`, `Quiddity.Inflections`, `Quiddity.Syntax`, `Quiddity.Problems`, `Quiddity.Supervisor`, `Quiddity.Kinds`, `Quiddity.Calculus`. A group can be split later, after parity, where a dependency can be inverted cleanly.

### What the Soft Edges Mean for the Port

- **Hooks** become explicit extension points that the higher module installs on the `CompilationContext`: interfaces or delegates on the lower module's state, set at startup the way upstream's `*_CALLBACK` macros are defined. Where upstream compiles code only when a module is present (`#ifdef CORE_MODULE`), the lower module checks whether the hook is installed.
- **Grammar edges** go through a nonterminal registry keyed by name, so syntax can parse against `<structural-sentence>` without referencing supervisor.
- **Opaque edges** are handles carried through a lower module for a higher one (for example `kind_constructor` holds a `struct inference_subject *` for knowledge). The lower module declares the slot with a minimal type (an empty marker interface it owns, or `object` where nothing more is needed) and the higher module supplies the value.

## Porting Order

The layers allow several orders. This one reaches an end-to-end comparison against the reference as early as possible, by porting the Inter toolchain before the linguistic services:

| Step | Modules | Verified by |
|---|---|---|
| 1 | foundation | inweb's `foundation-test` cases (strings, regular expressions, JSON, semantic versions, dictionaries, lists, trees, and the Markdown cases), plus unit tests of the observable behavior listed under Parity Hazards. |
| 2 | words | `services/words-test` cases (lexer, vocabulary, Preform). |
| 3 | arch, literate, html | `services/arch-test`; literate by reading the kits' and Basic Inform's literate sources; html through later end-to-end output. |
| 4 | bytecode + building, then pipeline + final + index | The `inter` tool's test corpus (`inter/Tests`: Valid, Invalid, Kits, PipelineErrors, ...) and generating Inform 6 from textual Inter. |
| 5 | syntax, supervisor | The `inbuild` test corpus, then the first full milestone: building all 24 kits byte-identical to the reference. |
| 6 | inflections, problems, lexicon + linguistics, kinds, calculus | `services/inflections-test`, `problems-test`, `linguistics-test`, `kinds-test`, `calculus-test`. |
| 7 | the compiler group | Dump points against the oracle, then the 568 end-to-end cases (Inform 6 output, story files, and problem messages). |
| 8 | inform6, inblorb | Story files and Blorb files against the reference. |

Within the compiler group, port in upstream's `Import:` order (core, assertions, values, knowledge, imperative, runtime, if, multimedia) and verify with dump points at each module, since nothing in the group can run end to end until all of it exists.
