import * as fs from "node:fs";
import * as path from "node:path";
import * as vscode from "vscode";

import { PagePanel, Site } from "../common/pages";
import { readyServer } from "../server/client";

/**
 * Shows Inform's own manuals, Writing with Inform and The Recipe Book, in a
 * panel beside the source, as the Inform apps do.
 *
 * The pages are made by the language server, the first time they are wanted,
 * from the documentation set that comes with it, into the extension's own
 * storage, as upstream's build makes them for the apps: side by side
 * (WI_1_1.html, RB_1_1.html, eg_1.html and the indexes), with their images
 * referred to through the apps' own inform: scheme (inform:/doc_images/...),
 * which are pointed at the images that come with the server.
 */
export const DOCS_VIEW_TYPE = "quiddity.docs";

const CONTENTS = [
  { label: "Contents", page: "index.html" },
  { label: "Writing with Inform", page: "WI_1_1.html" },
  { label: "The Inform Recipe Book", page: "RB_1_1.html" },
  { label: "General Index", page: "general_index.html" },
  { label: "Examples (alphabetical)", page: "alphabetical_index.html" },
  { label: "Examples (numerical)", page: "numerical_index.html" },
  { label: "Examples (thematic)", page: "thematic_index.html" },
];

/** The image families of Inform's Imagery folder, referred to as inform:/family/... */
const IMAGE_FAMILIES = [
  "doc_images",
  "map_icons",
  "scene_icons",
  "bg_images",
  "outcome_images",
];

export interface Documentation {
  /** The folder of the pages. */
  root: string;
  /** The folder holding the image families. */
  imagery: string;
}

let made: Documentation | undefined;
let storage: string | undefined;

function config() {
  return vscode.workspace.getConfiguration("quiddity");
}

/**
 * The manuals, made by the language server if they have not been; undefined
 * if there is no server to make them, having said so.
 */
export async function documentation(): Promise<Documentation | undefined> {
  if (made && fs.existsSync(path.join(made.root, "index.html"))) {
    return made;
  }
  const server = await readyServer();
  if (!server || !storage) {
    return undefined;
  }
  const destination = path.join(storage, "documentation");
  try {
    made = await vscode.window.withProgress(
      {
        location: vscode.ProgressLocation.Window,
        title: "Quiddity: making the manuals",
      },
      () =>
        server.sendRequest<Documentation>("quiddity/documentation", {
          destination,
        }),
    );
  } catch (e) {
    void vscode.window.showErrorMessage(
      `Quiddity could not make the manuals: ${e instanceof Error ? e.message : String(e)}`,
    );
    return undefined;
  }
  return made;
}

/** Whether light-only pages are shown inverted in a dark theme. */
export function documentationInverts(): boolean {
  return (
    config().get<string>("documentation.colorTheme", "followTheme") ===
    "followTheme"
  );
}

/** The page of a folder with a name, ignoring case, as the Index's links give it (wi_1_1.html). */
function pageIn(root: string, name: string): string | undefined {
  // As the page is named on disk, which a file system that ignores case
  // would not say
  const lower = name.toLowerCase();
  try {
    const pages = fs.readdirSync(root);
    return (
      pages.find((f) => f === name) ??
      pages.find((f) => f.toLowerCase() === lower)
    );
  } catch {
    return undefined;
  }
}

/** The WI_c_s.html or RB_c_s.html pages, in reading order. */
export function sections(pages: string[], book: "WI" | "RB"): string[] {
  const pattern = new RegExp(`^${book}_(\\d+)_(\\d+)\\.html$`);
  return pages
    .map((page) => ({ page, m: pattern.exec(page) }))
    .filter((p) => p.m)
    .sort(
      (a, b) =>
        Number(a.m![1]) - Number(b.m![1]) || Number(a.m![2]) - Number(b.m![2]),
    )
    .map((p) => p.page);
}

/**
 * The page a documentation link names, as the apps' pages give them:
 * inform:/wi_3_2.html and the like, the older inform:/docN.html (the Nth
 * section of Writing with Inform in reading order) and inform:/RdocN.html (of
 * The Recipe Book), and inform:/index.html.
 */
export function documentationPage(
  root: string,
  name: string,
): string | undefined {
  const older = /^(R?)doc(\d+)\.html$/.exec(name);
  if (older) {
    const all = fs.existsSync(root) ? fs.readdirSync(root) : [];
    return sections(all, older[1] ? "RB" : "WI")[Number(older[2]) - 1];
  }
  return pageIn(root, name);
}

/** A Site rewrite pointing inform:/doc_images/... and the like into the imagery folder. */
export function imageryRewrite(imagery: string | undefined): Site["rewrite"] {
  // References are often unquoted (src=inform:/doc_images/...)
  const families = new RegExp(
    `(["'=(])inform:/(${IMAGE_FAMILIES.join("|")})/`,
    "g",
  );
  return (html, uri) =>
    imagery
      ? html.replace(
          families,
          (_, before: string, family: string) =>
            `${before}${uri(path.join(imagery, family))}/`,
        )
      : html;
}

function site(docs: Documentation): Site {
  return {
    viewType: DOCS_VIEW_TYPE,
    title: "Inform Documentation",
    root: docs.root,
    resourceRoots: [docs.root, docs.imagery],
    // The manuals' contents, whose own title ("Contents") says less in a tab
    home: "index.html",
    homeTitle: "Inform Documentation",
    contents: CONTENTS,
    invertWhenDark: documentationInverts,
    rewrite: imageryRewrite(docs.imagery),
    onLink: (href) => void openDocumentationLink(href),
  };
}

/** Open the manuals, at a page if one is given. */
export async function openDocumentation(page?: string, hash = "") {
  const docs = await documentation();
  if (!docs) {
    return;
  }
  const home = site(docs);
  PagePanel.open(home, (page ?? home.home) + (hash ? `#${hash}` : ""));
}

/**
 * Open a documentation link (inform:/wi_3_2.html#e5 and the like) in the
 * manuals. False if the link is not one into them.
 */
export async function openDocumentationLink(href: string): Promise<boolean> {
  const m = /^inform:\/([^/#?]+\.html)(?:#(.*))?$/i.exec(href);
  if (!m) {
    return false;
  }
  const docs = await documentation();
  if (!docs) {
    return true;
  }
  const page = documentationPage(docs.root, m[1]);
  if (page) {
    await openDocumentation(page, m[2] ?? "");
  }
  return true;
}

/** The imagery folder, if the manuals have been made or can be. */
export async function imagery(): Promise<string | undefined> {
  return (await documentation())?.imagery;
}

export function registerDocs(context: vscode.ExtensionContext) {
  storage = context.globalStorageUri.fsPath;
  context.subscriptions.push(
    vscode.commands.registerCommand("quiddity.openDocumentation", () =>
      openDocumentation(),
    ),
    vscode.workspace.onDidChangeConfiguration((event) => {
      if (event.affectsConfiguration("quiddity.documentation.colorTheme")) {
        PagePanel.get(DOCS_VIEW_TYPE)?.reload();
      }
    }),
  );
}
