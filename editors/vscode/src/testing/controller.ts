import * as fs from "node:fs";
import * as path from "node:path";
import * as vscode from "vscode";

import { findProjectDir, listProjects } from "../compile/project";
import { readyServer } from "../server/client";
import { findTests } from "./tests";

export { findTests };

/**
 * Runs a project's Inform tests from VS Code's Testing view.
 *
 * Each "Test me with ..." sentence in a project's story.ni is a test. To run
 * them, the language server builds the project with predictable random
 * numbers and plays each from the story's start, sending "test me", so that
 * Inform plays the script itself, as in the Inform apps, with the clock and
 * the interpreter's random numbers fixed. What the story prints is compared
 * with the expected output kept in Story.materials/Tests/me.txt.
 *
 * A test's first run records its expected output. Later output is judged
 * against it as Inform's intest judges a test, turn by turn: a difference
 * fails the test, with intest's report of each turn which differs and a
 * side-by-side comparison; "Accept Test Output" makes the latest output the
 * expected output when the change is intended.
 *
 * In the source itself, above each "Test ... with" sentence, a line of
 * actions runs the test there, plays it (recording it in the Skein), shows
 * how it last ran, accepts its latest output, and opens its expected output.
 */
export const CONTROLLER_ID = "quiddity.tests";

/** What the language server's quiddity/test answers. */
export interface TestsResult {
  succeeded: boolean;
  problems: number;
  output: string;
  storyFile: string | null;
  tests: { name: string; transcript: string; ended: boolean }[];
}

/** The latest output of each test, for Accept Test Output. */
const lastOutput = new Map<string, string>();

/** How a test last ran, by its item's ID: "accepted" once its output is accepted. */
export type TestState =
  "passed" | "failed" | "recorded" | "errored" | "accepted";
const lastState = new Map<string, TestState>();

/** The key of a test's item ID, the same however its project's path is written. */
function stateKey(id: string): string {
  return process.platform === "linux" ? id : id.toLowerCase();
}
const statesChanged = new vscode.EventEmitter<void>();

function setState(item: vscode.TestItem, state: TestState) {
  lastState.set(stateKey(item.id), state);
  statesChanged.fire();
}

/** The file of a test's expected output: Story.materials/Tests/NAME.txt. */
export function expectedFile(projectDir: string, test: string): string {
  const safe = test.replace(/[^\w -]/g, "_");
  return path.join(
    projectDir.replace(/\.inform$/i, ".materials"),
    "Tests",
    `${safe}.txt`,
  );
}

function normalize(text: string): string {
  return text.replace(/\r\n/g, "\n");
}

/** Projects in the workspace: a folder that is one, or holds some. */
function workspaceProjects(): string[] {
  const found = new Set<string>();
  for (const folder of vscode.workspace.workspaceFolders ?? []) {
    const own = findProjectDir(folder.uri.fsPath);
    if (own) {
      found.add(own);
    }
    listProjects(folder.uri.fsPath).forEach((p) => found.add(p));
  }
  return [...found];
}

/** A project's story.ni: its text as edited, if it is open, or as saved. */
function sourceOf(projectDir: string): { file: string; text?: string } {
  const file = path.join(projectDir, "Source", "story.ni");
  const open = vscode.workspace.textDocuments.find(
    (d) => d.uri.scheme === "file" && samePath(d.uri.fsPath, file),
  );
  if (open) {
    return { file, text: open.getText() };
  }
  try {
    return { file, text: fs.readFileSync(file, "utf8") };
  } catch {
    return { file };
  }
}

function samePath(a: string, b: string): boolean {
  const norm = (p: string) =>
    process.platform === "linux"
      ? path.resolve(p)
      : path.resolve(p).toLowerCase();
  return norm(a) === norm(b);
}

/** Bring a project's item and its tests up to date with its story.ni. */
function refreshProject(
  controller: vscode.TestController,
  projectDir: string,
): string | undefined {
  const { file: source, text } = sourceOf(projectDir);
  // The project's item, however its path is written
  let id = projectDir;
  controller.items.forEach((existing) => {
    if (samePath(existing.id, projectDir)) {
      id = existing.id;
    }
  });
  if (text === undefined) {
    controller.items.delete(id);
    return undefined;
  }
  const uri = vscode.Uri.file(source);
  let item = controller.items.get(id);
  if (!item) {
    item = controller.createTestItem(
      id,
      path.basename(projectDir).replace(/\.inform$/i, ""),
      uri,
    );
    controller.items.add(item);
  }
  // The same items are kept as the source is edited, moved with their sentences
  const children = findTests(text).map(({ name, line }) => {
    const child =
      item.children.get(`${id}::${name}`) ??
      controller.createTestItem(`${id}::${name}`, name, uri);
    child.range = new vscode.Range(line, 0, line, 0);
    child.description = `test ${name}`;
    return child;
  });
  item.children.replace(children);
  return id;
}

export interface TestOutcome {
  /** "recorded": a first run, whose output is now the expected output. */
  outcome: "passed" | "failed" | "recorded";
  actual: string;
  expected?: string;
  /** The expected-output file. */
  file: string;
}

/** Compare a test's output with what is expected of it, recording it if nothing is yet. */
export function judge(
  projectDir: string,
  name: string,
  transcript: string,
): TestOutcome {
  const actual = normalize(transcript);
  const file = expectedFile(projectDir, name);
  if (!fs.existsSync(file)) {
    fs.mkdirSync(path.dirname(file), { recursive: true });
    fs.writeFileSync(file, actual);
    return { outcome: "recorded", actual, file };
  }
  const expected = normalize(fs.readFileSync(file, "utf8"));
  return {
    outcome: expected === actual ? "passed" : "failed",
    actual,
    expected,
    file,
  };
}

/** What comparing a transcript with what is expected of it found, as Inform's intest compares them. */
export interface TranscriptMatch {
  matches: boolean;
  /** Each turn which differs, with what changed marked. */
  report: string;
}

/**
 * Compare a test's transcript with what is expected of it, turn by turn, as
 * Inform's intest does, with the language server: undefined without one.
 */
export async function matchTranscript(
  actual: string,
  expected: string,
): Promise<TranscriptMatch | undefined> {
  const server = await readyServer();
  if (!server) {
    return undefined;
  }
  try {
    return await server.sendRequest<TranscriptMatch>(
      "quiddity/matchTranscript",
      { actual, expected },
    );
  } catch {
    return undefined;
  }
}

/** Run tests of a project with the language server: undefined if it could not. */
export async function runProjectTests(
  projectDir: string,
  names: string[],
  token?: vscode.CancellationToken,
): Promise<TestsResult | undefined> {
  const server = await readyServer();
  if (!server) {
    return undefined;
  }
  const params = { uri: vscode.Uri.file(projectDir).toString(), tests: names };
  // A token which is undefined would be sent as a second parameter
  return token
    ? server.sendRequest<TestsResult>("quiddity/test", params, token)
    : server.sendRequest<TestsResult>("quiddity/test", params);
}

async function runTests(
  request: vscode.TestRunRequest,
  controller: vscode.TestController,
  token: vscode.CancellationToken,
) {
  const run = controller.createTestRun(request);
  // The tests asked for, grouped by project
  const byProject = new Map<string, vscode.TestItem[]>();
  const add = (item: vscode.TestItem) => {
    if (request.exclude?.includes(item)) {
      return;
    }
    if (item.children.size) {
      item.children.forEach(add);
      return;
    }
    const projectDir = item.id.split("::")[0];
    if (item.id.includes("::")) {
      byProject.set(projectDir, [...(byProject.get(projectDir) ?? []), item]);
    }
  };
  if (request.include) {
    request.include.forEach(add);
  } else {
    controller.items.forEach(add);
  }
  for (const tests of byProject.values()) {
    tests.forEach((t) => run.enqueued(t));
  }

  try {
    await vscode.workspace.saveAll(false);
    for (const [projectDir, tests] of byProject) {
      if (token.isCancellationRequested) {
        tests.forEach((t) => run.skipped(t));
        continue;
      }
      const name = path.basename(projectDir).replace(/\.inform$/i, "");
      run.appendOutput(`Building ${name} for testing...\r\n`);
      tests.forEach((t) => run.started(t));
      const started = Date.now();
      let result: TestsResult | undefined;
      try {
        result = await runProjectTests(
          projectDir,
          tests.map((t) => t.label),
          token,
        );
      } catch (e) {
        if (token.isCancellationRequested) {
          tests.forEach((t) => run.skipped(t));
        } else {
          const message = new vscode.TestMessage(
            e instanceof Error ? e.message : String(e),
          );
          tests.forEach((t) => {
            run.errored(t, message);
            setState(t, "errored");
          });
        }
        continue;
      }
      if (!result) {
        const message = new vscode.TestMessage(
          "The tests need Quiddity's language server.",
        );
        tests.forEach((t) => {
          run.errored(t, message);
          setState(t, "errored");
        });
        continue;
      }
      if (!result.succeeded) {
        const message = new vscode.TestMessage(
          result.problems > 0
            ? "The project did not build: see the Problems panel."
            : `The project did not build:\n${result.output}`,
        );
        tests.forEach((t) => {
          run.errored(t, message);
          setState(t, "errored");
        });
        continue;
      }
      const elapsed = (Date.now() - started) / Math.max(tests.length, 1);
      for (const test of tests) {
        const played = result.tests.find((t) => t.name === test.label);
        if (!played) {
          run.skipped(test);
          continue;
        }
        const outcome = judge(projectDir, test.label, played.transcript);
        lastOutput.set(test.id, outcome.actual);
        run.appendOutput(
          `\r\n== ${name}: test ${test.label}\r\n${outcome.actual.replace(/\n/g, "\r\n")}\r\n`,
          undefined,
          test,
        );
        if (outcome.outcome === "recorded") {
          run.appendOutput(
            `(The first run: this is now the expected output, in ${outcome.file}.)\r\n`,
            undefined,
            test,
          );
          run.passed(test, elapsed);
          setState(test, "recorded");
        } else if (outcome.outcome === "passed") {
          run.passed(test, elapsed);
          setState(test, "passed");
        } else {
          const match = await matchTranscript(
            outcome.actual,
            outcome.expected ?? "",
          );
          if (match?.matches) {
            run.passed(test, elapsed);
            setState(test, "passed");
            continue;
          }
          const message = vscode.TestMessage.diff(
            `What "test ${test.label}" printed differs from what was expected. If the change is intended, use Accept Test Output.` +
              (match?.report ? `\n\n${match.report}` : ""),
            outcome.expected ?? "",
            outcome.actual,
          );
          if (test.uri && test.range) {
            message.location = new vscode.Location(test.uri, test.range);
          }
          run.failed(test, message, elapsed);
          setState(test, "failed");
        }
      }
    }
  } finally {
    run.end();
  }
}

/** Make a test's latest output its expected output; for a project, all of its tests'. */
function acceptOutput(item?: vscode.TestItem) {
  if (!item) {
    void vscode.window.showInformationMessage(
      "Use Accept Test Output on a test in the Testing view.",
    );
    return;
  }
  const tests: vscode.TestItem[] = [];
  if (item.children.size) {
    item.children.forEach((c) => tests.push(c));
  } else {
    tests.push(item);
  }
  let accepted = 0;
  for (const test of tests) {
    const output = lastOutput.get(test.id);
    if (output === undefined) {
      continue;
    }
    const file = expectedFile(test.id.split("::")[0], test.label);
    fs.mkdirSync(path.dirname(file), { recursive: true });
    fs.writeFileSync(file, output);
    setState(test, "accepted");
    accepted++;
  }
  void vscode.window.showInformationMessage(
    accepted
      ? `The latest output of ${accepted === 1 ? `"test ${tests[0].label}"` : `${accepted} tests`} is now what is expected.`
      : "Run the test first: there is no output to accept yet.",
  );
}

/** The item of a project's test, after reading its source again: undefined if it has none. */
function testItem(
  controller: vscode.TestController,
  projectDir: string,
  name: string,
): vscode.TestItem | undefined {
  const id = refreshProject(controller, projectDir);
  return id === undefined
    ? undefined
    : controller.items.get(id)?.children.get(`${id}::${name}`);
}

/** The project of a source file, if it is a project's story.ni. */
function projectOfSource(uri: vscode.Uri): string | undefined {
  if (uri.scheme !== "file" || path.basename(uri.fsPath) !== "story.ni") {
    return undefined;
  }
  const projectDir = findProjectDir(uri.fsPath);
  return projectDir && samePath(sourceOf(projectDir).file, uri.fsPath)
    ? projectDir
    : undefined;
}

const STATE_TITLES: Record<TestState, string> = {
  passed: "$(pass) passed",
  failed: "$(error) differs from what is expected",
  recorded: "$(pass) recorded as what is expected",
  errored: "$(warning) could not run",
  accepted: "$(pass) output accepted",
};

/** The actions above each test in a project's story.ni. */
class TestLenses implements vscode.CodeLensProvider {
  readonly onDidChangeCodeLenses = statesChanged.event;

  provideCodeLenses(document: vscode.TextDocument): vscode.CodeLens[] {
    const projectDir = projectOfSource(document.uri);
    if (
      !projectDir ||
      !vscode.workspace
        .getConfiguration("quiddity", document.uri)
        .get<boolean>("testActions", true)
    ) {
      return [];
    }
    const lenses: vscode.CodeLens[] = [];
    for (const { name, line } of findTests(document.getText())) {
      const range = new vscode.Range(line, 0, line, 0);
      const args = [projectDir, name];
      const lens = (title: string, command: string, tooltip: string) =>
        lenses.push(
          new vscode.CodeLens(range, {
            title,
            command,
            arguments: args,
            tooltip,
          }),
        );
      lens(
        "$(play) Run Test",
        "quiddity.runTest",
        `Run "test ${name}" and compare what it prints with what is expected`,
      );
      lens(
        "$(debug-start) Play Test",
        "quiddity.playTest",
        `Play the story, then "test ${name}", recording it in the Skein`,
      );
      const state = lastState.get(
        stateKey(`${path.resolve(projectDir)}::${name}`),
      );
      if (state) {
        lens(STATE_TITLES[state], "", "How the test last ran");
      }
      if (state === "failed") {
        lens(
          "Accept Output",
          "quiddity.acceptTestOutputOf",
          "Expect what the test printed last",
        );
      }
      if (fs.existsSync(expectedFile(projectDir, name))) {
        lens(
          "Expected Output",
          "quiddity.openExpectedOutput",
          `Open what "test ${name}" is expected to print`,
        );
      }
    }
    return lenses;
  }
}

/** Run a project's test as the Testing view runs it; with how it ran. */
export async function runTest(
  controller: vscode.TestController,
  projectDir: string,
  name: string,
): Promise<TestState | undefined> {
  const item = testItem(controller, projectDir, name);
  if (!item) {
    return undefined;
  }
  const cancel = new vscode.CancellationTokenSource();
  try {
    lastState.delete(stateKey(item.id));
    await runTests(new vscode.TestRunRequest([item]), controller, cancel.token);
  } finally {
    cancel.dispose();
  }
  return lastState.get(stateKey(item.id));
}

let testController: vscode.TestController | undefined;

/** Run a project's test from its source, as its Run Test action does. */
export function runTestFromSource(projectDir: string, name: string) {
  return testController
    ? runTest(testController, projectDir, name)
    : Promise.resolve(undefined);
}

export function registerTesting(context: vscode.ExtensionContext) {
  const controller = vscode.tests.createTestController(CONTROLLER_ID, "Inform");
  testController = controller;
  const refreshAll = () => {
    const projects = workspaceProjects();
    controller.items.forEach((item) => {
      if (!projects.some((p) => samePath(p, item.id))) {
        controller.items.delete(item.id);
      }
    });
    projects.forEach((p) => refreshProject(controller, p));
  };
  controller.resolveHandler = async () => refreshAll();
  controller.refreshHandler = async () => refreshAll();
  controller.createRunProfile(
    "Run",
    vscode.TestRunProfileKind.Run,
    (request, token) => runTests(request, controller, token),
    true,
  );

  // Keep the tests in step with the source as it is edited and saved, so
  // that each can be run from beside it in the editor
  const watcher = vscode.workspace.createFileSystemWatcher(
    "**/*.inform/Source/story.ni",
  );
  const onSource = (uri: vscode.Uri) => {
    const projectDir = findProjectDir(uri.fsPath);
    if (projectDir) {
      refreshProject(controller, projectDir);
    }
  };
  watcher.onDidChange(onSource);
  watcher.onDidCreate(onSource);
  watcher.onDidDelete(onSource);
  const onDocument = (document: vscode.TextDocument) => {
    const projectDir = projectOfSource(document.uri);
    if (projectDir) {
      refreshProject(controller, projectDir);
    }
  };
  vscode.workspace.textDocuments.forEach(onDocument);

  context.subscriptions.push(
    controller,
    watcher,
    statesChanged,
    vscode.workspace.onDidChangeWorkspaceFolders(refreshAll),
    vscode.workspace.onDidChangeConfiguration((e) => {
      if (e.affectsConfiguration("quiddity.testActions")) {
        statesChanged.fire();
      }
    }),
    vscode.workspace.onDidOpenTextDocument(onDocument),
    vscode.workspace.onDidChangeTextDocument((e) => onDocument(e.document)),
    vscode.languages.registerCodeLensProvider(
      { language: "inform7", scheme: "file" },
      new TestLenses(),
    ),
    vscode.commands.registerCommand("quiddity.acceptTestOutput", acceptOutput),
    vscode.commands.registerCommand(
      "quiddity.runTest",
      (projectDir: string, name: string) =>
        runTest(controller, projectDir, name),
    ),
    vscode.commands.registerCommand(
      "quiddity.playTest",
      (projectDir: string, name: string) =>
        vscode.commands.executeCommand(
          "quiddity.play",
          vscode.Uri.file(projectDir),
          [`test ${name}`],
        ),
    ),
    vscode.commands.registerCommand(
      "quiddity.acceptTestOutputOf",
      (projectDir: string, name: string) =>
        acceptOutput(testItem(controller, projectDir, name)),
    ),
    vscode.commands.registerCommand(
      "quiddity.openExpectedOutput",
      (projectDir: string, name: string) =>
        vscode.window.showTextDocument(
          vscode.Uri.file(expectedFile(projectDir, name)),
          { viewColumn: vscode.ViewColumn.Beside, preview: true },
        ),
    ),
  );
}
