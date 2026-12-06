#!/usr/bin/env bash
#
# Regenerate the upstream snapshot (src/, Internal/, resources/, PROVENANCE) from a
# built reference tree.
#
# Usage: upstream/extract.sh <reference-tree> <inform6-repo>
#
#   <reference-tree>  A directory holding inweb/, intest/, and inform/, checked
#                     out at the commits listed in NOTICE and fully built
#                     (inweb/scripts/first.sh, intest/scripts/first.sh, then
#                     inform/scripts/first.sh), so that every Tangled/
#                     directory is populated.
#   <inform6-repo>    A clone of github.com/DavidKinder/Inform6, used only to
#                     confirm which commit the bundled Inform 6 matches and to
#                     copy its licence.txt.

set -euo pipefail

if [ $# -ne 2 ]; then
  echo "usage: $0 <reference-tree> <inform6-repo>" >&2
  exit 2
fi

REF=$(cd "$1" && pwd)
I6REPO=$(cd "$2" && pwd)
HERE=$(cd "$(dirname "$0")" && pwd)
INFORM="$REF/inform"

for f in inform7/Tangled/inform7.c inter/Tangled/inter.c inbuild/Tangled/inbuild.c inblorb/Tangled/inblorb.c; do
  [ -f "$INFORM/$f" ] || { echo "missing $INFORM/$f: build the reference tree first" >&2; exit 1; }
done

rm -rf "$HERE/src" "$HERE/Internal" "$HERE/resources"
mkdir -p "$HERE/src"/{inform7,inter,inbuild,inblorb,inform6}

# Copy a tangled C file. The #line paths matter: they set __FILE__, which
# upstream writes into generated code (for example the #OrigSource lines in
# Inform 6 output). Paths inside the inform repository are already relative
# (inter/final-module/...) and are kept exactly as tangled. Absolute paths
# into <reference-tree> (the inweb modules) become relative (inweb/...) so
# nothing machine-specific is committed.
copy_tangled() {
  sed -E -e "s|^(#line [0-9]+ \")$REF/|\\1|" "$1" > "$2"
}

for tool in inform7 inter inbuild inblorb; do
  copy_tangled "$INFORM/$tool/Tangled/$tool.c" "$HERE/src/$tool/$tool.c"
done

# Files inweb generates as side effects of tangling.
for tool in inform7 inter inbuild; do
  cp "$INFORM/$tool/Tangled/Syntax.preform" "$HERE/src/$tool/Syntax.preform"
done
cp "$INFORM/inform7/Tangled/inform7_clib.c" "$INFORM/inform7/Tangled/inform7_clib.h" "$HERE/src/inform7/"
# inter loads its own pipeline files from Pipelines/ beside its executable.
mkdir -p "$HERE/src/inter/Pipelines"
cp "$INFORM/inter/Pipelines"/*.interpipeline "$HERE/src/inter/Pipelines/"
cmp -s "$INFORM/inform7/Tangled/inform7_clib.c" "$INFORM/inter/Tangled/inform7_clib.c" \
  || { echo "inter's inform7_clib.c differs from inform7's; snapshot assumes they match" >&2; exit 1; }

# Inform 6: plain C, copied as is.
cp "$INFORM/inform6/Inform6"/*.c "$INFORM/inform6/Inform6"/*.h "$INFORM/inform6/Inform6/README.md" "$HERE/src/inform6/"
I6TMP=$(mktemp -d)
trap 'rm -rf "$I6TMP"' EXIT
git -C "$I6REPO" archive HEAD | tar -x -C "$I6TMP"
for f in "$INFORM/inform6/Inform6"/*.c "$INFORM/inform6/Inform6"/*.h; do
  cmp -s "$f" "$I6TMP/$(basename "$f")" || {
    echo "Inform6 repo HEAD differs from the bundled Inform 6 at $(basename "$f"); check out the matching commit" >&2
    exit 1
  }
done
I6COMMIT=$(git -C "$I6REPO" rev-parse HEAD)
cp "$I6TMP/licence.txt" "$HERE/src/inform6/licence.txt"

# The Glulx interpreter and Glk library upstream's tests play Glulx stories with, which
# Ephemeris ports: the files ported, with their licenses, copied as is.
GLULX="$INFORM/inform6/Tests/Assistants/dumb-glulx"
mkdir -p "$HERE/src/glulxe" "$HERE/src/cheapglk"
(cd "$GLULX/glulxe" && cp LICENSE README.md glulxe.h opcodes.h gestalt.h unixstrt.h main.c files.c vm.c exec.c \
  funcs.c operand.c string.c glkop.c heap.c serial.c search.c accel.c float.c gestalt.c osdepend.c unixstrt.c \
  "$HERE/src/glulxe/")
(cd "$GLULX/cheapglk" && cp LICENSE README.txt glk.h glkstart.h cheapglk.h gi_dispa.h gi_dispa.c gi_blorb.h \
  gi_blorb.c gi_debug.h gi_debug.c main.c glkstart.c cgblorb.c cgdate.c cgfref.c cggestal.c cgmisc.c cgschan.c \
  cgstream.c cgstyle.c cgunicod.c cgunigen.c cgwindow.c "$HERE/src/cheapglk/")

# Internal resources: tracked files only (no built kits or copied generated files).
git -C "$INFORM" ls-files -z inform7/Internal \
  | (cd "$INFORM" && tar --null -T - -cf -) \
  | tar -x -C "$HERE" --strip-components=1

# The resources the Inform apps are built from (resources/): the manuals Writing with
# Inform and The Recipe Book, the Advice pages, the Outcome Pages shown when a build
# fails, the images used by the manuals and the index, the sample projects and the
# change logs. Tracked files only.
git -C "$INFORM" ls-files -z resources   | (cd "$INFORM" && tar --null -T - -cf -)   | tar -x -C "$HERE"

# Nothing machine-specific may survive.
if grep -rIl -e "$REF" -e "$HOME" "$HERE/src" "$HERE/Internal" "$HERE/resources" >/dev/null; then
  echo "machine-specific paths remain in the snapshot:" >&2
  grep -rIl -e "$REF" -e "$HOME" "$HERE/src" "$HERE/Internal" "$HERE/resources" >&2
  exit 1
fi

commit_of() { git -C "$1" rev-parse HEAD; }
{
  echo "Upstream snapshot provenance"
  echo
  echo "inform   $(commit_of "$INFORM")"
  echo "inweb    $(commit_of "$REF/inweb")"
  echo "intest   $(commit_of "$REF/intest")"
  echo "Inform6  $I6COMMIT"
  echo
  echo "inform version: $(grep -m1 '^Version Number:' "$INFORM/inform7/Contents.w" | sed 's/.*: //')"
  sed 's/^/inform /' "$INFORM/build.txt"
} > "$HERE/PROVENANCE"

echo "snapshot written to $HERE"
