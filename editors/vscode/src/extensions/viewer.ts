import * as fs from "node:fs";
import * as path from "node:path";
import * as vscode from "vscode";

import { PagePanel, Site } from "../common/pages";
import { build, pickProject } from "../compile/commands";
import { Project, loadProject } from "../compile/project";
import {
  documentationInverts,
  imagery,
  imageryRewrite,
  openDocumentationLink,
} from "../docs/viewer";
import { readyServer } from "../server/client";

/**
 * Shows a project's extensions, as the Inform apps do: the pages which
 * building a project writes into its .materials folder
 * (Extensions/Reserved/Documentation), listing the extensions it has and
 * uses, with each one's documentation, and buttons to install, uninstall and
 * modernise them.
 *
 * Those buttons, and the Install Extension command, work in two steps, as in
 * the apps: the language server first reports what would be done, as a page
 * shown here, and does it only once the page's own button confirms it.
 * Installing or uninstalling writes the pages again.
 */
export const EXTENSIONS_VIEW_TYPE = "quiddity.extensions";

type Action = "install" | "uninstall" | "modernise";

/** What the language server's quiddity/extension answers. */
export interface ExtensionResult {
  succeeded: boolean;
  /** The report, an HTML page, if inbuild wrote one. */
  report: string | null;
  output: string;
}

/** The reports shown, by their page names, and the change each would confirm, if any. */
const reports = new Map<
  string,
  { html: string; project: Project; action?: Action; extension?: string }
>();
let reportCount = 0;

/** Story.inform's own extensions are in Story.materials/Extensions. */
export function materialsFolder(projectDir: string): string {
  return projectDir.replace(/\.inform$/i, ".materials");
}

/** The folder of a project's extension pages. */
export function extensionPages(projectDir: string): string {
  return path.join(
    materialsFolder(projectDir),
    "Extensions",
    "Reserved",
    "Documentation",
  );
}

/**
 * The page of a project's extension pages a link names, relative to their
 * folder, if it is one of them:
 *
 * - inform:/Extensions/Reserved/Documentation/Extensions.html, as the pages
 *   link to each other, from the materials folder;
 * - inform://Extensions/Documentation/Author/Title.html, as the Index links
 *   to an extension's documentation, which is now in Author/Title-vN/;
 * - the absolute path of a page, as the reports link to one.
 */
export function extensionPage(
  projectDir: string,
  href: string,
): string | undefined {
  const root = extensionPages(projectDir);
  let link = href;
  try {
    link = decodeURI(href);
  } catch {
    // Leave it as given
  }
  link = link.replace(/#.*$/, "");
  let file: string | undefined;
  const materials = /^inform:\/Extensions\/(.+)$/i.exec(link);
  const index =
    /^inform:\/\/Extensions\/Documentation\/([^/]+)\/([^/]+)\.html$/i.exec(
      link,
    );
  if (materials) {
    file = path.join(materialsFolder(projectDir), "Extensions", materials[1]);
  } else if (index) {
    file = extensionIndexPage(root, index[1], index[2]);
  } else if (path.isAbsolute(link) || /^[a-z]:[\\/]/i.test(link)) {
    file = path.resolve(link);
  }
  if (!file) {
    return undefined;
  }
  const page = path.relative(root, file);
  if (page.startsWith("..") || path.isAbsolute(page) || !fs.existsSync(file)) {
    return undefined;
  }
  return page.split(path.sep).join("/");
}

/** The front page of an extension's documentation: Author/Title-vN/index.html, or Author/Title/index.html. */
function extensionIndexPage(
  root: string,
  author: string,
  title: string,
): string | undefined {
  const folder = path.join(root, author);
  let entries: string[];
  try {
    entries = fs.readdirSync(folder);
  } catch {
    return undefined;
  }
  const lower = title.toLowerCase();
  const found = entries.find(
    (e) =>
      e.toLowerCase() === lower || e.toLowerCase().startsWith(lower + "-v"),
  );
  return found ? path.join(folder, found, "index.html") : undefined;
}

/**
 * The page holding an example, with its #fragment, for a link to its page of
 * its own (eg_1.html, or eg_1.html#egA) which was not written. An extension
 * whose documentation is in one file has its examples on the pages of their
 * sections, each beneath an anchor egA, egB and so on, but its pages still
 * link to eg_N.html for the Nth, as upstream's do.
 */
export function examplePage(
  root: string,
  page: string,
  hash: string,
): string | undefined {
  const m = /^(.*\/)?eg_([^/]+)\.html$/i.exec(page);
  if (!m) {
    return undefined;
  }
  const folder = m[1] ?? "";
  const insignia =
    /^eg(.+)$/.exec(hash)?.[1] ??
    (/^\d+$/.test(m[2]) ? lettered(Number(m[2])) : m[2]);
  const anchor = new RegExp(`\\bid=["']?eg${insignia}["'\\s>]`);
  let pages: string[];
  try {
    pages = fs.readdirSync(path.join(root, folder));
  } catch {
    return undefined;
  }
  const found = pages
    .filter((p) => /\.html$/i.test(p))
    .find((p) =>
      anchor.test(fs.readFileSync(path.join(root, folder, p), "utf8")),
    );
  return found ? `${folder}${found}#eg${insignia}` : undefined;
}

/** The letters of the Nth example: A to Z, then 2A to 2Z, and so on. */
function lettered(n: number): string {
  let p = 1;
  while (n > 26) {
    p += 1;
    n -= 26;
  }
  return (p > 1 ? String(p) : "") + String.fromCharCode(64 + n);
}

function site(project: Project, images: string | undefined): Site {
  const root = extensionPages(project.dir);
  const self: Site = {
    viewType: EXTENSIONS_VIEW_TYPE,
    title: `${project.name} Extensions`,
    root,
    resourceRoots: images ? [root, images] : [root],
    home: "Extensions.html",
    contents: [
      { label: "Extensions in this Project", page: "Extensions.html" },
    ],
    invertWhenDark: documentationInverts,
    rewrite: imageryRewrite(images),
    read: (page) => reports.get(page)?.html,
    missing: (page, hash) => examplePage(root, page, hash),
    onLink: (href, from) => void followLink(project, href, from),
    onProject: (call, args) => void projectCall(project, call, args),
  };
  return self;
}

async function followLink(project: Project, href: string, from: PagePanel) {
  const page = extensionPage(project.dir, href);
  if (page) {
    PagePanel.open(from.site, page + hashOf(href), from.panel.viewColumn);
    return;
  }
  const source = /^source:(.+)#line(\d+)$/.exec(href);
  if (source) {
    await showFile(sourceFile(project.dir, source[1]), Number(source[2]));
    return;
  }
  await openDocumentationLink(href);
}

/**
 * The file a source: link names. The path is as the build was given it, so a
 * project built from the command line by a relative path gives its own
 * extensions relative to where that was: taken here as the folder the project
 * is in, beside its .materials folder.
 */
export function sourceFile(projectDir: string, link: string): string {
  let file = link;
  try {
    file = decodeURI(link);
  } catch {
    // Leave it as given
  }
  return path.isAbsolute(file) || /^[a-z]:[\\/]/i.test(file)
    ? file
    : path.resolve(path.dirname(projectDir), file);
}

function hashOf(href: string): string {
  const hash = /#(.*)$/.exec(href)?.[1];
  return hash ? `#${hash}` : "";
}

/** Open a file at a line, or reveal a folder in the system's file manager. */
async function showFile(file: string, line = 1) {
  if (!fs.existsSync(file)) {
    return;
  }
  if (fs.statSync(file).isDirectory()) {
    await vscode.commands.executeCommand(
      "revealFileInOS",
      vscode.Uri.file(file),
    );
    return;
  }
  const editor = await vscode.window.showTextDocument(vscode.Uri.file(file), {
    viewColumn: vscode.ViewColumn.One,
  });
  const range = editor.document.lineAt(
    Math.min(Math.max(line - 1, 0), editor.document.lineCount - 1),
  ).range;
  editor.selection = new vscode.Selection(range.start, range.start);
  editor.revealRange(range, vscode.TextEditorRevealType.InCenter);
}

/** The pages' window.Project calls. */
async function projectCall(project: Project, call: string, args: string[]) {
  switch (call) {
    case "install":
    case "uninstall":
    case "modernise":
      if (args[0]) {
        await changeExtension(project, call, args[0]);
      }
      break;
    case "confirmAction": {
      const shown = PagePanel.get(EXTENSIONS_VIEW_TYPE)?.page;
      const report = shown === undefined ? undefined : reports.get(shown);
      if (report?.action && report.extension) {
        await changeExtension(
          report.project,
          report.action,
          report.extension,
          true,
        );
      }
      break;
    }
    case "openFile":
      if (args[0]) {
        await showFile(args[0]);
      }
      break;
    case "test":
      if (args[0] && args[1]) {
        await testExtension(project, args[0], args[1], args[2] || "all");
      }
      break;
  }
}

/**
 * Install, uninstall or modernise an extension in a project with the
 * language server, and show its report: what would be done, with a button
 * to confirm it, or, once confirmed, what was done.
 */
export async function changeExtension(
  project: Project,
  action: Action,
  extension: string,
  confirmed = false,
): Promise<ExtensionResult | undefined> {
  const server = await readyServer();
  if (!server) {
    return undefined;
  }
  let result: ExtensionResult;
  try {
    result = await server.sendRequest<ExtensionResult>("quiddity/extension", {
      uri: vscode.Uri.file(project.dir).toString(),
      action,
      extension,
      confirmed,
    });
  } catch (e) {
    void vscode.window.showErrorMessage(
      `Quiddity could not ${action} the extension: ${e instanceof Error ? e.message : String(e)}`,
    );
    return undefined;
  }
  if (result.report) {
    const page = `quiddity-report-${++reportCount}.html`;
    reports.set(page, { html: result.report, project, action, extension });
    fs.mkdirSync(extensionPages(project.dir), { recursive: true });
    const open = PagePanel.get(EXTENSIONS_VIEW_TYPE);
    PagePanel.open(
      site(project, await imagery()),
      page,
      open?.panel.viewColumn ?? vscode.ViewColumn.Beside,
    );
  } else if (!result.succeeded) {
    void vscode.window.showErrorMessage(
      `Quiddity could not ${action} the extension: ${result.output.trim() || "inbuild failed"}`,
    );
  }
  return result;
}

/**
 * Test, bless, rebless or curse an extension's examples and test cases with
 * the language server, as the links of its documentation's testing page ask
 * (command -test, -bless, -rebless or -curse; testCase a case's name, or
 * "all"), and show intest's report of what happened, as the apps show it.
 */
export async function testExtension(
  project: Project,
  extension: string,
  command: string,
  testCase: string,
): Promise<ExtensionResult | undefined> {
  const server = await readyServer();
  if (!server) {
    return undefined;
  }
  const what = testCase === "all" ? "all the cases" : testCase;
  const verb = command.replace(/^-/, "");
  let result: ExtensionResult;
  try {
    result = await vscode.window.withProgress(
      {
        location: vscode.ProgressLocation.Notification,
        title: `Quiddity: ${verb === "test" ? "testing" : verb.replace(/e$/, "") + "ing"} ${what}`,
        cancellable: true,
      },
      (_, token) =>
        server.sendRequest<ExtensionResult>(
          "quiddity/extensionTest",
          {
            uri: vscode.Uri.file(project.dir).toString(),
            extension,
            command,
            testCase,
          },
          token,
        ),
    );
  } catch (e) {
    void vscode.window.showErrorMessage(
      `Quiddity could not ${verb} ${what}: ${e instanceof Error ? e.message : String(e)}`,
    );
    return undefined;
  }
  if (result.report) {
    const page = `quiddity-report-${++reportCount}.html`;
    reports.set(page, { html: result.report, project });
    const open = PagePanel.get(EXTENSIONS_VIEW_TYPE);
    PagePanel.open(
      site(project, await imagery()),
      page,
      open?.panel.viewColumn ?? vscode.ViewColumn.Beside,
    );
  } else {
    void vscode.window.showErrorMessage(
      `Quiddity could not ${verb} ${what}: ${result.output.trim() || "intest failed"}`,
    );
  }
  return result;
}

/** Show a project's extensions again if they are open, after a build has rewritten them. */
export function reloadExtensions(projectDir: string) {
  const panel = PagePanel.get(EXTENSIONS_VIEW_TYPE);
  if (panel?.site.root === extensionPages(projectDir)) {
    panel.reload();
  }
}

/** Show a project's extensions, building it first if it never has been. */
export async function openExtensions(given?: vscode.Uri) {
  const project = await pickProject(given);
  if (!project) {
    return;
  }
  const home = path.join(extensionPages(project.dir), "Extensions.html");
  if (!fs.existsSync(home)) {
    const buildIt = "Build";
    const answer = await vscode.window.showInformationMessage(
      `${project.name} has no list of its extensions yet. It is written when the project is built.`,
      buildIt,
    );
    if (answer !== buildIt) {
      return;
    }
    await build(false, vscode.Uri.file(project.dir));
    if (!fs.existsSync(home)) {
      return;
    }
  }
  PagePanel.open(site(project, await imagery()));
}

/** Open a link from the Index into a project's extension pages; false if it is not one. */
export async function openExtensionLink(
  projectDir: string,
  href: string,
): Promise<boolean> {
  if (!/^inform:\/\/?Extensions\//i.test(href)) {
    return false;
  }
  const page = extensionPage(projectDir, href);
  if (page) {
    PagePanel.open(
      site(loadProject(projectDir), await imagery()),
      page + hashOf(href),
    );
  } else {
    void vscode.window.showInformationMessage(
      "That extension's documentation is written when the project is built.",
    );
  }
  return true;
}

/**
 * Install an extension into a project: one given (from the Explorer), or one
 * chosen, an .i7x file, an .i7xd folder or a zip of either.
 */
export async function installExtension(given?: vscode.Uri) {
  let extension = given?.scheme === "file" ? given.fsPath : undefined;
  if (!extension) {
    const kind = await vscode.window.showQuickPick(
      [
        {
          label: "An extension file",
          description: ".i7x, or a .zip",
          folder: false,
        },
        {
          label: "An extension folder",
          description: ".i7xd",
          folder: true,
        },
      ],
      { placeHolder: "Install which kind of extension?" },
    );
    if (!kind) {
      return;
    }
    const chosen = await vscode.window.showOpenDialog({
      title: "Install an Extension",
      canSelectFiles: !kind.folder,
      canSelectFolders: kind.folder,
      canSelectMany: false,
      filters: kind.folder
        ? undefined
        : { "Inform extensions": ["i7x", "zip"] },
      openLabel: "Install",
    });
    if (!chosen?.length) {
      return;
    }
    extension = chosen[0].fsPath;
  }
  const project = await pickProject();
  if (project) {
    await changeExtension(project, "install", extension);
  }
}

export function registerExtensions(context: vscode.ExtensionContext) {
  context.subscriptions.push(
    vscode.commands.registerCommand(
      "quiddity.openExtensions",
      (given?: vscode.Uri) => openExtensions(given),
    ),
    vscode.commands.registerCommand(
      "quiddity.installExtension",
      (given?: vscode.Uri) => installExtension(given),
    ),
  );
}
