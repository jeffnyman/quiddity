#!/bin/bash
# Records what the reference interpreters print when they play the stories of the
# compiler's test corpus, as upstream's Main.delia recipe plays them (section 7e): each
# case of inform7/Tests/Test Basic and Test Cases whose For: is Glulx (the default) or
# Z-Machine, not C, is made into a story file by the reference inform6 (-E2SDwG for Glulx,
# -E2SDwv8 for the Z-machine), then played by glulxe, linked with cheapglk (-u -q), or by
# dumb-frotz (-w 1000), unless the case gives its own IntOptions:, with this script on
# standard input, chosen as intest's extract: chooses it:
#   the case's own CASE--S.txt, if there is one; or else
#   inform7/Internal/Delia/GT.sol (test me / quit / y) or ZT.sol (test me), if the source
#     has a "Test me with" sentence; or else
#   GQ.sol (quit / y) or ZQ.sol (quit).
#
#   tools/ephemeris/capture-play.sh <reference-inform> <auto-dir> <out-dir> <fixtime.so>
#
# <reference-inform> is the reference build's inform repository, with the interpreters
# built (make -f inform6/inform6.mk interpreters). <auto-dir> is the auto/ directory that
# tools/compiler/capture.sh writes: auto/G/<set>/CASE.inf for the 32-bit compiles and
# auto/Z/<set>-fmt/CASE.inf for the Z-machine ones. <fixtime.so> fixes C's time() at
# 2025-01-01 00:00:00 UTC (tools/inform6/fixtime.c), for inform6 and the interpreter both.
# Writes <out-dir>/<set>/CASE.txt: "--- vm G" or "--- vm Z", "--- script NAME", the
# transcript (standard output and error), then a newline and "--- exit N".
set -euo pipefail
R=$(cd "$1" && pwd); AUTO=$(cd "$2" && pwd); mkdir -p "$3"; OUT=$(cd "$3" && pwd); FIXTIME=$4
export R AUTO OUT FIXTIME

play_one() {
  local DIR=$1 CASE=$2 F="$R/inform7/Tests/$1/$2.txt" set=cases FOR VM A I6OPT EXT INT INTOPT IO SCRIPT SN W
  [ "$DIR" = "Test Basic" ] && set=basic
  FOR=$(awk '/^$/{exit} /^For:/{sub(/^For: */,""); print}' "$F")
  case "$FOR" in
    Z-Machine) VM=Z; A=$AUTO/Z/$set-fmt/$CASE.inf; I6OPT=-E2SDwv8; EXT=z8
      INT=$R/inform6/Tests/Assistants/dumb-frotz/dumb-frotz; INTOPT="-w 1000";;
    C) return 0;;
    *) VM=G; A=$AUTO/G/$set/$CASE.inf; I6OPT=-E2SDwG; EXT=ulx
      INT=$R/inform6/Tests/Assistants/dumb-glulx/glulxe/glulxe; INTOPT="-u -q";;
  esac
  [ -f "$A" ] || return 0
  IO=$(awk '/^$/{exit} /^IntOptions:/{sub(/^IntOptions: */,""); print}' "$F")
  [ -n "$IO" ] && INTOPT=${IO//\$PATH/$R/inform7/Tests/$DIR}
  if [ -f "$R/inform7/Tests/$DIR/$CASE--S.txt" ]; then SCRIPT="$R/inform7/Tests/$DIR/$CASE--S.txt"; SN="$CASE--S.txt"
  elif awk 'body{print;next} /^$/{body=1}' "$F" | grep -q 'Test me with "'; then SN=${VM}T.sol; SCRIPT=$R/inform7/Internal/Delia/$SN
  else SN=${VM}Q.sol; SCRIPT=$R/inform7/Internal/Delia/$SN; fi
  W=/tmp/qplay/$CASE; rm -rf "$W"; mkdir -p "$W"
  cp "$A" "$W/auto.inf"; cp "$SCRIPT" "$W/script.txt"
  (cd "$W" && TZ=UTC LD_PRELOAD=$FIXTIME "$R/inform6/Tangled/inform6" $I6OPT auto.inf "output.$EXT" > i6.txt 2>&1) || true
  mkdir -p "$OUT/$set"
  if [ ! -f "$W/output.$EXT" ]; then
    { echo "--- vm $VM"; echo "--- no story file"; cat "$W/i6.txt"; } > "$OUT/$set/$CASE.txt"
  else
    (cd "$W" && export TZ=UTC LD_PRELOAD=$FIXTIME && eval "timeout 120 $INT $INTOPT output.$EXT" < script.txt > a.txt 2>&1; echo $? > x.txt) || true
    { echo "--- vm $VM"; echo "--- script $SN"; cat "$W/a.txt"; echo; echo "--- exit $(cat "$W/x.txt")"; } > "$OUT/$set/$CASE.txt"
  fi
  rm -rf "$W"
}
export -f play_one

rm -rf "$OUT/basic" "$OUT/cases"
for dir in "Test Basic" "Test Cases"; do
  ls "$R/inform7/Tests/$dir" | grep '\.txt$' | grep -v -- '--[A-Z]\.txt$' | sed 's/\.txt$//' |
    xargs -P "${JOBS:-4}" -I{} bash -c 'play_one "$1" "$2"' _ "$dir" {}
done
