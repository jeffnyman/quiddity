#!/bin/bash
# Runs the documentation cases (cases.txt) with the reference build's inbuild and
# writes their outputs as SHA-256 manifests into expected/. Usage, on Linux:
#   bash record-cases.sh PATH/TO/inform
# where PATH/TO/inform is the reference build's inform repository. The reference
# lists directories through the readdir shim sortdir.c, so that it takes the entries
# of a directory in code-point order, as Quiddity does.
set -u
INFORM="$(cd "$1" && pwd)"
HERE="$(cd "$(dirname "$0")" && pwd)"
SHIM=$(mktemp -d)/sortdir.so
clang -shared -fPIC -O1 -o "$SHIM" "$HERE/sortdir.c" -ldl
W=$(mktemp -d)
cp -r "$INFORM/inform7/Internal" "$W/Internal"
# As the repository's upstream/Internal, which the tests use, the nest has none of
# the files the reference build makes (kits, the Preform grammar, the C library).
find "$W/Internal" -name "*.interb" -delete
find "$W/Internal" -name Syntax.preform -delete
find "$W/Internal" -name "inform7_clib.*" -delete
cp -r "$HERE/sets" "$W/sets"
mkdir -p "$HERE/expected"
cd "$W"
while IFS= read -r line; do
  case "$line" in ''|'#'*) continue ;; esac
  IFS=$'\t' read -r -a parts <<< "$line"
  name="${parts[0]}"
  args=()
  for a in "${parts[@]:1}"; do
    if [ "$a" = OUT ]; then a="out/$name"; else a="${a//OUT\//out/$name/}"; fi
    args+=("$a")
  done
  mkdir -p "out/$name"
  LD_PRELOAD="$SHIM" "$INFORM/inbuild/Tangled/inbuild" "${args[@]}" > "$HERE/expected/$name.txt" 2>&1
  echo "exit $?" >> "$HERE/expected/$name.txt"
  (cd "out/$name" && find . -type f | LC_ALL=C sort | while IFS= read -r f; do
     printf '%s  %s\n' "$(sha256sum < "$f" | cut -d' ' -f1)" "${f#./}"; done) > "$HERE/expected/$name.sha256"
done < "$HERE/cases.txt"
rm -rf "$W"
