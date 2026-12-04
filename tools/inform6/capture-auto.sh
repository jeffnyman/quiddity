#!/bin/bash
# Records what the reference Inform 6 makes of each auto.inf that the reference
# inform7 generated for the Inform 7 test corpus, run as upstream's Main.delia
# recipe runs it (-E2SDwG for Glulx, -E2SDwv8 for the Z-machine), from a
# directory holding the file as auto.inf and writing output.ulx or output.z8.
#   capture-auto.sh <auto-dir> <vm: G|Z> <out-dir> <inform6> <fixtime.so>
# where <auto-dir> holds "<SET>/<CASE>.inf"; writes "<out-dir>/<SET>/<CASE>.txt".
set -euo pipefail
AUTO=$1; VM=$2; OUTDIR=$3; I6=$4; FIXTIME=$5
export VM OUTDIR I6 FIXTIME
one() {
  local f=$1 set case work ext opts code
  set=$(basename "$(dirname "$f")"); case=$(basename "$f" .inf)
  if [ "$VM" = G ]; then ext=ulx; opts=-E2SDwG; else ext=z8; opts=-E2SDwv8; fi
  work=$(mktemp -d); cp "$f" "$work/auto.inf"
  mkdir -p "$OUTDIR/$set"
  ( cd "$work" && TZ=UTC LD_PRELOAD=$FIXTIME "$I6" $opts auto.inf "output.$ext" > console.txt 2>&1; echo $? > code.txt ) || true
  code=$(cat "$work/code.txt")
  {
    cat "$work/console.txt"
    echo "--- exit $code"
    if [ -e "$work/output.$ext" ]; then echo "--- story sha256 $(sha256sum "$work/output.$ext" | cut -d' ' -f1)"; else echo "--- story sha256 none"; fi
  } > "$OUTDIR/$set/$case.txt"
  rm -rf "$work"
}
export -f one
find "$AUTO" -name '*.inf' -print0 | xargs -0 -P 4 -I{} bash -c 'one "$1"' _ {}
