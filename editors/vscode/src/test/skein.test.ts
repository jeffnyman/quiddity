import * as assert from "assert";
import { describe, it } from "mocha";
import {
  ROOT_COMMAND,
  Skein,
  comparable,
  isTestCommand,
  isWinning,
  lastStep,
  leaves,
  parseSkein,
  replyTo,
  serializeSkein,
  splitSteps,
  status,
  thread,
} from "../skein/skein";

// As the Inform apps write it: items in any order, elements the Windows app
// does not write (played, temporary), a namespace, and escaped text
const APPS_SKEIN = `<?xml version="1.0" encoding="UTF-8"?>
<Skein rootNode="node-0" xmlns="http://www.logicalshift.org.uk/IF/Skein">
  <generator>Inform 7</generator>
  <activeNode nodeId="node-2"/>
  <item nodeId="node-2">
    <command xml:space="preserve">i</command>
    <result xml:space="preserve">You are carrying:
  a ball &amp; a &lt;key&gt;

&gt;</result>
    <commentary xml:space="preserve"></commentary>
    <played>YES</played>
    <changed>NO</changed>
    <temporary score="0">NO</temporary>
  </item>
  <item nodeId="node-0">
    <command xml:space="preserve">- start -</command>
    <result xml:space="preserve">Lab&#10;&#x41; room.</result>
    <commentary xml:space="preserve"/>
    <changed>NO</changed>
    <children>
      <child nodeId="node-1"/>
    </children>
  </item>
  <item nodeId="node-1">
    <command xml:space="preserve">take ball</command>
    <result xml:space="preserve">Taken.

&gt;</result>
    <commentary xml:space="preserve">Taken.

&gt;</commentary>
    <changed>YES</changed>
    <annotation xml:space="preserve">Got it</annotation>
    <children>
      <child nodeId="node-2"/>
      <child nodeId="node-0"/>
      <child nodeId="node-9"/>
    </children>
  </item>
</Skein>
`;

describe("The Skein", () => {
  it("reads a Skein as the Inform apps write it", () => {
    const skein = parseSkein(APPS_SKEIN);
    assert.strictEqual(skein.root.command, ROOT_COMMAND);
    assert.strictEqual(skein.root.result, "Lab\nA room.");
    const take = skein.root.children[0];
    assert.strictEqual(take.command, "take ball");
    assert.strictEqual(take.label, "Got it");
    assert.strictEqual(take.changed, true);
    assert.strictEqual(take.expected, "Taken.\n\n>");
    // The root again, and a node not there, are not children
    assert.deepStrictEqual(
      take.children.map((c) => c.command),
      ["i"],
    );
    const inventory = take.children[0];
    assert.strictEqual(
      inventory.result,
      "You are carrying:\n  a ball & a <key>\n\n>",
    );
    assert.deepStrictEqual(thread(inventory), ["take ball", "i"]);
    assert.deepStrictEqual(leaves(skein), [inventory]);
  });

  it("writes what it reads", () => {
    const skein = parseSkein(APPS_SKEIN);
    const again = parseSkein(serializeSkein(skein));
    assert.deepStrictEqual(
      [...again.nodes()].map((n) => [
        n.id,
        n.command,
        n.result,
        n.expected,
        n.label,
        n.changed,
      ]),
      [...skein.nodes()].map((n) => [
        n.id,
        n.command,
        n.result,
        n.expected,
        n.label,
        n.changed,
      ]),
    );
    assert.match(
      serializeSkein(skein),
      /^<\?xml version="1.0" encoding="UTF-8"\?>\n<Skein rootNode="node-0">/,
    );
  });

  it("is empty when it cannot be read", () => {
    const skein = parseSkein("not a skein");
    assert.strictEqual(skein.root.command, ROOT_COMMAND);
    assert.strictEqual(skein.root.children.length, 0);
  });

  it("grows by the commands played, with new node IDs", () => {
    const skein = parseSkein(APPS_SKEIN);
    const take = skein.root.children[0];
    const look = skein.child(take, "look");
    assert.strictEqual(look.id, "node-3");
    assert.strictEqual(skein.child(take, "look"), look);
    assert.strictEqual(skein.child(take, "i"), take.children[0]);
    skein.remove(look);
    assert.strictEqual(skein.find("node-3"), undefined);
    assert.strictEqual(Skein.empty().root.id, "node-0");
  });

  it("takes the echoed command off a reply", () => {
    assert.strictEqual(
      replyTo("take ball", "take ball\r\nTaken.\r\n\r\n>"),
      "Taken.\n\n>",
    );
    assert.strictEqual(replyTo(null, "Lab\n"), "Lab\n");
    assert.strictEqual(replyTo("i", "Something else\n"), "Something else\n");
  });

  it("compares replies as the Windows app does", () => {
    assert.deepStrictEqual(comparable("Taken.\n\n>", "Taken.\n\n>"), [
      "Taken.",
      "Taken.",
    ]);
    // White space which differs at either end is kept, and so compared
    assert.deepStrictEqual(comparable("Taken.\n\n>", "  Taken.\n>"), [
      "Taken.\n\n",
      "  Taken.\n",
    ]);
    assert.deepStrictEqual(comparable("", "Taken.\n>"), ["", "Taken."]);
    const skein = parseSkein(APPS_SKEIN);
    const take = skein.root.children[0];
    assert.strictEqual(status(take), "matches");
    take.result = "You can't.\n\n>";
    assert.strictEqual(status(take), "differs");
    assert.strictEqual(status(take.children[0]), "unblessed");
    assert.strictEqual(status(skein.child(take, "look")), "unplayed");
  });
});

// A test's reply, as Inform prints it: each step numbered, its command in bold
const TEST_REPLY =
  "(Testing.)\n\n>[1] north\nCave\nDark here.\n\n>[2] take ball\nTaken.\n\n>";

const TEST_SKEIN = `<?xml version="1.0" encoding="UTF-8"?>
<Skein rootNode="node-0">
  <generator>Quiddity</generator>
  <item nodeId="node-0">
    <command xml:space="preserve">- start -</command>
    <result xml:space="preserve">Lab</result>
    <commentary xml:space="preserve"></commentary>
    <changed>NO</changed>
    <children>
      <child nodeId="node-1"/>
    </children>
  </item>
  <item nodeId="node-1">
    <command xml:space="preserve">test me</command>
    <result xml:space="preserve">(Testing.)

&gt;[1] north
Cave
Dark here.

&gt;[2] take ball
Taken.

&gt;</result>
    <commentary xml:space="preserve">(Testing.)

&gt;[1] north
Cave
Dark.

&gt;</commentary>
    <changed>NO</changed>
    <children>
      <child nodeId="node-2"/>
    </children>
  </item>
  <item nodeId="node-2">
    <command xml:space="preserve">i</command>
    <result xml:space="preserve">You are carrying a ball.

&gt;</result>
    <commentary xml:space="preserve"></commentary>
    <changed>NO</changed>
  </item>
</Skein>
`;

describe("Tests in the Skein", () => {
  it("tells a test command", () => {
    assert.ok(isTestCommand("test me"));
    assert.ok(isTestCommand("TEST ball"));
    assert.ok(!isTestCommand("test"));
    assert.ok(!isTestCommand("testing"));
  });

  it("splits a test's reply at each numbered step", () => {
    assert.deepStrictEqual(splitSteps(TEST_REPLY), [
      "(Testing.)\n\n>",
      " north\nCave\nDark here.\n\n>",
      " take ball\nTaken.\n\n>",
    ]);
    assert.deepStrictEqual(splitSteps(""), []);
    assert.deepStrictEqual(splitSteps("No such test."), ["No such test."]);
  });

  it("reads a test as a chain of steps, with what follows under the last", () => {
    const skein = parseSkein(TEST_SKEIN);
    const test = skein.root.children[0];
    assert.strictEqual(test.result, "(Testing.)\n\n>");
    const north = test.children[0];
    assert.deepStrictEqual([north.command, north.step], ["north", true]);
    assert.strictEqual(north.result, "Cave\nDark here.\n\n>");
    assert.strictEqual(north.expected, "Cave\nDark.\n\n>");
    assert.strictEqual(status(north), "differs");
    const take = north.children[0];
    assert.deepStrictEqual([take.command, take.step], ["take ball", true]);
    // Expected for fewer steps than were played: the rest are not blessed
    assert.strictEqual(status(take), "unblessed");
    assert.strictEqual(lastStep(test), take);
    const inventory = take.children[0];
    assert.deepStrictEqual([inventory.command, inventory.step], ["i", false]);
    assert.deepStrictEqual(thread(inventory), ["test me", "i"]);
    assert.deepStrictEqual(thread(take), ["test me"]);
    assert.deepStrictEqual(leaves(skein), [inventory]);
  });

  it("writes a test as one node, as it was read", () => {
    // As the Windows app writes it, with a step's command even where nothing
    // is expected of it; so a file written with each step blessed comes back
    // as it was
    const blessed = TEST_SKEIN.replace(
      "Dark.\n\n&gt;</commentary>",
      "Dark.\n\n&gt;[2] take ball\nTaken.\n\n&gt;</commentary>",
    );
    assert.strictEqual(serializeSkein(parseSkein(blessed)), blessed);
    const again = parseSkein(serializeSkein(parseSkein(TEST_SKEIN)));
    assert.deepStrictEqual(
      [...again.nodes()].map((n) => [n.command, n.step, n.result, n.expected]),
      [...parseSkein(TEST_SKEIN).nodes()].map((n) => [
        n.command,
        n.step,
        n.result,
        n.expected,
      ]),
    );
  });

  it("records a test's steps as it is played", () => {
    const skein = Skein.empty();
    const test = skein.child(skein.root, "test me");
    const last = skein.played(test, TEST_REPLY);
    assert.deepStrictEqual(
      [...skein.nodes(test)].map((n) => n.command),
      ["test me", "north", "take ball"],
    );
    assert.strictEqual(last.command, "take ball");
    const inventory = skein.child(last, "i");
    skein.played(inventory, "You are carrying a ball.\n\n>");

    // Played again the same, the steps are the same nodes
    assert.strictEqual(skein.played(test, TEST_REPLY), last);

    // With a step more, what followed the test follows the new last step
    const longer = TEST_REPLY + "[3] wave\nYou wave.\n\n>";
    const wave = skein.played(test, longer);
    assert.strictEqual(wave.command, "wave");
    assert.strictEqual(wave.parent, last);
    assert.deepStrictEqual(
      last.children.map((c) => c.command),
      ["wave"],
    );
    assert.deepStrictEqual(wave.children, [inventory]);
    assert.strictEqual(inventory.parent, wave);

    // A test that plays nothing has no steps, and what followed follows it
    assert.strictEqual(skein.played(test, "No such test.\n\n>"), test);
    assert.deepStrictEqual(test.children, [inventory]);
    assert.deepStrictEqual(thread(inventory), ["test me", "i"]);
    const written = parseSkein(serializeSkein(skein));
    assert.deepStrictEqual(
      [...written.nodes()].map((n) => n.command),
      ["- start -", "test me", "i"],
    );
  });
});

describe("Editing the Skein", () => {
  // The commands of a Skein, as an outline, each child in brackets
  const outline = (node: { command: string; children: any[] }): string =>
    node.command +
    (node.children.length ? `(${node.children.map(outline).join(", ")})` : "");

  it("changes a command, forgetting what its thread said since", () => {
    const skein = parseSkein(APPS_SKEIN);
    const take = skein.root.children[0];
    const inventory = take.children[0];
    skein.edit(take, "get ball");
    assert.deepStrictEqual(thread(inventory), ["get ball", "i"]);
    assert.deepStrictEqual([take.result, inventory.result], ["", ""]);
    assert.strictEqual(status(take), "unplayed");
    assert.strictEqual(take.expected, "Taken.\n\n>");
    // The root is not a command to change
    skein.edit(skein.root, "look");
    assert.strictEqual(skein.root.command, ROOT_COMMAND);
  });

  it("puts commands before and after others, and begins threads", () => {
    const skein = parseSkein(APPS_SKEIN);
    const take = skein.root.children[0];
    const inventory = take.children[0];
    const look = skein.insertBefore(take, "look")!;
    assert.strictEqual(look.parent, skein.root);
    assert.deepStrictEqual(thread(inventory), ["look", "take ball", "i"]);
    assert.strictEqual(inventory.result, "");
    skein.insertAfter(take, "wait");
    assert.deepStrictEqual(thread(inventory), [
      "look",
      "take ball",
      "wait",
      "i",
    ]);
    const jump = skein.insertAfter(inventory, "jump")!;
    assert.deepStrictEqual(thread(jump), [
      "look",
      "take ball",
      "wait",
      "i",
      "jump",
    ]);
    const drop = skein.branch(take, "drop ball")!;
    assert.strictEqual(
      outline(skein.root),
      "- start -(look(take ball(wait(i(jump)), drop ball)))",
    );
    // After a node with more than one thread after it, nothing can be inserted
    assert.strictEqual(skein.insertAfter(take, "sing"), undefined);
    assert.notStrictEqual(drop.id, jump.id);
    assert.strictEqual(skein.insertBefore(skein.root, "sing"), undefined);
    const again = parseSkein(serializeSkein(skein));
    assert.strictEqual(outline(again.root), outline(skein.root));
  });

  it("deletes a node alone, what followed it taking its place", () => {
    const skein = parseSkein(APPS_SKEIN);
    const take = skein.root.children[0];
    const inventory = take.children[0];
    skein.branch(take, "drop ball");
    skein.insertBefore(take, "look");
    const look = skein.root.children[0];
    skein.branch(skein.root, "wait");
    skein.removeSingle(look);
    assert.strictEqual(
      outline(skein.root),
      "- start -(take ball(i, drop ball), wait)",
    );
    skein.removeSingle(take);
    assert.strictEqual(outline(skein.root), "- start -(i, drop ball, wait)");
    assert.strictEqual(inventory.parent, skein.root);
    skein.removeSingle(skein.root);
    assert.strictEqual(skein.root.children.length, 3);
  });

  it("edits a test as one node with its steps", () => {
    const skein = parseSkein(TEST_SKEIN);
    const test = skein.root.children[0];
    const inventory = lastStep(test).children[0];
    // A thread begun after a test begins after its last step
    const wave = skein.branch(test, "wave")!;
    assert.strictEqual(wave.parent, lastStep(test));
    assert.deepStrictEqual(thread(wave), ["test me", "wave"]);
    // Steps are not edited
    assert.strictEqual(skein.insertAfter(test.children[0], "sing"), undefined);
    // A test's command changed, its steps go, until it is played again
    skein.edit(test, "test ball");
    assert.deepStrictEqual(test.children, [inventory, wave]);
    assert.strictEqual(inventory.parent, test);
    assert.strictEqual(outline(skein.root), "- start -(test ball(i, wave))");
    // A test deleted alone goes with its steps
    const played = parseSkein(TEST_SKEIN);
    const playedTest = played.root.children[0];
    played.removeSingle(playedTest);
    assert.strictEqual(outline(played.root), "- start -(i)");
  });
});

// As the Mac app writes a Skein (its own tests' example), and Zoom before it
const MAC_SKEIN = `
<Skein rootNode="node-0">
    <generator>Inform Mac Client (VERSION)</generator>
    <item nodeId="node-0">
        <command xml:space="preserve">- start -</command>
        <result xml:space="preserve">Library

&gt;</result>
        <commentary xml:space="preserve"></commentary>
        <children><child nodeId="node-1"></child>
            <child nodeId="node-2"></child>
        </children>
    </item>
    <item nodeId="node-2">
        <command xml:space="preserve">test me</command>
        <result xml:space="preserve">(Testing.)

&gt;[1] jump
You jump.

&gt;</result>
        <commentary xml:space="preserve"></commentary>
        <children></children>
    </item>
    <item nodeId="node-1">
        <command xml:space="preserve">look</command>
        <result xml:space="preserve">The Library

&gt;</result>
        <commentary xml:space="preserve">A library

&gt;</commentary>
        <annotation xml:space="preserve">***</annotation>
    </item>
</Skein>`;

const ZOOM_SKEIN = `<?xml version="1.0"?>
<Skein rootNode="node-0x1" xmlns="http://www.logicalshift.org.uk/IF/Skein">
  <generator>Zoom</generator>
  <activeNode nodeId="node-0x3" />
  <item nodeId="node-0x1">
    <command xml:space="preserve">- start -</command>
    <result xml:space="preserve">Low Pitched Corridor

&gt;</result>
    <played>YES</played>
    <changed>NO</changed>
    <temporary score="5">NO</temporary>
    <children>
      <child nodeId="node-0x2" />
      <child nodeId="node-0x3" />
    </children>
  </item>
  <item nodeId="node-0x2">
    <command xml:space="preserve">x me</command>
    <result xml:space="preserve">As good-looking as ever.

&gt;</result>
    <commentary xml:space="preserve">As handsome as ever.</commentary>
  </item>
  <item nodeId="node-0x3">
    <command xml:space="preserve">north</command>
    <annotation xml:space="preserve">*** You have won ***</annotation>
  </item>
</Skein>
`;

describe("Skeins from the Mac app", () => {
  it("reads a Skein as the Mac app writes it", () => {
    const skein = parseSkein(MAC_SKEIN);
    assert.strictEqual(skein.root.result, "Library\n\n>");
    const [look, test] = skein.root.children;
    assert.deepStrictEqual(
      [look.command, look.expected, look.label],
      ["look", "A library\n\n>", "***"],
    );
    assert.strictEqual(status(look), "differs");
    // A test, with nothing blessed, split into its steps
    assert.strictEqual(test.result, "(Testing.)\n\n>");
    const jump = test.children[0];
    assert.deepStrictEqual(
      [jump.command, jump.step, jump.result, jump.expected],
      ["jump", true, "You jump.\n\n>", ""],
    );
    // Written as the Windows app writes it, and read back the same
    const again = parseSkein(serializeSkein(skein));
    assert.deepStrictEqual(
      [...again.nodes()].map((n) => [n.command, n.result, n.expected, n.label]),
      [...skein.nodes()].map((n) => [n.command, n.result, n.expected, n.label]),
    );
  });

  it("reads a Skein as Zoom wrote it, for older projects", () => {
    const skein = parseSkein(ZOOM_SKEIN);
    assert.deepStrictEqual(
      skein.root.children.map((n) => [n.command, n.expected, n.label]),
      [
        ["x me", "As handsome as ever.", ""],
        ["north", "", "*** You have won ***"],
      ],
    );
    assert.strictEqual(status(skein.root.children[0]), "differs");
    assert.strictEqual(status(skein.root.children[1]), "unplayed");
    // New nodes are not given the IDs of nodes read
    const wait = skein.child(skein.root, "wait");
    assert.strictEqual(
      [...skein.nodes()].filter((n) => n.id === wait.id).length,
      1,
    );
  });

  it("makes no node its own descendant, as a damaged file may", () => {
    const skein = parseSkein(`<?xml version="1.0"?>
<Skein rootNode="node-1">
  <item nodeId="node-1"><command>- start -</command><children><child nodeId="node-1" /><child nodeId="node-2" /></children></item>
  <item nodeId="node-2"><command>north</command><children><child nodeId="node-2" /><child nodeId="node-3" /></children></item>
  <item nodeId="node-3"><command>south</command><children><child nodeId="node-1" /><child nodeId="node-2" /></children></item>
</Skein>`);
    const north = skein.root.children[0];
    assert.deepStrictEqual(
      skein.root.children.map((n) => n.command),
      ["north"],
    );
    assert.deepStrictEqual(
      north.children.map((n) => n.command),
      ["south"],
    );
    assert.strictEqual(north.children[0].children.length, 0);
  });

  it("leaves out what XML cannot hold, as the Mac app does", () => {
    const skein = Skein.empty();
    const look = skein.child(skein.root, "look");
    look.result = "Bold\u001b[1m text\u000c\u0000\tand a tab\n>";
    look.expected = "Bell\u0007￾￿ \u{1F600}\n>";
    skein.child(look, "north").result = "Hall\n>";
    const written = serializeSkein(skein);
    assert.ok(!/[\u0000-\u0008\u000b\u000c\u000e-\u001f￾￿]/.test(written));
    const read = parseSkein(written).root.children[0];
    assert.strictEqual(read.result, "Bold[1m text\tand a tab\n>");
    assert.strictEqual(read.expected, "Bell \u{1F600}\n>");
    assert.strictEqual(read.children[0].result, "Hall\n>");
  });

  it("keeps a reply of only white space", () => {
    const skein = Skein.empty();
    const look = skein.child(skein.root, "look");
    look.result = "   \n  ";
    look.expected = "\n";
    const read = parseSkein(serializeSkein(skein)).root.children[0];
    assert.deepStrictEqual([read.result, read.expected], ["   \n  ", "\n"]);
  });
});

describe("Moving, copying, locking and trimming the Skein", () => {
  // The commands of a Skein, as an outline, each child in brackets
  const outline = (node: { command: string; children: any[] }): string =>
    node.command +
    (node.children.length ? `(${node.children.map(outline).join(", ")})` : "");

  it("moves and copies a node with what follows it", () => {
    const skein = parseSkein(APPS_SKEIN);
    const take = skein.root.children[0];
    const inventory = take.children[0];
    const look = skein.branch(skein.root, "look")!;
    look.result = "Lab\n\n>";
    assert.strictEqual(skein.move(take, look), take);
    assert.strictEqual(outline(skein.root), "- start -(look(take ball(i)))");
    assert.deepStrictEqual(thread(inventory), ["look", "take ball", "i"]);
    // In a new thread, what it said is forgotten; what is expected is kept
    assert.deepStrictEqual([take.result, take.expected], ["", "Taken.\n\n>"]);
    assert.strictEqual(look.result, "Lab\n\n>");

    const copied = skein.copy(take, skein.root)!;
    assert.strictEqual(
      outline(skein.root),
      "- start -(look(take ball(i)), take ball(i))",
    );
    assert.notStrictEqual(copied.id, take.id);
    assert.notStrictEqual(copied.children[0].id, inventory.id);
    assert.strictEqual(copied.children[0].parent, copied);

    // Not onto itself, what follows it, or what it already follows
    assert.strictEqual(skein.move(take, inventory), undefined);
    assert.strictEqual(skein.move(take, take), undefined);
    assert.strictEqual(skein.move(take, look), undefined);
    assert.strictEqual(skein.move(skein.root, look), undefined);
    const again = parseSkein(serializeSkein(skein));
    assert.strictEqual(outline(again.root), outline(skein.root));
  });

  it("moves a test with its steps, and puts what follows a test after its last step", () => {
    const skein = parseSkein(TEST_SKEIN);
    const test = skein.root.children[0];
    const step = test.children[0];
    const wave = skein.branch(skein.root, "wave")!;
    // A step is moved with its test
    assert.strictEqual(skein.move(step, wave), test);
    assert.strictEqual(test.parent, wave);
    assert.strictEqual(test.children[0], step);
    // Onto a test, after its last step; never onto a step
    const jump = skein.branch(skein.root, "jump")!;
    skein.move(jump, test);
    assert.strictEqual(jump.parent, lastStep(test));
    assert.strictEqual(skein.canMove(wave, step), false);
  });

  it("locks threads, and trims every node not locked", () => {
    const skein = parseSkein(APPS_SKEIN);
    const take = skein.root.children[0];
    const inventory = take.children[0];
    const look = skein.branch(skein.root, "look")!;
    const wait = skein.branch(look, "wait")!;
    skein.branch(take, "drop ball");
    skein.lock(inventory);
    assert.ok(skein.root.locked && take.locked && inventory.locked);
    assert.ok(!look.locked);

    // Locks are kept in the file, as Zoom kept them
    const written = serializeSkein(skein);
    assert.match(written, /<temporary>NO<\/temporary>/);
    const read = parseSkein(written);
    assert.deepStrictEqual(
      [...read.nodes()].filter((n) => n.locked).map((n) => n.command),
      ["- start -", "take ball", "i"],
    );

    // The thread being played is kept too
    assert.strictEqual(skein.trim(wait), 1);
    assert.strictEqual(
      outline(skein.root),
      "- start -(take ball(i), look(wait))",
    );
    assert.strictEqual(skein.trim(), 2);
    assert.strictEqual(outline(skein.root), "- start -(take ball(i))");

    skein.unlock(take);
    assert.ok(skein.root.locked && !take.locked && !inventory.locked);
    assert.strictEqual(skein.trim(), 2);
    assert.strictEqual(outline(skein.root), "- start -");
  });

  it("reads a node Zoom kept as locked", () => {
    const skein = parseSkein(ZOOM_SKEIN);
    assert.ok(skein.root.locked);
    assert.ok(!skein.root.children[0].locked);
  });
});

describe("The winning node of the Skein", () => {
  it("marks one node as winning, with the label the apps give it", () => {
    const skein = parseSkein(APPS_SKEIN);
    const take = skein.root.children[0];
    const inventory = take.children[0];
    assert.strictEqual(skein.winning(), undefined);
    skein.toggleWinning(inventory);
    assert.strictEqual(skein.winning(), inventory);
    assert.match(
      serializeSkein(skein),
      /<annotation xml:space="preserve">\*\*\*<\/annotation>/,
    );
    // Only one node wins: marking another unmarks the first, replacing its label
    skein.toggleWinning(take);
    assert.strictEqual(skein.winning(), take);
    assert.strictEqual(inventory.label, "");
    assert.strictEqual(take.label, "***");
    assert.strictEqual(
      parseSkein(serializeSkein(skein)).winning()?.command,
      "take ball",
    );
    // And marking it again unmarks it
    skein.toggleWinning(take);
    assert.strictEqual(skein.winning(), undefined);
    assert.strictEqual(take.label, "");
  });

  it("takes a label beginning with three asterisks as winning, as inblorb and the Mac app do", () => {
    const skein = parseSkein(APPS_SKEIN);
    const take = skein.root.children[0];
    take.label = "*** the end";
    assert.ok(isWinning(take));
    assert.strictEqual(
      parseSkein(serializeSkein(skein)).winning()?.command,
      "take ball",
    );
  });

  it("keeps the mark on the node copied, not on its copy", () => {
    const skein = parseSkein(APPS_SKEIN);
    const take = skein.root.children[0];
    skein.toggleWinning(take.children[0]);
    const look = skein.branch(skein.root, "look")!;
    const copied = skein.copy(take, look)!;
    assert.ok(!isWinning(copied.children[0]));
    assert.strictEqual(skein.winning(), take.children[0]);
  });

  it("marks a test, not one of its steps", () => {
    const skein = parseSkein(TEST_SKEIN);
    const test = skein.root.children[0];
    skein.toggleWinning(test.children[0]);
    assert.strictEqual(skein.winning(), test);
  });
});
