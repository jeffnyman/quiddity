#!/usr/bin/env python3
"""Writes the inputs of the comparisons in tests/Quiddity.Intest.Tests/Data/cases.tsv
into a directory, with the list tools/intest/probe.c reads.

    python3 tools/intest/inputs.py WORK OUT

A recording of play ("play:SET/NAME") becomes its transcript: what follows the
recording's two opening lines, up to the newline before its "--- exit" line. A capture
of problems ("problems:NAME") becomes its standard output, with its standard error put
before the line "Inform 7 has finished." (or at the end, without one). The tests of
Quiddity.Intest make them in just the same way. Each comparison's output goes to
OUT/ID.txt.
"""
import os
import sys

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
COMPILER_DATA = os.path.join(ROOT, "tests", "Quiddity.Compiler.Tests", "Data")


def source(spec, work):
    if spec == "-":
        return spec
    if spec.startswith("play:"):
        with open(os.path.join(COMPILER_DATA, "play", spec[5:] + ".txt"), "rb") as f:
            text = f.read()
        rest = text.split(b"\n", 2)[2]
        transcript = rest[: rest.rfind(b"\n--- exit ")]
        path = os.path.join(work, spec.replace(":", "-").replace("/", "-") + ".txt")
        with open(path, "wb") as f:
            f.write(transcript)
        return path
    if spec.startswith("problems:"):
        with open(os.path.join(COMPILER_DATA, "problems", spec[9:] + ".txt"), "rb") as f:
            lines = f.read().split(b"\n")
        stderr_at = lines.index(b"--- stderr")
        exit_at = next(i for i in range(stderr_at, len(lines)) if lines[i].startswith(b"--- exit"))
        out, err = lines[:stderr_at], lines[stderr_at + 1:exit_at]
        at = out.index(b"Inform 7 has finished.") if b"Inform 7 has finished." in out else len(out)
        path = os.path.join(work, spec.replace(":", "-") + ".txt")
        with open(path, "wb") as f:
            f.write(b"\n".join(out[:at] + err + out[at:]) + b"\n")
        return path
    return os.path.join(ROOT, spec)


def main():
    work, out = sys.argv[1], sys.argv[2]
    os.makedirs(work, exist_ok=True)
    os.makedirs(out, exist_ok=True)
    with open(os.path.join(ROOT, "tests", "Quiddity.Intest.Tests", "Data", "cases.tsv"), encoding="utf-8") as f:
        cases = [line.rstrip("\n").split("\t") for line in f if line.strip()]
    with open(os.path.join(work, "list.txt"), "w", encoding="utf-8", newline="\n") as f:
        for ident, mode, actual, ideal in cases:
            dump = "0" if ident.startswith(("play-", "problems-")) else "1"
            f.write("\t".join([ident, mode, source(actual, work), source(ideal, work),
                               os.path.join(out, ident + ".txt"), dump]) + "\n")
    print(f"inputs.py: {len(cases)} comparisons")


main()
