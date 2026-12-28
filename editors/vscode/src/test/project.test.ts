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
import {
  materialsDir,
  workspaceFile,
  workspaceText,
} from "../compile/openproject";
import { preparePage } from "../common/pages";
import { documentationPage, sections } from "../docs/viewer";
import {
  examplePage,
  extensionPage,
  extensionPages,
  sourceFile,
} from "../extensions/viewer";
import { expectedFile, judge } from "../testing/controller";
import { findTests } from "../testing/tests";

describe("Projects", () => {
  it("opens a project with its materials folder beside it", () => {
    const dir = path.join(os.tmpdir(), "Graven Light.inform");
    assert.strictEqual(
      materialsDir(dir),
      path.join(os.tmpdir(), "Graven Light.materials"),
    );
    const fresh = JSON.parse(workspaceText(dir));
    assert.deepStrictEqual(fresh.folders, [
      { path: dir },
      { path: materialsDir(dir) },
    ]);
    const kept = JSON.parse(
      workspaceText(
        dir,
        JSON.stringify({ folders: [], settings: { "editor.tabSize": 4 } }),
      ),
    );
    assert.deepStrictEqual(kept.settings, { "editor.tabSize": 4 });
    assert.strictEqual(kept.folders.length, 2);
    assert.strictEqual(
      JSON.parse(workspaceText(dir, "{ not json")).folders.length,
      2,
    );
  });

  it("keeps a project's workspace file apart from others of the same name", () => {
    const storage = path.join(os.tmpdir(), "storage");
    const one = workspaceFile(
      storage,
      path.join(os.tmpdir(), "a", "Lab.inform"),
    );
    const two = workspaceFile(
      storage,
      path.join(os.tmpdir(), "b", "Lab.inform"),
    );
    assert.strictEqual(path.basename(one), "Lab.code-workspace");
    assert.notStrictEqual(one, two);
    assert.ok(one.startsWith(path.join(storage, "workspaces")));
  });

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

describe("Extension pages", () => {
  it("finds the pages the Index, the reports and the pages name", () => {
    const parent = fs.mkdtempSync(path.join(os.tmpdir(), "quiddity-ext-"));
    try {
      const project = path.join(parent, "Lab.inform");
      const root = extensionPages(project);
      const locksmith = path.join(root, "Emily Short", "Locksmith-v14");
      fs.mkdirSync(locksmith, { recursive: true });
      fs.writeFileSync(path.join(root, "Extensions.html"), "");
      fs.writeFileSync(path.join(locksmith, "index.html"), "");
      assert.strictEqual(
        extensionPage(
          project,
          "inform:/Extensions/Reserved/Documentation/Extensions.html",
        ),
        "Extensions.html",
      );
      assert.strictEqual(
        extensionPage(
          project,
          "inform://Extensions/Documentation/Emily%20Short/Locksmith.html",
        ),
        "Emily Short/Locksmith-v14/index.html",
      );
      assert.strictEqual(
        extensionPage(
          project,
          path.join(locksmith, "index.html").split(path.sep).join("/"),
        ),
        "Emily Short/Locksmith-v14/index.html",
      );
      assert.strictEqual(
        extensionPage(
          project,
          "inform://Extensions/Documentation/Emily%20Short/Lockpicks.html",
        ),
        undefined,
      );
      assert.strictEqual(
        extensionPage(project, path.join(parent, "elsewhere.html")),
        undefined,
      );
    } finally {
      fs.rmSync(parent, { recursive: true, force: true });
    }
  });

  it("sends a link to an example's own page to the page holding it", () => {
    const root = fs.mkdtempSync(path.join(os.tmpdir(), "quiddity-eg-"));
    try {
      const lamps = path.join(root, "Jo Tester", "Lamp Things-v1");
      fs.mkdirSync(lamps, { recursive: true });
      fs.writeFileSync(
        path.join(lamps, "index.html"),
        '<a href="eg_1.html#egA">',
      );
      fs.writeFileSync(
        path.join(lamps, "chapter1.html"),
        '<span id=egA><span class="extensionexampleletter">A</span></span>',
      );
      fs.writeFileSync(path.join(lamps, "chapter2.html"), '<span id="egB">');
      const folder = "Jo Tester/Lamp Things-v1/";
      assert.strictEqual(
        examplePage(root, folder + "eg_1.html", "egA"),
        folder + "chapter1.html#egA",
      );
      assert.strictEqual(
        examplePage(root, folder + "eg_1.html", ""),
        folder + "chapter1.html#egA",
      );
      assert.strictEqual(
        examplePage(root, folder + "eg_2.html", ""),
        folder + "chapter2.html#egB",
      );
      assert.strictEqual(
        examplePage(root, folder + "eg_3.html", ""),
        undefined,
      );
      assert.strictEqual(
        examplePage(root, folder + "chapter3.html", ""),
        undefined,
      );
    } finally {
      fs.rmSync(root, { recursive: true, force: true });
    }
  });

  it("finds the file a source link names, relative to the project's folder", () => {
    const project = path.join(os.tmpdir(), "Stories", "Lab.inform");
    assert.strictEqual(
      sourceFile(
        project,
        "Lab.materials/Extensions/Jo%20Tester/Lamp%20Things-v1.i7x",
      ),
      path.join(
        os.tmpdir(),
        "Stories",
        "Lab.materials",
        "Extensions",
        "Jo Tester",
        "Lamp Things-v1.i7x",
      ),
    );
    const absolute = path.join(os.tmpdir(), "Internal", "Standard Rules.i7x");
    assert.strictEqual(sourceFile(project, absolute), absolute);
  });
});

describe("Tests", () => {
  it("finds the Test sentences of a story", () => {
    assert.deepStrictEqual(
      findTests(
        'The Lab is a room.\n\nTest me with "look".\n  test Ball with "take ball / i".\nTest nothing.\n',
      ),
      [
        { name: "me", line: 2 },
        { name: "Ball", line: 3 },
      ],
    );
  });

  it("records a test's first output, and judges later ones by it", () => {
    const parent = fs.mkdtempSync(path.join(os.tmpdir(), "quiddity-tests-"));
    try {
      const project = path.join(parent, "Lab.inform");
      const file = expectedFile(project, "me");
      assert.strictEqual(
        file,
        path.join(parent, "Lab.materials", "Tests", "me.txt"),
      );
      assert.strictEqual(
        judge(project, "me", "Taken.\r\n").outcome,
        "recorded",
      );
      assert.strictEqual(fs.readFileSync(file, "utf8"), "Taken.\n");
      assert.strictEqual(judge(project, "me", "Taken.\n").outcome, "passed");
      const failed = judge(project, "me", "Dropped.\n");
      assert.strictEqual(failed.outcome, "failed");
      assert.strictEqual(failed.expected, "Taken.\n");
    } finally {
      fs.rmSync(parent, { recursive: true, force: true });
    }
  });
});

describe("Pages", () => {
  const page = { baseUri: "x", cspSource: "x", search: "", hash: "" };

  it("puts right Inform's dark design where it is hard to read", () => {
    const html =
      "<html><head><style>@media (prefers-color-scheme: dark) { :root {" +
      " --index-dull-blue-colour: #4040c0; } }</style></head><body></body></html>";
    const prepared = preparePage(html, page);
    // Ahead of the page's own style, and so more specific than its :root
    assert.match(
      prepared,
      /:root:root \{[^}]*--index-dull-blue-colour: #a8c4ff;[^}]*--example-see-also-colour: #505050;/,
    );
  });

  it("keeps a page light when asked, switching off its dark design", () => {
    const html =
      "<html><head><style>@media (prefers-color-scheme: dark) { :root {" +
      " --index-dull-blue-colour: #4040c0; } }</style></head><body></body></html>";
    const prepared = preparePage(html, { ...page, keepLight: true });
    assert.doesNotMatch(prepared, /prefers-color-scheme: dark/);
    assert.match(prepared, /@media not all \{ :root/);
  });

  it("leaves pages without a dark design alone", () => {
    const prepared = preparePage(
      "<html><head></head><body></body></html>",
      page,
    );
    assert.doesNotMatch(prepared, /--index-dull-blue-colour/);
  });
});
