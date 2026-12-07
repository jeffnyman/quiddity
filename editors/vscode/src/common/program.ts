import * as fs from "node:fs";
import * as path from "node:path";
import * as vscode from "vscode";

/**
 * Where Quiddity's language server, `quiddity-lsp`, is. The extension does not
 * ship it; it finds it. In order:
 *
 *   1. the quiddity.path setting: the program, or the folder it is in (an
 *      unpacked Quiddity release)
 *   2. the build in a Quiddity repository the workspace is in, for those
 *      working on Quiddity itself: src/Quiddity.LanguageServer/bin, Release
 *      before Debug
 *   3. the PATH
 */
export interface Program {
  path: string;
  /** Where it was found, said for people. */
  origin: string;
}

export interface Candidate {
  file: string;
  origin: string;
}

/** Where Quiddity's releases are, each with quiddity-lsp in its archive. */
export const RELEASES = "https://github.com/jeffnyman/quiddity/releases/latest";

export function executableName(
  platform: NodeJS.Platform = process.platform,
): string {
  return platform === "win32" ? "quiddity-lsp.exe" : "quiddity-lsp";
}

/** The program named by a setting: the file itself, or the one in the folder named. */
export function fromSetting(
  setting: string,
  platform: NodeJS.Platform = process.platform,
): Candidate[] {
  if (setting.trim() === "") {
    return [];
  }
  const given = setting.trim();
  return [
    { file: given, origin: "the quiddity.path setting" },
    {
      file: path.join(given, executableName(platform)),
      origin: "the folder in the quiddity.path setting",
    },
  ];
}

/** The builds of the server in a Quiddity repository that a folder is in, if it is in one. */
export function fromRepository(
  folder: string,
  platform: NodeJS.Platform = process.platform,
  exists: (file: string) => boolean = fs.existsSync,
): Candidate[] {
  for (let dir = path.resolve(folder); ; dir = path.dirname(dir)) {
    if (exists(path.join(dir, "Quiddity.slnx"))) {
      const bin = path.join(dir, "src", "Quiddity.LanguageServer", "bin");
      return ["Release", "Debug"].map((configuration) => ({
        file: path.join(
          bin,
          configuration,
          "net10.0",
          executableName(platform),
        ),
        origin: `the ${configuration} build in the Quiddity repository at ${dir}`,
      }));
    }
    if (path.dirname(dir) === dir) {
      return [];
    }
  }
}

/** The program on the PATH, wherever it is. */
export function fromPath(
  pathVariable: string = process.env.PATH ?? "",
  platform: NodeJS.Platform = process.platform,
): Candidate[] {
  const separator = platform === "win32" ? ";" : ":";
  return pathVariable
    .split(separator)
    .filter((dir) => dir.trim() !== "")
    .map((dir) => ({
      file: path.join(dir, executableName(platform)),
      origin: "the PATH",
    }));
}

/** The folders the workspace and the active editor are in. */
function folders(): string[] {
  const found = (vscode.workspace.workspaceFolders ?? [])
    .filter((f) => f.uri.scheme === "file")
    .map((f) => f.uri.fsPath);
  const active = vscode.window.activeTextEditor?.document.uri;
  if (active?.scheme === "file") {
    found.push(path.dirname(active.fsPath));
  }
  return found;
}

/** Every place the program is looked for, in order. */
export function candidates(): Candidate[] {
  const setting = vscode.workspace
    .getConfiguration("quiddity")
    .get<string>("path", "");
  return [
    ...fromSetting(setting),
    ...folders().flatMap((f) => fromRepository(f)),
    ...fromPath(),
  ];
}

function isFile(file: string): boolean {
  try {
    return fs.statSync(file).isFile();
  } catch {
    return false;
  }
}

/** The program, if it is anywhere it is looked for. */
export function findProgram(): Program | undefined {
  const found = candidates().find((c) => isFile(c.file));
  return found ? { path: found.file, origin: found.origin } : undefined;
}
