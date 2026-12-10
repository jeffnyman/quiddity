import * as crypto from "node:crypto";
import * as path from "node:path";
import * as vscode from "vscode";
import type { LanguageClient } from "vscode-languageclient/node";

import { build, pickProject } from "../compile/commands";
import { readyServer } from "../server/client";
import { skeinRecorder } from "../skein/view";

/**
 * Plays a story file in a panel, with Quiddity's own interpreter, Ephemeris,
 * which runs in the language server: Glulx, and the Z-machine's versions 5
 * and 8. The server runs the story until it waits for input and sends what
 * it did, as events, which the panel's script draws (media/play.js); what the
 * player types goes back to the server, and so on.
 *
 * Story files open in a player of their own, as an editor for them; the Play
 * command builds a project and plays it in the project's player.
 */
export const PLAYER_VIEW_TYPE = "quiddity.player";

/** What a story did, and what it waits for: Quiddity's SessionPause, as JSON. */
export interface Pause {
  reason: "AwaitingInput" | "BudgetExceeded" | "Ended";
  events: { event: string; [key: string]: unknown }[];
  requests: {
    request: string;
    window?: number;
    usage?: string;
    forWriting?: boolean;
    defaultName?: string;
  }[];
  timerMilliseconds: number | null;
  mainWindow: number | null;
}

/** A turn the story played: the command (none for the opening), and what it printed. */
export interface Turn {
  command: string | null;
  transcript: string;
  ended?: boolean;
}

interface Opened {
  session: number;
  format: "glulx" | "zmachine";
  pause: Pause;
  turns?: Turn[];
}

/** Told what is played, as a Skein records it. */
export interface PlayRecorder {
  /** The story was started from its beginning: the turns played, its opening first. */
  started(turns: Turn[]): void;
  /** A command was typed, and the story printed this in reply, the command first. */
  played(command: string, printed: string): void;
}

/** How a player plays its story. */
export interface PlayOptions {
  /** Whether the clock and random numbers are fixed, so that it plays the same way every time. */
  fixed?: boolean;
  /** Told what is played. */
  recorder?: PlayRecorder;
}

/** What a story printed in its main window during a pause. */
export function printedText(pause: Pause): string {
  let main = pause.mainWindow;
  if (main === null || main === undefined) {
    const opened = pause.events.find(
      (e) => e.event === "windowOpened" && e.kind === "Buffer",
    );
    main = opened ? Number(opened.window) : null;
  }
  return pause.events
    .filter((e) => e.event === "textPrinted" && e.window === main)
    .map((e) => String(e.text))
    .join("");
}

const players = new Map<string, Player>();

/** The pane's size in characters, and a character's size in pixels. */
interface ScreenSize {
  width: number;
  height: number;
  cellWidth: number;
  cellHeight: number;
}

/** A picture or sound of the story, as the server gives it. */
interface Resource {
  mediaType: string;
  chunkType: string;
  data: string;
}

/** A story file being played in a webview. */
export class Player {
  private session: number | undefined;
  private server: LanguageClient | undefined;
  private turn: vscode.CancellationTokenSource | undefined;
  private ready: Promise<void>;
  private disposed = false;
  private readonly pauses = new vscode.EventEmitter<Pause>();
  /** Each pause, as it comes, for the tests. */
  readonly onPause = this.pauses.event;
  /** The last pause, if the story has paused. */
  lastPause: Pause | undefined;
  /** How it plays: set before it starts. */
  options: PlayOptions = {};
  /** The pane's size in characters, and a character's in pixels, as it last said. */
  private size: ScreenSize | undefined;
  /** A size to tell the story of once its turn is over. */
  private resizeWhenIdle = false;

  constructor(
    readonly panel: vscode.WebviewPanel,
    readonly storyFile: string,
    extensionUri: vscode.Uri,
  ) {
    const media = vscode.Uri.joinPath(extensionUri, "media");
    panel.webview.options = {
      enableScripts: true,
      localResourceRoots: [media],
    };
    panel.webview.html = page(panel.webview, media);
    let isReady: () => void = () => {};
    this.ready = new Promise((resolve) => (isReady = resolve));
    panel.webview.onDidReceiveMessage((message) => {
      if (message?.type === "ready") {
        this.size = message.size as ScreenSize | undefined;
        isReady();
      } else if (message?.type === "input") {
        void this.send(message.input as Record<string, unknown>);
      } else if (message?.type === "size") {
        this.size = message.size as ScreenSize;
        void this.resize();
      } else if (message?.type === "resource") {
        void this.giveResource(String(message.kind), Number(message.number));
      }
    });
    panel.onDidDispose(() => this.dispose());
    players.set(key(storyFile), this);
  }

  /**
   * Play the story from its start, ending any play of it there was; first
   * playing some commands, if given, as a Skein replays a thread.
   */
  async start(commands?: string[]): Promise<void> {
    await this.close();
    await this.ready;
    const server = await readyServer();
    if (!server || this.disposed) {
      return;
    }
    this.server = server;
    void this.panel.webview.postMessage({ type: "start" });
    const opened = await this.request<Opened>("quiddity/play/open", {
      storyFile: this.storyFile,
      fixed: this.options.fixed ?? false,
      ...(this.size ?? {}),
      ...(commands ? { commands } : {}),
    });
    if (opened) {
      this.session = opened.session;
      this.show(opened.pause);
      this.options.recorder?.started(
        opened.turns ?? [
          { command: null, transcript: printedText(opened.pause) },
        ],
      );
    }
  }

  /** Answer the story with what the player gave, in a turn which can be stopped. */
  async send(input: Record<string, unknown>): Promise<Pause | undefined> {
    if (this.session === undefined) {
      return undefined;
    }
    const result = await this.request<{ pause: Pause }>("quiddity/play/send", {
      session: this.session,
      input,
    });
    if (result) {
      this.show(result.pause);
      if (input.kind === "line") {
        this.options.recorder?.played(
          String(input.text ?? ""),
          printedText(result.pause),
        );
      }
    }
    return result?.pause;
  }

  /**
   * Tell the story the pane's new size, if it waits for input; if it is in the middle of
   * a turn, once the turn is over.
   */
  private async resize() {
    if (this.session === undefined || !this.size || this.ended()) {
      return;
    }
    if (this.turn) {
      this.resizeWhenIdle = true;
      return;
    }
    this.resizeWhenIdle = false;
    await this.send({
      kind: "resize",
      width: this.size.width,
      height: this.size.height,
    });
  }

  private ended() {
    return this.lastPause?.reason === "Ended";
  }

  /** Give the pane a picture or sound it asks for, by kind and number, or null. */
  private async giveResource(kind: string, number: number) {
    let resource: Resource | null = null;
    try {
      if (this.server && this.session !== undefined) {
        resource = await this.server.sendRequest<Resource | null>(
          "quiddity/play/resource",
          { session: this.session, kind, number },
        );
      }
    } catch {
      resource = null;
    }
    if (!this.disposed) {
      void this.panel.webview.postMessage({
        type: "resource",
        kind,
        number,
        resource,
      });
    }
  }

  /** Stop a story which runs on without asking for input. */
  interrupt() {
    this.turn?.cancel();
  }

  private async request<T>(
    method: string,
    params: object,
  ): Promise<T | undefined> {
    const server = this.server;
    if (!server) {
      return undefined;
    }
    const turn = new vscode.CancellationTokenSource();
    this.turn = turn;
    void vscode.commands.executeCommand(
      "setContext",
      "quiddity.storyRunning",
      true,
    );
    try {
      return await server.sendRequest<T>(method, params, turn.token);
    } catch (e) {
      if (!this.disposed) {
        void this.panel.webview.postMessage(
          turn.token.isCancellationRequested
            ? { type: "interrupted" }
            : {
                type: "failed",
                message: `The story could not be played: ${e instanceof Error ? e.message : String(e)}`,
              },
        );
      }
      return undefined;
    } finally {
      turn.dispose();
      if (this.turn === turn) {
        this.turn = undefined;
        void vscode.commands.executeCommand(
          "setContext",
          "quiddity.storyRunning",
          false,
        );
        if (this.resizeWhenIdle) {
          void this.resize();
        }
      }
    }
  }

  private show(pause: Pause) {
    if (this.disposed) {
      return;
    }
    void this.panel.webview.postMessage({ type: "pause", pause });
    this.lastPause = pause;
    this.pauses.fire(pause);
    const file = pause.requests.find((r) => r.request === "fileName");
    if (file) {
      void this.askForFile(file);
    }
  }

  /** The story asks for a file, to save or restore a game, say: ask the player. */
  private async askForFile(request: Pause["requests"][number]) {
    const what =
      request.usage === "SavedGame"
        ? "saved game"
        : request.usage === "Transcript"
          ? "transcript"
          : request.usage === "InputRecord"
            ? "record of commands"
            : "file";
    const name = await vscode.window.showInputBox({
      title: request.forWriting ? `Save a ${what}` : `Open a ${what}`,
      prompt: `The name of the ${what}, in ${path.dirname(this.storyFile)}`,
      value: request.defaultName ?? "",
      ignoreFocusOut: true,
    });
    await this.send({ kind: "fileName", name: name ?? null });
  }

  private async close() {
    this.interrupt();
    const session = this.session;
    this.session = undefined;
    if (session !== undefined && this.server?.isRunning()) {
      try {
        await this.server.sendRequest("quiddity/play/close", { session });
      } catch {
        // Gone with the server
      }
    }
  }

  dispose() {
    if (this.disposed) {
      return;
    }
    this.disposed = true;
    void this.close();
    this.pauses.dispose();
    if (players.get(key(this.storyFile)) === this) {
      players.delete(key(this.storyFile));
    }
  }
}

function key(file: string): string {
  const full = path.resolve(file);
  return process.platform === "linux" ? full : full.toLowerCase();
}

function page(webview: vscode.Webview, media: vscode.Uri): string {
  const nonce = crypto.randomBytes(16).toString("base64");
  const css = webview.asWebviewUri(vscode.Uri.joinPath(media, "play.css"));
  const js = webview.asWebviewUri(vscode.Uri.joinPath(media, "play.js"));
  const mod = webview.asWebviewUri(vscode.Uri.joinPath(media, "mod.js"));
  return `<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta http-equiv="Content-Security-Policy" content="default-src 'none'; style-src ${webview.cspSource}; img-src data:; script-src 'nonce-${nonce}';">
<link rel="stylesheet" href="${css}">
</head>
<body>
<div id="screen"></div>
<div id="notice" hidden></div>
<script nonce="${nonce}" src="${mod}"></script>
<script nonce="${nonce}" src="${js}"></script>
</body>
</html>`;
}

/** The player of a story file, if one is open. */
export function playerOf(storyFile: string): Player | undefined {
  return players.get(key(storyFile));
}

/**
 * Play a story file in a panel beside the source, from its start, or from
 * the end of a thread of commands.
 */
export async function playStoryFile(
  context: vscode.ExtensionContext,
  storyFile: string,
  options: PlayOptions = {},
  commands?: string[],
): Promise<Player> {
  let player = playerOf(storyFile);
  if (player) {
    player.panel.reveal(undefined, true);
  } else {
    const panel = vscode.window.createWebviewPanel(
      PLAYER_VIEW_TYPE,
      `Play ${path.basename(path.dirname(path.dirname(storyFile))).replace(/\.inform$/i, "") || path.basename(storyFile)}`,
      { viewColumn: vscode.ViewColumn.Beside, preserveFocus: false },
      { retainContextWhenHidden: true },
    );
    player = new Player(panel, storyFile, context.extensionUri);
  }
  player.options = options;
  await player.start(commands);
  return player;
}

/**
 * Build a project, and play what it made, recording the play in its Skein:
 * from its start, or from the end of a thread of the Skein.
 */
export async function play(
  context: vscode.ExtensionContext,
  given?: vscode.Uri,
  commands?: string[],
): Promise<Player | undefined> {
  const project = await pickProject(given);
  if (!project) {
    return undefined;
  }
  const result = await build(false, vscode.Uri.file(project.dir));
  if (!result?.succeeded || !result.storyFile) {
    return undefined;
  }
  return playStoryFile(
    context,
    result.storyFile,
    { fixed: true, recorder: skeinRecorder(project.dir) },
    commands,
  );
}

class StoryDocument implements vscode.CustomDocument {
  constructor(readonly uri: vscode.Uri) {}
  dispose() {}
}

/** Story files open in a player. */
class StoryPlayerProvider implements vscode.CustomReadonlyEditorProvider<StoryDocument> {
  constructor(private readonly context: vscode.ExtensionContext) {}

  openCustomDocument(uri: vscode.Uri): StoryDocument {
    return new StoryDocument(uri);
  }

  async resolveCustomEditor(
    document: StoryDocument,
    panel: vscode.WebviewPanel,
  ): Promise<void> {
    const player = new Player(
      panel,
      document.uri.fsPath,
      this.context.extensionUri,
    );
    await player.start();
  }
}

export function registerPlayer(context: vscode.ExtensionContext) {
  context.subscriptions.push(
    vscode.window.registerCustomEditorProvider(
      "quiddity.storyFile",
      new StoryPlayerProvider(context),
      {
        webviewOptions: { retainContextWhenHidden: true },
        supportsMultipleEditorsPerDocument: false,
      },
    ),
    vscode.commands.registerCommand(
      "quiddity.play",
      (given?: vscode.Uri, commands?: unknown) =>
        play(
          context,
          given,
          Array.isArray(commands) ? commands.map(String) : undefined,
        ),
    ),
    vscode.commands.registerCommand("quiddity.restartStory", async () => {
      const active = [...players.values()].find((p) => p.panel.active);
      await active?.start();
    }),
    vscode.commands.registerCommand("quiddity.stopStory", () => {
      for (const player of players.values()) {
        if (player.panel.active) {
          player.interrupt();
        }
      }
    }),
  );
}
