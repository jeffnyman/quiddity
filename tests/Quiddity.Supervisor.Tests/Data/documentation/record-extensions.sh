#!/bin/bash
# Records the expected outputs of the extension tests with the reference build's
# inbuild: documenting each extension in extensions.txt (-document), and the
# installer steps in installer-steps.txt (-install, -uninstall, -run-moderniser) on a
# small project. Outputs are written to expected/ as transcripts and SHA-256
# manifests. Usage, on Linux:  bash record-extensions.sh PATH/TO/inform
# The reference lists directories through the readdir shim sortdir.c (see
# record-cases.sh), and runs with -fixtime, which dates the project's trash folders.
set -u
INFORM="$(cd "$1" && pwd)"
HERE="$(cd "$(dirname "$0")" && pwd)"
ZOO="$HERE/../../../GoldenMaster/inbuild/Zoo"
SHIM=$(mktemp -d)/sortdir.so
clang -shared -fPIC -O1 -o "$SHIM" "$HERE/sortdir.c" -ldl
IB="$INFORM/inbuild/Tangled/inbuild"
W=$(mktemp -d)
cp -r "$INFORM/inform7/Internal" "$W/Internal"
# As the repository's upstream/Internal, which the tests use, the nest has none of
# the files the reference build makes (kits, the Preform grammar, the C library).
find "$W/Internal" -name "*.interb" -delete
find "$W/Internal" -name Syntax.preform -delete
find "$W/Internal" -name "inform7_clib.*" -delete
cp -r "$HERE/Ext" "$W/Ext"
mkdir -p "$W/Legacy"; cp -r "$HERE/Ext" "$W/Legacy/Extensions"
cp -r "$ZOO" "$W/Zoo"
manifest() { (cd "$1" && find . -type f | LC_ALL=C sort | while IFS= read -r f; do
  printf '%s  %s\n' "$(sha256sum < "$f" | cut -d' ' -f1)" "$2${f#./}"; done); }
cd "$W"
rm -rf "$HERE/expected/extensions" "$HERE/expected/installer"
mkdir -p "$HERE/expected/extensions" "$HERE/expected/installer"
n=0
while IFS= read -r e; do
  n=$((n+1)); k=$(printf "%02d" $n)
  mkdir -p "out/$k"
  LD_PRELOAD="$SHIM" "$IB" -internal Internal -document -document-to "out/$k" "$e" > "$HERE/expected/extensions/$k.txt" 2>&1
  echo "exit $?" >> "$HERE/expected/extensions/$k.txt"
  manifest "out/$k" "" > "$HERE/expected/extensions/$k.sha256"
done < "$HERE/extensions.txt"
mkdir -p Projects/Demo.inform/Source
printf 'Include Basic Screen Effects by Emily Short.\nInclude Rideable Vehicles by Graham Nelson.\nInclude version 9 of Basic Help Menu by Emily Short.\nInclude Nonexistent Thing by Nobody.\n\nThe Lab is a room.\n' > Projects/Demo.inform/Source/story.ni
echo "12345678-1234-1234-1234-123456789ABC" > Projects/Demo.inform/uuid.txt
while IFS=$'\t' read -r -a parts; do
  [ ${#parts[@]} -gt 0 ] || continue
  k="${parts[0]}"
  LD_PRELOAD="$SHIM" "$IB" -internal Internal -external Legacy -fixtime -project Projects/Demo.inform \
    "${parts[1]}" "${parts[2]}" -results "r$k.html" "${parts[@]:3}" > "$HERE/expected/installer/$k.txt" 2>&1
  echo "exit $?" >> "$HERE/expected/installer/$k.txt"
  { [ -f "r$k.html" ] && printf '%s  report.html\n' "$(sha256sum < "r$k.html" | cut -d' ' -f1)"
    [ -d Projects/Demo.materials ] && manifest Projects/Demo.materials "materials/"; } > "$HERE/expected/installer/$k.sha256"
done < "$HERE/installer-steps.txt"
rm -rf "$W"
