#!/usr/bin/env bash
#
# Stage a built toolchain: install the run-time resources and build the kits.
#
# Usage: upstream/stage.sh <output-dir>
#
# Expects <output-dir>/bin/{inform7,inter,inbuild,inblorb,inform6}, built either
# from the snapshot (upstream/build.sh) or from the modular C (oracle/build.sh).
# Produces <output-dir>/Internal/ with the generated files installed and the
# kits compiled, and <output-dir>/bin/Pipelines/.

set -euo pipefail

if [ $# -ne 1 ]; then
  echo "usage: $0 <output-dir>" >&2
  exit 2
fi

HERE=$(cd "$(dirname "$0")" && pwd)
OUT=$(cd "$1" && pwd)
SRC="$HERE/src"
mkdir -p "$OUT/log"

for tool in inform7 inter inbuild inblorb inform6; do
  [ -x "$OUT/bin/$tool" ] || { echo "missing $OUT/bin/$tool" >&2; exit 1; }
done

# Resources, with the generated files installed where upstream's makefile puts them.
rm -rf "$OUT/Internal"
cp -R "$HERE/Internal" "$OUT/Internal"
EXT="$OUT/Internal/Extensions/Graham Nelson"
cp "$SRC/inform7/Syntax.preform" "$EXT/English Language.i7xd/Materials/Languages/English/Syntax.preform"
cp "$SRC/inform7/inform7_clib.c" "$SRC/inform7/inform7_clib.h" "$OUT/Internal/Miscellany/"

# inter looks for its pipelines in Pipelines/ beside its own executable.
rm -rf "$OUT/bin/Pipelines"
cp -R "$SRC/inter/Pipelines" "$OUT/bin/Pipelines"

# Kits: compiled from their Inform 6 sources into Inter by inbuild, which runs
# inter. inbuild does not pass -internal to inter, and inter then looks for
# resources at the relative path inform7/Internal, so the kit build runs from a
# directory where that path resolves to our Internal. The compiled kits also
# record the paths of their source files, so those paths are given in the same
# relative form upstream's makefile uses; absolute paths would make the kits
# differ from the reference.
echo "building kits"
KITROOT="$OUT/kitroot"
rm -rf "$KITROOT"
mkdir -p "$KITROOT/inform7"
ln -s "$OUT/Internal" "$KITROOT/inform7/Internal"
: > "$OUT/log/kits.log"
for ext in "Standard Rules" "Basic Inform" "English Language"; do
  (cd "$KITROOT" && "$OUT/bin/inbuild" -tools "$OUT/bin" -internal inform7/Internal \
    -build -contents-of "inform7/Internal/Extensions/Graham Nelson/$ext.i7xd/Materials/Inter") \
    >> "$OUT/log/kits.log" 2>&1 \
    || { echo "kit build failed for $ext; see $OUT/log/kits.log" >&2; exit 1; }
done
# inbuild exits 0 even when a kit fails, so check the products directly:
# 24 kit files (Architecture16Kit and Architecture32Kit build for their own
# architecture only, in normal and debugging forms; the other five kits build
# both architectures in both forms).
KITS=$(find "$OUT/Internal" -name '*.interb' | wc -l)
if [ "$KITS" -ne 24 ] || grep -q 'fatal error\|Build failed' "$OUT/log/kits.log"; then
  echo "kit build failed ($KITS of 24 kit files built); see $OUT/log/kits.log" >&2
  exit 1
fi

echo "staged: $(ls "$OUT/bin" | tr '\n' ' ')"
