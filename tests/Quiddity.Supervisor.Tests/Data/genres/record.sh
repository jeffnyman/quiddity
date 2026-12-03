#!/bin/bash
# Records the expected outputs of the genre tests (cases.txt) by running the
# reference build's inbuild. Usage, on Linux:
#   bash record.sh PATH/TO/inform
# where PATH/TO/inform is the reference build (with inbuild/Tangled/inbuild and
# inter/Tangled/inter). The fixture directory is made in a scratch folder:
#   inform7/Internal     upstream/Internal, with the English Preform grammar installed
#                        where upstream's makefile puts it
#   inbuild/Tangled      the Preform grammar inbuild uses without -internal
#   Zoo                  tests/GoldenMaster/inbuild/Zoo
#   bin/inter            the reference inter (the C# tests run quiddity-inter instead)
#   projects, nest       fresh copies of fixtures/projects and fixtures/nest, for each case
# Each case runs there with a fresh copy of projects and nest and no newnest (and,
# after a case using -repair, which renames and rewrites what it finds, a fresh copy
# of inform7/Internal). The expected output is "--- stdout", standard output,
# "--- stderr", standard error, "exit N", then "--- files" and the path, size and MD5
# of every file then in projects, nest and newnest. The two streams are kept apart
# because the order in which they interleave depends on buffering.
set -u
INFORM="$1"
HERE="$(cd "$(dirname "$0")" && pwd)"
REPO="$(cd "$HERE/../../../.." && pwd)"
WORK="$(mktemp -d)"
FIX="$WORK/fixture"
mkdir -p "$FIX/inform7" "$FIX/inbuild/Tangled" "$FIX/bin"
internal() {
  rm -rf "$FIX/inform7/Internal"
  cp -R "$REPO/upstream/Internal" "$FIX/inform7/Internal"
  cp "$REPO/upstream/src/inform7/Syntax.preform" \
    "$FIX/inform7/Internal/Extensions/Graham Nelson/English Language.i7xd/Materials/Languages/English/Syntax.preform"
}
internal
cp "$REPO/upstream/src/inbuild/Syntax.preform" "$FIX/inbuild/Tangled/Syntax.preform"
cp -R "$REPO/tests/GoldenMaster/inbuild/Zoo" "$FIX/Zoo"
ln -s "$INFORM/inter/Tangled/inter" "$FIX/bin/inter"
INBUILD="$INFORM/inbuild/Tangled/inbuild"
mkdir -p "$HERE/expected"
files() {
  (cd "$FIX" && find projects nest newnest -type f 2>/dev/null | LC_ALL=C sort | while IFS= read -r f; do
    printf '%s %s %s\n' "$f" "$(stat -c %s "$f")" "$(md5sum < "$f" | cut -d' ' -f1)"
  done)
}
while IFS= read -r line; do
  case "$line" in ''|'#'*) continue ;; esac
  IFS=$'\t' read -r -a parts <<< "$line"
  name="${parts[0]}"
  rm -rf "$FIX/projects" "$FIX/nest" "$FIX/newnest"
  cp -R "$HERE/fixtures/projects" "$FIX/projects"
  cp -R "$HERE/fixtures/nest" "$FIX/nest"
  out="$HERE/expected/$name.txt"
  (cd "$FIX" && "$INBUILD" "${parts[@]:1}") > "$WORK/stdout" 2> "$WORK/stderr"
  code=$?
  { echo "--- stdout"; cat "$WORK/stdout"; echo "--- stderr"; cat "$WORK/stderr"; echo "exit $code"; } > "$out"
  echo "--- files" >> "$out"
  files >> "$out"
  case "$line" in *-repair*) internal ;; esac
done < "$HERE/cases.txt"
rm -rf "$WORK"
