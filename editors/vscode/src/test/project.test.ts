import * as assert from "assert";
import * as fs from "node:fs";
import * as os from "node:os";
import * as path from "node:path";
import { describe, it } from "mocha";
import {
  createProject,
  findProjectDir,
  listProjects,
  newStorySource,
  projectFolderName,
} from "../compile/project";
import { documentationPage, sections } from "../docs/viewer";

describe("Projects", () => {
  it("names a project's folder from its title", () => {
    assert.strictEqual(
      projectFolderName("The Lab: A Story?"),
      "The Lab A Story",
    );
    assert.strictEqual(
      projectFolderName("  Ends with dots... "),
      "Ends with dots",
    );
    assert.strictEqual(projectFolderName('<>:"/\|?*'), "");
  });

  it("starts a story that compiles", () => {
    assert.strictEqual(
      newStorySource('The "Lab"', "A. Tester"),
      "\"The 'Lab'\" by A. Tester\n\nThe Starting Room is a room.\n",
    );
    assert.strictEqual(
      newStorySource("Lab", " "),
      '"Lab"\n\nThe Starting Room is a room.\n',
    );
  });

  it("creates a project, and finds it from within", () => {
    const parent = fs.mkdtempSync(path.join(os.tmpdir(), "quiddity-project-"));
    try {
      const story = createProject(parent, "The Lab", "A. Tester");
      const dir = path.join(parent, "The Lab.inform");
      assert.strictEqual(story, path.join(dir, "Source", "story.ni"));
      assert.match(
        fs.readFileSync(path.join(dir, "uuid.txt"), "utf8"),
        /^[0-9a-f-]{36}\n$/,
      );
      assert.strictEqual(findProjectDir(story), dir);
      assert.deepStrictEqual(listProjects(parent), [dir]);
      assert.throws(() => createProject(parent, "The Lab", ""), /exists/);
    } finally {
      fs.rmSync(parent, { recursive: true, force: true });
    }
  });
});

describe("Documentation pages", () => {
  it("orders the sections of each manual for reading", () => {
    const pages = [
      "WI_10_1.html",
      "WI_2_1.html",
      "RB_1_1.html",
      "WI_2_10.html",
      "WI_2_2.html",
      "eg_1.html",
    ];
    assert.deepStrictEqual(sections(pages, "WI"), [
      "WI_2_1.html",
      "WI_2_2.html",
      "WI_2_10.html",
      "WI_10_1.html",
    ]);
  });

  it("finds the pages the Index and older links name", () => {
    const root = fs.mkdtempSync(path.join(os.tmpdir(), "quiddity-docs-"));
    try {
      for (const page of [
        "WI_1_1.html",
        "WI_1_2.html",
        "RB_1_1.html",
        "index.html",
      ]) {
        fs.writeFileSync(path.join(root, page), "");
      }
      assert.strictEqual(documentationPage(root, "wi_1_2.html"), "WI_1_2.html");
      assert.strictEqual(documentationPage(root, "doc2.html"), "WI_1_2.html");
      assert.strictEqual(documentationPage(root, "Rdoc1.html"), "RB_1_1.html");
      assert.strictEqual(documentationPage(root, "index.html"), "index.html");
      assert.strictEqual(documentationPage(root, "wi_9_9.html"), undefined);
    } finally {
      fs.rmSync(root, { recursive: true, force: true });
    }
  });
});
