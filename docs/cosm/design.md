# Cosm: Design Note

Status: a working prototype, in `src/Quiddity.Cosm` (the program is `cosm`).

Cosm is Quiddity's IDE. The names all come from Clive Barker's *Books of the Art*. Quiddity is the dream-sea beneath the world, which here is the toolchain doing the deep work. Ephemeris is the island in that sea where dreamers glimpse the Great and Secret Show, which here is the interpreter, where a story is played. And the Cosm is the waking world people live in: the application an author sits down at and works in.

## Purpose

Inform has two IDEs, the Windows app and the Mac app. Each is tied to its platform, and there's no maintained one for Linux. Quiddity already offers the whole toolchain as a library (`Quiddity.Embedding`), and as a VS Code extension built on its language server. Cosm is for writers who want an application of its own: one download, nothing to set up, on Windows, macOS and Linux alike.

It's not a copy of the Inform apps. What they do is a good guide to what writers expect (building, the Index, the manuals, the Skein, testing, extensions), but their layout isn't binding, and in places it's better left behind.

## Decisions

- **Avalonia 12 for the user interface.** It's C#, like the rest of Quiddity, it's the same on all three platforms, and it can be compiled ahead of time with NativeAOT.
- **The toolchain runs in-process.** Cosm calls `Quiddity.Embedding` directly (`CompilationContext`, `PlaySession`, `TranscriptMatcher`), with no language server in between. That's the same API the NuGet package offers, so Cosm also keeps the public API honest.
- **Inform's own pages are shown in the system's browser engine**, through Avalonia's `NativeWebView` (MIT): WebView2 on Windows, WKWebView on macOS, WebKitGTK on Linux. The Results, the Index, the manuals and the extension pages are HTML with scripts, written by upstream for a browser, and they're shown unchanged.
- **Everything else is native:** the source editor and the lists around it. (Playing and the Skein turned out differently; see below.)

## Layout

There are no two facing pages. The window has panels, each of which can be closed or resized:

| Panel | Holds |
|---|---|
| Source (left) | The project's source files, by the headings that name them, and its extensions |
| Editors (center) | Open source files, one tab each; the only panel that can't be closed |
| Pages (right) | Results, Index, Documentation, Story, Skein, Transcript, Tests and Extensions |

The Source panel's two lists, the project's source files and its extensions, each fold away under their heading (Source, Extensions) and open again when you click it.

The dividers between panels, which are dragged to resize them, are drawn in a gray for each theme (`CosmDividerBrush` in `App.axaml`), darker as the pointer passes over them. The editor's text cursor is 2 pixels wide, in the text's color: AvaloniaEdit's own default is half a pixel, too faint on a high-resolution screen. Opening a project or program puts the cursor in its first file, ready to type. Dialogs open centered over the window.

The lines a long line wraps onto are indented one tab more than the line itself, as the VS Code extension does (`InheritWordWrapIndentation`, with a `WordWrapIndentation` of one tab, measured again as the font changes).

The cursor's width, the wrap indentation, the letter spacing and the folding markers' colors come from changes made to AvaloniaEdit but not yet released (see `vendor/AvaloniaEdit/README.md`); Cosm builds against that copy until they are.

A build's problems are shown in the Results, as the compiler writes them, each linked to its line. There's no separate list of them. A build that fails with no problem in the source (say, because a tool couldn't run) shows the last lines it wrote in the Results instead.

Where the panels go is one of Cosm's settings (see below): the source list on the left or the right, the editors and pages side by side or one above the other, and the pages after the editors or before them. Every panel stays in one grid however it's placed, because a browser view taken out of the window loses its page. For the same reason, panels can't be dragged around freely.

Later questions: whether pages can move between panels or into windows of their own (a story beside the source and the Index below it, say); whether layouts are saved per project; and a focus mode with only the editor.

## Projects of Several Files

Inform's IE-0003 (implemented upstream, but not yet in a released app) lets a heading say that its text is in a file of its own:

```
Chapter 7 - Into the Woods (see "woods.i7")
```

The file is `Source/woods.i7` in the project's materials folder. It has to open with the same heading, without the annotation, and hold only lower headings. Quiddity's compiler supports it, since the port includes it, but no other IDE supports it yet.

Cosm treats a project as a set of files from the start:

- The Source panel lists `story.ni`, then each file a heading names, in order, with its heading (even if the file doesn't exist yet), then any other `.i7` file in the materials' Source folder.
- Opening a named file that doesn't exist yet begins it with the heading it has to open with.
- Ctrl-click (Cmd-click on a Mac) or F12 on the file's name in a heading, `"woods.i7"`, opens that file, or begins it if it doesn't exist yet. The library's `HeadingFiles` finds these headings, for Cosm and for the language server, which gives editors the same as a link and as a definition.
- The `source:` links of the Results (a problem's line) and of the Index take you to the right file and line.
- **New...** begins an Inform 7 project or an Inform 6 program in a folder you choose, with a title and an author (the last folder and author are offered again), and opens it. A project is made by the library's `Story.CreateProject`: a title line and a room, so it builds at once, and a new IFID. The manuals' "create a new project" links for examples use the same dialog, with the example's title and source and no author to ask for. Opening or beginning something else saves the editors first. Checked by hand on Windows: a project, both kinds of Inform 6 program (built with the Inform 6 library 6/11), an example's link, and the refusal to make one over another.
- **Open in Browser**, beside the tabs while the Index is shown, opens a copy of the Index in your web browser (`CompilationContext.WriteBrowserIndex`, the same copy `quiddity-inbuild -browser-index` writes into the project's `.materials/Browser Index`). If the project has no Index yet, it's built first. Checked by hand on Windows: the button shows only on the Index tab, and the copy is written and opened.

## Definitions, Hover and Completion

The editor finds what the story's names mean the same way the language server does, through the library's `StoryDefinitions`, rather than by running the server. It works from the Index as data of the project's last build in Cosm. Until there's been one, it uses the `Index/index.json` the project's last build wrote, by whatever built it.

- **Hover.** Resting the pointer on a name shows what it is and where it was made: "Hillside: a room, made in story.ni, line 22."
- **Go to definition.** F12, or Ctrl-click (Cmd-click on a Mac), goes to the line that made the name under the caret or pointer, opening its file if it's another one, such as an extension in the project. If the name was made in several places, a menu offers each one. Things made by Inform's own extensions have nowhere to go, and the status line says so.
- **Completion.** Ctrl+Space offers the names and phrases that begin with the words typed before the caret. A phrase goes in with its values as blanks, and Tab moves between them: `disp` offers `display (figure name)`, which puts in `display figure name` with `figure name` selected.

As with the language server, these are definitions, not references, and they're only as current as the last build. Checked by hand on Windows: a hover, completion of a phrase with a blank, and go to definition of a named rule.

## Inform 6 Programs

Cosm opens an Inform 6 program in place of an Inform project: **Open...** offers both, and `cosm story.inf` opens one from the command line. **New...** offers both too: a new program is one `.inf` file, either a `Main` routine that prints the title, or a room using one of the two libraries Quiddity includes: the Inform 6 Library (`Parser`, `VerbLib` and `Grammar`) or PunyInform (`globals.h` and `puny.h`). Cosm gives a program the library it includes, from the copy installed with it (`Inform6Libraries`), unless an include path is set. It works through the same library calls the language server uses, `CompilationContext.CheckInform6` and `BuildInform6`.

- **The Source panel** lists the program's main file, then the files Inform 6 read when it last checked the program (the files it includes, wherever they are), each by its path within the program's folder, or by its name if it's elsewhere.
- **Checking as you type.** A moment after each change to an Inform 6 file, the program is compiled again from the editors' text, saved or not, into a story file that's thrown away. Its errors (red) and warnings (amber) are underlined on their lines, and the status line counts them. A check still running when another begins is abandoned.
- **Hover, go to definition and completion** work from the names the program defines, as Inform 6 found them in the last check. Hover also shows the errors and warnings on the line under the pointer, and the line that defines a name.
- **Build** saves and compiles the program to a story file, written beside it where `inform6` writes it (`story.z5`, `story.ulx`), but only when there are no errors. The Results show a page of Cosm's own: the story file, or that there was none; the errors and warnings, each linked to its line; and all that Inform 6 printed.
- **Play** builds and plays the story in the Story tab, as for a project, but with no Skein to record into.
- **Documentation** lists the Inform 6 references Cosm comes with (installed beside it as `Inform6Documentation`, from `upstream/inform6-documentation`): the Inform 6 Programmer's Guide and a remix of the Inform Designer's Manual. It's a page of Cosm's own (`Inform6Docs/index.html`), and the books are served like the manuals, so their links, pictures and reading settings work. **All Documentation** beside the tabs goes back to the list. PunyInform's documentation is mostly PDF, which not every platform's web view shows, so the page links to it on GitHub instead, which opens in the web browser.
- **What isn't there:** the Index, Skein, Transcript, Tests and Extensions tabs, Release, Project Settings and the extensions list, all of which belong to an Inform project, are put away while a program is open.

Inform 6's switches and paths come from the program's own `!%` lines and from **IDE Settings** (below), which are given before the program, as on `inform6`'s command line. A program that includes a library other than the two Quiddity has needs its folder named there or in the program.

Checked by hand on Windows: a program with an error and warnings in it, marked as it opened and listed in the Results after a build; a program that includes another file, compiled to `.z5` and played.

Still to design: a project outline spanning every file (the headings tree as the compiler assembles it); renaming a chapter, or splitting one out into a file; checking the IE-0003 rules as you type; and searching across all of a project's files.

## Pages

The pages are served to the browser view by a small HTTP server on the loopback address (`PageServer`), rather than opened as local files, which each engine restricts in its own way. Every address begins with a random secret, so no other program can read the project through it. Each HTML page is rewritten as it's served:

- the apps' image addresses (`inform:/doc_images/...` and the like) are pointed at Inform's images on the server;
- Inform's own pages (the manuals, the Index, the Results and the extension pages) that have Inform's dark design get the colors that put it right where it's hard to read, as the VS Code extension gives them (`INFORM_DARK_FIXES` in `editors/vscode/src/common/pages.ts`): the manuals' banners dark gray, so their white arrows show, and so on;
- a script ahead of the page's own provides the apps' `window.Project`, whose calls (pasting an example into the source, installing an extension) come back to Cosm through the view's `invokeCSharpAction` bridge.

Links the browser can't follow are caught as navigation starts: `source:` opens the file at its line, `inform:/...html` opens the manuals there, and web links open in your browser.

To do: the older `inform:/docN.html` links and the `inform://Extensions/...` links (the extension's page viewer already handles both), and Back and Forward.

## Playing

**Play** (Ctrl+R, or Cmd+R on a Mac) builds the project and plays the story in the Story tab, from its start. The story runs inside Cosm, in a `PlaySession`. It's drawn by the VS Code extension's own play pane (`editors/vscode/media/play.js`, `play.css` and `mod.js`, copied beside Cosm), shown in a browser view from the page server, inside a page of Cosm's own (`Play/play.html`). That page gives the pane the colors and fonts VS Code would, plus a stand-in for VS Code's messaging, so the pane talks to Cosm (`Player`) in exactly the messages it exchanges with the extension: the session's pauses as the language server writes them, input, sizes, and pictures and sounds as they're asked for.

The original plan was to draw natively, through Ephemeris's `IGlkHost`. But the pane already does everything that would need: buffer and grid windows with Glk's styles, pictures inline and in the margins, graphics windows, hyperlinks, timers, and sound through the browser's Web Audio, with AIFF and MOD music decoded by the pane itself. Drawing natively would mean writing all of that again, and playing sound natively would need an audio library for each platform. One pane for both editors also keeps their play the same, so a fix in one reaches the other.

Cancel stops a story that runs on without asking for input. A story's saved games, transcripts and other files are kept beside the story file, in the project's Build folder, under a name the player is asked for. The pane's text is sized with the pages (see Settings) when a story starts.

Checked by hand on Windows (WebView2): a story with pictures and sounds played, commands typed, a game saved and restored, and a story that runs forever stopped. On Linux through WSLg (WebKitGTK): the same story started, with its picture and the input line. On a Mac with Apple silicon (WKWebView): a story built and played, including a PunyInform story for version 3 with its status line. Not yet checked there: sound, which WKWebView may hold back until the player first types or clicks in the story (which the pane allows for).

## The Skein

The Skein tab shows the project's Skein, just as the extension's Skein panel does: the tree of everything played, kept in the project's `Skein.skein` in the Inform apps' format. Play is recorded as it goes, with the story's clock and random numbers fixed, so a thread plays the same way every time. From there, a node can be:

- played to (its thread replayed, then play goes on);
- blessed, labeled, or marked as winning;
- edited, moved or copied by dragging, locked, or deleted.

You can also play every thread again at once (Play All, which Cancel stops), which shows which nodes now say something else, with what changed marked a word at a time.

The model is `Skein` in `Quiddity.Embedding`, a C# port of the extension's TypeScript model. The extension keeps its own, so it can edit its Skein without asking the language server at every step. The two are tested with the same Skein files (`editors/vscode/src/test/data/skeins`), each with the exact file each model must write for it, so they can't drift apart unnoticed. The pane is the extension's own (`media/skein.js` and `skein.css`), inside a page of Cosm's (`Skein/skein.html`) which, besides the colors and the messaging, draws the context menu VS Code would give each node, with the same commands.

The views of the pages stay in the window when another tab is chosen; they're only hidden. A browser view taken out of the window loses its page, and with it the story being played, or the Skein.

Checked by hand on Windows: play recorded as it went, the file written, a thread blessed, the context menu, Play All, Play to Here, a command edited through its dialog, and Play All then showing the edited node as differing, with what changed marked; and the story still shown after moving to other tabs and back.

## Tests

The Tests tab runs a project's tests, as the extension's Testing view (and the actions above each test in its source) do. Each "Test NAME with ..." sentence in `story.ni` (as it stands in the editor, saved or not) is a test, listed in the order of the source; double-click one to see its sentence.

**Run** (or **Run All**) builds the project with predictable random numbers and plays each test from the story's start, sending `test NAME` with the clock and random numbers fixed. It compares what the story printed with what's expected, kept in the project's `.materials/Tests/NAME.txt`, which is where the extension keeps it too, so the two share it. A test's first run records it. After that, a difference is judged turn by turn, as intest judges it, and the chosen test shows intest's report of each turn that differs, then what it printed. **Accept** makes the latest output the expected one, **Expected** opens the file, and **Play** plays the test in the Story tab, recording it in the Skein. Cancel stops a run. Finding, running and judging tests is `ProjectTests` in `Quiddity.Embedding`, which the `quiddity` command's `test` uses too, so the two find and judge tests alike.

Every build follows the project's `Settings.plist`, as the Inform apps do (its story format, and predictable random numbers if it asks for them), through `ProjectSettings` in `Quiddity.Embedding`, which the language server uses too. **Project Settings** changes them: the story format (Glulx, or the Z-machine's version 8), whether a release is bound into a Blorb, and predictable random numbers. `ProjectSettings.Save` writes them the way the apps keep them: it changes a setting where the file has it, adds one it lacks to its `IFOutputSettings` (as the Windows app writes them), and leaves the rest of the file (other settings the apps keep) as it is. Checked by hand on Windows: a project with no `Settings.plist` given one for the Z-machine with predictable random numbers, then built as `output.z8` with `-rng`.

Checked by hand on Windows: two tests listed from the source, both recorded on a first Run All, one made to differ by changing its expected file and then reported with intest's marks, and its output accepted.

## Transcript

The Transcript tab shows one thread of the Skein, the way the Inform apps' Transcript does: each turn from the story's opening to the end of the thread, with its command, what it said when last played, and what it's expected to say, side by side. A turn that says something else is marked, and what changed is marked a word at a time, as intest and the Skein mark it. (When intest sees no difference where the Skein does, as with a story's serial number, the reply is shown unmarked.) Each turn can be blessed, or played to; **Bless All** blesses every turn played, and **Previous** and **Next Difference** move between differing turns.

The thread shown is the one being played, unless you choose another with **Show in Transcript** from a node's menu in the Skein. It follows play as play goes past its end, and refreshes whenever the Skein changes.

Checked by hand on Windows: an empty thread before play, a thread shown from the Skein's menu after Play All with its differences marked, Next Difference, and a turn blessed (saved to the Skein, and no longer differing).

## Extensions

The Extensions tab shows the pages a build writes into the project's `.materials/Extensions/Reserved/Documentation`, just as the extension's Extensions view does: the extensions the project has and uses, and each one's documentation. Their buttons call the apps' `window.Project` (install, uninstall, modernise, confirm, open a file, and test), and Cosm answers through `CompilationContext`. A change is first reported, as a page shown in the tab, and only made when that page's button confirms it, as in the apps. An extension's testing page runs intest on its examples and cases (test, bless, rebless, curse) and shows intest's report. The reports are served from a folder of Cosm's own.

**Install Extension** and **Install Extension Folder** choose an `.i7x` (or a zip) or an `.i7xd` to install. The Index's links to an extension's documentation (`inform://Extensions/...`) open it in the tab, and a link to an example's page that a one-file extension's documentation never wrote goes to the page that does hold the example. A build refreshes the list, unless you're reading a report.

The Source panel lists, below the project's own files, the extensions a build can find, grouped by where it finds them: in the project's materials folder; in the legacy extensions area, if Cosm's settings use it; and Inform's built-in ones. An extension of one file (`.i7x`) opens in the editor as it is. One written as a folder (`.i7xd`, as the built-in ones are) lists the files of its `Source` folder, each opened on its own. Built-in extensions open read only. The list is refreshed when a project is opened, after a build, and after an extension is installed, uninstalled or modernised.

The Extensions heading's **New...** button begins a new extension in the project's materials folder, as `Extensions/Author/Title.i7x`, asking for its title and its author (offering, at first, the story's author, from its opening line). The title and the name are checked as upstream would read them: at most 51 characters each, usable as file names, and no "by" in the title, which would end it there. The file begins and ends with the sentences Inform requires (`Title by Author begins here.` and `Title ends here.`), with a bracketed note between them where its text goes, and a documentation section after, which shows how a story includes it. It opens right away, listed among the project's extensions, and the status line gives the sentence that includes it.

The legacy extensions area is the shared folder that Inform apps before 10.1 installed extensions into: `Documents\Inform` on Windows, `~/Library/Inform` on macOS, `~/Inform` on Linux. Inform 10 installs extensions into each project's materials folder instead, and so does Quiddity: it never installs into the legacy area. Cosm's settings can let builds use it, for authors whose extensions are still there. It's then given to the compiler as `-deprecated-external`, as the Windows app gives it, so a build that includes an extension from there carries upstream's warning recommending that it be moved into the project.

Checked by hand on Windows: the list of a project's extensions; an extension installed (asked, then confirmed) and listed after a build; an Index link to Basic Inform's documentation; an extension uninstalled through the list's own links (moved to the project's trash); and an `.i7xd` extension's cases tested from its testing page, with intest's report. The Source panel's list: a project's own `.i7x` opened for editing, a section of the Standard Rules opened read only, and the project built with its extension included. The legacy area was checked by test (`EmbeddingTests`) rather than by hand, since this machine has none. New Extension: a title with "by" in it refused with the reason, the story's author offered, the extension made and opened, and a story including it built.

## Release

**Release** builds the project the way the Inform apps release it: with `-release`, and never with predictable random numbers (the Windows app drops them too). When it's bound into a Blorb, as projects are unless their settings say otherwise, the release is copied where inblorb says (into the project's `.materials/Release`, with any website or other materials its release instructions ask for), or, if inblorb names no place, saved where you choose; and inblorb's report on the release is shown in the Results. When it's not bound into a Blorb, the story file alone is saved where you choose, as the Windows app does it. (The build still binds a Blorb, as Quiddity's builds with `-release` always do.) The save dialog starts in the project's `.materials` folder.

The report's cover picture, and any picture a page links as a local file (`file://`), is served to the page by Cosm, since a page served over HTTP can't load local files. Only pictures that exist are served that way.

Checked by hand on Windows: a release bound into a Blorb (copied to `Playground.materials/Release/Playground.gblorb`, its report shown with every picture), and one not, saved through the save dialog as the build's own story file.

## Cosm's Own Settings

Cosm's settings are kept between runs in `ide-settings.json` in your local application data (`%LOCALAPPDATA%\Quiddity` on Windows, `~/.local/share/Quiddity` on Linux, `~/Library/Application Support/Quiddity` on macOS).

- **The source text's font, size and letter spacing.** You choose them in IDE Settings, from every font installed on the system (each shown in its own face), or from two lists that fall back across platforms: a serif (the default, since the Inform apps show source text as prose) and a monospaced font. Ctrl (Cmd on a Mac) with + or - changes the size, and with 0 restores it. Letter spacing, from -1 to 5 in steps of a quarter, adds that much space between letters; 0, the default, keeps the font's own.
- **How the editor shows the text**, in IDE Settings' Editor section: the text cursor thin, normal (the default) or wide (1, 2 or 3 pixels); line numbers; wrapping long lines to the editor's width, or scrolling sideways instead (AvaloniaEdit wraps a whole file or none of it, so a table can't be left unwrapped on its own); indenting wrapped lines; folding Inform 7; and lining up the columns of its tables. All are on by default, and each change shows in the open files at once. Turning folding off unfolds everything.
- **The size of the pages** (the Results, the Index and the manuals), from 50% to 300%. The browser views don't offer a zoom of their own on every platform, so the page server sets CSS `zoom` on each page as it serves it, and narrows the page by as much (its width in `vw`, which the zoom enlarges again) so it still fits the view and its text rewraps, just as with a browser's zoom. Pages already shown are resized by script. A page that won't wrap (the manuals' contents heading, for one) is cut off, as it would be in a narrower view.
- **The window's place and size** are kept when it closes, along with whether it was maximized, and it opens there again. With none kept (the first time), or if that place is no longer on any screen (say, a screen was taken away), it opens centered on the main screen, at 1400 by 900 or nine tenths of a smaller screen. A window opened maximized gets the kept size when it's restored.
- **Where the panels go:** the source files on the left or the right; the editor and pages side by side or one above the other; and the pages after the editor (to its right, or below it) or before it. The window is laid out again as each is chosen.
- **What was opened last.** Cosm keeps the projects and programs opened most recently, the latest first (up to 8), which **Open... > Recent** lists. Started with nothing to open, it opens the latest again, unless **Reopen the last project or program when Cosm starts** is turned off in IDE Settings.
- **Inform 6's switches and paths**, for Inform 6 programs, written as on `inform6`'s command line (`-v8`). An `+include_path` here replaces the libraries Quiddity includes. Changing them checks the open program again.

The window carries Quiddity's icon, for now (`assets/quiddity-icon.png`), and on Windows the program does too (`assets/quiddity-icon.ico`, made from the PNG at 16 to 256 pixels).

## Distribution

Each release has a NativeAOT build of Cosm for each platform, beside the command-line tools, made by `tools/cosm/package.sh` in the form each system installs an application in (as Hexicon's releases do):

- **Windows:** an installer made with Inno Setup (`tools/cosm/cosm.iss`), which installs for the user alone, with no administrator rights needed.
- **macOS** (Apple silicon): a disk image holding `Cosm.app`, signed with a Developer ID and notarized (ad hoc signed when the release has no certificate). The program and its libraries are in `Contents/MacOS`, which can hold only code if the app is to be signed, and Inform's resources, the manuals' sources, the pages and the grammars are in `Contents/Resources`, where Cosm looks for them when they're not beside it (`Installed.cs`).
- **Linux:** a `.deb`, which names what Cosm loads as it runs (WebKitGTK 4.1 or 4.0, GTK 3, X11, and GStreamer's plugins for sound), and an archive of the same program for other distributions.

Each carries Inform's resources with the kits already compiled, taken from the command-line package for the same platform, so Cosm never writes to where it's installed; the manuals are made into your local application data instead. The release workflow installs each one as a user would and checks that the program starts (`cosm --version`).

The release signs the Windows installer with Azure Artifact Signing and the macOS app and disk image with a Developer ID, and has Apple notarize them (see the top of `.github/workflows/release.yml` and [USING.md](../../USING.md#signed-downloads)). A Homebrew cask could install the macOS app later.

## The Prototype

`cosm [PROJECT.inform | PROGRAM.inf] [--build | --play] [--page results|index|documentation|skein|transcript|tests|extensions]` opens a project and lists its files (with IE-0003 files under their headings). From there it edits them with TextMate coloring from the extension's grammars (AvaloniaEdit), builds with progress and cancellation, shows the Results (with a build's problems linked to their file and line), the Index and the manuals, plays the story, keeps its Skein, shows its Transcript, runs its tests, and manages its extensions. Enter indents Inform 7 as the VS Code extension's rules do: a tab more after a line ending in a colon, such as `When play begins:`, and a tab less after a line that's only indentation, so pressing Enter twice at the end of a rule steps out of it (`Inform7Indentation.cs`). Inform 7 text folds as in the VS Code extension: each heading (Volume, Book, Part, Chapter, Section) up to the next of its level or higher, and each indented block, such as a rule's body, under the line that opens it (`Inform7Folding.cs`); the markers beside the line numbers fold and unfold, in quiet grays for each theme (`CosmFold*` brushes in `App.axaml`). A table's columns are shown lined up (elastic tabstops, `TableColumns.cs`): a table is a paragraph whose first line begins with `Table`, each column is as wide as its widest cell that a tab follows, measured in the editor's own font, so a proportional font lines up too, and the first tab of each run between two cells is drawn as wide as it takes to reach the next column (a run counts as one separator, as Inform's lexer reads it, so tables lined up by hand with several tabs come out the same). The text keeps its tabs; only Cosm's showing of them changes, which VS Code can't do. A table wider than the editor still wraps, and its wrapped rows don't line up. Ctrl+1 to Ctrl+8 go to that open file and Ctrl+9 to the last (Cmd on a Mac), and Ctrl+Tab and Ctrl+Shift+Tab (or Ctrl+Page Down and Page Up) to the next and the one before. Ctrl+S saves, F5 or Ctrl+B builds, Ctrl+R plays, F12 goes to a definition, Ctrl+Space completes, and IDE Settings chooses the editor's font, size and letter spacing, how the editor shows the text, the size of the pages, and where the panels go.

Checked by hand on Windows (WebView2) and on Linux through WSLg (WebKitGTK): the editor, the files of a three-file project, a problem reported in an external file, and the Results, Index and manuals pages with their images and scripts. On Windows it also compiles with NativeAOT, without warnings, to a 45 MB program that behaves the same. On a Mac with Apple silicon (WKWebView): a new project built, its Index, the manuals and their links, the editor's fonts and sizes, the window's place kept, the Skein and the Transcript.
