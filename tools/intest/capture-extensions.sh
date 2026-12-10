#!/bin/bash
# Records what the reference intest does when the Inform apps ask it to test an
# extension in directory format, as the Windows app's "test", "bless", "rebless" and
# "curse" links do (ProjectFrame.cpp, OnTestExtension): intest in extension mode, with
# its recipes from inform7/Internal/Delia, a results page, the reference tools set as
# I7COMPILER, I6COMPILER, GINTERPRETER and ZINTERPRETER, and a workspace of its own.
#
#   tools/intest/capture-extensions.sh <reference-inform> <fixtime.so>
#
# <reference-inform> is the reference build's inform repository, with the interpreters
# built (make -f inform6/inform6.mk interpreters), and intest beside it as ../intest (or
# as $INTEST). <fixtime.so> fixes C's time() at 2025-01-01 00:00:00 UTC
# (tools/inform6/fixtime.c). Each scenario of tests/Quiddity.Compiler.Tests/Data/
# extension-tests/scenarios.txt (a name, then intest's action and case) runs on a fresh
# copy of the corpus, Sample.materials, made in /dev/shm with each directory's entries
# created in reverse alphabetical order: tmpfs lists a directory newest first, so intest
# meets the cases in alphabetical order, as Quiddity does on every platform. Writes
# Data/extension-tests/references/NAME/ with console.txt (standard output and error),
# exit.txt, results.html (if one was written) and ideals.txt (every --I.txt file left in
# the extension afterwards, each after a "--- PATH" line). The copy's location is written
# as @ROOT, and the reference's Internal directory as @INTERNAL. Run in Linux.
set -euo pipefail
R=$(cd "$1" && pwd)
FIXTIME=$2
INTEST=${INTEST:-$R/../intest/Tangled/intest}
HERE=$(cd "$(dirname "$0")/../.." && pwd)
DATA=$HERE/tests/Quiddity.Compiler.Tests/Data/extension-tests
OUT=$DATA/references
EXTENSION="Extensions/Test Author/Widgets-v1.i7xd"

# Copies directory $1 to $2, creating the entries of each directory in reverse order.
copy_reversed() {
  mkdir -p "$2"
  local entry
  ls -1 "$1" | LC_ALL=C sort -f -r | while IFS= read -r entry; do
    if [ -d "$1/$entry" ]; then copy_reversed "$1/$entry" "$2/$entry"
    else cp "$1/$entry" "$2/$entry"; fi
  done
}

rm -rf "$OUT"
mkdir -p "$OUT"
grep -v '^#' "$DATA/scenarios.txt" | grep -v '^ *$' | while read -r NAME ACTION CASE; do
  W=/dev/shm/quiddity-extcap/$NAME
  rm -rf "$W"; mkdir -p "$W/ws"
  copy_reversed "$DATA/Sample.materials" "$W/Sample.materials"
  set +e
  (cd "$R" && TZ=UTC LD_PRELOAD=$FIXTIME "$INTEST" "$W/Sample.materials/$EXTENSION" \
    -internal "$R/inform7/Internal" -results "$W/Test.html" \
    -set "I7COMPILER = $R/inform7/Tangled/inform7" \
    -set "I6COMPILER = $R/inform6/Tangled/inform6" \
    -set "GINTERPRETER = $R/inform6/Tests/Assistants/dumb-glulx/glulxe/glulxe" \
    -set "ZINTERPRETER = $R/inform6/Tests/Assistants/dumb-frotz/dumb-frotz" \
    -workspace "$W/ws" -threads=4 "$ACTION" "$CASE" > "$W/console.txt" 2>&1)
  X=$?
  set -e
  D=$OUT/$NAME
  mkdir -p "$D"
  normalise() { sed -e "s#$R/inform7/Internal#@INTERNAL#g" -e "s#$W#@ROOT#g"; }
  # The time a run takes varies, so it is recorded as 0:00.
  normalise < "$W/console.txt" | sed -E 's/\(time taken [0-9]+:[0-9]+/(time taken 0:00/' > "$D/console.txt"
  echo "$X" > "$D/exit.txt"
  if [ -f "$W/Test.html" ]; then normalise < "$W/Test.html" > "$D/results.html"; fi
  (cd "$W/Sample.materials" && find . -name '*--I.txt' | LC_ALL=C sort | while IFS= read -r f; do
    echo "--- ${f#./}"; cat "$f"; echo; done) > "$D/ideals.txt"
  rm -rf "$W"
  echo "$NAME: exit $X"
done
