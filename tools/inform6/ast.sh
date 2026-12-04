#!/bin/bash
# Dumps the declarations of Inform 6's C source (upstream/src/inform6) as
# clang JSON ASTs, one per file, keeping only nodes from Inform's own files,
# and the active macros of header.h. Run in Linux with clang and python3:
#   tools/inform6/ast.sh <output-dir>
set -euo pipefail
HERE=$(cd "$(dirname "$0")" && pwd)
SRC="$HERE/../../upstream/src/inform6"
OUT=$1
mkdir -p "$OUT"
FLAGS="-std=c99 -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX -DLINUX -Wno-everything"
for f in "$SRC"/*.c; do
  b=$(basename "$f" .c)
  # shellcheck disable=SC2086
  clang $FLAGS -fsyntax-only -Xclang -ast-dump=json "$f" > "$OUT/full.json"
  python3 - "$OUT/full.json" "$OUT/$b.json" <<'PY'
import json, sys
d = json.load(open(sys.argv[1]))
# clang omits a location's file when it is the same as that of the location
# printed before it, so files are tracked through every location in order.
cur = [None]
def see(loc):
    """Updates the current file from one location; returns its file."""
    if not isinstance(loc, dict):
        return None
    if 'spellingLoc' in loc or 'expansionLoc' in loc:
        see(loc.get('spellingLoc'))
        return see(loc.get('expansionLoc'))
    if 'file' in loc:
        cur[0] = loc['file']
    return cur[0] if loc else None
def walk(n):
    f = see(n.get('loc'))
    r = n.get('range', {})
    see(r.get('begin')); see(r.get('end'))
    for c in n.get('inner', []):
        walk(c)
    return f
keep = []
for n in d.get('inner', []):
    f = walk(n)
    if f and '/inform6/' in f:
        n['_file'] = f.split('/')[-1]
        keep.append(n)
json.dump(keep, open(sys.argv[2], 'w'))
PY
done
rm "$OUT/full.json"
# shellcheck disable=SC2086
clang $FLAGS -dM -E "$SRC/inform.c" > "$OUT/macros.txt"
