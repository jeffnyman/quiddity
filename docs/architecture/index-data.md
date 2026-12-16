# The Index as Data

Design note, for review before I write any code as this gets pretty involved.

## Why

The Index is the compiler's account of a story: its kinds, things, actions, rules, phrases, scenes, tables and the rest, each with where it was made. Today that account exists only as HTML pages written for the Inform apps. A program that wants to know "what is the beaker?" or "where was the opening scene made?" has to read those pages.

Offering the same information as data would let:

- the language server answer **go to definition** and **hover**, which need exactly this: names, what they are, and where they were made;
- any program built on the library make its own view of a story, or ask questions the Index pages don't answer directly.

## Where the information comes from

The Index is not written from the compiler's internal state. The compiler first records everything the Index will need as metadata in the Inter tree, its intermediate representation of the story: one package per kind, instance, action, rule and so on, with keys such as `^name`, `^printed_name`, `^index_kind` and `^at` (the word number where it was defined). Then the index module, a separate stage of the pipeline (`src/Quiddity.Pipeline/Index`), reads only that tree and writes the pages. A word number becomes a file and line through the session's `WordLocation`, which is how each `source:` link is made.

So the data can be made the same way, in the same indexing session, from the same reads of the same tree. That has three consequences:

- **Nothing changes in any output.** The compiler, the tree and the HTML are untouched; the data is read beside them. Parity is not at risk.
- **The data agrees with the Index.** It is what the pages show, read from the same place.
- **It can be checked without new reference outputs.** For every story in the index test cases, each place in the story's source should be the target of one of the HTML Index's `source:` links. That is a strong test that costs no WSL captures. (One exception, found in the corpus: the pages don't link every rule. In one case an "Every turn:" rule has no link, in the reference as here, so a rule's place is checked by finding the rule's preamble on that line instead.)

## The shape

A single object on the build's result, `CompilationResult.IndexData` (null when the index is turned off, as `Index` is now), holding plain immutable records in the `Quiddity` namespace, so the library adds no new types from the ported modules to its public surface:

```csharp
public sealed record StoryIndex(
    int Version,
    IReadOnlyList<IndexedKind> Kinds,
    IReadOnlyList<IndexedInstance> Instances,     // things, rooms, and values of kinds like colour
    IReadOnlyList<IndexedAction> Actions,
    IReadOnlyList<IndexedRulebook> Rulebooks,     // each with its rules, in order
    IReadOnlyList<IndexedRule> Rules,
    IReadOnlyList<IndexedPhrase> Phrases,         // as the Phrasebook shows them: "polish (thing) carefully"
    IReadOnlyList<IndexedScene> Scenes,           // each with its named ends
    IReadOnlyList<IndexedTable> Tables,
    IReadOnlyList<IndexedVariable> Variables,
    IReadOnlyList<IndexedProperty> Properties,    // the Index gives no place for these
    IReadOnlyList<IndexedRelation> Relations,
    IReadOnlyList<IndexedTerm> Lexicon);          // every name, adjective and verb, as the Index's lexicon lists them

public sealed record IndexedPlace(string File, int Line);   // Place is null for what Inform's own extensions make

public sealed record IndexedKind(string Name, string? Plural, string? Superkind, IndexedPlace? Place) : IIndexedItem;
public sealed record IndexedInstance(string Name, string? Kind, string? Within, IndexedPlace? Place) : IIndexedItem;
// ... and so on, one small record per category (src/Quiddity.Embedding/StoryIndex.cs)
```

Every record has a `Name` and a `Place` (the interface `IIndexedItem`, and `StoryIndex.Items` lists them all), so a caller that only wants "what is defined where" can treat them alike, and that is all go to definition needs. The other fields are what the Index shows about each, not everything the compiler knows.

Phrases are the one category not read from metadata of their own: the compiler stores each Phrasebook entry as the HTML the page shows, so a phrase's text is that entry's text, and its place is the line of its `source:` link. (Giving the entries metadata of their own would change the Inter tree, which is compared with the reference's.)

The data is written as `Index/index.json` beside the pages, so a program outside .NET has it too, and the library reads the records from that file. (Upstream writes no such file; it is listed in CHANGES-FROM-UPSTREAM.md, and it reaches no compared output.)

## How the language server would use it

After each build the server keeps the project's `StoryIndex`. Then:

- **Go to definition:** for the words around the cursor, find the longest name in the lexicon that matches them, and go to its `Place`. Inform names are several words long ("the old oak tree"), so matching is by the longest run of words that names something, not by single identifiers.
- **Hover:** for the same match, show what it is: "a container, in the Kitchen, made at story.ni line 12".
- **Completion**, later: offer the names in the lexicon.

The limit to state plainly: this gives **definitions**, not **references**. The data says where the beaker was made, not that a particular "it" on line 40 means the beaker, and the matching is by text. That covers most of what writers want from go to definition and hover. Knowing what each use means would need the compiler to record its parse of every sentence, which is a much bigger change, and not proposed here.

## Steps

1. A reader in the indexing session that writes `Index/index.json`, for kinds, instances, actions, rulebooks and rules. Tests: the corpus check above, in the index test cases.
2. The rest of the categories, and the records on `CompilationResult.IndexData`, read from that file.
3. The language server: go to definition and hover (done), then completion (done). The VS Code extension, and other editors such as Neovim, get them through the server. Cosm doesn't use the server. It has the same lookup from the library, `StoryDefinitions` (done).
4. The map (done): `map` in `index.json`, and `StoryIndex.Map` in the library. See "The Map" below.
5. A page in the Index for browsers that explores the data (done): `Explore.html` in `Browser Index`. See "Exploring It in a Browser" below.
6. Sections from extensions (done): `extensions` in `index.json`, `StoryIndex.Extensions` in the library, and on the Explore page. See "Sections from Extensions" below.

Each step is its own PR.

## The Map

The map is what the World page draws: each room with its region, its place on the grid the page lays the map out on, its color there, and its exits.

- **Where it comes from.** The index module works out a grid position for every room (`SpatialMap`) and a color (`HtmlMap`) when it writes the World page. The data reads them afterward, so it gets the layout the page shows, not a layout of its own. A story whose pages draw no map (one with no rooms) has `"map": null`.
- **Positions.** Each room has `x` (increasing to the east), `y` (to the north) and `z` (up). Only the differences between rooms mean anything. The grid follows the directions where it can, but it can't always: a room can be placed away from where its exits lead, and directions a story makes up are placed as if they were others, just as the page notes.
- **Exits.** Each exit is a direction, the room it leads to, the door on the way (if there is one), and where it was made. They're read with the same routine that writes the room's details on the World page, so a door with nothing beyond it has a door but no room. Whether the way back leads back is left for the reader to work out from the other room's exits, where the page says it in words ("but south from the Cave is nowhere").
- **Colors.** A room's color is its region's, or one the source gives with Inform's map hints, or light grey, written as HTML writes it (`#D3D3D3`).
- **Checking it.** The index test cases check the map against the World page of every story in them: the rooms of the page's map, drawn level by level from the top, each row from north to south and from west to east, must be the data's rooms in that order of their positions, with the same colors; and each room's details must list exactly the data's exits, worded as the page words them. Every exit's place must be the target of one of the page's `source:` links, like every other place.

The map adds one field at the end of the file and one optional parameter to `StoryIndex`, so the file's version stays 1, and files written before it still read (with no map).

## Exploring It in a Browser

The Index for browsers (`quiddity-inbuild -browser-index`, and everything that writes the same copy) gains a page of its own, `Explore.html`, linked from the bar at the top of every page, when the project's Index has `index.json`.

- **What it shows.** A search box over everything, and a section for each category, in the order of the Index's pages, each entry saying what it is and linking to its line in the copy's source pages. Rulebooks open to show their rules in order, and scenes their ends. By default only what the story made is listed (entries with a place, or holding one that has), and a checkbox adds what Inform's own extensions make. The Index gives properties no place, so they're only listed with Inform's own, and the page says so.
- **The map.** Each level is drawn from the top, rooms on the grid the World page uses, in their colors, with lines for the ways between rooms on the same level (dashed through a door) and marks for ways up and down. The start room has a heavier border. Choosing a room shows its region, where it was made, and its exits, each linked to its source; search marks the rooms it finds.
- **How it's built.** Plain HTML, CSS and JavaScript, with no build step and nothing fetched from the web. The data is held in the page itself (a browser won't read a file beside a page opened from the disk), with each place turned into the file's name, the line, and a link to the line, or no link if the file isn't there. The script and style are written beside the page, from the program.
- **Checking it.** The Browser Index tests check that the page is written, and linked, only when there's data; that its places link to lines the source pages have; and that nothing in the data can end the script it's held in. How it looks was checked by eye, in headless Edge, in light and dark themes.

## Sections from Extensions

Upstream's Index has a fixed layout: `Internal/Miscellany/Standard.indext` lists the elements of each page by a two-letter code, and each element is code in the index module. An extension can't add one. Quiddity lets an extension add sections to the Index as data instead, and so to the Explore page, while Inform's own pages stay exactly as Inform writes them (the user's decision, 2026-12-16).

- **Where they're declared.** In a directory extension's `Materials/Data/index-sections.json`. Upstream checks what's in an extension's `Materials` and rejects a folder it doesn't know (`Index` was the first idea, and Inform refused it), but it allows `Data` and doesn't check what's in it. Data files only go into a release when the story names them. Single-file extensions (`.i7x`) have no `Materials`, so they can't take part.
- **What they can show.** Lists made from the data, declared in the file, not HTML or code: `instancesOf` a kind (and kinds of it), `kindsOf` a kind, everything `madeHere` (an entry whose place is in the extension's folder, optionally in one `category`), or one entry by `category` and `name`. Each section has a `title`, an optional `about`, and its `show` list. The file may have comments and trailing commas.
- **When they're worked out.** As the compiler writes `index.json`, against the data it has just written: the compiler hook (`CompilerHooks`) finds the directory extensions the story read, and `IndexData.Write` resolves their declarations. Each extension's part has its name, the file, its sections (each entry the category, its place in that category's list, and its name), and its `problems`, which say what couldn't be made of the declaration. Nothing in a declaration can make a compilation fail, and a story whose extensions declare nothing has no `extensions` field, so its `index.json` is as before.
- **Reading them.** The library's `StoryIndex.Extensions` holds them, and `StoryIndex.ItemOf` gives the item an entry names. The Explore page shows them first, under each extension's name, with all their entries (they're there because the extension asked for them), followed by the problems if there are any.
- **Checking it.** `EmbeddingTests.ExtensionsAddSectionsToTheIndexAsData` compiles a project with a directory extension that declares sections, some of them wrong on purpose. None of the corpus's extensions declare sections, so the index test cases go on checking `index.json` as before, and it has no `extensions` field.

## Decisions

1. **Scope:** the categories above, which are what the Index's pages cover, apart from the figures and sounds, the commands and the "innards" (the low-level list of kits and settings). The map (rooms and their exits) was the obvious later addition, and is now in (step 4).
2. **Stability:** once other programs use these records, changing them breaks those programs. So they are marked experimental at first (.NET's `[Experimental]` attribute makes the compiler warn anyone who uses them), and that mark is dropped once the language server has used them for a while.
3. **`index.json`:** written, beside the pages in the project's `Index` folder. It's small extra work and makes the data available outside .NET, at the cost of one more file there that upstream doesn't write.
