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

/** Bring a project's item and its tests up to date with its story.ni. */
function refreshProject(controller: vscode.TestController, projectDir: string) {
  const source = path.join(projectDir, "Source", "story.ni");
  const id = projectDir;
  let text: string;
  try {
    text = fs.readFileSync(source, "utf8");
  } catch {
    controller.items.delete(id);
    return;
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
  const children = findTests(text).map(({ name, line }) => {
    const child = controller.createTestItem(`${id}::${name}`, name, uri);
    child.range = new vscode.Range(line, 0, line, 0);
    child.description = `test ${name}`;
    return child;
  });
  item.children.replace(children);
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
          tests.forEach((t) => run.errored(t, message));
        }
        continue;
      }
      if (!result) {
        const message = new vscode.TestMessage(
          "The tests need Quiddity's language server.",
        );
        tests.forEach((t) => run.errored(t, message));
        continue;
      }
      if (!result.succeeded) {
        const message = new vscode.TestMessage(
          result.problems > 0
            ? "The project did not build: see the Problems panel."
            : `The project did not build:\n${result.output}`,
        );
        tests.forEach((t) => run.errored(t, message));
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
        } else if (outcome.outcome === "passed") {
          run.passed(test, elapsed);
        } else {
          const match = await matchTranscript(
            outcome.actual,
            outcome.expected ?? "",
          );
          if (match?.matches) {
            run.passed(test, elapsed);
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
    accepted++;
  }
  void vscode.window.showInformationMessage(
    accepted
      ? `The latest output of ${accepted === 1 ? `"test ${tests[0].label}"` : `${accepted} tests`} is now what is expected.`
      : "Run the test first: there is no output to accept yet.",
  );
}

export function registerTesting(context: vscode.ExtensionContext) {
  const controller = vscode.tests.createTestController(CONTROLLER_ID, "Inform");
  const refreshAll = () => {
    const projects = workspaceProjects();
    controller.items.forEach((item) => {
      if (!projects.includes(item.id)) {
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

  // Keep the tests in step with the source as it is edited and saved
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

  context.subscriptions.push(
    controller,
    watcher,
    vscode.workspace.onDidChangeWorkspaceFolders(refreshAll),
    vscode.commands.registerCommand("quiddity.acceptTestOutput", acceptOutput),
  );
}
