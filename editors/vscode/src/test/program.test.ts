import * as assert from "assert";
import * as path from "node:path";
import { describe, it } from "mocha";
import {
  executableName,
  fromPath,
  fromRepository,
  fromSetting,
} from "../common/program";

describe("Finding quiddity-lsp", () => {
  it("names the program as each platform does", () => {
    assert.strictEqual(executableName("win32"), "quiddity-lsp.exe");
    assert.strictEqual(executableName("linux"), "quiddity-lsp");
    assert.strictEqual(executableName("darwin"), "quiddity-lsp");
  });

  it("takes the setting as the program, or the folder it is in", () => {
    assert.deepStrictEqual(fromSetting("  "), []);
    const found = fromSetting("/opt/quiddity", "linux").map((c) => c.file);
    assert.deepStrictEqual(found, [
      "/opt/quiddity",
      path.join("/opt/quiddity", "quiddity-lsp"),
    ]);
  });

  it("finds the builds in a Quiddity repository the workspace is in", () => {
    const root = path.resolve("/work/quiddity");
    const exists = (file: string) => file === path.join(root, "Quiddity.slnx");
    const found = fromRepository(
      path.join(root, "editors", "vscode", "samples"),
      "linux",
      exists,
    );
    const bin = path.join(root, "src", "Quiddity.LanguageServer", "bin");
    assert.deepStrictEqual(
      found.map((c) => c.file),
      [
        path.join(bin, "Release", "net10.0", "quiddity-lsp"),
        path.join(bin, "Debug", "net10.0", "quiddity-lsp"),
      ],
    );
    assert.deepStrictEqual(
      fromRepository(path.resolve("/elsewhere"), "linux", () => false),
      [],
    );
  });

  it("looks in each folder on the PATH", () => {
    const found = fromPath("C:\Tools;;C:\Quiddity", "win32").map((c) => c.file);
    assert.deepStrictEqual(found, [
      path.join("C:\Tools", "quiddity-lsp.exe"),
      path.join("C:\Quiddity", "quiddity-lsp.exe"),
    ]);
  });
});
