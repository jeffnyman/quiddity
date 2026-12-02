# Reference Corpus

Test cases and blessed outputs from the upstream projects, copied byte for byte. They are data, run by Quiddity's own test projects. Nothing here depends on upstream's `intest` tool.

| Directory | Source | Run by |
|---|---|---|
| `foundation-test/Test Cases/` | inweb `foundation-test/Tests/Test Cases` at the inweb reference commit (see [NOTICE](../../NOTICE)) | `Quiddity.Foundation.Tests` (`FoundationTestCases`) |
| `foundation-test/Markdown Cases/` | inweb `foundation-test/Tests/Markdown Cases` at the same commit, except upstream's `temp.txt`, a scratch file with no blessed output | `Quiddity.Foundation.Tests` (`MarkdownTestCases`) |
| `words-test/Test Cases/`, `words-test/Test Tokens/`, `words-test/Syntax.preform` | Inform `services/words-test/Tests` at the Inform reference commit; `Syntax.preform` is the grammar file which inweb generates for `words-test` (`services/words-test/Tangled/Syntax.preform` in the reference build), read by its Preform test | `Quiddity.Words.Tests` (`WordsTestCases`) |
| `arch-test/Test Cases/` | Inform `services/arch-test/Tests` at the Inform reference commit | `Quiddity.Arch.Tests` (`ArchTestCases`) |
| `building-test/Test Cases/` | Inform `inter/building-test/Tests` at the Inform reference commit | `Quiddity.Bytecode.Tests` (`BuildingTestCases`) |
| `inter/Valid/`, `inter/Invalid/` | Inform `inter/Tests/Valid` and `inter/Tests/Invalid` at the Inform reference commit. A valid case is its own blessed output: upstream's recipe writes it to binary Inter, reads that back, and expects the text written to be the file itself | `Quiddity.Bytecode.Tests` (`ConstructsProbeTests`), and through the `inter` tool, `Quiddity.Pipeline.Tests` (`InterTestCases`) |
| `inter/General/`, `inter/Duplex/`, `inter/PipelineErrors/` | Inform `inter/Tests/General`, `inter/Tests/Duplex` and `inter/Tests/PipelineErrors` at the Inform reference commit, run by the recipes in upstream's `inter/Tests/inter.intest` | `Quiddity.Pipeline.Tests` (`InterTestCases`) |
| `inter/Kits/` | Inform `inter/Tests/Kits` at the Inform reference commit: a kit with deliberate errors in its source, built with `-build-kit` by upstream's `[Kit]` recipe | `Quiddity.Pipeline.Tests` (`InterTestCases`) |
| `inter/Toys/` | Inform `inter/Tests/Toys` at the Inform reference commit. Upstream's `[Toy]` recipe generates Inform 6 and C from each toy, compiles and runs both, and compares what they print with the blessed outputs; Quiddity's tests cannot run the programs, so they compare the generated code with the reference build's `inter` instead (`Quiddity.Pipeline.Tests/Data/i6/toys` for Inform 6) | `Quiddity.Pipeline.Tests` (`Inform6Generation`) |
| `inform7/Test Internals/` | The index cases (`Index-*`) of Inform `inform7/Tests/Test Internals` at the Inform reference commit: stories whose source asks `inform7` (with `-test-output`) to write one element of the index, or the EPS map. The index module is checked against them with the trees and source locations recorded from the reference build's `inform7` by a probe (`Quiddity.Pipeline.Tests/Data/index`) | `Quiddity.Pipeline.Tests` (`IndexProbeTests` and the classes beside it) |

In the foundation-test cases, each case `NAME.txt` has the blessed output `NAME--I.txt`; in the Inform services' cases, the blessed output is `_Results_Ideal/NAME.txt`, as upstream lays them out. Upstream's recipes run from the root of the Inform repository and name the cases by relative paths such as `inter/Tests/Invalid/duped.intert`, which appear in some blessed outputs; the tests name the cases by absolute paths, and replace the absolute path of the case's directory in the output with upstream's relative one before comparing. Cases are added as the code they exercise is ported.

Quiddity's target is the behavior of the reference build, and upstream's blessed outputs are occasionally stale: at the reference commit, upstream's own tool fails a few of its own cases. For such a case, `NAME--reference.txt` holds the output of the reference build (the `foundation-test` tool of an upstream build at the reference commits), and the tests compare against it instead. The blessed file is kept unchanged. At present:

- `foundation-test/Markdown Cases/gh-md-tables`: upstream renders `` `\|` `` inside a table cell as `<code>\|</code>`, where the blessed output (following GitHub's specification) expects `<code>|</code>`.
- `inform7/Test Internals/Index-Chart` and `Index-Values`: the Standard Rules and the Glk kinds have changed since these were blessed (a tick where the blessed output has a cross, the values of the text input status kind in a different order, and a heading renamed), so the reference build's `inform7` writes these elements differently.

All other foundation-test cases were checked against the reference build's tool, and its output is identical to the blessed files. The same is true of every words-test, arch-test and building-test case, and of every case in `inter/` (checked with the reference build's `inter`), and of the other cases in `inform7/Test Internals/` (checked with the reference build's `inform7`).

These files are copyright Graham Nelson and published under the Artistic License 2.0.
