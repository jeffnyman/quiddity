import * as vscode from "vscode";

import { registerPageCommands } from "./common/pages";
import { registerOutline } from "./common/symbols";
import {
  BuildResult,
  build,
  registerCompileCommands,
} from "./compile/commands";
import { Documentation, documentation, registerDocs } from "./docs/viewer";
import { outlineInform6 } from "./inform6/outline";
import { Inform7FoldingProvider } from "./inform7/folding";
import { outlineInform7 } from "./inform7/outline";
import { loadProject } from "./compile/project";
import {
  ExtensionResult,
  changeExtension,
  registerExtensions,
  testExtension,
} from "./extensions/viewer";
import { registerIndex } from "./index/viewer";
import {
  differencesOf,
  playAll,
  projectSkein,
  registerSkein,
} from "./skein/view";
import { Player, play, playStoryFile, registerPlayer } from "./play/player";
import {
  onServerRunning,
  registerLanguageServer,
  stopLanguageServer,
} from "./server/client";
import {
  TestsResult,
  matchTranscript,
  registerTesting,
  runProjectTests,
} from "./testing/controller";

/** What the extension offers other code, such as its own tests. */
export interface QuiddityApi {
  /** Build a project, or release it. */
  build(
    release: boolean,
    project: vscode.Uri,
  ): Promise<BuildResult | undefined>;
  /** The manuals, made if they have not been. */
  documentation(): Promise<Documentation | undefined>;
  /** Install, uninstall or modernise an extension in a project, showing the report. */
  changeExtension(
    project: string,
    action: "install" | "uninstall" | "modernise",
    extension: string,
    confirmed?: boolean,
  ): Promise<ExtensionResult | undefined>;
  /** Test, bless, rebless or curse an extension's cases (command -test and so on), showing intest's report. */
  testExtension(
    project: string,
    extension: string,
    command: string,
    testCase?: string,
  ): Promise<ExtensionResult | undefined>;
  /** Play a story file in a panel. */
  play(storyFile: string): Promise<Player>;
  /** Run tests of a project, its "Test ... with" scripts, by name. */
  runTests(project: string, names: string[]): Promise<TestsResult | undefined>;
  /** Build a project, and play it, recording the play in its Skein; from the end of a thread, if given. */
  playProject(
    project: string,
    commands?: string[],
  ): Promise<Player | undefined>;
  /** A project's Skein, and the node being played. */
  skein(project: string): ReturnType<typeof projectSkein>;
  /** Play every thread of a project's Skein again. */
  playAll(project: string): ReturnType<typeof playAll>;
  /** Compare a test's transcript with what is expected of it, as intest does. */
  matchTranscript: typeof matchTranscript;
  /** How a Skein node's latest reply differs from what is expected of it. */
  differencesOf: typeof differencesOf;
}

export function activate(context: vscode.ExtensionContext): QuiddityApi {
  context.subscriptions.push(new Inform7FoldingProvider());
  context.subscriptions.push(
    registerOutline(["inform6", "inform6template"], outlineInform6),
  );

  // The outline of Inform 7 source is the language server's; without the
  // server, the extension gives its own, so that there is always one
  let fallback: vscode.Disposable | undefined;
  context.subscriptions.push(
    onServerRunning((running) => {
      if (running) {
        fallback?.dispose();
        fallback = undefined;
      } else {
        fallback ??= registerOutline(
          ["inform7", "inform7extension"],
          outlineInform7,
        );
      }
    }),
    { dispose: () => fallback?.dispose() },
  );

  registerLanguageServer(context);
  registerCompileCommands(context);
  context.subscriptions.push(...registerPageCommands());
  registerDocs(context);
  registerIndex(context);
  registerExtensions(context);
  registerPlayer(context);
  registerTesting(context);
  registerSkein(context);

  return {
    build,
    documentation,
    changeExtension: (project, action, extension, confirmed) =>
      changeExtension(loadProject(project), action, extension, confirmed),
    testExtension: (project, extension, command, testCase) =>
      testExtension(
        loadProject(project),
        extension,
        command,
        testCase ?? "all",
      ),
    play: (storyFile) => playStoryFile(context, storyFile),
    runTests: (project, names) => runProjectTests(project, names),
    playProject: (project, commands) =>
      play(context, vscode.Uri.file(project), commands),
    skein: projectSkein,
    playAll,
    matchTranscript,
    differencesOf,
  };
}

export function deactivate(): Promise<void> {
  return stopLanguageServer();
}
