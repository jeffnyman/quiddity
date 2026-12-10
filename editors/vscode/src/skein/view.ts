import * as crypto from "node:crypto";
import * as path from "node:path";
import * as vscode from "vscode";

import { build, pickProject } from "../compile/commands";
import type { PlayRecorder, Turn } from "../play/player";
import { readyServer } from "../server/client";
import {
  Skein,
  SkeinNode,
  commandOf,
  isWinning,
  comparable,
  leaves,
  loadSkein,
  replyTo,
  saveSkein,
  status,
  thread,
} from "./skein";

/**
 * Shows a project's Skein, as the Inform apps do: a tree of everything
 * played, which grows as the project is played, with the node of the story
 * being played marked. A node can be played to (its thread replayed from the
 * start, then play goes on from there), blessed (what it said becomes what
 * it is expected to say), labelled, or deleted with what follows it; and
 * every thread can be played again at once, showing which nodes no longer
 * say what was expected. As in the apps, the Skein can be edited too, from
 * a node's context menu: a command changed, a command put before or after
 * it, a new thread begun from it, or the node deleted alone. A node can be
 * dragged to follow another, moving it or (with Ctrl) copying it with what
 * follows it; and threads can be locked, so that trimming the Skein, which
 * deletes every node not locked, keeps them.
 *
 * The Skein is kept in the project's Skein.skein, as the apps keep it, and
 * play is recorded in it with the story's clock and random numbers fixed, so
 * that a thread plays the same way each time it is replayed.
 */
export const SKEIN_VIEW_TYPE = "quiddity.skein";

class ProjectSkein {
  readonly skein: Skein;
  current: SkeinNode;
  panel: vscode.WebviewPanel | undefined;

  constructor(readonly projectDir: string) {
    this.skein = loadSkein(projectDir);
    this.current = this.skein.root;
  }

  get name(): string {
    return path.basename(this.projectDir).replace(/\.inform$/i, "");
  }

  /** Save the Skein and show it again. */
  changed() {
    try {
      saveSkein(this.projectDir, this.skein);
    } catch (e) {
      void vscode.window.showErrorMessage(
        `The Skein could not be saved: ${e instanceof Error ? e.message : String(e)}`,
      );
    }
    this.show();
  }

  show() {
    void this.panel?.webview.postMessage({
      type: "skein",
      project: this.projectDir,
      root: nodeJson(this.skein.root, this.current, this.skein),
      current: this.current.id,
    });
  }

  /** Record turns played from the start: the opening, then each command. */
  record(turns: Turn[]) {
    let node = this.skein.root;
    for (const turn of turns) {
      if (turn.command !== null) {
        node = this.skein.child(node, turn.command);
      }
      node = this.skein.played(node, replyTo(turn.command, turn.transcript));
    }
    this.current = node;
  }
}

interface NodeJson {
  id: string;
  command: string;
  label: string;
  status: string;
  result: string;
  expected: string;
  current: boolean;
  step: boolean;
  locked: boolean;
  winning: boolean;
  children: NodeJson[];
}

function nodeJson(node: SkeinNode, current: SkeinNode, skein: Skein): NodeJson {
  return {
    id: node.id,
    command: node.command,
    label: node.label,
    status: status(node),
    result: node.result,
    expected: node.expected,
    current: node === current,
    step: node.step,
    locked: skein.isLocked(node),
    winning: isWinning(node),
    children: node.children.map((c) => nodeJson(c, current, skein)),
  };
}

const skeins = new Map<string, ProjectSkein>();
let extensionContext: vscode.ExtensionContext | undefined;

function key(projectDir: string): string {
  const full = path.resolve(projectDir);
  return process.platform === "linux" ? full : full.toLowerCase();
}

/** A project's Skein, read from its Skein.skein the first time it is wanted. */
export function projectSkein(projectDir: string): ProjectSkein {
  let found = skeins.get(key(projectDir));
  if (!found) {
    found = new ProjectSkein(projectDir);
    skeins.set(key(projectDir), found);
  }
  return found;
}

/** What records the play of a project in its Skein. */
export function skeinRecorder(projectDir: string): PlayRecorder {
  const ps = projectSkein(projectDir);
  return {
    started(turns) {
      ps.record(turns);
      ps.changed();
    },
    played(command, printed) {
      const node = ps.skein.child(ps.current, command);
      ps.current = ps.skein.played(node, replyTo(command, printed));
      ps.changed();
    },
  };
}

/** Build a project, for its story file: undefined if it did not build. */
async function storyFileOf(projectDir: string): Promise<string | undefined> {
  const result = await build(false, vscode.Uri.file(projectDir));
  return result?.succeeded && result.storyFile ? result.storyFile : undefined;
}

/** Play a thread of a project's Skein, and play on from its end. */
async function playTo(ps: ProjectSkein, node: SkeinNode) {
  await vscode.commands.executeCommand(
    "quiddity.play",
    vscode.Uri.file(ps.projectDir),
    thread(node),
  );
}

/**
 * Play every thread of a project's Skein again from the start, with what is
 * now built, updating what each node said; with how many say what was
 * expected of them, and how many do not.
 */
export async function playAll(
  projectDir: string,
): Promise<{ matches: number; differs: number } | undefined> {
  const ps = projectSkein(projectDir);
  const storyFile = await storyFileOf(projectDir);
  const server = await readyServer();
  if (!storyFile || !server) {
    return undefined;
  }
  const ends = leaves(ps.skein).filter((n) => n.parent);
  const done = await vscode.window.withProgress(
    {
      location: vscode.ProgressLocation.Notification,
      title: `Quiddity: playing the Skein of ${ps.name}`,
      cancellable: true,
    },
    async (progress, token) => {
      if (ends.length === 0) {
        const turns = await replay(server, storyFile, [], token);
        if (turns) {
          ps.record(turns);
        }
      }
      for (const [i, end] of ends.entries()) {
        if (token.isCancellationRequested) {
          return false;
        }
        progress.report({
          message: `thread ${i + 1} of ${ends.length}`,
          increment: 100 / ends.length,
        });
        const turns = await replay(server, storyFile, thread(end), token);
        if (!turns) {
          return false;
        }
        ps.record(turns);
      }
      return true;
    },
  );
  ps.changed();
  if (!done) {
    return undefined;
  }
  let matches = 0;
  let differs = 0;
  for (const node of ps.skein.nodes()) {
    const s = status(node);
    if (s === "matches") {
      matches++;
    } else if (s === "differs") {
      differs++;
    }
  }
  return { matches, differs };
}

async function replay(
  server: NonNullable<Awaited<ReturnType<typeof readyServer>>>,
  storyFile: string,
  commands: string[],
  token: vscode.CancellationToken,
): Promise<Turn[] | undefined> {
  try {
    const result = await server.sendRequest<{ turns: Turn[] }>(
      "quiddity/replay",
      { storyFile, commands },
      token,
    );
    return result.turns;
  } catch (e) {
    if (!token.isCancellationRequested) {
      void vscode.window.showErrorMessage(
        `The Skein could not be played: ${e instanceof Error ? e.message : String(e)}`,
      );
    }
    return undefined;
  }
}

/** What a node does, asked for from the panel. */
async function act(ps: ProjectSkein, action: string, id: string) {
  let node = ps.skein.find(id);
  // A step of a test is deleted with its test, as it was played by it
  if (node && (action === "delete" || action === "deleteNode")) {
    node = commandOf(node);
  }
  if (!node && action !== "playAll" && action !== "trim") {
    return;
  }
  switch (action) {
    case "play":
      await playTo(ps, node!);
      break;
    case "bless":
      node!.expected = node!.result;
      ps.changed();
      break;
    case "blessThread":
      for (let n: SkeinNode | undefined = node; n; n = n.parent) {
        n.expected = n.result;
      }
      ps.changed();
      break;
    case "label": {
      if (node!.step) {
        return;
      }
      const label = await vscode.window.showInputBox({
        title: "Label this node of the Skein",
        prompt: `The label of "${node!.command}" (empty for none)`,
        value: node!.label,
      });
      if (label !== undefined) {
        node!.label = label.trim();
        ps.changed();
      }
      break;
    }
    case "edit": {
      if (!node!.parent || node!.step) {
        return;
      }
      const command = await askCommand(
        "Edit this command of the Skein",
        `The command to play instead of "${node!.command}"`,
        node!.command,
      );
      if (command !== undefined && command !== node!.command) {
        if (isStepOf(ps.current, node!)) {
          ps.current = node!;
        }
        ps.skein.edit(node!, command);
        ps.changed();
      }
      break;
    }
    case "insertBefore":
    case "insertAfter":
    case "branch": {
      const where =
        action === "insertBefore"
          ? `before "${node!.command}"`
          : action === "insertAfter"
            ? `after "${node!.command}"`
            : `in a new thread after "${node!.command}"`;
      const command = await askCommand(
        "Add a command to the Skein",
        `The command to play ${where}`,
        "",
      );
      if (command === undefined) {
        return;
      }
      const added =
        action === "insertBefore"
          ? ps.skein.insertBefore(node!, command)
          : action === "insertAfter"
            ? ps.skein.insertAfter(node!, command)
            : ps.skein.branch(node!, command);
      if (added) {
        ps.changed();
      }
      break;
    }
    case "deleteNode": {
      if (!node!.parent) {
        return;
      }
      const yes = "Delete";
      const answer = await vscode.window.showWarningMessage(
        `Delete "${node!.command}" from the Skein, keeping what follows it?`,
        { modal: true },
        yes,
      );
      if (answer === yes) {
        if (ps.current === node || isStepOf(ps.current, node!)) {
          ps.current = node!.parent;
        }
        ps.skein.removeSingle(node!);
        ps.changed();
      }
      break;
    }
    case "delete": {
      if (!node!.parent) {
        return;
      }
      const count = [...ps.skein.nodes(node!)].filter((n) => !n.step).length;
      const yes = "Delete";
      const answer = await vscode.window.showWarningMessage(
        count === 1
          ? `Delete "${node!.command}" from the Skein?`
          : `Delete "${node!.command}" and the ${count - 1} nodes after it from the Skein?`,
        { modal: true },
        yes,
      );
      if (answer === yes) {
        for (let n: SkeinNode | undefined = ps.current; n; n = n.parent) {
          if (n === node) {
            ps.current = node!.parent;
            break;
          }
        }
        ps.skein.remove(node!);
        ps.changed();
      }
      break;
    }
    case "playAll":
      await reportPlayAll(ps.projectDir);
      break;
    case "setWinning":
    case "notWinning":
      // As the Windows app does, each a toggle, though only the one that applies is offered
      if (
        node!.parent &&
        isWinning(commandOf(node!)) === (action === "notWinning")
      ) {
        ps.skein.toggleWinning(node!);
        ps.changed();
      }
      break;
    case "lock":
      ps.skein.lock(node!);
      ps.changed();
      break;
    case "unlock":
      ps.skein.unlock(node!);
      ps.changed();
      break;
    case "trim": {
      const yes = "Trim";
      const answer = await vscode.window.showWarningMessage(
        "Trim the Skein, deleting every node that is not locked?",
        {
          modal: true,
          detail:
            "Lock a thread first to keep it. The thread being played is kept too. This cannot be undone.",
        },
        yes,
      );
      if (answer === yes) {
        const deleted = ps.skein.trim(ps.current);
        ps.changed();
        void vscode.window.showInformationMessage(
          deleted === 1
            ? "Trimmed the Skein: 1 node was deleted."
            : `Trimmed the Skein: ${deleted} nodes were deleted.`,
        );
      }
      break;
    }
  }
}

/** Move a node, or copy it, with what follows it, to follow another, as dragged in the panel. */
function drop(ps: ProjectSkein, id: string, target: string, copy: boolean) {
  const node = ps.skein.find(id);
  const to = ps.skein.find(target);
  if (!node || !to) {
    return;
  }
  const done = copy ? ps.skein.copy(node, to) : ps.skein.move(node, to);
  if (done) {
    ps.changed();
  }
}

/** Whether a node is a step of a test. */
function isStepOf(node: SkeinNode, test: SkeinNode): boolean {
  return node.step && commandOf(node) === test;
}

/** A command asked for, trimmed: undefined if none is given. */
async function askCommand(
  title: string,
  prompt: string,
  value: string,
): Promise<string | undefined> {
  const command = await vscode.window.showInputBox({
    title,
    prompt,
    value,
    validateInput: (text) =>
      text.trim() ? undefined : "A command cannot be empty.",
  });
  return command?.trim() || undefined;
}

async function reportPlayAll(projectDir: string) {
  const outcome = await playAll(projectDir);
  if (outcome) {
    void vscode.window.showInformationMessage(
      outcome.differs === 0
        ? `Every thread was played: ${outcome.matches} blessed nodes say what is expected.`
        : `Every thread was played: ${outcome.differs} of ${outcome.matches + outcome.differs} blessed nodes now say something else.`,
    );
  }
}

/** Show a project's Skein. */
export async function openSkein(given?: vscode.Uri) {
  const project = await pickProject(given);
  if (!project || !extensionContext) {
    return;
  }
  const ps = projectSkein(project.dir);
  if (ps.panel) {
    ps.panel.reveal(undefined, true);
    ps.show();
    return;
  }
  const media = vscode.Uri.joinPath(extensionContext.extensionUri, "media");
  const panel = vscode.window.createWebviewPanel(
    SKEIN_VIEW_TYPE,
    `${ps.name} Skein`,
    { viewColumn: vscode.ViewColumn.Beside, preserveFocus: true },
    {
      enableScripts: true,
      retainContextWhenHidden: true,
      localResourceRoots: [media],
    },
  );
  ps.panel = panel;
  panel.webview.html = page(panel.webview, media);
  panel.webview.onDidReceiveMessage((message) => {
    if (message?.type === "ready") {
      ps.show();
    } else if (message?.type === "action") {
      void act(ps, String(message.action), String(message.id ?? ""));
    } else if (message?.type === "drop") {
      drop(
        ps,
        String(message.id ?? ""),
        String(message.target ?? ""),
        message.copy === true,
      );
    } else if (message?.type === "differences") {
      void showDifferences(ps, String(message.id ?? ""));
    }
  });
  panel.onDidDispose(() => (ps.panel = undefined));
}

/** A piece of a node's latest reply: as expected, added to it, or removed from it. */
export interface DifferencePiece {
  kind: "same" | "added" | "removed";
  text: string;
}

/**
 * How a node's latest reply differs from what is expected of it, a word at a
 * time, as Inform's intest shows it, worked out by the language server; the
 * two are compared as the node's status compares them. Empty if they match,
 * or there is no server.
 */
export async function differencesOf(
  node: SkeinNode,
): Promise<DifferencePiece[]> {
  const server = await readyServer();
  if (!server || !node.result || !node.expected) {
    return [];
  }
  const [expected, actual] = comparable(node.expected, node.result);
  const answer = await server.sendRequest<{ pieces: DifferencePiece[] }>(
    "quiddity/differences",
    { expected, actual },
  );
  return answer.pieces;
}

async function showDifferences(ps: ProjectSkein, id: string) {
  const node = ps.skein.find(id);
  if (!node) {
    return;
  }
  try {
    const pieces = await differencesOf(node);
    void ps.panel?.webview.postMessage({ type: "differences", id, pieces });
  } catch {
    // The panel shows the reply unmarked
  }
}

function page(webview: vscode.Webview, media: vscode.Uri): string {
  const nonce = crypto.randomBytes(16).toString("base64");
  const css = webview.asWebviewUri(vscode.Uri.joinPath(media, "skein.css"));
  const js = webview.asWebviewUri(vscode.Uri.joinPath(media, "skein.js"));
  return `<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta http-equiv="Content-Security-Policy" content="default-src 'none'; style-src ${webview.cspSource}; script-src 'nonce-${nonce}';">
<link rel="stylesheet" href="${css}">
</head>
<body>
<div id="toolbar">
  <button id="playAll" title="Play every thread again, from the start">Play All</button>
  <button id="trim" title="Delete every node that is not locked">Trim...</button>
  <span class="key"><span class="dot matches"></span> as expected <span class="dot differs"></span> differs <span class="dot unblessed"></span> not blessed <span class="dot unplayed"></span> not played</span>
  <span class="key">Right-click a node to edit the Skein; drag it to move it, with Ctrl to copy it.</span>
</div>
<div id="tree"></div>
<div id="details" hidden></div>
<script nonce="${nonce}" src="${js}"></script>
</body>
</html>`;
}

/** What can be done with a node from its context menu in the panel. */
const NODE_ACTIONS = [
  "play",
  "edit",
  "insertBefore",
  "insertAfter",
  "branch",
  "label",
  "bless",
  "blessThread",
  "deleteNode",
  "delete",
  "setWinning",
  "notWinning",
  "lock",
  "unlock",
];

export function registerSkein(context: vscode.ExtensionContext) {
  extensionContext = context;
  context.subscriptions.push(
    ...NODE_ACTIONS.map((action) =>
      vscode.commands.registerCommand(
        `quiddity.skein.${action}`,
        // The context of the node clicked, as the panel gives it
        (node?: { project?: string; nodeId?: string }) =>
          node?.project && node.nodeId
            ? act(projectSkein(node.project), action, node.nodeId)
            : undefined,
      ),
    ),
    vscode.commands.registerCommand(
      "quiddity.openSkein",
      (given?: vscode.Uri) => openSkein(given),
    ),
    vscode.commands.registerCommand(
      "quiddity.playAllSkein",
      async (given?: vscode.Uri) => {
        const project = await pickProject(given);
        if (project) {
          await reportPlayAll(project.dir);
        }
      },
    ),
  );
}
