# Cosm: Design Note

Status: early design, with a prototype in `src/Quiddity.Cosm` (`cosm`).

Cosm is Quiddity's IDE. The names come from Clive Barker's *Books of the Art*: Quiddity is the dream-sea beneath the world (here, the toolchain that does the deep work); Ephemeris is the island in it where dreamers glimpse the Great and Secret Show (the interpreter, where a story is played); and the Cosm is the waking world people live in (the application an author sits down at and works in).

## Purpose

Inform has two IDEs, the Windows app and the Mac app, each tied to its platform, and no maintained one for Linux. Quiddity already offers the whole toolchain as a library (`Quiddity.Embedding`) and a VS Code extension built on its language server. The IDE is for writers who want an application of its own: one download, nothing to set up, on Windows, macOS and Linux alike.

It is not a copy of the Inform apps. Their behavior is a guide to what writers expect (building, the Index, the manuals, the Skein, testing, extensions), but their layout is not binding, and in places it is better left behind.

## Decisions

- **Avalonia 12** for the user interface: C# like the rest of Quiddity, the same on all three platforms, and able to be compiled ahead of time with NativeAOT.
- **The toolchain runs in-process.** The IDE calls `Quiddity.Embedding` directly (`CompilationContext`, `PlaySession`, `TranscriptMatcher`), with no language server in between. It is the same API the NuGet package offers, so the IDE also exercises the public API.
- **Inform's own pages are shown in the system's browser engine**, through Avalonia's `NativeWebView` (MIT): WebView2 on Windows, WKWebView on macOS, WebKitGTK on Linux. The Results, the Index, the manuals and extension pages are HTML with scripts, written by upstream for a browser, and they are shown unchanged.
- **Everything else is native**: the source editor, the story being played, the Skein, testing.

## Layout

There are no two facing pages. The window has panels, each of which can be closed or resized:

| Panel | Holds |
|---|---|
| Source (left) | The project's source files, by the headings that name them |
| Editors (center) | Open source files, one tab each; the only panel that cannot be closed |
| Pages (right) | Results, Index, Documentation, Story, Skein, Transcript, Tests and Extensions |

The Source panel's two lists, the project's source files and its extensions, each fold away under their heading (Source, Extensions) and open again when it is clicked.

A build's problems are shown in the Results, as the compiler writes them, each linked to its line; there is no separate list of them. A build that fails with no problem in the source, as when a tool cannot run, shows the last lines it wrote in the Results instead.

Where the panels go is one of the IDE's settings (see below): the source list on the left or the right, the editors and pages side by side or one above the other, and the pages after the editors or before them. Every panel stays in one grid however it is placed, as a browser view taken out of the window loses its page; for the same reason panels are not dragged about freely.

Later questions: whether pages can move between panels or into windows of their own (a story beside the source and the Index below it, say); whether layouts are saved per project; and a focus mode with only the editor.

## Projects of Several Files

Inform's IE-0003 (implemented upstream, unreleased in the apps) lets a heading say that its text is in a file of its own:

```
Chapter 7 - Into the Woods (see "woods.i7")
```

The file is `Source/woods.i7` in the project's materials folder. It must open with the same heading, without the annotation, and hold only lower headings. Quiddity's compiler already supports it, since the port includes it. No IDE supports it yet.

The IDE treats a project as a set of files from the start:

- The Source panel lists `story.ni`, then each file a heading names, in order, with its heading (even if the file does not exist yet), then any other `.i7` file in the materials' Source folder.
- Opening a named file that does not exist begins it with the heading it must open with.
- The `source:` links of the Results (a problem's line) and the Index take you to the right file and line.
- **Open in Browser**, beside the tabs while the Index is shown, opens a copy of the Index in the web browser (`CompilationContext.WriteBrowserIndex`, as `quiddity-inbuild -browser-index` writes it, into the project's `.materials/Browser Index`), building the project first if it has no Index. Checked by hand on Windows: the button is shown only on the Index tab, and the copy is written and opened.

Still to design: following a `(see "...")` heading from the editor; a project outline spanning every file (the headings tree as the compiler assembles it); renaming or splitting a chapter out into a file; checking the IE-0003 rules as you type; and search across all of a project's files.

## Pages

The pages are served to the browser view by a small HTTP server on the loopback address (`PageServer`), rather than opened as local files, which each engine restricts differently. Every address begins with a random secret, so no other program can read the project through it. Each HTML page is rewritten as it is served:

- the apps' image addresses (`inform:/doc_images/...` and the like) are pointed at Inform's images on the server;
- a script ahead of the page's own provides the apps' `window.Project`, whose calls (pasting an example into the source, installing an extension) come to the IDE through the view's `invokeCSharpAction` bridge.

Links the browser cannot follow are caught as navigation starts: `source:` opens the file at its line, `inform:/...html` opens the manuals there, and web links open in the system browser.

To do: the older `inform:/docN.html` links and `inform://Extensions/...` links (the extension's page viewer already maps both), dark versions of the pages (as the extension does), and Back and Forward.

## Playing

**Play** (Ctrl+R, Cmd+R on a Mac) builds the project and plays the story in the Story tab, from its start. The story runs in the IDE, in a `PlaySession`; it is drawn by the VS Code extension's own play pane (`editors/vscode/media/play.js`, `play.css` and `mod.js`, copied beside the IDE), shown in a browser view from the page server, in a page of the IDE's own (`Play/play.html`). That page gives the pane the colors and fonts VS Code would, and a stand-in for VS Code's messaging, so that the pane talks to the IDE (`Player`) in the very messages it exchanges with the extension: the pauses of the session as the language server writes them, input, sizes, and pictures and sounds as they are asked for.

The plan was to draw natively through Ephemeris' `IGlkHost`. The pane does everything that would need: buffer and grid windows with Glk's styles, pictures inline and in the margins, graphics windows, hyperlinks, timers, and sound, through the browser's Web Audio, with AIFF and MOD music decoded by the pane itself. Native drawing would mean writing all of it again, and playing sound natively would need an audio library for each platform. One pane for both editors also keeps their play the same, and fixes in one reach the other.

Cancel stops a story that runs on without asking for input. A story's saved games, transcripts and other files are kept beside the story file, in the project's Build folder, under a name the player is asked for. The pane's text is sized with the pages (Settings), when a story starts.

Checked by hand on Windows (WebView2): a story with pictures and sounds played, commands typed, a game saved and restored, and a story that runs forever stopped. On Linux through WSLg (WebKitGTK): the same story started, with its picture and the input line. Not yet checked: macOS, where WKWebView may keep sound waiting until the player first types or clicks in the story, as the pane allows for.

## The Skein

The Skein tab shows the project's Skein, as the extension's Skein panel does: the tree of everything played, kept in the project's `Skein.skein` in the Inform apps' format. Play is recorded in it as it goes, with the story's clock and random numbers fixed, so that a thread plays the same way each time; a node can be played to (its thread replayed, then play goes on), blessed, labeled, marked as winning, edited, moved or copied by dragging, locked, or deleted, and every thread played again at once (Play All, which Cancel stops), showing which nodes now say something else, with what changed marked a word at a time.

The model is `Skein` in `Quiddity.Embedding`, a C# port of the extension's TypeScript model, which the extension keeps, so that it edits its Skein without asking the language server at each step. The two are tested with the same Skein files (`editors/vscode/src/test/data/skeins`), each with the exact file each must write for it, so they cannot drift apart unnoticed. The pane is the extension's own (`media/skein.js` and `skein.css`), in a page of the IDE's (`Skein/skein.html`) which, besides the colors and the messaging, draws the context menu VS Code would give each node, with the same commands.

The views of the pages stay in the window when another tab is chosen, only hidden: a browser view taken out of the window loses its page, and so the story being played, or the Skein.

Checked by hand on Windows: play recorded as it went, the file written, a thread blessed, the context menu, Play All, Play to Here, a command edited through its dialog, and Play All then showing the edited node as differing, with what changed marked; and the story still shown after moving to other tabs and back.

## Tests

The Tests tab runs a project's tests, as the extension's Testing view and the actions above each test in its source do. Each "Test NAME with ..." sentence in story.ni (as it stands in the editor, saved or not) is a test, listed in the order of the source; double-clicking one shows its sentence. Run (or Run All) builds the project with predictable random numbers and plays each test from the story's start, sending `test NAME` with the clock and random numbers fixed, and compares what it printed with the output expected of it, kept in the project's `.materials/Tests/NAME.txt`, where the extension keeps it, so the two share it. A test's first run records it; later, a difference is judged turn by turn as intest judges it, and the test chosen shows intest's report of each turn that differs, then what it printed. Accept makes the latest output what is expected; Expected opens the file; Play plays the test in the Story tab, recording it in the Skein. Cancel stops a run.

Every build now follows the project's `Settings.plist` as the Inform apps do (its story format, and predictable random numbers if it asks for them), through `ProjectSettings` in `Quiddity.Embedding`, which the language server uses too. Project Settings (beside Editor Settings) changes them: the story format (Glulx or the Z-machine, version 8), whether a release is bound into a Blorb, and predictable random numbers. `ProjectSettings.Save` writes them as the apps keep them, changing a setting where the file has it and adding one it lacks to its `IFOutputSettings`, as the Windows app writes them, and keeping the rest of the file (other settings the apps keep) as it is. Checked by hand on Windows: a project with no `Settings.plist` given one for the Z-machine with predictable random numbers, then built as `output.z8` with `-rng`.

Checked by hand on Windows: two tests listed from the source, both recorded on a first Run All, one made to differ by changing its expected file and then reported with intest's marks, and its output accepted.

## Transcript

The Transcript tab shows one thread of the Skein as the Inform apps' Transcript does: each turn from the story's opening to the end of the thread, with its command, what it said when last played and what it is expected to say, side by side. A turn that says something else is marked, and what changed is marked a word at a time, as intest and the Skein pane mark it (when intest sees no difference where the Skein does, as in a story's serial number, the reply is shown unmarked). Each turn can be blessed, or played to; Bless All blesses every turn played, and Previous and Next Difference go from one differing turn to the next. The thread shown is the one being played, unless another is chosen with Show in Transcript from a node's menu in the Skein; it follows play as play goes on past its end, and shows the Skein again whenever it changes.

Checked by hand on Windows: an empty thread before play, a thread shown from the Skein's menu after Play All with its differences marked, Next Difference, and a turn blessed (saved to the Skein, and no longer differing).

## Extensions

The Extensions tab shows the pages a build writes into the project's `.materials/Extensions/Reserved/Documentation`, as the extension's Extensions view does: the extensions the project has and uses, and each one's documentation. Their buttons call the apps' `window.Project` (install, uninstall, modernise, confirm, open a file, and test), which the IDE answers through `CompilationContext`: a change is first reported, as a page shown in the tab, and made only when that page's button confirms it, as in the apps; an extension's testing page runs intest on its examples and cases (test, bless, rebless, curse) and shows intest's report. The reports are served from a folder of the IDE's own. Install Extension and Install Extension Folder choose an `.i7x` (or a zip) or an `.i7xd` to install. The Index's links to an extension's documentation (`inform://Extensions/...`) open it in the tab, and a link to an example's page that a one-file extension's documentation never wrote goes to the page that holds the example. A build shows the list again, unless a report is being read.

The Source panel lists, below the project's own files, the extensions a build can find, where it finds them: those in the project's materials folder; those in the legacy extensions area, if the IDE's settings use it; and Inform's built-in ones. An extension of one file (`.i7x`) opens in the editor as it is; one written as a folder (`.i7xd`, as the built-in ones are) lists the files of its `Source` folder, each opened on its own. Built-in extensions open read only. The list is made again when a project is opened, after a build, and after an extension is installed, uninstalled or modernised.

The Extensions heading's New... button begins a new extension in the project's materials folder, as `Extensions/Author/Title.i7x`, asking for its title and its author (at first, the story's author, from its opening line). The title and the name are checked as upstream would read them: at most 51 characters each, usable as names of files, and no "by" in the title, which would end it. The file begins and ends with the sentences Inform requires (`Title by Author begins here.`, `Title ends here.`), with a bracketed note between them where its text goes and a documentation section after, which shows how a story includes it. It opens at once, listed in the project's extensions, and the status line gives the sentence that includes it.

The legacy extensions area is the shared folder that Inform apps before 10.1 installed extensions into: `Documents\Inform` on Windows, `~/Library/Inform` on macOS, `~/Inform` on Linux. Inform 10 installs extensions into each project's materials folder instead, and so does Quiddity: it never installs into the legacy area. The IDE's settings can let builds use it, for authors whose extensions are still there. It is then given to the compiler as `-deprecated-external`, as the Windows app gives it, so a build that includes an extension from there carries upstream's warning recommending that it be moved into the project.

Checked by hand on Windows: the list of a project's extensions, an extension installed (asked, then confirmed) and listed after a build, an Index link to Basic Inform's documentation, an extension uninstalled through the list's own links (moved to the project's trash), and an `.i7xd` extension's cases tested from its testing page, with intest's report. The Source panel's list: a project's own `.i7x` opened for editing, a section of the Standard Rules opened read only, and the project built with its extension included. The legacy area was checked by test (`EmbeddingTests`), not by hand, as this machine has none. New Extension: a title with "by" in it refused with the reason, the story's author offered, the extension made and opened, and a story including it built.

## Release

Release builds the project as the Inform apps release it (`-release`, and never with predictable random numbers, as the Windows app drops them). Bound into a Blorb, as projects are unless their settings say otherwise, the release is copied where inblorb says (into the project's `.materials/Release`, with any website or other materials its release instructions ask for), or, if inblorb names no place, saved where the author chooses; and inblorb's report on the release is shown in Results. Not bound into a Blorb, the story file alone is saved where the author chooses, as the Windows app saves it (the build still binds a Blorb, as Quiddity's builds with `-release` always do). The save dialog starts in the project's `.materials` folder. The report's cover picture, and any picture a page links as a local file (`file://`), is served to the page by the IDE, as a page served over HTTP cannot load local files; only pictures that exist are served so.

Checked by hand on Windows: a release bound into a Blorb (copied to `Playground.materials/Release/Playground.gblorb`, its report shown with every picture), and one not, saved through the save dialog as the build's own story file.

## The IDE's Own Settings

Kept between runs in `ide-settings.json` in the user's local application data (`%LOCALAPPDATA%\Quiddity` on Windows, `~/.local/share/Quiddity` on Linux, `~/Library/Application Support/Quiddity` on macOS). The source text's font and size, chosen in IDE Settings from every font installed on the system (each shown in its own face), or from two lists that fall back across platforms: a serif (the default, as the Inform apps show source text as prose) and a monospaced font. Ctrl (Cmd on a Mac) with + or - changes the size, and with 0 restores it.

IDE Settings also sets the size of the pages (the Results, the Index and the manuals), from 50% to 300%. The browser views offer no zoom of their own on every platform, so the page server sets CSS `zoom` on each page as it serves it, and narrows the page by as much (its width in `vw`, which the zoom enlarges again) so that it still fits the view and its text rewraps, as with a browser's zoom. Pages already shown are resized by script. A page which will not wrap (the manuals' contents heading, for one) is cut off as it would be in a narrower view.

The window's place and size are kept when it closes, and whether it was maximized, and it opens there again. With none kept (the first time), or if that place is no longer on any screen (a screen taken away), it opens centered on the main screen, at 1400 by 900 or nine tenths of a smaller screen. A window opened maximized is given the size kept when it is restored.

And it sets where the panels go: the source files on the left or the right; the editor and pages side by side or one above the other; and the pages after the editor (to its right, or below it) or before it. The window is laid out again as each is chosen.

The window carries Quiddity's icon, for now (`assets/quiddity-icon.png`); on Windows the program does too (`assets/quiddity-icon.ico`, made from the PNG at 16 to 256 pixels).

## Distribution

Each release has a NativeAOT build of Cosm for each platform beside the command-line tools, made by `tools/cosm/package.sh` as each system installs an application, as Hexicon's releases are: for Windows an installer made with Inno Setup (`tools/cosm/cosm.iss`), which installs for the user alone with no administrator rights; for macOS (Apple silicon) a disk image holding `Cosm.app`, with an ad hoc signature: the program and its libraries in `Contents/MacOS`, which may hold only code for the app to be signed, and Inform's resources, the manuals' sources, the pages and the grammars in `Contents/Resources`, where Cosm looks for them when they are not beside it (`Installed.cs`); for Linux a `.deb`, which names what Cosm loads as it runs (WebKitGTK 4.1 or 4.0, GTK 3, X11, and GStreamer's plugins for sound), and an archive of the same program for other distributions. Each carries Inform's resources with the kits already compiled, taken from the command-line package of the same platform, so Cosm writes nothing where it is installed: the manuals are made into the user's local application data. The release workflow installs each as a user would and checks that the program starts (`cosm --version`).

None is signed: Windows warns before the installer runs, and macOS refuses the app until it is allowed (see the README). Signing and notarizing for macOS needs an Apple Developer account. Open decision. A Homebrew cask could install the macOS app later.

## Prototype

`cosm [PROJECT.inform] [--build | --play] [--page results|index|documentation|skein|transcript|tests|extensions]` opens a project, lists its files (with IE-0003 files under their headings), edits them with TextMate coloring from the extension's grammars (AvaloniaEdit), builds with progress and cancellation, shows the Results (with a build's problems linked to their file and line), the Index and the manuals, plays the story, keeps its Skein and shows its Transcript, runs its tests, and manages its extensions. Ctrl+S saves; F5 or Ctrl+B builds; Ctrl+R plays; IDE Settings chooses the editor's font and size, the size of the pages and where the panels go.

Checked by hand on Windows (WebView2) and on Linux through WSLg (WebKitGTK): the editor, the files of a three-file project, a problem reported in an external file, and the Results, Index and manuals pages with their images and scripts. On Windows it also compiles with NativeAOT, without warnings, to a 45 MB program which behaves the same. Not yet checked: macOS (WKWebView).

## Open Questions

- macOS signing.
