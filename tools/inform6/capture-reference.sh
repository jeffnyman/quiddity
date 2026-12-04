#!/bin/bash
# Records the reference build's output for every Inform 6 test case, as upstream's
# inform6.intest recipe runs them, into tests/Quiddity.Inform6.Tests/Data/{cases,errors}.
# Run in Linux (WSL) with clang:
#   tools/inform6/capture-reference.sh <root of the reference Inform repository>
# The time is fixed (tools/inform6/fixtime.c) so that serial numbers are reproducible.
set -euo pipefail
HERE=$(cd "$(dirname "$0")" && pwd)
REPO=$(cd "$HERE/../.." && pwd)
INFORM=$(cd "$1" && pwd)
DATA="$REPO/tests/Quiddity.Inform6.Tests/Data"
WORK=$(mktemp -d)
clang -shared -fPIC -o "$WORK/fixtime.so" "$HERE/fixtime.c"
export FIXTIME="$WORK/fixtime.so"
cd "$INFORM"
# The corpus in the reference build must be the one copied into the repository.
for d in "Test Cases" "Test Errors" include; do
  diff -rq -x '_*_Actual' "inform6/Tests/$d" "$REPO/tests/GoldenMaster/inform6/$d"
done
mkdir -p "$WORK/cases" "$WORK/errors"
for f in "inform6/Tests/Test Cases"/*.inf; do b=$(basename "$f" .inf); echo "Test Cases|$b|$WORK/cases/$b.txt"; done > "$WORK/jobs.txt"
for f in "inform6/Tests/Test Errors"/*.inf; do b=$(basename "$f" .inf); echo "Test Errors|$b|$WORK/errors/$b.txt"; done >> "$WORK/jobs.txt"
export RUNCASE="$HERE/run-reference-case.sh"
tr '\n' '\0' < "$WORK/jobs.txt" | xargs -0 -P 4 -I{} bash -c 'IFS="|" read -r a b c <<< "{}"; bash "$RUNCASE" "$a" "$b" "$c"'
rm -rf "$DATA/cases" "$DATA/errors"
mkdir -p "$DATA/cases" "$DATA/errors"
cp "$WORK"/cases/*.txt "$DATA/cases/"
cp "$WORK"/errors/*.txt "$DATA/errors/"
rm -rf "$WORK"
