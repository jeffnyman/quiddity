# Quiddity for Visual Studio Code

_Inform 7 and Inform 6 in VS Code, with [Quiddity](https://github.com/jeffnyman/quiddity), a port of the Inform 7 toolchain to C#: write, build and release stories, with the compiler's problems as you write, and Inform's manuals and Index beside your source._

| Language | File extensions | What you get |
|---|---|---|
| Inform 7 source | `.ni`, `.i7` | Highlighting; the compiler's problems as you write; go to definition, hover and completion, from the story's Index; an outline of headings, rules, phrases and tables; folding by heading and by indentation; snippets |
| Inform 7 extensions | `.i7x` | As above, with the rubric, credits and documentation |
| Inform 6 | `.inf`, `.i6`, `.h`, `.i6h` | Highlighting, including library routines, actions, attributes and opcodes; an outline of objects, classes, routines, constants and verbs; snippets |
| Inform 6 templates | `.i6t` | Highlighting for the template files Inform 7's kits are written in |
| Preform | `.preform` | Highlighting for Inform's grammar notation, used by the language extensions |

Inform 6 code included in Inform 7 source between `(-` and `-)` is colored as Inform 6, with its `(+ ... +)` references back to Inform 7 marked. A `[preform]` comment before `(-` colors the block as Preform instead. Texts used with Vorple's `execute JavaScript command`, or preceded by `[js]`, are colored as JavaScript.

The `.i6` and `.i6h` extensions are not official. Inform 6 traditionally used `.inf` and `.h`, which collide with other languages, so the `i6` versions are offered as an unambiguous choice.

## Getting started

The highlighting, outlines, folding and snippets work as soon as the extension is installed. Everything else (the compiler's problems, building, the manuals and Index, extensions, playing, testing and the Skein) comes from Quiddity's language server, `quiddity-lsp`, which is downloaded separately:

1. From the [latest Quiddity release](https://github.com/jeffnyman/quiddity/releases/latest), download the archive for your system: `quiddity-<version>-win-x64.zip`, `-linux-x64.tar.gz`, `-linux-arm64.tar.gz` or `-osx-arm64.tar.gz`.
2. Unpack it anywhere. The programs are not signed: on macOS, run `xattr -dr com.apple.quarantine .` in the unpacked folder; on Windows, if SmartScreen objects, run `Get-ChildItem -Recurse | Unblock-File` in PowerShell there.
3. Set `quiddity.path` to that folder, or put the folder on your PATH, and run **Quiddity: Restart the Language Server**.
4. Open a folder holding an Inform project (an `.inform` folder), or create one with **Quiddity: New Project...**.

On a Mac, or on Linux, [Homebrew](https://brew.sh) can install the language server instead of steps 1 to 3: `brew install jeffnyman/tap/quiddity` builds it on your machine and puts it on your PATH, where the extension finds it.

## Problems as you write

Quiddity's language server, `quiddity-lsp`, compiles your story with Quiddity's port of the Inform 7 compiler and shows its problems in the Problems panel and on the source, each on the line it refers to, with its code (such as `PM_KindsIncompatible`) and the other places it names.

- **A story in a project** (`Source/story.ni` in an `.inform` folder) is compiled when you open it and each time you save a file of the project, in the project itself, as the Inform apps compile it.
- **A story by itself** (a `.ni` file in no project) is compiled from the text in the editor, saved or not, a moment after you stop typing.

`quiddity-lsp` comes with each [Quiddity release](https://github.com/jeffnyman/quiddity/releases/latest), beside `quiddity-inbuild` and Inform's built-in resources. The extension looks for it in the `quiddity.path` setting (the program, or the folder you unpacked a release into), then in a build of the Quiddity repository that your workspace is in, and then on the PATH. **Quiddity: Show Where the Language Server Is** says which it found. Without the server, the highlighting, folding, snippets and outlines still work, but building, the manuals, the Index, extensions, playing and testing need it.

| Setting | What it does |
|---|---|
| `quiddity.path` | Where `quiddity-lsp` is: the program, or its folder |
| `quiddity.format` | The virtual machine for a project whose `Settings.plist` does not say, and for a story by itself: `glulx` (the default) or `zmachine` |
| `quiddity.externalPath` | A folder of your own extensions shared by every project, such as the `Inform` folder in your Documents |
| `quiddity.internalPath` | Another copy of Inform's built-in resources, in place of the one beside `quiddity-lsp` |
| `quiddity.languageServer.enabled` | Whether to run the server at all |
| `quiddity.documentation.colorTheme` | `followTheme` (the default) shows the manuals and extension pages dark in a dark theme; `light` keeps them black on white |

The extension also sets some editor defaults for Inform files, which your own settings override (for example, under `"[inform7]"` in your user settings):

- **Inform 7 source and extensions** are indented with tabs, shown two columns wide. Inform 7 needs tabs for the bodies of rules and phrases.
- **All four Inform languages** (Inform 7 source, Inform 7 extensions, Inform 6 and Inform 6 templates) wrap long lines at column 80, with the wrapped part indented, and don't pop up word suggestions as you type, since Inform offers none of its own.

## Projects, building and releasing

**Quiddity: New Project...** asks for a title, an author and a folder, and creates `Title.inform` there, with a `Source/story.ni` that compiles straight away.

The run button in the title bar of an Inform 7 file builds its project as the Inform apps' Go does, with the language server, into the project's `Build` folder (`output.ulx`, or `output.z8` for the Z-machine), writing its Index too; beside it, **Release Project** releases it, bound into a Blorb and copied into the project's `.materials/Release` folder, as the apps' Release does. Both are also in the Explorer's menu for an `.inform` folder. Problems go to the Problems panel, and what the tools printed to the "Quiddity Build" output. A build can be cancelled.

The story's format, and whether its random numbers are made predictable for testing, come from the project's `Settings.plist`, as the Inform apps write it; a project without one is built for `quiddity.format`.

## The manuals and the Index

**Quiddity: Open Documentation** (the book in the title bar of an Inform 7 file) opens the manuals' contents beside your source, with *Writing with Inform*, *The Recipe Book*, the General Index and the indexes of examples under **Go to...** in the panel's title bar, and Back and Forward (Alt+Left and Alt+Right, or the mouse's buttons). Links between pages stay in the panel, and web links open in your browser. An example's paste button pastes its code at the cursor of the Inform source you were last editing. The language server makes the pages the first time they are wanted, from the manuals' sources that come with it, which takes a few seconds; in a dark color theme they are shown in Inform's own dark colors, unless `quiddity.documentation.colorTheme` is `light`.

**Quiddity: Open Index** (the tree beside it) shows the Index of the project, as written by its last build: Welcome, Contents, Actions, Kinds, Phrasebook, Rules, Scenes and World, under **Go to...**. It is shown again after each build. Its paste buttons paste into your source, its links to a line of the source open the source there, its "?" links open the manuals at the section they name, and its links to an extension open that extension's documentation.

**Quiddity: Open Index in Browser** (in the Index's title bar) opens a copy of the Index in your web browser instead, with its pictures, its links to the source (each source file shown by line) and to the manuals, and paste buttons that copy their text. The language server writes the copy into the project's `.materials/Browser Index` folder; the first time, it also makes a copy of the manuals for browsers, which takes a few seconds more.

## Extensions

**Quiddity: Open Extensions** (the puzzle piece beside the Index) shows a project's extensions as the Inform apps do: those installed in its `.materials` folder and those built into Inform, which ones it uses, and each one's documentation, as written by its last build. Its buttons work as in the apps: **uninstall** removes an extension from the project, **modernise** converts an `.i7x` file to the newer `.i7xd` folder format, and **paste** pastes the sentence that includes it into your source.

**Quiddity: Install Extension...** installs an extension into a project: an `.i7x` file, an `.i7xd` folder, or a zip of either, chosen or right-clicked in the Explorer. As in the apps, nothing changes at first: a page says what would be done, and its button does it. Installing, uninstalling and modernising write the list of extensions again.

An extension in the `.i7xd` folder format can come with examples and test cases, which its documentation's testing page ("run its test cases") lists. Its links run them as the apps do, with Quiddity's own copy of Inform's test runner, intest: **test** compiles a case, plays its `TEST ME` script and compares the transcript with the one blessed for it, beside the case as `NAME--I.txt`; **bless** saves the transcript as the correct one; **curse** deletes it; and **rebless** does both. A page then reports what happened to each case.

## Playing and testing

**Play Project** (the play button beside Build and Release) builds the project and plays it in a panel beside your source, recording what is played in its Skein (see below), with Quiddity's own interpreter, Ephemeris, which runs in the language server: Glulx, and the Z-machine's versions 5 and 8. Opening a story file (`.ulx`, `.z5`, `.z8`, or a Blorb) plays it too. The story's windows are laid out as it arranges them, in your color theme, at the size of the panel, and arranged again when the panel changes size. Pictures are shown among the text and in the margins, and graphics windows are drawn, with clicks in them passed to the story; sounds are played: Ogg Vorbis, AIFF and MOD music (ProTracker modules, played as libopenmpt plays them), looped, paused, and faded as the story asks. A story built but not released has the pictures and sounds in its project's Materials folder, as the Inform apps play it. Like any web page, the panel can make no sound until you have typed or clicked in it. The up and down arrows bring back earlier commands; saving and restoring a game ask for the name of a file, kept beside the story file. **Restart Story** starts it again, and **Stop Story** stops a story that runs on without asking for anything.

Each `Test ... with "..."` sentence in a project's source is a test in VS Code's Testing view. Running one builds the project with predictable random numbers and plays the test's commands from the start of the story, as typing `test me` in the Inform apps does, with the clock and the interpreter's random numbers fixed. Its first run records what the story printed as what is expected, in the project's `.materials/Tests` folder. Later runs are judged against it as Inform's own test runner, intest, judges a test, turn by turn: if the story prints anything else, the test fails, naming each turn that differs (`Discrepancy on turn 2 (reply to "i")`) with the words that changed marked, beside a side-by-side comparison. When a change is intended, **Accept Test Output** (on the test in the Testing view) makes the latest output what is expected.

Tests can also be run from the source itself. Above each `Test ... with` sentence in a project's `story.ni` is a line of actions: **Run Test** runs it as the Testing view does, and the line then says how it went; **Play Test** plays the story and types the test, as in the Inform apps, recording it in the Skein; **Accept Output** appears when the test printed something other than what is expected; and **Expected Output** opens what it is expected to print. A test is run as it stands in the editor, saved first, and the green run buttons beside each sentence are there as soon as the source is opened. The setting `quiddity.testActions` turns the line of actions off.

## The Skein

Playing a project with **Play Project** records the play in its Skein, as the Inform apps do: a tree of every command typed, each with what the story said in reply, branching wherever play went a different way. **Quiddity: Open Skein** (beside the Extensions in the title bar) draws it, with the node being played marked. Choose a node to see what it said last beside what it is expected to say (where the two differ, the words added are highlighted and those missing struck through, as intest marks them), and to:

- **Play to Here**: replay its thread from the start, then play on from there (double-clicking a node does this too);
- **Bless**: expect what it said last, or **Bless Thread**, for every node up to it;
- **Edit...** its command, **Label...** it, or **Delete...** it with everything after it.

Right-clicking a node edits the Skein further, as the Inform apps do, without playing anything:

- **Edit Command...** changes the node's command;
- **Insert Command Before...** puts a new command between the node and the one before it, and **Insert Command After...** puts one between it and the one after it (when only one thread goes on from it);
- **Add New Thread...** begins a new thread from the node, with a command of its own;
- **Delete This Node Only...** deletes the node, what followed it taking its place, while **Delete with What Follows...** deletes everything after it too.

Once a thread's commands change, what its nodes said no longer stands, so the replies below the change are forgotten (the nodes turn gray) until the thread is played again; what is blessed for each node is kept, so **Play All** shows at once whether the edited threads still say what is expected. A test is edited as one node with its steps: a command put after it goes after its last step.

Dragging a node onto another moves it there, with everything after it, so that it follows that node; holding Ctrl (Cmd on a Mac) copies it instead. As after an edit, the moved or copied replies are forgotten until played again. A node cannot be dropped onto itself, onto what follows it, or onto a test's step; dropped onto a test, it goes after the test's last step.

**Set Winning Command** (on a node's context menu, or in the panel below the tree) marks the node that wins the story, with a star; only one node is marked, and **Not the Winning Command** unmarks it. A release made with `Release along with a solution.` includes a walkthrough, `solution.txt`, made from the threads that lead to it. As the Inform apps do, the mark is kept in `Skein.skein` as the label `***`, so a winning node marked in either app is marked here too.

**Lock Thread** (on a node's context menu) locks every node from the start to it, marked with a padlock, and **Unlock** unlocks a node and everything after it. **Trim...** (in the panel) then deletes every node that is not locked, except those of the thread being played, keeping a Skein to the threads that matter. Locks are kept in `Skein.skein` as Zoom kept them, which the Inform apps read without complaint; a Skein from an older project may arrive with its threads already locked.

A test command, such as `test me`, plays several commands in one turn. As in the Windows app, each of its steps gets a node of its own under the test, drawn with a dashed border, so that each step can be blessed and compared by itself, and what is played after the test follows its last step. Steps are played by playing their test, so they are not labeled or deleted by themselves: **Delete Test...** deletes the test they belong to. If the test is changed so that its steps change, what was played after it moves to its new last step. In `Skein.skein` a test is kept as one node, as the Inform apps keep it.

**Play All** (in the panel, or **Quiddity: Play All of the Skein**) builds the project and plays every thread again, then colors each node: green if it says what was blessed, red if it now says something else, orange if nothing is blessed for it, gray if it has not been played. Replies are compared as the Windows app compares them, ignoring the final prompt and white space at either end when both agree on it.

While recording, the story's clock and random numbers are fixed, so a thread plays the same way every time it is replayed. The Skein is kept in the project's `Skein.skein`, in the format the Inform apps use, so it opens in them too: a Skein made by the Windows or Mac app, or by Zoom in older projects, opens here, and one kept here opens in either app. Anything a story prints that XML cannot hold, such as a control character, is left out of the file, as the Mac app leaves it out, so that the file can always be read again. (The Mac app keeps only one label, `***`, which marks the winning node; other labels show only in the Windows app and here.)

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
