// Plays MOD music (ProTracker modules, and the 15-sample Soundtracker modules before them),
// which a Blorb may hold as a story's sounds, by rendering a module into samples for Web
// Audio to play as it plays Ogg and AIFF. Loaded by the play pane before play.js, as
// window.QuiddityMod; the extension's tests load it as a module.
//
// The replay follows ProTracker's: rows of notes read at the song's speed (ticks a row) and
// tempo (beats a minute), Amiga periods turned into pitches at the PAL clock, the four
// channels panned left, right, right and left (as libopenmpt pans them), and the effects of ProTracker 2 (with 8xx
// panning, as later trackers have it). A module plays once, to its end, or to where it would
// begin to repeat itself; a story asks for repeats, as for any sound.
(function (root) {
  "use strict";

  const PAL_CLOCK = 7093789.2;
  const MAX_SECONDS = 20 * 60;

  // ProTracker's periods for finetune 0, from C-1 to B-3
  const PERIODS = [
    856, 808, 762, 720, 678, 640, 604, 570, 538, 508, 480, 453, 428, 404, 381, 360, 340, 320, 302, 285,
    269, 254, 240, 226, 214, 202, 190, 180, 170, 160, 151, 143, 135, 127, 120, 113,
  ];
  // The same for each finetune (-8 to 7, by eighths of a semitone), as ProTracker's own tables
  // are made, to within a period
  const TUNED = [];
  for (let f = -8; f < 8; f++) TUNED[f & 15] = PERIODS.map((p) => Math.round(p * Math.pow(2, -f / 96)));

  const SINE = [
    0, 24, 49, 74, 97, 120, 141, 161, 180, 197, 212, 224, 235, 244, 250, 253, 255, 253, 250, 244, 235, 224, 212,
    197, 180, 161, 141, 120, 97, 74, 49, 24,
  ];

  function tag(bytes, at) {
    return String.fromCharCode(bytes[at], bytes[at + 1], bytes[at + 2], bytes[at + 3]);
  }

  /** The number of channels a module's signature gives, or 0 for a 15-sample module. */
  function channelsOf(signature) {
    if (["M.K.", "M!K!", "M&K!", "FLT4", "4CHN", "N.T."].includes(signature)) return 4;
    if (["OCTA", "CD81", "FLT8"].includes(signature)) return 8;
    let m = /^(\d)CHN$/.exec(signature);
    if (m) return Number(m[1]);
    m = /^(\d\d)C[HN]$/.exec(signature);
    if (m) return Number(m[1]);
    return 0;
  }

  /** A module read from its bytes, or null if it is not one. */
  function parse(bytes) {
    if (bytes.length < 600) return null;
    let channels = bytes.length >= 1084 ? channelsOf(tag(bytes, 1080)) : 0;
    const samplesCount = channels ? 31 : 15;
    if (!channels) channels = 4;
    if (channels < 1 || channels > 32) return null;
    const word = (at) => (bytes[at] << 8) | bytes[at + 1];
    const samples = [];
    for (let i = 0; i < samplesCount; i++) {
      const at = 20 + i * 30;
      const finetune = bytes[at + 24] & 15;
      samples.push({
        length: word(at + 22) * 2,
        finetune,
        volume: Math.min(bytes[at + 25], 64),
        loopStart: word(at + 26) * 2,
        loopLength: word(at + 28) * 2,
        data: null,
      });
    }
    const header = 20 + samplesCount * 30;
    const songLength = bytes[header];
    if (songLength < 1 || songLength > 128) return null;
    const orders = Array.from(bytes.subarray(header + 2, header + 130));
    let patterns = 0;
    for (const o of orders) patterns = Math.max(patterns, o + 1);
    const patternsAt = header + 130 + (samplesCount === 31 ? 4 : 0);
    const patternBytes = 64 * channels * 4;
    let at = patternsAt + patterns * patternBytes;
    if (at > bytes.length) return null;
    for (const s of samples) {
      const length = Math.min(s.length, Math.max(0, bytes.length - at));
      s.data = new Int8Array(bytes.buffer, bytes.byteOffset + at, length);
      at += s.length;
      s.length = length;
      // A loop of two bytes or fewer is no loop; one past the end is cut short
      if (s.loopLength > 2 && s.loopStart < s.length) {
        s.loopLength = Math.min(s.loopLength, s.length - s.loopStart);
      } else {
        s.loopLength = 0;
      }
    }
    const rows = [];
    for (let p = 0; p < patterns; p++) {
      const pattern = [];
      for (let r = 0; r < 64; r++) {
        const row = [];
        for (let c = 0; c < channels; c++) {
          const n = patternsAt + p * patternBytes + (r * channels + c) * 4;
          row.push({
            sample: (bytes[n] & 0xf0) | (bytes[n + 2] >> 4),
            period: ((bytes[n] & 0x0f) << 8) | bytes[n + 1],
            effect: bytes[n + 2] & 0x0f,
            param: bytes[n + 3],
          });
        }
        pattern.push(row);
      }
      rows.push(pattern);
    }
    return { channels, samples, songLength, orders, patterns: rows };
  }

  /** The index in PERIODS of the note nearest a period, as ProTracker finds it. */
  function noteOf(period) {
    for (let i = 0; i < PERIODS.length; i++) if (period >= PERIODS[i]) return i;
    return PERIODS.length - 1;
  }

  function newChannel(index) {
    const side = index & 3;
    return {
      sample: null,
      nextSample: null,
      pos: 0,
      playing: false,
      period: 0,
      outPeriod: 0,
      target: 0,
      volume: 0,
      outVolume: 0,
      finetune: 0,
      // Left, right, right, left, not quite fully, as libopenmpt pans them
      pan: side === 0 || side === 3 ? 64 : 192,
      portaSpeed: 0,
      tonePortaSpeed: 0,
      vibSpeed: 0,
      vibDepth: 0,
      vibPos: 0,
      vibWave: 0,
      tremSpeed: 0,
      tremDepth: 0,
      tremPos: 0,
      tremWave: 0,
      offset: 0,
      loopRow: 0,
      loopCount: 0,
      cell: null,
    };
  }

  function wave(kind, pos) {
    const p = pos & 63;
    switch (kind & 3) {
      case 1: // ramp down
        return p < 32 ? 255 - p * 8 : -(p - 32) * 8;
      case 2: // square
        return p < 32 ? 255 : -255;
      default:
        return p < 32 ? SINE[p] : -SINE[p - 32];
    }
  }

  /**
   * Renders a module, from its bytes, into stereo samples at a rate: { left, right } as
   * Float32Arrays, or null if the bytes are not a module.
   */
  function render(bytes, rate) {
    const mod = parse(bytes);
    if (!mod) return null;
    const channels = [];
    for (let c = 0; c < mod.channels; c++) channels.push(newChannel(c));
    let speed = 6;
    let tempo = 125;
    let order = 0;
    let row = 0;
    const visited = new Set();
    const left = [];
    const right = [];
    let total = 0;
    let carry = 0;
    const limit = MAX_SECONDS * rate;
    const gain = 0.5 / 128 / 64;

    function trigger(ch, offset) {
      if (!ch.sample || ch.sample.length === 0) {
        ch.playing = false;
        return;
      }
      ch.pos = offset;
      ch.playing = offset < ch.sample.length;
    }

    function tunedPeriod(ch, period) {
      return TUNED[ch.finetune][noteOf(period)];
    }

    function startRow(ch, cell, tick) {
      // tick is 0, or the tick a note delay (EDx) gives
      if (cell.sample > 0 && cell.sample <= mod.samples.length) {
        const s = mod.samples[cell.sample - 1];
        ch.nextSample = s;
        ch.volume = s.volume;
        ch.finetune = s.finetune;
      }
      const e = cell.effect;
      const x = cell.param >> 4;
      const y = cell.param & 15;
      if (e === 0xe && x === 5) ch.finetune = y;
      if (cell.period > 0) {
        const period = tunedPeriod(ch, cell.period);
        if (e === 3 || e === 5) {
          ch.target = period;
        } else {
          if (ch.nextSample) ch.sample = ch.nextSample;
          ch.period = period;
          let offset = 0;
          if (e === 9) {
            if (cell.param) ch.offset = cell.param * 256;
            offset = ch.offset;
          }
          trigger(ch, offset);
          if ((ch.vibWave & 4) === 0) ch.vibPos = 0;
          if ((ch.tremWave & 4) === 0) ch.tremPos = 0;
        }
      } else if (ch.nextSample && ch.nextSample !== ch.sample && !ch.playing) {
        ch.sample = ch.nextSample;
      }
      void tick;
    }

    function firstTick(ch, cell, state) {
      const e = cell.effect;
      const p = cell.param;
      const x = p >> 4;
      const y = p & 15;
      switch (e) {
        case 3:
          if (p) ch.tonePortaSpeed = p;
          break;
        case 4:
          if (x) ch.vibSpeed = x;
          if (y) ch.vibDepth = y;
          break;
        case 7:
          if (x) ch.tremSpeed = x;
          if (y) ch.tremDepth = y;
          break;
        case 8:
          ch.pan = p === 255 ? 256 : p;
          break;
        case 0xb:
          state.jump = p;
          break;
        case 0xc:
          ch.volume = Math.min(p, 64);
          break;
        case 0xd:
          state.breakRow = Math.min(x * 10 + y, 63);
          break;
        case 0xe:
          switch (x) {
            case 1:
              ch.period = Math.max(113, ch.period - y);
              break;
            case 2:
              ch.period = Math.min(856, ch.period + y);
              break;
            case 4:
              ch.vibWave = y;
              break;
            case 6:
              if (y === 0) ch.loopRow = row;
              else if (ch.loopCount === 0) {
                ch.loopCount = y;
                state.loopTo = ch.loopRow;
              } else if (--ch.loopCount > 0) {
                state.loopTo = ch.loopRow;
              }
              break;
            case 7:
              ch.tremWave = y;
              break;
            case 0xa:
              ch.volume = Math.min(64, ch.volume + y);
              break;
            case 0xb:
              ch.volume = Math.max(0, ch.volume - y);
              break;
            case 0xc:
              if (y === 0) ch.volume = 0;
              break;
            case 0xe:
              state.delay = y;
              break;
          }
          break;
        case 0xf:
          if (p === 0) state.stop = true;
          else if (p < 32) speed = p;
          else tempo = p;
          break;
      }
    }

    function volumeSlide(ch, p) {
      const x = p >> 4;
      const y = p & 15;
      if (x) ch.volume = Math.min(64, ch.volume + x);
      else ch.volume = Math.max(0, ch.volume - y);
    }

    function tonePorta(ch) {
      if (!ch.target) return;
      if (ch.period < ch.target) ch.period = Math.min(ch.target, ch.period + ch.tonePortaSpeed);
      else if (ch.period > ch.target) ch.period = Math.max(ch.target, ch.period - ch.tonePortaSpeed);
    }

    function vibrato(ch) {
      ch.outPeriod = ch.period + ((wave(ch.vibWave, ch.vibPos) * ch.vibDepth) >> 7);
      ch.vibPos = (ch.vibPos + ch.vibSpeed) & 63;
    }

    function laterTick(ch, cell, tick) {
      const e = cell.effect;
      const p = cell.param;
      const x = p >> 4;
      const y = p & 15;
      switch (e) {
        case 0:
          if (p) {
            const n = noteOf(ch.period);
            const step = tick % 3 === 1 ? x : tick % 3 === 2 ? y : 0;
            ch.outPeriod = TUNED[ch.finetune][Math.min(n + step, PERIODS.length - 1)];
          }
          break;
        case 1:
          if (p) ch.portaSpeed = p;
          ch.period = Math.max(113, ch.period - (p || ch.portaSpeed));
          break;
        case 2:
          if (p) ch.portaSpeed = p;
          ch.period = Math.min(856, ch.period + (p || ch.portaSpeed));
          break;
        case 3:
          tonePorta(ch);
          break;
        case 4:
          vibrato(ch);
          break;
        case 5:
          tonePorta(ch);
          volumeSlide(ch, p);
          break;
        case 6:
          vibrato(ch);
          volumeSlide(ch, p);
          break;
        case 7:
          ch.outVolume = Math.max(0, Math.min(64, ch.volume + ((wave(ch.tremWave, ch.tremPos) * ch.tremDepth) >> 6)));
          ch.tremPos = (ch.tremPos + ch.tremSpeed) & 63;
          break;
        case 0xa:
          volumeSlide(ch, p);
          break;
        case 0xe:
          if (x === 9 && y && tick % y === 0) trigger(ch, 0);
          if (x === 0xc && tick === y) ch.volume = 0;
          if (x === 0xd && tick === y) startRow(ch, cell, tick);
          break;
      }
    }

    function mix(count) {
      const l = new Float32Array(count);
      const r = new Float32Array(count);
      for (const ch of channels) {
        if (!ch.playing || !ch.sample || ch.outPeriod <= 0) continue;
        const s = ch.sample;
        const data = s.data;
        const step = PAL_CLOCK / (ch.outPeriod * 2) / rate;
        const volume = ch.outVolume * gain;
        const lv = (volume * (256 - ch.pan)) / 128;
        const rv = (volume * ch.pan) / 128;
        const loopEnd = s.loopStart + s.loopLength;
        let pos = ch.pos;
        for (let i = 0; i < count; i++) {
          if (s.loopLength) {
            while (pos >= loopEnd) pos -= s.loopLength;
          } else if (pos >= s.length) {
            ch.playing = false;
            break;
          }
          const n = Math.floor(pos);
          const frac = pos - n;
          let next = n + 1;
          if (s.loopLength && next >= loopEnd) next = s.loopStart;
          const a = data[n];
          const b = next < s.length ? data[next] : 0;
          const v = a + (b - a) * frac;
          l[i] += v * lv;
          r[i] += v * rv;
          pos += step;
        }
        ch.pos = pos;
      }
      left.push(l);
      right.push(r);
      total += count;
    }

    while (order < mod.songLength && total < limit) {
      const key = order * 64 + row;
      const looping = channels.some((ch) => ch.loopCount > 0);
      if (!looping) {
        if (visited.has(key)) break;
        visited.add(key);
      }
      const pattern = mod.patterns[mod.orders[order]];
      const cells = pattern[row];
      const state = { jump: -1, breakRow: -1, loopTo: -1, delay: 0, stop: false };
      cells.forEach((cell, c) => {
        const ch = channels[c];
        ch.cell = cell;
        const delayed = cell.effect === 0xe && cell.param >> 4 === 0xd && (cell.param & 15) > 0;
        if (!delayed) startRow(ch, cell, 0);
        firstTick(ch, cell, state);
      });
      for (let repeat = 0; repeat <= state.delay; repeat++) {
        for (let tick = 0; tick < speed; tick++) {
          for (const ch of channels) {
            // An effect which bends the pitch or volume only for this tick (arpeggio,
            // vibrato, tremolo) sets the output itself; slides change what it comes from
            ch.outPeriod = -1;
            ch.outVolume = -1;
            if (tick > 0 || repeat > 0) laterTick(ch, ch.cell, tick);
            if (ch.outPeriod < 0) ch.outPeriod = ch.period;
            if (ch.outVolume < 0) ch.outVolume = ch.volume;
          }
          const exact = (rate * 2.5) / tempo + carry;
          const count = Math.floor(exact);
          carry = exact - count;
          mix(count);
        }
      }
      if (state.stop) break;
      if (state.loopTo >= 0) {
        row = state.loopTo;
        continue;
      }
      if (state.jump >= 0 || state.breakRow >= 0) {
        order = state.jump >= 0 ? state.jump : order + 1;
        row = state.breakRow >= 0 ? state.breakRow : 0;
        // A jump backwards past the song's start ends it, as does one past its end
        if (order >= mod.songLength) break;
        continue;
      }
      if (++row >= 64) {
        row = 0;
        order++;
      }
    }

    // As libopenmpt does, what still sounds at the end fades out over a tenth of a second,
    // rather than stopping with a click
    if (total > 0) {
      const tail = Math.round(rate / 10);
      mix(tail);
      const l = left[left.length - 1];
      const r = right[right.length - 1];
      for (let i = 0; i < tail; i++) {
        const fade = 1 - (i + 1) / tail;
        l[i] *= fade;
        r[i] *= fade;
      }
    }

    const join = (parts) => {
      const out = new Float32Array(total);
      let at = 0;
      for (const p of parts) {
        out.set(p, at);
        at += p.length;
      }
      return out;
    };
    return { left: join(left), right: join(right) };
  }

  const api = { render, parse };
  if (typeof module !== "undefined" && module.exports) module.exports = api;
  else root.QuiddityMod = api;
})(typeof window !== "undefined" ? window : globalThis);
