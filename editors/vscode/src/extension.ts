import * as vscode from "vscode";

import { registerOutline } from "./common/symbols";
import { Inform7FoldingProvider } from "./inform7/folding";
import { outlineInform6 } from "./inform6/outline";
import { outlineInform7 } from "./inform7/outline";
import {
  onServerRunning,
  registerLanguageServer,
  stopLanguageServer,
} from "./server/client";

export function activate(context: vscode.ExtensionContext) {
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
}

export function deactivate(): Promise<void> {
  return stopLanguageServer();
}
