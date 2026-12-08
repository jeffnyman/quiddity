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
    if (lineInput) {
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
        input.textContent = line.initialText || "";
        win.text.appendChild(input);
        lineInput = { element: input, window: line.window };
        input.addEventListener("keydown", lineKey);
        setTimeout(() => input.focus(), 0);
      }
    }
    if (main) scrollDown(main);
  }

  function lineKey(event) {
    const input = lineInput;
    if (!input) return;
    if (event.key === "Enter") {
      event.preventDefault();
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
        break;
      case "interrupted":
        running = false;
        requests = [];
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
