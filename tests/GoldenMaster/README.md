# Reference Corpus

Test cases and blessed outputs from the upstream projects, copied byte for byte. They are data, run by Quiddity's own test projects. Nothing here depends on upstream's `intest` tool.

| Directory | Source | Run by |
|---|---|---|
| `foundation-test/Test Cases/` | inweb `foundation-test/Tests/Test Cases` at the inweb reference commit (see [NOTICE](../../NOTICE)) | `Quiddity.Foundation.Tests` (`FoundationTestCases`) |
| `foundation-test/Markdown Cases/` | inweb `foundation-test/Tests/Markdown Cases` at the same commit, except upstream's `temp.txt`, a scratch file with no blessed output | `Quiddity.Foundation.Tests` (`MarkdownTestCases`) |
| `words-test/Test Cases/`, `words-test/Test Tokens/`, `words-test/Syntax.preform` | Inform `services/words-test/Tests` at the Inform reference commit; `Syntax.preform` is the grammar file which inweb generates for `words-test` (`services/words-test/Tangled/Syntax.preform` in the reference build), read by its Preform test | `Quiddity.Words.Tests` (`WordsTestCases`) |
| `arch-test/Test Cases/` | Inform `services/arch-test/Tests` at the Inform reference commit | `Quiddity.Arch.Tests` (`ArchTestCases`) |
| `building-test/Test Cases/` | Inform `inter/building-test/Tests` at the Inform reference commit | `Quiddity.Bytecode.Tests` (`BuildingTestCases`) |
| `inter/Valid/`, `inter/Invalid/` | Inform `inter/Tests/Valid` and `inter/Tests/Invalid` at the Inform reference commit. A valid case is its own blessed output: upstream's recipe writes it to binary Inter, reads that back, and expects the text written to be the file itself | `Quiddity.Bytecode.Tests` (`ConstructsProbeTests`) |

In the foundation-test cases, each case `NAME.txt` has the blessed output `NAME--I.txt`; in the Inform services' cases, the blessed output is `_Results_Ideal/NAME.txt`, as upstream lays them out. Cases are added as the code they exercise is ported.

Quiddity's target is the behavior of the reference build, and upstream's blessed outputs are occasionally stale: at the reference commit, upstream's own tool fails a few of its own cases. For such a case, `NAME--reference.txt` holds the output of the reference build (the `foundation-test` tool of an upstream build at the reference commits), and the tests compare against it instead. The blessed file is kept unchanged. At present:

- `foundation-test/Markdown Cases/gh-md-tables`: upstream renders `` `\|` `` inside a table cell as `<code>\|</code>`, where the blessed output (following GitHub's specification) expects `<code>|</code>`.

All other foundation-test cases were checked against the reference build's tool, and its output is identical to the blessed files. The same is true of every words-test, arch-test and building-test case, and of every `inter/Valid` and `inter/Invalid` case (checked with the reference build's `inter`).

These files are copyright Graham Nelson and published under the Artistic License 2.0.
