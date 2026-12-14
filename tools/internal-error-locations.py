"""Move the upstream locations of internal errors to where the tangled C now puts them.

Each internal error in the port names the web file and line that upstream's
internal_error macro would report (its __FILE__ and __LINE__), as in
    InternalErrorException.Raise("heading tree failed to verify",
        "inbuild/supervisor-module/Chapter 6/Headings.w", 589);
When the reference commit moves, those lines can shift. Run this from the repository
root after regenerating oracle/; it moves each location which no longer names an
internal_error with that message to the nearest one in the same web file which does,
and lists any it cannot place. InternalErrorLocationTests checks the result.
"""
import glob
import re
import sys

LINE = re.compile(r'^\s*#line (\d+) "([^"]+)"')
CALL = re.compile(r'\binternal_error\s*\(')
LITERAL = re.compile(r'^\s*"((?:[^"\\]|\\.)*)"\s*\)')
LOCATED = re.compile(
    r'((?:InternalErrorException\.Raise(?:<[^>()]+>)?|Errors\.InternalError)\(\s*'
    r'("(?:[^"\\]|\\.)*"|\w+),\s*")([^"]+)(",\s*)(\d+)(\))')

# (web file, line) -> messages there (None where computed)
sites = {}
for path in sorted(glob.glob("oracle/inform7/*.c")):
    lines = open(path, encoding="utf-8", errors="replace").read().split("\n")
    web, n = None, 0
    for i, raw in enumerate(lines):
        m = LINE.match(raw)
        if m:
            n, web = int(m.group(1)), m.group(2)
            continue
        if web is not None:
            for c in CALL.finditer(raw):
                rest = raw[c.end():]
                if rest.strip() == "" and i + 1 < len(lines):
                    rest = lines[i + 1]
                lit = LITERAL.match(rest)
                sites.setdefault((web, n), set()).add(lit.group(1) if lit else None)
            n += 1
if not sites:
    sys.exit("no internal_error calls found: run from the repository root")


def fits(web, n, message):
    found = sites.get((web, n))
    return found is not None and (not message.startswith('"') or message[1:-1] in found or None in found)


moved, unplaced = 0, []
for path in sorted(glob.glob("src/**/*.cs", recursive=True)):
    if "/obj/" in path.replace("\\", "/") or "/bin/" in path.replace("\\", "/"):
        continue
    text = open(path, encoding="utf-8", newline="").read()

    def relocate(m):
        global moved
        message, web, n = m.group(2), m.group(3), int(m.group(5))
        if fits(web, n, message):
            return m.group(0)
        near = sorted((abs(k - n), k) for (w, k) in sites if w == web and fits(w, k, message))
        if not near:
            line = text.count("\n", 0, m.start()) + 1
            unplaced.append(f"{path}:{line}: {message} at {web}, {n}")
            return m.group(0)
        moved += 1
        return m.group(1) + web + m.group(4) + str(near[0][1]) + m.group(6)

    updated = LOCATED.sub(relocate, text)
    if updated != text:
        open(path, "w", encoding="utf-8", newline="").write(updated)

print(f"moved {moved} location(s)")
for u in unplaced:
    print("cannot place:", u)
