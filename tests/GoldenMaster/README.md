# Reference Corpus

Test cases and blessed outputs from the upstream projects, copied byte for byte. They are data, run by Quiddity's own test projects. Nothing here depends on upstream's `intest` tool.

| Directory | Source | Run by |
|---|---|---|
| `foundation-test/Test Cases/` | inweb `foundation-test/Tests/Test Cases` at the inweb reference commit (see [NOTICE](../../NOTICE)) | `Quiddity.Foundation.Tests` (`FoundationTestCases`) |

Each case `NAME.txt` has the blessed output `NAME--I.txt`. Cases are added as the code they exercise is ported. For example, the JSON and Markdown cases will arrive with those parts of foundation.

These files are copyright Graham Nelson and published under the Artistic License 2.0.
