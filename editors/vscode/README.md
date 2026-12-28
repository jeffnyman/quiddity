# Quiddity for Visual Studio Code

_Inform 7 and Inform 6 in VS Code, powered by [Quiddity](https://github.com/jeffnyman/quiddity), a port of the Inform 7 toolchain to C#. Write, build, release, play and test your stories, with the compiler's problems shown as you write and Inform's manuals and Index right beside your source._

| Language | File extensions | What you get |
|---|---|---|
| Inform 7 source | `.ni`, `.i7` | Highlighting; the compiler's problems as you write; go to definition, hover and completion, from the story's Index; an outline of headings, rules, phrases and tables; folding by heading and by indentation; snippets |
| Inform 7 extensions | `.i7x` | All of the above, plus the rubric, credits and documentation |
| Inform 6 | `.inf`, `.i6`, `.h`, `.i6h` | Inform 6's errors and warnings as you write; go to definition, hover and completion of the program's names; highlighting, including library routines, actions, attributes and opcodes; an outline of objects, classes, routines, constants and verbs; snippets |
| Inform 6 templates | `.i6t` | Highlighting for the template files that Inform 7's kits are written in |
| Preform | `.preform` | Highlighting for Inform's grammar notation, which the language extensions use |

Inform 6 code inside Inform 7 source, between `(-` and `-)`, is colored as Inform 6, and its `(+ ... +)` references back to Inform 7 are marked. Put a `[preform]` comment before `(-` and the block is colored as Preform instead. Text used with Vorple's `execute JavaScript command`, or preceded by `[js]`, is colored as JavaScript.

The `.i6` and `.i6h` file extensions aren't official. Inform 6 has traditionally used `.inf` and `.h`, but those collide with other languages, so the `i6` versions are here if you want something unambiguous.

<table>
  <tr>
    <td width="50%" valign="top"><a href="https://github.com/jeffnyman/quiddity/raw/HEAD/assets/screenshots/vscode-overview.png"><img src="https://github.com/jeffnyman/quiddity/raw/HEAD/assets/screenshots/thumbs/vscode-overview.png" alt="The source with its outline, and the Index beside it"></a><br>The source with its outline, and the Index beside it</td>
    <td width="50%" valign="top"><a href="https://github.com/jeffnyman/quiddity/raw/HEAD/assets/screenshots/vscode-problems.png"><img src="https://github.com/jeffnyman/quiddity/raw/HEAD/assets/screenshots/thumbs/vscode-problems.png" alt="A problem, shown on its sentence as soon as the story is saved"></a><br>A problem, shown on its sentence as soon as the story is saved</td>
  </tr>
  <tr>
    <td width="50%" valign="top"><a href="https://github.com/jeffnyman/quiddity/raw/HEAD/assets/screenshots/vscode-completion.png"><img src="https://github.com/jeffnyman/quiddity/raw/HEAD/assets/screenshots/thumbs/vscode-completion.png" alt="Completion offers the names and phrases the story knows"></a><br>Completion offers the names and phrases the story knows</td>
    <td width="50%" valign="top"><a href="https://github.com/jeffnyman/quiddity/raw/HEAD/assets/screenshots/vscode-story.png"><img src="https://github.com/jeffnyman/quiddity/raw/HEAD/assets/screenshots/thumbs/vscode-story.png" alt="Playing the story, pictures and all, beside its source"></a><br>Playing the story, pictures and all, beside its source</td>
  </tr>
</table>

There are more pictures, of Cosm too, in [SCREENSHOTS.md](https://github.com/jeffnyman/quiddity/blob/HEAD/SCREENSHOTS.md).

## Getting Started

Highlighting, outlines, folding and snippets work as soon as you install the extension. Everything else (the compiler's problems, building, the manuals and the Index, extensions, playing, testing and the Skein) comes from Quiddity's language server, `quiddity-lsp`, which you download separately:

1. From the [latest Quiddity release](https://github.com/jeffnyman/quiddity/releases/latest), download the archive for your system: `quiddity-<version>-win-x64.zip`, `-linux-x64.tar.gz`, `-linux-arm64.tar.gz` or `-osx-arm64.tar.gz`.
2. Unpack it anywhere. The programs are signed (and notarized for macOS); for one released before 0.11.0, see [Signed Downloads](https://github.com/jeffnyman/quiddity/blob/HEAD/USING.md#signed-downloads).
3. Set `quiddity.path` to that folder (or put the folder on your PATH), and run **Quiddity: Restart the Language Server**.
4. Open an Inform project with **Quiddity: Open Project...**, or a folder holding one, or create one with **Quiddity: New Project...**.

On a Mac or on Linux, you can skip steps 1 to 3 with [Homebrew](https://brew.sh): `brew install jeffnyman/tap/quiddity` builds the language server on your machine and puts it on your PATH, where the extension will find it.

## Problems as You Write

The language server compiles your story with Quiddity's port of the Inform 7 compiler, and shows its problems in the Problems panel and on the source. Each one is on the line it refers to, with its code (such as `PM_KindsIncompatible`) and the other places it mentions.

- **A story in a project** (`Source/story.ni` in an `.inform` folder) is compiled when you open it and every time you save a file of the project. It's compiled in the project itself, just as the Inform apps do it, which also keeps the project's Index up to date.
- **A story by itself** (a `.ni` file that isn't in a project) is compiled from the text in the editor, saved or not, a moment after you stop typing.
- **An Inform 6 program** (an `.inf` file that isn't in a project) is compiled by Quiddity's port of Inform 6, the same way: from the text in the editor, a moment after you stop typing. Its errors and warnings are shown where they lie, in the program or in the files it includes. Change an included file (`.h`, `.i6` or `.i6h`) and every program you have open is compiled again, since any of them might include it. Inform 6 is run as it would be from the program's own folder, following the program's `!%` lines; A program that includes the Inform 6 Library or PunyInform gets the copy Quiddity includes, with nothing to set up; `quiddity.inform6.arguments` gives Inform 6 anything else it needs. The story file it makes is thrown away.

`quiddity-lsp` comes with each [Quiddity release](https://github.com/jeffnyman/quiddity/releases/latest), alongside `quiddity-inbuild` and Inform's built-in resources. The extension looks for it first in the `quiddity.path` setting (the program itself, or the folder you unpacked a release into), then in a build of the Quiddity repository if your workspace is inside one, and then on the PATH. **Quiddity: Show Where the Language Server Is** tells you which one it found. Without the server, highlighting, folding, snippets and outlines still work, but building, the manuals, the Index, extensions, playing and testing all need it.

| Setting | What it does |
|---|---|
| `quiddity.path` | Where `quiddity-lsp` is: the program, or its folder |
| `quiddity.format` | The virtual machine for a project whose `Settings.plist` doesn't say, and for a story by itself: `glulx` (the default) or `zmachine` |
| `quiddity.externalPath` | A folder of your own extensions shared by every project, such as the `Inform` folder in your Documents |
| `quiddity.inform6.arguments` | Switches and path settings for Inform 6 when it checks a program, as on its command line: say, `["-G"]`. An `+include_path` here replaces the libraries Quiddity includes. |
| `quiddity.internalPath` | A different copy of Inform's built-in resources, instead of the one beside `quiddity-lsp` |
| `quiddity.languageServer.enabled` | Whether to run the server at all |
| `quiddity.documentation.colorTheme` | `followTheme` (the default) shows the manuals and extension pages dark when your theme is dark; `light` keeps them black on white |
| `quiddity.testActions` | Whether to show the line of test actions above each `Test ... with` sentence |

The extension also sets a few editor defaults for Inform files. Your own settings override them (for example, under `"[inform7]"` in your user settings):

- **Inform 7 source and extensions** are indented with tabs, shown two columns wide. Inform 7 needs tabs for the bodies of rules and phrases.
- **All four Inform languages** (Inform 7 source, Inform 7 extensions, Inform 6 and Inform 6 templates) wrap long lines at column 80, with the wrapped part indented. Suggestions don't pop up as you type, since in prose they'd mostly get in the way; press Ctrl+Space when you want completion.

## Definitions, Hover and Completion

Once a story has compiled, the language server knows from its Index what's defined where, and puts that to work in the editor.

- **Go to definition** (F12, or Ctrl/Cmd-click) on a name takes you to where it was made. Inform's names are often several words long, so it looks for the longest name around the cursor: in "take the red beaker", the cursor on "beaker" finds the red beaker, not just any beaker. Kinds, things, actions, named rules, scenes, tables, variables, relations and adjectives all work. A phrase you've written is found by its fixed words, so `polish the red beaker carefully` goes to `To polish (item - a thing) carefully:`.
- **Hover** over a name to see what it is and where it was made: "red beaker: a beaker, in Lab. Made in story.ni, line 5."
- **Completion** (Ctrl+Space) offers the names that begin with what you've typed, completing all the words: `the red b` offers `red beaker`. Phrases, Inform's own and yours, come as snippets with their values ready to fill in.

A heading can keep its text in a file of its own, `Chapter 7 - Into the Woods (see "woods.i7")`, in the `Source` folder of the project's `.materials`. The file's name in the heading is a link: Ctrl/Cmd-click it (or press F12 on it) to open the file. If it doesn't exist yet, it's begun with the heading it has to open with, and made when you save it. Problems in it are shown in it, and saving it compiles the project.

These come from the last compilation that succeeded, so they keep working while you're in the middle of an edit that doesn't compile yet. One honest limit: they find definitions, not references. The words are matched with the names, so nothing knows that a particular "it" means the beaker. And things made by Inform's own extensions get a description on hover, but have nowhere to go.

Inform 6 programs get the same three, from what Inform 6 itself found when it last compiled the program: routines, globals, arrays, constants, attributes, properties, objects, classes and actions, in the program or in the files it includes (your library too, if `quiddity.inform6.arguments` says where it is).

- **Go to definition** takes you to the line that defines a name, in whichever file that is. An action is found from `##Take`, or from `-> Take` in a grammar line.
- **Hover** says what a name is, where it's defined, and shows that line: "Greet: a routine. Defined in hello.inf, line 6." A constant with a number shows the number.
- **Completion** offers the names that begin with what you've typed, and actions after `##`.

While a program has an error, these use the names Inform 6 had read by then, which is usually all of them. Local variables aren't among the names, and nothing is looked up in strings or comments.

## Projects, Building and Releasing

**Quiddity: New Project...** asks for a title, an author and a folder, and creates `Title.inform` there, with a `Source/story.ni` that compiles right away.

**Quiddity: Open Project...** opens a project's `.inform` folder with its `.materials` folder beside it in the Explorer, the way the Inform apps treat the two (making the materials folder if there isn't one yet). It's a workspace of two folders, kept in the extension's own storage, so nothing is written beside your project, and it's in **File > Open Recent** afterwards. If you open just the `.inform` folder, the extension offers to reopen it this way; the `quiddity.offerMaterialsFolder` setting turns that off.

The run button in the title bar of an Inform 7 file builds its project, as the Inform apps' Go button does, into the project's `Build` folder (`output.ulx`, or `output.z8` for the Z-machine), writing its Index too. Next to it, **Release Project** releases the story: bound into a Blorb and copied into the project's `.materials/Release` folder, as the apps' Release does. Both are also in the Explorer's menu for an `.inform` folder. Problems go to the Problems panel, and what the tools printed goes to the "Quiddity Build" output. You can cancel a build while it runs.

The story's format, and whether its random numbers are made predictable for testing, come from the project's `Settings.plist`, as the Inform apps write it. A project without one is built for `quiddity.format`.

## The Manuals and the Index

**Quiddity: Open Documentation** (the book in the title bar of an Inform 7 file) opens the manuals beside your source. *Writing with Inform*, *The Recipe Book*, the General Index and the indexes of examples are all under **Go to...** in the panel's title bar, and Back and Forward work as you'd expect (Alt+Left and Alt+Right, or your mouse's buttons). Links between pages stay in the panel, and web links open in your browser. An example's paste button pastes its code at the cursor in the Inform source you were last editing. The language server makes the pages the first time you ask for them, from the manuals' sources that come with it, which takes a few seconds. In a dark color theme, they're shown in Inform's own dark colors, unless you set `quiddity.documentation.colorTheme` to `light`.

**Quiddity: Open Index** (the tree icon next to it) shows the project's Index as its last build wrote it: Welcome, Contents, Actions, Kinds, Phrasebook, Rules, Scenes and World, all under **Go to...**. It refreshes after each build. Its paste buttons paste into your source, its links to a line of the source open the source there, its "?" links open the manuals at the section they name, and its links to an extension open that extension's documentation.

**Quiddity: Open Index in Browser** (in the Index's title bar) opens a copy of the Index in your web browser instead. The copy has everything working: its pictures, its links to the source (each source file shown line by line) and to the manuals, and paste buttons that copy their text. Its **Explore** page searches everything the story made and draws its map, from the Index as data. The language server writes it into the project's `.materials/Browser Index` folder. The first time, it also makes a copy of the manuals for browsers, which takes a few seconds more.

## Extensions

**Quiddity: Open Extensions** (the puzzle piece next to the Index) shows a project's extensions the way the Inform apps do: the ones installed in its `.materials` folder and the ones built into Inform, which of them it uses, and each one's documentation, as its last build wrote them. The buttons work as they do in the apps: **uninstall** removes an extension from the project, **modernise** converts an `.i7x` file to the newer `.i7xd` folder format, and **paste** pastes the sentence that includes it into your source.

**Quiddity: Install Extension...** installs an extension into a project: an `.i7x` file, an `.i7xd` folder, or a zip of either, which you choose or right-click in the Explorer. As in the apps, nothing changes straight away. First a page tells you what would be done, and its button does it. Installing, uninstalling and modernising all refresh the list of extensions.

An extension in the `.i7xd` folder format can come with examples and test cases, which its documentation's testing page ("run its test cases") lists. Its links run them as the apps do, with Quiddity's own copy of Inform's test runner, intest:

- **test** compiles a case, plays its `TEST ME` script, and compares the transcript with the one blessed for it (kept beside the case as `NAME--I.txt`);
- **bless** saves the transcript as the correct one;
- **curse** deletes it;
- **rebless** does both.

A page then reports what happened to each case.

## Playing and Testing

**Play Project** (the play button next to Build and Release) builds the project and plays it in a panel beside your source, recording what you play in its Skein (see below). It plays with Quiddity's own interpreter, Ephemeris, which runs inside the language server and handles Glulx and the Z-machine's versions 3, 5 and 8. Opening a story file (`.ulx`, `.z3`, `.z5`, `.z8`, or a Blorb) plays it too.

The story's windows are laid out as it arranges them, in your color theme, at the size of the panel, and they're rearranged when the panel changes size. A few more details:

- **Pictures** are shown among the text and in the margins, and graphics windows are drawn, with clicks in them passed to the story.
- **Sounds** play: Ogg Vorbis, AIFF, and MOD music (ProTracker modules, played the way libopenmpt plays them), looped, paused and faded as the story asks. Like any web page, the panel can't make a sound until you've typed or clicked in it.
- **Unreleased stories** get the pictures and sounds from their project's Materials folder, just as the Inform apps play them.
- **Commands:** the up and down arrows bring back earlier ones. Saving and restoring a game ask for a file name, and the file is kept beside the story file.
- **Restart Story** starts it again, and **Stop Story** stops a story that runs on without asking for anything.

Each `Test ... with "..."` sentence in a project's source shows up as a test in VS Code's Testing view. Running one builds the project with predictable random numbers and plays the test's commands from the start of the story, as typing `test me` in the Inform apps does, with the clock and the interpreter's random numbers fixed. The first run records what the story printed as what's expected, in the project's `.materials/Tests` folder. Later runs are judged against that the way intest judges a test, turn by turn. If the story prints anything else, the test fails, naming each turn that differs (`Discrepancy on turn 2 (reply to "i")`), with the changed words marked, alongside a side-by-side comparison. When a change is what you meant, **Accept Test Output** (on the test in the Testing view) makes the latest output the expected one.

You can also run tests from the source itself. Above each `Test ... with` sentence in a project's `story.ni` there's a line of actions:

- **Run Test** runs it as the Testing view does, and the line then tells you how it went;
- **Play Test** plays the story and types the test, as in the Inform apps, recording it in the Skein;
- **Accept Output** appears when the test printed something other than what's expected;
- **Expected Output** opens what it's expected to print.

A test runs as it stands in the editor, saved first, and the green run buttons beside each sentence are there as soon as you open the source. The setting `quiddity.testActions` turns the line of actions off.

## The Skein

Playing a project with **Play Project** records what you play in its Skein, just as the Inform apps do: a tree of every command you've typed, each with what the story said in reply, branching wherever play went a different way. **Quiddity: Open Skein** (next to Extensions in the title bar) draws it, with the node being played marked. Choose a node to see what it said last next to what it's expected to say (where the two differ, added words are highlighted and missing ones struck through, as intest marks them). From there you can:

- **Play to Here:** replay its thread from the start, then keep playing from there (double-clicking a node does this too);
- **Bless:** make what it said last the expected reply, or **Bless Thread** to do that for every node up to it;
- **Edit...** its command, **Label...** it, or **Delete...** it along with everything after it.

Right-clicking a node lets you edit the Skein further, as the Inform apps do, without playing anything:

- **Edit Command...** changes the node's command.
- **Insert Command Before...** puts a new command between the node and the one before it, and **Insert Command After...** puts one between it and the next (when only one thread goes on from it).
- **Add New Thread...** starts a new thread from the node, with a command of its own.
- **Delete This Node Only...** deletes just the node, with what followed it taking its place, while **Delete with What Follows...** deletes everything after it too.

Once a thread's commands change, what its nodes said no longer holds, so the replies below the change are forgotten (the nodes turn gray) until the thread is played again. What's blessed for each node is kept, though, so **Play All** shows you right away whether the edited threads still say what's expected. A test is edited as one node along with its steps: a command put after it goes after its last step.

Drag a node onto another to move it there, along with everything after it, so it follows that node. Hold Ctrl (Cmd on a Mac) to copy it instead. As after an edit, the moved or copied replies are forgotten until they're played again. You can't drop a node onto itself, onto anything that follows it, or onto a test's step; dropped onto a test, it goes after the test's last step.

**Set Winning Command** (in a node's context menu, or in the panel below the tree) marks the node that wins the story with a star. Only one node can be marked, and **Not the Winning Command** unmarks it. A release made with `Release along with a solution.` includes a walkthrough, `solution.txt`, made from the threads that lead to it. As in the Inform apps, the mark is kept in `Skein.skein` as the label `***`, so a winning node marked in either app shows up here too.

**Lock Thread** (in a node's context menu) locks every node from the start up to that one, each marked with a padlock, and **Unlock** unlocks a node and everything after it. **Trim...** (in the panel) then deletes every node that isn't locked, except those in the thread being played, which keeps a Skein down to the threads that matter. Locks are stored in `Skein.skein` the way Zoom stored them, which the Inform apps read without complaint, so a Skein from an older project may arrive with its threads already locked.

A test command such as `test me` plays several commands in one turn. As in the Windows app, each of its steps gets a node of its own under the test, drawn with a dashed border, so each step can be blessed and compared by itself, and whatever's played after the test follows its last step. Steps are played by playing their test, so they can't be labeled or deleted on their own: **Delete Test...** deletes the test they belong to. If you change the test so that its steps change, what was played after it moves to its new last step. In `Skein.skein`, a test is kept as one node, the way the Inform apps keep it.

**Play All** (in the panel, or **Quiddity: Play All of the Skein**) builds the project and plays every thread again, then colors each node: green if it says what was blessed, red if it now says something else, orange if nothing is blessed for it, and gray if it hasn't been played. Replies are compared the way the Windows app compares them, ignoring the final prompt and any white space at either end when both agree on it.

While you're recording, the story's clock and random numbers are fixed, so a thread plays the same way every time it's replayed. The Skein lives in the project's `Skein.skein`, in the format the Inform apps use, so it opens in them too. A Skein made by the Windows or Mac app, or by Zoom in older projects, opens here, and one kept here opens in either app. Anything a story prints that XML can't hold, such as a control character, is left out of the file, as the Mac app does, so the file can always be read back. (The Mac app keeps only one label, `***`, which marks the winning node; other labels show up only in the Windows app and here.)

## Outline, Folding and Snippets

The outline of Inform 7 source (in the Outline view, the breadcrumbs, and **Go to Symbol in Editor**) comes from the language server. It holds the volumes, books, parts, chapters and sections, found the way the compiler finds them, with the tables, phrases (`To ...:`) and rules (`Instead of ...:`, `Every turn when ...:`) under each heading. It works on source that doesn't compile yet. Without the server, the extension falls back to an outline of its own, found line by line. The Inform 6 outline is always the extension's own: objects, classes, routines, constants and verbs.

Folding in Inform 7 follows the headings and the indentation of rule and phrase bodies.

For snippets, type a prefix such as `room`, `instead`, `action`, `table` or `to` in an Inform 7 file, or `object`, `routine`, `verb`, `objectloop` or `story` in an Inform 6 file, and accept the suggestion.

## Developing the Extension

In this folder, with Node.js 22 or later:

```
npm install
npm run build      # type-check, check formatting, lint and bundle
npm test           # run the tests in VS Code
npm run package    # make the .vsix
```

The tests open the samples in `samples` and use the language server built in this repository, so build that first (`dotnet build src/Quiddity.LanguageServer -c Release` at the top of the repository). If it isn't there, the test of its problems is skipped. **Run** in VS Code (F5) opens the samples with the extension loaded.

## Acknowledgments

Parts of the grammars were informed by Natrium729's Inform 6 and Inform 7 extensions for VS Code.

## License

The Artistic License 2.0, the same as the rest of Quiddity: see [LICENSE](LICENSE).
