#!/bin/bash
# Runs one Inform 6 test case as upstream's inform6.intest recipe runs it,
# printing the console output, the exit code and the SHA-256 of the story file.
# Usage (from the root of the Inform repository, with FIXTIME set to the shim
# built from fixtime.c): run-reference-case.sh SETDIR CASE OUTFILE
SETDIR=$1; CASE=$2; OUT=$3
PATHD="inform6/Tests/$SETDIR"
VM=Z
case "$CASE" in *-G) VM=G;; esac
if [ $VM = G ]; then EXT=ulx; OPTS="-G"; else EXT=z8; OPTS=""; fi
SETTINGS="$PATHD/_Settings/$CASE.txt"
if [ -e "$SETTINGS" ]; then OPTS=$(cat "$SETTINGS"); fi
mkdir -p "$PATHD/_Story_File_Actual"
STORY="$PATHD/_Story_File_Actual/$CASE.$EXT"
rm -f "$STORY"
# shellcheck disable=SC2086
TZ=UTC LD_PRELOAD=$FIXTIME inform6/Tangled/inform6 $OPTS "$PATHD/$CASE.inf" "$STORY" > "$OUT.console" 2>&1
CODE=$?
{
  cat "$OUT.console"
  echo "--- exit $CODE"
  if [ -e "$STORY" ]; then echo "--- story sha256 $(sha256sum "$STORY" | cut -d' ' -f1)"; else echo "--- story sha256 none"; fi
} > "$OUT"
rm -f "$OUT.console"
