# Tools

Scripts used to generate parts of the C# source mechanically from upstream tables. Rerun them only when moving to a new upstream commit.

| Script | Reads | Writes |
|---|---|---|
| `gen-characters-unicode.py` | inweb `foundation-module/Chapter 4/Characters.w` | `src/Quiddity.Foundation/CharactersUnicode.cs` |
| `gen-html-entities.py` | inweb `foundation-module/Chapter 5/HTML Entities.w` | `src/Quiddity.Foundation/HtmlEntities.cs` |
| `gen-spdx-licences.py` | inweb `foundation-module/Chapter 7/SPDX Licences.w` | `src/Quiddity.Foundation/SpdxLicences.cs` |
| `gen-cheapglk-unicode.py` | `upstream/src/cheapglk/cgunigen.c` | `src/Quiddity.Ephemeris/CheapGlk/CgUnigen.cs` |

Each takes the input and output paths as arguments. Run `dotnet format Quiddity.slnx` afterwards; the result is then identical to the committed file. For example:

```sh
python3 tools/gen-characters-unicode.py "../inweb/foundation-module/Chapter 4/Characters.w" src/Quiddity.Foundation/CharactersUnicode.cs
```

`literate-scope.py` is an analysis, not a generator: it lists the functions of the literate module that the Inform tools can reach, as `docs/architecture/literate-scope.md` (`python3 tools/literate-scope.py > docs/architecture/literate-scope.md`).

`ephemeris/capture-play.sh` records what the reference interpreters print when they play the stories of the compiler's test corpus, for `tests/Quiddity.Compiler.Tests/PlayCases.cs` (see the script for its arguments). `ephemeris/capture-example-play.sh` does the same for the examples of Inform's documentation, extracting and compiling each itself, for `ExamplePlayCases.cs`. `ephemeris/capture-terminal.sh` records the experiments behind `docs/ephemeris/terminal-output.md`, in `tests/Quiddity.Ephemeris.Tests/Data/terminal`. `ephemeris/bench` times Ephemeris replaying a thread of commands, as a Skein's Play All replays each thread, for one story built for Glulx and for the Z-machine, with the memory allocated each turn: `dotnet run -c Release --project tools/ephemeris/bench -- [TURNS [RUNS [glulx|zmachine]]]`, or published with `-p:PublishAot=true` to time it as `quiddity-lsp` runs; `BENCH_ALLOCATIONS=1` also samples the types allocated.

`intest/corpus.py` makes the corpus on which `src/Quiddity.Intest` is checked against intest: every playthrough and problem capture of the compiler's tests against its blessed ideal, mutations of those ideals, and Skein files (`tests/Quiddity.Intest.Tests/Data/cases.tsv`). `intest/capture.sh`, run in WSL beside the reference build, compiles `intest/probe.c` with intest's own tangled C and records what intest prints for each comparison in `Data/references`.

The analysis tool for the module graph is `oracle/modgraph.cs`; see `docs/architecture/module-graph.md`.

`upstream-changes.cs` lists what has changed upstream since the snapshot, and which of Quiddity's files port each changed section, as the first step of an update (see [docs/upstream-updates.md](../docs/upstream-updates.md)): `dotnet run tools/upstream-changes.cs -- --inform ../inform --inweb ../inweb --inform6 ../Inform6 --out changes.md`.

`internal-error-locations.py` keeps the upstream locations of internal errors in step with the oracle: each `InternalErrorException.Raise` and `Errors.InternalError` call names the web file and line that upstream's `internal_error` reports there, and after `oracle/` is regenerated the script moves any that no longer name an `internal_error` with that message to the nearest one in the same file that does (`python3 tools/internal-error-locations.py`, from the repository root). `InternalErrorLocationTests` in `tests/Quiddity.Problems.Tests` checks them all.

`compiler/capture.sh` records the reference build's outputs for the compiler's test corpora (problems, compiles, documentation examples, index, internals) in the layout of `tests/Quiddity.Compiler.Tests/Data`; run on the current reference build, it reproduces the committed recordings exactly.

`pack-index-probe.cs` packs the records of the index probe into the archives its tests read (`tests/Quiddity.Pipeline.Tests/Data/index/*.br`), as described in `index-probe.c` there: `dotnet run tools/pack-index-probe.cs -- STAGE OUTFILE`.

`compiler-skeleton.cs` generated the skeleton of `src/Quiddity.Compiler` from the modular C oracle (`oracle/inform7`): a class for every upstream structure, a field for every global, a constant for every numeric definition, and a stub for every function, which the port then fills in section by section (`dotnet run tools/compiler-skeleton.cs -- generate`). It never overwrites an existing file unless given `--force`, so it is safe to rerun only to add files. `dotnet run tools/compiler-skeleton.cs -- status` recounts the stubs left in each section and updates `src/Quiddity.Compiler/PORTING.md`. The C types it could not map are listed in `compiler-skeleton-unmapped.txt` (none at present).
