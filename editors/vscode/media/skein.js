// The Skein panel: draws a project's Skein as a tree, top down, each node a
// command (the root, the story's opening), colored by how it stands, with the
// node being played marked; and, for the node chosen, what it said and what
// it is expected to say, with what can be done with it.
(function () {
  "use strict";
  const vscode = acquireVsCodeApi();
  const tree = document.getElementById("tree");
  const details = document.getElementById("details");
  let root = null;
  let project = "";
  let chosen = (vscode.getState() || {}).chosen || null;

  function find(node, id) {
    if (!node) return null;
    if (node.id === id) return node;
    for (const child of node.children) {
      const found = find(child, id);
      if (found) return found;
    }
    return null;
  }

  function act(action, id) {
    vscode.postMessage({ type: "action", action, id });
  }

  function button(text, title, action, id) {
    const b = document.createElement("button");
    b.textContent = text;
    b.title = title;
    b.addEventListener("click", () => act(action, id));
    return b;
  }

  function draw() {
    tree.textContent = "";
    if (!root) return;
    const list = document.createElement("ul");
    list.className = "tree";
    list.appendChild(item(root));
    tree.appendChild(list);
    const current = tree.querySelector(".node.current");
    if (current && !chosen) current.scrollIntoView({ block: "nearest", inline: "center" });
    drawDetails();
  }

  function item(node) {
    const li = document.createElement("li");
    const box = document.createElement("div");
    box.className =
      "node " + node.status + (node.step ? " step" : "") + (node.locked ? " locked" : "") + (node.winning ? " winning" : "") + (node.current ? " current" : "") + (node.id === chosen ? " chosen" : "");
    box.dataset.id = node.id;
    // For the node's context menu, which the extension contributes
    box.dataset.vscodeContext = JSON.stringify({
      webviewSection: "skeinNode",
      preventDefaultContextMenuItems: true,
      project,
      nodeId: node.id,
      skeinRoot: node.parent === null,
      skeinStep: node.step,
      skeinOneFollower: followers(node).length <= 1,
      skeinLocked: node.locked,
      skeinWinning: node.winning,
    });
    if (node.parent !== null) dragFrom(box, node);
    dropOn(box, node);
    box.title = node.parent === null ? "" : node.step ? node.status + ", a step of the test above" : node.status;
    // The winning node's label is shown as its star
    if (node.label && node.label !== "***") {
      const label = document.createElement("div");
      label.className = "label";
      label.textContent = node.label;
      box.appendChild(label);
    }
    const command = document.createElement("div");
    command.className = "command";
    command.textContent = node.command;
    box.appendChild(command);
    box.addEventListener("click", () => {
      chosen = node.id;
      vscode.setState({ chosen });
      draw();
    });
    box.addEventListener("dblclick", () => act("play", node.id));
    li.appendChild(box);
    if (node.children.length) {
      const ul = document.createElement("ul");
      for (const child of node.children) ul.appendChild(item(child));
      li.appendChild(ul);
    }
    return li;
  }

  function text(title, body, className) {
    const section = document.createElement("div");
    section.className = "transcript " + (className || "");
    const h = document.createElement("h3");
    h.textContent = title;
    const pre = document.createElement("pre");
    pre.textContent = body;
    section.appendChild(h);
    section.appendChild(pre);
    return section;
  }

  function drawDetails() {
    const node = chosen ? find(root, chosen) : null;
    details.hidden = !node;
    details.textContent = "";
    if (!node) return;
    const head = document.createElement("div");
    head.className = "head";
    const name = document.createElement("span");
    const title = document.createElement("strong");
    title.textContent = node.command;
    name.appendChild(title);
    head.appendChild(name);
    if (node.step) {
      const test = document.createElement("span");
      test.className = "step-of";
      let at = node;
      while (at.step && at.parent) at = at.parent;
      test.textContent = "a step of “" + at.command + "”";
      name.appendChild(test);
    }
    const actions = document.createElement("span");
    actions.className = "actions";
    actions.appendChild(button("Play to Here", "Play this thread from the start, then play on", "play", node.id));
    actions.appendChild(button("Bless", "Expect what this node said last", "bless", node.id));
    actions.appendChild(button("Bless Thread", "Expect what every node to here said last", "blessThread", node.id));
    if (!node.step && node !== root) actions.appendChild(button("Edit...", "Change this command", "edit", node.id));
    if (!node.step) actions.appendChild(button("Label...", "Label this node", "label", node.id));
    if (!node.step && node !== root)
      actions.appendChild(
        node.winning
          ? button("Not Winning", "This is no longer the winning command", "notWinning", node.id)
          : button("Set Winning", "Make this the winning command, the end of the walkthrough a release can include", "setWinning", node.id),
      );
    if (node.step) {
      actions.appendChild(button("Delete Test...", "Delete the test this is a step of, and what follows it", "delete", node.id));
    } else if (node !== root) {
      actions.appendChild(button("Delete...", "Delete this node and what follows it", "delete", node.id));
    }
    head.appendChild(actions);
    details.appendChild(head);
    const columns = document.createElement("div");
    columns.className = "columns";
    const latest = text("Latest", node.result || "(not played)", node.status);
    latest.id = "latest";
    columns.appendChild(latest);
    columns.appendChild(text("Expected", node.expected || "(not blessed)", ""));
    details.appendChild(columns);
    // What differs is marked when the extension has worked it out, as intest marks it
    if (node.status === "differs") vscode.postMessage({ type: "differences", id: node.id });
  }

  // The latest reply of the node chosen, marked with what was added to and removed from
  // what was expected
  function showDifferences(id, pieces) {
    const latest = document.getElementById("latest");
    if (id !== chosen || !latest || !pieces.length) return;
    latest.querySelector("h3").textContent = "Latest, with what changed";
    const pre = latest.querySelector("pre");
    pre.textContent = "";
    for (const piece of pieces) {
      if (piece.kind === "same") {
        pre.appendChild(document.createTextNode(piece.text));
      } else {
        const mark = document.createElement(piece.kind === "added" ? "ins" : "del");
        mark.className = piece.kind;
        mark.title = piece.kind === "added" ? "Not expected" : "Expected, but not said";
        mark.textContent = piece.text;
        pre.appendChild(mark);
      }
    }
  }

  // Dragging a node onto another moves it there, with what follows it, or with Ctrl
  // copies it; a step is dragged with its test, as the extension moves it
  let dragging = null;

  function dragFrom(box, node) {
    box.draggable = true;
    box.addEventListener("dragstart", (event) => {
      dragging = node;
      event.dataTransfer.effectAllowed = "copyMove";
      event.dataTransfer.setData("text/plain", node.command);
    });
    box.addEventListener("dragend", () => {
      dragging = null;
      for (const over of tree.querySelectorAll(".drop-target")) over.classList.remove("drop-target");
    });
  }

  function canDrop(node) {
    if (!dragging || node.step) return false;
    let moving = dragging;
    while (moving.step && moving.parent) moving = moving.parent;
    for (let at = node; at; at = at.parent) if (at === moving) return false;
    return lastStepOf(node) !== moving.parent;
  }

  function lastStepOf(node) {
    let at = node;
    for (;;) {
      const steps = at.children.filter((c) => c.step);
      if (steps.length !== 1) return at;
      at = steps[0];
    }
  }

  function dropOn(box, node) {
    box.addEventListener("dragover", (event) => {
      if (!canDrop(node)) return;
      event.preventDefault();
      event.dataTransfer.dropEffect = event.ctrlKey || event.metaKey ? "copy" : "move";
      box.classList.add("drop-target");
    });
    box.addEventListener("dragleave", () => box.classList.remove("drop-target"));
    box.addEventListener("drop", (event) => {
      event.preventDefault();
      box.classList.remove("drop-target");
      if (!canDrop(node)) return;
      vscode.postMessage({ type: "drop", id: dragging.id, target: node.id, copy: event.ctrlKey || event.metaKey });
    });
  }

  // What was played after a node: its children, or a test's, under its last step
  function followers(node) {
    let at = node;
    for (;;) {
      const steps = at.children.filter((c) => c.step);
      if (steps.length !== 1) break;
      at = steps[0];
    }
    return at.children.filter((c) => !c.step);
  }

  // Each node's parent, for the delete button's test
  function linkParents(node, parent) {
    node.parent = parent;
    for (const child of node.children) linkParents(child, node);
  }

  document.getElementById("playAll").addEventListener("click", () => act("playAll", ""));
  document.getElementById("trim").addEventListener("click", () => act("trim", ""));

  window.addEventListener("message", (event) => {
    const message = event.data;
    if (message.type === "skein") {
      root = message.root;
      project = message.project;
      linkParents(root, null);
      if (chosen && !find(root, chosen)) chosen = null;
      draw();
    } else if (message.type === "differences") {
      showDifferences(message.id, message.pieces);
    }
  });

  vscode.postMessage({ type: "ready" });
})();
