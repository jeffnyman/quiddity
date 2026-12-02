# Tools

Scripts used to generate parts of the C# source mechanically from upstream tables. Rerun them only when moving to a new upstream commit.

| Script | Reads | Writes |
|---|---|---|
| `gen-characters-unicode.py` | inweb `foundation-module/Chapter 4/Characters.w` | `src/Quiddity.Foundation/CharactersUnicode.cs` |
| `gen-html-entities.py` | inweb `foundation-module/Chapter 5/HTML Entities.w` | `src/Quiddity.Foundation/HtmlEntities.cs` |
| `gen-spdx-licences.py` | inweb `foundation-module/Chapter 7/SPDX Licences.w` | `src/Quiddity.Foundation/SpdxLicences.cs` |

Each takes the input and output paths as arguments. Run `dotnet format Quiddity.slnx` afterwards; the result is then identical to the committed file. For example:

```sh
python3 tools/gen-characters-unicode.py "../inweb/foundation-module/Chapter 4/Characters.w" src/Quiddity.Foundation/CharactersUnicode.cs
```

The analysis tool for the module graph is `oracle/modgraph.cs`; see `docs/architecture/module-graph.md`.
