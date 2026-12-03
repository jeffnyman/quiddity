#!/bin/bash
# Compiles services-probe.c with clang against the oracle's inbuild split and records
# its transcript (services-probe.txt), running it in a fixture directory made as the
# genre tests make theirs (genres/record.sh): inform7/Internal, and fresh copies of
# genres/fixtures/projects and genres/fixtures/nest. Usage, on Linux:
#   bash services-probe.sh [DIRECTORY-OF-OBJECTS]
# where the directory holds clang-compiled objects of oracle/inbuild/*.c, with main.o's
# main renamed by objcopy (objcopy --redefine-sym main=inbuild_main main.o); if not
# given, they are compiled into a scratch folder.
set -eu
HERE="$(cd "$(dirname "$0")" && pwd)"
REPO="$(cd "$HERE/../../.." && pwd)"
WORK="$(mktemp -d)"
FLAGS="-std=c11 -g -D_POSIX_C_SOURCE=200112L -D_DEFAULT_SOURCE -DPLATFORM_LINUX -w"
if [ $# -ge 1 ]; then
  OBJ="$1"
else
  OBJ="$WORK/obj"; mkdir -p "$OBJ"
  for f in "$REPO"/oracle/inbuild/*.c; do
    clang $FLAGS -I "$REPO/oracle/inbuild" -c -o "$OBJ/$(basename "${f%.c}").o" "$f"
  done
  objcopy --redefine-sym main=inbuild_main "$OBJ/main.o"
fi
clang $FLAGS -DSUPPRESS_MAIN -I "$REPO/oracle/inbuild" -o "$WORK/services-probe" "$HERE/services-probe.c" "$OBJ"/*.o -lm -pthread
FIX="$WORK/fixture"
mkdir -p "$FIX/inform7"
cp -R "$REPO/upstream/Internal" "$FIX/inform7/Internal"
cp "$REPO/upstream/src/inform7/Syntax.preform" \
  "$FIX/inform7/Internal/Extensions/Graham Nelson/English Language.i7xd/Materials/Languages/English/Syntax.preform"
cp -R "$HERE/genres/fixtures/projects" "$FIX/projects"
cp -R "$HERE/genres/fixtures/nest" "$FIX/nest"
(cd "$FIX" && timeout 120 "$WORK/services-probe" > "$HERE/services-probe.txt" 2>&1) || echo "probe exited with $?"
rm -rf "$WORK"
