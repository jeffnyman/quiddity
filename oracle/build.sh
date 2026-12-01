#!/usr/bin/env bash
#
# Build the toolchain from the modular C with CMake, then stage it.
#
# Usage: oracle/build.sh [output-dir]      (default: oracle/build)
#
# Produces the same layout as upstream/build.sh:
#   <output-dir>/bin/{inform7,inter,inbuild,inblorb,inform6}
#   <output-dir>/Internal/   resources with generated files installed and kits built
#
# Requires CMake 3.20 or later and clang (or another C compiler via CC).
# Uses Ninja when available. Currently Linux only (including WSL).

set -euo pipefail

HERE=$(cd "$(dirname "$0")" && pwd)
OUT=$(mkdir -p "${1:-$HERE/build}" && cd "${1:-$HERE/build}" && pwd)

if [ -z "${CC:-}" ] && command -v clang >/dev/null; then export CC=clang; fi
GENERATOR=()
if command -v ninja >/dev/null; then GENERATOR=(-G Ninja); fi

mkdir -p "$OUT/log" "$OUT/bin"
echo "configuring and compiling (logs in $OUT/log)"
cmake -S "$HERE" -B "$OUT/cmake" "${GENERATOR[@]}" -DCMAKE_BUILD_TYPE= > "$OUT/log/cmake.log" 2>&1 \
  || { echo "cmake configure failed; see $OUT/log/cmake.log" >&2; exit 1; }
cmake --build "$OUT/cmake" -j "$(nproc)" > "$OUT/log/compile.log" 2>&1 \
  || { echo "compilation failed; see $OUT/log/compile.log" >&2; exit 1; }

for tool in inform7 inter inbuild inblorb inform6; do
  cp "$OUT/cmake/$tool" "$OUT/bin/$tool"
done

bash "$HERE/../upstream/stage.sh" "$OUT"
