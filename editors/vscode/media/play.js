// The play pane: draws what a story being played by the language server does,
// from the events of each pause (see Quiddity's SessionEvents), and sends back
// what the player types. The extension passes pauses in, and input out.
//
// Windows are laid out as the story arranges them, as nested boxes: a pair
// window divides its space between its two halves, giving its key window a
// fixed number of lines or columns, or a share; the other half takes the rest.
(function () {
  "use strict";
  const vscode = acquireVsCodeApi();
  const screen = document.getElementById("screen");
  const notice = document.getElementById("notice");

  /** The windows, by number: { kind, element, ... }. */
  const windows = new Map();
  /** The requests of the last pause. */
  let requests = [];
  let running = false;
  let ended = false;
  /** The line being typed, and the window it is typed into. */
  let lineInput = null;
  /** Commands typed, for the up and down arrows. */
  const history = [];
  let historyAt = 0;
  let timer = null;
  /** The pane's size, and a character's size in pixels: see screenSize. */
  let cell = { cellWidth: 1, cellHeight: 1 };
  /** Pictures asked for, by number: a promise of an image, or of null if there is none. */
  const pictures = new Map();
  /** What waits for a resource the extension is asked for, by "kind:number". */
  const resourceWaiters = new Map();
  /** Answers about sounds to give the story once it waits again: { kind, channel }. */
  const pendingAnswers = [];

  function styleClass(style) {
    const s = style || {};
    const classes = ["glk-" + String(s.style || "Normal").toLowerCase()];
    if (s.bold) classes.push("bold");
    if (s.italic) classes.push("italic");
    if (s.fixed) classes.push("fixed");
    if (s.reverse) classes.push("reverse");
    return classes.join(" ");
  }

  function color(value) {
    return "#" + value.toString(16).padStart(6, "0");
  }

  function styleSpan(text, style, hyperlink, win) {
    const span = document.createElement("span");
    span.className = styleClass(style);
    span.textContent = text;
    if (style && style.foreground != null) span.style.color = color(style.foreground);
    if (style && style.background != null) span.style.backgroundColor = color(style.background);
    if (hyperlink != null) {
      span.classList.add("hyperlink");
      span.addEventListener("click", () => {
        if (requests.some((r) => r.request === "hyperlink" && r.window === win)) {
          send({ kind: "hyperlink", window: win, link: hyperlink });
        }
      });
    }
    return span;
  }

  function openWindow(number, kind) {
    const element = document.createElement("div");
    element.className = "window " + kind.toLowerCase();
    const win = { kind, element, rows: [], width: 0, height: 0 };
    if (kind === "Buffer") {
      element.tabIndex = -1;
      win.text = document.createElement("div");
      win.text.className = "text";
      element.appendChild(win.text);
    } else if (kind === "Graphics") {
      win.canvas = document.createElement("canvas");
      win.canvas.width = 0;
      win.canvas.height = 0;
      win.background = null;
      // Drawing waits for pictures to arrive, so each window's drawing is done in order
      win.drawing = Promise.resolve();
      win.canvas.addEventListener("click", (event) => {
        if (!requests.some((r) => r.request === "mouse" && r.window === number)) return;
        const box = win.canvas.getBoundingClientRect();
        const x = Math.floor(((event.clientX - box.left) * win.canvas.width) / Math.max(1, box.width));
        const y = Math.floor(((event.clientY - box.top) * win.canvas.height) / Math.max(1, box.height));
        send({ kind: "click", window: number, x: Math.max(0, x), y: Math.max(0, y) });
      });
      element.appendChild(win.canvas);
    }
    win.number = number;
    windows.set(number, win);
  }

  /** A picture, as an image to draw, or null if the story has none by that number. */
  function picture(number) {
    if (!pictures.has(number)) {
      pictures.set(
        number,
        new Promise((resolve) => {
          resourceWaiters.set("picture:" + number, (resource) => {
            if (!resource) return resolve(null);
            const image = new Image();
            image.onload = () => resolve(image);
            image.onerror = () => resolve(null);
            image.src = "data:" + resource.mediaType + ";base64," + resource.data;
          });
          vscode.postMessage({ type: "resource", kind: "picture", number });
        }),
      );
    }
    return pictures.get(number);
  }

  /** Draw on a graphics window, after what was drawn on it before. */
  function draw(win, operation) {
    win.drawing = win.drawing.then(operation).catch(() => {});
  }

  function backgroundOf(win) {
    if (win.background != null) return color(win.background);
    return getComputedStyle(win.element).backgroundColor || "#ffffff";
  }

  /** An image among a buffer window's text, placed as Glk's alignment says. */
  function inlineImage(win, e) {
    const img = document.createElement("img");
    img.className = "glk-image " + String(e.alignment || "InlineUp").toLowerCase();
    img.width = e.width;
    img.height = e.height;
    img.alt = "";
    picture(e.image).then((image) => {
      if (image) img.src = image.src;
      else img.classList.add("missing");
    });
    if (e.hyperlink != null) {
      img.classList.add("hyperlink");
      img.addEventListener("click", () => {
        if (requests.some((r) => r.request === "hyperlink" && r.window === win.number)) {
          send({ kind: "hyperlink", window: win.number, link: e.hyperlink });
        }
      });
    }
    win.text.appendChild(img);
  }

  function clearWindow(win) {
    if (win.kind === "Buffer") {
      win.text.textContent = "";
    } else if (win.kind === "Grid") {
      win.rows = [];
      drawGrid(win);
    } else if (win.kind === "Graphics") {
      draw(win, () => {
        const context = win.canvas.getContext("2d");
        context.fillStyle = backgroundOf(win);
        context.fillRect(0, 0, win.canvas.width, win.canvas.height);
      });
    }
  }

  /** A grid's rows: arrays of { ch, style, link } cells, drawn as runs of one style. */
  function gridWrite(win, x, y, text, style, link) {
    const chars = Array.from(text);
    while (win.rows.length <= y) win.rows.push([]);
    const row = win.rows[y];
    chars.forEach((ch, i) => {
      while (row.length < x + i) row.push({ ch: " " });
      row[x + i] = { ch, style, link };
    });
  }

  function drawGrid(win) {
    win.element.textContent = "";
    for (let y = 0; y < Math.max(win.rows.length, win.height); y++) {
      const line = document.createElement("div");
      line.className = "gridline";
      const row = win.rows[y] || [];
      let run = "";
      let runStyle = null;
      let runLink = null;
      const flush = () => {
        if (run) line.appendChild(styleSpan(run, runStyle, runLink, win.number));
        run = "";
      };
      for (const cell of row) {
        const key = JSON.stringify(cell.style || null) + "|" + cell.link;
        const runKey = JSON.stringify(runStyle || null) + "|" + runLink;
        if (run && key !== runKey) flush();
        if (!run) {
          runStyle = cell.style || null;
          runLink = cell.link == null ? null : cell.link;
        }
        run += cell.ch;
      }
      flush();
      line.appendChild(document.createTextNode(" "));
      win.element.appendChild(line);
    }
  }

  /** Lay the windows out as the tree of an arrangement says. */
  function arrange(root) {
    screen.textContent = "";
    if (root) screen.appendChild(layoutBox(root));
  }

  /**
   * Make a graphics window's canvas the size the story was told, in pixels, keeping what
   * was drawn on it where it still fits.
   */
  function sizeCanvas(win) {
    const width = Math.max(0, win.width * cell.cellWidth);
    const height = Math.max(0, win.height * cell.cellHeight);
    const canvas = win.canvas;
    if (canvas.width === width && canvas.height === height) return;
    draw(win, () => {
      let kept = null;
      if (canvas.width > 0 && canvas.height > 0) {
        kept = document.createElement("canvas");
        kept.width = canvas.width;
        kept.height = canvas.height;
        kept.getContext("2d").drawImage(canvas, 0, 0);
      }
      canvas.width = width;
      canvas.height = height;
      canvas.style.width = width + "px";
      canvas.style.height = height + "px";
      const context = canvas.getContext("2d");
      context.fillStyle = backgroundOf(win);
      context.fillRect(0, 0, width, height);
      if (kept) context.drawImage(kept, 0, 0);
    });
  }

  function layoutBox(layout) {
    if (layout.kind !== "Pair") {
      const win = windows.get(layout.window);
      if (!win) return document.createElement("div");
      win.number = layout.window;
      win.element.style.flex = "";
      win.element.classList.remove("border-bottom", "border-right");
      win.width = layout.width;
      win.height = layout.height;
      if (win.kind === "Grid") drawGrid(win);
      if (win.kind === "Graphics") sizeCanvas(win);
      win.element.classList.add("fill");
      return win.element;
    }
    const box = document.createElement("div");
    const split = layout.split || {};
    const vertical = split.direction === "Above" || split.direction === "Below";
    box.className = "pair " + (vertical ? "column" : "row");
    const first = layoutBox(layout.first);
    const second = layoutBox(layout.second);
    const key = split.direction === "Above" || split.direction === "Left" ? first : second;
    const rest = key === first ? second : first;
    let size;
    if (split.proportional) {
      size = split.size + "%";
    } else {
      const keyWindow = windows.get(split.keyWindow);
      const kind = keyWindow ? keyWindow.kind : "Grid";
      if (kind === "Graphics") {
        // A graphics window's size is in pixels
        size = `${split.size}px`;
      } else {
        const unit = vertical ? (kind === "Buffer" ? "lh" : "glh") : "ch";
        size =
          unit === "ch"
            ? `calc(${split.size}ch + 8px)`
            : `calc(${split.size} * var(--${unit}) + 8px)`;
      }
    }
    key.style.flex = `0 0 ${size}`;
    key.classList.remove("fill");
    rest.style.flex = "1 1 0";
    if (split.border) key.classList.add(vertical ? "border-bottom" : "border-right");
    box.appendChild(first);
    box.appendChild(second);
    return box;
  }

  function mainWindow() {
    for (const r of requests) {
      if (r.request === "line" || r.request === "key") {
        const win = windows.get(r.window);
        if (win && win.kind === "Buffer") return win;
      }
    }
    for (const win of windows.values()) if (win.kind === "Buffer") return win;
    return null;
  }

  function scrollDown(win) {
    win.element.scrollTop = win.element.scrollHeight;
  }

  function apply(pause) {
    for (const e of pause.events) {
      const win = windows.get(e.window);
      switch (e.event) {
        case "windowOpened":
          openWindow(e.window, e.kind);
          break;
        case "windowClosed":
          if (win) win.element.remove();
          windows.delete(e.window);
          break;
        case "windowsArranged":
          arrange(e.root);
          break;
        case "windowCleared":
          if (win) clearWindow(win);
          break;
        case "textPrinted":
          if (win && win.kind === "Buffer") {
            win.text.appendChild(styleSpan(e.text, e.style, e.hyperlink, e.window));
          }
          break;
        case "gridTextWritten":
          if (win && win.kind === "Grid") gridWrite(win, e.x, e.y, e.text, e.style, e.hyperlink);
          break;
        case "backgroundColorSet":
          if (win && win.kind === "Graphics") win.background = e.color;
          else if (win) win.element.style.backgroundColor = color(e.color);
          break;
        case "imageDrawn":
          if (win && win.kind === "Buffer") {
            inlineImage(win, e);
          } else if (win && win.kind === "Graphics") {
            const image = picture(e.image);
            draw(win, () =>
              image.then((loaded) => {
                if (loaded) win.canvas.getContext("2d").drawImage(loaded, e.x, e.y, e.width, e.height);
              }),
            );
          }
          break;
        case "rectangleFilled":
          if (win && win.kind === "Graphics") {
            draw(win, () => {
              const context = win.canvas.getContext("2d");
              context.fillStyle = e.color != null ? color(e.color) : backgroundOf(win);
              context.fillRect(e.x, e.y, e.width, e.height);
            });
          }
          break;
        case "flowBroken":
          if (win && win.kind === "Buffer") {
            const brk = document.createElement("div");
            brk.className = "flow-break";
            win.text.appendChild(brk);
          }
          break;
        case "soundChannelCreated":
          channelOpened(e.channel, e.volume);
          break;
        case "soundChannelDestroyed":
          channelClosed(e.channel);
          break;
        case "soundPlayed":
          soundPlayed(e);
          break;
        case "soundStopped": {
          const channel = channels.get(e.channel);
          if (channel) silence(channel);
          break;
        }
        case "soundPaused":
          soundPaused(e);
          break;
        case "soundVolumeChanged":
          volumeChanged(e);
          break;
        case "beepSounded":
          beep(e.number);
          break;
        case "runtimeWarning": {
          const main = mainWindow();
          if (main) main.text.appendChild(styleSpan("[" + e.message + "]\n", { style: "Alert" }));
          break;
        }
        case "storyEnded":
          ended = true;
          break;
      }
    }
    for (const win of windows.values()) if (win.kind === "Grid") drawGrid(win);
    requests = pause.requests || [];
    if (pause.reason === "Ended") ended = true;
    if (timer) {
      clearTimeout(timer);
      timer = null;
    }
    if (pause.timerMilliseconds != null && !ended) {
      timer = setTimeout(() => {
        if (!running) send({ kind: "timer" });
      }, pause.timerMilliseconds);
    }
    prompt();
  }

  /** Offer the input the story waits for. */
  function prompt() {
    // What the player was typing survives a pause the story made without taking the line,
    // as when it was told a sound had ended
    let typed = null;
    if (lineInput) {
      typed = { window: lineInput.window, text: lineInput.element.textContent };
      lineInput.element.remove();
      lineInput = null;
    }
    const main = mainWindow();
    if (ended) {
      setNotice("The story has ended.", true);
    } else {
      setNotice("", false);
    }
    const line = requests.find((r) => r.request === "line");
    if (line && !ended) {
      const win = windows.get(line.window);
      if (win && win.kind === "Buffer") {
        const input = document.createElement("span");
        input.className = "input glk-input";
        input.contentEditable = "plaintext-only";
        input.spellcheck = false;
        input.textContent =
          typed && typed.window === line.window && !line.initialText ? typed.text : line.initialText || "";
        win.text.appendChild(input);
        lineInput = { element: input, window: line.window };
        input.addEventListener("keydown", lineKey);
        setTimeout(() => {
          input.focus();
          placeCaretAtEnd(input);
        }, 0);
      }
    }
    if (main) scrollDown(main);
  }

  function lineKey(event) {
    const input = lineInput;
    if (!input) return;
    if (event.key === "Enter") {
      event.preventDefault();
      // The story is busy for a moment, as when told a sound has ended: the line waits
      if (running) return;
      const text = input.element.textContent.replace(/\n/g, "");
      if (text) history.push(text);
      historyAt = history.length;
      input.element.contentEditable = "false";
      input.element.removeEventListener("keydown", lineKey);
      // The story echoes the line itself
      input.element.remove();
      lineInput = null;
      send({ kind: "line", text, window: input.window });
    } else if (event.key === "ArrowUp" || event.key === "ArrowDown") {
      event.preventDefault();
      historyAt = Math.max(0, Math.min(history.length, historyAt + (event.key === "ArrowUp" ? -1 : 1)));
      input.element.textContent = history[historyAt] || "";
      placeCaretAtEnd(input.element);
    }
  }

  function placeCaretAtEnd(element) {
    const range = document.createRange();
    range.selectNodeContents(element);
    range.collapse(false);
    const selection = window.getSelection();
    selection.removeAllRanges();
    selection.addRange(range);
  }

  const SPECIAL_KEYS = {
    Enter: "Return",
    Backspace: "Delete",
    Delete: "Delete",
    Escape: "Escape",
    Tab: "Tab",
    ArrowUp: "Up",
    ArrowDown: "Down",
    ArrowLeft: "Left",
    ArrowRight: "Right",
    PageUp: "PageUp",
    PageDown: "PageDown",
    Home: "Home",
    End: "End",
  };

  document.addEventListener("keydown", (event) => {
    if (running || ended || lineInput && document.activeElement === lineInput.element) return;
    const key = requests.find((r) => r.request === "key");
    if (key) {
      const special = SPECIAL_KEYS[event.key];
      if (special || event.key.length === 1 || Array.from(event.key).length === 1) {
        event.preventDefault();
        send({ kind: "key", key: special || event.key, window: key.window });
      }
    } else if (lineInput && !event.ctrlKey && !event.metaKey && !event.altKey) {
      lineInput.element.focus();
      placeCaretAtEnd(lineInput.element);
    }
  });

  document.addEventListener("click", () => {
    if (lineInput && !window.getSelection().toString()) {
      lineInput.element.focus();
    }
  });

  function setNotice(text, visible) {
    notice.textContent = text;
    notice.hidden = !visible;
  }

  function send(input) {
    if (running) return;
    running = true;
    requests = [];
    setNotice("", false);
    vscode.postMessage({ type: "input", input });
  }

  window.addEventListener("message", (event) => {
    const message = event.data;
    switch (message.type) {
      case "start":
        windows.clear();
        stopAllSound();
        pictures.clear();
        resourceWaiters.clear();
        // As the player told the story when it opened it
        cell = lastSize;
        screen.textContent = "";
        requests = [];
        ended = false;
        running = true;
        break;
      case "pause":
        running = false;
        apply(message.pause);
        answerPending();
        break;
      case "interrupted":
        running = false;
        requests = [];
        stopAllSound();
        setNotice("The story was stopped. Restart it to play again.", true);
        break;
      case "resource": {
        const key = message.kind + ":" + message.number;
        const waiter = resourceWaiters.get(key);
        resourceWaiters.delete(key);
        if (waiter) waiter(message.resource);
        break;
      }
      case "failed":
        running = false;
        ended = true;
        setNotice(message.message, true);
        break;
    }
  });

  // Sound. Each of the story's channels is a gain node, through which its sound plays as
  // an AudioBufferSourceNode, made anew for each play, and on a pause, for the resumption
  // from where it was. Ogg is decoded by the browser, AIFF here (the browser cannot), and
  // MOD music is rendered by mod.js.
  let audio = null;
  const channels = new Map();
  /** Sounds asked for, by number: a promise of an AudioBuffer, or of null. */
  const sounds = new Map();

  function audioContext() {
    if (!audio) audio = new AudioContext();
    return audio;
  }

  // A browser lets sound start only after the user has done something in the page
  for (const kind of ["keydown", "mousedown"]) {
    document.addEventListener(kind, () => {
      if (audio && audio.state === "suspended") void audio.resume();
    });
  }

  function sound(number) {
    if (!sounds.has(number)) {
      sounds.set(
        number,
        new Promise((resolve) => {
          resourceWaiters.set("sound:" + number, (resource) => {
            if (!resource) return resolve(null);
            const bytes = Uint8Array.from(atob(resource.data), (c) => c.charCodeAt(0));
            if (resource.chunkType === "FORM") {
              resolve(decodeAiff(bytes));
            } else if (resource.chunkType === "OGGV") {
              audioContext()
                .decodeAudioData(bytes.buffer)
                .then(resolve, () => resolve(null));
            } else if (resource.chunkType === "MOD ") {
              resolve(decodeMod(bytes));
            } else {
              resolve(null);
            }
          });
          vscode.postMessage({ type: "resource", kind: "sound", number });
        }),
      );
    }
    return sounds.get(number);
  }

  /** A MOD module, rendered, as an AudioBuffer, or null. */
  function decodeMod(bytes) {
    const context = audioContext();
    const rendered = window.QuiddityMod ? window.QuiddityMod.render(bytes, context.sampleRate) : null;
    if (!rendered || rendered.left.length === 0) return null;
    const buffer = context.createBuffer(2, rendered.left.length, context.sampleRate);
    buffer.copyToChannel(rendered.left, 0);
    buffer.copyToChannel(rendered.right, 1);
    return buffer;
  }

  /** An AIFF (or uncompressed AIFF-C) file as an AudioBuffer, or null. */
  function decodeAiff(bytes) {
    const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
    const tag = (at) => String.fromCharCode(bytes[at], bytes[at + 1], bytes[at + 2], bytes[at + 3]);
    if (bytes.length < 12 || tag(0) !== "FORM") return null;
    const form = tag(8);
    if (form !== "AIFF" && form !== "AIFC") return null;
    let channelCount = 0, frames = 0, bits = 0, rate = 0, littleEndian = false, samples = -1;
    for (let at = 12; at + 8 <= bytes.length; ) {
      const id = tag(at);
      const size = view.getUint32(at + 4);
      const body = at + 8;
      if (id === "COMM") {
        channelCount = view.getInt16(body);
        frames = view.getUint32(body + 2);
        bits = view.getInt16(body + 6);
        // The sample rate, an 80-bit extended float
        const exponent = view.getUint16(body + 8) & 0x7fff;
        const mantissa = view.getUint32(body + 10) * 2 ** 32 + view.getUint32(body + 14);
        rate = mantissa * 2 ** (exponent - 16383 - 63);
        if (form === "AIFC" && size >= 22) {
          const compression = tag(body + 18);
          if (compression === "sowt") littleEndian = true;
          else if (compression !== "NONE") return null;
        }
      } else if (id === "SSND") {
        samples = body + 8 + view.getUint32(body);
      }
      at = body + size + (size & 1);
    }
    if (samples < 0 || channelCount < 1 || frames < 1 || rate < 1 || bits < 1 || bits > 32) return null;
    const width = Math.ceil(bits / 8);
    frames = Math.min(frames, Math.floor((bytes.length - samples) / (width * channelCount)));
    if (frames < 1) return null;
    const buffer = audioContext().createBuffer(channelCount, frames, Math.round(rate));
    const scale = 2 ** (8 * width - 1);
    for (let c = 0; c < channelCount; c++) {
      const out = buffer.getChannelData(c);
      for (let f = 0; f < frames; f++) {
        const at = samples + (f * channelCount + c) * width;
        let value = 0;
        for (let b = 0; b < width; b++) {
          value = value * 256 + bytes[littleEndian ? at + width - 1 - b : at + b];
        }
        if (value >= scale) value -= 2 * scale;
        out[f] = value / scale;
      }
    }
    return buffer;
  }

  function channelOpened(number, volume) {
    const context = audioContext();
    const gain = context.createGain();
    gain.gain.value = volume / 0x10000;
    gain.connect(context.destination);
    channels.set(number, { gain, source: null, play: null, paused: false });
  }

  /** Stop what a channel plays, without telling the story it ended. */
  function silence(channel) {
    channel.play = null;
    if (channel.source) {
      channel.source.onended = null;
      try {
        channel.source.stop();
      } catch {
        // It had not started
      }
      channel.source = null;
    }
  }

  /** Start, or carry on, a channel's play: a sound, how many plays are left, and where in it. */
  function startPlay(number, channel, play) {
    if (channel.play !== play || channel.paused || !play.buffer) return;
    const context = audioContext();
    const source = context.createBufferSource();
    source.buffer = play.buffer;
    source.loop = play.remaining < 0;
    source.connect(channel.gain);
    play.startedAt = context.currentTime - play.offset;
    source.onended = () => {
      if (channel.play !== play || channel.paused) return;
      channel.source = null;
      play.offset = 0;
      if (play.remaining > 1) {
        play.remaining--;
        startPlay(number, channel, play);
      } else {
        channel.play = null;
        if (play.notify) answer({ kind: "soundEnded", channel: number });
      }
    };
    source.start(0, play.offset % play.buffer.duration);
    channel.source = source;
  }

  function soundPlayed(e) {
    const channel = channels.get(e.channel);
    if (!channel) return;
    silence(channel);
    const play = { remaining: e.repeats, notify: e.notify, offset: 0, buffer: null, startedAt: 0 };
    channel.play = play;
    sound(e.sound).then((buffer) => {
      if (channel.play !== play) return;
      if (!buffer) {
        // A sound that cannot be played has ended, as far as the story knows
        channel.play = null;
        if (play.notify) answer({ kind: "soundEnded", channel: e.channel });
        return;
      }
      play.buffer = buffer;
      startPlay(e.channel, channel, play);
    });
  }

  function soundPaused(e) {
    const channel = channels.get(e.channel);
    if (!channel || channel.paused === e.paused) return;
    channel.paused = e.paused;
    const play = channel.play;
    if (e.paused) {
      if (play && channel.source) {
        play.offset = audioContext().currentTime - play.startedAt;
        channel.source.onended = null;
        channel.source.stop();
        channel.source = null;
      }
    } else if (play) {
      startPlay(e.channel, channel, play);
    }
  }

  function volumeChanged(e) {
    const channel = channels.get(e.channel);
    if (!channel) return;
    const gain = channel.gain.gain;
    const now = audioContext().currentTime;
    const target = e.volume / 0x10000;
    gain.cancelScheduledValues(now);
    gain.setValueAtTime(gain.value, now);
    if (e.duration > 0) {
      gain.linearRampToValueAtTime(target, now + e.duration / 1000);
      const change = (channel.change = {});
      if (e.notify) {
        setTimeout(() => {
          if (channel.change === change && channels.get(e.channel) === channel) {
            answer({ kind: "volumeChanged", channel: e.channel });
          }
        }, e.duration);
      }
    } else {
      channel.change = null;
      gain.setValueAtTime(target, now);
    }
  }

  function channelClosed(number) {
    const channel = channels.get(number);
    if (!channel) return;
    silence(channel);
    channel.gain.disconnect();
    channels.delete(number);
    for (let i = pendingAnswers.length - 1; i >= 0; i--) {
      if (pendingAnswers[i].channel === number) pendingAnswers.splice(i, 1);
    }
  }

  function stopAllSound() {
    for (const number of [...channels.keys()]) channelClosed(number);
    sounds.clear();
    pendingAnswers.length = 0;
  }

  /** One of the Z-machine's beeps: high, or low. */
  function beep(number) {
    const context = audioContext();
    const oscillator = context.createOscillator();
    const gain = context.createGain();
    oscillator.frequency.value = number === 1 ? 880 : 220;
    gain.gain.value = 0.15;
    oscillator.connect(gain);
    gain.connect(context.destination);
    oscillator.start();
    oscillator.stop(context.currentTime + 0.12);
  }

  /** Tell the story about a sound, now if it waits for input, or else once it does. */
  function answer(input) {
    pendingAnswers.push(input);
    answerPending();
  }

  function answerPending() {
    if (running || ended || pendingAnswers.length === 0) return;
    const input = pendingAnswers.shift();
    if (!channels.has(input.channel)) return answerPending();
    send(input);
  }

  /**
   * The pane's size in characters of the text's font, and a character's size in pixels,
   * which a story's graphics windows and pictures are measured in.
   */
  function screenSize() {
    const probe = document.createElement("span");
    probe.className = "measure";
    probe.textContent = "0".repeat(100);
    document.body.appendChild(probe);
    const box = probe.getBoundingClientRect();
    probe.remove();
    const cellWidth = Math.max(1, box.width / 100);
    const cellHeight = Math.max(1, box.height);
    return {
      width: Math.max(20, Math.floor((screen.clientWidth - 24) / cellWidth)),
      height: Math.max(5, Math.floor(screen.clientHeight / cellHeight)),
      cellWidth: Math.max(1, Math.round(cellWidth)),
      cellHeight: Math.max(1, Math.round(cellHeight)),
    };
  }

  let lastSize = screenSize();
  let resizing = null;
  new ResizeObserver(() => {
    clearTimeout(resizing);
    resizing = setTimeout(() => {
      const size = screenSize();
      if (size.width !== lastSize.width || size.height !== lastSize.height) {
        lastSize = size;
        vscode.postMessage({ type: "size", size });
      }
    }, 250);
  }).observe(screen);

  vscode.postMessage({ type: "ready", size: lastSize });
})();
