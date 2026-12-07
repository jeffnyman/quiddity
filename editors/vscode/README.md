# Quiddity for Visual Studio Code

_Inform 7 and Inform 6 in VS Code, with [Quiddity](https://github.com/jeffnyman/quiddity), a port of the Inform 7 toolchain to C#._

| Language | File extensions | What you get |
|---|---|---|
| Inform 7 source | `.ni`, `.i7` | Highlighting; the compiler's problems as you write; an outline of headings, rules, phrases and tables; folding by heading and by indentation; snippets |
| Inform 7 extensions | `.i7x` | As above, with the rubric, credits and documentation |
| Inform 6 | `.inf`, `.i6`, `.h`, `.i6h` | Highlighting, including library routines, actions, attributes and opcodes; an outline of objects, classes, routines, constants and verbs; snippets |
| Inform 6 templates | `.i6t` | Highlighting for the template files Inform 7's kits are written in |
| Preform | `.preform` | Highlighting for Inform's grammar notation, used by the language extensions |

Inform 6 code included in Inform 7 source between `(-` and `-)` is colored as Inform 6, with its `(+ ... +)` references back to Inform 7 marked. A `[preform]` comment before `(-` colors the block as Preform instead. Texts used with Vorple's `execute JavaScript command`, or preceded by `[js]`, are colored as JavaScript.

The `.i6` and `.i6h` extensions are not official. Inform 6 traditionally used `.inf` and `.h`, which collide with other languages, so the `i6` versions are offered as an unambiguous choice.

## Problems as you write

Quiddity's language server, `quiddity-lsp`, compiles your story with Quiddity's port of the Inform 7 compiler and shows its problems in the Problems panel and on the source, each on the line it refers to, with its code (such as `PM_KindsIncompatible`) and the other places it names.

- **A story in a project** (`Source/story.ni` in an `.inform` folder) is compiled when you open it and each time you save a file of the project, in the project itself, as the Inform apps compile it.
- **A story by itself** (a `.ni` file in no project) is compiled from the text in the editor, saved or not, a moment after you stop typing.

`quiddity-lsp` comes with each [Quiddity release](https://github.com/jeffnyman/quiddity/releases/latest), beside `quiddity-inbuild` and Inform's built-in resources. The extension looks for it in the `quiddity.path` setting (the program, or the folder you unpacked a release into), then in a build of the Quiddity repository that your workspace is in, and then on the PATH. **Quiddity: Show Where the Language Server Is** says which it found. Without the server, everything else in the extension still works.

| Setting | What it does |
|---|---|
| `quiddity.path` | Where `quiddity-lsp` is: the program, or its folder |
| `quiddity.format` | The virtual machine to compile for while you write: `glulx` (the default) or `zmachine` |
| `quiddity.externalPath` | A folder of your own extensions shared by every project, such as the `Inform` folder in your Documents |
| `quiddity.internalPath` | Another copy of Inform's built-in resources, in place of the one beside `quiddity-lsp` |
| `quiddity.languageServer.enabled` | Whether to run the server at all |

## Outline, folding and snippets

The outline (the Outline view, breadcrumbs and **Go to Symbol in Editor**) of Inform 7 source comes from the language server. It holds the volumes, books, parts, chapters and sections, found as the compiler finds them, with the tables, phrases (`To ...:`) and rules (`Instead of ...:`, `Every turn when ...:`) under each heading. It works on source that does not compile yet. Without the server, the extension gives its own outline, found line by line. The outline of Inform 6 is the extension's own: objects, classes, routines, constants and verbs.

Folding in Inform 7 follows the headings and the indentation of rule and phrase bodies.

Snippets: type a prefix such as `room`, `instead`, `action`, `table` or `to` in an Inform 7 file, or `object`, `routine`, `verb`, `objectloop` or `story` in an Inform 6 file, and accept the suggestion.

## Developing the extension

In this folder, with Node.js 22 or later:

```
npm install
npm run build      # type-check, check formatting, lint and bundle
npm test           # run the tests in VS Code
npm run package    # make the .vsix
```

The tests open the samples in `samples` and find the language server built in this repository, so build it first (`dotnet build src/Quiddity.LanguageServer -c Release` at the top of the repository); the test of its problems is skipped if it is not there. **Run** in VS Code (F5) opens the samples with the extension loaded.

## Acknowledgements

Parts of the grammars were informed by Natrium729's Inform 6 and Inform 7 extensions for VS Code.

## License

The Artistic License 2.0, as for the rest of Quiddity: see [LICENSE](LICENSE).
