import * as fs from "node:fs";
import * as path from "node:path";
import * as vscode from "vscode";

import { PagePanel, Site } from "../common/pages";
import { pickProject } from "../compile/commands";
import { imagery, imageryRewrite, openDocumentationLink } from "../docs/viewer";
import { openExtensionLink } from "../extensions/viewer";

/**
 * Shows a project's Index, the reports the compiler writes into its Index
 * folder when it is built: Welcome, Contents, Actions, Kinds, Phrasebook,
 * Rules, Scenes and World, with a page of details for each action.
 *
 * Beyond what the manuals need, the Index uses the apps' own schemes:
 * inform:/doc_images/... and the like for images that come with Inform, not
 * the project; inform:/wi_3_2.html for links into the manuals; and
 * source:story.ni#lineN to show a line of the source; and
 * inform://Extensions/Documentation/Author/Title.html for an extension's
 * documentation. Its scripts navigate
 * with window.location and read ?segmentN queries, both seen to by the page
 * panel.
 */
export const INDEX_VIEW_TYPE = "quiddity.index";

const REPORTS = [
  "Welcome",
  "Contents",
  "Actions",
  "Kinds",
  "Phrasebook",
  "Rules",
  "Scenes",
  "World",
];

export function indexSite(
  projectDir: string,
  images: string | undefined,
): Site {
  const root = path.join(projectDir, "Index");
  const name = path.basename(projectDir).replace(/\.inform$/i, "");
  return {
    viewType: INDEX_VIEW_TYPE,
    title: `${name} Index`,
    root,
    resourceRoots: images ? [root, images] : [root],
    home: "Welcome.html",
    pageTitle: (page) =>
      `${name} Index: ${page.startsWith("Details/") ? "Action Details" : path.basename(page, ".html")}`,
    contents: REPORTS.filter((r) =>
      fs.existsSync(path.join(root, `${r}.html`)),
    ).map((r) => ({ label: r, page: `${r}.html` })),
    rewrite: imageryRewrite(images),
    onLink: (href) => void followLink(projectDir, href),
  };
}

/** The apps' own links: into the source, and into the manuals. */
async function followLink(projectDir: string, href: string) {
  const source = /^source:([^#]+)#line(\d+)$/.exec(href);
  if (source) {
    await showSourceLine(
      projectDir,
      decodeURIComponent(source[1]),
      Number(source[2]),
    );
    return;
  }
  if (await openExtensionLink(projectDir, href)) {
    return;
  }
  await openDocumentationLink(href);
}

/** Show a line of a file in the project's Source folder, selected. */
export async function showSourceLine(
  projectDir: string,
  file: string,
  line: number,
) {
  const sourceDir = path.join(projectDir, "Source");
  const target = path.resolve(sourceDir, file);
  if (
    path.relative(sourceDir, target).startsWith("..") ||
    !fs.existsSync(target)
  ) {
    return;
  }
  const uri = vscode.Uri.file(target);
  const visible = vscode.window.visibleTextEditors.find(
    (e) => e.document.uri.fsPath.toLowerCase() === target.toLowerCase(),
  );
  const editor = await vscode.window.showTextDocument(uri, {
    viewColumn: visible?.viewColumn ?? vscode.ViewColumn.One,
  });
  const range = editor.document.lineAt(
    Math.min(Math.max(line - 1, 0), editor.document.lineCount - 1),
  ).range;
  editor.selection = new vscode.Selection(range.start, range.end);
  editor.revealRange(range, vscode.TextEditorRevealType.InCenter);
}

/** Show the Index again if it is open for a project, after a build has rewritten it. */
export function reloadIndex(projectDir: string) {
  const panel = PagePanel.get(INDEX_VIEW_TYPE);
  if (panel?.site.root === path.join(projectDir, "Index")) {
    panel.reload();
  }
}

export async function openIndex() {
  const project = await pickProject();
  if (!project) {
    return;
  }
  const welcome = path.join(project.dir, "Index", "Welcome.html");
  if (!fs.existsSync(welcome)) {
    const build = "Build";
    const answer = await vscode.window.showInformationMessage(
      `${project.name} has no Index yet. It is written when the project is built.`,
      build,
    );
    if (answer !== build) {
      return;
    }
    await vscode.commands.executeCommand("quiddity.build");
    if (!fs.existsSync(welcome)) {
      return;
    }
  }
  PagePanel.open(indexSite(project.dir, await imagery()));
}

export function registerIndex(context: vscode.ExtensionContext) {
  context.subscriptions.push(
    vscode.commands.registerCommand("quiddity.openIndex", openIndex),
  );
}
