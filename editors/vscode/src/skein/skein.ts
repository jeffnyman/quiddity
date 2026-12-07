import * as fs from "node:fs";
import * as path from "node:path";

/**
 * A project's Skein, as the Inform apps keep it in the project's Skein.skein:
 * the tree of everything played, each node a command and what the story said
 * in reply, under a root for the story's opening. Each node also keeps the
 * reply it is expected to give, which the apps call blessing it, and an
 * optional label.
 *
 * Nothing here touches VS Code, so it can be tested on its own.
 *
 * The file is XML: a Skein element naming its root node, holding an item for
 * each node, in any order, each with its command, its result (the latest
 * reply), its commentary (the expected reply), whether it has changed, its
 * annotation (the label), and its children, by their node IDs. The apps
 * write a few more elements, which are not needed and are ignored here, and
 * this writes the elements the Windows app writes.
 */
export interface SkeinNode {
  id: string;
  command: string;
  /** What the story said in reply when this node was last played. */
  result: string;
  /** What it is expected to say: what was blessed. */
  expected: string;
  label: string;
  changed: boolean;
  children: SkeinNode[];
  parent?: SkeinNode;
}

/** The root's command, as the apps write it. */
export const ROOT_COMMAND = "- start -";

export class Skein {
  private next = 0;

  constructor(readonly root: SkeinNode) {
    for (const node of this.nodes()) {
      const n = /^node-(\d+)$/.exec(node.id);
      if (n) {
        this.next = Math.max(this.next, Number(n[1]) + 1);
      }
    }
  }

  static empty(): Skein {
    return new Skein(newNode("node-0", ROOT_COMMAND));
  }

  /** Every node, the root first, each before its children. */
  *nodes(from: SkeinNode = this.root): Generator<SkeinNode> {
    yield from;
    for (const child of from.children) {
      yield* this.nodes(child);
    }
  }

  find(id: string): SkeinNode | undefined {
    for (const node of this.nodes()) {
      if (node.id === id) {
        return node;
      }
    }
    return undefined;
  }

  /** The child of a node with a command, made if it has none. */
  child(parent: SkeinNode, command: string): SkeinNode {
    const found = parent.children.find((c) => c.command === command);
    if (found) {
      return found;
    }
    const node = newNode(this.newId(), command);
    node.parent = parent;
    parent.children.push(node);
    return node;
  }

  remove(node: SkeinNode) {
    if (node.parent) {
      node.parent.children = node.parent.children.filter((c) => c !== node);
      node.parent = undefined;
    }
  }

  private newId(): string {
    let id: string;
    do {
      id = `node-${this.next++}`;
    } while (this.find(id));
    return id;
  }
}

function newNode(id: string, command: string): SkeinNode {
  return {
    id,
    command,
    result: "",
    expected: "",
    label: "",
    changed: false,
    children: [],
  };
}

/** The commands from the root to a node, not counting the root's own. */
export function thread(node: SkeinNode): string[] {
  const commands: string[] = [];
  for (let n: SkeinNode | undefined = node; n?.parent; n = n.parent) {
    commands.unshift(n.command);
  }
  return commands;
}

/** The nodes with no children: the ends of the threads. */
export function leaves(skein: Skein): SkeinNode[] {
  return [...skein.nodes()].filter((n) => n.children.length === 0);
}

// --- Reading and writing ----------------------------------------------------

function unescape(text: string): string {
  return text.replace(
    /&(#x[0-9a-f]+|#\d+|lt|gt|amp|quot|apos);/gi,
    (_, e: string) => {
      switch (e.toLowerCase()) {
        case "lt":
          return "<";
        case "gt":
          return ">";
        case "amp":
          return "&";
        case "quot":
          return '"';
        case "apos":
          return "'";
      }
      return String.fromCodePoint(
        e[1].toLowerCase() === "x"
          ? parseInt(e.slice(2), 16)
          : parseInt(e.slice(1), 10),
      );
    },
  );
}

function escape(text: string): string {
  return text
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;");
}

/** The text of an element in an item, without the element: empty if it has none. */
function element(item: string, name: string): string {
  const m = new RegExp(
    `<${name}(?:\\s[^>]*)?(?:/>|>([\\s\\S]*?)</${name}>)`,
  ).exec(item);
  return m?.[1] === undefined ? "" : unescape(m[1]);
}

/** Read a Skein from the text of a Skein.skein file. */
export function parseSkein(xml: string): Skein {
  const rootId = /<Skein\b[^>]*\brootNode\s*=\s*"([^"]*)"/.exec(xml)?.[1];
  const items = new Map<string, { node: SkeinNode; children: string[] }>();
  for (const m of xml.matchAll(
    /<item\b[^>]*\bnodeId\s*=\s*"([^"]*)"[^>]*>([\s\S]*?)<\/item>/g,
  )) {
    const body = m[2];
    const node = newNode(unescape(m[1]), element(body, "command"));
    node.result = normalize(element(body, "result"));
    node.expected = normalize(element(body, "commentary"));
    node.label = element(body, "annotation");
    node.changed = /^\s*YES\s*$/i.test(element(body, "changed"));
    const children = [
      ...body.matchAll(/<child\b[^>]*\bnodeId\s*=\s*"([^"]*)"/g),
    ].map((c) => unescape(c[1]));
    items.set(node.id, { node, children });
  }
  const root = rootId === undefined ? undefined : items.get(unescape(rootId));
  if (!root) {
    return Skein.empty();
  }
  // Link each node to its children, once, so that a malformed file cannot loop
  const placed = new Set<string>([root.node.id]);
  const link = (entry: { node: SkeinNode; children: string[] }) => {
    for (const id of entry.children) {
      const child = items.get(id);
      if (child && !placed.has(id)) {
        placed.add(id);
        child.node.parent = entry.node;
        entry.node.children.push(child.node);
        link(child);
      }
    }
  };
  link(root);
  return new Skein(root.node);
}

/** The text of a Skein.skein file for a Skein, as the Windows app writes it. */
export function serializeSkein(skein: Skein): string {
  const lines = [
    '<?xml version="1.0" encoding="UTF-8"?>',
    `<Skein rootNode="${escape(skein.root.id)}">`,
    "  <generator>Quiddity</generator>",
  ];
  for (const node of skein.nodes()) {
    lines.push(
      `  <item nodeId="${escape(node.id)}">`,
      `    <command xml:space="preserve">${escape(node.command)}</command>`,
      `    <result xml:space="preserve">${escape(node.result)}</result>`,
      `    <commentary xml:space="preserve">${escape(node.expected)}</commentary>`,
      `    <changed>${node.changed ? "YES" : "NO"}</changed>`,
    );
    if (node.label) {
      lines.push(
        `    <annotation xml:space="preserve">${escape(node.label)}</annotation>`,
      );
    }
    if (node.children.length) {
      lines.push("    <children>");
      for (const child of node.children) {
        lines.push(`      <child nodeId="${escape(child.id)}"/>`);
      }
      lines.push("    </children>");
    }
    lines.push("  </item>");
  }
  lines.push("</Skein>", "");
  return lines.join("\n");
}

/** A project's Skein file. */
export function skeinFile(projectDir: string): string {
  return path.join(projectDir, "Skein.skein");
}

/** Read a project's Skein; an empty one if it has none, or it cannot be read. */
export function loadSkein(projectDir: string): Skein {
  try {
    return parseSkein(fs.readFileSync(skeinFile(projectDir), "utf8"));
  } catch {
    return Skein.empty();
  }
}

export function saveSkein(projectDir: string, skein: Skein) {
  const file = skeinFile(projectDir);
  const fresh = file + ".new";
  fs.writeFileSync(fresh, serializeSkein(skein));
  fs.renameSync(fresh, file);
}

// --- Transcripts ------------------------------------------------------------

/** Line endings as \n, as the Windows app keeps them. */
export function normalize(text: string): string {
  return text.replace(/\r\n?/g, "\n");
}

/**
 * The reply to a command, from what the story printed in its main window
 * during the turn, which starts with the command, echoed as it was typed.
 */
export function replyTo(command: string | null, printed: string): string {
  const text = normalize(printed);
  if (command !== null && text.startsWith(command + "\n")) {
    return text.slice(command.length + 1);
  }
  return text;
}

/**
 * The two texts to compare, a node's expected reply and its latest one, as
 * the Windows app compares them: without a final prompt line which both have
 * (or one has, the other being empty), and without leading and trailing
 * white space which both have (or which one has, the other being empty).
 */
export function comparable(expected: string, actual: string): [string, string] {
  let ideal = normalize(expected);
  let real = normalize(actual);
  const prompt = (s: string) => {
    const i = s.lastIndexOf("\n");
    return i < 0 ? undefined : s.slice(i + 1);
  };
  const pi = prompt(ideal);
  const pr = prompt(real);
  if (
    (pi !== undefined && pi === pr) ||
    (ideal === "" && pr === ">") ||
    (real === "" && pi === ">")
  ) {
    if (pi !== undefined) {
      ideal = ideal.slice(0, ideal.lastIndexOf("\n") + 1);
    }
    if (pr !== undefined) {
      real = real.slice(0, real.lastIndexOf("\n") + 1);
    }
  }
  const trailing = (s: string) => /\s*$/.exec(s)![0];
  const ti = trailing(ideal);
  const tr = trailing(real);
  if (ti === tr || ideal === "" || real === "") {
    ideal = ideal.slice(0, ideal.length - ti.length);
    real = real.slice(0, real.length - tr.length);
  }
  const leading = (s: string) => /^\s*/.exec(s)![0];
  const li = leading(ideal);
  const lr = leading(real);
  if (li === lr || ideal === "" || real === "") {
    ideal = ideal.slice(li.length);
    real = real.slice(lr.length);
  }
  return [ideal, real];
}

/** How a node stands: never played, played with nothing expected, as expected, or not. */
export type NodeStatus = "unplayed" | "unblessed" | "matches" | "differs";

export function status(node: SkeinNode): NodeStatus {
  if (!node.result) {
    return "unplayed";
  }
  if (!node.expected) {
    return "unblessed";
  }
  const [ideal, real] = comparable(node.expected, node.result);
  return ideal === real ? "matches" : "differs";
}
