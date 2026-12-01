#!/usr/bin/env bash
#
# Build the reference toolchain from the upstream snapshot alone: no inweb,
# no intest, no network.
#
# Usage: upstream/build.sh [output-dir]      (default: upstream/build)
#
# Produces:
#   <output-dir>/bin/{inform7,inter,inbuild,inblorb,inform6}
#   <output-dir>/Internal/   resources with generated files installed and kits built
#
# Compiler flags follow the upstream makefiles for the linux platform.
# Currently Linux only (including WSL).

set -euo pipefail

HERE=$(cd "$(dirname "$0")" && pwd)
OUT=$(mkdir -p "${1:-$HERE/build}" && cd "${1:-$HERE/build}" && pwd)
SRC="$HERE/src"

if [ -z "${CC:-}" ]; then
  if command -v clang >/dev/null; then CC=clang; else CC=cc; fi
fi
CCOPTS="-D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX ${CFLAGS:-}"
MANYWARNINGS="-Wall -Wextra -Wno-unknown-warning-option -Wno-declaration-after-statement \
  -Wno-deprecated-non-prototype -Wno-unused-but-set-variable -Wno-unused-parameter"
FEWERWARNINGS="-Wno-constant-conversion -Wno-dangling-else -Wno-format -Wno-implicit-int -Wno-pointer-sign"
LIBS="-lm -pthread ${LDFLAGS:-}"

mkdir -p "$OUT/bin" "$OUT/obj/inform6" "$OUT/log"

build_tool() {
  local tool=$1
  # shellcheck disable=SC2086
  $CC -std=c11 -c $MANYWARNINGS $CCOPTS -g -o "$OUT/obj/$tool.o" "$SRC/$tool/$tool.c" \
    > "$OUT/log/$tool.log" 2>&1
  # shellcheck disable=SC2086
  $CC $CCOPTS -o "$OUT/bin/$tool" "$OUT/obj/$tool.o" $LIBS >> "$OUT/log/$tool.log" 2>&1
}

build_inform6() {
  local f
  for f in "$SRC/inform6"/*.c; do
    # shellcheck disable=SC2086
    $CC -std=c99 -c $FEWERWARNINGS $CCOPTS -g -DLINUX -o "$OUT/obj/inform6/$(basename "${f%.c}").o" "$f"
  done > "$OUT/log/inform6.log" 2>&1
  # shellcheck disable=SC2086
  $CC $CCOPTS -o "$OUT/bin/inform6" "$OUT/obj/inform6"/*.o $LIBS >> "$OUT/log/inform6.log" 2>&1
}

echo "compiling with $CC (logs in $OUT/log)"
pids=()
for tool in inform7 inter inbuild inblorb; do
  build_tool "$tool" & pids+=($!)
done
build_inform6 & pids+=($!)
failed=0
for pid in "${pids[@]}"; do wait "$pid" || failed=1; done
if [ $failed -ne 0 ]; then
  echo "compilation failed; see $OUT/log" >&2
  exit 1
fi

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

echo "built: $(ls "$OUT/bin" | tr '\n' ' ')"
