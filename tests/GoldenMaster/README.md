# Reference Corpus

Test cases and blessed outputs from the upstream projects, copied byte for byte. They are data, run by Quiddity's own test projects. Nothing here depends on upstream's `intest` tool.

| Directory | Source | Run by |
|---|---|---|
| `foundation-test/Test Cases/` | inweb `foundation-test/Tests/Test Cases` at the inweb reference commit (see [NOTICE](../../NOTICE)) | `Quiddity.Foundation.Tests` (`FoundationTestCases`) |
| `foundation-test/Markdown Cases/` | inweb `foundation-test/Tests/Markdown Cases` at the same commit, except upstream's `temp.txt`, a scratch file with no blessed output | `Quiddity.Foundation.Tests` (`MarkdownTestCases`) |

Each case `NAME.txt` has the blessed output `NAME--I.txt`. Cases are added as the code they exercise is ported.

Quiddity's target is the behavior of the reference build, and upstream's blessed outputs are occasionally stale: at the reference commit, upstream's own tool fails a few of its own cases. For such a case, `NAME--reference.txt` holds the output of the reference build (`foundation-test` in `~/quiddity-ref`, built as described in CLAUDE.md), and the tests compare against it instead. The blessed file is kept unchanged. At present:

- `foundation-test/Markdown Cases/gh-md-tables`: upstream renders `` `\|` `` inside a table cell as `<code>\|</code>`, where the blessed output (following GitHub's specification) expects `<code>|</code>`.

All other foundation-test cases were checked against the reference build's tool, and its output is identical to the blessed files.

These files are copyright Graham Nelson and published under the Artistic License 2.0.
