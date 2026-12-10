import * as assert from "assert";
import * as path from "node:path";
import { describe, it } from "mocha";
import { MODULES, build, compare, fingerprint, Fingerprint } from "./mods";

// The play pane's MOD player, a script of the webview's, which loads as a module too

const player = require(
  path.resolve(__dirname, "..", "..", "media", "mod.js"),
) as {
  render(
    bytes: Uint8Array,
    rate: number,
  ): { left: Float32Array; right: Float32Array } | null;
};

// How libopenmpt renders the same modules (see makeModReferences.ts)

const references = require(
  path.resolve(
    __dirname,
    "..",
    "..",
    "src",
    "test",
    "data",
    "mod-references.json",
  ),
) as Record<string, Fingerprint>;

describe("MOD music", () => {
  for (const [name, module] of Object.entries(MODULES)) {
    it(`plays the ${name} module as libopenmpt does`, () => {
      const rendered = player.render(build(module), 44100);
      assert.ok(rendered, "not read as a module");
      const c = compare(
        fingerprint(rendered.left, rendered.right, 44100),
        references[name],
      );
      assert.ok(
        c.lengthDifference < 0.02,
        `length differs by ${c.lengthDifference.toFixed(3)} s`,
      );
      assert.ok(
        c.loudnessError < 0.08,
        `loudness differs by ${(c.loudnessError * 100).toFixed(1)}%`,
      );
      assert.ok(
        c.pitchAgreement >= 0.98,
        `pitch agrees in ${(c.pitchAgreement * 100).toFixed(1)}% of ${c.pitched}`,
      );
    });
  }

  it("plays nothing from what is not a module", () => {
    assert.strictEqual(player.render(new Uint8Array(100), 44100), null);
    const ogg = new Uint8Array(4000);
    ogg.set([0x4f, 0x67, 0x67, 0x53]);
    assert.strictEqual(player.render(ogg, 44100), null);
  });
});
