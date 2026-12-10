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
 * this writes the elements the Windows app writes. The Mac app reads and
 * writes the same file (without "changed", and keeping only the label "***",
 * which marks the winning node), as Zoom did before it.
 *
 * A test command ("test me") plays several commands in one turn, numbering
 * each as it goes: "[1] north". As the Windows app does, its reply is split
 * there into steps, each a node of its own under the one before, with what
 * was played after the test under the last step. The file keeps a test as
 * one node, its reply and expected reply whole, its children those of the
 * last step; steps are never played as commands, but by playing the test.
 */
/** The label which marks the winning node. */
export const WINNING_LABEL = "***";

/** Whether a node is marked as the winning one. */
export function isWinning(node: SkeinNode): boolean {
  return node.label.startsWith(WINNING_LABEL);
}

export interface SkeinNode {
  id: string;
  command: string;
  /** What the story said in reply when this node was last played. */
  result: string;
  /** What it is expected to say: what was blessed. */
  expected: string;
  label: string;
  changed: boolean;
  /** Whether this is a step of the test command above it, not a command played. */
  step: boolean;
  /** Whether it is kept when the Skein is trimmed. */
  locked: boolean;
  children: SkeinNode[];
  parent?: SkeinNode;
}

/** Whether a command runs a test, as the Windows app tells. */
export function isTestCommand(command: string): boolean {
  return command.slice(0, 5).toLowerCase() === "test ";
}

/**
 * A test's reply, split where each step begins, at "[1]", "[2]" and so on in
 * turn: first what came before the first step, then each step, its command
 * on its first line. Empty for an empty reply.
 */
export function splitSteps(reply: string): string[] {
  const parts: string[] = [];
  if (!reply) {
    return parts;
  }
  let from = 0;
  for (let n = 1; from < reply.length; n++) {
    const marker = `[${n}]`;
    const found = reply.indexOf(marker, from);
    if (found < 0) {
      break;
    }
    parts.push(reply.slice(from, found));
    from = found + marker.length;
  }
  if (from < reply.length) {
    parts.push(reply.slice(from));
  }
  return parts;
}

/** A step's command: its first line, trimmed. */
function stepCommand(part: string): string {
  const trimmed = part.trim();
  const end = trimmed.indexOf("\n");
  return end < 0 ? trimmed : trimmed.slice(0, end);
}

/** A step's reply: what follows its first line. */
function stepReply(part: string): string {
  const end = part.indexOf("\n");
  return end < 0 ? part : part.slice(end + 1);
}

/** The last step of a test, following its steps down; the node itself if it has none. */
export function lastStep(node: SkeinNode): SkeinNode {
  let at = node;
  for (;;) {
    const steps = at.children.filter((c) => c.step);
    if (steps.length !== 1) {
      return at;
    }
    at = steps[0];
  }
}

/** The command a node belongs to: itself, or for a step, the test above it. */
export function commandOf(node: SkeinNode): SkeinNode {
  let at = node;
  while (at.step && at.parent) {
    at = at.parent;
  }
  return at;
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
  child(parent: SkeinNode, command: string, step = false): SkeinNode {
    const found = parent.children.find(
      (c) => c.command === command && c.step === step,
    );
    if (found) {
      return found;
    }
    const node = newNode(this.newId(), command);
    node.step = step;
    node.parent = parent;
    parent.children.push(node);
    return node;
  }

  /**
   * Record what a node said when played, splitting a test's reply into its
   * steps; with the node that play goes on from: the node, or the last step.
   * Steps the test no longer plays go, and what was played after the test
   * moves to its new last step.
   */
  played(node: SkeinNode, reply: string): SkeinNode {
    if (!isTestCommand(node.command)) {
      node.result = reply;
      return node;
    }
    const before = lastStep(node);
    const parts = splitSteps(reply);
    node.result = parts.length ? parts[0] : reply;
    let at = node;
    for (const part of parts.slice(1)) {
      const step = this.child(at, stepCommand(part), true);
      at.children = at.children.filter((c) => !c.step || c === step);
      step.result = stepReply(part);
      at = step;
    }
    at.children = at.children.filter((c) => !c.step);
    if (before !== at) {
      for (const child of before.children.filter((c) => !c.step)) {
        child.parent = at;
        at.children.push(child);
      }
      before.children = before.children.filter((c) => c.step);
    }
    return at;
  }

  remove(node: SkeinNode) {
    if (node.parent) {
      node.parent.children = node.parent.children.filter((c) => c !== node);
      node.parent = undefined;
    }
  }

  // --- Editing --------------------------------------------------------------
  //
  // As the Windows app edits a Skein: a command can be changed, a command put
  // before or after another, a new thread begun from a node, and a node
  // deleted alone, what followed it taking its place. The root and a test's
  // steps are not edited, but a test's command is, as one node with its steps.
  // What a thread said no longer stands once a command in it changes, so the
  // latest replies below an edit are forgotten, as if never played, until the
  // thread is played again; what is expected of each node is kept.

  /** Change a node's command; a test's steps go with its old command. */
  edit(node: SkeinNode, command: string) {
    if (!node.parent || node.step) {
      return;
    }
    const followers = this.followers(node);
    node.children = followers;
    for (const child of followers) {
      child.parent = node;
    }
    node.command = command;
    forget(node);
  }

  /** Put a new command before a node, between it and its parent. */
  insertBefore(node: SkeinNode, command: string): SkeinNode | undefined {
    const parent = node.parent;
    if (!parent || node.step) {
      return undefined;
    }
    const inserted = newNode(this.newId(), command);
    inserted.parent = parent;
    parent.children[parent.children.indexOf(node)] = inserted;
    node.parent = inserted;
    inserted.children.push(node);
    forget(inserted);
    return inserted;
  }

  /**
   * Put a new command after a node, before what follows it, if one command
   * does; after a test, after its last step.
   */
  insertAfter(node: SkeinNode, command: string): SkeinNode | undefined {
    if (node.step) {
      return undefined;
    }
    const followers = this.followers(node);
    if (followers.length > 1) {
      return undefined;
    }
    return followers.length === 1
      ? this.insertBefore(followers[0], command)
      : this.branch(node, command);
  }

  /** Begin a new thread after a node, with a command; after a test, after its last step. */
  branch(node: SkeinNode, command: string): SkeinNode | undefined {
    if (node.step) {
      return undefined;
    }
    const at = lastStep(node);
    const added = newNode(this.newId(), command);
    added.parent = at;
    at.children.push(added);
    return added;
  }

  /** Delete a node alone, or a test with its steps, what followed it taking its place. */
  removeSingle(node: SkeinNode) {
    const parent = node.parent;
    if (!parent || node.step) {
      return;
    }
    const followers = this.followers(node);
    for (const child of followers) {
      child.parent = parent;
    }
    parent.children.splice(parent.children.indexOf(node), 1, ...followers);
    node.children = [];
    node.parent = undefined;
  }

  // --- Moving, copying, locking and trimming -----------------------------------
  //
  // As in the Windows app: a node can be moved, or copied, with what follows it, to
  // follow another node (not one after it), and a thread can be locked, so that
  // trimming the Skein, which deletes every node not locked, keeps it. Moved or copied
  // nodes are in a new thread, so their latest replies are forgotten, as after an edit.
  // A step goes with its test, and what is put after a test goes after its last step.
  // Locks are kept in the file as Zoom kept them, as nodes not temporary, which the
  // Inform apps read past.

  /** Whether a node can be moved or copied to follow another. */
  canMove(node: SkeinNode, to: SkeinNode): boolean {
    const moving = commandOf(node);
    if (!moving.parent || to.step) {
      return false;
    }
    for (let at: SkeinNode | undefined = to; at; at = at.parent) {
      if (at === moving) {
        return false;
      }
    }
    return lastStep(to) !== moving.parent;
  }

  /** Move a node, with what follows it, to follow another. */
  move(node: SkeinNode, to: SkeinNode): SkeinNode | undefined {
    if (!this.canMove(node, to)) {
      return undefined;
    }
    const moving = commandOf(node);
    this.remove(moving);
    return this.attach(moving, to);
  }

  /** Copy a node, with what follows it, to follow another. */
  copy(node: SkeinNode, to: SkeinNode): SkeinNode | undefined {
    if (!this.canMove(node, to)) {
      return undefined;
    }
    return this.attach(this.clone(commandOf(node)), to);
  }

  private attach(node: SkeinNode, to: SkeinNode): SkeinNode {
    const at = lastStep(to);
    node.parent = at;
    at.children.push(node);
    forget(node);
    return node;
  }

  private clone(node: SkeinNode): SkeinNode {
    const copy: SkeinNode = {
      ...node,
      id: this.newId(),
      parent: undefined,
      children: [],
    };
    // One node wins: the one copied, not its copy
    if (isWinning(copy)) {
      copy.label = "";
    }
    for (const child of node.children) {
      const c = this.clone(child);
      c.parent = copy;
      copy.children.push(c);
    }
    return copy;
  }

  /**
   * The winning node: the end of the thread that wins the story, from which a release's
   * walkthrough (a solution file) is made. The apps mark it with the label "***"; inblorb,
   * like the Mac app, takes any label beginning so as marking one.
   */
  winning(): SkeinNode | undefined {
    for (const node of this.nodes()) {
      if (isWinning(node)) {
        return node;
      }
    }
    return undefined;
  }

  /** Make a node the winning one, as the only one; or, if it is, no longer. */
  toggleWinning(node: SkeinNode) {
    const command = commandOf(node);
    if (isWinning(command)) {
      command.label = "";
      return;
    }
    for (const n of this.nodes()) {
      if (isWinning(n)) {
        n.label = "";
      }
    }
    command.label = WINNING_LABEL;
  }

  /** Lock a node's thread, from the root to it, so that trimming keeps it. */
  lock(node: SkeinNode) {
    for (let at: SkeinNode | undefined = commandOf(node); at; at = at.parent) {
      at.locked = true;
    }
  }

  /** Unlock a node and every node after it. */
  unlock(node: SkeinNode) {
    for (const at of this.nodes(commandOf(node))) {
      at.locked = false;
    }
  }

  /** Whether a node is locked: a step, as its test is. */
  isLocked(node: SkeinNode): boolean {
    return commandOf(node).locked;
  }

  /**
   * Delete every node that is not locked, with what follows it, except those of the
   * thread to a node to be kept; with how many commands were deleted.
   */
  trim(keep?: SkeinNode): number {
    const kept = new Set<SkeinNode>();
    for (let at = keep; at; at = at.parent) {
      kept.add(commandOf(at));
    }
    let deleted = 0;
    const visit = (node: SkeinNode) => {
      for (const child of [...node.children]) {
        if (child.step || child.locked || kept.has(child)) {
          visit(child);
        } else {
          deleted += [...this.nodes(child)].filter((n) => !n.step).length;
          this.remove(child);
        }
      }
    };
    visit(this.root);
    return deleted;
  }

  /** What was played after a node: its children, or a test's, under its last step. */
  private followers(node: SkeinNode): SkeinNode[] {
    return lastStep(node).children.filter((c) => !c.step);
  }

  private newId(): string {
    let id: string;
    do {
      id = `node-${this.next++}`;
    } while (this.find(id));
    return id;
  }
}

/** Forget the latest replies of a node and every node after it. */
function forget(node: SkeinNode) {
  node.result = "";
  for (const child of node.children) {
    forget(child);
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
    step: false,
    locked: false,
    children: [],
  };
}

/**
 * The commands from the root to a node, not counting the root's own; a
 * test's steps are not commands, as the test plays them.
 */
export function thread(node: SkeinNode): string[] {
  const commands: string[] = [];
  for (let n: SkeinNode | undefined = node; n?.parent; n = n.parent) {
    if (!n.step) {
      commands.unshift(n.command);
    }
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

/**
 * Text as XML holds it: without the characters XML 1.0 cannot hold at all,
 * such as the control characters a story may print, which would stop the
 * file being read, and which the Mac app leaves out as it writes too.
 */
function escape(text: string): string {
  return text
    .replace(/[^\t\n\r\u0020-\uD7FF\uE000-\uFFFD\u{10000}-\u{10FFFF}]/gu, "")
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
    // Locked, as Zoom marked a node to be kept: not temporary
    node.locked = /^\s*NO\s*$/i.test(element(body, "temporary"));
    if (isTestCommand(node.command)) {
      splitTest(node);
    }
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
    const parent = lastStep(entry.node);
    for (const id of entry.children) {
      const child = items.get(id);
      if (child && !placed.has(id)) {
        placed.add(id);
        child.node.parent = parent;
        parent.children.push(child.node);
        link(child);
      }
    }
  };
  link(root);
  return new Skein(root.node);
}

/**
 * Split a test read from a file into its steps, by its reply, each step
 * expected to say what the same step of its expected reply says, as the
 * Windows app reads it.
 */
function splitTest(node: SkeinNode) {
  const results = splitSteps(node.result);
  const expecteds = splitSteps(node.expected);
  node.result = results.length ? results[0] : "";
  node.expected = results.length && expecteds.length ? expecteds[0] : "";
  let at = node;
  for (const [i, part] of results.slice(1).entries()) {
    const step = newNode(`${node.id}-step-${i + 1}`, stepCommand(part));
    step.step = true;
    step.result = stepReply(part);
    step.expected = i + 1 < expecteds.length ? stepReply(expecteds[i + 1]) : "";
    step.parent = at;
    at.children.push(step);
    at = step;
  }
}

/** A test's reply, or expected reply, whole again, with its steps. */
function joinSteps(node: SkeinNode, text: (n: SkeinNode) => string): string {
  let joined = text(node);
  let n = 1;
  for (let at = node; ; n++) {
    const steps = at.children.filter((c) => c.step);
    if (steps.length !== 1) {
      break;
    }
    at = steps[0];
    joined += `[${n}] ${at.command}\n${text(at)}`;
  }
  return joined;
}

/** The text of a Skein.skein file for a Skein, as the Windows app writes it. */
export function serializeSkein(skein: Skein): string {
  const lines = [
    '<?xml version="1.0" encoding="UTF-8"?>',
    `<Skein rootNode="${escape(skein.root.id)}">`,
    "  <generator>Quiddity</generator>",
  ];
  for (const node of skein.nodes()) {
    if (node.step) {
      continue;
    }
    const children = lastStep(node).children.filter((c) => !c.step);
    lines.push(
      `  <item nodeId="${escape(node.id)}">`,
      `    <command xml:space="preserve">${escape(node.command)}</command>`,
      `    <result xml:space="preserve">${escape(joinSteps(node, (n) => n.result))}</result>`,
      `    <commentary xml:space="preserve">${escape(joinSteps(node, (n) => n.expected))}</commentary>`,
      `    <changed>${node.changed ? "YES" : "NO"}</changed>`,
    );
    if (node.locked) {
      lines.push("    <temporary>NO</temporary>");
    }
    if (node.label) {
      lines.push(
        `    <annotation xml:space="preserve">${escape(node.label)}</annotation>`,
      );
    }
    if (children.length) {
      lines.push("    <children>");
      for (const child of children) {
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
