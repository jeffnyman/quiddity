#!/usr/bin/env python3
"""Makes the corpus on which Quiddity.Intest is checked against intest itself.

    python3 tools/intest/corpus.py

Writes tests/Quiddity.Intest.Tests/Data/cases.tsv, one comparison a line:

    ID <tab> MODE <tab> ACTUAL <tab> IDEAL

and, in Data/mutations and Data/skeins, the inputs it makes. MODE is one of:

    glulxe, frotz, problem      a transcript or the compiler's problems, with -cle
                                (command line echoing) added when the case asks for it
    plain, platform, i6         plain text, text allowing / and \\ to differ, I6's console
    diff, diff-platform         the Differ alone, on the whole of both files
    skein:NODE                  intest -test-skein on the skein file ACTUAL, at NODE
    skein                       the whole skein file ACTUAL, as played against as blessed

ACTUAL and IDEAL are paths from the top of the repository, or "play:SET/NAME" for a
recording in tests/Quiddity.Compiler.Tests/Data/play (its transcript, without the
lines the recording adds), or "problems:NAME" for one in Data/problems (its standard
output with its standard error before "Inform 7 has finished.", as the two would be
when sent to one file). tools/intest/capture.sh plays the comparisons through the
reference intest; the tests make the same inputs in the same way.

The mutations are made with a fixed seed, so the corpus is made the same each time.
"""
import os
import random
import re

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
DATA = os.path.join(ROOT, "tests", "Quiddity.Intest.Tests", "Data")
PLAY = os.path.join(ROOT, "tests", "Quiddity.Compiler.Tests", "Data", "play")
PROBLEMS = os.path.join(ROOT, "tests", "Quiddity.Compiler.Tests", "Data", "problems")
I7 = os.path.join(ROOT, "tests", "GoldenMaster", "inform7")
I6_CONSOLE = os.path.join(ROOT, "tests", "GoldenMaster", "inform6", "Test Errors", "_Console_Ideal")
SETS = {"basic": "Test Basic", "cases": "Test Cases"}


def rel(path):
    return os.path.relpath(path, ROOT).replace(os.sep, "/")


def read(path):
    with open(path, "rb") as f:
        return f.read().decode("utf-8")


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "wb") as f:
        f.write(text.encode("utf-8"))


def echoing(source):
    """Whether a case's source asks for command line echoing, as intest's extractor sees it."""
    if not os.path.exists(source):
        return False
    return any(re.match(r".*Use command line echoing", line) for line in read(source).splitlines())


rng = random.Random(1735689600)
WORDS = ["lamp", "the", "You", "can't", "see", "any", "such", "thing.", "Taken.", "north",
         "Laboratory", "café", "naïve", "über", "a/b", "c:\\d", "123", ">", "[1]", "and"]


def mutate(text, kinds, slashes=False):
    """Some changes to a text, of the kinds given, each at a random place."""
    lines = text.split("\n")
    for kind in kinds:
        if not lines:
            lines = [""]
        i = rng.randrange(len(lines))
        words = lines[i].split(" ")
        j = rng.randrange(len(words))
        if kind == "word":
            words[j] = rng.choice(WORDS)
        elif kind == "dropword":
            del words[j]
        elif kind == "addword":
            words.insert(j, rng.choice(WORDS))
        elif kind == "letter" and words[j]:
            k = rng.randrange(len(words[j]))
            words[j] = words[j][:k] + rng.choice("xyzé") + words[j][k + 1:]
        if kind in ("word", "dropword", "addword", "letter"):
            lines[i] = " ".join(words)
        elif kind == "dropline":
            del lines[i]
        elif kind == "dupline":
            lines.insert(i, lines[i])
        elif kind == "addline":
            lines.insert(i, " ".join(rng.choice(WORDS) for _ in range(rng.randrange(1, 6))))
        elif kind == "truncate":
            lines = lines[: i + 1]
        elif kind == "turn":
            turns = [k for k, l in enumerate(lines) if re.match(r"\s*>\[\d+\] ", l)]
            if turns:
                k = rng.choice(turns)
                lines[k] = re.sub(r"\] .*", "] " + rng.choice(WORDS), lines[k])
        elif kind == "dropturn":
            turns = [k for k, l in enumerate(lines) if re.match(r"\s*>\[\d+\] ", l)]
            if turns:
                del lines[rng.choice(turns)]
        elif kind == "serial":
            lines = [re.sub(r"Serial number \d+", "Serial number 999999", l) for l in lines]
        elif kind == "banner":
            lines = [re.sub(r"Inform 7 v[\d.]+", "Inform 7 v9.9.9", l) for l in lines]
        elif kind == "nobanner":
            lines = [l for l in lines if "Serial number" not in l]
        elif kind == "problem":
            probs = [k for k, l in enumerate(lines) if l.startswith("Problem__ ")]
            if probs:
                lines[rng.choice(probs)] = "Problem__ PM_Something"
        elif kind == "slash":
            lines[i] = lines[i] + rng.choice([" a/b/c", " a\\b\\c", " a\\\\b", " x//y"])
    out = "\n".join(lines)
    if slashes:
        out = out.replace("/", rng.choice(["\\", "\\\\", "/"]))
    return out


cases = []


def case(ident, mode, actual, ideal):
    cases.append((ident, mode, actual, ideal))


# Every recorded playthrough, and every problem capture, against its blessed ideal
for set_name, folder in SETS.items():
    for file in sorted(os.listdir(os.path.join(PLAY, set_name))):
        name = file[:-4]
        head = read(os.path.join(PLAY, set_name, file)).split("\n", 2)
        if len(head) < 3 or not head[1].startswith("--- script "):
            continue
        ideal = os.path.join(I7, folder, name + "--I.txt")
        if not os.path.exists(ideal):
            continue
        mode = "glulxe" if head[0] == "--- vm G" else "frotz"
        if echoing(os.path.join(I7, folder, name + ".txt")):
            mode += "-cle"
        case(f"play-{set_name}-{name}", mode, f"play:{set_name}/{name}", rel(ideal))

for file in sorted(os.listdir(PROBLEMS)):
    name = file[:-4]
    ideal = os.path.join(I7, "Test Problems", name + "--I.txt")
    if os.path.exists(ideal):
        mode = "problem-cle" if echoing(os.path.join(I7, "Test Problems", name + ".txt")) else "problem"
        case(f"problems-{name}", mode, f"problems:{name}", rel(ideal))


def small(paths, limit):
    return [p for p in paths if os.path.getsize(p) <= limit]


def mutations(prefix, mode, ideals, count, kinds_from, slashes=False):
    for n, ideal in enumerate(rng.sample(ideals, min(count, len(ideals)))):
        kinds = [rng.choice(kinds_from) for _ in range(rng.choice([1, 1, 2, 3, 12]))]
        ident = f"{prefix}-{n:03d}"
        actual = os.path.join(DATA, "mutations", ident + ".txt")
        write(actual, mutate(read(ideal), kinds, slashes))
        case(ident, mode, rel(actual), rel(ideal))


TEXT_KINDS = ["word", "dropword", "addword", "letter", "dropline", "dupline", "addline", "truncate"]
TURN_KINDS = TEXT_KINDS + ["turn", "dropturn", "serial", "banner", "nobanner"]

g_ideals, z_ideals = [], []
for c in cases:
    if c[2].startswith("play:"):
        (g_ideals if c[1].startswith("glulxe") else z_ideals).append(os.path.join(ROOT, c[3]))
problem_ideals = [os.path.join(ROOT, c[3]) for c in cases if c[2].startswith("problems:")]
i6_ideals = sorted(os.path.join(I6_CONSOLE, f) for f in os.listdir(I6_CONSOLE))

mutations("glulxe", "glulxe", small(g_ideals, 6000), 60, TURN_KINDS)
mutations("glulxe-cle", "glulxe-cle", small(g_ideals, 6000), 15, TURN_KINDS)
mutations("frotz", "frotz", small(z_ideals, 6000), 60, TURN_KINDS)
mutations("frotz-cle", "frotz-cle", small(z_ideals, 6000), 15, TURN_KINDS)
mutations("problem", "problem", small(problem_ideals, 4000), 60, TEXT_KINDS + ["problem"])
mutations("i6", "i6", i6_ideals, 40, TEXT_KINDS + ["slash"])
mutations("plain", "plain", small(problem_ideals + i6_ideals, 4000), 40, TEXT_KINDS + ["slash"])
mutations("platform", "platform", small(problem_ideals + i6_ideals, 4000), 40, TEXT_KINDS + ["slash"], True)
mutations("diff", "diff", small(g_ideals + problem_ideals, 3000), 60, TURN_KINDS + ["slash"])
mutations("diff-platform", "diff-platform", small(problem_ideals + i6_ideals, 3000), 30,
          TEXT_KINDS + ["slash"], True)

# Some small hand-made texts, for the edges of the Differ
EDGES = [
    ("", ""), ("", "Taken."), ("Taken.", ""), ("Taken.", "Taken."), ("Taken.", "Taken!"),
    ("You can see a lamp here.", "You can see a brass lamp here."),
    ("abc", "abd"), ("a b c d e f", "f e d c b a"), ("café au lait", "cafe au lait"),
    ("x/y/z", "x\\y\\z"), ("x/y/z", "x\\\\y\\\\z"), ("x///y", "x////y"), ("a/b", "a\\\\b"),
    ("Release 1 / Serial number 1 / Inform 7 v1\nHello\n", "Release 2 / Serial number 3 / Inform 7 v10.2.0 / D\nHello\n"),
    ("Release 1 / Serial number 1 / Inform 7 v1\nHello\n", "Hello\n"),
    ("before\nRelease 1 / Serial number 1 / Inform 7 v1\nafter one\n", "before!\nRelease 1 / Serial number 22 / Inform 7 v2\nafter two\n"),
    ("The quick brown fox jumps over the lazy dog.", "The quick red fox leaps over the lazy cat."),
    ("one two three four five six seven", "zero one two three five six seven eight"),
    ("aaaaaa bbbbbb", "aaaaaa  bbbbbb"), ("\n\n\n", "\n\n"), ("über naïve", "uber naive"),
]
for n, (ideal, actual) in enumerate(EDGES):
    for mode in ("diff", "diff-platform"):
        ident = f"edge-{mode}-{n:02d}"
        write(os.path.join(DATA, "mutations", ident + "--A.txt"), actual)
        write(os.path.join(DATA, "mutations", ident + "--I.txt"), ideal)
        case(ident, mode, rel(os.path.join(DATA, "mutations", ident + "--A.txt")),
             rel(os.path.join(DATA, "mutations", ident + "--I.txt")))


# Skein files, as the Inform apps and Quiddity write them, read at single nodes and whole
def esc(text):
    return text.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;")


def skein(nodes):
    out = ['<?xml version="1.0" encoding="UTF-8"?>', '<Skein rootNode="node-0">', "  <generator>Quiddity</generator>"]
    for ident, command, result, commentary, children in nodes:
        out.append(f'  <item nodeId="{ident}">')
        out.append(f'    <command xml:space="preserve">{esc(command)}</command>')
        out.append(f'    <result xml:space="preserve">{esc(result)}</result>')
        out.append(f'    <commentary xml:space="preserve">{esc(commentary)}</commentary>')
        out.append("    <changed>NO</changed>")
        if children:
            out.append("    <children>")
            out.extend(f'      <child nodeId="{c}"/>' for c in children)
            out.append("    </children>")
        out.append("  </item>")
    out.append("</Skein>")
    return "\n".join(out) + "\n"


for n in range(12):
    ideals = rng.sample(g_ideals, 3)
    nodes = []
    for k in range(6):
        text = read(rng.choice(ideals))
        part = "\n".join(text.split("\n")[rng.randrange(5): rng.randrange(6, 30)])
        blessed = part if rng.random() < 0.3 else mutate(part, [rng.choice(TURN_KINDS) for _ in range(rng.randrange(1, 4))])
        if rng.random() < 0.15:
            blessed = ""
        command = "- start -" if k == 0 else rng.choice(["look", "take <lamp> & go", "test me", "x café", "i"])
        nodes.append((f"node-{k}", command, part, blessed, [f"node-{k + 1}"] if k < 5 else []))
    path = os.path.join(DATA, "skeins", f"skein-{n:02d}.skein")
    write(path, skein(nodes))
    case(f"skein-{n:02d}", "skein", rel(path), "-")
    for k in range(6):
        case(f"skein-{n:02d}-node-{k}", f"skein:node-{k}", rel(path), "-")

os.makedirs(DATA, exist_ok=True)
with open(os.path.join(DATA, "cases.tsv"), "w", encoding="utf-8", newline="\n") as f:
    for c in cases:
        f.write("\t".join(c) + "\n")
print(f"corpus.py: {len(cases)} comparisons")
