# The `quiddity` Command

Design note. The questions it ended with are settled (see the end), and this is what was built.

## Why

Someone who installs Quiddity and types `quiddity` gets nothing: releases ship `quiddity-inbuild` and `quiddity-lsp`, and the program called `quiddity` in this repository is the compiler on its own (upstream's `inform7`), which isn't shipped. Its flags are upstream's, which are fine for scripts but not for people: making a story takes `quiddity-inbuild -build -project Hello.inform`.

`quiddity` should be the front door: a short verb for each thing an author does, built on the same library Cosm and the language server use. It adds one thing that can't be done from the command line now, which is playing a story.

## The shape

```
quiddity <verb> [target] [options]
quiddity -<upstream flag> ...      (the compiler, exactly as today)
```

- **Verbs** don't start with a dash. Options are long, GNU style (`--format glulx`), which keeps them apart from upstream's single-dash flags.
- **Upstream stays.** If the first argument starts with a dash, `quiddity` is the compiler, unchanged: `quiddity -internal ... -source story.txt -o auto.inf` works as it does now, so the tests, the capture scripts and anyone following upstream's instructions are unaffected.
- **The target** is an Inform 7 project (`Hello.inform`, or its `.materials` folder, or any folder inside the project) or an Inform 6 program (`Cave.inf`). With no target, it's the project the current folder is in, or the only `.inform` project in the current folder. If that's ambiguous, `quiddity` says so and lists them, rather than guessing.
- **Project settings** come from `Settings.plist`, as in Cosm and VS Code: the story format, Blorb on release, and predictable randomness. Options change them for one run only; nothing is saved.
- **Exit codes:** 0 success, 1 the story has problems (or a test differs), 2 the command was wrong (unknown verb, missing target), 3 something failed that isn't the story's fault (a file that can't be read, say).
- **Output:** problems are printed one to a line, as compilers commonly print them, with the file given from the current folder: `Story.inform/Source/story.ni:6: problem PM_KindAsName: ...`, which editors and terminals can follow. Progress goes to stderr, and only when stderr is a terminal, so scripts that capture output see only results. `--verbose` prints everything the tools printed.
- `quiddity help`, `quiddity help <verb>`, `quiddity --help` and `quiddity --version` do what they say.

## The verbs

### `new`

```
quiddity new Hello[.inform] [--author "Name"]
quiddity new Cave.inf [--library standard|punyinform] [--author "Name"]
```

Makes an Inform 7 project (`Story.CreateProject`, as Cosm's New... does) or an Inform 6 program (`Inform6Libraries.NewProgram`), plain or using one of the bundled libraries. The name is the story's title, and the project or program is named after it, as Cosm names them. Refuses to overwrite anything that exists.

### `build`

```
quiddity build [target] [--format glulx|zmachine] [--rng] [--verbose]
quiddity build Cave.inf [--verbose] [-- <Inform 6 switches>]
```

Compiles a project to its story file in `Build`, as Cosm's Build button does, and prints where it went. `--format` and `--rng` override `Settings.plist` for this run. The Index is written, as a build always writes it.

For an Inform 6 program, builds the story file beside it (`BuildInform6`). Anything after `--` goes to Inform 6 as its own switches, such as `-- -v3` or `-- -G`, so its whole range of options stays available without `quiddity` having to name them.

### `release`

```
quiddity release [target] [--format glulx|zmachine] [--verbose]
```

Builds for release (no predictable randomness), as Cosm's Release button: the Blorb and whatever the source's release instructions ask for go into the project's `Release` folder in `.materials`. If the project doesn't make a Blorb, the story file goes there instead. Projects only.

### `play`

```
quiddity play [target | story file] [--seed N] [--transcript FILE] [--width N] [--no-status] [-- <Inform 6 switches>]
```

Plays a story in the terminal, with Ephemeris. The target can be a project or an Inform 6 program, which is built first, as Cosm's Play button builds first, or any Glulx or Z-machine story file or Blorb (`.ulx`, `.gblorb`, `.z3`, `.z5`, `.z8`, `.zblorb`).

- Text is written as plain lines, wrapped to the terminal's width, or `--width`. The status line is shown as a line of its own whenever it changes, after the command that changed it, in reverse video when the output is a terminal (and `NO_COLOR` isn't set). `--no-status` leaves it out.
- Interpreter warnings are shown in brackets, as Cosm and VS Code show them.
- Line input is read a line at a time. When the story waits for a key, one key is read without Enter.
- Save and restore ask for a file name, offering the story's default.
- Pictures, sounds and graphics windows can't be shown in a terminal: the first time a story uses one, a single line says so, and play carries on. Timed events aren't run. A story that waits only for a click or a hyperlink ends the session, saying why.
- `--seed` makes the randomness repeatable. `--transcript` writes the whole session, commands included, to a file.
- Input can be piped (`quiddity play Hello.inform < commands.txt`), which runs the commands and stops at end of input. That makes a quick way to try a walkthrough. Piped, a command is shown as the story echoes it; typed, it's already on the screen, so the echo is left out. When the story waits for a key, a piped line gives its first character, or Return if it's empty.

### `test`

```
quiddity test [target] [NAME ...] [--accept] [--list]
```

The first argument is the target if it names something that exists (or a `.inform` project); otherwise all the arguments are tests' names.

Runs the project's tests, the ones made by `Test NAME with "..."` sentences, exactly as Cosm's Tests tab and VS Code's Testing view do: built with predictable randomness, played with a fixed clock and seed, and compared with the expected output in `.materials/Tests/NAME.txt`, which all three share. Prints one line per test (passed, differs, or no expected output yet) and, for each difference, intest's report of where. Exits 1 if any test differs.

- `NAME ...` runs only those tests. `--list` lists them without running anything.
- `--accept` makes each test's latest output its expected output.

Finding, running and judging a project's tests moved from Cosm's `TestsPane` into the library, as `ProjectTests`, as `ProjectSettings` did, so Cosm and the command share them. The extension keeps its own copy, in TypeScript, which finds and judges tests the same way.

### `check`

```
quiddity check [target] [-- <Inform 6 switches>]
```

Reports problems without making a story file: for a project, a compile without the Inform 6 stage; for an Inform 6 program, `CheckInform6`. This is what an editor gets from the language server, for the command line and for scripts. Exits 1 if there are problems.

### `extension`

```
quiddity extension install EXTENSION [target] [--yes]
quiddity extension uninstall EXTENSION [target] [--yes]
quiddity extension modernize EXTENSION [target] [--yes]
quiddity extension test EXTENSION [CASE] [--bless | --rebless | --curse]
```

What Cosm's Extensions tab does. `install`, `uninstall` and `modernize` work as the apps do, in two steps (`InstallExtension`, `UninstallExtension`, `ModerniseExtension`): first unconfirmed, printing the installer's report as text, then, if the author answers `y` to the question its button would have asked (`Install Locksmith to 'Vault'? [y/N]`), confirmed, printing what was done. `--yes` goes ahead without asking, printing only what was done; with input piped and no `--yes`, nothing is changed. An installed extension is given by its path or its name, `"Locksmith by Emily Short"` or `"Emily Short/Locksmith"`, found in the project's materials folder (whatever version its file name carries).

`test` runs intest on an `.i7xd` extension's examples and test cases (`TestExtension`), all of them or one, or blesses, reblesses or curses them, and prints intest's report as text: one line per case, and for a transcript that differs, the turn, with the words expected marked `[-like this-]` and those printed instead `{+like this+}`, as wdiff marks them. It exits 1 if any case failed, though intest itself counts a run of failing cases as a success.

The reports are the HTML pages the apps show, turned into text: links to files show their paths, and paste buttons, which only an app can answer, are left out.

### `index`

```
quiddity index --browser [target] [--no-open]
```

Writes the copy of a built project's Index for a web browser into `Browser Index` in its materials folder (`WriteBrowserIndex`), as `quiddity-inbuild -browser-index` does, and opens it in the browser. `--browser` is required, leaving room for other forms of the Index.

### `docs`

```
quiddity docs [--no-open]
```

Opens the manuals in a web browser: the manuals for browsers, the copy the browser Index links to (`MakeBrowserManuals`), made the first time and kept in the user's local application data. The manuals' sources come from `Resources` beside `quiddity`, as the language server's do.

## Later

- `quiddity lsp`, if editors were one day to run the language server through `quiddity`. For now `quiddity-lsp` ships beside it, and editors find it there.

## What changes

- The command is a new project, `src/Quiddity.Command`, whose program is `quiddity`. Without a verb, it runs the compiler as before. The compiler's entry point stays in `src/Quiddity.Cli`, now a library (`Quiddity.Cli.dll`), since the library and `quiddity-inbuild` run it in-process, and the command needs the library. The library gains `ProjectTests`.
- Releases add `quiddity` beside `quiddity-inbuild` and `quiddity-lsp` (`tools/package.sh` and its smoke tests). That's a third NativeAOT program of several tens of megabytes in each download. Later, `quiddity-inbuild` could become a small launcher calling into `quiddity`, but not to begin with.
- The Homebrew formula links `quiddity` too.
- README, USING and STATUS describe it, with `quiddity build` and `quiddity play` as the first thing to try. `quiddity-inbuild` stays documented for upstream-style use.
- Tests (`CommandTests`): each verb is run against a small project and an Inform 6 program, in a folder of its own, and `play` against piped commands, checking what's shown and the transcript. The command takes its folder, input and base options as parameters, so the tests can run side by side.
- The release workflow's smoke test builds and plays a project with the packaged `quiddity`, and checks it's the compiler when given upstream's flags.

## Decisions

1. **Upstream compatibility.** `quiddity` keeps the compiler's upstream flags: given a first argument that begins with a dash, it's the compiler.
2. **Default target.** The project the current folder is in, or the only project in it, as above.
3. **`play` builds first**, always, as Cosm's Play button does: a build takes a couple of seconds, and the story played is then always the source as it stands, extensions and settings included.
4. **All six verbs** are in the first version.
