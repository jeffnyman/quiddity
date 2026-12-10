/**
 * Small MOD modules for testing the play pane's MOD player (media/mod.js), each exercising
 * a part of ProTracker's replay with samples of pure tones, and a fingerprint of a
 * rendering, by which the player's is compared with libopenmpt's (made by
 * makeModReferences.ts): how loud each side is, every 10 ms, and the pitch heard, where one
 * note sounds alone.
 */

export interface Cell {
  /** A note, as an index into ProTracker's periods (0 is C-1), or undefined for none. */
  note?: number;
  sample?: number;
  effect?: number;
  param?: number;
}

export interface Sample {
  /** The waveform: a sine of this many bytes a cycle, repeated, or a decaying one-shot. */
  cycle: number;
  cycles: number;
  loop: boolean;
  volume?: number;
  finetune?: number;
  /** A decaying sine, rather than a steady one. */
  decay?: boolean;
}

export interface Module {
  signature?: string;
  /** 15 for a Soundtracker module, without a signature. */
  samplesCount?: 15 | 31;
  channels?: number;
  samples: Sample[];
  /** Patterns, each a map from row to the cells of that row, by channel. */
  patterns: Map<number, Cell[]>[];
  orders: number[];
}

const PERIODS = [
  856, 808, 762, 720, 678, 640, 604, 570, 538, 508, 480, 453, 428, 404, 381,
  360, 340, 320, 302, 285, 269, 254, 240, 226, 214, 202, 190, 180, 170, 160,
  151, 143, 135, 127, 120, 113,
];

/** The bytes of a module. */
export function build(m: Module): Uint8Array {
  const count = m.samplesCount ?? 31;
  const channels = m.channels ?? 4;
  const data = m.samples.map((s) => {
    const n = s.cycle * s.cycles;
    const bytes = new Int8Array(n + (n & 1));
    for (let i = 0; i < n; i++) {
      const fade = s.decay ? Math.exp((-3 * i) / n) : 1;
      bytes[i] = Math.round(100 * fade * Math.sin((2 * Math.PI * i) / s.cycle));
    }
    return bytes;
  });
  const patternBytes = 64 * channels * 4;
  const header = 20 + count * 30;
  const patternsAt = header + 130 + (count === 31 ? 4 : 0);
  const patterns = Math.max(...m.orders) + 1;
  const size =
    patternsAt +
    patterns * patternBytes +
    data.reduce((a, d) => a + d.length, 0);
  const out = new Uint8Array(size);
  const ascii = (at: number, text: string) => {
    for (let i = 0; i < text.length; i++) {
      out[at + i] = text.charCodeAt(i);
    }
  };
  const word = (at: number, value: number) => {
    out[at] = (value >> 8) & 255;
    out[at + 1] = value & 255;
  };
  ascii(0, "quiddity test");
  m.samples.forEach((s, i) => {
    const at = 20 + i * 30;
    ascii(at, `tone ${i + 1}`);
    word(at + 22, data[i].length / 2);
    out[at + 24] = (s.finetune ?? 0) & 15;
    out[at + 25] = s.volume ?? 64;
    word(at + 26, 0);
    word(at + 28, s.loop ? data[i].length / 2 : 1);
  });
  out[header] = m.orders.length;
  // The byte after the song's length: 127 in ProTracker's modules, and 120 in
  // Soundtracker's, which read it as a tempo
  out[header + 1] = count === 31 ? 127 : 120;
  m.orders.forEach((o, i) => (out[header + 2 + i] = o));
  if (count === 31) {
    ascii(header + 130, m.signature ?? "M.K.");
  }
  for (let p = 0; p < patterns; p++) {
    for (const [row, cells] of m.patterns[p] ?? new Map<number, Cell[]>()) {
      cells.forEach((cell, c) => {
        const at = patternsAt + p * patternBytes + (row * channels + c) * 4;
        const period = cell.note === undefined ? 0 : PERIODS[cell.note];
        const sample = cell.sample ?? 0;
        out[at] = (sample & 0xf0) | ((period >> 8) & 15);
        out[at + 1] = period & 255;
        out[at + 2] = ((sample & 15) << 4) | ((cell.effect ?? 0) & 15);
        out[at + 3] = cell.param ?? 0;
      });
    }
  }
  let at = patternsAt + patterns * patternBytes;
  for (const d of data) {
    out.set(new Uint8Array(d.buffer), at);
    at += d.length;
  }
  return out;
}

/** A pattern from rows given as [row, cells]. */
function pattern(...rows: [number, Cell[]][]): Map<number, Cell[]> {
  return new Map(rows);
}

const tone: Sample = { cycle: 32, cycles: 8, loop: true };
const low: Sample = { cycle: 64, cycles: 4, loop: true };
const pluck: Sample = { cycle: 32, cycles: 200, loop: false, decay: true };

/** The modules, by name. */
export const MODULES: Record<string, Module> = {
  scale: {
    samples: [tone],
    patterns: [
      pattern(
        ...[0, 8, 16, 24, 32, 40, 48, 56].map((r, i): [number, Cell[]] => [
          r,
          [{ note: 12 + i * 2, sample: 1 }],
        ]),
      ),
    ],
    orders: [0],
  },
  finetune: {
    samples: [
      { ...tone, finetune: 3 },
      { ...tone, finetune: -5 },
    ],
    patterns: [
      pattern(
        [0, [{ note: 14, sample: 1 }]],
        [16, [{ note: 14, sample: 2 }]],
        [32, [{ note: 21, sample: 1 }]],
        [48, [{ note: 21, sample: 2 }]],
      ),
    ],
    orders: [0],
  },
  arpeggio: {
    samples: [low],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1, effect: 0, param: 0x37 }]],
        ...Array.from({ length: 31 }, (_, i): [number, Cell[]] => [
          i + 1,
          [{ effect: 0, param: 0x47 }],
        ]),
      ),
    ],
    orders: [0],
  },
  portamento: {
    samples: [tone],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1 }]],
        ...Array.from({ length: 15 }, (_, i): [number, Cell[]] => [
          i + 1,
          [{ effect: 1, param: 4 }],
        ]),
        [16, [{ note: 24, sample: 1 }]],
        ...Array.from({ length: 15 }, (_, i): [number, Cell[]] => [
          i + 17,
          [{ effect: 2, param: 3 }],
        ]),
        [32, [{ note: 12, sample: 1 }]],
        [33, [{ effect: 0xe, param: 0x1f }]],
        [34, [{ effect: 0xe, param: 0x2f }]],
      ),
    ],
    orders: [0],
  },
  toneporta: {
    samples: [tone],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1 }]],
        [8, [{ note: 24, effect: 3, param: 6 }]],
        ...Array.from({ length: 15 }, (_, i): [number, Cell[]] => [
          i + 9,
          [{ effect: 3, param: 0 }],
        ]),
        [24, [{ note: 10, effect: 5, param: 0x08 }]],
        ...Array.from({ length: 15 }, (_, i): [number, Cell[]] => [
          i + 25,
          [{ effect: 5, param: 0x02 }],
        ]),
      ),
    ],
    orders: [0],
  },
  vibrato: {
    samples: [low],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1, effect: 4, param: 0x48 }]],
        ...Array.from({ length: 15 }, (_, i): [number, Cell[]] => [
          i + 1,
          [{ effect: 4, param: 0 }],
        ]),
        [16, [{ effect: 0xe, param: 0x42 }]],
        ...Array.from({ length: 15 }, (_, i): [number, Cell[]] => [
          i + 17,
          [{ effect: 6, param: 0x01 }],
        ]),
      ),
    ],
    orders: [0],
  },
  tremolo: {
    samples: [low],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1, effect: 7, param: 0x6f }]],
        ...Array.from({ length: 23 }, (_, i): [number, Cell[]] => [
          i + 1,
          [{ effect: 7, param: 0 }],
        ]),
      ),
    ],
    orders: [0],
  },
  volume: {
    samples: [low],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1, effect: 0xc, param: 0x40 }]],
        ...Array.from({ length: 7 }, (_, i): [number, Cell[]] => [
          i + 1,
          [{ effect: 0xa, param: 0x02 }],
        ]),
        [8, [{ effect: 0xc, param: 0x10 }]],
        ...Array.from({ length: 7 }, (_, i): [number, Cell[]] => [
          i + 9,
          [{ effect: 0xa, param: 0x30 }],
        ]),
        [16, [{ effect: 0xe, param: 0xb8 }]],
        [17, [{ effect: 0xe, param: 0xa4 }]],
        [20, [{ note: 12, sample: 1, effect: 0xe, param: 0xc3 }]],
        [24, [{ note: 12, sample: 1 }]],
      ),
    ],
    orders: [0],
  },
  offset: {
    samples: [pluck],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1 }]],
        [16, [{ note: 12, sample: 1, effect: 9, param: 0x08 }]],
        [32, [{ note: 12, sample: 1, effect: 9, param: 0x10 }]],
        [48, [{ note: 12, sample: 1, effect: 9, param: 0 }]],
      ),
    ],
    orders: [0],
  },
  timing: {
    samples: [pluck],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1, effect: 0xf, param: 3 }]],
        [4, [{ note: 14, sample: 1, effect: 0xf, param: 0x60 }]],
        [8, [{ note: 16, sample: 1, effect: 0xe, param: 0xd2 }]],
        [12, [{ note: 17, sample: 1, effect: 0xe, param: 0x91 }]],
        [16, [{ note: 19, sample: 1, effect: 0xe, param: 0xe3 }]],
        [20, [{ note: 21, sample: 1, effect: 0xf, param: 6 }]],
        [24, [{ note: 23, sample: 1, effect: 0xf, param: 0xa0 }]],
      ),
    ],
    orders: [0],
  },
  structure: {
    samples: [pluck],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1 }]],
        [4, [{ effect: 0xd, param: 0x10 }]],
        [12, [{ note: 15, sample: 1 }]],
      ),
      pattern(
        [0, [{ effect: 0xe, param: 0x60 }]],
        [10, [{ note: 19, sample: 1 }]],
        [16, [{ note: 24, sample: 1 }]],
        [20, [{ effect: 0xe, param: 0x62 }]],
        [24, [{ note: 26, sample: 1, effect: 0xb, param: 3 }]],
      ),
      pattern([0, [{ note: 30, sample: 1 }]]),
      pattern([0, [{ note: 28, sample: 1 }]], [8, [{ effect: 0xb, param: 0 }]]),
    ],
    orders: [0, 1, 2, 3],
  },
  stereo: {
    samples: [tone, low],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1 }, {}, {}, {}]],
        [8, [{ effect: 0xc, param: 0 }, { note: 19, sample: 2 }, {}, {}]],
        [16, [{}, { effect: 0xc, param: 0 }, { note: 14, sample: 1 }, {}]],
        [24, [{}, {}, { effect: 0xc, param: 0 }, { note: 21, sample: 2 }]],
        [
          32,
          [
            { note: 12, sample: 1, effect: 8, param: 0x80 },
            {},
            {},
            { effect: 0xc, param: 0 },
          ],
        ],
        [40, [{ effect: 8, param: 0xc0 }]],
      ),
    ],
    orders: [0],
  },
  eightchannels: {
    signature: "8CHN",
    channels: 8,
    samples: [tone, low],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1 }]],
        [8, [{}, {}, {}, {}, { note: 16, sample: 2 }]],
        [16, [{}, {}, {}, {}, {}, { note: 19, sample: 1 }]],
        [
          24,
          [
            { effect: 0xc, param: 0 },
            {},
            {},
            {},
            { effect: 0xc, param: 0 },
            { effect: 0xc, param: 0 },
            {},
            { note: 24, sample: 2 },
          ],
        ],
      ),
    ],
    orders: [0],
  },
  soundtracker: {
    samplesCount: 15,
    samples: [pluck],
    patterns: [
      pattern(
        [0, [{ note: 12, sample: 1 }]],
        [16, [{ note: 19, sample: 1 }]],
        [32, [{ note: 24, sample: 1 }]],
      ),
    ],
    orders: [0],
  },
};

export interface Fingerprint {
  rate: number;
  /** Samples a window. */
  window: number;
  frames: number;
  left: number[];
  right: number[];
  /** The pitch in Hz of each window, or 0 where none is clear. */
  pitch: number[];
}

/** The fingerprint of a rendering. */
export function fingerprint(
  left: Float32Array,
  right: Float32Array,
  rate: number,
): Fingerprint {
  const window = Math.round(rate / 100);
  const windows = Math.floor(left.length / window);
  const rms = (data: Float32Array, at: number) => {
    let sum = 0;
    for (let i = at; i < at + window; i++) {
      sum += data[i] * data[i];
    }
    return Math.sqrt(sum / window);
  };
  const out: Fingerprint = {
    rate,
    window,
    frames: left.length,
    left: [],
    right: [],
    pitch: [],
  };
  for (let w = 0; w < windows; w++) {
    const at = w * window;
    out.left.push(round(rms(left, at)));
    out.right.push(round(rms(right, at)));
    out.pitch.push(pitchAt(left, right, at, window, rate));
  }
  return out;
}

function round(x: number): number {
  return Math.round(x * 1e5) / 1e5;
}

/** The pitch of a window, from the times its mix crosses zero upwards; 0 if too quiet or uneven. */
function pitchAt(
  left: Float32Array,
  right: Float32Array,
  at: number,
  window: number,
  rate: number,
): number {
  const v = (i: number) => left[i] + right[i];
  let peak = 0;
  for (let i = at; i < at + window; i++) {
    peak = Math.max(peak, Math.abs(v(i)));
  }
  if (peak < 0.01) {
    return 0;
  }
  const crossings: number[] = [];
  for (let i = at + 1; i < at + window; i++) {
    const a = v(i - 1);
    const b = v(i);
    if (a < 0 && b >= 0) {
      crossings.push(i - 1 + a / (a - b));
    }
  }
  if (crossings.length < 3) {
    return 0;
  }
  const periods = crossings.slice(1).map((c, i) => c - crossings[i]);
  const mean = periods.reduce((a, b) => a + b, 0) / periods.length;
  if (periods.some((p) => Math.abs(p - mean) > mean * 0.1)) {
    return 0;
  }
  return Math.round((rate / mean) * 100) / 100;
}

export interface Comparison {
  /** The difference in length, in seconds. */
  lengthDifference: number;
  /** How far the loudness differs, window by window, once scaled to match: 0 is the same. */
  loudnessError: number;
  /** Of the windows both give a pitch for, the share within 1.5% of each other. */
  pitchAgreement: number;
  /** How many windows both give a pitch for. */
  pitched: number;
}

/** How a rendering's fingerprint compares with a reference's. */
export function compare(ours: Fingerprint, reference: Fingerprint): Comparison {
  const n = Math.min(ours.left.length, reference.left.length);
  let sumOurs = 0;
  let sumReference = 0;
  for (let i = 0; i < n; i++) {
    sumOurs += ours.left[i] + ours.right[i];
    sumReference += reference.left[i] + reference.right[i];
  }
  const scale = sumOurs > 0 ? sumReference / sumOurs : 1;
  let error = 0;
  for (let i = 0; i < n; i++) {
    error += Math.abs(ours.left[i] * scale - reference.left[i]);
    error += Math.abs(ours.right[i] * scale - reference.right[i]);
  }
  let pitched = 0;
  let agreeing = 0;
  for (let i = 0; i < n; i++) {
    const a = ours.pitch[i];
    const b = reference.pitch[i];
    if (a > 0 && b > 0) {
      pitched++;
      if (Math.abs(a - b) / b < 0.015) {
        agreeing++;
      }
    }
  }
  return {
    lengthDifference: Math.abs(
      ours.frames / ours.rate - reference.frames / reference.rate,
    ),
    loudnessError: sumReference > 0 ? error / sumReference : 0,
    pitchAgreement: pitched > 0 ? agreeing / pitched : 1,
    pitched,
  };
}
