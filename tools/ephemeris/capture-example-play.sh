#!/bin/bash
# Records what the reference interpreters print when they play the examples of Inform's
# documentation, as upstream's Main.delia recipe plays them (section 7e) when intest runs
# them with -examples. Each example of resources/Documentation/Examples is extracted by
# intest (inform7 -source), compiled by the reference inform7 as tools/compiler/capture.sh
# compiles it for Data/examples (in the format its first For: asks for, Glulx by default),
# made into a story file by the reference inform6 (-E2SDwG for Glulx, -E2SDwv8 for the
# Z-machine), then played by glulxe, linked with cheapglk (-u -q), or by dumb-frotz
# (-w 1000), with this script on standard input, chosen as intest's extract: chooses it:
#   the example's own CASE--S.txt, if there is one; or else
#   inform7/Internal/Delia/GT.sol (test me / quit / y) or ZT.sol (test me), if the
#     extracted source has a "Test me with" sentence; or else
#   GQ.sol (quit / y) or ZQ.sol (quit).
# Examples which are not test cases, are Untestable, or are for C are not played.
#
#   tools/ephemeris/capture-example-play.sh <reference-inform> <out-dir> <fixtime.so>
#
# <reference-inform> is the reference build's inform repository, with the interpreters
# built (make -f inform6/inform6.mk interpreters), and intest beside it as ../intest (or
# as $INTEST). <fixtime.so> fixes C's time() at 2025-01-01 00:00:00 UTC
# (tools/inform6/fixtime.c), for inform6 and the interpreter both. Writes
# <out-dir>/examples/CASE.txt: "--- vm G" or "--- vm Z", "--- script NAME", the transcript
# (standard output and error), then a newline and "--- exit N"; or "--- vm V" and
# "--- no story file" with what failed. Run in Linux; $JOBS examples run at once (4 by
# default).
set -euo pipefail
R=$(cd "$1" && pwd)
mkdir -p "$2"; OUT=$(cd "$2" && pwd)
FIXTIME=$3
INTEST=${INTEST:-$R/../intest/Tangled/intest}
UUID=D3A3A3B6-1C51-4E2A-9F0E-6A4C5B7D8E9F
COMMON="-no-progress -no-resource-checking -fixtime -rng -sigils -internal inform7/Internal -external inform7/Tests"
export R OUT FIXTIME INTEST UUID COMMON
cd "$R"

play_one() {
  local CASE=$1 F="resources/Documentation/Examples/$1.txt" FOR FMT VM I6OPT EXT INT INTOPT SCRIPT SN W X
  FOR=$(awk '/^\t\{\*\}/{exit} /^For:/{sub(/^For: */,""); sub(/ *$/,""); print; exit}' "$F")
  [ -z "$FOR" ] && FOR=Glulx
  case "$FOR" in
    Z-Machine) VM=Z; FMT=Inform6/16/no-orig-source-directives; I6OPT=-E2SDwv8; EXT=z8
      INT=$R/inform6/Tests/Assistants/dumb-frotz/dumb-frotz; INTOPT="-w 1000";;
    Glulx) VM=G; FMT=Inform6/32/no-orig-source-directives; I6OPT=-E2SDwG; EXT=ulx
      INT=$R/inform6/Tests/Assistants/dumb-glulx/glulxe/glulxe; INTOPT="-u -q";;
    *) return 0;;
  esac
  W=/tmp/qexplay/$CASE; rm -rf "$W"; mkdir -p "$W/Example.inform/Source" "$W/Example.inform/Build"
  echo "$UUID" > "$W/Example.inform/uuid.txt"
  "$INTEST" inform7 -source "$CASE" > "$W/Example.inform/Source/story.ni" 2> /dev/null || true
  if [ ! -s "$W/Example.inform/Source/story.ni" ]; then rm -rf "$W"; return 0; fi
  if [ -f "resources/Documentation/Examples/$CASE--S.txt" ]; then
    SCRIPT="$R/resources/Documentation/Examples/$CASE--S.txt"; SN="$CASE--S.txt"
  elif grep -q 'Test me with "' "$W/Example.inform/Source/story.ni"; then SN=${VM}T.sol; SCRIPT=$R/inform7/Internal/Delia/$SN
  else SN=${VM}Q.sol; SCRIPT=$R/inform7/Internal/Delia/$SN; fi
  mkdir -p "$OUT/examples"
  set +e
  timeout 300 inform7/Tangled/inform7 -format=$FMT $COMMON -no-index -project "$W/Example.inform" > "$W/i7.txt" 2>&1
  X=$?; set -e
  if [ "$X" != 0 ] || [ ! -f "$W/Example.inform/Build/auto.inf" ]; then
    { echo "--- vm $VM"; echo "--- no story file"; echo "--- inform7 exit $X"; } > "$OUT/examples/$CASE.txt"
    rm -rf "$W"; return 0
  fi
  cp "$W/Example.inform/Build/auto.inf" "$W/auto.inf"; cp "$SCRIPT" "$W/script.txt"
  (cd "$W" && TZ=UTC LD_PRELOAD=$FIXTIME "$R/inform6/Tangled/inform6" $I6OPT auto.inf "output.$EXT" > i6.txt 2>&1) || true
  if [ ! -f "$W/output.$EXT" ]; then
    { echo "--- vm $VM"; echo "--- no story file"; cat "$W/i6.txt"; } > "$OUT/examples/$CASE.txt"
  else
    (cd "$W" && export TZ=UTC LD_PRELOAD=$FIXTIME && eval "timeout 120 $INT $INTOPT output.$EXT" < script.txt > a.txt 2>&1; echo $? > x.txt) || true
    { echo "--- vm $VM"; echo "--- script $SN"; cat "$W/a.txt"; echo; echo "--- exit $(cat "$W/x.txt")"; } > "$OUT/examples/$CASE.txt"
  fi
  rm -rf "$W"
}
export -f play_one

rm -rf "$OUT/examples"
ls resources/Documentation/Examples | grep '\.txt$' | grep -v -- '--' | sed 's/\.txt$//' |
  xargs -P "${JOBS:-4}" -I{} bash -c 'play_one "$1"' _ {}
