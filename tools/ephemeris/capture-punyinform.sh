#!/bin/bash
# Records what the reference build's Inform 6 and the dumb-frotz interpreter upstream's tests
# use make of PunyInform's own tests, which Ephemeris plays in
# tests/Quiddity.Compiler.Tests/PunyInformCases.cs. Each test in
# tests/Quiddity.Compiler.Tests/Data/punyinform/tests, NAME.inf with its commands NAME.cmd
# (from PunyInform's tests at release v6_9), is compiled for Version 3 and for Version 5, as
# PunyInform's runtests.rb compiles it, with the library from the same release, kept in
# Data/punyinform/lib so that a new release brought into upstream/inform6-libraries does not
# change these stories:
#
#   cd tests && inform6 +include_path=../lib -vV NAME.inf story.zV
#
# and the story played with dumb-frotz -w 1000 story.zV < NAME.cmd. The commands begin with
# "transcript", which writes the game's transcript to story.scr. C's time() is fixed at
# 2025-01-01 00:00:00 UTC (tools/inform6/fixtime.c) for both. Writes
# Data/punyinform/recorded/NAME.zV.txt:
#
#   --- inform6
#   what Inform 6 printed
#   --- exit N
#   --- story sha256 HASH
#   --- play
#   what dumb-frotz printed to standard output and error
#   --- exit N
#   --- transcript
#   story.scr, if there is one
#
#   tools/ephemeris/capture-punyinform.sh <reference-inform> <fixtime.so>
set -euo pipefail
R=$(cd "$1" && pwd); FIXTIME=$2
ROOT=$(cd "$(dirname "$0")/../.." && pwd)
D=$ROOT/tests/Quiddity.Compiler.Tests/Data/punyinform
I6=$R/inform6/Tangled/inform6
DF=$R/inform6/Tests/Assistants/dumb-frotz/dumb-frotz
W=$(mktemp -d); trap 'rm -rf "$W"' EXIT
mkdir -p "$D/recorded"
for inf in "$D"/tests/*.inf; do
  name=$(basename "$inf" .inf)
  for v in 3 5; do
    rm -rf "$W/lib" "$W/tests"; mkdir -p "$W/lib" "$W/tests"
    cp "$D"/lib/*.h "$W/lib/"
    cp "$inf" "$D/tests/$name.cmd" "$W/tests/"
    out=$D/recorded/$name.z$v.txt
    {
      echo "--- inform6"
      set +e
      (cd "$W/tests" && TZ=UTC LD_PRELOAD=$FIXTIME "$I6" +include_path=../lib -v$v "$name.inf" "story.z$v" 2>&1)
      echo "--- exit $?"
      set -e
      if [ -f "$W/tests/story.z$v" ]; then
        echo "--- story sha256 $(sha256sum "$W/tests/story.z$v" | cut -d' ' -f1)"
        echo "--- play"
        set +e
        (cd "$W/tests" && TZ=UTC LD_PRELOAD=$FIXTIME timeout 60 "$DF" -w 1000 "story.z$v" < "$name.cmd" 2>&1)
        x=$?
        set -e
        printf '\n--- exit %d\n' "$x"
        echo "--- transcript"
        [ -f "$W/tests/story.scr" ] && cat "$W/tests/story.scr"
      else
        echo "--- story sha256 none"
      fi
    } > "$out"
  done
done
