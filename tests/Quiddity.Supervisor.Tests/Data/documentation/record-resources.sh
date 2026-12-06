#!/bin/bash
# Runs the cases in resources.txt (the Inform apps' manuals, Outcome Pages and Advice
# pages) with the reference build's inbuild and writes their outputs as SHA-256
# manifests into expected/resources/. Usage, on Linux:
#   bash record-resources.sh PATH/TO/inform
# where PATH/TO/inform is the reference build's inform repository, whose resources/ is
# the source of the repository's upstream/resources. The reference lists directories
# through the readdir shim sortdir.c, as record-cases.sh explains.
set -u
INFORM="$(cd "$1" && pwd)"
HERE="$(cd "$(dirname "$0")" && pwd)"
SHIM=$(mktemp -d)/sortdir.so
clang -shared -fPIC -O1 -o "$SHIM" "$HERE/sortdir.c" -ldl
W=$(mktemp -d)
cp -r "$INFORM/inform7/Internal" "$W/Internal"
# As the repository's upstream/Internal (see record-cases.sh)
find "$W/Internal" -name "*.interb" -delete
find "$W/Internal" -name Syntax.preform -delete
find "$W/Internal" -name "inform7_clib.*" -delete
mkdir "$W/resources"
cp -r "$INFORM/resources/Documentation" "$INFORM/resources/Outcome Pages" "$W/resources/"
E="$HERE/expected/resources"
mkdir -p "$E"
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
  LD_PRELOAD="$SHIM" "$INFORM/inbuild/Tangled/inbuild" "${args[@]}" > "$E/$name.txt" 2>&1
  echo "exit $?" >> "$E/$name.txt"
  (cd "out/$name" && find . -type f | LC_ALL=C sort | while IFS= read -r f; do
     printf '%s  %s\n' "$(sha256sum < "$f" | cut -d' ' -f1)" "${f#./}"; done) > "$E/$name.sha256"
done < "$HERE/resources.txt"
rm -rf "$W"
