#!/bin/bash
# Records what the reference build makes of each case of the whole chain, from
# source text to Blorb: upstream's inbuild run as
#   inbuild -internal inform7/Internal <options> -build -project chain/<case>/Story.inform
# from a root directory laid out as the reference build is (so that paths reaching
# the generated code are relative, as in the tests), where it finds inform7, inter,
# inform6 and inblorb as <root>/<tool>/Tangled/<tool>, with the clock fixed at
# 2025-01-01 00:00:00 UTC by fixtime.so and every tool's standard output
# line-buffered, so that the transcript is in the order a terminal shows.
# inform7 and inter are the reference's own; inform6 and inblorb are the wrappers
# beside this script, which reproduce the ways Quiddity deliberately differs there
# (see each wrapper, and CHANGES-FROM-UPSTREAM.md). The Inform 6 command printed
# in the transcript is corrected to match, as inform6-wrapper.sh describes.
#   capture-chain.sh <cases-dir> <out-dir> <reference-inform> <fixtime.so>
# Each case is a directory holding story.ni and options (one option per line).
# Writes <out-dir>/<case>.txt: the transcript (standard output and error), then
# "--- exit N", then "--- files" and, for each file of the project and its
# materials folder except the index and the debugging log, its path and SHA-256
# hash. In the transcript and in every file but a story file, Blorb or picture,
# the reference's directory and the root directory are replaced by "<root>"
# before hashing.
set -euo pipefail
HERE=$(cd "$(dirname "$0")" && pwd)
CASES=$1; OUTDIR=$2; R=$(cd "$3" && pwd); FIXTIME=$4
export REFERENCE=$R
mkdir -p "$OUTDIR"
OUTDIR=$(cd "$OUTDIR" && pwd)
ROOT=$(mktemp -d)
ln -s "$R/inform7" "$ROOT/inform7"
ln -s "$R/inter" "$ROOT/inter"
mkdir -p "$ROOT/inbuild" "$ROOT/inform6/Tangled" "$ROOT/inblorb/Tangled"
# A copy, not a link, so that inbuild finds the other tools from here
cp -r "$R/inbuild/Tangled" "$ROOT/inbuild/Tangled"
cp "$HERE/inform6-wrapper.sh" "$ROOT/inform6/Tangled/inform6"
cp "$HERE/inblorb-wrapper.sh" "$ROOT/inblorb/Tangled/inblorb"
chmod +x "$ROOT/inform6/Tangled/inform6" "$ROOT/inblorb/Tangled/inblorb"
for dir in "$CASES"/*/; do
  name=$(basename "$dir")
  W=$ROOT/chain/$name
  mkdir -p "$W/Story.inform/Source"
  cp "$dir/story.ni" "$W/Story.inform/Source/story.ni"
  echo "D3A3A3B6-1C51-4E2A-9F0E-6A4C5B7D8E9F" > "$W/Story.inform/uuid.txt"
  mapfile -t opts < <(grep -v '^$' "$dir/options" || true)
  code=0
  (cd "$ROOT" && TZ=UTC LD_PRELOAD=$FIXTIME stdbuf -oL "$ROOT/inbuild/Tangled/inbuild" \
      -internal inform7/Internal "${opts[@]}" -build -project "chain/$name/Story.inform" \
      > "$ROOT/console.txt" 2>&1) || code=$?
  {
    sed -e "s|$ROOT|<root>|g" -e "s|$R|<root>|g" \
        -e "s|^\('<root>/inform6/Tangled/inform6' -[A-Za-z0-9~]*w\)z\([0-9]\) |\1v\2 |" \
        -e "s|^\(Build failed at ''<root>/inform6/Tangled/inform6' -[A-Za-z0-9~]*w\)z\([0-9]\) |\1v\2 |" \
        "$ROOT/console.txt"
    echo "--- exit $code"
    echo "--- files"
    (cd "$W" && find Story.inform Story.materials -type f 2>/dev/null \
        | grep -v -e '^Story.inform/Index/' -e '^Story.inform/Build/Debug log.txt$' | LC_ALL=C sort) |
    while IFS= read -r file; do
      case "$file" in
        *.ulx|*.z5|*.z8|*.gblorb|*.zblorb|*.jpg|*.png) hash=$(sha256sum < "$W/$file") ;;
        *) hash=$(sed -e "s|$ROOT|<root>|g" -e "s|$R|<root>|g" "$W/$file" | sha256sum) ;;
      esac
      printf '%s\t%s\n' "$file" "${hash%% *}"
    done
  } > "$OUTDIR/$name.txt"
done
rm -rf "$ROOT"
