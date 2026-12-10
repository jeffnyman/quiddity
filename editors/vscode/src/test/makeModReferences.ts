/**
 * Records how libopenmpt, the reference for MOD replay, renders the test modules of
 * mods.ts: each is written to a file and rendered by ffmpeg (which must be built with
 * libopenmpt) at 44100 Hz, as 32-bit floats, and its fingerprint is written to
 * src/test/data/mod-references.json, for mod.test.ts to compare the play pane's player
 * with. Run after compiling the tests: node out/test/makeModReferences.js
 */
import { execFileSync } from "node:child_process";
import * as fs from "node:fs";
import * as os from "node:os";
import * as path from "node:path";
import { MODULES, build, fingerprint } from "./mods";

const RATE = 44100;
const scratch = fs.mkdtempSync(path.join(os.tmpdir(), "quiddity-mods-"));
const references: Record<string, unknown> = {};
try {
  for (const [name, module] of Object.entries(MODULES)) {
    const file = path.join(scratch, `${name}.mod`);
    fs.writeFileSync(file, build(module));
    const raw = execFileSync(
      "ffmpeg",
      [
        "-v",
        "error",
        "-f",
        "libopenmpt",
        "-sample_rate",
        String(RATE),
        "-i",
        file,
        "-f",
        "f32le",
        "-ac",
        "2",
        "-",
      ],
      { maxBuffer: 1 << 30 },
    );
    const all = new Float32Array(
      raw.buffer,
      raw.byteOffset,
      raw.byteLength / 4,
    );
    const left = new Float32Array(all.length / 2);
    const right = new Float32Array(all.length / 2);
    for (let i = 0; i < left.length; i++) {
      left[i] = all[2 * i];
      right[i] = all[2 * i + 1];
    }
    references[name] = fingerprint(left, right, RATE);
  }
} finally {
  fs.rmSync(scratch, { recursive: true, force: true });
}
const out = path.resolve(
  __dirname,
  "..",
  "..",
  "src",
  "test",
  "data",
  "mod-references.json",
);
fs.mkdirSync(path.dirname(out), { recursive: true });
fs.writeFileSync(out, JSON.stringify(references) + "\n");
console.log(`wrote ${Object.keys(references).length} references to ${out}`);
