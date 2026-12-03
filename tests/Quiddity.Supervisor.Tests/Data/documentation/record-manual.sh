#!/bin/bash
# Records the expected output of the opt-in manual test: the reference build's inbuild
# compiling Inform's own documentation set (resources/Documentation), as upstream's
# makefile does. Usage, on Linux:  bash record-manual.sh PATH/TO/inform
set -u
INFORM="$(cd "$1" && pwd)"
HERE="$(cd "$(dirname "$0")" && pwd)"
SHIM=$(mktemp -d)/sortdir.so
clang -shared -fPIC -O1 -o "$SHIM" "$HERE/sortdir.c" -ldl
O=$(mktemp -d)
cd "$INFORM"
LD_PRELOAD="$SHIM" inbuild/Tangled/inbuild -document-set resources/Documentation -document-to "$O" > "$HERE/expected/manual.txt" 2>&1
echo "exit $?" >> "$HERE/expected/manual.txt"
(cd "$O" && find . -type f | LC_ALL=C sort | while IFS= read -r f; do
  printf '%s  %s\n' "$(sha256sum < "$f" | cut -d' ' -f1)" "${f#./}"; done) > "$HERE/expected/manual.sha256"
rm -rf "$O"
