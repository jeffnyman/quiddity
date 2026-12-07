import * as assert from "assert";
import { describe, it } from "mocha";
import {
  ROOT_COMMAND,
  Skein,
  comparable,
  leaves,
  parseSkein,
  replyTo,
  serializeSkein,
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
