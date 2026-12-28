import * as fs from "fs";
import * as vscode from "vscode";
import {
  LanguageClient,
  LanguageClientOptions,
  ServerOptions,
} from "vscode-languageclient/node";
import { RELEASES, findProgram } from "../common/program";
import {
  BEGIN_HEADING_FILE,
  beginHeadingFile,
  headingBeginning,
  headingLinkTarget,
} from "./headingfiles";

/**
 * The language server, quiddity-lsp: the compiler's problems as diagnostics,
 * and the outline of Inform 7 source. A story in a project is compiled when
 * opened and on each save; a story by itself, as it is typed. An Inform 6
 * program is compiled by Inform 6 as it is typed, as are the programs open
 * when a file they may include is changed.
 */

let client: LanguageClient | undefined;
let output: vscode.LogOutputChannel | undefined;
let warnedMissing = false;

/** Told whether the server is running, each time that may have changed. */
const watchers: ((running: boolean) => void)[] = [];

/** Whether the server is running. */
export function serverIsRunning(): boolean {
  return client?.isRunning() ?? false;
}

/** Be told whether the server is running, now and each time it starts or stops. */
export function onServerRunning(
  watcher: (running: boolean) => void,
): vscode.Disposable {
  watchers.push(watcher);
  watcher(serverIsRunning());
  return { dispose: () => void watchers.splice(watchers.indexOf(watcher), 1) };
}

function tell() {
  const running = serverIsRunning();
  for (const watcher of [...watchers]) {
    watcher(running);
  }
}

function config() {
  return vscode.workspace.getConfiguration("quiddity");
}

let starting: Promise<void> | undefined;

/**
 * The running server, started first if need be; undefined if it cannot be
 * run, having said why, for the commands which need it.
 */
export async function readyServer(): Promise<LanguageClient | undefined> {
  if (!client?.isRunning()) {
    await (starting ?? start());
  }
  if (client?.isRunning()) {
    return client;
  }
  if (!config().get<boolean>("languageServer.enabled", true)) {
    void vscode.window.showErrorMessage(
      "This needs Quiddity's language server, which the quiddity.languageServer.enabled setting turns off.",
    );
  } else {
    warnedMissing = false;
    void warnMissing();
  }
  return undefined;
}

/** Start the server, unless the settings say not to or there is no program. */
function start(): Promise<void> {
  starting ??= launch().finally(() => (starting = undefined));
  return starting;
}

async function launch(): Promise<void> {
  if (!config().get<boolean>("languageServer.enabled", true)) {
    tell();
    return;
  }
  const program = findProgram();
  if (!program) {
    tell();
    void warnMissing();
    return;
  }
  output ??= vscode.window.createOutputChannel("Quiddity", { log: true });
  output.info(`Starting quiddity-lsp from ${program.origin}: ${program.path}`);

  const serverOptions: ServerOptions = { command: program.path, args: [] };
  const clientOptions: LanguageClientOptions = {
    documentSelector: [
      { scheme: "file", language: "inform7" },
      { scheme: "file", language: "inform7extension" },
      { scheme: "file", language: "inform6" },
    ],
    outputChannel: output,
    // For Inform 6 the outline is the extension's own: the server's is of
    // Inform 7's headings
    middleware: {
      provideDocumentSymbols: (document, token, next) =>
        document.languageId === "inform6" ? undefined : next(document, token),
      // A heading's file which doesn't exist yet is begun with the heading
      provideDocumentLinks: async (document, token, next) => {
        const links = await next(document, token);
        for (const link of links ?? []) {
          if (link.target) {
            link.target = headingLinkTarget(
              link.target,
              headingBeginning(document.lineAt(link.range.start.line).text),
            );
          }
        }
        return links;
      },
      provideDefinition: async (document, position, token, next) => {
        const found = await next(document, position, token);
        if (
          Array.isArray(found) &&
          found.length === 1 &&
          "uri" in found[0] &&
          /\.materials[\\/]Source[\\/]/i.test(found[0].uri.fsPath) &&
          !fs.existsSync(found[0].uri.fsPath)
        ) {
          await beginHeadingFile(
            found[0].uri.toString(),
            headingBeginning(document.lineAt(position.line).text),
          );
          return undefined;
        }
        return found;
      },
    },
    initializationOptions: {
      format: config().get<string>("format", "glulx"),
      internalDirectory: config().get<string>("internalPath", "") || undefined,
      externalDirectory: config().get<string>("externalPath", "") || undefined,
      inform6Arguments: config().get<string[]>("inform6.arguments", []),
    },
  };
  client = new LanguageClient(
    "quiddity",
    "Quiddity",
    serverOptions,
    clientOptions,
  );
  client.onDidChangeState(() => tell());
  try {
    await client.start();
  } catch (e) {
    output.error(`quiddity-lsp did not start: ${e}`);
    client = undefined;
  }
  tell();
}

async function stop(): Promise<void> {
  const running = client;
  client = undefined;
  if (running) {
    try {
      await running.stop();
    } catch {
      // It may have stopped by itself
    }
  }
  tell();
}

async function restart(): Promise<void> {
  await stop();
  await start();
}

/** Say once that the server was not found, and how to tell the extension where it is. */
async function warnMissing(): Promise<void> {
  if (warnedMissing) {
    return;
  }
  warnedMissing = true;
  const settings = "Open Settings";
  const download = "Download Quiddity";
  const choice = await vscode.window.showInformationMessage(
    "Quiddity's language server, quiddity-lsp, was not found, so the compiler's problems are not shown as you write. " +
      "It comes with each Quiddity release; set quiddity.path to where you unpacked one.",
    settings,
    download,
  );
  if (choice === settings) {
    await vscode.commands.executeCommand(
      "workbench.action.openSettings",
      "quiddity.path",
    );
  } else if (choice === download) {
    await vscode.env.openExternal(vscode.Uri.parse(RELEASES));
  }
}

async function showProgram(): Promise<void> {
  const program = findProgram();
  const state = serverIsRunning() ? "running" : "not running";
  void vscode.window.showInformationMessage(
    program
      ? `quiddity-lsp (${state}) is ${program.path}, found in ${program.origin}.`
      : "quiddity-lsp was not found: set quiddity.path to it, or to the folder of an unpacked Quiddity release.",
  );
}

export function registerLanguageServer(context: vscode.ExtensionContext) {
  context.subscriptions.push(
    vscode.commands.registerCommand("quiddity.restartLanguageServer", restart),
    vscode.commands.registerCommand("quiddity.showLanguageServer", showProgram),
    vscode.commands.registerCommand(BEGIN_HEADING_FILE, beginHeadingFile),
    vscode.workspace.onDidChangeConfiguration((e) => {
      if (e.affectsConfiguration("quiddity")) {
        void restart();
      }
    }),
    { dispose: () => void stop() },
  );
  void start();
}

/** Stops the server, as the extension is deactivated. */
export function stopLanguageServer(): Promise<void> {
  return stop();
}
