# Updating to a New Upstream

Quiddity is a port of particular upstream commits, recorded in [`upstream/PROVENANCE`](../upstream/PROVENANCE) and [`NOTICE`](../NOTICE): Inform, inweb (which provides the `foundation` and `literate` modules), intest (whose test-case format the corpora follow), and Inform 6. Every reference output in the repository was recorded from a build of those commits. So moving to newer commits means moving everything together: the snapshot, the oracle, the test corpora, the recorded outputs, and the port itself, until Quiddity matches the reference byte for byte again.

This document is the procedure. The work happens on one branch, `chore/upstream-<build>` (for example `chore/upstream-6Y14`), and lands as one pull request, on which continuous integration runs the whole compiler suite.

## 1. Choose the Commits

- **Inform.** A release tag if there is one, or otherwise a commit the maintainers have marked as stable. Its build number is in `inform7/build.txt`, and its version in `inform7/Contents.w`.
- **inweb and intest.** Upstream doesn't pin these; it assumes whatever was current at the time. Take the last commit of each before the Inform commit's date, and confirm that it builds the Inform commit. Don't simply take the newest. inweb changes underneath Inform, and the two can fall out of step: Quiddity's Inform commit (`5c7ba42b`, June 24, 2026) builds with inweb `43c9a871` (June 9, 2026), but the newest inweb checked (`705085d7`, September 28, 2026) doesn't build it at all. That inweb removed `Markdown::render_extended` and `Markdown::render_bodied_extended`, which inbuild's `Documentation Renderer.w` and `In-App Manuals.w` still call, and the build stops with nine compile errors. (Checked December 14, 2026.)
- **Inform 6.** Quiddity's Inform 6 is the copy bundled in the Inform repository (`inform6/Inform6`), not the head of the Inform 6 repository. Take the Inform 6 commit whose `*.c` and `*.h` files are identical to that bundled copy, and check it with `diff`, so the history of every file is known. Changes made in the Inform 6 repository reach Quiddity only when Inform bundles them.

## 2. See What Changed

Fetch each checkout, then:

```sh
dotnet run tools/upstream-changes.cs -- --inform ../inform --inweb ../inweb --inform6 ../Inform6 --to <ref> --out changes.md
```

`--to` defaults to `origin/HEAD`. For each repository the report lists the files changed since the commit in `PROVENANCE`, in groups:

| Group | Meaning | What to do |
|---|---|---|
| Ported source | A literate section (or Inform 6 `.c`/`.h` file), with the Quiddity files whose headers name it | Port the change (step 6) |
| Unmatched source | A section no Quiddity file names: new, prose only, ported under another name, or deliberately unported (such as inweb's weaving formats) | Decide which; search the port for its functions |
| Module contents | A module's `Contents.w`: imports and version | Check the module graph (step 4) |
| Built-in resources | `inform7/Internal` and the pipelines | Arrives with the snapshot; kits and generated code may change |
| App resources | `resources/`: manuals, Outcome Pages, Advice | Arrives with the snapshot; re-record the documentation tests |
| Test corpora | Upstream's test cases | Copy into `tests/GoldenMaster` (step 5) |
| Other | Documentation, build scripts, tools Quiddity doesn't port | Read; usually nothing to do |

The report is a guide to the work, not a proof that it's complete. Parity, checked in steps 5 and 7, is the proof. The matching relies on the first comment of each ported file naming its upstream module and section (see [porting-conventions.md](architecture/porting-conventions.md)), so keep those headers exact. Also note that inweb's own `Materials/Inweb` files aren't used: Inform ships its own copies, in `inform7/Internal/Inweb`, which arrive with the snapshot.

## 3. Build the New Reference

In WSL, check out inweb, intest and Inform at the chosen commits side by side, in a new directory (keep the old reference until the update is merged), on the Linux filesystem, and build them as the project's reference build is built:

```sh
bash inweb/scripts/first.sh linux
bash intest/scripts/first.sh
cd inform && bash scripts/first.sh
```

Then run upstream's own suite with the new intest as a smoke test, and note any case upstream itself fails. A case like that needs a `--reference` output (see [tests/GoldenMaster/README.md](../tests/GoldenMaster/README.md)).

## 4. Refresh the Snapshot and the Oracle

```sh
upstream/extract.sh <new-reference-tree> <inform6-checkout>     # rewrites upstream/src, Internal, resources, PROVENANCE
upstream/build.sh ~/quiddity-ref/snapbuild-new
upstream/check.sh ~/quiddity-ref/snapbuild-new <new-reference-tree> all
oracle/regenerate.sh
oracle/build.sh ~/quiddity-ref/oraclebuild-new
upstream/check.sh ~/quiddity-ref/oraclebuild-new <new-reference-tree> all
```

Both checks have to pass before you go on. If `oracle/split.cs` fails, upstream has probably changed one of the macros it mirrors (`DECLARE_CLASS` and the others listed in [oracle/README.md](../oracle/README.md)). If any module's imports changed, regenerate the module graph with `oracle/modgraph.cs` and check that [module-graph.md](architecture/module-graph.md) still holds; a new module needs a project, or a place in an existing one.

## 5. Refresh the Test Corpora and Recorded Outputs

Copy each corpus in `tests/GoldenMaster` again from the new commits, as its [README](../tests/GoldenMaster/README.md) lists them, byte for byte. Then record the reference outputs again. Each recording script names its inputs and how to run it in its first comment:

| Outputs | Script |
|---|---|
| The compiler's corpora: problems, compiles, documentation examples, index, internals (`tests/Quiddity.Compiler.Tests/Data`) | `tools/compiler/capture.sh <reference-inform> <out-dir>` |
| Inform 6 on each compiled story (`Data/stories`) | `tools/inform6/capture-auto.sh`, on the `auto/G` and `auto/Z` folders written by the compiler capture |
| Inform 6's own cases | `tools/inform6/capture-reference.sh` |
| The whole chain, from source text to Blorb | `tools/chain/capture-chain.sh` |
| The reference interpreters playing the compiler's test stories (`Data/play/basic`, `Data/play/cases`) | `tools/ephemeris/capture-play.sh`, on the `auto` folder written by the compiler capture |
| The reference interpreters playing the documentation examples (`Data/play/examples`) | `tools/ephemeris/capture-example-play.sh` |
| inblorb | `tests/Quiddity.Inblorb.Tests/Data/capture.sh` |
| inbuild: documentation, extensions, app resources | `tests/Quiddity.Supervisor.Tests/Data/documentation/record-*.sh` |
| inbuild: genres, kits, command line, source text | `tests/Quiddity.Supervisor.Tests/Data/{genres,kits,sourcetext}/record.sh`, `Data/record-cli.sh` |
| The syntax corpus | `tests/Quiddity.Syntax.Tests/Data/corpus.sh` |
| The synoptic pipeline stage | `tests/Quiddity.Pipeline.Tests/Data/synoptic/regenerate.sh` |
| Oracle probes (`tests/*/Data/*.c`, about 40) | Each probe's comment says how to build and run it against `oracle/<tool>` |

Run on the current reference, `tools/compiler/capture.sh` reproduces the committed recordings exactly. So after an update, its differences from the committed files are exactly the changes upstream made. Review them (`git diff --stat`, then a sample of the diffs) before committing: each one should be explained by an upstream change, such as a new version number in every transcript or a changed problem message. The probes only need running again for modules that changed, which their tests will show.

Lists of passing cases (`Data/*-passing.txt`) name the cases expected to pass. A new upstream case is added there once it passes.

## 6. Port the Changes

For each entry under **Ported source**, read the upstream diff alongside the literate prose and apply it to the files listed:

```sh
git -C ../inform diff <from> <to> -- "services/words-module/Chapter 2/Vocabulary.w"
```

Port faithfully, as in the first port (see the [porting conventions](architecture/porting-conventions.md)), and update each file's header if the section was renamed. Then check the values the port keeps as data, which no diff of a `.w` file shows:

- **Versions.** `10.2.0`, the build number (`6Y13`) and the name (`Krypton`) appear in `src/Quiddity.Cli/InformTool.cs` (`Identity`), `Compiler/Core/Chapter1/CoreModule.cs`, `Compiler/If/Chapter2/BibliographicData.cs`, `Compiler/Main/Chapter1/Main.cs` and `Compiler/Runtime/Chapter3/CompletionModule.cs`; Inform 6's release number is `RELEASE_NUMBER` in `src/Quiddity.Inform6/Header.cs`, and its version is in its files' headers. Search for the old values to find every one.
- **Source positions.** Upstream writes `__FILE__` and `__LINE__` of its `.w` sources into its output (sigils of problem messages, `#OrigSource` lines). The port records those lines as literals, such as `P("PM_...", "Chapter 4/Assertions.w", 123)`, and an edit anywhere earlier in the section moves them. The re-recorded corpora show any that are wrong; the tangled C's `#line` directives in `oracle/<tool>` give the new values.
- **Internal errors.** Each internal error names the web file and line upstream's `internal_error` reports, such as `InternalErrorException.Raise("heading tree failed to verify", "inbuild/supervisor-module/Chapter 6/Headings.w", 589)`. After the oracle is regenerated, `python3 tools/internal-error-locations.py` moves any that have shifted, and `InternalErrorLocationTests` shows any it couldn't place.
- **Generated tables.** The scripts in [tools/README.md](../tools/README.md) regenerate C# from upstream tables (Unicode, HTML entities, SPDX licenses). Run them again when the report lists their input.
- **Kits and resources** come from `upstream/Internal` and need no porting, but a kit change can change the code generated for every story.

Record each deliberate difference that the update adds or removes in [CHANGES-FROM-UPSTREAM.md](../CHANGES-FROM-UPSTREAM.md).

## 7. Verify

Run every test project, one at a time, in Release, then `tools/test-compiler-sample.sh` for a quick look at the compiler. Push, and let continuous integration run the whole compiler suite. Every case has to pass: parity is the acceptance test for an update, just as it was for the first port.

## 8. Record the Update

- `NOTICE`: the new reference commits and version.
- [upstream/README.md](../upstream/README.md), if building the reference changed.
- The Inform version named in [README.md](../README.md), [STATUS.md](../STATUS.md) and the package's description (`src/Quiddity.Embedding/PACKAGE.md`), if it changed.

When the pull request is merged, the new reference build replaces the old one in WSL.

## The Inform 6 Libraries

The Inform 6 libraries Quiddity includes (`upstream/inform6-libraries`) aren't part of Inform's repository, and they're updated on their own. Every Monday the workflow `.github/workflows/inform6-libraries.yml` runs `tools/inform6-libraries/update.py`, which looks for a newer release of each library (a version tag of the Inform 6 Library on GitLab, the latest GitHub release of PunyInform). If it finds one, it brings in that release's files unchanged, records the tag and commit in `libraries.json`, runs `Inform6LibraryTests`, and opens a pull request saying how the tests went. Pull requests opened by a workflow don't start CI, so close and reopen one to run it. The script can also be run by hand, and `--force` brings in each library's newest release again.
