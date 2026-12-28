import * as fs from "fs";
import * as vscode from "vscode";

/**
 * Headings which say their text is in a file of their own, as in
 * `Chapter 7 - Into the Woods (see "woods.i7")`: the language server links
 * the file's name to the file, in the materials' Source folder. A file which
 * doesn't exist yet is begun as upstream requires, with the heading, and is
 * made when it is saved.
 */

export const BEGIN_HEADING_FILE = "quiddity.beginHeadingFile";

/** What a file named by the heading on a line begins with: the heading without its annotations, then a blank line. */
export function headingBeginning(line: string): string {
  return line.split("(")[0].trim() + "\n\n";
}

/** Opens a file a heading names, begun with the heading if it doesn't exist yet. */
export async function beginHeadingFile(
  target: string,
  beginning: string,
): Promise<void> {
  const file = vscode.Uri.parse(target);
  if (fs.existsSync(file.fsPath)) {
    await vscode.window.showTextDocument(file);
    return;
  }
  const document = await vscode.workspace.openTextDocument(
    file.with({ scheme: "untitled" }),
  );
  const editor = await vscode.window.showTextDocument(document);
  if (document.getText().length === 0) {
    await editor.edit((e) => e.insert(new vscode.Position(0, 0), beginning));
  }
}

/** A link's target, made to begin the file with its heading if it doesn't exist yet. */
export function headingLinkTarget(
  target: vscode.Uri,
  beginning: string,
): vscode.Uri {
  if (fs.existsSync(target.fsPath)) {
    return target;
  }
  const args = encodeURIComponent(
    JSON.stringify([target.toString(), beginning]),
  );
  return vscode.Uri.parse(`command:${BEGIN_HEADING_FILE}?${args}`);
}
