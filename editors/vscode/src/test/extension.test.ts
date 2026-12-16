import * as assert from "assert";
import * as fs from "node:fs";
import * as os from "node:os";
import * as path from "node:path";
import * as vscode from "vscode";
import { describe, it, before, after } from "mocha";
import { findProgram } from "../common/program";
import type { QuiddityApi } from "../extension";

const EXTENSION = "jeffnyman.quiddity";

/** Waits until a test passes, or the time is up. */
async function until<T>(
  what: string,
  test: () => T | undefined,
  seconds = 120,
): Promise<T> {
  const deadline = Date.now() + seconds * 1000;
  for (;;) {
    const value = test();
    if (value !== undefined) {
      return value;
    }
    if (Date.now() > deadline) {
      throw new Error(`Gave up waiting for ${what}`);
    }
    await new Promise((resolve) => setTimeout(resolve, 200));
  }
}

async function symbolsOf(
  uri: vscode.Uri,
): Promise<vscode.DocumentSymbol[] | undefined> {
  return vscode.commands.executeCommand<vscode.DocumentSymbol[]>(
    "vscode.executeDocumentSymbolProvider",
    uri,
  );
}

describe("The Quiddity extension", () => {
  let scratch: string;
  let api: QuiddityApi;

  before(async () => {
    scratch = fs.mkdtempSync(path.join(os.tmpdir(), "quiddity-vscode-"));
    api = (await vscode.extensions
      .getExtension<QuiddityApi>(EXTENSION)
      ?.activate())!;
  });

  after(() => {
    fs.rmSync(scratch, { recursive: true, force: true });
  });

  it("knows Inform 7, Inform 6 and Preform files", async () => {
    const samples = vscode.workspace.workspaceFolders![0].uri;
    const languages: [string, string][] = [
      ["sample.ni", "inform7"],
      ["sample.i7x", "inform7extension"],
      ["sample.inf", "inform6"],
      ["sample.i6t", "inform6template"],
      ["sample.preform", "preform"],
    ];
    for (const [file, language] of languages) {
      const document = await vscode.workspace.openTextDocument(
        vscode.Uri.joinPath(samples, file),
      );
      assert.strictEqual(document.languageId, language, file);
    }
  });

  it("sets the editor's defaults for each language", () => {
    const of = (language: string) =>
      vscode.workspace.getConfiguration("editor", { languageId: language });
    for (const language of ["inform7", "inform7extension"]) {
      // Inform 7 rules are indented with tabs
      assert.strictEqual(of(language).get("insertSpaces"), false, language);
      assert.strictEqual(of(language).get("tabSize"), 2, language);
    }
    for (const language of [
      "inform7",
      "inform7extension",
      "inform6",
      "inform6template",
    ]) {
      assert.strictEqual(
        of(language).get("wordWrap"),
        "wordWrapColumn",
        language,
      );
      assert.strictEqual(of(language).get("wordWrapColumn"), 80, language);
      assert.deepStrictEqual(
        of(language).get("quickSuggestions"),
        { other: "off", comments: "off", strings: "off" },
        language,
      );
    }
  });

  it("outlines Inform 6", async () => {
    const samples = vscode.workspace.workspaceFolders![0].uri;
    const symbols = await symbolsOf(vscode.Uri.joinPath(samples, "sample.inf"));
    assert.ok(symbols && symbols.length > 0, "an outline of sample.inf");
  });

  it("shows the compiler's problems, and the outline, from quiddity-lsp", async function () {
    if (!findProgram()) {
      // Built by the continuous integration before these tests are run
      this.skip();
    }
    const file = path.join(scratch, "lab.ni");
    fs.writeFileSync(
      file,
      '"Lab" by "Tester"\n\nChapter 1 - The Lab\n\nThe Lab is a room.\nThe Lab is a door.\n\n' +
        'Instead of jumping:\n\tsay "Not here."\n',
    );
    const uri = vscode.Uri.file(file);
    const document = await vscode.workspace.openTextDocument(uri);
    await vscode.window.showTextDocument(document);

    const problem = await until("the problem", () => {
      const found = vscode.languages.getDiagnostics(uri);
      return found.length > 0 ? found : undefined;
    });
    assert.strictEqual(problem.length, 1);
    assert.strictEqual(problem[0].code, "PM_KindsIncompatible");
    assert.strictEqual(problem[0].range.start.line, 5);
    assert.strictEqual(problem[0].severity, vscode.DiagnosticSeverity.Error);

    const symbols = await symbolsOf(uri);
    const chapter = symbols?.find((s) => s.name === "Chapter 1 - The Lab");
    assert.ok(chapter, "the chapter in the outline");
    assert.deepStrictEqual(
      chapter.children.map((c) => [c.name, c.kind]),
      [["Instead of jumping", vscode.SymbolKind.Event]],
    );

    // Fixing the text clears the problem, without saving it
    const editor = vscode.window.activeTextEditor!;
    await editor.edit((e) => e.delete(new vscode.Range(5, 0, 6, 0)));
    await until("the problem to clear", () =>
      vscode.languages.getDiagnostics(uri).length === 0 ? true : undefined,
    );
    await vscode.commands.executeCommand(
      "workbench.action.revertAndCloseActiveEditor",
    );
  });

  it("shows Inform 6's errors and definitions, keeping its own Inform 6 outline", async function () {
    if (!findProgram()) {
      this.skip();
    }
    const file = path.join(scratch, "hello.inf");
    fs.writeFileSync(
      file,
      '[ Main;\n    print "Hello.^";\n    Greet();\n];\n\n[ Greet;\n    print 1 +;\n];\n',
    );
    const uri = vscode.Uri.file(file);
    const document = await vscode.workspace.openTextDocument(uri);
    await vscode.window.showTextDocument(document);

    const error = await until("the error", () => {
      const found = vscode.languages.getDiagnostics(uri);
      return found.length > 0 ? found : undefined;
    });
    assert.strictEqual(error.length, 1);
    assert.strictEqual(error[0].message, 'Missing operand for "+"');
    assert.strictEqual(error[0].source, "Inform 6");
    assert.strictEqual(error[0].range.start.line, 6);

    // The outline is the extension's, not the server's outline of Inform 7
    const symbols = await symbolsOf(uri);
    assert.deepStrictEqual(
      symbols?.map((s) => s.name),
      ["Main", "Greet"],
    );

    // Fixing the text clears the error, without saving it
    const editor = vscode.window.activeTextEditor!;
    await editor.edit((e) =>
      e.replace(new vscode.Range(6, 4, 6, 14), "print 1 + 2;"),
    );
    await until("the error to clear", () =>
      vscode.languages.getDiagnostics(uri).length === 0 ? true : undefined,
    );

    // The routine called goes to where it is defined, and says what it is
    const greet = new vscode.Position(2, 6);
    const definitions = await vscode.commands.executeCommand<
      (vscode.Location | vscode.LocationLink)[]
    >("vscode.executeDefinitionProvider", uri, greet);
    assert.strictEqual(definitions.length, 1);
    const target = definitions[0];
    assert.strictEqual(
      ("targetRange" in target ? target.targetRange : target.range).start.line,
      5,
    );
    const hovers = await vscode.commands.executeCommand<vscode.Hover[]>(
      "vscode.executeHoverProvider",
      uri,
      greet,
    );
    const said = hovers
      .flatMap((h) => h.contents)
      .map((c) => (typeof c === "string" ? c : c.value))
      .join("\n");
    assert.ok(said.includes("**Greet**: a routine"), said);
    await vscode.commands.executeCommand(
      "workbench.action.revertAndCloseActiveEditor",
    );
  });

  it("builds a project, writing its story file and Index", async function () {
    if (!findProgram()) {
      this.skip();
    }
    const samples = vscode.workspace.workspaceFolders![0].uri.fsPath;
    const project = path.join(samples, "Sampler.inform");
    const result = await api.build(false, vscode.Uri.file(project));
    assert.ok(result, "a result from the server");
    assert.ok(result.succeeded, result.output);
    assert.strictEqual(
      result.storyFile,
      path.join(project, "Build", "output.ulx"),
    );
    assert.ok(fs.existsSync(result.storyFile!));
    assert.ok(fs.existsSync(path.join(project, "Index", "Welcome.html")));
  });

  it("makes the manuals, and opens them", async function () {
    if (!findProgram()) {
      this.skip();
    }
    const docs = await api.documentation();
    assert.ok(docs, "the manuals");
    assert.ok(fs.existsSync(path.join(docs.root, "WI_1_1.html")));
    // The manuals open at their contents
    assert.ok(fs.existsSync(path.join(docs.root, "index.html")));
    assert.ok(fs.existsSync(path.join(docs.imagery, "doc_images")));
    await vscode.commands.executeCommand("quiddity.openDocumentation");
    await until("the documentation panel", () =>
      vscode.window.tabGroups.all
        .flatMap((g) => g.tabs)
        .find(
          (t) =>
            t.label === "Inform Documentation" ||
            t.label.startsWith("Writing with Inform"),
        ),
    );
  });

  it("installs an extension in two steps, and uninstalls it", async function () {
    if (!findProgram()) {
      this.skip();
    }
    const samples = vscode.workspace.workspaceFolders![0].uri.fsPath;
    const locksmith = path.resolve(
      samples,
      "..",
      "..",
      "..",
      "tests",
      "GoldenMaster",
      "inform7",
      "Extensions",
      "Emily Short",
      "Locksmith.i7x",
    );
    const project = path.join(scratch, "Lab.inform");
    fs.mkdirSync(path.join(project, "Source"), { recursive: true });
    fs.writeFileSync(
      path.join(project, "Source", "story.ni"),
      "The Lab is a room.\n",
    );
    const installed = path.join(
      scratch,
      "Lab.materials",
      "Extensions",
      "Emily Short",
      "Locksmith-v14.i7x",
    );

    const asked = await api.changeExtension(project, "install", locksmith);
    assert.ok(asked?.succeeded, asked?.output);
    assert.match(asked.report ?? "", /confirmAction\(\)/);
    assert.ok(!fs.existsSync(installed));
    await until("the extensions panel", () =>
      vscode.window.tabGroups.all
        .flatMap((g) => g.tabs)
        .find((t) => /Locksmith/.test(t.label)),
    );

    const done = await api.changeExtension(project, "install", locksmith, true);
    assert.ok(done?.succeeded, done?.output);
    assert.ok(fs.existsSync(installed));
    const removed = await api.changeExtension(
      project,
      "uninstall",
      installed,
      true,
    );
    assert.ok(removed?.succeeded, removed?.output);
    assert.ok(!fs.existsSync(installed));
  });

  it("tests and blesses an extension's cases from its testing page", async function () {
    if (!findProgram()) {
      this.skip();
    }
    this.timeout(300000);
    const samples = vscode.workspace.workspaceFolders![0].uri.fsPath;
    const corpus = path.resolve(
      samples,
      "..",
      "..",
      "..",
      "tests",
      "Quiddity.Compiler.Tests",
      "Data",
      "extension-tests",
      "Sample.materials",
    );
    const project = path.join(scratch, "Workshop.inform");
    fs.mkdirSync(path.join(project, "Source"), { recursive: true });
    fs.writeFileSync(
      path.join(project, "Source", "story.ni"),
      "The Workshop is a room.\n",
    );
    fs.cpSync(corpus, path.join(scratch, "Workshop.materials"), {
      recursive: true,
    });
    const widgets = fs
      .readdirSync(path.join(scratch, "Workshop.materials", "Extensions"), {
        recursive: true,
      })
      .map(String)
      .find((p) => p.endsWith(".i7xd"));
    assert.ok(widgets, "no .i7xd in the sample");
    const extension = path.join(
      scratch,
      "Workshop.materials",
      "Extensions",
      widgets,
    );
    const ideal = path.join(
      extension,
      "Documentation",
      "Examples",
      "Alpha--I.txt",
    );
    fs.rmSync(ideal, { force: true });

    const blessed = await api.testExtension(
      project,
      extension,
      "-bless",
      "Alpha",
    );
    assert.ok(blessed?.succeeded, blessed?.output);
    assert.match(blessed.report ?? "", /Blessing the current output/);
    assert.ok(fs.existsSync(ideal));
    const tested = await api.testExtension(
      project,
      extension,
      "-test",
      "Alpha",
    );
    assert.ok(tested?.succeeded, tested?.output);
    assert.match(tested.report ?? "", /Testing to see if/);
    assert.match(tested.output, /passed/);
  });

  it("runs a project's tests, and plays its story", async function () {
    if (!findProgram()) {
      this.skip();
    }
    const project = path.join(scratch, "Ball.inform");
    fs.mkdirSync(path.join(project, "Source"), { recursive: true });
    fs.writeFileSync(
      path.join(project, "Source", "story.ni"),
      'The Lab is a room. The ball is in the Lab.\n\nTest me with "take ball / i".\n',
    );

    const tested = await api.runTests(project, ["me"]);
    assert.ok(tested?.succeeded, tested?.output);
    const transcript = tested.tests[0]?.transcript ?? "";
    assert.match(transcript, /Taken\./);
    assert.match(transcript, /You are carrying:/);

    const player = await api.play(tested.storyFile!);
    const opening = player.lastPause;
    assert.ok(opening, "the story's opening");
    assert.strictEqual(opening.reason, "AwaitingInput");
    const line = opening.requests.find((r) => r.request === "line");
    assert.ok(line, "a request for a line");
    const reply = await player.send({
      kind: "line",
      text: "take ball",
      window: line.window,
    });
    assert.ok(
      reply?.events.some(
        (e) => e.event === "textPrinted" && /Taken\./.test(String(e.text)),
      ),
      "the reply",
    );
    player.panel.dispose();
  });

  it("runs a test from its sentence in the source", async function () {
    if (!findProgram()) {
      this.skip();
    }
    const project = path.join(scratch, "Lenses.inform");
    const source = path.join(project, "Source", "story.ni");
    fs.mkdirSync(path.dirname(source), { recursive: true });
    fs.writeFileSync(
      source,
      'The Lab is a room. The ball is in the Lab.\n\nTest me with "take ball / i".\n',
    );
    const document = await vscode.workspace.openTextDocument(source);
    await vscode.window.showTextDocument(document);
    const lenses = async () =>
      (
        (await vscode.commands.executeCommand<vscode.CodeLens[]>(
          "vscode.executeCodeLensProvider",
          document.uri,
        )) ?? []
      )
        .filter(
          (l) =>
            l.command?.command.startsWith("quiddity.") ||
            l.command?.command === "",
        )
        .map((l) => [l.range.start.line, l.command!.title]);
    const titles = async () => (await lenses()).map(([, title]) => title);
    assert.deepStrictEqual(await lenses(), [
      [2, "$(play) Run Test"],
      [2, "$(debug-start) Play Test"],
    ]);

    // The first run records what is expected
    const run = (name: string) =>
      vscode.commands.executeCommand("quiddity.runTest", project, name);
    assert.strictEqual(await run("me"), "recorded");
    const expected = path.join(scratch, "Lenses.materials", "Tests", "me.txt");
    assert.match(fs.readFileSync(expected, "utf8"), /Taken\./);
    assert.ok((await titles()).includes("Expected Output"));

    // A test edited, as yet unsaved, is run as it is in the editor
    const editor = vscode.window.activeTextEditor!;
    await editor.edit((e) =>
      e.insert(
        new vscode.Position(0, 0),
        'Instead of taking the ball: say "It is stuck.".\n',
      ),
    );
    assert.strictEqual((await lenses())[0][0], 3);
    assert.strictEqual(await run("me"), "failed");
    assert.ok((await titles()).includes("Accept Output"));
    await vscode.commands.executeCommand(
      "quiddity.acceptTestOutputOf",
      project,
      "me",
    );
    assert.ok((await titles()).includes("$(pass) output accepted"));
    assert.strictEqual(await run("me"), "passed");
    await vscode.commands.executeCommand("workbench.action.closeActiveEditor");
  });

  it("records play in the Skein, and plays it all again", async function () {
    if (!findProgram()) {
      this.skip();
    }
    const project = path.join(scratch, "Skein.inform");
    const source = path.join(project, "Source", "story.ni");
    fs.mkdirSync(path.dirname(source), { recursive: true });
    fs.writeFileSync(source, "The Lab is a room. The ball is in the Lab.\n");

    const player = await api.playProject(project);
    assert.ok(player, "the player");
    const skein = api.skein(project);
    assert.match(skein.skein.root.result, /Lab/);
    const line = player.lastPause!.requests.find((r) => r.request === "line")!;
    await player.send({ kind: "line", text: "take ball", window: line.window });
    const take = skein.current;
    assert.strictEqual(take.command, "take ball");
    assert.strictEqual(take.result, "Taken.\n\n>");
    take.expected = take.result;
    player.panel.dispose();

    // As expected, until the story changes
    assert.deepStrictEqual(await api.playAll(project), {
      matches: 1,
      differs: 0,
    });
    fs.writeFileSync(
      source,
      'The Lab is a room. The ball is in the Lab.\n\nInstead of taking the ball: say "It is stuck."\n',
    );
    assert.deepStrictEqual(await api.playAll(project), {
      matches: 0,
      differs: 1,
    });
    assert.match(take.result, /It is stuck\./);
    assert.match(
      fs.readFileSync(path.join(project, "Skein.skein"), "utf8"),
      /<command xml:space="preserve">take ball<\/command>/,
    );
  });

  it("records a test's steps in the Skein", async function () {
    if (!findProgram()) {
      this.skip();
    }
    const project = path.join(scratch, "Steps.inform");
    const source = path.join(project, "Source", "story.ni");
    fs.mkdirSync(path.dirname(source), { recursive: true });
    fs.writeFileSync(
      source,
      'The Lab is a room. The ball is in the Lab.\n\nTest me with "take ball / i".\n',
    );

    const player = await api.playProject(project);
    assert.ok(player, "the player");
    const skein = api.skein(project);
    let line = player.lastPause!.requests.find((r) => r.request === "line")!;
    await player.send({ kind: "line", text: "test me", window: line.window });
    // Each step a node under the test, play going on from the last
    const inventory = skein.current;
    assert.deepStrictEqual([inventory.command, inventory.step], ["i", true]);
    assert.match(inventory.result, /You are carrying:\n {2}a ball/);
    const take = inventory.parent!;
    assert.deepStrictEqual([take.command, take.step], ["take ball", true]);
    assert.strictEqual(take.result, "Taken.\n\n>");
    const test = take.parent!;
    assert.strictEqual(test.command, "test me");
    assert.match(test.result, /^\(Testing\.\)/);

    line = player.lastPause!.requests.find((r) => r.request === "line")!;
    await player.send({ kind: "line", text: "drop ball", window: line.window });
    const drop = skein.current;
    assert.strictEqual(drop.parent, inventory);
    take.expected = take.result;
    player.panel.dispose();

    // Played again, the test plays its steps, which are not sent as commands
    assert.deepStrictEqual(await api.playAll(project), {
      matches: 1,
      differs: 0,
    });
    assert.strictEqual(skein.current, drop);
    assert.strictEqual(drop.result, "Dropped.\n\n>");
    const file = fs.readFileSync(path.join(project, "Skein.skein"), "utf8");
    assert.match(file, /&gt;\[1\] take ball\nTaken\./);
    assert.match(file, /&gt;\[2\] i\nYou are carrying:/);
    assert.doesNotMatch(file, /<command xml:space="preserve">take ball</);
  });

  it("compares transcripts and replies as intest does", async function () {
    if (!findProgram()) {
      this.skip();
    }
    const expected =
      "(Testing.)\n\n>[1] take ball\nTaken.\n\n>[2] i\nYou are carrying:\n  a ball\n\n>";
    assert.deepStrictEqual(await api.matchTranscript(expected, expected), {
      matches: true,
      report: "",
    });
    const changed = expected.replace("a ball", "a red ball");
    const match = await api.matchTranscript(changed, expected);
    assert.strictEqual(match?.matches, false);
    assert.strictEqual(
      match?.report,
      'Discrepancy on turn 2 (reply to "i"):\n' +
        "    You are carrying:\n      a <inserted:red >ball\n\n    >\n",
    );

    const project = path.join(scratch, "Steps.inform");
    const node = api.skein(project).skein.root.children[0];
    node.expected = "You can see a ball here.\n\n>";
    node.result = "You can see a brass ball here.\n\n>";
    assert.deepStrictEqual(await api.differencesOf(node), [
      { kind: "same", text: "You can see a " },
      { kind: "added", text: "brass " },
      // Compared as the node's status compares, without the prompt and white space
      { kind: "same", text: "ball here." },
    ]);
    node.expected = node.result;
    assert.deepStrictEqual(await api.differencesOf(node), []);
  });

  it("edits the Skein from a node's context menu", async () => {
    const project = path.join(scratch, "Editing.inform");
    fs.mkdirSync(project, { recursive: true });
    fs.writeFileSync(
      path.join(project, "Skein.skein"),
      `<?xml version="1.0" encoding="UTF-8"?>
<Skein rootNode="node-0">
  <item nodeId="node-0"><command>- start -</command><result>Lab</result><children><child nodeId="node-1"/></children></item>
  <item nodeId="node-1"><command>take ball</command><result>Taken.

&gt;</result><children><child nodeId="node-2"/></children></item>
  <item nodeId="node-2"><command>i</command><result>You are carrying a ball.

&gt;</result></item>
</Skein>
`,
    );
    const { skein } = api.skein(project);
    // As the panel gives a node's context to the commands of its menu
    const menu = (action: string, nodeId: string) =>
      vscode.commands.executeCommand(`quiddity.skein.${action}`, {
        webview: "quiddity.skein",
        webviewSection: "skeinNode",
        project,
        nodeId,
      });
    const contributed = (
      vscode.extensions.getExtension(EXTENSION)!.packageJSON.contributes.menus[
        "webview/context"
      ] as { command: string }[]
    ).map((m) => m.command);
    const registered = await vscode.commands.getCommands(true);
    for (const command of contributed) {
      assert.ok(registered.includes(command), command);
    }

    await menu("bless", "node-1");
    assert.strictEqual(skein.find("node-1")!.expected, "Taken.\n\n>");

    // What would be typed in the boxes that ask for commands
    const asked = vscode.window.showInputBox;
    const answers = ["get ball", "look"];
    Object.assign(vscode.window, {
      showInputBox: async () => answers.shift(),
    });
    try {
      await menu("edit", "node-1");
      await menu("insertBefore", "node-1");
    } finally {
      Object.assign(vscode.window, { showInputBox: asked });
    }
    const written = fs.readFileSync(path.join(project, "Skein.skein"), "utf8");
    assert.match(written, /<command xml:space="preserve">get ball<\/command>/);
    const look = skein.root.children[0];
    assert.strictEqual(look.command, "look");
    assert.deepStrictEqual(
      look.children.map((c) => [c.command, c.result, c.expected]),
      [["get ball", "", "Taken.\n\n>"]],
    );

    // Locking a thread keeps it, in the file too, when the Skein is trimmed
    await menu("lock", "node-1");
    assert.ok(look.locked && skein.find("node-1")!.locked);
    assert.match(
      fs.readFileSync(path.join(project, "Skein.skein"), "utf8"),
      /<temporary>NO<\/temporary>/,
    );
    await menu("unlock", look.id);
    assert.ok(!look.locked && !skein.find("node-1")!.locked);
  });
});
