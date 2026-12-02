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
- **Probes against the oracle.** For behavior that upstream's tests do not cover, a small C program is compiled against `oracle/<tool>/` (with `SUPPRESS_MAIN` defined and the oracle's compile flags) and calls the upstream functions directly. Its output then becomes the expected values for the C# unit tests.
