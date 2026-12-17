#!/bin/bash
# Records the experiments that pin down how upstream's Z-machine test interpreter,
# dumb-frotz, writes its output, which Ephemeris's terminal (ZMachine/Terminal) reproduces:
# see docs/ephemeris/terminal-output.md. Each experiment in
# tests/Quiddity.Ephemeris.Tests/Data/terminal is NAME.inf, an Inform 6 program without the
# library, and NAME.in, the standard input it is played with. For each line "NAME [options]"
# of manifest.txt there, this compiles NAME.inf to NAME.z8 with the reference inform6 (-v8),
# or to NAME.z3 (-v3) when NAME begins "v3_", plays it with dumb-frotz -w 1000 [options] <
# NAME.in, and writes standard output and error, then "--- exit N", to NAME.out. C's time() is fixed at 2025-01-01 00:00:00 UTC, as for the
# corpus recordings.
#
#   tools/ephemeris/capture-terminal.sh <reference-inform> <fixtime.so>
#
# header_patched is not remade: its story is header.z8 with header fields patched in (see
# manifest.txt), so it is kept as recorded.
set -euo pipefail
R=$(cd "$1" && pwd); FIXTIME=$2
D=$(cd "$(dirname "$0")/../../tests/Quiddity.Ephemeris.Tests/Data/terminal" && pwd)
I6=$R/inform6/Tangled/inform6
DF=$R/inform6/Tests/Assistants/dumb-frotz/dumb-frotz
W=$(mktemp -d); trap 'rm -rf "$W"' EXIT
grep -v '^#' "$D/manifest.txt" | while read -r name opts; do
  [ "$name" = header_patched ] && continue
  v=8; case "$name" in v3_*) v=3;; esac
  (cd "$W" && TZ=UTC LD_PRELOAD=$FIXTIME "$I6" -v$v "$D/$name.inf" "$D/$name.z$v" > i6.txt 2>&1) \
    || { echo "compile failed: $name" >&2; cat "$W/i6.txt" >&2; exit 1; }
  [ -f "$D/$name.in" ] || : > "$D/$name.in"
  # The save and streams experiments type these file names
  rm -f /tmp/dspec_save1.sav /tmp/dspec_missing.sav /tmp/dspec_tr.txt /tmp/v3a.sav /tmp/missing.sav
  set +e
  (cd "$W" && TZ=UTC LD_PRELOAD=$FIXTIME timeout 20 "$DF" -w 1000 $opts "$D/$name.z$v" < "$D/$name.in" > "$D/$name.out" 2>&1)
  x=$?
  set -e
  echo "--- exit $x" >> "$D/$name.out"
done
