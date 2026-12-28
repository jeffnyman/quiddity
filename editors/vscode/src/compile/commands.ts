import * as path from "node:path";
import * as vscode from "vscode";

import { reloadExtensions } from "../extensions/viewer";
import { reloadIndex } from "../index/viewer";
import { readyServer } from "../server/client";
import { newProject } from "./newproject";
import { offerMaterials, openProject } from "./openproject";
import { Project, findProjectDir, listProjects, loadProject } from "./project";

/** What the language server's quiddity/build answers. */
export interface BuildResult {
  succeeded: boolean;
  /** The story file made, if one was. */
  storyFile: string | null;
  /** The Blorb made by a release, if one was. */
  blorb: string | null;
  /** How many problems the compiler found. */
  problems: number;
  /** What the tools printed. */
  output: string;
}

interface Progress {
  project: string;
  stage: string;
  percent: number | null;
}

let output: vscode.OutputChannel | undefined;

function buildOutput(): vscode.OutputChannel {
  output ??= vscode.window.createOutputChannel("Quiddity Build");
  return output;
}

/**
 * The project to work on: the one a command was given (from the Explorer), or
 * the one the active editor is in, or the only one in the workspace, or the
 * one chosen from those in it.
 */
export async function pickProject(
  given?: vscode.Uri,
): Promise<Project | undefined> {
  const fromGiven = given?.scheme === "file" && findProjectDir(given.fsPath);
  if (fromGiven) {
    return loadProject(fromGiven);
  }
  const active = vscode.window.activeTextEditor?.document.uri;
  const fromEditor = active?.scheme === "file" && findProjectDir(active.fsPath);
  if (fromEditor) {
    return loadProject(fromEditor);
  }
  const candidates: string[] = [];
  for (const folder of vscode.workspace.workspaceFolders ?? []) {
    const dir = findProjectDir(folder.uri.fsPath);
    if (dir) {
      candidates.push(dir);
    }
    candidates.push(...listProjects(folder.uri.fsPath));
  }
  const unique = [...new Set(candidates)];
  if (unique.length === 0) {
    void vscode.window.showErrorMessage(
      "No Inform 7 project was found. Open a file in an .inform folder, or a workspace holding one.",
    );
    return undefined;
  }
  if (unique.length === 1) {
    return loadProject(unique[0]);
  }
  const choice = await vscode.window.showQuickPick(
    unique.map((dir) => ({ label: path.basename(dir), description: dir })),
    { placeHolder: "Which Inform 7 project?" },
  );
  return choice ? loadProject(choice.description!) : undefined;
}

/**
 * Build a project, as the Inform apps' Go and Release do, with the language
 * server: in the format its settings give, into its Build folder, writing its
 * Index; and on release, bound into a Blorb, copied to its Release folder.
 * The problems found go to the Problems panel, and what the tools printed to
 * the Quiddity Build output. Resolves with what the server answered, or
 * undefined if the build could not be made at all.
 */
export async function build(
  release: boolean,
  given?: vscode.Uri,
): Promise<BuildResult | undefined> {
  const project = await pickProject(given);
  if (!project) {
    return undefined;
  }
  const server = await readyServer();
  if (!server) {
    return undefined;
  }
  await vscode.workspace.saveAll(false);
  const projectUri = vscode.Uri.file(project.dir).toString();
  const out = buildOutput();
  out.appendLine(
    `== ${release ? "Releasing" : "Building"} ${project.name} (${project.dir})`,
  );

  let result: BuildResult | undefined;
  await vscode.window.withProgress(
    {
      location: vscode.ProgressLocation.Notification,
      title: `Quiddity: ${release ? "releasing" : "building"} ${project.name}`,
      cancellable: true,
    },
    async (progress, token) => {
      const listening = server.onNotification(
        "quiddity/progress",
        (p: Progress) => {
          if (
            vscode.Uri.parse(p.project).fsPath ===
            vscode.Uri.parse(projectUri).fsPath
          ) {
            progress.report({
              message:
                p.percent === null ? p.stage : `${p.stage} (${p.percent}%)`,
            });
          }
        },
      );
      try {
        result = await server.sendRequest<BuildResult>(
          "quiddity/build",
          { uri: projectUri, release },
          token,
        );
      } catch (e) {
        if (!token.isCancellationRequested) {
          out.appendLine(
            `== Failed: ${e instanceof Error ? e.message : String(e)}`,
          );
          void vscode.window.showErrorMessage(
            `Quiddity could not build ${project.name}: ${e instanceof Error ? e.message : String(e)}`,
          );
        } else {
          out.appendLine("== Cancelled");
        }
      } finally {
        listening.dispose();
      }
    },
  );
  if (!result) {
    return undefined;
  }

  out.append(result.output);
  reloadIndex(project.dir);
  reloadExtensions(project.dir);
  const made = result.blorb ?? result.storyFile;
  if (result.succeeded && made) {
    out.appendLine(`== Done: ${made}`);
    void vscode.window.showInformationMessage(
      `Built ${project.name}: ${path.relative(project.dir, made)}.`,
    );
  } else {
    out.appendLine("== Failed");
    const show = result.problems > 0 ? "Show Problems" : "Show Output";
    void vscode.window
      .showErrorMessage(
        result.problems === 0
          ? `${project.name} did not build.`
          : `${project.name} did not build: ${result.problems === 1 ? "1 problem" : `${result.problems} problems`}.`,
        show,
      )
      .then((answer) => {
        if (answer === "Show Problems") {
          void vscode.commands.executeCommand(
            "workbench.actions.view.problems",
          );
        } else if (answer === "Show Output") {
          out.show(true);
        }
      });
  }
  return result;
}

export function registerCompileCommands(context: vscode.ExtensionContext) {
  context.subscriptions.push(
    vscode.commands.registerCommand("quiddity.newProject", (given?: unknown) =>
      newProject(context, given),
    ),
    vscode.commands.registerCommand("quiddity.openProject", (given?: unknown) =>
      openProject(context, given),
    ),
    vscode.commands.registerCommand("quiddity.build", (given?: vscode.Uri) =>
      build(false, given),
    ),
    vscode.commands.registerCommand("quiddity.release", (given?: vscode.Uri) =>
      build(true, given),
    ),
  );
  void offerMaterials(context);
}
