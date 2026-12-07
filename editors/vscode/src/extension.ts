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
} from "./extensions/viewer";
import { registerIndex } from "./index/viewer";
import {
  onServerRunning,
  registerLanguageServer,
  stopLanguageServer,
} from "./server/client";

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

  return {
    build,
    documentation,
    changeExtension: (project, action, extension, confirmed) =>
      changeExtension(loadProject(project), action, extension, confirmed),
  };
}

export function deactivate(): Promise<void> {
  return stopLanguageServer();
}
