import * as crypto from "node:crypto";
import * as fs from "node:fs";
import * as path from "node:path";
import * as vscode from "vscode";

import { findProjectDir } from "./project";

const OFFER_MATERIALS = "quiddity.offerMaterialsFolder";

/** A project's materials folder: Story.materials beside Story.inform. */
export function materialsDir(projectDir: string): string {
  return projectDir.replace(/\.inform$/i, ".materials");
}

/**
 * The text of a workspace file holding a project and its materials folder,
 * keeping any settings and other entries of the file it replaces.
 */
export function workspaceText(projectDir: string, previous?: string): string {
  let workspace: Record<string, unknown> = {};
  if (previous !== undefined) {
    try {
      const parsed: unknown = JSON.parse(previous);
      if (parsed && typeof parsed === "object" && !Array.isArray(parsed)) {
        workspace = parsed as Record<string, unknown>;
      }
    } catch {
      // A file that no longer reads is written afresh
    }
  }
  workspace.folders = [
    { path: projectDir },
    { path: materialsDir(projectDir) },
  ];
  return JSON.stringify(workspace, null, 2) + "\n";
}

/**
 * The workspace file for a project, kept in the extension's own storage so
 * that nothing is written beside the project but its materials folder. It is
 * named after the project, which VS Code shows as the window's title, in a
 * folder named for the project's path, so that projects of the same name in
 * different places have their own.
 */
export function workspaceFile(storage: string, projectDir: string): string {
  const key = crypto
    .createHash("sha256")
    .update(path.resolve(projectDir).toLowerCase())
    .digest("hex")
    .slice(0, 12);
  const name = path.basename(projectDir).replace(/\.inform$/i, "");
  return path.join(storage, "workspaces", key, name + ".code-workspace");
}

/**
 * Open a project in this window with its materials folder beside it, as the
 * Inform apps treat the two: the materials folder is made if there is none
 * yet, as it is where extensions, tests and released files go.
 */
export async function openProjectWithMaterials(
  context: vscode.ExtensionContext,
  projectDir: string,
) {
  const file = workspaceFile(context.globalStorageUri.fsPath, projectDir);
  try {
    fs.mkdirSync(materialsDir(projectDir), { recursive: true });
    fs.mkdirSync(path.dirname(file), { recursive: true });
    const previous = fs.existsSync(file)
      ? fs.readFileSync(file, "utf8")
      : undefined;
    fs.writeFileSync(file, workspaceText(projectDir, previous));
  } catch (err) {
    vscode.window.showErrorMessage(
      `Could not open the project: ${err instanceof Error ? err.message : String(err)}`,
    );
    return;
  }
  await vscode.commands.executeCommand(
    "vscode.openFolder",
    vscode.Uri.file(file),
  );
}

/** Ask for a project (a .inform folder) and open it with its materials. */
export async function openProject(
  context: vscode.ExtensionContext,
  given?: unknown,
) {
  let chosen = given instanceof vscode.Uri ? given : undefined;
  if (!chosen) {
    const picked = await vscode.window.showOpenDialog({
      title: "Open Inform 7 Project",
      defaultUri: vscode.workspace.workspaceFolders?.[0]?.uri,
      canSelectFiles: false,
      canSelectFolders: true,
      canSelectMany: false,
      openLabel: "Open Project",
    });
    chosen = picked?.[0];
  }
  if (!chosen) {
    return;
  }
  const projectDir = findProjectDir(chosen.fsPath);
  if (!projectDir) {
    vscode.window.showErrorMessage(
      `${path.basename(chosen.fsPath)} is not an Inform 7 project: choose a folder named Something.inform, with a Source folder in it.`,
    );
    return;
  }
  await openProjectWithMaterials(context, projectDir);
}

/**
 * When the window holds only a project's .inform folder, offer to open it
 * again with its materials folder, as Open Project does. Not offered once
 * declined for good (the quiddity.offerMaterialsFolder setting).
 */
export async function offerMaterials(context: vscode.ExtensionContext) {
  const folders = vscode.workspace.workspaceFolders ?? [];
  if (vscode.workspace.workspaceFile || folders.length !== 1) {
    return;
  }
  const projectDir = folders[0].uri.fsPath;
  if (
    !/\.inform$/i.test(projectDir) ||
    !fs.existsSync(path.join(projectDir, "Source"))
  ) {
    return;
  }
  const config = vscode.workspace.getConfiguration();
  if (!config.get<boolean>(OFFER_MATERIALS, true)) {
    return;
  }
  const name = path.basename(materialsDir(projectDir));
  const reopen = "Reopen with Materials";
  const never = "Don't Ask Again";
  const question = fs.existsSync(materialsDir(projectDir))
    ? `${name} isn't in this window. Reopen the project with its materials folder beside it?`
    : `Reopen the project with a materials folder, ${name}, beside it? It's where extensions, tests and released files go.`;
  const answer = await vscode.window.showInformationMessage(
    question,
    reopen,
    never,
  );
  if (answer === reopen) {
    await openProjectWithMaterials(context, projectDir);
  } else if (answer === never) {
    await config.update(
      OFFER_MATERIALS,
      false,
      vscode.ConfigurationTarget.Global,
    );
  }
}
