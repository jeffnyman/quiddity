import * as assert from "assert";
import * as fs from "node:fs";
import * as os from "node:os";
import * as path from "node:path";
import { describe, it } from "mocha";
import * as vscode from "vscode";
import {
  BEGIN_HEADING_FILE,
  headingBeginning,
  headingLinkTarget,
} from "../server/headingfiles";

describe("Headings naming files", () => {
  it("begins a file with its heading, without the annotations", () => {
    assert.strictEqual(
      headingBeginning(
        '\tChapter 2 - Woods (not for release) (see "woods.i7")',
      ),
      "Chapter 2 - Woods\n\n",
    );
  });

  it("links to a file which exists, and begins one which doesn't", () => {
    const folder = fs.mkdtempSync(path.join(os.tmpdir(), "quiddity-see-"));
    try {
      const there = vscode.Uri.file(path.join(folder, "rooms.i7"));
      fs.writeFileSync(there.fsPath, "Chapter 1 - Rooms\n");
      assert.strictEqual(
        headingLinkTarget(there, "Chapter 1 - Rooms\n\n").toString(),
        there.toString(),
      );

      const missing = vscode.Uri.file(path.join(folder, "woods.i7"));
      const target = headingLinkTarget(missing, "Chapter 2 - Woods\n\n");
      assert.strictEqual(target.scheme, "command");
      assert.strictEqual(target.path, BEGIN_HEADING_FILE);
      assert.deepStrictEqual(JSON.parse(target.query), [
        missing.toString(),
        "Chapter 2 - Woods\n\n",
      ]);
    } finally {
      fs.rmSync(folder, { recursive: true });
    }
  });
});
